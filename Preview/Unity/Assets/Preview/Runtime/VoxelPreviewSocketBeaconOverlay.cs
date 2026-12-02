using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace VoxelStore.Preview.Runtime
{
    public static class VoxelPreviewSocketOverlayLayout
    {
        public const float HitRadius = 18f;
        public const float EdgeMargin = 18f;
        public const float LabelMinimumDistance = 52f;
        public const float LabelOffset = 11f;
        public const float LabelWidth = 82f;

        public static string CompactLabel(
            string frame,
            IReadOnlyList<VoxelPreviewRootSocket> sockets)
        {
            string compact =
                VoxelPreviewResponsiveUi.FormatSocket(
                    frame,
                    VoxelPreviewLabelDensity.Tight);
            if (!compact.EndsWith(".0", StringComparison.Ordinal))
                return compact;

            string withoutZero =
                compact.Substring(0, compact.Length - 2);
            if (sockets == null)
                return withoutZero;

            for (int i = 0; i < sockets.Count; i++)
            {
                string otherFrame = sockets[i]?.Frame;
                if (string.Equals(
                        otherFrame,
                        frame,
                        StringComparison.Ordinal))
                {
                    continue;
                }

                string other =
                    VoxelPreviewResponsiveUi.FormatSocket(
                        otherFrame,
                        VoxelPreviewLabelDensity.Tight);
                if (other.EndsWith(".0", StringComparison.Ordinal))
                    other = other.Substring(0, other.Length - 2);
                if (string.Equals(
                        other,
                        withoutZero,
                        StringComparison.Ordinal))
                {
                    return compact;
                }
            }
            return withoutZero;
        }

        public static bool TryProject(
            Camera camera,
            Vector3 worldPoint,
            float panelWidth,
            float panelHeight,
            out Vector2 panelPoint,
            out Vector2 rawPanelPoint)
        {
            if (camera == null)
                throw new ArgumentNullException(nameof(camera));

            Vector3 projected =
                camera.WorldToViewportPoint(worldPoint);
            rawPanelPoint =
                new Vector2(
                    projected.x * panelWidth,
                    (1f - projected.y) * panelHeight);
            panelPoint = rawPanelPoint;
            return projected.z > 0f &&
                   projected.x >= 0f &&
                   projected.x <= 1f &&
                   projected.y >= 0f &&
                   projected.y <= 1f;
        }

        public static Vector2 ClampToViewport(
            Vector2 point,
            Rect viewport,
            float margin = EdgeMargin)
        {
            return new Vector2(
                Mathf.Clamp(
                    point.x,
                    viewport.xMin + margin,
                    viewport.xMax - margin),
                Mathf.Clamp(
                    point.y,
                    viewport.yMin + margin,
                    viewport.yMax - margin));
        }

        public static bool LabelsOverlap(
            Vector2 left,
            Vector2 right,
            float minimumDistance = LabelMinimumDistance) =>
            (left - right).sqrMagnitude <
            minimumDistance * minimumDistance;

        public static bool ShouldShowUnselectedLabel(
            bool lowDensity,
            IReadOnlyList<Vector2> shownLabelPositions,
            Vector2 point)
        {
            if (!lowDensity)
                return false;
            if (shownLabelPositions == null)
                return true;

            for (int i = 0; i < shownLabelPositions.Count; i++)
            {
                if (LabelsOverlap(point, shownLabelPositions[i]))
                    return false;
            }
            return true;
        }

        public static float ResolveLabelLeft(
            Vector2 point,
            Rect viewport,
            float labelWidth = LabelWidth,
            float offset = LabelOffset)
        {
            if (point.x + offset + labelWidth <= viewport.xMax)
                return point.x + offset;
            return Mathf.Max(
                viewport.xMin,
                point.x - offset - labelWidth);
        }

        public static bool TryHit(
            IReadOnlyList<Vector2> points,
            IReadOnlyList<bool> visible,
            Vector2 pointer,
            float radius,
            out int index)
        {
            index = -1;
            if (points == null || visible == null)
                return false;

            float best = radius * radius;
            int count = Math.Min(points.Count, visible.Count);
            for (int i = 0; i < count; i++)
            {
                if (!visible[i])
                    continue;
                float distance =
                    (points[i] - pointer).sqrMagnitude;
                if (distance > best)
                    continue;
                best = distance;
                index = i;
            }
            return index >= 0;
        }
    }

    public sealed class VoxelPreviewSocketBeaconOverlay :
        IDisposable
    {
        private sealed class Beacon
        {
            public string Frame;
            public string LabelText;
            public VisualElement Marker;
            public Label Label;
            public Vector2 Position;
            public bool Visible;
        }

        private readonly VisualElement _host;
        private readonly List<Beacon> _beacons =
            new List<Beacon>();
        private readonly List<Vector2> _hitPositions =
            new List<Vector2>();
        private readonly List<bool> _hitVisibility =
            new List<bool>();
        private readonly List<Vector2> _shownLabelPositions =
            new List<Vector2>();
        private readonly Label _edgeLocator;
        private string _modelId = string.Empty;
        private int _selectedStructuralTarget;
        private float _locateUntil;
        private int _rebuildRevision;

        public VoxelPreviewSocketBeaconOverlay(
            VisualElement host)
        {
            _host = host ??
                throw new ArgumentNullException(nameof(host));
            _host.pickingMode = PickingMode.Ignore;
            _edgeLocator = new Label
            {
                pickingMode = PickingMode.Ignore
            };
            _edgeLocator.AddToClassList(
                "socket-edge-locator");
            _edgeLocator.style.display =
                DisplayStyle.None;
            _host.Add(_edgeLocator);
        }

        public int Count => ActiveCount();
        public int PooledCount => _beacons.Count;
        public int RebuildRevision => _rebuildRevision;
        public int SelectedStructuralTarget =>
            _selectedStructuralTarget;

        public void SetSockets(
            string modelId,
            VoxelPreviewRootSocket[] sockets)
        {
            sockets ??= Array.Empty<VoxelPreviewRootSocket>();
            if (Matches(modelId, sockets))
                return;

            _modelId = modelId ?? string.Empty;
            EnsureCapacity(sockets.Length);
            for (int i = 0; i < _beacons.Count; i++)
            {
                bool active = i < sockets.Length;
                Beacon beacon = _beacons[i];
                beacon.Marker.style.display =
                    active
                        ? DisplayStyle.Flex
                        : DisplayStyle.None;
                beacon.Label.style.display =
                    DisplayStyle.None;
                beacon.Visible = false;
                _hitVisibility[i] = false;
                if (!active)
                    continue;

                beacon.Frame = sockets[i].Frame;
                beacon.LabelText =
                    VoxelPreviewSocketOverlayLayout
                        .CompactLabel(
                            sockets[i].Frame,
                            sockets);
                beacon.Label.text = beacon.LabelText;
                beacon.Marker.tooltip = sockets[i].Frame;
                beacon.Label.tooltip = sockets[i].Frame;
            }
            _selectedStructuralTarget = 0;
            _edgeLocator.style.display =
                DisplayStyle.None;
            _rebuildRevision++;
        }

        public void Update(
            Camera camera,
            VoxelPreviewFocusPresenter presenter,
            int selectedStructuralTarget,
            Rect viewport,
            float nowSeconds)
        {
            if (camera == null ||
                presenter == null ||
                !presenter.HasSubject)
            {
                HideAll();
                return;
            }

            if (selectedStructuralTarget !=
                _selectedStructuralTarget)
            {
                _selectedStructuralTarget =
                    selectedStructuralTarget;
                _locateUntil = nowSeconds + 0.65f;
            }

            int activeCount = presenter.RootSocketCount;
            bool showAllLabels = activeCount <= 4;
            bool selectedVisible = false;
            Vector2 selectedRaw = default;
            int selectedSocket =
                selectedStructuralTarget - 1;
            _shownLabelPositions.Clear();

            for (int i = 0; i < _beacons.Count; i++)
            {
                Beacon beacon = _beacons[i];
                if (i >= activeCount ||
                    !presenter.TryGetRootSocketWorldPosition(
                        i,
                        out Vector3 worldPoint))
                {
                    HideBeacon(beacon, i);
                    continue;
                }

                bool inside =
                    VoxelPreviewSocketOverlayLayout.TryProject(
                        camera,
                        worldPoint,
                        _host.resolvedStyle.width,
                        _host.resolvedStyle.height,
                        out Vector2 panelPoint,
                        out Vector2 rawPoint);
                bool insideViewport =
                    inside && viewport.Contains(panelPoint);
                beacon.Position = panelPoint;
                beacon.Visible = insideViewport;
                _hitPositions[i] = panelPoint;
                _hitVisibility[i] = insideViewport;

                bool selected = i == selectedSocket;
                SetSelected(beacon, selected);
                if (!insideViewport)
                {
                    beacon.Marker.style.display =
                        DisplayStyle.None;
                    beacon.Label.style.display =
                        DisplayStyle.None;
                    if (selected)
                        selectedRaw = rawPoint;
                    continue;
                }

                beacon.Marker.style.display =
                    DisplayStyle.Flex;
                beacon.Marker.style.left = panelPoint.x;
                beacon.Marker.style.top = panelPoint.y;

                bool showLabel =
                    selected ||
                    VoxelPreviewSocketOverlayLayout
                        .ShouldShowUnselectedLabel(
                            showAllLabels,
                            _shownLabelPositions,
                            panelPoint);
                beacon.Label.style.display =
                    showLabel
                        ? DisplayStyle.Flex
                        : DisplayStyle.None;
                if (showLabel)
                {
                    PositionLabel(beacon, panelPoint, viewport);
                    _shownLabelPositions.Add(panelPoint);
                }

                if (selected)
                {
                    selectedVisible = true;
                    if (nowSeconds < _locateUntil)
                        beacon.Marker.AddToClassList("locate");
                    else
                        beacon.Marker.RemoveFromClassList("locate");
                }
            }

            if (selectedSocket >= 0 &&
                selectedSocket < _beacons.Count &&
                !selectedVisible)
            {
                Beacon selected =
                    _beacons[selectedSocket];
                _edgeLocator.text =
                    selected.LabelText ?? selected.Frame;
                Vector2 directionPoint =
                    selectedRaw;
                if (directionPoint == Vector2.zero)
                    directionPoint = viewport.center;
                Vector2 edge =
                    VoxelPreviewSocketOverlayLayout
                        .ClampToViewport(
                            directionPoint,
                            viewport);
                _edgeLocator.style.display =
                    DisplayStyle.Flex;
                _edgeLocator.style.left = edge.x - 26f;
                _edgeLocator.style.top = edge.y - 10f;
            }
            else
            {
                _edgeLocator.style.display =
                    DisplayStyle.None;
            }
        }

        public bool TryHit(
            Vector2 pointer,
            out int structuralTargetIndex)
        {
            structuralTargetIndex = 0;
            if (!VoxelPreviewSocketOverlayLayout.TryHit(
                    _hitPositions,
                    _hitVisibility,
                    pointer,
                    VoxelPreviewSocketOverlayLayout.HitRadius,
                    out int socketIndex))
            {
                return false;
            }

            structuralTargetIndex = socketIndex + 1;
            return true;
        }

        public void Dispose()
        {
            _host.Clear();
            _beacons.Clear();
            _hitPositions.Clear();
            _hitVisibility.Clear();
            _shownLabelPositions.Clear();
        }

        private bool Matches(
            string modelId,
            VoxelPreviewRootSocket[] sockets)
        {
            if (!string.Equals(
                    _modelId,
                    modelId ?? string.Empty,
                    StringComparison.Ordinal) ||
                sockets.Length != ActiveCount())
            {
                return false;
            }

            for (int i = 0; i < sockets.Length; i++)
            {
                if (!string.Equals(
                        _beacons[i].Frame,
                        sockets[i].Frame,
                        StringComparison.Ordinal))
                {
                    return false;
                }
            }
            return true;
        }

        private int ActiveCount()
        {
            int count = 0;
            for (int i = 0; i < _beacons.Count; i++)
            {
                if (!string.IsNullOrEmpty(_beacons[i].Frame))
                    count++;
            }
            return count;
        }

        private void EnsureCapacity(int count)
        {
            while (_beacons.Count < count)
            {
                var marker = new VisualElement
                {
                    pickingMode = PickingMode.Ignore
                };
                marker.AddToClassList("socket-beacon");
                var label = new Label
                {
                    pickingMode = PickingMode.Ignore
                };
                label.AddToClassList(
                    "socket-beacon-label");
                _host.Add(marker);
                _host.Add(label);
                _beacons.Add(
                    new Beacon
                    {
                        Marker = marker,
                        Label = label
                    });
                _hitPositions.Add(default);
                _hitVisibility.Add(false);
            }

            for (int i = count; i < _beacons.Count; i++)
            {
                _beacons[i].Frame = string.Empty;
                _beacons[i].LabelText = string.Empty;
            }
        }

        private static void PositionLabel(
            Beacon beacon,
            Vector2 point,
            Rect viewport)
        {
            beacon.Label.style.left =
                VoxelPreviewSocketOverlayLayout.ResolveLabelLeft(
                    point,
                    viewport);
            beacon.Label.style.top = point.y - 9f;
        }

        private static void SetSelected(
            Beacon beacon,
            bool selected)
        {
            if (selected)
                beacon.Marker.AddToClassList("selected");
            else
            {
                beacon.Marker.RemoveFromClassList("selected");
                beacon.Marker.RemoveFromClassList("locate");
            }
        }

        private void HideAll()
        {
            for (int i = 0; i < _beacons.Count; i++)
                HideBeacon(_beacons[i], i);
            _edgeLocator.style.display =
                DisplayStyle.None;
        }

        private void HideBeacon(
            Beacon beacon,
            int index)
        {
            beacon.Marker.style.display =
                DisplayStyle.None;
            beacon.Label.style.display =
                DisplayStyle.None;
            beacon.Visible = false;
            if (index >= 0 &&
                index < _hitVisibility.Count)
            {
                _hitVisibility[index] = false;
            }
        }
    }
}
