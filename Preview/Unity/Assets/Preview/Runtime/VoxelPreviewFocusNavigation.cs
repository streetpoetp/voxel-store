using System;

namespace VoxelStore.Preview.Runtime
{
    public enum VoxelPreviewAdvanceResult : byte
    {
        None = 0,
        PoseChanged = 1,
        ModelChanged = 2
    }

    public sealed class VoxelPreviewFocusNavigation
    {
        private readonly int[] _poseCounts;
        private float _poseElapsed;

        public VoxelPreviewFocusNavigation(int[] poseCounts)
        {
            if (poseCounts == null || poseCounts.Length == 0)
                throw new ArgumentException(
                    "Voxel Preview focus navigation requires model pose counts.",
                    nameof(poseCounts));
            _poseCounts = (int[])poseCounts.Clone();
            for (int i = 0; i < _poseCounts.Length; i++)
            {
                if (_poseCounts[i] < 0)
                    throw new ArgumentOutOfRangeException(
                        nameof(poseCounts),
                        "Preview model pose counts cannot be negative.");
            }
        }

        public int ModelIndex { get; private set; }
        public int PoseIndex { get; private set; }
        public bool AutoplayPoses { get; set; } = true;
        public bool AutoNextModel { get; set; } = true;
        public float PoseElapsed => _poseElapsed;
        public int CurrentPoseCount => _poseCounts[ModelIndex];
        public bool HasPoses => CurrentPoseCount > 0;

        public void SelectModel(int index)
        {
            if (index < 0 || index >= _poseCounts.Length)
                throw new ArgumentOutOfRangeException(nameof(index));
            ModelIndex = index;
            PoseIndex = 0;
            _poseElapsed = 0f;
        }

        public VoxelPreviewAdvanceResult MoveModel(int delta)
        {
            if (delta == 0)
                return VoxelPreviewAdvanceResult.None;
            ModelIndex = Wrap(ModelIndex + Math.Sign(delta), _poseCounts.Length);
            PoseIndex = 0;
            _poseElapsed = 0f;
            return VoxelPreviewAdvanceResult.ModelChanged;
        }

        public VoxelPreviewAdvanceResult MovePose(int delta)
        {
            if (delta == 0 || !HasPoses)
                return VoxelPreviewAdvanceResult.None;
            PoseIndex = Wrap(
                PoseIndex + Math.Sign(delta),
                _poseCounts[ModelIndex]);
            _poseElapsed = 0f;
            return VoxelPreviewAdvanceResult.PoseChanged;
        }

        public void ResetPoseClock()
        {
            _poseElapsed = 0f;
        }

        public VoxelPreviewAdvanceResult AdvanceAutoplay(
            float deltaSeconds,
            float duration,
            bool loop)
        {
            if (!AutoplayPoses)
                return VoxelPreviewAdvanceResult.None;
            if (!float.IsFinite(deltaSeconds) ||
                deltaSeconds < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
            if (!float.IsFinite(duration) || duration <= 0f)
                throw new ArgumentOutOfRangeException(nameof(duration));

            _poseElapsed += deltaSeconds;
            float threshold =
                loop
                    ? duration * 2f
                    : duration + 0.4f;
            if (_poseElapsed < threshold)
                return VoxelPreviewAdvanceResult.None;

            _poseElapsed = 0f;
            int poseCount = _poseCounts[ModelIndex];
            if (PoseIndex + 1 < poseCount)
            {
                PoseIndex++;
                return VoxelPreviewAdvanceResult.PoseChanged;
            }

            if (AutoNextModel)
            {
                ModelIndex = Wrap(ModelIndex + 1, _poseCounts.Length);
                PoseIndex = 0;
                return VoxelPreviewAdvanceResult.ModelChanged;
            }

            PoseIndex = 0;
            return VoxelPreviewAdvanceResult.PoseChanged;
        }

        public VoxelPreviewAdvanceResult AdvanceStatic(
            float deltaSeconds,
            float holdSeconds = 2f)
        {
            if (!AutoNextModel)
                return VoxelPreviewAdvanceResult.None;
            if (!float.IsFinite(deltaSeconds) || deltaSeconds < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
            if (!float.IsFinite(holdSeconds) || holdSeconds <= 0f)
                throw new ArgumentOutOfRangeException(nameof(holdSeconds));

            _poseElapsed += deltaSeconds;
            if (_poseElapsed < holdSeconds)
                return VoxelPreviewAdvanceResult.None;

            _poseElapsed = 0f;
            ModelIndex = Wrap(ModelIndex + 1, _poseCounts.Length);
            PoseIndex = 0;
            return VoxelPreviewAdvanceResult.ModelChanged;
        }

        private static int Wrap(int value, int count)
        {
            int result = value % count;
            return result < 0 ? result + count : result;
        }
    }
}
