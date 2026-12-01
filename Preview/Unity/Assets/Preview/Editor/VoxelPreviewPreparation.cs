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
    internal readonly struct PreviewAttachmentBinding
    {
        internal PreviewAttachmentBinding(
            PreviewUnitContract holder,
            string parentSocket,
            string childAnchor,
            PreviewPartReferenceContract[] partReferences)
        {
            Holder = holder;
            ParentSocket = parentSocket;
            ChildAnchor = childAnchor;
            PartReferences = partReferences ??
                Array.Empty<PreviewPartReferenceContract>();
        }

        internal PreviewUnitContract Holder { get; }
        internal string ParentSocket { get; }
        internal string ChildAnchor { get; }
        internal PreviewPartReferenceContract[] PartReferences { get; }
    }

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

        internal static VoxelPreviewCatalog PrepareCandidates(
            IEnumerable<string> candidateIds)
        {
            if (candidateIds == null)
                throw new ArgumentNullException(nameof(candidateIds));

            PreviewPlanContract plan =
                PreviewPlanClient.Load(candidateIds);
            List<BakedPreviewUnit> baked =
                PreviewBake.BakeFocused(plan);
            PreviewVariantCoverage.ValidateAll(baked);
            if (baked.Count != plan.Units.Length)
            {
                throw new InvalidOperationException(
                    "Focused Voxel Preview bake count differs from preview plan.");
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
                        .ToArray(),
                    RootSockets = BuildRootSockets(
                        unit,
                        plan.Units)
                };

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

        internal static VoxelPreviewRootSocket[] BuildRootSockets(
            PreviewUnitContract parent,
            IEnumerable<PreviewUnitContract> units)
        {
            if (parent == null)
                throw new ArgumentNullException(nameof(parent));
            if (units == null)
                throw new ArgumentNullException(nameof(units));

            return (parent.ParentSockets ??
                    Array.Empty<PreviewInterfaceContract>())
                .Where(IsValidInterface)
                .OrderBy(socket => socket.Frame, StringComparer.Ordinal)
                .Select(socket =>
                    new VoxelPreviewRootSocket
                    {
                        Frame = socket.Frame,
                        Capability = socket.Capability,
                        Side = socket.Side,
                        Choices = units
                            .Where(child =>
                                child != null &&
                                !string.Equals(
                                    child.Id,
                                    parent.Id,
                                    StringComparison.Ordinal))
                            .OrderBy(
                                child => child.Id,
                                StringComparer.Ordinal)
                            .SelectMany(child =>
                                (child.ChildAnchors ??
                                 Array.Empty<PreviewInterfaceContract>())
                                .Where(IsValidInterface)
                                .Where(anchor =>
                                    InterfacesMatch(
                                        socket,
                                        anchor))
                                .OrderBy(
                                    anchor => anchor.Frame,
                                    StringComparer.Ordinal)
                                .Select(anchor =>
                                    new VoxelPreviewSocketChoice
                                    {
                                        ChildModelId = child.Id,
                                        ChildAnchorFrame = anchor.Frame,
                                        PartReferences =
                                            ToRuntimeReferences(
                                                socket.PartReferences,
                                                child.SocketFrames)
                                    }))
                            .ToArray()
                    })
                .ToArray();
        }

        internal static string CatalogForKind(
            PreviewUnitContract unit)
        {
            if (IsKind(unit, "avatar"))
                return "Avatars";
            if (IsKind(unit, "equipment"))
                return "Equipment";
            if (IsKind(unit, "model"))
                return "Models";
            throw new InvalidOperationException(
                "Unsupported preview unit kind: " +
                unit?.Kind);
        }

        internal static bool IsAttachedSubject(
            PreviewUnitContract unit) =>
            IsKind(unit, "equipment") ||
            (IsKind(unit, "model") &&
             (unit.ChildAnchors ??
              Array.Empty<PreviewInterfaceContract>())
             .Any(IsValidInterface));

        internal static bool IsRootSubject(
            PreviewUnitContract unit) =>
            IsKind(unit, "avatar") ||
            (IsKind(unit, "model") &&
             !IsAttachedSubject(unit));

        internal static bool TryResolveAttachmentBinding(
            PreviewUnitContract child,
            IEnumerable<PreviewUnitContract> units,
            out PreviewAttachmentBinding binding)
        {
            binding = default;
            if (!IsAttachedSubject(child))
                return false;

            foreach (PreviewUnitContract parent in units
                         .Where(parent =>
                             parent != null &&
                             !string.Equals(
                                 parent.Id,
                                 child.Id,
                                 StringComparison.Ordinal))
                         .OrderBy(
                             parent => parent.Id,
                             StringComparer.Ordinal))
            {
                foreach (PreviewInterfaceContract socket in
                         (parent.ParentSockets ??
                          Array.Empty<PreviewInterfaceContract>())
                         .Where(IsValidInterface)
                         .OrderBy(
                             x => x.Frame,
                             StringComparer.Ordinal))
                foreach (PreviewInterfaceContract anchor in
                         (child.ChildAnchors ??
                          Array.Empty<PreviewInterfaceContract>())
                         .Where(IsValidInterface)
                         .OrderBy(
                             x => x.Frame,
                             StringComparer.Ordinal))
                {
                    if (!InterfacesMatch(socket, anchor))
                        continue;
                    binding = new PreviewAttachmentBinding(
                        parent,
                        socket.Frame,
                        anchor.Frame,
                        ToPlanReferences(
                            socket.PartReferences,
                            child.SocketFrames));
                    return true;
                }
            }
            return false;
        }

        private static PreviewPartReferenceContract[] ToPlanReferences(
            PreviewPartReferenceContract[] references,
            string[] childSocketFrames)
        {
            var frames = new HashSet<string>(
                childSocketFrames ?? Array.Empty<string>(),
                StringComparer.Ordinal);
            return (references ?? Array.Empty<PreviewPartReferenceContract>())
                .Where(reference =>
                    reference != null &&
                    !string.IsNullOrWhiteSpace(reference.TargetSocket) &&
                    frames.Contains(reference.TargetSocket))
                .ToArray();
        }

        private static VoxelPreviewPartReference[] ToRuntimeReferences(
            PreviewPartReferenceContract[] references,
            string[] childSocketFrames)
        {
            return ToPlanReferences(references, childSocketFrames)
                .Select(reference => new VoxelPreviewPartReference
                {
                    RootPartName = reference.RootPartName,
                    RootPartAnchorFrame = reference.PartAnchor,
                    TargetSocketFrame = reference.TargetSocket
                })
                .ToArray();
        }

        internal static bool IsValidInterface(
            PreviewInterfaceContract item) =>
            item != null &&
            !string.IsNullOrWhiteSpace(item.Capability) &&
            !string.IsNullOrWhiteSpace(item.Side) &&
            !string.IsNullOrWhiteSpace(item.Frame);

        internal static bool InterfacesMatch(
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

    }
}
