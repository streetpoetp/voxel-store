using System.Text.Json;
using VoxelStore.Tool;

internal static class PoseProfileResolutionTests
{
    internal static void Run(string repositoryRoot)
    {
        PoseProfilePolicy policy =
            PoseProfilePolicy.Load(repositoryRoot);
        var resolver = new PoseProfileResolver(policy);

        var avatarIntent = new PoseProfileIntent
        {
            Kind = "model",
            Domain = "combat",
            Role = "actor",
            Morphology = "humanoid",
            Required =
            {
                 "Idle",
                 "WalkForward",
                 "Commit",
                 "Recoil",
                 "Collapse"
            }
        };
        PoseProfileResolution avatar =
            resolver.Analyze(avatarIntent);
        Require(avatar.Outcome == "decision-required",
            "ambiguous avatar profile remains an explicit semantic decision");
        string[] avatarCandidates = avatar.Candidates
            .Where(candidate => candidate.Outcome == "reuse")
            .Select(candidate => candidate.Profile)
            .ToArray();
        Require(avatarCandidates.Contains("avatar.grounded") &&
                avatarCandidates.Contains("avatar.heavy") &&
                avatarCandidates.Contains("avatar.agile") &&
                !avatarCandidates.Contains("avatar.caster"),
            "structurally compatible avatar profiles are enumerated without auto-selection");

        PoseProfileResolution heavy =
            resolver.Resolve(
                avatarIntent,
                "reuse",
                "avatar.heavy");
        Require(heavy.Outcome == "reuse" &&
                heavy.SelectedProfile == "avatar.heavy" &&
                heavy.SourceReady,
            "explicit existing-profile reuse resolves");

        var equipmentIntent = new PoseProfileIntent
        {
            Kind = "model",
            Domain = "combat",
            Role = "equipment",
            Morphology = "item",
            Form = "club",
            Required = { "Idle", "Swing", "Drop" }
        };
        PoseProfileResolution equipment =
            resolver.Analyze(equipmentIntent);
        PoseProfileResolution maintenanceEquivalent =
            new StoreEngine(repositoryRoot)
                .ResolvePoseProfile(equipmentIntent);
        Require(
            JsonSerializer.Serialize(equipment) ==
            JsonSerializer.Serialize(maintenanceEquivalent),
            "direct creation and maintenance share identical Tool profile-resolution semantics");
        Require(equipment.Candidates.Any(candidate =>
                candidate.Profile == "equipment.heavy" &&
                candidate.Outcome == "extend-form"),
            "new equipment form exposes extend-form candidate");
        PoseProfileResolution extend =
            resolver.Resolve(
                equipmentIntent,
                "extend-form",
                "equipment.heavy");
        Require(extend.Outcome == "extend-form" &&
                extend.SelectedProfile == "equipment.heavy" &&
                !extend.SourceReady,
            "form extension is explicit and not Source-ready before reusable authority is established");

        var unknownFamily = new PoseProfileIntent
        {
            Kind = "model",
            Domain = "combat",
            Role = "actor",
            Morphology = "humanoid",
            Required = { "Idle", "Commit", "Bite" }
        };
        PoseProfileResolution familyBlock =
            resolver.Analyze(unknownFamily);
        Require(familyBlock.Outcome == "new-family-required" &&
                familyBlock.UnknownFamilies.SequenceEqual(new[] { "Bite" }),
            "unknown semantic family is an explicit hard stop");

        PoseProfileResolution incomplete =
            resolver.Analyze(new PoseProfileIntent());
        Require(incomplete.Outcome == "incomplete" &&
                incomplete.MissingIntent.Contains("kind") &&
                incomplete.MissingIntent.Contains("requiredFamilies"),
            "missing intent does not create taxonomy");

        var newProfileIntent = new PoseProfileIntent
        {
            Kind = "model",
            Domain = "combat",
            Role = "actor",
            Morphology = "humanoid",
            Required = { "Idle", "Commit", "Recoil", "Collapse" },
            ProposedProfile = "avatar.crawling"
        };
        PoseProfileResolution create =
            resolver.Resolve(
                newProfileIntent,
                "create-profile");
        Require(create.Outcome == "create-profile" &&
                create.ProposedProfile == "avatar.crawling" &&
                !create.SourceReady,
            "explicit new motion archetype resolves to create-profile");

        ExpectFailure(
            () => resolver.Resolve(
                new PoseProfileIntent
                {
                    Kind = "model",
                    Domain = "combat",
                    Role = "actor",
                    Morphology = "humanoid",
                    Required = { "Idle", "Commit", "Recoil", "Collapse" },
                    ProposedProfile = "bad id"
                },
                "create-profile"),
            "Invalid proposed pose profile");

        string jsonA = JsonSerializer.Serialize(avatar);
        string jsonB = JsonSerializer.Serialize(
            resolver.Analyze(avatarIntent));
        Require(jsonA == jsonB,
            "profile-resolution output is stable");

        RunPolicyMutationTests(repositoryRoot);
        Console.WriteLine(
            "PASS: pose profile resolution, safe policy mutation and taxonomy guards");
    }

