using System;
using System.Collections.Generic;
using Hero.Voxel.Runtime.Assets;
using UnityEngine;
using UnityEngine.UIElements;

namespace VoxelStore.Preview.Runtime
{
    public readonly struct VoxelPreviewChoiceWindowRange
    {
        public VoxelPreviewChoiceWindowRange(int first, int count)
        {
            First = first;
            Count = count;
        }

        public int First { get; }
        public int Count { get; }
        public int EndExclusive => First + Count;
    }

    public static class VoxelPreviewChoiceWindow
    {
        public const float DefaultTapTolerance = 8f;

        public static VoxelPreviewChoiceWindowRange Calculate(
            int itemCount,
            float scrollOffset,
            float viewportWidth,
            float cellWidth,
            int overscan = 1)
        {
            if (itemCount <= 0)
                return new VoxelPreviewChoiceWindowRange(0, 0);
            if (!float.IsFinite(scrollOffset) || scrollOffset < 0f)
                scrollOffset = 0f;
            if (!float.IsFinite(cellWidth) || cellWidth <= 0f)
                throw new ArgumentOutOfRangeException(nameof(cellWidth));
            if (!float.IsFinite(viewportWidth) || viewportWidth <= 0f)
                viewportWidth = cellWidth;
            overscan = Mathf.Max(0, overscan);

            int firstVisible = Mathf.Clamp(
                Mathf.FloorToInt(scrollOffset / cellWidth),
                0,
                itemCount - 1);
            int visibleCount = Mathf.Max(
                1,
                Mathf.CeilToInt(viewportWidth / cellWidth) + 1);
            int first = Mathf.Max(0, firstVisible - overscan);
            int end = Mathf.Min(
                itemCount,
                firstVisible + visibleCount + overscan);
            return new VoxelPreviewChoiceWindowRange(
                first,
                Mathf.Max(0, end - first));
        }

        public static float EnsureVisibleOffset(
            int selectedIndex,
            int itemCount,
            float currentOffset,
            float viewportWidth,
            float cellWidth)
        {
            if (itemCount <= 0 || selectedIndex < 0)
                return 0f;
            if (!float.IsFinite(cellWidth) || cellWidth <= 0f)
                throw new ArgumentOutOfRangeException(nameof(cellWidth));
            selectedIndex = Mathf.Clamp(selectedIndex, 0, itemCount - 1);
            viewportWidth = !float.IsFinite(viewportWidth) || viewportWidth <= 0f
                ? cellWidth
                : viewportWidth;
            currentOffset = !float.IsFinite(currentOffset)
                ? 0f
                : Mathf.Max(0f, currentOffset);

            float selectedStart = selectedIndex * cellWidth;
            float selectedEnd = selectedStart + cellWidth;
            float next = currentOffset;
            if (selectedStart < currentOffset)
                next = selectedStart;
            else if (selectedEnd > currentOffset + viewportWidth)
                next = selectedEnd - viewportWidth;

            float maxOffset = Mathf.Max(0f, itemCount * cellWidth - viewportWidth);
            return Mathf.Clamp(next, 0f, maxOffset);
        }

        public static bool IsTap(
            Vector2 start,
            Vector2 end,
            float tolerance = DefaultTapTolerance)
        {
            if (!float.IsFinite(tolerance) || tolerance < 0f)
                throw new ArgumentOutOfRangeException(nameof(tolerance));
            return (end - start).sqrMagnitude <= tolerance * tolerance;
        }

    }

    internal sealed class VoxelPreviewChoiceItem
    {
        public VoxelPreviewChoiceItem(
            string identity,
            string label,
            string secondary = null,
            VoxelPreviewModel visualModel = null)
        {
            Identity = identity ?? string.Empty;
            Label = label ?? string.Empty;
            Secondary = secondary ?? string.Empty;
            VisualModel = visualModel;
        }

        public string Identity { get; }
        public string Label { get; }
        public string Secondary { get; }
        public VoxelPreviewModel VisualModel { get; }
    }

