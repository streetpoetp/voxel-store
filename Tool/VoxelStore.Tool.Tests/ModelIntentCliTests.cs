using System.Diagnostics;
using System.Text.Json;
using VoxelStore.Tool;

internal static class ModelIntentCliTests
{
    internal static void Run(string repositoryRoot)
    {
        string before = GitStatus(repositoryRoot);

        var valid = RunCli(
            repositoryRoot,
            "model-intent", "BoneKnight01",
            "--domain", "combat",
            "--role", "actor",
            "--morphology", "humanoid",
            "--traits", "general-model-style",
            "--style-family", "low-resolution-voxel.v1",
            "--style-profile", "combat.dungeon.v1",
            "--presentation", "pose",
            "--pose-profile", "model.humanoid-combat",
            "--collection", "dungeon-city-foundation.v1",
            "--requirement", "model.humanoid");
        Require(valid.ExitCode == 0, valid.StdErr);
        ModelIntentResolution validResult =
            JsonSerializer.Deserialize<ModelIntentResolution>(valid.StdOut)
            ?? throw new InvalidOperationException(
                "model-intent valid CLI returned no JSON");
        Require(validResult.ReadyForProductTarget &&
                validResult.TargetCoverageMatch == true &&
                validResult.Id == "model.bone-knight-01",
            "valid CLI must resolve Product-Target-ready target-matching intent");

        var incomplete = RunCli(
            repositoryRoot,
            "model-intent", "BoneKnight01",
            "--role", "actor",
            "--morphology", "humanoid",
            "--traits", "general-model-style",
            "--style-family", "low-resolution-voxel.v1",
            "--style-profile", "combat.dungeon.v1",
            "--presentation", "pose",
            "--pose-profile", "model.humanoid-combat");
        Require(incomplete.ExitCode == 2, incomplete.StdErr);
        ModelIntentResolution incompleteResult =
            JsonSerializer.Deserialize<ModelIntentResolution>(incomplete.StdOut)
            ?? throw new InvalidOperationException(
                "model-intent incomplete CLI returned no JSON");
        Require(incompleteResult.MissingIntent.Contains("domain") &&
                !incompleteResult.ReadyForProductTarget,
            "missing domain must be an explicit non-zero CLI result");

        var conflict = RunCli(
            repositoryRoot,
            "model-intent", "BoneKnight01",
            "--domain", "combat",
            "--role", "actor",
            "--morphology", "humanoid",
            "--style-family", "low-resolution-voxel.v1",
            "--style-profile", "combat.dungeon.v1",
            "--presentation", "pose",
            "--pose-profile", "model.humanoid-combat");
        Require(conflict.ExitCode == 2, conflict.StdErr);
        ModelIntentResolution conflictResult =
            JsonSerializer.Deserialize<ModelIntentResolution>(conflict.StdOut)
            ?? throw new InvalidOperationException(
                "model-intent conflict CLI returned no JSON");
        Require(conflictResult.Conflicts.Any(x =>
                    x.Contains(
                        "no matching selector scope",
                        StringComparison.Ordinal)) &&
                !conflictResult.ReadyForProductTarget,
            "style-selector conflict must be an explicit non-zero CLI result");

        string after = GitStatus(repositoryRoot);
        Require(before == after,
            "model-intent CLI must not mutate repository state");

        Console.WriteLine(
            "PASS: model-intent CLI is deterministic, target-aware and non-mutating");
    }

    private static (int ExitCode, string StdOut, string StdErr) RunCli(
        string root,
        params string[] commandArgs)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        start.ArgumentList.Add(typeof(StoreEngine).Assembly.Location);
        foreach (string value in commandArgs)
            start.ArgumentList.Add(value);
        start.ArgumentList.Add("--root");
        start.ArgumentList.Add(root);

        using Process process =
            Process.Start(start)
            ?? throw new InvalidOperationException(
                "Failed to start model-intent CLI.");
        string stdout = process.StandardOutput.ReadToEnd();
        string stderr = process.StandardError.ReadToEnd();
        process.WaitForExit();
        return (process.ExitCode, stdout, stderr);
    }

    private static string GitStatus(string root)
    {
        var start = new ProcessStartInfo("git")
        {
            WorkingDirectory = root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        start.ArgumentList.Add("status");
        start.ArgumentList.Add("--porcelain=v1");
        start.ArgumentList.Add("--untracked-files=all");
        using Process process =
            Process.Start(start)
            ?? throw new InvalidOperationException("Failed to run git status.");
        string stdout = process.StandardOutput.ReadToEnd();
        string stderr = process.StandardError.ReadToEnd();
        process.WaitForExit();
        Require(process.ExitCode == 0, stderr);
        return stdout;
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
