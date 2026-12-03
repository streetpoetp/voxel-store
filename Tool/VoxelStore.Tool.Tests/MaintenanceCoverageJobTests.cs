using VoxelStore.Tool;

internal static class MaintenanceCoverageJobTests
{
    internal static void Run(string repositoryRoot)
    {
        var engine = new StoreEngine(repositoryRoot);
        StoreSnapshot snapshot =
            engine.ScanForCollection("dungeon-city-foundation.v1");
        MaintenanceJob job = snapshot.NextJob
            ?? throw new InvalidOperationException(
                "target Collection must expose its outstanding coverage gap");

        Require(job.Priority == "required-coverage" &&
                job.Kind == "coverage-gap" &&
                job.Target == "model.humanoid",
            "generic target deficit must remain a coverage-gap, not a creative design job");
        Require(job.TargetCollection == "dungeon-city-foundation.v1" &&
                job.RequirementId == "model.humanoid",
            "coverage job must preserve Collection and requirement provenance");
        Require(job.Selector?.Kind == "model" &&
                job.Selector.Morphology == "humanoid" &&
                string.IsNullOrWhiteSpace(job.Selector.Domain) &&
                string.IsNullOrWhiteSpace(job.Selector.Role),
            "coverage job must preserve the aggregate selector without inventing purpose fields");
        Require(job.MatchedCount == 67 &&
                job.Minimum == 99 &&
                job.Deficit == 32,
            "coverage job must preserve exact matched/minimum/deficit counts");
        Require(job.WorkflowState == null,
            "coverage gap must not fabricate an asset workflow state");

        MaintenanceJob humanoid =
            engine.PlanForCollectionRequirement(
                "dungeon-city-foundation.v1",
                "model.humanoid")
            ?? throw new InvalidOperationException(
                "humanoid requirement must remain outstanding");
        Require(humanoid.RequirementId == "model.humanoid" &&
                humanoid.MatchedCount == 67 &&
                humanoid.Minimum == 99 &&
                humanoid.Deficit == 32,
            "requirement-scoped humanoid planning must preserve exact coverage");

        MaintenanceJob structure =
            engine.PlanForCollectionRequirement(
                "dungeon-city-foundation.v1",
                "model.structure")
            ?? throw new InvalidOperationException(
                "structure requirement must remain outstanding");
        Require(structure.RequirementId == "model.structure" &&
                structure.Selector?.Morphology == "structure" &&
                structure.MatchedCount == 49 &&
                structure.Minimum == 80 &&
                structure.Deficit == 31,
            "requirement-scoped structure planning must bypass the earlier humanoid gap");

        MaintenanceJob prop =
            engine.PlanForCollectionRequirement(
                "dungeon-city-foundation.v1",
                "model.prop")
            ?? throw new InvalidOperationException(
                "prop requirement must remain outstanding");
        Require(prop.RequirementId == "model.prop" &&
                prop.Selector?.Morphology == "prop" &&
                prop.MatchedCount == 36 &&
                prop.Minimum == 71 &&
                prop.Deficit == 35,
            "requirement-scoped prop planning must preserve exact coverage");

        Require(
            engine.PlanForCollectionRequirement(
                "dungeon-city-foundation.v1",
                "model.creature") == null,
            "satisfied requirement must return no scoped maintenance job");

        ExpectInvalid(
            () => engine.PlanForCollectionRequirement(
                "dungeon-city-foundation.v1",
                "model.unknown"),
            "does not define requirement");

        Console.WriteLine(
            "PASS: maintenance coverage-gap supports exact requirement scope without changing default priority");
    }

    private static void ExpectInvalid(Action action, string contains)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            if (ex.ToString().Contains(
                    contains,
                    StringComparison.OrdinalIgnoreCase))
                return;
            throw new InvalidOperationException(
                $"Expected failure containing '{contains}', got: {ex}",
                ex);
        }

        throw new InvalidOperationException(
            $"Expected failure containing '{contains}', but action succeeded.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
