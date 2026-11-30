using System;
using System.Collections.Generic;
using UnityEngine;

namespace VoxelStore.Preview.Runtime
{
    public sealed class VoxelPreviewSpatialReference :
        MonoBehaviour,
        IDisposable
    {
        public const float MajorCadence = 1f;
        public const float MinorCadence = 0.25f;
        public const float MinimumHalfExtent = 4f;
        public const float ExtentMargin = 2f;
        public const float ReferencePlaneY = 0f;

        private const float SurfaceRenderOffset = -0.002f;
        private const float GuideRenderOffset = 0.002f;
        private const float RulerXClearance = 0.75f;
        private const float RulerZClearance = 0.25f;

        [SerializeField] private Shader _referenceShader;

        private GameObject _boardObject;
        private GameObject _guideObject;
        private Mesh _boardMesh;
        private Mesh _guideMesh;
        private Material _material;
        private float _boardHalfExtent;
        private float _rulerHeight;
        private Vector3 _rulerBasePoint;
        private int _configurationRevision;
        private bool _referenceVisible = true;

        public float BoardHalfExtent => _boardHalfExtent;
        public float RulerHeight => _rulerHeight;
        public int ConfigurationRevision => _configurationRevision;
        public bool ReferenceVisible => _referenceVisible;
        public int OwnedMeshCount =>
            (_boardMesh != null ? 1 : 0) +
            (_guideMesh != null ? 1 : 0);
        public Mesh BoardMesh => _boardMesh;
        public Mesh GuideMesh => _guideMesh;
        public Material OwnedMaterial => _material;
        public static Vector3 WorldRight => Vector3.right;
        public static Vector3 WorldUp => Vector3.up;
        public static Vector3 WorldForward => Vector3.back;
        public Vector3 RulerBasePoint =>
            _rulerBasePoint;
        public Vector3 RightLabelPoint =>
            Vector3.right * (AxisLength + 0.22f);
        public Vector3 UpLabelPoint =>
            Vector3.up *
            (Mathf.Min(2f, _rulerHeight) + 0.22f);
        public Vector3 ForwardLabelPoint =>
            Vector3.back * (AxisLength + 0.22f);

        private float AxisLength =>
            Mathf.Min(
                2f,
                Mathf.Max(
                    0f,
                    _boardHalfExtent - 0.25f));

        public void SetShader(Shader shader)
        {
            if (_referenceShader == shader)
                return;
            _referenceShader = shader;
            RecreateMaterial();
        }

        public void Configure(
            Bounds reviewEnvelope,
            VoxelPreviewReferenceMetrics metrics) =>
            Configure(
                reviewEnvelope,
                metrics.NeutralBounds);

        public void Configure(
            Bounds reviewEnvelope,
            Bounds measurementBounds)
        {
            if (!IsFinite(reviewEnvelope))
            {
                throw new ArgumentException(
                    "Preview spatial reference requires finite review bounds.",
                    nameof(reviewEnvelope));
            }
            if (!IsFinite(measurementBounds))
            {
                throw new ArgumentException(
                    "Preview spatial reference requires finite measurement bounds.",
                    nameof(measurementBounds));
            }

            float halfExtent =
                ComputeBoardHalfExtent(reviewEnvelope);
            float rulerHeight =
                ComputeRulerHeight(
                    reviewEnvelope,
                    measurementBounds);
            Vector3 rulerBasePoint =
                ComputeRulerBasePoint(measurementBounds);
            Rebuild(
                halfExtent,
                rulerHeight,
                rulerBasePoint);
        }

        public void SetReferenceVisible(bool visible)
        {
            _referenceVisible = visible;
            ApplyVisibility();
        }

        public static float ComputeBoardHalfExtent(
            Bounds reviewEnvelope)
        {
            Vector3 min = reviewEnvelope.min;
            Vector3 max = reviewEnvelope.max;
            float planarRadius = Mathf.Max(
                Mathf.Abs(min.x),
                Mathf.Abs(max.x),
                Mathf.Abs(min.z),
                Mathf.Abs(max.z));
            return Mathf.Max(
                MinimumHalfExtent,
                Mathf.Ceil(planarRadius) +
                ExtentMargin);
        }

        private static Vector3 ComputeRulerBasePoint(
            Bounds measurementBounds) =>
            new Vector3(
                measurementBounds.min.x -
                RulerXClearance,
                ReferencePlaneY,
                measurementBounds.max.z +
                RulerZClearance);

        public Vector3 RulerLabelPoint(float worldUnits)
        {
            float clamped =
                Mathf.Clamp(
                    worldUnits,
                    0f,
                    _rulerHeight);
            return RulerBasePoint +
                Vector3.up * clamped +
                Vector3.right * 0.36f;
        }

        public static bool TryProjectWorldPoint(
            Camera camera,
            Vector3 worldPoint,
            out Vector2 viewportPoint)
        {
            if (camera == null)
                throw new ArgumentNullException(nameof(camera));

            Vector3 projected =
                camera.WorldToViewportPoint(worldPoint);
            const float margin = 0.02f;
            if (projected.z <= 0f ||
                projected.x < margin ||
                projected.x > 1f - margin ||
                projected.y < margin ||
                projected.y > 1f - margin)
            {
                viewportPoint = default;
                return false;
            }

            viewportPoint =
                new Vector2(
                    projected.x,
                    1f - projected.y);
            return true;
        }

        public static Vector2 ProjectWorldDirection(
            Camera camera,
            Vector3 worldDirection)
        {
            if (camera == null)
                throw new ArgumentNullException(nameof(camera));
            if (worldDirection.sqrMagnitude <= 0.000001f)
            {
                throw new ArgumentException(
                    "World direction must be non-zero.",
                    nameof(worldDirection));
            }

            Vector3 view =
                camera.transform
                    .InverseTransformDirection(
                        worldDirection.normalized);
            Vector2 screen =
                new Vector2(
                    view.x,
                    view.y);
            return screen.sqrMagnitude <= 0.000001f
                ? Vector2.zero
                : screen.normalized;
        }

        private static float ComputeRulerHeight(
            Bounds reviewEnvelope,
            Bounds neutralBounds)
        {
            float top = Mathf.Max(
                reviewEnvelope.max.y,
                neutralBounds.max.y,
                0f);
            return Mathf.Max(
                MinimumHalfExtent,
                Mathf.Ceil(top) + 1f);
        }

        private void Rebuild(
            float halfExtent,
            float rulerHeight,
            Vector3 rulerBasePoint)
        {
            EnsureMaterial();
            EnsureRenderObjects();

            DestroyMesh(ref _boardMesh);
            DestroyMesh(ref _guideMesh);

            _boardHalfExtent = halfExtent;
            _rulerHeight = rulerHeight;
            _rulerBasePoint = rulerBasePoint;
            _configurationRevision++;
            _boardMesh = BuildBoardMesh(halfExtent);
            _guideMesh =
                BuildGuideMesh(
                    halfExtent,
                    rulerHeight,
                    rulerBasePoint);

            _boardObject
                .GetComponent<MeshFilter>()
                .sharedMesh = _boardMesh;
            _guideObject
                .GetComponent<MeshFilter>()
                .sharedMesh = _guideMesh;
            ApplyVisibility();
        }

        private Mesh BuildBoardMesh(float halfExtent)
        {
            int halfCells =
                Mathf.CeilToInt(
                    halfExtent / MajorCadence);
            int cellsPerAxis = halfCells * 2;
            var vertices =
                new List<Vector3>(
                    cellsPerAxis *
                    cellsPerAxis *
                    4);
            var colors =
                new List<Color>(
                    cellsPerAxis *
                    cellsPerAxis *
                    4);
            var triangles =
                new List<int>(
                    cellsPerAxis *
                    cellsPerAxis *
                    6);
            Color light =
                new Color(
                    0.34f,
                    0.36f,
                    0.40f,
                    0.20f);
            Color dark =
                new Color(
                    0.12f,
                    0.13f,
                    0.16f,
                    0.28f);

            for (int x = -halfCells; x < halfCells; x++)
            {
                for (int z = -halfCells; z < halfCells; z++)
                {
                    float x0 = x * MajorCadence;
                    float x1 =
                        (x + 1) *
                        MajorCadence;
                    float z0 = z * MajorCadence;
                    float z1 =
                        (z + 1) *
                        MajorCadence;
                    int start = vertices.Count;
                    vertices.Add(
                        new Vector3(
                            x0,
                            ReferencePlaneY +
                            SurfaceRenderOffset,
                            z0));
                    vertices.Add(
                        new Vector3(
                            x1,
                            ReferencePlaneY +
                            SurfaceRenderOffset,
                            z0));
                    vertices.Add(
                        new Vector3(
                            x1,
                            ReferencePlaneY +
                            SurfaceRenderOffset,
                            z1));
                    vertices.Add(
                        new Vector3(
                            x0,
                            ReferencePlaneY +
                            SurfaceRenderOffset,
                            z1));
                    Color color =
                        ((x + z) & 1) == 0
                            ? light
                            : dark;
                    colors.Add(color);
                    colors.Add(color);
                    colors.Add(color);
                    colors.Add(color);
                    triangles.Add(start);
                    triangles.Add(start + 2);
                    triangles.Add(start + 1);
                    triangles.Add(start);
                    triangles.Add(start + 3);
                    triangles.Add(start + 2);
                }
            }

            var mesh = new Mesh
            {
                name =
                    "Voxel Preview Reference Board"
            };
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            mesh.SetTriangles(
                triangles,
                0,
                true);
            mesh.RecalculateBounds();
            return mesh;
        }

        private Mesh BuildGuideMesh(
            float halfExtent,
            float rulerHeight,
            Vector3 rulerBase)
        {
            var vertices =
                new List<Vector3>();
            var colors =
                new List<Color>();
            Color minor =
                new Color(
                    0.64f,
                    0.67f,
                    0.72f,
                    0.16f);
            Color major =
                new Color(
                    0.76f,
                    0.78f,
                    0.82f,
                    0.34f);
            Color right =
                new Color(
                    0.92f,
                    0.36f,
                    0.30f,
                    0.90f);
            Color up =
                new Color(
                    0.35f,
                    0.86f,
                    0.48f,
                    0.90f);
            Color forward =
                new Color(
                    0.34f,
                    0.58f,
                    0.96f,
                    0.90f);

            int minorSteps =
                Mathf.RoundToInt(
                    halfExtent /
                    MinorCadence);
            for (int i = -minorSteps; i <= minorSteps; i++)
            {
                float value = i * MinorCadence;
                bool isMajor =
                    i %
                    Mathf.RoundToInt(
                        MajorCadence /
                        MinorCadence) ==
                    0;
                Color color =
                    isMajor ? major : minor;
                AddLine(
                    vertices,
                    colors,
                    new Vector3(
                        -halfExtent,
                        ReferencePlaneY +
                        GuideRenderOffset,
                        value),
                    new Vector3(
                        halfExtent,
                        ReferencePlaneY +
                        GuideRenderOffset,
                        value),
                    color);
                AddLine(
                    vertices,
                    colors,
                    new Vector3(
                        value,
                        ReferencePlaneY +
                        GuideRenderOffset,
                        -halfExtent),
                    new Vector3(
                        value,
                        ReferencePlaneY +
                        GuideRenderOffset,
                        halfExtent),
                    color);
            }

            AddLine(
                vertices,
                colors,
                rulerBase,
                rulerBase +
                Vector3.up *
                rulerHeight,
                major);
            int rulerSteps =
                Mathf.RoundToInt(
                    rulerHeight /
                    MinorCadence);
            for (int i = 0; i <= rulerSteps; i++)
            {
                float y =
                    i * MinorCadence;
                bool isMajor =
                    i %
                    Mathf.RoundToInt(
                        MajorCadence /
                        MinorCadence) ==
                    0;
                float length =
                    isMajor ? 0.28f : 0.14f;
                AddLine(
                    vertices,
                    colors,
                    rulerBase +
                    Vector3.up * y,
                    rulerBase +
                    Vector3.up * y +
                    Vector3.right * length,
                    isMajor
                        ? major
                        : minor);
            }

            float axisLength = AxisLength;
            AddAxis(
                vertices,
                colors,
                Vector3.zero,
                Vector3.right,
                axisLength,
                right);
            AddAxis(
                vertices,
                colors,
                Vector3.zero,
                Vector3.up,
                Mathf.Min(
                    2f,
                    rulerHeight),
                up);
            AddAxis(
                vertices,
                colors,
                Vector3.zero,
                Vector3.back,
                axisLength,
                forward);

            var mesh = new Mesh
            {
                name =
                    "Voxel Preview Reference Guides"
            };
            mesh.SetVertices(vertices);
            mesh.SetColors(colors);
            var indices =
                new int[vertices.Count];
            for (int i = 0; i < indices.Length; i++)
                indices[i] = i;
            mesh.SetIndices(
                indices,
                MeshTopology.Lines,
                0,
                true);
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AddAxis(
            List<Vector3> vertices,
            List<Color> colors,
            Vector3 origin,
            Vector3 direction,
            float length,
            Color color)
        {
            Vector3 end =
                origin +
                direction.normalized *
                length;
            AddLine(
                vertices,
                colors,
                origin,
                end,
                color);

            Vector3 side =
                Vector3.Cross(
                    direction,
                    direction == Vector3.up
                        ? Vector3.forward
                        : Vector3.up)
                    .normalized;
            Vector3 back =
                -direction.normalized *
                0.16f;
            AddLine(
                vertices,
                colors,
                end,
                end +
                back +
                side * 0.10f,
                color);
            AddLine(
                vertices,
                colors,
                end,
                end +
                back -
                side * 0.10f,
                color);
        }

        private static void AddLine(
            List<Vector3> vertices,
            List<Color> colors,
            Vector3 a,
            Vector3 b,
            Color color)
        {
            vertices.Add(a);
            vertices.Add(b);
            colors.Add(color);
            colors.Add(color);
        }

        private void EnsureRenderObjects()
        {
            if (_boardObject == null)
            {
                _boardObject =
                    CreateRenderObject(
                        "Reference Board");
            }
            if (_guideObject == null)
            {
                _guideObject =
                    CreateRenderObject(
                        "Reference Guides");
            }

            _boardObject
                .GetComponent<MeshRenderer>()
                .sharedMaterial = _material;
            _guideObject
                .GetComponent<MeshRenderer>()
                .sharedMaterial = _material;
        }

        private GameObject CreateRenderObject(
            string objectName)
        {
            var child =
                new GameObject(objectName);
            child.transform.SetParent(
                transform,
                false);
            child.AddComponent<MeshFilter>();
            child.AddComponent<MeshRenderer>();
            return child;
        }

        private void EnsureMaterial()
        {
            if (_material != null)
                return;
            Shader shader =
                _referenceShader != null
                    ? _referenceShader
                    : Shader.Find(
                        "VoxelStore/PreviewSpatialReference");
            if (shader == null)
            {
                throw new InvalidOperationException(
                    "Voxel Preview spatial-reference shader is unavailable.");
            }
            _material =
                new Material(shader)
                {
                    name =
                        "Voxel Preview Spatial Reference"
                };
        }

        private void RecreateMaterial()
        {
            DestroyOwned(_material);
            _material = null;
            if (_boardObject != null ||
                _guideObject != null)
            {
                EnsureMaterial();
                EnsureRenderObjects();
            }
        }

        private void ApplyVisibility()
        {
            if (_boardObject != null)
                _boardObject.SetActive(_referenceVisible);
            if (_guideObject != null)
                _guideObject.SetActive(_referenceVisible);
        }

        public void Dispose()
        {
            DestroyMesh(ref _boardMesh);
            DestroyMesh(ref _guideMesh);
            DestroyOwned(_material);
            _material = null;
        }

        private void OnDestroy()
        {
            Dispose();
        }

        private static void DestroyMesh(
            ref Mesh mesh)
        {
            DestroyOwned(mesh);
            mesh = null;
        }

        private static void DestroyOwned(
            UnityEngine.Object value)
        {
            if (value == null)
                return;
            if (Application.isPlaying)
                UnityEngine.Object.Destroy(value);
            else
                UnityEngine.Object.DestroyImmediate(value);
        }

        private static bool IsFinite(
            Bounds bounds)
        {
            Vector3 center = bounds.center;
            Vector3 size = bounds.size;
            return
                float.IsFinite(center.x) &&
                float.IsFinite(center.y) &&
                float.IsFinite(center.z) &&
                float.IsFinite(size.x) &&
                float.IsFinite(size.y) &&
                float.IsFinite(size.z) &&
                size.x >= 0f &&
                size.y >= 0f &&
                size.z >= 0f;
        }
    }
}
