using System.Globalization;

namespace VoxelStore.Tool;

internal sealed record PoseAnimationClipIdentity(
    string Family,
    string? Variant);

public sealed class PoseFamilyCoverage
{
    public required string Family { get; init; }
    public bool Base { get; set; }
    public List<string> Variants { get; } = new();
}

internal static class PoseAnimationClipName
{
    internal static PoseAnimationClipIdentity Parse(
        string name,
        IEnumerable<string> allowedFamilies)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidDataException(
                "Pose animation clip name is required.");
        if (allowedFamilies == null)
            throw new ArgumentNullException(nameof(allowedFamilies));

        string[] families = allowedFamilies
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.Ordinal)
            .OrderByDescending(x => x.Length)
            .ToArray();

        if (families.Contains(name, StringComparer.Ordinal))
            return new PoseAnimationClipIdentity(name, null);

        int separator = name.LastIndexOf('.');
        if (separator <= 0 || separator >= name.Length - 1)
            throw Invalid(name);

        string family = name[..separator];
        string variant = name[(separator + 1)..];
        if (!families.Contains(family, StringComparer.Ordinal))
            throw Invalid(name);

        return new PoseAnimationClipIdentity(
            family,
            RequireVariant(variant, name));
    }

    internal static string Format(
        string family,
        string? variant = null)
    {
        RequireFamily(family);
        if (string.IsNullOrWhiteSpace(variant))
            return family;
        return family + "." +
               RequireVariant(variant, family + "." + variant);
    }

    internal static IReadOnlyList<PoseFamilyCoverage> BuildCoverage(
        IEnumerable<string> clipNames,
        IEnumerable<string> allowedFamilies)
    {
        var coverage =
            new Dictionary<string, PoseFamilyCoverage>(
                StringComparer.Ordinal);

        foreach (string clipName in
                 clipNames.OrderBy(x => x, StringComparer.Ordinal))
        {
            PoseAnimationClipIdentity identity =
                Parse(clipName, allowedFamilies);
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

            if (identity.Variant == null)
                family.Base = true;
            else
                AddDistinct(family.Variants, identity.Variant);
        }

        foreach (PoseFamilyCoverage family in coverage.Values)
            family.Variants.Sort(VariantCompare);

        return coverage.Values
            .OrderBy(x => x.Family, StringComparer.Ordinal)
            .ToArray();
    }

    internal static bool IsCanonicalFamilyName(string family)
    {
        if (string.IsNullOrWhiteSpace(family))
            return false;

        string[] segments = family.Split('.');
        if (segments.Length == 0 ||
            segments.Any(segment =>
                segment.Length == 0 ||
                !char.IsUpper(segment[0]) ||
                segment.Any(ch => !char.IsLetterOrDigit(ch))))
        {
            return false;
        }

        return !TryParseVariant(segments[^1], out _);
    }

    private static void RequireFamily(string family)
    {
        if (!IsCanonicalFamilyName(family))
            throw new InvalidDataException(
                $"Invalid pose family '{family}'.");
    }

    private static InvalidDataException Invalid(string name) =>
        new(
            $"Pose animation clip '{name}' must match a declared pose family or <PoseFamily>.V<n>.");

    private static void AddDistinct(
        List<string> values,
        string value)
    {
        if (!values.Contains(value, StringComparer.Ordinal))
            values.Add(value);
    }

    private static int VariantCompare(
        string left,
        string right) =>
        VariantNumber(left).CompareTo(VariantNumber(right));

    private static int VariantNumber(string variant) =>
        int.Parse(
            variant.AsSpan(1),
            NumberStyles.None,
            CultureInfo.InvariantCulture);

    private static bool TryParseVariant(
        string variant,
        out int number)
    {
        number = 0;
        return variant.Length >= 2 &&
               variant[0] == 'V' &&
               int.TryParse(
                   variant.AsSpan(1),
                   NumberStyles.None,
                   CultureInfo.InvariantCulture,
                   out number) &&
               number > 0 &&
               string.Equals(
                   variant,
                   "V" +
                   number.ToString(CultureInfo.InvariantCulture),
                   StringComparison.Ordinal);
    }

    private static string RequireVariant(
        string variant,
        string clipName)
    {
        if (!TryParseVariant(variant, out _))
        {
            throw new InvalidDataException(
                $"Pose animation clip '{clipName}' variant must match canonical V<n> with n > 0.");
        }

        return variant;
    }
}
