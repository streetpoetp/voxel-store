using System.Text.RegularExpressions;

namespace VoxelStore.Tool;

// Authoring-only motion data. Family coverage and loop semantics remain owned by the profile policy.
internal sealed class PoseLibrary
{
    private readonly PoseProfilePolicy policy;
    private readonly PoseSet[] sets;

    internal PoseLibrary(PoseProfilePolicy policy, IEnumerable<PoseSet> sets)
    {
        this.policy = policy;
        this.sets = sets.ToArray();
        var ids = new HashSet<string>(StringComparer.Ordinal);
        var selections = new HashSet<(string PoseProfile, string Form, string Family)>();
        foreach (var set in this.sets)
        {
            if (set.Version != 1 || set.Revision <= 0 ||
                !Regex.IsMatch(set.Id, "^[a-z][a-z0-9.-]*$") || !ids.Add(set.Id))
                throw new InvalidDataException($"Invalid or duplicate reusable pose identity '{set.Id}'.");
            if (!policy.Profiles.TryGetValue(set.PoseProfile, out var profile))
                throw new InvalidDataException($"Unknown pose profile '{set.PoseProfile}'.");
            if (set.Forms.Distinct(StringComparer.Ordinal).Count() != set.Forms.Count ||
                set.Forms.Any(form => !profile.Forms.Contains(form, StringComparer.Ordinal)))
                throw new InvalidDataException($"Invalid pose-set forms for '{set.Id}'.");
            if (set.Families.Count == 0)
                throw new InvalidDataException($"Pose set '{set.Id}' has no motion families.");

            foreach (var (family, takes) in set.Families)
            {
                PoseTakeIdentity familyIdentity =
                    PoseTakeName.Parse(
                        family,
                        policy.Families.Keys);
                if (familyIdentity.Variant != null ||
                    !profile.Allows(familyIdentity.Family))
                {
                    throw new InvalidDataException(
                        $"Family '{family}' is not applicable to pose set '{set.Id}'.");
                }
                foreach (string form in
                         set.Forms.Count == 0
                             ? new[] { "" }
                             : set.Forms.ToArray())
                {
                    if (!selections.Add(
                            (set.PoseProfile, form, family)))
                    {
                        throw new InvalidDataException(
                            $"Ambiguous pose mapping '{set.PoseProfile}/{form}/{family}'.");
                    }
                }
                ValidateFamily(
                    set,
                    family,
                    takes);
            }
        }
    }

    internal static PoseLibrary Load(string root, PoseProfilePolicy policy)
    {
        string path = Path.Combine(root, "Store", "Poses");
        if (!Directory.Exists(path))
            throw new InvalidDataException("Reusable pose library is missing.");
        return new PoseLibrary(policy, Directory.EnumerateFiles(path, "*.yaml")
            .OrderBy(file => file, StringComparer.Ordinal)
            .Select(ContractYaml.Load<PoseSet>));
    }

    internal IReadOnlyList<ResolvedPose> ResolveCandidate(
        AssetManifest asset, string exactCandidateAssetId, IEnumerable<string> declaredFamilies)
    {
        if (string.IsNullOrWhiteSpace(exactCandidateAssetId) || exactCandidateAssetId != asset.Id)
            throw new InvalidDataException("Reusable pose development requires an explicitly selected exact candidate asset.");
        return Resolve(asset, declaredFamilies);
    }

    internal IReadOnlyList<ResolvedPose> ResolveForProduction(
        AssetManifest asset, IEnumerable<string> declaredFamilies,
        PoseApprovalContext context, IReadOnlyCollection<PoseApproval> approvals)
    {
        var resolved = Resolve(asset, declaredFamilies);
        PoseApproval.RequireCurrent(asset, resolved, context, approvals);
        return resolved;
    }

    private IReadOnlyList<ResolvedPose> Resolve(AssetManifest asset, IEnumerable<string> declaredFamilies)
    {
        var profile = policy.Resolve(asset);
        var families = new SortedSet<string>(profile.Required, StringComparer.Ordinal);
        foreach (PoseSet set in sets.Where(set =>
                     set.PoseProfile == asset.PoseProfile &&
                     (set.Forms.Count == 0 ||
                      set.Forms.Contains(asset.Form ?? "", StringComparer.Ordinal))))
        {
            foreach (string family in set.Families.Keys)
            {
                PoseTakeIdentity identity =
                    PoseTakeName.Parse(
                        family,
                        policy.Families.Keys);
                if (identity.Variant == null &&
                    profile.Allows(identity.Family))
                {
                    families.Add(identity.Family);
                }
            }
        }
        foreach (string family in declaredFamilies)
        {
            PoseTakeIdentity identity =
                PoseTakeName.Parse(
                    family,
                    policy.Families.Keys);
            if (identity.Variant != null ||
                !profile.Allows(identity.Family))
            {
                throw new InvalidDataException(
                    $"Invalid declared pose family '{family}' for '{asset.Id}'.");
            }
            families.Add(identity.Family);
        }

        return families.SelectMany(family =>
        {
            var candidates = sets.Where(set => set.PoseProfile == asset.PoseProfile && set.Families.ContainsKey(family));
            var selected = candidates.SingleOrDefault(set => set.Forms.Contains(asset.Form ?? "", StringComparer.Ordinal))
                ?? candidates.SingleOrDefault(set => set.Forms.Count == 0)
                ?? throw new InvalidDataException($"Missing reusable pose for '{asset.Id}/{family}'.");
            bool loop = policy.LoopFor(family);
            string fingerprint = PoseApproval.ContentHash(selected, family, loop);
            return selected.Families[family].OrderBy(take => take.Name, StringComparer.Ordinal)
                .Select(take => new ResolvedPose(selected.Id, selected.Revision, family, loop, fingerprint, take));
        }).ToArray();
    }

