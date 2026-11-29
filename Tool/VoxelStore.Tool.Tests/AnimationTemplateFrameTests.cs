using System.Numerics;
using Hero.Voxel.Tool;
using VoxelStore.Tool;

internal static class AnimationTemplateFrameTests
{
    internal static void Run()
    {
        var palette = new PaletteSpec
        {
            Version = 1,
            Colors = new Dictionary<string, string> { ["stone"] = "#778899" }
        };
        var spec = new VoxelSpecDocument
        {
            Name = "TemplateFrameFixture", VoxelsPerUnit = 8,
            AssemblyOrigin = new AssemblyOriginSpec { Part = "Body" },
            Parts = new()
            {
                new PartSpec
                {
                    Part = "Body", Pivot = new float[] { 2, 1, 0 },
                    Voxels = new()
                    {
                        new PrimitiveSpec
                        {
                            Box = new BoxSpec { Min = new[] { 0, 0, 0 }, Size = new[] { 4, 3, 8 }, Color = "stone" }
                        }
                    }
                }
            }
        };
        var extent = new Vector3(4, 8, 3);
        Vector3 sourcePosition = AnimationTemplateFrame.Position(new Vector3(0.5f, 0.25f, 1f), extent);
        Vector3 sourceScale = AnimationTemplateFrame.Scale(new Vector3(2f, 3f, 4f));
        RequireNear(sourcePosition, new Vector3(2, -3, 2), "Right, Up, Forward source positions");
        RequireNear(sourceScale, new Vector3(2, 4, 3), "semantic source scale");
        VoxelCompiledPartPose Sample(Vector3 semanticDegrees)
        {
            Vector3 sourceRotation = AnimationTemplateFrame.Rotation(semanticDegrees);
            spec.Animations = new()
            {
                new AnimationClipSpec
                {
                    Clip = "Fixture", Duration = 1,
                    Tracks = new()
                    {
                        new AnimationTrackSpec
                        {
                            Part = "Body",
                            Position = Channel(Vector3.Zero, sourcePosition),
                            Rotation = Channel(Vector3.Zero, sourceRotation),
                            Scale = Channel(Vector3.One, sourceScale)
                        }
                    }
                }
            };
            var compilation = VoxelSpecCompiler.Compile(spec, palette);
            var pose = VoxelCompiledPoseEvaluator.Evaluate(compilation, compilation.Animations.Single(), 1f);
            RequireNear(pose.GetPartModelMatrix(0).Translation, sourcePosition / spec.VoxelsPerUnit, "provider normalizes source offset by VPU");
            return pose.PartPoses.Single();
        }
        var pitch = Sample(new Vector3(90, 0, 0));
        RequireNear(pitch.Position, sourcePosition, "provider position");
        RequireNear(pitch.Scale, sourceScale, "provider scale");
        RequireNear(Vector3.Transform(Vector3.UnitZ, pitch.Rotation), -Vector3.UnitY, "positive pitch tips Up toward Forward");
        RequireNear(Vector3.Transform(-Vector3.UnitY, Sample(new Vector3(0, 90, 0)).Rotation),
            Vector3.UnitX, "positive yaw turns Forward toward Right");
        RequireNear(Vector3.Transform(Vector3.UnitZ, Sample(new Vector3(0, 0, 90)).Rotation),
            -Vector3.UnitX, "positive roll tips Up toward Left");

        Console.WriteLine("PASS: animation template semantic frame uses provider compiled pose conventions");
    }

    private static AnimationVectorChannelSpec Channel(Vector3 from, Vector3 to) => new()
    {
        Interpolation = "linear",
        Keys = new()
        {
            new AnimationVectorKeySpec { Time = 0, Value = new[] { from.X, from.Y, from.Z } },
            new AnimationVectorKeySpec { Time = 1, Value = new[] { to.X, to.Y, to.Z } }
        }
    };

    private static void RequireNear(Vector3 actual, Vector3 expected, string message)
    {
        if (Vector3.Distance(actual, expected) > 0.0001f)
            throw new InvalidOperationException($"{message}: expected {expected}, actual {actual}");
    }
}
