using System;
using System.Collections.Generic;
using Hero.Voxel.Runtime.Assets;
using UnityEngine;

namespace VoxelStore.Preview.Runtime
{
    public enum VoxelPreviewModelKind : byte
    {
        Avatar = 0,
        Equipment = 1,
        Model = 2
    }

    [Serializable]
    public sealed class VoxelPreviewPose
    {
        public string Name;
        public bool Loop;
    }

    [Serializable]
    public sealed class VoxelPreviewPartReference
    {
        public string RootPartName;
        public string RootPartAnchorFrame;
        public string TargetSocketFrame;
    }

    [Serializable]
    public sealed class VoxelPreviewSocketChoice
    {
        public string ChildModelId;
        public string ChildAnchorFrame;
        public VoxelPreviewPartReference[] PartReferences =
            Array.Empty<VoxelPreviewPartReference>();
    }

    [Serializable]
    public sealed class VoxelPreviewRootSocket
    {
        public string Frame;
        public string Capability;
        public string Side;
        public VoxelPreviewSocketChoice[] Choices =
            Array.Empty<VoxelPreviewSocketChoice>();
    }

    [Serializable]
    public sealed class VoxelPreviewModel
    {
        public string Id;
        public VoxelPreviewModelKind Kind;
        public bool PoseAuthored = true;
        public long BakedTriangleCount;
        public VoxelAssemblyAsset Assembly;
        public VoxelAnimationAsset Animation;
        public VoxelPreviewPose[] Poses = Array.Empty<VoxelPreviewPose>();
        public VoxelPreviewRootSocket[] RootSockets =
            Array.Empty<VoxelPreviewRootSocket>();
    }

    public sealed class VoxelPreviewCatalog : ScriptableObject
    {
        [SerializeField] private string _planFingerprint;
        [SerializeField] private VoxelPreviewModel[] _models =
            Array.Empty<VoxelPreviewModel>();

        public string PlanFingerprint => _planFingerprint;
        public IReadOnlyList<VoxelPreviewModel> Models => _models;
        public int Count => _models?.Length ?? 0;

        public VoxelPreviewModel GetModel(int index) => _models[index];

        public bool TryGetModel(
            string id,
            out VoxelPreviewModel model)
        {
            if (_models != null && !string.IsNullOrWhiteSpace(id))
            {
                for (int i = 0; i < _models.Length; i++)
                {
                    VoxelPreviewModel candidate = _models[i];
                    if (candidate != null &&
                        string.Equals(
                            candidate.Id,
                            id,
                            StringComparison.Ordinal))
                    {
                        model = candidate;
                        return true;
                    }
                }
            }
            model = null;
            return false;
        }

        public void Configure(
            string planFingerprint,
            VoxelPreviewModel[] models)
        {
            _planFingerprint = planFingerprint;
            _models = models ?? Array.Empty<VoxelPreviewModel>();
        }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(_planFingerprint))
            {
                throw new InvalidOperationException(
                    "Runtime reviewer catalog requires a plan fingerprint.");
            }
            if (_models == null || _models.Length == 0)
            {
                throw new InvalidOperationException(
                    "Runtime reviewer catalog contains no models.");
            }

            var modelsById = new Dictionary<string, VoxelPreviewModel>(
                StringComparer.Ordinal);
            for (int i = 0; i < _models.Length; i++)
            {
                VoxelPreviewModel model = _models[i] ??
                    throw new InvalidOperationException(
                        "Runtime reviewer catalog contains a null model.");
                if (string.IsNullOrWhiteSpace(model.Id) ||
                    !modelsById.TryAdd(model.Id, model))
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer model ids must be non-empty and unique.");
                }

