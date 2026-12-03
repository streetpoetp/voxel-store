using System.Buffers.Binary;
using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Hero.Voxel.Tool;

namespace VoxelStore.Tool;

public sealed record AssetRecord(
    AssetManifest Manifest,
    string ManifestPath,
    string RootDirectory,
    string SourceBase,
    string PalettePath,
    string ReferenceDirectory,
    string ProofDirectory)
{
    public string ModelName => Path.GetFileName(RootDirectory);
    public string GeneratedBase =>
        Path.Combine(RootDirectory, "Generated", ModelName);
    public string GeneratedVoxPath => GeneratedBase + ".vox";
    public string GeneratedAnimationPath =>
        GeneratedBase + ".animation.yaml";
}

public sealed record GateResult(string Id, bool Passed, string Message, string? Evidence = null);
public sealed record CoverageGap(
    string Id,
    string Kind,
    string? Form,
    bool Required,
    int MatchedCount = 0,
    int Minimum = 1,
    int Deficit = 1,
    ModelSelector? Selector = null,
    IReadOnlyList<string>? MatchedIds = null);
public sealed record CoverageStatus(
    string Id,
    string Kind,
    string? Form,
    bool Required,
    int MatchedCount,
    int Minimum,
    int Deficit,
    ModelSelector? Selector,
    IReadOnlyList<string> MatchedIds);
public sealed record MaintenanceJob(
    string Priority,
    string Kind,
    string Target,
    string Reason,
    string? WorkflowState = null);
public sealed record CompatibilityResult(
    string Avatar,
    string Equipment,
    string Capability,
    string Socket,
    string Side,
    string Motion,
    float Phase,
    bool Passed,
    string Detail,
    string Evidence);

internal sealed record CompatibilityPoseEvaluation(
    Matrix4x4 BodySocket,
    Matrix4x4 AttachmentReference,
    Matrix4x4 EvaluatedMount,
    float ReferenceError,
    float AnimatedMountDrift,
    bool Passed,
    string Detail);

public sealed record PngInfo(int Width, int Height);
public sealed record ReferenceStyleAuthority(
    string Id,
    string Kind,
    string ManifestPath,
    IReadOnlyList<string> CommonReferencePaths,
    IReadOnlyList<string> KindReferencePaths,
    IReadOnlyList<string> Traits);
public sealed record AssetPartReferenceProjection(
    string RootPartName,
    string PartAnchor,
    string TargetSocket);
public sealed record AssetInterfaceProjection(
    string Capability,
    string Side,
    string Frame,
    IReadOnlyList<AssetPartReferenceProjection>? PartReferences = null);

public sealed class AssetHealth
{
    public required string Id { get; init; }
    public required string Kind { get; init; }
    public required string UnitRef { get; init; }
    public string? Form { get; init; }
    public string? Morphology { get; init; }
    public List<string> Traits { get; } = new();
    public string Presentation { get; set; } = "pose-authored";
    public List<AssetInterfaceProjection> ParentSockets { get; } = new();
    public List<AssetInterfaceProjection> ChildAnchors { get; } = new();
    public List<string> SocketFrames { get; } = new();
    public string? AttachmentCapability { get; set; }
    public string? AttachmentSide { get; set; }
    public string? AttachmentAnchor { get; set; }
    public List<string> SlotInstances { get; } = new();
    public Dictionary<string, int> SlotCounts { get; } = new(StringComparer.Ordinal);
    public List<PoseFamilyCoverage> PoseCoverage { get; } = new();
    public string? PoseProfile { get; set; }
    public bool PoseCoverageComplete { get; set; }
    public List<string> RequiredPoses { get; } = new();
    public List<string> MissingPoses { get; } = new();
    public List<string> InvalidPoses { get; } = new();
    public List<string> DuplicatePoseTakes { get; } = new();
    public bool BasePublished { get; set; }
    public bool Published { get; set; }
    public string? FailedGate { get; set; }
    public List<GateResult> Gates { get; } = new();
}

public sealed class StoreSnapshot
{
    public string Store { get; set; } = string.Empty;
    public string Collection { get; set; } = string.Empty;
    public List<AssetHealth> Assets { get; set; } = new();
    public List<CoverageStatus> Coverage { get; set; } = new();
    public List<CoverageGap> CoverageGaps { get; set; } = new();
    public List<CompatibilityResult> Compatibility { get; set; } = new();
    public MaintenanceJob? NextJob { get; set; }
    public bool Healthy => Assets.All(x => x.Published) && CoverageGaps.All(x => !x.Required);
}
public sealed class AssetStatusSnapshot
{
    public string Store { get; set; } = string.Empty;
    public string SelectedCollection { get; set; } = string.Empty;
    public string EvaluatedCollection { get; set; } = string.Empty;
    public required AssetHealth Asset { get; init; }
    public List<CompatibilityResult> Compatibility { get; set; } = new();
    public List<string> EvaluatedAssetIds { get; set; } = new();
    public List<string> CoverageRequirementIds { get; set; } = new();
}
public sealed record ConsumerExportResult(
    string AssetId,
    string UnitRef,
    string ModelName,
    string VoxPath,
    string? AnimationPath,
    string UnitRefPath);
public sealed record PreviewPlanPose(string Name, bool Loop);
public sealed record PreviewPlanPoseFamily(
    string Family,
    bool Loop,
    IReadOnlyList<string> Takes,
    IReadOnlyList<float> Phases,
    IReadOnlyList<string> Views);
public sealed record PreviewPlanUnit(
    string Id,
    string Kind,
    string UnitRef,
    string SourceBase,
    string Palette,
    string GeneratedVox,
    string? GeneratedAnimation,
    string? PoseProfile,
    IReadOnlyList<PreviewPlanPose> RequiredPoses,
    IReadOnlyList<PreviewPlanPoseFamily> Comparisons,
    bool Candidate,
    string Presentation = "pose-authored",
    string? Morphology = null,
    string? Form = null,
    IReadOnlyList<string>? Traits = null,
    IReadOnlyList<AssetInterfaceProjection>? ParentSockets = null,
    IReadOnlyList<AssetInterfaceProjection>? ChildAnchors = null,
    IReadOnlyList<string>? SocketFrames = null,
    string? ProviderRevision = null,
    string? ProviderWorkflowSha256 = null);
public sealed class PreviewPlan
{
    public List<PreviewPlanUnit> Units { get; set; } = new();
}

