using System;
using System.Collections.Generic;

namespace VoxelStore.Preview.Runtime
{
    public enum VoxelPreviewAdvanceResult : byte
    {
        None = 0,
        RootPoseChanged = 1,
        PoseChanged = RootPoseChanged,
        ModelChanged = 2,
        StructuralTargetChanged = 3,
        ContentChanged = 4,
        ChildPoseChanged = 5
    }

    public sealed class VoxelPreviewFocusNavigation
    {
        private enum AutoPhase : byte
        {
            Subject = 0,
            Attachment = 1
        }

        private readonly VoxelPreviewModel[] _models;
        private readonly int[] _rootPoseIndices;
        private readonly int[][] _contentIndices;
        private readonly int[][][] _childPoseIndices;
        private readonly int[][][] _childPoseCounts;
        private float _autoElapsed;
        private AutoPhase _autoPhase;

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
            _childPoseIndices = new int[models.Count][][];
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
                _childPoseIndices[modelIndex] = new int[sockets.Length][];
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
                    _childPoseIndices[modelIndex][socketIndex] =
                        new int[counts.Length];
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

        public int RootPoseIndex => _rootPoseIndices[ModelIndex];
        public int RootPoseCount => PoseCount(_models[ModelIndex]);
        public bool HasRootPoses => RootPoseCount > 0;

        public int SelectedChildPoseIndex =>
            IsRootTarget
                ? 0
                : _childPoseIndices[ModelIndex]
                    [CurrentSocketIndex]
                    [CurrentContentIndex];

        public int SelectedChildPoseCount =>
            IsRootTarget
                ? 0
                : _childPoseCounts[ModelIndex]
                    [CurrentSocketIndex]
                    [CurrentContentIndex];

        public bool HasSelectedChildPoses =>
            SelectedChildPoseCount > 0;

        public int PoseIndex =>
            IsRootTarget
                ? RootPoseIndex
                : SelectedChildPoseIndex;

        public int CurrentPoseCount =>
            IsRootTarget
                ? RootPoseCount
                : SelectedChildPoseCount;

        public bool HasPoses => CurrentPoseCount > 0;

        public bool ModelAuto { get; set; } = true;
        public bool SocketAuto { get; set; }
        public bool ContentAuto { get; set; }
        public bool RootPoseAuto { get; set; } = true;
        public bool ChildPoseAuto { get; set; } = true;

        public bool PoseAuto
        {
            get => IsRootTarget ? RootPoseAuto : ChildPoseAuto;
            set
            {
                RootPoseAuto = value;
                ChildPoseAuto = value;
            }
        }

        public bool AutoplayPoses
        {
            get => RootPoseAuto;
            set
            {
                RootPoseAuto = value;
                ChildPoseAuto = value;
            }
        }

        public bool AutoNextModel
        {
            get => ModelAuto;
            set => ModelAuto = value;
        }

        public float PoseElapsed => _autoElapsed;
        public int CurrentStructuralTargetCount =>
            1 + CurrentModelSockets.Length;
        public int CurrentContentCount =>
            IsRootTarget
                ? 0
                : 1 + CurrentSocketChoices.Length;
        public bool HasSockets => CurrentModelSockets.Length > 0;
        public bool HasContentChoices =>
            !IsRootTarget && CurrentSocketChoices.Length > 0;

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
            ResetAutoClock(AutoPhase.Attachment);
            return VoxelPreviewAdvanceResult.StructuralTargetChanged;
        }

        public VoxelPreviewAdvanceResult SelectStructuralTarget(int index)
        {
            if (index < 0 || index >= CurrentStructuralTargetCount)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (index == StructuralTargetIndex)
                return VoxelPreviewAdvanceResult.None;
            StructuralTargetIndex = index;
            ResetAutoClock(AutoPhase.Attachment);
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
            ResetAutoClock(AutoPhase.Attachment);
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
            ResetAutoClock(AutoPhase.Attachment);
            return VoxelPreviewAdvanceResult.ContentChanged;
        }

        public VoxelPreviewAdvanceResult MoveRootPose(int delta)
        {
            if (delta == 0 || RootPoseCount <= 1)
                return VoxelPreviewAdvanceResult.None;
            _rootPoseIndices[ModelIndex] = Wrap(
                RootPoseIndex + Math.Sign(delta),
                RootPoseCount);
            ResetAutoClock(AutoPhase.Subject);
            return VoxelPreviewAdvanceResult.RootPoseChanged;
        }

