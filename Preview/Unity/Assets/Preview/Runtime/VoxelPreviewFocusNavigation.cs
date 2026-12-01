using System;
using System.Collections.Generic;

namespace VoxelStore.Preview.Runtime
{
    public enum VoxelPreviewAdvanceResult : byte
    {
        None = 0,
        PoseChanged = 1,
        ModelChanged = 2,
        StructuralTargetChanged = 3,
        ContentChanged = 4
    }

    public sealed class VoxelPreviewFocusNavigation
    {
        private readonly VoxelPreviewModel[] _models;
        private readonly int[] _rootPoseIndices;
        private readonly int[][] _contentIndices;
        private readonly int[][] _childPoseIndices;
        private readonly int[][][] _childPoseCounts;
        private float _poseElapsed;

        public VoxelPreviewFocusNavigation(
            IReadOnlyList<VoxelPreviewModel> models)
        {
            if (models == null || models.Count == 0)
                throw new ArgumentException(
                    "Voxel Preview focus navigation requires models.",
                    nameof(models));

            _models = new VoxelPreviewModel[models.Count];
            _rootPoseIndices = new int[models.Count];
            _contentIndices = new int[models.Count][];
            _childPoseIndices = new int[models.Count][];
            _childPoseCounts = new int[models.Count][][];

            var byId = new Dictionary<string, VoxelPreviewModel>(
                StringComparer.Ordinal);
            for (int i = 0; i < models.Count; i++)
            {
                VoxelPreviewModel model = models[i] ??
                    throw new ArgumentException(
                        "Voxel Preview focus navigation contains a null model.",
                        nameof(models));
                _models[i] = model;
                byId.Add(model.Id, model);
            }

            for (int modelIndex = 0;
                 modelIndex < _models.Length;
                 modelIndex++)
            {
                VoxelPreviewRootSocket[] sockets =
                    _models[modelIndex].RootSockets ??
                    Array.Empty<VoxelPreviewRootSocket>();
                _contentIndices[modelIndex] = new int[sockets.Length];
                _childPoseIndices[modelIndex] = new int[sockets.Length];
                _childPoseCounts[modelIndex] =
                    new int[sockets.Length][];

                for (int socketIndex = 0;
                     socketIndex < sockets.Length;
                     socketIndex++)
                {
                    VoxelPreviewSocketChoice[] choices =
                        sockets[socketIndex].Choices ??
                        Array.Empty<VoxelPreviewSocketChoice>();
                    int[] counts = new int[choices.Length + 1];
                    for (int choiceIndex = 0;
                         choiceIndex < choices.Length;
                         choiceIndex++)
                    {
                        if (!byId.TryGetValue(
                                choices[choiceIndex].ChildModelId,
                                out VoxelPreviewModel child))
                        {
                            throw new ArgumentException(
                                "Voxel Preview focus navigation references an unknown child model: " +
                                choices[choiceIndex].ChildModelId,
                                nameof(models));
                        }
                        counts[choiceIndex + 1] =
                            PoseCount(child);
                    }
                    _childPoseCounts[modelIndex][socketIndex] = counts;
                }
            }
        }

        public int ModelIndex { get; private set; }
        public int StructuralTargetIndex { get; private set; }
        public bool IsRootTarget => StructuralTargetIndex == 0;
        public int CurrentSocketIndex => StructuralTargetIndex - 1;
        public int CurrentContentIndex =>
            IsRootTarget
                ? 0
                : _contentIndices[ModelIndex][CurrentSocketIndex];
        public int PoseIndex =>
            IsRootTarget
                ? _rootPoseIndices[ModelIndex]
                : _childPoseIndices[ModelIndex][CurrentSocketIndex];
        public bool ModelAuto { get; set; } = true;
        public bool SocketAuto { get; set; }
        public bool ContentAuto { get; set; }
        public bool PoseAuto { get; set; } = true;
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
        public int CurrentStructuralTargetCount =>
            1 + CurrentModelSockets.Length;
        public int CurrentContentCount =>
            IsRootTarget
                ? 0
                : 1 + CurrentSocketChoices.Length;
        public int CurrentPoseCount
        {
            get
            {
                if (IsRootTarget)
                    return PoseCount(_models[ModelIndex]);
                return _childPoseCounts[ModelIndex]
                    [CurrentSocketIndex]
                    [CurrentContentIndex];
            }
        }
        public bool HasSockets => CurrentModelSockets.Length > 0;
        public bool HasContentChoices =>
            !IsRootTarget && CurrentSocketChoices.Length > 0;
        public bool HasPoses => CurrentPoseCount > 0;

