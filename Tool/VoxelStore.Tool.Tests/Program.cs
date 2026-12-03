using System.Diagnostics;
using System.Buffers.Binary;
using System.Text.Json;
using VoxelStore.Tool;

static void Require(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}


static void ExpectFailure(Action action, string contains)
{
    try
    {
        action();
    }
    catch (Exception ex)
    {
        if (ex.ToString().Contains(contains, StringComparison.OrdinalIgnoreCase))
            return;
        throw new InvalidOperationException(
            $"Expected failure containing '{contains}', got: {ex}", ex);
    }

    throw new InvalidOperationException(
        $"Expected failure containing '{contains}', but action succeeded.");
}

if (args.Contains("--grouped-layout-only", StringComparer.Ordinal))
{
    GeneralModelFoundationTests.RunLayoutContractOnly();
    return;
}

if (args.Contains("--purpose-policy-only", StringComparer.Ordinal))
{
    ModelPurposePolicyTests.Run(StoreEngine.FindRoot(null));
    return;
}

if (args.Contains("--model-intent-only", StringComparer.Ordinal))
{
    ModelIntentTests.Run(StoreEngine.FindRoot(null));
    return;
}

if (args.Contains("--model-intent-cli-only", StringComparer.Ordinal))
{
    ModelIntentCliTests.Run(StoreEngine.FindRoot(null));
    return;
}

if (args.Contains("--pose-profile-cli-only", StringComparer.Ordinal))
{
    PoseProfileCliTests.Run(StoreEngine.FindRoot(null));
    return;
}

if (args.Contains("--maintenance-coverage-only", StringComparer.Ordinal))
{
    MaintenanceCoverageJobTests.Run(StoreEngine.FindRoot(null));
    return;
}

if (args.Contains("--collection-requirement-match-only", StringComparer.Ordinal))
{
    CollectionRequirementMatchTests.Run(StoreEngine.FindRoot(null));
    return;
}

if (args.Contains("--campaign-defaults-only", StringComparer.Ordinal))
{
    CampaignDefaultsTests.Run(StoreEngine.FindRoot(null));
    return;
}

if (args.Contains("--manifest-v5-only", StringComparer.Ordinal))
{
    ManifestV5Tests.Run(StoreEngine.FindRoot(null));
    return;
}

if (args.Contains("--style-profile-only", StringComparer.Ordinal))
{
    StyleProfileTests.Run(StoreEngine.FindRoot(null));
    return;
}

if (args.Contains("--interface-profile-only", StringComparer.Ordinal))
{
    InterfaceProfileTests.Run(StoreEngine.FindRoot(null));
    return;
}

if (args.Contains("--collection-purpose-only", StringComparer.Ordinal))
{
    CollectionPurposeSelectorTests.Run();
    return;
}

if (args.Contains("--identity-migration-only", StringComparer.Ordinal))
{
    IdentityMigrationTests.Run(StoreEngine.FindRoot(null));
    return;
}

if (args.Contains("--generated-path-only", StringComparer.Ordinal))
{
    GeneratedPathContractTests.Run(StoreEngine.FindRoot(null));
    return;
}

if (args.Contains("--consumer-export-guard-only", StringComparer.Ordinal))
{
    ConsumerExportTests.RunPublicationGuard(StoreEngine.FindRoot(null));
    return;
}

if (args.Contains("--consumer-export-files-only", StringComparer.Ordinal))
{
    ConsumerExportTests.RunPackageShape();
    return;
}

if (args.Contains("--consumer-export-convergence-only", StringComparer.Ordinal))
{
    ConsumerExportTests.RunConvergenceAndCollision();
    return;
}

if (args.Contains("--consumer-export-identity-migration-only", StringComparer.Ordinal))
{
    ConsumerExportTests.RunIdentityMigration();
    return;
}

if (args.Contains("--consumer-export-real-only", StringComparer.Ordinal))
{
    ConsumerExportTests.RunRealStoreIntegration(StoreEngine.FindRoot(null));
    return;
}

if (args.Contains("--density-reference-only", StringComparer.Ordinal))
{
    RunReferenceDensityEvidenceTests(StoreEngine.FindRoot(null));
    return;
}

static void RunPoseProfilePolicyTests(string repositoryRoot)
{
    var policy = PoseProfilePolicy.Load(repositoryRoot);
    string[] legacyProfiles =
    {
        "avatar.grounded",
        "avatar.heavy",
        "avatar.agile",
        "avatar.floating",
        "avatar.winged",
        "avatar.caster",
        "equipment.blade",
        "equipment.heavy",
        "equipment.polearm",
        "equipment.ranged",
        "equipment.magical"
    };
    string[] generalModelProfiles =
    {
        "model.humanoid-combat",
        "model.humanoid-civilian",
        "model.creature-grounded-combat",
        "model.creature-flying-combat",
        "model.creature-floating-combat",
        "model.creature-grounded-ambient",
        "model.creature-flying-ambient"
    };
    Require(
        legacyProfiles.All(policy.Profiles.ContainsKey),
        "catalog preserves all eleven legacy motion profiles");
    Require(
        generalModelProfiles.All(policy.Profiles.ContainsKey),
        "catalog exposes all seven general-model motion profiles");
    Require(
        policy.Profiles.Count ==
        legacyProfiles.Length +
        generalModelProfiles.Length,
        "catalog contains only the expected legacy and general-model motion profiles");
    foreach (var (id, profile) in policy.Profiles)
    {
        foreach (string? form in profile.Forms.Count != 0
                     ? profile.Forms.Cast<string?>()
                     : new string?[] { null })
        {
            var asset = new AssetManifest
            {
                Id = "model.fixture",
                Kind = "model",
                PoseProfile = id,
                Classification = new AssetClassification
                {
                    Domain = profile.Domain,
                    Role = profile.Role,
                    Morphology = profile.Morphologies.Single(),
                    Form = form
                }
            };
            Require(ReferenceEquals(policy.Resolve(asset), profile), "explicit applicable profile resolves");
            foreach (string family in profile.Required.Concat(profile.Optional))
                _ = policy.LoopFor(family);
            asset.PoseProfile = null;
            ExpectFailure(() => policy.Resolve(asset), "explicit poseProfile");
            asset.PoseProfile = "missing.profile";
            ExpectFailure(() => policy.Resolve(asset), "Unknown pose profile");
            asset.PoseProfile = id;
            asset.Classification.Role = "incompatible-role";
            ExpectFailure(() => policy.Resolve(asset), "incompatible with");
            asset.Classification.Role = profile.Role;
            if (profile.Forms.Count != 0)
            {
                asset.Classification.Form = "not-a-supported-form";
                ExpectFailure(() => policy.Resolve(asset), "incompatible with");
                Require(!profile.Allows("Hit") && !profile.Allows("Death") && !profile.Allows("WalkForward"),
                    "equipment does not require or allow irrelevant avatar motion");
            }
        }
    }
    Require(policy.Profiles["avatar.floating"].Allows("Glide") &&
        !policy.Profiles["avatar.floating"].Allows("WalkForward"), "floating profile uses Glide");
    Require(policy.Profiles["avatar.winged"].Allows("Fly") &&
        !policy.Profiles["avatar.winged"].Allows("WalkForward"), "winged profile uses Fly");
    Require(policy.LoopFor("Glide") && policy.LoopFor("Fly") && !policy.LoopFor("Drop"), "profile loop rules");
    Require(policy.Profiles["equipment.ranged"].Allows("Aim") &&
        !policy.Profiles["equipment.blade"].Allows("Aim"), "optional families are profile-specific");

    var parsed = ContractYaml.Parse<AssetManifest>(
        "kind: model\nposeProfile: equipment.heavy\nclassification:\n  domain: combat\n  role: equipment\n  morphology: item\n  form: axe");
    Require(ReferenceEquals(policy.Resolve(parsed), policy.Profiles["equipment.heavy"]), "manifest parses explicit profile");
    policy.Families["Invalid"] = new PoseFamilyPolicy();
    ExpectFailure(policy.Validate, "explicit loop rule");
    policy.Families.Remove("Invalid");
    policy.Profiles["avatar.grounded"].Required.Add("Unknown");
    ExpectFailure(policy.Validate, "Invalid pose profile families");
}

static void RunOwnedPartReferenceContractTests()
{
    AssetManifest omitted = ContractYaml.Parse<AssetManifest>(
        """
        version: 4
        id: model.fixture
        kind: model
        unitRef: voxel-store/model/fixture
        interfaces:
          sockets:
          - capability: Hand
            side: Right
            frame: Equip.Hand.Right.0
        source:
          base: ./Source/Fixture
          palette: ./Source/Fixture.palette.yaml
        style:
          family: low-resolution-voxel.v1
        """);
    Require(
        omitted.Interfaces is not null &&
        omitted.Interfaces.Sockets.Count == 1 &&
        omitted.Interfaces.Sockets[0].PartReferences.Count == 0,
        "omitted partReferences must deserialize as an empty list");

    AssetManifest explicitEmpty = ContractYaml.Parse<AssetManifest>(
        """
        version: 4
        id: model.fixture
        kind: model
        unitRef: voxel-store/model/fixture
        interfaces:
          sockets:
          - capability: Hand
            side: Right
            frame: Equip.Hand.Right.0
            partReferences: []
        source:
          base: ./Source/Fixture
          palette: ./Source/Fixture.palette.yaml
        style:
          family: low-resolution-voxel.v1
        """);
    Require(
        explicitEmpty.Interfaces!.Sockets[0].PartReferences.Count == 0,
        "explicit empty partReferences must remain empty");

    AssetManifest referenced = ContractYaml.Parse<AssetManifest>(
        """
        version: 4
        id: model.fixture
        kind: model
        unitRef: voxel-store/model/fixture
        interfaces:
          sockets:
          - capability: Hand
            side: Right
            frame: Equip.Hand.Right.0
            partReferences:
            - partAnchor: Hand.Right.Anchor
              targetSocket: Grip.Primary
        source:
          base: ./Source/Fixture
          palette: ./Source/Fixture.palette.yaml
        style:
          family: low-resolution-voxel.v1
        """);
    AssetPartReference reference =
        referenced.Interfaces!.Sockets[0].PartReferences.Single();
    Require(
        reference.PartAnchor == "Hand.Right.Anchor" &&
        reference.TargetSocket == "Grip.Primary",
        "partReferences must deserialize exact authored frame names");

    string serialized = ContractYaml.Serialize(referenced);
    Require(
        serialized.Contains("partReferences:", StringComparison.Ordinal) &&
        serialized.Contains("partAnchor: Hand.Right.Anchor", StringComparison.Ordinal) &&
        serialized.Contains("targetSocket: Grip.Primary", StringComparison.Ordinal),
        "partReferences must serialize with camelCase fields");
    Require(
        serialized == ContractYaml.Serialize(referenced),
        "partReferences serialization must be deterministic");
    AssetManifest roundTrip = ContractYaml.Parse<AssetManifest>(serialized);
    Require(
        roundTrip.Interfaces!.Sockets[0].PartReferences.Single().TargetSocket ==
        "Grip.Primary",
        "partReferences must survive YAML round-trip");
}

static void RunHandOnlyHumanoidConventionTests(string repositoryRoot)
{
    string conventionPath = Path.Combine(
        repositoryRoot,
        "Styles",
        "low-resolution-voxel.v1",
        "model-humanoid-hand-only-convention.md");
    Require(
        File.Exists(conventionPath),
        "hand-only humanoid convention document must exist");

    string convention = File.ReadAllText(conventionPath);
    Require(
        convention.Contains("`Body` is torso-only", StringComparison.Ordinal) &&
        convention.Contains("Hand.Left", StringComparison.Ordinal) &&
        convention.Contains("Hand.Right", StringComparison.Ordinal) &&
        convention.Contains("Body -> Hand visual bridge", StringComparison.Ordinal),
        "hand-only convention must document torso-only Body, detached hands, and no Body-to-hand bridge");

    string agents = File.ReadAllText(Path.Combine(repositoryRoot, "AGENTS.md"));
    Require(
        agents.Contains(
            "Styles/low-resolution-voxel.v1/model-humanoid-hand-only-convention.md",
            StringComparison.Ordinal),
        "project authoring guidance must link the hand-only humanoid convention");
    string workflow = File.ReadAllText(Path.Combine(repositoryRoot, "WORKFLOW.md"));
    Require(
        workflow.Contains(
            "Styles/low-resolution-voxel.v1/model-humanoid-hand-only-convention.md",
            StringComparison.Ordinal) &&
        workflow.Contains("Body` is visually torso-only", StringComparison.Ordinal),
        "canonical workflow must use the torso-only hand convention");

    foreach (string modelName in new[]
             {
                 "BoneSentinel01",
                 "BoneSpearman01",
                 "BoneArcher01"
             })
    {
        string assetRoot = Path.Combine(
            repositoryRoot,
            "Assets",
            "Models",
            "Combat",
            "Actors",
            "Humanoids",
            modelName);
        AssetManifest manifest = ContractYaml.Load<AssetManifest>(
            Path.Combine(assetRoot, "asset.yaml"));
        Require(
            manifest.Interfaces is not null &&
            manifest.Interfaces.Sockets.Count(socket =>
                string.Equals(socket.Capability, "Hand", StringComparison.Ordinal)) == 2,
            $"{modelName} must retain two Body-owned Hand attachment sockets");

        foreach (AssetInterface socket in manifest.Interfaces!.Sockets.Where(socket =>
                     string.Equals(socket.Capability, "Hand", StringComparison.Ordinal)))
        {
            Require(
                socket.Frame is "Equip.Hand.Left.0" or "Equip.Hand.Right.0",
                $"{modelName} hand attachment socket must remain an exact Equip.Hand.* frame");
            Require(
                socket.PartReferences.Any(reference =>
                    reference.PartAnchor is "Hand.Left.Anchor" or "Hand.Right.Anchor"),
                $"{modelName} hand attachment socket must retain exact owned-hand references");
        }

        string source = File.ReadAllText(Path.Combine(
            assetRoot,
            "Source",
            modelName + ".voxel.yaml"));
        Require(
            source.Contains("- part: Hand.Left", StringComparison.Ordinal) &&
            source.Contains("- part: Hand.Right", StringComparison.Ordinal),
            $"{modelName} must author independent Hand.Left and Hand.Right parts");
        Require(
            source.Contains("- socket: Equip.Hand.Left.0", StringComparison.Ordinal) &&
            source.Contains("- socket: Equip.Hand.Right.0", StringComparison.Ordinal),
            $"{modelName} must retain Body-owned Equip.Hand.* sockets");
        Require(
            !source.Contains("UpperLimb.", StringComparison.Ordinal) &&
            !source.Contains("partReferenceInfluence", StringComparison.Ordinal),
            $"{modelName} must not reintroduce UpperLimb or weighted owned-part authoring");
    }
}

static string TempRoot()
{
    string path = Path.Combine(
        Path.GetTempPath(),
        "voxel-store-tests",
        Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(path);
    return path;
}

static string HeroStudioSubmodule(string repositoryRoot) =>
    Path.Combine(repositoryRoot, "Dependencies", "hero-studio");
static void CopyFile(string sourceRoot, string targetRoot, string relative)
{
    string source = Path.Combine(
        sourceRoot,
        relative.Replace('/', Path.DirectorySeparatorChar));
    string target = Path.Combine(
        targetRoot,
        relative.Replace('/', Path.DirectorySeparatorChar));
    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
    File.Copy(source, target, true);
}

static void SeedV5Registries(string repositoryRoot, string targetRoot)
{
    CopyFile(repositoryRoot, targetRoot, "Store/model-purpose.yaml");
    CopyFile(repositoryRoot, targetRoot, "Store/interface-profiles.yaml");
}

static void CopyDirectory(string source, string target)
{
    Directory.CreateDirectory(target);
    foreach (string file in Directory.GetFiles(source))
        File.Copy(file, Path.Combine(target, Path.GetFileName(file)), true);
    foreach (string directory in Directory.GetDirectories(source))
        CopyDirectory(directory, Path.Combine(target, Path.GetFileName(directory)));
}

static void StripPoseManagedProof(string root)
{
    if (!Directory.Exists(root))
        return;

    foreach (string fileName in new[]
             {
                 "pose-composition.generated.json",
                 "review.generated.json",
                 "visual-review.accepted.json"
             })
    foreach (string file in Directory.GetFiles(root, fileName, SearchOption.AllDirectories))
        File.Delete(file);
}
static void SetFixtureStorePolicyVersion(string root, int version)
{
    if (version is not (2 or 3))
        throw new ArgumentOutOfRangeException(nameof(version));
    string path = Path.Combine(root, "Store", "policy.yaml");
    string text = File.ReadAllText(path);
    if (text.StartsWith("version: 2", StringComparison.Ordinal))
        text = "version: " + version + text["version: 2".Length..];
    else if (text.StartsWith("version: 3", StringComparison.Ordinal))
        text = "version: " + version + text["version: 3".Length..];
    else
        throw new InvalidDataException("Fixture Store policy version is unsupported.");
    File.WriteAllText(path, text);
}

static void RestoreLegacyFixtureInlineAnimations(string assetsRoot)
{
    if (!Directory.Exists(assetsRoot))
        return;
    foreach (string specPath in Directory.GetFiles(
                 assetsRoot,
                 "*.voxel.yaml",
                 SearchOption.AllDirectories))
    {
        Hero.Voxel.Tool.VoxelSpecDocument spec =
            Hero.Voxel.Tool.VoxelSpecYaml.LoadSpec(specPath);
        if (spec.Animations is { Count: > 0 })
            continue;
        string sourceDirectory =
            Path.GetDirectoryName(specPath)!;
        string assetRoot =
            Directory.GetParent(sourceDirectory)!.FullName;
        string modelName =
            Path.GetFileName(assetRoot);
        string generated =
            Path.Combine(
                assetRoot,
                "Generated",
                modelName + ".animation.yaml");
        if (!File.Exists(generated))
            continue;
        string manifest = File.ReadAllText(generated);
        int clips = manifest.IndexOf(
            "clips:",
            StringComparison.Ordinal);
        if (clips < 0)
            continue;
        string inline = manifest[clips..]
            .Replace(
                "clips:",
                "animations:",
                StringComparison.Ordinal)
            .Replace(
                "\r\n- name:",
                "\r\n- clip:",
                StringComparison.Ordinal)
            .Replace(
                "\n- name:",
                "\n- clip:",
                StringComparison.Ordinal);
        File.AppendAllText(
            specPath,
            (File.ReadAllText(specPath).EndsWith('\n')
                ? string.Empty
                : Environment.NewLine) +
            inline);
    }
}

static void DeleteTree(string root)
{
    if (!Directory.Exists(root))
        return;
    foreach (string file in Directory.GetFiles(root, "*", SearchOption.AllDirectories))
        File.SetAttributes(file, FileAttributes.Normal);
    Directory.Delete(root, true);
}

static void WritePngHeader(string path, int width, int height, bool validSignature = true)
{
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    byte[] bytes = new byte[24];
    byte[] signature = { 137, 80, 78, 71, 13, 10, 26, 10 };
    if (validSignature)
        signature.CopyTo(bytes, 0);
    BinaryPrimitives.WriteUInt32BigEndian(bytes.AsSpan(8, 4), 13);
    "IHDR"u8.CopyTo(bytes.AsSpan(12, 4));
    BinaryPrimitives.WriteUInt32BigEndian(bytes.AsSpan(16, 4), (uint)width);
    BinaryPrimitives.WriteUInt32BigEndian(bytes.AsSpan(20, 4), (uint)height);
    File.WriteAllBytes(path, bytes);
}


static void RunReferenceDensitySelectorTests()
{
    var reference = new ReferenceContract
    {
        Version = 2,
        Composition = "composition.png",
        RequiredParts = new List<string> { "Staff" },
        PartSheets = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Staff"] = "Parts/Staff.png"
        }
    };

    var ruler = new VpuRulerPolicy
    {
        Version = 1,
        Scope = "per-unit",
        CandidateVpu = new List<int> { 2, 4, 6, 8, 10, 12, 16, 20, 24, 32, 40, 48 },
        Priors = new Dictionary<string, VpuRulerPrior>(StringComparer.Ordinal)
        {
            ["equipment"] = new() { Typical = new[] { 8, 24 } }
        },
        FeatureReadability = new VpuRulerFeatureReadability
        {
            AllowIntentionalOneVoxelFeature = true,
            UniversalMinimumFeatureVoxels = null
        },
        Selection = new VpuRulerSelection
        {
            Mode = "lowest-sufficient",
            PriorsAreHardBounds = false,
            PreserveWorldExtent = true,
            PreserveReferenceCadence = true
        }
    };
    ReferenceDensitySelector.ValidateRuler(ruler);

    var input = new ReferenceDensityInput
    {
        Version = 2,
        AssetClass = "equipment",
        TargetWorldLongAxis = 1.5,
        Parts = new Dictionary<string, ReferenceDensityPartInput>(StringComparer.Ordinal)
        {
            ["Staff"] = new()
            {
                PartSheet = "Parts/Staff.png",
                ObjectLongAxisPixels = 520,
                ApparentVoxelCount = 24,
                Features = new List<ReferenceDensityFeatureInput>
                {
                    new() { Id = "one-voxel-edge", Importance = "primary" },
                    new() { Id = "cage-gap", Importance = "secondary" }
                }
            }
        }
    };

    ReferenceDensitySelector.ValidateInput(input, reference);
    Require(
        Math.Abs(ReferenceDensitySelector.EstimateVpu(input) - 16.0) < 1e-9,
        "cadence estimate must derive per-unit VPU from apparent voxel count / world extent");

    int[] candidates = ReferenceDensitySelector.BuildCandidateSequence(input, ruler).ToArray();
    int[] candidatesAgain = ReferenceDensitySelector.BuildCandidateSequence(input, ruler).ToArray();
    Require(
        candidates.SequenceEqual(new[] { 8, 10, 12, 16, 20, 24 }) &&
        candidates.SequenceEqual(candidatesAgain),
        "v2 candidate neighborhood must be deterministic and use canonical low ruler values");

    var coarserUnit = new ReferenceDensityInput
    {
        Version = 2,
        AssetClass = "equipment",
        TargetWorldLongAxis = 1.5,
        Parts = new Dictionary<string, ReferenceDensityPartInput>(StringComparer.Ordinal)
        {
            ["Staff"] = new()
            {
                PartSheet = "Parts/Staff.png",
                ObjectLongAxisPixels = 520,
                ApparentVoxelCount = 12,
                Features = input.Parts["Staff"].Features
            }
        }
    };
    ReferenceDensitySelector.ValidateInput(coarserUnit, reference);
    Require(
        Math.Abs(ReferenceDensitySelector.EstimateVpu(coarserUnit) - 8.0) < 1e-9 &&
        !ReferenceDensitySelector.BuildCandidateSequence(coarserUnit, ruler).SequenceEqual(candidates),
        "two units with different apparent cadence must derive different per-unit estimates/search neighborhoods");

    var wrongSheet = new ReferenceDensityInput
    {
        Version = 2,
        AssetClass = "equipment",
        TargetWorldLongAxis = 1.5,
        Parts = new Dictionary<string, ReferenceDensityPartInput>(StringComparer.Ordinal)
        {
            ["Staff"] = new()
            {
                PartSheet = "Parts/Stale.png",
                ObjectLongAxisPixels = 520,
                ApparentVoxelCount = 24,
                Features = input.Parts["Staff"].Features
            }
        }
    };
    ExpectFailure(
        () => ReferenceDensitySelector.ValidateInput(wrongSheet, reference),
        "must match accepted reference authority");

    var invalidV2Feature = new ReferenceDensityInput
    {
        Version = 2,
        AssetClass = "equipment",
        TargetWorldLongAxis = 1.5,
        Parts = new Dictionary<string, ReferenceDensityPartInput>(StringComparer.Ordinal)
        {
            ["Staff"] = new()
            {
                PartSheet = "Parts/Staff.png",
                ObjectLongAxisPixels = 520,
                ApparentVoxelCount = 24,
                Features = new List<ReferenceDensityFeatureInput>
                {
                    new()
                    {
                        Id = "legacy-span",
                        Importance = "primary",
                        RequiredVoxelSpan = 2
                    }
                }
            }
        }
    };
    ExpectFailure(
        () => ReferenceDensitySelector.ValidateInput(invalidV2Feature, reference),
        "must not declare requiredVoxelSpan");

    // Legacy v1 remains readable during migration.
    var legacy = new ReferenceDensityInput
    {
        Version = 1,
        TargetWorldLongAxis = 1.5,
        Parts = new Dictionary<string, ReferenceDensityPartInput>(StringComparer.Ordinal)
        {
            ["Staff"] = new()
            {
                PartSheet = "Parts/Staff.png",
                ObjectLongAxisPixels = 520,
                Features = new List<ReferenceDensityFeatureInput>
                {
                    new()
                    {
                        Id = "legacy-bar",
                        PixelSpan = 10,
                        Importance = "secondary",
                        RequiredVoxelSpan = 3
                    }
                }
            }
        }
    };
    ReferenceDensitySelector.ValidateInput(legacy, reference);
    Require(
        Math.Abs(ReferenceDensitySelector.EstimateVpu(legacy) - 104.0) < 1e-9 &&
        ReferenceDensitySelector.BuildCandidateSequence(legacy).Take(2).SequenceEqual(new[] { 96, 112 }),
        "legacy v1 density behavior must remain readable until published assets migrate");

    var budget = new StoreBudget { MaxVoxelsPerAsset = 65536, MaxPartsPerAsset = 16 };
    ReferenceDensityCandidateAudit Candidate(
        int vpu,
        bool edge,
        bool gap,
        bool cadence = true,
        int edgeSpan = 1,
        int occupied = 8000) =>
        new()
        {
            Version = 1,
            Vpu = vpu,
            Features = new Dictionary<string, bool>(StringComparer.Ordinal)
            {
                ["one-voxel-edge"] = edge,
                ["cage-gap"] = gap
            },
            FeatureVoxelSpans = new Dictionary<string, int>(StringComparer.Ordinal)
            {
                ["one-voxel-edge"] = edgeSpan,
                ["cage-gap"] = 1
            },
            CadencePreserved = cadence,
            NormalizedWorldSize = new[] { 0.4, 0.4, 1.5 },
            IntegerBounds = new[] { 4, 4, Math.Max(1, (int)Math.Round(1.5 * vpu)) },
            OccupiedVoxels = occupied,
            AxisCompliant = true,
            GreedyMergedQuads = 120,
            Vertices = 480,
            Triangles = 240,
            SourceSha256 = new string('a', 64),
            PreviewSha256 = new string('b', 64)
        };

    ReferenceDensityCandidateEvidence oneVoxelPass =
        ReferenceDensitySelector.ValidateCandidate(
            input,
            Candidate(8, true, true, edgeSpan: 1),
            budget,
            new string('c', 64));
    Require(
        oneVoxelPass.Passed &&
        oneVoxelPass.FeatureVoxelSpans["one-voxel-edge"] == 1,
        "intentional one-voxel feature must be allowed when preserved and readable");

    ReferenceDensityCandidateEvidence lostFeature =
        ReferenceDensitySelector.ValidateCandidate(
            input,
            Candidate(10, false, true),
            budget,
            new string('d', 64));
    Require(
        !lostFeature.Passed &&
        lostFeature.LostFeatures.SequenceEqual(new[] { "one-voxel-edge" }),
        "candidate losing a meaningful feature must fail");

    ReferenceDensityCandidateEvidence cadenceMismatch =
        ReferenceDensitySelector.ValidateCandidate(
            input,
            Candidate(12, true, true, cadence: false),
            budget,
            new string('e', 64));
    Require(!cadenceMismatch.Passed, "candidate that materially changes reference cadence must fail");

    ReferenceDensityCandidateEvidence pass16 =
        ReferenceDensitySelector.ValidateCandidate(
            input,
            Candidate(16, true, true, edgeSpan: 1),
            budget,
            new string('f', 64));
    Require(
        ReferenceDensitySelector.SelectLowestSufficient(
            new[] { 8, 10, 12, 16 },
            new[] { lostFeature, cadenceMismatch, pass16, oneVoxelPass }) == 8,
        "selector must choose the lowest sufficient evaluated ruler candidate");

    ReferenceDensityCandidateEvidence coarserPass6 =
        ReferenceDensitySelector.ValidateCandidate(
            coarserUnit,
            Candidate(6, true, true, edgeSpan: 1),
            budget,
            new string('2', 64));
    int? coarserSelected = ReferenceDensitySelector.SelectLowestSufficient(
        ReferenceDensitySelector.BuildCandidateSequence(coarserUnit, ruler),
        new[] { coarserPass6 });
    Require(
        coarserSelected == 6,
        $"different per-unit cadence must be able to select a different VPU; expected 6 got {coarserSelected}");

    ReferenceDensityCandidateEvidence overBudget =
        ReferenceDensitySelector.ValidateCandidate(
            input,
            Candidate(20, true, true, occupied: 65537),
            budget,
            new string('1', 64));
    Require(!overBudget.Passed, "over-budget density candidate must be rejected");
}



