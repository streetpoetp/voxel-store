using System;

namespace VoxelStore.Preview.Runtime
{
    public enum RuntimeReviewerAdvanceResult : byte
    {
        None = 0,
        ClipChanged = 1,
        ModelChanged = 2
    }

    public sealed class RuntimeReviewerNavigation
    {
        private readonly int[] _clipCounts;
        private float _clipElapsed;

        public RuntimeReviewerNavigation(int[] clipCounts)
        {
            if (clipCounts == null || clipCounts.Length == 0)
                throw new ArgumentException(
                    "Reviewer navigation requires model clip counts.",
                    nameof(clipCounts));
            _clipCounts = (int[])clipCounts.Clone();
            for (int i = 0; i < _clipCounts.Length; i++)
            {
                if (_clipCounts[i] <= 0)
                    throw new ArgumentOutOfRangeException(
                        nameof(clipCounts),
                        "Every reviewer model requires at least one clip.");
            }
        }

        public int ModelIndex { get; private set; }
        public int ClipIndex { get; private set; }
        public bool AutoplayClips { get; set; } = true;
        public bool AutoNextModel { get; set; } = true;
        public float ClipElapsed => _clipElapsed;

        public RuntimeReviewerAdvanceResult MoveModel(int delta)
        {
            if (delta == 0)
                return RuntimeReviewerAdvanceResult.None;
            ModelIndex = Wrap(ModelIndex + Math.Sign(delta), _clipCounts.Length);
            ClipIndex = 0;
            _clipElapsed = 0f;
            return RuntimeReviewerAdvanceResult.ModelChanged;
        }

        public RuntimeReviewerAdvanceResult MoveClip(int delta)
        {
            if (delta == 0)
                return RuntimeReviewerAdvanceResult.None;
            ClipIndex = Wrap(
                ClipIndex + Math.Sign(delta),
                _clipCounts[ModelIndex]);
            _clipElapsed = 0f;
            return RuntimeReviewerAdvanceResult.ClipChanged;
        }

        public void ResetClipClock()
        {
            _clipElapsed = 0f;
        }

        public RuntimeReviewerAdvanceResult AdvanceAutoplay(
            float deltaSeconds,
            float duration,
            bool loop)
        {
            if (!AutoplayClips)
                return RuntimeReviewerAdvanceResult.None;
            if (!float.IsFinite(deltaSeconds) ||
                deltaSeconds < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
            if (!float.IsFinite(duration) || duration <= 0f)
                throw new ArgumentOutOfRangeException(nameof(duration));

            _clipElapsed += deltaSeconds;
            float threshold =
                loop
                    ? duration * 2f
                    : duration + 0.4f;
            if (_clipElapsed < threshold)
                return RuntimeReviewerAdvanceResult.None;

            _clipElapsed = 0f;
            int clipCount = _clipCounts[ModelIndex];
            if (ClipIndex + 1 < clipCount)
            {
                ClipIndex++;
                return RuntimeReviewerAdvanceResult.ClipChanged;
            }

            if (AutoNextModel)
            {
                ModelIndex = Wrap(ModelIndex + 1, _clipCounts.Length);
                ClipIndex = 0;
                return RuntimeReviewerAdvanceResult.ModelChanged;
            }

            ClipIndex = 0;
            return RuntimeReviewerAdvanceResult.ClipChanged;
        }

        private static int Wrap(int value, int count)
        {
            int result = value % count;
            return result < 0 ? result + count : result;
        }
    }
}
