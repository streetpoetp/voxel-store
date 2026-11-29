using System;

namespace VoxelStore.Preview.Runtime
{
    public enum RuntimeReviewerAdvanceResult : byte
    {
        None = 0,
        PoseChanged = 1,
        ModelChanged = 2
    }

    public sealed class RuntimeReviewerNavigation
    {
        private readonly int[] _poseCounts;
        private float _poseElapsed;

        public RuntimeReviewerNavigation(int[] poseCounts)
        {
            if (poseCounts == null || poseCounts.Length == 0)
                throw new ArgumentException(
                    "Reviewer navigation requires model pose counts.",
                    nameof(poseCounts));
            _poseCounts = (int[])poseCounts.Clone();
            for (int i = 0; i < _poseCounts.Length; i++)
            {
                if (_poseCounts[i] <= 0)
                    throw new ArgumentOutOfRangeException(
                        nameof(poseCounts),
                        "Every reviewer model requires at least one pose.");
            }
        }

        public int ModelIndex { get; private set; }
        public int PoseIndex { get; private set; }
        public bool AutoplayPoses { get; set; } = true;
        public bool AutoNextModel { get; set; } = true;
        public float PoseElapsed => _poseElapsed;

        public RuntimeReviewerAdvanceResult MoveModel(int delta)
        {
            if (delta == 0)
                return RuntimeReviewerAdvanceResult.None;
            ModelIndex = Wrap(ModelIndex + Math.Sign(delta), _poseCounts.Length);
            PoseIndex = 0;
            _poseElapsed = 0f;
            return RuntimeReviewerAdvanceResult.ModelChanged;
        }

        public RuntimeReviewerAdvanceResult MovePose(int delta)
        {
            if (delta == 0)
                return RuntimeReviewerAdvanceResult.None;
            PoseIndex = Wrap(
                PoseIndex + Math.Sign(delta),
                _poseCounts[ModelIndex]);
            _poseElapsed = 0f;
            return RuntimeReviewerAdvanceResult.PoseChanged;
        }

        public void ResetPoseClock()
        {
            _poseElapsed = 0f;
        }

        public RuntimeReviewerAdvanceResult AdvanceAutoplay(
            float deltaSeconds,
            float duration,
            bool loop)
        {
            if (!AutoplayPoses)
                return RuntimeReviewerAdvanceResult.None;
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
                return RuntimeReviewerAdvanceResult.None;

            _poseElapsed = 0f;
            int poseCount = _poseCounts[ModelIndex];
            if (PoseIndex + 1 < poseCount)
            {
                PoseIndex++;
                return RuntimeReviewerAdvanceResult.PoseChanged;
            }

            if (AutoNextModel)
            {
                ModelIndex = Wrap(ModelIndex + 1, _poseCounts.Length);
                PoseIndex = 0;
                return RuntimeReviewerAdvanceResult.ModelChanged;
            }

            PoseIndex = 0;
            return RuntimeReviewerAdvanceResult.PoseChanged;
        }

        private static int Wrap(int value, int count)
        {
            int result = value % count;
            return result < 0 ? result + count : result;
        }
    }
}