    internal sealed class VoxelPreviewChoiceStrip : IDisposable
    {
        private sealed class Cell : IDisposable
        {
            private readonly VoxelPreviewThumbnailRenderer _renderer;
            private readonly Action<Cell> _clicked;
            private int _pointerId = -1;
            private Vector2 _pointerStart;
            private bool _suppressClick;

            internal Cell(
                bool visual,
                float width,
                float height,
                VoxelPreviewThumbnailRenderer renderer,
                Action<Cell> clicked)
            {
                _renderer = renderer;
                _clicked = clicked;
                Button = new Button();
                Button.AddToClassList("choice-cell");
                Button.AddToClassList(
                    visual ? "choice-cell-visual" : "choice-cell-text");
                Button.style.position = Position.Absolute;
                Button.style.width = width - 4f;
                Button.style.height = height;
                Button.style.minHeight = height;
                Button.style.maxHeight = height;
                Button.style.top = 0f;

                if (visual)
                {
                    Image = new Image
                    {
                        scaleMode = ScaleMode.ScaleToFit,
                        pickingMode = PickingMode.Ignore
                    };
                    Image.AddToClassList("choice-thumbnail");
                    Button.Add(Image);
                    Target = _renderer?.CreateTarget();
                }

                Label = new Label { pickingMode = PickingMode.Ignore };
                Label.AddToClassList("choice-label");
                Button.Add(Label);
                Secondary = new Label { pickingMode = PickingMode.Ignore };
                Secondary.AddToClassList("choice-secondary");
                Button.Add(Secondary);
                Button.RegisterCallback<PointerDownEvent>(
                    OnPointerDown,
                    TrickleDown.TrickleDown);
                Button.RegisterCallback<PointerMoveEvent>(
                    OnPointerMove,
                    TrickleDown.TrickleDown);
                Button.RegisterCallback<PointerCancelEvent>(
                    OnPointerCancel,
                    TrickleDown.TrickleDown);
                Button.clicked += OnClicked;
            }

            internal Button Button { get; }
            internal Image Image { get; }
            internal Label Label { get; }
            internal Label Secondary { get; }
            internal RenderTexture Target { get; }
            internal int Index { get; set; } = -1;
            internal string BoundVisualId { get; set; } = string.Empty;

            public void Dispose()
            {
                Button.clicked -= OnClicked;
                Button.UnregisterCallback<PointerDownEvent>(
                    OnPointerDown,
                    TrickleDown.TrickleDown);
                Button.UnregisterCallback<PointerMoveEvent>(
                    OnPointerMove,
                    TrickleDown.TrickleDown);
                Button.UnregisterCallback<PointerCancelEvent>(
                    OnPointerCancel,
                    TrickleDown.TrickleDown);
                if (Image != null)
                    Image.image = null;
                if (Target != null)
                    _renderer?.ReleaseTarget(Target);
            }

            private void OnPointerDown(PointerDownEvent evt)
            {
                _pointerId = evt.pointerId;
                _pointerStart = evt.position;
                _suppressClick = false;
            }

            private void OnPointerMove(PointerMoveEvent evt)
            {
                if (evt.pointerId != _pointerId || _suppressClick)
                    return;
                _suppressClick =
                    !VoxelPreviewChoiceWindow.IsTap(
                        _pointerStart,
                        evt.position);
            }

            private void OnPointerCancel(PointerCancelEvent evt)
            {
                if (evt.pointerId != _pointerId)
                    return;
                _suppressClick = true;
                _pointerId = -1;
            }

            private void OnClicked()
            {
                bool suppress = _suppressClick;
                _suppressClick = false;
                _pointerId = -1;
                if (!suppress)
                    _clicked?.Invoke(this);
            }
        }

