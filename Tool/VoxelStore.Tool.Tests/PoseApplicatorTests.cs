using System.Numerics;
using Hero.Voxel.Tool;
using VoxelStore.Tool;

internal static class PoseApplicatorTests
{
    internal static void Run(string root)
    {
        var palette = new PaletteSpec { Version = 1, Colors = new() { ["stone"] = "#778899" } };
        var asset = new AssetManifest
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
            }
        };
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
                Domain = "combat",
                Role = "actor",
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

        VoxelSpecDocument multipartModelSpec = Fixture(1, 8);
        multipartModelSpec.Parts!.Add(
            new PartSpec
            {
                Part = "Hand.Right",
                Parent = "Body",
                Transform = new TransformSpec
                {
                    Translate = new[] { 3, 1, 3 }
                },
                Pivot = new float[] { 0, 0, 0 },
                Voxels = new()
                {
                    new PrimitiveSpec
                    {
                        Box = new BoxSpec
                        {
                            Min = new[] { 0, 0, 0 },
                            Size = new[] { 2, 2, 2 },
                            Color = "stone"
                        }
                    }
                }
            });
        VoxelCompilation multipartModelCompiled =
            VoxelSpecCompiler.Compile(
                multipartModelSpec,
                palette);
        PoseGeometry multipartGeometry =
            PoseGeometry.Resolve(
                model,
                multipartModelCompiled);
        Require(
            multipartGeometry.PartName == "Body" &&
            multipartGeometry.PartIndex ==
                multipartModelCompiled.Parts
                    .Select((part, index) => (part, index))
                    .Single(item => item.part.Name == "Body")
                    .index,
            "multipart general model pose authority must resolve canonical Body by assembly identity rather than part count/order");

        var missingOrigin = new VoxelCompilation(
            "MissingOrigin",
            8,
            multipartModelCompiled.Palette,
            multipartModelCompiled.Parts,
            multipartModelCompiled.Sockets,
            multipartModelCompiled.Animations);
        ExpectInvalid(
            () => PoseGeometry.Resolve(model, missingOrigin),
            "assemblyOrigin Body");

        VoxelSpecDocument transformedRootSpec = Fixture(1, 8);
        transformedRootSpec.Parts![0].Transform =
            new TransformSpec { Translate = new[] { 1, 0, 0 } };
        ExpectInvalid(
            () => PoseGeometry.Resolve(
                model,
                VoxelSpecCompiler.Compile(
                    transformedRootSpec,
                    palette)),
            "untransformed Body root");

        VoxelSpecDocument singleEquivalent = new()
        {
            Name = "SingleEquivalent",
            VoxelsPerUnit = 8,
            AssemblyOrigin = new AssemblyOriginSpec { Part = "Body" },
            Parts = new()
            {
                new PartSpec
                {
                    Part = "Body",
                    Pivot = new float[] { 0, 0, 0 },
                    Voxels = new()
                    {
                        new PrimitiveSpec
                        {
                            Box = new BoxSpec
                            {
                                Min = new[] { 0, 0, 0 },
                                Size = new[] { 4, 4, 4 },
                                Color = "stone"
                            }
                        },
                        new PrimitiveSpec
                        {
                            Box = new BoxSpec
                            {
                                Min = new[] { 4, 0, 0 },
                                Size = new[] { 2, 2, 2 },
                                Color = "stone"
                            }
                        }
                    }
                }
            }
        };
        VoxelSpecDocument multipartEquivalent = new()
        {
            Name = "MultipartEquivalent",
            VoxelsPerUnit = 8,
            AssemblyOrigin = new AssemblyOriginSpec { Part = "Body" },
            Parts = new()
            {
                new PartSpec
                {
                    Part = "Body",
                    Pivot = new float[] { 0, 0, 0 },
                    Voxels = new()
                    {
                        new PrimitiveSpec
                        {
                            Box = new BoxSpec
                            {
                                Min = new[] { 0, 0, 0 },
                                Size = new[] { 4, 4, 4 },
                                Color = "stone"
                            }
                        }
                    }
                },
                new PartSpec
                {
                    Part = "Hand.Right",
                    Parent = "Body",
                    Transform = new TransformSpec
                    {
                        Translate = new[] { 4, 0, 0 }
                    },
                    Pivot = new float[] { 0, 0, 0 },
                    Voxels = new()
                    {
                        new PrimitiveSpec
                        {
                            Box = new BoxSpec
                            {
                                Min = new[] { 0, 0, 0 },
                                Size = new[] { 2, 2, 2 },
                                Color = "stone"
                            }
                        }
                    }
                }
            }
        };
        PoseGeometry singleEquivalentGeometry = PoseGeometry.Resolve(
            model,
            VoxelSpecCompiler.Compile(singleEquivalent, palette));
        PoseGeometry multipartEquivalentGeometry = PoseGeometry.Resolve(
            model,
            VoxelSpecCompiler.Compile(multipartEquivalent, palette));
        Near(
            multipartEquivalentGeometry.Min,
            singleEquivalentGeometry.Min,
            "part split preserves occupied minimum");
        Near(
            multipartEquivalentGeometry.Max,
            singleEquivalentGeometry.Max,
            "part split preserves occupied maximum");
        Near(
            multipartEquivalentGeometry.TranslationScaleInVoxels,
            singleEquivalentGeometry.TranslationScaleInVoxels,
            "part split preserves pose adaptation scale");

        AnimationClipSpec singleEquivalentClip =
            PoseApplicator.Materialize(
                singleEquivalentGeometry,
                singleEquivalent,
                palette,
                resolved);
        AnimationClipSpec multipartEquivalentClip =
            PoseApplicator.Materialize(
                multipartEquivalentGeometry,
                multipartEquivalent,
                palette,
                resolved);
        Require(
            singleEquivalentClip.Tracks is { Count: 1 } &&
            multipartEquivalentClip.Tracks is { Count: 1 } &&
            singleEquivalentClip.Tracks[0].Part == "Body" &&
            multipartEquivalentClip.Tracks[0].Part == "Body",
            "single and multipart models must generate exactly one Body pose track");

        singleEquivalent.Animations = new() { singleEquivalentClip };
        multipartEquivalent.Animations = new() { multipartEquivalentClip };
        VoxelCompilation singleEquivalentCompiled =
            VoxelSpecCompiler.Compile(singleEquivalent, palette);
        VoxelCompilation multipartEquivalentCompiled =
            VoxelSpecCompiler.Compile(multipartEquivalent, palette);
        for (int i = 0; i <= 8; i++)
        {
            float phase = i / 8f;
            VoxelCompiledPoseEvaluation singlePose =
                VoxelCompiledPoseEvaluator.Evaluate(
                    singleEquivalentCompiled,
                    singleEquivalentCompiled.Animations.Single(),
                    phase);
            VoxelCompiledPoseEvaluation multipartPose =
                VoxelCompiledPoseEvaluator.Evaluate(
                    multipartEquivalentCompiled,
                    multipartEquivalentCompiled.Animations.Single(),
                    phase);
            Near(
                multipartPose.PartPoses[
                    multipartEquivalentGeometry.PartIndex].Position,
                singlePose.PartPoses[
                    singleEquivalentGeometry.PartIndex].Position,
                "part split preserves generated Body trajectory");
            var singleBounds = PoseGeometry.OccupiedBounds(
                singleEquivalentCompiled,
                singlePose);
            var multipartBounds = PoseGeometry.OccupiedBounds(
                multipartEquivalentCompiled,
                multipartPose);
            Near(
                multipartBounds.Min,
                singleBounds.Min,
                "part split preserves animated occupied minimum");
            Near(
                multipartBounds.Max,
                singleBounds.Max,
                "part split preserves animated occupied maximum");
        }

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
                Form = "sword",
                Traits = new()
            },
            Interfaces = new AssetInterfaces
            {
                Anchors =
                {
                    new AssetInterface
                    {
                        Capability = "Hand",
                        Side = "Any",
                        Frame = "Mount"
                    }
                }
            }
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
            PoseGeometry.OccupiedBounds(
                compiled,
                VoxelCompiledPoseEvaluator.Evaluate(
                    compiled,
                    compiled.Animations.Single(),
                    phase)).Min.Z;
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

        VoxelSpecDocument multipartCollapseSpec = Fixture(1, 8);
        multipartCollapseSpec.Parts!.Add(
            new PartSpec
            {
                Part = "Hand.Right",
                Parent = "Body",
                Transform = new TransformSpec
                {
                    Translate = new[] { 5, 0, -2 }
                },
                Pivot = new float[] { 0, 0, 0 },
                Voxels = new()
                {
                    new PrimitiveSpec
                    {
                        Box = new BoxSpec
                        {
                            Min = new[] { 0, 0, 0 },
                            Size = new[] { 2, 2, 2 },
                            Color = "stone"
                        }
                    }
                }
            });
        PoseGeometry multipartCollapseGeometry =
            PoseGeometry.Resolve(
                model,
                VoxelSpecCompiler.Compile(
                    multipartCollapseSpec,
                    palette));
        Require(
            multipartCollapseGeometry.Min.Z <
            collapseGeometry.Min.Z,
            "multipart pose geometry bounds must include occupied child-part cells");
        VoxelCompilation multipartCollapsed =
            Apply(
                multipartCollapseSpec,
                multipartCollapseGeometry,
                collapse);
        foreach (float phase in Enumerable.Range(0, 65).Select(i => i / 64f))
        {
            NearScalar(
                Lowest(multipartCollapsed, phase),
                multipartCollapseGeometry.Min.Z,
                "grounded multipart support at sampled phase");
        }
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

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void ExpectInvalid(
        Action action,
        string expectedFragment)
    {
        try
        {
            action();
            throw new InvalidOperationException(
                $"Expected invalid-data failure containing '{expectedFragment}'.");
        }
        catch (InvalidDataException ex)
            when (ex.Message.Contains(
                expectedFragment,
                StringComparison.Ordinal))
        {
        }
    }

    private static void Near(Vector3 actual, Vector3 expected, string message)
    {
        if (Vector3.Distance(actual, expected) > 0.0001f)
            throw new InvalidOperationException($"{message}: expected {expected}, actual {actual}");
    }
}
