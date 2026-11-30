using Hero.Voxel.Tool;
using VoxelStore.Tool;

internal static class GeneralModelFoundationTests
{
    internal static void Run(string repositoryRoot)
    {
        TestIdentityAndStaticPresentation();
        TestGeneralPoseProfile();
        TestSelectorsAndCoverage();
        TestStyleSelectors(repositoryRoot);
        TestGenericInterfaces(repositoryRoot);
        Console.WriteLine(
            "PASS: general model identity, static presentation, selectors, quantitative coverage, style scopes and interfaces");
    }

    private static void TestIdentityAndStaticPresentation()
    {
        string temp = NewTemp("identity");
        try
        {
            string root = Path.Combine(temp, "Assets", "Models", "TownHall01");
            Directory.CreateDirectory(root);
            string manifestPath = Path.Combine(root, "asset.yaml");
            string valid = """
                version: 4
                id: model.town-hall-01
                kind: model
                unitRef: voxel-store/model/town-hall-01
                classification:
                  morphology: structure
                  form: building
                  traits:
                    - civic
                    - static
                interfaces:
                  sockets: []
                  anchors: []
                source:
                  base: ./Source/TownHall01
                  palette: ./Source/TownHall01.palette.yaml
                style:
                  family: low-resolution-voxel.v1
                """;
            File.WriteAllText(manifestPath, valid);

            var engine = new StoreEngine(temp);
            AssetRecord asset = engine.DiscoverAssets().Single();
            Require(
                asset.Manifest.Version == 4 &&
                asset.Manifest.Kind == "model" &&
                asset.Manifest.Id == "model.town-hall-01" &&
                asset.Manifest.UnitRef == "voxel-store/model/town-hall-01",
                "v4 model identity must derive from Assets/Models/<ModelName>");
            Require(
                !ModelFoundation.IsPoseAuthored(asset.Manifest),
                "v4 model without poseProfile must be static");

            asset.Manifest.PoseProfile = "model.fixture";
            Require(
                ModelFoundation.IsPoseAuthored(asset.Manifest),
                "v4 model with poseProfile must be pose-authored");

            var legacy = new AssetManifest
            {
                Version = 3,
                Kind = "avatar",
                Id = "avatar.fixture",
                UnitRef = "voxel-store/avatar/fixture"
            };
            Require(
                ModelFoundation.IsPoseAuthored(legacy),
                "legacy v3 content must never become static through a missing poseProfile");

            File.WriteAllText(
                manifestPath,
                valid.Replace(
                    "id: model.town-hall-01",
                    "id: model.structure.town-hall-01",
                    StringComparison.Ordinal));
            ExpectInvalid(
                () => engine.DiscoverAssets(),
                "Asset identity does not match canonical model structure");

            File.WriteAllText(
                manifestPath,
                valid.Replace("version: 4", "version: 3", StringComparison.Ordinal));
            ExpectInvalid(
                () => engine.DiscoverAssets(),
                "Unsupported asset kind 'model' for version 3");
        }
        finally
        {
            Directory.Delete(temp, recursive: true);
        }
    }

    private static void TestGeneralPoseProfile()
    {
        var policy = new PoseProfilePolicy
        {
            Version = 1,
            Families = new Dictionary<string, PoseFamilyPolicy>(StringComparer.Ordinal)
            {
                ["Idle"] = new PoseFamilyPolicy { Loop = true }
            },
            Profiles = new Dictionary<string, PoseProfileDefinition>(StringComparer.Ordinal)
            {
                ["model.grounded"] = new PoseProfileDefinition
                {
                    Kind = "model",
                    Forms = new() { "citizen" },
                    Required = new() { "Idle" },
                    Brief = "grounded general-model fixture"
                }
            }
        };
        policy.Validate();

        AssetManifest model =
            Model("model.citizen-01", "humanoid", "citizen", "grounded");
        model.PoseProfile = "model.grounded";
        Require(
            policy.Resolve(model).Kind == "model",
            "pose-authored general models must resolve model-kind profiles");

        model.Classification!.Form = "building";
        ExpectInvalid(
            () => policy.Resolve(model),
            "incompatible with kind/form");
    }

