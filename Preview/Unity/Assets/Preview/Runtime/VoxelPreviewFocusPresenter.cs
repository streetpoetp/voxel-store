using System;
using System.Collections.Generic;
using Hero.Voxel.Actor.Runtime.Unity;
using Hero.Voxel.Render.Runtime.Unity;
using UnityEngine;

namespace VoxelStore.Preview.Runtime
{
    public readonly struct VoxelPreviewReferenceMetrics
    {
        public VoxelPreviewReferenceMetrics(
            Bounds neutralBounds,
            int voxelsPerUnit)
        {
            if (voxelsPerUnit <= 0)
                throw new ArgumentOutOfRangeException(nameof(voxelsPerUnit));
            NeutralBounds = neutralBounds;
            VoxelsPerUnit = voxelsPerUnit;
        }

        public Bounds NeutralBounds { get; }
        public Vector3 Size => NeutralBounds.size;
        public int VoxelsPerUnit { get; }
        public float ReferencePlaneY => 0f;
    }

    public sealed class VoxelPreviewFocusPresenter : IDisposable
    {
        private static readonly float[] EnvelopePhases =
        {
            0f,
            0.25f,
            0.5f,
            0.75f,
            1f
        };

        private readonly VoxelRenderWorld _world;
        private readonly List<VoxelRenderInstance> _instances =
            new List<VoxelRenderInstance>(4);

        private VoxelPreviewCatalog _catalog;
        private VoxelPreviewModel _model;
        private VoxelPreviewModel _inspectedModel;
        private VoxelCompositeInstance _actor;
        private VoxelRenderInstance _rootInstance;
        private VoxelRenderInstance[] _socketInstances =
            Array.Empty<VoxelRenderInstance>();
        private VoxelPreviewModel[] _socketModels =
            Array.Empty<VoxelPreviewModel>();
        private VoxelCompositeBindingId[] _socketBindings =
            Array.Empty<VoxelCompositeBindingId>();
        private VoxelPreviewReferenceMetrics[] _socketMetrics =
            Array.Empty<VoxelPreviewReferenceMetrics>();
        private VoxelPreviewReferenceMetrics _rootMetrics;
        private VoxelModelAnimationTrack _activeTrack;
        private int _structuralTargetIndex;
        private bool _disposed;

        public VoxelPreviewFocusPresenter(VoxelRenderWorld world)
        {
            _world = world ?? throw new ArgumentNullException(nameof(world));
            _world.Initialize();
        }

        public VoxelPreviewModel Model => _model;
        public VoxelPreviewModel InspectedModel => _inspectedModel;
        public VoxelModelAnimationTrack ActiveTrack => _activeTrack;
        public bool HasSubject => _actor != null;
        public bool HasInspectedModel => _inspectedModel != null;
        public int StructuralTargetIndex => _structuralTargetIndex;
        public int RenderInstanceCount => _instances.Count;
        public int BindingCount => _actor != null ? _actor.BindingCount : 0;
        public int RootPartReferenceCount =>
            _actor != null ? _actor.RootPartReferenceCount : 0;
        public int RootSocketCount =>
            _model?.RootSockets?.Length ?? 0;
        public VoxelModelAnimationTrack RootTrack =>
            _actor?.RootTrack;

        public bool TryGetRootSocketWorldPosition(
            int socketIndex,
            out Vector3 worldPosition)
        {
            worldPosition = default;
            if (_rootInstance == null || _model == null)
                return false;
            VoxelPreviewRootSocket[] sockets =
                _model.RootSockets ??
                Array.Empty<VoxelPreviewRootSocket>();
            if (socketIndex < 0 || socketIndex >= sockets.Length)
                return false;
            if (!_rootInstance.Assembly.TryGetSocketIndex(
                    sockets[socketIndex].Frame,
                    out int renderSocketIndex))
            {
                return false;
            }
            Matrix4x4 matrix =
                _rootInstance.GetSocketWorldMatrix(renderSocketIndex);
            worldPosition =
                matrix.MultiplyPoint3x4(Vector3.zero);
            return true;
        }
        public bool HasReferenceMetrics => _actor != null;
        public VoxelPreviewReferenceMetrics ReferenceMetrics
        {
            get
            {
                EnsureSubject();
                if (_structuralTargetIndex > 0)
                {
                    int socketIndex = _structuralTargetIndex - 1;
                    if (_socketModels[socketIndex] != null)
                        return _socketMetrics[socketIndex];
                }
                return _rootMetrics;
            }
        }
        public Matrix4x4 SubjectWorldMatrix =>
            _rootInstance != null
                ? _rootInstance.WorldMatrix
                : Matrix4x4.identity;

