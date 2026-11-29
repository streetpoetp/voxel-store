using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEngine;
using VoxelStore.Preview.Runtime;

namespace VoxelStore.Preview.Editor
{
    internal static class VoxelPreviewPaths
    {
        internal const string DerivedRoot =
            "Assets/__VoxelStorePreview/Runtime";
        internal const string CatalogDirectory =
            DerivedRoot + "/Resources";
        internal const string CatalogAsset =
            CatalogDirectory +
            "/VoxelPreviewCatalog.asset";
        internal const string Scene =
            "Assets/_Game/Scenes/VoxelPreview.unity";
        internal const string Ui =
            "Assets/Preview/Runtime/UI/VoxelPreview.uxml";
        internal const string PanelSettings =
            "Assets/Preview/Runtime/UI/VoxelPreviewPanelSettings.asset";
        internal const string ReferenceShader =
            "Assets/Preview/Runtime/VoxelPreviewSpatialReference.shader";
        internal const string GameStageShader =
            "Assets/Preview/Runtime/VoxelPreviewGameStage.shader";
    }

    internal static class VoxelPreviewPreparation
    {
        internal static VoxelPreviewCatalog PrepareCurrent()
        {
            PreviewPlanContract plan =
                PreviewPlanClient.Load();
            List<BakedPreviewUnit> baked =
                PreviewBake.BakeAll(plan);
            PreviewVariantCoverage.ValidateAll(baked);
            if (baked.Count != plan.Units.Length)
            {
                throw new InvalidOperationException(
                    "Voxel Preview bake count differs from preview plan.");
            }

            return RebuildCatalog(plan, baked);
        }

        internal static VoxelPreviewCatalog RebuildCatalog(
            PreviewPlanContract plan,
            IReadOnlyList<BakedPreviewUnit> baked)
        {
            if (plan == null)
                throw new ArgumentNullException(nameof(plan));
            if (baked == null)
                throw new ArgumentNullException(nameof(baked));

            var bakedById = baked.ToDictionary(
                x => x.Unit.Id,
                StringComparer.Ordinal);
            VoxelPreviewModel[] models =
                BuildModels(plan, bakedById);

            if (AssetDatabase.IsValidFolder(
                    VoxelPreviewPaths.DerivedRoot))
            {
                AssetDatabase.DeleteAsset(
                    VoxelPreviewPaths.DerivedRoot);
            }

            string absoluteDirectory = Path.Combine(
                VoxelStorePreviewPaths.ProjectRoot,
                VoxelPreviewPaths.CatalogDirectory.Replace(
                    '/',
                    Path.DirectorySeparatorChar));
            Directory.CreateDirectory(absoluteDirectory);
            AssetDatabase.Refresh();

            VoxelPreviewCatalog catalog =
                ScriptableObject.CreateInstance<
                    VoxelPreviewCatalog>();
            catalog.Configure(
                ComputePlanFingerprint(plan),
                models);
            catalog.Validate();
            AssetDatabase.CreateAsset(
                catalog,
                VoxelPreviewPaths.CatalogAsset);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return catalog;
        }

        internal static VoxelPreviewModel[] BuildModels(
            PreviewPlanContract plan,
            IReadOnlyDictionary<string, BakedPreviewUnit> bakedById)
        {
            PreviewUnitContract[] equipmentUnits =
                plan.Units
                    .Where(x => IsKind(x, "equipment"))
                    .OrderBy(ModelName, StringComparer.Ordinal)
                    .ToArray();
            PreviewUnitContract[] avatarUnits =
                plan.Units
                    .Where(x => IsKind(x, "avatar"))
                    .OrderBy(ModelName, StringComparer.Ordinal)
                    .ToArray();
            var avatarOrder = avatarUnits
                .Select((unit, index) => new
                {
                    unit.Id,
                    Index = index
                })
                .ToDictionary(
                    x => x.Id,
                    x => x.Index,
                    StringComparer.Ordinal);
            PreviewUnitContract holderUnit =
                plan.Units
                    .Where(x => IsKind(x, "avatar"))
                    .OrderBy(x => x.Id, StringComparer.Ordinal)
                    .FirstOrDefault();

            var models =
                new VoxelPreviewModel[plan.Units.Length];
            for (int i = 0; i < plan.Units.Length; i++)
            {
                PreviewUnitContract unit = plan.Units[i];
                if (!bakedById.TryGetValue(
                        unit.Id,
                        out BakedPreviewUnit baked))
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer is missing baked unit: " +
                        unit.Id);
                }

