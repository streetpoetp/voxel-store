using VoxelStore.Tool;

internal static class FocusedMaintenanceTests
{
    internal static void Run(
        string repositoryRoot)
    {
        var engine =
            new StoreEngine(repositoryRoot);
        int total =
            engine.DiscoverAssets().Count;
        AssetStatusSnapshot status =
            engine.AssetStatus(
                "equipment.sword-02");

        Require(
            status.Asset.Id ==
            "equipment.sword-02",
            "focused status must return the requested asset");
        Require(
            status.Asset.Published,
            "focused status must preserve canonical publication health");
        Require(
            status.EvaluatedAssetIds.Contains(
                "equipment.sword-02",
                StringComparer.Ordinal),
            "focused status must report its evaluated target");
        Require(
            status.EvaluatedAssetIds.Count <
            total,
            "focused status must not evaluate health gates for every asset");
        Require(
            status.Compatibility.All(row =>
                row.Avatar ==
                    "equipment.sword-02" ||
                row.Equipment ==
                    "equipment.sword-02"),
            "focused compatibility must contain only relationships involving the target");
        Require(
            status.CoverageRequirementIds.Contains(
                "foundation.equipment.sword",
                StringComparer.Ordinal),
            "focused status must report target contribution to the evaluated Collection");
        Require(
            status.SelectedCollection ==
                "combat-foundation.v1" &&
            status.EvaluatedCollection ==
                "combat-foundation.v1",
            "focused status must report selected/evaluated Collection explicitly");

        Console.WriteLine(
            $"PASS: focused asset status evaluated {status.EvaluatedAssetIds.Count}/{total} assets with only direct compatibility");
    }

    private static void Require(
        bool condition,
        string message)
    {
        if (!condition)
            throw new InvalidOperationException(
                message);
    }
}
