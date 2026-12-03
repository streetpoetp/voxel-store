using VoxelStore.Tool;

internal static class PoseLibraryTests
{
    internal static void Run(string root)
    {
        var policy = PoseProfilePolicy.Load(root);
        _ = PoseLibrary.Load(root, policy);
        PoseFrameTests.Run();
        PoseApplicatorTests.Run(root);
        PoseCompositionSourceTests.Run();
        var grounded = new AssetManifest
        {
            Version = 5,
            Id = "model.fixture-actor",
            Kind = "model",
            UnitRef = "voxel-store/model/fixture-actor",
            Classification = new AssetClassification
            {
                Domain = "combat",
                Role = "actor",
                Morphology = "humanoid",
                Traits = new()
            },
            PoseProfile = "avatar.grounded"
        };
        ExpectFailure(() => new PoseLibrary(policy, Array.Empty<PoseSet>())
            .ResolveCandidate(grounded, grounded.Id, Array.Empty<string>()), "Missing reusable pose");

        var generic = Set(policy, "avatar.grounded", "grounded.fixture");
        var resolved = new PoseLibrary(policy, new[] { generic })
            .ResolveCandidate(grounded, grounded.Id, Array.Empty<string>());
        Require(resolved.Count == 20 && resolved.All(t => t.Id == generic.Id && t.Revision == 1),
            "all required grounded families resolve four takes");
        Require(resolved.All(t => t.Loop == policy.LoopFor(t.Family)),
            "pose loop policy remains profile-owned");
        grounded.Classification.Role = "equipment";
        grounded.Classification.Morphology = "item";
        ExpectFailure(() => new PoseLibrary(policy, new[] { generic })
            .ResolveCandidate(grounded, grounded.Id, Array.Empty<string>()), "incompatible with");
        grounded.Classification.Role = "actor";
        grounded.Classification.Morphology = "humanoid";
        var equipment = new AssetManifest
        {
            Version = 5,
            Id = "model.fixture-equipment",
            Kind = "model",
            UnitRef = "voxel-store/model/fixture-equipment",
            Classification = new AssetClassification
            {
                Domain = "combat",
                Role = "equipment",
                Morphology = "item",
                Form = "axe",
                Traits = new()
            },
            PoseProfile = "equipment.heavy"
        };
        var shared = Set(policy, "equipment.heavy", "heavy.shared");
        var specialized = Set(policy, "equipment.heavy", "heavy.form");
        specialized.Forms.Add("axe");
        specialized.Families.Remove("Idle");
        specialized.Families.Remove("Drop");
        var library = new PoseLibrary(policy, new[] { shared, specialized });
        resolved = library.ResolveCandidate(equipment, equipment.Id, Array.Empty<string>());
        Require(resolved.Count == 12 && resolved.Where(t => t.Family == "Swing").All(t => t.Id == specialized.Id),
            "exact form specialization wins");
        Require(resolved.Where(t => t.Family != "Swing").All(t => t.Id == shared.Id),
            "other families use applicable shared motion");
        equipment.Classification.Form = "hammer";
        Require(library.ResolveCandidate(equipment, equipment.Id, Array.Empty<string>()).All(t => t.Id == shared.Id),
            "unrelated form cannot consume specialized motion");
        equipment.Classification.Form = "axe";
        ExpectFailure(() => library.ResolveCandidate(equipment, equipment.Id, new[] { "Hit" }), "Invalid declared pose family");
        var collision = Set(policy, "equipment.heavy", "heavy.collision");
        ExpectFailure(() => new PoseLibrary(policy, new[] { shared, collision }), "Ambiguous pose mapping");
        var bad = Set(policy, "equipment.heavy", "heavy.invalid");
        bad.Forms.Add("not-a-form");
        ExpectFailure(() => new PoseLibrary(policy, new[] { bad }), "Invalid pose-set forms");
        bad = Set(policy, "avatar.grounded", "grounded.invalid");
        bad.Families["Idle"].RemoveAt(3);
        ExpectFailure(() => new PoseLibrary(policy, new[] { bad }), "requires at least 4 descriptive takes");
        bad = Set(policy, "avatar.grounded", "grounded.invalid");
        bad.Families["Idle"][0].Position!.Keys[1].Time = float.NaN;
        ExpectFailure(() => new PoseLibrary(policy, new[] { bad }), "Invalid normalized pose key times");
        bad = Set(policy, "avatar.grounded", "grounded.invalid");
        bad.Families["Idle"][0].Position!.Keys[1].Value = new() { 1, 2 };
        ExpectFailure(() => new PoseLibrary(policy, new[] { bad }), "Invalid vector key");
        bad = Set(policy, "avatar.grounded", "grounded.influence");
        bad.Families["Idle"][0].ReferenceInfluence = Influence(1);
        _ = new PoseLibrary(policy, new[] { bad });
        Require(
            bad.Families["Idle"][0].ReferenceInfluence != null,
            "reusable pose reference influence is not equipment-kind-owned");
        var optional = Set(policy, "equipment.ranged", "ranged.fixture");
        var bow = new AssetManifest
        {
            Version = 5,
            Id = "model.fixture-bow",
            Kind = "model",
            UnitRef = "voxel-store/model/fixture-bow",
            Classification = new AssetClassification
            {
                Domain = "combat",
                Role = "equipment",
                Morphology = "item",
                Form = "bow",
                Traits = new()
            },
            PoseProfile = "equipment.ranged"
        };
        ExpectFailure(() => new PoseLibrary(policy, new[] { optional }).ResolveCandidate(bow, bow.Id, new[] { "Aim" }),
            "Missing reusable pose");
        optional.Families["Aim"] = Takes("Aim", false);
        Require(new PoseLibrary(policy, new[] { optional }).ResolveCandidate(bow, bow.Id, new[] { "Aim" }).Count == 16,
            "declared optional family resolves complete takes");

        // Synthetic proof records exercise the gate; no production approval is created.
        Require(
            PoseWorkflow.ResolvePoseAuthorityRevision(
                new HeroVoxelLock
                {
                    HeroStudioRevision = "runtime-provider"
                }) == "runtime-provider",
            "legacy provider locks default pose authority to runtime revision");
        Require(
            PoseWorkflow.ResolvePoseAuthorityRevision(
                new HeroVoxelLock
                {
                    HeroStudioRevision = "runtime-provider-v2",
                    PoseAuthorityRevision = "reviewed-pose-provider"
                }) == "reviewed-pose-provider",
            "explicit pose authority is independent from runtime provider revision");
        var context = new PoseApprovalContext("fixture-provider", new string('a', 64), "fixture-adaptation.v1");
        var candidate = library.ResolveCandidate(equipment, equipment.Id, Array.Empty<string>());
        ExpectFailure(() => library.ResolveCandidate(equipment, "another.asset", Array.Empty<string>()),
            "explicitly selected exact candidate");
        ExpectFailure(() => library.ResolveForProduction(equipment, Array.Empty<string>(), context, Array.Empty<PoseApproval>()),
            "Missing or ambiguous approved pose evidence");
        var approvals = candidate.GroupBy(t => t.Family).Select(group =>
        {
            var first = group.First();
            return new PoseApproval
            {
                Version = PoseApproval.CurrentVersion, PoseSetId = first.Id, Revision = first.Revision,
                PoseSetSha256 = first.PoseSetSha256,
                PoseFingerprintSha256 = PoseApproval.Fingerprint(first.PoseSetSha256, context.AdaptationContract),
                PoseProfile = equipment.PoseProfile!,
                Form = equipment.Classification.Form, Family = first.Family,
                ProviderRevision = context.ProviderRevision, ProviderWorkflowSha256 = context.ProviderWorkflowSha256,
                AdaptationContract = context.AdaptationContract, ReviewedAssetId = "fixture.reviewed",
                CaptureReportSha256 = new string('b', 64), VisualReviewSha256 = new string('c', 64),
                Outcome = "PASS", ReviewedPoses = group.Select(t => t.Take.Name).ToList()
            };
        }).ToArray();
        Require(library.ResolveForProduction(equipment, Array.Empty<string>(), context, approvals).Count == 12,
            "current fixture review resolves production takes");
        var swingReview = approvals.Single(a => a.Family == "Swing");
        swingReview.Outcome = "FAIL";
        ExpectFailure(() => library.ResolveForProduction(equipment, Array.Empty<string>(), context, approvals),
            "Stale or incomplete");
        swingReview.Outcome = "PASS";
        swingReview.ReviewedPoses.RemoveAt(3);
        ExpectFailure(() => library.ResolveForProduction(equipment, Array.Empty<string>(), context, approvals),
            "Stale or incomplete");
        swingReview.ReviewedPoses.Add("Swing.Heavy");
        ExpectFailure(() => library.ResolveForProduction(equipment, Array.Empty<string>(),
            context with { AdaptationContract = "fixture-adaptation.v2" }, approvals), "Stale or incomplete");
        ExpectFailure(() => library.ResolveForProduction(
            equipment,
            Array.Empty<string>(),
            context with { ProviderRevision = "fixture-pose-authority-v2" },
            approvals), "Stale or incomplete");
        specialized.Revision++;
        ExpectFailure(() => library.ResolveForProduction(equipment, Array.Empty<string>(), context, approvals),
            "Stale or incomplete");
        specialized.Revision--;
        specialized.Families["Swing"][0].Duration += 0.1f;
        ExpectFailure(() => library.ResolveForProduction(equipment, Array.Empty<string>(), context, approvals),
            "Stale or incomplete");
        specialized.Families["Swing"][0].Duration -= 0.1f;
        equipment.Classification.Form = "hammer";
        ExpectFailure(() => library.ResolveForProduction(equipment, Array.Empty<string>(), context, approvals),
            "Missing or ambiguous");
        equipment.Classification.Form = "axe";
        Console.WriteLine("PASS: reusable pose library resolution, channel validation and approval authority");
    }