public sealed class StoreEngine
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static readonly string[] RequiredFidelityCriteria =
    {
        "silhouette",
        "proportions",
        "constructionRichness",
        "materialColorHierarchy",
        "meaningfulDetailDensity",
        "visualEvidenceDominance",
        "implementationNeutral"
    };
    private static readonly HashSet<string> AttachmentCapabilities =
        new(StringComparer.Ordinal) { "Hand", "Back", "Head", "Hip", "Chest" };
    private static readonly HashSet<string> AttachmentSides =
        new(StringComparer.Ordinal) { "Any", "Left", "Right" };
    private static readonly HashSet<string> SlotSides =
        new(StringComparer.Ordinal) { "Left", "Right", "Center" };
    private readonly string _root;
    private readonly HeroVoxelProvider _provider;
    internal int LastEvaluationCompileCount { get; private set; }
    private const string CompatibilityEvidenceConvention =
        "profile-independent-motion-pairs.v5";
    private const string GeneralCompatibilityEvidenceConvention =
        "generic-interface-pairs.v2";

    public StoreEngine(string root, string? providerRoot = null)
    {
        _root = Path.GetFullPath(root);
        _provider = new HeroVoxelProvider(_root, providerRoot);
    }
    public string Root => _root;

    private sealed class EvaluationContext
    {
        private readonly StoreEngine engine;
        private readonly Dictionary<(string AssetId, bool AllowProvisional), PoseCompositionPlan>
            posePlans = new();
        private readonly Dictionary<(string AssetId, bool AllowProvisional), HeroVoxelProvider.CompiledAsset>
            compilations = new();
        private readonly Dictionary<string, CollectionManifest> collections =
            new(StringComparer.Ordinal);
        private readonly Dictionary<string, string> fileHashes =
            new(StringComparer.OrdinalIgnoreCase);

        internal EvaluationContext(StoreEngine engine)
        {
            this.engine = engine;
            StorePolicy = engine.LoadStorePolicy();
            PoseProfiles = PoseProfilePolicy.Load(engine._root);
            ProviderResolution = engine._provider.Resolve();
            PoseWorkflow = new PoseWorkflow(engine._root, engine._provider);
        }

        internal StorePolicy StorePolicy { get; }
        internal PoseProfilePolicy PoseProfiles { get; }
        internal HeroVoxelProvider.Resolution ProviderResolution { get; }
        internal PoseWorkflow PoseWorkflow { get; }

        internal string HashFile(string path)
        {
            string fullPath = Path.GetFullPath(path);
            if (!fileHashes.TryGetValue(
                    fullPath,
                    out string? hash))
            {
                hash = EvidenceHash.HashFile(fullPath);
                fileHashes.Add(fullPath, hash);
            }
            return hash;
        }

        internal CollectionManifest Collection(string id)
        {
            if (!collections.TryGetValue(id, out CollectionManifest? collection))
            {
                collection = engine.LoadCollection(id);
                collections.Add(id, collection);
            }
            return collection;
        }

        internal PoseCompositionPlan PosePlan(
            AssetRecord asset,
            bool allowProvisional)
        {
            var key = (asset.Manifest.Id, allowProvisional);
            if (!posePlans.TryGetValue(key, out PoseCompositionPlan? plan))
            {
                plan = PoseWorkflow.Validate(
                    asset,
                    PoseProfiles,
                    allowProvisional);
                posePlans.Add(key, plan);
            }
            return plan;
        }

        internal HeroVoxelProvider.CompiledAsset Compile(
            AssetRecord asset,
            bool allowProvisional)
        {
            var key = (asset.Manifest.Id, allowProvisional);
            if (compilations.TryGetValue(
                    key,
                    out HeroVoxelProvider.CompiledAsset? compiled))
                return compiled;

            if (StorePolicy.Version != 3 ||
                !ModelFoundation.IsPoseAuthored(asset.Manifest))
            {
                compiled = engine._provider.Compile(
                    asset,
                    writeGenerated: false);
            }
            else
            {
                PoseCompositionPlan plan =
                    PosePlan(asset, allowProvisional);
                compiled = engine._provider.Compile(
                    asset,
                    plan.Compilation,
                    writeGenerated: false);
            }

            compilations.Add(key, compiled);
            engine.LastEvaluationCompileCount++;
            return compiled;
        }
    }

    private EvaluationContext BeginEvaluation()
    {
        LastEvaluationCompileCount = 0;
        return new EvaluationContext(this);
    }

    public static string FindRoot(string? start = null)
    {
        string current = Path.GetFullPath(start ?? Environment.CurrentDirectory);
        while (true)
        {
            if (File.Exists(Path.Combine(current, "Store", "policy.yaml")))
                return current;
            DirectoryInfo? parent = Directory.GetParent(current);
            if (parent == null)
                throw new DirectoryNotFoundException("Could not locate voxel-store root (Store/policy.yaml).");
            current = parent.FullName;
        }
    }

    public IReadOnlyList<AssetRecord> DiscoverAssets()
    {
        string assetsRoot = Path.Combine(_root, "Assets");
        if (!Directory.Exists(assetsRoot))
            return Array.Empty<AssetRecord>();

        var assets = new List<AssetRecord>();
        foreach (string manifestPath in Directory.GetFiles(assetsRoot, "asset.yaml", SearchOption.AllDirectories)
                     .OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
        {
            AssetManifest manifest = ContractYaml.Load<AssetManifest>(manifestPath);
            ValidateManifestShape(manifest, manifestPath);
            string assetRoot = Path.GetDirectoryName(manifestPath)!;
            ValidateCanonicalIdentity(assetsRoot, assetRoot, manifest, manifestPath);
            string sourceBase = ResolveRelative(assetRoot, manifest.Source.Base);
            string palette = ResolveRelative(assetRoot, manifest.Source.Palette);
            assets.Add(new AssetRecord(
                manifest,
                manifestPath,
                assetRoot,
                sourceBase,
                palette,
                Path.Combine(assetRoot, "Reference"),
                Path.Combine(assetRoot, "Proof")));
        }

        EnsureUnique(assets, x => x.Manifest.Id, "asset id");
        EnsureUnique(assets, x => x.Manifest.UnitRef, "UnitRef");
        IReadOnlyList<RetiredAssetIdentity> retired = LoadRetiredIdentities();
        foreach (AssetRecord asset in assets)
        {
            if (retired.Any(x => string.Equals(x.Id, asset.Manifest.Id, StringComparison.Ordinal)))
                throw new InvalidDataException(
                    $"Active asset id '{asset.Manifest.Id}' reuses a retired published identity.");
            if (retired.Any(x => string.Equals(x.UnitRef, asset.Manifest.UnitRef, StringComparison.Ordinal)))
                throw new InvalidDataException(
                    $"Active UnitRef '{asset.Manifest.UnitRef}' reuses a retired published identity.");
        }
        return assets;
    }

    private static readonly Regex ModelNameTokenRegex = new(
        @"[A-Z]+(?=[A-Z][a-z]|[0-9]|$)|[A-Z][a-z]*|[0-9]+",
        RegexOptions.CultureInvariant);

    internal static string CanonicalModelKey(string modelName)
    {
        if (string.IsNullOrWhiteSpace(modelName))
            throw new InvalidDataException("ModelName is required.");
        if (!char.IsUpper(modelName[0]) ||
            modelName.Any(c => !char.IsLetterOrDigit(c)))
        {
            throw new InvalidDataException(
                $"ModelName '{modelName}' must use UpperCamel words/acronyms and decimal runs only.");
        }

        MatchCollection matches = ModelNameTokenRegex.Matches(modelName);
        if (matches.Count == 0 ||
            string.Concat(matches.Select(x => x.Value)) != modelName)
        {
            throw new InvalidDataException(
                $"ModelName '{modelName}' cannot be tokenized canonically.");
        }

        return string.Join(
            '-',
            matches.Select(x => x.Value.All(char.IsDigit)
                ? x.Value
                : x.Value.ToLowerInvariant()));
    }

    private static void ValidateCanonicalIdentity(
        string assetsRoot,
        string assetRoot,
        AssetManifest manifest,
        string manifestPath)
    {
        string relative = Path.GetRelativePath(assetsRoot, assetRoot);
        string[] segments = relative.Split(
            new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar },
            StringSplitOptions.RemoveEmptyEntries);
        string catalog = segments[0];
        string expectedKind = catalog switch
        {
            "Avatars" => "avatar",
            "Equipment" => "equipment",
            "Models" => "model",
            _ => throw new InvalidDataException(
                $"Active asset catalog must be 'Avatars', 'Equipment', or 'Models' in {manifestPath}; actual '{catalog}'.")
        };
        string modelName;
        if (expectedKind == "model")
        {
            if (segments.Length != 3)
            {
                throw new InvalidDataException(
                    $"Active general-model path must be Assets/Models/<MorphologyGroup>/<ModelName>/asset.yaml in {manifestPath}.");
            }

            string expectedMorphology = segments[1] switch
            {
                "Humanoids" => "humanoid",
                "Creatures" => "creature",
                "Structures" => "structure",
                "Props" => "prop",
                _ => throw new InvalidDataException(
                    $"Active general-model morphology group must be 'Humanoids', 'Creatures', 'Structures', or 'Props' in {manifestPath}; actual '{segments[1]}'.")
            };
            string actualMorphology = manifest.Classification?.Morphology ?? string.Empty;
            if (!string.Equals(
                    actualMorphology,
                    expectedMorphology,
                    StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    $"General-model morphology '{actualMorphology}' does not match repository group '{segments[1]}' in {manifestPath}; expected '{expectedMorphology}'.");
            }

            modelName = segments[2];
        }
        else
        {
            if (segments.Length != 2)
            {
                throw new InvalidDataException(
                    $"Active asset path must be Assets/<Catalog>/<ModelName>/asset.yaml in {manifestPath}.");
            }
            modelName = segments[1];
        }
        if (!string.Equals(manifest.Kind, expectedKind, StringComparison.Ordinal))
        {
            throw new InvalidDataException(
                $"Asset kind '{manifest.Kind}' does not match catalog '{catalog}' in {manifestPath}; expected '{expectedKind}'.");
        }
        if ((expectedKind == "model" && manifest.Version != 4) ||
            (expectedKind != "model" && manifest.Version != 3))
        {
            throw new InvalidDataException(
                $"Asset catalog '{catalog}' requires manifest version {(expectedKind == "model" ? 4 : 3)} in {manifestPath}.");
        }

        string expectedSourceBase = "./Source/" + modelName;
        string sourceBase = manifest.Source.Base.Replace('\\', '/');
        if (!string.Equals(sourceBase, expectedSourceBase, StringComparison.Ordinal))
        {
            throw new InvalidDataException(
                $"Asset source.base must match ModelName in {manifestPath}; expected '{expectedSourceBase}' actual '{manifest.Source.Base}'.");
        }

        string modelKey = CanonicalModelKey(modelName);
        string expectedId = expectedKind + "." + modelKey;
        string expectedUnitRef = "voxel-store/" + expectedKind + "/" + modelKey;
        if (!string.Equals(manifest.Id, expectedId, StringComparison.Ordinal) ||
            !string.Equals(manifest.UnitRef, expectedUnitRef, StringComparison.Ordinal))
        {
            throw new InvalidDataException(
                $"Asset identity does not match canonical model structure in {manifestPath}; " +
                $"expected id='{expectedId}' unitRef='{expectedUnitRef}' actual id='{manifest.Id}' unitRef='{manifest.UnitRef}'.");
        }
    }

    private IReadOnlyList<RetiredAssetIdentity> LoadRetiredIdentities()
    {
        string path = Path.Combine(_root, "Store", "retired-assets.yaml");
        if (!File.Exists(path))
            return Array.Empty<RetiredAssetIdentity>();

        RetiredAssetPolicy policy = ContractYaml.Load<RetiredAssetPolicy>(path);
        if (policy.Version != 1)
            throw new InvalidDataException("Unsupported retired-assets policy version.");
        if (policy.Assets.Any(x =>
                string.IsNullOrWhiteSpace(x.Id) ||
                string.IsNullOrWhiteSpace(x.UnitRef)))
            throw new InvalidDataException("Retired asset id and UnitRef are required.");
        if (policy.Assets.Select(x => x.Id)
                .Distinct(StringComparer.Ordinal).Count() != policy.Assets.Count)
            throw new InvalidDataException("Retired asset ids must be unique.");
        if (policy.Assets.Select(x => x.UnitRef)
                .Distinct(StringComparer.Ordinal).Count() != policy.Assets.Count)
            throw new InvalidDataException("Retired UnitRefs must be unique.");
        return policy.Assets;
    }

    private StorePolicy LoadStorePolicy()
    {
        StorePolicy policy = ContractYaml.Load<StorePolicy>(Path.Combine(_root, "Store", "policy.yaml"));
        ValidatePolicy(policy);
        return policy;
    }

    private CollectionManifest LoadCollection(StorePolicy policy)
        => LoadCollection(policy.Collection);

    private CollectionManifest LoadCollection(string collectionId)
    {
        string collectionRoot = Path.Combine(_root, "Collections");
        string collectionPath = ResolveContained(
            collectionRoot,
            collectionId + ".yaml",
            "Collection manifest");
        CollectionManifest collection = ContractYaml.Load<CollectionManifest>(collectionPath);
        ValidateCollection(collection);
        if (!string.Equals(collection.Id, collectionId, StringComparison.Ordinal))
            throw new InvalidDataException(
                $"Requested collection '{collectionId}' does not match manifest id '{collection.Id}'.");
        return collection;
    }

    public StoreSnapshot Scan(bool writeDerived, bool writeCompatibility)
        => Scan(
            DiscoverAssets(),
            writeDerived,
            writeCompatibility,
            collectionId: null);

    public StoreSnapshot ScanForCollection(string collectionId)
    {
        if (string.IsNullOrWhiteSpace(collectionId))
            throw new ArgumentException(
                "Target collection id is required.",
                nameof(collectionId));
        return Scan(
            DiscoverAssets(),
            writeDerived: false,
            writeCompatibility: false,
            collectionId.Trim());
    }

    public AssetStatusSnapshot AssetStatus(
        string assetId,
        string? collectionId = null)
    {
        if (string.IsNullOrWhiteSpace(assetId))
            throw new ArgumentException(
                "Asset id is required.",
                nameof(assetId));

        IReadOnlyList<AssetRecord> assets =
            DiscoverAssets();
        AssetRecord target = assets.SingleOrDefault(
            asset => string.Equals(
                asset.Manifest.Id,
                assetId,
                StringComparison.Ordinal))
            ?? throw new InvalidOperationException(
                $"Unknown asset id '{assetId}'.");
        EvaluationContext context = BeginEvaluation();
        StorePolicy policy = context.StorePolicy;

        var healthById =
            new Dictionary<string, AssetHealth>(
                StringComparer.Ordinal);
        AssetHealth targetHealth =
            EvaluateBaseHealth(
                target,
                context);
        healthById.Add(
            target.Manifest.Id,
            targetHealth);
        var evaluatedIds = new HashSet<string>(
            StringComparer.Ordinal)
        {
            target.Manifest.Id
        };
        var relatedAssets = new List<AssetRecord>
        {
            target
        };

        if (targetHealth.BasePublished)
        {
            foreach (AssetRecord candidate in assets
                         .Where(candidate =>
                             !string.Equals(
                                 candidate.Manifest.Id,
                                 target.Manifest.Id,
                                 StringComparison.Ordinal) &&
                             MayDirectlyRelate(
                                 targetHealth,
                                 candidate.Manifest))
                         .OrderBy(
                             candidate => candidate.Manifest.Id,
                             StringComparer.Ordinal))
            {
                AssetHealth candidateHealth =
                    EvaluateBaseHealth(
                        candidate,
                        context);
                relatedAssets.Add(candidate);
                healthById.Add(
                    candidate.Manifest.Id,
                    candidateHealth);
                evaluatedIds.Add(
                    candidate.Manifest.Id);
            }
        }

        List<CompatibilityResult> compatibility =
            targetHealth.BasePublished
                ? EvaluateCompatibility(
                        relatedAssets,
                        healthById,
                        context,
                        write: false,
                        onlyAssetId: target.Manifest.Id)
                    .Where(row =>
                        string.Equals(
                            row.Avatar,
                            target.Manifest.Id,
                            StringComparison.Ordinal) ||
                        string.Equals(
                            row.Equipment,
                            target.Manifest.Id,
                            StringComparison.Ordinal))
                    .ToList()
                : new List<CompatibilityResult>();

        bool compatibilityPassed =
            compatibility.All(row => row.Passed);
        targetHealth.Published =
            targetHealth.BasePublished &&
            compatibilityPassed;
        if (targetHealth.BasePublished &&
            !compatibilityPassed)
            targetHealth.FailedGate = "compatibility";

        string evaluatedCollectionId =
            string.IsNullOrWhiteSpace(collectionId)
                ? policy.Collection
                : collectionId.Trim();
        CollectionManifest collection =
            context.Collection(evaluatedCollectionId);
        List<CoverageStatus> contribution =
            EvaluateCoverage(
                collection,
                new[] { target },
                new Dictionary<string, AssetHealth>(
                    StringComparer.Ordinal)
                {
                    [target.Manifest.Id] =
                        targetHealth
                });

        return new AssetStatusSnapshot
        {
            Store = policy.Name,
            SelectedCollection =
                policy.Collection,
            EvaluatedCollection =
                collection.Id,
            Asset = targetHealth,
            Compatibility =
                compatibility
                    .OrderBy(
                        row => row.Avatar,
                        StringComparer.Ordinal)
                    .ThenBy(
                        row => row.Equipment,
                        StringComparer.Ordinal)
                    .ThenBy(
                        row => row.Socket,
                        StringComparer.Ordinal)
                    .ThenBy(row => row.Motion, StringComparer.Ordinal)
                    .ThenBy(row => row.Phase)
                    .ToList(),
            EvaluatedAssetIds =
                evaluatedIds
                    .OrderBy(
                        id => id,
                        StringComparer.Ordinal)
                    .ToList(),
            CoverageRequirementIds =
                contribution
                    .Where(status =>
                        status.MatchedIds.Contains(
                            target.Manifest.Id,
                            StringComparer.Ordinal))
                    .Select(status => status.Id)
                    .OrderBy(
                        id => id,
                        StringComparer.Ordinal)
                    .ToList()
        };
    }

    private static bool MayDirectlyRelate(
        AssetHealth target,
        AssetManifest candidate)
    {
        IEnumerable<(string Capability, string Side)>
            CandidateChildAnchors()
        {
            if (candidate.Kind == "equipment" &&
                candidate.Attachment != null)
            {
                yield return (
                    candidate.Attachment.Capability,
                    candidate.Attachment.Side);
            }
            if (candidate.Kind == "model" &&
                candidate.Interfaces != null)
            {
                foreach (AssetInterface anchor in
                         candidate.Interfaces.Anchors)
                    yield return (
                        anchor.Capability,
                        anchor.Side);
            }
        }

        IEnumerable<(string Capability, string Side)>
            CandidateParentSockets()
        {
            if (candidate.Kind == "avatar")
            {
                foreach (AssetInterfaceProjection anchor in
                         target.ChildAnchors)
                    yield return (
                        anchor.Capability,
                        "Any");
                yield break;
            }
            if (candidate.Kind == "model" &&
                candidate.Interfaces != null)
            {
                foreach (AssetInterface socket in
                         candidate.Interfaces.Sockets)
                    yield return (
                        socket.Capability,
                        socket.Side);
            }
        }

        bool targetAsParent =
            (from socket in target.ParentSockets
             from anchor in CandidateChildAnchors()
             where string.Equals(
                       socket.Capability,
                       anchor.Capability,
                       StringComparison.Ordinal) &&
                   ModelFoundation.InterfaceSidesCompatible(
                       socket.Side,
                       anchor.Side)
             select socket)
            .Any();
        if (targetAsParent)
            return true;

        return
            (from anchor in target.ChildAnchors
             from socket in CandidateParentSockets()
             where string.Equals(
                       anchor.Capability,
                       socket.Capability,
                       StringComparison.Ordinal) &&
                   ModelFoundation.InterfaceSidesCompatible(
                       anchor.Side,
                       socket.Side)
             select anchor)
            .Any();
    }

    public PoseProfileResolution ResolvePoseProfile(
        PoseProfileIntent intent,
        string? decision = null,
        string? profileId = null)
    {
        var resolver = new PoseProfileResolver(
            PoseProfilePolicy.Load(_root));
        return string.IsNullOrWhiteSpace(decision)
            ? resolver.Analyze(intent)
            : resolver.Resolve(intent, decision, profileId);
    }

    public PoseProfileResolution ResolvePoseProfileForAsset(
        string assetId,
        string? decision = null,
        string? profileId = null)
    {
        AssetRecord asset = RequireAsset(assetId);
        PoseProfilePolicy policy =
            PoseProfilePolicy.Load(_root);
        PoseProfileDefinition selected =
            policy.Resolve(asset.Manifest);
        var intent = new PoseProfileIntent
        {
            AssetId = asset.Manifest.Id,
            Kind = asset.Manifest.Kind,
            Form = asset.Manifest.Kind == "model"
                ? asset.Manifest.Classification?.Form
                : asset.Manifest.Form,
            Required = selected.Required.ToList(),
            Optional = selected.Optional.ToList()
        };
        var resolver = new PoseProfileResolver(policy);
        return string.IsNullOrWhiteSpace(decision)
            ? resolver.Resolve(
                intent,
                "reuse",
                asset.Manifest.PoseProfile)
            : resolver.Resolve(intent, decision, profileId);
    }

    public PoseProfileMutationResult ExtendPoseProfileForm(
        string profileId,
        string form,
        bool write) =>
        new PoseProfilePolicyEditor(_root).ExtendForm(
            profileId,
            form,
            DiscoverAssets().Select(asset => asset.Manifest),
            write);

    public PoseProfileMutationResult CreatePoseProfile(
        PoseProfileCreateRequest request,
        bool write) =>
        new PoseProfilePolicyEditor(_root).CreateProfile(
            request,
            DiscoverAssets().Select(asset => asset.Manifest),
            write);

    private StoreSnapshot Scan(
        IReadOnlyList<AssetRecord> assets,
        bool writeDerived,
        bool writeCompatibility,
        string? collectionId = null)
    {
        EvaluationContext context = BeginEvaluation();
        StorePolicy policy = context.StorePolicy;
        CollectionManifest collection = string.IsNullOrWhiteSpace(collectionId)
            ? context.Collection(policy.Collection)
            : context.Collection(collectionId);
        var healthById = new Dictionary<string, AssetHealth>(StringComparer.Ordinal);

        foreach (AssetRecord asset in assets)
            healthById.Add(
                asset.Manifest.Id,
                EvaluateBaseHealth(asset, context));

        List<CompatibilityResult> compatibility =
            EvaluateCompatibility(
                assets,
                healthById,
                context,
                writeCompatibility);

        foreach (AssetHealth health in healthById.Values)
        {
            bool compatPass = compatibility
                .Where(x => x.Avatar == health.Id || x.Equipment == health.Id)
                .All(x => x.Passed);
            health.Published = health.BasePublished && compatPass;
            if (health.BasePublished && !compatPass)
                health.FailedGate = "compatibility";
        }

        List<CoverageStatus> coverage =
            EvaluateCoverage(collection, assets, healthById);
        List<CoverageGap> gaps = coverage
            .Where(status => status.Deficit > 0)
            .Select(status => new CoverageGap(
                status.Id,
                status.Kind,
                status.Form,
                status.Required,
                status.MatchedCount,
                status.Minimum,
                status.Deficit,
                status.Selector,
                status.MatchedIds))
            .ToList();
        MaintenanceJob? next = PlanNext(assets, healthById, gaps, policy);
        var snapshot = new StoreSnapshot
        {
            Store = policy.Name,
            Collection = collection.Id,
            Assets = healthById.Values.OrderBy(x => x.Id, StringComparer.Ordinal).ToList(),
            Coverage = coverage,
            CoverageGaps = gaps,
            Compatibility = compatibility,
            NextJob = next
        };

        if (writeDerived)
            WriteDerived(snapshot);
        return snapshot;
    }
    public PreviewPlan BuildPreviewPlan(
        IEnumerable<string>? candidateIds = null)
    {
        IReadOnlyList<AssetRecord> assets = DiscoverAssets();
        var candidates = new HashSet<string>(
            candidateIds ?? Array.Empty<string>(),
            StringComparer.Ordinal);
        if (candidates.Count == 0)
        {
            StoreSnapshot fullSnapshot = Scan(
                assets,
                writeDerived: false,
                writeCompatibility: false);
            return CreatePreviewPlan(
                _root,
                assets,
                fullSnapshot,
                candidates,
                providerResolution: _provider.Resolve());
        }

        EvaluationContext context = BeginEvaluation();
        var byId = assets.ToDictionary(
            x => x.Manifest.Id,
            StringComparer.Ordinal);
        var healthById = new Dictionary<string, AssetHealth>(
            StringComparer.Ordinal);
        var plannedAssets = new Dictionary<string, AssetRecord>(
            StringComparer.Ordinal);

        foreach (string id in candidates.OrderBy(
                     value => value,
                     StringComparer.Ordinal))
        {
            if (!byId.TryGetValue(id, out AssetRecord? asset))
                throw new InvalidDataException(
                    $"Unknown preview candidate asset '{id}'.");
            AssetHealth health = EvaluateBaseHealth(
                asset,
                context);
            ValidatePreviewCandidate(
                asset,
                health,
                context);
            healthById.Add(id, health);
            plannedAssets.Add(id, asset);
        }

        foreach (string id in candidates.OrderBy(
                     value => value,
                     StringComparer.Ordinal))
        {
            AssetHealth child = healthById[id];
            VoxelCompilation childCompilation = context.Compile(
                    byId[id],
                    allowProvisional: true)
                .Compilation;
            HashSet<string> childSocketFrames = childCompilation.Sockets
                .Select(socket => socket.Name)
                .ToHashSet(StringComparer.Ordinal);
            if (child.ChildAnchors.Count == 0 ||
                healthById.Values.Any(parent =>
                    !string.Equals(
                        parent.Id,
                        child.Id,
                        StringComparison.Ordinal) &&
                    HasCompatiblePreviewInterface(
                        parent,
                        child,
                        childSocketFrames)))
                continue;

            bool resolved = false;
            foreach (AssetRecord peer in assets
                         .Where(peer =>
                             !plannedAssets.ContainsKey(
                                 peer.Manifest.Id) &&
                             MayDirectlyRelate(
                                 child,
                                 peer.Manifest))
                         .OrderBy(
                             peer => peer.Manifest.Id,
                             StringComparer.Ordinal))
            {
                AssetHealth peerHealth = EvaluateBaseHealth(
                    peer,
                    context);
                if (!peerHealth.BasePublished ||
                    !HasCompatiblePreviewInterface(
                        peerHealth,
                        child,
                        childSocketFrames))
                    continue;

                peerHealth.Published = true;
                healthById.Add(
                    peer.Manifest.Id,
                    peerHealth);
                plannedAssets.Add(
                    peer.Manifest.Id,
                    peer);
                resolved = true;
                break;
            }

            if (!resolved)
                throw new InvalidDataException(
                    $"Preview candidate '{id}' requires a compatible current parent, but no bounded preview peer could be resolved.");
        }

        var snapshot = new StoreSnapshot
        {
            Store = context.StorePolicy.Name,
            Collection = context.StorePolicy.Collection,
            Assets = healthById.Values
                .OrderBy(
                    health => health.Id,
                    StringComparer.Ordinal)
                .ToList()
        };
        return CreatePreviewPlan(
            _root,
            plannedAssets.Values.ToArray(),
            snapshot,
            candidates,
            context.PoseProfiles,
            context.ProviderResolution);
    }

    private void ValidatePreviewCandidate(
        AssetRecord asset,
        AssetHealth health,
        EvaluationContext context)
    {
        GateResult? failed = health.Gates.FirstOrDefault(
            gate =>
                IsPreviewUpstreamGate(gate.Id) &&
                !gate.Passed &&
                !string.Equals(
                    gate.Message,
                    "Blocked by earlier gate.",
                    StringComparison.Ordinal));
        if (failed != null)
            throw new InvalidDataException(
                $"Preview candidate '{asset.Manifest.Id}' fails upstream gate '{failed.Id}': {failed.Message}");
        GateResult? generation = health.Gates.FirstOrDefault(
            gate => gate.Id == "generation");
        if (generation == null || !generation.Passed)
            throw new InvalidDataException(
                $"Preview candidate '{asset.Manifest.Id}' does not have current valid generated content.");

        HeroVoxelProvider.CompiledAsset compiled =
            context.Compile(
                asset,
                allowProvisional: true);
        ValidatePublicationBudget(
            compiled.Compilation.Parts.Sum(
                part => part.Voxels.Count),
            compiled.Compilation.Parts.Count,
            context.StorePolicy.Budget);
    }

    internal static bool IsPreviewUpstreamGate(string gateId) =>
        gateId is "manifest" or "reference" or "density" or "source" or "generation";

    internal static bool HasCompatiblePreviewInterface(
        AssetHealth parent,
        AssetHealth child) =>
        (from socket in parent.ParentSockets
         from anchor in child.ChildAnchors
         where string.Equals(
                   socket.Capability,
                   anchor.Capability,
                   StringComparison.Ordinal) &&
               ModelFoundation.InterfaceSidesCompatible(
                   socket.Side,
                   anchor.Side)
         select socket)
        .Any();

    internal static bool HasCompatiblePreviewInterface(
        AssetHealth parent,
        AssetHealth child,
        IReadOnlySet<string> childSocketFrames) =>
        HasCompatiblePreviewInterface(parent, child);

    internal static PreviewPlan CreatePreviewPlan(
        string root,
        IReadOnlyList<AssetRecord> assets,
        StoreSnapshot snapshot,
        IReadOnlySet<string>? candidateIds = null,
        PoseProfilePolicy? poseProfilesOverride = null,
        HeroVoxelProvider.Resolution? providerResolution = null)
    {
        var byId = assets.ToDictionary(x => x.Manifest.Id, StringComparer.Ordinal);
        PoseProfilePolicy poseProfiles =
            poseProfilesOverride ??
            PoseProfilePolicy.Load(root);
        candidateIds ??= new HashSet<string>(
            StringComparer.Ordinal);
        return new PreviewPlan
        {
            Units = snapshot.Assets
                .Where(x =>
                    x.Published ||
                    candidateIds.Contains(x.Id))
                .OrderBy(x => x.Kind, StringComparer.Ordinal)
                .ThenBy(x => x.Id, StringComparer.Ordinal)
                .Select(x =>
                {
                    AssetRecord asset = byId[x.Id];
                    string generatedVox = asset.GeneratedVoxPath;
                    string generatedAnimation = asset.GeneratedAnimationPath;
                    PreviewPlanPose[] requiredPoses = x.PoseProfile == null
                        ? Array.Empty<PreviewPlanPose>()
                        : x.PoseCoverage
                            .SelectMany(family =>
                                family.Takes.Select(name =>
                                    new PreviewPlanPose(
                                        name,
                                        poseProfiles.LoopFor(
                                            family.Family))))
                            .OrderBy(
                                pose => pose.Name,
                                StringComparer.Ordinal)
                            .ToArray();
                    return new PreviewPlanUnit(
                        x.Id,
                        x.Kind,
                        x.UnitRef,
                        ToRepositoryRelative(root, asset.SourceBase),
                        ToRepositoryRelative(root, asset.PalettePath),
                        ToRepositoryRelative(root, generatedVox),
                        File.Exists(generatedAnimation)
                            ? ToRepositoryRelative(root, generatedAnimation)
                            : null,
                        x.PoseProfile,
                        requiredPoses,
                        x.PoseProfile == null
                            ? Array.Empty<PreviewPlanPoseFamily>()
                            : BuildPreviewComparisons(
                                x.PoseCoverage,
                                poseProfiles),
                        candidateIds.Contains(x.Id) &&
                        !x.Published,
                        x.Presentation,
                        x.Morphology,
                        x.Form,
                        x.Traits.ToArray(),
                        x.ParentSockets.ToArray(),
                        x.ChildAnchors.ToArray(),
                        x.SocketFrames.ToArray(),
                        providerResolution?.Lock.HeroStudioRevision,
                        providerResolution?.Lock.WorkflowSha256);
                })
                .ToList()
        };
    }

    internal static IReadOnlyList<PreviewPlanPoseFamily> BuildPreviewComparisons(
        IEnumerable<CompiledAnimationClip> clips,
        PoseProfilePolicy poseProfiles)
    {
        return BuildPreviewComparisons(
            PoseTakeName.BuildCoverage(
                clips,
                poseProfiles.Families.Keys),
            poseProfiles);
    }

    internal static IReadOnlyList<PreviewPlanPoseFamily> BuildPreviewComparisons(
        IEnumerable<PoseFamilyCoverage> coverage,
        PoseProfilePolicy poseProfiles)
    {
        return coverage
            .OrderBy(
                family => family.Family,
                StringComparer.Ordinal)
            .Select(familyCoverage =>
            {
                string family = familyCoverage.Family;
                PoseTakeName.RequireFamily(family);
                string[] takes = familyCoverage.Takes
                    .OrderBy(
                        name => name,
                        StringComparer.Ordinal)
                    .ToArray();
                if (takes.Length <
                    PoseProfileCoverage.MinimumTakesPerFamily)
                {
                    throw new InvalidDataException(
                        $"Preview family '{family}' requires at least {PoseProfileCoverage.MinimumTakesPerFamily} descriptive takes.");
                }
                foreach (string take in takes)
                {
                    PoseTakeName.Create(
                        family,
                        take,
                        poseProfiles.Families.Keys);
                }
                bool loop = poseProfiles.LoopFor(family);
                return new PreviewPlanPoseFamily(
                    family,
                    loop,
                    takes,
                    loop
                        ? new[] { 0f, 0.25f, 0.5f, 0.75f, 1f }
                        : new[] { 0.15f, 0.35f, 0.55f, 0.8f, 1f },
                    new[] { "front-three-quarter", "alternate-three-quarter" });
            })
            .ToArray();
    }

    private static string ToRepositoryRelative(string root, string absolutePath)
    {
        string fullRoot = Path.GetFullPath(root);
        string full = Path.GetFullPath(absolutePath);
        string rootPrefix = fullRoot.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        if (!full.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"Preview source path must remain inside voxel-store: {absolutePath}");

        return Path.GetRelativePath(fullRoot, full)
            .Replace(Path.DirectorySeparatorChar, '/')
            .Replace(Path.AltDirectorySeparatorChar, '/');
    }


    internal PoseCompositionEvidence ComposePoses(string assetId, bool provisional, bool write)
    {
        var asset = RequireAsset(assetId);
        var store = LoadStorePolicy();
        ValidateManifest(asset);
        ValidateReference(asset);
        if (IsReferenceDrivenDensity(asset.Manifest))
            ValidateDensityEvidence(asset, store);
        ValidateSource(asset);
        return new PoseWorkflow(_root, _provider)
            .Apply(asset, PoseProfilePolicy.Load(_root), provisional, write);
    }

    private PoseCompositionPlan ValidatePoseComposition(
        AssetRecord asset,
        PoseProfilePolicy profiles,
        bool allowProvisional)
    {
        return new PoseWorkflow(_root, _provider)
            .Validate(
                asset,
                profiles,
                allowProvisional);
    }

    internal bool StripInlineAnimations(
        string assetId,
        bool write)
    {
        AssetRecord asset = RequireAsset(assetId);
        ValidateManifest(asset);
        ValidateReference(asset);
        return PoseCompositionSource.StripInlineAnimations(
            asset,
            write);
    }

    internal IReadOnlyList<string> StripAllInlineAnimations(
        bool write)
    {
        var changed = new List<string>();
        foreach (AssetRecord asset in DiscoverAssets()
                     .OrderBy(
                         asset => asset.Manifest.Id,
                         StringComparer.Ordinal))
        {
            if (PoseCompositionSource.StripInlineAnimations(
                    asset,
                    write))
                changed.Add(asset.Manifest.Id);
        }
        return changed;
    }

    private HeroVoxelProvider.CompiledAsset CompileEffective(
        AssetRecord asset,
        bool writeGenerated,
        bool allowProvisional)
    {
        if (LoadStorePolicy().Version != 3 ||
            !ModelFoundation.IsPoseAuthored(asset.Manifest))
            return _provider.Compile(
                asset,
                writeGenerated);

        PoseProfilePolicy profiles =
            PoseProfilePolicy.Load(_root);
        PoseCompositionPlan plan =
            ValidatePoseComposition(
                asset,
                profiles,
                allowProvisional);
        return _provider.Compile(
            asset,
            plan.Compilation,
            writeGenerated);
    }

    internal IReadOnlyList<PoseApproval> ApprovePoses(
        string assetId,
        string captureReportPath,
        string visualReviewPath)
    {
        AssetRecord asset = RequireAsset(assetId);
        StorePolicy store = LoadStorePolicy();
        ValidateManifest(asset);
        ValidateReference(asset);
        if (IsReferenceDrivenDensity(asset.Manifest))
            ValidateDensityEvidence(asset, store);
        ValidateSource(asset);

        PoseProfilePolicy policy =
            PoseProfilePolicy.Load(_root);
        var workflow =
            new PoseWorkflow(_root, _provider);
        PoseCompositionPlan plan = workflow.Validate(
            asset,
            policy,
            allowProvisional: true);
        HeroVoxelProvider.CompiledAsset compiled =
            _provider.Compile(
                asset,
                plan.Compilation,
                writeGenerated: false);
        PoseProfileCoverage.Evaluate(
                policy,
                asset.Manifest,
                compiled.Compilation.Animations)
            .RequireComplete(asset.Manifest.Id);
        PoseProfileQuality quality =
            PoseProfileQuality.Evaluate(
                policy,
                asset.Manifest,
                compiled.Compilation);
        if (!quality.Complete)
            throw new InvalidDataException(
                "Pose approval cannot accept mechanically invalid choreography.");

        string[] clips = compiled.Compilation.Animations
            .Select(x => x.Name)
            .ToArray();
        IReadOnlyList<PreviewPlanPoseFamily> comparisons =
            BuildPreviewComparisons(
                compiled.Compilation.Animations,
                policy);
        PoseVisualReviewValidation review =
            PoseVisualReview.Validate(
                asset.Manifest.Id,
                comparisons,
                captureReportPath,
                visualReviewPath);
        return workflow.Approve(
            asset,
            policy,
            review,
            visualReviewPath);
    }

    public void Generate(string assetId)
    {
        AssetRecord asset = RequireAsset(assetId);
        if (LoadStorePolicy().Version == 3 &&
            ModelFoundation.IsPoseAuthored(asset.Manifest))
        {
            PoseCompositionPlan plan =
                ValidatePoseComposition(
                    asset,
                    PoseProfilePolicy.Load(_root),
                    allowProvisional: true);
            _provider.Compile(
                asset,
                plan.Compilation,
                writeGenerated: true);
        }
        else
        {
            _provider.Compile(
                asset,
                writeGenerated: true);
        }
    }

    public ConsumerExportResult ExportConsumer(
        string assetId,
        string consumerModelRoot)
    {
        if (string.IsNullOrWhiteSpace(consumerModelRoot))
            throw new ArgumentException(
                "Consumer model root is required.",
                nameof(consumerModelRoot));

        AssetStatusSnapshot status = AssetStatus(assetId);
        if (!status.Asset.Published)
        {
            throw new InvalidOperationException(
                $"Asset '{assetId}' is not currently published" +
                (string.IsNullOrWhiteSpace(status.Asset.FailedGate)
                    ? "."
                    : $"; failed gate: {status.Asset.FailedGate}."));
        }

        AssetRecord asset = RequireAsset(assetId);
        return MaterializeConsumerExport(
            asset,
            consumerModelRoot);
    }

    internal static ConsumerExportResult MaterializeConsumerExport(
        AssetRecord asset,
        string consumerModelRoot)
    {
        if (string.IsNullOrWhiteSpace(consumerModelRoot))
            throw new ArgumentException(
                "Consumer model root is required.",
                nameof(consumerModelRoot));
        if (!File.Exists(asset.GeneratedVoxPath))
            throw new FileNotFoundException(
                "Published generated VOX is missing.",
                asset.GeneratedVoxPath);

        string root = Path.GetFullPath(consumerModelRoot);
        string modelName = asset.ModelName;
        string voxPath = Path.Combine(root, modelName + ".vox");
        string animationPath =
            Path.Combine(root, modelName + ".animation.yaml");
        string unitRefPath = Path.Combine(root, modelName + ".unitref");
        bool hasAnimation = File.Exists(asset.GeneratedAnimationPath);

        string? existingUnitRef = File.Exists(unitRefPath)
            ? File.ReadAllText(unitRefPath).Trim()
            : null;
        if (!string.IsNullOrEmpty(existingUnitRef) &&
            !string.Equals(
                existingUnitRef,
                asset.Manifest.UnitRef,
                StringComparison.Ordinal))
        {
            throw new InvalidDataException(
                $"Consumer export collision for ModelName '{modelName}': " +
                $"existing UnitRef '{existingUnitRef}' conflicts with " +
                $"'{asset.Manifest.UnitRef}'.");
        }

        if (existingUnitRef == null &&
            (File.Exists(voxPath) || File.Exists(animationPath)))
        {
            throw new InvalidDataException(
                $"Consumer export collision for ModelName '{modelName}': " +
                "consumer files already exist without matching UnitRef authority.");
        }

        Directory.CreateDirectory(root);
        File.Copy(
            asset.GeneratedVoxPath,
            voxPath,
            overwrite: true);
        if (hasAnimation)
        {
            File.Copy(
                asset.GeneratedAnimationPath,
                animationPath,
                overwrite: true);
        }
        else if (File.Exists(animationPath))
        {
            File.Delete(animationPath);
        }
        File.WriteAllText(
            unitRefPath,
            asset.Manifest.UnitRef + "\n",
            new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        return new ConsumerExportResult(
            asset.Manifest.Id,
            asset.Manifest.UnitRef,
            modelName,
            voxPath,
            hasAnimation ? animationPath : null,
            unitRefPath);
    }

    public void Proof(string assetId)
    {
        AssetRecord asset = RequireAsset(assetId);
        EvaluationContext context = BeginEvaluation();
        ValidateManifest(asset);
        ValidateReference(asset);
        if (IsReferenceDrivenDensity(asset.Manifest))
            ValidateDensityEvidence(
                asset,
                context.StorePolicy);
        ValidateSource(asset);

        HeroVoxelProvider.CompiledAsset compiled =
            context.Compile(
                asset,
                allowProvisional: true);
        ValidateGeneratedArtifacts(
            asset,
            compiled);

        if (context.StorePolicy.Version == 3 &&
            ModelFoundation.IsPoseAuthored(asset.Manifest))
        {
            PoseCompositionPlan plan =
                context.PosePlan(
                    asset,
                    allowProvisional: true);
            _provider.GenerateProof(
                asset,
                plan.EffectiveSource);
        }
        else
        {
            _provider.GenerateProof(asset);
        }
    }

    internal static void ValidateGeneratedArtifacts(
        AssetRecord asset,
        HeroVoxelProvider.CompiledAsset compiled)
    {
        byte[] expected =
            MagicaVoxelWriter.WriteToBytes(
                compiled.Compilation);
        if (!File.Exists(compiled.GeneratedVoxPath))
            throw new InvalidDataException(
                "Generated VOX is missing; run generate before proof.");
        if (!File.ReadAllBytes(compiled.GeneratedVoxPath)
                .SequenceEqual(expected))
            throw new InvalidDataException(
                "Generated VOX is stale or manually modified; run generate before proof.");
        if (compiled.GeneratedAnimationPath == null)
        {
            string staleAnimationPath =
                asset.GeneratedAnimationPath;
            if (File.Exists(staleAnimationPath))
                throw new InvalidDataException(
                    "Generated animation manifest is stale or unexpected; run generate before proof.");
            return;
        }

        string expectedAnimation =
            GeneratedAnimationManifestWriter.Serialize(
                compiled.Compilation);
        if (!EvidenceHash.TextFileEquals(
                compiled.GeneratedAnimationPath,
                expectedAnimation))
        {
            throw new InvalidDataException(
                "Generated animation manifest is stale or missing; run generate before proof.");
        }
    }

    public void SealReference(string assetId)
    {
        AssetRecord asset = RequireAsset(assetId);
        WriteReferenceAudit(asset);
    }

    public void Seal(string assetId)
    {
        AssetRecord asset = RequireAsset(assetId);
        if (LoadStorePolicy().Version == 3 &&
            ModelFoundation.IsPoseAuthored(asset.Manifest))
        {
            var policy = PoseProfilePolicy.Load(_root);
            PoseCompositionPlan plan =
                ValidatePoseComposition(
                    asset,
                    policy,
                    allowProvisional: false);
            var compiled = _provider.Compile(
                asset,
                plan.Compilation,
                writeGenerated: false);
            ValidatePoseReview(asset, compiled, policy);
        }
        SealReference(assetId);
        WriteProofAudit(asset);
    }

    public PoseReviewEvidence AcceptPoseReview(
        string assetId,
        string captureReportPath,
        string? visualReviewPath = null)
    {
        AssetRecord asset = RequireAsset(assetId);
        PoseProfilePolicy policy = PoseProfilePolicy.Load(_root);
        bool poseManaged =
            File.Exists(PoseCompositionProvenance.PathFor(asset));
        HeroVoxelProvider.CompiledAsset compiled;
        if (poseManaged || LoadStorePolicy().Version == 3)
        {
            PoseCompositionPlan plan =
                ValidatePoseComposition(
                    asset,
                    policy,
                    allowProvisional: false);
            compiled = _provider.Compile(
                asset,
                plan.Compilation,
                writeGenerated: false);
        }
        else
        {
            compiled = _provider.Compile(
                asset,
                writeGenerated: false);
        }
        PoseProfileCoverage coverage =
            PoseProfileCoverage.Evaluate(
                policy,
                asset.Manifest,
                compiled.Compilation.Animations);
        coverage.RequireComplete(asset.Manifest.Id);
        PoseProfileQuality quality =
            PoseProfileQuality.Evaluate(
                policy,
                asset.Manifest,
                compiled.Compilation);
        if (!quality.Complete)
            throw new InvalidDataException(
                "Pose review cannot accept mechanically invalid choreography.");
        string report = Path.GetFullPath(captureReportPath);
        if (!File.Exists(report))
            throw new FileNotFoundException(
                "Pose capture report is missing.",
                report);
        string captureDirectory = Path.GetDirectoryName(report)!;
        string captureDirectoryPrefix =
            captureDirectory.TrimEnd(
                Path.DirectorySeparatorChar,
                Path.AltDirectorySeparatorChar) +
            Path.DirectorySeparatorChar;
        using JsonDocument json = JsonDocument.Parse(File.ReadAllText(report));
        if (!json.RootElement.TryGetProperty("captures", out JsonElement captures) ||
            captures.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException(
                "Pose capture report has no captures array.");

        string[] clips = compiled.Compilation.Animations
            .Select(x => x.Name)
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToArray();
        var checkpoints = clips.ToDictionary(
            x => x,
            _ => new List<string>(),
            StringComparer.Ordinal);
        var imageHashes = new Dictionary<string, string>(
            StringComparer.Ordinal);
        foreach (JsonElement capture in captures.EnumerateArray())
        {
            string checkpoint =
                capture.GetProperty("checkpoint").GetString() ?? string.Empty;
            string file =
                capture.GetProperty("file").GetString() ?? string.Empty;
            if (checkpoint.Length == 0 || file.Length == 0)
                throw new InvalidDataException(
                    "Pose capture report contains an empty checkpoint/file.");
            string assetPrefix = asset.Manifest.Id + "__";
            if (!checkpoint.StartsWith(assetPrefix, StringComparison.Ordinal))
                continue;
            string image = Path.GetFullPath(
                Path.Combine(captureDirectory, file));
            if (!image.StartsWith(
                    captureDirectoryPrefix,
                    StringComparison.OrdinalIgnoreCase) ||
                !File.Exists(image))
                throw new InvalidDataException(
                    $"Pose capture image is missing or escapes its report directory: '{file}'.");
            imageHashes[file] = EvidenceHash.HashFile(image);
            foreach (string clip in clips)
            {
                string prefix = asset.Manifest.Id + "__" + clip + "__";
                if (checkpoint.StartsWith(prefix, StringComparison.Ordinal))
                    checkpoints[clip].Add(checkpoint);
            }
        }
        foreach ((string clip, List<string> points) in checkpoints)
        {
            if (points.Count < 2)
                throw new InvalidDataException(
                    $"Pose review requires at least two graphical checkpoints for '{asset.Manifest.Id}' clip '{clip}'.");
            points.Sort(StringComparer.Ordinal);
        }

        PoseVisualReviewValidation? visualReview = null;
        string evidenceDirectory =
            Path.Combine(asset.ProofDirectory, "Pose");
        Directory.CreateDirectory(evidenceDirectory);
        string acceptedVisualReview =
            Path.Combine(
                evidenceDirectory,
                "visual-review.accepted.json");
        if (poseManaged)
        {
            if (string.IsNullOrWhiteSpace(visualReviewPath))
                throw new InvalidDataException(
                    "Pose-managed pose review requires explicit visual-review JSON.");
            IReadOnlyList<PreviewPlanPoseFamily> comparisons =
                BuildPreviewComparisons(
                    compiled.Compilation.Animations,
                    policy);
            visualReview =
                PoseVisualReview.Validate(
                    asset.Manifest.Id,
                    comparisons,
                    report,
                    visualReviewPath);
            File.Copy(
                Path.GetFullPath(visualReviewPath),
                acceptedVisualReview,
                overwrite: true);
            if (!string.Equals(
                    EvidenceHash.HashFile(acceptedVisualReview),
                    visualReview.VisualReviewSha256,
                    StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException(
                    "Accepted visual-review copy changed while recording evidence.");
        }

        HeroVoxelProvider.Resolution provider = _provider.Resolve();
        string generatedAnimation = compiled.GeneratedAnimationPath
            ?? throw new InvalidDataException(
                "Pose review requires generated animation output.");
        var evidence = new PoseReviewEvidence
        {
            Version = 2,
            Outcome = "pass",
            PoseProfile = asset.Manifest.PoseProfile ?? string.Empty,
            ManifestSha256 = EvidenceHash.HashFile(asset.ManifestPath),
            SourceSha256 = EvidenceHash.HashFile(
                asset.SourceBase + ".voxel.yaml"),
            PaletteSha256 = EvidenceHash.HashFile(
                asset.PalettePath),
            GeneratedAnimationSha256 =
                EvidenceHash.HashFile(generatedAnimation),
            PoseProfilesSha256 =
                policy.AuthoritySha256(
                    asset.Manifest),
            HeroStudioRevision =
                PoseWorkflow.ResolvePoseAuthorityRevision(provider.Lock),
            HeroVoxelWorkflowSha256 = provider.Lock.WorkflowSha256,
            CaptureReportSha256 =
                visualReview?.CaptureReportSha256 ??
                EvidenceHash.HashFile(report),
            PoseCompositionSha256 = poseManaged
                ? EvidenceHash.HashFile(PoseCompositionProvenance.PathFor(asset))
                : null,
            VisualReviewSha256 =
                visualReview?.VisualReviewSha256,
            ReviewedPoses = clips.ToList(),
            PoseCheckpoints = checkpoints,
            CaptureImageSha256 = imageHashes,
            PoseFamilyComparisonCheckpoints =
                visualReview?.ComparisonCheckpoints.ToDictionary(
                    pair => pair.Key,
                    pair => pair.Value,
                    StringComparer.Ordinal)
        };
        File.WriteAllText(
            Path.Combine(
                evidenceDirectory,
                "review.generated.json"),
            JsonSerializer.Serialize(evidence, JsonOptions));
        return evidence;
    }

    public HeroVoxelProvider.Resolution ResolveProvider() => _provider.Resolve();

    public ReferenceDensityEvidence SelectDensity(string assetId, bool write)
    {
        AssetRecord asset = RequireAsset(assetId);
        if (!string.Equals(asset.Manifest.Kind, "equipment", StringComparison.Ordinal))
            throw new InvalidOperationException("Reference-density selection applies only to equipment.");

        StorePolicy policy = LoadStorePolicy();
        ValidateReference(asset);

        ReferenceDensityEvidence evidence = BuildDensityEvidence(asset, policy);
        if (write)
        {
            string densityDirectory = Path.Combine(asset.RootDirectory, "Density");
            Directory.CreateDirectory(densityDirectory);
            File.WriteAllText(
                Path.Combine(densityDirectory, "evidence.generated.json"),
                JsonSerializer.Serialize(evidence, JsonOptions));
        }

        return evidence;
    }

    internal string ValidateDensityEvidence(AssetRecord asset, StorePolicy policy)
    {
        ValidateReference(asset);
        string evidencePath = Path.Combine(asset.RootDirectory, "Density", "evidence.generated.json");
        if (!File.Exists(evidencePath))
            throw new InvalidDataException("Density evidence is missing.");

        ReferenceDensityEvidence actual =
            JsonSerializer.Deserialize<ReferenceDensityEvidence>(
                File.ReadAllText(evidencePath),
                JsonOptions)
            ?? throw new InvalidDataException("Density evidence is invalid.");
        ReferenceDensityEvidence expected = BuildDensityEvidence(asset, policy);

        string actualJson = JsonSerializer.Serialize(actual, JsonOptions);
        string expectedJson = JsonSerializer.Serialize(expected, JsonOptions);
        if (!string.Equals(actualJson, expectedJson, StringComparison.Ordinal))
            throw new InvalidDataException("Density evidence is stale.");
        if (!actual.SelectedVpu.HasValue)
            throw new InvalidDataException("Density evidence has no selected VPU.");
        return evidencePath;
    }

    private ReferenceDensityEvidence BuildDensityEvidence(AssetRecord asset, StorePolicy policy)
    {
        string densityDirectory = Path.Combine(asset.RootDirectory, "Density");
        string inputPath = Path.Combine(densityDirectory, "input.yaml");
        if (!File.Exists(inputPath))
            throw new InvalidDataException("Density input is missing.");

        ReferenceContract reference = ContractYaml.Load<ReferenceContract>(
            Path.Combine(asset.ReferenceDirectory, "reference.yaml"));
        ReferenceDensityInput input = ReferenceDensitySelector.LoadInput(inputPath);
        ReferenceDensitySelector.ValidateInput(input, reference);

        VpuRulerPolicy? ruler = null;
        string? rulerPath = null;
        string? rulerSha256 = null;
        if (input.Version == 2)
        {
            if (!string.Equals(input.AssetClass, asset.Manifest.Kind, StringComparison.Ordinal))
                throw new InvalidDataException(
                    $"Density input assetClass '{input.AssetClass}' must match asset kind '{asset.Manifest.Kind}'.");
            rulerPath = Path.Combine(_root, "Store", "vpu-ruler.yaml");
            if (!File.Exists(rulerPath))
                throw new InvalidDataException("Shared VPU ruler is missing.");
            ruler = ReferenceDensitySelector.LoadRuler(rulerPath);
            rulerSha256 = EvidenceHash.HashFile(rulerPath);
        }

        IReadOnlyList<int> sequence = ReferenceDensitySelector.BuildCandidateSequence(input, ruler);
        var candidates = new List<ReferenceDensityCandidateEvidence>();
        foreach (int vpu in sequence)
        {
            string candidateDirectory = Path.Combine(
                densityDirectory,
                "Candidates",
                $"vpu-{vpu:D3}");
            string auditPath = Path.Combine(candidateDirectory, "audit.json");
            if (!File.Exists(auditPath))
                continue;

            ReferenceDensityCandidateAudit audit =
                ReferenceDensitySelector.LoadCandidateAudit(auditPath);
            if (audit.Vpu != vpu)
                throw new InvalidDataException(
                    $"Density candidate directory VPU {vpu} disagrees with audit VPU {audit.Vpu}.");

            string sourcePath = Path.Combine(candidateDirectory, "Source", "candidate.voxel.yaml");
            string previewPath = Path.Combine(candidateDirectory, "Proof", "hero.png");
            if (!File.Exists(sourcePath) || !File.Exists(previewPath))
                throw new InvalidDataException(
                    $"Density candidate VPU {vpu} is missing source or preview evidence.");
            string sourceHash = EvidenceHash.HashFile(sourcePath);
            string previewHash = EvidenceHash.HashFile(previewPath);
            if (!string.Equals(sourceHash, audit.SourceSha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException(
                    $"Density candidate VPU {vpu} source evidence is stale.");
            if (!string.Equals(previewHash, audit.PreviewSha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException(
                    $"Density candidate VPU {vpu} preview evidence is stale.");

            candidates.Add(ReferenceDensitySelector.ValidateCandidate(
                input,
                audit,
                policy.Budget,
                EvidenceHash.HashFile(auditPath)));
        }

        int? selected = ReferenceDensitySelector.SelectLowestSufficient(sequence, candidates);
        string referenceAuditPath = Path.Combine(asset.ReferenceDirectory, "audit.generated.json");
        return new ReferenceDensityEvidence
        {
            Version = input.Version,
            ReferenceAuditSha256 = EvidenceHash.HashFile(referenceAuditPath),
            DensityInputSha256 = EvidenceHash.HashFile(inputPath),
            RulerVersion = ruler?.Version,
            RulerSha256 = rulerSha256,
            TargetWorldLongAxis = input.TargetWorldLongAxis,
            ApparentVoxelCounts = input.Version == 2
                ? input.Parts.ToDictionary(
                    x => x.Key,
                    x => x.Value.ApparentVoxelCount,
                    StringComparer.Ordinal)
                : new Dictionary<string, double>(StringComparer.Ordinal),
            EstimatedVpu = ReferenceDensitySelector.EstimateVpu(input),
            CandidateSequence = sequence.ToList(),
            Candidates = candidates.OrderBy(x => x.Vpu).ToList(),
            SelectedVpu = selected,
            SelectionReason = selected.HasValue
                ? input.Version == 2
                    ? "lowest evaluated ruler candidate preserving reference cadence, meaningful construction, world extent, and hard constraints"
                    : "lowest evaluated candidate preserving all declared features and satisfying hard constraints"
                : input.Version == 2
                    ? "no evaluated ruler candidate preserves reference cadence and meaningful construction within hard constraints"
                    : "no evaluated candidate preserves all declared features within hard constraints"
        };
    }


    public ReferenceStyleAuthority ResolveReferenceStyle(string assetKind)
    {
        StorePolicy policy = LoadStorePolicy();
        return ResolveReferenceStyle(policy.DefaultStyle, assetKind);
    }

    public ReferenceStyleAuthority ResolveTargetReferenceStyle(string assetKind)
    {
        StorePolicy policy = LoadStorePolicy();
        return ResolveReferenceStyle(policy.DefaultStyle, assetKind, targetAuthority: true);
    }

    internal string ReferenceStyleAuthoritySha256(ReferenceStyleAuthority style) =>
        BuildStyleAuthoritySha256(style);

    private AssetHealth EvaluateBaseHealth(
        AssetRecord asset,
        EvaluationContext context)
    {
        StorePolicy policy = context.StorePolicy;
        PoseProfilePolicy poseProfiles = context.PoseProfiles;
        NormalizedModelClassification classification =
            ModelFoundation.NormalizeClassification(asset.Manifest);
        bool poseAuthored = ModelFoundation.IsPoseAuthored(asset.Manifest);
        var health = new AssetHealth
        {
            Id = asset.Manifest.Id,
            Kind = asset.Manifest.Kind,
            UnitRef = asset.Manifest.UnitRef,
            Form = classification.Form,
            Morphology = classification.Morphology,
            AttachmentCapability = asset.Manifest.Attachment?.Capability,
            AttachmentSide = asset.Manifest.Attachment?.Side,
            AttachmentAnchor = asset.Manifest.Attachment?.Anchor,
            PoseProfile = asset.Manifest.PoseProfile,
            Presentation = poseAuthored ? "pose-authored" : "static"
        };
        health.Traits.AddRange(classification.Traits);
        AddGate(health, "manifest", () => ValidateManifest(asset));
        AddGate(health, "reference", () => ValidateReference(asset));
        if (IsReferenceDrivenDensity(asset.Manifest))
            AddGate(health, "density", () => ValidateDensityEvidence(asset, policy));
        AddGate(health, "source", () =>
        {
            string source = ValidateSource(asset);
            if (policy.Version == 3 && poseAuthored)
                _ = context.PosePlan(
                    asset,
                    allowProvisional: true);
            return source;
        });
        HeroVoxelProvider.CompiledAsset? compiled = null;
        AddGate(health, "generation", () =>
        {
            compiled = context.Compile(
                asset,
                allowProvisional: true);
            if (asset.Manifest.Kind == "avatar")
                ValidateRigidBodyAvatar(compiled.Compilation);
            else if (asset.Manifest.Kind == "equipment")
                ValidateEquipmentCompositionFrame(
                    compiled.Compilation,
                    asset.Manifest.Attachment ?? throw new InvalidDataException("Equipment attachment metadata is missing."));
            else
            {
                ModelFoundation.ValidateGeneralRoot(
                    compiled.Compilation);
                _ = ModelFoundation.ResolveInterfaces(
                    asset.Manifest,
                    compiled.Compilation);
            }

            PopulateInterfaceProjection(
                health,
                asset.Manifest,
                compiled.Compilation);

            if (poseAuthored)
            {
                PoseProfileCoverage animationCoverage =
                    PoseProfileCoverage.Evaluate(
                        poseProfiles,
                        asset.Manifest,
                        compiled.Compilation.Animations);
                PopulateAssetProjection(
                    health,
                    compiled.Compilation,
                    poseProfiles,
                    animationCoverage,
                    quality: null);
                animationCoverage.RequireComplete(asset.Manifest.Id);
                PoseProfileQuality animationQuality =
                    PoseProfileQuality.Evaluate(
                        poseProfiles,
                        asset.Manifest,
                        compiled.Compilation);
                PopulateAssetProjection(
                    health,
                    compiled.Compilation,
                    poseProfiles,
                    animationCoverage,
                    animationQuality);
                if (!animationQuality.Complete)
                {
                    throw new InvalidDataException(
                        $"Pose choreography is invalid for '{asset.Manifest.Id}': " +
                        string.Join("; ", animationQuality.InvalidTakes.Concat(
                            animationQuality.DuplicateTakes)));
                }
            }
            else
            {
                if (compiled.Compilation.Animations.Count != 0)
                    throw new InvalidDataException(
                        $"Static model '{asset.Manifest.Id}' cannot publish authored animations without poseProfile.");
                health.PoseCoverageComplete = true;
            }

            ReferenceContract reference = ContractYaml.Load<ReferenceContract>(
                Path.Combine(asset.ReferenceDirectory, "reference.yaml"));
            ValidateCompiledRequiredParts(
                reference,
                compiled.Compilation);
            ValidateGeneratedArtifacts(
                asset,
                compiled);
            return compiled.GeneratedVoxPath;
        });
        AddGate(health, "hand-grip", () =>
        {
            compiled ??= context.Compile(
                asset,
                allowProvisional: true);
            ValidateHandEquipmentGripContract(
                asset.Manifest,
                compiled.Compilation);
            return string.Equals(
                asset.Manifest.Attachment?.Capability,
                "Hand",
                StringComparison.Ordinal)
                ? "Grip.Primary"
                : null;
        });
        if (poseAuthored)
        {
            AddGate(health, "pose-proof", () =>
            {
                compiled ??= context.Compile(
                    asset,
                    allowProvisional: true);
                if (policy.Version == 3)
                    _ = context.PosePlan(
                        asset,
                        allowProvisional: false);
                return ValidatePoseReview(
                    asset,
                    compiled,
                    poseProfiles);
            });
        }
        AddGate(health, "proof", () => ValidateProof(asset));
        AddGate(health, "budget", () =>
        {
            compiled ??= context.Compile(
                asset,
                allowProvisional: true);
            int voxels = compiled.Compilation.Parts.Sum(x => x.Voxels.Count);
            ValidatePublicationBudget(voxels, compiled.Compilation.Parts.Count, policy.Budget);
            return $"{voxels} voxels, {compiled.Compilation.Parts.Count} parts";
        });

        health.BasePublished = health.Gates.All(x => x.Passed);
        health.Published = health.BasePublished;
        health.FailedGate = health.Gates.FirstOrDefault(x => !x.Passed)?.Id;
        return health;
    }

    private void AddGate(AssetHealth health, string id, Func<string?> action)
    {
        if (health.Gates.Any(x => !x.Passed))
        {
            health.Gates.Add(new GateResult(id, false, "Blocked by earlier gate."));
            return;
        }
        try
        {
            health.Gates.Add(new GateResult(id, true, "PASS", NormalizeEvidence(action())));
        }
        catch (Exception ex)
        {
            health.Gates.Add(new GateResult(id, false, ex.Message));
        }
    }

    private string? NormalizeEvidence(string? evidence)
    {
        if (string.IsNullOrWhiteSpace(evidence) || !Path.IsPathRooted(evidence))
            return evidence;

        string full = Path.GetFullPath(evidence);
        string rootPrefix = _root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!full.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
            return evidence;

        return Path.GetRelativePath(_root, full).Replace('\\', '/');
    }

    private string ValidateManifest(AssetRecord asset)
    {
        AssetManifest m = asset.Manifest;
        ResolveReferenceStyle(m.Style.Family, m);
        return asset.ManifestPath;
    }

    private string ValidateReference(AssetRecord asset)
    {
        string auditPath = Path.Combine(asset.ReferenceDirectory, "audit.generated.json");
        if (!File.Exists(auditPath))
            throw new InvalidDataException("Reference audit evidence is missing.");
        ReferenceContract contract = ValidateReferenceContractStructure(asset);
        if (contract.Version == 3)
        {
            ValidateTargetProvenance(asset);
            ValidateFidelityAudit(asset);
        }

        ReferenceStyleAuthority style = ResolveReferenceStyle(
            asset.Manifest.Style.Family,
            asset.Manifest);
        VerifyAudit(
            asset.ReferenceDirectory,
            auditPath,
            "reference",
            EnumerateReferenceFiles(asset));
        VerifyReferenceProvenance(auditPath, style);
        return auditPath;
    }

    internal ReferenceContract ValidateReferenceContractStructure(AssetRecord asset)
    {
        string contractPath = Path.Combine(asset.ReferenceDirectory, "reference.yaml");
        if (!File.Exists(contractPath))
            throw new InvalidDataException("Reference contract is missing.");

        ReferenceContract contract = ContractYaml.Load<ReferenceContract>(contractPath);
        if (contract.Version is not (2 or 3))
            throw new InvalidDataException(
                "Reference contract must use version 2 legacy or version 3 target-driven authority.");
        if (contract.RequiredParts.Count == 0 ||
            contract.RequiredParts.Distinct(StringComparer.Ordinal).Count() != contract.RequiredParts.Count)
            throw new InvalidDataException("RequiredParts must be non-empty and unique.");

        ValidateReferenceMapping(asset, contract);
        string composition = ResolveContained(
            asset.ReferenceDirectory,
            contract.Composition,
            "Composition Sheet");
        PngInfo compositionInfo = ReadPngInfo(composition);
        if ((long)compositionInfo.Width * 2 != (long)compositionInfo.Height * 3)
            throw new InvalidDataException("Composition Sheet PNG must use exact 3:2 aspect ratio.");
        foreach (string part in contract.RequiredParts)
            ReadPngInfo(ResolveContained(
                asset.ReferenceDirectory,
                contract.PartSheets[part],
                $"Part Sheet '{part}'"));

        if (contract.Version == 2)
        {
            if (contract.Target != null || !string.IsNullOrWhiteSpace(contract.Fidelity))
                throw new InvalidDataException(
                    "Reference contract version 2 cannot declare target-driven fields.");
            return contract;
        }

        if (contract.Target == null)
            throw new InvalidDataException(
                "Reference contract version 3 requires a Product Target mapping.");
        if (string.IsNullOrWhiteSpace(contract.Target.Image) ||
            string.IsNullOrWhiteSpace(contract.Target.Provenance) ||
            string.IsNullOrWhiteSpace(contract.Fidelity))
            throw new InvalidDataException(
                "Reference contract version 3 requires target image, target provenance, and fidelity mappings.");

        string targetImage = ResolveContained(
            asset.ReferenceDirectory,
            contract.Target.Image,
            "Product Target");
        if (!string.Equals(Path.GetExtension(targetImage), ".png", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Product Target must be a PNG file.");
        ReadPngInfo(targetImage);

        string provenance = ResolveContained(
            asset.ReferenceDirectory,
            contract.Target.Provenance,
            "Product Target provenance");
        string fidelity = ResolveContained(
            asset.ReferenceDirectory,
            contract.Fidelity,
            "Target fidelity evidence");
        if (!string.Equals(Path.GetExtension(provenance), ".json", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(Path.GetExtension(fidelity), ".json", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException(
                "Product Target provenance and fidelity evidence must be JSON files.");
        if (!File.Exists(provenance))
            throw new InvalidDataException("Product Target provenance is missing.");
        if (!File.Exists(fidelity))
            throw new InvalidDataException("Target fidelity evidence is missing.");

        string[] allAuthorityPaths = new[]
        {
            targetImage,
            provenance,
            fidelity,
            composition
        }.Concat(contract.RequiredParts.Select(part =>
            ResolveContained(
                asset.ReferenceDirectory,
                contract.PartSheets[part],
                $"Part Sheet '{part}'"))).ToArray();
        if (allAuthorityPaths.Distinct(StringComparer.OrdinalIgnoreCase).Count() != allAuthorityPaths.Length)
            throw new InvalidDataException(
                "Target, provenance, fidelity, Composition, and Part mappings must resolve to unique files.");

        return contract;
    }

    internal static void ValidateHandEquipmentGripContract(
        AssetManifest manifest,
        VoxelCompilation compilation)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentNullException.ThrowIfNull(compilation);
        if (!string.Equals(manifest.Kind, "equipment", StringComparison.Ordinal) ||
            !string.Equals(
                manifest.Attachment?.Capability,
                "Hand",
                StringComparison.Ordinal))
        {
            return;
        }

        if (!compilation.Sockets.Any(socket =>
                string.Equals(
                    socket.Name,
                    "Grip.Primary",
                    StringComparison.Ordinal)))
        {
            throw new InvalidDataException(
                $"Hand equipment '{manifest.Id}' must publish exact socket 'Grip.Primary'; " +
                "Mount remains attachment authority and is not a grip fallback.");
        }
    }

    internal static void ValidateCompiledRequiredParts(
        ReferenceContract reference,
        VoxelCompilation compilation)
    {
        ArgumentNullException.ThrowIfNull(reference);
        ArgumentNullException.ThrowIfNull(compilation);
        var compiled = compilation.Parts
            .Select(part => part.Name)
            .ToHashSet(StringComparer.Ordinal);
        string[] missing = reference.RequiredParts
            .Where(part => !compiled.Contains(part))
            .OrderBy(part => part, StringComparer.Ordinal)
            .ToArray();
        if (missing.Length != 0)
        {
            throw new InvalidDataException(
                "Compiled assembly is missing accepted RequiredParts: " +
                string.Join(", ", missing));
        }
    }

    internal ReferenceTargetProvenance ValidateTargetProvenance(AssetRecord asset)
    {
        ReferenceContract contract = ValidateReferenceContractStructure(asset);
        if (contract.Version != 3 || contract.Target == null)
            throw new InvalidDataException(
                "Product Target provenance applies only to reference contract version 3.");

        string targetPath = ResolveContained(
            asset.ReferenceDirectory,
            contract.Target.Image,
            "Product Target");
        string provenancePath = ResolveContained(
            asset.ReferenceDirectory,
            contract.Target.Provenance,
            "Product Target provenance");
        ReferenceTargetProvenance provenance =
            JsonSerializer.Deserialize<ReferenceTargetProvenance>(
                File.ReadAllText(provenancePath),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("Product Target provenance is invalid.");

        if (provenance.Version is not (1 or 2 or ReferenceTargetProvenance.AcquisitionNeutralVersion))
            throw new InvalidDataException(
                "Product Target provenance must use version 1, 2, or 3.");
        if (!IsSha256(provenance.TargetSha256))
            throw new InvalidDataException("Product Target provenance targetSha256 is invalid.");
        string targetHash = EvidenceHash.HashFile(targetPath);
        if (!string.Equals(
                targetHash,
                provenance.TargetSha256,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Product Target provenance is stale for target.png.");

        if (provenance.Version == ReferenceTargetProvenance.AcquisitionNeutralVersion)
        {
            if (string.Equals(
                    provenance.Origin,
                    ReferenceTargetProvenance.RepositoryAuthoredOrigin,
                    StringComparison.Ordinal))
            {
                if (provenance.Source != null)
                    throw new InvalidDataException(
                        "Repository-authored Product Target provenance cannot declare imported source evidence.");

                ValidateTargetStyleProvenance(
                    asset,
                    provenance,
                    "repository-authored");
                return provenance;
            }

            if (string.Equals(
                    provenance.Origin,
                    ReferenceTargetProvenance.ImportedOrigin,
                    StringComparison.Ordinal))
            {
                if (!string.IsNullOrWhiteSpace(provenance.TargetStyleAuthoritySha256) ||
                    provenance.TargetStyleSha256 is { Count: > 0 })
                    throw new InvalidDataException(
                        "Imported Product Target provenance cannot declare repository-authored style authority.");

                ValidateImportedTargetSourceProvenance(asset, provenance, targetHash);
                return provenance;
            }

            throw new InvalidDataException(
                "Product Target provenance v3 origin must be 'repository-authored' or 'imported'.");
        }

        if (string.Equals(provenance.Origin, "generated", StringComparison.Ordinal))
        {
            if (provenance.Source != null)
                throw new InvalidDataException(
                    "Generated Product Target provenance cannot declare imported source evidence.");
            if (provenance.Version == 1 && provenance.Generator != null)
                throw new InvalidDataException(
                    "Generated Product Target provenance v1 cannot declare generator evidence.");
            if (provenance.Version == 2)
            {
                ReferenceTargetGeneratorProvenance generator = provenance.Generator
                    ?? throw new InvalidDataException(
                        "Generated Product Target provenance v2 requires image-model generator evidence.");
                if (!string.Equals(generator.Kind, "image-model", StringComparison.Ordinal))
                    throw new InvalidDataException(
                        "Generated Product Target provenance v2 generator kind must be 'image-model'.");
                if (string.IsNullOrWhiteSpace(generator.Provider) ||
                    string.IsNullOrWhiteSpace(generator.Model))
                    throw new InvalidDataException(
                        "Generated Product Target provenance v2 requires nonempty provider and model.");
                if (generator.Request == null ||
                    string.IsNullOrWhiteSpace(generator.Request.Path) ||
                    !IsSha256(generator.Request.Sha256))
                    throw new InvalidDataException(
                        "Generated Product Target provenance v2 requires request path/hash evidence.");

                string requestPath = ResolveContained(
                    asset.ReferenceDirectory,
                    generator.Request.Path,
                    "Product Target generation request");
                if (!File.Exists(requestPath))
                    throw new InvalidDataException(
                        "Product Target generation request is missing.");
                string requestHash = EvidenceHash.HashFile(requestPath);
                if (!string.Equals(
                        requestHash,
                        generator.Request.Sha256,
                        StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException(
                        "Product Target generation request provenance is stale.");
            }

            ValidateTargetStyleProvenance(asset, provenance, "generated");
            return provenance;
        }

        if (string.Equals(
                provenance.Origin,
                ReferenceTargetProvenance.ImportedOrigin,
                StringComparison.Ordinal))
        {
            if (provenance.Version != 1)
                throw new InvalidDataException(
                    "Imported Product Target provenance must use version 1 unless it uses acquisition-neutral version 3.");
            if (provenance.Generator != null)
                throw new InvalidDataException(
                    "Imported Product Target provenance v1 cannot declare generator evidence.");
            if (!string.IsNullOrWhiteSpace(provenance.TargetStyleAuthoritySha256) ||
                provenance.TargetStyleSha256 is { Count: > 0 })
                throw new InvalidDataException(
                    "Imported Product Target provenance cannot declare generated style authority.");

            ValidateImportedTargetSourceProvenance(asset, provenance, targetHash);
            return provenance;
        }

        throw new InvalidDataException(
            "Product Target provenance origin must be 'generated', 'repository-authored', or 'imported'.");
    }

    private void ValidateTargetStyleProvenance(
        AssetRecord asset,
        ReferenceTargetProvenance provenance,
        string originLabel)
    {
        ReferenceStyleAuthority targetStyle =
            ResolveReferenceStyle(
                asset.Manifest.Style.Family,
                asset.Manifest,
                targetAuthority: true);
        string expectedAuthority = BuildStyleAuthoritySha256(targetStyle);
        if (!IsSha256(provenance.TargetStyleAuthoritySha256) ||
            !string.Equals(
                provenance.TargetStyleAuthoritySha256,
                expectedAuthority,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException(
                $"Product Target {originLabel} style authority is stale.");

        Dictionary<string, string> expectedHashes = BuildStyleHashes(targetStyle);
        if (provenance.TargetStyleSha256 == null ||
            provenance.TargetStyleSha256.Count != expectedHashes.Count ||
            expectedHashes.Any(pair =>
                !provenance.TargetStyleSha256.TryGetValue(pair.Key, out string? actual) ||
                !string.Equals(actual, pair.Value, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidDataException(
                $"Product Target {originLabel} style evidence is stale.");
    }

    private void ValidateImportedTargetSourceProvenance(
        AssetRecord asset,
        ReferenceTargetProvenance provenance,
        string targetHash)
    {
        if (provenance.Source == null ||
            string.IsNullOrWhiteSpace(provenance.Source.Path) ||
            !IsSha256(provenance.Source.Sha256) ||
            provenance.Source.Relation is not ("exact" or "canonical-derivative"))
            throw new InvalidDataException(
                "Imported Product Target provenance requires source path/hash and exact or canonical-derivative relation.");

        string sourcePath = ResolveContained(
            asset.ReferenceDirectory,
            provenance.Source.Path,
            "Product Target imported source");
        if (!File.Exists(sourcePath))
            throw new InvalidDataException("Product Target imported source is missing.");
        string sourceHash = EvidenceHash.HashFile(sourcePath);
        if (!string.Equals(
                sourceHash,
                provenance.Source.Sha256,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException(
                "Product Target imported source provenance is stale.");
        if (string.Equals(provenance.Source.Relation, "exact", StringComparison.Ordinal) &&
            !string.Equals(sourceHash, targetHash, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException(
                "Exact imported Product Target must match the source bytes.");
    }

    internal ReferenceFidelityAudit ValidateFidelityAudit(AssetRecord asset)
    {
        ReferenceContract contract = ValidateReferenceContractStructure(asset);
        if (contract.Version != 3 || contract.Target == null)
            throw new InvalidDataException(
                "Target fidelity evidence applies only to reference contract version 3.");

        string fidelityPath = ResolveContained(
            asset.ReferenceDirectory,
            contract.Fidelity,
            "Target fidelity evidence");
        ReferenceFidelityAudit audit =
            JsonSerializer.Deserialize<ReferenceFidelityAudit>(
                File.ReadAllText(fidelityPath),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("Target fidelity evidence is invalid.");

        if (audit.Version != 1)
            throw new InvalidDataException("Target fidelity evidence must use version 1.");

        string expectedTargetPath = contract.Target.Image.Replace('\\', '/');
        if (!string.Equals(audit.Target.Path, expectedTargetPath, StringComparison.Ordinal))
            throw new InvalidDataException(
                "Target fidelity evidence must reference the declared Product Target exactly.");
        if (!IsSha256(audit.Target.Sha256))
            throw new InvalidDataException(
                "Target fidelity Product Target hash is invalid.");
        string targetPath = ResolveContained(
            asset.ReferenceDirectory,
            contract.Target.Image,
            "Product Target");
        if (!string.Equals(
                EvidenceHash.HashFile(targetPath),
                audit.Target.Sha256,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException(
                "Target fidelity Product Target evidence is stale.");

        string[] expectedSheets = new[] { contract.Composition }
            .Concat(contract.RequiredParts.Select(part => contract.PartSheets[part]))
            .Select(path => path.Replace('\\', '/'))
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToArray();
        string[] actualSheets = audit.Sheets.Keys
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToArray();
        if (!expectedSheets.SequenceEqual(actualSheets, StringComparer.Ordinal))
            throw new InvalidDataException(
                "Target fidelity evidence must cover exactly the declared Composition and Part Sheets.");

        string[] requiredCriteria = RequiredFidelityCriteria
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToArray();
        foreach (string relative in expectedSheets)
        {
            ReferenceFidelitySheetEvidence evidence = audit.Sheets[relative];
            if (!IsSha256(evidence.Sha256))
                throw new InvalidDataException(
                    $"Target fidelity sheet hash is invalid for '{relative}'.");

            string path = ResolveContained(
                asset.ReferenceDirectory,
                relative,
                "Target fidelity audited sheet");
            if (!string.Equals(
                    EvidenceHash.HashFile(path),
                    evidence.Sha256,
                    StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException(
                    $"Target fidelity evidence is stale for '{relative}'.");

            string[] actualCriteria = evidence.Criteria.Keys
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToArray();
            if (!requiredCriteria.SequenceEqual(actualCriteria, StringComparer.Ordinal))
                throw new InvalidDataException(
                    $"Target fidelity criteria for '{relative}' must match the required criteria exactly.");
            foreach (string criterion in RequiredFidelityCriteria)
                if (!string.Equals(
                        evidence.Criteria[criterion],
                        "pass",
                        StringComparison.Ordinal))
                    throw new InvalidDataException(
                        $"Target fidelity criterion '{criterion}' failed for '{relative}'.");
        }

        return audit;
    }

    private static bool IsSha256(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length != 64)
            return false;
        foreach (char c in value)
            if (!Uri.IsHexDigit(c))
                return false;
        return true;
    }

    private static string? ReadTopLevelYamlScalar(string yaml, string key)
    {
        string prefix = key + ":";
        foreach (string raw in yaml.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n'))
        {
            if (raw.Length == 0 || char.IsWhiteSpace(raw[0]) ||
                !raw.StartsWith(prefix, StringComparison.Ordinal))
                continue;

            string value = raw[prefix.Length..].Trim();
            if (value.Length == 0)
                return null;
            return value.Trim('"', '\'');
        }
        return null;
    }

    private static string ValidateSource(AssetRecord asset)
    {
        string spec = asset.SourceBase + ".voxel.yaml";
        if (!File.Exists(spec) || !File.Exists(asset.PalettePath))
            throw new InvalidDataException("Authoritative VoxelSpec or palette is missing.");
        if (IsReferenceDrivenDensity(asset.Manifest))
        {
            string evidencePath = Path.Combine(asset.RootDirectory, "Density", "evidence.generated.json");
            ReferenceDensityEvidence evidence =
                JsonSerializer.Deserialize<ReferenceDensityEvidence>(File.ReadAllText(evidencePath), JsonOptions)
                ?? throw new InvalidDataException("Density evidence is invalid.");
            if (!evidence.SelectedVpu.HasValue)
                throw new InvalidDataException("Density evidence has no selected VPU.");
            string? vpuText = ReadTopLevelYamlScalar(File.ReadAllText(spec), "voxelsPerUnit");
            if (!int.TryParse(vpuText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int sourceVpu) || sourceVpu <= 0)
                throw new InvalidDataException("Authoritative VoxelSpec voxelsPerUnit is invalid.");
            if (sourceVpu != evidence.SelectedVpu.Value)
                throw new InvalidDataException($"Authoritative VoxelSpec VPU {sourceVpu} does not match selected density VPU {evidence.SelectedVpu.Value}.");
        }
        return spec;
    }

    private string ValidatePoseReview(
        AssetRecord asset,
        HeroVoxelProvider.CompiledAsset compiled,
        PoseProfilePolicy poseProfiles)
    {
        string path = Path.Combine(
            asset.ProofDirectory,
            "Pose",
            "review.generated.json");
        if (!File.Exists(path))
            throw new InvalidDataException(
                "Required pose review evidence is missing.");
        PoseReviewEvidence evidence =
            JsonSerializer.Deserialize<PoseReviewEvidence>(
                File.ReadAllText(path),
                JsonOptions)
            ?? throw new InvalidDataException(
                "Pose review evidence is invalid.");
        if (evidence.Version is not (1 or 2) ||
            !string.Equals(
                evidence.Outcome,
                "pass",
                StringComparison.Ordinal))
            throw new InvalidDataException(
                "Pose review evidence is not an accepted review version.");
        string profile =
            asset.Manifest.PoseProfile
            ?? throw new InvalidDataException(
                "Pose profile is required.");
        if (!string.Equals(
                evidence.PoseProfile,
                profile,
                StringComparison.Ordinal))
            throw new InvalidDataException(
                "Pose review profile is stale.");
        bool poseManaged =
            File.Exists(PoseCompositionProvenance.PathFor(asset)) ||
            LoadStorePolicy().Version == 3;
        if (poseManaged)
        {
            string poseComposition =
                PoseCompositionProvenance.PathFor(asset);
            if (!File.Exists(poseComposition) ||
                evidence.PoseCompositionSha256 !=
                EvidenceHash.HashFile(poseComposition))
                throw new InvalidDataException(
                    "Pose review pose composition hash is stale.");
            string visualReview =
                Path.Combine(
                    asset.ProofDirectory,
                    "Pose",
                    "visual-review.accepted.json");
            if (!File.Exists(visualReview) ||
                !IsSha256(evidence.VisualReviewSha256) ||
                !string.Equals(
                    evidence.VisualReviewSha256,
                    EvidenceHash.HashFile(visualReview),
                    StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException(
                    "Pose review visual judgment is missing or stale.");
        }

        HeroVoxelProvider.Resolution provider = _provider.Resolve();
        string generatedAnimation = compiled.GeneratedAnimationPath
            ?? throw new InvalidDataException(
                "Pose review requires generated animation output.");
        var expectedHashes = new List<(string Actual, string Expected, string Label)>
        {
            (evidence.ManifestSha256, EvidenceHash.HashFile(asset.ManifestPath), "manifest"),
            (evidence.PaletteSha256, EvidenceHash.HashFile(asset.PalettePath), "palette"),
            (evidence.GeneratedAnimationSha256, EvidenceHash.HashFile(generatedAnimation), "generated animation")
        };
        if (evidence.Version >= 2)
        {
            expectedHashes.Add(
                (
                    evidence.PoseProfilesSha256,
                    poseProfiles.AuthoritySha256(
                        asset.Manifest),
                    "selected pose profile authority"));
        }
        if (!poseManaged)
            expectedHashes.Add(
                (evidence.SourceSha256,
                 EvidenceHash.HashFile(asset.SourceBase + ".voxel.yaml"),
                 "source"));
        foreach ((string actual, string expected, string label) in expectedHashes)
        {
            if (!string.Equals(
                    actual,
                    expected,
                    StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException(
                    $"Pose review {label} hash is stale.");
        }
        if (!string.Equals(
                evidence.HeroStudioRevision,
                PoseWorkflow.ResolvePoseAuthorityRevision(provider.Lock),
                StringComparison.Ordinal) ||
            !string.Equals(
                evidence.HeroVoxelWorkflowSha256,
                provider.Lock.WorkflowSha256,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException(
                "Pose review provider identity is stale.");

        string[] expectedClips = compiled.Compilation.Animations
            .Select(x => x.Name)
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToArray();
        string[] reviewedClips = evidence.ReviewedPoses
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToArray();
        if (!expectedClips.SequenceEqual(
                reviewedClips,
                StringComparer.Ordinal))
            throw new InvalidDataException(
                "Pose review does not cover the exact current clip inventory.");
        foreach (string clip in expectedClips)
        {
            if (!evidence.PoseCheckpoints.TryGetValue(
                    clip,
                    out List<string>? checkpoints) ||
                checkpoints.Count < 2 ||
                checkpoints.Any(x =>
                    !x.StartsWith(
                        asset.Manifest.Id + "__" + clip + "__",
                        StringComparison.Ordinal)))
                throw new InvalidDataException(
                    $"Pose review checkpoints are incomplete for '{clip}'.");
        }
        if (poseManaged)
        {
            IReadOnlyList<PreviewPlanPoseFamily> comparisons =
                BuildPreviewComparisons(
                    compiled.Compilation.Animations,
                    poseProfiles);
            if (evidence.PoseFamilyComparisonCheckpoints == null ||
                evidence.PoseFamilyComparisonCheckpoints.Count !=
                comparisons.Count)
                throw new InvalidDataException(
                    "Pose review comparative family evidence is incomplete.");
            foreach (PreviewPlanPoseFamily comparison in comparisons)
            {
                if (!evidence.PoseFamilyComparisonCheckpoints.TryGetValue(
                        comparison.Family,
                        out List<string>? actual))
                    throw new InvalidDataException(
                        $"Pose review is missing comparative evidence for '{comparison.Family}'.");
                string[] expected =
                    PoseVisualReview.ExpectedCheckpoints(
                            asset.Manifest.Id,
                            comparison)
                        .OrderBy(x => x, StringComparer.Ordinal)
                        .ToArray();
                if (!actual.OrderBy(x => x, StringComparer.Ordinal)
                        .SequenceEqual(
                            expected,
                            StringComparer.Ordinal))
                    throw new InvalidDataException(
                        $"Pose review comparative evidence is stale for '{comparison.Family}'.");
            }
        }
        if (!IsSha256(evidence.CaptureReportSha256) ||
            evidence.CaptureImageSha256.Count == 0 ||
            evidence.CaptureImageSha256.Values.Any(x => !IsSha256(x)))
            throw new InvalidDataException(
                "Pose review capture hashes are invalid.");

        PoseProfileCoverage coverage =
            PoseProfileCoverage.Evaluate(
                poseProfiles,
                asset.Manifest,
                compiled.Compilation.Animations);
        coverage.RequireComplete(asset.Manifest.Id);
        PoseProfileQuality quality =
            PoseProfileQuality.Evaluate(
                poseProfiles,
                asset.Manifest,
                compiled.Compilation);
        if (!quality.Complete)
            throw new InvalidDataException(
                "Pose review references choreography that no longer passes mechanical quality.");
        return path;
    }

    private string ValidateProof(AssetRecord asset)
    {
        string standalone = Path.Combine(asset.ProofDirectory, "Standalone");
        string parts = Path.Combine(asset.ProofDirectory, "Parts", "parts", "manifest.json");
        string audit = Path.Combine(asset.ProofDirectory, "audit.generated.json");
        foreach (string file in new[]
                 {
                     Path.Combine(standalone, "hero.png"),
                     Path.Combine(standalone, "front.png"),
                     Path.Combine(standalone, "preview-poses.json"),
                     parts,
                     audit
                 })
            if (!File.Exists(file))
                throw new InvalidDataException($"Required proof missing: {Path.GetRelativePath(asset.RootDirectory, file)}");
        VerifyAudit(
            asset.RootDirectory,
            audit,
            "proof",
            EnumerateProofInputs(asset),
            new[]
            {
                Path.GetRelativePath(
                        asset.RootDirectory,
                        Path.Combine(
                            _root,
                            "Store",
                            "pose-profiles.yaml"))
                    .Replace('\\', '/')
            });
        return audit;
    }

    internal sealed record CompatibilitySample(
        string Label,
        string BodyClip,
        float BodyPhase,
        string EquipmentClip,
        float EquipmentPhase);
    private sealed record SlotAddress(
        string Capability,
        string Side,
        int Instance,
        CompiledSocket Socket);
    internal static IReadOnlyList<CompatibilitySample> BuildCompatibilitySamples(
        VoxelCompilation avatar,
        VoxelCompilation equipment)
    {
        CompiledAnimationClip bodyIdle =
            RequireFamilyClip(
                avatar,
                "Idle");
        CompiledAnimationClip equipmentIdle =
            RequireFamilyClip(
                equipment,
                "Idle");
        var samples = new List<CompatibilitySample>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        void Add(
            string label,
            string bodyClip,
            float bodyPhase,
            string equipmentClip,
            float equipmentPhase)
        {
            string key = string.Create(
                CultureInfo.InvariantCulture,
                $"{bodyClip}@{bodyPhase:0.####}|{equipmentClip}@{equipmentPhase:0.####}");
            if (seen.Add(key))
                samples.Add(new CompatibilitySample(
                    label,
                    bodyClip,
                    bodyPhase,
                    equipmentClip,
                    equipmentPhase));
        }

        foreach (CompiledAnimationClip clip in avatar.Animations
                     .OrderBy(x => x.Name, StringComparer.Ordinal))
        {
            foreach (float phase in CompatibilityPhases(clip))
                Add("body:" + clip.Name, clip.Name, phase, equipmentIdle.Name, 0.5f);
        }
        foreach (CompiledAnimationClip clip in equipment.Animations
                     .OrderBy(x => x.Name, StringComparer.Ordinal))
        {
            foreach (float phase in CompatibilityPhases(clip))
                Add("equipment:" + clip.Name, bodyIdle.Name, 0.5f, clip.Name, phase);
        }

        CompiledAnimationClip? movingReference =
            avatar.Animations
                .Where(clip => clip.Loop)
                .OrderByDescending(PositionTravelSquared)
                .ThenBy(clip => clip.Name, StringComparer.Ordinal)
                .FirstOrDefault();
        if (movingReference != null)
        {
            foreach (CompiledAnimationClip releasedPose in
                     equipment.Animations
                         .Where(clip =>
                             clip.ReferenceInfluence != null &&
                             clip.ReferenceInfluence.Keys.Any(
                                 key => key.Value < 0.9999f))
                         .OrderBy(
                             clip => clip.Name,
                             StringComparer.Ordinal))
            {
                foreach (float phase in
                         new[] { 0.25f, 0.5f, 0.75f })
                {
                    Add(
                        "moving-reference:" + releasedPose.Name,
                        movingReference.Name,
                        phase,
                        releasedPose.Name,
                        phase);
                }
            }
        }
        return samples;
    }

    private static float[] CompatibilityPhases(CompiledAnimationClip clip) =>
        clip.Loop
            ? new[] { 0f, 0.25f, 0.5f, 0.75f }
            : new[] { 0f, 0.5f, 1f };

    private static float PositionTravelSquared(
        CompiledAnimationClip clip)
    {
        float maximum = 0f;
        foreach (CompiledAnimationTrack track in clip.Tracks)
        {
            if (track.Position == null ||
                track.Position.Keys.Count == 0)
            {
                continue;
            }

            Float3 origin = track.Position.Keys[0].Value;
            foreach (CompiledAnimationVectorKey key in
                     track.Position.Keys)
            {
                float dx = key.Value.X - origin.X;
                float dy = key.Value.Y - origin.Y;
                float dz = key.Value.Z - origin.Z;
                maximum = Math.Max(
                    maximum,
                    dx * dx + dy * dy + dz * dz);
            }
        }

        return maximum;
    }

    private static CompiledAnimationClip RequireExactClip(
        VoxelCompilation compilation,
        string name) =>
        compilation.Animations.SingleOrDefault(
            x => string.Equals(x.Name, name, StringComparison.Ordinal))
        ?? throw new InvalidDataException(
            $"Required exact animation clip '{name}' is unavailable.");

    private static CompiledAnimationClip RequireFamilyClip(
        VoxelCompilation compilation,
        string family) =>
        compilation.Animations
            .Where(x =>
                string.Equals(
                    x.Family,
                    family,
                    StringComparison.Ordinal))
            .OrderBy(
                x => x.Name,
                StringComparer.Ordinal)
            .FirstOrDefault()
        ?? throw new InvalidDataException(
            $"Required animation family '{family}' is unavailable.");

    private static string BuildPoseAuthoritySha256(
        PoseProfilePolicy policy,
        AssetManifest manifest)
    {
        var builder = new StringBuilder();
        builder.Append("assetKind=").Append(manifest.Kind).Append('\n');
        if (!ModelFoundation.IsPoseAuthored(manifest))
        {
            builder.Append("presentation=static\n");
        }
        else
        {
            PoseProfileDefinition profile = policy.Resolve(manifest);
            builder.Append("profile=").Append(manifest.PoseProfile).Append('\n');
            builder.Append("profileKind=").Append(profile.Kind).Append('\n');
            foreach (string form in profile.Forms.OrderBy(x => x, StringComparer.Ordinal))
                builder.Append("form=").Append(form).Append('\n');
            foreach (string family in profile.Required.OrderBy(x => x, StringComparer.Ordinal))
            {
                builder.Append("required=").Append(family).Append('|')
                    .Append(policy.LoopFor(family) ? "loop" : "once")
                    .Append('\n');
            }
            foreach (string family in profile.Optional.OrderBy(x => x, StringComparer.Ordinal))
            {
                builder.Append("optional=").Append(family).Append('|')
                    .Append(policy.LoopFor(family) ? "loop" : "once")
                    .Append('\n');
            }
        }

        return Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(builder.ToString())))
            .ToLowerInvariant();
    }

    internal static string BuildOwnedPartReferenceContractSha256(
        IEnumerable<ModelPhysicalInterface> parentSockets,
        VoxelCompilation childCompilation)
    {
        var builder = new StringBuilder();
        Dictionary<string, CompiledSocket> childSockets =
            childCompilation.Sockets.ToDictionary(
                socket => socket.Name,
                StringComparer.Ordinal);

        foreach (ModelPhysicalInterface parentSocket in parentSockets
                     .Where(socket => socket.IsParentSocket)
                     .GroupBy(socket => socket.Frame, StringComparer.Ordinal)
                     .Select(group => group.First())
                     .OrderBy(socket => socket.Frame, StringComparer.Ordinal))
        {
            builder.Append("parentSocket=")
                .Append(parentSocket.Frame)
                .Append('\n');            foreach (ModelOwnedPartReference reference in
                     parentSocket.PartReferences
                         .OrderBy(
                             item => item.RootPartName,
                             StringComparer.Ordinal)
                         .ThenBy(
                             item => item.PartAnchor,
                             StringComparer.Ordinal)
                         .ThenBy(
                             item => item.TargetSocket,
                             StringComparer.Ordinal))
            {
                builder.Append("reference=")
                    .Append(reference.RootPartName).Append('|')
                    .Append(reference.PartAnchor).Append('|')
                    .Append(reference.TargetSocket);
                if (childSockets.TryGetValue(
                        reference.TargetSocket,
                        out CompiledSocket? target))
                {
                    builder.Append('|')
                        .Append(target.ParentName)
                        .Append('|');
                    AppendCompiledTransform(builder, target.Transform);
                }
                else
                {
                    builder.Append("|missing");
                }
                builder.Append('\n');            }
        }

        return Convert.ToHexString(
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(builder.ToString())))
            .ToLowerInvariant();
    }

    private static void AppendCompiledTransform(
        StringBuilder builder,
        CompiledTransform transform)
    {
        builder.Append(transform.Translation.X).Append(',')
            .Append(transform.Translation.Y).Append(',')
            .Append(transform.Translation.Z).Append('|')
            .Append(transform.Rotation.X.ToString(
                "R",
                CultureInfo.InvariantCulture)).Append(',')
            .Append(transform.Rotation.Y.ToString(
                "R",
                CultureInfo.InvariantCulture)).Append(',')
            .Append(transform.Rotation.Z.ToString(
                "R",
                CultureInfo.InvariantCulture));
    }

    private List<CompatibilityResult> EvaluateCompatibility(
        IReadOnlyList<AssetRecord> assets,
        IReadOnlyDictionary<string, AssetHealth> health,
        EvaluationContext context,
        bool write,
        string? onlyAssetId = null)
    {
        var result = new List<CompatibilityResult>();
        PoseProfilePolicy poseProfiles = context.PoseProfiles;
        HeroVoxelProvider.Resolution providerResolution =
            context.ProviderResolution;
        AssetRecord[] equipmentAssets = assets
            .Where(x => x.Manifest.Kind == "equipment" && health[x.Manifest.Id].BasePublished)
            .OrderBy(x => x.Manifest.Id, StringComparer.Ordinal)
            .ToArray();
        VoxelCompilation Compile(AssetRecord asset) =>
            context.Compile(
                    asset,
                    allowProvisional: false)
                .Compilation;
        var validatedEquipmentIds =
            new HashSet<string>(StringComparer.Ordinal);

        foreach (AssetRecord avatar in assets
                     .Where(x => x.Manifest.Kind == "avatar" && health[x.Manifest.Id].BasePublished)
                     .OrderBy(x => x.Manifest.Id, StringComparer.Ordinal))
        {
            VoxelCompilation avatarCompilation =
                Compile(avatar);
            ValidateRigidBodyAvatar(avatarCompilation);
            poseProfiles.Resolve(avatar.Manifest);

            foreach (AssetRecord equipment in equipmentAssets)
            {
                if (onlyAssetId is not null &&
                    !string.Equals(
                        avatar.Manifest.Id,
                        onlyAssetId,
                        StringComparison.Ordinal) &&
                    !string.Equals(
                        equipment.Manifest.Id,
                        onlyAssetId,
                        StringComparison.Ordinal))
                    continue;

                VoxelCompilation equipmentCompilation =
                    Compile(equipment);
                AssetAttachment attachment =
                    equipment.Manifest.Attachment
                    ?? throw new InvalidDataException("Equipment attachment metadata is missing.");
                if (validatedEquipmentIds.Add(
                        equipment.Manifest.Id))
                {
                    ValidateEquipmentCompositionFrame(
                        equipmentCompilation,
                        attachment);
                    poseProfiles.Resolve(equipment.Manifest);
                }
                IReadOnlyList<CompatibilitySample> compatibilitySamples =
                    BuildCompatibilitySamples(
                        avatarCompilation,
                        equipmentCompilation);
                string evidencePath = Path.Combine(
                    avatar.ProofDirectory,
                    "Compatibility",
                    Sanitize(equipment.Manifest.Id) + ".json");
                string evidenceRef = NormalizeEvidence(evidencePath)!;
                var samples = new List<object>();
                SlotAddress[] compatibleSlots =
                    GetCompatibleSlots(
                        avatarCompilation,
                        attachment)
                    .ToArray();

                if (compatibleSlots.Length == 0)
                {
                    string detail =
                        $"Avatar does not expose a compatible '{attachment.Capability}' " +
                        $"slot for side policy '{attachment.Side}'.";
                    result.Add(new CompatibilityResult(
                        avatar.Manifest.Id,
                        equipment.Manifest.Id,
                        attachment.Capability,
                        string.Empty,
                        string.Empty,
                        string.Empty,
                        0f,
                        false,
                        detail,
                        evidenceRef));
                    samples.Add(new
                    {
                        passed = false,
                        detail
                    });
                }
                else
                {
                    int mountSocketIndex =
                        RequireSocketIndex(
                            equipmentCompilation,
                            attachment.Anchor);
                    Matrix4x4 mountBind =
                        VoxelCompiledPoseEvaluator.Evaluate(
                                equipmentCompilation,
                                null,
                                0f)
                            .GetSocketModelMatrix(mountSocketIndex);
                    if (!Matrix4x4.Invert(
                            mountBind,                            out Matrix4x4 inverseMountBind))
                    {
                        throw new InvalidDataException(
                            "Equipment Mount bind frame is singular.");
                    }

                    foreach (SlotAddress slot in compatibleSlots)
                    foreach (CompatibilitySample sample in compatibilitySamples)
                    {
                        CompiledAnimationClip bodyClip =
                            RequireExactClip(
                                avatarCompilation,
                                sample.BodyClip);
                        CompiledAnimationClip equipmentClip =
                            RequireExactClip(
                                equipmentCompilation,
                                sample.EquipmentClip);

                        int bodySocketIndex =
                            RequireSocketIndex(
                                avatarCompilation,
                                slot.Socket.Name);
                        CompatibilityPoseEvaluation pose =
                            EvaluateCompatibilityPose(
                                avatarCompilation,
                                bodyClip,
                                bodySocketIndex,
                                equipmentCompilation,
                                equipmentClip,
                                mountSocketIndex,
                                sample.BodyPhase,
                                sample.EquipmentPhase,
                                mountBind,
                                inverseMountBind);

                        result.Add(new CompatibilityResult(
                            avatar.Manifest.Id,
                            equipment.Manifest.Id,
                            attachment.Capability,
                            slot.Socket.Name,
                            slot.Side,
                            sample.Label,
                            sample.EquipmentPhase,
                            pose.Passed,
                            pose.Detail,
                            evidenceRef));
                        samples.Add(new
                        {
                            capability = attachment.Capability,
                            socket = slot.Socket.Name,
                            side = slot.Side,
                            caseName = sample.Label,
                            bodyClip = sample.BodyClip,
                            bodyPhase = sample.BodyPhase,
                            equipmentClip = sample.EquipmentClip,
                            equipmentPhase = sample.EquipmentPhase,
                            referenceInfluence =
                                SampleReferenceInfluence(
                                    equipmentClip,
                                    sample.EquipmentPhase),
                            bodySocketOrigin = Vector(MatrixOrigin(pose.BodySocket)),
                            attachmentReferenceOrigin =
                                Vector(MatrixOrigin(pose.AttachmentReference)),
                            evaluatedMountOrigin = Vector(MatrixOrigin(pose.EvaluatedMount)),
                            referenceError = pose.ReferenceError,
                            animatedMountDrift = pose.AnimatedMountDrift,
                            passed = pose.Passed,
                            detail = pose.Detail
                        });
                    }
                }

                string expectedEvidence =
                    JsonSerializer.Serialize(new
                    {
                        convention = CompatibilityEvidenceConvention,
                        provider = new
                        {
                            heroStudioRevision =
                                providerResolution.Lock.HeroStudioRevision,
                            workflowSha256 =
                                providerResolution.Lock.WorkflowSha256
                        },
                        inputs = new
                        {
                            avatarSourceSha256 =
                                context.HashFile(
                                    avatar.SourceBase + ".voxel.yaml"),
                            avatarPaletteSha256 =
                                context.HashFile(
                                    avatar.PalettePath),
                            equipmentSourceSha256 =
                                context.HashFile(
                                    equipment.SourceBase + ".voxel.yaml"),
                            equipmentPaletteSha256 =
                                context.HashFile(
                                    equipment.PalettePath),
                            avatarManifestSha256 =
                                context.HashFile(
                                    avatar.ManifestPath),
                            equipmentManifestSha256 =
                                context.HashFile(
                                    equipment.ManifestPath),
                            avatarPoseAuthoritySha256 =
                                BuildPoseAuthoritySha256(
                                    poseProfiles,
                                    avatar.Manifest),
                            equipmentPoseAuthoritySha256 =
                                BuildPoseAuthoritySha256(
                                    poseProfiles,
                                    equipment.Manifest)
                        },
                        profiles = new
                        {
                            avatar = avatar.Manifest.PoseProfile,
                            equipment = equipment.Manifest.PoseProfile
                        },
                        avatar = avatar.Manifest.Id,
                        equipment = equipment.Manifest.Id,
                        attachment = new
                        {
                            capability = attachment.Capability,
                            side = attachment.Side,
                            anchor = attachment.Anchor
                        },
                        samples
                    }, JsonOptions);

                if (write)
                {
                    Directory.CreateDirectory(
                        Path.GetDirectoryName(evidencePath)!);
                    if (!EvidenceHash.TextFileEquals(
                            evidencePath,
                            expectedEvidence))
                    {
                        File.WriteAllText(
                            evidencePath,
                            expectedEvidence);
                    }
                }
                else if (!EvidenceHash.TextFileEquals(
                             evidencePath,
                             expectedEvidence))
                {
                    string detail = File.Exists(evidencePath)
                        ? "Tracked compatibility evidence is stale or uses an obsolete convention."
                        : "Tracked compatibility evidence is missing.";
                    result.Add(new CompatibilityResult(
                        avatar.Manifest.Id,
                        equipment.Manifest.Id,
                        attachment.Capability,
                        string.Empty,
                        string.Empty,
                        string.Empty,
                        0f,
                        false,
                        detail,
                        evidenceRef));
                }            }
        }

        bool evaluateGeneralCompatibility =
            onlyAssetId is null ||
            assets.Any(asset =>
                string.Equals(
                    asset.Manifest.Id,
                    onlyAssetId,
                    StringComparison.Ordinal) &&
                asset.Manifest.Kind == "model");
        if (evaluateGeneralCompatibility)
        {
            EvaluateGeneralCompatibility(
                assets,
                health,
                write,
                context,
                result,
                onlyAssetId);
        }
        return result;
    }

    private void EvaluateGeneralCompatibility(
        IReadOnlyList<AssetRecord> assets,
        IReadOnlyDictionary<string, AssetHealth> health,
        bool write,
        EvaluationContext context,
        List<CompatibilityResult> result,
        string? onlyAssetId = null)
    {
        PoseProfilePolicy poseProfiles = context.PoseProfiles;
        HeroVoxelProvider.Resolution providerResolution =
            context.ProviderResolution;
        AssetRecord[] candidates = assets
            .Where(asset => health[asset.Manifest.Id].BasePublished)
            .OrderBy(asset => asset.Manifest.Id, StringComparer.Ordinal)
            .ToArray();
        VoxelCompilation Compile(AssetRecord asset) =>
            context.Compile(
                    asset,
                    allowProvisional: false)
                .Compilation;

        foreach (AssetRecord parent in candidates)
        {
            VoxelCompilation parentCompilation = Compile(parent);
            ModelPhysicalInterface[] parentSockets =
                ModelFoundation.ResolveInterfaces(parent.Manifest, parentCompilation)
                    .Where(item => item.IsParentSocket)
                    .ToArray();
            if (parentSockets.Length == 0)
                continue;

            foreach (AssetRecord child in candidates)
            {
                if (onlyAssetId is not null &&
                    !string.Equals(
                        parent.Manifest.Id,
                        onlyAssetId,
                        StringComparison.Ordinal) &&
                    !string.Equals(
                        child.Manifest.Id,
                        onlyAssetId,
                        StringComparison.Ordinal))
                    continue;
                if (parent.Manifest.Kind == "avatar" &&
                    child.Manifest.Kind == "equipment")
                    continue;
                if (parent.Manifest.Kind != "model" &&
                    child.Manifest.Kind != "model")
                    continue;

                VoxelCompilation childCompilation = Compile(child);
                ModelPhysicalInterface[] childAnchors =
                    ModelFoundation.ResolveInterfaces(child.Manifest, childCompilation)
                        .Where(item => !item.IsParentSocket)
                        .ToArray();
                var interfacePairs =
                    (from parentSocket in parentSockets
                     from childAnchor in childAnchors
                     where string.Equals(
                               parentSocket.Capability,
                               childAnchor.Capability,
                               StringComparison.Ordinal) &&
                           ModelFoundation.InterfaceSidesCompatible(
                               parentSocket.Side,
                               childAnchor.Side)
                     orderby parentSocket.Frame, childAnchor.Frame
                     select (Parent: parentSocket, Child: childAnchor))
                    .ToArray();
                if (interfacePairs.Length == 0)
                    continue;

                string evidencePath = Path.Combine(
                    parent.ProofDirectory,
                    "Compatibility",
                    Sanitize(child.Manifest.Id) + ".json");
                string evidenceRef = NormalizeEvidence(evidencePath)!;
                var evidenceSamples = new List<object>();

                foreach (var pair in interfacePairs)
                {
                    int parentSocketIndex = RequireSocketIndex(
                        parentCompilation,
                        pair.Parent.Frame);
                    int childAnchorIndex = RequireSocketIndex(
                        childCompilation,
                        pair.Child.Frame);
                    Matrix4x4 childAnchorBind =
                        VoxelCompiledPoseEvaluator.Evaluate(
                                childCompilation,
                                null,
                                0f)
                            .GetSocketModelMatrix(childAnchorIndex);
                    if (!Matrix4x4.Invert(
                            childAnchorBind,
                            out Matrix4x4 inverseChildAnchorBind))
                    {
                        throw new InvalidDataException(
                            $"Child anchor '{pair.Child.Frame}' on '{child.Manifest.Id}' is singular.");
                    }

                    var samples = new List<(
                        string Label,
                        CompiledAnimationClip? ParentClip,
                        float ParentPhase,
                        CompiledAnimationClip? ChildClip,
                        float ChildPhase)>
                    {
                        ("neutral", null, 0f, null, 0f)
                    };
                    samples.AddRange(parentCompilation.Animations
                        .OrderBy(clip => clip.Name, StringComparer.Ordinal)
                        .Select(clip => (
                            "parent:" + clip.Name,
                            (CompiledAnimationClip?)clip,
                            0.5f,
                            (CompiledAnimationClip?)null,
                            0f)));
                    samples.AddRange(childCompilation.Animations
                        .OrderBy(clip => clip.Name, StringComparer.Ordinal)
                        .Select(clip => (
                            "child:" + clip.Name,
                            (CompiledAnimationClip?)null,
                            0f,
                            (CompiledAnimationClip?)clip,
                            0.5f)));

                    foreach (var sample in samples)
                    {
                        CompatibilityPoseEvaluation pose =
                            EvaluateGenericCompatibilityPose(
                                parentCompilation,
                                sample.ParentClip,
                                parentSocketIndex,
                                childCompilation,
                                sample.ChildClip,
                                childAnchorIndex,
                                sample.ParentPhase,
                                sample.ChildPhase,
                                childAnchorBind,
                                inverseChildAnchorBind);
                        result.Add(new CompatibilityResult(
                            parent.Manifest.Id,
                            child.Manifest.Id,
                            pair.Parent.Capability,
                            pair.Parent.Frame,
                            pair.Parent.Side,
                            sample.Label,
                            sample.ChildPhase,
                            pose.Passed,
                            pose.Detail,
                            evidenceRef));
                        evidenceSamples.Add(new
                        {
                            capability = pair.Parent.Capability,
                            parentSocket = pair.Parent.Frame,
                            parentSide = pair.Parent.Side,
                            childAnchor = pair.Child.Frame,
                            childSide = pair.Child.Side,
                            caseName = sample.Label,
                            parentClip = sample.ParentClip?.Name,
                            parentPhase = sample.ParentPhase,
                            childClip = sample.ChildClip?.Name,
                            childPhase = sample.ChildPhase,
                            parentSocketOrigin = Vector(MatrixOrigin(pose.BodySocket)),
                            attachmentReferenceOrigin =
                                Vector(MatrixOrigin(pose.AttachmentReference)),
                            evaluatedAnchorOrigin = Vector(MatrixOrigin(pose.EvaluatedMount)),
                            referenceError = pose.ReferenceError,
                            animatedAnchorDrift = pose.AnimatedMountDrift,
                            passed = pose.Passed,
                            detail = pose.Detail
                        });
                    }
                }

                string expectedEvidence = JsonSerializer.Serialize(new
                {
                    convention = GeneralCompatibilityEvidenceConvention,
                    partReferenceContractSha256 =
                        BuildOwnedPartReferenceContractSha256(
                            interfacePairs.Select(pair => pair.Parent),
                            childCompilation),
                    provider = new
                    {
                        heroStudioRevision = providerResolution.Lock.HeroStudioRevision,
                        workflowSha256 = providerResolution.Lock.WorkflowSha256
                    },
                    inputs = new
                    {
                        parentSourceSha256 = context.HashFile(
                            parent.SourceBase + ".voxel.yaml"),
                        parentPaletteSha256 = context.HashFile(parent.PalettePath),
                        parentManifestSha256 = context.HashFile(parent.ManifestPath),
                        parentPoseAuthoritySha256 = BuildPoseAuthoritySha256(
                            poseProfiles,
                            parent.Manifest),
                        childSourceSha256 = context.HashFile(
                            child.SourceBase + ".voxel.yaml"),
                        childPaletteSha256 = context.HashFile(child.PalettePath),
                        childManifestSha256 = context.HashFile(child.ManifestPath),
                        childPoseAuthoritySha256 = BuildPoseAuthoritySha256(
                            poseProfiles,
                            child.Manifest)
                    },
                    parent = parent.Manifest.Id,
                    child = child.Manifest.Id,
                    samples = evidenceSamples
                }, JsonOptions);

                if (write)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(evidencePath)!);
                    if (!EvidenceHash.TextFileEquals(evidencePath, expectedEvidence))
                        File.WriteAllText(evidencePath, expectedEvidence);
                }
                else if (!EvidenceHash.TextFileEquals(evidencePath, expectedEvidence))
                {
                    string detail = File.Exists(evidencePath)
                        ? "Tracked compatibility evidence is stale or uses an obsolete convention."
                        : "Tracked compatibility evidence is missing.";
                    result.Add(new CompatibilityResult(
                        parent.Manifest.Id,
                        child.Manifest.Id,
                        interfacePairs[0].Parent.Capability,
                        string.Empty,
                        string.Empty,
                        string.Empty,
                        0f,
                        false,
                        detail,
                        evidenceRef));
                }
            }
        }
    }

    private static CompatibilityPoseEvaluation EvaluateGenericCompatibilityPose(
        VoxelCompilation parentCompilation,
        CompiledAnimationClip? parentClip,
        int parentSocketIndex,
        VoxelCompilation childCompilation,
        CompiledAnimationClip? childClip,
        int childAnchorIndex,
        float parentPhase,
        float childPhase,
        Matrix4x4 childAnchorBind,
        Matrix4x4 inverseChildAnchorBind)
    {
        Matrix4x4 parentSocket =
            VoxelCompiledPoseEvaluator.Evaluate(
                    parentCompilation,
                    parentClip,
                    parentPhase)
                .GetSocketModelMatrix(parentSocketIndex);
        Matrix4x4 attachmentReference =
            inverseChildAnchorBind * parentSocket;
        Matrix4x4 evaluatedAnchor =
            VoxelCompiledPoseEvaluator.Evaluate(
                    childCompilation,
                    childClip,
                    childPhase)
                .GetSocketModelMatrix(childAnchorIndex) *
            attachmentReference;
        Matrix4x4 resolvedBindAnchor =
            childAnchorBind * attachmentReference;

        bool finite =
            IsFinite(parentSocket) &&
            IsFinite(attachmentReference) &&
            IsFinite(evaluatedAnchor) &&
            IsFinite(resolvedBindAnchor);
        float referenceError = finite
            ? MaxMatrixDelta(resolvedBindAnchor, parentSocket)
            : float.PositiveInfinity;
        float animatedAnchorDrift = finite
            ? Vector3.Distance(
                MatrixOrigin(parentSocket),
                MatrixOrigin(evaluatedAnchor))
            : float.PositiveInfinity;
        bool passed = finite && referenceError <= 0.0001f;
        return new CompatibilityPoseEvaluation(
            parentSocket,
            attachmentReference,
            evaluatedAnchor,
            referenceError,
            animatedAnchorDrift,
            passed,
            !finite
                ? "Compatibility evaluation produced a non-finite attachment transform."
                : passed
                    ? "PASS"
                    : "Child bind anchor did not resolve to the current parent socket reference.");
    }

    internal static float SampleReferenceInfluence(
        CompiledAnimationClip clip,
        float phase)
    {
        ArgumentNullException.ThrowIfNull(clip);
        CompiledAnimationScalarChannel? channel =
            clip.ReferenceInfluence;
        if (channel == null)
            return 1f;

        IReadOnlyList<CompiledAnimationScalarKey> keys =
            channel.Keys;
        if (keys.Count == 0)
            return 1f;

        float time = Math.Clamp(phase, 0f, 1f);
        if (keys.Count == 1 ||
            time <= keys[0].Time)
        {
            return keys[0].Value;
        }

        if (time >= keys[^1].Time)
            return keys[^1].Value;

        int upper = 1;
        while (upper < keys.Count &&
               keys[upper].Time < time)
        {
            upper++;
        }

        CompiledAnimationScalarKey a =
            keys[upper - 1];
        CompiledAnimationScalarKey b =
            keys[upper];
        if (time == b.Time)
            return b.Value;

        float t =
            (time - a.Time) /
            (b.Time - a.Time);
        t = channel.Interpolation switch
        {
            CompiledAnimationInterpolation.Step => 0f,
            CompiledAnimationInterpolation.Linear => t,
            CompiledAnimationInterpolation.SmoothStep =>
                t * t * (3f - 2f * t),
            _ => throw new ArgumentOutOfRangeException(
                nameof(channel.Interpolation))
        };

        return a.Value +
               ((b.Value - a.Value) * t);
    }

    internal static void ValidateRigidBodyAvatar(VoxelCompilation compilation)
    {
        if (compilation.VoxelsPerUnit <= 0)
            throw new InvalidDataException("Rigid-body avatar voxelsPerUnit must be positive.");
        if (compilation.Parts.Count != 1 ||
            !string.Equals(compilation.Parts[0].Name, "Body", StringComparison.Ordinal))
            throw new InvalidDataException("Rigid-body avatar must contain exactly one authored part named 'Body'.");

        CompiledPart body = compilation.Parts[0];
        if (body.ParentName != null ||
            body.Transform.Translation != default ||
            body.Transform.Rotation != default)
            throw new InvalidDataException("Rigid-body avatar Body must be an untransformed root part.");
        if (body.Voxels.Count == 0)
            throw new InvalidDataException("Rigid-body avatar Body must contain voxel geometry.");

        int minX = body.Voxels.Min(x => x.X);
        int maxX = body.Voxels.Max(x => x.X);
        int minY = body.Voxels.Min(x => x.Y);
        int maxY = body.Voxels.Max(x => x.Y);
        int minZ = body.Voxels.Min(x => x.Z);
        var expectedPivot = new Float3(
            (minX + maxX + 1) / 2f,
            (minY + maxY + 1) / 2f,
            minZ);
        if (body.Pivot != expectedPivot)
        {
            throw new InvalidDataException(
                $"Rigid-body avatar Body pivot must be canonical bottom-center " +
                $"[{expectedPivot.X}, {expectedPivot.Y}, {expectedPivot.Z}], " +
                $"actual=[{body.Pivot.X}, {body.Pivot.Y}, {body.Pivot.Z}].");
        }

        if (compilation.AssemblyOrigin == null ||
            !string.Equals(compilation.AssemblyOrigin.PartName, "Body", StringComparison.Ordinal))
            throw new InvalidDataException("Rigid-body avatar assemblyOrigin must be Body.");

        SlotAddress[] slots = compilation.Sockets
            .Select(ParseSlotAddress)
            .ToArray();
        if (slots.Select(x => x.Socket.Name)
                .Distinct(StringComparer.Ordinal).Count() !=
            slots.Length)
        {
            throw new InvalidDataException(
                "Rigid-body avatar equipment socket names must be unique.");
        }
        if (slots.Any(x =>
                !string.Equals(
                    x.Socket.ParentName,
                    "Body",
                    StringComparison.Ordinal)))
        {
            throw new InvalidDataException(
                "Rigid-body avatar equipment sockets must be parented to Body.");
        }
        if (!slots.Any(x => x.Capability == "Hand" && x.Side == "Left") ||
            !slots.Any(x => x.Capability == "Hand" && x.Side == "Right"))
        {
            throw new InvalidDataException(
                "Rigid-body avatar must expose both Left and Right Hand slot instances.");
        }

    }


    internal static void ValidateEquipmentCompositionFrame(
        VoxelCompilation compilation,
        AssetAttachment attachment)
    {
        if (compilation.VoxelsPerUnit <= 0 ||
            compilation.Parts.Count != 1 ||
            compilation.AssemblyOrigin == null)
        {
            throw new InvalidDataException(
                "Equipment must contain one positive-density root part and assembly origin.");
        }

        CompiledPart part = compilation.Parts[0];
        if (part.Voxels.Count == 0 ||
            part.ParentName != null ||
            part.Transform.Translation != default ||
            part.Transform.Rotation != default ||
            !string.Equals(
                compilation.AssemblyOrigin.PartName,
                part.Name,
                StringComparison.Ordinal))
        {
            throw new InvalidDataException(
                "Equipment root part must remain the untransformed assembly origin.");
        }

        if (compilation.Sockets.Count == 0)
        {
            throw new InvalidDataException(
                "Equipment must declare its authoritative Mount socket.");
        }
        if (compilation.Sockets
                .Select(socket => socket.Name)
                .Distinct(StringComparer.Ordinal)
                .Count() !=
            compilation.Sockets.Count)
        {
            throw new InvalidDataException(
                "Equipment socket names must be unique.");
        }
        if (compilation.Sockets.Any(socket =>
                !string.Equals(
                    socket.ParentName,
                    part.Name,
                    StringComparison.Ordinal)))
        {
            throw new InvalidDataException(
                "Single-part equipment sockets must be parented to the root part.");
        }

        CompiledSocket[] mountMatches = compilation.Sockets
            .Where(socket =>
                string.Equals(
                    socket.Name,
                    attachment.Anchor,
                    StringComparison.Ordinal) &&
                string.Equals(
                    socket.Name,
                    "Mount",
                    StringComparison.Ordinal))
            .ToArray();
        if (mountMatches.Length != 1)
        {
            throw new InvalidDataException(
                "Equipment must declare exactly one authoritative Mount matching attachment.anchor.");
        }
        CompiledSocket mount = mountMatches[0];
        if (!Near(mount.Transform.Translation, part.Pivot))
        {
            throw new InvalidDataException(
                "Current single-part equipment Mount position must coincide with the authored part pivot.");
        }
    }

    internal static CompatibilityPoseEvaluation EvaluateCompatibilityPose(
        VoxelCompilation avatarCompilation,
        CompiledAnimationClip bodyClip,
        int bodySocketIndex,
        VoxelCompilation equipmentCompilation,
        CompiledAnimationClip equipmentClip,
        int mountSocketIndex,
        float phase)
    {
        Matrix4x4 mountBind =
            VoxelCompiledPoseEvaluator.Evaluate(
                    equipmentCompilation,
                    null,
                    0f)
                .GetSocketModelMatrix(mountSocketIndex);
        if (!Matrix4x4.Invert(mountBind, out Matrix4x4 inverseMountBind))
        {
            throw new InvalidDataException(
                "Equipment Mount bind frame is singular.");
        }

        return EvaluateCompatibilityPose(
            avatarCompilation,
            bodyClip,
            bodySocketIndex,
            equipmentCompilation,
            equipmentClip,
            mountSocketIndex,
            phase,
            phase,
            mountBind,
            inverseMountBind);
    }

    private static CompatibilityPoseEvaluation EvaluateCompatibilityPose(
        VoxelCompilation avatarCompilation,
        CompiledAnimationClip bodyClip,
        int bodySocketIndex,
        VoxelCompilation equipmentCompilation,
        CompiledAnimationClip equipmentClip,
        int mountSocketIndex,
        float bodyPhase,
        float equipmentPhase,
        Matrix4x4 mountBind,
        Matrix4x4 inverseMountBind)
    {
        Matrix4x4 bodySocket =
            VoxelCompiledPoseEvaluator.Evaluate(
                    avatarCompilation,
                    bodyClip,
                    bodyPhase)
                .GetSocketModelMatrix(bodySocketIndex);
        Matrix4x4 attachmentReference =
            inverseMountBind * bodySocket;
        Matrix4x4 evaluatedMount =
            VoxelCompiledPoseEvaluator.Evaluate(
                    equipmentCompilation,
                    equipmentClip,
                    equipmentPhase)
                .GetSocketModelMatrix(mountSocketIndex) *
            attachmentReference;
        Matrix4x4 resolvedBindMount =
            mountBind * attachmentReference;

        bool finite =
            IsFinite(bodySocket) &&
            IsFinite(attachmentReference) &&
            IsFinite(evaluatedMount) &&
            IsFinite(resolvedBindMount);
        float referenceError = finite
            ? MaxMatrixDelta(resolvedBindMount, bodySocket)
            : float.PositiveInfinity;
        float animatedMountDrift = finite
            ? Vector3.Distance(
                MatrixOrigin(bodySocket),
                MatrixOrigin(evaluatedMount))
            : float.PositiveInfinity;
        bool passed =
            finite &&
            referenceError <= 0.0001f;
        string detail = !finite
            ? "Compatibility evaluation produced a non-finite attachment transform."
            : passed
                ? "PASS"
                : "Equipment bind Mount did not resolve to the current body socket reference.";

        return new CompatibilityPoseEvaluation(
            bodySocket,
            attachmentReference,
            evaluatedMount,
            referenceError,
            animatedMountDrift,
            passed,
            detail);
    }

    internal static bool IsEquipmentCompositionFrameValid(VoxelCompilation compilation)
    {
        try
        {
            ValidateEquipmentCompositionFrame(
                compilation,
                new AssetAttachment
                {
                    Capability = "Hand",
                    Side = "Any",
                    Anchor = "Mount"
                });
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static void PopulateAssetProjection(
        AssetHealth health,
        VoxelCompilation compilation,
        PoseProfilePolicy poseProfiles,
        PoseProfileCoverage coverage,
        PoseProfileQuality? quality)
    {
        health.SlotInstances.Clear();
        health.SlotCounts.Clear();
        health.PoseCoverage.Clear();
        health.RequiredPoses.Clear();
        health.MissingPoses.Clear();
        health.InvalidPoses.Clear();
        health.DuplicatePoseTakes.Clear();
        health.PoseProfile = health.PoseProfile?.Trim();

        IReadOnlyList<PoseFamilyCoverage> poseCoverage =
            PoseTakeName.BuildCoverage(
                compilation.Animations,
                poseProfiles.Families.Keys);
        health.PoseCoverage.AddRange(poseCoverage);
        health.RequiredPoses.AddRange(
            coverage.RequiredClips.Select(x => x.Name));
        health.MissingPoses.AddRange(coverage.MissingClips);
        health.InvalidPoses.AddRange(coverage.InvalidClips);
        if (quality != null)
        {
            health.InvalidPoses.AddRange(quality.InvalidTakes);
            health.DuplicatePoseTakes.AddRange(quality.DuplicateTakes);
        }
        health.PoseCoverageComplete =
            coverage.Complete &&
            quality is { Complete: true };

        if (health.Kind != "avatar")
            return;

        foreach (SlotAddress slot in compilation.Sockets
                     .Select(ParseSlotAddress)
                     .OrderBy(x => x.Capability, StringComparer.Ordinal)
                     .ThenBy(x => SlotSideOrder(x.Side))
                     .ThenBy(x => x.Instance))
        {
            health.SlotInstances.Add(slot.Socket.Name);
            string key = slot.Capability + "." + slot.Side;
            health.SlotCounts[key] =
                health.SlotCounts.TryGetValue(key, out int count)
                    ? count + 1
                    : 1;
        }
    }

    private static void PopulateInterfaceProjection(
        AssetHealth health,
        AssetManifest manifest,
        VoxelCompilation compilation)
    {
        health.ParentSockets.Clear();
        health.ChildAnchors.Clear();
        health.SocketFrames.Clear();
        health.SocketFrames.AddRange(
            compilation.Sockets
                .Select(socket => socket.Name)
                .OrderBy(name => name, StringComparer.Ordinal));
        foreach (ModelPhysicalInterface item in
                 ModelFoundation.ResolveInterfaces(manifest, compilation))
        {
            AssetInterfaceProjection projection =
                ProjectInterface(item);
            if (item.IsParentSocket)
                health.ParentSockets.Add(projection);
            else
                health.ChildAnchors.Add(projection);
        }
    }

    internal static AssetInterfaceProjection ProjectInterface(
        ModelPhysicalInterface item) =>
        new(
            item.Capability,
            item.Side,
            item.Frame,
            item.PartReferences
                .Select(reference =>
                    new AssetPartReferenceProjection(
                        reference.RootPartName,
                        reference.PartAnchor,
                        reference.TargetSocket))
                .ToArray());

    internal static IReadOnlyList<string> ResolveCompatibleSlotNames(
        VoxelCompilation compilation,
        AssetAttachment attachment,
        int requestedCount)
    {
        if (requestedCount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(requestedCount),
                "Requested equipment slot count must be positive.");
        }

        SlotAddress[] available =
            GetCompatibleSlots(
                compilation,
                attachment)
            .ToArray();
        if (available.Length < requestedCount)
        {
            throw new InvalidDataException(
                "Insufficient body slot capacity for capability '" +
                attachment.Capability +
                "' and side policy '" +
                attachment.Side +
                "'. requested=" +
                requestedCount +
                " available=" +
                available.Length +
                ".");
        }

        return available
            .Take(requestedCount)
            .Select(x => x.Socket.Name)
            .ToArray();
    }

    private static IEnumerable<SlotAddress> GetCompatibleSlots(
        VoxelCompilation compilation,
        AssetAttachment attachment) =>
        compilation.Sockets
            .Select(ParseSlotAddress)
            .Where(x =>
                string.Equals(
                    x.Capability,
                    attachment.Capability,
                    StringComparison.Ordinal) &&
                (string.Equals(attachment.Side, "Any", StringComparison.Ordinal) ||
                 string.Equals(x.Side, attachment.Side, StringComparison.Ordinal)))
            .OrderBy(x => SlotSideOrder(x.Side))
            .ThenBy(x => x.Instance);

    private static SlotAddress ParseSlotAddress(CompiledSocket socket)
    {
        string[] parts = socket.Name.Split('.');
        if (parts.Length != 4 ||
            !string.Equals(parts[0], "Equip", StringComparison.Ordinal) ||
            !AttachmentCapabilities.Contains(parts[1]) ||
            !SlotSides.Contains(parts[2]) ||
            !int.TryParse(
                parts[3],
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out int instance) ||
            instance < 0)
        {
            throw new InvalidDataException(
                $"Equipment slot '{socket.Name}' must match Equip.<Capability>.<Side>.<Instance>.");
        }
        return new SlotAddress(
            parts[1],
            parts[2],
            instance,
            socket);
    }

    private static int SlotSideOrder(string side) => side switch
    {
        "Left" => 0,
        "Right" => 1,
        "Center" => 2,
        _ => 3
    };

    internal static string ResolvePoseName(
        VoxelCompilation compilation,
        IReadOnlyList<string> candidates)
    {
        if (candidates == null)
            throw new ArgumentNullException(nameof(candidates));
        if (candidates.Count == 0)
            throw new ArgumentException(
                "At least one pose candidate is required.",
                nameof(candidates));

        foreach (string candidate in candidates)
        {
            if (string.IsNullOrWhiteSpace(candidate))
            {
                throw new ArgumentException(
                    "Pose candidates must be non-empty exact names.",
                    nameof(candidates));
            }

            if (compilation.Animations.Any(
                    x => string.Equals(
                        x.Name,
                        candidate,
                        StringComparison.Ordinal)))
            {
                return candidate;
            }
        }

        throw new InvalidDataException(
            "None of the explicit pose candidates are available.");
    }

    private static int RequireSocketIndex(
        VoxelCompilation compilation,
        string socketName)
    {
        for (int i = 0; i < compilation.Sockets.Count; i++)
        {
            if (string.Equals(
                    compilation.Sockets[i].Name,
                    socketName,
                    StringComparison.Ordinal))
            {
                return i;
            }
        }

        throw new InvalidDataException(
            $"Compiled socket '{socketName}' is unavailable.");
    }

    private static bool Near(Int3 value, Float3 other) =>
        MathF.Abs(value.X - other.X) <= 0.0001f &&
        MathF.Abs(value.Y - other.Y) <= 0.0001f &&
        MathF.Abs(value.Z - other.Z) <= 0.0001f;

    private static Vector3 MatrixOrigin(Matrix4x4 matrix) =>
        Vector3.Transform(Vector3.Zero, matrix);

    private static bool IsFinite(Matrix4x4 matrix) =>
        float.IsFinite(matrix.M11) &&
        float.IsFinite(matrix.M12) &&
        float.IsFinite(matrix.M13) &&
        float.IsFinite(matrix.M14) &&
        float.IsFinite(matrix.M21) &&
        float.IsFinite(matrix.M22) &&
        float.IsFinite(matrix.M23) &&
        float.IsFinite(matrix.M24) &&
        float.IsFinite(matrix.M31) &&
        float.IsFinite(matrix.M32) &&
        float.IsFinite(matrix.M33) &&
        float.IsFinite(matrix.M34) &&
        float.IsFinite(matrix.M41) &&
        float.IsFinite(matrix.M42) &&
        float.IsFinite(matrix.M43) &&
        float.IsFinite(matrix.M44);

    internal static float MaxMatrixDelta(Matrix4x4 left, Matrix4x4 right) =>
        new[]
        {
            MathF.Abs(left.M11 - right.M11),
            MathF.Abs(left.M12 - right.M12),
            MathF.Abs(left.M13 - right.M13),
            MathF.Abs(left.M14 - right.M14),
            MathF.Abs(left.M21 - right.M21),
            MathF.Abs(left.M22 - right.M22),
            MathF.Abs(left.M23 - right.M23),
            MathF.Abs(left.M24 - right.M24),
            MathF.Abs(left.M31 - right.M31),
            MathF.Abs(left.M32 - right.M32),
            MathF.Abs(left.M33 - right.M33),
            MathF.Abs(left.M34 - right.M34),
            MathF.Abs(left.M41 - right.M41),
            MathF.Abs(left.M42 - right.M42),
            MathF.Abs(left.M43 - right.M43),
            MathF.Abs(left.M44 - right.M44)
        }.Max();

    internal static void ValidatePublicationBudget(int voxels, int parts, StoreBudget budget)
    {
        if (voxels > budget.MaxVoxelsPerAsset)
            throw new InvalidDataException($"Voxel budget exceeded: {voxels}>{budget.MaxVoxelsPerAsset}.");
        if (parts > budget.MaxPartsPerAsset)
            throw new InvalidDataException($"Part budget exceeded: {parts}>{budget.MaxPartsPerAsset}.");
    }

    private static float[] Vector(Vector3 value) => new[] { value.X, value.Y, value.Z };


    internal static List<CoverageStatus> EvaluateCoverage(
        CollectionManifest coverage,
        IReadOnlyList<AssetRecord> assets,
        IReadOnlyDictionary<string, AssetHealth> health)
    {
        var statuses = new List<CoverageStatus>();
        foreach (CoverageRequirement requirement in coverage.Requirements)
        {
            ModelSelector selector = coverage.Version == 2
                ? requirement.Selector
                  ?? throw new InvalidDataException(
                      $"Collection requirement '{requirement.Id}' selector is required.")
                : new ModelSelector
                {
                    Kind = requirement.Kind,
                    Form = requirement.Form
                };
            int minimum = coverage.Version == 2
                ? requirement.Minimum ?? 0
                : 1;
            string[] matched = assets
                .Where(asset =>
                    health[asset.Manifest.Id].Published &&
                    ModelFoundation.Matches(selector, asset.Manifest))
                .Select(asset => asset.Manifest.Id)
                .OrderBy(id => id, StringComparer.Ordinal)
                .ToArray();
            statuses.Add(new CoverageStatus(
                requirement.Id,
                requirement.Kind,
                requirement.Form,
                requirement.Required,
                matched.Length,
                minimum,
                Math.Max(0, minimum - matched.Length),
                coverage.Version == 2 ? selector : null,
                matched));
        }
        return statuses;
    }

    internal static MaintenanceJob? PlanNext(
        IReadOnlyList<AssetRecord> assets,
        IReadOnlyDictionary<string, AssetHealth> health,
        IReadOnlyList<CoverageGap> gaps,
        StorePolicy policy)
    {
        foreach (AssetRecord asset in assets.OrderBy(x => x.Manifest.Id, StringComparer.Ordinal))
        {
            AssetHealth h = health[asset.Manifest.Id];
            if (h.Published)
                continue;
            string gate = h.FailedGate ?? "unknown";
            string priority = gate switch
            {
                "manifest" => "invalid-authority",
                "reference" or "density" or "source" or "proof" or "budget" => "regressed-evidence",
                "compatibility" => "compatibility-failure",
                "generation" => "stale-reproducible",
                _ => "regressed-evidence"
            };
            string gateMessage =
                h.Gates.FirstOrDefault(x => x.Id == gate)?.Message ?? "";
            bool profileResolution =
                gate == "source" &&
                (gateMessage.Contains(
                     "pose profile",
                     StringComparison.OrdinalIgnoreCase) ||
                 gateMessage.Contains(
                     "poseProfile",
                     StringComparison.Ordinal));
            string reason =
                gate == "source" && policy.Version == 3
                    ? $"failed gate: {gate}: {gateMessage}"
                    : $"failed gate: {gate}";
            return new MaintenanceJob(
                priority,
                "repair",
                asset.Manifest.Id,
                reason,
                profileResolution
                    ? "profile-resolution"
                    : null);
        }

        CoverageGap? required = gaps.FirstOrDefault(x => x.Required);
        if (required != null)
            return new MaintenanceJob(
                "required-coverage",
                "design",
                required.Id,
                $"missing required coverage: deficit {required.Deficit}");
        CoverageGap? optional = gaps.FirstOrDefault(x => !x.Required);
        if (optional != null && policy.AllowOptionalExpansion)
            return new MaintenanceJob(
                "optional-expansion",
                "design",
                optional.Id,
                $"missing optional coverage: deficit {optional.Deficit}");
        return null;
    }

    private void WriteDerived(StoreSnapshot snapshot)
    {
        string catalogDir = Path.Combine(_root, "Catalog");
        Directory.CreateDirectory(catalogDir);
        object CompatibilitySummary(AssetHealth asset)
        {
            var pairs = snapshot.Compatibility
                .Where(row =>
                    string.Equals(row.Avatar, asset.Id, StringComparison.Ordinal) ||
                    string.Equals(row.Equipment, asset.Id, StringComparison.Ordinal))
                .GroupBy(
                    row => row.Avatar + "\u001f" + row.Equipment,
                    StringComparer.Ordinal)
                .ToArray();
            return new
            {
                applicablePairs = pairs.Length,
                passingPairs = pairs.Count(pair => pair.All(row => row.Passed)),
                failingPairs = pairs.Count(pair => pair.Any(row => !row.Passed))
            };
        }
        File.WriteAllText(Path.Combine(catalogDir, "catalog.generated.json"), JsonSerializer.Serialize(new
        {
            store = snapshot.Store,
            collection = snapshot.Collection,
            assets = snapshot.Assets.Where(x => x.Published).Select(x => new
            {
                x.Id,
                x.Kind,
                x.UnitRef,
                x.Morphology,
                x.Form,
                traits = x.Traits,
                presentation = x.Presentation,
                parentSockets = x.ParentSockets,
                childAnchors = x.ChildAnchors,
                attachment = x.Kind == "equipment"
                    ? new
                    {
                        capability = x.AttachmentCapability,
                        side = x.AttachmentSide,
                        anchor = x.AttachmentAnchor
                    }
                    : null,
                slotInstances = x.Kind == "avatar" ? x.SlotInstances : null,
                slotCounts = x.Kind == "avatar" ? x.SlotCounts : null,
                poseCoverage = x.PoseCoverage,
                poseProfile = x.PoseProfile,
                poseCoverageComplete = x.PoseCoverageComplete,
                requiredPoses = x.RequiredPoses,
                missingPoses = x.MissingPoses,
                invalidPoses = x.InvalidPoses,
                duplicatePoseTakes = x.DuplicatePoseTakes,
                compatibility = CompatibilitySummary(x)
            }).OrderBy(x => x.Id).ToArray(),
            coverage = snapshot.Coverage
        }, JsonOptions));
        File.WriteAllText(
            Path.Combine(catalogDir, "health.generated.json"),
            JsonSerializer.Serialize(new
            {
                store = snapshot.Store,
                collection = snapshot.Collection,
                healthy = snapshot.Healthy,
                assets = snapshot.Assets.Select(asset => new
                {
                    asset.Id,
                    asset.Kind,
                    asset.UnitRef,
                    asset.Morphology,
                    asset.Form,
                    traits = asset.Traits,
                    presentation = asset.Presentation,
                    asset.Published,
                    asset.BasePublished,
                    asset.FailedGate,
                    gates = asset.Gates,
                    compatibility = CompatibilitySummary(asset)
                }).OrderBy(asset => asset.Id).ToArray(),
                coverage = snapshot.Coverage,
                coverageGaps = snapshot.CoverageGaps,
                compatibility = new
                {
                    pairCount = snapshot.Compatibility
                        .Select(row => row.Avatar + "\u001f" + row.Equipment)
                        .Distinct(StringComparer.Ordinal)
                        .Count(),
                    failingPairCount = snapshot.Compatibility
                        .GroupBy(
                            row => row.Avatar + "\u001f" + row.Equipment,
                            StringComparer.Ordinal)
                        .Count(pair => pair.Any(row => !row.Passed))
                },
                nextJob = snapshot.NextJob
            }, JsonOptions));
    }

    private static IEnumerable<string> EnumerateReferenceFiles(AssetRecord asset)
    {
        string contractPath = Path.Combine(asset.ReferenceDirectory, "reference.yaml");
        ReferenceContract contract = ContractYaml.Load<ReferenceContract>(contractPath);
        yield return contractPath;
        if (contract.Version == 3 && contract.Target != null)
        {
            yield return ResolveContained(
                asset.ReferenceDirectory,
                contract.Target.Image,
                "Product Target");
            yield return ResolveContained(
                asset.ReferenceDirectory,
                contract.Target.Provenance,
                "Product Target provenance");
        }
        yield return ResolveContained(asset.ReferenceDirectory, contract.Composition, "Composition Sheet");
        foreach (string part in contract.RequiredParts)
            yield return ResolveContained(asset.ReferenceDirectory, contract.PartSheets[part], $"Part Sheet '{part}'");
        if (contract.Version == 3)
            yield return ResolveContained(
                asset.ReferenceDirectory,
                contract.Fidelity,
                "Target fidelity evidence");
    }
    private void WriteReferenceAudit(AssetRecord asset)
    {
        ReferenceContract contract = ValidateReferenceContractStructure(asset);
        if (contract.Version == 3)
        {
            ValidateTargetProvenance(asset);
            ValidateFidelityAudit(asset);
        }

        ReferenceStyleAuthority style = ResolveReferenceStyle(
            asset.Manifest.Style.Family,
            asset.Manifest);
        HeroVoxelLock lockFile = ContractYaml.Load<HeroVoxelLock>(
            Path.Combine(_root, "toolchain", "hero-voxel.lock.yaml"));
        var audit = new AuditEvidence
        {
            Kind = "reference",
            ReferenceStyle = style.Id,
            StyleKind = style.Kind,
            StyleAuthoritySha256 = BuildStyleAuthoritySha256(style),
            HeroVoxelWorkflowSha256 = lockFile.WorkflowSha256,
            StyleSha256 = new Dictionary<string, string>(StringComparer.Ordinal)
        };
        foreach (string file in EnumerateReferenceFiles(asset))
        {
            if (!File.Exists(file))
                throw new FileNotFoundException("Cannot seal missing reference evidence.", file);
            audit.Sha256[Path.GetRelativePath(asset.ReferenceDirectory, file).Replace('\\', '/')] =
                EvidenceHash.HashFile(file);
        }
        foreach (string file in EnumerateApplicableStyleReferences(style))
            audit.StyleSha256![Path.GetRelativePath(_root, file).Replace('\\', '/')] =
                EvidenceHash.HashFile(file);
        Directory.CreateDirectory(asset.ReferenceDirectory);
        File.WriteAllText(
            Path.Combine(asset.ReferenceDirectory, "audit.generated.json"),
            JsonSerializer.Serialize(audit, JsonOptions));
    }

    private void WriteProofAudit(AssetRecord asset)
    {
        var audit = new AuditEvidence { Kind = "proof" };
        foreach (string file in EnumerateProofInputs(asset))
        {
            if (!File.Exists(file))
                throw new FileNotFoundException("Cannot seal missing proof input.", file);
            audit.Sha256[Path.GetRelativePath(asset.RootDirectory, file).Replace('\\', '/')] =
                EvidenceHash.HashFile(file);
        }
        Directory.CreateDirectory(asset.ProofDirectory);
        File.WriteAllText(
            Path.Combine(asset.ProofDirectory, "audit.generated.json"),
            JsonSerializer.Serialize(audit, JsonOptions));
    }

    private IEnumerable<string> EnumerateProofInputs(AssetRecord asset)
    {
        yield return asset.ManifestPath;
        yield return asset.SourceBase + ".voxel.yaml";
        yield return asset.PalettePath;
        yield return asset.GeneratedVoxPath;
        string animation = asset.GeneratedAnimationPath;
        if (File.Exists(animation))
            yield return animation;
        string animationReview = Path.Combine(
            asset.ProofDirectory,
            "Pose",
            "review.generated.json");
        if (File.Exists(animationReview))
            yield return animationReview;
        string visualReview = Path.Combine(
            asset.ProofDirectory,
            "Pose",
            "visual-review.accepted.json");
        if (File.Exists(visualReview))
            yield return visualReview;
        if (RequiresPoseCompositionProof(
                asset.Manifest,
                LoadStorePolicy().Version,
                File.Exists(PoseCompositionProvenance.PathFor(asset))))
        {
            yield return PoseCompositionProvenance.PathFor(asset);
            string overrides = PoseOverrides.PathFor(asset);
            if (File.Exists(overrides))
                yield return overrides;
        }
        string standalone = Path.Combine(asset.ProofDirectory, "Standalone");
        if (Directory.Exists(standalone))
            foreach (string file in Directory.GetFiles(standalone, "*", SearchOption.TopDirectoryOnly)
                         .OrderBy(x => x, StringComparer.Ordinal))
                yield return file;
        string parts = Path.Combine(asset.ProofDirectory, "Parts");
        if (Directory.Exists(parts))
            foreach (string file in Directory.GetFiles(parts, "*", SearchOption.AllDirectories)
                         .OrderBy(x => x, StringComparer.Ordinal))
                yield return file;
    }

    internal static bool RequiresPoseCompositionProof(
        AssetManifest manifest,
        int storePolicyVersion,
        bool compositionExists) =>
        ModelFoundation.IsPoseAuthored(manifest) &&
        (storePolicyVersion == 3 || compositionExists);

    private static void VerifyAudit(
        string baseDirectory,
        string auditPath,
        string expectedKind,
        IEnumerable<string> expectedFiles,
        IReadOnlyCollection<string>? ignoredLegacyKeys = null)
    {
        AuditEvidence audit = JsonSerializer.Deserialize<AuditEvidence>(File.ReadAllText(auditPath), JsonOptions)
                              ?? throw new InvalidDataException("Audit evidence is invalid.");
        if (!string.Equals(audit.Kind, expectedKind, StringComparison.Ordinal))
            throw new InvalidDataException($"Unexpected audit kind '{audit.Kind}'.");
        if (audit.Sha256.Count == 0)
            throw new InvalidDataException("Audit evidence contains no file hashes.");
        string[] expectedKeys = expectedFiles
            .Select(path => Path.GetRelativePath(baseDirectory, path).Replace('\\', '/'))
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToArray();
        var ignored =
            ignoredLegacyKeys == null
                ? new HashSet<string>(
                    StringComparer.Ordinal)
                : new HashSet<string>(
                    ignoredLegacyKeys,
                    StringComparer.Ordinal);
        string[] actualKeys = audit.Sha256.Keys
            .Where(key => !ignored.Contains(key))
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToArray();
        if (!expectedKeys.SequenceEqual(actualKeys, StringComparer.Ordinal))
            throw new InvalidDataException(
                "Audit evidence does not cover the exact required input set.");
        foreach ((string relative, string expected) in audit.Sha256)
        {
            if (ignored.Contains(relative))
                continue;
            string path = Path.Combine(baseDirectory, relative.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(path))
                throw new InvalidDataException($"Audited file is missing: {relative}");
            string actual = EvidenceHash.HashFile(path);
            if (!string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Audit evidence is stale for '{relative}'.");
        }
    }

    private void VerifyReferenceProvenance(
        string auditPath,
        ReferenceStyleAuthority style)
    {
        AuditEvidence audit =
            JsonSerializer.Deserialize<AuditEvidence>(File.ReadAllText(auditPath), JsonOptions)
            ?? throw new InvalidDataException("Reference audit evidence is invalid.");
        if (!string.Equals(audit.ReferenceStyle, style.Id, StringComparison.Ordinal))
            throw new InvalidDataException("Reference audit style authority is stale.");
        if (!string.Equals(audit.StyleKind, style.Kind, StringComparison.Ordinal))
            throw new InvalidDataException("Reference audit style kind is stale.");
        string expectedAuthority = BuildStyleAuthoritySha256(style);
        if (!string.Equals(
                audit.StyleAuthoritySha256,
                expectedAuthority,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Reference audit style authority digest is stale.");

        HeroVoxelLock lockFile = ContractYaml.Load<HeroVoxelLock>(
            Path.Combine(_root, "toolchain", "hero-voxel.lock.yaml"));
        if (!string.Equals(
                audit.HeroVoxelWorkflowSha256,
                lockFile.WorkflowSha256,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Reference audit Hero.Voxel workflow authority is stale.");

        Dictionary<string, string> expected = BuildStyleHashes(style);
        if (audit.StyleSha256 == null ||
            audit.StyleSha256.Count != expected.Count ||
            expected.Any(pair =>
                !audit.StyleSha256.TryGetValue(pair.Key, out string? actual) ||
                !string.Equals(actual, pair.Value, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidDataException("Reference audit style evidence is stale.");
    }

    private Dictionary<string, string> BuildStyleHashes(ReferenceStyleAuthority style)
    {
        var hashes = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (string file in EnumerateApplicableStyleReferences(style))
            hashes[Path.GetRelativePath(_root, file).Replace('\\', '/')] =
                EvidenceHash.HashFile(file);
        return hashes;
    }

    private string BuildStyleAuthoritySha256(ReferenceStyleAuthority style)
    {
        string manifestDirectory = Path.GetDirectoryName(style.ManifestPath)!;
        var builder = new StringBuilder();
        builder.Append("style=").Append(style.Id).Append('\n');
        builder.Append("kind=").Append(style.Kind).Append('\n');
        foreach (string trait in style.Traits)
            builder.Append("trait=").Append(trait).Append('\n');
        foreach (string file in style.CommonReferencePaths)
        {
            string relative = Path.GetRelativePath(manifestDirectory, file).Replace('\\', '/');
            builder.Append("common=").Append(relative).Append('|')
                .Append(EvidenceHash.HashFile(file)).Append('\n');
        }
        foreach (string file in style.KindReferencePaths)
        {
            string relative = Path.GetRelativePath(manifestDirectory, file).Replace('\\', '/');
            builder.Append("kindref=").Append(relative).Append('|')
                .Append(EvidenceHash.HashFile(file)).Append('\n');
        }
        byte[] bytes = Encoding.UTF8.GetBytes(builder.ToString());
        return Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    }

    private static IEnumerable<string> EnumerateApplicableStyleReferences(
        ReferenceStyleAuthority style)
    {
        foreach (string file in style.CommonReferencePaths)
            yield return file;
        foreach (string file in style.KindReferencePaths)
            yield return file;
    }

    internal ReferenceStyleAuthority ResolveReferenceStyle(
        string styleId,
        AssetManifest asset,
        bool targetAuthority = false)
    {
        if (string.IsNullOrWhiteSpace(styleId))
            throw new InvalidDataException("Asset style family is required.");

        string styleBase = Path.Combine(_root, "Styles");
        string manifestPath = ResolveContained(
            styleBase,
            styleId.Replace('\\', '/') + "/style.yaml",
            "Reference style manifest");
        if (!File.Exists(manifestPath))
            throw new InvalidDataException(
                $"Reference style manifest is missing for '{styleId}'.");

        ReferenceStyleManifest manifest =
            ContractYaml.Load<ReferenceStyleManifest>(manifestPath);
        if (manifest.Version != 4)
            return ResolveReferenceStyle(
                styleId,
                asset.Kind,
                targetAuthority);
        if (!string.Equals(manifest.Id, styleId, StringComparison.Ordinal))
            throw new InvalidDataException(
                $"Reference style manifest '{styleId}' has invalid identity/version.");
        if (manifest.Scopes.Count == 0 ||
            manifest.Scopes.Select(scope => scope.Id)
                .Any(string.IsNullOrWhiteSpace) ||
            manifest.Scopes.Select(scope => scope.Id)
                .Distinct(StringComparer.Ordinal).Count() != manifest.Scopes.Count)
        {
            throw new InvalidDataException(
                $"Reference style manifest '{styleId}' requires unique non-empty selector scopes.");
        }
        if (manifest.Traits.Any(string.IsNullOrWhiteSpace))
            throw new InvalidDataException(
                "Reference style common traits must not contain empty values.");

        ReferenceStyleScope[] matching = manifest.Scopes
            .Where(scope =>
            {
                ModelFoundation.ValidateSelector(
                    scope.Selector,
                    $"Reference style scope '{scope.Id}'");
                return ModelFoundation.Matches(scope.Selector, asset);
            })
            .ToArray();
        if (matching.Length == 0)
        {
            throw new InvalidDataException(
                $"Reference style {(targetAuthority ? "target " : string.Empty)}has no matching selector scope for '{asset.Id}'.");
        }

        string manifestDirectory = Path.GetDirectoryName(manifestPath)!;
        IEnumerable<string> commonSource = targetAuthority
            ? manifest.CommonTargetReferences
            : manifest.CommonReferences;
        List<string> common = ResolveStyleScope(
            manifestDirectory,
            targetAuthority ? "target common" : "common",
            commonSource);
        var scoped = new List<string>();
        var seen = new HashSet<string>(
            common,
            StringComparer.OrdinalIgnoreCase);
        var traits = new List<string>(manifest.Traits);
        foreach (ReferenceStyleScope scope in matching)
        {
            List<string> references = targetAuthority
                ? scope.TargetReferences
                : scope.References;
            if (references.Count == 0)
            {
                throw new InvalidDataException(
                    $"Reference style {(targetAuthority ? "target " : string.Empty)}scope '{scope.Id}' must be non-empty.");
            }
            foreach (string file in ResolveStyleScope(
                         manifestDirectory,
                         (targetAuthority ? "target " : string.Empty) + scope.Id,
                         references))
            {
                if (seen.Add(file))
                    scoped.Add(file);
            }
            if (scope.Traits.Any(string.IsNullOrWhiteSpace))
                throw new InvalidDataException(
                    $"Reference style scope '{scope.Id}' traits must not contain empty values.");
            foreach (string trait in scope.Traits)
            {
                if (!traits.Contains(trait, StringComparer.Ordinal))
                    traits.Add(trait);
            }
        }

        return new ReferenceStyleAuthority(
            manifest.Id,
            asset.Kind,
            manifestPath,
            common,
            scoped,
            traits);
    }

    private ReferenceStyleAuthority ResolveReferenceStyle(
        string styleId,
        string assetKind) =>
        ResolveReferenceStyle(styleId, assetKind, targetAuthority: false);

    private ReferenceStyleAuthority ResolveReferenceStyle(
        string styleId,
        string assetKind,
        bool targetAuthority)
    {
        if (string.IsNullOrWhiteSpace(styleId))
            throw new InvalidDataException("Asset style family is required.");
        if (assetKind is not ("avatar" or "equipment"))
            throw new InvalidDataException(
                $"Reference style does not support asset kind '{assetKind}'.");

        string styleBase = Path.Combine(_root, "Styles");
        string manifestPath = ResolveContained(
            styleBase,
            styleId.Replace('\\', '/') + "/style.yaml",
            "Reference style manifest");
        if (!File.Exists(manifestPath))
            throw new InvalidDataException($"Reference style manifest is missing for '{styleId}'.");

        ReferenceStyleManifest manifest = ContractYaml.Load<ReferenceStyleManifest>(manifestPath);
        if (manifest.Version is not (2 or 3) ||
            !string.Equals(manifest.Id, styleId, StringComparison.Ordinal))
            throw new InvalidDataException($"Reference style manifest '{styleId}' has invalid identity/version.");
        if (manifest.Traits.Count == 0 || manifest.Traits.Any(string.IsNullOrWhiteSpace))
            throw new InvalidDataException("Reference style traits must be non-empty.");
        if (manifest.TraitsByKind.Values.SelectMany(x => x).Any(string.IsNullOrWhiteSpace))
            throw new InvalidDataException("Scoped reference style traits must not contain empty values.");

        Dictionary<string, List<string>> scopes = targetAuthority
            ? manifest.TargetReferences
            : manifest.References;
        if (targetAuthority && manifest.Version != 3)
            throw new InvalidDataException(
                $"Reference style manifest '{styleId}' must use version 3 for targetReferences.");
        if (!scopes.TryGetValue(assetKind, out List<string>? kindReferences) ||
            kindReferences.Count == 0)
            throw new InvalidDataException(
                $"Reference style {(targetAuthority ? "target " : string.Empty)}scope '{assetKind}' must be non-empty.");
        scopes.TryGetValue("common", out List<string>? commonReferences);
        commonReferences ??= new List<string>();

        string manifestDirectory = Path.GetDirectoryName(manifestPath)!;
        string scopePrefix = targetAuthority ? "target " : string.Empty;
        List<string> common = ResolveStyleScope(
            manifestDirectory,
            scopePrefix + "common",
            commonReferences);
        List<string> kind = ResolveStyleScope(
            manifestDirectory,
            scopePrefix + assetKind,
            kindReferences);
        if (common.Concat(kind).Distinct(StringComparer.OrdinalIgnoreCase).Count() !=
            common.Count + kind.Count)
            throw new InvalidDataException(
                "Applicable reference style image paths must be unique across scopes.");

        manifest.TraitsByKind.TryGetValue(assetKind, out List<string>? scopedTraits);
        scopedTraits ??= new List<string>();
        List<string> applicableTraits = manifest.Traits.Concat(scopedTraits).ToList();
        if (applicableTraits.Distinct(StringComparer.Ordinal).Count() != applicableTraits.Count)
            throw new InvalidDataException("Applicable reference style traits must be unique across shared and kind scopes.");

        return new ReferenceStyleAuthority(
            manifest.Id,
            assetKind,
            manifestPath,
            common,
            kind,
            applicableTraits);
    }
    private static List<string> ResolveStyleScope(
        string manifestDirectory,
        string scope,
        IEnumerable<string> references)
    {
        var resolved = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string relative in references)
        {
            if (!string.Equals(Path.GetExtension(relative), ".png", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException(
                    $"Reference style scope '{scope}' images must be PNG files.");
            string path = ResolveContained(manifestDirectory, relative, "Reference style image");
            if (!seen.Add(path))
                throw new InvalidDataException(
                    $"Reference style scope '{scope}' image paths must be unique.");
            ReadPngInfo(path);
            resolved.Add(path);
        }
        return resolved;
    }

    private static void ValidateReferenceMapping(AssetRecord asset, ReferenceContract contract)
    {
        if (string.IsNullOrWhiteSpace(contract.Composition))
            throw new InvalidDataException("Composition Sheet mapping is required.");
        string[] expectedParts =
            contract.RequiredParts.OrderBy(x => x, StringComparer.Ordinal).ToArray();
        string[] actualParts =
            contract.PartSheets.Keys.OrderBy(x => x, StringComparer.Ordinal).ToArray();
        if (!expectedParts.SequenceEqual(actualParts, StringComparer.Ordinal))
            throw new InvalidDataException("Part Sheet mapping must match RequiredParts exactly.");

        string composition =
            ResolveContained(asset.ReferenceDirectory, contract.Composition, "Composition Sheet");
        if (!string.Equals(Path.GetExtension(composition), ".png", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Composition Sheet must be a PNG file.");

        var uniquePaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            composition
        };
        foreach (string part in contract.RequiredParts)
        {
            string relative = contract.PartSheets[part];
            if (string.IsNullOrWhiteSpace(relative))
                throw new InvalidDataException($"Part Sheet mapping is empty for '{part}'.");
            string sheet =
                ResolveContained(asset.ReferenceDirectory, relative, $"Part Sheet '{part}'");
            if (!string.Equals(Path.GetExtension(sheet), ".png", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Part Sheet '{part}' must be a PNG file.");
            if (!uniquePaths.Add(sheet))
                throw new InvalidDataException(
                    "Composition and Part Sheet mappings must resolve to unique files.");
        }
    }

    private static PngInfo ReadPngInfo(string path)
    {
        if (!File.Exists(path))
            throw new InvalidDataException($"Required PNG is missing: {path}");
        byte[] header = new byte[24];
        using FileStream stream = File.OpenRead(path);
        if (stream.Read(header, 0, header.Length) != header.Length)
            throw new InvalidDataException($"PNG is truncated: {path}");
        ReadOnlySpan<byte> signature = new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 };
        if (!header.AsSpan(0, 8).SequenceEqual(signature) ||
            BinaryPrimitives.ReadUInt32BigEndian(header.AsSpan(8, 4)) != 13 ||
            !header.AsSpan(12, 4).SequenceEqual("IHDR"u8))
            throw new InvalidDataException($"Invalid PNG signature/IHDR: {path}");
        uint width = BinaryPrimitives.ReadUInt32BigEndian(header.AsSpan(16, 4));
        uint height = BinaryPrimitives.ReadUInt32BigEndian(header.AsSpan(20, 4));
        if (width == 0 || height == 0 || width > int.MaxValue || height > int.MaxValue)
            throw new InvalidDataException($"PNG dimensions are invalid: {path}");
        return new PngInfo((int)width, (int)height);
    }

    private static string ResolveContained(string root, string relative, string label)
    {
        if (string.IsNullOrWhiteSpace(relative) || Path.IsPathRooted(relative))
            throw new InvalidDataException($"{label} path must be a non-empty relative path.");
        string fullRoot =
            Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) +
            Path.DirectorySeparatorChar;
        string full = Path.GetFullPath(
            Path.Combine(root, relative.Replace('/', Path.DirectorySeparatorChar)));
        if (!full.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"{label} path escapes its authority root: {relative}");
        return full;
    }

    private AssetRecord RequireAsset(string assetId) =>
        DiscoverAssets().SingleOrDefault(x => x.Manifest.Id == assetId)
        ?? throw new InvalidOperationException($"Unknown asset id '{assetId}'.");

    private static bool IsReferenceDrivenDensity(AssetManifest manifest) =>
        string.Equals(manifest.Density, "reference-driven", StringComparison.Ordinal);

    internal static void ValidateManifestShape(AssetManifest m, string path)
    {
        if (m.Version is not (3 or 4))
            throw new InvalidDataException($"Active asset manifests must use version 3 or 4 in {path}.");
        if (string.IsNullOrWhiteSpace(m.Id) || string.IsNullOrWhiteSpace(m.UnitRef))
            throw new InvalidDataException($"Asset id and UnitRef are required in {path}.");
        if (string.IsNullOrWhiteSpace(m.Source.Base) || string.IsNullOrWhiteSpace(m.Source.Palette))
            throw new InvalidDataException($"Asset source base/palette are required in {path}.");
        if (string.IsNullOrWhiteSpace(m.Style.Family))
            throw new InvalidDataException($"Asset style family is required in {path}.");
        if (Path.IsPathRooted(m.Source.Base) || Path.IsPathRooted(m.Source.Palette))
            throw new InvalidDataException($"Asset source paths must be repository-portable relative paths in {path}.");

        if (m.Version == 4)
        {
            ModelFoundation.ValidateGeneralManifest(m, path);
            return;
        }

        if (m.Kind is not ("avatar" or "equipment"))
            throw new InvalidDataException($"Unsupported asset kind '{m.Kind}' for version 3 in {path}.");

        if (m.Kind == "avatar")
        {
            if (!string.IsNullOrWhiteSpace(m.Form) ||
                !string.IsNullOrWhiteSpace(m.Density) ||
                m.Attachment != null)
            {
                throw new InvalidDataException(
                    $"Avatar manifest cannot declare equipment form/density/attachment metadata in {path}.");
            }
            return;
        }

        if (string.IsNullOrWhiteSpace(m.Form))
            throw new InvalidDataException($"Equipment must declare a reusable physical form in {path}.");
        if (!string.IsNullOrWhiteSpace(m.Density) && !IsReferenceDrivenDensity(m))
            throw new InvalidDataException($"Equipment density must be 'reference-driven' when declared in {path}.");
        if (m.Attachment == null)
            throw new InvalidDataException($"Equipment must declare attachment metadata in {path}.");
        if (!AttachmentCapabilities.Contains(m.Attachment.Capability))
            throw new InvalidDataException(
                $"Equipment attachment capability '{m.Attachment.Capability}' is unsupported in {path}.");
        if (!AttachmentSides.Contains(m.Attachment.Side))
            throw new InvalidDataException(
                $"Equipment attachment side '{m.Attachment.Side}' is unsupported in {path}.");
        if (!string.Equals(m.Attachment.Anchor, "Mount", StringComparison.Ordinal))
            throw new InvalidDataException(
                $"Equipment attachment anchor must be 'Mount' in {path}.");
    }

    private static void ValidatePolicy(StorePolicy policy)
    {
        if (policy.Version is not (2 or 3) ||
            string.IsNullOrWhiteSpace(policy.Name) ||
            string.IsNullOrWhiteSpace(policy.Collection) ||
            string.IsNullOrWhiteSpace(policy.DefaultStyle))
            throw new InvalidDataException("Store policy is incomplete.");
        if (policy.Budget.MaxVoxelsPerAsset <= 0 || policy.Budget.MaxPartsPerAsset <= 0)
            throw new InvalidDataException("Store budgets must be positive.");
    }

    internal static void ValidateCollection(CollectionManifest collection)
    {
        if (collection.Version is not (1 or 2) ||
            string.IsNullOrWhiteSpace(collection.Id))
            throw new InvalidDataException("Active collection manifest must use version 1 or 2.");
        if (collection.Requirements.Select(x => x.Id).Distinct(StringComparer.Ordinal).Count() != collection.Requirements.Count)
            throw new InvalidDataException("Collection requirement ids must be unique.");

        foreach (CoverageRequirement requirement in collection.Requirements)
        {
            if (string.IsNullOrWhiteSpace(requirement.Id))
                throw new InvalidDataException("Collection requirement id is required.");
            if (collection.Version == 2)
            {
                if (!string.IsNullOrWhiteSpace(requirement.Kind) ||
                    !string.IsNullOrWhiteSpace(requirement.Form))
                {
                    throw new InvalidDataException(
                        $"Collection v2 requirement '{requirement.Id}' must use selector instead of legacy kind/form fields.");
                }
                ModelFoundation.ValidateSelector(
                    requirement.Selector
                    ?? throw new InvalidDataException(
                        $"Collection v2 requirement '{requirement.Id}' requires selector."),
                    $"Collection requirement '{requirement.Id}'");
                if (requirement.Minimum is null or <= 0)
                    throw new InvalidDataException(
                        $"Collection v2 requirement '{requirement.Id}' minimum must be positive.");
                continue;
            }

            if (requirement.Kind is not ("avatar" or "equipment"))
                throw new InvalidDataException($"Unsupported collection requirement kind '{requirement.Kind}'.");
            if (requirement.Kind == "equipment")
            {
                if (string.IsNullOrWhiteSpace(requirement.Form))
                    throw new InvalidDataException("Equipment collection requirements require a form.");
            }
            else if (!string.IsNullOrWhiteSpace(requirement.Form))
            {
                throw new InvalidDataException("Avatar collection requirements cannot declare equipment form.");
            }
        }
    }

    private static void EnsureUnique(
        IEnumerable<AssetRecord> assets,
        Func<AssetRecord, string> selector,
        string label)
    {
        string? duplicate = assets
            .GroupBy(selector, StringComparer.Ordinal)
            .FirstOrDefault(x => x.Count() > 1)?.Key;
        if (duplicate != null)
            throw new InvalidDataException($"Duplicate {label}: {duplicate}");
    }

    private string ResolveRelative(string root, string relative)
    {
        string fullRoot = Path.GetFullPath(_root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
        string full = Path.GetFullPath(Path.Combine(root, relative.Replace('/', Path.DirectorySeparatorChar)));
        if (!full.StartsWith(fullRoot, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"Relative path escapes repository root: {relative}");
        return full;
    }

    private static string Sanitize(string value)
    {
        var sb = new StringBuilder(value.Length);
        foreach (char c in value)
            sb.Append(char.IsLetterOrDigit(c) || c is '.' or '-' or '_' ? c : '_');
        return sb.ToString();
    }

    private static string PoseKey(string clip, float time) =>
        clip + "@" + time.ToString("0.###", CultureInfo.InvariantCulture);
}
