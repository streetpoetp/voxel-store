using Hero.Voxel.Tool;
using VoxelStore.Tool;

internal static class PoseProfileTests
{
    private const string PartName = "Body";

    internal static void Run(string root)
    {
        var policy = PoseProfilePolicy.Load(root);
        foreach (var (id, profile) in policy.Profiles)
        {
            var asset = new AssetManifest
            {
                Version = 5,
                Id = "model.fixture-" + id.Replace('.', '-'),
                Kind = "model",
                UnitRef = "voxel-store/model/fixture-" + id.Replace('.', '-'),
                Classification = new AssetClassification
                {
                    Domain = profile.Domain,
                    Role = profile.Role,
                    Morphology = profile.Morphologies.First(),
                    Form = profile.Forms.FirstOrDefault(),
                    Traits = new()
                },
                PoseProfile = id
            };
            var clips = profile.Required.SelectMany(family => FourTakes(policy, family)).ToArray();
            var result = PoseProfileCoverage.Evaluate(policy, asset, clips);
            Require(result.Complete && result.RequiredClips.Count == profile.Required.Count * 4, id + " has four takes per family");
            var missing = PoseProfileCoverage.Evaluate(policy, asset, clips.SkipLast(1).ToArray());
            Require(
                !missing.Complete &&
                missing.MissingClips.Single().Contains(
                    clips[^1].Family!,
                    StringComparison.Ordinal) &&
                missing.MissingClips.Single().Contains(
                    "found 3",
                    StringComparison.Ordinal),
                id + " identifies an incomplete explicit family");
        }

        var equipment = new AssetManifest
        {
            Version = 5,
            Id = "model.fixture-axe-01",
            Kind = "model",
            UnitRef = "voxel-store/model/fixture-axe-01",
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
        var baseline = policy.Resolve(equipment).Required.SelectMany(f => FourTakes(policy, f)).ToArray();
        var forbidden = PoseProfileCoverage.Evaluate(policy, equipment,
            baseline.Concat(new[]
            {
                Clip("Hit", "Hit.Short", false, 0),
                Clip("Death", "Death.Fall", false, 0),
                Clip("WalkForward", "WalkForward.Steady", true, 0)
            }).ToArray());
        Require(forbidden.InvalidClips.Count == 3 && !forbidden.Complete, "irrelevant equipment motions rejected");
        var malformed = PoseProfileCoverage.Evaluate(policy, equipment,
            baseline.Append(Clip("Swing", "Swing.V2", false, 0)).ToArray());
        Require(malformed.InvalidClips.Count == 1 && !malformed.Complete, "ordinal alias rejected");
        var wrongLoop = PoseProfileCoverage.Evaluate(policy, equipment,
            Replace(baseline, "Idle.Wide", clip => clip with { Loop = false }));
        Require(wrongLoop.InvalidClips.Single().Contains("loop policy"), "profile determines looping");
        policy.Families.Add(
            "Commit.Left",
            new PoseFamilyPolicy { Loop = false });
        policy.Profiles["equipment.heavy"].Optional.Add("Commit.Left");
        var dottedFamily = PoseProfileCoverage.Evaluate(
            policy,
            equipment,
            baseline.Concat(
                FourTakes(policy, "Commit.Left")).ToArray());
        Require(
            dottedFamily.Complete,
            "dotted pose family is opaque, profile-owned, and requires descriptive takes");

        var ranged = new AssetManifest
        {
            Version = 5,
            Id = "model.fixture-bow-01",
            Kind = "model",
            UnitRef = "voxel-store/model/fixture-bow-01",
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
        var rangedBaseline =
            policy.Resolve(ranged).Required
                .SelectMany(f => FourTakes(policy, f))
                .ToArray();
        var optional = PoseProfileCoverage.Evaluate(
            policy,
            ranged,
            rangedBaseline.Append(
                Clip("Aim", "Aim.Forward", true, 0)).ToArray());
        Require(
            optional.MissingClips.Single().Contains(
                "Aim",
                StringComparison.Ordinal) &&
            optional.MissingClips.Single().Contains(
                "found 1",
                StringComparison.Ordinal),
            "optional motion is complete or absent");
        Require(PoseProfileCoverage.Evaluate(policy, ranged, rangedBaseline.Concat(FourTakes(policy, "Aim")).ToArray()).Complete,
            "complete allowed optional motion accepted");
        Require(!PoseProfileCoverage.Evaluate(policy, equipment, baseline.Concat(FourTakes(policy, "Aim")).ToArray()).Complete,
            "optional family not allowed on unrelated form");

        var part = new CompiledPart(PartName, null, "opaque",
            new CompiledTransform(new Int3(0, 0, 0)), new Float3(0, 0, 0),
            new Int3(1, 1, 1), new[] { new VoxelCell(0, 0, 0, 0) });
        var model = new VoxelCompilation("AnimationFixture", 8, Array.Empty<PaletteEntry>(), new[] { part },
            Array.Empty<CompiledSocket>(), baseline) { AssemblyOrigin = new CompiledAssemblyOrigin(PartName) };

        PoseProfileQuality Quality(CompiledAnimationClip[] clips) =>
            PoseProfileQuality.Evaluate(policy, equipment, model with { Animations = clips });

        Require(Quality(baseline).Complete, "distinct finite sampled trajectories and reference channels pass mechanical checks");
        var swing = baseline.Single(c => c.Name == "Swing.Forward");
        var durationOnly = Quality(Replace(baseline, "Swing.Reverse", _ => swing with { Name = "Swing.Reverse", Duration = 2f }));
        Require(durationOnly.DuplicateTakes.Any(x => x.Contains("Swing.Reverse duplicates Swing.Forward")), "duration-only takes rejected");
        var rekeyed = swing with
        {
            Name = "Swing.Reverse",
            Tracks = new[] { swing.Tracks[0] with { Position = Channel(
                (0, new Float3(0, 0, 0)), (.25f, new Float3(1, 0, 0)), (.5f, new Float3(2, 0, 0)),
                (.75f, new Float3(1, 0, 0)), (1, new Float3(0, 0, 0))) } }
        };
        Require(Quality(Replace(baseline, "Swing.Reverse", _ => rekeyed)).DuplicateTakes.Any(x => x.Contains("Swing.Reverse duplicates Swing.Forward")),
            "equivalent rekeyed motion rejected");
        var variant = baseline.Single(c => c.Name == "Swing.Wide");
        Require(Quality(Replace(baseline, "Swing.Heavy", _ => variant with { Name = "Swing.Heavy" })).DuplicateTakes
            .Any(x =>
                x.Contains("Swing.Wide", StringComparison.Ordinal) &&
                x.Contains("Swing.Heavy", StringComparison.Ordinal) &&
                x.Contains("duplicates", StringComparison.Ordinal)),
            "peer-take duplicates rejected");
        var noOp = Quality(Replace(baseline, "Swing.Wide", clip => clip with { Tracks = Array.Empty<CompiledAnimationTrack>() }));
        Require(noOp.InvalidTakes.Any(x => x.Contains("no authored motion")), "no-op rejected");
        var brokenSeam = Quality(Replace(baseline, "Idle.Reverse", clip => clip with
        {
            Tracks = new[] { clip.Tracks[0] with { Position = Channel((0, new Float3(0, 0, 0)), (1, new Float3(2, 0, 0))) } }
        }));
        Require(brokenSeam.InvalidTakes.Any(x => x.Contains("loop seam")), "unclosed loop rejected");
        var zeroScale = Quality(Replace(baseline, "Drop.Reverse", clip => clip with
        {
            Tracks = new[] { clip.Tracks[0] with { Scale = Channel((0, new Float3(1, 1, 1)), (1, new Float3(0, 0, 0))) } }
        }));
        Require(zeroScale.InvalidTakes.Any(x => x.Contains("unsupported")), "singular pose rejected");
        Require(
            Quality(
                Replace(
                    baseline,
                    "Drop.Reverse",
                    clip => clip with
                    {
                        ReferenceInfluence = null
                    }))
                .Complete,
            "pose-family spelling does not require reference-influence behavior");
        var detached = swing with
        {
            Name = "Swing.Reverse",
            ReferenceInfluence =
                Influence(
                    (0, 1),
                    (.25f, 0),
                    (.75f, 0),
                    (1, 0))
        };
        Require(
            Quality(
                Replace(
                    baseline,
                    "Swing.Reverse",
                    _ => detached))
                .Complete,
            "authored reference influence is validated as data rather than inferred from the pose-family name");
        Require(
            Quality(
                Replace(
                    baseline,
                    "Swing.Reverse",
                    _ => detached with
                    {
                        ReferenceInfluence =
                            Influence(
                                (0, 1),
                                (.25f, -0.1f),
                                (1, 0))
                    }))
                .InvalidTakes.Any(
                    x => x.Contains(
                        "invalid reference-influence",
                        StringComparison.Ordinal)),
            "mechanically invalid reference influence is rejected independent of pose-family spelling");

        var avatarAsset = new AssetManifest
        {
            Version = 5,
            Id = "model.avatar-fixture",
            Kind = "model",
            UnitRef = "voxel-store/model/avatar-fixture",
            Classification = new AssetClassification
            {
                Domain = "combat",
                Role = "actor",
                Morphology = "humanoid",
                Traits = new()
            },
            PoseProfile = "avatar.grounded"
        };
        CompiledAnimationClip[] avatarClips = policy.Resolve(avatarAsset).Required
            .SelectMany(f => FourTakes(policy, f))
            .ToArray();
        VoxelCompilation avatarModel = model with
        {
            Name = "AvatarAnimationFixture",
            Animations = avatarClips
        };
        IReadOnlyList<StoreEngine.CompatibilitySample> samples =
            StoreEngine.BuildCompatibilitySamples(avatarModel, model);
        Require(
            avatarClips.All(clip => samples.Any(sample => sample.BodyClip == clip.Name)),
            "every authored body take receives compatibility coverage");
        Require(
            baseline.All(clip => samples.Any(sample => sample.EquipmentClip == clip.Name)),
            "every authored equipment take receives compatibility coverage");
        string releasedPose = baseline
            .First(clip =>
                clip.ReferenceInfluence != null &&
                clip.ReferenceInfluence.Keys.Any(
                    key => key.Value < 0.9999f))
            .Name;
        Require(
            samples.Any(sample =>
                sample.Label == "moving-reference:" + releasedPose &&
                sample.EquipmentClip == releasedPose),
            "reference-release pairing is driven by authored influence rather than pose-family spelling");
        Require(
            !samples.Any(sample =>
                sample.Label.StartsWith(
                    "death-drop:",
                    StringComparison.Ordinal)),
            "compatibility planning does not infer cross-model Death/Drop relationships");
        Require(
            samples.Count < avatarClips.Length * baseline.Length,
            "compatibility planning avoids a Cartesian product of authored takes");
        Require(
            samples.Any(sample =>
                sample.BodyPhase != sample.EquipmentPhase),
            "independent clip phases are represented");
        try
        {
            _ = StoreEngine.BuildCompatibilitySamples(
                avatarModel,
                model with
                {
                        Animations = baseline
                        .Where(clip => clip.Family != "Idle")
                        .ToArray()
                });
            throw new InvalidOperationException(
                "missing Idle family must fail compatibility planning");
        }
        catch (InvalidDataException ex)
        {
            Require(
                ex.Message.Contains("Idle", StringComparison.Ordinal),
                "missing family reports its identity");
        }
    }

    private static IEnumerable<CompiledAnimationClip> FourTakes(PoseProfilePolicy policy, string family)
    {
        string[] names =
        {
            family + ".Forward",
            family + ".Reverse",
            family + ".Wide",
            family + ".Heavy"
        };
        for (int i = 0; i < names.Length; i++)
            yield return Clip(
                family,
                names[i],
                policy.LoopFor(family),
                i);
    }

    private static CompiledAnimationClip Clip(
        string family,
        string name,
        bool loop,
        int variant)
    {
        Float3[] directions = { new(2, 0, 0), new(0, 2, 0), new(0, 0, 2), new(-2, 0, 0) };
        bool drop = family == "Drop";
        return new CompiledAnimationClip(name, 1f, loop,
            new[] { new CompiledAnimationTrack(PartName, Channel(
                (0, new Float3(0, 0, 0)), (.5f, directions[variant]), (1, drop ? new Float3(0, 0, -3) : new Float3(0, 0, 0))), null, null) })
        {
            Family = family,
            ReferenceInfluence = drop ? Influence((0, 1), (.5f, 0), (1, 0)) : null
        };
    }

    private static CompiledAnimationVectorChannel Channel(params (float Time, Float3 Value)[] keys) =>
        new(CompiledAnimationInterpolation.Linear, keys.Select(key => new CompiledAnimationVectorKey(key.Time, key.Value)).ToArray());
    private static CompiledAnimationScalarChannel Influence(params (float Time, float Value)[] keys) =>
        new(CompiledAnimationInterpolation.Linear, keys.Select(key => new CompiledAnimationScalarKey(key.Time, key.Value)).ToArray());
    private static CompiledAnimationClip[] Replace(CompiledAnimationClip[] source, string name, Func<CompiledAnimationClip, CompiledAnimationClip> map) =>
        source.Select(clip => clip.Name == name ? map(clip) : clip).ToArray();
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