        public VoxelPreviewAdvanceResult SelectModel(int index)
        {
            if (index < 0 || index >= _models.Length)
                throw new ArgumentOutOfRangeException(nameof(index));
            ModelIndex = index;
            ResetCurrentModelState();
            return VoxelPreviewAdvanceResult.ModelChanged;
        }

        public VoxelPreviewAdvanceResult MoveModel(int delta)
        {
            if (delta == 0 || _models.Length <= 1)
                return VoxelPreviewAdvanceResult.None;
            ModelIndex = Wrap(
                ModelIndex + Math.Sign(delta),
                _models.Length);
            ResetCurrentModelState();
            return VoxelPreviewAdvanceResult.ModelChanged;
        }

        public VoxelPreviewAdvanceResult MoveStructuralTarget(int delta)
        {
            if (delta == 0 || CurrentStructuralTargetCount <= 1)
                return VoxelPreviewAdvanceResult.None;
            StructuralTargetIndex = Wrap(
                StructuralTargetIndex + Math.Sign(delta),
                CurrentStructuralTargetCount);
            _poseElapsed = 0f;
            return VoxelPreviewAdvanceResult.StructuralTargetChanged;
        }

        public VoxelPreviewAdvanceResult SelectStructuralTarget(int index)
        {
            if (index < 0 || index >= CurrentStructuralTargetCount)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (index == StructuralTargetIndex)
                return VoxelPreviewAdvanceResult.None;
            StructuralTargetIndex = index;
            _poseElapsed = 0f;
            return VoxelPreviewAdvanceResult.StructuralTargetChanged;
        }

        public VoxelPreviewAdvanceResult MoveContent(int delta)
        {
            if (delta == 0 || !HasContentChoices)
                return VoxelPreviewAdvanceResult.None;
            int socket = CurrentSocketIndex;
            _contentIndices[ModelIndex][socket] = Wrap(
                _contentIndices[ModelIndex][socket] + Math.Sign(delta),
                CurrentContentCount);
            _childPoseIndices[ModelIndex][socket] = 0;
            _poseElapsed = 0f;
            return VoxelPreviewAdvanceResult.ContentChanged;
        }

        public VoxelPreviewAdvanceResult SelectContent(int index)
        {
            if (IsRootTarget)
                throw new InvalidOperationException(
                    "Root structural target has no content selection.");
            if (index < 0 || index >= CurrentContentCount)
                throw new ArgumentOutOfRangeException(nameof(index));

            int socket = CurrentSocketIndex;
            if (_contentIndices[ModelIndex][socket] == index)
                return VoxelPreviewAdvanceResult.None;
            _contentIndices[ModelIndex][socket] = index;
            _childPoseIndices[ModelIndex][socket] = 0;
            _poseElapsed = 0f;
            return VoxelPreviewAdvanceResult.ContentChanged;
        }

        public VoxelPreviewAdvanceResult MovePose(int delta)
        {
            if (delta == 0 || CurrentPoseCount <= 1)
                return VoxelPreviewAdvanceResult.None;
            SetCurrentPoseIndex(
                Wrap(
                    PoseIndex + Math.Sign(delta),
                    CurrentPoseCount));
            _poseElapsed = 0f;
            return VoxelPreviewAdvanceResult.PoseChanged;
        }

        public VoxelPreviewAdvanceResult SelectPose(int index)
        {
            if (!HasPoses)
                throw new InvalidOperationException(
                    "The current review target has no authored poses.");
            if (index < 0 || index >= CurrentPoseCount)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (index == PoseIndex)
                return VoxelPreviewAdvanceResult.None;

            SetCurrentPoseIndex(index);
            _poseElapsed = 0f;
            return VoxelPreviewAdvanceResult.PoseChanged;
        }

        public int GetContentIndex(int socketIndex)
        {
            ValidateSocketIndex(socketIndex);
            return _contentIndices[ModelIndex][socketIndex];
        }

        public int GetChildPoseIndex(int socketIndex)
        {
            ValidateSocketIndex(socketIndex);
            return _childPoseIndices[ModelIndex][socketIndex];
        }

