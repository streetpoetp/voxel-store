using System.Text.Json;
using VoxelStore.Tool;

internal static class AnimationProfileResolutionTests
{
    internal static void Run(string repositoryRoot)
    {
        AnimationProfilePolicy policy =
            AnimationProfilePolicy.Load(repositoryRoot);
        var resolver = new AnimationProfileResolver(policy);

        var avatarIntent = new AnimationProfileIntent
        {
            Kind = "avatar",
            Required =
            {
                "Idle",
                "WalkForward",
                "Attack",
                "Hit",
                "Death"
            }
        };
        AnimationProfileResolution avatar =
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
                avatarCandidates.Contains("avatar.caster"),
            "structurally compatible avatar profiles are enumerated without auto-selection");

        AnimationProfileResolution heavy =
            resolver.Resolve(
                avatarIntent,
                "reuse",
                "avatar.heavy");
        Require(heavy.Outcome == "reuse" &&
                heavy.SelectedProfile == "avatar.heavy" &&
                heavy.SourceReady,
            "explicit existing-profile reuse resolves");

        var equipmentIntent = new AnimationProfileIntent
        {
            Kind = "equipment",
            Form = "club",
            Required = { "Idle", "Attack", "Drop" }
        };
        AnimationProfileResolution equipment =
            resolver.Analyze(equipmentIntent);
        AnimationProfileResolution maintenanceEquivalent =
            new StoreEngine(repositoryRoot)
                .ResolveAnimationProfile(equipmentIntent);
        Require(
            JsonSerializer.Serialize(equipment) ==
            JsonSerializer.Serialize(maintenanceEquivalent),
            "direct creation and maintenance share identical Tool profile-resolution semantics");
        Require(equipment.Candidates.Any(candidate =>
                candidate.Profile == "equipment.heavy" &&
                candidate.Outcome == "extend-form"),
            "new equipment form exposes extend-form candidate");
        AnimationProfileResolution extend =
            resolver.Resolve(
                equipmentIntent,
                "extend-form",
                "equipment.heavy");
        Require(extend.Outcome == "extend-form" &&
                extend.SelectedProfile == "equipment.heavy" &&
                !extend.SourceReady,
            "form extension is explicit and not Source-ready before reusable authority is established");

        var unknownFamily = new AnimationProfileIntent
        {
            Kind = "avatar",
            Required = { "Idle", "Attack", "Bite" }
        };
        AnimationProfileResolution familyBlock =
            resolver.Analyze(unknownFamily);
        Require(familyBlock.Outcome == "new-family-required" &&
                familyBlock.UnknownFamilies.SequenceEqual(new[] { "Bite" }),
            "unknown semantic family is an explicit hard stop");

        AnimationProfileResolution incomplete =
            resolver.Analyze(new AnimationProfileIntent());
        Require(incomplete.Outcome == "incomplete" &&
                incomplete.MissingIntent.Contains("kind") &&
                incomplete.MissingIntent.Contains("requiredFamilies"),
            "missing intent does not create taxonomy");

        var newProfileIntent = new AnimationProfileIntent
        {
            Kind = "avatar",
            Required = { "Idle", "Attack", "Hit", "Death" },
            ProposedProfile = "avatar.crawling"
        };
        AnimationProfileResolution create =
            resolver.Resolve(
                newProfileIntent,
                "create-profile");
        Require(create.Outcome == "create-profile" &&
                create.ProposedProfile == "avatar.crawling" &&
                !create.SourceReady,
            "explicit new motion archetype resolves to create-profile");

        ExpectFailure(
            () => resolver.Resolve(
                new AnimationProfileIntent
                {
                    Kind = "avatar",
                    Required = { "Idle", "Attack", "Hit", "Death" },
                    ProposedProfile = "bad id"
                },
                "create-profile"),
            "Invalid proposed animation profile");

        string jsonA = JsonSerializer.Serialize(avatar);
        string jsonB = JsonSerializer.Serialize(
            resolver.Analyze(avatarIntent));
        Require(jsonA == jsonB,
            "profile-resolution output is stable");

