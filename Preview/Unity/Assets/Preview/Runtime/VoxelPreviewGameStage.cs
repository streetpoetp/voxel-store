using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace VoxelStore.Preview.Runtime
{
    public sealed class VoxelPreviewGameStage :
        MonoBehaviour,
        IDisposable
    {
        public const float ReferencePlaneY = 0f;
        public const float MinimumHalfExtent = 5f;
        public const float StageMargin = 2f;
        public const float KeyLightIntensity = 1.1f;

        public static readonly Vector3 KeyLightEuler =
            new Vector3(42f, -35f, 0f);
        public static readonly Color KeyLightColor =
            Color.white;

        [SerializeField] private Shader _groundShader;
        [SerializeField] private Light _keyLight;

        private GameObject _groundObject;
        private Mesh _groundMesh;
        private Material _groundMaterial;
        private float _groundHalfExtent;
        private int _configurationRevision;

        public float GroundHalfExtent => _groundHalfExtent;
        public int ConfigurationRevision => _configurationRevision;
        public Mesh GroundMesh => _groundMesh;
        public Material OwnedMaterial => _groundMaterial;
        public MeshRenderer GroundRenderer =>
            _groundObject == null
                ? null
                : _groundObject.GetComponent<MeshRenderer>();
        public Light KeyLight => _keyLight;
        public int OwnedMeshCount => _groundMesh == null ? 0 : 1;

        public void SetShader(Shader shader)
        {
            if (_groundShader == shader)
                return;
            _groundShader = shader;
            RecreateMaterial();
        }

        public void SetKeyLight(Light keyLight)
        {
            _keyLight = keyLight;
            ApplyKeyLightContract();
        }

        public void Configure(Bounds reviewEnvelope)
        {
            if (!IsFinite(reviewEnvelope))
            {
                throw new ArgumentException(
                    "Voxel Preview stage envelope must be finite.",
                    nameof(reviewEnvelope));
            }

            ApplyKeyLightContract();
            float halfExtent =
                ComputeHalfExtent(reviewEnvelope);
            if (_groundMesh != null &&
                Mathf.Abs(
                    _groundHalfExtent -
                    halfExtent) <= 0.0001f)
            {
                EnsureGroundObject();
                return;
            }

            Rebuild(halfExtent);
        }

        public static float ComputeHalfExtent(
            Bounds reviewEnvelope)
        {
            if (!IsFinite(reviewEnvelope))
            {
                throw new ArgumentException(
                    "Voxel Preview stage envelope must be finite.",
                    nameof(reviewEnvelope));
            }

            float horizontalReach =
                Mathf.Max(
                    Mathf.Abs(reviewEnvelope.min.x),
                    Mathf.Abs(reviewEnvelope.max.x),
                    Mathf.Abs(reviewEnvelope.min.z),
                    Mathf.Abs(reviewEnvelope.max.z));
            float shadowTravel =
                Mathf.Max(
                    1f,
                    Mathf.Max(
                        0f,
                        reviewEnvelope.max.y -
                        ReferencePlaneY));
            return Mathf.Max(
                MinimumHalfExtent,
                Mathf.Ceil(
                    horizontalReach +
                    StageMargin +
                    shadowTravel));
        }

        public void ApplyKeyLightContract()
        {
            if (_keyLight == null)
                return;

            _keyLight.type = LightType.Directional;
            _keyLight.color = KeyLightColor;
            _keyLight.intensity = KeyLightIntensity;
            _keyLight.shadows = LightShadows.Hard;
            _keyLight.shadowStrength = 1f;
            _keyLight.transform.rotation =
                Quaternion.Euler(KeyLightEuler);
        }

        private void Rebuild(float halfExtent)
        {
            EnsureMaterial();
            EnsureGroundObject();
            DestroyMesh(ref _groundMesh);

            _groundHalfExtent = halfExtent;
            _configurationRevision++;
            _groundMesh = BuildGroundMesh(halfExtent);

            MeshFilter filter =
                _groundObject.GetComponent<MeshFilter>();
            filter.sharedMesh = _groundMesh;
            MeshRenderer renderer =
                _groundObject.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = _groundMaterial;
            renderer.shadowCastingMode =
                ShadowCastingMode.Off;
            renderer.receiveShadows = true;
            renderer.lightProbeUsage =
                LightProbeUsage.Off;
            renderer.reflectionProbeUsage =
                ReflectionProbeUsage.Off;
        }

        private Mesh BuildGroundMesh(float halfExtent)
        {
            var mesh = new Mesh
            {
                name =
                    "Voxel Preview Game Ground"
            };
            mesh.vertices = new[]
            {
                new Vector3(
                    -halfExtent,
                    ReferencePlaneY,
                    -halfExtent),
                new Vector3(
                    -halfExtent,
                    ReferencePlaneY,
                    halfExtent),
                new Vector3(
                    halfExtent,
                    ReferencePlaneY,
                    halfExtent),
                new Vector3(
                    halfExtent,
                    ReferencePlaneY,
                    -halfExtent)
            };
            mesh.triangles = new[]
            {
                0, 1, 2,
                0, 2, 3
            };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private void EnsureGroundObject()
        {
            if (_groundObject == null)
            {
                _groundObject =
                    new GameObject("Game Preview Ground");
                _groundObject.transform.SetParent(
                    transform,
                    false);
                _groundObject.AddComponent<MeshFilter>();
                _groundObject.AddComponent<MeshRenderer>();
            }

            MeshRenderer renderer =
                _groundObject.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = _groundMaterial;
            renderer.shadowCastingMode =
                ShadowCastingMode.Off;
            renderer.receiveShadows = true;
        }

        private void EnsureMaterial()
        {
            if (_groundMaterial != null)
                return;

            Shader shader =
                _groundShader != null
                    ? _groundShader
                    : Shader.Find(
                        "VoxelStore/PreviewGameStage");
            if (shader == null)
            {
                throw new InvalidOperationException(
                    "Voxel Preview game-stage shader is unavailable.");
            }

            _groundMaterial =
                new Material(shader)
                {
                    name =
                        "Voxel Preview Game Stage"
                };
        }

        private void RecreateMaterial()
        {
            DestroyOwned(_groundMaterial);
            _groundMaterial = null;
            if (_groundObject != null)
            {
                EnsureMaterial();
                _groundObject
                    .GetComponent<MeshRenderer>()
                    .sharedMaterial = _groundMaterial;
            }
        }

        public void Dispose()
        {
            DestroyMesh(ref _groundMesh);
            DestroyOwned(_groundMaterial);
            _groundMaterial = null;
            if (_groundObject != null)
            {
                DestroyOwned(_groundObject);
                _groundObject = null;
            }
        }

        private void OnDestroy()
        {
            Dispose();
        }

        private static void DestroyMesh(ref Mesh mesh)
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

        private static bool IsFinite(Bounds bounds)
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