        public void Load(
            VoxelPreviewModel model,
            VoxelPreviewCatalog catalog)
        {
            EnsureNotDisposed();
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (catalog == null)
                throw new ArgumentNullException(nameof(catalog));

            DisposeSubject();
            _catalog = catalog;
            _model = model;
            try
            {
                _rootInstance = Spawn(model.Assembly, model.Animation);
                _actor = new VoxelCompositeInstance(_rootInstance);
                _actor.SetWorldTransform(
                    Vector3.zero,
                    Quaternion.identity,
                    Vector3.one);
                _rootMetrics = CaptureMetrics(_rootInstance);

                int socketCount = model.RootSockets?.Length ?? 0;
                _socketInstances = new VoxelRenderInstance[socketCount];
                _socketModels = new VoxelPreviewModel[socketCount];
                _socketBindings = new VoxelCompositeBindingId[socketCount];
                _socketMetrics = new VoxelPreviewReferenceMetrics[socketCount];
                SelectInspectionTarget(0);
                Refresh();
            }
            catch
            {
                DisposeSubject();
                throw;
            }
        }

        public void SetContent(
            int socketIndex,
            VoxelPreviewSocketChoice choice)
        {
            EnsureSubject();
            VoxelPreviewRootSocket[] sockets =
                _model.RootSockets ??
                Array.Empty<VoxelPreviewRootSocket>();
            if (socketIndex < 0 || socketIndex >= sockets.Length)
                throw new ArgumentOutOfRangeException(nameof(socketIndex));
            if (choice != null && !ContainsChoice(sockets[socketIndex], choice))
            {
                throw new InvalidOperationException(
                    "Runtime reviewer content choice is not valid for root socket: " +
                    sockets[socketIndex].Frame);
            }

            RemoveSocketContent(socketIndex);
            if (choice != null)
            {
                if (!_catalog.TryGetModel(
                        choice.ChildModelId,
                        out VoxelPreviewModel childModel))
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer cannot resolve child model: " +
                        choice.ChildModelId);
                }

                VoxelRenderInstance child =
                    Spawn(childModel.Assembly, childModel.Animation);
                VoxelPreviewReferenceMetrics metrics = CaptureMetrics(child);
                VoxelCompositeBindingId binding = _actor.Attach(
                    child,
                    sockets[socketIndex].Frame,
                    choice.ChildAnchorFrame);
                try
                {
                    foreach (VoxelPreviewPartReference reference in
                             choice.PartReferences ??
                             Array.Empty<VoxelPreviewPartReference>())
                    {
                        _actor.SetRootPartReference(
                            reference.RootPartName,
                            reference.RootPartAnchorFrame,
                            binding,
                            reference.TargetSocketFrame);
                    }
                }
                catch
                {
                    _actor.Remove(binding);
                    _instances.Remove(child);
                    child.Dispose();
                    throw;
                }
                _socketInstances[socketIndex] = child;
                _socketModels[socketIndex] = childModel;
                _socketBindings[socketIndex] = binding;
                _socketMetrics[socketIndex] = metrics;
            }

