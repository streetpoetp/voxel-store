using System;
using System.Collections.Generic;
using System.Linq;
using Hero.Voxel.Actor.Runtime.Unity;
using Hero.Voxel.Render.Runtime.Unity;
using UnityEngine;

namespace VoxelStore.Preview.Runtime
{
    public static class VoxelPreviewGridLayout
    {
        public const float DefaultMargin = 1f;

        public static int ColumnsForCount(int count) =>
            count <= 0 ? 0 : Mathf.CeilToInt(Mathf.Sqrt(count));

        public static Vector3[] Calculate(
            IReadOnlyList<Bounds> bounds,
            float margin = DefaultMargin)
        {
            if (bounds == null || bounds.Count == 0)
                return Array.Empty<Vector3>();
            if (!float.IsFinite(margin) || margin < 0f)
                throw new ArgumentOutOfRangeException(nameof(margin));

            float cellWidth =
                bounds.Max(x => x.size.x) + margin;
            float cellDepth =
                bounds.Max(x => x.size.z) + margin;
            int columns = ColumnsForCount(bounds.Count);
            var positions = new Vector3[bounds.Count];

            for (int i = 0; i < bounds.Count; i++)
            {
                int row = i / columns;
                int column = i % columns;
                Bounds current = bounds[i];
                positions[i] =
                    new Vector3(
                        column * cellWidth - current.center.x,
                        -current.min.y,
                        -row * cellDepth - current.center.z);
            }
            return positions;
        }

        public static int CountXZOverlaps(
            IReadOnlyList<Bounds> bounds)
        {
            if (bounds == null)
                return 0;

            int overlaps = 0;
            for (int i = 0; i < bounds.Count; i++)
            for (int j = i + 1; j < bounds.Count; j++)
            {
                bool x =
                    bounds[i].min.x < bounds[j].max.x &&
                    bounds[i].max.x > bounds[j].min.x;
                bool z =
                    bounds[i].min.z < bounds[j].max.z &&
                    bounds[i].max.z > bounds[j].min.z;
                if (x && z)
                    overlaps++;
            }
            return overlaps;
        }

        public static Bounds Combine(
            IReadOnlyList<Bounds> bounds)
        {
            if (bounds == null || bounds.Count == 0)
                throw new ArgumentException(
                    "Grid bounds are required.",
                    nameof(bounds));

            Bounds combined = bounds[0];
            for (int i = 1; i < bounds.Count; i++)
                combined.Encapsulate(bounds[i]);
            return combined;
        }
    }

    public sealed class VoxelPreviewGridPresenter : IDisposable
    {
        private sealed class Entry
        {
            internal Entry(
                string id,
                VoxelRenderInstance root,
                VoxelActorInstance actor)
            {
                Id = id;
                Root = root;
                Actor = actor;
            }

            internal string Id { get; }
            internal VoxelRenderInstance Root { get; }
            internal VoxelActorInstance Actor { get; }

            internal Bounds GetWorldBounds() =>
                Actor != null
                    ? Actor.GetWorldBounds()
                    : Root.GetWorldBounds();

            internal void SetWorldPosition(Vector3 position)
            {
                if (Actor != null)
                {
                    Actor.SetWorldTransform(
                        position,
                        Quaternion.identity,
                        Vector3.one);
                }
                else
                {
                    Root.SetWorldTransform(
                        position,
                        Quaternion.identity,
                        Vector3.one);
                }
            }
        }

        private readonly VoxelRenderWorld _world;
        private readonly VoxelPreviewCatalog _catalog;
        private readonly List<VoxelActorInstance> _actors =
            new List<VoxelActorInstance>();
        private readonly List<VoxelRenderInstance> _instances =
            new List<VoxelRenderInstance>();
        private readonly List<VoxelModelAnimationTrack> _tracks =
            new List<VoxelModelAnimationTrack>();
        private readonly List<Entry> _entries =
            new List<Entry>();
        private readonly Dictionary<VoxelRenderInstance, string>
            _modelIdsByInstance =
                new Dictionary<VoxelRenderInstance, string>();
        private readonly Dictionary<string, Bounds>
            _boundsByModelId =
                new Dictionary<string, Bounds>(
                    StringComparer.Ordinal);