        public void ResetPoseClock()
        {
            _poseElapsed = 0f;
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
            bool contentOwnsClock =
                !poseOwnsClock && ContentAuto && HasContentChoices;
            bool socketOwnsClock =
                !poseOwnsClock &&
                !contentOwnsClock &&
                SocketAuto &&
                HasSockets;
            bool modelOwnsClock =
                !poseOwnsClock &&
                !contentOwnsClock &&
                !socketOwnsClock &&
                ModelAuto;
            if (!poseOwnsClock &&
                !contentOwnsClock &&
                !socketOwnsClock &&
                !modelOwnsClock)
            {
                return VoxelPreviewAdvanceResult.None;
            }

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
            if (contentOwnsClock)
                return AdvanceContentWithCarry();
            if (socketOwnsClock)
                return AdvanceStructuralTargetWithCarry();
            return AdvanceModel();
        }

        private VoxelPreviewAdvanceResult AdvancePoseWithCarry()
        {
            if (PoseIndex + 1 < CurrentPoseCount)
            {
                SetCurrentPoseIndex(PoseIndex + 1);
                return VoxelPreviewAdvanceResult.PoseChanged;
            }

            SetCurrentPoseIndex(0);
            if (ContentAuto && HasContentChoices)
                return AdvanceContentWithCarry();
            if (SocketAuto && HasSockets)
                return AdvanceStructuralTargetWithCarry();
            if (ModelAuto)
                return AdvanceModel();
            return VoxelPreviewAdvanceResult.PoseChanged;
        }

        private VoxelPreviewAdvanceResult AdvanceContentWithCarry()
        {
            int socket = CurrentSocketIndex;
            int next = _contentIndices[ModelIndex][socket] + 1;
            if (next < CurrentContentCount)
            {
                _contentIndices[ModelIndex][socket] = next;
                _childPoseIndices[ModelIndex][socket] = 0;
                return VoxelPreviewAdvanceResult.ContentChanged;
            }

            if (SocketAuto && HasSockets)
                return AdvanceStructuralTargetWithCarry();
            if (ModelAuto)
                return AdvanceModel();
            _contentIndices[ModelIndex][socket] = 0;
            _childPoseIndices[ModelIndex][socket] = 0;
            return VoxelPreviewAdvanceResult.ContentChanged;
        }

        private VoxelPreviewAdvanceResult AdvanceStructuralTargetWithCarry()
        {
            if (StructuralTargetIndex + 1 < CurrentStructuralTargetCount)
            {
                StructuralTargetIndex++;
                return VoxelPreviewAdvanceResult.StructuralTargetChanged;
            }

            StructuralTargetIndex = 0;
            if (ModelAuto)
                return AdvanceModel();
            return VoxelPreviewAdvanceResult.StructuralTargetChanged;
        }

        private VoxelPreviewAdvanceResult AdvanceModel()
        {
            ModelIndex = Wrap(ModelIndex + 1, _models.Length);
            ResetCurrentModelState();
            return VoxelPreviewAdvanceResult.ModelChanged;
        }

        private void ResetCurrentModelState()
        {
            StructuralTargetIndex = 0;
            _rootPoseIndices[ModelIndex] = 0;
            Array.Clear(
                _contentIndices[ModelIndex],
                0,
                _contentIndices[ModelIndex].Length);
            Array.Clear(
                _childPoseIndices[ModelIndex],
                0,
                _childPoseIndices[ModelIndex].Length);
            _poseElapsed = 0f;
        }

        private void SetCurrentPoseIndex(int value)
        {
            if (IsRootTarget)
                _rootPoseIndices[ModelIndex] = value;
            else
                _childPoseIndices[ModelIndex][CurrentSocketIndex] = value;
        }

        private VoxelPreviewRootSocket[] CurrentModelSockets =>
            _models[ModelIndex].RootSockets ??
            Array.Empty<VoxelPreviewRootSocket>();

        private VoxelPreviewSocketChoice[] CurrentSocketChoices =>
            IsRootTarget
                ? Array.Empty<VoxelPreviewSocketChoice>()
                : CurrentModelSockets[CurrentSocketIndex].Choices ??
                  Array.Empty<VoxelPreviewSocketChoice>();

        private static int PoseCount(VoxelPreviewModel model) =>
            model != null &&
            model.PoseAuthored &&
            model.Poses != null
                ? model.Poses.Length
                : 0;

        private void ValidateSocketIndex(int socketIndex)
        {
            if (socketIndex < 0 ||
                socketIndex >= CurrentModelSockets.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(socketIndex));
            }
        }

        private static int Wrap(int value, int count)
        {
            int result = value % count;
            return result < 0 ? result + count : result;
        }
    }
}
