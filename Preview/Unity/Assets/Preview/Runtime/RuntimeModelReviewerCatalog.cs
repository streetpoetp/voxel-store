using System;
using System.Collections.Generic;
using Hero.Voxel.Runtime.Assets;
using UnityEngine;

namespace VoxelStore.Preview.Runtime
{
    public enum RuntimeReviewerModelKind : byte
    {
        Avatar = 0,
        Equipment = 1
    }

    public enum RuntimeReviewerContext : byte
    {
        Mounted = 0,
        Isolated = 1
    }

    [Serializable]
    public sealed class RuntimeReviewerClip
    {
        public string Name;
        public bool Loop;
    }

    [Serializable]
    public sealed class RuntimeReviewerMountedEquipment
    {
        public string Id;
        public string ParentSocket;
        public VoxelAssemblyAsset Assembly;
        public VoxelAnimationAsset Animation;
    }

    [Serializable]
    public sealed class RuntimeReviewerHolder
    {
        public string Id;
        public string ParentSocket;
        public VoxelAssemblyAsset Assembly;
        public VoxelAnimationAsset Animation;
    }

    [Serializable]
    public sealed class RuntimeReviewerModel
    {
        public string Id;
        public RuntimeReviewerModelKind Kind;
        public VoxelAssemblyAsset Assembly;
        public VoxelAnimationAsset Animation;
        public RuntimeReviewerClip[] Clips = Array.Empty<RuntimeReviewerClip>();
        public RuntimeReviewerMountedEquipment[] MountedEquipment =
            Array.Empty<RuntimeReviewerMountedEquipment>();
        public RuntimeReviewerHolder Holder;

        public bool SupportsIsolatedContext =>
            Kind == RuntimeReviewerModelKind.Equipment;

        public bool SupportsMountedContext =>
            Kind == RuntimeReviewerModelKind.Avatar ||
            (Kind == RuntimeReviewerModelKind.Equipment &&
             Holder != null &&
             Holder.Assembly != null &&
             Holder.Animation != null);
    }

    public sealed class RuntimeModelReviewerCatalog : ScriptableObject
    {
        [SerializeField] private string _planFingerprint;
        [SerializeField] private RuntimeReviewerModel[] _models =
            Array.Empty<RuntimeReviewerModel>();

        public string PlanFingerprint => _planFingerprint;
        public IReadOnlyList<RuntimeReviewerModel> Models => _models;
        public int Count => _models?.Length ?? 0;

        public RuntimeReviewerModel GetModel(int index) => _models[index];

        public void Configure(
            string planFingerprint,
            RuntimeReviewerModel[] models)
        {
            _planFingerprint = planFingerprint;
            _models = models ?? Array.Empty<RuntimeReviewerModel>();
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

            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < _models.Length; i++)
            {
                RuntimeReviewerModel model = _models[i] ??
                    throw new InvalidOperationException(
                        "Runtime reviewer catalog contains a null model.");
                if (string.IsNullOrWhiteSpace(model.Id) || !ids.Add(model.Id))
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer model ids must be non-empty and unique.");
                }

                ValidateAssets(
                    model.Id,
                    model.Assembly,
                    model.Animation);
                ValidateClips(model);

                if (model.Kind == RuntimeReviewerModelKind.Avatar)
                {
                    ValidateMountedEquipment(model);
                }
                else if (model.Kind == RuntimeReviewerModelKind.Equipment)
                {
                    if (model.Holder != null)
                    {
                        ValidateAssets(
                            model.Holder.Id,
                            model.Holder.Assembly,
                            model.Holder.Animation);
                        if (string.IsNullOrWhiteSpace(
                                model.Holder.ParentSocket))
                        {
                            throw new InvalidOperationException(
                                "Mounted equipment holder requires a parent socket.");
                        }
                    }
                }
                else
                {
                    throw new InvalidOperationException(
                        "Unsupported runtime reviewer model kind.");
                }
            }
        }

        private static void ValidateAssets(
            string id,
            VoxelAssemblyAsset assembly,
            VoxelAnimationAsset animation)
        {
            if (assembly == null || animation == null)
            {
                throw new InvalidOperationException(
                    "Runtime reviewer model requires baked assembly and animation: " +
                    id);
            }
            if (animation.Assembly != assembly)
            {
                throw new InvalidOperationException(
                    "Runtime reviewer animation targets a different assembly: " +
                    id);
            }
        }

        private static void ValidateClips(RuntimeReviewerModel model)
        {
            if (model.Clips == null || model.Clips.Length == 0)
            {
                throw new InvalidOperationException(
                    "Runtime reviewer model requires planned clips: " +
                    model.Id);
            }

            var names = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < model.Clips.Length; i++)
            {
                RuntimeReviewerClip planned = model.Clips[i];
                if (planned == null ||
                    string.IsNullOrWhiteSpace(planned.Name) ||
                    !names.Add(planned.Name))
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer clip names must be non-empty and unique: " +
                        model.Id);
                }
                if (!model.Animation.TryGetClipIndex(
                        planned.Name,
                        out int clipIndex))
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer planned clip is missing from baked animation: " +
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

        private static void ValidateMountedEquipment(
            RuntimeReviewerModel model)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            RuntimeReviewerMountedEquipment[] bindings =
                model.MountedEquipment ??
                Array.Empty<RuntimeReviewerMountedEquipment>();
            for (int i = 0; i < bindings.Length; i++)
            {
                RuntimeReviewerMountedEquipment binding = bindings[i] ??
                    throw new InvalidOperationException(
                        "Runtime reviewer avatar contains null mounted equipment.");
                if (string.IsNullOrWhiteSpace(binding.Id) ||
                    !ids.Add(binding.Id) ||
                    string.IsNullOrWhiteSpace(binding.ParentSocket))
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer mounted equipment identity/socket is invalid: " +
                        model.Id);
                }
                ValidateAssets(
                    binding.Id,
                    binding.Assembly,
                    binding.Animation);
            }
        }
    }
}