        private Bounds[] _worldBounds = Array.Empty<Bounds>();
        private string[] _entryIds = Array.Empty<string>();
        private Bounds _combinedBounds;
        private bool _hasCombinedBounds;
        private int _carriedEquipmentCount;
        private bool _disposed;

        public VoxelPreviewGridPresenter(
            VoxelRenderWorld world,
            VoxelPreviewCatalog catalog)
        {
            _world = world ??
                throw new ArgumentNullException(nameof(world));
            _catalog = catalog ??
                throw new ArgumentNullException(nameof(catalog));
            _world.Initialize();
        }

        public IReadOnlyList<string> EntryIds => _entryIds;
        public IReadOnlyList<Bounds> WorldBounds => _worldBounds;
        public IReadOnlyList<VoxelRenderInstance> Instances =>
            _instances;
        public IReadOnlyList<VoxelModelAnimationTrack> Tracks =>
            _tracks;
        public int RenderInstanceCount => _instances.Count;
        public int CarriedEquipmentCount =>
            _carriedEquipmentCount;
        public int SubmittedPartCount => _world.SubmittedPartCount;
        public bool HasContent => _entries.Count > 0;
        public Bounds CombinedBounds =>
            _hasCombinedBounds
                ? _combinedBounds
                : throw new InvalidOperationException(
                    "Grid has not been realized.");

        public void Load()
        {
            EnsureNotDisposed();
            DisposeContent();

            try
            {
                var measured =
                    new List<Bounds>(_catalog.Count);

                for (int i = 0; i < _catalog.Count; i++)
                {
                    VoxelPreviewModel model =
                        _catalog.GetModel(i);
                    if (model.Kind ==
                            VoxelPreviewModelKind.Avatar ||
                        (model.Kind == VoxelPreviewModelKind.Model &&
                         model.MountedEquipment != null &&
                         model.MountedEquipment.Length > 0))
                    {
                        LoadAvatar(model, measured);
                    }
                    else if (model.Kind ==
                                 VoxelPreviewModelKind.Equipment ||
                             model.Kind ==
                                 VoxelPreviewModelKind.Model)
                    {
                        LoadEquipment(model, measured);
                    }
                    else
                    {
                        throw new InvalidOperationException(
                            "Unsupported preview model kind: " +
                            model.Id);
                    }
                }

                Vector3[] offsets =
                    VoxelPreviewGridLayout.Calculate(measured);
                for (int i = 0; i < _entries.Count; i++)
                    _entries[i].SetWorldPosition(offsets[i]);

                _worldBounds =
                    new Bounds[_entries.Count];
                _entryIds =
                    new string[_entries.Count];
                _boundsByModelId.Clear();

                for (int i = 0; i < _entries.Count; i++)
                {
                    Entry entry = _entries[i];
                    Bounds bounds = entry.GetWorldBounds();
                    RequireFinite(bounds, entry.Id);
                    _worldBounds[i] = bounds;
                    _entryIds[i] = entry.Id;
                    _boundsByModelId[entry.Id] = bounds;
                }

                if (_worldBounds.Length == 0)
                {
                    throw new InvalidOperationException(
                        "Preview catalog contains no grid entries.");
                }

                _combinedBounds =
                    VoxelPreviewGridLayout.Combine(
                        _worldBounds);
                _hasCombinedBounds = true;
                _world.SubmitNow();

                if (_world.SubmittedPartCount <= 0)
                {
                    throw new InvalidOperationException(
                        "Voxel Preview Grid submitted no voxel parts.");
                }
            }
            catch
            {
                DisposeContent();
                throw;
            }
        }

        public bool TryPick(
            Ray ray,
            out string modelId)
        {
            EnsureNotDisposed();
            modelId = string.Empty;
            if (!_world.RaycastDynamic(
                    ray,
                    out VoxelRenderInstance hit,
                    out float distance) ||
                hit == null ||
                !hit.Visible ||
                !float.IsFinite(distance) ||
                distance < 0f)
            {
                return false;
            }

            return _modelIdsByInstance.TryGetValue(
                hit,
                out modelId);
        }