static string EquipmentProfileVoxelSpec()
{
    var builder = new System.Text.StringBuilder();
    builder.AppendLine("name: FixtureStaff");
    builder.AppendLine("voxelsPerUnit: 64");
    builder.AppendLine("assemblyOrigin:");
    builder.AppendLine("  part: Staff");
    builder.AppendLine("parts:");
    builder.AppendLine("  - part: Staff");
    builder.AppendLine("    pivot: [2, 2, 48]");
    builder.AppendLine("    voxels:");
    builder.AppendLine("      - box: { min: [0, 0, 0], size: [4, 4, 96], color: staff }");
    builder.AppendLine("sockets:");
    builder.AppendLine("  - socket: Mount");
    builder.AppendLine("    parent: Staff");
    builder.AppendLine("    transform:");
    builder.AppendLine("      translate: [2, 2, 48]");
    builder.AppendLine("  - socket: Grip.Primary");
    builder.AppendLine("    parent: Staff");
    builder.AppendLine("    transform:");
    builder.AppendLine("      translate: [2, 2, 48]");
    builder.AppendLine("animations:");
    foreach (string family in new[] { "Idle", "Cast", "Drop" })
    foreach ((string name, int variant) in
             FixtureTakeNames(family)
                 .Select((name, index) => (name, index)))
    {
        bool loop = family == "Idle";
        float angle = 4f + variant * 7f + (family == "Cast" ? 18f : family == "Drop" ? 32f : 0f);
        builder.AppendLine("  - clip: " + name);
        builder.AppendLine("    family: " + family);
        builder.AppendLine("    duration: 1");
        builder.AppendLine("    loop: " + loop.ToString().ToLowerInvariant());
        if (family == "Drop")
        {
            builder.AppendLine("    referenceInfluence:");
            builder.AppendLine("      interpolation: smoothstep");
            builder.AppendLine("      keys:");
            builder.AppendLine("        - { time: 0, value: 1 }");
            builder.AppendLine("        - { time: 0.5, value: 0 }");
            builder.AppendLine("        - { time: 1, value: 0 }");
        }
        builder.AppendLine("    tracks:");
        builder.AppendLine("      - part: Staff");
        builder.AppendLine("        rotation:");
        builder.AppendLine("          interpolation: smoothstep");
        builder.AppendLine("          keys:");
        builder.AppendLine("            - time: 0");
        builder.AppendLine("              value: [0, 0, 0]");
        builder.AppendLine("            - time: 0.5");
        builder.AppendLine("              value: [" + angle.ToString(System.Globalization.CultureInfo.InvariantCulture) + ", 0, " + (variant * 3).ToString(System.Globalization.CultureInfo.InvariantCulture) + "]");
        builder.AppendLine("            - time: 1");
        builder.AppendLine("              value: [" + (family == "Drop" ? angle * 1.25f : 0f).ToString(System.Globalization.CultureInfo.InvariantCulture) + ", 0, 0]");
    }
    return builder.ToString();
}

static string[] FixtureTakeNames(string family) =>
    new[]
    {
        family + ".Forward",
        family + ".Reverse",
        family + ".Wide",
        family + ".Heavy"
    };

static void AcceptFixturePoseReview(
    StoreEngine engine,
    string root,
    string assetId,
    IEnumerable<(string Family, string Name)>? clipIdentities = null,
    bool approveCandidate = false)
{
    string capture = Path.Combine(
        root,
        "Capture",
        assetId.Replace('.', '_'));
    Directory.CreateDirectory(capture);
    (string Family, string Name)[] identities =
        (clipIdentities ??
         new[] { "Idle", "Cast", "Drop" }
             .SelectMany(family =>
                 FixtureTakeNames(family)
                     .Select(name => (family, name))))
        .OrderBy(x => x.Name, StringComparer.Ordinal)
        .ToArray();
    string[] clips = identities
        .Select(x => x.Name)
        .ToArray();
    PoseProfilePolicy policy = PoseProfilePolicy.Load(root);
    Hero.Voxel.Tool.CompiledAnimationClip[] compiledClips =
        identities
            .Select(identity =>
                new Hero.Voxel.Tool.CompiledAnimationClip(
                    identity.Name,
                    1f,
                    policy.LoopFor(identity.Family),
                    Array.Empty<Hero.Voxel.Tool.CompiledAnimationTrack>())
                {
                    Family = identity.Family
                })
            .ToArray();
    IReadOnlyList<PreviewPlanPoseFamily> comparisons =
        StoreEngine.BuildPreviewComparisons(
            compiledClips,
            policy);
    var captures = new List<object>();
    foreach (string clip in clips)
    for (int i = 0; i < 2; i++)
    {
        string file = clip.Replace('.', '-') + "-" + i + ".png";
        File.WriteAllBytes(Path.Combine(capture, file), new byte[] { 1, 2, 3, (byte)i });
        captures.Add(new { checkpoint = assetId + "__" + clip + "__p" + i, file });
    }
    int comparisonIndex = 0;
    foreach (PreviewPlanPoseFamily family in comparisons)
    foreach (string checkpoint in PoseVisualReview.ExpectedCheckpoints(assetId, family))
    {
        string file = "comparison-" + comparisonIndex++.ToString("D3") + ".png";
        File.WriteAllBytes(
            Path.Combine(capture, file),
            new byte[] { 4, 5, 6, (byte)(comparisonIndex % 251) });
        captures.Add(new { checkpoint, file });
    }

    string report = Path.Combine(capture, "game-view-capture.json");
    File.WriteAllText(
        report,
        System.Text.Json.JsonSerializer.Serialize(new { captures }));

    var review = new PoseVisualReviewDocument
    {
        Version = 1,
        AssetId = assetId,
        Outcome = "PASS"
    };
    foreach (PreviewPlanPoseFamily family in comparisons)
    {
        string[] takes = family.Takes.ToArray();
        var familyReview = new PoseFamilyVisualReview
        {
            Family = family.Family,
            Summary = "Fixture review confirms distinct valid pose trajectories.",
            Individual = takes.ToDictionary(
                take => take,
                _ => "PASS",
                StringComparer.Ordinal)
        };
        for (int i = 0; i < takes.Length; i++)
        for (int j = i + 1; j < takes.Length; j++)
            familyReview.Pairwise.Add(
                new PosePairwiseVisualReview
                {
                    Left = takes[i],
                    Right = takes[j],
                    Outcome = "PASS",
                    Note = "Fixture pair has a distinct rendered trajectory."
                });
        review.Families.Add(familyReview);
    }
    string visualReview = Path.Combine(capture, "visual-review.json");
    File.WriteAllText(
        visualReview,
        PoseVisualReview.Serialize(review));
    if (approveCandidate)
    {
        engine.ApprovePoses(
            assetId,
            report,
            visualReview);
        SetFixtureStorePolicyVersion(
            root,
            3);
        engine.ComposePoses(
            assetId,
            provisional: false,
            write: true);
        engine.Generate(
            assetId);
        engine.Proof(
            assetId);
    }
    engine.AcceptPoseReview(assetId, report, visualReview);
}
static (string Root, string AssetRoot) PrepareDensityEquipmentFixture(string repositoryRoot)
{
    string root = TempRoot();
    try
    {
        CopyDirectory(Path.Combine(repositoryRoot, "Store"), Path.Combine(root, "Store"));
        SetFixtureStorePolicyVersion(root, 2);
        CopyDirectory(Path.Combine(repositoryRoot, "Collections"), Path.Combine(root, "Collections"));
        CopyFile(repositoryRoot, root, "toolchain/hero-voxel.lock.yaml");
        CopyDirectory(
            Path.Combine(repositoryRoot, "Styles", "low-resolution-voxel.v1"),
            Path.Combine(root, "Styles", "low-resolution-voxel.v1"));

        string assetRoot = Path.Combine(
            root,
            "Assets",
            "Models",
            "Combat",
            "Equipment",
            "Items",
            "FixtureStaff");
        Directory.CreateDirectory(Path.Combine(assetRoot, "Reference", "Parts"));
        Directory.CreateDirectory(Path.Combine(assetRoot, "Source"));

        File.WriteAllText(
            Path.Combine(assetRoot, "asset.yaml"),
            """
            version: 5
            id: model.fixture-staff
            kind: model
            poseProfile: equipment.magical
            unitRef: voxel-store/model/fixture-staff
            classification:
              domain: combat
              role: equipment
              morphology: item
              form: staff
              traits: [handheld]
            interfaces:
              profile: combat.handheld-item.v1
              sockets: []
              anchors:
                - capability: Hand
                  side: Any
                  frame: Mount
            source:
              base: ./Source/FixtureStaff
              palette: ./Source/FixtureStaff.palette.yaml
            style:
              family: low-resolution-voxel.v1
              profile: combat.dungeon.v1
            """);
        File.WriteAllText(
            Path.Combine(assetRoot, "Reference", "reference.yaml"),
            """
            version: 2
            composition: composition.png
            requiredParts:
              - Staff
            partSheets:
              Staff: Parts/Staff.png
            """);
        WritePngHeader(Path.Combine(assetRoot, "Reference", "composition.png"), 1200, 800);
        WritePngHeader(Path.Combine(assetRoot, "Reference", "Parts", "Staff.png"), 800, 800);
        File.WriteAllText(
            Path.Combine(assetRoot, "Source", "FixtureStaff.palette.yaml"),
            """
            version: 1
            colors:
              staff: "#75462BFF"
            """);
        File.WriteAllText(
            Path.Combine(assetRoot, "Source", "FixtureStaff.voxel.yaml"),
            EquipmentProfileVoxelSpec());

        var engine = new StoreEngine(root, HeroStudioSubmodule(repositoryRoot));
        engine.SealReference("model.fixture-staff");
        engine.Generate("model.fixture-staff");
        Require(
            !Directory.Exists(
                Path.Combine(
                    assetRoot,
                    "Proof",
                    "Standalone")) &&
            !Directory.Exists(
                Path.Combine(
                    assetRoot,
                    "Proof",
                    "Parts")),
            "generate must refresh generated model output without rendering proof");

        AssetRecord fixtureStaff =
            engine.DiscoverAssets().Single(
                asset => asset.Manifest.Id == "model.fixture-staff");
        string generatedVox = fixtureStaff.GeneratedVoxPath;
        byte[] currentGeneratedVox =
            File.ReadAllBytes(generatedVox);
        File.Delete(generatedVox);
        ExpectFailure(
            () => engine.Proof("model.fixture-staff"),
            "run generate before proof");
        File.WriteAllBytes(
            generatedVox,
            currentGeneratedVox);

        string sourcePath =
            Path.Combine(
                assetRoot,
                "Source",
                "FixtureStaff.voxel.yaml");
        string currentSource =
            File.ReadAllText(sourcePath);
        string changedSource =
            currentSource.Replace(
                "size: [4, 4, 96]",
                "size: [4, 4, 95]",
                StringComparison.Ordinal);
        Require(
            !string.Equals(
                currentSource,
                changedSource,
                StringComparison.Ordinal),
            "source-currentness fixture must change generated geometry");
        File.WriteAllText(
            sourcePath,
            changedSource);
        ExpectFailure(
            () => engine.Proof("model.fixture-staff"),
            "run generate before proof");
        File.WriteAllText(
            sourcePath,
            currentSource);

        string generatedAnimation =
            fixtureStaff.GeneratedAnimationPath;
        Require(
            File.Exists(generatedAnimation),
            "pose-authored fixture generation must emit an animation manifest");
        File.AppendAllText(
            generatedAnimation,
            Environment.NewLine + "# stale");
        bool staleProofRejected = false;
        string staleProofError = "<no exception>";
        try
        {
            engine.Proof("model.fixture-staff");
        }
        catch (Exception ex)
        {
            staleProofError = ex.ToString();
            staleProofRejected =
                ex.Message.Contains(
                    "run generate before proof",
                    StringComparison.OrdinalIgnoreCase);
        }
        Require(
            staleProofRejected,
            "proof must reject stale generated output instead of silently regenerating it: " +
            staleProofError);

        engine.Generate("model.fixture-staff");
        engine.Proof("model.fixture-staff");
        Require(
            Directory.Exists(
                Path.Combine(
                    assetRoot,
                    "Proof",
                    "Standalone")) &&
            Directory.Exists(
                Path.Combine(
                    assetRoot,
                    "Proof",
                    "Parts")),
            "proof must render the canonical standalone and parts evidence after current generation");
        AcceptFixturePoseReview(engine, root, "model.fixture-staff");
        engine.Seal("model.fixture-staff");
        AssetStatusSnapshot sealedStatus =
            engine.AssetStatus("model.fixture-staff");
        Require(
            sealedStatus.Asset.Gates.All(gate => gate.Passed),
            "focused status must pass every asset-owned gate after Generate -> Proof -> review -> Seal on the disposable fixture");
        return (root, assetRoot);
    }
    catch
    {
        DeleteTree(root);
        throw;
    }
}


static void RunReferenceDensityEvidenceTests(string repositoryRoot)
{
    const string densityFixtureId = "model.fixture-staff";
    (string root, string assetRoot) = PrepareDensityEquipmentFixture(repositoryRoot);
    try
    {
        string densityRoot = Path.Combine(assetRoot, "Density");
        DeleteTree(densityRoot);
        string manifestPath = Path.Combine(assetRoot, "asset.yaml");
        string legacyManifest = File.ReadAllText(manifestPath);
        var legacyEngine = new StoreEngine(root, HeroStudioSubmodule(repositoryRoot));
        legacyEngine.Seal(densityFixtureId);
        var legacySnapshot = legacyEngine.Scan(false, false);
        Require(
            legacySnapshot.Assets.Single().Published &&
            legacySnapshot.Assets.Single().Gates.All(x => x.Id != "density"),
            "legacy equipment must remain publishable without density evidence during migration");

        File.WriteAllText(
            manifestPath,
            legacyManifest.Replace(
                "traits: [handheld]",
                "traits: [handheld]\ndensity: reference-driven",
                StringComparison.Ordinal));

        Directory.CreateDirectory(densityRoot);
        string inputPath = Path.Combine(densityRoot, "input.yaml");
        string originalInput =
            """
            version: 2
            assetClass: equipment
            targetWorldLongAxis: 1.5
            parts:
              Staff:
                partSheet: Parts/Staff.png
                objectLongAxisPixels: 520
                apparentVoxelCount: 18
                features:
                  - id: one-voxel-edge
                    importance: primary
                  - id: cage-gap
                    importance: secondary
            """;
        File.WriteAllText(inputPath, originalInput);

        void WriteCandidate(
            int vpu,
            bool edge,
            bool gap,
            bool cadencePreserved,
            int edgeSpan = 1)
        {
            string candidateRoot = Path.Combine(
                densityRoot, "Candidates", $"vpu-{vpu:D3}");
            string sourcePath = Path.Combine(candidateRoot, "Source", "candidate.voxel.yaml");
            string previewPath = Path.Combine(candidateRoot, "Proof", "hero.png");
            Directory.CreateDirectory(Path.GetDirectoryName(sourcePath)!);
            File.WriteAllText(sourcePath, $"name: candidate-{vpu}\nvoxelsPerUnit: {vpu}\n");
            WritePngHeader(previewPath, 512, 512);

            var audit = new ReferenceDensityCandidateAudit
            {
                Version = 1,
                Vpu = vpu,
                Features = new Dictionary<string, bool>(StringComparer.Ordinal)
                {
                    ["one-voxel-edge"] = edge,
                    ["cage-gap"] = gap
                },
                FeatureVoxelSpans = new Dictionary<string, int>(StringComparer.Ordinal)
                {
                    ["one-voxel-edge"] = edgeSpan,
                    ["cage-gap"] = 1
                },
                CadencePreserved = cadencePreserved,
                NormalizedWorldSize = new[] { 0.4, 0.4, 1.5 },
                IntegerBounds = new[]
                {
                    4,
                    4,
                    (int)Math.Round(1.5 * vpu)
                },
                OccupiedVoxels = 600 + vpu,
                AxisCompliant = true,
                GreedyMergedQuads = 90 + vpu,
                Vertices = (90 + vpu) * 4,
                Triangles = (90 + vpu) * 2,
                SourceSha256 = HeroVoxelProvider.HashFile(sourcePath),
                PreviewSha256 = HeroVoxelProvider.HashFile(previewPath)
            };
            File.WriteAllText(
                Path.Combine(candidateRoot, "audit.json"),
                JsonSerializer.Serialize(audit, new JsonSerializerOptions { WriteIndented = true }));
        }

        WriteCandidate(8, edge: true, gap: false, cadencePreserved: true, edgeSpan: 1);
        WriteCandidate(12, edge: true, gap: true, cadencePreserved: true, edgeSpan: 1);

        StoreSnapshot missingDensity = new StoreEngine(root, HeroStudioSubmodule(repositoryRoot)).Scan(false, false);
        AssetHealth missingDensityStaff = missingDensity.Assets.Single();
        Require(
            !missingDensityStaff.Published &&
            missingDensityStaff.FailedGate == "density" &&
            missingDensity.NextJob?.Target == densityFixtureId &&
            missingDensity.NextJob.Reason.Contains("density", StringComparison.Ordinal),
            "opted-in equipment missing density evidence must block at density on the same maintenance asset");

        var engine = new StoreEngine(root, HeroStudioSubmodule(repositoryRoot));
        ReferenceDensityEvidence first = engine.SelectDensity(
            densityFixtureId,
            write: false);
        ReferenceDensityEvidence second = engine.SelectDensity(
            densityFixtureId,
            write: false);
        string firstJson = JsonSerializer.Serialize(first);
        string secondJson = JsonSerializer.Serialize(second);
        Require(
            first.Version == 2 &&
            first.RulerVersion == 1 &&
            !string.IsNullOrWhiteSpace(first.RulerSha256) &&
            Math.Abs(first.EstimatedVpu - 12.0) < 1e-9 &&
            first.ApparentVoxelCounts["Staff"] == 18 &&
            first.CandidateSequence.SequenceEqual(new[] { 8, 10, 12, 16, 20, 24 }) &&
            first.SelectedVpu == 12 &&
            first.Candidates.Single(x => x.Vpu == 12).FeatureVoxelSpans["one-voxel-edge"] == 1 &&
            firstJson == secondJson,
            "v2 density operation must bind ruler/cadence evidence and select the lowest passing low-VPU candidate deterministically");

        engine.SelectDensity(densityFixtureId, write: true);
        AssetRecord staff = engine.DiscoverAssets().Single();
        StoreSnapshot sourceMismatch = new StoreEngine(root, HeroStudioSubmodule(repositoryRoot)).Scan(false, false);
        Require(
            sourceMismatch.Assets.Single().FailedGate == "source" &&
            sourceMismatch.Assets.Single().Gates.Single(x => x.Id == "source").Message.Contains(
                "does not match selected density VPU",
                StringComparison.Ordinal),
            "current density evidence with mismatched canonical VPU must fail at source");

        string canonicalSpec = Path.Combine(assetRoot, "Source", "FixtureStaff.voxel.yaml");
        string originalCanonicalSpec = File.ReadAllText(canonicalSpec);
        File.WriteAllText(
            canonicalSpec,
            System.Text.RegularExpressions.Regex.Replace(
                originalCanonicalSpec,
                @"(?m)^voxelsPerUnit:\s*\d+\s*$",
                "voxelsPerUnit: 12"));
        StoreSnapshot densityAndSourceCurrent = new StoreEngine(root, HeroStudioSubmodule(repositoryRoot)).Scan(false, false);
        Require(
            densityAndSourceCurrent.Assets.Single().Gates.Single(x => x.Id == "density").Passed &&
            densityAndSourceCurrent.Assets.Single().Gates.Single(x => x.Id == "source").Passed &&
            densityAndSourceCurrent.Assets.Single().FailedGate == "generation",
            "matching per-unit density/source VPU must advance beyond the source gate");
        File.WriteAllText(canonicalSpec, originalCanonicalSpec);

        StorePolicy storePolicy = ContractYaml.Load<StorePolicy>(
            Path.Combine(root, "Store", "policy.yaml"));
        engine.ValidateDensityEvidence(staff, storePolicy);

        (int ExitCode, string StdOut, string StdErr) RunDensityCli(bool write)
        {
            var start = new ProcessStartInfo("dotnet")
            {
                WorkingDirectory = root,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false
            };
            start.ArgumentList.Add(typeof(StoreEngine).Assembly.Location);
            start.ArgumentList.Add("density");
            start.ArgumentList.Add(densityFixtureId);
            start.ArgumentList.Add("--root");
            start.ArgumentList.Add(root);
            if (write)
                start.ArgumentList.Add("--write");
            using Process process =
                Process.Start(start) ?? throw new InvalidOperationException("Failed to start density CLI.");
            string stdout = process.StandardOutput.ReadToEnd();
            string stderr = process.StandardError.ReadToEnd();
            process.WaitForExit();
            return (process.ExitCode, stdout, stderr);
        }

        var cli1 = RunDensityCli(write: false);
        var cli2 = RunDensityCli(write: false);
        Require(
            cli1.ExitCode == 0 &&
            cli2.ExitCode == 0 &&
            cli1.StdOut == cli2.StdOut,
            $"density CLI must produce deterministic output: {cli1.StdErr}{cli2.StdErr}");

        File.WriteAllText(
            inputPath,
            originalInput.Replace(
                "targetWorldLongAxis: 1.5",
                "targetWorldLongAxis: 1.6",
                StringComparison.Ordinal));
        ExpectFailure(
            () => engine.ValidateDensityEvidence(staff, storePolicy),
            "stale");
        StoreSnapshot staleDensity = new StoreEngine(root, HeroStudioSubmodule(repositoryRoot)).Scan(false, false);
        Require(
            staleDensity.Assets.Single().FailedGate == "density",
            "changed target extent must stale density at the density gate");
        File.WriteAllText(inputPath, originalInput);
        engine.SelectDensity(densityFixtureId, write: true);

        File.WriteAllText(
            inputPath,
            originalInput.Replace(
                "apparentVoxelCount: 18",
                "apparentVoxelCount: 20",
                StringComparison.Ordinal));
        ExpectFailure(
            () => engine.ValidateDensityEvidence(staff, storePolicy),
            "stale");
        File.WriteAllText(inputPath, originalInput);
        engine.SelectDensity(densityFixtureId, write: true);

        string rulerPath = Path.Combine(root, "Store", "vpu-ruler.yaml");
        string originalRuler = File.ReadAllText(rulerPath);
        File.WriteAllText(rulerPath, originalRuler + Environment.NewLine + "# ruler-revision-test");
        ExpectFailure(
            () => engine.ValidateDensityEvidence(staff, storePolicy),
            "stale");
        File.WriteAllText(rulerPath, originalRuler);
        engine.SelectDensity(densityFixtureId, write: true);

        string partSheet = Path.Combine(assetRoot, "Reference", "Parts", "Staff.png");
        byte[] partSheetBytes = File.ReadAllBytes(partSheet);
        WritePngHeader(partSheet, 999, 999);
        ExpectFailure(
            () => engine.ValidateDensityEvidence(staff, storePolicy),
            "stale");
        File.WriteAllBytes(partSheet, partSheetBytes);
        engine.SelectDensity(densityFixtureId, write: true);

        string candidatePreview = Path.Combine(
            densityRoot, "Candidates", "vpu-012", "Proof", "hero.png");
        byte[] previewBytes = File.ReadAllBytes(candidatePreview);
        WritePngHeader(candidatePreview, 513, 512);
        ExpectFailure(
            () => engine.ValidateDensityEvidence(staff, storePolicy),
            "preview evidence is stale");
        File.WriteAllBytes(candidatePreview, previewBytes);
        engine.ValidateDensityEvidence(staff, storePolicy);
    }
    finally
    {
        DeleteTree(root);
    }
}

static string PrepareReferenceFixture(string sourceRoot, string referenceYaml)
{
    string root = TempRoot();
    Directory.CreateDirectory(Path.Combine(root, "Store"));
    Directory.CreateDirectory(Path.Combine(root, "Collections"));
    File.WriteAllText(
        Path.Combine(root, "Store", "policy.yaml"),
        """
        version: 2
        name: ReferenceFixture
        collection: combat-foundation.v1
        defaultStyle: low-resolution-voxel.v1
        allowOptionalExpansion: false
        budget:          maxVoxelsPerAsset: 4096
          maxPartsPerAsset: 16
        """);
    File.WriteAllText(
        Path.Combine(root, "Collections", "combat-foundation.v1.yaml"),
        """
        version: 1
        id: combat-foundation.v1
        requirements: []
        """);
    CopyFile(
        sourceRoot,
        root,
        "toolchain/hero-voxel.lock.yaml");

    string styleRoot = Path.Combine(root, "Styles", "low-resolution-voxel.v1");
    Directory.CreateDirectory(styleRoot);
    File.WriteAllText(
        Path.Combine(styleRoot, "style.yaml"),
        """
        version: 2
        id: low-resolution-voxel.v1
        references:
          avatar:
            - reference-01.png
            - reference-02.png
            - reference-03.png
          equipment:
            - equipment-bow-source.png
        traits:
          - chunky low-resolution voxel forms
          - chibi proportion language
        traitsByKind:
          equipment:
            - purposeful secondary construction detail
        """);
    WritePngHeader(Path.Combine(styleRoot, "reference-01.png"), 1200, 900);
    WritePngHeader(Path.Combine(styleRoot, "reference-02.png"), 1200, 900);
    WritePngHeader(Path.Combine(styleRoot, "reference-03.png"), 1200, 900);
    WritePngHeader(Path.Combine(styleRoot, "equipment-bow-source.png"), 1200, 900);

    string assetRoot = Path.Combine(
        root, "Assets", "Avatars", "FixtureAvatar");
    Directory.CreateDirectory(assetRoot);
    File.WriteAllText(
        Path.Combine(assetRoot, "asset.yaml"),
        """
        version: 3
        id: avatar.fixture-avatar
        kind: avatar
        unitRef: voxel-store/avatar/fixture-avatar
        source:
          base: ./Source/FixtureAvatar
          palette: ./Source/FixtureAvatar.palette.yaml
        style:
          family: low-resolution-voxel.v1
        """);
    string referenceRoot = Path.Combine(assetRoot, "Reference");
    Directory.CreateDirectory(referenceRoot);
    File.WriteAllText(Path.Combine(referenceRoot, "reference.yaml"), referenceYaml);
    return root;
}

static GateResult ReferenceGate(StoreSnapshot snapshot) =>
    snapshot.Assets.Single().Gates.Single(x => x.Id == "reference");


static void RunTargetStyleAuthorityTests(string sourceRoot)
{
    string root = PrepareReferenceFixture(
        sourceRoot,
        """
        version: 2
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        """);
    try
    {
        var engine = new StoreEngine(root);
        ReferenceStyleAuthority legacyConstruction = engine.ResolveReferenceStyle("equipment");
        string legacyConstructionHash = engine.ReferenceStyleAuthoritySha256(legacyConstruction);
        Require(
            legacyConstruction.CommonReferencePaths.Count == 0 &&
            legacyConstruction.KindReferencePaths.Count == 1 &&
            Path.GetFileName(legacyConstruction.KindReferencePaths[0]) == "equipment-bow-source.png",
            "v2 construction style resolution must remain unchanged");
        ExpectFailure(
            () => engine.ResolveTargetReferenceStyle("equipment"),
            "version 3");

        string stylePath = Path.Combine(
            root, "Styles", "low-resolution-voxel.v1", "style.yaml");
        string v2 = File.ReadAllText(stylePath);
        string v3 = v2
            .Replace("version: 2", "version: 3", StringComparison.Ordinal)
            .Replace(
                "traits:",
                """
                targetReferences:
                  common:
                    - reference-02.png
                  equipment:
                    - equipment-bow-source.png
                  avatar:
                    - reference-01.png
                traits:
                """,
                StringComparison.Ordinal);
        File.WriteAllText(stylePath, v3);

        var v3Engine = new StoreEngine(root);
        ReferenceStyleAuthority v3Construction = v3Engine.ResolveReferenceStyle("equipment");
        string v3ConstructionHash = v3Engine.ReferenceStyleAuthoritySha256(v3Construction);
        Require(
            string.Equals(legacyConstructionHash, v3ConstructionHash, StringComparison.Ordinal),
            "adding targetReferences must not change legacy construction-style authority hash");

        ReferenceStyleAuthority target = v3Engine.ResolveTargetReferenceStyle("equipment");
        Require(
            target.CommonReferencePaths.Count == 1 &&
            Path.GetFileName(target.CommonReferencePaths[0]) == "reference-02.png" &&
            target.KindReferencePaths.Count == 1 &&
            Path.GetFileName(target.KindReferencePaths[0]) == "equipment-bow-source.png",
            "v3 target style must resolve target common plus matching-kind references");

        File.WriteAllText(
            stylePath,
            v3.Replace(
                "  equipment:\n    - equipment-bow-source.png\n  avatar:",
                "  avatar:",
                StringComparison.Ordinal));
        ExpectFailure(
            () => new StoreEngine(root).ResolveTargetReferenceStyle("equipment"),
            "target scope 'equipment' must be non-empty");
    }
    finally
    {
        DeleteTree(root);
    }
    var activeEngine = new StoreEngine(sourceRoot);
    ReferenceStyleAuthority activeTarget =
        activeEngine.ResolveTargetReferenceStyle("equipment");
    Require(
        activeTarget.CommonReferencePaths.Count == 1 &&
        Path.GetFileName(activeTarget.CommonReferencePaths[0]) == "reference-02.png" &&
        activeTarget.KindReferencePaths.Select(Path.GetFileName).SequenceEqual(
            new[] { "equipment-bow-source.png", "equipment-general-reference.png" },
            StringComparer.Ordinal),
        "active equipment target authority must include polished common plus existing equipment guidance");

    foreach (AssetRecord asset in activeEngine.DiscoverAssets())
    {
        string auditPath = Path.Combine(asset.ReferenceDirectory, "audit.generated.json");
        AuditEvidence audit =
            JsonSerializer.Deserialize<AuditEvidence>(File.ReadAllText(auditPath))
            ?? throw new InvalidDataException($"Invalid reference audit: {auditPath}");
        ReferenceStyleAuthority construction =
            activeEngine.ResolveReferenceStyle(asset.Manifest.Kind);
        Require(
            string.Equals(
                audit.StyleAuthoritySha256,
                activeEngine.ReferenceStyleAuthoritySha256(construction),
                StringComparison.OrdinalIgnoreCase),
            $"legacy construction-style authority must remain current for {asset.Manifest.Id}");
    }
}