                var model = new VoxelPreviewModel
                {
                    Id = unit.Id,
                    Kind = IsKind(unit, "avatar")
                        ? VoxelPreviewModelKind.Avatar
                        : IsKind(unit, "equipment")
                            ? VoxelPreviewModelKind.Equipment
                            : throw new InvalidOperationException(
                                "Unsupported runtime reviewer kind: " +
                                unit.Kind),
                    Assembly = baked.Assembly,
                    Animation = baked.Animation,
                    Poses = unit.RequiredPoses
                        .Select(pose =>
                            new VoxelPreviewPose
                            {
                                Name = pose.Name,
                                Loop = pose.Loop
                            })
                        .ToArray()
                };

                if (model.Kind ==
                    VoxelPreviewModelKind.Avatar)
                {
                    model.MountedEquipment =
                        BuildAvatarEquipment(
                            unit,
                            equipmentUnits,
                            avatarOrder,
                            bakedById);
                }
                else if (holderUnit != null)
                {
                    BakedPreviewUnit holder =
                        bakedById[holderUnit.Id];
                    model.Holder =
                        new VoxelPreviewHolder
                        {
                            Id = holderUnit.Id,
                            ParentSocket =
                                "Equip.Hand.Right.0",
                            Assembly = holder.Assembly,
                            Animation = holder.Animation
                        };
                }

                models[i] = model;
            }
            return models;
        }

        internal static string ComputePlanFingerprint(
            PreviewPlanContract plan)
        {
            string json = JsonUtility.ToJson(plan);
            using SHA256 sha = SHA256.Create();
            byte[] hash =
                sha.ComputeHash(
                    Encoding.UTF8.GetBytes(json));
            return BitConverter
                .ToString(hash)
                .Replace("-", string.Empty)
                .ToLowerInvariant();
        }

        private static VoxelPreviewMountedEquipment[]
            BuildAvatarEquipment(
                PreviewUnitContract avatar,
                PreviewUnitContract[] equipment,
                IReadOnlyDictionary<string, int> avatarOrder,
                IReadOnlyDictionary<string, BakedPreviewUnit> bakedById)
        {
            if (equipment.Length == 0)
                return Array.Empty<VoxelPreviewMountedEquipment>();

            int avatarIndex = avatarOrder[avatar.Id];
            int primaryIndex =
                avatarIndex % equipment.Length;
            var result =
                new List<VoxelPreviewMountedEquipment>(2)
                {
                    Mounted(
                        equipment[primaryIndex],
                        "Equip.Hand.Right.0",
                        bakedById)
                };

            if (equipment.Length > 1)
            {
                int secondaryIndex =
                    (avatarIndex +
                     Math.Max(1, equipment.Length / 2)) %
                    equipment.Length;
                if (secondaryIndex == primaryIndex)
                    secondaryIndex =
                        (primaryIndex + 1) %
                        equipment.Length;
                result.Add(
                    Mounted(
                        equipment[secondaryIndex],
                        "Equip.Hand.Left.0",
                        bakedById));
            }

            return result.ToArray();
        }

        private static VoxelPreviewMountedEquipment Mounted(
            PreviewUnitContract unit,
            string parentSocket,
            IReadOnlyDictionary<string, BakedPreviewUnit> bakedById)
        {
            BakedPreviewUnit baked =
                bakedById[unit.Id];
            return new VoxelPreviewMountedEquipment
            {
                Id = unit.Id,
                ParentSocket = parentSocket,
                Assembly = baked.Assembly,
                Animation = baked.Animation
            };
        }

        private static bool IsKind(
            PreviewUnitContract unit,
            string kind) =>
            unit != null &&
            string.Equals(
                unit.Kind,
                kind,
                StringComparison.Ordinal);

        private static string ModelName(
            PreviewUnitContract unit) =>
            Path.GetFileName(
                unit.SourceBase
                    .Replace('\\', '/')
                    .TrimEnd('/'));
    }
}