        private readonly VisualElement _host;
        private readonly VisualElement _shell;
        private readonly VisualElement _viewportHost;
        private readonly ScrollView _scroll;
        private readonly Scroller _nativeScroller;
        private readonly VisualElement _canvas;
        private readonly VisualElement _layoutSizer;
        private readonly List<VoxelPreviewChoiceItem> _items =
            new List<VoxelPreviewChoiceItem>();
        private readonly List<Cell> _cells = new List<Cell>();
        private readonly bool _visual;
        private readonly float _cellWidth;
        private readonly float _cellHeight;
        private readonly int _overscan;
        private readonly VoxelPreviewThumbnailRenderer _thumbnailRenderer;
        private readonly Action<int> _activate;
        private readonly Action<float> _scrollChanged;
        private bool _syncingScroller;
        private int _selectedIndex = -1;
        private VoxelPreviewChoiceWindowRange _boundRange;
        private bool _disposed;

        internal VoxelPreviewChoiceStrip(
            VisualElement host,
            bool visual,
            float cellWidth,
            float cellHeight,
            VoxelPreviewThumbnailRenderer thumbnailRenderer,
            Action<int> activate,
            int overscan = 1)
        {
            _host = host ?? throw new ArgumentNullException(nameof(host));
            _visual = visual;
            _cellWidth = cellWidth;
            _cellHeight = cellHeight;
            _overscan = Mathf.Max(0, overscan);
            _thumbnailRenderer = thumbnailRenderer;
            _activate = activate ?? throw new ArgumentNullException(nameof(activate));

            _shell = new VisualElement();
            _shell.AddToClassList("choice-scroll-shell");

            _viewportHost = new VisualElement
            {
                pickingMode = PickingMode.Position
            };
            _viewportHost.AddToClassList("choice-viewport-host");
            float viewportHeight = _cellHeight + 2f;
            _viewportHost.style.height = viewportHeight;
            _viewportHost.style.minHeight = viewportHeight;
            _viewportHost.style.maxHeight = viewportHeight;
            _viewportHost.style.flexShrink = 0f;

            _scroll = new ScrollView(ScrollViewMode.Horizontal);
            _scroll.AddToClassList("choice-scroll");
            _scroll.style.position = Position.Absolute;
            _scroll.style.left = 0f;
            _scroll.style.right = 0f;
            _scroll.style.top = 0f;
            _scroll.style.bottom = 0f;
            _scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            _scroll.verticalScrollerVisibility = ScrollerVisibility.Hidden;
            _nativeScroller = new Scroller(
                0f,
                0f,
                OnNativeScrollerChanged,
                SliderDirection.Horizontal);
            _nativeScroller.AddToClassList("choice-native-scroller");
            _nativeScroller.lowButton.style.display = DisplayStyle.None;
            _nativeScroller.highButton.style.display = DisplayStyle.None;
            _canvas = new VisualElement
            {
                pickingMode = PickingMode.Position
            };
            _canvas.AddToClassList("choice-canvas");
            _layoutSizer = new VisualElement
            {
                pickingMode = PickingMode.Ignore
            };
            _layoutSizer.AddToClassList("choice-layout-sizer");
            _layoutSizer.style.width = 1f;
            _layoutSizer.style.height = _cellHeight;
            _layoutSizer.style.minHeight = _cellHeight;
            _layoutSizer.style.maxHeight = _cellHeight;
            _layoutSizer.style.flexShrink = 0f;
            _canvas.Add(_layoutSizer);
            _scroll.Add(_canvas);
            _viewportHost.Add(_scroll);
            _shell.Add(_viewportHost);
            _shell.Add(_nativeScroller);
            _host.Clear();
            _host.Add(_shell);

            _scroll.RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            _scrollChanged = _ =>
            {
                SyncNativeScroller();
                RefreshVisibleCells();
            };
            _scroll.horizontalScroller.valueChanged += _scrollChanged;
        }

        internal int ItemCount => _items.Count;
        internal int SelectedIndex => _selectedIndex;
        internal int ActiveCellCount => _cells.Count;
        internal int ActiveVisualTargetCount => _visual ? _cells.Count : 0;
        internal string SelectedVisualId
        {
            get
            {
                if (!_visual || _selectedIndex < 0)
                    return string.Empty;
                for (int i = 0; i < _cells.Count; i++)
                {
                    Cell cell = _cells[i];
                    if (cell.Index == _selectedIndex)
                        return cell.BoundVisualId;
                }
                return string.Empty;
            }
        }
        internal VoxelPreviewChoiceWindowRange BoundRange => _boundRange;

