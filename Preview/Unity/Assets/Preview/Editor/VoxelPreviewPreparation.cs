using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Hero.Voxel.Editor.Preview;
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
        internal const string Theme =
            "Assets/Preview/Runtime/UI/VoxelStoreTheme.tss";
        internal const string Font =
            "Assets/Preview/Runtime/UI/Tiny5Duo-Regular.ttf";
        internal const string FontAsset =
            "Assets/Preview/Runtime/UI/Tiny5Duo-Regular SDF.asset";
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
                            : IsKind(unit, "model")
                                ? VoxelPreviewModelKind.Model
                                : throw new InvalidOperationException(
                                    "Unsupported runtime reviewer kind: " +
                                    unit.Kind),
                    PoseAuthored = string.Equals(
                        unit.Presentation,
                        "pose-authored",
                        StringComparison.Ordinal),
                    BakedTriangleCount =
                        VoxelAssemblyEditorMetrics
                            .Calculate(baked.Assembly)
                            .TriangleCount,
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
                    model.PrimaryWeaponChoices =
                        BuildPrimaryWeaponChoices(
                            unit,
                            equipmentUnits,
                            model.MountedEquipment,
                            bakedById);
                }
                else if (model.Kind ==
                         VoxelPreviewModelKind.Equipment &&
                         holderUnit != null)
                {
                    BakedPreviewUnit holder =
                        bakedById[holderUnit.Id];
                    model.Holder =
                        new VoxelPreviewHolder
                        {
                            Id = holderUnit.Id,
                            ParentSocket =
                                "Equip.Hand.Right.0",
                            ChildAnchor = "Mount",
                            Assembly = holder.Assembly,
                            Animation = holder.Animation
                        };
                }
                else if (model.Kind == VoxelPreviewModelKind.Model)
                {
                    model.MountedEquipment =
                        BuildGenericAttachments(
                            unit,
                            plan.Units,
                            bakedById);
                    if (model.MountedEquipment.Length == 0)
                    {
                        model.Holder = BuildGenericHolder(
                            unit,
                            plan.Units,
                            bakedById);
                    }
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
                ChildAnchor = "Mount",
                Assembly = baked.Assembly,
                Animation = baked.Animation
            };
        }

        private static VoxelPreviewMountedEquipment[]
            BuildPrimaryWeaponChoices(
                PreviewUnitContract avatar,
                PreviewUnitContract[] equipment,
                VoxelPreviewMountedEquipment[] mountedDefaults,
                IReadOnlyDictionary<string, BakedPreviewUnit> bakedById)
        {
            if (equipment.Length == 0 ||
                mountedDefaults == null ||
                mountedDefaults.Length == 0)
            {
                return Array.Empty<VoxelPreviewMountedEquipment>();
            }

            PreviewInterfaceContract primarySocket =
                (avatar.ParentSockets ??
                 Array.Empty<PreviewInterfaceContract>())
                .Where(IsValidInterface)
                .Where(x =>
                    string.Equals(
                        x.Capability,
                        "Hand",
                        StringComparison.Ordinal) &&
                    string.Equals(
                        x.Side,
                        "Right",
                        StringComparison.Ordinal))
                .OrderBy(x => x.Frame, StringComparer.Ordinal)
                .FirstOrDefault();
            if (primarySocket == null)
                return Array.Empty<VoxelPreviewMountedEquipment>();

            string defaultId = mountedDefaults[0].Id;
            return equipment
                .Select(unit => new
                {
                    Unit = unit,
                    Anchor =
                        (unit.ChildAnchors ??
                         Array.Empty<PreviewInterfaceContract>())
                        .Where(IsValidInterface)
                        .Where(anchor =>
                            InterfacesMatch(
                                primarySocket,
                                anchor))
                        .OrderBy(
                            anchor => anchor.Frame,
                            StringComparer.Ordinal)
                        .FirstOrDefault()
                })
                .Where(x => x.Anchor != null)
                .OrderBy(
                    x => string.Equals(
                        x.Unit.Id,
                        defaultId,
                        StringComparison.Ordinal)
                        ? 0
                        : 1)
                .ThenBy(
                    x => ModelName(x.Unit),
                    StringComparer.Ordinal)
                .Select(x =>
                {
                    BakedPreviewUnit baked =
                        bakedById[x.Unit.Id];
                    return new VoxelPreviewMountedEquipment
                    {
                        Id = x.Unit.Id,
                        ParentSocket = primarySocket.Frame,
                        ChildAnchor = x.Anchor.Frame,
                        Assembly = baked.Assembly,
                        Animation = baked.Animation
                    };
                })
                .ToArray();
        }

        private static VoxelPreviewMountedEquipment[] BuildGenericAttachments(
            PreviewUnitContract parent,
            IEnumerable<PreviewUnitContract> units,
            IReadOnlyDictionary<string, BakedPreviewUnit> bakedById)
        {
            if (parent?.ParentSockets == null || parent.ParentSockets.Length == 0)
                return Array.Empty<VoxelPreviewMountedEquipment>();
            var result = new List<VoxelPreviewMountedEquipment>(2);
            var used = new HashSet<string>(StringComparer.Ordinal);
            foreach (PreviewInterfaceContract socket in parent.ParentSockets
                         .Where(IsValidInterface)
                         .OrderBy(x => x.Frame, StringComparer.Ordinal))
            {
                var match = units
                    .Where(child =>
                        child != null &&
                        !string.Equals(child.Id, parent.Id, StringComparison.Ordinal) &&
                        !used.Contains(child.Id))
                    .OrderBy(child => child.Id, StringComparer.Ordinal)
                    .SelectMany(child =>
                        (child.ChildAnchors ?? Array.Empty<PreviewInterfaceContract>())
                        .Where(IsValidInterface)
                        .Where(anchor => InterfacesMatch(socket, anchor))
                        .OrderBy(anchor => anchor.Frame, StringComparer.Ordinal)
                        .Select(anchor => new { Child = child, Anchor = anchor }))
                    .FirstOrDefault();
                if (match == null)
                    continue;
                BakedPreviewUnit baked = bakedById[match.Child.Id];
                result.Add(new VoxelPreviewMountedEquipment
                {
                    Id = match.Child.Id,
                    ParentSocket = socket.Frame,
                    ChildAnchor = match.Anchor.Frame,
                    Assembly = baked.Assembly,
                    Animation = baked.Animation
                });
                used.Add(match.Child.Id);
                if (result.Count == 2)
                    break;
            }
            return result.ToArray();
        }

        private static VoxelPreviewHolder BuildGenericHolder(
            PreviewUnitContract child,
            IEnumerable<PreviewUnitContract> units,
            IReadOnlyDictionary<string, BakedPreviewUnit> bakedById)
        {
            if (child?.ChildAnchors == null || child.ChildAnchors.Length == 0)
                return null;
            foreach (PreviewUnitContract parent in units
                         .Where(parent =>
                             parent != null &&
                             !string.Equals(parent.Id, child.Id, StringComparison.Ordinal))
                         .OrderBy(parent => parent.Id, StringComparer.Ordinal))
            {
                foreach (PreviewInterfaceContract socket in
                         (parent.ParentSockets ?? Array.Empty<PreviewInterfaceContract>())
                         .Where(IsValidInterface)
                         .OrderBy(x => x.Frame, StringComparer.Ordinal))
                foreach (PreviewInterfaceContract anchor in child.ChildAnchors
                         .Where(IsValidInterface)
                         .OrderBy(x => x.Frame, StringComparer.Ordinal))
                {
                    if (!InterfacesMatch(socket, anchor))
                        continue;
                    BakedPreviewUnit holder = bakedById[parent.Id];
                    return new VoxelPreviewHolder
                    {
                        Id = parent.Id,
                        ParentSocket = socket.Frame,
                        ChildAnchor = anchor.Frame,
                        Assembly = holder.Assembly,
                        Animation = holder.Animation
                    };
                }
            }
            return null;
        }

        private static bool IsValidInterface(
            PreviewInterfaceContract item) =>
            item != null &&
            !string.IsNullOrWhiteSpace(item.Capability) &&
            !string.IsNullOrWhiteSpace(item.Side) &&
            !string.IsNullOrWhiteSpace(item.Frame);

        private static bool InterfacesMatch(
            PreviewInterfaceContract parent,
            PreviewInterfaceContract child) =>
            string.Equals(
                parent.Capability,
                child.Capability,
                StringComparison.Ordinal) &&
            (string.Equals(parent.Side, "Any", StringComparison.Ordinal) ||
             string.Equals(child.Side, "Any", StringComparison.Ordinal) ||
             string.Equals(parent.Side, child.Side, StringComparison.Ordinal));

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