static void RunReferenceV3StructureTests(string sourceRoot)
{
    static string ReferenceRoot(string root) => Path.Combine(
        root,
        "Assets",
        "Avatars",
        "FixtureAvatar",
        "Reference");

    static void WriteBaseVisuals(string referenceRoot)
    {
        Directory.CreateDirectory(Path.Combine(referenceRoot, "Parts"));
        WritePngHeader(Path.Combine(referenceRoot, "composition.png"), 1200, 800);
        WritePngHeader(Path.Combine(referenceRoot, "Parts", "Body.png"), 800, 800);
        WritePngHeader(Path.Combine(referenceRoot, "target.png"), 1200, 900);
        File.WriteAllText(Path.Combine(referenceRoot, "target.provenance.json"), "{}");
        File.WriteAllText(Path.Combine(referenceRoot, "fidelity.audit.json"), "{}");
    }

    string v2Root = PrepareReferenceFixture(
        sourceRoot,
        """
        version: 2
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        """);
    try
    {
        string referenceRoot = ReferenceRoot(v2Root);
        Directory.CreateDirectory(Path.Combine(referenceRoot, "Parts"));
        WritePngHeader(Path.Combine(referenceRoot, "composition.png"), 1200, 800);
        WritePngHeader(Path.Combine(referenceRoot, "Parts", "Body.png"), 800, 800);
        StoreEngine engine = new(v2Root);
        ReferenceContract contract =
            engine.ValidateReferenceContractStructure(engine.DiscoverAssets().Single());
        Require(contract.Version == 2, "valid legacy v2 reference contract must remain accepted");
    }
    finally
    {
        DeleteTree(v2Root);
    }

    const string validV3 =
        """
        version: 3
        target:
          image: target.png
          provenance: target.provenance.json
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        fidelity: fidelity.audit.json
        """;

    string validRoot = PrepareReferenceFixture(sourceRoot, validV3);
    try
    {
        string referenceRoot = ReferenceRoot(validRoot);
        WriteBaseVisuals(referenceRoot);
        StoreEngine engine = new(validRoot);
        ReferenceContract contract =
            engine.ValidateReferenceContractStructure(engine.DiscoverAssets().Single());
        Require(
            contract.Version == 3 &&
            contract.Target?.Image == "target.png" &&
            contract.Target.Provenance == "target.provenance.json" &&
            contract.Fidelity == "fidelity.audit.json",
            "valid target-driven v3 mappings must be preserved");
    }
    finally
    {
        DeleteTree(validRoot);
    }

    void ExpectV3StructureFailure(
        string yaml,
        string expected,
        Action<string>? arrange = null)
    {
        string root = PrepareReferenceFixture(sourceRoot, yaml);
        try
        {
            string referenceRoot = ReferenceRoot(root);
            WriteBaseVisuals(referenceRoot);
            arrange?.Invoke(referenceRoot);
            StoreEngine engine = new(root);
            AssetRecord asset = engine.DiscoverAssets().Single();
            ExpectFailure(
                () => engine.ValidateReferenceContractStructure(asset),
                expected);
        }
        finally
        {
            DeleteTree(root);
        }
    }

    ExpectV3StructureFailure(
        """
        version: 3
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        fidelity: fidelity.audit.json
        """,
        "requires a Product Target");

    ExpectV3StructureFailure(
        """
        version: 3
        target:
          image: target.png
          provenance: target.provenance.json
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        """,
        "requires target image, target provenance, and fidelity");

    ExpectV3StructureFailure(
        """
        version: 3
        target:
          image: target.png
          provenance: target.provenance.json
        composition: composition.png
        requiredParts:
          - Body
          - Head
        partSheets:
          Body: Parts/Body.png
        fidelity: fidelity.audit.json
        """,
        "match RequiredParts exactly");

    ExpectV3StructureFailure(
        """
        version: 3
        target:
          image: target.svg
          provenance: target.provenance.json
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        fidelity: fidelity.audit.json
        """,
        "Product Target must be a PNG",
        referenceRoot =>
            WritePngHeader(Path.Combine(referenceRoot, "target.svg"), 1200, 900));

    ExpectV3StructureFailure(
        validV3,
        "Invalid PNG signature",
        referenceRoot =>
            WritePngHeader(
                Path.Combine(referenceRoot, "target.png"),
                1200,
                900,
                validSignature: false));

    ExpectV3StructureFailure(
        """
        version: 3
        target:
          image: target.png
          provenance: target.provenance.json
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        fidelity: fidelity.audit.json
        vpu: 32
        """,
        "vpu");

    ExpectV3StructureFailure(
        """
        version: 3
        target:
          image: target.png
          provenance: target.provenance.json
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        fidelity: fidelity.audit.json
        targetBounds: [6, 3, 10]
        """,
        "targetBounds");

    ExpectV3StructureFailure(
        validV3,
        "Product Target provenance is missing",
        referenceRoot =>
            File.Delete(Path.Combine(referenceRoot, "target.provenance.json")));

    ExpectV3StructureFailure(
        validV3,
        "Target fidelity evidence is missing",
        referenceRoot =>
            File.Delete(Path.Combine(referenceRoot, "fidelity.audit.json")));
}


static void RunTargetProvenanceTests(string sourceRoot)
{
    const string validV3 =
        """
        version: 3
        target:
          image: target.png
          provenance: target.provenance.json
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        fidelity: fidelity.audit.json
        """;

    static string ReferenceRoot(string root) => Path.Combine(
        root,
        "Assets",
        "Avatars",
        "FixtureAvatar",
        "Reference");

    static void WriteV3Visuals(string referenceRoot)
    {
        Directory.CreateDirectory(Path.Combine(referenceRoot, "Parts"));
        WritePngHeader(Path.Combine(referenceRoot, "composition.png"), 1200, 800);
        WritePngHeader(Path.Combine(referenceRoot, "Parts", "Body.png"), 800, 800);
        WritePngHeader(Path.Combine(referenceRoot, "target.png"), 1200, 900);
        File.WriteAllText(Path.Combine(referenceRoot, "fidelity.audit.json"), "{}");
    }

    static void UpgradeTargetStyle(string root)
    {
        string stylePath = Path.Combine(
            root, "Styles", "low-resolution-voxel.v1", "style.yaml");
        string style = File.ReadAllText(stylePath);
        style = style
            .Replace("version: 2", "version: 3", StringComparison.Ordinal)
            .Replace(
                "traits:",
                """
                targetReferences:
                  common:
                    - reference-02.png
                  avatar:
                    - reference-01.png
                  equipment:
                    - equipment-bow-source.png
                traits:
                """,
                StringComparison.Ordinal);
        File.WriteAllText(stylePath, style);
    }

    static Dictionary<string, string> StyleHashes(
        string root,
        ReferenceStyleAuthority style) =>
        style.CommonReferencePaths
            .Concat(style.KindReferencePaths)
            .ToDictionary(
                path => Path.GetRelativePath(root, path).Replace('\\', '/'),
                HeroVoxelProvider.HashFile,
                StringComparer.Ordinal);

    string generatedRoot = PrepareReferenceFixture(sourceRoot, validV3);
    try
    {
        string referenceRoot = ReferenceRoot(generatedRoot);
        WriteV3Visuals(referenceRoot);
        UpgradeTargetStyle(generatedRoot);

        StoreEngine engine = new(generatedRoot);
        AssetRecord asset = engine.DiscoverAssets().Single();
        ReferenceStyleAuthority targetStyle =
            engine.ResolveTargetReferenceStyle(asset.Manifest.Kind);
        var provenance = new ReferenceTargetProvenance
        {
            Version = 1,
            Origin = "generated",
            TargetSha256 = HeroVoxelProvider.HashFile(
                Path.Combine(referenceRoot, "target.png")),
            TargetStyleAuthoritySha256 =
                engine.ReferenceStyleAuthoritySha256(targetStyle),
            TargetStyleSha256 = StyleHashes(generatedRoot, targetStyle)
        };
        string provenancePath = Path.Combine(referenceRoot, "target.provenance.json");
        File.WriteAllText(
            provenancePath,
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));

        string first = JsonSerializer.Serialize(engine.ValidateTargetProvenance(asset));
        string second = JsonSerializer.Serialize(engine.ValidateTargetProvenance(asset));
        Require(
            first == second,
            "unchanged generated Product Target provenance must validate deterministically");

        string targetPath = Path.Combine(referenceRoot, "target.png");
        byte[] originalTarget = File.ReadAllBytes(targetPath);
        WritePngHeader(targetPath, 1201, 900);
        ExpectFailure(
            () => engine.ValidateTargetProvenance(asset),
            "stale for target.png");
        File.WriteAllBytes(targetPath, originalTarget);

        string styleInput = Path.Combine(
            generatedRoot,
            "Styles",
            "low-resolution-voxel.v1",
            "reference-02.png");
        byte[] originalStyle = File.ReadAllBytes(styleInput);
        WritePngHeader(styleInput, 1201, 900);
        ExpectFailure(
            () => new StoreEngine(generatedRoot).ValidateTargetProvenance(asset),
            "generated style authority is stale");
        File.WriteAllBytes(styleInput, originalStyle);
        engine.ValidateTargetProvenance(asset);

        string requestPath = Path.Combine(referenceRoot, "target.request.json");
        File.WriteAllText(
            requestPath,
            """
            {
              "version": 1,
              "intent": "Generate a polished voxel avatar Product Target from current style authority."
            }
            """);
        provenance.Version = 2;
        provenance.Generator = new ReferenceTargetGeneratorProvenance
        {
            Kind = "image-model",
            Provider = "fixture-provider",
            Model = "fixture-image-model",
            Request = new ReferenceTargetGeneratorRequestProvenance
            {
                Path = "target.request.json",
                Sha256 = HeroVoxelProvider.HashFile(requestPath)
            }
        };
        File.WriteAllText(
            provenancePath,
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));
        engine.ValidateTargetProvenance(asset);

        byte[] originalRequest = File.ReadAllBytes(requestPath);
        File.AppendAllText(requestPath, Environment.NewLine);
        ExpectFailure(
            () => engine.ValidateTargetProvenance(asset),
            "generation request provenance is stale");
        File.WriteAllBytes(requestPath, originalRequest);

        provenance.Generator.Kind = "procedural";
        File.WriteAllText(
            provenancePath,
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));
        ExpectFailure(
            () => engine.ValidateTargetProvenance(asset),
            "generator kind must be 'image-model'");

        provenance.Generator.Kind = "image-model";
        provenance.Generator = null;
        File.WriteAllText(
            provenancePath,
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));
        ExpectFailure(
            () => engine.ValidateTargetProvenance(asset),
            "requires image-model generator evidence");

        provenance.Generator = new ReferenceTargetGeneratorProvenance
        {
            Kind = "image-model",
            Provider = "fixture-provider",
            Model = "fixture-image-model",
            Request = new ReferenceTargetGeneratorRequestProvenance
            {
                Path = "target.request.json",
                Sha256 = HeroVoxelProvider.HashFile(requestPath)
            }
        };
        File.WriteAllText(
            provenancePath,
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));
        engine.ValidateTargetProvenance(asset);
        provenance.Version = ReferenceTargetProvenance.AcquisitionNeutralVersion;
        provenance.Origin = ReferenceTargetProvenance.RepositoryAuthoredOrigin;
        provenance.Generator = null;
        provenance.Source = null;
        File.WriteAllText(
            provenancePath,
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));

        ReferenceTargetProvenance roundTripped =
            JsonSerializer.Deserialize<ReferenceTargetProvenance>(
                File.ReadAllText(provenancePath))!;
        Require(
            roundTripped.Version == ReferenceTargetProvenance.AcquisitionNeutralVersion &&
            roundTripped.Origin == ReferenceTargetProvenance.RepositoryAuthoredOrigin &&
            roundTripped.Generator == null &&
            roundTripped.Source == null,
            "v3 repository-authored Product Target provenance must round-trip without generator/source metadata");
        engine.ValidateTargetProvenance(asset);

        string? repositoryAuthoredStyleAuthority = provenance.TargetStyleAuthoritySha256;
        provenance.TargetStyleAuthoritySha256 = null;
        File.WriteAllText(
            provenancePath,
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));
        ExpectFailure(
            () => engine.ValidateTargetProvenance(asset),
            "repository-authored style authority is stale");
        provenance.TargetStyleAuthoritySha256 = repositoryAuthoredStyleAuthority;

        provenance.Source = new ReferenceTargetSourceProvenance
        {
            Path = "target.png",
            Sha256 = provenance.TargetSha256,
            Relation = "exact"
        };
        File.WriteAllText(
            provenancePath,
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));
        ExpectFailure(
            () => engine.ValidateTargetProvenance(asset),
            "cannot declare imported source evidence");
        provenance.Source = null;
        File.WriteAllText(
            provenancePath,
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));
        engine.ValidateTargetProvenance(asset);
    }
    finally
    {
        DeleteTree(generatedRoot);
    }

    string importedRoot = PrepareReferenceFixture(sourceRoot, validV3);
    try
    {
        string referenceRoot = ReferenceRoot(importedRoot);
        WriteV3Visuals(referenceRoot);
        string sourceDir = Path.Combine(referenceRoot, "Source");
        Directory.CreateDirectory(sourceDir);
        string sourcePath = Path.Combine(sourceDir, "imported.png");
        WritePngHeader(sourcePath, 1200, 900);
        string targetPath = Path.Combine(referenceRoot, "target.png");
        File.Copy(sourcePath, targetPath, true);

        var provenance = new ReferenceTargetProvenance
        {
            Version = 1,
            Origin = "imported",
            TargetSha256 = HeroVoxelProvider.HashFile(targetPath),
            Source = new ReferenceTargetSourceProvenance
            {
                Path = "Source/imported.png",
                Sha256 = HeroVoxelProvider.HashFile(sourcePath),
                Relation = "exact"
            }
        };
        string provenancePath = Path.Combine(referenceRoot, "target.provenance.json");
        File.WriteAllText(
            provenancePath,
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));

        StoreEngine engine = new(importedRoot);
        AssetRecord asset = engine.DiscoverAssets().Single();
        engine.ValidateTargetProvenance(asset);

        byte[] originalSource = File.ReadAllBytes(sourcePath);
        provenance.Version = ReferenceTargetProvenance.AcquisitionNeutralVersion;
        provenance.Generator = new ReferenceTargetGeneratorProvenance
        {
            Kind = "optional-trace",
            Provider = string.Empty,
            Model = string.Empty
        };
        File.WriteAllText(
            provenancePath,
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));
        ReferenceTargetProvenance importedRoundTripped =
            JsonSerializer.Deserialize<ReferenceTargetProvenance>(
                File.ReadAllText(provenancePath))!;
        Require(
            importedRoundTripped.Version == ReferenceTargetProvenance.AcquisitionNeutralVersion &&
            importedRoundTripped.Origin == ReferenceTargetProvenance.ImportedOrigin &&
            importedRoundTripped.Source != null,
            "v3 imported Product Target provenance must round-trip without required provider/model evidence");
        engine.ValidateTargetProvenance(asset);


        WritePngHeader(sourcePath, 1201, 900);
        ExpectFailure(
            () => engine.ValidateTargetProvenance(asset),
            "imported source provenance is stale");
        File.WriteAllBytes(sourcePath, originalSource);

        WritePngHeader(sourcePath, 1000, 900);
        provenance.Source.Sha256 = HeroVoxelProvider.HashFile(sourcePath);
        provenance.Source.Relation = "canonical-derivative";
        provenance.TargetSha256 = HeroVoxelProvider.HashFile(targetPath);
        File.WriteAllText(
            provenancePath,
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));
        engine.ValidateTargetProvenance(asset);

        provenance.Source.Relation = "unknown";
        File.WriteAllText(
            provenancePath,
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));
        ExpectFailure(
            () => engine.ValidateTargetProvenance(asset),
            "exact or canonical-derivative");
    }
    finally
    {
        DeleteTree(importedRoot);
    }
}


static void RunTargetFidelityTests(string sourceRoot)
{
    const string validV3 =
        """
        version: 3
        target:
          image: target.png
          provenance: target.provenance.json
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        fidelity: fidelity.audit.json
        """;

    static string ReferenceRoot(string root) => Path.Combine(
        root,
        "Assets",
        "Avatars",
        "FixtureAvatar",
        "Reference");

    static Dictionary<string, string> PassingCriteria() => new(StringComparer.Ordinal)
    {
        ["silhouette"] = "pass",
        ["proportions"] = "pass",
        ["constructionRichness"] = "pass",
        ["materialColorHierarchy"] = "pass",
        ["meaningfulDetailDensity"] = "pass",
        ["visualEvidenceDominance"] = "pass",
        ["implementationNeutral"] = "pass"
    };

    static ReferenceFidelityAudit ValidAudit(string referenceRoot)
    {
        string target = Path.Combine(referenceRoot, "target.png");
        string composition = Path.Combine(referenceRoot, "composition.png");
        string part = Path.Combine(referenceRoot, "Parts", "Body.png");
        return new ReferenceFidelityAudit
        {
            Version = 1,
            Target = new ReferenceFidelityTargetEvidence
            {
                Path = "target.png",
                Sha256 = HeroVoxelProvider.HashFile(target)
            },
            Sheets = new Dictionary<string, ReferenceFidelitySheetEvidence>(StringComparer.Ordinal)
            {
                ["composition.png"] = new()
                {
                    Sha256 = HeroVoxelProvider.HashFile(composition),
                    Criteria = PassingCriteria()
                },
                ["Parts/Body.png"] = new()
                {
                    Sha256 = HeroVoxelProvider.HashFile(part),
                    Criteria = PassingCriteria()
                }
            }
        };
    }

    static void WriteAudit(string referenceRoot, ReferenceFidelityAudit audit) =>
        File.WriteAllText(
            Path.Combine(referenceRoot, "fidelity.audit.json"),
            JsonSerializer.Serialize(
                audit,
                new JsonSerializerOptions { WriteIndented = true }));

    string root = PrepareReferenceFixture(sourceRoot, validV3);
    try
    {
        string referenceRoot = ReferenceRoot(root);
        Directory.CreateDirectory(Path.Combine(referenceRoot, "Parts"));
        WritePngHeader(Path.Combine(referenceRoot, "target.png"), 1200, 900);
        WritePngHeader(Path.Combine(referenceRoot, "composition.png"), 1200, 800);
        WritePngHeader(Path.Combine(referenceRoot, "Parts", "Body.png"), 800, 800);
        File.WriteAllText(Path.Combine(referenceRoot, "target.provenance.json"), "{}");

        StoreEngine engine = new(root);
        AssetRecord asset = engine.DiscoverAssets().Single();

        ReferenceFidelityAudit valid = ValidAudit(referenceRoot);
        WriteAudit(referenceRoot, valid);
        string first = JsonSerializer.Serialize(engine.ValidateFidelityAudit(asset));
        string second = JsonSerializer.Serialize(engine.ValidateFidelityAudit(asset));
        Require(first == second, "unchanged target fidelity evidence must validate deterministically");

        ReferenceFidelityAudit missingCriterion = ValidAudit(referenceRoot);
        missingCriterion.Sheets["composition.png"].Criteria.Remove("constructionRichness");
        WriteAudit(referenceRoot, missingCriterion);
        ExpectFailure(
            () => engine.ValidateFidelityAudit(asset),
            "required criteria exactly");

        ReferenceFidelityAudit failedCriterion = ValidAudit(referenceRoot);
        failedCriterion.Sheets["composition.png"].Criteria["constructionRichness"] = "fail";
        WriteAudit(referenceRoot, failedCriterion);
        ExpectFailure(
            () => engine.ValidateFidelityAudit(asset),
            "constructionRichness");

        ReferenceFidelityAudit missingSheet = ValidAudit(referenceRoot);
        missingSheet.Sheets.Remove("Parts/Body.png");
        WriteAudit(referenceRoot, missingSheet);
        ExpectFailure(
            () => engine.ValidateFidelityAudit(asset),
            "cover exactly");

        ReferenceFidelityAudit unknownSheet = ValidAudit(referenceRoot);
        unknownSheet.Sheets["Parts/Unknown.png"] = new()
        {
            Sha256 = new string('0', 64),
            Criteria = PassingCriteria()
        };
        WriteAudit(referenceRoot, unknownSheet);
        ExpectFailure(
            () => engine.ValidateFidelityAudit(asset),
            "cover exactly");

        ReferenceFidelityAudit staleSheet = ValidAudit(referenceRoot);
        WriteAudit(referenceRoot, staleSheet);
        string compositionPath = Path.Combine(referenceRoot, "composition.png");
        byte[] compositionBytes = File.ReadAllBytes(compositionPath);
        File.WriteAllBytes(
            compositionPath,
            compositionBytes.Concat(new byte[] { 0 }).ToArray());
        ExpectFailure(
            () => engine.ValidateFidelityAudit(asset),
            "stale for 'composition.png'");
        File.WriteAllBytes(compositionPath, compositionBytes);

        ReferenceFidelityAudit staleTarget = ValidAudit(referenceRoot);
        WriteAudit(referenceRoot, staleTarget);
        string targetPath = Path.Combine(referenceRoot, "target.png");
        byte[] targetBytes = File.ReadAllBytes(targetPath);
        WritePngHeader(targetPath, 1201, 900);
        ExpectFailure(
            () => engine.ValidateFidelityAudit(asset),
            "Product Target evidence is stale");
        File.WriteAllBytes(targetPath, targetBytes);

        WriteAudit(referenceRoot, ValidAudit(referenceRoot));
        engine.ValidateFidelityAudit(asset);
    }
    finally
    {
        DeleteTree(root);
    }
}


static void RunReferenceSealVersionTests(string sourceRoot)
{
    static string ReferenceRoot(string root) => Path.Combine(
        root,
        "Assets",
        "Avatars",
        "FixtureAvatar",
        "Reference");

    string v2Root = PrepareReferenceFixture(
        sourceRoot,
        """
        version: 2
        composition: composition.png        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        """);
    try
    {
        string referenceRoot = ReferenceRoot(v2Root);
        Directory.CreateDirectory(Path.Combine(referenceRoot, "Parts"));
        WritePngHeader(Path.Combine(referenceRoot, "composition.png"), 1200, 800);
        WritePngHeader(Path.Combine(referenceRoot, "Parts", "Body.png"), 800, 800);
        StoreEngine engine = new(v2Root);
        engine.SealReference("avatar.fixture-avatar");
        string auditPath = Path.Combine(referenceRoot, "audit.generated.json");
        byte[] first = File.ReadAllBytes(auditPath);
        engine.SealReference("avatar.fixture-avatar");
        byte[] second = File.ReadAllBytes(auditPath);
        Require(
            first.SequenceEqual(second),
            "legacy v2 reference resealing must remain byte-identical");
    }
    finally
    {
        DeleteTree(v2Root);
    }

    string v3Root = PrepareReferenceFixture(
        sourceRoot,
        """
        version: 3
        target:
          image: target.png
          provenance: target.provenance.json
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        fidelity: fidelity.audit.json
        """);
    try
    {
        string referenceRoot = ReferenceRoot(v3Root);
        Directory.CreateDirectory(Path.Combine(referenceRoot, "Parts"));
        Directory.CreateDirectory(Path.Combine(referenceRoot, "Source"));
        WritePngHeader(Path.Combine(referenceRoot, "composition.png"), 1200, 800);
        WritePngHeader(Path.Combine(referenceRoot, "Parts", "Body.png"), 800, 800);
        string imported = Path.Combine(referenceRoot, "Source", "imported.png");
        string target = Path.Combine(referenceRoot, "target.png");
        WritePngHeader(imported, 1200, 900);
        File.Copy(imported, target, true);

        var provenance = new ReferenceTargetProvenance
        {
            Version = 1,
            Origin = "imported",
            TargetSha256 = HeroVoxelProvider.HashFile(target),
            Source = new ReferenceTargetSourceProvenance
            {
                Path = "Source/imported.png",
                Sha256 = HeroVoxelProvider.HashFile(imported),
                Relation = "exact"
            }
        };
        File.WriteAllText(
            Path.Combine(referenceRoot, "target.provenance.json"),
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));

        Dictionary<string, string> criteria = new(StringComparer.Ordinal)
        {
            ["silhouette"] = "pass",
            ["proportions"] = "pass",
            ["constructionRichness"] = "pass",
            ["materialColorHierarchy"] = "pass",
            ["meaningfulDetailDensity"] = "pass",
            ["visualEvidenceDominance"] = "pass",
            ["implementationNeutral"] = "pass"
        };
        var fidelity = new ReferenceFidelityAudit
        {
            Version = 1,
            Target = new ReferenceFidelityTargetEvidence
            {
                Path = "target.png",
                Sha256 = HeroVoxelProvider.HashFile(target)
            },
            Sheets = new Dictionary<string, ReferenceFidelitySheetEvidence>(StringComparer.Ordinal)
            {
                ["composition.png"] = new()
                {
                    Sha256 = HeroVoxelProvider.HashFile(
                        Path.Combine(referenceRoot, "composition.png")),
                    Criteria = new Dictionary<string, string>(criteria, StringComparer.Ordinal)
                },
                ["Parts/Body.png"] = new()
                {
                    Sha256 = HeroVoxelProvider.HashFile(
                        Path.Combine(referenceRoot, "Parts", "Body.png")),
                    Criteria = new Dictionary<string, string>(criteria, StringComparer.Ordinal)
                }
            }
        };
        File.WriteAllText(
            Path.Combine(referenceRoot, "fidelity.audit.json"),
            JsonSerializer.Serialize(
                fidelity,
                new JsonSerializerOptions { WriteIndented = true }));

        StoreEngine engine = new(v3Root);
        engine.SealReference("avatar.fixture-avatar");
        string auditPath = Path.Combine(referenceRoot, "audit.generated.json");
        byte[] first = File.ReadAllBytes(auditPath);
        using (JsonDocument audit = JsonDocument.Parse(first))
        {
            string[] keys = audit.RootElement
                .GetProperty("Sha256")
                .EnumerateObject()
                .Select(x => x.Name)
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToArray();
            string[] expected =
            {
                "Parts/Body.png",
                "composition.png",
                "fidelity.audit.json",
                "reference.yaml",
                "target.png",
                "target.provenance.json"
            };
            Require(
                keys.SequenceEqual(expected.OrderBy(x => x, StringComparer.Ordinal), StringComparer.Ordinal),
                "v3 reference audit must cover exactly target/provenance/Composition/Parts/fidelity plus contract");
            Require(
                !keys.Contains("Source/imported.png", StringComparer.Ordinal),
                "import source provenance must not become construction reference audit authority");
        }

        engine.SealReference("avatar.fixture-avatar");
        byte[] second = File.ReadAllBytes(auditPath);
        Require(
            first.SequenceEqual(second),
            "target-driven v3 reference resealing must be byte-identical");
    }
    finally
    {
        DeleteTree(v3Root);
    }
}

static void RunEvidenceHashPortabilityTests()
{
    string root = TempRoot();
    try
    {
        string textPath = Path.Combine(root, "evidence.yaml");
        const string logicalText = "version: 1\nname: portable\n";
        File.WriteAllText(textPath, logicalText);
        string lfHash = EvidenceHash.HashFile(textPath);

        File.WriteAllText(
            textPath,
            logicalText.Replace("\n", "\r\n", StringComparison.Ordinal));
        string crlfHash = EvidenceHash.HashFile(textPath);
        Require(
            string.Equals(lfHash, crlfHash, StringComparison.Ordinal),
            "repository text evidence hash must be invariant to LF/CRLF checkout representation");
        Require(
            EvidenceHash.TextFileEquals(textPath, logicalText),
            "generated text comparison must accept CRLF checkout representation for canonical LF output");

        File.WriteAllText(
            textPath,
            logicalText.Replace("\n", "\r", StringComparison.Ordinal));
        string crHash = EvidenceHash.HashFile(textPath);
        Require(
            string.Equals(lfHash, crHash, StringComparison.Ordinal),
            "repository text evidence hash must normalize lone CR line endings to LF");

        File.WriteAllText(textPath, "version: 2\nname: portable\n");
        Require(
            !string.Equals(
                lfHash,
                EvidenceHash.HashFile(textPath),
                StringComparison.Ordinal),
            "substantive repository text changes must change evidence hash");
        Require(
            !EvidenceHash.TextFileEquals(textPath, logicalText),
            "generated text comparison must reject substantive text changes");

        string binaryPath = Path.Combine(root, "evidence.png");
        File.WriteAllBytes(binaryPath, new byte[] { 1, 13, 10, 2 });
        string binaryCrLf = EvidenceHash.HashFile(binaryPath);
        File.WriteAllBytes(binaryPath, new byte[] { 1, 10, 2 });
        string binaryLf = EvidenceHash.HashFile(binaryPath);
        Require(
            !string.Equals(binaryCrLf, binaryLf, StringComparison.Ordinal),
            "binary evidence must remain byte-exact and must not normalize CRLF");
    }
    finally
    {
        DeleteTree(root);
    }
}