        internal void SetItems(
            IReadOnlyList<VoxelPreviewChoiceItem> items,
            int selectedIndex,
            bool ensureSelectedVisible = true)
        {
            EnsureNotDisposed();
            _items.Clear();
            if (items != null)
            {
                for (int i = 0; i < items.Count; i++)
                    _items.Add(items[i]);
            }
            _selectedIndex = _items.Count == 0
                ? -1
                : Mathf.Clamp(selectedIndex, 0, _items.Count - 1);
            _canvas.style.width = _items.Count * _cellWidth;
            if (ensureSelectedVisible)
                EnsureSelectedVisible();
            SyncNativeScroller();
            RefreshVisibleCells(forceRebind: true);
        }

        internal void RefreshLayout()
        {
            EnsureNotDisposed();
            SyncNativeScroller();
            RefreshVisibleCells();
        }

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            _scroll.horizontalScroller.valueChanged -= _scrollChanged;
            _scroll.UnregisterCallback<GeometryChangedEvent>(OnGeometryChanged);
            for (int i = 0; i < _cells.Count; i++)
                _cells[i].Dispose();
            _cells.Clear();
            _host.Clear();
        }

        private void EnsureSelectedVisible()
        {
            if (_selectedIndex < 0 || _items.Count == 0)
                return;
            float viewportWidth = ResolvedViewportWidth();
            float next = VoxelPreviewChoiceWindow.EnsureVisibleOffset(
                _selectedIndex,
                _items.Count,
                _scroll.scrollOffset.x,
                viewportWidth,
                _cellWidth);
            if (Mathf.Abs(next - _scroll.scrollOffset.x) > 0.25f)
                _scroll.scrollOffset = new Vector2(next, 0f);
        }

        private void RefreshVisibleCells(bool forceRebind = false)
        {
            if (_disposed)
                return;
            VoxelPreviewChoiceWindowRange range =
                VoxelPreviewChoiceWindow.Calculate(
                    _items.Count,
                    _scroll.scrollOffset.x,
                    ResolvedViewportWidth(),
                    _cellWidth,
                    _overscan);
            if (!forceRebind &&
                range.First == _boundRange.First &&
                range.Count == _boundRange.Count)
            {
                RefreshSelectionStyles();
                return;
            }

            _boundRange = range;
            EnsureCellCount(range.Count);
            for (int i = 0; i < _cells.Count; i++)
            {
                Cell cell = _cells[i];
                if (i >= range.Count)
                {
                    cell.Button.style.display = DisplayStyle.None;
                    cell.Index = -1;
                    continue;
                }
                BindCell(cell, range.First + i);
            }
        }

        private void EnsureCellCount(int count)
        {
            while (_cells.Count < count)
            {
                var cell = new Cell(
                    _visual,
                    _cellWidth,
                    _cellHeight,
                    _thumbnailRenderer,
                    OnCellClicked);
                _cells.Add(cell);
                _canvas.Add(cell.Button);
            }
        }

        private void BindCell(Cell cell, int index)
        {
            VoxelPreviewChoiceItem item = _items[index];
            cell.Index = index;
            cell.Button.style.display = DisplayStyle.Flex;
            cell.Button.style.left = index * _cellWidth + 2f;
            cell.Button.tooltip = item.Identity;
            cell.Label.text = item.Label;
            cell.Secondary.text = item.Secondary;
            bool hasSecondary = !string.IsNullOrEmpty(item.Secondary);
            cell.Secondary.style.display = hasSecondary
                ? DisplayStyle.Flex
                : DisplayStyle.None;
            if (hasSecondary)
                cell.Button.AddToClassList("has-secondary");
            else
                cell.Button.RemoveFromClassList("has-secondary");

            if (_visual && cell.Image != null)
            {
                string visualId = item.VisualModel?.Id ?? string.Empty;
                if (!string.Equals(
                        cell.BoundVisualId,
                        visualId,
                        StringComparison.Ordinal))
                {
                    cell.Image.image = null;
                    cell.BoundVisualId = string.Empty;
                    if (item.VisualModel != null && cell.Target != null)
                    {
                        _thumbnailRenderer.Render(item.VisualModel, cell.Target);
                        cell.BoundVisualId = visualId;
                        cell.Image.image = cell.Target;
                    }
                }
            }
            SetSelected(cell, index == _selectedIndex);
        }

