using Hero.Voxel.Tool;
using VoxelStore.Tool;

internal static class GeneralModelFoundationTests
{
    internal static void RunLayoutContractOnly()
    {
        TestIdentityAndStaticPresentation();
        TestMorphologyGrouping();
        TestResolvedAssetPaths();
        Console.WriteLine(
            "PASS: grouped general-model identity and morphology layout contract");
    }

    internal static void Run(string repositoryRoot)
    {
        TestIdentityAndStaticPresentation();
        TestMorphologyGrouping();
        TestResolvedAssetPaths();
        TestCanonicalGeneralRoot();
        TestOwnedPartReferences();
        TestGeneralPoseProfile();
        TestGeneralModelPoseProfiles(repositoryRoot);
        TestStaticProofContract();
        TestSelectorsAndCoverage();
        TestInactiveTargetCollectionPlanning(repositoryRoot);
        TestDungeonCityTargetCollection(repositoryRoot);
        TestStyleSelectors(repositoryRoot);
        TestLegacyStyleV4DigestPreservation(repositoryRoot);
        TestGeneralModelStyleScopes(repositoryRoot);
        TestGenericInterfaces(repositoryRoot);
        Console.WriteLine(
            "PASS: general model identity, canonical roots, static presentation, selectors, target planning, quantitative coverage, style scopes and interfaces");
    }

    private static void TestIdentityAndStaticPresentation()
    {
        string temp = NewTemp("identity");
        try
        {
            string root = Path.Combine(
                temp,
                "Assets",
                "Models",
                "City",
                "Buildings",
                "Structures",
                "TownHall01");
            Directory.CreateDirectory(root);
            string manifestPath = Path.Combine(root, "asset.yaml");
            string valid = """
                version: 5
                id: model.town-hall-01
                kind: model
                unitRef: voxel-store/model/town-hall-01
                classification:
                  domain: city
                  role: building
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
                  profile: city.simulation.v1
                """;
            File.WriteAllText(manifestPath, valid);

            var engine = new StoreEngine(temp);
            AssetRecord asset = engine.DiscoverAssets().Single();
            Require(
                asset.Manifest.Version == 5 &&
                asset.Manifest.Kind == "model" &&
                asset.Manifest.Id == "model.town-hall-01" &&
                asset.Manifest.UnitRef == "voxel-store/model/town-hall-01",
                "v5 model identity must remain independent from domain/role/morphology path");
            Require(
                !ModelFoundation.IsPoseAuthored(asset.Manifest),
                "v5 model without poseProfile must be static");

            File.WriteAllText(
                manifestPath,
                valid.Replace(
                    "id: model.town-hall-01",
                    "id: model.city.town-hall-01",
                    StringComparison.Ordinal));
            ExpectInvalid(
                () => engine.DiscoverAssets(),
                "identity does not match canonical model structure");

            File.WriteAllText(
                manifestPath,
                valid.Replace("version: 5", "version: 4", StringComparison.Ordinal));
            ExpectInvalid(
                () => engine.DiscoverAssets(),
                "must use version 5");

            File.WriteAllText(manifestPath, valid);
            string legacyRoot = Path.Combine(
                temp,
                "Assets",
                "Models",
                "Structures",
                "TownHall01");
            Directory.CreateDirectory(Path.GetDirectoryName(legacyRoot)!);
            Directory.Move(root, legacyRoot);
            ExpectInvalid(
                () => engine.DiscoverAssets(),
                "Assets/Models/<Domain>/<Role>/<Morphology>/<ModelName>");
        }
        finally
        {
            Directory.Delete(temp, recursive: true);
        }
    }

    private static void TestMorphologyGrouping()
    {
        (string DomainPath, string RolePath, string MorphologyPath,
            string Domain, string Role, string Morphology, string Name)[] cases =
        {
            ("Combat", "Actors", "Humanoids", "combat", "actor", "humanoid", "FixtureHuman01"),
            ("Combat", "Actors", "Creatures", "combat", "actor", "creature", "FixtureCreature01"),
            ("Combat", "Environment", "Structures", "combat", "environment", "structure", "FixtureStructure01"),
            ("Combat", "Environment", "Props", "combat", "environment", "prop", "FixtureCombatProp01"),
            ("City", "Citizens", "Humanoids", "city", "citizen", "humanoid", "FixtureCitizen01"),
            ("City", "Ambient", "Creatures", "city", "ambient", "creature", "FixtureAmbient01"),
            ("City", "Buildings", "Structures", "city", "building", "structure", "FixtureBuilding01"),
            ("City", "Objects", "Props", "city", "object", "prop", "FixtureProp01")
        };

        foreach (var item in cases)
        {
            string temp = NewTemp("purpose-" + item.Name);
            try
            {
                string modelKey = StoreEngine.CanonicalModelKey(item.Name);
                string root = Path.Combine(
                    temp,
                    "Assets",
                    "Models",
                    item.DomainPath,
                    item.RolePath,
                    item.MorphologyPath,
                    item.Name);
                Directory.CreateDirectory(root);
                string manifestPath = Path.Combine(root, "asset.yaml");
                string profile = item.Domain == "city"
                    ? "city.simulation.v1"
                    : "combat.dungeon.v1";
                string valid = $$"""
                    version: 5
                    id: model.{{modelKey}}
                    kind: model
                    unitRef: voxel-store/model/{{modelKey}}
                    classification:
                      domain: {{item.Domain}}
                      role: {{item.Role}}
                      morphology: {{item.Morphology}}
                    interfaces:
                      sockets: []
                      anchors: []
                    source:
                      base: ./Source/{{item.Name}}
                      palette: ./Source/{{item.Name}}.palette.yaml
                    style:
                      family: low-resolution-voxel.v1
                      profile: {{profile}}
                    """;
                File.WriteAllText(manifestPath, valid);

                AssetRecord record =
                    new StoreEngine(temp).DiscoverAssets().Single();
                Require(
                    record.Manifest.Id == "model." + modelKey &&
                    record.Manifest.UnitRef == "voxel-store/model/" + modelKey,
                    "purpose path must not enter canonical identity");

                string wrongRole = item.Role == "actor"
                    ? "environment"
                    : "actor";
                File.WriteAllText(
                    manifestPath,
                    valid.Replace(
                        "role: " + item.Role,
                        "role: " + wrongRole,
                        StringComparison.Ordinal));
                ExpectInvalid(
                    () => new StoreEngine(temp).DiscoverAssets(),
                    "model purpose");

                File.WriteAllText(manifestPath, valid);
                string nestedRoot = Path.Combine(
                    temp,
                    "Assets",
                    "Models",
                    item.DomainPath,
                    item.RolePath,
                    item.MorphologyPath,
                    "Dungeon",
                    item.Name);
                Directory.CreateDirectory(Path.GetDirectoryName(nestedRoot)!);
                Directory.Move(root, nestedRoot);
                ExpectInvalid(
                    () => new StoreEngine(temp).DiscoverAssets(),
                    "Assets/Models/<Domain>/<Role>/<Morphology>/<ModelName>");
            }
            finally
            {
                Directory.Delete(temp, recursive: true);
            }
        }
    }

