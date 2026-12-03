using VoxelStore.Tool;

internal static class CollectionPurposeSelectorTests
{
    internal static void Run()
    {
        AssetManifest cityBuilding = Model(
            "model.city-building-01",
            "city",
            "building",
            "structure",
            null,
            "static",
            "civic");
        AssetManifest combatStructure = Model(
            "model.combat-arch-01",
            "combat",
            "environment",
            "structure",
            null,
            "static");
        AssetManifest cityCitizen = Model(
            "model.city-citizen-01",
            "city",
            "citizen",
            "humanoid",
            null,
            "civilian");

        var exact = new ModelSelector
        {
            Kind = "model",
            Domain = "city",
            Role = "building",
            Morphology = "structure",
            TraitsAll = new() { "static" }
        };
        Require(
            ModelFoundation.Matches(exact, cityBuilding) &&
            !ModelFoundation.Matches(exact, combatStructure) &&
            !ModelFoundation.Matches(exact, cityCitizen),
            "domain/role/morphology/traits selectors must match conjunctively");

        var morphologyOnly = new ModelSelector
        {
            Morphology = "structure",
            TraitsAll = new() { "static" }
        };
        Require(
            ModelFoundation.Matches(morphologyOnly, cityBuilding) &&
            ModelFoundation.Matches(morphologyOnly, combatStructure),
            "omitting domain/role must leave those dimensions unconstrained");

        var collection = new CollectionManifest
        {
            Version = 2,
            Id = "purpose-selector-fixture.v1",
            Requirements = new()
            {
                new CoverageRequirement
                {
                    Id = "city.building",
                    Selector = exact,
                    Minimum = 2,
                    Required = true
                },
                new CoverageRequirement
                {
                    Id = "all.structure",
                    Selector = morphologyOnly,
                    Minimum = 2,
                    Required = true
                }
            }
        };
        StoreEngine.ValidateCollection(collection);
        AssetManifest[] manifests =
            { cityBuilding, combatStructure, cityCitizen };
        AssetRecord[] records =
            manifests.Select(Record).ToArray();
        Dictionary<string, AssetHealth> health =
            manifests.ToDictionary(
                x => x.Id,
                x => new AssetHealth
                {
                    Id = x.Id,
                    Kind = x.Kind,
                    UnitRef = x.UnitRef,
                    Domain = x.Classification!.Domain,
                    Role = x.Classification.Role,
                    Morphology = x.Classification.Morphology,
                    Published = true,
                    BasePublished = true
                },
                StringComparer.Ordinal);

        List<CoverageStatus> coverage =
            StoreEngine.EvaluateCoverage(collection, records, health);
        CoverageStatus city = coverage.Single(x => x.Id == "city.building");
        CoverageStatus all = coverage.Single(x => x.Id == "all.structure");
        Require(
            city.MatchedCount == 1 &&
            city.Minimum == 2 &&
            city.Deficit == 1 &&
            city.MatchedIds.SequenceEqual(
                new[] { cityBuilding.Id },
                StringComparer.Ordinal),
            "purpose-aware coverage must count only every-discriminator matches");
        Require(
            all.MatchedCount == 2 &&
            all.Deficit == 0 &&
            all.MatchedIds.SequenceEqual(
                new[] { combatStructure.Id, cityBuilding.Id }
                    .OrderBy(x => x, StringComparer.Ordinal),
                StringComparer.Ordinal),
            "selector without domain/role must preserve aggregate morphology coverage");

        Console.WriteLine(
            "PASS: Collection domain/role selectors are conjunctive and optional");
    }

    private static AssetManifest Model(
        string id,
        string domain,
        string role,
        string morphology,
        string? form,
        params string[] traits) =>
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
                Family = "low-resolution-voxel.v1",
                Profile = domain == "city"
                    ? "city.simulation.v1"
                    : "combat.dungeon.v1"
            }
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

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
