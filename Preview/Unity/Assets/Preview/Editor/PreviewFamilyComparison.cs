using System;
using System.Collections.Generic;
using System.Linq;
using Hero.Voxel.Actor.Runtime.Unity;
using Hero.Voxel.Game.Runtime.Unity;
using Hero.Voxel.Render.Runtime.Unity;
using Hero.Voxel.Runtime.Assets;
using UnityEditor;
using UnityEngine;

namespace VoxelStore.Preview.Editor
{
    internal sealed class PreviewFamilyComparisonSession : IDisposable
    {
        private readonly GameObject _root;
        private readonly VoxelRenderWorld _world;
        private readonly List<ComparisonEntry> _entries;
        private readonly ComparisonLabelOverlay _labels;

        private PreviewFamilyComparisonSession(
            GameObject root,
            VoxelRenderWorld world,
            List<ComparisonEntry> entries,
            ComparisonLabelOverlay labels,
            PreviewPoseFamilyContract family)
        {
            _root = root;
            _world = world;
            _entries = entries;
            _labels = labels;
            Family = family;
        }

        internal PreviewPoseFamilyContract Family { get; }
        internal VoxelRenderWorld World => _world;
        internal int EntryCount => _entries.Count;
        internal string[] TakeNames => _entries.Select(x => x.TakeName).ToArray();
        internal float[] Durations => _entries.Select(x => x.Track.SelectedClip.Duration).ToArray();
        internal bool[] Loops => _entries.Select(x => x.Track.EffectiveLoop).ToArray();

        internal static PreviewFamilyComparisonSession Create(
            PreviewPlanContract plan,
            PreviewUnitContract unit,
            PreviewPoseFamilyContract family)
        {
            if (plan == null) throw new ArgumentNullException(nameof(plan));
            if (unit == null) throw new ArgumentNullException(nameof(unit));
            ValidateFamily(unit, family);

            var root = new GameObject("[Voxel Store Family Comparison]");
            root.tag = "EditorOnly";
            root.hideFlags =
                HideFlags.DontSaveInEditor |
                HideFlags.DontSaveInBuild;
            VoxelRenderWorld world = root.AddComponent<VoxelRenderWorld>();
            world.Initialize();
            var entries = new List<ComparisonEntry>(4);
            try
            {
                BakedAssets subject = Load(unit);
                bool attached =
                    VoxelPreviewPreparation.IsAttachedSubject(unit);
                PreviewAttachmentBinding binding = default;
                PreviewUnitContract holderUnit = null;
                if (attached)
                {
                    if (!VoxelPreviewPreparation.TryResolveAttachmentBinding(
                            unit,
                            plan.Units,
                            out binding))
                    {
                        throw new InvalidOperationException(
                            "Attached-model comparison requires a compatible planned holder: " +
                            unit.Id);
                    }
                    holderUnit = binding.Holder;
                }
                else if (!VoxelPreviewPreparation.IsRootSubject(unit))
                {
                    throw new InvalidOperationException(
                        "Unsupported comparison unit kind: " +
                        unit.Kind);
                }

                BakedAssets holder =
                    holderUnit == null ? default : Load(holderUnit);
                string holderPose =
                    holderUnit == null
                        ? null
                        : holderUnit.RequiredPoses
                            .OrderBy(x => x.Name, StringComparer.Ordinal)
                            .Select(x => x.Name)
                            .FirstOrDefault();

                foreach (string take in family.Takes)
                {
                    ComparisonEntry entry =
                        attached
                            ? EquipmentEntry.Create(
                                world,
                                take,
                                subject,
                                holder,
                                holderPose,
                                binding.ParentSocket,
                                binding.ChildAnchor,
                                binding.PartReferences)
                            : AvatarEntry.Create(
                                world,
                                take,
                                subject);
                    entries.Add(entry);
                }

                float maxWidth = 0f;
                foreach (ComparisonEntry entry in entries)
                {
                    entry.SetReviewOffset(Vector3.zero);
                    entry.SampleNormalized(0f);
                    maxWidth = Mathf.Max(maxWidth, entry.GetWorldBounds().size.x);
                }
                float spacing = Mathf.Max(3.25f, maxWidth * 1.35f + 0.75f);
                for (int i = 0; i < entries.Count; i++)
                    entries[i].SetReviewOffset(
                        new Vector3((i - 1.5f) * spacing, 0f, 0f));

                var labels = root.AddComponent<ComparisonLabelOverlay>();
                labels.SetEntries(entries);
                world.SubmitNow();
                return new PreviewFamilyComparisonSession(
                    root, world, entries, labels, family);
            }
            catch
            {
                foreach (ComparisonEntry entry in entries)
                    entry.Dispose();
                if (world != null) world.Clear();
                UnityEngine.Object.DestroyImmediate(root);
                throw;
            }
        }

