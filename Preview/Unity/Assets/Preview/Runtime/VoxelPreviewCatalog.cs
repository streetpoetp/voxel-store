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

    public enum VoxelPreviewContext : byte
    {
        Mounted = 0,
        Isolated = 1
    }

    [Serializable]
    public sealed class VoxelPreviewPose
    {
        public string Name;
        public bool Loop;
    }

    [Serializable]
    public sealed class VoxelPreviewMountedEquipment
    {
        public string Id;
        public string ParentSocket;
        public string ChildAnchor = "Mount";
        public VoxelAssemblyAsset Assembly;
        public VoxelAnimationAsset Animation;
    }

    [Serializable]
    public sealed class VoxelPreviewHolder
    {
        public string Id;
        public string ParentSocket;
        public string ChildAnchor = "Mount";
        public VoxelAssemblyAsset Assembly;
        public VoxelAnimationAsset Animation;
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
        public VoxelPreviewMountedEquipment[] MountedEquipment =
            Array.Empty<VoxelPreviewMountedEquipment>();
        public VoxelPreviewMountedEquipment[] PrimaryWeaponChoices =
            Array.Empty<VoxelPreviewMountedEquipment>();
        public VoxelPreviewHolder Holder;

        public bool SupportsIsolatedContext =>
            Kind != VoxelPreviewModelKind.Avatar;

        public bool SupportsMountedContext =>
            Kind == VoxelPreviewModelKind.Avatar ||
            (MountedEquipment != null && MountedEquipment.Length > 0) ||
            (Holder != null && Holder.Assembly != null);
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

            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < _models.Length; i++)
            {
                VoxelPreviewModel model = _models[i] ??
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

                if (model.Kind == VoxelPreviewModelKind.Avatar)
                {
                    ValidateMountedEquipment(model);
                    ValidatePrimaryWeaponChoices(model);
                }
                else if (model.Kind == VoxelPreviewModelKind.Equipment ||
                         model.Kind == VoxelPreviewModelKind.Model)
                {
                    if (model.PrimaryWeaponChoices != null &&
                        model.PrimaryWeaponChoices.Length != 0)
                    {
                        throw new InvalidOperationException(
                            "Runtime reviewer primary weapon choices are avatar-only: " +
                            model.Id);
                    }
                    if (model.Holder != null)
                    {
                        ValidateAssets(
                            model.Holder.Id,
                            model.Holder.Assembly,
                            model.Holder.Animation,
                            animationRequired: false);
                        if (string.IsNullOrWhiteSpace(
                                model.Holder.ParentSocket) ||
                            string.IsNullOrWhiteSpace(
                                model.Holder.ChildAnchor))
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

        private static void ValidateMountedEquipment(
            VoxelPreviewModel model)
        {
            var ids = new HashSet<string>(StringComparer.Ordinal);
            VoxelPreviewMountedEquipment[] bindings =
                model.MountedEquipment ??
                Array.Empty<VoxelPreviewMountedEquipment>();
            for (int i = 0; i < bindings.Length; i++)
            {
                VoxelPreviewMountedEquipment binding = bindings[i] ??
                    throw new InvalidOperationException(
                        "Runtime reviewer avatar contains null mounted equipment.");
                if (string.IsNullOrWhiteSpace(binding.Id) ||
                    !ids.Add(binding.Id) ||
                    string.IsNullOrWhiteSpace(binding.ParentSocket) ||
                    string.IsNullOrWhiteSpace(binding.ChildAnchor))
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer mounted equipment identity/socket is invalid: " +
                        model.Id);
                }
                ValidateAssets(
                    binding.Id,
                    binding.Assembly,
                    binding.Animation,
                    animationRequired: false);
            }
        }

        private static void ValidatePrimaryWeaponChoices(
            VoxelPreviewModel model)
        {
            VoxelPreviewMountedEquipment[] choices =
                model.PrimaryWeaponChoices ??
                Array.Empty<VoxelPreviewMountedEquipment>();
            if (choices.Length == 0)
                return;

            var ids = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < choices.Length; i++)
            {
                VoxelPreviewMountedEquipment choice = choices[i] ??
                    throw new InvalidOperationException(
                        "Runtime reviewer avatar contains null primary weapon choice: " +
                        model.Id);
                if (string.IsNullOrWhiteSpace(choice.Id) ||
                    !ids.Add(choice.Id) ||
                    string.IsNullOrWhiteSpace(choice.ParentSocket) ||
                    string.IsNullOrWhiteSpace(choice.ChildAnchor))
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer primary weapon choice identity/socket is invalid: " +
                        model.Id);
                }
                ValidateAssets(
                    choice.Id,
                    choice.Assembly,
                    choice.Animation,
                    animationRequired: false);
            }

            VoxelPreviewMountedEquipment[] mounted =
                model.MountedEquipment ??
                Array.Empty<VoxelPreviewMountedEquipment>();
            if (mounted.Length == 0 ||
                !string.Equals(
                    choices[0].Id,
                    mounted[0].Id,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    choices[0].ParentSocket,
                    mounted[0].ParentSocket,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    choices[0].ChildAnchor,
                    mounted[0].ChildAnchor,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Runtime reviewer primary weapon choices must begin with the deterministic mounted default: " +
                    model.Id);
            }
        }
    }
}
