using VoxelStore.Tool;

internal static class AnimationTemplateTests
{
    internal static void Run(string root)
    {
        var policy = AnimationProfilePolicy.Load(root);
        _ = AnimationTemplateLibrary.Load(root, policy);
        AnimationTemplateFrameTests.Run();
        AnimationTemplateApplicatorTests.Run(root);
        AnimationTemplateSourceTests.Run();
        var grounded = new AssetManifest
        {
            Id = "fixture.avatar",
            Kind = "avatar",
            AnimationProfile = "avatar.grounded"
        };
        ExpectFailure(() => new AnimationTemplateLibrary(policy, Array.Empty<AnimationTemplateSet>())
            .ResolveCandidate(grounded, grounded.Id, Array.Empty<string>()), "Missing animation template");

        var generic = Set(policy, "avatar.grounded", "grounded.fixture");
        var resolved = new AnimationTemplateLibrary(policy, new[] { generic })
            .ResolveCandidate(grounded, grounded.Id, Array.Empty<string>());
        Require(resolved.Count == 20 && resolved.All(t => t.Id == generic.Id && t.Revision == 1),
            "all required grounded families resolve four takes");
        Require(resolved.All(t => t.Loop == policy.LoopFor(t.Family)),
            "template loop policy remains profile-owned");
        grounded.Kind = "equipment";
        ExpectFailure(() => new AnimationTemplateLibrary(policy, new[] { generic })
            .ResolveCandidate(grounded, grounded.Id, Array.Empty<string>()), "incompatible with kind/form");
        grounded.Kind = "avatar";
        var equipment = new AssetManifest
        {
            Id = "fixture.equipment",
            Kind = "equipment",
            Form = "axe",
            AnimationProfile = "equipment.heavy"
        };
        var shared = Set(policy, "equipment.heavy", "heavy.shared");
        var specialized = Set(policy, "equipment.heavy", "heavy.form");
        specialized.Forms.Add("axe");
        specialized.Families.Remove("Idle");
        specialized.Families.Remove("Drop");
        var library = new AnimationTemplateLibrary(policy, new[] { shared, specialized });
        resolved = library.ResolveCandidate(equipment, equipment.Id, Array.Empty<string>());
        Require(resolved.Count == 12 && resolved.Where(t => t.Family == "Attack").All(t => t.Id == specialized.Id),
            "exact form specialization wins");
        Require(resolved.Where(t => t.Family != "Attack").All(t => t.Id == shared.Id),
            "other families use applicable shared motion");
        equipment.Form = "hammer";
        Require(library.ResolveCandidate(equipment, equipment.Id, Array.Empty<string>()).All(t => t.Id == shared.Id),
            "unrelated form cannot consume specialized motion");
        equipment.Form = "axe";
        ExpectFailure(() => library.ResolveCandidate(equipment, equipment.Id, new[] { "Hit" }), "Invalid declared template family");
        var collision = Set(policy, "equipment.heavy", "heavy.collision");
        ExpectFailure(() => new AnimationTemplateLibrary(policy, new[] { shared, collision }), "Ambiguous template mapping");
        var bad = Set(policy, "equipment.heavy", "heavy.invalid");
        bad.Forms.Add("not-a-form");
        ExpectFailure(() => new AnimationTemplateLibrary(policy, new[] { bad }), "Invalid template forms");
        bad = Set(policy, "avatar.grounded", "grounded.invalid");
        bad.Families["Idle"].RemoveAt(3);
        ExpectFailure(() => new AnimationTemplateLibrary(policy, new[] { bad }), "Missing template take");
        bad = Set(policy, "avatar.grounded", "grounded.invalid");
        bad.Families["Idle"][0].Position!.Keys[1].Time = float.NaN;
        ExpectFailure(() => new AnimationTemplateLibrary(policy, new[] { bad }), "Invalid normalized template key times");
        bad = Set(policy, "avatar.grounded", "grounded.invalid");
        bad.Families["Idle"][0].Position!.Keys[1].Value = new() { 1, 2 };
        ExpectFailure(() => new AnimationTemplateLibrary(policy, new[] { bad }), "Invalid vector key");
        bad = Set(policy, "avatar.grounded", "grounded.invalid");
        bad.Families["Idle"][0].ReferenceInfluence = Influence(1);
        ExpectFailure(() => new AnimationTemplateLibrary(policy, new[] { bad }), "equipment-only");
        var optional = Set(policy, "equipment.magical", "magical.fixture");
        var staff = new AssetManifest
        {
            Id = "fixture.staff", Kind = "equipment", Form = "staff", AnimationProfile = "equipment.magical"
        };
        ExpectFailure(() => new AnimationTemplateLibrary(policy, new[] { optional }).ResolveCandidate(staff, staff.Id, new[] { "Cast" }),
            "Missing animation template");
        optional.Families["Cast"] = Takes("Cast", false);
        Require(new AnimationTemplateLibrary(policy, new[] { optional }).ResolveCandidate(staff, staff.Id, new[] { "Cast" }).Count == 16,
            "declared optional family resolves complete takes");

        // Synthetic proof records exercise the gate; no production approval is created.
        var context = new AnimationTemplateApprovalContext("fixture-provider", new string('a', 64), "fixture-adaptation.v1");
        var candidate = library.ResolveCandidate(equipment, equipment.Id, Array.Empty<string>());
        ExpectFailure(() => library.ResolveCandidate(equipment, "another.asset", Array.Empty<string>()),
            "explicitly selected exact candidate");
        ExpectFailure(() => library.ResolveForProduction(equipment, Array.Empty<string>(), context, Array.Empty<AnimationTemplateApproval>()),
            "Missing or ambiguous approved template evidence");
        var approvals = candidate.GroupBy(t => t.Family).Select(group =>
        {
            var first = group.First();
            return new AnimationTemplateApproval
            {
                Version = 1, TemplateId = first.Id, Revision = first.Revision,
                TemplateSha256 = first.TemplateSha256, Profile = equipment.AnimationProfile!,
                Form = equipment.Form, Family = first.Family,
                ProviderRevision = context.ProviderRevision, ProviderWorkflowSha256 = context.ProviderWorkflowSha256,
                AdaptationContract = context.AdaptationContract, ReviewedAssetId = "fixture.reviewed",
                CaptureReportSha256 = new string('b', 64), VisualReviewSha256 = new string('c', 64),
                Outcome = "PASS", ReviewedClips = group.Select(t => t.Take.Name).ToList()
            };
        }).ToArray();
        Require(library.ResolveForProduction(equipment, Array.Empty<string>(), context, approvals).Count == 12,
            "current fixture review resolves production takes");
        var attackReview = approvals.Single(a => a.Family == "Attack");
        attackReview.Outcome = "FAIL";
        ExpectFailure(() => library.ResolveForProduction(equipment, Array.Empty<string>(), context, approvals),
            "Stale or incomplete");
        attackReview.Outcome = "PASS";
        attackReview.ReviewedClips.RemoveAt(3);
        ExpectFailure(() => library.ResolveForProduction(equipment, Array.Empty<string>(), context, approvals),
            "Stale or incomplete");
        attackReview.ReviewedClips.Add("Attack.V3");
        ExpectFailure(() => library.ResolveForProduction(equipment, Array.Empty<string>(),
            context with { AdaptationContract = "fixture-adaptation.v2" }, approvals), "Stale or incomplete");
        specialized.Revision++;
        ExpectFailure(() => library.ResolveForProduction(equipment, Array.Empty<string>(), context, approvals),
            "Stale or incomplete");
        specialized.Revision--;
        specialized.Families["Attack"][0].Duration += 0.1f;
        ExpectFailure(() => library.ResolveForProduction(equipment, Array.Empty<string>(), context, approvals),
            "Stale or incomplete");
        specialized.Families["Attack"][0].Duration -= 0.1f;
        equipment.Form = "hammer";
        ExpectFailure(() => library.ResolveForProduction(equipment, Array.Empty<string>(), context, approvals),
            "Missing or ambiguous");
        equipment.Form = "axe";
        Console.WriteLine("PASS: animation template library resolution, channel validation and approval authority");
    }

    private static AnimationTemplateSet Set(AnimationProfilePolicy policy, string profile, string id)
    {
        var result = new AnimationTemplateSet { Version = 1, Revision = 1, Id = id, Profile = profile };
        foreach (string family in policy.Profiles[profile].Required)
            result.Families.Add(family, Takes(family, family == "Drop"));
        return result;
    }

    private static List<AnimationTemplateTake> Takes(string family, bool drop) =>
        Enumerable.Range(0, 4).Select(index => new AnimationTemplateTake
        {
            Name = index == 0 ? family : $"{family}.V{index}",
            Duration = 1,
            Choreography = "mechanical fixture only",
            TerminalIntent = drop ? "relative-settle" : family == "Death" ? "grounded-rest" : null,
            Position = new AnimationTemplateVectorChannel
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

    private static AnimationTemplateScalarChannel Influence(float terminal) => new()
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
        throw new InvalidOperationException($"Expected template validation failure: {message}");
    }
}