static void RunReferenceV3PublicationTests(string sourceRoot)
{
    static string ReferenceRoot(string root) => Path.Combine(
        root, "Assets", "Avatars", "FixtureAvatar", "Reference");

    static Dictionary<string, string> PassingCriteria() => new(StringComparer.Ordinal)
    {
        ["silhouette"] = "pass",
        ["proportions"] = "pass",
        ["constructionRichness"] = "pass",
        ["materialColorHierarchy"] = "pass",
        ["meaningfulDetailDensity"] = "pass",
        ["visualEvidenceDominance"] = "pass",
        ["implementationNeutral"] = "pass"
    };

    static void UpgradeTargetStyle(string root)
    {
        string stylePath = Path.Combine(
            root, "Styles", "low-resolution-voxel.v1", "style.yaml");
        string style = File.ReadAllText(stylePath);
        style = style
            .Replace("version: 2", "version: 3", StringComparison.Ordinal)
            .Replace(
                "traits:",
                """
                targetReferences:
                  common:
                    - reference-02.png
                  avatar:
                    - reference-01.png
                  equipment:
                    - equipment-bow-source.png
                traits:
                """,
                StringComparison.Ordinal);
        File.WriteAllText(stylePath, style);
    }

    static Dictionary<string, string> StyleHashes(
        string root,
        ReferenceStyleAuthority style) =>
        style.CommonReferencePaths
            .Concat(style.KindReferencePaths)
            .ToDictionary(
                path => Path.GetRelativePath(root, path).Replace(Path.DirectorySeparatorChar, '/'),
                HeroVoxelProvider.HashFile,
                StringComparer.Ordinal);

    static void WriteV3Package(string root, string referenceRoot)
    {
        Directory.CreateDirectory(Path.Combine(referenceRoot, "Parts"));
        WritePngHeader(Path.Combine(referenceRoot, "composition.png"), 1200, 800);
        WritePngHeader(Path.Combine(referenceRoot, "Parts", "Body.png"), 800, 800);
        string target = Path.Combine(referenceRoot, "target.png");
        WritePngHeader(target, 1200, 900);

        StoreEngine provenanceEngine = new(root);
        ReferenceStyleAuthority targetStyle =
            provenanceEngine.ResolveTargetReferenceStyle("avatar");
        var provenance = new ReferenceTargetProvenance
        {
            Version = ReferenceTargetProvenance.AcquisitionNeutralVersion,
            Origin = ReferenceTargetProvenance.RepositoryAuthoredOrigin,
            TargetSha256 = HeroVoxelProvider.HashFile(target),
            TargetStyleAuthoritySha256 =
                provenanceEngine.ReferenceStyleAuthoritySha256(targetStyle),
            TargetStyleSha256 = StyleHashes(root, targetStyle)
        };
        File.WriteAllText(
            Path.Combine(referenceRoot, "target.provenance.json"),
            JsonSerializer.Serialize(provenance, new JsonSerializerOptions { WriteIndented = true }));

        var fidelity = new ReferenceFidelityAudit
        {
            Version = 1,
            Target = new ReferenceFidelityTargetEvidence
            {
                Path = "target.png",
                Sha256 = HeroVoxelProvider.HashFile(target)
            },
            Sheets = new Dictionary<string, ReferenceFidelitySheetEvidence>(StringComparer.Ordinal)
            {
                ["composition.png"] = new()
                {
                    Sha256 = HeroVoxelProvider.HashFile(Path.Combine(referenceRoot, "composition.png")),
                    Criteria = PassingCriteria()
                },
                ["Parts/Body.png"] = new()
                {
                    Sha256 = HeroVoxelProvider.HashFile(Path.Combine(referenceRoot, "Parts", "Body.png")),
                    Criteria = PassingCriteria()
                }
            }
        };
        File.WriteAllText(
            Path.Combine(referenceRoot, "fidelity.audit.json"),
            JsonSerializer.Serialize(fidelity, new JsonSerializerOptions { WriteIndented = true }));
    }

    string v3Root = PrepareReferenceFixture(
        sourceRoot,
        """
        version: 3
        target:
          image: target.png
          provenance: target.provenance.json
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        fidelity: fidelity.audit.json
        """);
    try
    {
        string referenceRoot = ReferenceRoot(v3Root);
        UpgradeTargetStyle(v3Root);
        WriteV3Package(v3Root, referenceRoot);
        StoreEngine engine = new(v3Root);
        engine.SealReference("avatar.fixture-avatar");
        Require(
            ReferenceGate(engine.Scan(false, false)).Passed,
            "current v3 Product Target/provenance/fidelity package must pass reference gate");

        string provenancePath = Path.Combine(referenceRoot, "target.provenance.json");
        byte[] provenanceBytes = File.ReadAllBytes(provenancePath);
        File.Delete(provenancePath);
        StoreSnapshot missingProvenanceSnapshot = engine.Scan(false, false);
        GateResult missingProvenance = ReferenceGate(missingProvenanceSnapshot);
        Require(
            !missingProvenance.Passed &&
            missingProvenance.Message.Contains("provenance is missing", StringComparison.OrdinalIgnoreCase) &&
            missingProvenanceSnapshot.Assets.Single().Gates
                .Single(x => x.Id == "source").Message.Contains("Blocked", StringComparison.OrdinalIgnoreCase),
            "missing v3 target provenance must fail at reference and block source");
        File.WriteAllBytes(provenancePath, provenanceBytes);

        string targetPath = Path.Combine(referenceRoot, "target.png");
        byte[] targetBytes = File.ReadAllBytes(targetPath);
        File.WriteAllBytes(targetPath, targetBytes.Concat(new byte[] { 0 }).ToArray());
        StoreSnapshot staleTargetSnapshot = engine.Scan(false, false);
        GateResult staleTarget = ReferenceGate(staleTargetSnapshot);
        Require(
            !staleTarget.Passed &&
            staleTarget.Message.Contains("stale for target.png", StringComparison.OrdinalIgnoreCase) &&
            staleTargetSnapshot.Assets.Single().Gates
                .Single(x => x.Id == "source").Message.Contains("Blocked", StringComparison.OrdinalIgnoreCase),
            "changed Product Target must fail reference provenance and block source before outer seal validation");
        File.WriteAllBytes(targetPath, targetBytes);

        string fidelityPath = Path.Combine(referenceRoot, "fidelity.audit.json");
        byte[] fidelityBytes = File.ReadAllBytes(fidelityPath);
        ReferenceFidelityAudit failed =
            JsonSerializer.Deserialize<ReferenceFidelityAudit>(File.ReadAllText(fidelityPath))
            ?? throw new InvalidDataException("fixture fidelity missing");
        failed.Sheets["composition.png"].Criteria["constructionRichness"] = "fail";
        File.WriteAllText(
            fidelityPath,
            JsonSerializer.Serialize(failed, new JsonSerializerOptions { WriteIndented = true }));
        GateResult failedFidelity = ReferenceGate(engine.Scan(false, false));
        Require(
            !failedFidelity.Passed &&
            failedFidelity.Message.Contains("constructionRichness", StringComparison.Ordinal),
            "failed v3 fidelity criterion must fail at reference");
        File.WriteAllBytes(fidelityPath, fidelityBytes);

        ReferenceFidelityAudit implementationOwned =
            JsonSerializer.Deserialize<ReferenceFidelityAudit>(File.ReadAllText(fidelityPath))
            ?? throw new InvalidDataException("fixture fidelity missing");
        implementationOwned.Sheets["composition.png"].Criteria["implementationNeutral"] = "fail";
        File.WriteAllText(
            fidelityPath,
            JsonSerializer.Serialize(
                implementationOwned,
                new JsonSerializerOptions { WriteIndented = true }));
        StoreSnapshot implementationBlocked = engine.Scan(false, false);
        GateResult implementationGate = ReferenceGate(implementationBlocked);
        Require(
            !implementationGate.Passed &&
            implementationGate.Message.Contains("implementationNeutral", StringComparison.Ordinal) &&
            implementationBlocked.Assets.Single().Gates
                .Single(x => x.Id == "source").Message.Contains("Blocked", StringComparison.OrdinalIgnoreCase),
            "implementation-density authority must block at reference before source");
        File.WriteAllBytes(fidelityPath, fidelityBytes);
        File.WriteAllBytes(fidelityPath, fidelityBytes);
        Require(
            ReferenceGate(engine.Scan(false, false)).Passed,
            "restored byte-identical v3 package must pass reference again");
    }
    finally
    {
        DeleteTree(v3Root);
    }

    string v2Root = PrepareReferenceFixture(
        sourceRoot,
        """
        version: 2
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        """);
    try
    {
        string referenceRoot = ReferenceRoot(v2Root);
        Directory.CreateDirectory(Path.Combine(referenceRoot, "Parts"));
        WritePngHeader(Path.Combine(referenceRoot, "composition.png"), 1200, 800);
        WritePngHeader(Path.Combine(referenceRoot, "Parts", "Body.png"), 800, 800);
        StoreEngine engine = new(v2Root);
        engine.SealReference("avatar.fixture-avatar");
        Require(
            ReferenceGate(engine.Scan(false, false)).Passed,
            "unchanged v2 asset must continue to pass reference without target migration");
    }
    finally
    {
        DeleteTree(v2Root);
    }
}


static void RunV3DensityBoundaryTests(string sourceRoot)
{
    const string densityFixtureId = "model.fixture-staff";
    (string root, string assetRoot) = PrepareDensityEquipmentFixture(sourceRoot);
    try
    {
        string manifestPath = Path.Combine(assetRoot, "asset.yaml");
        File.WriteAllText(
            manifestPath,
            File.ReadAllText(manifestPath).Replace(
                "traits: [handheld]",
                "traits: [handheld]\ndensity: reference-driven",
                StringComparison.Ordinal));

        string densityRoot = Path.Combine(assetRoot, "Density");
        Directory.CreateDirectory(densityRoot);
        File.WriteAllText(
            Path.Combine(densityRoot, "input.yaml"),
            """
            version: 2
            assetClass: equipment
            targetWorldLongAxis: 1.5
            parts:
              Staff:
                partSheet: Parts/Staff.png
                objectLongAxisPixels: 600
                apparentVoxelCount: 18
                features:
                  - id: staff-band
                    importance: secondary
            """);

        void WriteCandidate(int vpu, bool featurePass, bool cadencePreserved)
        {
            string candidateRoot = Path.Combine(
                densityRoot, "Candidates", $"vpu-{vpu:D3}");
            string sourcePath = Path.Combine(candidateRoot, "Source", "candidate.voxel.yaml");
            string previewPath = Path.Combine(candidateRoot, "Proof", "hero.png");
            Directory.CreateDirectory(Path.GetDirectoryName(sourcePath)!);
            File.WriteAllText(sourcePath, $"name: candidate-{vpu}\nvoxelsPerUnit: {vpu}\n");
            WritePngHeader(previewPath, 512, 512);

            var audit = new ReferenceDensityCandidateAudit
            {
                Version = 1,
                Vpu = vpu,
                Features = new Dictionary<string, bool>(StringComparer.Ordinal)
                {
                    ["staff-band"] = featurePass
                },
                FeatureVoxelSpans = new Dictionary<string, int>(StringComparer.Ordinal)
                {
                    ["staff-band"] = 1
                },
                CadencePreserved = cadencePreserved,
                NormalizedWorldSize = new[] { 0.25, 0.25, 1.5 },
                IntegerBounds = new[] { 4, 4, (int)Math.Round(1.5 * vpu) },
                OccupiedVoxels = 400 + vpu,
                AxisCompliant = true,
                GreedyMergedQuads = 40 + vpu,
                Vertices = (40 + vpu) * 4,
                Triangles = (40 + vpu) * 2,
                SourceSha256 = HeroVoxelProvider.HashFile(sourcePath),
                PreviewSha256 = HeroVoxelProvider.HashFile(previewPath)
            };
            File.WriteAllText(
                Path.Combine(candidateRoot, "audit.json"),
                JsonSerializer.Serialize(audit, new JsonSerializerOptions { WriteIndented = true }));
        }

        WriteCandidate(8, featurePass: true, cadencePreserved: false);
        WriteCandidate(10, featurePass: true, cadencePreserved: true);        string referenceRoot = Path.Combine(assetRoot, "Reference");
        string targetPath = Path.Combine(referenceRoot, "target.png");
        string importedSource = Path.Combine(referenceRoot, "Source", "target-source.png");
        Directory.CreateDirectory(Path.GetDirectoryName(importedSource)!);
        File.Copy(Path.Combine(referenceRoot, "composition.png"), targetPath, true);
        File.Copy(targetPath, importedSource, true);

        var provenance = new ReferenceTargetProvenance
        {
            Version = 1,
            Origin = "imported",
            TargetSha256 = HeroVoxelProvider.HashFile(targetPath),
            Source = new ReferenceTargetSourceProvenance
            {
                Path = "Source/target-source.png",
                Sha256 = HeroVoxelProvider.HashFile(importedSource),
                Relation = "exact"
            }
        };
        File.WriteAllText(
            Path.Combine(referenceRoot, "target.provenance.json"),
            JsonSerializer.Serialize(provenance, new JsonSerializerOptions { WriteIndented = true }));

        static Dictionary<string, string> PassingCriteria() => new(StringComparer.Ordinal)
        {
            ["silhouette"] = "pass",
            ["proportions"] = "pass",
            ["constructionRichness"] = "pass",
            ["materialColorHierarchy"] = "pass",
            ["meaningfulDetailDensity"] = "pass",
            ["visualEvidenceDominance"] = "pass",
            ["implementationNeutral"] = "pass"
        };

        var fidelity = new ReferenceFidelityAudit
        {
            Version = 1,
            Target = new ReferenceFidelityTargetEvidence
            {
                Path = "target.png",
                Sha256 = HeroVoxelProvider.HashFile(targetPath)
            },
            Sheets = new Dictionary<string, ReferenceFidelitySheetEvidence>(StringComparer.Ordinal)
            {
                ["composition.png"] = new()
                {
                    Sha256 = HeroVoxelProvider.HashFile(
                        Path.Combine(referenceRoot, "composition.png")),
                    Criteria = PassingCriteria()
                },
                ["Parts/Staff.png"] = new()
                {
                    Sha256 = HeroVoxelProvider.HashFile(
                        Path.Combine(referenceRoot, "Parts", "Staff.png")),
                    Criteria = PassingCriteria()
                }
            }
        };
        File.WriteAllText(
            Path.Combine(referenceRoot, "fidelity.audit.json"),
            JsonSerializer.Serialize(fidelity, new JsonSerializerOptions { WriteIndented = true }));
        File.WriteAllText(
            Path.Combine(referenceRoot, "reference.yaml"),
            """
            version: 3
            target:
              image: target.png
              provenance: target.provenance.json
            composition: composition.png
            requiredParts:
              - Staff
            partSheets:
              Staff: Parts/Staff.png
            fidelity: fidelity.audit.json
            """);

        StoreEngine engine = new(root);
        engine.SealReference(densityFixtureId);
        AssetRecord staff = engine.DiscoverAssets().Single();
        Require(
            engine.ValidateReferenceContractStructure(staff).Version == 3,
            "temporary Staff reference must be valid v3");
        engine.ValidateTargetProvenance(staff);
        engine.ValidateFidelityAudit(staff);

        ReferenceDensityEvidence evidence =
            engine.SelectDensity(densityFixtureId, write: false);
        Require(
            evidence.SelectedVpu == 10 &&
            evidence.Candidates.Single(x => x.Vpu == 10).FeatureVoxelSpans["staff-band"] == 1,
            $"valid v3 reference must feed per-unit low-VPU density selection through reference-only seal; got {evidence.SelectedVpu}");
    }
    finally
    {
        DeleteTree(root);
    }
}

static void RunTargetDrivenSampleTests(string sourceRoot)
{
    string sampleRoot = Path.Combine(
        sourceRoot, "Samples", "TargetDrivenReferenceProof");
    string referenceRoot = Path.Combine(sampleRoot, "Reference");
    Require(
        Directory.Exists(referenceRoot) &&
        !File.Exists(Path.Combine(sampleRoot, "asset.yaml")),
        "target-driven reference proof must remain non-published and have no asset.yaml");

    var asset = new AssetRecord(
        new AssetManifest
        {
            Version = 2,
            Id = "sample.target-driven-reference-proof",
            Kind = "equipment",
            UnitRef = "Sample.TargetDrivenReferenceProof"
        },
        Path.Combine(sampleRoot, "__nonpublished__.asset.yaml"),
        sampleRoot,
        Path.Combine(sampleRoot, "Source", "TargetDrivenBowProof"),
        Path.Combine(sampleRoot, "Source", "TargetDrivenBowProof.palette.yaml"),
        referenceRoot,
        Path.Combine(sampleRoot, "Proof"));

    StoreEngine engine = new(sourceRoot);
    ReferenceContract contract = engine.ValidateReferenceContractStructure(asset);
    Require(
        contract.Version == 3 &&
        contract.RequiredParts.SequenceEqual(new[] { "Bow" }, StringComparer.Ordinal),
        "target-driven sample must expose one valid v3 Bow construction package");

    string firstProvenance =
        JsonSerializer.Serialize(engine.ValidateTargetProvenance(asset));
    string secondProvenance =
        JsonSerializer.Serialize(engine.ValidateTargetProvenance(asset));
    string firstFidelity =
        JsonSerializer.Serialize(engine.ValidateFidelityAudit(asset));
    string secondFidelity =
        JsonSerializer.Serialize(engine.ValidateFidelityAudit(asset));
    Require(
        firstProvenance == secondProvenance &&
        firstFidelity == secondFidelity,
        "target-driven sample v3 validation must be deterministic");

    Hero.Voxel.Tool.VoxelSpecDocument sampleSpec =
        Hero.Voxel.Tool.VoxelSpecYaml.LoadSpec(asset.SourceBase + ".voxel.yaml");
    Hero.Voxel.Tool.PaletteSpec samplePalette =
        Hero.Voxel.Tool.VoxelSpecYaml.LoadPalette(asset.PalettePath);
    Hero.Voxel.Tool.VoxelCompilation sampleCompilation =
        Hero.Voxel.Tool.VoxelSpecCompiler.Compile(sampleSpec, samplePalette);
    Require(
        sampleCompilation.Parts.Select(x => x.Name).SequenceEqual(new[] { "Bow" }, StringComparer.Ordinal),
        "target-driven sample model must compile to exactly the accepted Bow rigid part");

    string generatedVox = Path.Combine(
        sampleRoot, "Generated", "TargetDrivenBowProof.generated.vox");
    Require(
        File.Exists(generatedVox) &&
        File.ReadAllBytes(generatedVox).SequenceEqual(
            Hero.Voxel.Tool.MagicaVoxelWriter.WriteToBytes(sampleCompilation)),
        "target-driven sample generated VOX must match deterministic compilation");

    string[] partViews = { "hero.png", "front.png", "back.png", "left.png", "right.png", "top.png", "bottom.png" };
    string[] assembledViews =
    {
        "hero.png", "front.png", "back.png", "left.png", "right.png", "top.png", "bottom.png",
        "front-left-3q.png", "front-right-3q.png", "back-left-3q.png", "back-right-3q.png"
    };
    Require(
        partViews.All(x => File.Exists(Path.Combine(sampleRoot, "Proof", "Part", "parts", "000", x))) &&
        assembledViews.All(x => File.Exists(Path.Combine(sampleRoot, "Proof", "Standalone", x))) &&
        File.Exists(Path.Combine(sampleRoot, "Proof", "model-fidelity.audit.json")),
        "target-driven sample must include individual-part, assembled, and target-to-model proof evidence");
}


static void RunAxeNegativeFidelityFixture(string sourceRoot)
{
    const string contract =
        """
        version: 3
        target:
          image: target.png
          provenance: target.provenance.json
        composition: composition.png
        requiredParts:
          - Axe
        partSheets:
          Axe: Parts/Axe.png
        fidelity: fidelity.audit.json
        """;

    string root = PrepareReferenceFixture(sourceRoot, contract);
    try
    {
        string fixtureRoot = Path.Combine(
            root,
            "Assets",
        "Avatars",
            "FixtureAvatar",
            "Reference");
        Directory.CreateDirectory(Path.Combine(fixtureRoot, "Parts"));
        Directory.CreateDirectory(Path.Combine(fixtureRoot, "Source"));
        WritePngHeader(Path.Combine(fixtureRoot, "target.png"), 1200, 900);
        WritePngHeader(Path.Combine(fixtureRoot, "composition.png"), 1200, 800);
        WritePngHeader(Path.Combine(fixtureRoot, "Parts", "Axe.png"), 800, 800);
        string source = Path.Combine(fixtureRoot, "Source", "target-source.png");
        File.Copy(Path.Combine(fixtureRoot, "target.png"), source, true);

        var provenance = new ReferenceTargetProvenance
        {
            Version = 1,
            Origin = "imported",
            TargetSha256 = HeroVoxelProvider.HashFile(Path.Combine(fixtureRoot, "target.png")),
            Source = new ReferenceTargetSourceProvenance
            {
                Path = "Source/target-source.png",
                Sha256 = HeroVoxelProvider.HashFile(source),
                Relation = "exact"
            }
        };
        File.WriteAllText(
            Path.Combine(fixtureRoot, "target.provenance.json"),
            JsonSerializer.Serialize(
                provenance,
                new JsonSerializerOptions { WriteIndented = true }));

        Dictionary<string, string> axeLikeCriteria = new(StringComparer.Ordinal)
        {
            ["silhouette"] = "pass",
            ["proportions"] = "pass",
            ["constructionRichness"] = "fail",
            ["materialColorHierarchy"] = "pass",
            ["meaningfulDetailDensity"] = "fail",
            ["visualEvidenceDominance"] = "fail",
            ["implementationNeutral"] = "fail"
        };
        var fidelity = new ReferenceFidelityAudit
        {
            Version = 1,
            Target = new ReferenceFidelityTargetEvidence
            {
                Path = "target.png",
                Sha256 = HeroVoxelProvider.HashFile(Path.Combine(fixtureRoot, "target.png"))
            },
            Sheets = new Dictionary<string, ReferenceFidelitySheetEvidence>(StringComparer.Ordinal)
            {
                ["composition.png"] = new()
                {
                    Sha256 = HeroVoxelProvider.HashFile(Path.Combine(fixtureRoot, "composition.png")),
                    Criteria = new Dictionary<string, string>(axeLikeCriteria, StringComparer.Ordinal)
                },
                ["Parts/Axe.png"] = new()
                {
                    Sha256 = HeroVoxelProvider.HashFile(Path.Combine(fixtureRoot, "Parts", "Axe.png")),
                    Criteria = new Dictionary<string, string>(axeLikeCriteria, StringComparer.Ordinal)
                }
            }
        };
        File.WriteAllText(
            Path.Combine(fixtureRoot, "fidelity.audit.json"),
            JsonSerializer.Serialize(
                fidelity,
                new JsonSerializerOptions { WriteIndented = true }));

        StoreEngine engine = new(root);
        AssetRecord asset = engine.DiscoverAssets().Single();
        ExpectFailure(
            () => engine.ValidateFidelityAudit(asset),
            "constructionRichness");
    }
    finally
    {
        DeleteTree(root);
    }
}