    private static void ValidateFamily(
        PoseSet set,
        string family,
        List<PoseTake> takes)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var take in takes)
        {
            if (take == null || !names.Add(take.Name))
                throw new InvalidDataException($"Duplicate or empty pose take in '{set.Id}/{family}'.");
            // Reuse canonical pose-family + terminal variant grammar.
            PoseTakeIdentity identity =
                PoseTakeName.Parse(
                    take.Name,
                    new[] { family });
            if (!string.Equals(
                    identity.Family,
                    family,
                    StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    $"Pose take '{take.Name}' does not belong to '{family}'.");
            }
            if (!float.IsFinite(take.Duration) ||
                take.Duration <= 0 ||
                string.IsNullOrWhiteSpace(take.Choreography))
            {
                throw new InvalidDataException(
                    $"Invalid duration or choreography for '{take.Name}'.");
            }
            ValidateTerminalIntent(take);
            if (take.Position == null && take.Rotation == null && take.Scale == null)
                throw new InvalidDataException($"Pose take '{take.Name}' has no transform channels.");
            ValidateVector(take.Position, false, take.Name);
            ValidateVector(take.Rotation, false, take.Name);
            ValidateVector(take.Scale, true, take.Name);
            if (take.ReferenceInfluence != null)
            {
                ValidateKeys(take.ReferenceInfluence.Interpolation, take.ReferenceInfluence.Keys.Select(key => key.Time), take.Name);
                var keys = take.ReferenceInfluence.Keys;
                if (keys.Any(key => !float.IsFinite(key.Value) || key.Value < 0 || key.Value > 1))
                    throw new InvalidDataException($"Invalid reference influence for '{take.Name}'.");
            }
        }

        for (int i = 0; i <= 3; i++)
        {
            string required = i == 0 ? family : $"{family}.V{i}";
            if (!names.Contains(required))
                throw new InvalidDataException($"Missing pose take '{required}' in '{set.Id}'.");
        }
    }

    private static void ValidateTerminalIntent(
        PoseTake take)
    {
        if (take.TerminalIntent is null or
            "grounded-rest" or
            "spectral" or
            "relative-settle")
        {
            return;
        }

        throw new InvalidDataException(
            $"Invalid terminal intent for '{take.Name}'.");
    }

    private static void ValidateVector(PoseVectorChannel? channel, bool positive, string name)
    {
        if (channel == null) return;
        ValidateKeys(channel.Interpolation, channel.Keys.Select(key => key.Time), name);
        if (channel.Keys.Any(key => key.Value.Count != 3 ||
            key.Value.Any(value => !float.IsFinite(value) || (positive && value <= 0))))
            throw new InvalidDataException($"Invalid vector key for '{name}'.");
    }

    private static void ValidateKeys(string interpolation, IEnumerable<float> times, string name)
    {
        if (interpolation is not ("linear" or "smoothstep"))
            throw new InvalidDataException($"Unsupported pose interpolation '{interpolation}' for '{name}'.");
        var keys = times.ToArray();
        if (keys.Length < 2 || keys[0] != 0 || keys[^1] != 1 ||
            keys.Any(time => !float.IsFinite(time)) ||
            keys.Zip(keys.Skip(1), (a, b) => a >= b).Any(invalid => invalid))
            throw new InvalidDataException($"Invalid normalized pose key times for '{name}'.");
    }
}

internal sealed record ResolvedPose(
    string Id, int Revision, string Family, bool Loop, string PoseSetSha256, PoseTake Take);

internal sealed class PoseSet
{
    public int Version { get; set; }
    public string Id { get; set; } = string.Empty;
    public int Revision { get; set; }
    public string PoseProfile { get; set; } = string.Empty;
    public List<string> Forms { get; set; } = new();
    public Dictionary<string, List<PoseTake>> Families { get; set; } = new(StringComparer.Ordinal);
}

internal sealed class PoseTake
{
    public string Name { get; set; } = string.Empty;
    public float Duration { get; set; }
    public string Choreography { get; set; } = string.Empty;
    public string? TerminalIntent { get; set; }
    // Position is normalized by semantic model dimensions, in Right, Up, Forward order.
    // Rotation is semantic-axis degrees; scale is dimensionless and positive.
    public PoseVectorChannel? Position { get; set; }
    public PoseVectorChannel? Rotation { get; set; }
    public PoseVectorChannel? Scale { get; set; }
    public PoseScalarChannel? ReferenceInfluence { get; set; }
}

internal sealed class PoseVectorChannel
{
    public string Interpolation { get; set; } = "smoothstep";
    public List<PoseVectorKey> Keys { get; set; } = new();
}

internal sealed class PoseVectorKey
{
    public float Time { get; set; }
    public List<float> Value { get; set; } = new();
}

internal sealed class PoseScalarChannel
{
    public string Interpolation { get; set; } = "smoothstep";
    public List<PoseScalarKey> Keys { get; set; } = new();
}

internal sealed class PoseScalarKey
{
    public float Time { get; set; }
    public float Value { get; set; }
}