        private void RefreshSelectionStyles()
        {
            for (int i = 0; i < _cells.Count; i++)
            {
                Cell cell = _cells[i];
                if (cell.Index >= 0)
                    SetSelected(cell, cell.Index == _selectedIndex);
            }
        }

        private static void SetSelected(Cell cell, bool selected)
        {
            if (selected)
                cell.Button.AddToClassList("selected");
            else
                cell.Button.RemoveFromClassList("selected");
        }

        private void OnCellClicked(Cell cell)
        {
            if (cell.Index < 0 || cell.Index >= _items.Count)
                return;
            _activate(cell.Index);
        }

        private void OnGeometryChanged(GeometryChangedEvent evt) =>
            RefreshAfterGeometryChange();

        private void RefreshAfterGeometryChange()
        {
            SyncNativeScroller();
            RefreshVisibleCells();
        }

        private void OnNativeScrollerChanged(float value)
        {
            if (_syncingScroller)
                return;
            float current = _scroll.scrollOffset.x;
            if (Mathf.Abs(current - value) <= 0.25f)
                return;
            _scroll.scrollOffset = new Vector2(value, 0f);
            RefreshVisibleCells();
        }

        private void SyncNativeScroller()
        {
            if (_disposed)
                return;
            float viewportWidth = ResolvedViewportWidth();
            float contentWidth = Mathf.Max(0f, _items.Count * _cellWidth);
            float maxOffset = Mathf.Max(0f, contentWidth - viewportWidth);
            float value = Mathf.Clamp(_scroll.scrollOffset.x, 0f, maxOffset);

            _syncingScroller = true;
            try
            {
                _nativeScroller.lowValue = 0f;
                _nativeScroller.highValue = maxOffset;
                _nativeScroller.value = value;
                float visibleRatio = contentWidth <= 1f
                    ? 1f
                    : Mathf.Clamp01(viewportWidth / contentWidth);
                _nativeScroller.Adjust(visibleRatio);
                _nativeScroller.SetEnabled(maxOffset > 0.5f);
            }
            finally
            {
                _syncingScroller = false;
            }
        }

        private float ResolvedViewportWidth()
        {
            float width = _scroll.contentViewport.resolvedStyle.width;
            if (!float.IsFinite(width) || width <= 1f)
                width = _scroll.resolvedStyle.width;
            if (!float.IsFinite(width) || width <= 1f)
                width = _host.resolvedStyle.width;
            return !float.IsFinite(width) || width <= 1f
                ? _cellWidth
                : width;
        }

