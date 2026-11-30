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
    internal static class VoxelPreviewSceneAuthoring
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
                    VoxelPreviewPaths.PanelSettings);
            if (panel == null)
            {
                panel =
                    ScriptableObject.CreateInstance<
                        PanelSettings>();
                AssetDatabase.CreateAsset(
                    panel,
                    VoxelPreviewPaths.PanelSettings);
                AssetDatabase.SaveAssets();
                AssetDatabase.ImportAsset(
                    VoxelPreviewPaths.PanelSettings,
                    ImportAssetOptions.ForceSynchronousImport);
                panel =
                    AssetDatabase.LoadAssetAtPath<PanelSettings>(
                        VoxelPreviewPaths.PanelSettings);
                if (panel == null)
                {
                    throw new InvalidOperationException(
                        "Voxel Preview PanelSettings could not be persisted.");
                }
            }

            ConfigurePanelSettings(panel);

            VisualTreeAsset tree =
                AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
                    VoxelPreviewPaths.Ui);
            if (tree == null)
            {
                throw new InvalidOperationException(
                    "Voxel Preview UXML is missing.");
            }
            Shader referenceShader =
                AssetDatabase.LoadAssetAtPath<Shader>(
                    VoxelPreviewPaths.ReferenceShader);
            if (referenceShader == null)
            {
                throw new InvalidOperationException(
                    "Voxel Preview spatial-reference shader is missing.");
            }
            Shader gameStageShader =
                AssetDatabase.LoadAssetAtPath<Shader>(
                    VoxelPreviewPaths.GameStageShader);
            if (gameStageShader == null)
            {
                throw new InvalidOperationException(
                    "Voxel Preview game-stage shader is missing.");
            }

            SceneAsset existingSceneAsset =
                AssetDatabase.LoadAssetAtPath<SceneAsset>(
                    VoxelPreviewPaths.Scene);
            if (existingSceneAsset != null)
            {
                EditorSceneManager.OpenScene(
                    VoxelPreviewPaths.Scene,
                    OpenSceneMode.Single);
                UIDocument existingDocument =
                    UnityEngine.Object.FindFirstObjectByType<UIDocument>();
                VoxelPreviewController existingController =
                    UnityEngine.Object.FindFirstObjectByType<
                        VoxelPreviewController>();
                Camera existingCamera =
                    UnityEngine.Object.FindFirstObjectByType<Camera>();
                VoxelPreviewGameStage existingStage =
                    UnityEngine.Object.FindFirstObjectByType<
                        VoxelPreviewGameStage>();
                VoxelPreviewSpatialReference existingReference =
                    UnityEngine.Object.FindFirstObjectByType<
                        VoxelPreviewSpatialReference>();
                if (existingDocument != null &&
                    existingDocument.panelSettings == panel &&
                    existingDocument.visualTreeAsset == tree &&
                    existingController != null &&
                    existingController.gameObject.name ==
                        "Voxel Preview" &&
                    existingCamera != null &&
                    existingCamera.gameObject.name ==
                        "Voxel Preview Camera" &&
                    existingStage != null &&
                    existingReference != null)
                {
                    return;
                }
            }

            Scene scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene,
                NewSceneMode.Single);

            GameObject runtime =
                new GameObject("Voxel Preview");
            VoxelRenderWorld world =
                runtime.AddComponent<VoxelRenderWorld>();
            VoxelPreviewSpatialReference spatialReference =
                runtime.AddComponent<
                    VoxelPreviewSpatialReference>();
            spatialReference.SetShader(referenceShader);
            VoxelPreviewGameStage gameStage =
                runtime.AddComponent<
                    VoxelPreviewGameStage>();
            gameStage.SetShader(gameStageShader);
            VoxelPreviewController controller =
                runtime.AddComponent<
                    VoxelPreviewController>();

            GameObject cameraObject =
                new GameObject("Voxel Preview Camera");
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
            BindUiDocument(document, panel, tree);

            OrbitCameraControl orbit =
                cameraObject.AddComponent<
                    OrbitCameraControl>();
            orbit.targetCamera = camera;
            orbit.uiDocument = document;

            GameObject lightObject =
                new GameObject("Voxel Preview Light");
            Light light =
                lightObject.AddComponent<Light>();
            gameStage.SetKeyLight(light);

            controller.Configure(
                world,
                orbit,
                document,
                spatialReference,
                gameStage,
                panel,
                tree);

            RenderSettings.ambientMode =
                UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight =
                new Color(0.45f, 0.47f, 0.5f);
            if (!EditorSceneManager.SaveScene(
                    scene,
                    VoxelPreviewPaths.Scene))
            {
                throw new InvalidOperationException(
                    "Failed to save Voxel Preview shell scene.");
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Scene verifiedScene =
                EditorSceneManager.OpenScene(
                    VoxelPreviewPaths.Scene,
                    OpenSceneMode.Single);
            UIDocument verifiedDocument =
                UnityEngine.Object.FindFirstObjectByType<
                    UIDocument>();
            VoxelPreviewController verifiedController =
                UnityEngine.Object.FindFirstObjectByType<
                    VoxelPreviewController>();
            if (!verifiedScene.IsValid() ||
                verifiedDocument == null ||
                verifiedController == null)
            {
                throw new InvalidOperationException(
                    "Saved Voxel Preview scene lost its UIDocument or controller.");
            }

            var serializedController =
                new SerializedObject(verifiedController);
            if (serializedController
                    .FindProperty("_panelSettings")
                    ?.objectReferenceValue == null ||
                serializedController
                    .FindProperty("_visualTreeAsset")
                    ?.objectReferenceValue == null)
            {
                throw new InvalidOperationException(
                    "Saved Voxel Preview controller lost its runtime UI fallback assets.");
            }
        }

        internal static void ConfigurePanelSettings(
            PanelSettings panel)
        {
            if (panel == null)
                throw new ArgumentNullException(nameof(panel));

            bool changed =
                panel.scaleMode !=
                    PanelScaleMode.ScaleWithScreenSize ||
                panel.referenceResolution !=
                    new Vector2Int(600, 600) ||
                panel.screenMatchMode !=
                    PanelScreenMatchMode.Expand;
            if (!changed)
                return;

            panel.scaleMode =
                PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution =
                new Vector2Int(600, 600);
            panel.screenMatchMode =
                PanelScreenMatchMode.Expand;
            EditorUtility.SetDirty(panel);
            AssetDatabase.SaveAssets();
        }

        private static void BindUiDocument(
            UIDocument document,
            PanelSettings panel,
            VisualTreeAsset tree)
        {
            document.panelSettings = panel;
            document.visualTreeAsset = tree;

            var serializedDocument =
                new SerializedObject(document);
            serializedDocument.Update();
            SerializedProperty panelProperty =
                serializedDocument.FindProperty(
                    "m_PanelSettings");
            SerializedProperty treeProperty =
                serializedDocument.FindProperty(
                    "sourceAsset");
            if (panelProperty == null ||
                treeProperty == null)
            {
                throw new InvalidOperationException(
                    "Voxel Preview UIDocument serialized fields are unavailable.");
            }
            panelProperty.objectReferenceValue = panel;
            treeProperty.objectReferenceValue = tree;
            serializedDocument.ApplyModifiedProperties();
            EditorUtility.SetDirty(document);
        }
    }

    public static class VoxelPreviewCommand
    {
        [MenuItem("Voxel Store/Open Preview")]
        public static void Open()
        {
            try
            {
                if (EditorApplication
                    .isPlayingOrWillChangePlaymode)
                {
                    throw new InvalidOperationException(
                        "Exit Play Mode before opening Voxel Preview.");
                }

                PrepareForBatch();
                EditorSceneManager.OpenScene(
                    VoxelPreviewPaths.Scene,
                    OpenSceneMode.Single);
                EditorApplication.isPlaying = true;
                Debug.Log(
                    "Voxel Preview ready; entering Play Mode in Grid mode.");
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                EditorUtility.DisplayDialog(
                    "Voxel Preview Failed",
                    ex.Message,
                    "OK");
                throw;
            }
        }

        public static void PrepareForBatch()
        {
            VoxelPreviewPreparation
                .PrepareCurrent();
            VoxelPreviewSceneAuthoring
                .EnsureShellScene();
        }
    }
}
