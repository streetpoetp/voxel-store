using System.Numerics;
using Hero.Voxel.Tool;

namespace VoxelStore.Tool;

// The current catalog contract is a single rigid part. Use provider-compiled
// occupied cells, pivot, bind and Mount rather than inferred model dimensions.
internal sealed record PoseGeometry(
    string PartName, int VoxelsPerUnit, Vector3 Pivot,
    Vector3 BindPosition, Vector3? MountPosition,
    Vector3 Min, Vector3 Max, Vector3 TranslationScaleInVoxels)
{
    internal static PoseGeometry Resolve(AssetManifest asset, VoxelCompilation compilation)
    {
        if (compilation.Parts.Count != 1 || compilation.Parts[0].ParentName != null ||
            compilation.VoxelsPerUnit <= 0)
            throw new InvalidDataException($"Pose composition requires a single rigid root for '{asset.Id}'.");

        var part = compilation.Parts[0];
        if (part.Voxels.Count == 0 || part.Transform.Rotation != default)
            throw new InvalidDataException($"Pose composition requires occupied geometry and a neutral root bind rotation for '{asset.Id}'.");
        if (asset.Kind is "avatar" or "model" &&
            part.Name != "Body")
        {
            throw new InvalidDataException(
                $"{asset.Kind} pose composition requires Body for '{asset.Id}'.");
        }
        if (asset.Kind is not ("avatar" or "equipment" or "model"))
            throw new InvalidDataException($"Unsupported pose-composition model kind '{asset.Kind}'.");

        var bind = VoxelCompiledPoseEvaluator.Evaluate(compilation, null, 0);
        Vector3 pivot = new(part.Pivot.X, part.Pivot.Y, part.Pivot.Z);
        Matrix4x4 matrix = bind.GetPartVoxelMatrix(0);
        var (min, max) = OccupiedBounds(part, matrix);
        Vector3 extent = max - min;
        Vector3? mount = null;
        if (asset.Kind == "equipment")
        {
            string? anchor = asset.Attachment?.Anchor;
            int[] matches = Enumerable.Range(0, compilation.Sockets.Count)
                .Where(index => compilation.Sockets[index].Name == anchor &&
                                compilation.Sockets[index].ParentName == part.Name).ToArray();
            if (anchor != "Mount" || matches.Length != 1)
                throw new InvalidDataException($"Missing exact equipment Mount for '{asset.Id}'.");
            mount = bind.GetSocketVoxelMatrix(matches[0]).Translation;
            if (Vector3.Distance(mount.Value, matrix.Translation) > 0.0001f)
                throw new InvalidDataException($"Equipment Mount must coincide with the part bind pivot for '{asset.Id}'.");
        }
        float length = MathF.Max(extent.X, MathF.Max(extent.Y, extent.Z));
        // Actor-like avatars/general models use occupied width for lateral
        // movement and occupied height for vertical/forward motion.
        // Equipment keeps its orientation-neutral longest-extent contract.
        Vector3 scales = asset.Kind is "avatar" or "model"
            ? new Vector3(extent.X, extent.Z, extent.Z)
            : new Vector3(length);
        return new(part.Name, compilation.VoxelsPerUnit, pivot,
            matrix.Translation, mount, min, max, scales);
    }

    internal static (Vector3 Min, Vector3 Max) OccupiedBounds(CompiledPart part, Matrix4x4 matrix)
    {
        Vector3 pivot = new(part.Pivot.X, part.Pivot.Y, part.Pivot.Z);
        Vector3 min = new(float.PositiveInfinity);
        Vector3 max = new(float.NegativeInfinity);
        foreach (var cell in part.Voxels)
        {
            var origin = new Vector3(cell.X, cell.Y, cell.Z) - pivot;
            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 point = Vector3.Transform(origin + new Vector3(
                    corner & 1, (corner >> 1) & 1, (corner >> 2) & 1), matrix);
                min = Vector3.Min(min, point);
                max = Vector3.Max(max, point);
            }
        }
        return (min, max);
    }
}

internal static class PoseApplicator
{
    internal const string AdaptationContract = "rigid-named-motion.v2";

    internal static AnimationClipSpec Materialize(
        PoseGeometry geometry,
        VoxelSpecDocument source, PaletteSpec palette,
        ResolvedPose pose)
    {
        AnimationClipSpec clip = MaterializeChannels(geometry, pose);
        if (pose.Take.TerminalIntent is "grounded-rest" or "relative-settle")
            AlignRestPlane(geometry, source, palette, clip, pose.Take.TerminalIntent);
        return clip;
    }