static void RunReferenceAuthorityContractTests(string sourceRoot)
{
    string styleRoot = PrepareReferenceFixture(
        sourceRoot,
        """
        version: 2
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        """);
    try
    {
        string styleDir = Path.Combine(styleRoot, "Styles", "low-resolution-voxel.v1");
        ReferenceStyleAuthority style =
            new StoreEngine(styleRoot).ResolveReferenceStyle("avatar");
        Require(style.Id == "low-resolution-voxel.v1", "style id must resolve");
        Require(style.Kind == "avatar", "style kind must resolve");
        Require(style.CommonReferencePaths.Count == 0, "fixture has no common style images");
        Require(style.KindReferencePaths.Count == 3, "avatar must resolve exactly three PNG references");
        ReferenceStyleAuthority equipmentStyle =
            new StoreEngine(styleRoot).ResolveReferenceStyle("equipment");
        Require(
            equipmentStyle.KindReferencePaths.Count == 1 &&
            Path.GetFileName(equipmentStyle.KindReferencePaths[0]) == "equipment-bow-source.png",
            "equipment must resolve only the independent bow source reference");
        ExpectFailure(
            () => new StoreEngine(styleRoot).ResolveReferenceStyle("unknown"),
            "does not support asset kind");

        string styleManifest = Path.Combine(styleDir, "style.yaml");
        string originalStyle = File.ReadAllText(styleManifest);
        File.WriteAllText(
            styleManifest,
            originalStyle.Replace(
                "  avatar:",
                "  avatar_missing:",
                StringComparison.Ordinal));
        ExpectFailure(
            () => new StoreEngine(styleRoot).ResolveReferenceStyle("avatar"),
            "scope 'avatar' must be non-empty");
        File.WriteAllText(styleManifest, originalStyle);

        File.WriteAllText(
            styleManifest,
            originalStyle.Replace(
                "  avatar:",
                "  common:\n    - reference-01.png\n  avatar:",
                StringComparison.Ordinal));
        ExpectFailure(
            () => new StoreEngine(styleRoot).ResolveReferenceStyle("avatar"),
            "unique across scopes");
        File.WriteAllText(styleManifest, originalStyle);

        File.WriteAllText(
            styleManifest,
            originalStyle.Replace(
                "    - reference-03.png",
                "    - reference-02.png",
                StringComparison.Ordinal));
        ExpectFailure(
            () => new StoreEngine(styleRoot).ResolveReferenceStyle("avatar"),
            "image paths must be unique");
        File.WriteAllText(styleManifest, originalStyle);

        File.WriteAllText(
            styleManifest,
            originalStyle.Replace(
                "reference-03.png",
                "reference-03.svg",
                StringComparison.Ordinal));
        ExpectFailure(
            () => new StoreEngine(styleRoot).ResolveReferenceStyle("avatar"),
            "must be PNG");
        File.WriteAllText(styleManifest, originalStyle);

        File.Delete(Path.Combine(styleDir, "reference-03.png"));
        ExpectFailure(
            () => new StoreEngine(styleRoot).ResolveReferenceStyle("avatar"),
            "Required PNG is missing");
        WritePngHeader(Path.Combine(styleDir, "reference-03.png"), 1200, 900);

        string policyPath = Path.Combine(styleRoot, "Store", "policy.yaml");
        string originalPolicy = File.ReadAllText(policyPath);
        File.WriteAllText(
            policyPath,
            originalPolicy.Replace(
                "defaultStyle: low-resolution-voxel.v1",
                "defaultStyle:",
                StringComparison.Ordinal));
        ExpectFailure(
            () => new StoreEngine(styleRoot).ResolveReferenceStyle("avatar"),
            "policy is incomplete");
        File.WriteAllText(policyPath, originalPolicy);
    }
    finally
    {
        DeleteTree(styleRoot);
    }

    void ExpectReferenceFailure(string yaml, string expected, Action<string>? arrange = null)
    {
        string root = PrepareReferenceFixture(sourceRoot, yaml);
        try
        {
            string referenceRoot = Path.Combine(
                root,
                "Assets",
        "Avatars",
                "FixtureAvatar",
                "Reference");
            Directory.CreateDirectory(Path.Combine(referenceRoot, "Parts"));
            WritePngHeader(Path.Combine(referenceRoot, "composition.png"), 1200, 800);
            WritePngHeader(Path.Combine(referenceRoot, "Parts", "Body.png"), 800, 800);
            WritePngHeader(Path.Combine(referenceRoot, "Parts", "Head.png"), 800, 800);
            File.WriteAllText(
                Path.Combine(referenceRoot, "audit.generated.json"),
                """{"version":1,"kind":"reference","sha256":{}}""");
            arrange?.Invoke(referenceRoot);
            StoreSnapshot snapshot = new StoreEngine(root).Scan(false, false);
            GateResult gate = ReferenceGate(snapshot);
            Require(!gate.Passed, "fixture reference gate must fail");
            Require(
                gate.Message.Contains(expected, StringComparison.OrdinalIgnoreCase),
                $"reference failure must contain '{expected}', got '{gate.Message}'");
        }
        finally
        {
            DeleteTree(root);
        }
    }

    ExpectReferenceFailure(
        """
        version: 1
        composition: composition.svg
        requiredParts:
          - Body
        """,
        "version 2");

    ExpectReferenceFailure(
        """
        version: 2
        composition: composition.png
        requiredParts:
          - Body
          - Head
        partSheets:
          Body: Parts/Body.png
        """,
        "match RequiredParts exactly");

    ExpectReferenceFailure(
        """
        version: 2
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
          Head: Parts/Head.png
        """,
        "match RequiredParts exactly");

    ExpectReferenceFailure(
        """
        version: 2
        composition: composition.png
        requiredParts:
          - Body
          - Head
        partSheets:
          Body: Parts/Body.png
          Head: Parts/Body.png
        """,
        "unique files");

    ExpectReferenceFailure(
        """
        version: 2
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: composition.png
        """,
        "unique files");

    ExpectReferenceFailure(
        """
        version: 2
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: ../escape.png
        """,
        "escapes its authority root");

    ExpectReferenceFailure(
        """
        version: 2
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.svg
        """,
        "must be a PNG");

    ExpectReferenceFailure(
        """
        version: 2
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        """,
        "Invalid PNG signature",
        referenceRoot =>
            WritePngHeader(
                Path.Combine(referenceRoot, "Parts", "Body.png"),
                800,
                800,
                validSignature: false));

    ExpectReferenceFailure(
        """
        version: 2
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        """,
        "dimensions are invalid",
        referenceRoot =>
            WritePngHeader(
                Path.Combine(referenceRoot, "composition.png"),
                0,
                800));

    ExpectReferenceFailure(
        """
        version: 2
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        """,
        "exact 3:2",
        referenceRoot =>
            WritePngHeader(
                Path.Combine(referenceRoot, "composition.png"),
                1000,
                800));

    string validRoot = PrepareReferenceFixture(
        sourceRoot,
        """
        version: 2
        composition: composition.png
        requiredParts:
          - Body
        partSheets:
          Body: Parts/Body.png
        """);
    try
    {
        string referenceRoot = Path.Combine(
            validRoot,
            "Assets",
        "Avatars",
            "FixtureAvatar",
            "Reference");
        Directory.CreateDirectory(Path.Combine(referenceRoot, "Parts"));
        WritePngHeader(Path.Combine(referenceRoot, "composition.png"), 1200, 800);
        WritePngHeader(Path.Combine(referenceRoot, "Parts", "Body.png"), 700, 900);
        WritePngHeader(Path.Combine(referenceRoot, "Parts", "Unused.png"), 300, 300);

        StoreEngine fixtureEngine = new(validRoot);
        StoreSnapshot unsealed = fixtureEngine.Scan(false, false);
        Require(
            !ReferenceGate(unsealed).Passed &&
            ReferenceGate(unsealed).Message.Contains(
                "contract/audit evidence is missing",
                StringComparison.OrdinalIgnoreCase),
            "PNG files without explicit visual seal must not satisfy reference acceptance");

        ExpectFailure(
            () => fixtureEngine.Seal("avatar.fixture-avatar"),
            "Cannot seal missing proof input");
        StoreSnapshot sealedSnapshot = fixtureEngine.Scan(false, false);
        Require(ReferenceGate(sealedSnapshot).Passed, "sealed valid v2 reference must pass reference gate");
        string auditPath = Path.Combine(referenceRoot, "audit.generated.json");
        using JsonDocument audit = JsonDocument.Parse(File.ReadAllText(auditPath));
        JsonElement hashes = audit.RootElement.GetProperty("Sha256");
        Require(
            !hashes.TryGetProperty("Parts/Unused.png", out _),
            "unreferenced PNG must not become reference authority");
        Require(
            audit.RootElement.GetProperty("ReferenceStyle").GetString() ==
            "low-resolution-voxel.v1",
            "reference audit must record style authority");
        Require(
            audit.RootElement.GetProperty("StyleKind").GetString() == "avatar",
            "reference audit must record the applicable style kind");
        Require(
            audit.RootElement.GetProperty("StyleAuthoritySha256").GetString()?.Length == 64,
            "reference audit must record a semantic applicable-style digest");
        Require(
            audit.RootElement.GetProperty("StyleSha256").EnumerateObject().Count() == 3,
            "avatar reference audit must hash only three avatar-scoped style PNGs");
        Require(
            audit.RootElement.GetProperty("StyleSha256").EnumerateObject()
                .All(x => x.Name.Contains("reference-0", StringComparison.Ordinal) &&
                          !x.Name.Contains("equipment-", StringComparison.Ordinal)),
            "avatar reference audit must not include equipment-scoped style PNGs");

        string equipmentStylePng = Path.Combine(
            validRoot,
            "Styles",
            "low-resolution-voxel.v1",
            "equipment-bow-source.png");
        byte[] originalEquipmentStyle = File.ReadAllBytes(equipmentStylePng);
        try
        {
            byte[] changed = originalEquipmentStyle.ToArray();
            changed[23] ^= 1;
            File.WriteAllBytes(equipmentStylePng, changed);
            Require(
                ReferenceGate(fixtureEngine.Scan(false, false)).Passed,
                "equipment-only style image mutation must not stale avatar reference evidence");
        }
        finally
        {
            File.WriteAllBytes(equipmentStylePng, originalEquipmentStyle);
        }

        string styleManifestForScopedTraits = Path.Combine(
            validRoot,
            "Styles",
            "low-resolution-voxel.v1",
            "style.yaml");
        string originalScopedTraitManifest = File.ReadAllText(styleManifestForScopedTraits);
        try
        {
            File.WriteAllText(
                styleManifestForScopedTraits,
                originalScopedTraitManifest.Replace(
                    "purposeful secondary construction detail",
                    "purposeful secondary construction detail adjusted",
                    StringComparison.Ordinal));
            Require(
                ReferenceGate(fixtureEngine.Scan(false, false)).Passed,
                "equipment-only style trait mutation must not stale avatar reference evidence");
        }
        finally
        {
            File.WriteAllText(styleManifestForScopedTraits, originalScopedTraitManifest);
        }

        string stylePng = Path.Combine(
            validRoot,
            "Styles",
            "low-resolution-voxel.v1",
            "reference-01.png");
        byte[] original = File.ReadAllBytes(stylePng);
        try
        {
            byte[] changed = original.ToArray();
            changed[23] ^= 1;
            File.WriteAllBytes(stylePng, changed);
            StoreSnapshot stale = fixtureEngine.Scan(false, false);
            Require(
                !ReferenceGate(stale).Passed &&
                ReferenceGate(stale).Message.Contains(
                    "style authority digest is stale",
                    StringComparison.OrdinalIgnoreCase),
                "style image mutation must stale accepted reference evidence");
        }
        finally
        {
            File.WriteAllBytes(stylePng, original);
        }

        ExpectFailure(
            () => fixtureEngine.Seal("avatar.fixture-avatar"),
            "Cannot seal missing proof input");
        Require(
            ReferenceGate(fixtureEngine.Scan(false, false)).Passed,
            "resealing restored style evidence must recover reference gate");

        string styleManifest = Path.Combine(
            validRoot,
            "Styles",
            "low-resolution-voxel.v1",
            "style.yaml");
        string originalStyleManifest = File.ReadAllText(styleManifest);
        try
        {
            File.WriteAllText(
                styleManifest,
                originalStyleManifest.Replace(
                    "chibi proportion language",
                    "chibi proportion language adjusted",
                    StringComparison.Ordinal));
            StoreSnapshot stale = fixtureEngine.Scan(false, false);
            Require(
                !ReferenceGate(stale).Passed &&
                ReferenceGate(stale).Message.Contains(
                    "style authority digest is stale",
                    StringComparison.OrdinalIgnoreCase),
                "style manifest mutation must stale accepted reference evidence");
        }
        finally
        {
            File.WriteAllText(styleManifest, originalStyleManifest);
        }

        ExpectFailure(
            () => fixtureEngine.Seal("avatar.fixture-avatar"),
            "Cannot seal missing proof input");
        Require(
            ReferenceGate(fixtureEngine.Scan(false, false)).Passed,
            "resealing restored style manifest evidence must recover reference gate");

        string lockPath = Path.Combine(validRoot, "toolchain", "hero-voxel.lock.yaml");
        string originalLock = File.ReadAllText(lockPath);
        HeroVoxelLock parsedLock = ContractYaml.Load<HeroVoxelLock>(lockPath);
        try
        {
            File.WriteAllText(
                lockPath,
                originalLock.Replace(
                    parsedLock.WorkflowSha256,
                    new string('0', 64),
                    StringComparison.Ordinal));
            StoreSnapshot stale = fixtureEngine.Scan(false, false);
            Require(
                !ReferenceGate(stale).Passed &&
                ReferenceGate(stale).Message.Contains(
                    "workflow authority is stale",
                    StringComparison.OrdinalIgnoreCase),
                "Hero.Voxel workflow fingerprint mutation must stale reference evidence");
        }
        finally
        {
            File.WriteAllText(lockPath, originalLock);
        }

        ExpectFailure(
            () => fixtureEngine.Seal("avatar.fixture-avatar"),
            "Cannot seal missing proof input");
        Require(
            ReferenceGate(fixtureEngine.Scan(false, false)).Passed,
            "resealing restored workflow evidence must recover reference gate");
    }
    finally
    {
        DeleteTree(validRoot);
    }
}

static void RunRetirementContractTests()
{
    string root = TempRoot();
    try
    {
        Directory.CreateDirectory(Path.Combine(root, "Store"));
        string retiredPath = Path.Combine(root, "Store", "retired-assets.yaml");
        void WriteRetired(string id, string unitRef) =>
            File.WriteAllText(
                retiredPath,
                $"""
                version: 1
                assets:
                  - id: {id}
                    unitRef: {unitRef}
                """);

        string assetRoot = Path.Combine(root, "Assets", "Equipment", "Fixture");
        Directory.CreateDirectory(assetRoot);
        string manifestPath = Path.Combine(assetRoot, "asset.yaml");
        void WriteManifest() =>
            File.WriteAllText(
                manifestPath,
                """
                version: 3
                id: equipment.fixture
                kind: equipment
                unitRef: voxel-store/equipment/fixture
                form: fixture
                attachment:
                  capability: Hand
                  side: Any
                  anchor: Mount
                source:
                  base: ./Source/Fixture
                  palette: ./Source/Fixture.palette.yaml
                style:
                  family: low-resolution-voxel.v1
                """);

        WriteManifest();
        WriteRetired("equipment.fixture", "retired/unit");
        ExpectFailure(
            () => new StoreEngine(root).DiscoverAssets(),
            "reuses a retired published identity");

        WriteRetired("retired.asset", "voxel-store/equipment/fixture");
        ExpectFailure(
            () => new StoreEngine(root).DiscoverAssets(),
            "reuses a retired published identity");

        WriteRetired("retired.asset", "retired/unit");
        Require(
            new StoreEngine(root).DiscoverAssets().Count == 1,
            "fresh replacement identity must remain valid");

        string validV2Manifest = File.ReadAllText(manifestPath);
        File.WriteAllText(
            manifestPath,
            validV2Manifest.Replace(
                "form: fixture\n",
                "form: fixture\nmount: legacy\n",
                StringComparison.Ordinal));
        ExpectFailure(
            () => new StoreEngine(root).DiscoverAssets(),
            "mount");

        File.WriteAllText(
            manifestPath,
            validV2Manifest.Replace("form: fixture\n", "", StringComparison.Ordinal));
        ExpectFailure(
            () => new StoreEngine(root).DiscoverAssets(),
            "reusable physical form");
        File.WriteAllText(manifestPath, validV2Manifest);

        File.WriteAllText(
            manifestPath,
            validV2Manifest.Replace(
                "form: fixture",
                "form: fixture\ndensity: arbitrary",
                StringComparison.Ordinal));
        ExpectFailure(
            () => new StoreEngine(root).DiscoverAssets(),
            "density must be 'reference-driven'");
        File.WriteAllText(manifestPath, validV2Manifest);

        File.Delete(manifestPath);
        Require(
            new StoreEngine(root).DiscoverAssets().Count == 0,
            "removing an active manifest must simply remove it from current store state");
    }
    finally
    {
        DeleteTree(root);
    }
}

static void RunPreviewPlanTests(string repositoryRoot)
{
    string catalogPath = Path.Combine(repositoryRoot, "Catalog", "catalog.generated.json");
    string healthPath = Path.Combine(repositoryRoot, "Catalog", "health.generated.json");
    byte[]? catalogBefore = File.Exists(catalogPath) ? File.ReadAllBytes(catalogPath) : null;
    byte[]? healthBefore = File.Exists(healthPath) ? File.ReadAllBytes(healthPath) : null;

    var engine = new StoreEngine(repositoryRoot);
    IReadOnlyList<AssetRecord> records = engine.DiscoverAssets();
    StoreSnapshot snapshot = engine.Scan(writeDerived: false, writeCompatibility: false);
    AssetStatusSnapshot focusedStatus =
        engine.AssetStatus(
            "model.grave-warden-01",
            "dungeon-city-foundation.v1");
    AssetHealth fullGraveWarden =
        snapshot.Assets.Single(
            asset =>
                asset.Id ==
                "model.grave-warden-01");
    Require(
        focusedStatus.Asset.PoseProfile ==
            fullGraveWarden.PoseProfile &&
        focusedStatus.Asset.PoseCoverageComplete ==
            fullGraveWarden.PoseCoverageComplete &&
        JsonSerializer.Serialize(
            focusedStatus.Asset.PoseCoverage) ==
            JsonSerializer.Serialize(
                fullGraveWarden.PoseCoverage) &&
        JsonSerializer.Serialize(
            focusedStatus.Asset.Gates) ==
            JsonSerializer.Serialize(
                fullGraveWarden.Gates),
        "focused asset status must preserve the same gate and pose projection semantics as full scan for the same model");
    PreviewPlan first = engine.BuildPreviewPlan();
    PreviewPlan second = engine.BuildPreviewPlan();
    PreviewPlan focused = engine.BuildPreviewPlan(
        new[] { "model.grave-warden-01" });
    Require(
        focused.Units.Select(x => x.Id).SequenceEqual(
            new[] { "model.grave-warden-01" },
            StringComparer.Ordinal),
        "standalone candidate preview planning must remain bounded to the requested model");
    Require(
        engine.LastEvaluationCompileCount == 1,
        "standalone candidate planning must compile one equivalent candidate/composition key once per operation");

    PreviewPlan migratedAttachment = engine.BuildPreviewPlan(
        new[] { "model.sword-02" });
    Require(
        migratedAttachment.Units.Any(
            unit => unit.Id == "model.sword-02") &&
        migratedAttachment.Units.Count == 2 &&
        migratedAttachment.Units.Any(
            unit =>
                unit.Id != "model.sword-02" &&
                unit.Kind == "model"),
        "attachable model candidate planning must include exactly one deterministic compatible parent");

    var generalParent = new AssetHealth
    {
        Id = "model.parent",
        Kind = "model",
        UnitRef = "voxel-store/model/parent"
    };
    generalParent.ParentSockets.Add(
        new AssetInterfaceProjection(
            "Decoration",
            "Any",
            "Socket.Decoration.0"));
    var generalChild = new AssetHealth
    {
        Id = "model.child",
        Kind = "model",
        UnitRef = "voxel-store/model/child"
    };
    generalChild.ChildAnchors.Add(
        new AssetInterfaceProjection(
            "Decoration",
            "Any",
            "Mount"));
    Require(
        StoreEngine.HasCompatiblePreviewInterface(
            generalParent,
            generalChild),
        "general parent/child preview dependency matching must use explicit physical interfaces");

    generalParent.ParentSockets.Clear();
    generalParent.ParentSockets.Add(
        new AssetInterfaceProjection(
            "Decoration",
            "Any",
            "Socket.Decoration.0",
            new[]
            {
                new AssetPartReferenceProjection(
                    "Hand.Right",
                    "Hand.Right.Anchor",
                    "Grip.Primary")
            }));
    Require(
        StoreEngine.HasCompatiblePreviewInterface(
            generalParent,
            generalChild),
        "broad direct-relation matching must remain capability/side based before exact target validation");
    Require(
        !StoreEngine.HasCompatiblePreviewInterface(
            generalParent,
            generalChild,
            new HashSet<string>(
                new[] { "Mount", "Grip.Primaryish" },
                StringComparer.Ordinal)),
        "bounded preview peer closure must reject a capability-compatible child missing the exact part-reference target");
    Require(
        StoreEngine.HasCompatiblePreviewInterface(
            generalParent,
            generalChild,
            new HashSet<string>(
                new[] { "Mount", "Grip.Primary" },
                StringComparer.Ordinal)),
        "bounded preview peer closure must accept the exact required part-reference target");
    generalChild.ChildAnchors.Clear();
    generalChild.ChildAnchors.Add(
        new AssetInterfaceProjection(
            "Prop",
            "Any",
            "Mount"));
    Require(
        !StoreEngine.HasCompatiblePreviewInterface(
            generalParent,
            generalChild),
        "general preview dependency matching must reject incompatible interface capabilities");

    string? originalPath = Environment.GetEnvironmentVariable("PATH");
    try
    {
        Environment.SetEnvironmentVariable("PATH", string.Empty);
        PreviewPlan withoutExternalCommands =
            new StoreEngine(repositoryRoot).BuildPreviewPlan();
        Require(
            withoutExternalCommands.Units.Select(x => x.Id)
                .SequenceEqual(first.Units.Select(x => x.Id), StringComparer.Ordinal),
            "preview plan and provider resolution must not require Git or any PATH-resolved command");
    }
    finally
    {
        Environment.SetEnvironmentVariable("PATH", originalPath);
    }

    string[] expectedIds = snapshot.Assets
        .Where(x => x.Published)
        .OrderBy(x => x.Kind, StringComparer.Ordinal)
        .ThenBy(x => x.Id, StringComparer.Ordinal)
        .Select(x => x.Id)
        .ToArray();
    Require(
        first.Units.Select(x => x.Id).SequenceEqual(expectedIds, StringComparer.Ordinal),
        "preview plan must contain every and only currently published asset in deterministic kind/id order");
    Require(
        first.Units.Select(x => x.Id).SequenceEqual(second.Units.Select(x => x.Id), StringComparer.Ordinal),
        "preview plan ordering must be deterministic");
    Require(
        snapshot.Assets.Where(x => !x.Published).All(x => first.Units.All(u => u.Id != x.Id)),
        "unpublished assets must not appear in preview plan");

    string focusedRoot = TempRoot();
    try
    {
        CopyDirectory(
            Path.Combine(repositoryRoot, "Store"),
            Path.Combine(focusedRoot, "Store"));
        CopyDirectory(
            Path.Combine(repositoryRoot, "Collections"),
            Path.Combine(focusedRoot, "Collections"));
        CopyDirectory(
            Path.Combine(repositoryRoot, "Styles"),
            Path.Combine(focusedRoot, "Styles"));
        CopyFile(
            repositoryRoot,
            focusedRoot,
            "toolchain/hero-voxel.lock.yaml");
        CopyDirectory(
            Path.Combine(
                repositoryRoot,
                "Assets",
                "Models",
                "City",
                "Buildings",
                "Structures",
                "BrickTownhouse01"),
            Path.Combine(
                focusedRoot,
                "Assets",
                "Models",
                "City",
                "Buildings",
                "Structures",
                "BrickTownhouse01"));

        var focusedEngine = new StoreEngine(
            focusedRoot,
            HeroStudioSubmodule(repositoryRoot));
        PreviewPlan initialFocused = focusedEngine.BuildPreviewPlan(
            new[] { "model.brick-townhouse-01" });
        Require(
            initialFocused.Units.Count == 1 &&
            focusedEngine.LastEvaluationCompileCount == 1,
            "request-local candidate evaluation must compile a static standalone model once");

        AssetRecord focusedAsset =
            focusedEngine.DiscoverAssets().Single();
        HeroVoxelProvider.CompiledAsset staticCompiled =
            new HeroVoxelProvider(
                    focusedRoot,
                    HeroStudioSubmodule(repositoryRoot))
                .Compile(
                    focusedAsset,
                    writeGenerated: false);
        Require(
            staticCompiled.GeneratedAnimationPath == null,
            "static generated-currentness fixture must not expect animation output");
        string staleStaticAnimation =
            focusedAsset.GeneratedAnimationPath;
        File.WriteAllText(
            staleStaticAnimation,
            "version: 1");
        ExpectFailure(
            () => StoreEngine.ValidateGeneratedArtifacts(
                focusedAsset,
                staticCompiled),
            "run generate before proof");
        File.Delete(staleStaticAnimation);

        byte[] generatedBytes =
            File.ReadAllBytes(
                focusedAsset.GeneratedVoxPath);
        generatedBytes[generatedBytes.Length - 1] ^= 0x01;
        File.WriteAllBytes(
            focusedAsset.GeneratedVoxPath,
            generatedBytes);
        bool staleRejected = false;
        try
        {
            _ = focusedEngine.BuildPreviewPlan(
                new[] { "model.brick-townhouse-01" });
        }
        catch (InvalidDataException ex)
        {
            staleRejected =
                ex.Message.Contains(
                    "generation",
                    StringComparison.OrdinalIgnoreCase) ||
                ex.Message.Contains(
                    "stale",
                    StringComparison.OrdinalIgnoreCase);
        }
        Require(
            staleRejected,
            "a later candidate command must re-read changed generated authority instead of trusting a previous request-local result");
    }
    finally
    {
        DeleteTree(focusedRoot);
    }

    string missingPeerRoot = TempRoot();
    try
    {
        CopyDirectory(
            Path.Combine(repositoryRoot, "Store"),
            Path.Combine(missingPeerRoot, "Store"));
        CopyDirectory(
            Path.Combine(repositoryRoot, "Collections"),
            Path.Combine(missingPeerRoot, "Collections"));
        CopyDirectory(
            Path.Combine(repositoryRoot, "Styles"),
            Path.Combine(missingPeerRoot, "Styles"));
        CopyFile(
            repositoryRoot,
            missingPeerRoot,
            "toolchain/hero-voxel.lock.yaml");
        CopyDirectory(
            Path.Combine(
                repositoryRoot,
                "Assets",
                "Models",
                "Combat",
                "Equipment",
                "Items",
                "Sword02"),
            Path.Combine(
                missingPeerRoot,
                "Assets",
                "Models",
                "Combat",
                "Equipment",
                "Items",
                "Sword02"));

        var missingPeerEngine = new StoreEngine(
            missingPeerRoot,
            HeroStudioSubmodule(repositoryRoot));
        bool missingPeerRejected = false;
        try
        {
            _ = missingPeerEngine.BuildPreviewPlan(
                new[] { "model.sword-02" });
        }
        catch (InvalidDataException ex)
        {
            missingPeerRejected =
                ex.Message.Contains(
                    "compatible current parent",
                    StringComparison.Ordinal);
        }
        Require(
            missingPeerRejected,
            "candidate planning must fail clearly when an attached model has no compatible current parent");
    }
    finally
    {
        DeleteTree(missingPeerRoot);
    }

    string syntheticRoot = TempRoot();
    try
    {
        Directory.CreateDirectory(Path.Combine(syntheticRoot, "Store"));
        File.Copy(
            Path.Combine(repositoryRoot, "Store", "pose-profiles.yaml"),
            Path.Combine(syntheticRoot, "Store", "pose-profiles.yaml"));

        AssetRecord Synthetic(
            string id,
            string role,
            string morphology,
            string unitRef,
            string poseProfile) =>
            new(
                new AssetManifest
                {
                    Version = 5,
                    Id = id,
                    Kind = "model",
                    PoseProfile = poseProfile,
                    UnitRef = unitRef,
                    Classification = new AssetClassification
                    {
                        Domain = "combat",
                        Role = role,
                        Morphology = morphology,
                        Form = role == "equipment" ? "sword" : null
                    },
                    Interfaces = new AssetInterfaces(),
                    Source = new AssetSource
                    {
                        Base = "./Source/" + id,
                        Palette = "./Source/" + id + ".palette.yaml"
                    },
                    Style = new AssetStyle
                    {
                        Family = "fixture.style",
                        Profile = "combat.dungeon.v1"
                    }
                },
                Path.Combine(syntheticRoot, "Assets", id, "asset.yaml"),
                Path.Combine(syntheticRoot, "Assets", id),
                Path.Combine(syntheticRoot, "Assets", id, "Source", id),
                Path.Combine(syntheticRoot, "Assets", id, "Source", id + ".palette.yaml"),
                Path.Combine(syntheticRoot, "Assets", id, "Reference"),
                Path.Combine(syntheticRoot, "Assets", id, "Proof"));

        AssetRecord holder = Synthetic(
            "model.b-holder",
            "actor",
            "humanoid",
            "voxel-store/model/b-holder",
            "avatar.grounded");
        AssetRecord item = Synthetic(
            "model.a-item",
            "equipment",
            "item",
            "voxel-store/model/a-item",
            "equipment.blade");
        AssetRecord unpublished = Synthetic(
            "model.z-unpublished",
            "equipment",
            "item",
            "voxel-store/model/z-unpublished",
            "equipment.blade");
        var syntheticSnapshot = new StoreSnapshot
        {
            Assets = new List<AssetHealth>
            {
                new()
                {
                    Id = holder.Manifest.Id,
                    Kind = holder.Manifest.Kind,
                    UnitRef = holder.Manifest.UnitRef,
                    PoseProfile = holder.Manifest.PoseProfile,
                    Published = true,
                    RequiredPoses = { "Idle" }
                },
                new()
                {
                    Id = item.Manifest.Id,
                    Kind = item.Manifest.Kind,
                    UnitRef = item.Manifest.UnitRef,
                    PoseProfile = item.Manifest.PoseProfile,
                    Published = true,
                    RequiredPoses = { "Idle" }
                },
                new()
                {
                    Id = unpublished.Manifest.Id,
                    Kind = unpublished.Manifest.Kind,
                    UnitRef = unpublished.Manifest.UnitRef,
                    PoseProfile = unpublished.Manifest.PoseProfile,
                    Published = false,
                    RequiredPoses = { "Idle" }
                }
            }
        };
        PreviewPlan synthetic = StoreEngine.CreatePreviewPlan(
            syntheticRoot,
            new[] { unpublished, holder, item },
            syntheticSnapshot);
        Require(
            synthetic.Units.Select(x => x.Id).SequenceEqual(
                new[] { "model.a-item", "model.b-holder" },
                StringComparer.Ordinal),
            "synthetic preview plan must include published models, exclude unpublished assets, and sort deterministically");
    }
    finally
    {
        DeleteTree(syntheticRoot);
    }

    Dictionary<string, AssetRecord> byId = records.ToDictionary(x => x.Manifest.Id, StringComparer.Ordinal);
    foreach (PreviewPlanUnit unit in first.Units)
    {
        AssetRecord record = byId[unit.Id];
        string source = Path.GetRelativePath(repositoryRoot, record.SourceBase).Replace('\\', '/');
        string palette = Path.GetRelativePath(repositoryRoot, record.PalettePath).Replace('\\', '/');
        Require(unit.Kind == record.Manifest.Kind, $"preview kind must come from manifest for {unit.Id}");
        Require(unit.UnitRef == record.Manifest.UnitRef, $"preview UnitRef must come from manifest for {unit.Id}");
        Require(unit.SourceBase == source, $"preview source path must come from authoritative asset record for {unit.Id}");
        Require(unit.Palette == palette, $"preview palette path must come from authoritative asset record for {unit.Id}");
        string generatedVox = Path.GetRelativePath(
            repositoryRoot,
            record.GeneratedVoxPath).Replace('\\', '/');
        string generatedAnimationPath =
            record.GeneratedAnimationPath;
        string? generatedAnimation = File.Exists(generatedAnimationPath)
            ? Path.GetRelativePath(repositoryRoot, generatedAnimationPath).Replace('\\', '/')
            : null;
        Require(unit.GeneratedVox == generatedVox,
            $"preview generated VOX path must come from current publication artifact for {unit.Id}");
        Require(unit.GeneratedAnimation == generatedAnimation,
            $"preview generated animation path must match current publication artifact for {unit.Id}");
        Require(
            !Path.IsPathRooted(unit.SourceBase) &&
            !Path.IsPathRooted(unit.Palette) &&
            !Path.IsPathRooted(unit.GeneratedVox) &&
            (unit.GeneratedAnimation == null || !Path.IsPathRooted(unit.GeneratedAnimation)),
            $"preview paths must be repository-relative for {unit.Id}");
    }

    byte[]? catalogAfter = File.Exists(catalogPath) ? File.ReadAllBytes(catalogPath) : null;
    byte[]? healthAfter = File.Exists(healthPath) ? File.ReadAllBytes(healthPath) : null;
    Require(
        (catalogBefore == null && catalogAfter == null) ||
        (catalogBefore != null && catalogAfter != null && catalogBefore.SequenceEqual(catalogAfter)),
        "preview plan must not mutate generated catalog");
    Require(
        (healthBefore == null && healthAfter == null) ||
        (healthBefore != null && healthAfter != null && healthBefore.SequenceEqual(healthAfter)),
        "preview plan must not mutate generated health");
}
string repositoryRoot = StoreEngine.FindRoot(AppContext.BaseDirectory);
RunPoseProfilePolicyTests(repositoryRoot);
PoseProfileResolutionTests.Run(repositoryRoot);
ModelIntentTests.Run(repositoryRoot);
ModelIntentCliTests.Run(repositoryRoot);
PoseProfileCliTests.Run(repositoryRoot);
MaintenanceCoverageJobTests.Run(repositoryRoot);
CollectionRequirementMatchTests.Run(repositoryRoot);
CampaignDefaultsTests.Run(repositoryRoot);
PoseProfileTests.Run(repositoryRoot);
if (args.Contains("--pose-profiles-only", StringComparer.Ordinal))
{
    Console.WriteLine("PASS: pose profile policy, coverage and sampled trajectory validation");
    return;
}
if (args.Contains("--preview-plan-only", StringComparer.Ordinal))
{
    RunPreviewPlanTests(repositoryRoot);
    Console.WriteLine("PASS: non-mutating published preview-plan contract");
    return;
}
if (args.Contains("--axe-negative-fidelity-only", StringComparer.Ordinal))
{
    RunAxeNegativeFidelityFixture(repositoryRoot);
    Console.WriteLine("PASS: Axe01-equivalent negative target-fidelity fixture rejected");
    return;
}
if (args.Contains("--target-sample-only", StringComparer.Ordinal))
{
    RunTargetDrivenSampleTests(repositoryRoot);
    Console.WriteLine("PASS: non-published target-driven sample v3 validation");
    return;
}
if (args.Contains("--implementation-neutral-only", StringComparer.Ordinal))
{
    RunReferenceV3StructureTests(repositoryRoot);
    RunReferenceV3PublicationTests(repositoryRoot);
    RunV3DensityBoundaryTests(repositoryRoot);
    Console.WriteLine("PASS: implementation-neutral reference and downstream density boundary tests");
    return;
}
if (args.Contains("--reference-v3-publication-only", StringComparer.Ordinal))
{
    RunReferenceV3PublicationTests(repositoryRoot);
    Console.WriteLine("PASS: v2/v3 reference publication gate tests");
    return;
}
if (args.Contains("--reference-seal-only", StringComparer.Ordinal))
{
    RunReferenceSealVersionTests(repositoryRoot);
    Console.WriteLine("PASS: v2/v3 reference sealing and deterministic audit tests");
    return;
}
if (args.Contains("--evidence-hash-only", StringComparer.Ordinal))
{
    RunEvidenceHashPortabilityTests();
    Console.WriteLine("PASS: checkout-portable evidence hashing tests");
    return;
}
if (args.Contains("--target-fidelity-only", StringComparer.Ordinal))
{
    RunTargetFidelityTests(repositoryRoot);
    Console.WriteLine("PASS: Product Target fidelity evidence tests");
    return;
}
if (args.Contains("--target-provenance-only", StringComparer.Ordinal))
{
    RunTargetProvenanceTests(repositoryRoot);
    Console.WriteLine("PASS: Product Target provenance tests");
    return;
}
if (args.Contains("--reference-v3-structure-only", StringComparer.Ordinal))
{
    RunReferenceV3StructureTests(repositoryRoot);
    Console.WriteLine("PASS: ReferenceContract v2/v3 structural authority tests");
    return;
}
if (args.Contains("--target-style-only", StringComparer.Ordinal))
{
    RunTargetStyleAuthorityTests(repositoryRoot);
    Console.WriteLine("PASS: target-style v2 compatibility and v3 target authority tests");
    return;
}
RunEvidenceHashPortabilityTests();
RunReferenceDensitySelectorTests();
RunReferenceDensityEvidenceTests(repositoryRoot);
if (args.Contains("--reference-density-only", StringComparer.Ordinal))
{
    Console.WriteLine("PASS: per-unit reference-cadence density selector and evidence tests");
    return;
}
if (args.Contains("--reference-authority-only", StringComparer.Ordinal))
{
    RunReferenceAuthorityContractTests(repositoryRoot);
    RunRetirementContractTests();
    Console.WriteLine("PASS: reference-style, retirement, and ReferenceContract v2 authority tests");
    return;
}
if (args.Contains("--hand-only-convention-only", StringComparer.Ordinal))
{
    RunOwnedPartReferenceContractTests();
    RunHandOnlyHumanoidConventionTests(repositoryRoot);
    Console.WriteLine("PASS: torso-only humanoid hand convention and exact owned-hand reference contract");
    return;
}