        public bool TryGetModelId(
            VoxelRenderInstance instance,
            out string modelId)
        {
            EnsureNotDisposed();
            return _modelIdsByInstance.TryGetValue(
                instance,
                out modelId);
        }

        public bool TryGetEntryBounds(
            string modelId,
            out Bounds bounds)
        {
            EnsureNotDisposed();
            if (string.IsNullOrWhiteSpace(modelId))
            {
                bounds = default;
                return false;
            }
            return _boundsByModelId.TryGetValue(
                modelId,
                out bounds);
        }

        private void LoadAvatar(
            VoxelPreviewModel model,
            ICollection<Bounds> measured)
        {
            VoxelRenderInstance root =
                Spawn(model, model.Id);
            if (model.Kind == VoxelPreviewModelKind.Avatar)
                root.RequirePart("Body");
            var actor =
                new VoxelActorInstance(root);
            _actors.Add(actor);
            if (model.PoseAuthored)
                _tracks.Add(actor.RootTrack);

            VoxelPreviewMountedEquipment[] equipment =
                model.MountedEquipment ??
                Array.Empty<VoxelPreviewMountedEquipment>();
            for (int i = 0; i < equipment.Length; i++)
            {
                VoxelPreviewMountedEquipment mounted =
                    equipment[i];
                VoxelRenderInstance child =
                    _world.Spawn(
                        mounted.Assembly,
                        mounted.Animation);
                _instances.Add(child);
                _modelIdsByInstance[child] = model.Id;
                VoxelActorBindingId binding =
                    actor.Attach(
                        child,
                        mounted.ParentSocket,
                        mounted.ChildAnchor);
                if (mounted.Animation != null)
                    _tracks.Add(
                        actor.GetAttachmentTrack(binding));
                _carriedEquipmentCount++;
            }

            actor.Refresh();
            var entry =
                new Entry(model.Id, root, actor);
            _entries.Add(entry);
            measured.Add(entry.GetWorldBounds());
        }

        private void LoadEquipment(
            VoxelPreviewModel model,
            ICollection<Bounds> measured)
        {
            VoxelRenderInstance instance =
                Spawn(model, model.Id);
            if (model.PoseAuthored)
                _tracks.Add(
                    new VoxelModelAnimationTrack(instance));
            var entry =
                new Entry(model.Id, instance, null);
            _entries.Add(entry);
            measured.Add(entry.GetWorldBounds());
        }

        private VoxelRenderInstance Spawn(
            VoxelPreviewModel model,
            string ownerModelId)
        {
            VoxelRenderInstance instance =
                _world.Spawn(
                    model.Assembly,
                    model.Animation);
            _instances.Add(instance);
            _modelIdsByInstance[instance] =
                ownerModelId;
            return instance;
        }

        private void DisposeContent()
        {
            for (int i = _actors.Count - 1; i >= 0; i--)
                _actors[i]?.Dispose();
            _actors.Clear();

            for (int i = _instances.Count - 1; i >= 0; i--)
                _instances[i]?.Dispose();
            _instances.Clear();
            _tracks.Clear();
            _entries.Clear();
            _modelIdsByInstance.Clear();
            _boundsByModelId.Clear();
            _worldBounds = Array.Empty<Bounds>();
            _entryIds = Array.Empty<string>();
            _combinedBounds = default;
            _hasCombinedBounds = false;
            _carriedEquipmentCount = 0;
            _world.SubmitNow();
        }

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            DisposeContent();
        }

        private void EnsureNotDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(
                    nameof(VoxelPreviewGridPresenter));
            }
        }

        private static void RequireFinite(
            Bounds bounds,
            string id)
        {
            Vector3 center = bounds.center;
            Vector3 size = bounds.size;
            if (!float.IsFinite(center.x) ||
                !float.IsFinite(center.y) ||
                !float.IsFinite(center.z) ||
                !float.IsFinite(size.x) ||
                !float.IsFinite(size.y) ||
                !float.IsFinite(size.z))
            {
                throw new InvalidOperationException(
                    "Voxel Preview Grid bounds are not finite: " +
                    id);
            }
        }
    }
}
