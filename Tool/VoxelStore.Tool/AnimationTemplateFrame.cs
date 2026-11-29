using System.Numerics;

namespace VoxelStore.Tool;

// Authoring conversion of the Store semantic frame to pinned Hero.Voxel source
// coordinates. VoxelAnimationBaker maps source (x,y,z) to Unity (x,z,y).
// Store Forward is Unity -Z, so semantic axes are source +X,+Z,-Y.
// The source evaluator uses Euler Y * X * Z (Z, then X, then Y).
internal static class AnimationTemplateFrame
{
    internal static Vector3 Position(Vector3 semantic, Vector3 semanticExtentInVoxels) =>
        new(semantic.X * semanticExtentInVoxels.X,
            -semantic.Z * semanticExtentInVoxels.Z,
            semantic.Y * semanticExtentInVoxels.Y);

    // Degrees about semantic Right, Up, Forward, in provider Euler order:
    // Up, then Right, then Forward. This is not Unity Euler component order.
    internal static Vector3 Rotation(Vector3 semanticDegrees) =>
        new(semanticDegrees.X, -semanticDegrees.Z, semanticDegrees.Y);

    internal static Vector3 Scale(Vector3 semanticScale) =>
        new(semanticScale.X, semanticScale.Z, semanticScale.Y);
}