            Refresh();
            if (_structuralTargetIndex == socketIndex + 1)
                SelectInspectionTarget(_structuralTargetIndex);
        }

        public void SelectInspectionTarget(int structuralTargetIndex)
        {
            EnsureSubject();
            int socketCount = _socketModels.Length;
            if (structuralTargetIndex < 0 ||
                structuralTargetIndex > socketCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(structuralTargetIndex));
            }

            _structuralTargetIndex = structuralTargetIndex;
            if (structuralTargetIndex == 0)
            {
                _inspectedModel = _model;
                _activeTrack = _model.PoseAuthored
                    ? _actor.RootTrack
                    : null;
                return;
            }

            int socketIndex = structuralTargetIndex - 1;
            _inspectedModel = _socketModels[socketIndex];
            _activeTrack = _inspectedModel != null &&
                           _inspectedModel.PoseAuthored &&
                           _socketBindings[socketIndex].IsValid
                ? _actor.GetAttachmentTrack(
                    _socketBindings[socketIndex])
                : null;
        }

        public void SelectPose(VoxelPreviewPose planned)
        {
            EnsureSubject();
            PlayPose(_activeTrack, planned);
        }

        public void SelectRootPose(VoxelPreviewPose planned)
        {
            EnsureSubject();
            PlayPose(
                _model != null && _model.PoseAuthored
                    ? _actor.RootTrack
                    : null,
                planned);
        }

        public void SelectSelectedChildPose(VoxelPreviewPose planned)
        {
            EnsureSubject();
            if (_structuralTargetIndex <= 0)
            {
                throw new InvalidOperationException(
                    "Root structural target has no child pose track.");
            }
            PlayPose(_activeTrack, planned);
        }

        public void Advance(float deltaSeconds)
        {
            EnsureSubject();
            if (!float.IsFinite(deltaSeconds) || deltaSeconds < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds));
            _actor.Advance(deltaSeconds);
            _world.SubmitNow();
        }

        public Bounds GetWorldBounds()
        {
            EnsureSubject();
            return _actor.GetWorldBounds();
        }

        public Bounds ComputeMotionEnvelope()
        {
            EnsureSubject();
            if (_activeTrack == null || !_activeTrack.HasSelection)
                return GetWorldBounds();

            float phase = _activeTrack.NormalizedPhase;
            float speed = _activeTrack.Speed;
            bool playing = _activeTrack.IsPlaying;
            bool loop = _activeTrack.EffectiveLoop;
            VoxelModelResolvedClip activeClip = _activeTrack.SelectedClip;

            try
            {
                Bounds envelope = default;
                bool initialized = false;
                for (int i = 0; i < EnvelopePhases.Length; i++)
                {
                    _activeTrack.SampleNormalized(EnvelopePhases[i]);
                    Refresh();
                    Bounds current = GetWorldBounds();
                    if (!initialized)
                    {
                        envelope = current;
                        initialized = true;
                    }
                    else
                    {
                        envelope.Encapsulate(current);
                    }
                }
                return envelope;
            }
            finally
            {
                RestoreTrack(
                    _activeTrack,
                    activeClip,
                    phase,
                    speed,
                    loop,
                    playing);
                Refresh();
            }
        }

        public VoxelModelAnimationTrack GetSocketTrack(int socketIndex)
        {
            EnsureSubject();
            if (socketIndex < 0 || socketIndex >= _socketModels.Length)
                throw new ArgumentOutOfRangeException(nameof(socketIndex));
            if (_socketModels[socketIndex] == null ||
                !_socketBindings[socketIndex].IsValid)
                return null;
            return _actor.GetAttachmentTrack(_socketBindings[socketIndex]);
        }

        public VoxelPreviewModel GetSocketModel(int socketIndex)
        {
            EnsureSubject();
            if (socketIndex < 0 || socketIndex >= _socketModels.Length)
                throw new ArgumentOutOfRangeException(nameof(socketIndex));
            return _socketModels[socketIndex];
        }

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            DisposeSubject();
        }

        private void PlayPose(
            VoxelModelAnimationTrack track,
            VoxelPreviewPose planned)
        {
            if (track == null)
                throw new InvalidOperationException(
                    "Static or empty runtime reviewer target has no pose track.");
            if (planned == null || string.IsNullOrWhiteSpace(planned.Name))
            {
                throw new ArgumentException(
                    "Runtime reviewer requires an exact planned pose.",
                    nameof(planned));
            }

            VoxelModelResolvedClip resolved =
                track.ResolveRequired(new[] { planned.Name });
            if (!string.Equals(
                    resolved.Clip.Name,
                    planned.Name,
                    StringComparison.Ordinal) ||
                resolved.Loop != planned.Loop)
            {
                throw new InvalidOperationException(
                    "Runtime reviewer resolved pose differs from the exact Tool plan: " +
                    planned.Name);
            }

            track.Play(
                resolved,
                loopOverride: planned.Loop,
                speed: 1f);
            Refresh();
        }

        private void RemoveSocketContent(int socketIndex)
        {
            VoxelRenderInstance existing = _socketInstances[socketIndex];
            if (existing == null)
                return;
            if (_socketBindings[socketIndex].IsValid)
                _actor.Remove(_socketBindings[socketIndex]);
            _instances.Remove(existing);
            existing.Dispose();
            _socketInstances[socketIndex] = null;
            _socketModels[socketIndex] = null;
            _socketBindings[socketIndex] = default;
            _socketMetrics[socketIndex] = default;
        }

        private VoxelRenderInstance Spawn(
            Hero.Voxel.Runtime.Assets.VoxelAssemblyAsset assembly,
            Hero.Voxel.Runtime.Assets.VoxelAnimationAsset animation)
        {
            VoxelRenderInstance instance = _world.Spawn(assembly, animation);
            _instances.Add(instance);
            return instance;
        }

        private void Refresh()
        {
            _actor?.Refresh();
            _world.SubmitNow();
        }

        private void DisposeSubject()
        {
            _activeTrack = null;
            _actor?.Dispose();
            _actor = null;
            for (int i = _instances.Count - 1; i >= 0; i--)
                _instances[i]?.Dispose();
            _instances.Clear();
            _rootInstance = null;
            _socketInstances = Array.Empty<VoxelRenderInstance>();
            _socketModels = Array.Empty<VoxelPreviewModel>();
            _socketBindings = Array.Empty<VoxelCompositeBindingId>();
            _socketMetrics = Array.Empty<VoxelPreviewReferenceMetrics>();
            _rootMetrics = default;
            _structuralTargetIndex = 0;
            _inspectedModel = null;
            _model = null;
            _catalog = null;
        }

        private static VoxelPreviewReferenceMetrics CaptureMetrics(
            VoxelRenderInstance instance)
        {
            if (instance == null)
                throw new ArgumentNullException(nameof(instance));
            return new VoxelPreviewReferenceMetrics(
                instance.GetWorldBounds(),
                instance.Assembly.VoxelsPerUnit);
        }

        private static bool ContainsChoice(
            VoxelPreviewRootSocket socket,
            VoxelPreviewSocketChoice choice)
        {
            VoxelPreviewSocketChoice[] choices =
                socket.Choices ?? Array.Empty<VoxelPreviewSocketChoice>();
            for (int i = 0; i < choices.Length; i++)
            {
                if (string.Equals(
                        choices[i].ChildModelId,
                        choice.ChildModelId,
                        StringComparison.Ordinal) &&
                    string.Equals(
                        choices[i].ChildAnchorFrame,
                        choice.ChildAnchorFrame,
                        StringComparison.Ordinal))
                    return true;
            }
            return false;
        }

        private void EnsureSubject()
        {
            EnsureNotDisposed();
            if (_actor == null)
                throw new InvalidOperationException(
                    "Runtime reviewer has no active subject.");
        }

        private void EnsureNotDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(
                    nameof(VoxelPreviewFocusPresenter));
        }

        private static void RestoreTrack(
            VoxelModelAnimationTrack track,
            VoxelModelResolvedClip clip,
            float phase,
            float speed,
            bool loop,
            bool playing)
        {
            track.Play(
                clip,
                loopOverride: loop,
                speed: speed);
            track.SampleNormalized(phase);
            if (!playing)
                track.Stop();
        }
    }
}
