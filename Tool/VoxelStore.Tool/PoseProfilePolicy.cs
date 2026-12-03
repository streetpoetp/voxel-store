namespace VoxelStore.Tool;

/// <summary>Store-owned visual pose policy; never a runtime controller.</summary>
internal sealed class PoseProfilePolicy
{
    public int Version { get; set; }
    public Dictionary<string, PoseFamilyPolicy> Families { get; set; } = new(StringComparer.Ordinal);
    public Dictionary<string, PoseProfileDefinition> Profiles { get; set; } = new(StringComparer.Ordinal);

    internal static PoseProfilePolicy Load(string root)
    {
        var policy = ContractYaml.Load<PoseProfilePolicy>(
            Path.Combine(root, "Store", "pose-profiles.yaml"));
        policy.Validate();
        return policy;
    }

    internal void Validate()
    {
        if (Version != 1 || Families.Count == 0 || Profiles.Count == 0)
            throw new InvalidDataException(
                "Pose profile policy must use version 1 with nonempty families and profiles.");

        foreach (var (name, family) in Families)
        {
            if (!PoseTakeName.IsCanonicalFamilyName(name) ||
                family == null ||
                family.Loop == null)
            {
                throw new InvalidDataException(
                    $"Invalid pose family policy '{name}': canonical pose-family name and explicit loop rule required.");
            }
        }

        foreach (var (id, profile) in Profiles)
        {
            if (profile == null ||
                profile.Kind != "model" ||
                !System.Text.RegularExpressions.Regex.IsMatch(
                    id,
                    @"^[a-z]+\.[a-z][a-z0-9-]*$") ||
                string.IsNullOrWhiteSpace(profile.Domain) ||
                string.IsNullOrWhiteSpace(profile.Role) ||
                profile.Morphologies.Count == 0 ||
                string.IsNullOrWhiteSpace(profile.Brief))
            {
                throw new InvalidDataException(
                    $"Invalid pose profile '{id}'.");
            }

            if (profile.Forms.Any(string.IsNullOrWhiteSpace) ||
                profile.Forms.Distinct(StringComparer.Ordinal).Count() !=
                    profile.Forms.Count ||
                profile.Morphologies.Any(string.IsNullOrWhiteSpace) ||
                profile.Morphologies.Distinct(StringComparer.Ordinal).Count() !=
                    profile.Morphologies.Count)
            {
                throw new InvalidDataException(
                    $"Invalid pose profile forms for '{id}'.");
            }

            string[] families =
                profile.Required.Concat(profile.Optional).ToArray();
            if (profile.Required.Count == 0 ||
                families.Any(family => !Families.ContainsKey(family)) ||
                families.Distinct(StringComparer.Ordinal).Count() !=
                families.Length)
            {
                throw new InvalidDataException(
                    $"Invalid pose profile families for '{id}'.");
            }
        }
    }

    internal PoseProfileDefinition Resolve(AssetManifest asset)
    {
        if (string.IsNullOrWhiteSpace(asset.PoseProfile))
            throw new InvalidDataException(
                $"Asset '{asset.Id}' requires an explicit poseProfile.");
        if (!Profiles.TryGetValue(
                asset.PoseProfile,
                out var profile))
        {
            throw new InvalidDataException(
                $"Unknown pose profile '{asset.PoseProfile}' for '{asset.Id}'.");
        }

        string? assetForm = asset.Kind == "model"
            ? asset.Classification?.Form
            : asset.Form;
        AssetClassification classification = asset.Classification
            ?? throw new InvalidDataException(
                $"Asset '{asset.Id}' requires classification for pose-profile resolution.");
        if (!string.Equals(profile.Kind, asset.Kind, StringComparison.Ordinal) ||
            !string.Equals(profile.Domain, classification.Domain, StringComparison.Ordinal) ||
            !string.Equals(profile.Role, classification.Role, StringComparison.Ordinal) ||
            !profile.Morphologies.Contains(
                classification.Morphology,
                StringComparer.Ordinal) ||
            (profile.Forms.Count != 0 &&
             !profile.Forms.Contains(
                  assetForm ?? "",
                  StringComparer.Ordinal)))
        {
            throw new InvalidDataException(
                $"Pose profile '{asset.PoseProfile}' is incompatible with " +
                $"'{asset.Kind}/{classification.Domain}/{classification.Role}/{classification.Morphology}/{assetForm}'.");
        }

        return profile;
    }

    internal bool LoopFor(string family) =>
        Families.TryGetValue(family, out var policy) &&
        policy.Loop.HasValue
            ? policy.Loop.Value
            : throw new InvalidDataException(
                $"Unknown pose family '{family}'.");

    internal string AuthoritySha256(AssetManifest asset)
    {
        PoseProfileDefinition profile = Resolve(asset);
        var builder = new System.Text.StringBuilder();
        builder.Append("profile=")
            .Append(asset.PoseProfile)
            .Append('\n');
        builder.Append("kind=")
            .Append(profile.Kind)
            .Append('\n');
        builder.Append("domain=").Append(profile.Domain).Append('\n');
        builder.Append("role=").Append(profile.Role).Append('\n');
        foreach (string morphology in profile.Morphologies)
            builder.Append("morphology=").Append(morphology).Append('\n');
        foreach (string form in profile.Forms)
            builder.Append("form=").Append(form).Append('\n');
        foreach (string family in profile.Required)
        {
            builder.Append("required=")
                .Append(family)
                .Append("|loop=")
                .Append(LoopFor(family) ? "true" : "false")
                .Append('\n');
        }
        foreach (string family in profile.Optional)
        {
            builder.Append("optional=")
                .Append(family)
                .Append("|loop=")
                .Append(LoopFor(family) ? "true" : "false")
                .Append('\n');
        }
        byte[] bytes =
            System.Text.Encoding.UTF8.GetBytes(
                builder.ToString());
        return Convert.ToHexString(
                System.Security.Cryptography.SHA256.HashData(
                    bytes))
            .ToLowerInvariant();
    }
}

internal sealed class PoseFamilyPolicy
{
    public bool? Loop { get; set; }
}

internal sealed class PoseProfileDefinition
{
    public string Kind { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public List<string> Morphologies { get; set; } = new();
    public List<string> Forms { get; set; } = new();
    public List<string> Required { get; set; } = new();
    public List<string> Optional { get; set; } = new();
    public string Brief { get; set; } = string.Empty;

    internal bool Allows(string family) =>
        Required.Contains(family, StringComparer.Ordinal) ||
        Optional.Contains(family, StringComparer.Ordinal);
}