                ValidateAssets(
                    model.Id,
                    model.Assembly,
                    model.Animation,
                    model.PoseAuthored);
                if (model.BakedTriangleCount < 0)
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer baked triangle count cannot be negative: " +
                        model.Id);
                }
                if (model.PoseAuthored)
                    ValidatePoses(model);
                else if (model.Poses != null && model.Poses.Length != 0)
                    throw new InvalidOperationException(
                        "Static runtime reviewer model must not declare poses: " +
                        model.Id);

                if (model.Kind != VoxelPreviewModelKind.Avatar &&
                    model.Kind != VoxelPreviewModelKind.Equipment &&
                    model.Kind != VoxelPreviewModelKind.Model)
                {
                    throw new InvalidOperationException(
                        "Unsupported runtime reviewer model kind.");
                }
            }

            for (int i = 0; i < _models.Length; i++)
                ValidateRootSockets(_models[i], modelsById);
        }

        private static void ValidateRootSockets(
            VoxelPreviewModel model,
            IReadOnlyDictionary<string, VoxelPreviewModel> modelsById)
        {
            VoxelPreviewRootSocket[] sockets =
                model.RootSockets ??
                Array.Empty<VoxelPreviewRootSocket>();
            var frames = new HashSet<string>(StringComparer.Ordinal);
            string previousFrame = null;
            for (int i = 0; i < sockets.Length; i++)
            {
                VoxelPreviewRootSocket socket = sockets[i] ??
                    throw new InvalidOperationException(
                        "Runtime reviewer model contains a null root socket: " +
                        model.Id);
                if (string.IsNullOrWhiteSpace(socket.Frame) ||
                    string.IsNullOrWhiteSpace(socket.Capability) ||
                    string.IsNullOrWhiteSpace(socket.Side) ||
                    !frames.Add(socket.Frame))
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer root socket identity is invalid: " +
                        model.Id);
                }
                if (previousFrame != null &&
                    string.CompareOrdinal(previousFrame, socket.Frame) > 0)
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer root sockets must be deterministically ordered: " +
                        model.Id);
                }
                previousFrame = socket.Frame;

                VoxelPreviewSocketChoice[] choices =
                    socket.Choices ??
                    Array.Empty<VoxelPreviewSocketChoice>();
                var pairs = new HashSet<string>(StringComparer.Ordinal);
                string previousChoice = null;
                for (int j = 0; j < choices.Length; j++)
                {
                    VoxelPreviewSocketChoice choice = choices[j] ??
                        throw new InvalidOperationException(
                            "Runtime reviewer root socket contains a null content choice: " +
                            model.Id + "/" + socket.Frame);
                    if (string.IsNullOrWhiteSpace(choice.ChildModelId) ||
                        string.IsNullOrWhiteSpace(choice.ChildAnchorFrame) ||
                        !modelsById.TryGetValue(
                            choice.ChildModelId,
                            out VoxelPreviewModel childModel))
                    {
                        throw new InvalidOperationException(
                            "Runtime reviewer root socket content choice is invalid: " +
                            model.Id + "/" + socket.Frame);
                    }
                    string pairKey =
                        choice.ChildModelId + "\n" + choice.ChildAnchorFrame;
                    if (!pairs.Add(pairKey))
                    {
                        throw new InvalidOperationException(
                            "Runtime reviewer root socket content choices must be unique: " +
                            model.Id + "/" + socket.Frame);
                    }
                    if (previousChoice != null &&
                        string.CompareOrdinal(previousChoice, pairKey) > 0)
                    {
                        throw new InvalidOperationException(
                            "Runtime reviewer root socket content choices must be deterministically ordered: " +
                            model.Id + "/" + socket.Frame);
                    }
                    previousChoice = pairKey;

                    ValidatePartReferences(
                        model,
                        childModel,
                        choice.PartReferences,
                        socket.Frame);
                }
            }
        }

        private static void ValidatePartReferences(
            VoxelPreviewModel rootModel,
            VoxelPreviewModel childModel,
            VoxelPreviewPartReference[] references,
            string rootSocketFrame)
        {
            references ??= Array.Empty<VoxelPreviewPartReference>();
            var identities = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < references.Length; i++)
            {
                VoxelPreviewPartReference reference = references[i] ??
                    throw new InvalidOperationException(
                        "Runtime reviewer root socket contains a null owned-part reference: " +
                        rootModel.Id + "/" + rootSocketFrame);
                if (string.IsNullOrWhiteSpace(reference.RootPartName) ||
                    string.IsNullOrWhiteSpace(reference.RootPartAnchorFrame) ||
                    string.IsNullOrWhiteSpace(reference.TargetSocketFrame))
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer owned-part reference identity is incomplete: " +
                        rootModel.Id + "/" + rootSocketFrame);
                }
                string key = reference.RootPartName + "\n" +
                             reference.RootPartAnchorFrame + "\n" +
                             reference.TargetSocketFrame;
                if (!identities.Add(key))
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer owned-part references must be unique: " +
                        rootModel.Id + "/" + rootSocketFrame);
                }

                int partIndex = FindPartIndex(
                    rootModel.Assembly,
                    reference.RootPartName);
                int anchorIndex = FindSocketIndex(
                    rootModel.Assembly,
                    reference.RootPartAnchorFrame);
                if (partIndex < 0 ||
                    anchorIndex < 0 ||
                    rootModel.Assembly.GetSocket(anchorIndex).ParentPartIndex !=
                    partIndex)
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer owned-part reference is stale for root model: " +
                        rootModel.Id + "/" + rootSocketFrame);
                }
                if (FindSocketIndex(
                        childModel.Assembly,
                        reference.TargetSocketFrame) < 0)
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer owned-part target socket is stale for child model: " +
                        childModel.Id + "/" + reference.TargetSocketFrame);
                }
            }
        }

        private static int FindPartIndex(
            VoxelAssemblyAsset assembly,
            string name)
        {
            for (int i = 0; i < assembly.PartCount; i++)
                if (string.Equals(
                        assembly.GetPart(i).Name,
                        name,
                        StringComparison.Ordinal))
                    return i;
            return -1;
        }

        private static int FindSocketIndex(
            VoxelAssemblyAsset assembly,
            string name)
        {
            for (int i = 0; i < assembly.SocketCount; i++)
                if (string.Equals(
                        assembly.GetSocket(i).Name,
                        name,
                        StringComparison.Ordinal))
                    return i;
            return -1;
        }

        private static void ValidateAssets(
            string id,
            VoxelAssemblyAsset assembly,
            VoxelAnimationAsset animation,
            bool animationRequired)
        {
            if (assembly == null ||
                (animationRequired && animation == null))
            {
                throw new InvalidOperationException(
                    "Runtime reviewer model requires baked assembly" +
                    (animationRequired ? " and animation" : string.Empty) + ": " +
                    id);
            }
            if (animation != null && animation.Assembly != assembly)
            {
                throw new InvalidOperationException(
                    "Runtime reviewer animation targets a different assembly: " +
                    id);
            }
        }

        private static void ValidatePoses(VoxelPreviewModel model)
        {
            if (model.Poses == null || model.Poses.Length == 0)
            {
                throw new InvalidOperationException(
                    "Runtime reviewer model requires planned poses: " +
                    model.Id);
            }

            var names = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < model.Poses.Length; i++)
            {
                VoxelPreviewPose planned = model.Poses[i];
                if (planned == null ||
                    string.IsNullOrWhiteSpace(planned.Name) ||
                    !names.Add(planned.Name))
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer pose names must be non-empty and unique: " +
                        model.Id);
                }
                if (!model.Animation.TryGetClipIndex(
                        planned.Name,
                        out int clipIndex))
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer planned pose is missing from baked animation: " +
                        model.Id + "/" + planned.Name);
                }
                VoxelAnimationClip clip =
                    model.Animation.GetClip(clipIndex);
                if (clip.Loop != planned.Loop)
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer planned loop flag differs from baked animation: " +
                        model.Id + "/" + planned.Name);
                }
            }
        }

    }
}