    private static AnimationClipSpec MaterializeChannels(PoseGeometry geometry, ResolvedPose pose)
    {
        var take = pose.Take;
        return new AnimationClipSpec
        {
            Clip = take.Name,
            Family = pose.Family,
            Duration = take.Duration,
            Loop = pose.Loop,
            Tracks = new()
            {
                new AnimationTrackSpec
                {
                    Part = geometry.PartName,
                    Position = VectorChannel(take.Position,
                        value => PoseFrame.Position(value, geometry.TranslationScaleInVoxels)),
                    Rotation = VectorChannel(take.Rotation, PoseFrame.Rotation),
                    Scale = VectorChannel(take.Scale, PoseFrame.Scale)
                }
            },
            ReferenceInfluence = take.ReferenceInfluence == null ? null : new AnimationScalarChannelSpec
            {
                Interpolation = take.ReferenceInfluence.Interpolation,
                Keys = take.ReferenceInfluence.Keys.Select(key =>
                    new AnimationScalarKeySpec { Time = key.Time, Value = key.Value }).ToList()
            }
        };
    }

    private static void AlignRestPlane(
        PoseGeometry geometry, VoxelSpecDocument source,
        PaletteSpec palette, AnimationClipSpec clip, string intent)
    {
        // Evaluate the actual source geometry and the proposed clip through
        // the pinned compiler and pose evaluator. Do not infer rest height
        // from Euler angles, pivot location, or a model's nominal dimensions.
        var compilation = VoxelSpecCompiler.Compile(new VoxelSpecDocument
        {
            Name = source.Name,
            VoxelsPerUnit = source.VoxelsPerUnit,
            AssemblyOrigin = source.AssemblyOrigin,
            Parts = source.Parts,
            Sockets = source.Sockets,
            Animations = new() { clip }
        }, palette);
        var compiled = compilation.Animations.Single();
        var part = compilation.Parts.Single();
        var track = clip.Tracks!.Single();
        var phases = new SortedSet<float>(Enumerable.Range(0, 65).Select(i => i / 64f));
        foreach (var channel in new[] { track.Position, track.Rotation, track.Scale })
            if (channel?.Keys != null)
                foreach (var key in channel.Keys) phases.Add(key.Time);
        if (clip.ReferenceInfluence?.Keys != null)
            foreach (var key in clip.ReferenceInfluence.Keys) phases.Add(key.Time);

        var terminal = VoxelCompiledPoseEvaluator.Evaluate(compilation, compiled, 1);
        float terminalOffset = terminal.PartPoses[0].Position.Z;
        bool grounded = intent == "grounded-rest";
        if (grounded && MathF.Abs(terminalOffset) > 0.0001f)
            throw new InvalidDataException($"Grounded rest '{clip.Clip}' requires zero terminal authored clearance.");
        // Equipment uses an authored plane relative to its starting Mount,
        // not a world-space collision floor. Correct the final pose gradually
        // as reference influence releases; never snap on the last frame.
        float relativePlane = geometry.Min.Z + terminalOffset;
        float relativeCorrection = relativePlane -
            PoseGeometry.OccupiedBounds(part, terminal.GetPartVoxelMatrix(0)).Min.Z;

        var keys = new List<AnimationVectorKeySpec>();
        foreach (float phase in phases)
        {
            var pose = VoxelCompiledPoseEvaluator.Evaluate(compilation, compiled, phase);
            Vector3 position = pose.PartPoses[0].Position;
            if (grounded)
            {
                float min = PoseGeometry.OccupiedBounds(part, pose.GetPartVoxelMatrix(0)).Min.Z;
                // Vertical reusable pose motion is clearance from the occupied
                // support plane during collapse, including a possible rebound.
                position.Z += geometry.Min.Z + MathF.Max(0, position.Z) - min;
            }
            else
            {
                position.Z += relativeCorrection * (1f - StoreEngine.SampleReferenceInfluence(compiled, phase));
            }
            keys.Add(new AnimationVectorKeySpec { Time = phase, Value = new[] { position.X, position.Y, position.Z } });
        }
        track.Position = new AnimationVectorChannelSpec { Interpolation = "linear", Keys = keys };
    }

    private static AnimationVectorChannelSpec? VectorChannel(
        PoseVectorChannel? channel, Func<Vector3, Vector3> convert)
    {
        if (channel == null) return null;
        return new AnimationVectorChannelSpec
        {
            Interpolation = channel.Interpolation,
            Keys = channel.Keys.Select(key =>
            {
                Vector3 value = convert(new Vector3(key.Value[0], key.Value[1], key.Value[2]));
                return new AnimationVectorKeySpec { Time = key.Time, Value = new[] { value.X, value.Y, value.Z } };
            }).ToList()
        };
    }
}
