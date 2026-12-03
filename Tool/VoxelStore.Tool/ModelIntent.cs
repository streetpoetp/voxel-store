namespace VoxelStore.Tool;

public sealed class ModelIntentRequest
{
    public string ModelName { get; set; } = string.Empty;
    public string Domain { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Morphology { get; set; } = string.Empty;
    public List<string> Traits { get; set; } = new();
    public string? Form { get; set; }
    public string StyleFamily { get; set; } = string.Empty;
    public string StyleProfile { get; set; } = string.Empty;
    public string? InterfaceProfile { get; set; }
    public string Presentation { get; set; } = string.Empty;
    public string? PoseProfile { get; set; }
    public List<string> RequiredPoseFamilies { get; set; } = new();
    public List<string> OptionalPoseFamilies { get; set; } = new();
    public string? ProposedPoseProfile { get; set; }
    public string? TargetCollection { get; set; }
    public string? TargetRequirement { get; set; }
}

public sealed class ModelIntentResolution
{
    public string? ModelName { get; init; }
    public string? ModelKey { get; init; }
    public string? Id { get; init; }
    public string? UnitRef { get; init; }
    public string? CanonicalPath { get; init; }
    public string? Domain { get; init; }
    public string? Role { get; init; }
    public string? Morphology { get; init; }
    public IReadOnlyList<string> Traits { get; init; } = Array.Empty<string>();
    public string? Form { get; init; }
    public string? StyleFamily { get; init; }
    public string? StyleProfile { get; init; }
    public string? InterfaceProfile { get; init; }
    public string? Presentation { get; init; }
    public string? PoseProfile { get; init; }
    public PoseProfileResolution? PoseResolution { get; init; }
    public string? TargetCollection { get; init; }
    public string? TargetRequirement { get; init; }
    public bool? TargetCoverageMatch { get; init; }
    public IReadOnlyList<string> MissingIntent { get; init; } = Array.Empty<string>();
    public IReadOnlyList<string> Conflicts { get; init; } = Array.Empty<string>();
    public bool ReadyForProductTarget { get; init; }
}

internal sealed class ModelIntentResolver
{
    private readonly StoreEngine engine;

    internal ModelIntentResolver(StoreEngine engine)
    {
        this.engine = engine;
    }