        private void EnsureNotDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(
                    nameof(VoxelPreviewChoiceStrip));
        }
    }

    internal sealed class VoxelPreviewThumbnailRenderer : IDisposable
    {
        private const int ThumbnailLayer = 31;
        private const int TextureSize = 128;
        private static readonly Vector3 StageOrigin =
            new Vector3(100000f, 100000f, 100000f);

        private readonly GameObject _root;
        private readonly Camera _camera;
        private readonly Light _light;
        private readonly List<GameObject> _parts = new List<GameObject>();
        private readonly Dictionary<VoxelRenderDomain, Material> _materials =
            new Dictionary<VoxelRenderDomain, Material>();
        private bool _disposed;
        private int _renderRevision;

        internal VoxelPreviewThumbnailRenderer()
        {
            _root = new GameObject("Voxel Preview Thumbnail Stage")
            {
                hideFlags = HideFlags.HideAndDontSave,
                layer = ThumbnailLayer
            };
            _root.transform.position = StageOrigin;

            var cameraObject = new GameObject("Voxel Preview Thumbnail Camera")
            {
                hideFlags = HideFlags.HideAndDontSave,
                layer = ThumbnailLayer
            };
            cameraObject.transform.SetParent(_root.transform, false);
            _camera = cameraObject.AddComponent<Camera>();
            _camera.enabled = false;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
            _camera.orthographic = true;
            _camera.cullingMask = unchecked(1 << ThumbnailLayer);
            _camera.allowHDR = false;
            _camera.allowMSAA = false;

            var lightObject = new GameObject("Voxel Preview Thumbnail Light")
            {
                hideFlags = HideFlags.HideAndDontSave,
                layer = ThumbnailLayer
            };
            lightObject.transform.SetParent(_root.transform, false);
            lightObject.transform.localRotation =
                Quaternion.Euler(45f, -35f, 0f);
            _light = lightObject.AddComponent<Light>();
            _light.type = LightType.Directional;
            _light.intensity = 1.15f;
            _light.shadows = LightShadows.None;
            _light.cullingMask = unchecked(1 << ThumbnailLayer);
        }

        internal int RenderRevision => _renderRevision;

        internal RenderTexture CreateTarget()
        {
            EnsureNotDisposed();
            var target = new RenderTexture(
                TextureSize,
                TextureSize,
                16,
                RenderTextureFormat.ARGB32)
            {
                name = "Voxel Preview Choice Thumbnail",
                hideFlags = HideFlags.HideAndDontSave,
                antiAliasing = 1
            };
            target.Create();
            return target;
        }

        internal void ReleaseTarget(RenderTexture target)
        {
            if (target == null)
                return;
            target.Release();
            UnityEngine.Object.Destroy(target);
        }

        internal void Render(
            VoxelPreviewModel model,
            RenderTexture target)
        {
            EnsureNotDisposed();
            if (model == null)
                throw new ArgumentNullException(nameof(model));
            if (model.Assembly == null)
            {
                throw new InvalidOperationException(
                    "Thumbnail model has no baked assembly: " + model.Id);
            }
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            BindAssembly(model.Assembly);
            Bounds bounds = ComputeActiveBounds();
            FrameCamera(bounds);

            RenderTexture previous = _camera.targetTexture;
            try
            {
                _camera.targetTexture = target;
                _camera.Render();
                _renderRevision++;
            }
            finally
            {
                _camera.targetTexture = previous;
            }
        }

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            for (int i = 0; i < _parts.Count; i++)
                UnityEngine.Object.Destroy(_parts[i]);
            _parts.Clear();
            foreach (Material material in _materials.Values)
                UnityEngine.Object.Destroy(material);
            _materials.Clear();
            UnityEngine.Object.Destroy(_root);
        }

        private void BindAssembly(VoxelAssemblyAsset assembly)
        {
            EnsurePartCapacity(assembly.PartCount);
            for (int i = 0; i < _parts.Count; i++)
                _parts[i].SetActive(i < assembly.PartCount);

            for (int i = 0; i < assembly.PartCount; i++)
            {
                VoxelAssemblyPart part = assembly.GetPart(i);
                GameObject partObject = _parts[i];
                Transform parent = part.ParentIndex >= 0
                    ? _parts[part.ParentIndex].transform
                    : _root.transform;
                partObject.transform.SetParent(parent, false);
                partObject.transform.localPosition = part.BindLocalPosition;
                partObject.transform.localRotation = part.BindLocalRotation;
                partObject.transform.localScale = part.BindLocalScale;
                MeshFilter filter = partObject.GetComponent<MeshFilter>();
                MeshRenderer renderer = partObject.GetComponent<MeshRenderer>();
                filter.sharedMesh = part.Mesh;
                renderer.sharedMaterial = GetMaterial(part.RenderDomain);
                renderer.enabled = part.Mesh != null;
            }
        }

        private void EnsurePartCapacity(int count)
        {
            while (_parts.Count < count)
            {
                var part = new GameObject("Voxel Thumbnail Part")
                {
                    hideFlags = HideFlags.HideAndDontSave,
                    layer = ThumbnailLayer
                };
                part.transform.SetParent(_root.transform, false);
                part.AddComponent<MeshFilter>();
                var renderer = part.AddComponent<MeshRenderer>();
                renderer.shadowCastingMode =
                    UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                _parts.Add(part);
            }
        }

        private Bounds ComputeActiveBounds()
        {
            bool hasBounds = false;
            Bounds combined = default;
            for (int i = 0; i < _parts.Count; i++)
            {
                GameObject part = _parts[i];
                if (!part.activeSelf)
                    continue;
                MeshRenderer renderer = part.GetComponent<MeshRenderer>();
                if (!renderer.enabled || renderer.sharedMaterial == null)
                    continue;
                if (!hasBounds)
                {
                    combined = renderer.bounds;
                    hasBounds = true;
                }
                else
                {
                    combined.Encapsulate(renderer.bounds);
                }
            }
            if (!hasBounds)
            {
                throw new InvalidOperationException(
                    "Thumbnail assembly contains no renderable mesh parts.");
            }
            return combined;
        }

        private void FrameCamera(Bounds bounds)
        {
            Vector3 direction =
                new Vector3(1f, 0.72f, -1.15f).normalized;
            Quaternion rotation =
                Quaternion.LookRotation(direction, Vector3.up);
            Vector3 right = rotation * Vector3.right;
            Vector3 up = rotation * Vector3.up;
            Vector3 forward = rotation * Vector3.forward;
            Vector3 extents = bounds.extents;
            float projectedHalfWidth =
                Mathf.Abs(right.x) * extents.x +
                Mathf.Abs(right.y) * extents.y +
                Mathf.Abs(right.z) * extents.z;
            float projectedHalfHeight =
                Mathf.Abs(up.x) * extents.x +
                Mathf.Abs(up.y) * extents.y +
                Mathf.Abs(up.z) * extents.z;
            float projectedHalfDepth =
                Mathf.Abs(forward.x) * extents.x +
                Mathf.Abs(forward.y) * extents.y +
                Mathf.Abs(forward.z) * extents.z;
            float halfFrame = Mathf.Max(
                0.1f,
                Mathf.Max(projectedHalfWidth, projectedHalfHeight));
            float cameraDistance = projectedHalfDepth + halfFrame + 1f;
            _camera.transform.position =
                bounds.center - direction * cameraDistance;
            _camera.transform.rotation = rotation;
            _camera.orthographicSize = halfFrame * 1.06f;
            _camera.nearClipPlane = 0.01f;
            _camera.farClipPlane =
                cameraDistance + projectedHalfDepth + halfFrame + 1f;
        }

        private Material GetMaterial(VoxelRenderDomain domain)
        {
            if (_materials.TryGetValue(domain, out Material existing))
                return existing;
            string shaderName = domain == VoxelRenderDomain.Transparent
                ? "Hero/VoxelVertexColor_Transparent_InstancedSimple"
                : "Hero/VoxelVertexColor_InstancedSimple";
            Shader shader = Shader.Find(shaderName);
            if (shader == null)
            {
                throw new InvalidOperationException(
                    "Required thumbnail voxel shader is missing: " +
                    shaderName);
            }
            var material = new Material(shader)
            {
                name = "Voxel Preview Thumbnail " + domain,
                hideFlags = HideFlags.HideAndDontSave,
                enableInstancing = true
            };
            if (domain == VoxelRenderDomain.Emissive &&
                material.HasProperty("_EmissionStrength"))
            {
                material.SetFloat("_EmissionStrength", 1f);
            }
            else if (domain == VoxelRenderDomain.Transparent &&
                     material.HasProperty("_Opacity"))
            {
                material.SetFloat("_Opacity", 0.8f);
            }
            _materials.Add(domain, material);
            return material;
        }

        private void EnsureNotDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(
                    nameof(VoxelPreviewThumbnailRenderer));
            }
        }
    }
}
