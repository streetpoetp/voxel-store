using System;
using System.IO;
using Hero.Camera.Control;
using Hero.Voxel.Render.Runtime.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using VoxelStore.Preview.Runtime;
using Debug = UnityEngine.Debug;

namespace VoxelStore.Preview.Editor
{
    internal static class RuntimeModelReviewerSceneAuthoring
    {
        internal static void EnsureShellScene()
        {
            Directory.CreateDirectory(
                Path.Combine(
                    Application.dataPath,
                    "Preview",
                    "Runtime",
                    "UI"));
            AssetDatabase.Refresh();

            PanelSettings panel =
                AssetDatabase.LoadAssetAtPath<PanelSettings>(
                    RuntimeModelReviewerPaths.PanelSettings);
            if (panel == null)
            {
                panel =
                    ScriptableObject.CreateInstance<
                        PanelSettings>();
                AssetDatabase.CreateAsset(
                    panel,
                    RuntimeModelReviewerPaths.PanelSettings);
                AssetDatabase.SaveAssets();
                AssetDatabase.ImportAsset(
                    RuntimeModelReviewerPaths.PanelSettings,
                    ImportAssetOptions.ForceSynchronousImport);
                panel =
                    AssetDatabase.LoadAssetAtPath<PanelSettings>(
                        RuntimeModelReviewerPaths.PanelSettings);
                if (panel == null)
                {
                    throw new InvalidOperationException(
                        "Runtime reviewer PanelSettings could not be persisted.");
                }
            }

            VisualTreeAsset tree =
                AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
                    RuntimeModelReviewerPaths.Ui);
            if (tree == null)
            {
                throw new InvalidOperationException(
                    "Runtime reviewer UXML is missing.");
            }

            SceneAsset existingSceneAsset =
                AssetDatabase.LoadAssetAtPath<SceneAsset>(
                    RuntimeModelReviewerPaths.Scene);
            if (existingSceneAsset != null)
            {
                EditorSceneManager.OpenScene(
                    RuntimeModelReviewerPaths.Scene,
                    OpenSceneMode.Single);
                UIDocument existingDocument =
                    UnityEngine.Object.FindFirstObjectByType<UIDocument>();
                if (existingDocument != null &&
                    existingDocument.panelSettings == panel &&
                    existingDocument.visualTreeAsset == tree)
                {
                    return;
                }
            }

            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);

            GameObject runtime =
                new GameObject("Voxel Store Model Reviewer");
            VoxelRenderWorld world =
                runtime.AddComponent<VoxelRenderWorld>();
            RuntimeModelReviewerController controller =
                runtime.AddComponent<
                    RuntimeModelReviewerController>();

            GameObject cameraObject =
                new GameObject("Reviewer Camera");
            cameraObject.tag = "MainCamera";
            Camera camera =
                cameraObject.AddComponent<Camera>();
            camera.clearFlags =
                CameraClearFlags.SolidColor;
            camera.backgroundColor =
                new Color(0.065f, 0.075f, 0.09f, 1f);
            camera.nearClipPlane = 0.01f;
            camera.farClipPlane = 1000f;
            camera.fieldOfView = 35f;
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            cameraObject.transform.rotation =
                Quaternion.Euler(28f, 35f, 0f);
            cameraObject.transform.position =
                -cameraObject.transform.forward * 10f;

            UIDocument document =
                cameraObject.AddComponent<UIDocument>();
            document.panelSettings = panel;
            document.visualTreeAsset = tree;

            OrbitCameraControl orbit =
                cameraObject.AddComponent<
                    OrbitCameraControl>();
            orbit.targetCamera = camera;
            orbit.uiDocument = document;

            controller.Configure(
                world,
                orbit,
                document);

            GameObject lightObject =
                new GameObject("Reviewer Light");
            Light light =
                lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightObject.transform.rotation =
                Quaternion.Euler(42f, -35f, 0f);

            RenderSettings.ambientMode =
                UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight =
                new Color(0.45f, 0.47f, 0.5f);
            if (!EditorSceneManager.SaveScene(
                    scene,
                    RuntimeModelReviewerPaths.Scene))
            {
                throw new InvalidOperationException(
                    "Failed to save runtime reviewer shell scene.");
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }

    public static class RuntimeModelReviewerCommand
    {
        [MenuItem("Voxel Store/Open Model Reviewer")]
        public static void Open()
        {
            try
            {
                if (EditorApplication
                    .isPlayingOrWillChangePlaymode)
                {
                    throw new InvalidOperationException(
                        "Exit Play Mode before opening the model reviewer.");
                }

                PrepareForBatch();
                EditorSceneManager.OpenScene(
                    RuntimeModelReviewerPaths.Scene,
                    OpenSceneMode.Single);
                EditorApplication.isPlaying = true;
                Debug.Log(
                    "Voxel Store model reviewer ready; entering Play Mode.");
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                EditorUtility.DisplayDialog(
                    "Voxel Store Model Reviewer Failed",
                    ex.Message,
                    "OK");
                throw;
            }
        }

        public static void PrepareForBatch()
        {
            RuntimeModelReviewerPreparation
                .PrepareCurrent();
            RuntimeModelReviewerSceneAuthoring
                .EnsureShellScene();
        }
    }
}