    private static PoseSet Set(PoseProfilePolicy policy, string profile, string id)
    {
        var result = new PoseSet { Version = 1, Revision = 1, Id = id, PoseProfile = profile };
        foreach (string family in policy.Profiles[profile].Required)
            result.Families.Add(family, Takes(family, family == "Drop"));
        return result;
    }

    private static List<PoseTake> Takes(string family, bool drop) =>
        Enumerable.Range(0, 4).Select(index => new PoseTake
        {
            Name = index switch
            {
                0 => family + ".Forward",
                1 => family + ".Reverse",
                2 => family + ".Wide",
                _ => family + ".Heavy"
            },
            Duration = 1,
            Choreography = "mechanical fixture only",
            TerminalIntent = drop ? "relative-settle" : family == "Collapse" ? "grounded-rest" : null,
            Position = new PoseVectorChannel
            {
                Keys = new()
                {
                    new() { Time = 0, Value = new() { 0, 0, 0 } },
                    new() { Time = 0.5f, Value = new() { 0, 0.1f * (index + 1), 0 } },
                    new() { Time = 1, Value = new() { 0, 0, 0 } }
                }
            },
            ReferenceInfluence = drop ? Influence(0) : null
        }).ToList();

    private static PoseScalarChannel Influence(float terminal) => new()
    {
        Keys = new()
        {
            new() { Time = 0, Value = 1 },
            new() { Time = 1, Value = terminal }
        }
    };

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void ExpectFailure(Action operation, string message)
    {
        try { operation(); }
        catch (InvalidDataException ex) when (ex.Message.Contains(message, StringComparison.Ordinal)) { return; }
        throw new InvalidOperationException($"Expected pose validation failure: {message}");
    }
}