var engine = new StoreEngine(repositoryRoot);

if (args.Contains("--required-v1-only", StringComparer.Ordinal))
{
    Console.WriteLine("PASS: profile-driven default+V1/V2/V3 animation coverage and choreography tests");
    return;
}

static IReadOnlyList<Hero.Voxel.Tool.CompiledAnimationClip> RequiredSemanticClips(
    string partName,
    bool includeSideAttack = false,
    params (string Name, bool Loop)[] extraClips)
{
    Hero.Voxel.Tool.CompiledAnimationVectorChannel rotation = new(
        Hero.Voxel.Tool.CompiledAnimationInterpolation.Linear,
        new[]
        {
            new Hero.Voxel.Tool.CompiledAnimationVectorKey(
                0f,
                new Hero.Voxel.Tool.Float3(0f, 0f, 0f))
        });
    Hero.Voxel.Tool.CompiledAnimationClip Clip(string name, bool loop) =>
        new(
            name,
            1f,
            loop,
            new[]
            {
                new Hero.Voxel.Tool.CompiledAnimationTrack(
                    partName,
                    null,
                    rotation,
                    null)
            });
    var clips = new List<Hero.Voxel.Tool.CompiledAnimationClip>
    {
        Clip("Idle", true),
        Clip("WalkForward", true),
        Clip("Attack", false),
        Clip("Hit", false),
        Clip("Death", false)
    };
    if (includeSideAttack)
    {
        clips.Add(Clip("Attack.Left", false));
        clips.Add(Clip("Attack.Right", false));
    }
    foreach ((string name, bool loop) in extraClips)
        clips.Add(Clip(name, loop));
    return clips;
}

PoseTakeIdentity descriptiveTake =
    PoseTakeName.Create(
        "Fall",
        "Fall.Backward.Heavy",
        new[] { "Fall" });
Require(
    descriptiveTake.Family == "Fall" &&
    descriptiveTake.Name == "Fall.Backward.Heavy",
    "pose take identity must preserve explicit family and complete dotted name without parsing");
Require(
    PoseTakeName.Create(
        "Commit.Left",
        "Release.Heavy",
        new[] { "Commit", "Commit.Left" }) ==
        new PoseTakeIdentity(
            "Commit.Left",
            "Release.Heavy"),
    "explicit family membership must not be inferred from take-name segments");

foreach (string invalidName in new[]
         {
             "Attack.V2",
             "Sweep.V3",
             "Commit.Left.V1"
         })
{
    ExpectFailure(
        () => PoseTakeName.Create(
            "Attack",
            invalidName,
            new[] { "Attack" }),
        "terminal V<n>");
}
ExpectFailure(
    () => PoseTakeName.Create(
        "Sweep",
        "Sweep",
        new[] { "Sweep" }),
    "separately from family");
ExpectFailure(
    () => PoseTakeName.Create(
        "Unknown",
        "Fall.Backward",
        new[] { "Fall" }),
    "not declared");

IReadOnlyList<PoseFamilyCoverage> projectedCoverage =
    PoseTakeName.BuildCoverage(
        new[]
        {
            new Hero.Voxel.Tool.CompiledAnimationClip(
                "Commit.Forward",
                1f,
                false,
                Array.Empty<Hero.Voxel.Tool.CompiledAnimationTrack>())
            {
                Family = "Commit"
            },
            new Hero.Voxel.Tool.CompiledAnimationClip(
                "Commit.Left",
                1f,
                false,
                Array.Empty<Hero.Voxel.Tool.CompiledAnimationTrack>())
            {
                Family = "Commit"
            },
            new Hero.Voxel.Tool.CompiledAnimationClip(
                "Release.Heavy",
                1f,
                false,
                Array.Empty<Hero.Voxel.Tool.CompiledAnimationTrack>())
            {
                Family = "Commit.Left"
            }
        },
        new[] { "Commit", "Commit.Left" });
Require(
    projectedCoverage.Count == 2,
    "dotted pose families must remain separate opaque families");
PoseFamilyCoverage projectedCommit =
    projectedCoverage.Single(x => x.Family == "Commit");
PoseFamilyCoverage projectedLeft =
    projectedCoverage.Single(x => x.Family == "Commit.Left");
Require(
    projectedCommit.Takes.SequenceEqual(
        new[] { "Commit.Forward", "Commit.Left" },
        StringComparer.Ordinal) &&
    projectedLeft.Takes.SequenceEqual(
        new[] { "Release.Heavy" },
        StringComparer.Ordinal),
    "pose coverage must project exact names under explicit families without parsing dotted segments");

static AssetManifest EquipmentManifest(
    string capability = "Hand",
    string side = "Any",
    string anchor = "Mount") =>
    new()
    {
        Version = 5,
        Id = "model.fixture-equipment-contract",
        Kind = "model",
        UnitRef = "voxel-store/model/fixture-equipment-contract",
        Classification = new AssetClassification
        {
            Domain = "combat",
            Role = "equipment",
            Morphology = "item",
            Form = "sword",
            Traits = new()
        },
        Interfaces = new AssetInterfaces
        {
            Anchors =
            {
                new AssetInterface
                {
                    Capability = capability,
                    Side = side,
                    Frame = anchor
                }
            }
        },
        Source = new AssetSource
        {
            Base = "./Source/Fixture",
            Palette = "./Source/Fixture.palette.yaml"
        },
        Style = new AssetStyle
        {
            Family = "low-resolution-voxel.v1",
            Profile = "combat.dungeon.v1"
        }
    };

StoreEngine.ValidateManifestShape(
    EquipmentManifest(),
    "fixture/asset.yaml");
ExpectFailure(
    () => StoreEngine.ValidateManifestShape(
        EquipmentManifest(capability: ""),
        "fixture/asset.yaml"),
    "capability/frame are required");
ExpectFailure(
    () => StoreEngine.ValidateManifestShape(
        EquipmentManifest(side: "Diagonal"),
        "fixture/asset.yaml"),
    "unsupported");
ExpectFailure(
    () => StoreEngine.ValidateManifestShape(
        EquipmentManifest(anchor: ""),
        "fixture/asset.yaml"),
    "capability/frame are required");


var highDensityPart = new Hero.Voxel.Tool.CompiledPart(
    "Staff",
    null,
    "opaque",
    new Hero.Voxel.Tool.CompiledTransform(new Hero.Voxel.Tool.Int3(0, 0, 0)),
    default,
    new Hero.Voxel.Tool.Int3(1, 1, 1),
    new[] { new Hero.Voxel.Tool.VoxelCell(0, 0, 0, 0) });
var highDensityEquipment = new Hero.Voxel.Tool.VoxelCompilation(
    "HighDensityEquipment",
    64,
    Array.Empty<Hero.Voxel.Tool.PaletteEntry>(),
    new[] { highDensityPart },
    new[]
    {
        new Hero.Voxel.Tool.CompiledSocket(
            "Mount",
            "Staff",
            new Hero.Voxel.Tool.CompiledTransform(new Hero.Voxel.Tool.Int3(0, 0, 0)))
    },
    RequiredSemanticClips("Staff"))
{
    AssemblyOrigin = new Hero.Voxel.Tool.CompiledAssemblyOrigin("Staff")
};
Require(
    StoreEngine.IsEquipmentCompositionFrameValid(highDensityEquipment),
    "VPU64 one-part equipment with a canonical assembly origin must remain compatibility-eligible");
Require(
    !StoreEngine.IsEquipmentCompositionFrameValid(highDensityEquipment with { AssemblyOrigin = null }),
    "equipment without a canonical assembly origin must remain compatibility-ineligible");
Require(
    !StoreEngine.IsEquipmentCompositionFrameValid(highDensityEquipment with { VoxelsPerUnit = 0 }),
    "equipment with non-positive VPU must remain compatibility-ineligible");

var handheldPlacement = new AssetAttachment
{
    Capability = "Hand",
    Side = "Any",
    Anchor = "Mount"
};

ExpectFailure(
    () => StoreEngine.ValidateEquipmentCompositionFrame(
        highDensityEquipment with
        {
            Sockets = new[]
            {
                new Hero.Voxel.Tool.CompiledSocket(
                    "Mount",
                    "Staff",
                    new Hero.Voxel.Tool.CompiledTransform(
                        new Hero.Voxel.Tool.Int3(1, 0, 0)))
            }
        },
        handheldPlacement),
    "must coincide");

StoreEngine.ValidateEquipmentCompositionFrame(
    highDensityEquipment with
    {
        Animations = RequiredSemanticClips("Staff")
            .Where(x => x.Name != "Death")
            .ToArray()
    },
    handheldPlacement);

var equipmentWithReferenceTarget =
    highDensityEquipment with
    {
        Sockets = new[]
        {
            highDensityEquipment.Sockets.Single(),
            new Hero.Voxel.Tool.CompiledSocket(
                "Grip.Primary",
                "Staff",
                new Hero.Voxel.Tool.CompiledTransform(
                    new Hero.Voxel.Tool.Int3(0, 2, 0)))
        }
    };
StoreEngine.ValidateEquipmentCompositionFrame(
    equipmentWithReferenceTarget,
    handheldPlacement);
Require(
    ModelFoundation.ResolveInterfaces(
            EquipmentManifest(),
            equipmentWithReferenceTarget)
        .Single().Frame == "Mount",
    "additional equipment target sockets must not become attachment anchors or compatibility interfaces");

ExpectFailure(
    () => StoreEngine.ValidateHandEquipmentGripContract(
        EquipmentManifest(),
        highDensityEquipment),
    "Grip.Primary");
StoreEngine.ValidateHandEquipmentGripContract(
    EquipmentManifest(),
    equipmentWithReferenceTarget);
var equipmentWithSecondaryGrip = equipmentWithReferenceTarget with
{
    Sockets = equipmentWithReferenceTarget.Sockets.Concat(new[]
    {
        new Hero.Voxel.Tool.CompiledSocket(
            "Grip.Secondary",
            "Staff",
            new Hero.Voxel.Tool.CompiledTransform(
                new Hero.Voxel.Tool.Int3(0, 4, 0)))
    }).ToArray()
};
StoreEngine.ValidateHandEquipmentGripContract(
    EquipmentManifest(),
    equipmentWithSecondaryGrip);
StoreEngine.ValidateHandEquipmentGripContract(
    new AssetManifest
    {
        Version = 4,
        Id = "model.fixture-non-hand",
        Kind = "model",
        UnitRef = "fixture/model/non-hand"
    },
    highDensityEquipment);
Require(
    StoreEngine.IsPreviewUpstreamGate("generation") &&
    !StoreEngine.IsPreviewUpstreamGate("hand-grip"),
    "hand-grip publication validation must not block candidate preview after current generation");

ExpectFailure(
    () => StoreEngine.ValidateEquipmentCompositionFrame(
        equipmentWithReferenceTarget with
        {
            Sockets = new[]
            {
                highDensityEquipment.Sockets.Single(),
                new Hero.Voxel.Tool.CompiledSocket(
                    "Mount",
                    "Staff",
                    new Hero.Voxel.Tool.CompiledTransform(
                        new Hero.Voxel.Tool.Int3(0, 2, 0)))
            }
        },
        handheldPlacement),
    "socket names must be unique");


var variantEquipment = highDensityEquipment with
{
    Animations = RequiredSemanticClips(
        "Staff",
        extraClips: new[]
        {
            ("Idle.V1", true),
            ("WalkForward.V2", true),
            ("Attack.V1", false),
            ("Attack.V2", false),
            ("Attack.Left", false),
            ("Hit.V1", false),
            ("Death.V3", false),
            ("Attack.Left.V2", false)
        })
};
StoreEngine.ValidateEquipmentCompositionFrame(
    variantEquipment,
    handheldPlacement);
Require(
    StoreEngine.ResolvePoseName(
        variantEquipment,
        new[]
        {
            "Attack.Left.V2",
            "Attack.V2",
            "Attack.Left",
            "Attack"
        }) == "Attack.Left.V2",
    "explicit pose candidates must resolve in caller-provided order");
Require(
    StoreEngine.ResolvePoseName(
        variantEquipment with
        {
            Animations = variantEquipment.Animations
                .Where(x => x.Name != "Attack.Left.V2")
                .ToArray()
        },
        new[]
        {
            "Attack.Left.V2",
            "Attack.V2",
            "Attack.Left",
            "Attack"
        }) == "Attack.V2",
    "missing first pose candidate must fall through only to the next explicit candidate");
Require(
    StoreEngine.ResolvePoseName(
        highDensityEquipment,
        new[]
        {
            "Attack.Left.V2",
            "Attack.V2",
            "Attack.Left",
            "Attack"
        }) == "Attack",
    "explicit pose candidate lists may deliberately include a final base fallback");
StoreEngine.ValidateEquipmentCompositionFrame(
    highDensityEquipment with
    {
        Animations = RequiredSemanticClips(
            "Staff",
            extraClips: new[] { ("Death.V2", true) })
    },
    handheldPlacement);

var translatedEquipmentClips =
    RequiredSemanticClips("Staff").ToArray();
var translatedAttack =
    translatedEquipmentClips.Single(x => x.Name == "Attack");
var positionChannel =
    new Hero.Voxel.Tool.CompiledAnimationVectorChannel(
        Hero.Voxel.Tool.CompiledAnimationInterpolation.Linear,
        new[]
        {
            new Hero.Voxel.Tool.CompiledAnimationVectorKey(
                0f,
                new Hero.Voxel.Tool.Float3(0f, 0f, 0f)),
            new Hero.Voxel.Tool.CompiledAnimationVectorKey(
                1f,
                new Hero.Voxel.Tool.Float3(1f, 0f, 0f))
        });
translatedEquipmentClips[
    Array.FindIndex(
        translatedEquipmentClips,
        x => x.Name == "Attack")] =
    translatedAttack with
    {
        Tracks = new[]
        {
            new Hero.Voxel.Tool.CompiledAnimationTrack(
                "Staff",
                positionChannel,
                null,
                null)
        }
    };
var translatedEquipment = highDensityEquipment with
{
    Animations = translatedEquipmentClips
};
StoreEngine.ValidateEquipmentCompositionFrame(
    translatedEquipment,
    handheldPlacement);


var bodyPart = new Hero.Voxel.Tool.CompiledPart(
    "Body",
    null,
    "opaque",
    new Hero.Voxel.Tool.CompiledTransform(new Hero.Voxel.Tool.Int3(0, 0, 0)),
    new Hero.Voxel.Tool.Float3(2.5f, 3.5f, 3),
    new Hero.Voxel.Tool.Int3(4, 5, 6),
    new[]
    {
        new Hero.Voxel.Tool.VoxelCell(1, 2, 3, 0),
        new Hero.Voxel.Tool.VoxelCell(3, 4, 5, 0)
    });
var rigidBody = new Hero.Voxel.Tool.VoxelCompilation(
    "RigidBody",
    2,
    Array.Empty<Hero.Voxel.Tool.PaletteEntry>(),
    new[] { bodyPart },
    new[]
    {
        new Hero.Voxel.Tool.CompiledSocket(
            "Equip.Hand.Left.0",
            "Body",
            new Hero.Voxel.Tool.CompiledTransform(new Hero.Voxel.Tool.Int3(0, 2, 3))),
        new Hero.Voxel.Tool.CompiledSocket(
            "Equip.Hand.Right.0",
            "Body",
            new Hero.Voxel.Tool.CompiledTransform(new Hero.Voxel.Tool.Int3(2, 2, 3)))
    },
    RequiredSemanticClips("Body", includeSideAttack: true))
{
    AssemblyOrigin = new Hero.Voxel.Tool.CompiledAssemblyOrigin("Body")
};
StoreEngine.ValidateRigidBodyAvatar(rigidBody);

var integerCenteredBodyPart = bodyPart with
{
    Pivot = new Hero.Voxel.Tool.Float3(1f, 1f, 0f),
    Voxels = new[]
    {
        new Hero.Voxel.Tool.VoxelCell(0, 0, 0, 0),
        new Hero.Voxel.Tool.VoxelCell(1, 1, 1, 0)
    }
};
StoreEngine.ValidateRigidBodyAvatar(
    rigidBody with { Parts = new[] { integerCenteredBodyPart } });

ExpectFailure(
    () => StoreEngine.ValidateRigidBodyAvatar(
        rigidBody with
        {
            Parts = new[]
            {
                bodyPart with
                {
                    Pivot = new Hero.Voxel.Tool.Float3(2f, 3.5f, 3f)
                }
            }
        }),
    "canonical bottom-center");
ExpectFailure(
    () => StoreEngine.ValidateRigidBodyAvatar(
        rigidBody with
        {
            Parts = new[]
            {
                bodyPart with
                {
                    Pivot = new Hero.Voxel.Tool.Float3(2.5f, 3f, 3f)
                }
            }
        }),
    "canonical bottom-center");
ExpectFailure(
    () => StoreEngine.ValidateRigidBodyAvatar(
        rigidBody with
        {
            Parts = new[]
            {
                bodyPart with
                {
                    Pivot = new Hero.Voxel.Tool.Float3(2.5f, 3.5f, 4f)
                }
            }
        }),
    "canonical bottom-center");
ExpectFailure(
    () => StoreEngine.ValidateRigidBodyAvatar(
        rigidBody with
        {
            Parts = new[]
            {
                bodyPart with
                {
                    Pivot = new Hero.Voxel.Tool.Float3(2.5f, 3.5f, 2f)
                }
            }
        }),
    "canonical bottom-center");
CompatibilityPoseEvaluation translatedCompatibility =
    StoreEngine.EvaluateCompatibilityPose(
        rigidBody,
        rigidBody.Animations.Single(x => x.Name == "Attack.Right"),
        1,
        translatedEquipment,
        translatedEquipment.Animations.Single(x => x.Name == "Attack"),
        0,
        0.5f);
Require(
    translatedCompatibility.Passed &&
    translatedCompatibility.ReferenceError <= 0.0001f &&
    translatedCompatibility.AnimatedMountDrift > 0.0001f,
    "compatibility must accept a valid bind reference even when authored equipment animation moves the evaluated Mount");

var variantBody = rigidBody with
{
    Animations = RequiredSemanticClips(
        "Body",
        includeSideAttack: true,
        extraClips: new[]
        {
            ("Attack.Left.V2", false),
            ("Death.V2", false)
        })
};
StoreEngine.ValidateRigidBodyAvatar(variantBody);
string bodyRequestedVariant =
    StoreEngine.ResolvePoseName(
        variantBody,
        new[]
        {
            "Attack.Left.V2",
            "Attack.Left",
            "Attack"
        });
string equipmentRequestedVariant =
    StoreEngine.ResolvePoseName(
        variantEquipment,
        new[]
        {
            "Attack.Left.V1",
            "Attack.V1",
            "Attack.Left",
            "Attack"
        });
string equipmentExplicitFallback =
    StoreEngine.ResolvePoseName(
        variantEquipment,
        new[]
        {
            "Attack.Left.V3",
            "Attack.Left",
            "Attack"
        });
Require(
    bodyRequestedVariant == "Attack.Left.V2" &&
    equipmentRequestedVariant == "Attack.V1" &&
    equipmentExplicitFallback == "Attack.Left",
    "body and equipment must resolve independent explicit model-local pose candidate lists");

ExpectFailure(
    () => StoreEngine.ValidateRigidBodyAvatar(
        rigidBody with
        {
            Sockets = new[]
            {
                new Hero.Voxel.Tool.CompiledSocket(
                    "Equip.Hand.Up.0",
                    "Body",
                    new Hero.Voxel.Tool.CompiledTransform(
                        new Hero.Voxel.Tool.Int3(0, 2, 3))),
                rigidBody.Sockets[1]
            }
        }),
    "Equip.<Capability>.<Side>.<Instance>");

ExpectFailure(
    () => StoreEngine.ValidateRigidBodyAvatar(
        rigidBody with
        {
            Sockets = new[]
            {
                rigidBody.Sockets[0],
                rigidBody.Sockets[0],
                rigidBody.Sockets[1]
            }
        }),
    "must be unique");

ExpectFailure(
    () => StoreEngine.ValidateRigidBodyAvatar(
        rigidBody with
        {
            Sockets = new[]
            {
                rigidBody.Sockets[1]
            }
        }),
    "both Left and Right");

StoreEngine.ValidateRigidBodyAvatar(
    rigidBody with
    {
        Animations = RequiredSemanticClips(
                "Body",
                includeSideAttack: true)
            .Where(x => x.Name != "Attack.Left")
            .ToArray()
    });

var multiSlotBody = rigidBody with
{
    Sockets = new[]
    {
        new Hero.Voxel.Tool.CompiledSocket(
            "Equip.Hand.Left.0",
            "Body",
            new Hero.Voxel.Tool.CompiledTransform(
                new Hero.Voxel.Tool.Int3(0, 2, 3))),
        new Hero.Voxel.Tool.CompiledSocket(
            "Equip.Hand.Left.1",
            "Body",
            new Hero.Voxel.Tool.CompiledTransform(
                new Hero.Voxel.Tool.Int3(0, 3, 3))),
        new Hero.Voxel.Tool.CompiledSocket(
            "Equip.Hand.Right.0",
            "Body",
            new Hero.Voxel.Tool.CompiledTransform(
                new Hero.Voxel.Tool.Int3(2, 2, 3)))
    }
};
StoreEngine.ValidateRigidBodyAvatar(multiSlotBody);

var leftHandPlacement = new AssetAttachment
{
    Capability = "Hand",
    Side = "Left",
    Anchor = "Mount"
};
var rightHandPlacement = new AssetAttachment
{
    Capability = "Hand",
    Side = "Right",
    Anchor = "Mount"
};

Require(
    StoreEngine.ResolveCompatibleSlotNames(
            multiSlotBody,
            handheldPlacement,
            3)
        .SequenceEqual(
            new[]
            {
                "Equip.Hand.Left.0",
                "Equip.Hand.Left.1",
                "Equip.Hand.Right.0"
            },
            StringComparer.Ordinal),
    "Any-side slot resolution must be deterministic across repeated equipment instances");

Require(
    StoreEngine.ResolveCompatibleSlotNames(
            multiSlotBody,
            leftHandPlacement,
            2)
        .SequenceEqual(
            new[]
            {
                "Equip.Hand.Left.0",
                "Equip.Hand.Left.1"
            },
            StringComparer.Ordinal),
    "Left-only slot resolution must preserve same-side multiplicity");

ExpectFailure(
    () => StoreEngine.ResolveCompatibleSlotNames(
        multiSlotBody,
        leftHandPlacement,
        3),
    "Insufficient body slot capacity");

ExpectFailure(
    () => StoreEngine.ResolveCompatibleSlotNames(
        multiSlotBody,
        new AssetAttachment
        {
            Capability = "Back",
            Side = "Any",
            Anchor = "Mount"
        },
        1),
    "available=0");

ExpectFailure(
    () => StoreEngine.ResolveCompatibleSlotNames(
        multiSlotBody,
        rightHandPlacement,
        2),
    "available=1");

var articulatedBody = new Hero.Voxel.Tool.VoxelCompilation(
    "Articulated",
    2,
    Array.Empty<Hero.Voxel.Tool.PaletteEntry>(),
    new[]
    {
        bodyPart,
        bodyPart with { Name = "Head", ParentName = "Body" }
    },
    Array.Empty<Hero.Voxel.Tool.CompiledSocket>(),
    Array.Empty<Hero.Voxel.Tool.CompiledAnimationClip>())
{
    AssemblyOrigin = new Hero.Voxel.Tool.CompiledAssemblyOrigin("Body")
};
ExpectFailure(
    () => StoreEngine.ValidateRigidBodyAvatar(articulatedBody),
    "exactly one authored part named 'Body'");
StoreEngine.ValidateCompiledRequiredParts(
    new ReferenceContract
    {
        Version = 3,
        RequiredParts = new List<string> { "Body" }
    },
    articulatedBody);
ExpectFailure(
    () => StoreEngine.ValidateCompiledRequiredParts(
        new ReferenceContract
        {
            Version = 3,
            RequiredParts = new List<string> { "Body", "Missing.Part" }
        },
        articulatedBody),
    "missing accepted RequiredParts");

StorePolicy activePolicy = ContractYaml.Load<StorePolicy>(
    Path.Combine(repositoryRoot, "Store", "policy.yaml"));
Require(
    activePolicy.Budget.MaxVoxelsPerAsset == 65536 &&
    activePolicy.Budget.MaxPartsPerAsset == 16,
    "active store budget must allow bounded high-resolution authoring without changing part capacity");
StoreEngine.ValidatePublicationBudget(8357, 1, activePolicy.Budget);
ExpectFailure(
    () => StoreEngine.ValidatePublicationBudget(65537, 1, activePolicy.Budget),
    "65537>65536");