        public VoxelPreviewAdvanceResult SelectRootPose(int index)
        {
            if (!HasRootPoses)
                throw new InvalidOperationException(
                    "The root review subject has no authored poses.");
            if (index < 0 || index >= RootPoseCount)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (index == RootPoseIndex)
                return VoxelPreviewAdvanceResult.None;
            _rootPoseIndices[ModelIndex] = index;
            ResetAutoClock(AutoPhase.Subject);
            return VoxelPreviewAdvanceResult.RootPoseChanged;
        }

        public VoxelPreviewAdvanceResult MoveChildPose(int delta)
        {
            if (delta == 0 || SelectedChildPoseCount <= 1)
                return VoxelPreviewAdvanceResult.None;
            int socket = CurrentSocketIndex;
            _childPoseIndices[ModelIndex][socket][CurrentContentIndex] = Wrap(
                SelectedChildPoseIndex + Math.Sign(delta),
                SelectedChildPoseCount);
            ResetAutoClock(AutoPhase.Attachment);
            return VoxelPreviewAdvanceResult.ChildPoseChanged;
        }

        public VoxelPreviewAdvanceResult SelectChildPose(int index)
        {
            if (!HasSelectedChildPoses)
                throw new InvalidOperationException(
                    "The selected attachment has no authored poses.");
            if (index < 0 || index >= SelectedChildPoseCount)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (index == SelectedChildPoseIndex)
                return VoxelPreviewAdvanceResult.None;
            _childPoseIndices[ModelIndex]
                [CurrentSocketIndex]
                [CurrentContentIndex] = index;
            ResetAutoClock(AutoPhase.Attachment);
            return VoxelPreviewAdvanceResult.ChildPoseChanged;
        }

        public VoxelPreviewAdvanceResult MovePose(int delta) =>
            IsRootTarget
                ? MoveRootPose(delta)
                : MoveChildPose(delta);

        public VoxelPreviewAdvanceResult SelectPose(int index) =>
            IsRootTarget
                ? SelectRootPose(index)
                : SelectChildPose(index);

        public int GetContentIndex(int socketIndex)
        {
            ValidateSocketIndex(socketIndex);
            return _contentIndices[ModelIndex][socketIndex];
        }

        public int GetChildPoseIndex(int socketIndex)
        {
            ValidateSocketIndex(socketIndex);
            int contentIndex = _contentIndices[ModelIndex][socketIndex];
            return _childPoseIndices[ModelIndex][socketIndex][contentIndex];
        }

        public int GetChildPoseCount(int socketIndex)
        {
            ValidateSocketIndex(socketIndex);
            int contentIndex = _contentIndices[ModelIndex][socketIndex];
            return _childPoseCounts[ModelIndex][socketIndex][contentIndex];
        }

        public void ResetPoseClock()
        {
            _autoElapsed = 0f;
        }

        public VoxelPreviewAdvanceResult AdvanceAuto(
            float deltaSeconds,
            float poseDuration,
            bool poseLoop,
            float holdSeconds = 2f) =>
            AdvanceAuto(
                deltaSeconds,
                poseDuration,
                poseLoop,
                poseDuration,
                poseLoop,
                holdSeconds);

