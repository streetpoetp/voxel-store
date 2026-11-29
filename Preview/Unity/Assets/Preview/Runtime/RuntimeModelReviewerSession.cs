using System;
using System.Collections.Generic;
using Hero.Voxel.Actor.Runtime.Unity;
using Hero.Voxel.Render.Runtime.Unity;
using UnityEngine;

namespace VoxelStore.Preview.Runtime
{
    public readonly struct RuntimeReviewerReferenceMetrics
    {
        public RuntimeReviewerReferenceMetrics(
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

    public sealed class RuntimeModelReviewerSession : IDisposable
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

        private VoxelActorInstance _actor;
        private VoxelRenderInstance _standalone;
        private VoxelRenderInstance _focusedInstance;
        private VoxelModelAnimationTrack _activeTrack;
        private RuntimeReviewerModel _model;
        private RuntimeReviewerContext _context;
        private RuntimeReviewerReferenceMetrics _referenceMetrics;
        private bool _hasReferenceMetrics;
        private bool _disposed;

        public RuntimeModelReviewerSession(VoxelRenderWorld world)
        {
            _world = world ?? throw new ArgumentNullException(nameof(world));
            _world.Initialize();
        }

        public RuntimeReviewerModel Model => _model;
        public RuntimeReviewerContext Context => _context;
        public VoxelModelAnimationTrack ActiveTrack => _activeTrack;
        public bool HasSubject => _activeTrack != null;
        public int RenderInstanceCount => _instances.Count;
        public int BindingCount =>
            _actor != null ? _actor.BindingCount : 0;
        public bool HasReferenceMetrics => _hasReferenceMetrics;
        public RuntimeReviewerReferenceMetrics ReferenceMetrics =>
            _hasReferenceMetrics
                ? _referenceMetrics
                : throw new InvalidOperationException(
                    "Runtime reviewer has no focused reference metrics.");
        public Matrix4x4 SubjectWorldMatrix =>
            _actor != null
                ? _actor.Root.WorldMatrix
                : _standalone != null
                    ? _standalone.WorldMatrix
                    : Matrix4x4.identity;

        public void Load(
            RuntimeReviewerModel model,
            RuntimeReviewerContext context)
        {
            EnsureNotDisposed();
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            DisposeSubject();
            _model = model;
            _context = ResolveContext(model, context);

            try
            {
                if (model.Kind == RuntimeReviewerModelKind.Avatar)
                    LoadAvatar(model);
                else if (_context == RuntimeReviewerContext.Mounted)
                    LoadMountedEquipment(model);
                else
                    LoadIsolatedEquipment(model);

                _world.SubmitNow();
            }
            catch
            {
                DisposeSubject();
                throw;
            }
        }

        public void SelectPose(RuntimeReviewerPose planned)
        {
            EnsureSubject();
            if (planned == null ||
                string.IsNullOrWhiteSpace(planned.Name))
            {
                throw new ArgumentException(
                    "Runtime reviewer requires an exact planned pose.",
                    nameof(planned));
            }

            VoxelActorResolvedClip resolved =
                _activeTrack.ResolveRequired(new[] { planned.Name });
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

            _activeTrack.Play(
                resolved,
                loopOverride: planned.Loop,
                speed: 1f);

            Refresh();
        }

        public void Advance(float deltaSeconds)
        {
            EnsureSubject();
            if (!float.IsFinite(deltaSeconds) || deltaSeconds < 0f)
                throw new ArgumentOutOfRangeException(nameof(deltaSeconds));

            if (_actor != null)
                _actor.Advance(deltaSeconds);
            else
                _activeTrack.Advance(deltaSeconds);
            _world.SubmitNow();
        }

        public Bounds GetWorldBounds()
        {
            EnsureSubject();
            return _actor != null
                ? _actor.GetWorldBounds()
                : _standalone.GetWorldBounds();
        }

        public Bounds ComputeMotionEnvelope()
        {
            EnsureSubject();
            if (!_activeTrack.HasSelection)
                return GetWorldBounds();

            float phase = _activeTrack.NormalizedPhase;
            float speed = _activeTrack.Speed;
            bool playing = _activeTrack.IsPlaying;
            bool loop = _activeTrack.EffectiveLoop;
            VoxelActorResolvedClip activeClip =
                _activeTrack.SelectedClip;

            try
            {
                Bounds envelope = default;
                bool initialized = false;
                for (int i = 0; i < EnvelopePhases.Length; i++)
                {
                    float sample = EnvelopePhases[i];
                    _activeTrack.SampleNormalized(sample);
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

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            DisposeSubject();
        }

        private void LoadAvatar(RuntimeReviewerModel model)
        {
            VoxelRenderInstance root =
                Spawn(model.Assembly, model.Animation);
            root.RequirePart("Body");
            _actor = new VoxelActorInstance(root);
            _actor.SetWorldTransform(
                Vector3.zero,
                Quaternion.identity,
                Vector3.one);
            CaptureReferenceMetrics(root);
            _activeTrack = _actor.RootTrack;

            RuntimeReviewerMountedEquipment[] equipment =
                model.MountedEquipment ??
                Array.Empty<RuntimeReviewerMountedEquipment>();
            for (int i = 0; i < equipment.Length; i++)
            {
                RuntimeReviewerMountedEquipment mounted = equipment[i];
                VoxelRenderInstance child =
                    Spawn(
                        mounted.Assembly,
                        mounted.Animation);
                _actor.Attach(
                    child,
                    mounted.ParentSocket,
                    "Mount");
            }
            _actor.Refresh();
        }

        private void LoadMountedEquipment(RuntimeReviewerModel model)
        {
            RuntimeReviewerHolder holder = model.Holder ??
                throw new InvalidOperationException(
                    "Mounted equipment review requires a prepared avatar holder.");
            VoxelRenderInstance holderInstance =
                Spawn(
                    holder.Assembly,
                    holder.Animation);
            holderInstance.RequirePart("Body");
            _actor = new VoxelActorInstance(holderInstance);
            _actor.SetWorldTransform(
                Vector3.zero,
                Quaternion.identity,
                Vector3.one);

            VoxelRenderInstance equipment =
                Spawn(model.Assembly, model.Animation);
            CaptureReferenceMetrics(equipment);
            VoxelActorBindingId binding =
                _actor.Attach(
                    equipment,
                    holder.ParentSocket,
                    "Mount");
            _activeTrack =
                _actor.GetAttachmentTrack(binding);
            _actor.Refresh();
        }

        private void LoadIsolatedEquipment(
            RuntimeReviewerModel model)
        {
            _standalone =
                Spawn(model.Assembly, model.Animation);
            _standalone.SetWorldTransform(
                Vector3.zero,
                Quaternion.identity,
                Vector3.one);
            CaptureReferenceMetrics(_standalone);
            _activeTrack =
                new VoxelModelAnimationTrack(_standalone);
        }

        private void CaptureReferenceMetrics(
            VoxelRenderInstance focusedInstance)
        {
            if (focusedInstance == null)
            {
                throw new InvalidOperationException(
                    "Runtime reviewer did not establish a focused render instance.");
            }

            _focusedInstance = focusedInstance;
            _referenceMetrics =
                new RuntimeReviewerReferenceMetrics(
                    _focusedInstance.GetWorldBounds(),
                    _focusedInstance.Assembly.VoxelsPerUnit);
            _hasReferenceMetrics = true;
        }

        private VoxelRenderInstance Spawn(
            Hero.Voxel.Runtime.Assets.VoxelAssemblyAsset assembly,
            Hero.Voxel.Runtime.Assets.VoxelAnimationAsset animation)
        {
            VoxelRenderInstance instance =
                _world.Spawn(assembly, animation);
            _instances.Add(instance);
            return instance;
        }

        private void Refresh()
        {
            if (_actor != null)
                _actor.Refresh();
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
            _standalone = null;
            _focusedInstance = null;
            _referenceMetrics = default;
            _hasReferenceMetrics = false;
            _model = null;
        }

        private static RuntimeReviewerContext ResolveContext(
            RuntimeReviewerModel model,
            RuntimeReviewerContext requested)
        {
            if (model.Kind == RuntimeReviewerModelKind.Avatar)
                return RuntimeReviewerContext.Mounted;
            if (requested == RuntimeReviewerContext.Mounted &&
                model.SupportsMountedContext)
            {
                return RuntimeReviewerContext.Mounted;
            }
            return RuntimeReviewerContext.Isolated;
        }

        private void EnsureSubject()
        {
            EnsureNotDisposed();
            if (_activeTrack == null)
                throw new InvalidOperationException(
                    "Runtime reviewer has no active subject.");
        }

        private void EnsureNotDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(
                    nameof(RuntimeModelReviewerSession));
        }

        private static void RestoreTrack(
            VoxelModelAnimationTrack track,
            VoxelActorResolvedClip clip,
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
