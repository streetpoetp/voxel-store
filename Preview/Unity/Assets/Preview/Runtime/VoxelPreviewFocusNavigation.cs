using System;

namespace VoxelStore.Preview.Runtime
{
    public enum VoxelPreviewAdvanceResult : byte
    {
        None = 0,
        PoseChanged = 1,
        ModelChanged = 2,
        WeaponChanged = 3
    }

    public sealed class VoxelPreviewFocusNavigation
    {
        private readonly int[] _poseCounts;
        private readonly int[] _weaponCounts;
        private float _poseElapsed;

        public VoxelPreviewFocusNavigation(
            int[] poseCounts,
            int[] weaponCounts = null)
        {
            if (poseCounts == null || poseCounts.Length == 0)
                throw new ArgumentException(
                    "Voxel Preview focus navigation requires model pose counts.",
                    nameof(poseCounts));
            _poseCounts = (int[])poseCounts.Clone();
            _weaponCounts = weaponCounts == null
                ? new int[poseCounts.Length]
                : (int[])weaponCounts.Clone();
            if (_weaponCounts.Length != _poseCounts.Length)
            {
                throw new ArgumentException(
                    "Voxel Preview focus navigation requires one weapon count per model.",
                    nameof(weaponCounts));
            }
            for (int i = 0; i < _poseCounts.Length; i++)
            {
                if (_poseCounts[i] < 0)
                    throw new ArgumentOutOfRangeException(
                        nameof(poseCounts),
                        "Preview model pose counts cannot be negative.");
                if (_weaponCounts[i] < 0)
                    throw new ArgumentOutOfRangeException(
                        nameof(weaponCounts),
                        "Preview model weapon counts cannot be negative.");
            }
        }

        public int ModelIndex { get; private set; }
        public int PoseIndex { get; private set; }
        public int WeaponIndex { get; private set; }
        public bool ModelAuto { get; set; } = true;
        public bool PoseAuto { get; set; } = true;
        public bool WeaponAuto { get; set; }
        public bool AutoplayPoses
        {
            get => PoseAuto;
            set => PoseAuto = value;
        }
        public bool AutoNextModel
        {
            get => ModelAuto;
            set => ModelAuto = value;
        }
        public float PoseElapsed => _poseElapsed;
        public int CurrentPoseCount => _poseCounts[ModelIndex];
        public int CurrentWeaponCount => _weaponCounts[ModelIndex];
        public bool HasPoses => CurrentPoseCount > 0;
        public bool HasWeapons => CurrentWeaponCount > 0;

        public void SelectModel(int index)
        {
            if (index < 0 || index >= _poseCounts.Length)
                throw new ArgumentOutOfRangeException(nameof(index));
            ModelIndex = index;
            PoseIndex = 0;
            WeaponIndex = 0;
            _poseElapsed = 0f;
        }

        public VoxelPreviewAdvanceResult MoveModel(int delta)
        {
            if (delta == 0)
                return VoxelPreviewAdvanceResult.None;
            ModelIndex = Wrap(ModelIndex + Math.Sign(delta), _poseCounts.Length);
            PoseIndex = 0;
            WeaponIndex = 0;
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

        public VoxelPreviewAdvanceResult MoveWeapon(int delta)
        {
            if (delta == 0 || !HasWeapons)
                return VoxelPreviewAdvanceResult.None;
            WeaponIndex = Wrap(
                WeaponIndex + Math.Sign(delta),
                _weaponCounts[ModelIndex]);
            _poseElapsed = 0f;
            return VoxelPreviewAdvanceResult.WeaponChanged;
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
            if (!PoseAuto)
                return VoxelPreviewAdvanceResult.None;
            return AdvanceAuto(
                deltaSeconds,
                duration,
                loop);
        }

        public VoxelPreviewAdvanceResult AdvanceAuto(
            float deltaSeconds,
            float poseDuration,
            bool poseLoop,
            float holdSeconds = 2f)
        {
            if (!float.IsFinite(deltaSeconds) || deltaSeconds < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
            if (!float.IsFinite(holdSeconds) || holdSeconds <= 0f)
                throw new ArgumentOutOfRangeException(nameof(holdSeconds));

            bool poseOwnsClock = PoseAuto && HasPoses;
            bool weaponOwnsClock =
                !poseOwnsClock && WeaponAuto && HasWeapons;
            bool modelOwnsClock =
                !poseOwnsClock && !weaponOwnsClock && ModelAuto;
            if (!poseOwnsClock && !weaponOwnsClock && !modelOwnsClock)
                return VoxelPreviewAdvanceResult.None;

            float threshold;
            if (poseOwnsClock)
            {
                if (!float.IsFinite(poseDuration) || poseDuration <= 0f)
                    throw new ArgumentOutOfRangeException(nameof(poseDuration));
                threshold = poseLoop
                    ? poseDuration * 2f
                    : poseDuration + 0.4f;
            }
            else
            {
                threshold = holdSeconds;
            }

            _poseElapsed += deltaSeconds;
            if (_poseElapsed < threshold)
                return VoxelPreviewAdvanceResult.None;
            _poseElapsed = 0f;

            if (poseOwnsClock)
                return AdvancePoseWithCarry();
            if (weaponOwnsClock)
                return AdvanceWeaponWithCarry();
            return AdvanceModel();
        }

        public VoxelPreviewAdvanceResult AdvanceStatic(
            float deltaSeconds,
            float holdSeconds = 2f)
        {
            if (!ModelAuto)
                return VoxelPreviewAdvanceResult.None;
            if (!float.IsFinite(deltaSeconds) || deltaSeconds < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
            if (!float.IsFinite(holdSeconds) || holdSeconds <= 0f)
                throw new ArgumentOutOfRangeException(nameof(holdSeconds));

            _poseElapsed += deltaSeconds;
            if (_poseElapsed < holdSeconds)
                return VoxelPreviewAdvanceResult.None;

            _poseElapsed = 0f;
            return AdvanceModel();
        }

        private VoxelPreviewAdvanceResult AdvancePoseWithCarry()
        {
            if (PoseIndex + 1 < CurrentPoseCount)
            {
                PoseIndex++;
                return VoxelPreviewAdvanceResult.PoseChanged;
            }

            PoseIndex = 0;
            if (WeaponAuto && HasWeapons)
                return AdvanceWeaponWithCarry();
            if (ModelAuto)
                return AdvanceModel();
            return VoxelPreviewAdvanceResult.PoseChanged;
        }

        private VoxelPreviewAdvanceResult AdvanceWeaponWithCarry()
        {
            if (WeaponIndex + 1 < CurrentWeaponCount)
            {
                WeaponIndex++;
                PoseIndex = 0;
                return VoxelPreviewAdvanceResult.WeaponChanged;
            }

            WeaponIndex = 0;
            PoseIndex = 0;
            if (ModelAuto)
                return AdvanceModel();
            return VoxelPreviewAdvanceResult.WeaponChanged;
        }

        private VoxelPreviewAdvanceResult AdvanceModel()
        {
            ModelIndex = Wrap(ModelIndex + 1, _poseCounts.Length);
            PoseIndex = 0;
            WeaponIndex = 0;
            return VoxelPreviewAdvanceResult.ModelChanged;
        }

        private static int Wrap(int value, int count)
        {
            int result = value % count;
            return result < 0 ? result + count : result;
        }
    }
}
