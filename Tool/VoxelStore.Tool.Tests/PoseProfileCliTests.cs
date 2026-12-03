using System.Diagnostics;
using System.Text.Json;
using VoxelStore.Tool;

internal static class PoseProfileCliTests
{
    internal static void Run(string repositoryRoot)
    {
        string before = GitStatus(repositoryRoot);

        var reuse = RunCli(
            repositoryRoot,
            "pose-profile-resolution",
            "--domain", "combat",
            "--role", "actor",
            "--morphology", "humanoid",
            "--required", "Idle,WalkForward,Commit,Recoil,Collapse",
            "--decision", "reuse",
            "--profile", "model.humanoid-combat");
        Require(reuse.ExitCode == 0, reuse.StdErr);
        PoseProfileResolution reuseResult =
            JsonSerializer.Deserialize<PoseProfileResolution>(reuse.StdOut)
            ?? throw new InvalidOperationException(
                "pose-profile-resolution reuse returned no JSON");
        Require(reuseResult.Outcome == "reuse" &&
                reuseResult.SelectedProfile == "model.humanoid-combat" &&
                reuseResult.SourceReady,
            "v5 pose CLI must resolve explicit model-profile reuse");

        var createDecision = RunCli(
            repositoryRoot,
            "pose-profile-resolution",
            "--domain", "combat",
            "--role", "actor",
            "--morphology", "humanoid",
            "--required", "Idle,Commit,Recoil,Collapse",
            "--proposed", "model.crawling",
            "--decision", "create-profile");
        Require(createDecision.ExitCode == 0, createDecision.StdErr);
        PoseProfileResolution createResult =
            JsonSerializer.Deserialize<PoseProfileResolution>(
                createDecision.StdOut)
            ?? throw new InvalidOperationException(
                "pose-profile-resolution create-profile returned no JSON");
        Require(createResult.Outcome == "create-profile" &&
                createResult.ProposedProfile == "model.crawling" &&
                !createResult.SourceReady,
            "v5 pose CLI must preserve explicit create-profile decision");

        var incomplete = RunCli(
            repositoryRoot,
            "pose-profile-resolution",
            "--role", "actor",
            "--morphology", "humanoid",
            "--required", "Idle,WalkForward,Commit,Recoil,Collapse");
        Require(incomplete.ExitCode == 2, incomplete.StdErr);
        PoseProfileResolution incompleteResult =
            JsonSerializer.Deserialize<PoseProfileResolution>(
                incomplete.StdOut)
            ?? throw new InvalidOperationException(
                "pose-profile-resolution incomplete returned no JSON");
        Require(incompleteResult.MissingIntent.Contains("domain") &&
                !incompleteResult.MissingIntent.Contains("kind"),
            "active pose CLI must fix kind=model and reject missing v5 purpose");

        var create = RunCli(
            repositoryRoot,
            "pose-profile-create", "model.cli-fixture",
            "--domain", "combat",
            "--role", "actor",
            "--morphologies", "humanoid",
            "--required", "Idle,Cast,Recoil,Collapse",
            "--brief", "CLI model-purpose fixture");
        Require(create.ExitCode == 0, create.StdErr);
        PoseProfileMutationResult createMutation =
            JsonSerializer.Deserialize<PoseProfileMutationResult>(
                create.StdOut)
            ?? throw new InvalidOperationException(
                "pose-profile-create returned no JSON");
        Require(createMutation.WouldChange &&
                !createMutation.Written &&
                createMutation.Profile == "model.cli-fixture",
            "pose-profile-create must accept v5 domain/role/morphology applicability as dry-run");

        var help = RunCli(repositoryRoot, "help");
        Require(help.ExitCode == 0, help.StdErr);
        Require(help.StdOut.Contains(
                    "pose-profile-create <profile-id> --domain <domain> --role <role> --morphologies <morphologies>",
                    StringComparison.Ordinal) &&
                !help.StdOut.Contains(
                    "pose-profile-create requires <profile-id> --kind",
                    StringComparison.Ordinal) &&
                !help.StdOut.Contains(
                    "pose-profile-create <profile-id> --kind",
                    StringComparison.Ordinal),
            "help must advertise v5 purpose fields instead of retired kind routing");

        string after = GitStatus(repositoryRoot);
        Require(before == after,
            "v5 pose CLI dry-runs must not mutate repository state");

        Console.WriteLine(
            "PASS: pose CLI uses v5 model purpose fields and preserves explicit profile decisions");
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
                "Failed to start pose-profile CLI.");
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
