using System.Numerics;
using Hero.Voxel.Tool;
using VoxelStore.Tool;

internal static class PoseApplicatorTests
{
    internal static void Run(string root)
    {
        var palette = new PaletteSpec { Version = 1, Colors = new() { ["stone"] = "#778899" } };
        var asset = new AssetManifest { Id = "fixture.avatar", Kind = "avatar" };
        VoxelSpecDocument Fixture(int factor, int vpu, bool equipment = false) => new()
        {
            Name = "TemplateFixture",
            VoxelsPerUnit = vpu,
            AssemblyOrigin = new AssemblyOriginSpec { Part = "Body" },
            Parts = new()
            {
                new PartSpec
                {
                    Part = "Body", Pivot = new float[] { 2 * factor, factor, factor },
                    Voxels = new()
                    {
                        new PrimitiveSpec
                        {
                            Box = new BoxSpec { Min = new[] { factor, 0, 0 }, Size = new[] { 4 * factor, 3 * factor, 8 * factor }, Color = "stone" }
                        }
                    }
                }
            },
            Sockets = equipment ? new()
            {
                new SocketSpec { Socket = "Mount", Parent = "Body", Transform = new() { Translate = new[] { 2 * factor, factor, factor } } }
            } : null
        };

        var take = new PoseTake
        {
            Name = "Attack", Duration = 0.7f, Choreography = "geometry fixture",
            Position = new()
            {
                Keys = new()
                {
                    new() { Time = 0, Value = new() { 0, 0, 0 } },
                    new() { Time = 0.5f, Value = new() { 0.5f, 0.25f, 0.5f } },
                    new() { Time = 1, Value = new() { 0, 0, 0 } }
                }
            }
        };
        var resolved = new ResolvedPose("fixture", 1, "Attack", false, "fixture", take);

        Vector3 CheckAvatar(VoxelSpecDocument spec, int factor)
        {
            var compiled = VoxelSpecCompiler.Compile(spec, palette);
            var geometry = PoseGeometry.Resolve(asset, compiled);
            Near(geometry.Pivot, new Vector3(2, 1, 1) * factor, "noncentral pivot retained");
            Near(geometry.Min, new Vector3(-1, -1, -1) * factor, "occupied bounds relative to assembly origin");
            Near(geometry.Max, new Vector3(3, 2, 7) * factor, "occupied bounds include full cells");
            Near(geometry.TranslationScaleInVoxels, new Vector3(4, 8, 8) * factor, "avatar width and height scales");
            var clip = PoseApplicator.Materialize(geometry, spec, palette, resolved);
            spec.Animations = new() { clip };
            compiled = VoxelSpecCompiler.Compile(spec, palette);
            var pose = VoxelCompiledPoseEvaluator.Evaluate(compiled, compiled.Animations.Single(), 0.5f);
            Near(pose.PartPoses.Single().Position, new Vector3(2, -4, 2) * factor, "adapted semantic source translation");
            return pose.GetPartModelMatrix(0).Translation;
        }
        var small = CheckAvatar(Fixture(1, 8), 1);
        Near(CheckAvatar(Fixture(2, 16), 2), small, "equivalent world dimensions with different VPU");
        Near(CheckAvatar(Fixture(2, 8), 2), small * 2, "larger world geometry scales motion");

        var model = new AssetManifest
        {
            Id = "model.fixture-humanoid",
            Kind = "model",
            Classification = new()
            {
                Morphology = "humanoid"
            }
        };
        VoxelSpecDocument modelSpec = Fixture(1, 8);
        VoxelCompilation modelCompiled =
            VoxelSpecCompiler.Compile(
                modelSpec,
                palette);
        PoseGeometry modelGeometry =
            PoseGeometry.Resolve(
                model,
                modelCompiled);
        Near(
            modelGeometry.TranslationScaleInVoxels,
            new Vector3(4, 8, 8),
            "general model width and height scales");
        Near(
            modelGeometry.Pivot,
            new Vector3(2, 1, 1),
            "general model retains authored Body pivot");

        var equipment = new AssetManifest
        {
            Id = "fixture.equipment", Kind = "equipment", Attachment = new() { Anchor = "Mount" }
        };
        var equipmentSpec = Fixture(1, 8, equipment: true);
        var equipmentCompiled = VoxelSpecCompiler.Compile(equipmentSpec, palette);
        var equipmentGeometry = PoseGeometry.Resolve(equipment, equipmentCompiled);
        Near(equipmentGeometry.MountPosition ?? throw new InvalidOperationException("Missing Mount"),
            equipmentGeometry.BindPosition, "equipment actual Mount pivot");
        Near(equipmentGeometry.TranslationScaleInVoxels, new Vector3(8), "equipment length scales every direction");

        PoseVectorChannel Hold(Vector3 first, Vector3 last) => new()
        {
            Keys = new()
            {
                new() { Time = 0, Value = new() { first.X, first.Y, first.Z } },
                new() { Time = 0.75f, Value = new() { last.X, last.Y, last.Z } },
                new() { Time = 1, Value = new() { last.X, last.Y, last.Z } }
            }
        };
        PoseScalarChannel Release(float end) => new()
        {
            Keys = new()
            {
                new() { Time = 0, Value = 1 },
                new() { Time = 0.5f, Value = 0 },
                new() { Time = 0.75f, Value = end },
                new() { Time = 1, Value = end }
            }
        };
        VoxelCompilation Apply(VoxelSpecDocument spec, PoseGeometry geometry, PoseTake motion)
        {
            spec.Animations = new() { PoseApplicator.Materialize(geometry, spec, palette,
                resolved with { Family = motion.Name, Take = motion }) };
            return VoxelSpecCompiler.Compile(spec, palette);
        }
        float Lowest(VoxelCompilation compiled, float phase) =>
            PoseGeometry.OccupiedBounds(compiled.Parts.Single(),
                VoxelCompiledPoseEvaluator.Evaluate(compiled, compiled.Animations.Single(), phase)
                    .GetPartVoxelMatrix(0)).Min.Z;
        void NearScalar(float actual, float expected, string message) =>
            Near(new Vector3(actual), new Vector3(expected), message);

        var collapseSpec = Fixture(1, 8);
        var collapseGeometry = PoseGeometry.Resolve(asset, VoxelSpecCompiler.Compile(collapseSpec, palette));
        var collapse = new PoseTake
        {
            Name = "Death", Duration = 1, Choreography = "grounded terminal fixture",
            TerminalIntent = "grounded-rest",
            Position = Hold(Vector3.Zero, new Vector3(0, 0, 0.25f)),
            Rotation = Hold(Vector3.Zero, new Vector3(90, 0, 0))
        };
        var collapsed = Apply(collapseSpec, collapseGeometry, collapse);
        NearScalar(Lowest(collapsed, 1), collapseGeometry.Min.Z, "grounded terminal occupied support");
        NearScalar(Lowest(collapsed, 0.75f), collapseGeometry.Min.Z, "grounded terminal hold");
        foreach (float phase in Enumerable.Range(0, 65).Select(i => i / 64f))
            NearScalar(Lowest(collapsed, phase), collapseGeometry.Min.Z, "grounded support at sampled phase");
        var collapsePose = VoxelCompiledPoseEvaluator.Evaluate(collapsed, collapsed.Animations.Single(), 1);
        Near(collapsePose.PartPoses.Single().Scale, Vector3.One, "ground alignment never compresses model");

        var spectral = new PoseTake
        {
            Name = "Death", Duration = 1, Choreography = "spectral terminal fixture",
            TerminalIntent = "spectral", Position = Hold(Vector3.Zero, new Vector3(0, 0.5f, 0)),
            Scale = Hold(Vector3.One, new Vector3(0.25f))
        };
        var spectralCompiled = Apply(collapseSpec, collapseGeometry, spectral);
        var spectralPose = VoxelCompiledPoseEvaluator.Evaluate(spectralCompiled, spectralCompiled.Animations.Single(), 1);
        Near(spectralPose.PartPoses.Single().Scale, new Vector3(0.25f), "positive spectral scale");
        NearScalar(spectralPose.PartPoses.Single().Position.Z, 4, "spectral ascent remains ungrounded");

        var drop = new PoseTake
        {
            Name = "Drop", Duration = 1, Choreography = "relative settle fixture",
            TerminalIntent = "relative-settle",
            Position = Hold(Vector3.Zero, new Vector3(0, -0.5f, 0.2f)),
            Rotation = Hold(Vector3.Zero, new Vector3(90, 0, 0)),
            ReferenceInfluence = Release(0)
        };
        var dropped = Apply(equipmentSpec, equipmentGeometry, drop);
        NearScalar(Lowest(dropped, 1), equipmentGeometry.Min.Z - 4, "relative equipment support plane");
        NearScalar(Lowest(dropped, 0.75f), equipmentGeometry.Min.Z - 4, "equipment settles without endpoint snap");
        NearScalar(StoreEngine.SampleReferenceInfluence(dropped.Animations.Single(), 0), 1, "Drop starts attached");
        NearScalar(StoreEngine.SampleReferenceInfluence(dropped.Animations.Single(), 1), 0, "Drop finishes released");
        take.ReferenceInfluence = Release(1);
        var attack = Apply(equipmentSpec, equipmentGeometry, take);
        NearScalar(StoreEngine.SampleReferenceInfluence(attack.Animations.Single(), 0), 1, "Attack starts attached");
        NearScalar(StoreEngine.SampleReferenceInfluence(attack.Animations.Single(), 0.5f), 0, "Attack releases");
        NearScalar(StoreEngine.SampleReferenceInfluence(attack.Animations.Single(), 1), 1, "Attack returns");

        equipmentSpec.Sockets![0].Transform!.Translate![0]++;
        try
        {
            _ = PoseGeometry.Resolve(equipment, VoxelSpecCompiler.Compile(equipmentSpec, palette));
            throw new InvalidOperationException("Mismatched Mount must be rejected.");
        }
        catch (InvalidDataException ex) when (ex.Message.Contains("Mount must coincide", StringComparison.Ordinal)) { }

        // Exercise the real catalog against the same provider geometry contract.
        var provider = new HeroVoxelProvider(root);
        var assets = new StoreEngine(root).DiscoverAssets();
        foreach (var record in assets)
        {
            var compiled = provider.Compile(record, writeGenerated: false).Compilation;
            _ = PoseGeometry.Resolve(record.Manifest, compiled);
        }
        Console.WriteLine("PASS: geometry-aware pose composition uses actual occupied bounds, VPU, pivot and Mount");
        Console.WriteLine("PASS: grounded terminal contact, spectral scale and relative equipment release/settle");
    }

    private static void Near(Vector3 actual, Vector3 expected, string message)
    {
        if (Vector3.Distance(actual, expected) > 0.0001f)
            throw new InvalidOperationException($"{message}: expected {expected}, actual {actual}");
    }
}
