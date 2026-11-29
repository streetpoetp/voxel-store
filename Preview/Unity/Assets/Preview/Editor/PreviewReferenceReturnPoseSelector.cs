using System;
using System.Collections.Generic;
using System.Linq;

namespace VoxelStore.Preview.Editor
{
    internal static class PreviewReferenceReturnPoseSelector
    {
        internal static bool TrySelect(
            IEnumerable<PreviewPoseContract> poses,
            Func<string, float, float> sampleReferenceInfluence,
            out string poseName)
        {
            if (poses == null)
                throw new ArgumentNullException(nameof(poses));
            if (sampleReferenceInfluence == null)
                throw new ArgumentNullException(nameof(sampleReferenceInfluence));

            PreviewPoseContract[] ordered = poses
                .OrderBy(pose => pose?.Name, StringComparer.Ordinal)
                .ToArray();
            foreach (PreviewPoseContract pose in ordered)
            {
                if (pose == null || string.IsNullOrWhiteSpace(pose.Name))
                {
                    throw new InvalidOperationException(
                        "Reference-return proof requires named planned poses.");
                }

                bool released = false;
                float terminalInfluence = 1f;
                for (int i = 0; i <= 16; i++)
                {
                    float phase = i / 16f;
                    float influence =
                        sampleReferenceInfluence(pose.Name, phase);
                    if (!float.IsFinite(influence) ||
                        influence < 0f ||
                        influence > 1f)
                    {
                        throw new InvalidOperationException(
                            "Pose reference influence is invalid: " +
                            pose.Name +
                            "@" +
                            phase);
                    }

                    if (phase < 1f && influence < 0.9999f)
                        released = true;
                    terminalInfluence = influence;
                }

                if (released && terminalInfluence >= 0.9999f)
                {
                    poseName = pose.Name;
                    return true;
                }
            }

            poseName = null;
            return false;
        }
    }
}
