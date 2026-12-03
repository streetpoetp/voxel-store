using VoxelStore.Tool;

internal static class StyleProfileTests
{
    internal static void Run(string repositoryRoot)
    {
        string temp = Path.Combine(
            Path.GetTempPath(),
            "voxel-store-style-profile-" + Guid.NewGuid().ToString("N"));
        try
        {
            string styleRoot = Path.Combine(temp, "Styles", "fixture-style.v1");
            Directory.CreateDirectory(styleRoot);
            CopyReference(repositoryRoot, "reference-02.png", styleRoot, "common.png");
            CopyReference(repositoryRoot, "model-humanoid-reference.png", styleRoot, "combat.png");
            CopyReference(repositoryRoot, "model-structure-reference.png", styleRoot, "city.png");
            File.WriteAllText(
                Path.Combine(styleRoot, "style.yaml"),
                """
                version: 5
                id: fixture-style.v1
                commonReferences:
                  - common.png
                commonTargetReferences:
                  - common.png
                traits:
                  - shared
                scopes:
                  - id: combat-actor
                    profile: combat.dungeon.v1
                    selector:
                      kind: model
                      domain: combat
                      role: actor
                      morphology: humanoid
                    references:
                      - common.png
                      - combat.png
                    targetReferences:
                      - combat.png
                    traits:
                      - combat
                  - id: city-building
                    profile: city.simulation.v1
                    selector:
                      kind: model
                      domain: city
                      role: building
                      morphology: structure
                    references:
                      - city.png
                    targetReferences:
                      - city.png
                    traits:
                      - city
                """);

            var engine = new StoreEngine(temp);
            AssetManifest combat = Model(
                "model.fixture-fighter-01",
                "combat",
                "actor",
                "humanoid",
                "combat.dungeon.v1");
            ReferenceStyleAuthority combatSource =
                engine.ResolveReferenceStyle("fixture-style.v1", combat);
            Require(
                combatSource.Kind == "combat.dungeon.v1",
                "v5 style authority identity must project style.profile");
            Require(
                combatSource.CommonReferencePaths.Count == 1 &&
                combatSource.KindReferencePaths.Count == 1 &&
                combatSource.KindReferencePaths[0].EndsWith(
                    "combat.png",
                    StringComparison.OrdinalIgnoreCase),
                "v5 combat style must resolve common plus matching profile scope with duplicate-path removal");
            Require(
                combatSource.Traits.SequenceEqual(
                    new[] { "shared", "combat" },
                    StringComparer.Ordinal),
                "v5 combat style traits must combine common plus matching profile scope deterministically");

            AssetManifest city = Model(
                "model.fixture-building-01",
                "city",
                "building",
                "structure",
                "city.simulation.v1");
            ReferenceStyleAuthority cityTarget =
                engine.ResolveReferenceStyle(
                    "fixture-style.v1",
                    city,
                    targetAuthority: true);
            Require(
                cityTarget.CommonReferencePaths.Count == 1 &&
                cityTarget.KindReferencePaths.Count == 1 &&
                cityTarget.KindReferencePaths[0].EndsWith(
                    "city.png",
                    StringComparison.OrdinalIgnoreCase),
                "v5 city target authority must resolve common plus matching city profile scope");

            combat.Style.Profile = "city.simulation.v1";
            ExpectInvalid(
                () => engine.ResolveReferenceStyle("fixture-style.v1", combat),
                "no matching selector scope");

            combat.Style.Profile = "core-raid";
            ExpectInvalid(
                () => engine.ResolveReferenceStyle("fixture-style.v1", combat),
                "no matching selector scope");

            combat.Style.Profile = string.Empty;
            ExpectInvalid(
                () => engine.ResolveReferenceStyle("fixture-style.v1", combat),
                "require explicit style profiles");

            Console.WriteLine(
                "PASS: style.profile resolves common + matching scope and rejects incompatible/project profiles");
        }
        finally
        {
            if (Directory.Exists(temp))
                Directory.Delete(temp, recursive: true);
        }
    }

    private static AssetManifest Model(
        string id,
        string domain,
        string role,
        string morphology,
        string profile) =>
        new()
        {
            Version = 5,
            Id = id,
            Kind = "model",
            UnitRef = "voxel-store/model/" + id["model.".Length..],
            Classification = new AssetClassification
            {
                Domain = domain,
                Role = role,
                Morphology = morphology,
                Traits = new()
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

    private static void CopyReference(
        string repositoryRoot,
        string sourceName,
        string destinationRoot,
        string destinationName) =>
        File.Copy(
            Path.Combine(
                repositoryRoot,
                "Styles",
                "low-resolution-voxel.v1",
                sourceName),
            Path.Combine(destinationRoot, destinationName));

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

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
