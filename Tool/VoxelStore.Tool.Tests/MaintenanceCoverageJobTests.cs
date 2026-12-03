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

        Console.WriteLine(
            "PASS: maintenance coverage-gap preserves selector/count provenance without creative identity");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
