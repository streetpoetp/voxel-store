using System.Text.Json;
using VoxelStore.Tool;

internal static class PoseWorkflowIntegrationTests
{
    internal static void Run(string repositoryRoot)
    {
        string temp = Path.Combine(Path.GetTempPath(),
            "voxel-store-pose-workflow-" + Guid.NewGuid().ToString("N"));
        try
        {
            CopyDirectory(Path.Combine(repositoryRoot, "Store"), Path.Combine(temp, "Store"));
            CopyDirectory(Path.Combine(repositoryRoot, "Collections"), Path.Combine(temp, "Collections"));
            CopyDirectory(Path.Combine(repositoryRoot, "toolchain"), Path.Combine(temp, "toolchain"));
            CopyDirectory(Path.Combine(repositoryRoot, "Styles"), Path.Combine(temp, "Styles"));
            CopyDirectory(
                Path.Combine(
                    repositoryRoot,
                    "Assets",
                    "Models",
                    "Combat",
                    "Actors",
                    "Humanoids",
                    "SkeletonGrunt01"),
                Path.Combine(
                    temp,
                    "Assets",
                    "Models",
                    "Combat",
                    "Actors",
                    "Humanoids",
                    "SkeletonGrunt01"));

            string policyPath = Path.Combine(temp, "Store", "policy.yaml");
            string policy = File.ReadAllText(policyPath);
            if (policy.StartsWith("version: 2", StringComparison.Ordinal))
                File.WriteAllText(policyPath,
                    policy.Replace("version: 2", "version: 3", StringComparison.Ordinal));
            else if (!policy.StartsWith("version: 3", StringComparison.Ordinal))
                throw new InvalidOperationException("fixture expects Store policy version 2 or 3");

            DeleteTree(
                Path.Combine(
                    temp,
                    "Store",
                    "Poses",
                    "Approvals"));
            DeleteTree(
                Path.Combine(
                    temp,
                    "Store",
                    "Poses",
                    "Reviews"));
            string providerRoot = new StoreEngine(repositoryRoot).ResolveProvider().Root;
            var engine = new StoreEngine(temp, providerRoot);
            AssetRecord migratedAsset =
                engine.DiscoverAssets().Single();
            MigrateNamedPoseFixture(
                engine,
                temp,
                migratedAsset);
            StoreSnapshot baseline = engine.Scan(false, false);
            AssetHealth healthy = baseline.Assets.Single();
            Require(healthy.Published,
                "current v5 pose-managed fixture model must remain publishable");
            string manifestEvidence = Gate(healthy, "manifest").Evidence ?? string.Empty;
            string referenceEvidence = Gate(healthy, "reference").Evidence ?? string.Empty;

            AssetRecord asset = engine.DiscoverAssets().Single();
            byte[] manifestBytes = File.ReadAllBytes(asset.ManifestPath);
            string manifestText = File.ReadAllText(asset.ManifestPath);
            File.WriteAllText(
                asset.ManifestPath,
                manifestText.Replace(
                    "poseProfile: avatar.grounded",
                    "poseProfile:",
                    StringComparison.Ordinal));
            StoreSnapshot profileBlocked = engine.Scan(false, false);
            Require(
                profileBlocked.Assets.Single().FailedGate == "source" &&
                profileBlocked.NextJob?.Target == asset.Manifest.Id &&
                profileBlocked.NextJob.WorkflowState == "profile-resolution" &&
                profileBlocked.NextJob.Reason.Contains(
                    "poseProfile",
                    StringComparison.Ordinal),
                "missing profile authority must remain the same maintenance asset and surface profile-resolution state");
            File.WriteAllBytes(asset.ManifestPath, manifestBytes);

            string provenancePath = PoseCompositionProvenance.PathFor(asset);
            byte[] provenance = File.ReadAllBytes(provenancePath);

            PoseCompositionEvidence currentComposition =
                JsonSerializer.Deserialize<PoseCompositionEvidence>(provenance)
                ?? throw new InvalidOperationException(
                    "fixture provenance cannot deserialize");
            PoseSelection selectedPose =
                currentComposition.Selections.First();
            string poseSetPath =
                Directory.EnumerateFiles(
                        Path.Combine(temp, "Store", "Poses"),
                        "*.yaml",
                        SearchOption.TopDirectoryOnly)
                    .Single(path =>
                        File.ReadAllText(path).Contains(
                            "id: " + selectedPose.PoseSetId,
                            StringComparison.Ordinal));
            byte[] poseAuthority = File.ReadAllBytes(poseSetPath);
            string poseAuthorityText =
                File.ReadAllText(poseSetPath);
            string changedPoseAuthority =
                poseAuthorityText.Replace(
                    "revision: " + selectedPose.Revision,
                    "revision: " + (selectedPose.Revision + 1),
                    StringComparison.Ordinal);
            Require(
                !string.Equals(
                    poseAuthorityText,
                    changedPoseAuthority,
                    StringComparison.Ordinal),
                "pose-authority currentness fixture must change the selected reusable pose revision");
            File.WriteAllText(
                poseSetPath,
                changedPoseAuthority);
            bool poseAuthorityRejected = false;
            try
            {
                engine.Proof(asset.Manifest.Id);
            }
            catch (InvalidDataException)
            {
                poseAuthorityRejected = true;
            }
            Require(
                poseAuthorityRejected,
                "proof must not proceed after reusable pose authority changes without current composition/approval authority");
            File.WriteAllBytes(
                poseSetPath,
                poseAuthority);

            File.Delete(provenancePath);
            StoreSnapshot missing = engine.Scan(false, false);
            AssetHealth missingHealth = missing.Assets.Single();
            Require(
                missingHealth.FailedGate == "source" &&
                missing.NextJob?.Target == asset.Manifest.Id &&
                missing.NextJob.Reason.Contains("Missing pose composition evidence", StringComparison.Ordinal),
                "missing provenance must select the affected asset for Source repair");
            Require(
                Gate(missingHealth, "manifest").Passed &&
                Gate(missingHealth, "reference").Passed &&
                Gate(missingHealth, "manifest").Evidence == manifestEvidence &&
                Gate(missingHealth, "reference").Evidence == referenceEvidence,
                "pose composition failure must not invalidate unchanged upstream authority");
            File.WriteAllBytes(provenancePath, provenance);

            PoseCompositionEvidence provisional =
                JsonSerializer.Deserialize<PoseCompositionEvidence>(provenance)
                ?? throw new InvalidOperationException("fixture provenance cannot deserialize");
            provisional.Provisional = true;
            File.WriteAllText(provenancePath, JsonSerializer.Serialize(
                provisional, new JsonSerializerOptions { WriteIndented = true }));
            StoreSnapshot pending = engine.Scan(false, false);
            AssetHealth pendingHealth = pending.Assets.Single();
            Require(
                Gate(pendingHealth, "source").Passed &&
                Gate(pendingHealth, "generation").Passed &&
                !Gate(pendingHealth, "pose-proof").Passed &&
                Gate(pendingHealth, "pose-proof").Message.Contains(
                    "Provisional pose composition", StringComparison.Ordinal),
                "provisional pose composition must remain previewable but pending production proof");
            File.WriteAllBytes(provenancePath, provenance);

            PoseCompositionEvidence stale =
                JsonSerializer.Deserialize<PoseCompositionEvidence>(provenance)
                ?? throw new InvalidOperationException("fixture provenance cannot deserialize");
            stale.Selections[0] = stale.Selections[0] with
            {
                PoseSetSha256 = new string('0', 64)
            };
            File.WriteAllText(provenancePath, JsonSerializer.Serialize(
                stale, new JsonSerializerOptions { WriteIndented = true }));
            AssetHealth staleHealth = engine.Scan(false, false).Assets.Single();
            Require(
                staleHealth.FailedGate == "source" &&
                Gate(staleHealth, "source").Message.Contains(
                    "Stale pose composition evidence", StringComparison.Ordinal),
                "stale pose selection provenance must fail Source");
            File.WriteAllBytes(provenancePath, provenance);

            string acceptedReview = Path.Combine(
                asset.ProofDirectory, "Pose", "visual-review.accepted.json");
            byte[] review = File.ReadAllBytes(acceptedReview);
            File.AppendAllText(acceptedReview, Environment.NewLine);
            ExpectFailure(
                () => engine.Seal(asset.Manifest.Id),
                "visual judgment is missing or stale");
            File.WriteAllBytes(acceptedReview, review);

            engine.Seal(asset.Manifest.Id);
            Require(engine.Scan(false, false).Assets.Single().Published,
                "current exact-input pose/review evidence must reseal cleanly");
            Console.WriteLine(
                "PASS: pose scan/plan diagnostics, pending proof, stale provenance and seal invalidation");
        }
        finally
        {
            if (Directory.Exists(temp))
                Directory.Delete(temp, recursive: true);
        }
    }

