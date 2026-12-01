using System;
using System.Collections.Generic;
using System.IO;
using Hero.Camera.Control;
using Hero.Voxel.Render.Runtime.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TextCoreFontAsset = UnityEngine.TextCore.Text.FontAsset;
using UnityEngine.UIElements;
using VoxelStore.Preview.Runtime;
using Debug = UnityEngine.Debug;

namespace VoxelStore.Preview.Editor
{
    internal static class VoxelPreviewSceneAuthoring
    {
        [InitializeOnLoadMethod]
        private static void ScheduleProjectThemeBinding()
        {
            EditorApplication.delayCall +=
                ApplyProjectThemeIfAvailable;
        }

        private static void ApplyProjectThemeIfAvailable()
        {
            PanelSettings panel =
                AssetDatabase.LoadAssetAtPath<PanelSettings>(
                    VoxelPreviewPaths.PanelSettings);
            Font sourceFont =
                AssetDatabase.LoadAssetAtPath<Font>(
                    VoxelPreviewPaths.Font);

            if (panel == null || sourceFont == null)
            {
                Debug.LogWarning(
                    "Voxel Store project typography is incomplete; Tiny5 Duo global theme was not applied.");
                return;
            }

            EnsureGlobalFontAsset(sourceFont);
            AssetDatabase.ImportAsset(
                VoxelPreviewPaths.Theme,
                ImportAssetOptions.ForceSynchronousImport |
                ImportAssetOptions.ForceUpdate);
            ThemeStyleSheet theme =
                AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(
                    VoxelPreviewPaths.Theme);
            if (theme == null || theme.importedWithErrors)
            {
                Debug.LogWarning(
                    "Voxel Store project UI theme is missing or invalid; Tiny5 Duo global theme was not applied.");
                return;
            }

            ConfigurePanelSettings(panel, theme);
        }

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

            Font sourceFont =
                AssetDatabase.LoadAssetAtPath<Font>(
                    VoxelPreviewPaths.Font);
            if (sourceFont == null)
            {
                throw new InvalidOperationException(
                    "Voxel Store global Tiny5 Duo font is missing.");
            }
            EnsureGlobalFontAsset(sourceFont);
            AssetDatabase.ImportAsset(
                VoxelPreviewPaths.Theme,
                ImportAssetOptions.ForceSynchronousImport |
                ImportAssetOptions.ForceUpdate);
            ThemeStyleSheet theme =
                AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(
                    VoxelPreviewPaths.Theme);
            if (theme == null || theme.importedWithErrors)
            {
                throw new InvalidOperationException(
                    "Voxel Store project UI theme is missing or invalid.");
            }

            ConfigurePanelSettings(panel, theme);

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

        internal static TextCoreFontAsset EnsureGlobalFontAsset(
            Font sourceFont)
        {
            if (sourceFont == null)
                throw new ArgumentNullException(nameof(sourceFont));

            TextCoreFontAsset existing =
                AssetDatabase.LoadAssetAtPath<TextCoreFontAsset>(
                    VoxelPreviewPaths.FontAsset);
            if (existing != null &&
                existing.sourceFontFile == sourceFont)
            {
                EnsureFontMaterial(existing);
                AssetDatabase.SaveAssets();
                return existing;
            }

            if (existing != null)
                AssetDatabase.DeleteAsset(VoxelPreviewPaths.FontAsset);

            TextCoreFontAsset fontAsset =
                TextCoreFontAsset.CreateFontAsset(sourceFont);
            if (fontAsset == null)
            {
                throw new InvalidOperationException(
                    "Failed to create Tiny5 Duo TextCore FontAsset.");
            }

            fontAsset.name = "Tiny5Duo-Regular SDF";
            fontAsset.isMultiAtlasTexturesEnabled = true;
            Texture2D atlasTexture = fontAsset.atlasTexture;
            if (atlasTexture != null)
                atlasTexture.name = "Tiny5Duo-Regular SDF Atlas";

            AssetDatabase.CreateAsset(
                fontAsset,
                VoxelPreviewPaths.FontAsset);
            if (atlasTexture != null &&
                !AssetDatabase.Contains(atlasTexture))
            {
                AssetDatabase.AddObjectToAsset(
                    atlasTexture,
                    fontAsset);
            }

            EnsureFontMaterial(fontAsset);
            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(
                VoxelPreviewPaths.FontAsset,
                ImportAssetOptions.ForceSynchronousImport);

            TextCoreFontAsset persisted =
                AssetDatabase.LoadAssetAtPath<TextCoreFontAsset>(
                    VoxelPreviewPaths.FontAsset);
            if (persisted == null)
            {
                throw new InvalidOperationException(
                    "Tiny5 Duo TextCore FontAsset could not be persisted.");
            }
            return persisted;
        }

