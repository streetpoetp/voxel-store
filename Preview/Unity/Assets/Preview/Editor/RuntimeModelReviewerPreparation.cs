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
    internal static class RuntimeModelReviewerPaths
    {
        internal const string DerivedRoot =
            "Assets/__VoxelStorePreview/Reviewer";
        internal const string CatalogDirectory =
            DerivedRoot + "/Resources";
        internal const string CatalogAsset =
            CatalogDirectory +
            "/RuntimeModelReviewerCatalog.asset";
        internal const string Scene =
            "Assets/Preview/Runtime/RuntimeModelReviewer.unity";
        internal const string Ui =
            "Assets/Preview/Runtime/UI/RuntimeModelReviewer.uxml";
        internal const string PanelSettings =
            "Assets/Preview/Runtime/UI/RuntimeModelReviewerPanelSettings.asset";
        internal const string ReferenceShader =
            "Assets/Preview/Runtime/RuntimeReviewerSpatialReference.shader";
        internal const string GameStageShader =
            "Assets/Preview/Runtime/RuntimeReviewerGameStage.shader";
    }

    internal static class RuntimeModelReviewerPreparation
    {
        internal static RuntimeModelReviewerCatalog PrepareCurrent()
        {
            PreviewPlanContract plan =
                PreviewPlanClient.Load();
            List<BakedPreviewUnit> baked =
                PreviewBake.BakeAll(plan);
            PreviewVariantCoverage.ValidateAll(baked);
            if (baked.Count != plan.Units.Length)
            {
                throw new InvalidOperationException(
                    "Runtime reviewer bake count differs from preview plan.");
            }

            return RebuildCatalog(plan, baked);
        }

        internal static RuntimeModelReviewerCatalog RebuildCatalog(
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
            RuntimeReviewerModel[] models =
                BuildModels(plan, bakedById);

            if (AssetDatabase.IsValidFolder(
                    RuntimeModelReviewerPaths.DerivedRoot))
            {
                AssetDatabase.DeleteAsset(
                    RuntimeModelReviewerPaths.DerivedRoot);
            }

            string absoluteDirectory = Path.Combine(
                VoxelStorePreviewPaths.ProjectRoot,
                RuntimeModelReviewerPaths.CatalogDirectory.Replace(
                    '/',
                    Path.DirectorySeparatorChar));
            Directory.CreateDirectory(absoluteDirectory);
            AssetDatabase.Refresh();

            RuntimeModelReviewerCatalog catalog =
                ScriptableObject.CreateInstance<
                    RuntimeModelReviewerCatalog>();
            catalog.Configure(
                ComputePlanFingerprint(plan),
                models);
            catalog.Validate();
            AssetDatabase.CreateAsset(
                catalog,
                RuntimeModelReviewerPaths.CatalogAsset);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return catalog;
        }

        internal static RuntimeReviewerModel[] BuildModels(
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
                new RuntimeReviewerModel[plan.Units.Length];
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

                var model = new RuntimeReviewerModel
                {
                    Id = unit.Id,
                    Kind = IsKind(unit, "avatar")
                        ? RuntimeReviewerModelKind.Avatar
                        : IsKind(unit, "equipment")
                            ? RuntimeReviewerModelKind.Equipment
                            : throw new InvalidOperationException(
                                "Unsupported runtime reviewer kind: " +
                                unit.Kind),
                    Assembly = baked.Assembly,
                    Animation = baked.Animation,
                    Clips = unit.RequiredPoses
                        .Select(clip =>
                            new RuntimeReviewerClip
                            {
                                Name = clip.Name,
                                Loop = clip.Loop
                            })
                        .ToArray()
                };

                if (model.Kind ==
                    RuntimeReviewerModelKind.Avatar)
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
                        new RuntimeReviewerHolder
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

        private static RuntimeReviewerMountedEquipment[]
            BuildAvatarEquipment(
                PreviewUnitContract avatar,
                PreviewUnitContract[] equipment,
                IReadOnlyDictionary<string, int> avatarOrder,
                IReadOnlyDictionary<string, BakedPreviewUnit> bakedById)
        {
            if (equipment.Length == 0)
                return Array.Empty<RuntimeReviewerMountedEquipment>();

            int avatarIndex = avatarOrder[avatar.Id];
            int primaryIndex =
                avatarIndex % equipment.Length;
            var result =
                new List<RuntimeReviewerMountedEquipment>(2)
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

        private static RuntimeReviewerMountedEquipment Mounted(
            PreviewUnitContract unit,
            string parentSocket,
            IReadOnlyDictionary<string, BakedPreviewUnit> bakedById)
        {
            BakedPreviewUnit baked =
                bakedById[unit.Id];
            return new RuntimeReviewerMountedEquipment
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