    internal ModelIntentResolution Resolve(ModelIntentRequest? request)
    {
        request ??= new ModelIntentRequest();
        string modelName = request.ModelName?.Trim() ?? string.Empty;
        string domain = request.Domain?.Trim() ?? string.Empty;
        string role = request.Role?.Trim() ?? string.Empty;
        string morphology = request.Morphology?.Trim() ?? string.Empty;
        string? form = NormalizeOptional(request.Form);
        string styleFamily = request.StyleFamily?.Trim() ?? string.Empty;
        string styleProfile = request.StyleProfile?.Trim() ?? string.Empty;
        string? interfaceProfile = NormalizeOptional(request.InterfaceProfile);
        string presentation = request.Presentation?.Trim() ?? string.Empty;
        string? poseProfile = NormalizeOptional(request.PoseProfile);
        string? proposedPoseProfile = NormalizeOptional(request.ProposedPoseProfile);
        string? targetCollection = NormalizeOptional(request.TargetCollection);
        string? targetRequirement = NormalizeOptional(request.TargetRequirement);
        string[] traits = Normalize(request.Traits);
        string[] required = Normalize(request.RequiredPoseFamilies);
        string[] optional = Normalize(request.OptionalPoseFamilies);
        var missing = new List<string>();
        var conflicts = new List<string>();

        if (modelName.Length == 0)
            missing.Add("modelName");
        if (domain.Length == 0)
            missing.Add("domain");
        if (role.Length == 0)
            missing.Add("role");
        if (morphology.Length == 0)
            missing.Add("morphology");
        if (styleFamily.Length == 0)
            missing.Add("styleFamily");
        if (styleProfile.Length == 0)
            missing.Add("styleProfile");
        if (presentation.Length == 0)
            missing.Add("presentation");
        if (targetCollection != null && targetRequirement == null)
            missing.Add("targetRequirement");
        if (targetRequirement != null && targetCollection == null)
            missing.Add("targetCollection");
        if (request.Traits.Any(string.IsNullOrWhiteSpace) ||
            request.Traits.Count != traits.Length)
        {
            conflicts.Add("traits must be non-empty and unique");
        }

        string? modelKey = null;
        string? id = null;
        string? unitRef = null;
        string? canonicalPath = null;
        AssetManifest? manifest = null;
        ModelPurposePath? purposePath = null;

        if (modelName.Length != 0)
        {
            Try(
                () =>
                {
                    modelKey = StoreEngine.CanonicalModelKey(modelName);
                    id = "model." + modelKey;
                    unitRef = "voxel-store/model/" + modelKey;
                },
                conflicts);
        }

        if (domain.Length != 0 && role.Length != 0 && morphology.Length != 0)
        {
            Try(
                () =>
                {
                    purposePath = ModelPurposePolicy.Load(engine.Root).Resolve(
                        new AssetClassification
                        {
                            Domain = domain,
                            Role = role,
                            Morphology = morphology,
                            Form = form,
                            Traits = traits.ToList()
                        });
                    if (modelName.Length != 0)
                    {
                        canonicalPath = string.Join(
                            '/',
                            "Assets",
                            "Models",
                            purposePath.DomainPath,
                            purposePath.RolePath,
                            purposePath.MorphologyPath,
                            modelName);
                    }
                },
                conflicts);
        }

        if (missing.Count == 0 &&
            conflicts.Count == 0 &&
            id != null &&
            unitRef != null)
        {
            manifest = new AssetManifest
            {
                Version = 5,
                Id = id,
                Kind = "model",
                UnitRef = unitRef,
                PoseProfile = poseProfile,
                Classification = new AssetClassification
                {
                    Domain = domain,
                    Role = role,
                    Morphology = morphology,
                    Form = form,
                    Traits = traits.ToList()
                },
                Interfaces = new AssetInterfaces
                {
                    Profile = interfaceProfile
                },
                Style = new AssetStyle
                {
                    Family = styleFamily,
                    Profile = styleProfile
                }
            };

            Try(
                () => _ = engine.ResolveReferenceStyle(styleFamily, manifest),
                conflicts);

            if (interfaceProfile != null)
            {
                Try(
                    () => _ = InterfaceProfilePolicy.Load(engine.Root)
                        .Resolve(manifest),
                    conflicts);
            }
        }

        bool? targetCoverageMatch = null;
        if (missing.Count == 0 &&
            conflicts.Count == 0 &&
            manifest != null &&
            targetCollection != null &&
            targetRequirement != null)
        {
            Try(
                () =>
                {
                    targetCoverageMatch =
                        engine.MatchesCollectionRequirement(
                            targetCollection,
                            targetRequirement,
                            manifest);
                    if (targetCoverageMatch == false)
                    {
                        throw new InvalidDataException(
                            $"Model Intent does not satisfy Collection requirement '{targetCollection}/{targetRequirement}'.");
                    }
                },
                conflicts);
        }

        PoseProfileResolution? poseResolution = null;
        if (missing.Count == 0 && conflicts.Count == 0 && manifest != null)
        {
            if (presentation == "static")
            {
                if (poseProfile != null ||
                    proposedPoseProfile != null ||
                    required.Length != 0 ||
                    optional.Length != 0)
                {
                    conflicts.Add(
                        "static presentation cannot declare pose profile or pose families");
                }
            }
            else if (presentation == "pose")
            {
                PoseProfilePolicy policy = PoseProfilePolicy.Load(engine.Root);
                var resolver = new PoseProfileResolver(policy);
                if (poseProfile != null)
                {
                    PoseProfileDefinition? selected = null;
                    Try(
                        () => selected = policy.Resolve(manifest),
                        conflicts);
                    if (selected != null && conflicts.Count == 0)
                    {
                        var poseIntent = PoseIntent(
                            id!,
                            domain,
                            role,
                            morphology,
                            form,
                            required.Length == 0 ? selected.Required : required,
                            optional.Length == 0 ? selected.Optional : optional,
                            proposedPoseProfile);
                        Try(
                            () => poseResolution =
                                resolver.Resolve(poseIntent, "reuse", poseProfile),
                            conflicts);
                    }
                }
                else
                {
                    var poseIntent = PoseIntent(
                        id!,
                        domain,
                        role,
                        morphology,
                        form,
                        required,
                        optional,
                        proposedPoseProfile);
                    Try(
                        () => poseResolution = resolver.Analyze(poseIntent),
                        conflicts);
                    if (poseResolution != null)
                    {
                        foreach (string value in poseResolution.MissingIntent)
                            if (!missing.Contains(value, StringComparer.Ordinal))
                                missing.Add(value);
                    }
                }
            }
            else
            {
                conflicts.Add(
                    $"presentation must be 'static' or 'pose', actual '{presentation}'");
            }
        }

        bool poseReady = presentation switch
        {
            "static" => true,
            "pose" => poseResolution?.SourceReady == true,
            _ => false
        };
        bool ready =
            missing.Count == 0 &&
            conflicts.Count == 0 &&
            manifest != null &&
            purposePath != null &&
            canonicalPath != null &&
            poseReady;

        return new ModelIntentResolution
        {
            ModelName = modelName.Length == 0 ? null : modelName,
            ModelKey = modelKey,
            Id = id,
            UnitRef = unitRef,
            CanonicalPath = canonicalPath,
            Domain = domain.Length == 0 ? null : domain,
            Role = role.Length == 0 ? null : role,
            Morphology = morphology.Length == 0 ? null : morphology,
            Traits = traits,
            Form = form,
            StyleFamily = styleFamily.Length == 0 ? null : styleFamily,
            StyleProfile = styleProfile.Length == 0 ? null : styleProfile,
            InterfaceProfile = interfaceProfile,
            Presentation = presentation.Length == 0 ? null : presentation,
            PoseProfile = poseProfile,
            PoseResolution = poseResolution,
            TargetCollection = targetCollection,
            TargetRequirement = targetRequirement,
            TargetCoverageMatch = targetCoverageMatch,
            MissingIntent = missing,
            Conflicts = conflicts,
            ReadyForProductTarget = ready
        };
    }

    private static PoseProfileIntent PoseIntent(
        string assetId,
        string domain,
        string role,
        string morphology,
        string? form,
        IEnumerable<string> required,
        IEnumerable<string> optional,
        string? proposed) =>
        new()
        {
            AssetId = assetId,
            Kind = "model",
            Domain = domain,
            Role = role,
            Morphology = morphology,
            Form = form,
            Required = required.ToList(),
            Optional = optional.ToList(),
            ProposedProfile = proposed
        };

    private static string[] Normalize(IEnumerable<string>? values) =>
        (values ?? Array.Empty<string>())
        .Where(value => !string.IsNullOrWhiteSpace(value))
        .Select(value => value.Trim())
        .Distinct(StringComparer.Ordinal)
        .OrderBy(value => value, StringComparer.Ordinal)
        .ToArray();

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void Try(Action action, List<string> conflicts)
    {
        try
        {
            action();
        }
        catch (InvalidDataException ex)
        {
            conflicts.Add(ex.Message);
        }
    }
}