    private static void TestSelectorsAndCoverage()
    {
        AssetManifest house = Model(
            "model.house-01", "structure", "building", "residential", "static");
        AssetManifest hall = Model(
            "model.town-hall-01", "structure", "building", "civic", "static");
        AssetManifest wolf = Model(
            "model.wolf-01", "creature", "wolf", "grounded");

        var structures = new ModelSelector
        {
            Morphology = "structure",
            TraitsAll = new() { "static" }
        };
        Require(
            ModelFoundation.Matches(structures, house) &&
            ModelFoundation.Matches(structures, hall) &&
            !ModelFoundation.Matches(structures, wolf),
            "selector matching must be conjunctive and gameplay-neutral");
        Require(
            ModelFoundation.Matches(
                new ModelSelector
                {
                    Morphology = "structure",
                    TraitsAll = new() { "static", "civic" }
                },
                hall),
            "trait matching must be order-independent");

        var collection = new CollectionManifest
        {
            Version = 2,
            Id = "dungeon-city-fixture.v1",
            Requirements = new()
            {
                new CoverageRequirement
                {
                    Id = "city.structure",
                    Selector = structures,
                    Minimum = 3,
                    Required = true
                },
                new CoverageRequirement
                {
                    Id = "city.civic",
                    Selector = new ModelSelector
                    {
                        Morphology = "structure",
                        TraitsAll = new() { "civic" }
                    },
                    Minimum = 1,
                    Required = true
                }
            }
        };
        StoreEngine.ValidateCollection(collection);

        AssetManifest[] manifests = { house, hall, wolf };
        AssetRecord[] records = manifests.Select(Record).ToArray();
        Dictionary<string, AssetHealth> health = manifests.ToDictionary(
            manifest => manifest.Id,
            manifest => new AssetHealth
            {
                Id = manifest.Id,
                Kind = manifest.Kind,
                UnitRef = manifest.UnitRef,
                Published = true,
                BasePublished = true
            },
            StringComparer.Ordinal);

        List<CoverageStatus> coverage =
            StoreEngine.EvaluateCoverage(collection, records, health);
        CoverageStatus structure =
            coverage.Single(status => status.Id == "city.structure");
        CoverageStatus civic =
            coverage.Single(status => status.Id == "city.civic");
        Require(
            structure.MatchedCount == 2 &&
            structure.Minimum == 3 &&
            structure.Deficit == 1 &&
            structure.MatchedIds.SequenceEqual(
                new[] { "model.house-01", "model.town-hall-01" },
                StringComparer.Ordinal),
            "Collection v2 must expose exact deterministic deficits");
        Require(
            civic.MatchedCount == 1 &&
            civic.Deficit == 0 &&
            civic.MatchedIds.Single() == "model.town-hall-01",
            "one model may satisfy multiple independent requirements");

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
        var storePolicy = new StorePolicy
        {
            Version = 3,
            Name = "fixture",
            Collection = collection.Id
        };
        MaintenanceJob? first =
            StoreEngine.PlanNext(records, health, gaps, storePolicy);
        MaintenanceJob? second =
            StoreEngine.PlanNext(records, health, gaps, storePolicy);
        Require(
            first != null &&
            second == first &&
            first.Kind == "design" &&
            first.Target == "city.structure" &&
            first.Reason.Contains("deficit 1", StringComparison.Ordinal),
            "quantitative coverage must select one deterministic bounded model-intent job");

        collection.Requirements[0].Minimum = 0;
        ExpectInvalid(
            () => StoreEngine.ValidateCollection(collection),
            "minimum must be positive");
    }

    private static void TestStyleSelectors(string repositoryRoot)
    {
        string temp = NewTemp("style");
        try
        {
            string styleRoot = Path.Combine(temp, "Styles", "fixture-style.v1");
            Directory.CreateDirectory(styleRoot);
            File.Copy(
                Path.Combine(
                    repositoryRoot,
                    "Styles",
                    "low-resolution-voxel.v1",
                    "reference-02.png"),
                Path.Combine(styleRoot, "common.png"));
            File.Copy(
                Path.Combine(
                    repositoryRoot,
                    "Styles",
                    "low-resolution-voxel.v1",
                    "reference-01.png"),
                Path.Combine(styleRoot, "structure.png"));
            File.WriteAllText(
                Path.Combine(styleRoot, "style.yaml"),
                """
                version: 4
                id: fixture-style.v1
                commonReferences:
                  - common.png
                traits:
                  - chunky
                scopes:
                  - id: structure
                    selector:
                      morphology: structure
                    references:
                      - structure.png
                    traits:
                      - architectural
                """);

            var engine = new StoreEngine(temp);
            AssetManifest model = Model(
                "model.town-hall-01", "structure", "building", "civic", "static");
            ReferenceStyleAuthority style =
                engine.ResolveReferenceStyle("fixture-style.v1", model);
            Require(
                style.CommonReferencePaths.Count == 1 &&
                style.KindReferencePaths.Count == 1 &&
                style.Traits.SequenceEqual(
                    new[] { "chunky", "architectural" },
                    StringComparer.Ordinal),
                "style v4 must resolve common plus matching selector scopes");

            model.Classification!.Morphology = "creature";
            ExpectInvalid(
                () => engine.ResolveReferenceStyle("fixture-style.v1", model),
                "no matching selector scope");
        }
        finally
        {
            Directory.Delete(temp, recursive: true);
        }
    }

