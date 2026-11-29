using System.Text.RegularExpressions;

namespace VoxelStore.Tool;

// Authoring-only motion data. Family coverage and loop semantics remain owned by the profile policy.
internal sealed class AnimationTemplateLibrary
{
    private readonly AnimationProfilePolicy policy;
    private readonly AnimationTemplateSet[] sets;

    internal AnimationTemplateLibrary(AnimationProfilePolicy policy, IEnumerable<AnimationTemplateSet> sets)
    {
        this.policy = policy;
        this.sets = sets.ToArray();
        var ids = new HashSet<string>(StringComparer.Ordinal);
        var selections = new HashSet<(string Profile, string Form, string Family)>();
        foreach (var set in this.sets)
        {
            if (set.Version != 1 || set.Revision <= 0 ||
                !Regex.IsMatch(set.Id, "^[a-z][a-z0-9.-]*$") || !ids.Add(set.Id))
                throw new InvalidDataException($"Invalid or duplicate animation template identity '{set.Id}'.");
            if (!policy.Profiles.TryGetValue(set.Profile, out var profile))
                throw new InvalidDataException($"Unknown template profile '{set.Profile}'.");
            if (set.Forms.Distinct(StringComparer.Ordinal).Count() != set.Forms.Count ||
                set.Forms.Any(form => !profile.Forms.Contains(form, StringComparer.Ordinal)))
                throw new InvalidDataException($"Invalid template forms for '{set.Id}'.");
            if (set.Families.Count == 0)
                throw new InvalidDataException($"Template '{set.Id}' has no motion families.");

            foreach (var (family, takes) in set.Families)
            {
                var familyIdentity = SemanticAnimationClipName.Parse(family, policy.Families.Keys);
                if (familyIdentity.Variant != null || !profile.Allows(familyIdentity.Motion))
                    throw new InvalidDataException($"Family '{family}' is not applicable to template '{set.Id}'.");
                foreach (string form in set.Forms.Count == 0 ? new[] { "" } : set.Forms.ToArray())
                    if (!selections.Add((set.Profile, form, family)))
                        throw new InvalidDataException($"Ambiguous template mapping '{set.Profile}/{form}/{family}'.");
                ValidateFamily(set, family, familyIdentity.Motion, profile.Kind, takes);
            }
        }
    }

    internal static AnimationTemplateLibrary Load(string root, AnimationProfilePolicy policy)
    {
        string path = Path.Combine(root, "Store", "AnimationTemplates");
        if (!Directory.Exists(path))
            throw new InvalidDataException("Animation template library is missing.");
        return new AnimationTemplateLibrary(policy, Directory.EnumerateFiles(path, "*.yaml")
            .OrderBy(file => file, StringComparer.Ordinal)
            .Select(ContractYaml.Load<AnimationTemplateSet>));
    }

    internal IReadOnlyList<ResolvedAnimationTemplate> ResolveCandidate(
        AssetManifest asset, string exactCandidateAssetId, IEnumerable<string> declaredFamilies)
    {
        if (string.IsNullOrWhiteSpace(exactCandidateAssetId) || exactCandidateAssetId != asset.Id)
            throw new InvalidDataException("Template development requires an explicitly selected exact candidate asset.");
        return Resolve(asset, declaredFamilies);
    }

    internal IReadOnlyList<ResolvedAnimationTemplate> ResolveForProduction(
        AssetManifest asset, IEnumerable<string> declaredFamilies,
        AnimationTemplateApprovalContext context, IReadOnlyCollection<AnimationTemplateApproval> approvals)
    {
        var resolved = Resolve(asset, declaredFamilies);
        AnimationTemplateApproval.RequireCurrent(asset, resolved, context, approvals);
        return resolved;
    }

    private IReadOnlyList<ResolvedAnimationTemplate> Resolve(AssetManifest asset, IEnumerable<string> declaredFamilies)
    {
        var profile = policy.Resolve(asset);
        var families = new SortedSet<string>(profile.Required, StringComparer.Ordinal);
        foreach (AnimationTemplateSet set in sets.Where(set =>
                     set.Profile == asset.AnimationProfile &&
                     (set.Forms.Count == 0 ||
                      set.Forms.Contains(asset.Form ?? "", StringComparer.Ordinal))))
        {
            foreach (string family in set.Families.Keys)
            {
                var identity = SemanticAnimationClipName.Parse(
                    family,
                    policy.Families.Keys);
                if (profile.Allows(identity.Motion))
                    families.Add(family);
            }
        }
        foreach (string family in declaredFamilies)
        {
            var identity = SemanticAnimationClipName.Parse(family, policy.Families.Keys);
            if (identity.Variant != null || !profile.Allows(identity.Motion))
                throw new InvalidDataException($"Invalid declared template family '{family}' for '{asset.Id}'.");
            families.Add(family);
            families.Add(identity.Motion);
        }

        return families.SelectMany(family =>
        {
            var candidates = sets.Where(set => set.Profile == asset.AnimationProfile && set.Families.ContainsKey(family));
            var selected = candidates.SingleOrDefault(set => set.Forms.Contains(asset.Form ?? "", StringComparer.Ordinal))
                ?? candidates.SingleOrDefault(set => set.Forms.Count == 0)
                ?? throw new InvalidDataException($"Missing animation template for '{asset.Id}/{family}'.");
            var motion = SemanticAnimationClipName.Parse(family, policy.Families.Keys).Motion;
            bool loop = policy.LoopFor(motion);
            string fingerprint = AnimationTemplateApproval.Fingerprint(selected, family, loop);
            return selected.Families[family].OrderBy(take => take.Name, StringComparer.Ordinal)
                .Select(take => new ResolvedAnimationTemplate(selected.Id, selected.Revision, family, loop, fingerprint, take));
        }).ToArray();
    }