    private static void RunPolicyMutationTests(string repositoryRoot)
    {
        string root = Path.Combine(
            Path.GetTempPath(),
            "voxel-profile-resolution-" +
            Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(
                Path.Combine(root, "Store"));
            File.Copy(
                Path.Combine(
                    repositoryRoot,
                    "Store",
                    "pose-profiles.yaml"),
                Path.Combine(
                    root,
                    "Store",
                    "pose-profiles.yaml"));
            CopyDirectory(
                Path.Combine(
                    repositoryRoot,
                    "Store",
                    "Poses"),
                Path.Combine(
                    root,
                    "Store",
                    "Poses"));

            var editor =
                new PoseProfilePolicyEditor(root);
            string policyPath = Path.Combine(
                root,
                "Store",
                "pose-profiles.yaml");
            string original = File.ReadAllText(policyPath);

            PoseProfileMutationResult dryRun =
                editor.ExtendForm(
                    "equipment.heavy",
                    "club",
                    Array.Empty<AssetManifest>(),
                    write: false);
            Require(dryRun.WouldChange &&
                    !dryRun.Written &&
                    File.ReadAllText(policyPath) == original,
                "form extension dry-run does not write");

            PoseProfileMutationResult extended =
                editor.ExtendForm(
                    "equipment.heavy",
                    "club",
                    Array.Empty<AssetManifest>(),
                    write: true);
            Require(extended.Written &&
                    PoseProfilePolicy.Load(root)
                        .Profiles["equipment.heavy"]
                        .Forms.Contains("club"),
                "equipment form extension writes validated policy");

            var clubAsset = new AssetManifest
            {
                Version = 5,
                Id = "model.fixture-club-01",
                Kind = "model",
                UnitRef = "voxel-store/model/fixture-club-01",
                Classification = new AssetClassification
                {
                    Domain = "combat",
                    Role = "equipment",
                    Morphology = "item",
                    Form = "club",
                    Traits = new()
                },
                PoseProfile = "equipment.heavy"
            };
            PoseProfilePolicy extendedPolicy =
                PoseProfilePolicy.Load(root);
            PoseLibrary extendedLibrary =
                PoseLibrary.Load(root, extendedPolicy);
            ExpectFailure(
                () => extendedLibrary.ResolveCandidate(
                    clubAsset,
                    clubAsset.Id,
                    Array.Empty<string>()),
                "Missing reusable pose");

            string heavyTemplatePath = Path.Combine(
                root,
                "Store",
                "Poses",
                "equipment.heavy.yaml");
            File.WriteAllText(
                heavyTemplatePath,
                File.ReadAllText(heavyTemplatePath).Replace(
                    "forms: [hammer, mace, war-pick]",
                    "forms: [hammer, mace, war-pick, club]",
                    StringComparison.Ordinal));
            extendedLibrary =
                PoseLibrary.Load(root, extendedPolicy);
            IReadOnlyList<ResolvedPose> clubCandidate =
                extendedLibrary.ResolveCandidate(
                    clubAsset,
                    clubAsset.Id,
                    Array.Empty<string>());
            PoseApprovalContext approvalContext =
                ApprovalContext();
            ExpectFailure(
                () => extendedLibrary.ResolveForProduction(
                    clubAsset,
                    Array.Empty<string>(),
                    approvalContext,
                    Array.Empty<PoseApproval>()),
                "approved pose evidence");
            Require(
                extendedLibrary.ResolveForProduction(
                        clubAsset,
                        Array.Empty<string>(),
                        approvalContext,
                        ApprovalsFor(
                            clubAsset,
                            clubCandidate,
                            approvalContext))
                    .Count == clubCandidate.Count,
                "extended form resumes ordinary template resolution only after form-scoped approval");

            string afterExtend = File.ReadAllText(policyPath);
            ExpectFailure(
                () => editor.ExtendForm(
                    "equipment.heavy",
                    "club",
                    Array.Empty<AssetManifest>(),
                    write: true),
                "already covers form");
            Require(File.ReadAllText(policyPath) == afterExtend,
                "duplicate form failure leaves policy unchanged");
            ExpectFailure(
                () => editor.ExtendForm(
                    "avatar.grounded",
                    "club",
                    Array.Empty<AssetManifest>(),
                    write: true),
                "not an equipment-role model");
            ExpectFailure(
                () => editor.ExtendForm(
                    "equipment.missing",
                    "club",
                    Array.Empty<AssetManifest>(),
                    write: true),
                "Unknown pose profile");

            var createRequest =
                new PoseProfileCreateRequest
                {
                    Profile = "equipment.flexible",
                    Kind = "model",
                    Domain = "combat",
                    Role = "equipment",
                    Morphologies = { "item" },
                    Forms = { "chain" },
                    Required = { "Idle", "Swing", "Drop" },
                    Brief =
                        "Flexible-weight anticipation, swing path and release."
                };
            PoseProfileMutationResult created =
                editor.CreateProfile(
                    createRequest,
                    Array.Empty<AssetManifest>(),
                    write: true);
            Require(created.Written &&
                    PoseProfilePolicy.Load(root)
                        .Profiles.ContainsKey(
                            "equipment.flexible"),
                "new profile is created from existing semantic families");

            string flexibleTemplatePath = Path.Combine(
                root,
                "Store",
                "Poses",
                "equipment.flexible.yaml");
            File.WriteAllText(
                flexibleTemplatePath,
                File.ReadAllText(heavyTemplatePath)
                    .Replace(
                        "id: equipment.heavy.core",
                        "id: equipment.flexible.core",
                        StringComparison.Ordinal)
                    .Replace(
                        "poseProfile: equipment.heavy",
                        "poseProfile: equipment.flexible",
                        StringComparison.Ordinal)
                    .Replace(
                        "forms: [hammer, mace, war-pick, club]",
                        "forms: [chain]",
                        StringComparison.Ordinal));
            PoseProfilePolicy createdPolicy =
                PoseProfilePolicy.Load(root);
            PoseLibrary createdLibrary =
                PoseLibrary.Load(root, createdPolicy);
            var chainAsset = new AssetManifest
            {
                Version = 5,
                Id = "model.fixture-chain-01",
                Kind = "model",
                UnitRef = "voxel-store/model/fixture-chain-01",
                Classification = new AssetClassification
                {
                    Domain = "combat",
                    Role = "equipment",
                    Morphology = "item",
                    Form = "chain",
                    Traits = new()
                },
                PoseProfile = "equipment.flexible"
            };
            IReadOnlyList<ResolvedPose> chainCandidate =
                createdLibrary.ResolveCandidate(
                    chainAsset,
                    chainAsset.Id,
                    Array.Empty<string>());
            ExpectFailure(
                () => createdLibrary.ResolveForProduction(
                    chainAsset,
                    Array.Empty<string>(),
                    approvalContext,
                    Array.Empty<PoseApproval>()),
                "approved pose evidence");
            Require(
                createdLibrary.ResolveForProduction(
                        chainAsset,
                        Array.Empty<string>(),
                        approvalContext,
                        ApprovalsFor(
                            chainAsset,
                            chainCandidate,
                            approvalContext))
                    .Count == chainCandidate.Count,
                "new profile resumes ordinary production template path after approval");

            string afterCreate = File.ReadAllText(policyPath);
            ExpectFailure(
                () => editor.CreateProfile(
                    new PoseProfileCreateRequest
                    {
                        Profile = "equipment.invalid-family",
                        Kind = "model",
                        Domain = "combat",
                        Role = "equipment",
                        Morphologies = { "item" },
                        Forms = { "rope" },
                        Required = { "Idle", "Whirl" },
                        Brief = "Invalid family fixture."
                    },
                    Array.Empty<AssetManifest>(),
                    write: true),
                "New global pose family required");
            Require(File.ReadAllText(policyPath) == afterCreate,
                "unknown-family creation cannot mutate policy");
            ExpectFailure(
                () => editor.CreateProfile(
                    new PoseProfileCreateRequest
                    {
                        Profile = "avatar.missing-purpose",
                        Kind = "model",
                        Required = { "Idle", "Commit" },
                        Brief = "Missing purpose applicability fixture."
                    },
                    Array.Empty<AssetManifest>(),
                    write: true),
                "requires domain, role, and morphology");
            ExpectFailure(
                () => editor.CreateProfile(
                    new PoseProfileCreateRequest
                    {
                        Profile = "equipment.no-form",
                        Kind = "model",
                        Domain = "combat",
                        Role = "equipment",
                        Morphologies = { "item" },
                        Required = { "Idle", "Swing", "Drop" },
                        Brief = "Missing form fixture."
                    },
                    Array.Empty<AssetManifest>(),
                    write: true),
                "require at least one form");
            ExpectFailure(
                () => editor.CreateProfile(
                    new PoseProfileCreateRequest
                    {
                        Profile = "avatar.no-brief",
                        Kind = "model",
                        Domain = "combat",
                        Role = "actor",
                        Morphologies = { "humanoid" },
                        Required = { "Idle", "Commit" }
                    },
                    Array.Empty<AssetManifest>(),
                    write: true),
                "brief is required");

            string beforeCatalogGuard =
                File.ReadAllText(policyPath);
            ExpectFailure(
                () => editor.ExtendForm(
                    "equipment.heavy",
                    "maul",
                    new[]
                    {
                        new AssetManifest
                        {
                            Version = 5,
                            Id = "model.fixture-invalid-01",
                            Kind = "model",
                            UnitRef = "voxel-store/model/fixture-invalid-01",
                            Classification = new AssetClassification
                            {
                                Domain = "combat",
                                Role = "equipment",
                                Morphology = "item",
                                Form = "axe",
                                Traits = new()
                            },
                            PoseProfile =
                                "equipment.nonexistent"
                        }
                    },
                    write: true),
                "Unknown pose profile");
            Require(
                File.ReadAllText(policyPath) ==
                beforeCatalogGuard,
                "existing-asset revalidation failure prevents policy write");
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    private static void CopyDirectory(
        string source,
        string destination)
    {
        Directory.CreateDirectory(destination);
        foreach (string directory in Directory.GetDirectories(
                     source,
                     "*",
                     SearchOption.AllDirectories))
            Directory.CreateDirectory(
                directory.Replace(
                    source,
                    destination,
                    StringComparison.Ordinal));
        foreach (string file in Directory.GetFiles(
                     source,
                     "*",
                     SearchOption.AllDirectories))
            File.Copy(
                file,
                file.Replace(
                    source,
                    destination,
                    StringComparison.Ordinal));
    }

    private static PoseApprovalContext ApprovalContext() =>
        new(
            "fixture-provider",
            new string('a', 64),
            PoseApplicator.AdaptationContract);

    private static IReadOnlyList<PoseApproval> ApprovalsFor(
        AssetManifest asset,
        IReadOnlyList<ResolvedPose> resolved,
        PoseApprovalContext context) =>
        resolved
            .GroupBy(take => new
            {
                take.Id,
                take.Revision,
                take.Family,
                take.PoseSetSha256
            })
            .Select(group => new PoseApproval
            {
                Version = PoseApproval.CurrentVersion,
                PoseSetId = group.Key.Id,
                Revision = group.Key.Revision,
                PoseSetSha256 = group.Key.PoseSetSha256,
                PoseFingerprintSha256 = PoseApproval.Fingerprint(
                    group.Key.PoseSetSha256,
                    context.AdaptationContract),
                PoseProfile = asset.PoseProfile!,
                Form = asset.Classification?.Form,
                Family = group.Key.Family,
                ProviderRevision = context.ProviderRevision,
                ProviderWorkflowSha256 =
                    context.ProviderWorkflowSha256,
                AdaptationContract =
                    context.AdaptationContract,
                ReviewedAssetId = asset.Id,
                CaptureReportSha256 = new string('b', 64),
                VisualReviewSha256 = new string('c', 64),
                Outcome = "PASS",
                ReviewedPoses = group
                    .Select(take => take.Take.Name)
                    .OrderBy(
                        name => name,
                        StringComparer.Ordinal)
                    .ToList()
            })
            .ToArray();

    private static void Require(
        bool condition,
        string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void ExpectFailure(
        Action action,
        string expected)
    {
        try
        {
            action();
        }
        catch (Exception ex)
            when (ex.ToString().Contains(
                expected,
                StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        throw new InvalidOperationException(
            $"Expected failure containing '{expected}'.");
    }
}