        private static void EnsureFontMaterial(
            TextCoreFontAsset fontAsset)
        {
            if (fontAsset == null)
                throw new ArgumentNullException(nameof(fontAsset));

            Texture2D atlasTexture = fontAsset.atlasTexture;
            if (atlasTexture == null)
            {
                throw new InvalidOperationException(
                    "Tiny5 Duo TextCore FontAsset has no atlas texture.");
            }

            Material material = fontAsset.material;
            if (material == null)
            {
                Shader shader =
                    Shader.Find("Hidden/TextCore/Distance Field SSD");
                if (shader == null)
                {
                    throw new InvalidOperationException(
                        "Hidden/TextCore/Distance Field SSD shader is unavailable.");
                }

                material = new Material(shader)
                {
                    name = "Tiny5Duo-Regular SDF Atlas Material"
                };
                fontAsset.material = material;
                AssetDatabase.AddObjectToAsset(
                    material,
                    fontAsset);
            }

            material.SetTexture(
                Shader.PropertyToID("_MainTex"),
                atlasTexture);
            material.SetFloat(
                Shader.PropertyToID("_TextureWidth"),
                fontAsset.atlasWidth);
            material.SetFloat(
                Shader.PropertyToID("_TextureHeight"),
                fontAsset.atlasHeight);
            material.SetFloat(
                Shader.PropertyToID("_GradientScale"),
                fontAsset.atlasPadding + 1);
            material.SetFloat(
                Shader.PropertyToID("_WeightNormal"),
                0f);
            material.SetFloat(
                Shader.PropertyToID("_WeightBold"),
                0.75f);

            EditorUtility.SetDirty(material);
            EditorUtility.SetDirty(fontAsset);
        }

        internal static void ConfigurePanelSettings(
            PanelSettings panel,
            ThemeStyleSheet theme)
        {
            if (panel == null)
                throw new ArgumentNullException(nameof(panel));
            if (theme == null)
                throw new ArgumentNullException(nameof(theme));

            bool changed =
                panel.themeStyleSheet != theme ||
                panel.scaleMode !=
                    PanelScaleMode.ScaleWithScreenSize ||
                panel.referenceResolution !=
                    new Vector2Int(600, 600) ||
                panel.screenMatchMode !=
                    PanelScreenMatchMode.Expand;
            if (!changed)
                return;

            panel.themeStyleSheet = theme;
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
            OpenPrepared(
                PrepareForBatch,
                "Voxel Preview ready; entering Play Mode in Grid mode.");
        }

        public static void OpenCandidates(
            IEnumerable<string> candidateIds)
        {
            if (candidateIds == null)
                throw new ArgumentNullException(nameof(candidateIds));

            OpenPrepared(
                () => PrepareCandidatesForBatch(candidateIds),
                "Voxel Preview candidate review ready; entering Play Mode in Grid mode.");
        }

        private static void OpenPrepared(
            Action prepare,
            string readyMessage)
        {
            try
            {
                if (EditorApplication
                    .isPlayingOrWillChangePlaymode)
                {
                    throw new InvalidOperationException(
                        "Exit Play Mode before opening Voxel Preview.");
                }

                prepare();
                EditorSceneManager.OpenScene(
                    VoxelPreviewPaths.Scene,
                    OpenSceneMode.Single);
                EditorApplication.isPlaying = true;
                Debug.Log(readyMessage);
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

        internal static void PrepareCandidatesForBatch(
            IEnumerable<string> candidateIds)
        {
            VoxelPreviewPreparation
                .PrepareCandidates(candidateIds);
            VoxelPreviewSceneAuthoring
                .EnsureShellScene();
        }
    }
}
