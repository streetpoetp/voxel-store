using System.Text.Json;
using VoxelStore.Tool;

internal static class AnimationTemplateWorkflowIntegrationTests
{
    internal static void Run(string repositoryRoot)
    {
        string temp = Path.Combine(Path.GetTempPath(),
            "voxel-store-template-workflow-" + Guid.NewGuid().ToString("N"));
        try
        {
            CopyDirectory(Path.Combine(repositoryRoot, "Store"), Path.Combine(temp, "Store"));
            CopyDirectory(Path.Combine(repositoryRoot, "Collections"), Path.Combine(temp, "Collections"));
            CopyDirectory(Path.Combine(repositoryRoot, "toolchain"), Path.Combine(temp, "toolchain"));
            CopyDirectory(Path.Combine(repositoryRoot, "Styles"), Path.Combine(temp, "Styles"));
            CopyDirectory(
                Path.Combine(repositoryRoot, "Assets", "Avatars", "SkeletonGrunt01"),
                Path.Combine(temp, "Assets", "Avatars", "SkeletonGrunt01"));

            string policyPath = Path.Combine(temp, "Store", "policy.yaml");
            string policy = File.ReadAllText(policyPath);
            if (policy.StartsWith("version: 2", StringComparison.Ordinal))
                File.WriteAllText(policyPath,
                    policy.Replace("version: 2", "version: 3", StringComparison.Ordinal));
            else if (!policy.StartsWith("version: 3", StringComparison.Ordinal))
                throw new InvalidOperationException("fixture expects Store policy version 2 or 3");

            string providerRoot = new StoreEngine(repositoryRoot).ResolveProvider().Root;
            var engine = new StoreEngine(temp, providerRoot);
            StoreSnapshot baseline = engine.Scan(false, false);
            AssetHealth healthy = baseline.Assets.Single();
            Require(healthy.Published,
                "current template-managed fixture asset must remain publishable under v3");
            string manifestEvidence = Gate(healthy, "manifest").Evidence ?? string.Empty;
            string referenceEvidence = Gate(healthy, "reference").Evidence ?? string.Empty;

            AssetRecord asset = engine.DiscoverAssets().Single();
            byte[] manifestBytes = File.ReadAllBytes(asset.ManifestPath);
            string manifestText = File.ReadAllText(asset.ManifestPath);
            File.WriteAllText(
                asset.ManifestPath,
                manifestText.Replace(
                    "animationProfile: avatar.grounded",
                    "animationProfile:",
                    StringComparison.Ordinal));
            StoreSnapshot profileBlocked = engine.Scan(false, false);
            Require(
                profileBlocked.Assets.Single().FailedGate == "source" &&
                profileBlocked.NextJob?.Target == asset.Manifest.Id &&
                profileBlocked.NextJob.WorkflowState == "profile-resolution" &&
                profileBlocked.NextJob.Reason.Contains(
                    "animationProfile",
                    StringComparison.Ordinal),
                "missing profile authority must remain the same maintenance asset and surface profile-resolution state");
            File.WriteAllBytes(asset.ManifestPath, manifestBytes);

            string provenancePath = AnimationTemplateProvenance.PathFor(asset);
            byte[] provenance = File.ReadAllBytes(provenancePath);

            File.Delete(provenancePath);
            StoreSnapshot missing = engine.Scan(false, false);
            AssetHealth missingHealth = missing.Assets.Single();
            Require(
                missingHealth.FailedGate == "source" &&
                missing.NextJob?.Target == asset.Manifest.Id &&
                missing.NextJob.Reason.Contains("Missing template application evidence", StringComparison.Ordinal),
                "missing provenance must select the affected asset for Source repair");
            Require(
                Gate(missingHealth, "manifest").Passed &&
                Gate(missingHealth, "reference").Passed &&
                Gate(missingHealth, "manifest").Evidence == manifestEvidence &&
                Gate(missingHealth, "reference").Evidence == referenceEvidence,
                "template failure must not invalidate unchanged upstream authority");
            File.WriteAllBytes(provenancePath, provenance);

            AnimationTemplateApplicationEvidence provisional =
                JsonSerializer.Deserialize<AnimationTemplateApplicationEvidence>(provenance)
                ?? throw new InvalidOperationException("fixture provenance cannot deserialize");
            provisional.Provisional = true;
            File.WriteAllText(provenancePath, JsonSerializer.Serialize(
                provisional, new JsonSerializerOptions { WriteIndented = true }));
            StoreSnapshot pending = engine.Scan(false, false);
            AssetHealth pendingHealth = pending.Assets.Single();
            Require(
                Gate(pendingHealth, "source").Passed &&
                Gate(pendingHealth, "generation").Passed &&
                !Gate(pendingHealth, "animation-proof").Passed &&
                Gate(pendingHealth, "animation-proof").Message.Contains(
                    "Provisional template application", StringComparison.Ordinal),
                "provisional template must remain previewable but pending production proof");
            File.WriteAllBytes(provenancePath, provenance);

            AnimationTemplateApplicationEvidence stale =
                JsonSerializer.Deserialize<AnimationTemplateApplicationEvidence>(provenance)
                ?? throw new InvalidOperationException("fixture provenance cannot deserialize");
            stale.Selections[0] = stale.Selections[0] with
            {
                TemplateSha256 = new string('0', 64)
            };
            File.WriteAllText(provenancePath, JsonSerializer.Serialize(
                stale, new JsonSerializerOptions { WriteIndented = true }));
            AssetHealth staleHealth = engine.Scan(false, false).Assets.Single();
            Require(
                staleHealth.FailedGate == "source" &&
                Gate(staleHealth, "source").Message.Contains(
                    "Stale template application evidence", StringComparison.Ordinal),
                "stale template selection provenance must fail Source");
            File.WriteAllBytes(provenancePath, provenance);

            string acceptedReview = Path.Combine(
                asset.ProofDirectory, "Animation", "visual-review.accepted.json");
            byte[] review = File.ReadAllBytes(acceptedReview);
            File.AppendAllText(acceptedReview, Environment.NewLine);
            ExpectFailure(
                () => engine.Seal(asset.Manifest.Id),
                "visual judgment is missing or stale");
            File.WriteAllBytes(acceptedReview, review);

            engine.Seal(asset.Manifest.Id);
            Require(engine.Scan(false, false).Assets.Single().Published,
                "current exact-input template/review evidence must reseal cleanly");
            Console.WriteLine(
                "PASS: template scan/plan diagnostics, pending proof, stale provenance and seal invalidation");
        }
        finally
        {
            if (Directory.Exists(temp))
                Directory.Delete(temp, recursive: true);
        }
    }

    private static GateResult Gate(AssetHealth health, string id) =>
        health.Gates.Single(gate => gate.Id == id);

    private static void CopyDirectory(string source, string destination)
    {
        Directory.CreateDirectory(destination);
        foreach (string file in Directory.GetFiles(source))
            File.Copy(file, Path.Combine(destination, Path.GetFileName(file)), overwrite: true);
        foreach (string directory in Directory.GetDirectories(source))
            CopyDirectory(directory, Path.Combine(destination, Path.GetFileName(directory)));
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void ExpectFailure(Action operation, string message)
    {
        try { operation(); }
        catch (InvalidDataException ex) when (
            ex.Message.Contains(message, StringComparison.Ordinal)) { return; }
        throw new InvalidOperationException("Expected failure: " + message);
    }
}

