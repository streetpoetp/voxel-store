namespace VoxelStore.Tool;

internal sealed class ModelPurposePolicy
{
    public int Version { get; set; }
    public Dictionary<string, ModelPurposeDomain> Domains { get; set; } =
        new(StringComparer.Ordinal);

    internal static ModelPurposePolicy Load(string root)
    {
        var policy = ContractYaml.Load<ModelPurposePolicy>(
            Path.Combine(root, "Store", "model-purpose.yaml"));
        policy.Validate();
        return policy;
    }

    internal void Validate()
    {
        if (Version != 1 || Domains.Count == 0)
            throw new InvalidDataException(
                "Model purpose policy must use version 1 with domains.");
        string[] required = { "combat", "city", "defense", "shared" };
        foreach (string id in required)
            if (!Domains.ContainsKey(id))
                throw new InvalidDataException(
                    $"Model purpose policy requires domain '{id}'.");

        foreach ((string domainId, ModelPurposeDomain domain) in Domains)
        {
            ValidateToken(domainId, "domain");
            if (domain == null || string.IsNullOrWhiteSpace(domain.Path))
                throw new InvalidDataException(
                    $"Model purpose domain '{domainId}' requires a path.");
            foreach ((string roleId, ModelPurposeRole role) in domain.Roles)
            {
                ValidateToken(roleId, "role");
                if (role == null || string.IsNullOrWhiteSpace(role.Path) ||
                    role.Morphologies.Count == 0)
                    throw new InvalidDataException(
                        $"Model purpose role '{domainId}/{roleId}' is incomplete.");
                foreach ((string morphology, string path) in role.Morphologies)
                {
                    ValidateToken(morphology, "morphology");
                    if (string.IsNullOrWhiteSpace(path))
                        throw new InvalidDataException(
                            $"Model purpose morphology '{domainId}/{roleId}/{morphology}' requires a path.");
                }
            }
        }
    }

    internal ModelPurposePath Resolve(AssetClassification classification)
    {
        string domainId = classification.Domain?.Trim() ?? string.Empty;
        string roleId = classification.Role?.Trim() ?? string.Empty;
        string morphology = classification.Morphology?.Trim() ?? string.Empty;
        if (!Domains.TryGetValue(domainId, out ModelPurposeDomain? domain))
            throw new InvalidDataException($"Unknown model purpose domain '{domainId}'.");
        if (!domain.Roles.TryGetValue(roleId, out ModelPurposeRole? role))
            throw new InvalidDataException(
                $"Unknown model purpose role '{domainId}/{roleId}'.");
        if (!role.Morphologies.TryGetValue(morphology, out string? morphologyPath))
            throw new InvalidDataException(
                $"Morphology '{morphology}' is not valid for model purpose '{domainId}/{roleId}'.");
        return new(domainId, roleId, morphology, domain.Path, role.Path, morphologyPath);
    }

    internal void ValidateClassification(AssetClassification classification) =>
        _ = Resolve(classification);

    private static void ValidateToken(string value, string label)
    {
        if (string.IsNullOrWhiteSpace(value) ||
            !System.Text.RegularExpressions.Regex.IsMatch(
                value, @"^[a-z][a-z0-9-]*$"))
            throw new InvalidDataException($"Invalid model purpose {label} '{value}'.");
    }
}

internal sealed class ModelPurposeDomain
{
    public string Path { get; set; } = string.Empty;
    public Dictionary<string, ModelPurposeRole> Roles { get; set; } =
        new(StringComparer.Ordinal);
}

internal sealed class ModelPurposeRole
{
    public string Path { get; set; } = string.Empty;
    public Dictionary<string, string> Morphologies { get; set; } =
        new(StringComparer.Ordinal);
}

internal sealed record ModelPurposePath(
    string Domain,
    string Role,
    string Morphology,
    string DomainPath,
    string RolePath,
    string MorphologyPath);

internal sealed class InterfaceProfilePolicy
{
    public int Version { get; set; }
    public Dictionary<string, InterfaceProfileDefinition> Profiles { get; set; } =
        new(StringComparer.Ordinal);

    internal static InterfaceProfilePolicy Load(string root)
    {
        var policy = ContractYaml.Load<InterfaceProfilePolicy>(
            Path.Combine(root, "Store", "interface-profiles.yaml"));
        policy.Validate();
        return policy;
    }