// Provider resolution and public Hero.Voxel integration.
HeroVoxelProvider.Resolution resolution = engine.ResolveProvider();
Require(
    File.Exists(Path.Combine(
        resolution.Root,
        resolution.Lock.Workflow.Replace('/', Path.DirectorySeparatorChar))),
    "provider workflow did not resolve");
Require(
    PoseWorkflow.ResolvePoseAuthorityRevision(resolution.Lock) ==
        (string.IsNullOrWhiteSpace(resolution.Lock.PoseAuthorityRevision)
            ? resolution.Lock.HeroStudioRevision
            : resolution.Lock.PoseAuthorityRevision),
    "provider pose authority revision did not resolve");

string workflowHashRoot = TempRoot();
try
{
    string oldWorkflow = Path.Combine(workflowHashRoot, "old-workflow.md");
    string flatWorkflow = Path.Combine(workflowHashRoot, "flat-workflow.md");
    string semanticWorkflow = Path.Combine(workflowHashRoot, "semantic-workflow.md");
    File.WriteAllText(
        oldWorkflow,
        "run Packages/hero.studio.voxel/hero.voxel/Tool~/Hero.Voxel.Tool\nkeep-rule");
    File.WriteAllText(
        flatWorkflow,
        "run Packages/hero.studio.voxel/Tool~/Hero.Voxel.Tool\nkeep-rule");
    File.WriteAllText(
        semanticWorkflow,
        "run Packages/hero.studio.voxel/Tool~/Hero.Voxel.Tool\nchanged-rule");
    Require(
        HeroVoxelProvider.HashWorkflowFile(oldWorkflow) ==
        HeroVoxelProvider.HashWorkflowFile(flatWorkflow),
        "nested and flattened Hero.Voxel package paths must share semantic workflow authority");
    Require(
        HeroVoxelProvider.HashWorkflowFile(flatWorkflow) !=
        HeroVoxelProvider.HashWorkflowFile(semanticWorkflow),
        "non-path workflow changes must change semantic workflow authority");
}
finally
{
    Directory.Delete(workflowHashRoot, true);
}

string missingProviderRoot = TempRoot();
try
{
    string missingLock = Path.Combine(
        missingProviderRoot,
        "toolchain",
        "hero-voxel.lock.yaml");
    Directory.CreateDirectory(Path.GetDirectoryName(missingLock)!);
    File.Copy(
        Path.Combine(repositoryRoot, "toolchain", "hero-voxel.lock.yaml"),
        missingLock);
    ExpectFailure(
        () => new HeroVoxelProvider(missingProviderRoot).Resolve(),
        "Dependencies/hero-studio");
}
finally
{
    Directory.Delete(missingProviderRoot, true);
}

    string mismatchRoot = TempRoot();
    try
    {
    string sourceLock = Path.Combine(
        repositoryRoot,
        "toolchain",
        "hero-voxel.lock.yaml");
    string mismatchLock = Path.Combine(
        mismatchRoot,
        "toolchain",
        "hero-voxel.lock.yaml");
    Directory.CreateDirectory(Path.GetDirectoryName(mismatchLock)!);
        File.WriteAllText(
            mismatchLock,
            File.ReadAllText(sourceLock).Replace(
                resolution.Lock.WorkflowSha256,
                new string('0', 64),
                StringComparison.Ordinal));
        ExpectFailure(
            () => new HeroVoxelProvider(mismatchRoot, resolution.Root).Resolve(),
            "workflow fingerprint mismatch");
}
finally
{
    Directory.Delete(mismatchRoot, true);
}

string absoluteLockRoot = TempRoot();
try
{
    string absoluteLock = Path.Combine(
        absoluteLockRoot,
        "toolchain",
        "hero-voxel.lock.yaml");
    Directory.CreateDirectory(Path.GetDirectoryName(absoluteLock)!);
    File.WriteAllText(
        absoluteLock,
        File.ReadAllText(Path.Combine(
            repositoryRoot,
            "toolchain",
            "hero-voxel.lock.yaml"))
        .Replace(
            resolution.Lock.ToolProject,
            Path.Combine(resolution.Root, resolution.Lock.ToolProject),
            StringComparison.Ordinal));
    ExpectFailure(
        () => new HeroVoxelProvider(absoluteLockRoot, resolution.Root).Resolve(),
        "portable relative paths");
}
finally
{
    Directory.Delete(absoluteLockRoot, true);
}

// Store YAML is strict: gameplay, mount, and pair-correction fields are not accepted.
ExpectFailure(
    () => ContractYaml.Parse<AssetManifest>(
        """
        version: 2
        id: invalid.gameplay
        kind: equipment
        unitRef: invalid/gameplay
        form: fixture
        damage: 10
        source:
          base: ./Source/Item
          palette: ./Palette.yaml
        style:
          family: low-resolution-voxel.v1
        """),
    "damage");

ExpectFailure(
    () => ContractYaml.Parse<AssetManifest>(
        """
        version: 2
        id: invalid.mount
        kind: equipment
        unitRef: invalid/mount
        form: fixture
        mount: legacy
        source:
          base: ./Source/Item
          palette: ./Palette.yaml
        style:
          family: low-resolution-voxel.v1
        """),
    "mount");

ExpectFailure(
    () => ContractYaml.Parse<AssetManifest>(
        """
        version: 2
        id: invalid.correction
        kind: equipment
        unitRef: invalid/correction
        form: fixture
        correction: [1, 2, 3]
        source:
          base: ./Source/Item
          palette: ./Palette.yaml
        style:
          family: low-resolution-voxel.v1
        """),
    "correction");

// Canonical model identity and repository containment.
Require(
    StoreEngine.CanonicalModelKey("Wraith01") == "wraith-01" &&
    StoreEngine.CanonicalModelKey("FoundationGuard01") == "foundation-guard-01" &&
    StoreEngine.CanonicalModelKey("WarPick01") == "war-pick-01" &&
    StoreEngine.CanonicalModelKey("Rifle02") == "rifle-02" &&
    StoreEngine.CanonicalModelKey("NPCGuard01") == "npc-guard-01" &&
    StoreEngine.CanonicalModelKey("Guard001") == "guard-001",
    "ModelName canonicalization must preserve word/acronym boundaries and decimal runs");
Require(
    StoreEngine.CanonicalModelKey("NPCGuard01") ==
        StoreEngine.CanonicalModelKey("NpcGuard01"),
    "canonicalizer must expose normalization collisions deterministically so identity uniqueness can reject them");
ExpectFailure(
    () => StoreEngine.CanonicalModelKey("wraith01"),
    "UpperCamel");
ExpectFailure(
    () => StoreEngine.CanonicalModelKey("Wraith-01"),
    "UpperCamel");

string invalidPathRoot = TempRoot();
try
{
    SeedV5Registries(repositoryRoot, invalidPathRoot);
    string assetDir = Path.Combine(
        invalidPathRoot,
        "Assets",
        "Models",
        "Combat",
        "Actors",
        "Humanoids",
        "BadPath");
    Directory.CreateDirectory(assetDir);
    File.WriteAllText(
        Path.Combine(assetDir, "asset.yaml"),
        """
        version: 5
        id: model.bad-path
        kind: model
        unitRef: voxel-store/model/bad-path
        classification:
          domain: combat
          role: actor
          morphology: humanoid
          traits: []
        interfaces:
          sockets: []
          anchors: []
        source:
          base: ./Source/BadPath
          palette: ../../../../../../../outside.palette.yaml
        style:
          family: low-resolution-voxel.v1
          profile: combat.dungeon.v1
        """);
    ExpectFailure(
        () => new StoreEngine(invalidPathRoot).DiscoverAssets(),
        "escapes repository root");
}
finally
{
    Directory.Delete(invalidPathRoot, true);
}

string invalidKindRoot = TempRoot();
try
{
    SeedV5Registries(repositoryRoot, invalidKindRoot);
    string assetDir = Path.Combine(
        invalidKindRoot,
        "Assets",
        "Models",
        "Combat",
        "Actors",
        "Humanoids",
        "BadKind");
    Directory.CreateDirectory(assetDir);
    File.WriteAllText(
        Path.Combine(assetDir, "asset.yaml"),
        """
        version: 5
        id: model.bad-kind
        kind: weapon
        unitRef: voxel-store/model/bad-kind
        classification:
          domain: combat
          role: actor
          morphology: humanoid
          traits: []
        interfaces:
          sockets: []
          anchors: []
        source:
          base: ./Source/BadKind
          palette: ./Source/BadKind.palette.yaml
        style:
          family: low-resolution-voxel.v1
          profile: combat.dungeon.v1
        """);
    ExpectFailure(
        () => new StoreEngine(invalidKindRoot).DiscoverAssets(),
        "kind must be 'model'");
}
finally
{
    Directory.Delete(invalidKindRoot, true);
}

string legacyNamespaceRoot = TempRoot();
try
{
    SeedV5Registries(repositoryRoot, legacyNamespaceRoot);
    string assetDir = Path.Combine(
        legacyNamespaceRoot,
        "Assets",
        "Models",
        "Combat",
        "Actors",
        "Humanoids",
        "Wraith01");
    Directory.CreateDirectory(assetDir);
    File.WriteAllText(
        Path.Combine(assetDir, "asset.yaml"),
        """
        version: 5
        id: model.combat.wraith-01
        kind: model
        unitRef: voxel-store/model/combat/wraith-01
        classification:
          domain: combat
          role: actor
          morphology: humanoid
          traits: []
        interfaces:
          sockets: []
          anchors: []
        source:
          base: ./Source/Wraith01
          palette: ./Source/Wraith01.palette.yaml
        style:
          family: low-resolution-voxel.v1
          profile: combat.dungeon.v1
        """);
    ExpectFailure(
        () => new StoreEngine(legacyNamespaceRoot).DiscoverAssets(),
        "does not match canonical model structure");
}
finally
{
    Directory.Delete(legacyNamespaceRoot, true);
}

string sourceNameMismatchRoot = TempRoot();
try
{
    SeedV5Registries(repositoryRoot, sourceNameMismatchRoot);
    string assetDir = Path.Combine(
        sourceNameMismatchRoot,
        "Assets",
        "Models",
        "Combat",
        "Actors",
        "Humanoids",
        "Wraith01");
    Directory.CreateDirectory(assetDir);
    File.WriteAllText(
        Path.Combine(assetDir, "asset.yaml"),
        """
        version: 5
        id: model.wraith-01
        kind: model
        unitRef: voxel-store/model/wraith-01
        classification:
          domain: combat
          role: actor
          morphology: humanoid
          traits: []
        interfaces:
          sockets: []
          anchors: []
        source:
          base: ./Source/Ghoul01
          palette: ./Source/Wraith01.palette.yaml
        style:
          family: low-resolution-voxel.v1
          profile: combat.dungeon.v1
        """);
    ExpectFailure(
        () => new StoreEngine(sourceNameMismatchRoot).DiscoverAssets(),
        "source.base must match ModelName");
}
finally
{
    Directory.Delete(sourceNameMismatchRoot, true);
}

string catalogKindMismatchRoot = TempRoot();
try
{
    SeedV5Registries(repositoryRoot, catalogKindMismatchRoot);
    string assetDir = Path.Combine(
        catalogKindMismatchRoot,
        "Assets",
        "Models",
        "City",
        "Buildings",
        "Structures",
        "Wraith01");
    Directory.CreateDirectory(assetDir);
    File.WriteAllText(
        Path.Combine(assetDir, "asset.yaml"),
        """
        version: 5
        id: model.wraith-01
        kind: model
        unitRef: voxel-store/model/wraith-01
        classification:
          domain: combat
          role: actor
          morphology: humanoid
          traits: []
        interfaces:
          sockets: []
          anchors: []
        source:
          base: ./Source/Wraith01
          palette: ./Source/Wraith01.palette.yaml
        style:
          family: low-resolution-voxel.v1
          profile: combat.dungeon.v1
        """);
    ExpectFailure(
        () => new StoreEngine(catalogKindMismatchRoot).DiscoverAssets(),
        "repository path");
}
finally
{
    Directory.Delete(catalogKindMismatchRoot, true);
}

string numericSeparatorRoot = TempRoot();
try
{
    SeedV5Registries(repositoryRoot, numericSeparatorRoot);
    string assetDir = Path.Combine(
        numericSeparatorRoot,
        "Assets",
        "Models",
        "Combat",
        "Equipment",
        "Items",
        "Rifle02");
    Directory.CreateDirectory(assetDir);
    File.WriteAllText(
        Path.Combine(assetDir, "asset.yaml"),
        """
        version: 5
        id: model.rifle.02
        kind: model
        unitRef: voxel-store/model/rifle.02
        classification:
          domain: combat
          role: equipment
          morphology: item
          form: rifle
          traits: [handheld]
        interfaces:
          profile: combat.handheld-item.v1
          sockets: []
          anchors:
            - capability: Hand
              side: Any
              frame: Mount
        source:
          base: ./Source/Rifle02
          palette: ./Source/Rifle02.palette.yaml
        style:
          family: low-resolution-voxel.v1
          profile: combat.dungeon.v1
        """);
    ExpectFailure(
        () => new StoreEngine(numericSeparatorRoot).DiscoverAssets(),
        "expected id='model.rifle-02'");
}
finally
{
    Directory.Delete(numericSeparatorRoot, true);
}

string unitRefMismatchRoot = TempRoot();
try
{
    SeedV5Registries(repositoryRoot, unitRefMismatchRoot);
    string assetDir = Path.Combine(
        unitRefMismatchRoot,
        "Assets",
        "Models",
        "Combat",
        "Equipment",
        "Items",
        "Rifle02");
    Directory.CreateDirectory(assetDir);
    File.WriteAllText(
        Path.Combine(assetDir, "asset.yaml"),
        """
        version: 5
        id: model.rifle-02
        kind: model
        unitRef: voxel-store/model/rifle-two
        classification:
          domain: combat
          role: equipment
          morphology: item
          form: rifle
          traits: [handheld]
        interfaces:
          profile: combat.handheld-item.v1
          sockets: []
          anchors:
            - capability: Hand
              side: Any
              frame: Mount
        source:
          base: ./Source/Rifle02
          palette: ./Source/Rifle02.palette.yaml
        style:
          family: low-resolution-voxel.v1
          profile: combat.dungeon.v1
        """);
    ExpectFailure(
        () => new StoreEngine(unitRefMismatchRoot).DiscoverAssets(),
        "expected id='model.rifle-02' unitRef='voxel-store/model/rifle-02'");
}
finally
{
    Directory.Delete(unitRefMismatchRoot, true);
}

int coldStartAssetCount = 0;
bool coldStartHealthy = false;
int coldStartCompatibilityCount = 0;
int coldStartGapCount = 0;
string coldStartRoot = TempRoot();
try
{
    CopyDirectory(
        Path.Combine(repositoryRoot, "Store"),
        Path.Combine(coldStartRoot, "Store"));
    DeleteTree(
        Path.Combine(
            coldStartRoot,
            "Store",
            "Poses",
            "Approvals"));
    DeleteTree(
        Path.Combine(
            coldStartRoot,
            "Store",
            "Poses",
            "Reviews"));
    SetFixtureStorePolicyVersion(coldStartRoot, 2);
    CopyDirectory(
        Path.Combine(repositoryRoot, "Collections"),
        Path.Combine(coldStartRoot, "Collections"));
    CopyDirectory(
        Path.Combine(repositoryRoot, "toolchain"),
        Path.Combine(coldStartRoot, "toolchain"));
    CopyDirectory(
        Path.Combine(repositoryRoot, "Styles"),
        Path.Combine(coldStartRoot, "Styles"));
    CopyDirectory(
        Path.Combine(
            repositoryRoot,
            "Assets",
            "Models",
            "Combat",
            "Actors",
            "Humanoids",
            "FoundationGuard01"),
        Path.Combine(
            coldStartRoot,
            "Assets",
            "Models",
            "Combat",
            "Actors",
            "Humanoids",
            "FoundationGuard01"));
    CopyDirectory(
        Path.Combine(
            repositoryRoot,
            "Assets",
            "Models",
            "Combat",
            "Equipment",
            "Items",
            "Sword02"),
        Path.Combine(
            coldStartRoot,
            "Assets",
            "Models",
            "Combat",
            "Equipment",
            "Items",
            "Sword02"));
    CopyDirectory(
        Path.Combine(
            repositoryRoot,
            "Assets",
            "Models",
            "Combat",
            "Equipment",
            "Items",
            "Dagger02"),
        Path.Combine(
            coldStartRoot,
            "Assets",
            "Models",
            "Combat",
            "Equipment",
            "Items",
            "Dagger02"));
    RestoreLegacyFixtureInlineAnimations(
        Path.Combine(coldStartRoot, "Assets"));
    StripPoseManagedProof(Path.Combine(coldStartRoot, "Assets"));

    var coldStartEngine = new StoreEngine(coldStartRoot, resolution.Root);
IReadOnlyList<AssetRecord> assets = coldStartEngine.DiscoverAssets();
Require(
    assets.Count == 3 &&
    assets.Count(x =>
        x.Manifest.Classification?.Role == "actor") == 1 &&
    assets.Count(x =>
        x.Manifest.Classification?.Role == "equipment") == 2 &&
    assets.Where(x =>
            x.Manifest.Classification?.Role == "equipment")
        .Select(x => x.Manifest.Id)
        .OrderBy(x => x, StringComparer.Ordinal)
        .SequenceEqual(
            new[]
            {
                "model.dagger-02",
                "model.sword-02"
            },
            StringComparer.Ordinal),
    "isolated cold-start proof baseline must contain one combat actor plus exactly Sword02 and Dagger02");
Require(
    assets.Select(x => x.Manifest.Id)
        .Distinct(StringComparer.Ordinal).Count() == assets.Count,
    "asset ids must be unique");
Require(
    assets.Select(x => x.Manifest.UnitRef)
        .Distinct(StringComparer.Ordinal).Count() == assets.Count,
    "UnitRefs must be unique");

foreach (AssetRecord asset in assets)
{
    coldStartEngine.SealReference(
        asset.Manifest.Id);
    if (string.Equals(
            asset.Manifest.Density,
            "reference-driven",
            StringComparison.Ordinal))
    {
        coldStartEngine.SelectDensity(
            asset.Manifest.Id,
            write: true);
    }
    bool stripped =
        PoseCompositionSource.StripInlineAnimations(
            asset,
            write: true);
    Require(
        stripped,
        $"legacy inline provider animation must be stripped before pose composition for {asset.Manifest.Id}");

    PoseCompositionEvidence composition =
        coldStartEngine.ComposePoses(
            asset.Manifest.Id,
            provisional: true,
            write: true);

    Hero.Voxel.Tool.VoxelSpecDocument spec =
        Hero.Voxel.Tool.VoxelSpecYaml.LoadSpec(asset.SourceBase + ".voxel.yaml");
    Hero.Voxel.Tool.PaletteSpec palette =
        Hero.Voxel.Tool.VoxelSpecYaml.LoadPalette(asset.PalettePath);
    Hero.Voxel.Tool.VoxelCompilation compiled =
        Hero.Voxel.Tool.VoxelSpecCompiler.Compile(spec, palette);
    Require(
        compiled.Parts.Count > 0,
        $"provider compile produced no parts for {asset.Manifest.Id}");
    AcceptFixturePoseReview(
        coldStartEngine,
        coldStartRoot,
        asset.Manifest.Id,
        composition.Selections.Select(
            x => (
                Family: x.Family,
                Name: x.Pose)),
        approveCandidate: true);
    coldStartEngine.Seal(asset.Manifest.Id);
}
SetFixtureStorePolicyVersion(coldStartRoot, 3);

// Explicitly downgrade copied current proof to both retired repository conventions.
string compatibilityFixtureRoot = Path.Combine(
    coldStartRoot,
    "Assets",
    "Models",
    "Combat",
    "Actors",
    "Humanoids",
    "FoundationGuard01",
    "Proof",
    "Compatibility");
string copiedSwordCompatibility = Path.Combine(
    compatibilityFixtureRoot,
    "model.sword-02.json");
string copiedDaggerCompatibility = Path.Combine(
    compatibilityFixtureRoot,
    "model.dagger-02.json");
File.WriteAllText(
    copiedSwordCompatibility,
    File.ReadAllText(copiedSwordCompatibility).Replace(
        "generic-interface-pairs.v2",
        "model-socket-reference-semantic-phase.v2",
        StringComparison.Ordinal));
File.WriteAllText(
    copiedDaggerCompatibility,
    File.ReadAllText(copiedDaggerCompatibility).Replace(
        "generic-interface-pairs.v2",
        "model-socket-animated-mount.v1",
        StringComparison.Ordinal));

StoreSnapshot obsoleteCompatibility =
    coldStartEngine.Scan(writeDerived: false, writeCompatibility: false);
string obsoleteCompatibilitySummary =
    string.Join(
        "; ",
        obsoleteCompatibility.Assets
            .Where(x =>
                x.Id == "model.foundation-guard-01" ||
                x.Id == "model.sword-02" ||
                x.Id == "model.dagger-02")
            .Select(x =>
                $"{x.Id}: published={x.Published}, base={x.BasePublished}, failed={x.FailedGate}"));
Require(
    obsoleteCompatibility.Assets
        .Where(x =>
            x.Id == "model.foundation-guard-01" ||
            x.Id == "model.sword-02" ||
            x.Id == "model.dagger-02")
        .All(x => !x.Published && x.FailedGate == "compatibility"),
    "retired tracked compatibility evidence must fail the affected publication gate before regeneration: " +
    obsoleteCompatibilitySummary);

// Positive deterministic scan and all-pairs animated composition proof.
StoreSnapshot first =
    coldStartEngine.Scan(writeDerived: true, writeCompatibility: true);
StoreSnapshot second =
    coldStartEngine.Scan(writeDerived: true, writeCompatibility: true);
coldStartAssetCount = assets.Count;
coldStartHealthy = first.Healthy;
coldStartCompatibilityCount = first.Compatibility.Count;
coldStartGapCount = first.CoverageGaps.Count;
Require(
    !first.Healthy && !second.Healthy,
    "two-weapon cold-start proof baseline must remain intentionally incomplete");
Require(
    first.CoverageGaps.Count == 8 &&
    first.CoverageGaps.All(x =>
        x.Required &&
        x.Selector?.Kind == "model" &&
        x.Selector?.Domain == "combat" &&
        x.Selector?.Role == "equipment"),
    "two-weapon cold-start proof baseline must expose exactly eight required equipment gaps; actual=" +
    string.Join(
        "; ",
        first.CoverageGaps.Select(x =>
            $"{x.Id}: kind={x.Kind}, form={x.Form}, matched={x.MatchedCount}/{x.Minimum}, selector={x.Selector?.Domain}/{x.Selector?.Role}/{x.Selector?.Morphology}")));
Require(
    first.NextJob?.Priority == "required-coverage" &&
    first.NextJob.Target == "foundation.equipment.axe" &&
    second.NextJob?.Priority == "required-coverage" &&
    second.NextJob.Target == "foundation.equipment.axe",
    "partial baseline must deterministically continue with Axe");
Require(
    first.Assets.Count == second.Assets.Count,
    "scan must be deterministic");
Require(
    first.Compatibility.All(x =>
        x.Passed &&
        x.Capability == "Hand" &&
        x.Socket is "Equip.Hand.Left.0" or "Equip.Hand.Right.0" &&
        x.Side is "Left" or "Right" &&
        x.Phase >= 0f && x.Phase <= 1f),
    "Sword02 and Dagger02 must pass every independently planned body/equipment sample on both Hand slots");
AssetRecord coldAvatar =
    assets.Single(x =>
        x.Manifest.Classification?.Role == "actor");
PoseProfilePolicy coldPosePolicy =
    PoseProfilePolicy.Load(coldStartRoot);
var coldPoseWorkflow = new PoseWorkflow(
    coldStartRoot,
    new HeroVoxelProvider(coldStartRoot, resolution.Root));
Hero.Voxel.Tool.VoxelCompilation coldAvatarCompilation =
    coldPoseWorkflow.Validate(
        coldAvatar,
        coldPosePolicy,
        allowProvisional: false).Compilation;
var expectedCompatibilityCounts =
    assets.Where(x =>
            x.Manifest.Classification?.Role == "equipment")
        .ToDictionary(
            x => x.Manifest.Id,
            x =>
            {
                Hero.Voxel.Tool.VoxelCompilation equipmentCompilation =
                    coldPoseWorkflow.Validate(
                        x,
                        coldPosePolicy,
                        allowProvisional: false).Compilation;
                return 2 * (
                    1 +
                    coldAvatarCompilation.Animations.Count +
                    equipmentCompilation.Animations.Count);
            },
            StringComparer.Ordinal);Require(
    first.Compatibility.Count == expectedCompatibilityCounts.Values.Sum() &&
    first.Compatibility.All(x =>
        x.Passed &&
        x.Capability == "Hand" &&
        x.Socket is "Equip.Hand.Left.0" or "Equip.Hand.Right.0" &&
        x.Side is "Left" or "Right" &&
        x.Phase >= 0f && x.Phase <= 1f),
    "compatibility row count must match the independent exact-clip sample planner");
Require(
    first.Compatibility
        .GroupBy(x => x.Equipment, StringComparer.Ordinal)
        .All(x =>
            x.Count() == expectedCompatibilityCounts[x.Key] &&
            x.Select(row => row.Socket).Distinct(StringComparer.Ordinal).Count() == 2),
    "each equipment asset must contribute both Hand slots across all independently planned exact clips");

string formCoveragePath = Path.Combine(coldStartRoot, "Collections", "combat-foundation.v1.yaml");
string formCoverageOriginal = File.ReadAllText(formCoveragePath);
try
{
    File.WriteAllText(
        formCoveragePath,
        formCoverageOriginal.Replace(
            "    form: sword",
            "    form: sword-missing",
            StringComparison.Ordinal));
    StoreSnapshot formGap = coldStartEngine.Scan(writeDerived: false, writeCompatibility: false);
    CoverageGap swordFormGap =
        formGap.CoverageGaps.Single(x => x.Id == "foundation.equipment.sword");
    Require(
        formGap.CoverageGaps.Count == 9 &&
        swordFormGap.Selector?.Form == "sword-missing" &&
        formGap.NextJob?.Target == "foundation.equipment.sword",
        "coverage must match reusable physical form exactly");
}
finally
{
    File.WriteAllText(formCoveragePath, formCoverageOriginal);
}

string compatibilityEvidence = Path.Combine(
    coldAvatar.ProofDirectory,
    "Compatibility",
    "model.sword-02.json");
using (JsonDocument evidence =
       JsonDocument.Parse(File.ReadAllText(compatibilityEvidence)))
{
    JsonElement samples = evidence.RootElement.GetProperty("samples");
    JsonElement provider = evidence.RootElement.GetProperty("provider");
    JsonElement inputs = evidence.RootElement.GetProperty("inputs");
    Require(
        evidence.RootElement.GetProperty("convention").GetString() ==
            "generic-interface-pairs.v2" &&
        evidence.RootElement.GetProperty(
            "partReferenceContractSha256").GetString()!.Length == 64 &&
        provider.GetProperty("heroStudioRevision").GetString() ==
            resolution.Lock.HeroStudioRevision &&
        provider.GetProperty("workflowSha256").GetString() ==
            resolution.Lock.WorkflowSha256 &&
        inputs.GetProperty("parentSourceSha256").GetString()!.Length == 64 &&
        inputs.GetProperty("parentPaletteSha256").GetString()!.Length == 64 &&
        inputs.GetProperty("childSourceSha256").GetString()!.Length == 64 &&
        inputs.GetProperty("childPaletteSha256").GetString()!.Length == 64 &&
        inputs.GetProperty("parentManifestSha256").GetString()!.Length == 64 &&
        inputs.GetProperty("childManifestSha256").GetString()!.Length == 64 &&
        inputs.GetProperty("parentPoseAuthoritySha256").GetString()!.Length == 64 &&
        inputs.GetProperty("childPoseAuthoritySha256").GetString()!.Length == 64 &&
        evidence.RootElement.GetProperty("parent").GetString() ==
            "model.foundation-guard-01" &&
        evidence.RootElement.GetProperty("child").GetString() ==
            "model.sword-02" &&
        samples.GetArrayLength() ==
            expectedCompatibilityCounts["model.sword-02"],
        "compatibility evidence must use generic interface v2 with provider and exact parent/child input identity");
    Require(
        samples.EnumerateArray().All(x =>
            x.GetProperty("capability").GetString() == "Hand" &&
            x.GetProperty("parentSocket").GetString()!.StartsWith("Equip.Hand.", StringComparison.Ordinal) &&
            x.GetProperty("childAnchor").GetString() == "Mount" &&
            !string.IsNullOrWhiteSpace(x.GetProperty("caseName").GetString()) &&
            x.GetProperty("parentPhase").GetSingle() is >= 0f and <= 1f &&
            x.GetProperty("childPhase").GetSingle() is >= 0f and <= 1f &&
            x.GetProperty("parentSocketOrigin").GetArrayLength() == 3 &&
            x.GetProperty("attachmentReferenceOrigin").GetArrayLength() == 3 &&
            x.GetProperty("evaluatedAnchorOrigin").GetArrayLength() == 3 &&
            x.GetProperty("referenceError").GetSingle() <= 0.0001f &&
            x.GetProperty("animatedAnchorDrift").GetSingle() >= 0f &&
            x.GetProperty("passed").GetBoolean()),
        "compatibility evidence must persist exact interface frames, independent phases, bind reference, evaluated anchor drift, and pass result");
}

string canonicalCompatibilityEvidence =
    File.ReadAllText(compatibilityEvidence);
DateTime canonicalCompatibilityWriteTime =
    File.GetLastWriteTimeUtc(compatibilityEvidence);

// Discovering an unrelated model that cannot publish yet must not stale or
// rewrite a current compatibility pair whose actual inputs are unchanged.
string unrelatedRoot = Path.Combine(
    coldStartRoot,
    "Assets",
    "Models",
    "Combat",
    "Actors",
    "Humanoids",
    "UnrelatedObserver99");
Directory.CreateDirectory(unrelatedRoot);
string unrelatedManifest = Path.Combine(unrelatedRoot, "asset.yaml");
File.WriteAllText(
    unrelatedManifest,
    "version: 5\n" +
    "id: model.unrelated-observer-99\n" +
    "kind: model\n" +
    "poseProfile: avatar.grounded\n" +
    "unitRef: voxel-store/model/unrelated-observer-99\n" +
    "classification:\n" +
    "  domain: combat\n" +
    "  role: actor\n" +
    "  morphology: humanoid\n" +
    "  traits: []\n" +
    "interfaces:\n" +
    "  sockets: []\n" +
    "  anchors: []\n" +
    "source:\n" +
    "  base: ./Source/UnrelatedObserver99\n" +
    "  palette: ./Source/UnrelatedObserver99.palette.yaml\n" +
    "style:\n" +
    "  family: low-resolution-voxel.v1\n" +
    "  profile: combat.dungeon.v1\n");
coldStartEngine.Scan(writeDerived: false, writeCompatibility: true);
Require(
    File.ReadAllText(compatibilityEvidence) == canonicalCompatibilityEvidence &&
    File.GetLastWriteTimeUtc(compatibilityEvidence) == canonicalCompatibilityWriteTime,
    "adding an unrelated model must neither stale nor rewrite current compatibility evidence");
File.Move(
    unrelatedManifest,
    Path.Combine(unrelatedRoot, "asset.fixture"));

// Missing tracked proof must fail publication even when live recomputation passes.
File.Delete(compatibilityEvidence);
StoreSnapshot missingCompatibility =
    coldStartEngine.Scan(writeDerived: false, writeCompatibility: false);
Require(
    missingCompatibility.Assets.Single(
        x => x.Id == "model.foundation-guard-01").FailedGate ==
        "compatibility" &&
    missingCompatibility.Assets.Single(
        x => x.Id == "model.sword-02").FailedGate ==
        "compatibility",
    "missing tracked compatibility proof must fail affected publication despite passing live compatibility");
coldStartEngine.Scan(writeDerived: false, writeCompatibility: true);
Require(
    File.ReadAllText(compatibilityEvidence) == canonicalCompatibilityEvidence,
    "scan --write must regenerate missing compatibility proof byte-identically");

// Obsolete v2 naming with otherwise current bytes must still fail.
string obsoleteV2Evidence =
    canonicalCompatibilityEvidence.Replace(
        "generic-interface-pairs.v2",
        "model-socket-reference-semantic-phase.v2",
        StringComparison.Ordinal);
File.WriteAllText(compatibilityEvidence, obsoleteV2Evidence);
StoreSnapshot obsoleteV2 =
    coldStartEngine.Scan(writeDerived: false, writeCompatibility: false);
Require(
    obsoleteV2.Assets.Single(
        x => x.Id == "model.sword-02").FailedGate ==
        "compatibility",
    "obsolete v2 compatibility convention must fail affected publication");

// A correctly named but stale payload must fail exact expected-evidence comparison.
File.WriteAllText(
    compatibilityEvidence,
    canonicalCompatibilityEvidence.Replace(
        "\"parent\": \"model.foundation-guard-01\"",
        "\"parent\": \"model.stale-parent-99\"",
        StringComparison.Ordinal));
StoreSnapshot staleCompatibility =
    coldStartEngine.Scan(writeDerived: false, writeCompatibility: false);
Require(
    staleCompatibility.Assets.Single(
        x => x.Id == "model.sword-02").FailedGate ==
        "compatibility",
    "stale tracked compatibility proof must fail affected publication even when live recomputation passes");

coldStartEngine.Scan(writeDerived: false, writeCompatibility: true);
Require(
    File.ReadAllText(compatibilityEvidence) == canonicalCompatibilityEvidence,
    "scan --write must deterministically repair stale compatibility evidence");

// Derived catalog/health can be deleted and regenerated byte-identically.
string catalogPath =
    Path.Combine(coldStartRoot, "Catalog", "catalog.generated.json");
string healthPath =
    Path.Combine(coldStartRoot, "Catalog", "health.generated.json");
string catalogBefore = File.ReadAllText(catalogPath);
string healthBefore = File.ReadAllText(healthPath);
File.Delete(catalogPath);
File.Delete(healthPath);
coldStartEngine.Scan(writeDerived: true, writeCompatibility: true);
Require(
    File.ReadAllText(catalogPath) == catalogBefore,
    "catalog regeneration must be byte deterministic");
Require(
    File.ReadAllText(healthPath) == healthBefore,
    "health regeneration must be byte deterministic");

// A stale generated output is diagnosed before expansion work.
AssetRecord sword = assets.Single(
    x => x.Manifest.Id == "model.sword-02");
string swordGenerated = sword.GeneratedVoxPath;
byte[] originalGenerated = File.ReadAllBytes(swordGenerated);
string coveragePath = Path.Combine(coldStartRoot, "Collections", "combat-foundation.v1.yaml");
string originalCoverage = File.ReadAllText(coveragePath);
try
{
    File.WriteAllBytes(
        swordGenerated,
        originalGenerated.Concat(new byte[] { 0x7f }).ToArray());
    File.WriteAllText(
        coveragePath,
        originalCoverage +
        """

          - id: simultaneous.coverage-gap
            selector:
              kind: model
              domain: combat
              role: equipment
              morphology: item
              form: fixture-missing
            minimum: 1
            required: true
        """);
    StoreSnapshot stale =
        coldStartEngine.Scan(writeDerived: false, writeCompatibility: false);
    AssetHealth staleSword =
        stale.Assets.Single(x => x.Id == sword.Manifest.Id);
    Require(
        staleSword.FailedGate == "generation",
        "stale generated VOX must fail generation gate");
    Require(
        stale.NextJob?.Priority == "stale-reproducible" &&
        stale.NextJob.Target == sword.Manifest.Id,
        "stale generated VOX must be the failure-first maintenance job");
    Require(
        stale.CoverageGaps.Any(x => x.Id == "simultaneous.coverage-gap"),
        "priority test must contain a simultaneous coverage gap");
}
finally
{
    File.WriteAllBytes(swordGenerated, originalGenerated);
    File.WriteAllText(coveragePath, originalCoverage);
}

// Visual/reference audit hashes fail closed when authority changes.
AssetRecord avatar =
    assets.Single(x =>
        x.Manifest.Classification?.Role == "actor");
string compositionPath =
    Path.Combine(avatar.ReferenceDirectory, "composition.png");
byte[] originalComposition = File.ReadAllBytes(compositionPath);
try
{
    File.WriteAllBytes(
        compositionPath,
        originalComposition.Concat(new byte[] { 0x7f }).ToArray());
    StoreSnapshot staleReference =
        coldStartEngine.Scan(writeDerived: false, writeCompatibility: false);
    AssetHealth avatarHealth =
        staleReference.Assets.Single(x => x.Id == avatar.Manifest.Id);
    Require(
        avatarHealth.FailedGate == "reference",
        "changed reference must invalidate sealed audit evidence");
    Require(
        !avatarHealth.Published,
        "stale reference evidence must remove derived publication");
}
finally
{
    File.WriteAllBytes(compositionPath, originalComposition);
}

void AssertProofAuditInvalidatesOnTextChange(
    string path,
    string label,
    string expectedGate)
{
    string original = File.ReadAllText(path);
    try
    {
        File.WriteAllText(
            path,
            original + Environment.NewLine + "# audit-stale-test");
        StoreSnapshot staleProof =
            coldStartEngine.Scan(writeDerived: false, writeCompatibility: false);
        AssetHealth health =
            staleProof.Assets.Single(x => x.Id == avatar.Manifest.Id);
        Require(
            health.FailedGate == expectedGate,
            $"{label} change must invalidate the expected {expectedGate} evidence gate");
    }
    finally
    {
        File.WriteAllText(path, original);
    }
}

AssertProofAuditInvalidatesOnTextChange(
    avatar.SourceBase + ".voxel.yaml",
    "VoxelSpec",
    "proof");
AssertProofAuditInvalidatesOnTextChange(
    avatar.PalettePath,
    "palette",
    "pose-proof");
string heroProof =
    Path.Combine(avatar.ProofDirectory, "Standalone", "hero.png");
byte[] originalHeroProof = File.ReadAllBytes(heroProof);
try
{
    File.WriteAllBytes(
        heroProof,
        originalHeroProof.Concat(new byte[] { 0 }).ToArray());
    StoreSnapshot staleProof =
        coldStartEngine.Scan(writeDerived: false, writeCompatibility: false);
    AssetHealth health =
        staleProof.Assets.Single(x => x.Id == avatar.Manifest.Id);
    Require(
        health.FailedGate == "proof",
        "changed required proof PNG must invalidate proof audit evidence");
}
finally
{
    File.WriteAllBytes(heroProof, originalHeroProof);
}
}
finally
{
    DeleteTree(coldStartRoot);
}

