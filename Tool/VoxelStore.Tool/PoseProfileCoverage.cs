using Hero.Voxel.Tool;

namespace VoxelStore.Tool;

internal sealed record PoseTakeRequirement(
    string Name,
    bool Loop);

internal sealed class PoseProfileCoverage
{
    internal const int MinimumTakesPerFamily = 4;
    internal List<PoseTakeRequirement> RequiredClips { get; } = new();
    internal List<string> MissingClips { get; } = new();
    internal List<string> InvalidClips { get; } = new();
    internal bool Complete =>
        MissingClips.Count == 0 &&
        InvalidClips.Count == 0;

    internal void RequireComplete(string assetId)
    {
        if (!Complete)
        {
            throw new InvalidDataException(
                $"Pose profile coverage is incomplete for '{assetId}': " +
                string.Join(
                    "; ",
                    MissingClips
                        .Select(name => "missing " + name)
                        .Concat(InvalidClips)));
        }
    }

    internal static PoseProfileCoverage Evaluate(
        PoseProfilePolicy policy,
        AssetManifest asset,
        IReadOnlyList<CompiledAnimationClip> clips)
    {
        PoseProfileDefinition profile = policy.Resolve(asset);
        var result = new PoseProfileCoverage();
        var names = new HashSet<string>(StringComparer.Ordinal);
        var familyCounts =
            profile.Required.ToDictionary(
                family => family,
                _ => 0,
                StringComparer.Ordinal);

        foreach (CompiledAnimationClip clip in
                 clips.OrderBy(c => c.Name, StringComparer.Ordinal))
        {
            if (!names.Add(clip.Name))
            {
                result.InvalidClips.Add(
                    $"duplicate clip '{clip.Name}'");
                continue;
            }

            PoseTakeIdentity identity;
            try
            {
                identity =
                    PoseTakeName.Create(
                        clip.Family ?? string.Empty,
                        clip.Name,
                        policy.Families.Keys);
            }
            catch (InvalidDataException ex)
            {
                result.InvalidClips.Add(ex.Message);
                continue;
            }

            if (!profile.Allows(identity.Family))
            {
                result.InvalidClips.Add(
                    $"clip '{clip.Name}' is not allowed by profile '{asset.PoseProfile}'");
                continue;
            }

            familyCounts[identity.Family] =
                familyCounts.TryGetValue(
                    identity.Family,
                    out int count)
                    ? count + 1
                    : 1;
            bool loop = policy.LoopFor(identity.Family);
            result.RequiredClips.Add(
                new PoseTakeRequirement(
                    identity.Name,
                    loop));
            if (clip.Loop != loop)
            {
                result.InvalidClips.Add(
                    $"clip '{clip.Name}' has incorrect loop policy");
            }

            if (!float.IsFinite(clip.Duration) ||
                clip.Duration <= 0)
            {
                result.InvalidClips.Add(
                    $"clip '{clip.Name}' has invalid duration");
            }
        }

        // Required families are always active. An optional family becomes active
        // when at least one explicitly-associated take is present. The quality bar
        // remains four visually distinct takes per active family, but take identity
        // is descriptive data rather than synthesized ordinal aliases.
        foreach ((string family, int count) in
                 familyCounts.OrderBy(
                     pair => pair.Key,
                     StringComparer.Ordinal))
        {
            if (count < MinimumTakesPerFamily)
            {
                result.MissingClips.Add(
                    $"{family}: requires at least {MinimumTakesPerFamily} descriptive takes, found {count}");
            }
        }

        result.RequiredClips.Sort(
            (left, right) =>
                string.Compare(
                    left.Name,
                    right.Name,
                    StringComparison.Ordinal));
        return result;
    }
}