    private static void TestGenericInterfaces(string repositoryRoot)
    {
        var engine = new StoreEngine(repositoryRoot);
        IReadOnlyList<AssetRecord> assets = engine.DiscoverAssets();
        AssetRecord avatar =
            assets.Single(asset => asset.Manifest.Id == "avatar.skeleton-grunt-01");
        AssetRecord sword =
            assets.Single(asset => asset.Manifest.Id == "equipment.sword-02");
        VoxelCompilation avatarCompilation = VoxelSpecCompiler.Compile(
            VoxelSpecYaml.LoadSpec(avatar.SourceBase + ".voxel.yaml"),
            VoxelSpecYaml.LoadPalette(avatar.PalettePath));
        VoxelCompilation swordCompilation = VoxelSpecCompiler.Compile(
            VoxelSpecYaml.LoadSpec(sword.SourceBase + ".voxel.yaml"),
            VoxelSpecYaml.LoadPalette(sword.PalettePath));

        AssetManifest parent =
            Model("model.fixture-parent-01", "humanoid", "citizen", "grounded");
        parent.Interfaces = new AssetInterfaces
        {
            Sockets = new()
            {
                new AssetInterface
                {
                    Capability = "Hand",
                    Side = "Right",
                    Frame = "Equip.Hand.Right.0"
                }
            }
        };
        AssetManifest child =
            Model("model.fixture-child-01", "handheld", "sword", "rigid");
        child.Interfaces = new AssetInterfaces
        {
            Anchors = new()
            {
                new AssetInterface
                {
                    Capability = "Hand",
                    Side = "Any",
                    Frame = "Mount"
                }
            }
        };

        ModelPhysicalInterface parentSocket =
            ModelFoundation.ResolveInterfaces(parent, avatarCompilation).Single();
        ModelPhysicalInterface childAnchor =
            ModelFoundation.ResolveInterfaces(child, swordCompilation).Single();
        Require(
            parentSocket.IsParentSocket &&
            !childAnchor.IsParentSocket &&
            parentSocket.Capability == childAnchor.Capability &&
            ModelFoundation.InterfaceSidesCompatible(
                parentSocket.Side,
                childAnchor.Side),
            "generic compatibility must come from authored socket/anchor interfaces");

        AssetManifest unrelated =
            Model("model.fixture-building-01", "structure", "building", "static");
        Require(
            ModelFoundation.ResolveInterfaces(unrelated, avatarCompilation).Count == 0,
            "classification alone must not fabricate compatibility");

        parent.Interfaces!.Sockets[0].Frame = "Missing.Socket";
        ExpectInvalid(
            () => ModelFoundation.ResolveInterfaces(parent, avatarCompilation),
            "does not expose that socket");
    }

    private static AssetManifest Model(
        string id,
        string morphology,
        string? form,
        params string[] traits) =>
        new()
        {
            Version = 4,
            Id = id,
            Kind = "model",
            UnitRef = "voxel-store/model/" + id.Substring("model.".Length),
            Classification = new AssetClassification
            {
                Morphology = morphology,
                Form = form,
                Traits = traits.OrderBy(x => x, StringComparer.Ordinal).ToList()
            },
            Interfaces = new AssetInterfaces(),
            Source = new AssetSource
            {
                Base = "./Source/Fixture",
                Palette = "./Source/Fixture.palette.yaml"
            },
            Style = new AssetStyle { Family = "fixture-style.v1" }
        };

    private static AssetRecord Record(AssetManifest manifest) =>
        new(
            manifest,
            manifest.Id + "/asset.yaml",
            manifest.Id,
            manifest.Id + "/Source",
            manifest.Id + "/Palette",
            manifest.Id + "/Reference",
            manifest.Id + "/Proof");

    private static string NewTemp(string suffix)
    {
        string path = Path.Combine(
            Path.GetTempPath(),
            "voxel-store-general-model-" + suffix + "-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void ExpectInvalid(Action action, string contains)
    {
        try
        {
            action();
        }
        catch (InvalidDataException ex) when (
            ex.Message.Contains(contains, StringComparison.Ordinal))
        {
            return;
        }
        throw new InvalidOperationException(
            "Expected InvalidDataException containing: " + contains);
    }
}