        public VoxelPreviewAdvanceResult AdvanceAuto(
            float deltaSeconds,
            float rootPoseDuration,
            bool rootPoseLoop,
            float childPoseDuration,
            bool childPoseLoop,
            float holdSeconds = 2f)
        {
            if (!float.IsFinite(deltaSeconds) || deltaSeconds < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
            if (!float.IsFinite(holdSeconds) || holdSeconds <= 0f)
                throw new ArgumentOutOfRangeException(nameof(holdSeconds));

            if (_autoPhase == AutoPhase.Subject)
            {
                if (RootPoseAuto && HasRootPoses)
                {
                    if (!Elapsed(
                            deltaSeconds,
                            PoseThreshold(rootPoseDuration, rootPoseLoop)))
                    {
                        return VoxelPreviewAdvanceResult.None;
                    }

                    if (RootPoseIndex + 1 < RootPoseCount)
                    {
                        _rootPoseIndices[ModelIndex]++;
                        return VoxelPreviewAdvanceResult.RootPoseChanged;
                    }

                    _rootPoseIndices[ModelIndex] = 0;
                    if (HasApplicableAttachmentAuto())
                    {
                        _autoPhase = AutoPhase.Attachment;
                        return VoxelPreviewAdvanceResult.RootPoseChanged;
                    }

                    if (ModelAuto)
                        return AdvanceModel();
                    return VoxelPreviewAdvanceResult.RootPoseChanged;
                }

                if (HasApplicableAttachmentAuto())
                {
                    _autoPhase = AutoPhase.Attachment;
                    _autoElapsed = 0f;
                }
                else
                {
                    if (!ModelAuto)
                        return VoxelPreviewAdvanceResult.None;
                    if (!Elapsed(deltaSeconds, holdSeconds))
                        return VoxelPreviewAdvanceResult.None;
                    return AdvanceModel();
                }
            }

            if (_autoPhase == AutoPhase.Attachment)
            {
                if (!HasApplicableAttachmentAuto())
                {
                    _autoPhase = AutoPhase.Subject;
                    _autoElapsed = 0f;
                    return VoxelPreviewAdvanceResult.None;
                }

                if (ChildPoseAuto && HasSelectedChildPoses)
                {
                    if (!Elapsed(
                            deltaSeconds,
                            PoseThreshold(childPoseDuration, childPoseLoop)))
                    {
                        return VoxelPreviewAdvanceResult.None;
                    }

                    if (SelectedChildPoseIndex + 1 < SelectedChildPoseCount)
                    {
                        _childPoseIndices[ModelIndex]
                            [CurrentSocketIndex]
                            [CurrentContentIndex]++;
                        return VoxelPreviewAdvanceResult.ChildPoseChanged;
                    }

                    _childPoseIndices[ModelIndex]
                        [CurrentSocketIndex]
                        [CurrentContentIndex] = 0;
                    if (ContentAuto && HasContentChoices)
                        return AdvanceContentWithCarry();
                    if (SocketAuto && HasSockets)
                        return AdvanceStructuralTargetWithCarry();
                    return CompleteAttachmentCycle(
                        VoxelPreviewAdvanceResult.ChildPoseChanged);
                }

                if (ContentAuto && HasContentChoices)
                {
                    if (!Elapsed(deltaSeconds, holdSeconds))
                        return VoxelPreviewAdvanceResult.None;
                    return AdvanceContentWithCarry();
                }

                if (SocketAuto && HasSockets)
                {
                    if (!Elapsed(deltaSeconds, holdSeconds))
                        return VoxelPreviewAdvanceResult.None;
                    return AdvanceStructuralTargetWithCarry();
                }

                _autoPhase = AutoPhase.Subject;
                _autoElapsed = 0f;
            }

            return VoxelPreviewAdvanceResult.None;
        }

        private bool HasApplicableAttachmentAuto()
        {
            if (SocketAuto && HasSockets)
                return true;
            if (IsRootTarget)
                return false;
            if (ContentAuto && HasContentChoices)
                return true;
            return ChildPoseAuto && HasSelectedChildPoses;
        }

        private VoxelPreviewAdvanceResult AdvanceContentWithCarry()
        {
            int socket = CurrentSocketIndex;
            int next = _contentIndices[ModelIndex][socket] + 1;
            if (next < CurrentContentCount)
            {
                _contentIndices[ModelIndex][socket] = next;
                _childPoseIndices[ModelIndex][socket][next] = 0;
                _autoElapsed = 0f;
                return VoxelPreviewAdvanceResult.ContentChanged;
            }

            if (SocketAuto && HasSockets)
                return AdvanceStructuralTargetWithCarry();

            _contentIndices[ModelIndex][socket] = 0;
            _childPoseIndices[ModelIndex][socket][0] = 0;
            return CompleteAttachmentCycle(
                VoxelPreviewAdvanceResult.ContentChanged);
        }

        private VoxelPreviewAdvanceResult AdvanceStructuralTargetWithCarry()
        {
            if (StructuralTargetIndex + 1 < CurrentStructuralTargetCount)
            {
                StructuralTargetIndex++;
                _autoElapsed = 0f;
                return VoxelPreviewAdvanceResult.StructuralTargetChanged;
            }

            StructuralTargetIndex = 0;
            return CompleteAttachmentCycle(
                VoxelPreviewAdvanceResult.StructuralTargetChanged);
        }

        private VoxelPreviewAdvanceResult CompleteAttachmentCycle(
            VoxelPreviewAdvanceResult result)
        {
            _autoPhase = AutoPhase.Subject;
            _autoElapsed = 0f;
            if (ModelAuto)
                return AdvanceModel();
            return result;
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
            _autoElapsed = 0f;
            _autoPhase = AutoPhase.Subject;
        }

        private void ResetAutoClock(AutoPhase phase)
        {
            _autoElapsed = 0f;
            _autoPhase = phase;
        }

        private bool Elapsed(float deltaSeconds, float threshold)
        {
            _autoElapsed += deltaSeconds;
            if (_autoElapsed < threshold)
                return false;
            _autoElapsed = 0f;
            return true;
        }

        private static float PoseThreshold(
            float poseDuration,
            bool poseLoop)
        {
            if (!float.IsFinite(poseDuration) || poseDuration <= 0f)
                throw new ArgumentOutOfRangeException(nameof(poseDuration));
            return poseLoop
                ? poseDuration * 2f
                : poseDuration + 0.4f;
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