    private static void TestResolvedAssetPaths()
    {
        string temp = NewTemp("resolved-paths");
        try
        {
            (string[] Segments, string Name, string Domain, string Role,
                string Morphology, string Profile)[] fixtures =
            {
                (new[] { "Combat", "Actors", "Humanoids" },
                    "FixtureActor01", "combat", "actor", "humanoid", "combat.dungeon.v1"),
                (new[] { "Combat", "Equipment", "Items" },
                    "FixtureSword01", "combat", "equipment", "item", "combat.dungeon.v1"),
                (new[] { "City", "Objects", "Props" },
                    "FixtureProp01", "city", "object", "prop", "city.simulation.v1")
            };

            foreach (var fixture in fixtures)
            {
                string root = Path.Combine(
                    new[] { temp, "Assets", "Models" }
                        .Concat(fixture.Segments)
                        .Append(fixture.Name)
                        .ToArray());
                Directory.CreateDirectory(root);
                string key = StoreEngine.CanonicalModelKey(fixture.Name);
                File.WriteAllText(
                    Path.Combine(root, "asset.yaml"),
                    $$"""
                    version: 5
                    id: model.{{key}}
                    kind: model
                    unitRef: voxel-store/model/{{key}}
                    classification:
                      domain: {{fixture.Domain}}
                      role: {{fixture.Role}}
                      morphology: {{fixture.Morphology}}
                    interfaces:
                      sockets: []
                      anchors: []
                    source:
                      base: ./Source/{{fixture.Name}}
                      palette: ./Source/{{fixture.Name}}.palette.yaml
                    style:
                      family: low-resolution-voxel.v1
                      profile: {{fixture.Profile}}
                    """);
            }

            IReadOnlyList<AssetRecord> records =
                new StoreEngine(temp).DiscoverAssets();
            Require(
                records.Count == 3,
                "resolved-path fixture must discover three unified v5 models");
            foreach (AssetRecord record in records)
            {
                string expectedName = Path.GetFileName(record.RootDirectory);
                Require(
                    record.ModelName == expectedName,
                    $"asset record must expose canonical ModelName for {record.Manifest.Id}");
                Require(
                    record.SourceBase ==
                    Path.Combine(record.RootDirectory, "Source", expectedName),
                    $"asset record must keep authored Source base separate for {record.Manifest.Id}");
                Require(
                    record.GeneratedBase ==
                    Path.Combine(record.RootDirectory, "Generated", expectedName),
                    $"asset record must resolve model-local Generated base for {record.Manifest.Id}");
                Require(
                    record.GeneratedVoxPath ==
                    Path.Combine(record.RootDirectory, "Generated", expectedName + ".vox"),
                    $"asset record must resolve generated VOX path for {record.Manifest.Id}");
                Require(
                    record.GeneratedAnimationPath ==
                    Path.Combine(record.RootDirectory, "Generated", expectedName + ".animation.yaml"),
                    $"asset record must resolve generated animation path for {record.Manifest.Id}");
                Require(
                    record.ReferenceDirectory ==
                    Path.Combine(record.RootDirectory, "Reference") &&
                    record.ProofDirectory ==
                    Path.Combine(record.RootDirectory, "Proof"),
                    $"asset record must resolve model-local Reference/Proof for {record.Manifest.Id}");
            }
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
                    Domain = "combat",
                    Role = "actor",
                    Morphologies = new() { "humanoid" },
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
            "incompatible with");
    }

    private static void TestStaticProofContract()
    {
        AssetManifest staticModel =
            Model("model.fixture-static-01", "structure", null, "static");
        Require(
            !StoreEngine.RequiresPoseCompositionProof(
                staticModel,
                storePolicyVersion: 3,
                compositionExists: false),
            "static v5 models must not require pose composition under store policy v3");
        Require(
            !StoreEngine.RequiresPoseCompositionProof(
                staticModel,
                storePolicyVersion: 3,
                compositionExists: true),
            "stale pose-composition files must not become proof authority for static v5 models");

        AssetManifest animatedModel =
            Model("model.fixture-animated-01", "creature", null, "grounded");
        animatedModel.PoseProfile = "model.fixture";
        Require(
            StoreEngine.RequiresPoseCompositionProof(
                animatedModel,
                storePolicyVersion: 3,
                compositionExists: false),
            "pose-authored v5 models must require pose composition under store policy v3");
    }

