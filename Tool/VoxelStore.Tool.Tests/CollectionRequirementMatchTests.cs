using System.Security.Cryptography;
using VoxelStore.Tool;

internal static class CollectionRequirementMatchTests
{
    internal static void Run(string repositoryRoot)
    {
        string catalog = Path.Combine(
            repositoryRoot,
            "Catalog",
            "catalog.generated.json");
        string health = Path.Combine(
            repositoryRoot,
            "Catalog",
            "health.generated.json");
        string? catalogBefore = HashIfExists(catalog);
        string? healthBefore = HashIfExists(health);

        var engine = new StoreEngine(repositoryRoot);

        var humanoid = new ModelIntentRequest
        {
            ModelName = "BoneKnight01",
            Domain = "combat",
            Role = "actor",
            Morphology = "humanoid",
            Traits = new() { "general-model-style" },
            StyleFamily = "low-resolution-voxel.v1",
            StyleProfile = "combat.dungeon.v1",
            Presentation = "pose",
            PoseProfile = "model.humanoid-combat",
            TargetCollection = "dungeon-city-foundation.v1",
            TargetRequirement = "model.humanoid"
        };
        ModelIntentResolution humanoidResult =
            engine.ResolveModelIntent(humanoid);
        Require(humanoidResult.ReadyForProductTarget &&
                humanoidResult.TargetCoverageMatch == true,
            "combat/actor/humanoid intent must contribute to aggregate humanoid requirement");

        ModelIntentResolution structureResult =
            engine.ResolveModelIntent(new ModelIntentRequest
            {
                ModelName = "DungeonGate01",
                Domain = "combat",
                Role = "environment",
                Morphology = "structure",
                StyleFamily = "low-resolution-voxel.v1",
                StyleProfile = "combat.dungeon.v1",
                Presentation = "static",
                TargetCollection = "dungeon-city-foundation.v1",
                TargetRequirement = "model.humanoid"
            });
        Require(structureResult.TargetCoverageMatch == false &&
                !structureResult.ReadyForProductTarget &&
                structureResult.Conflicts.Any(x =>
                    x.Contains(
                        "does not satisfy Collection requirement",
                        StringComparison.Ordinal)),
            "structure intent must fail humanoid requirement before Product Target");

        ModelIntentResolution propResult =
            engine.ResolveModelIntent(new ModelIntentRequest
            {
                ModelName = "DungeonCrate01",
                Domain = "combat",
                Role = "environment",
                Morphology = "prop",
                StyleFamily = "low-resolution-voxel.v1",
                StyleProfile = "combat.dungeon.v1",
                Presentation = "static",
                TargetCollection = "dungeon-city-foundation.v1",
                TargetRequirement = "model.humanoid"
            });
        Require(propResult.TargetCoverageMatch == false &&
                !propResult.ReadyForProductTarget,
            "prop intent must fail humanoid requirement");

        Require(catalogBefore == HashIfExists(catalog) &&
                healthBefore == HashIfExists(health),
            "Collection requirement matching must not mutate derived Catalog/health state");

        Console.WriteLine(
            "PASS: projected Model Intent reuses Collection selector matching without mutating coverage");
    }

    private static string? HashIfExists(string path) =>
        File.Exists(path)
            ? Convert.ToHexString(
                SHA256.HashData(File.ReadAllBytes(path)))
            : null;

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
