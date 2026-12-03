namespace VoxelStore.Tool;

internal sealed class PoseProfilePolicyEditor
{
    private readonly string root;

    internal PoseProfilePolicyEditor(string root)
    {
        this.root = root;
    }

    internal PoseProfileMutationResult ExtendForm(
        string profileId,
        string form,
        IEnumerable<AssetManifest> existingAssets,
        bool write)
    {
        if (string.IsNullOrWhiteSpace(form))
            throw new InvalidDataException("Equipment profile form is required.");

        PoseProfilePolicy policy = CloneCurrent();
        if (!policy.Profiles.TryGetValue(profileId, out PoseProfileDefinition? profile))
            throw new InvalidDataException($"Unknown pose profile '{profileId}'.");
        if (profile.Kind != "model" || profile.Role != "equipment")
            throw new InvalidDataException(
                $"Pose profile '{profileId}' is not an equipment-role model and cannot extend forms.");

        string normalizedForm = form.Trim();
        if (profile.Forms.Contains(normalizedForm, StringComparer.Ordinal))
            throw new InvalidDataException(
                $"Pose profile '{profileId}' already covers form '{normalizedForm}'.");

        profile.Forms.Add(normalizedForm);
        profile.Forms.Sort(StringComparer.Ordinal);
        ValidateCandidate(policy, existingAssets);
        if (write)
            WriteAtomic(policy);

        return new(
            "extend-form",
            profileId,
            true,
            write,
            profile.Forms.ToArray(),
            profile.Required.ToArray(),
            profile.Optional.ToArray(),
            "develop-pose-candidate");
    }

    internal PoseProfileMutationResult CreateProfile(
        PoseProfileCreateRequest request,
        IEnumerable<AssetManifest> existingAssets,
        bool write)
    {
        if (request == null)
            throw new InvalidDataException("Pose profile creation request is required.");

        string profileId = request.Profile?.Trim() ?? string.Empty;
        string kind = request.Kind?.Trim() ?? string.Empty;
        PoseProfileResolver.ValidateProfileId(profileId, kind);
        string domain = request.Domain?.Trim() ?? string.Empty;
        string role = request.Role?.Trim() ?? string.Empty;
        string[] morphologies = Normalize(request.Morphologies);
        if (string.IsNullOrWhiteSpace(domain) ||
            string.IsNullOrWhiteSpace(role) ||
            morphologies.Length == 0)
            throw new InvalidDataException(
                "Pose profile creation requires domain, role, and morphology applicability.");

        PoseProfilePolicy policy = CloneCurrent();
        if (policy.Profiles.ContainsKey(profileId))
            throw new InvalidDataException(
                $"Pose profile '{profileId}' already exists.");

        string[] forms = Normalize(request.Forms);
        string[] required = Normalize(request.Required);
        string[] optional = Normalize(request.Optional);

        if (required.Length == 0)
            throw new InvalidDataException(
                "Pose profile requires at least one required family.");
        if (required.Intersect(optional, StringComparer.Ordinal).Any())
            throw new InvalidDataException(
                "Required and optional pose families must not overlap.");

        string[] unknown = required.Concat(optional)
            .Where(family => !policy.Families.ContainsKey(family))
            .Distinct(StringComparer.Ordinal)
            .OrderBy(family => family, StringComparer.Ordinal)
            .ToArray();
        if (unknown.Length != 0)
            throw new InvalidDataException(
                $"New global pose family required: {string.Join(", ", unknown)}.");

        if (role == "equipment" && forms.Length == 0)
            throw new InvalidDataException(
                "Equipment-role pose profiles require at least one form.");
        if (string.IsNullOrWhiteSpace(request.Brief))
            throw new InvalidDataException("Pose profile brief is required.");

        policy.Profiles.Add(
            profileId,
            new PoseProfileDefinition
            {
                Kind = kind,
                Domain = domain,
                Role = role,
                Morphologies = morphologies.ToList(),
                Forms = forms.ToList(),
                Required = required.ToList(),
                Optional = optional.ToList(),
                Brief = request.Brief.Trim()
            });

        ValidateCandidate(policy, existingAssets);
        if (write)
            WriteAtomic(policy);

        PoseProfileDefinition created = policy.Profiles[profileId];
        return new(
            "create-profile",
            profileId,
            true,
            write,
            created.Forms.ToArray(),
            created.Required.ToArray(),
            created.Optional.ToArray(),
            "develop-pose-candidate");
    }

    private PoseProfilePolicy CloneCurrent()
    {
        PoseProfilePolicy current = PoseProfilePolicy.Load(root);
        return ContractYaml.Parse<PoseProfilePolicy>(
            ContractYaml.Serialize(current));
    }

    private void ValidateCandidate(
        PoseProfilePolicy policy,
        IEnumerable<AssetManifest> existingAssets)
    {
        policy.Validate();
        _ = PoseLibrary.Load(root, policy);
        foreach (AssetManifest asset in existingAssets)
            if (!string.IsNullOrWhiteSpace(asset.PoseProfile))
                _ = policy.Resolve(asset);
    }

    private void WriteAtomic(PoseProfilePolicy policy)
    {
        string path = Path.Combine(root, "Store", "pose-profiles.yaml");
        string original = File.ReadAllText(path);
        string candidate = ContractYaml.Serialize(policy);
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temp, candidate);
            PoseProfilePolicy reloaded =
                ContractYaml.Load<PoseProfilePolicy>(temp);
            reloaded.Validate();

            if (File.ReadAllText(path) != original)
                throw new InvalidDataException(
                    "Pose profile policy changed during mutation.");

            File.Move(temp, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
    }

    private static string[] Normalize(IEnumerable<string>? values) =>
        (values ?? Array.Empty<string>())
        .Where(value => !string.IsNullOrWhiteSpace(value))
        .Select(value => value.Trim())
        .Distinct(StringComparer.Ordinal)
        .OrderBy(value => value, StringComparer.Ordinal)
        .ToArray();
}