    private static void ValidateFamily(AnimationTemplateSet set, string family, string motion, string kind, List<AnimationTemplateTake> takes)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var take in takes)
        {
            if (take == null || !names.Add(take.Name))
                throw new InvalidDataException($"Duplicate or empty template take in '{set.Id}/{family}'.");
            // Reuse canonical variant grammar, including its bounded numeric suffix.
            var identity = SemanticAnimationClipName.Parse(take.Name, new[] { motion });
            string takeFamily = identity.Motion + (identity.Side == null ? "" : "." + identity.Side);
            if (takeFamily != family)
                throw new InvalidDataException($"Template take '{take.Name}' does not belong to '{family}'.");
            if (!float.IsFinite(take.Duration) || take.Duration <= 0 ||
                string.IsNullOrWhiteSpace(take.Choreography))
                throw new InvalidDataException($"Invalid duration or choreography for '{take.Name}'.");
            ValidateTerminalIntent(set.Profile, motion, take);
            if (take.Position == null && take.Rotation == null && take.Scale == null)
                throw new InvalidDataException($"Template take '{take.Name}' has no transform channels.");
            ValidateVector(take.Position, false, take.Name);
            ValidateVector(take.Rotation, false, take.Name);
            ValidateVector(take.Scale, true, take.Name);
            if (take.ReferenceInfluence != null)
            {
                if (kind != "equipment")
                    throw new InvalidDataException($"Reference influence is equipment-only: '{take.Name}'.");
                ValidateKeys(take.ReferenceInfluence.Interpolation, take.ReferenceInfluence.Keys.Select(key => key.Time), take.Name);
                var keys = take.ReferenceInfluence.Keys;
                if (keys.Any(key => !float.IsFinite(key.Value) || key.Value < 0 || key.Value > 1))
                    throw new InvalidDataException($"Invalid reference influence for '{take.Name}'.");
                if (motion == "Attack" && (keys[0].Value != 1 || keys[^1].Value != 1))
                    throw new InvalidDataException($"Attack template must return to reference: '{take.Name}'.");
            }
            if (kind == "equipment" && motion == "Drop" &&
                (take.ReferenceInfluence == null || take.ReferenceInfluence.Keys[0].Value != 1 ||
                 take.ReferenceInfluence.Keys[^1].Value != 0))
                throw new InvalidDataException($"Drop template must release its reference: '{take.Name}'.");
        }

        for (int i = 0; i <= 3; i++)
        {
            string required = i == 0 ? family : $"{family}.V{i}";
            if (!names.Contains(required))
                throw new InvalidDataException($"Missing template take '{required}' in '{set.Id}'.");
        }
    }

    private static void ValidateTerminalIntent(string profile, string motion, AnimationTemplateTake take)
    {
        string? intent = take.TerminalIntent;
        bool valid = motion switch
        {
            "Drop" => intent == "relative-settle",
            "Death" when profile == "avatar.floating" => intent == "spectral",
            "Death" when profile == "avatar.caster" => intent is "grounded-rest" or "spectral",
            "Death" => intent == "grounded-rest",
            _ => intent == null
        };
        if (!valid)
            throw new InvalidDataException($"Invalid terminal intent for '{take.Name}' in '{profile}'.");
    }

    private static void ValidateVector(AnimationTemplateVectorChannel? channel, bool positive, string name)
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
            throw new InvalidDataException($"Unsupported template interpolation '{interpolation}' for '{name}'.");
        var keys = times.ToArray();
        if (keys.Length < 2 || keys[0] != 0 || keys[^1] != 1 ||
            keys.Any(time => !float.IsFinite(time)) ||
            keys.Zip(keys.Skip(1), (a, b) => a >= b).Any(invalid => invalid))
            throw new InvalidDataException($"Invalid normalized template key times for '{name}'.");
    }
}

internal sealed record ResolvedAnimationTemplate(
    string Id, int Revision, string Family, bool Loop, string TemplateSha256, AnimationTemplateTake Take);

internal sealed class AnimationTemplateSet
{
    public int Version { get; set; }
    public string Id { get; set; } = string.Empty;
    public int Revision { get; set; }
    public string Profile { get; set; } = string.Empty;
    public List<string> Forms { get; set; } = new();
    public Dictionary<string, List<AnimationTemplateTake>> Families { get; set; } = new(StringComparer.Ordinal);
}

internal sealed class AnimationTemplateTake
{
    public string Name { get; set; } = string.Empty;
    public float Duration { get; set; }
    public string Choreography { get; set; } = string.Empty;
    public string? TerminalIntent { get; set; }
    // Position is normalized by semantic model dimensions, in Right, Up, Forward order.
    // Rotation is semantic-axis degrees; scale is dimensionless and positive.
    public AnimationTemplateVectorChannel? Position { get; set; }
    public AnimationTemplateVectorChannel? Rotation { get; set; }
    public AnimationTemplateVectorChannel? Scale { get; set; }
    public AnimationTemplateScalarChannel? ReferenceInfluence { get; set; }
}

internal sealed class AnimationTemplateVectorChannel
{
    public string Interpolation { get; set; } = "smoothstep";
    public List<AnimationTemplateVectorKey> Keys { get; set; } = new();
}

internal sealed class AnimationTemplateVectorKey
{
    public float Time { get; set; }
    public List<float> Value { get; set; } = new();
}

internal sealed class AnimationTemplateScalarChannel
{
    public string Interpolation { get; set; } = "smoothstep";
    public List<AnimationTemplateScalarKey> Keys { get; set; } = new();
}

internal sealed class AnimationTemplateScalarKey
{
    public float Time { get; set; }
    public float Value { get; set; }
}