        internal void StartRealtime()
        {
            foreach (ComparisonEntry entry in _entries)
                entry.StartRealtime();
            _world.SubmitNow();
        }

        internal float[] AdvanceRealtime(float deltaSeconds)
        {
            if (!float.IsFinite(deltaSeconds) || deltaSeconds < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
            float[] phases = new float[_entries.Count];
            for (int i = 0; i < _entries.Count; i++)
                phases[i] = _entries[i].AdvanceRealtime(deltaSeconds);
            _world.SubmitNow();
            return phases;
        }

        internal void SampleNormalized(
            float phase)
        {
            if (!float.IsFinite(phase) || phase < 0f || phase > 1f)
                throw new ArgumentOutOfRangeException(nameof(phase));
            foreach (ComparisonEntry entry in _entries)
                entry.SampleNormalized(phase);
            _world.SubmitNow();
        }

        internal Bounds GetWorldBounds()
        {
            if (_entries.Count == 0)
                throw new InvalidOperationException("Comparison has no entries.");
            Bounds bounds = _entries[0].GetWorldBounds();
            for (int i = 1; i < _entries.Count; i++)
                bounds.Encapsulate(_entries[i].GetWorldBounds());
            return bounds;
        }

        internal void ConfigureLabels(Camera camera)
        {
            _labels.Camera = camera;
        }

        public void Dispose()
        {
            foreach (ComparisonEntry entry in _entries)
                entry.Dispose();
            _entries.Clear();
            if (_world != null) _world.Clear();
            if (_root != null)
                UnityEngine.Object.DestroyImmediate(_root);
        }

        private static void ValidateFamily(
            PreviewUnitContract unit,
            PreviewPoseFamilyContract family)
        {
            if (family == null ||
                family.Takes == null ||
                family.Takes.Length != 4)
                throw new InvalidOperationException(
                    "Comparison family requires exactly four takes.");
            var planned = unit.RequiredPoses
                .ToDictionary(x => x.Name, x => x.Loop, StringComparer.Ordinal);
            foreach (string take in family.Takes)
            {
                if (!planned.TryGetValue(take, out bool loop) ||
                    loop != family.Loop)
                    throw new InvalidOperationException(
                        "Comparison take does not match Tool plan: " + take);
            }
        }

        private static BakedAssets Load(PreviewUnitContract unit)
        {
            PreviewBakePaths paths =
                PreviewBake.CreatePaths(unit, VoxelStorePreviewPaths.StoreRoot);
            VoxelAssemblyAsset assembly =
                AssetDatabase.LoadAssetAtPath<VoxelAssemblyAsset>(
                    paths.AssemblyAsset);
            VoxelAnimationAsset animation =
                AssetDatabase.LoadAssetAtPath<VoxelAnimationAsset>(
                    paths.AnimationAsset);
            if (assembly == null || animation == null)
                throw new InvalidOperationException(
                    "Baked comparison assets are unavailable for " + unit.Id);
            return new BakedAssets(assembly, animation);
        }

        private readonly struct BakedAssets
        {
            internal BakedAssets(
                VoxelAssemblyAsset assembly,
                VoxelAnimationAsset animation)
            {
                Assembly = assembly;
                Animation = animation;
            }

            internal VoxelAssemblyAsset Assembly { get; }
            internal VoxelAnimationAsset Animation { get; }
        }

        private abstract class ComparisonEntry : IDisposable
        {
            protected ComparisonEntry(string takeName)
            {
                TakeName = takeName;
            }

            internal string TakeName { get; }
            internal abstract VoxelModelAnimationTrack Track { get; }
            internal abstract void SetReviewOffset(Vector3 offset);
            internal abstract void StartRealtime();
            internal abstract float AdvanceRealtime(float deltaSeconds);
            internal abstract void SampleNormalized(float phase);
            internal abstract Bounds GetWorldBounds();
            internal Vector3 LabelPosition
            {
                get
                {
                    Bounds bounds = GetWorldBounds();
                    return bounds.center +
                           Vector3.up * (bounds.extents.y + 0.3f);
                }
            }

            public abstract void Dispose();
        }

        private sealed class AvatarEntry : ComparisonEntry
        {
            private readonly VoxelRenderInstance _instance;
            private readonly VoxelCompositeInstance _actor;
            private Vector3 _offset;

            private AvatarEntry(
                string takeName,
                VoxelRenderInstance instance,
                VoxelCompositeInstance actor)
                : base(takeName)
            {
                _instance = instance;
                _actor = actor;
            }

            internal static AvatarEntry Create(
                VoxelRenderWorld world,
                string takeName,
                BakedAssets assets)
            {
                VoxelRenderInstance instance =
                    world.Spawn(assets.Assembly, assets.Animation);
                instance.RequirePart("Body");
                return new AvatarEntry(
                    takeName,
                    instance,
                    new VoxelCompositeInstance(instance));
            }

            internal override VoxelModelAnimationTrack Track =>
                _actor.RootTrack;

            internal override void SetReviewOffset(Vector3 offset)
            {
                _offset = offset;
                _actor.SetWorldTransform(
                    _offset, Quaternion.identity, Vector3.one);
                _actor.Refresh();
            }

            internal override void StartRealtime()
            {
                _actor.Reset();
                _actor.SetWorldTransform(
                    _offset, Quaternion.identity, Vector3.one);
                VoxelCompositePoseOrchestrator.Apply(
                    _actor,
                    new VoxelCompositePosePlan(
                        new[]
                        {
                            VoxelCompositePoseCommand.Play(
                                VoxelCompositePoseTarget.Root,
                                new VoxelPoseSelection(
                                    new[]
                                    {
                                        new VoxelPoseName(
                                            TakeName)
                                    }))
                        }));
            }

            internal override float AdvanceRealtime(float deltaSeconds)
            {
                float phase = Track.Advance(deltaSeconds);
                _actor.Refresh();
                return phase;
            }

            internal override void SampleNormalized(
                float phase)
            {
                if (!Track.HasSelection ||
                    !string.Equals(
                        Track.SelectedClip.Clip.Name,
                        TakeName,
                        StringComparison.Ordinal))
                    Track.Select(new[] { TakeName });
                Track.SampleNormalized(phase);
                _actor.Refresh();
            }

            internal override Bounds GetWorldBounds() =>
                _actor.GetWorldBounds();

            public override void Dispose()
            {
                _actor.Dispose();
                _instance.Dispose();
            }
        }

        private sealed class EquipmentEntry : ComparisonEntry
        {
            private readonly VoxelRenderInstance _holderInstance;
            private readonly VoxelCompositeInstance _holder;
            private readonly VoxelRenderInstance _attached;
            private readonly VoxelCompositeBindingId _binding;
            private readonly VoxelRenderInstance _standalone;
            private readonly VoxelModelAnimationTrack _standaloneTrack;
            private readonly string _holderPose;
            private Vector3 _offset;

            private EquipmentEntry(
                string takeName,
                VoxelRenderInstance holderInstance,
                VoxelCompositeInstance holder,
                VoxelRenderInstance attached,
                VoxelCompositeBindingId binding,
                VoxelRenderInstance standalone,
                VoxelModelAnimationTrack standaloneTrack,
                string holderPose)
                : base(takeName)
            {
                _holderInstance = holderInstance;
                _holder = holder;
                _attached = attached;
                _binding = binding;
                _standalone = standalone;
                _standaloneTrack = standaloneTrack;
                _holderPose =
                    !string.IsNullOrWhiteSpace(holderPose)
                        ? holderPose
                        : throw new InvalidOperationException(
                            "Equipment comparison holder requires a planned pose.");
            }

            internal static EquipmentEntry Create(
                VoxelRenderWorld world,
                string takeName,
                BakedAssets subject,
                BakedAssets holderAssets,
                string holderPose,
                string parentSocket,
                string childAnchor,
                PreviewPartReferenceContract[] partReferences)
            {
                if (holderAssets.Assembly == null ||
                    holderAssets.Animation == null)
                    throw new InvalidOperationException(
                        "Attached-model comparison requires a baked pose-authored holder.");
                if (string.IsNullOrWhiteSpace(parentSocket) ||
                    string.IsNullOrWhiteSpace(childAnchor))
                    throw new InvalidOperationException(
                        "Attached-model comparison requires planned attachment frames.");

                VoxelRenderInstance holderInstance =
                    world.Spawn(
                        holderAssets.Assembly,
                        holderAssets.Animation);
                holderInstance.RequirePart("Body");
                var holder = new VoxelCompositeInstance(holderInstance);
                VoxelRenderInstance attached =
                    world.Spawn(subject.Assembly, subject.Animation);
                VoxelCompositeBindingId binding =
                    holder.Attach(
                        attached,
                        parentSocket,
                        childAnchor);
                try
                {
                    foreach (PreviewPartReferenceContract reference in
                             partReferences ??
                             Array.Empty<PreviewPartReferenceContract>())
                    {
                        holder.SetRootPartReference(
                            reference.RootPartName,
                            reference.PartAnchor,
                            binding,
                            reference.TargetSocket);
                    }
                }
                catch
                {
                    holder.Remove(binding);
                    holder.Dispose();
                    attached.Dispose();
                    holderInstance.Dispose();
                    throw;
                }
                VoxelRenderInstance standalone =
                    world.Spawn(subject.Assembly, subject.Animation);
                return new EquipmentEntry(
                    takeName,
                    holderInstance,
                    holder,
                    attached,
                    binding,
                    standalone,
                    new VoxelModelAnimationTrack(standalone),
                    holderPose);
            }

            internal override VoxelModelAnimationTrack Track =>
                _holder.GetAttachmentTrack(_binding);

            internal override void SetReviewOffset(Vector3 offset)
            {
                _offset = offset;
                ApplyReferencePosition(0f, false);
                _standaloneTrack.SetWorldTransform(
                    _offset + new Vector3(-0.9f, 0f, 0f),
                    Quaternion.identity,
                    Vector3.one);
                _holder.Refresh();
            }

            internal override void StartRealtime()
            {
                _holder.Reset();
                ApplyReferencePosition(0f, false);
                _holder.RootTrack.Select(new[] { _holderPose });
                _holder.RootTrack.SampleNormalized(0.5f);
                VoxelCompositePoseOrchestrator.Apply(
                    _holder,
                    new VoxelCompositePosePlan(
                        new[]
                        {
                            VoxelCompositePoseCommand.Play(
                                VoxelCompositePoseTarget.Binding(
                                    _binding),
                                new VoxelPoseSelection(
                                    new[]
                                    {
                                        new VoxelPoseName(
                                            TakeName)
                                    }))
                        }));
                _standaloneTrack.Play(new[] { TakeName });
            }

            internal override float AdvanceRealtime(float deltaSeconds)
            {
                float phase = Track.Advance(deltaSeconds);
                _standaloneTrack.Advance(deltaSeconds);
                ApplyReferencePosition(
                    phase,
                    Track.ReferenceInfluence < 0.9999f);
                _holder.Refresh();
                return phase;
            }

            internal override void SampleNormalized(
                float phase)
            {
                if (!Track.HasSelection ||
                    !string.Equals(
                        Track.SelectedClip.Clip.Name,
                        TakeName,
                        StringComparison.Ordinal))
                {
                    Track.Select(new[] { TakeName });
                    _standaloneTrack.Select(new[] { TakeName });
                }
                Track.SampleNormalized(phase);
                _standaloneTrack.SampleNormalized(phase);
                ApplyReferencePosition(
                    phase,
                    Track.ReferenceInfluence < 0.9999f);
                _holder.Refresh();
            }

            private void ApplyReferencePosition(
                float phase,
                bool moveReference)
            {
                Vector3 reference =
                    _offset + new Vector3(0.9f, 0f, 0f);
                if (moveReference)
                    reference += new Vector3(
                        phase * 0.9f,
                        0f,
                        -phase * 0.45f);
                _holder.SetWorldTransform(
                    reference,
                    Quaternion.identity,
                    Vector3.one);
            }

            internal override Bounds GetWorldBounds()
            {
                Bounds bounds = _holder.GetWorldBounds();
                bounds.Encapsulate(_standalone.GetWorldBounds());
                return bounds;
            }

            public override void Dispose()
            {
                _holder.Dispose();
                _attached.Dispose();
                _standalone.Dispose();
                _holderInstance.Dispose();
            }
        }

        private sealed class ComparisonLabelOverlay : MonoBehaviour
        {
            private List<ComparisonEntry> _entries;
            private GUIStyle _style;

            internal Camera Camera { get; set; }

            internal void SetEntries(
                List<ComparisonEntry> entries)
            {
                _entries = entries;
            }

            private void OnGUI()
            {
                if (Camera == null || _entries == null)
                    return;
                _style ??= new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = 18,
                    fontStyle = FontStyle.Bold
                };
                _style.normal.textColor = Color.white;
                foreach (ComparisonEntry entry in _entries)
                {
                    Vector3 screen =
                        Camera.WorldToScreenPoint(entry.LabelPosition);
                    if (screen.z <= 0f)
                        continue;
                    Rect rect = new Rect(
                        screen.x - 110f,
                        Screen.height - screen.y - 18f,
                        220f,
                        36f);
                    GUI.Label(rect, entry.TakeName, _style);
                }
            }
        }
    }
}