    private static GateResult Gate(AssetHealth health, string id) =>
        health.Gates.Single(gate => gate.Id == id);

    private static void MigrateNamedPoseFixture(
        StoreEngine engine,
        string root,
        AssetRecord asset)
    {
        engine.SealReference(asset.Manifest.Id);
        PoseCompositionEvidence candidate =
            engine.ComposePoses(
                asset.Manifest.Id,
                provisional: true,
                write: true);

        PoseProfilePolicy policy =
            PoseProfilePolicy.Load(root);
        Hero.Voxel.Tool.CompiledAnimationClip[] clips =
            candidate.Selections
                .Select(selection =>
                    new Hero.Voxel.Tool.CompiledAnimationClip(
                        selection.Pose,
                        1f,
                        policy.LoopFor(selection.Family),
                        Array.Empty<Hero.Voxel.Tool.CompiledAnimationTrack>())
                    {
                        Family = selection.Family
                    })
                .ToArray();
        IReadOnlyList<PreviewPlanPoseFamily> comparisons =
            StoreEngine.BuildPreviewComparisons(
                clips,
                policy);

        string captureRoot =
            Path.Combine(
                root,
                "Capture",
                asset.Manifest.Id.Replace('.', '_'));
        Directory.CreateDirectory(captureRoot);
        var captures = new List<object>();
        int index = 0;
        foreach (Hero.Voxel.Tool.CompiledAnimationClip clip in
                 clips.OrderBy(
                     clip => clip.Name,
                     StringComparer.Ordinal))
        for (int sample = 0; sample < 2; sample++)
        {
            string file =
                "take-" +
                index++.ToString("D4") +
                ".png";
            File.WriteAllBytes(
                Path.Combine(captureRoot, file),
                new byte[]
                {
                    1,
                    2,
                    3,
                    (byte)(index % 251)
                });
            captures.Add(
                new
                {
                    checkpoint =
                        asset.Manifest.Id +
                        "__" +
                        clip.Name +
                        "__p" +
                        sample,
                    file
                });
        }
        foreach (PreviewPlanPoseFamily family in comparisons)
        foreach (string checkpoint in
                 PoseVisualReview.ExpectedCheckpoints(
                     asset.Manifest.Id,
                     family))
        {
            string file =
                "capture-" +
                index++.ToString("D4") +
                ".png";
            File.WriteAllBytes(
                Path.Combine(captureRoot, file),
                new byte[]
                {
                    1,
                    2,
                    3,
                    (byte)(index % 251)
                });
            captures.Add(
                new
                {
                    checkpoint,
                    file
                });
        }

        string report =
            Path.Combine(
                captureRoot,
                "game-view-capture.json");
        File.WriteAllText(
            report,
            JsonSerializer.Serialize(
                new
                {
                    captures
                }));

        var review =
            new PoseVisualReviewDocument
            {
                Version = 1,
                AssetId = asset.Manifest.Id,
                Outcome = "PASS"
            };
        foreach (PreviewPlanPoseFamily family in comparisons)
        {
            string[] takes = family.Takes.ToArray();
            var familyReview =
                new PoseFamilyVisualReview
                {
                    Family = family.Family,
                    Summary =
                        "Integration fixture confirms migrated descriptive takes.",
                    Individual =
                        takes.ToDictionary(
                            take => take,
                            _ => "PASS",
                            StringComparer.Ordinal)
                };
            for (int left = 0; left < takes.Length; left++)
            for (int right = left + 1; right < takes.Length; right++)
            {
                familyReview.Pairwise.Add(
                    new PosePairwiseVisualReview
                    {
                        Left = takes[left],
                        Right = takes[right],
                        Outcome = "PASS",
                        Note =
                            "Integration fixture records a distinct rendered trajectory."
                    });
            }
            review.Families.Add(familyReview);
        }

        string visualReview =
            Path.Combine(
                captureRoot,
                "visual-review.json");
        File.WriteAllText(
            visualReview,
            PoseVisualReview.Serialize(review));

        engine.ApprovePoses(
            asset.Manifest.Id,
            report,
            visualReview);
        engine.ComposePoses(
            asset.Manifest.Id,
            provisional: false,
            write: true);
        engine.Generate(
            asset.Manifest.Id);
        engine.Proof(
            asset.Manifest.Id);
        engine.AcceptPoseReview(
            asset.Manifest.Id,
            report,
            visualReview);
        engine.Seal(
            asset.Manifest.Id);
    }

    private static void CopyDirectory(string source, string destination)
    {
        Directory.CreateDirectory(destination);
        foreach (string file in Directory.GetFiles(source))
            File.Copy(file, Path.Combine(destination, Path.GetFileName(file)), overwrite: true);
        foreach (string directory in Directory.GetDirectories(source))
            CopyDirectory(directory, Path.Combine(destination, Path.GetFileName(directory)));
    }

    private static void DeleteTree(string root)
    {
        if (!Directory.Exists(root))
            return;
        foreach (string file in
                 Directory.GetFiles(
                     root,
                     "*",
                     SearchOption.AllDirectories))
            File.SetAttributes(file, FileAttributes.Normal);
        Directory.Delete(root, true);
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