// Initial bootstrap with only the canonical avatar exposes all ten form gaps.
string bootstrapRoot = TempRoot();
try
{
    foreach (string relative in new[]
             {
                  "Store/policy.yaml",
                  "Store/model-purpose.yaml",
                  "Store/interface-profiles.yaml",
                  "Store/pose-profiles.yaml",
                  "Collections/combat-foundation.v1.yaml",
                  "toolchain/hero-voxel.lock.yaml",
                  "Assets/Models/Combat/Actors/Humanoids/FoundationGuard01/Source/FoundationGuard01.palette.yaml"
              })
    {
        CopyFile(repositoryRoot, bootstrapRoot, relative);
    }
    CopyDirectory(
        Path.Combine(repositoryRoot, "Store", "Poses"),
        Path.Combine(bootstrapRoot, "Store", "Poses"));
    DeleteTree(
        Path.Combine(bootstrapRoot, "Store", "Poses", "Approvals"));
    DeleteTree(
        Path.Combine(bootstrapRoot, "Store", "Poses", "Reviews"));
    SetFixtureStorePolicyVersion(bootstrapRoot, 2);

    CopyDirectory(
        Path.Combine(
            repositoryRoot,
            "Styles",
            "low-resolution-voxel.v1"),
        Path.Combine(
            bootstrapRoot,
            "Styles",
            "low-resolution-voxel.v1"));

    CopyDirectory(
        Path.Combine(
            repositoryRoot,
            "Assets",
            "Models",
            "Combat",
            "Actors",
            "Humanoids",
            "FoundationGuard01"),
        Path.Combine(
            bootstrapRoot,
            "Assets",
            "Models",
            "Combat",
            "Actors",
            "Humanoids",
            "FoundationGuard01"));
    StripPoseManagedProof(Path.Combine(bootstrapRoot, "Assets"));

    var bootstrapEngine =
        new StoreEngine(bootstrapRoot, resolution.Root);
    AssetRecord bootstrapAvatar =
        bootstrapEngine.DiscoverAssets().Single();
    bootstrapEngine.SealReference(
        bootstrapAvatar.Manifest.Id);
    PoseCompositionEvidence bootstrapComposition =
        bootstrapEngine.ComposePoses(
            bootstrapAvatar.Manifest.Id,
            provisional: true,
            write: true);
    AcceptFixturePoseReview(
        bootstrapEngine,
        bootstrapRoot,
        bootstrapAvatar.Manifest.Id,
        bootstrapComposition.Selections.Select(
            x => (
                Family: x.Family,
                Name: x.Pose)),
        approveCandidate: true);
    bootstrapEngine.Seal(bootstrapAvatar.Manifest.Id);
    StoreSnapshot bootstrap =
        bootstrapEngine.Scan(false, false);
    Require(
        bootstrap.Assets.Count == 1 && bootstrap.Assets[0].Published,
        "bootstrap avatar must publish");
    Require(
        bootstrap.CoverageGaps.Count == 10 &&
        bootstrap.CoverageGaps.All(x =>
            x.Selector?.Kind == "model" &&
            x.Selector?.Domain == "combat" &&
            x.Selector?.Role == "equipment" &&
            !string.IsNullOrWhiteSpace(x.Selector?.Form)),
        "actor-only bootstrap must expose exactly ten equipment-role form gaps");
    Require(
        bootstrap.NextJob?.Priority == "required-coverage" &&
        bootstrap.NextJob.Target == "foundation.equipment.sword",
        "bootstrap must select the first deterministic form gap after healthy avatar");
}
finally
{
    DeleteTree(bootstrapRoot);
}


// Independent full-catalog convergence fixture: isolated cold-start baseline stays partial,
// while the unchanged ten-form contract must still converge when all forms publish.
string fullCatalogRoot = TempRoot();
try
{
    CopyDirectory(
        Path.Combine(repositoryRoot, "Store"),
        Path.Combine(fullCatalogRoot, "Store"));
    DeleteTree(
        Path.Combine(fullCatalogRoot, "Store", "Poses", "Approvals"));
    DeleteTree(
        Path.Combine(fullCatalogRoot, "Store", "Poses", "Reviews"));
    SetFixtureStorePolicyVersion(fullCatalogRoot, 2);
    CopyDirectory(
        Path.Combine(repositoryRoot, "Collections"),
        Path.Combine(fullCatalogRoot, "Collections"));
    CopyDirectory(
        Path.Combine(repositoryRoot, "toolchain"),
        Path.Combine(fullCatalogRoot, "toolchain"));
    CopyDirectory(
        Path.Combine(repositoryRoot, "Styles", "low-resolution-voxel.v1"),
        Path.Combine(fullCatalogRoot, "Styles", "low-resolution-voxel.v1"));
    CopyDirectory(
        Path.Combine(
            repositoryRoot,
            "Assets",
            "Models",
            "Combat",
            "Actors",
            "Humanoids",
            "FoundationGuard01"),
        Path.Combine(
            fullCatalogRoot,
            "Assets",
            "Models",
            "Combat",
            "Actors",
            "Humanoids",
            "FoundationGuard01"));

    string fixtureEquipmentRoot = Path.Combine(
        fullCatalogRoot,
        "Assets",
        "Models",
        "Combat",
        "Equipment",
        "Items");
    Directory.CreateDirectory(fixtureEquipmentRoot);
    string sourceSwordRoot = Path.Combine(
        repositoryRoot,
        "Assets",
        "Models",
        "Combat",
        "Equipment",
        "Items",
        "Sword02");
    string sourceDaggerRoot = Path.Combine(
        repositoryRoot,
        "Assets",
        "Models",
        "Combat",
        "Equipment",
        "Items",
        "Dagger02");
    CopyDirectory(sourceSwordRoot, Path.Combine(fixtureEquipmentRoot, "Sword02"));
    CopyDirectory(sourceDaggerRoot, Path.Combine(fixtureEquipmentRoot, "Dagger02"));

    string[] missingForms =
    {
        "axe", "hammer", "mace", "spear", "staff", "bow", "crossbow", "rifle"
    };
    var fullEngine = new StoreEngine(fullCatalogRoot, resolution.Root);
    foreach (string form in missingForms)
    {
        string fixtureName = "Fixture" + char.ToUpperInvariant(form[0]) + form[1..];
        string fixtureKey = "fixture-" + form;
        string fixtureId = "model." + fixtureKey;
        string fixtureRoot = Path.Combine(fixtureEquipmentRoot, fixtureName);
        CopyDirectory(sourceSwordRoot, fixtureRoot);
        string sourceRoot = Path.Combine(fixtureRoot, "Source");
        foreach (string sourcePath in Directory.GetFiles(sourceRoot, "Sword02*"))
        {
            string renamed = Path.Combine(
                sourceRoot,
                fixtureName + Path.GetFileName(sourcePath)["Sword02".Length..]);
            File.Move(sourcePath, renamed, true);
        }
        string copiedPoseOverride = Path.Combine(
            sourceRoot,
            fixtureName + ".pose-overrides.yaml");
        if (File.Exists(copiedPoseOverride))
            File.Delete(copiedPoseOverride);
        string manifestPath = Path.Combine(fixtureRoot, "asset.yaml");
        string manifest = File.ReadAllText(manifestPath)
            .Replace(
                "id: model.sword-02",
                $"id: {fixtureId}",
                StringComparison.Ordinal)
            .Replace(
                "unitRef: voxel-store/model/sword-02",
                $"unitRef: voxel-store/model/{fixtureKey}",
                StringComparison.Ordinal)
            .Replace(
                "base: ./Source/Sword02",
                $"base: ./Source/{fixtureName}",
                StringComparison.Ordinal)
            .Replace(
                "palette: ./Source/Sword02.palette.yaml",
                $"palette: ./Source/{fixtureName}.palette.yaml",
                StringComparison.Ordinal)
            .Replace(
                "form: sword",
                $"form: {form}",
                StringComparison.Ordinal);
        string profile = form switch
        {
            "axe" or "hammer" or "mace" => "equipment.heavy",
            "spear" => "equipment.polearm",
            "staff" => "equipment.magical",
            "bow" or "crossbow" or "rifle" => "equipment.ranged",
            _ => throw new InvalidOperationException(
                "No fixture pose profile for form " + form)
        };
        manifest = manifest.Replace(
            "poseProfile: equipment.blade",
            "poseProfile: " + profile,
            StringComparison.Ordinal);
        File.WriteAllText(manifestPath, manifest);
    }
    StripPoseManagedProof(Path.Combine(fullCatalogRoot, "Assets"));

    IReadOnlyList<AssetRecord> fullAssets =
        fullEngine.DiscoverAssets();
    foreach (AssetRecord asset in fullAssets)
    {
        fullEngine.SealReference(
            asset.Manifest.Id);
        if (string.Equals(
                asset.Manifest.Density,
                "reference-driven",
                StringComparison.Ordinal))
        {
            fullEngine.SelectDensity(
                asset.Manifest.Id,
                write: true);
        }
        PoseCompositionEvidence composition =
            fullEngine.ComposePoses(
                asset.Manifest.Id,
                provisional: true,
                write: true);
        AcceptFixturePoseReview(
            fullEngine,
            fullCatalogRoot,
            asset.Manifest.Id,
            composition.Selections.Select(
                x => (
                    Family: x.Family,
                    Name: x.Pose)),
            approveCandidate: true);
        fullEngine.Seal(asset.Manifest.Id);
    }

    StoreSnapshot fullCatalog =
        fullEngine.Scan(false, true);
    AssetRecord fullAvatar =
        fullAssets.Single(x =>
            x.Manifest.Classification?.Role == "actor");
    PoseProfilePolicy fullPosePolicy =
        PoseProfilePolicy.Load(fullCatalogRoot);
    var fullPoseWorkflow =
        new PoseWorkflow(
            fullCatalogRoot,
            new HeroVoxelProvider(
                fullCatalogRoot,
                resolution.Root));
    Hero.Voxel.Tool.VoxelCompilation fullAvatarCompilation =
        fullPoseWorkflow.Validate(
            fullAvatar,
            fullPosePolicy,
            allowProvisional: false).Compilation;
    int expectedFullCompatibility =
        fullAssets.Where(x =>
                x.Manifest.Classification?.Role == "equipment")
            .Sum(asset =>
            {
                Hero.Voxel.Tool.VoxelCompilation equipmentCompilation =
                    fullPoseWorkflow.Validate(
                        asset,
                        fullPosePolicy,
                        allowProvisional: false).Compilation;
                return 2 * (
                    1 +
                    fullAvatarCompilation.Animations.Count +
                    equipmentCompilation.Animations.Count);
            });
    Require(
        fullCatalog.Healthy &&
        fullCatalog.Assets.Count(x => x.Role == "equipment") == 10 &&
        fullCatalog.CoverageGaps.Count == 0 &&
        fullCatalog.NextJob == null &&
        fullCatalog.Compatibility.Count == expectedFullCompatibility &&
        fullCatalog.Compatibility.All(x => x.Passed),
        "isolated ten-form catalog must converge to healthy/no-gap state with all independently planned exact-clip compatibility rows passing");
}
finally
{
    DeleteTree(fullCatalogRoot);
}


// Checked-in toolchain data is portable, and maintenance never invents or fan-outs creative ownership.
HeroVoxelLock lockFile = ContractYaml.Load<HeroVoxelLock>(
    Path.Combine(repositoryRoot, "toolchain", "hero-voxel.lock.yaml"));
Require(
    !Path.IsPathRooted(lockFile.ToolProject) &&
    !Path.IsPathRooted(lockFile.Workflow),
    "toolchain lock paths must remain repository-portable");

string skill = File.ReadAllText(
    Path.Combine(
        repositoryRoot,
        ".agents",
        "skills",
        "voxel-store-maintain",
        "SKILL.md"));
Require(
    skill.Contains(
        "coverage provenance, not creative identity",
        StringComparison.OrdinalIgnoreCase) &&
    skill.Contains(
        "report the gap and stop",
        StringComparison.OrdinalIgnoreCase) &&
    skill.Contains(
        "only creative/repair owner",
        StringComparison.OrdinalIgnoreCase),
    "maintenance skill must stop on unowned coverage and keep one asset after identity is established");


string pipelineSkillPath = Path.Combine(
    repositoryRoot,
    ".agents",
    "skills",
    "voxel-store-pipeline",
    "SKILL.md");
Require(
    File.Exists(pipelineSkillPath),
    "voxel-store-pipeline skill must exist");
string pipelineSkill = File.ReadAllText(pipelineSkillPath);
string[] pipelineStages =
{
    "**Intent**",
    "**Product Target**",
    "**Construction**",
    "**Density**",
    "**Source**",
    "**Generate**",
    "**Runtime Presentation Proof**",
    "**Compatibility**",
    "**Seal**",
    "**Publish**"
};
int previousPipelineStage = -1;
foreach (string stage in pipelineStages)
{
    int currentPipelineStage = pipelineSkill.IndexOf(
        stage,
        StringComparison.Ordinal);
    Require(
        currentPipelineStage > previousPipelineStage,
        "voxel-store-pipeline must declare canonical stage order through " + stage);
    previousPipelineStage = currentPipelineStage;
}
Require(
    pipelineSkill.Contains(
        "exactly one asset-scoped job",
        StringComparison.OrdinalIgnoreCase) &&
    pipelineSkill.Contains(
        "Do not select a second asset",
        StringComparison.OrdinalIgnoreCase),
    "voxel-store-pipeline must keep one asset owner per invocation");
Require(
    pipelineSkill.Contains(
        "voxel-store-product-target",
        StringComparison.Ordinal) &&
    pipelineSkill.Contains(
        "voxel-art-workflow.md",
        StringComparison.Ordinal) &&
    pipelineSkill.Contains(
        "asset-compatibility",
        StringComparison.Ordinal) &&
    pipelineSkill.Contains(
        "asset-publication",
        StringComparison.Ordinal),
    "voxel-store-pipeline must delegate stages to existing authorities");
Require(
    pipelineSkill.Contains(
        "not applicable",
        StringComparison.OrdinalIgnoreCase) &&
    pipelineSkill.Contains(
        "owning contract",
        StringComparison.OrdinalIgnoreCase),
    "pipeline applicability must be decided by the owning contract");


string createSkill = File.ReadAllText(
    Path.Combine(
        repositoryRoot,
        ".agents",
        "skills",
        "voxel-store-create-model",
        "SKILL.md"));
Require(
    createSkill.Contains(
        "voxel-store-pipeline",
        StringComparison.Ordinal) &&
    createSkill.Contains(
        "starting at **Intent**",
        StringComparison.Ordinal),
    "create-model must be an Intent compatibility entrypoint into voxel-store-pipeline");
Require(
    skill.Contains(
        "voxel-store-pipeline",
        StringComparison.Ordinal) &&
    skill.Contains(
        "deterministic scan/plan",
        StringComparison.OrdinalIgnoreCase),
    "maintenance must select deterministically before delegating to voxel-store-pipeline");
string[] retiredCreateFlowHeadings =
{
    "Acquire and accept Product Target",
    "Create construction authority",
    "Select density",
    "Compatibility and publication"
};
Require(
    retiredCreateFlowHeadings.All(
        heading => !createSkill.Contains(
            heading,
            StringComparison.OrdinalIgnoreCase)),
    "create-model must not retain a second end-to-end stage definition");
Require(
    !skill.Contains(
        "Reference repair/redesign",
        StringComparison.OrdinalIgnoreCase) &&
    !skill.Contains(
        "use `voxel-store-create-model`",
        StringComparison.OrdinalIgnoreCase),
    "maintenance must delegate the selected job directly to the shared pipeline");

string workflowText = File.ReadAllText(
    Path.Combine(repositoryRoot, "WORKFLOW.md"));
Require(
    workflowText.Contains(
        "## Canonical asset pipeline",
        StringComparison.Ordinal) &&
    workflowText.Contains(
        "RUNTIME PRESENTATION PROOF",
        StringComparison.Ordinal) &&
    workflowText.Contains(
        "voxel-store-pipeline",
        StringComparison.Ordinal),
    "WORKFLOW must expose the one canonical asset pipeline");
Require(
    !workflowText.Contains(
        "COLLECTION / USER INTENT",
        StringComparison.Ordinal) &&
    !workflowText.Contains(
        "PLAN\n  -> REFERENCE",
        StringComparison.Ordinal),
    "WORKFLOW must not retain the retired competing creation/maintenance diagrams");

Require(
    workflowText.Contains(
        "### Direct mutation publication",
        StringComparison.Ordinal) &&
    workflowText.Contains(
        "do not require a second",
        StringComparison.OrdinalIgnoreCase) &&
    workflowText.Contains(
        "Stage only the exact Direct-owned delta",
        StringComparison.Ordinal) &&
    workflowText.Contains(
        "Push the resulting fast-forward commit",
        StringComparison.Ordinal) &&
    workflowText.Contains(
        "verify",
        StringComparison.OrdinalIgnoreCase) &&
    workflowText.Contains(
        "Never build a Unity Player, APK, or AAB",
        StringComparison.Ordinal),
    "WORKFLOW must autonomously publish successful Direct mutations after verification");

string agentsText = File.ReadAllText(
    Path.Combine(repositoryRoot, "AGENTS.md"));
Require(
    agentsText.Contains(
        "A successful Direct repository mutation owns its terminal Git workflow",
        StringComparison.Ordinal) &&
    agentsText.Contains(
        "Do not wait for a second user command",
        StringComparison.Ordinal),
    "agent contract must require autonomous Direct commit and publication");


string productTargetSkill = File.ReadAllText(
    Path.Combine(
        repositoryRoot,
        ".agents",
        "skills",
        "voxel-store-product-target",
        "SKILL.md"));
Require(
    productTargetSkill.Contains(
        "owns Product Target acquisition and visual acceptance",
        StringComparison.OrdinalIgnoreCase),
    "voxel-store-product-target must remain the specialized Product Target authority");

string[] specializedChecklistDetails =
{
    "targetSha256",
    "target.provenance.json",
    "RequiredParts",
    "Store/vpu-ruler.yaml",
    "lowest sufficient VPU",
    "occupied source voxels",
    "seal-reference",
    "compatibility rows"
};
foreach (string detail in specializedChecklistDetails)
{
    Require(
        !pipelineSkill.Contains(
            detail,
            StringComparison.OrdinalIgnoreCase),
        "voxel-store-pipeline must delegate rather than copy specialized checklist detail: " +
        detail);
}

string sampleIsolationRoot = TempRoot();
try
{
    string sampleAssetRoot = Path.Combine(sampleIsolationRoot, "Samples", "IgnoredAssetLikeSample");
    Directory.CreateDirectory(sampleAssetRoot);
    File.WriteAllText(
        Path.Combine(sampleAssetRoot, "asset.yaml"),
        """
        version: 2
        id: sample.must-not-publish
        kind: equipment
        unitRef: sample/must-not-publish
        """);
    Require(
        new StoreEngine(sampleIsolationRoot).DiscoverAssets().Count == 0,
        "Samples must remain outside published asset discovery even when they contain asset-like manifests");
}
finally
{
    DeleteTree(sampleIsolationRoot);
}

RunOwnedPartReferenceContractTests();
RunHandOnlyHumanoidConventionTests(repositoryRoot);
PoseLibraryTests.Run(repositoryRoot);
PoseVisualReviewTests.Run();
PoseWorkflowIntegrationTests.Run(repositoryRoot);
GeneralModelFoundationTests.Run(repositoryRoot);
FocusedMaintenanceTests.Run(repositoryRoot);

Console.WriteLine(
    $"PASS: {coldStartAssetCount} cold-start assets, healthy={coldStartHealthy}, " +
    $"compatibility={coldStartCompatibilityCount}, gaps={coldStartGapCount}");