        RunPolicyMutationTests(repositoryRoot);
        Console.WriteLine(
            "PASS: animation profile resolution, safe policy mutation and taxonomy guards");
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
                    "animation-profiles.yaml"),
                Path.Combine(
                    root,
                    "Store",
                    "animation-profiles.yaml"));
            CopyDirectory(
                Path.Combine(
                    repositoryRoot,
                    "Store",
                    "AnimationTemplates"),
                Path.Combine(
                    root,
                    "Store",
                    "AnimationTemplates"));

            var editor =
                new AnimationProfilePolicyEditor(root);
            string policyPath = Path.Combine(
                root,
                "Store",
                "animation-profiles.yaml");
            string original = File.ReadAllText(policyPath);

            AnimationProfileMutationResult dryRun =
                editor.ExtendForm(
                    "equipment.heavy",
                    "club",
                    Array.Empty<AssetManifest>(),
                    write: false);
            Require(dryRun.WouldChange &&
                    !dryRun.Written &&
                    File.ReadAllText(policyPath) == original,
                "form extension dry-run does not write");

            AnimationProfileMutationResult extended =
                editor.ExtendForm(
                    "equipment.heavy",
                    "club",
                    Array.Empty<AssetManifest>(),
                    write: true);
            Require(extended.Written &&
                    AnimationProfilePolicy.Load(root)
                        .Profiles["equipment.heavy"]
                        .Forms.Contains("club"),
                "equipment form extension writes validated policy");

            var clubAsset = new AssetManifest
            {
                Id = "fixture.club",
                Kind = "equipment",
                Form = "club",
                AnimationProfile = "equipment.heavy"
            };
            AnimationProfilePolicy extendedPolicy =
                AnimationProfilePolicy.Load(root);
            AnimationTemplateLibrary extendedLibrary =
                AnimationTemplateLibrary.Load(root, extendedPolicy);
            ExpectFailure(
                () => extendedLibrary.ResolveCandidate(
                    clubAsset,
                    clubAsset.Id,
                    Array.Empty<string>()),
                "Missing animation template");

            string heavyTemplatePath = Path.Combine(
                root,
                "Store",
                "AnimationTemplates",
                "equipment.heavy.yaml");
            File.WriteAllText(
                heavyTemplatePath,
                File.ReadAllText(heavyTemplatePath).Replace(
                    "forms: [hammer, mace, war-pick]",
                    "forms: [hammer, mace, war-pick, club]",
                    StringComparison.Ordinal));
            extendedLibrary =
                AnimationTemplateLibrary.Load(root, extendedPolicy);
            IReadOnlyList<ResolvedAnimationTemplate> clubCandidate =
                extendedLibrary.ResolveCandidate(
                    clubAsset,
                    clubAsset.Id,
                    Array.Empty<string>());
            AnimationTemplateApprovalContext approvalContext =
                ApprovalContext();
            ExpectFailure(
                () => extendedLibrary.ResolveForProduction(
                    clubAsset,
                    Array.Empty<string>(),
                    approvalContext,
                    Array.Empty<AnimationTemplateApproval>()),
                "approved template evidence");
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
                "not equipment");
            ExpectFailure(
                () => editor.ExtendForm(
                    "equipment.missing",
                    "club",
                    Array.Empty<AssetManifest>(),
                    write: true),
                "Unknown animation profile");

            var createRequest =
                new AnimationProfileCreateRequest
                {
                    Profile = "equipment.flexible",
                    Kind = "equipment",
                    Forms = { "chain" },
                    Required = { "Idle", "Attack", "Drop" },
                    Brief =
                        "Flexible-weight anticipation, attack path and release."
                };
            AnimationProfileMutationResult created =
                editor.CreateProfile(
                    createRequest,
                    Array.Empty<AssetManifest>(),
                    write: true);
            Require(created.Written &&
                    AnimationProfilePolicy.Load(root)
                        .Profiles.ContainsKey(
                            "equipment.flexible"),
                "new profile is created from existing semantic families");

            string flexibleTemplatePath = Path.Combine(
                root,
                "Store",
                "AnimationTemplates",
                "equipment.flexible.yaml");
            File.WriteAllText(
                flexibleTemplatePath,
                File.ReadAllText(heavyTemplatePath)
                    .Replace(
                        "id: equipment.heavy.core",
                        "id: equipment.flexible.core",
                        StringComparison.Ordinal)
                    .Replace(
                        "profile: equipment.heavy",
                        "profile: equipment.flexible",
                        StringComparison.Ordinal)
                    .Replace(
                        "forms: [hammer, mace, war-pick, club]",
                        "forms: [chain]",
                        StringComparison.Ordinal));
            AnimationProfilePolicy createdPolicy =
                AnimationProfilePolicy.Load(root);
            AnimationTemplateLibrary createdLibrary =
                AnimationTemplateLibrary.Load(root, createdPolicy);
            var chainAsset = new AssetManifest
            {
                Id = "fixture.chain",
                Kind = "equipment",
                Form = "chain",
                AnimationProfile = "equipment.flexible"
            };
            IReadOnlyList<ResolvedAnimationTemplate> chainCandidate =
                createdLibrary.ResolveCandidate(
                    chainAsset,
                    chainAsset.Id,
                    Array.Empty<string>());
            ExpectFailure(
                () => createdLibrary.ResolveForProduction(
                    chainAsset,
                    Array.Empty<string>(),
                    approvalContext,
                    Array.Empty<AnimationTemplateApproval>()),
                "approved template evidence");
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
                    new AnimationProfileCreateRequest
                    {
                        Profile = "equipment.invalid-family",
                        Kind = "equipment",
                        Forms = { "rope" },
                        Required = { "Idle", "Whirl" },
                        Brief = "Invalid family fixture."
                    },
                    Array.Empty<AssetManifest>(),
                    write: true),
                "New global animation family required");
            Require(File.ReadAllText(policyPath) == afterCreate,
                "unknown-family creation cannot mutate policy");
            ExpectFailure(
                () => editor.CreateProfile(
                    new AnimationProfileCreateRequest
                    {
                        Profile = "avatar.bad-forms",
                        Kind = "avatar",
                        Forms = { "spider" },
                        Required = { "Idle", "Attack" },
                        Brief = "Invalid avatar form fixture."
                    },
                    Array.Empty<AssetManifest>(),
                    write: true),
                "cannot declare forms");
            ExpectFailure(
                () => editor.CreateProfile(
                    new AnimationProfileCreateRequest
                    {
                        Profile = "equipment.no-form",
                        Kind = "equipment",
                        Required = { "Idle", "Attack", "Drop" },
                        Brief = "Missing form fixture."
                    },
                    Array.Empty<AssetManifest>(),
                    write: true),
                "require at least one form");
            ExpectFailure(
                () => editor.CreateProfile(
                    new AnimationProfileCreateRequest
                    {
                        Profile = "avatar.no-brief",
                        Kind = "avatar",
                        Required = { "Idle", "Attack" }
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
                            Id = "fixture.invalid",
                            Kind = "equipment",
                            Form = "axe",
                            AnimationProfile =
                                "equipment.nonexistent"
                        }
                    },
                    write: true),
                "Unknown animation profile");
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

    private static AnimationTemplateApprovalContext ApprovalContext() =>
        new(
            "fixture-provider",
            new string('a', 64),
            AnimationTemplateApplicator.AdaptationContract);

    private static IReadOnlyList<AnimationTemplateApproval> ApprovalsFor(
        AssetManifest asset,
        IReadOnlyList<ResolvedAnimationTemplate> resolved,
        AnimationTemplateApprovalContext context) =>
        resolved
            .GroupBy(take => new
            {
                take.Id,
                take.Revision,
                take.Family,
                take.TemplateSha256
            })
            .Select(group => new AnimationTemplateApproval
            {
                Version = 1,
                TemplateId = group.Key.Id,
                Revision = group.Key.Revision,
                TemplateSha256 = group.Key.TemplateSha256,
                Profile = asset.AnimationProfile!,
                Form = asset.Form,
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
                ReviewedClips = group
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
