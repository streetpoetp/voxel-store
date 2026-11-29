namespace VoxelStore.Tool;

internal sealed class AnimationProfilePolicyEditor
{
    private readonly string root;

    internal AnimationProfilePolicyEditor(string root)
    {
        this.root = root;
    }

    internal AnimationProfileMutationResult ExtendForm(
        string profileId,
        string form,
        IEnumerable<AssetManifest> existingAssets,
        bool write)
    {
        if (string.IsNullOrWhiteSpace(form))
            throw new InvalidDataException("Equipment profile form is required.");

        AnimationProfilePolicy policy = CloneCurrent();
        if (!policy.Profiles.TryGetValue(profileId, out AnimationProfileDefinition? profile))
            throw new InvalidDataException($"Unknown animation profile '{profileId}'.");
        if (profile.Kind != "equipment")
            throw new InvalidDataException(
                $"Animation profile '{profileId}' is not equipment and cannot extend forms.");

        string normalizedForm = form.Trim();
        if (profile.Forms.Contains(normalizedForm, StringComparer.Ordinal))
            throw new InvalidDataException(
                $"Animation profile '{profileId}' already covers form '{normalizedForm}'.");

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
            "develop-template-candidate");
    }

    internal AnimationProfileMutationResult CreateProfile(
        AnimationProfileCreateRequest request,
        IEnumerable<AssetManifest> existingAssets,
        bool write)
    {
        if (request == null)
            throw new InvalidDataException("Animation profile creation request is required.");

        string profileId = request.Profile?.Trim() ?? string.Empty;
        string kind = request.Kind?.Trim() ?? string.Empty;
        AnimationProfileResolver.ValidateProfileId(profileId, kind);

        AnimationProfilePolicy policy = CloneCurrent();
        if (policy.Profiles.ContainsKey(profileId))
            throw new InvalidDataException(
                $"Animation profile '{profileId}' already exists.");

        string[] forms = Normalize(request.Forms);
        string[] required = Normalize(request.Required);
        string[] optional = Normalize(request.Optional);

        if (required.Length == 0)
            throw new InvalidDataException(
                "Animation profile requires at least one required family.");
        if (required.Intersect(optional, StringComparer.Ordinal).Any())
            throw new InvalidDataException(
                "Required and optional animation families must not overlap.");

        string[] unknown = required.Concat(optional)
            .Where(family => !policy.Families.ContainsKey(family))
            .Distinct(StringComparer.Ordinal)
            .OrderBy(family => family, StringComparer.Ordinal)
            .ToArray();
        if (unknown.Length != 0)
            throw new InvalidDataException(
                $"New global animation family required: {string.Join(", ", unknown)}.");

        if (kind == "avatar" && forms.Length != 0)
            throw new InvalidDataException(
                "Avatar animation profiles cannot declare forms.");
        if (kind == "equipment" && forms.Length == 0)
            throw new InvalidDataException(
                "Equipment animation profiles require at least one form.");
        if (string.IsNullOrWhiteSpace(request.Brief))
            throw new InvalidDataException("Animation profile brief is required.");

        policy.Profiles.Add(
            profileId,
            new AnimationProfileDefinition
            {
                Kind = kind,
                Forms = forms.ToList(),
                Required = required.ToList(),
                Optional = optional.ToList(),
                Brief = request.Brief.Trim()
            });

        ValidateCandidate(policy, existingAssets);
        if (write)
            WriteAtomic(policy);

        AnimationProfileDefinition created = policy.Profiles[profileId];
        return new(
            "create-profile",
            profileId,
            true,
            write,
            created.Forms.ToArray(),
            created.Required.ToArray(),
            created.Optional.ToArray(),
            "develop-template-candidate");
    }

    private AnimationProfilePolicy CloneCurrent()
    {
        AnimationProfilePolicy current = AnimationProfilePolicy.Load(root);
        return ContractYaml.Parse<AnimationProfilePolicy>(
            ContractYaml.Serialize(current));
    }

    private void ValidateCandidate(
        AnimationProfilePolicy policy,
        IEnumerable<AssetManifest> existingAssets)
    {
        policy.Validate();
        _ = AnimationTemplateLibrary.Load(root, policy);
        foreach (AssetManifest asset in existingAssets)
            _ = policy.Resolve(asset);
    }

    private void WriteAtomic(AnimationProfilePolicy policy)
    {
        string path = Path.Combine(root, "Store", "animation-profiles.yaml");
        string original = File.ReadAllText(path);
        string candidate = ContractYaml.Serialize(policy);
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temp, candidate);
            AnimationProfilePolicy reloaded =
                ContractYaml.Load<AnimationProfilePolicy>(temp);
            reloaded.Validate();

            if (File.ReadAllText(path) != original)
                throw new InvalidDataException(
                    "Animation profile policy changed during mutation.");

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