    private static void TestGeneralModelPoseProfiles(
        string repositoryRoot)
    {
        PoseProfilePolicy policy =
            PoseProfilePolicy.Load(repositoryRoot);
        (string Id, string[] Required)[] cases =
        {
            (
                "model.humanoid-combat",
                new[]
                {
                    "Idle",
                    "WalkForward",
                    "Commit",
                    "Recoil",
                    "Collapse"
                }),
            (
                "model.humanoid-civilian",
                new[]
                {
                    "Idle",
                    "WalkForward"
                }),
            (
                "model.creature-grounded-combat",
                new[]
                {
                    "Idle",
                    "WalkForward",
                    "Commit",
                    "Recoil",
                    "Collapse"
                }),
            (
                "model.creature-flying-combat",
                new[]
                {
                    "Idle",
                    "Fly",
                    "Commit",
                    "Recoil",
                    "Collapse"
                }),
            (
                "model.creature-floating-combat",
                new[]
                {
                    "Idle",
                    "Glide",
                    "Commit",
                    "Recoil",
                    "Fade"
                }),
            (
                "model.creature-grounded-ambient",
                new[]
                {
                    "Idle",
                    "WalkForward"
                }),
            (
                "model.creature-flying-ambient",
                new[]
                {
                    "Idle",
                    "Fly"
                })
        };

        foreach ((string id, string[] required) in cases)
        {
            Require(
                policy.Profiles.TryGetValue(
                    id,
                    out PoseProfileDefinition? profile) &&
                profile.Kind == "model" &&
                profile.Forms.Count == 0 &&
                profile.Optional.Count == 0 &&
                profile.Required.SequenceEqual(
                    required,
                    StringComparer.Ordinal),
                $"general-model pose profile '{id}' must expose only its meaningful required families");
            if (profile == null)
                throw new InvalidOperationException(
                    $"Missing expected pose profile '{id}'.");

            string morphology = profile.Morphologies.Single();
            AssetManifest model = Model(
                "model.profile-" +
                id.Substring("model.".Length),
                morphology,
                null,
                "fixture");
            model.Classification!.Domain = profile.Domain;
            model.Classification.Role = profile.Role;
            model.Classification.Morphology = morphology;
            model.PoseProfile = id;
            Require(
                ReferenceEquals(
                    policy.Resolve(model),
                    profile),
                $"general-model pose profile '{id}' must resolve for a form-neutral model");
        }

        AssetManifest authorityModel = Model(
            "model.profile-authority",
            "humanoid",
            null,
            "fixture");
        authorityModel.PoseProfile =
            "model.humanoid-combat";
        string authorityBefore =
            policy.AuthoritySha256(
                authorityModel);
        policy.Profiles["model.unrelated-profile"] =
            new PoseProfileDefinition
            {
                Kind = "model",
                Required = new List<string>
                {
                    "Idle"
                },
                Brief = "Unrelated profile for authority isolation proof."
            };
        Require(
            policy.AuthoritySha256(
                authorityModel) ==
            authorityBefore,
            "selected-profile authority must ignore unrelated profile additions");
        policy.Families["Idle"].Loop = false;
        Require(
            policy.AuthoritySha256(
                authorityModel) !=
            authorityBefore,
            "selected-profile authority must change when an applicable family loop rule changes");

        AssetManifest staticStructure = Model(
            "model.static-structure",
            "structure",
            "building",
            "static");
        Require(
            !ModelFoundation.IsPoseAuthored(
                staticStructure),
            "static general models must remain animation-free when poseProfile is omitted");
    }