    internal void Validate()
    {
        if (Version != 1 || Profiles.Count == 0)
            throw new InvalidDataException(
                "Interface profile policy must use version 1 with profiles.");
        foreach ((string id, InterfaceProfileDefinition profile) in Profiles)
        {
            if (profile == null || string.IsNullOrWhiteSpace(id) ||
                string.IsNullOrWhiteSpace(profile.Domain) ||
                string.IsNullOrWhiteSpace(profile.Role) ||
                string.IsNullOrWhiteSpace(profile.Morphology))
                throw new InvalidDataException($"Invalid interface profile '{id}'.");
            if (profile.RequiredSourceFrames.Any(string.IsNullOrWhiteSpace) ||
                profile.RequiredSourceFrames.Distinct(StringComparer.Ordinal).Count() !=
                    profile.RequiredSourceFrames.Count)
                throw new InvalidDataException(
                    $"Interface profile '{id}' source frames must be unique and non-empty.");
        }
    }

    internal InterfaceProfileDefinition Resolve(AssetManifest manifest)
    {
        string profileId = manifest.Interfaces?.Profile?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(profileId))
            throw new InvalidDataException(
                $"Model '{manifest.Id}' does not declare interface.profile.");
        if (!Profiles.TryGetValue(profileId, out InterfaceProfileDefinition? profile))
            throw new InvalidDataException($"Unknown interface profile '{profileId}'.");
        AssetClassification c = manifest.Classification
            ?? throw new InvalidDataException($"Model '{manifest.Id}' requires classification.");
        if (!string.Equals(profile.Domain, c.Domain, StringComparison.Ordinal) ||
            !string.Equals(profile.Role, c.Role, StringComparison.Ordinal) ||
            !string.Equals(profile.Morphology, c.Morphology, StringComparison.Ordinal))
            throw new InvalidDataException(
                $"Interface profile '{profileId}' is incompatible with '{c.Domain}/{c.Role}/{c.Morphology}'.");
        return profile;
    }

    internal void ValidateDeclaration(AssetManifest manifest)
    {
        if (string.IsNullOrWhiteSpace(manifest.Interfaces?.Profile))
            return;
        InterfaceProfileDefinition profile = Resolve(manifest);
        AssetInterfaces interfaces = manifest.Interfaces!;
        foreach (InterfaceRequirement required in profile.RequiredSockets)
            if (!interfaces.Sockets.Any(x => required.Matches(x)))
                throw new InvalidDataException(
                    $"Interface profile '{interfaces.Profile}' requires socket '{required.Capability}/{required.Side}/{required.Frame}'.");
        foreach (InterfaceRequirement required in profile.RequiredAnchors)
            if (!interfaces.Anchors.Any(x => required.Matches(x)))
                throw new InvalidDataException(
                    $"Interface profile '{interfaces.Profile}' requires anchor '{required.Capability}/{required.Side}/{required.Frame}'.");
    }

    internal void ValidateCompiledFrames(
        AssetManifest manifest, Hero.Voxel.Tool.VoxelCompilation compilation)
    {
        if (string.IsNullOrWhiteSpace(manifest.Interfaces?.Profile))
            return;
        InterfaceProfileDefinition profile = Resolve(manifest);
        HashSet<string> frames = compilation.Sockets
            .Select(x => x.Name).ToHashSet(StringComparer.Ordinal);
        foreach (string required in profile.RequiredSourceFrames)
            if (!frames.Contains(required))
                throw new InvalidDataException(
                    $"Interface profile '{manifest.Interfaces!.Profile}' requires compiled frame '{required}'.");
    }
}

internal sealed class InterfaceProfileDefinition
{
    public string Domain { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Morphology { get; set; } = string.Empty;
    public List<InterfaceRequirement> RequiredSockets { get; set; } = new();
    public List<InterfaceRequirement> RequiredAnchors { get; set; } = new();
    public List<string> RequiredSourceFrames { get; set; } = new();
}

internal sealed class InterfaceRequirement
{
    public string Capability { get; set; } = string.Empty;
    public string Side { get; set; } = "Any";
    public string Frame { get; set; } = string.Empty;

    internal bool Matches(AssetInterface actual) =>
        string.Equals(Capability, actual.Capability, StringComparison.Ordinal) &&
        string.Equals(Side, actual.Side, StringComparison.Ordinal) &&
        string.Equals(Frame, actual.Frame, StringComparison.Ordinal);
}
