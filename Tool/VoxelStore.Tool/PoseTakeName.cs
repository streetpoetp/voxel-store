using System.Text.RegularExpressions;
using Hero.Voxel.Tool;

namespace VoxelStore.Tool;

internal sealed record PoseTakeIdentity(
    string Family,
    string Name);

public sealed class PoseFamilyCoverage
{
    public required string Family { get; init; }
    public List<string> Takes { get; } = new();
}

internal static class PoseTakeName
{
    private static readonly Regex CanonicalAddress =
        new(
            @"^[A-Z][A-Za-z0-9]*(?:\.[A-Z][A-Za-z0-9]*)*$",
            RegexOptions.CultureInvariant);

    private static readonly Regex TerminalOrdinal =
        new(
            @"(?:^|\.)V[1-9][0-9]*$",
            RegexOptions.CultureInvariant);

    internal static PoseTakeIdentity Create(
        string family,
        string name,
        IEnumerable<string> allowedFamilies)
    {
        if (allowedFamilies == null)
            throw new ArgumentNullException(nameof(allowedFamilies));
        RequireFamily(family);
        if (!allowedFamilies.Contains(family, StringComparer.Ordinal))
            throw new InvalidDataException(
                $"Pose family '{family}' is not declared by policy.");
        RequireTake(name, family);
        return new PoseTakeIdentity(family, name);
    }

    internal static IReadOnlyList<PoseFamilyCoverage> BuildCoverage(
        IEnumerable<CompiledAnimationClip> clips,
        IEnumerable<string> allowedFamilies)
    {
        if (clips == null)
            throw new ArgumentNullException(nameof(clips));

        var coverage =
            new Dictionary<string, PoseFamilyCoverage>(
                StringComparer.Ordinal);

        foreach (CompiledAnimationClip clip in
                 clips.OrderBy(x => x.Name, StringComparer.Ordinal))
        {
            PoseTakeIdentity identity =
                Create(
                    clip.Family ?? string.Empty,
                    clip.Name,
                    allowedFamilies);
            if (!coverage.TryGetValue(
                    identity.Family,
                    out PoseFamilyCoverage? family))
            {
                family =
                    new PoseFamilyCoverage
                    {
                        Family = identity.Family
                    };
                coverage.Add(identity.Family, family);
            }

            if (family.Takes.Contains(
                    identity.Name,
                    StringComparer.Ordinal))
            {
                throw new InvalidDataException(
                    $"Duplicate pose take '{identity.Name}'.");
            }
            family.Takes.Add(identity.Name);
        }

        foreach (PoseFamilyCoverage family in coverage.Values)
            family.Takes.Sort(StringComparer.Ordinal);

        return coverage.Values
            .OrderBy(x => x.Family, StringComparer.Ordinal)
            .ToArray();
    }

    internal static bool IsCanonicalFamilyName(string family) =>
        !string.IsNullOrWhiteSpace(family) &&
        CanonicalAddress.IsMatch(family);

    internal static bool IsCanonicalTakeName(string name) =>
        !string.IsNullOrWhiteSpace(name) &&
        CanonicalAddress.IsMatch(name) &&
        !TerminalOrdinal.IsMatch(name);

    internal static void RequireFamily(string family)
    {
        if (!IsCanonicalFamilyName(family))
            throw new InvalidDataException(
                $"Invalid pose family '{family}'.");
    }

    internal static void RequireTake(
        string name,
        string family)
    {
        if (!IsCanonicalTakeName(name))
        {
            throw new InvalidDataException(
                $"Pose take '{name}' must be a descriptive canonical name and must not use a terminal V<n> ordinal alias.");
        }
        if (string.Equals(
                name,
                family,
                StringComparison.Ordinal))
        {
            throw new InvalidDataException(
                $"Pose take '{name}' must describe the visible motion separately from family '{family}'.");
        }
    }
}