    private static void TestCanonicalGeneralRoot()
    {
        var palette = new PaletteSpec
        {
            Version = 1,
            Colors = new Dictionary<string, string>
            {
                ["stone"] = "#778899"
            }
        };

        VoxelCompilation Compile(
            string rootName,
            float[] pivot,
            bool multipart)
        {
            var spec = new VoxelSpecDocument
            {
                Name = "GeneralRootFixture",
                VoxelsPerUnit = 8,
                AssemblyOrigin = new AssemblyOriginSpec
                {
                    Part = rootName
                },
                Parts = new()
                {
                    new PartSpec
                    {
                        Part = rootName,
                        Pivot = pivot,
                        Voxels = new()
                        {
                            new PrimitiveSpec
                            {
                                Box = new BoxSpec
                                {
                                    Min = new[] { 0, 0, 0 },
                                    Size = new[] { 4, 2, 8 },
                                    Color = "stone"
                                }
                            }
                        }
                    }
                }
            };
            if (multipart)
            {
                spec.Parts.Add(
                    new PartSpec
                    {
                        Part = "Door",
                        Parent = rootName,
                        Pivot = new float[] { 1, 1, 0 },
                        Transform = new TransformSpec
                        {
                            Translate = new[] { 1, 0, 2 }
                        },
                        Voxels = new()
                        {
                            new PrimitiveSpec
                            {
                                Box = new BoxSpec
                                {
                                    Min = new[] { 0, 0, 0 },
                                    Size = new[] { 2, 2, 4 },
                                    Color = "stone"
                                }
                            }
                        }
                    });
            }
            return VoxelSpecCompiler.Compile(spec, palette);
        }

        VoxelCompilation CompileSplitVisualEnvelope(float rootPivotY)
        {
            var spec = new VoxelSpecDocument
            {
                Name = "SplitVisualEnvelopeFixture",
                VoxelsPerUnit = 8,
                AssemblyOrigin = new AssemblyOriginSpec { Part = "Body" },
                Parts = new()
                {
                    new PartSpec
                    {
                        Part = "Body",
                        Pivot = new float[] { 2, rootPivotY, 0 },
                        Voxels = new()
                        {
                            new PrimitiveSpec
                            {
                                Box = new BoxSpec
                                {
                                    Min = new[] { 0, 0, 0 },
                                    Size = new[] { 4, 1, 8 },
                                    Color = "stone"
                                }
                            }
                        }
                    },
                    new PartSpec
                    {
                        Part = "Hand.Right",
                        Parent = "Body",
                        Pivot = new float[] { 2, 1, 0 },
                        Voxels = new()
                        {
                            new PrimitiveSpec
                            {
                                Box = new BoxSpec
                                {
                                    Min = new[] { 0, 0, 0 },
                                    Size = new[] { 4, 2, 1 },
                                    Color = "stone"
                                }
                            }
                        }
                    }
                }
            };
            return VoxelSpecCompiler.Compile(spec, palette);
        }

        ModelFoundation.ValidateGeneralRoot(
            Model("model.root-fixture-01", "prop", null),
            Compile(
                "Body",
                new float[] { 2, 1, 0 },
                multipart: false));
        ModelFoundation.ValidateGeneralRoot(
            Model("model.multipart-root-fixture-01", "prop", null),
            Compile(
                "Base",
                new float[] { 2, 1, 0 },
                multipart: true));
        ModelFoundation.ValidateGeneralRoot(
            Model("model.split-root-fixture-01", "humanoid", null),
            CompileSplitVisualEnvelope(rootPivotY: 1f));

        ExpectInvalid(
            () => ModelFoundation.ValidateGeneralRoot(
                Model("model.bad-pivot-fixture-01", "prop", null),
                Compile(
                    "Body",
                    new float[] { 0, 0, 0 },
                    multipart: false)),
            "canonical bottom-center");
        ExpectInvalid(
            () => ModelFoundation.ValidateGeneralRoot(
                Model("model.bad-split-pivot-fixture-01", "humanoid", null),
                CompileSplitVisualEnvelope(rootPivotY: 0.5f)),
            "canonical bottom-center");
        ExpectInvalid(
            () => ModelFoundation.ValidateGeneralRoot(
                Model("model.bad-root-name-fixture-01", "prop", null),
                Compile(
                    "Base",
                    new float[] { 2, 1, 0 },
                    multipart: false)),
            "canonical root part name 'Body'");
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
            StoreEngine.PlanNext(
                records,
                health,
                gaps,
                storePolicy,
                collection.Id);
        MaintenanceJob? second =
            StoreEngine.PlanNext(
                records,
                health,
                gaps,
                storePolicy,
                collection.Id);
        Require(
            first != null &&
            second == first &&
            first.Kind == "coverage-gap" &&
            first.Target == "city.structure" &&
            first.TargetCollection == collection.Id &&
            first.RequirementId == "city.structure" &&
            first.Selector != null &&
            string.IsNullOrWhiteSpace(first.Selector.Domain) &&
            string.IsNullOrWhiteSpace(first.Selector.Role) &&
            first.Selector.Morphology == "structure" &&
            first.Selector.TraitsAll.SequenceEqual(
                new[] { "static" },
                StringComparer.Ordinal) &&
            first.MatchedCount == 2 &&
            first.Minimum == 3 &&
            first.Deficit == 1 &&
            first.WorkflowState == null &&
            first.Reason.Contains("deficit 1", StringComparison.Ordinal),
            "quantitative coverage must preserve one deterministic coverage gap without inventing creative identity");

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

    private static void TestLegacyStyleV4DigestPreservation(
        string repositoryRoot)
    {
        var engine = new StoreEngine(repositoryRoot);
        IReadOnlyList<AssetRecord> assets =
            engine.DiscoverAssets();
        AssetRecord holder = assets.Single(
            asset => asset.Manifest.Id ==
                     "model.skeleton-grunt-01");
        AssetRecord item = assets.Single(
            asset => asset.Manifest.Id ==
                     "model.sword-02");

        ReferenceStyleAuthority holderSource =
            engine.ResolveReferenceStyle(
                "low-resolution-voxel.v1",
                holder.Manifest);
        ReferenceStyleAuthority holderTarget =
            engine.ResolveReferenceStyle(
                "low-resolution-voxel.v1",
                holder.Manifest,
                targetAuthority: true);
        ReferenceStyleAuthority itemSource =
            engine.ResolveReferenceStyle(
                "low-resolution-voxel.v1",
                item.Manifest);
        ReferenceStyleAuthority itemTarget =
            engine.ResolveReferenceStyle(
                "low-resolution-voxel.v1",
                item.Manifest,
                targetAuthority: true);

        Require(
            holderSource.Kind == "combat.dungeon.v1" &&
            holderTarget.Kind == "combat.dungeon.v1" &&
            itemSource.Kind == "combat.dungeon.v1" &&
            itemTarget.Kind == "combat.dungeon.v1",
            "migrated holder/item style authority must resolve the combat profile");

        string[] HolderSourceFiles() =>
            holderSource.KindReferencePaths
                .Select(Path.GetFileName)
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToArray()!;
        string[] HolderTargetFiles() =>
            holderTarget.KindReferencePaths
                .Select(Path.GetFileName)
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToArray()!;
        string[] ItemSourceFiles() =>
            itemSource.KindReferencePaths
                .Select(Path.GetFileName)
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToArray()!;

        Require(
            HolderSourceFiles().SequenceEqual(
                new[]
                {
                    "reference-01.png",
                    "reference-02.png",
                    "reference-03.png"
                },
                StringComparer.Ordinal),
            "migrated rigid holder must preserve its concrete source style references");
        Require(
            HolderTargetFiles().SequenceEqual(
                new[]
                {
                    "reference-01.png",
                    "reference-03.png"
                },
                StringComparer.Ordinal) &&
            holderTarget.CommonReferencePaths
                .Select(Path.GetFileName)
                .SequenceEqual(
                    new[] { "reference-02.png" },
                    StringComparer.Ordinal),
            "migrated rigid holder must preserve its concrete target style references");
        Require(
            ItemSourceFiles().SequenceEqual(
                new[]
                {
                    "equipment-bow-source.png",
                    "equipment-general-reference.png"
                },
                StringComparer.Ordinal) &&
            itemTarget.KindReferencePaths
                .Select(Path.GetFileName)
                .OrderBy(x => x, StringComparer.Ordinal)
                .SequenceEqual(
                    new[]
                    {
                        "equipment-bow-source.png",
                        "equipment-general-reference.png"
                    },
                    StringComparer.Ordinal),
            "migrated handheld item must preserve its concrete style reference set");
    }

    private static void TestGeneralModelStyleScopes(
        string repositoryRoot)
    {
        var engine = new StoreEngine(repositoryRoot);
        (string Domain, string Role, string Morphology, string File, string Trait)[] cases =
        {
            (
                "city",
                "citizen",
                "humanoid",
                "model-humanoid-reference.png",
                "readable articulated humanoid massing"),
            (
                "city",
                "ambient",
                "creature",
                "model-creature-reference.png",
                "strong creature silhouette through body and limb massing"),
            (
                "city",
                "building",
                "structure",
                "model-structure-reference.png",
                "modular architectural massing with readable openings and supports"),
            (
                "city",
                "object",
                "prop",
                "model-prop-reference.png",
                "compact single-purpose object construction")
        };

        foreach ((string domain, string role, string morphology, string file, string trait) in cases)
        {
            AssetManifest model = Model(
                "model.style-" + morphology,
                morphology,
                null,
                "fixture");
            model.Classification!.Domain = domain;
            model.Classification.Role = role;
            model.Style.Family =
                "low-resolution-voxel.v1";
            model.Style.Profile =
                "city.simulation.v1";

            ReferenceStyleAuthority source =
                engine.ResolveReferenceStyle(
                    "low-resolution-voxel.v1",
                    model);
            ReferenceStyleAuthority target =
                engine.ResolveReferenceStyle(
                    "low-resolution-voxel.v1",
                    model,
                    targetAuthority: true);

            Require(
                source.KindReferencePaths.Count == 1 &&
                source.KindReferencePaths[0].EndsWith(
                    file,
                    StringComparison.OrdinalIgnoreCase) &&
                source.Traits.Contains(
                    trait,
                    StringComparer.Ordinal),
                $"model style source scope must resolve {morphology} board/traits");
            Require(
                target.CommonReferencePaths.Count == 1 &&
                target.KindReferencePaths.Count == 1 &&
                target.KindReferencePaths[0].EndsWith(
                    file,
                    StringComparison.OrdinalIgnoreCase),
                $"model style target scope must resolve common plus {morphology} board");
        }
    }

    private static void TestInactiveTargetCollectionPlanning(
        string repositoryRoot)
    {
        string temp = NewTemp("target-collection");
        try
        {
            Directory.CreateDirectory(
                Path.Combine(temp, "Store"));
            Directory.CreateDirectory(
                Path.Combine(temp, "Collections"));
            Directory.CreateDirectory(
                Path.Combine(temp, "toolchain"));
            File.Copy(
                Path.Combine(
                    repositoryRoot,
                    "Store",
                    "pose-profiles.yaml"),
                Path.Combine(
                    temp,
                    "Store",
                    "pose-profiles.yaml"));
            File.Copy(
                Path.Combine(
                    repositoryRoot,
                    "toolchain",
                    "hero-voxel.lock.yaml"),
                Path.Combine(
                    temp,
                    "toolchain",
                    "hero-voxel.lock.yaml"));
            string policyPath =
                Path.Combine(temp, "Store", "policy.yaml");
            File.WriteAllText(
                policyPath,
                """
                version: 3
                name: fixture-store
                collection: selected.v1
                defaultStyle: fixture-style.v1
                allowOptionalExpansion: false
                budget:
                  maxVoxelsPerAsset: 65536
                  maxPartsPerAsset: 16
                """);
            File.WriteAllText(
                Path.Combine(
                    temp,
                    "Collections",
                    "selected.v1.yaml"),
                """
                version: 1
                id: selected.v1
                requirements:
                  - id: selected.avatar
                    kind: avatar
                    required: true
                """);
            File.WriteAllText(
                Path.Combine(
                    temp,
                    "Collections",
                    "target.v1.yaml"),
                """
                version: 2
                id: target.v1
                requirements:
                  - id: target.model.humanoid
                    selector:
                      kind: model
                      morphology: humanoid
                    minimum: 3
                    required: true
                """);

            string before = File.ReadAllText(policyPath);
            var engine = new StoreEngine(
                temp,
                Path.Combine(
                    repositoryRoot,
                    "Dependencies",
                    "hero-studio"));
            StoreSnapshot target =
                engine.ScanForCollection("target.v1");
            string after = File.ReadAllText(policyPath);

            Require(
                target.Collection == "target.v1" &&
                target.Coverage.Single().Deficit == 3 &&
                target.NextJob?.Kind == "coverage-gap" &&
                target.NextJob.Target == "target.model.humanoid" &&
                target.NextJob.TargetCollection == "target.v1" &&
                target.NextJob.RequirementId == "target.model.humanoid" &&
                target.NextJob.Selector?.Kind == "model" &&
                target.NextJob.Selector.Morphology == "humanoid" &&
                target.NextJob.MatchedCount == 0 &&
                target.NextJob.Minimum == 3 &&
                target.NextJob.Deficit == 3,
                "inactive target planning must use target Collection coverage");
            Require(
                string.Equals(before, after, StringComparison.Ordinal),
                "inactive target planning must not mutate selected policy");

            try
            {
                engine.ScanForCollection("missing.v1");
                throw new InvalidOperationException(
                    "Unknown target Collection must fail closed.");
            }
            catch (FileNotFoundException)
            {
            }
        }
        finally
        {
            Directory.Delete(temp, recursive: true);
        }
    }

    private static void TestDungeonCityTargetCollection(
        string repositoryRoot)
    {
        StorePolicy selectedPolicy =
            ContractYaml.Load<StorePolicy>(
                Path.Combine(
                    repositoryRoot,
                    "Store",
                    "policy.yaml"));
        Require(
            selectedPolicy.Collection ==
            "combat-foundation.v1",
            "population setup must keep combat-foundation selected");

        var engine =
            new StoreEngine(
                repositoryRoot);
        StoreSnapshot target =
            engine.ScanForCollection(
                "dungeon-city-foundation.v1");
        Dictionary<string, CoverageStatus> coverage =
            target.Coverage.ToDictionary(
                item => item.Id,
                StringComparer.Ordinal);

        Require(
            target.Collection ==
            "dungeon-city-foundation.v1" &&
            coverage.Count == 6,
            "dungeon-city target must expose six disjoint coverage requirements");
        Require(
            coverage["combat.rigid-holder"].MatchedCount == 11 &&
            coverage["combat.rigid-holder"].Deficit == 0 &&
            coverage["combat.equipment"].MatchedCount == 14 &&
            coverage["combat.equipment"].Deficit == 0,
            "migrated 25 assets must fully satisfy purpose-aware holder/equipment requirements");
        Require(
            coverage["model.humanoid"].Minimum == 99 &&
            coverage["model.creature"].Minimum == 72 &&
            coverage["model.structure"].Minimum == 80 &&
            coverage["model.prop"].Minimum == 71,
            "dungeon-city aggregate morphology minimums must include migrated holders without changing deficits");
        CoverageStatus[] generalModelCoverage = coverage
            .Where(pair =>
                pair.Key.StartsWith(
                    "model.",
                    StringComparison.Ordinal))
            .Select(pair => pair.Value)
            .ToArray();
        int publishedGeneralModels =
            generalModelCoverage.Sum(item => item.MatchedCount);
        Require(
            generalModelCoverage.Sum(item => item.Minimum) == 322 &&
            generalModelCoverage.Sum(item => item.Deficit) ==
            322 - publishedGeneralModels &&
            coverage["model.humanoid"].Deficit == 32,
            "unified-model target deficits must remain equivalent after legacy identity migration");
        Require(
            target.NextJob?.Kind == "coverage-gap" &&
            target.NextJob.Target ==
            "model.humanoid" &&
            target.NextJob.TargetCollection ==
            "dungeon-city-foundation.v1" &&
            target.NextJob.RequirementId ==
            "model.humanoid" &&
            target.NextJob.Selector?.Kind == "model" &&
            target.NextJob.Selector.Morphology == "humanoid" &&
            target.NextJob.MatchedCount == 67 &&
            target.NextJob.Minimum == 99 &&
            target.NextJob.Deficit == 32,
            "inactive target planning must preserve the first coverage deficit without inventing a model");

        StorePolicy after =
            ContractYaml.Load<StorePolicy>(
                Path.Combine(
                    repositoryRoot,
                    "Store",
                    "policy.yaml"));
        Require(
            after.Collection ==
            "combat-foundation.v1",
            "target scan must not activate dungeon-city collection");
    }

    private static void TestOwnedPartReferences()
    {
        AssetManifest parent =
            Model("model.fixture-owned-part-01", "humanoid", "citizen", "grounded");
        parent.Interfaces = new AssetInterfaces
        {
            Sockets = new()
            {
                new AssetInterface
                {
                    Capability = "Hand",
                    Side = "Right",
                    Frame = "Equip.Hand.Right.0",
                    PartReferences = new()
                    {
                        new AssetPartReference
                        {
                            PartAnchor = "Hand.Right.Anchor",
                            TargetSocket = "Grip.Primary"
                        }
                    }
                }
            }
        };

        VoxelCompilation compilation = OwnedPartFixtureCompilation();
        ModelFoundation.ValidateGeneralManifest(
            parent,
            "fixture/asset.yaml");
        ModelPhysicalInterface resolved =
            ModelFoundation.ResolveInterfaces(parent, compilation).Single();
        ModelOwnedPartReference reference =
            resolved.PartReferences.Single();
        Require(
            resolved.Socket.ParentName == "Body" &&
            reference.RootPartName == "Hand.Right" &&
            reference.PartAnchor == "Hand.Right.Anchor" &&
            reference.TargetSocket == "Grip.Primary",
            "owned part references must resolve structurally from Body socket to direct child-part anchor");

        AssetInterfaceProjection projection =
            StoreEngine.ProjectInterface(resolved);
        AssetPartReferenceProjection projectedReference =
            projection.PartReferences!.Single();
        Require(
            projection.Capability == "Hand" &&
            projection.Side == "Right" &&
            projection.Frame == "Equip.Hand.Right.0" &&
            projectedReference.RootPartName == "Hand.Right" &&
            projectedReference.PartAnchor == "Hand.Right.Anchor" &&
            projectedReference.TargetSocket == "Grip.Primary",
            "health/catalog interface projection must carry Tool-resolved owned-part identities");

        parent.Interfaces!.Sockets[0].PartReferences.Clear();
        ModelPhysicalInterface ordinary =
            ModelFoundation.ResolveInterfaces(parent, compilation).Single();
        AssetInterfaceProjection ordinaryProjection =
            StoreEngine.ProjectInterface(ordinary);
        Require(
            ordinaryProjection.PartReferences is { Count: 0 },
            "ordinary sockets must project an explicit empty owned-part reference set");
        parent.Interfaces.Sockets[0].PartReferences.Add(
            new AssetPartReference
            {
                PartAnchor = "Hand.Right.Anchor",
                TargetSocket = "Grip.Primary"
            });

        VoxelCompilation childWithGrip =
            ReferenceTargetFixtureCompilation("Mount", "Grip.Primary");
        string baselineReferenceHash =
            StoreEngine.BuildOwnedPartReferenceContractSha256(
                new[] { resolved },
                childWithGrip);
        var changedReference = resolved with
        {
            PartReferences = new[]
            {
                new ModelOwnedPartReference(
                    "Hand.Right",
                    "Hand.Right.Anchor",
                    "Grip.Secondary")
            }
        };
        string changedDeclarationHash =
            StoreEngine.BuildOwnedPartReferenceContractSha256(
                new[] { changedReference },
                ReferenceTargetFixtureCompilation(
                    "Mount",
                    "Grip.Secondary"));
        string changedTargetFrameHash =
            StoreEngine.BuildOwnedPartReferenceContractSha256(
                new[] { resolved },
                MovedReferenceTargetFixtureCompilation());
        Require(
            baselineReferenceHash != changedDeclarationHash &&
            baselineReferenceHash != changedTargetFrameHash,
            "compatibility evidence identity must change for parent reference intent or child target-frame changes");

        Require(
            ModelFoundation.MissingOwnedPartReferenceTargets(
                resolved,
                childWithGrip).Count == 0,
            "exact owned-part target socket must satisfy a capability-compatible pair");

        VoxelCompilation childWithoutGrip =
            ReferenceTargetFixtureCompilation("Mount", "Grip.Primaryish");
        IReadOnlyList<string> missing =
            ModelFoundation.MissingOwnedPartReferenceTargets(
                resolved,
                childWithoutGrip);
        Require(
            missing.SequenceEqual(
                new[] { "Grip.Primary" },
                StringComparer.Ordinal),
            "owned-part target matching must require the exact authored socket without name fallback");

        var previewParent = new AssetHealth
        {
            Id = "model.fixture-parent",
            Kind = "model",
            UnitRef = "voxel-store/model/fixture-parent"
        };
        previewParent.ParentSockets.Add(
            StoreEngine.ProjectInterface(resolved));
        var previewChild = new AssetHealth
        {
            Id = "model.fixture-child",
            Kind = "model",
            UnitRef = "voxel-store/model/fixture-child"
        };
        previewChild.ChildAnchors.Add(
            new AssetInterfaceProjection("Hand", "Any", "Mount"));
        previewChild.SocketFrames.Add("Mount");
        Require(
            StoreEngine.HasCompatiblePreviewInterface(
                previewParent,
                previewChild),
            "missing optional owned-part target sockets must not invalidate ordinary attachment compatibility");
        Require(
            !StoreEngine.HasCompatiblePreviewInterface(
                previewParent,
                previewChild,
                previewChild.SocketFrames.ToHashSet(StringComparer.Ordinal)),
            "bounded preview closure must require exact owned-part target sockets before choosing a presentation peer");

        var multiReferenceSocket = new ModelPhysicalInterface(
            "Hand",
            "Right",
            "Equip.Hand.Right.0",
            true,
            compilation.Sockets.Single(socket =>
                socket.Name == "Equip.Hand.Right.0"),
            new[]
            {
                new ModelOwnedPartReference(
                    "Hand.Right",
                    "Hand.Right.Anchor",
                    "Grip.Primary"),
                new ModelOwnedPartReference(
                    "Hand.Left",
                    "Hand.Left.Anchor",
                    "Grip.Secondary")
            });
        Require(
            ModelFoundation.MissingOwnedPartReferenceTargets(
                multiReferenceSocket,
                ReferenceTargetFixtureCompilation(
                    "Mount",
                    "Grip.Primary",
                    "Grip.Secondary")).Count == 0,
            "multiple owned-part references may target distinct exact child sockets");

        var ordinarySocket = resolved with
        {
            PartReferences = Array.Empty<ModelOwnedPartReference>()
        };
        Require(
            ModelFoundation.MissingOwnedPartReferenceTargets(
                ordinarySocket,
                childWithoutGrip).Count == 0,
            "ordinary zero-reference compatibility pairs must remain unchanged");

        AssetManifest anchorReference =
            Model("model.fixture-anchor-reference-01", "handheld", "sword", "rigid");
        anchorReference.Interfaces = new AssetInterfaces
        {
            Anchors = new()
            {
                new AssetInterface
                {
                    Capability = "Hand",
                    Side = "Any",
                    Frame = "Mount",
                    PartReferences = new()
                    {
                        new AssetPartReference
                        {
                            PartAnchor = "Hand.Right.Anchor",
                            TargetSocket = "Grip.Primary"
                        }
                    }
                }
            }
        };
        ExpectInvalid(
            () => ModelFoundation.ValidateGeneralManifest(
                anchorReference,
                "fixture/asset.yaml"),
            "cannot declare partReferences");

        parent.Interfaces!.Sockets[0].PartReferences =
            new()
            {
                new AssetPartReference
                {
                    PartAnchor = "Hand.Right.Anchor",
                    TargetSocket = string.Empty
                }
            };
        ExpectInvalid(
            () => ModelFoundation.ValidateGeneralManifest(
                parent,
                "fixture/asset.yaml"),
            "require partAnchor and targetSocket");

        parent.Interfaces.Sockets[0].PartReferences =
            new()
            {
                new AssetPartReference
                {
                    PartAnchor = "Hand.Right.Anchor",
                    TargetSocket = "Grip.Primary"
                },
                new AssetPartReference
                {
                    PartAnchor = "Hand.Right.Anchor",
                    TargetSocket = "Grip.Secondary"
                }
            };
        ExpectInvalid(
            () => ModelFoundation.ValidateGeneralManifest(
                parent,
                "fixture/asset.yaml"),
            "duplicate partAnchor");

        parent.Interfaces.Sockets[0].PartReferences =
            new()
            {
                new AssetPartReference
                {
                    PartAnchor = "Hand.Right.Anchor",
                    TargetSocket = "Grip.Primary"
                }
            };
        parent.Interfaces.Sockets[0].Frame = "Cycle.Right";
        ExpectInvalid(
            () => ModelFoundation.ResolveInterfaces(
                parent,
                compilation),
            "must be parented directly to Body");

        parent.Interfaces.Sockets[0].Frame = "Equip.Hand.Right.0";
        parent.Interfaces.Sockets[0].PartReferences[0].PartAnchor =
            "Body.Anchor";
        ExpectInvalid(
            () => ModelFoundation.ResolveInterfaces(
                parent,
                compilation),
            "non-root owned part");

        parent.Interfaces.Sockets[0].PartReferences =
            new()
            {
                new AssetPartReference
                {
                    PartAnchor = "Hand.Right.Anchor",
                    TargetSocket = "Grip.Primary"
                },
                new AssetPartReference
                {
                    PartAnchor = "Hand.Right.Anchor.Secondary",
                    TargetSocket = "Grip.Secondary"
                }
            };
        ExpectInvalid(
            () => ModelFoundation.ResolveInterfaces(
                parent,
                compilation),
            "references owned part 'Hand.Right' more than once");

        parent.Interfaces.Sockets[0].PartReferences =
            new()
            {
                new AssetPartReference
                {
                    PartAnchor = "Missing.Anchor",
                    TargetSocket = "Grip.Primary"
                }
            };
        ExpectInvalid(
            () => ModelFoundation.ResolveInterfaces(
                parent,
                compilation),
            "does not expose that socket");

        Console.WriteLine(
            "PASS: owned-part references require Body parent sockets and direct non-root authored anchors");
    }

    private static VoxelCompilation OwnedPartFixtureCompilation() =>
        new(
            "OwnedPartFixture",
            8,
            Array.Empty<PaletteEntry>(),
            new[]
            {
                new CompiledPart(
                    "Body",
                    null,
                    "opaque",
                    new CompiledTransform(default),
                    new Float3(0.5f, 0.5f, 0f),
                    new Int3(1, 1, 1),
                    new[] { new VoxelCell(0, 0, 0, 1) }),
                new CompiledPart(
                    "Hand.Right",
                    "Body",
                    "opaque",
                    new CompiledTransform(new Int3(1, 0, 0)),
                    new Float3(0.5f, 0.5f, 0f),
                    new Int3(1, 1, 1),
                    new[] { new VoxelCell(0, 0, 0, 1) })
            },
            new[]
            {
                new CompiledSocket(
                    "Equip.Hand.Right.0",
                    "Body",
                    new CompiledTransform(new Int3(1, 0, 0))),
                new CompiledSocket(
                    "Cycle.Right",
                    "Hand.Right",
                    new CompiledTransform(default)),
                new CompiledSocket(
                    "Body.Anchor",
                    "Body",
                    new CompiledTransform(default)),
                new CompiledSocket(
                    "Hand.Right.Anchor",
                    "Hand.Right",
                    new CompiledTransform(default)),
                new CompiledSocket(
                    "Hand.Right.Anchor.Secondary",
                    "Hand.Right",
                    new CompiledTransform(new Int3(0, 1, 0)))
            },
            Array.Empty<CompiledAnimationClip>())
        {
            AssemblyOrigin = new CompiledAssemblyOrigin("Body")
        };

    private static VoxelCompilation ReferenceTargetFixtureCompilation(
        params string[] socketNames) =>
        new(
            "ReferenceTargetFixture",
            8,
            Array.Empty<PaletteEntry>(),
            new[]
            {
                new CompiledPart(
                    "Body",
                    null,
                    "opaque",
                    new CompiledTransform(default),
                    new Float3(0.5f, 0.5f, 0f),
                    new Int3(1, 1, 1),
                    new[] { new VoxelCell(0, 0, 0, 1) })
            },
            socketNames
                .Select(name =>
                    new CompiledSocket(
                        name,
                        "Body",
                        new CompiledTransform(default)))
                .ToArray(),
            Array.Empty<CompiledAnimationClip>())
        {
            AssemblyOrigin = new CompiledAssemblyOrigin("Body")
        };

    private static VoxelCompilation MovedReferenceTargetFixtureCompilation() =>
        new(
            "MovedReferenceTargetFixture",
            8,
            Array.Empty<PaletteEntry>(),
            new[]
            {
                new CompiledPart(
                    "Body",
                    null,
                    "opaque",
                    new CompiledTransform(default),
                    new Float3(0.5f, 0.5f, 0f),
                    new Int3(1, 1, 1),
                    new[] { new VoxelCell(0, 0, 0, 1) })
            },
            new[]
            {
                new CompiledSocket(
                    "Mount",
                    "Body",
                    new CompiledTransform(default)),
                new CompiledSocket(
                    "Grip.Primary",
                    "Body",
                    new CompiledTransform(new Int3(1, 0, 0)))
            },
            Array.Empty<CompiledAnimationClip>())
        {
            AssemblyOrigin = new CompiledAssemblyOrigin("Body")
        };

    private static void TestGenericInterfaces(string repositoryRoot)
    {
        var engine = new StoreEngine(repositoryRoot);
        IReadOnlyList<AssetRecord> assets = engine.DiscoverAssets();
        AssetRecord avatar =
            assets.Single(asset => asset.Manifest.Id == "model.skeleton-grunt-01");
        AssetRecord sword =
            assets.Single(asset => asset.Manifest.Id == "model.sword-02");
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
            Model("model.fixture-child-01", "item", "sword", "rigid");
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
        params string[] traits)
    {
        (string domain, string role, string profile) = morphology switch
        {
            "humanoid" => ("combat", "actor", "combat.dungeon.v1"),
            "creature" => ("combat", "actor", "combat.dungeon.v1"),
            "structure" => ("city", "building", "city.simulation.v1"),
            "prop" => ("city", "object", "city.simulation.v1"),
            "item" => ("combat", "equipment", "combat.dungeon.v1"),
            _ => ("shared", "fixture", "fixture.v1")
        };
        return new AssetManifest
        {
            Version = 5,
            Id = id,
            Kind = "model",
            UnitRef = "voxel-store/model/" + id.Substring("model.".Length),
            Classification = new AssetClassification
            {
                Domain = domain,
                Role = role,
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
            Style = new AssetStyle
            {
                Family = "fixture-style.v1",
                Profile = profile
            }
        };
    }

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
        string repositoryRoot = StoreEngine.FindRoot(null);
        string store = Path.Combine(path, "Store");
        Directory.CreateDirectory(store);
        File.Copy(
            Path.Combine(repositoryRoot, "Store", "model-purpose.yaml"),
            Path.Combine(store, "model-purpose.yaml"));
        File.Copy(
            Path.Combine(repositoryRoot, "Store", "interface-profiles.yaml"),
            Path.Combine(store, "interface-profiles.yaml"));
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
