using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Hero.Build.Editor;
using Hero.Consumer.Editor;
using Hero.Voxel.Render.Runtime.Unity;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using VoxelStore.Preview.Runtime;

namespace VoxelStore.Preview.Editor.Tests
{
    public sealed class RuntimeModelReviewerEditorTests
    {
        private RuntimeModelReviewerCatalog _catalog;
        private PreviewPlanContract _plan;

        [OneTimeSetUp]
        public void PrepareReviewer()
        {
            _catalog =
                RuntimeModelReviewerPreparation.PrepareCurrent();
            RuntimeModelReviewerSceneAuthoring
                .EnsureShellScene();
            _plan = PreviewPlanClient.Load();
        }

        [Test]
        public void CatalogMatchesCurrentPlanOrderAndClipContracts()
        {
            Assert.AreEqual(_plan.Units.Length, _catalog.Count);
            for (int i = 0; i < _plan.Units.Length; i++)
            {
                PreviewUnitContract planned = _plan.Units[i];
                RuntimeReviewerModel model =
                    _catalog.GetModel(i);
                Assert.AreEqual(planned.Id, model.Id);
                CollectionAssert.AreEqual(
                    planned.RequiredPoses
                        .Select(x => x.Name)
                        .ToArray(),
                    model.Poses
                        .Select(x => x.Name)
                        .ToArray());
                CollectionAssert.AreEqual(
                    planned.RequiredPoses
                        .Select(x => x.Loop)
                        .ToArray(),
                    model.Poses
                        .Select(x => x.Loop)
                        .ToArray());
            }
        }

        [Test]
        public void CatalogUsesSameDeterministicAvatarEquipmentPairingAsGrid()
        {
            RuntimeReviewerModel[] avatars =
                _catalog.Models
                    .Where(x =>
                        x.Kind ==
                        RuntimeReviewerModelKind.Avatar)
                    .ToArray();
            int equipmentCount =
                _catalog.Models.Count(x =>
                    x.Kind ==
                    RuntimeReviewerModelKind.Equipment);
            Assert.That(avatars.Length, Is.GreaterThan(0));
            for (int i = 0; i < avatars.Length; i++)
            {
                Assert.AreEqual(
                    Math.Min(2, equipmentCount),
                    avatars[i].MountedEquipment.Length);
                if (equipmentCount > 0)
                {
                    Assert.AreEqual(
                        "Equip.Hand.Right.0",
                        avatars[i].MountedEquipment[0]
                            .ParentSocket);
                }
            }
        }

        [Test]
        public void RebuildCatalogReplacesStaleDerivedPlanState()
        {
            List<BakedPreviewUnit> full =
                BakedFromCatalog(_plan, _catalog);
            string originalFingerprint =
                _catalog.PlanFingerprint;
            var subset = new PreviewPlanContract
            {
                Units = new[]
                {
                    _plan.Units[0]
                }
            };

            try
            {
                RuntimeModelReviewerCatalog one =
                    RuntimeModelReviewerPreparation
                        .RebuildCatalog(
                            subset,
                            new[] { full[0] });
                Assert.AreEqual(1, one.Count);
                Assert.AreNotEqual(
                    originalFingerprint,
                    one.PlanFingerprint);
                Assert.AreEqual(
                    subset.Units[0].Id,
                    one.GetModel(0).Id);
            }
            finally
            {
                _catalog =
                    RuntimeModelReviewerPreparation
                        .RebuildCatalog(
                            _plan,
                            full);
            }
        }

        [Test]
        public void RuntimeSessionReplacesAvatarAndIsolatedEquipmentCleanly()
        {
            RuntimeReviewerModel avatar =
                _catalog.Models.First(x =>
                    x.Kind ==
                    RuntimeReviewerModelKind.Avatar);
            RuntimeReviewerModel equipment =
                _catalog.Models.First(x =>
                    x.Kind ==
                    RuntimeReviewerModelKind.Equipment);

            var root =
                new GameObject("runtime-reviewer-session-test");
            VoxelRenderWorld world =
                root.AddComponent<VoxelRenderWorld>();
            var session =
                new RuntimeModelReviewerSession(world);
            try
            {
                session.Load(
                    avatar,
                    RuntimeReviewerContext.Mounted);
                session.SelectPose(avatar.Poses[0]);
                Assert.That(
                    session.BindingCount,
                    Is.EqualTo(
                        avatar.MountedEquipment.Length));
                Assert.That(
                    session.RenderInstanceCount,
                    Is.EqualTo(
                        1 +
                        avatar.MountedEquipment.Length));
                Assert.AreEqual(
                    avatar.Poses[0].Name,
                    session.ActiveTrack.SelectedClip.Clip.Name);
                AssertFinite(session.GetWorldBounds());

                session.Load(
                    equipment,
                    RuntimeReviewerContext.Isolated);
                session.SelectPose(equipment.Poses[0]);
                Assert.AreEqual(0, session.BindingCount);
                Assert.AreEqual(1, session.RenderInstanceCount);
                Assert.AreEqual(1, world.InstanceCount);
                Assert.AreEqual(
                    equipment.Poses[0].Name,
                    session.ActiveTrack.SelectedClip.Clip.Name);
                AssertFinite(session.GetWorldBounds());
            }
            finally
            {
                session.Dispose();
                Assert.AreEqual(0, world.InstanceCount);
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void MotionEnvelopeRestoresPlaybackPhaseAndSubjectTransform()
        {
            RuntimeReviewerModel avatar =
                _catalog.Models.First(x =>
                    x.Kind ==
                    RuntimeReviewerModelKind.Avatar);
            var root =
                new GameObject("runtime-reviewer-envelope-test");
            VoxelRenderWorld world =
                root.AddComponent<VoxelRenderWorld>();
            var session =
                new RuntimeModelReviewerSession(world);
            try
            {
                session.Load(
                    avatar,
                    RuntimeReviewerContext.Mounted);
                session.SelectPose(avatar.Poses[0]);
                session.Advance(0.13f);
                float phase =
                    session.ActiveTrack.NormalizedPhase;
                Matrix4x4 worldMatrix =
                    session.SubjectWorldMatrix;

                Bounds envelope =
                    session.ComputeMotionEnvelope();

                AssertFinite(envelope);
                Assert.That(
                    session.ActiveTrack.NormalizedPhase,
                    Is.EqualTo(phase).Within(0.0001f));
                AssertMatrixEqual(
                    worldMatrix,
                    session.SubjectWorldMatrix);
            }
            finally
            {
                session.Dispose();
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void ReviewerUxmlContainsAllRequiredRuntimeControls()
        {
            VisualTreeAsset tree =
                AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
                    RuntimeModelReviewerPaths.Ui);
            Assert.That(tree, Is.Not.Null);
            TemplateContainer root = tree.CloneTree();
            VisualElement deck =
                root.Q<VisualElement>(
                    "bottom-interaction-deck");
            Assert.That(deck, Is.Not.Null);
            string[] buttons =
            {
                "previous-model",
                "next-model",
                "previous-pose",
                "next-pose",
                "projection",
                "fit",
                "context"
            };
            foreach (string name in buttons)
            {
                Button button =
                    root.Q<Button>(name);
                Assert.That(
                    button,
                    Is.Not.Null,
                    name);
                AssertInside(
                    button,
                    deck,
                    name);
            }
            Assert.That(
                deck.Q<Toggle>("autoplay-poses"),
                Is.Not.Null);
            Assert.That(
                deck.Q<Toggle>("auto-next-model"),
                Is.Not.Null);
            Assert.That(
                deck.Q<Toggle>("reference"),
                Is.Not.Null);
            Assert.That(
                deck.Q<Label>(
                    "model-navigation-current"),
                Is.Not.Null);
            Assert.That(
                deck.Q<Label>("pose-name"),
                Is.Not.Null);
            Assert.That(
                root.Q<Label>("model-size"),
                Is.Not.Null);
            Assert.That(
                root.Q<Label>("model-vpu"),
                Is.Not.Null);
            Assert.That(
                root.Q<Label>("model-facing"),
                Is.Not.Null);
            Assert.That(
                root.Q<VisualElement>("reference-overlay"),
                Is.Not.Null);
            Assert.That(
                root.Q<VisualElement>("orientation-compass"),
                Is.Not.Null);
            Assert.That(
                root.Q<VisualElement>("ruler-labels"),
                Is.Not.Null);
            Assert.That(
                root.Q<VisualElement>(
                    "viewport-status")
                    .pickingMode,
                Is.EqualTo(PickingMode.Ignore));
            Assert.That(
                root.Query<Button>()
                    .ToList()
                    .Count,
                Is.EqualTo(
                    deck.Query<Button>()
                        .ToList()
                        .Count),
                "Every explicit button must live inside the bottom interaction deck.");
            Assert.That(
                root.Query<Toggle>()
                    .ToList()
                    .Count,
                Is.EqualTo(
                    deck.Query<Toggle>()
                        .ToList()
                        .Count),
                "Every explicit toggle must live inside the bottom interaction deck.");
        }

        [Test]
        public void ReviewerUsesSingleResponsiveInteractionTree()
        {
            VisualTreeAsset tree =
                AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
                    RuntimeModelReviewerPaths.Ui);
            Assert.That(tree, Is.Not.Null);

            TemplateContainer root = tree.CloneTree();
            List<VisualElement> decks =
                root.Query<VisualElement>(
                        "bottom-interaction-deck")
                    .ToList();
            List<VisualElement> statuses =
                root.Query<VisualElement>(
                        "viewport-status")
                    .ToList();

            Assert.AreEqual(1, decks.Count);
            Assert.AreEqual(1, statuses.Count);
            AssertInside(
                root.Q<Button>("previous-model"),
                decks[0],
                "previous-model");
            Assert.IsFalse(
                IsInside(
                    statuses[0],
                    decks[0]),
                "Viewport status must remain outside the bottom interaction deck.");
        }

        [Test]
        public void ReviewerUssConstrainsInteractionDeckWidth()
        {
            string uss = File.ReadAllText(
                "Assets/Preview/Runtime/UI/RuntimeModelReviewer.uss");

            StringAssert.Contains(
                ".bottom-interaction-deck",
                uss);
            StringAssert.Contains(
                "max-width: 760px;",
                uss);
        }

        [Test]
        public void ReviewerOpenCommandDoesNotBuildAndroid()
        {
            string source = File.ReadAllText(
                "Assets/Preview/Editor/RuntimeModelReviewerCommand.cs");

            StringAssert.DoesNotContain(
                "CreateAndroidRequest",
                source);
            StringAssert.DoesNotContain(
                "GameBuildRunner.Build",
                source);
            StringAssert.DoesNotContain(
                "BuildPipeline.BuildPlayer",
                source);
        }

        [Test]
        public void ReviewerPanelSettingsUseScreenRelativeScaling()
        {
            PanelSettings panel =
                AssetDatabase.LoadAssetAtPath<PanelSettings>(
                    RuntimeModelReviewerPaths.PanelSettings);

            Assert.That(panel, Is.Not.Null);
            Assert.AreEqual(
                PanelScaleMode.ScaleWithScreenSize,
                panel.scaleMode);
            Assert.AreEqual(
                new Vector2Int(800, 800),
                panel.referenceResolution);
            Assert.AreEqual(
                PanelScreenMatchMode.Expand,
                panel.screenMatchMode);
        }

        [Test]
        public void ReviewerSceneAuthoringRepairsPanelScalingDrift()
        {
            PanelSettings panel =
                AssetDatabase.LoadAssetAtPath<PanelSettings>(
                    RuntimeModelReviewerPaths.PanelSettings);
            Assert.That(panel, Is.Not.Null);

            panel.scaleMode =
                PanelScaleMode.ConstantPhysicalSize;
            panel.referenceResolution =
                new Vector2Int(1200, 800);
            panel.screenMatchMode =
                PanelScreenMatchMode.MatchWidthOrHeight;
            EditorUtility.SetDirty(panel);
            AssetDatabase.SaveAssets();

            RuntimeModelReviewerSceneAuthoring
                .EnsureShellScene();

            panel =
                AssetDatabase.LoadAssetAtPath<PanelSettings>(
                    RuntimeModelReviewerPaths.PanelSettings);
            Assert.AreEqual(
                PanelScaleMode.ScaleWithScreenSize,
                panel.scaleMode);
            Assert.AreEqual(
                new Vector2Int(800, 800),
                panel.referenceResolution);
            Assert.AreEqual(
                PanelScreenMatchMode.Expand,
                panel.screenMatchMode);
        }

        [Test]
        public void ReviewerSceneBindsRuntimePanelSettingsAndVisualTree()
        {
            EditorSceneManager.OpenScene(
                RuntimeModelReviewerPaths.Scene,
                OpenSceneMode.Single);
            UIDocument document =
                UnityEngine.Object.FindFirstObjectByType<UIDocument>();
            RuntimeModelReviewerController controller =
                UnityEngine.Object.FindFirstObjectByType<
                    RuntimeModelReviewerController>();

            Assert.That(document, Is.Not.Null);
            Assert.That(controller, Is.Not.Null);

            var serialized =
                new SerializedObject(controller);
            Assert.That(
                serialized
                    .FindProperty("_panelSettings")
                    ?.objectReferenceValue,
                Is.Not.Null,
                "Reviewer controller must serialize PanelSettings fallback for runtime UI binding.");
            Assert.That(
                serialized
                    .FindProperty("_visualTreeAsset")
                    ?.objectReferenceValue,
                Is.Not.Null,
                "Reviewer controller must serialize UXML fallback for runtime UI binding.");
        }

        [Test]
        public void ReviewerSceneBindsSpatialReferenceAndShader()
        {
            EditorSceneManager.OpenScene(
                RuntimeModelReviewerPaths.Scene,
                OpenSceneMode.Single);
            RuntimeReviewerSpatialReference reference =
                UnityEngine.Object.FindFirstObjectByType<
                    RuntimeReviewerSpatialReference>();

            Assert.That(reference, Is.Not.Null);
            var serialized =
                new SerializedObject(reference);
            SerializedProperty shader =
                serialized.FindProperty("_referenceShader");
            Assert.That(shader, Is.Not.Null);
            Assert.That(
                shader.objectReferenceValue,
                Is.Not.Null,
                "Reviewer spatial reference must serialize its runtime shader.");
            Assert.AreEqual(
                "VoxelStore/ReviewerSpatialReference",
                ((Shader)shader.objectReferenceValue).name);
        }

        [Test]
        public void ReviewerSceneBindsGameStageAndHardShadowLight()
        {
            EditorSceneManager.OpenScene(
                RuntimeModelReviewerPaths.Scene,
                OpenSceneMode.Single);
            RuntimeReviewerGameStage stage =
                UnityEngine.Object.FindFirstObjectByType<
                    RuntimeReviewerGameStage>();

            Assert.That(stage, Is.Not.Null);
            var serialized =
                new SerializedObject(stage);
            SerializedProperty shader =
                serialized.FindProperty(
                    "_groundShader");
            SerializedProperty light =
                serialized.FindProperty(
                    "_keyLight");
            Assert.That(
                shader?.objectReferenceValue,
                Is.Not.Null);
            Assert.AreEqual(
                "VoxelStore/ReviewerGameStage",
                ((Shader)shader.objectReferenceValue)
                    .name);
            Assert.That(
                light?.objectReferenceValue,
                Is.Not.Null);
            var keyLight =
                (Light)light.objectReferenceValue;
            Assert.AreEqual(
                LightType.Directional,
                keyLight.type);
            Assert.AreEqual(
                LightShadows.Hard,
                keyLight.shadows);
            Assert.That(
                keyLight.intensity,
                Is.EqualTo(
                    RuntimeReviewerGameStage
                        .KeyLightIntensity)
                    .Within(0.0001f));
        }

        [Test]
        public void ReviewerSceneContainsNoSerializedModelContent()
        {
            string scene = File.ReadAllText(
                RuntimeModelReviewerPaths.Scene);
            StringAssert.Contains(
                "Voxel Store Model Reviewer",
                scene);
            StringAssert.Contains(
                "Reviewer Camera",
                scene);
            StringAssert.DoesNotContain(
                "RuntimeModelReviewerCatalog.asset",
                scene);
            StringAssert.DoesNotContain(
                "__VoxelStorePreview/Baked",
                scene);
        }

        [Test]
        public void AndroidBuildUsesCanonicalHeroBuildRequest()
        {
            PlayerBuildRequest request =
                RuntimeModelReviewerBuild.CreateAndroidRequest();

            Assert.AreEqual(BuildTarget.Android, request.Target);
            Assert.AreEqual(
                GameBuildMode.Development,
                request.Mode);
            Assert.AreEqual(
                GameApplicationProfile.Production,
                request.ApplicationProfile);
            Assert.AreEqual(
                PlayerReleaseStage.Working,
                request.ReleaseStage);
            Assert.AreEqual(
                PlayerStartupStrategy.Direct,
                request.StartupStrategy);
            Assert.AreEqual(
                PlayerArtifactKind.AndroidApk,
                request.ArtifactKind);
            Assert.AreEqual(
                "VoxelStoreModelReviewer",
                request.Overrides.ProductName);
            Assert.AreEqual(
                "com.herostudio.voxelstore.preview",
                request.Overrides.ApplicationId);
            CollectionAssert.AreEqual(
                new[] { RuntimeModelReviewerPaths.Scene },
                GameBuildRunner.GetBuildScenes(
                    request.ApplicationProfile));
        }

        [Test]
        public void HeroBuildConsumerArchitectureAcceptsPreviewProject()
        {
            ConsumerArchitectureGraph graph =
                ConsumerArchitectureValidator.ValidateCanonical();

            Assert.AreEqual(
                "Assets/_Game",
                graph.GameRootAssetPath);
            CollectionAssert.AreEquivalent(
                new[]
                {
                    "VoxelStorePreview.Runtime.Neutral",
                    "VoxelStorePreview.Runtime.Unity"
                },
                graph.ProductionAssemblies
                    .Select(assembly => assembly.Name)
                    .ToArray());
        }

        [Test]
        public void AndroidBuildEntryDoesNotBypassHeroBuild()
        {
            string source = File.ReadAllText(
                "Assets/Preview/Editor/RuntimeModelReviewerBuild.cs");
            StringAssert.Contains(
                "GameBuildRunner.Build",
                source);
            StringAssert.DoesNotContain(
                "BuildPipeline.BuildPlayer",
                source);
            StringAssert.DoesNotContain(
                "SaveFilePanel",
                source);
        }

        [Test]
        public void HybridClrIsDisabledForPreviewProject()
        {
            string settings = File.ReadAllText(
                "ProjectSettings/HybridCLRSettings.asset");
            StringAssert.Contains(
                "enable: 0",
                settings);
        }

        private static List<BakedPreviewUnit> BakedFromCatalog(
            PreviewPlanContract plan,
            RuntimeModelReviewerCatalog catalog)
        {
            var models = catalog.Models.ToDictionary(
                x => x.Id,
                StringComparer.Ordinal);
            return plan.Units
                .Select(unit =>
                {
                    RuntimeReviewerModel model =
                        models[unit.Id];
                    return new BakedPreviewUnit
                    {
                        Unit = unit,
                        Assembly = model.Assembly,
                        Animation = model.Animation
                    };
                })
                .ToList();
        }

        private static void AssertFinite(Bounds bounds)
        {
            Assert.IsTrue(float.IsFinite(bounds.center.x));
            Assert.IsTrue(float.IsFinite(bounds.center.y));
            Assert.IsTrue(float.IsFinite(bounds.center.z));
            Assert.IsTrue(float.IsFinite(bounds.size.x));
            Assert.IsTrue(float.IsFinite(bounds.size.y));
            Assert.IsTrue(float.IsFinite(bounds.size.z));
        }

        private static bool IsInside(
            VisualElement element,
            VisualElement ancestor)
        {
            VisualElement current = element;
            while (current != null &&
                   current != ancestor)
            {
                current = current.parent;
            }
            return current == ancestor;
        }

        private static void AssertInside(
            VisualElement element,
            VisualElement ancestor,
            string name)
        {
            VisualElement current = element;
            while (current != null &&
                   current != ancestor)
            {
                current = current.parent;
            }
            Assert.AreSame(
                ancestor,
                current,
                name +
                " must be inside the bottom interaction deck.");
        }

        private static void AssertMatrixEqual(
            Matrix4x4 expected,
            Matrix4x4 actual)
        {
            for (int row = 0; row < 4; row++)
            for (int column = 0; column < 4; column++)
            {
                Assert.That(
                    actual[row, column],
                    Is.EqualTo(
                        expected[row, column])
                        .Within(0.0001f));
            }
        }
    }
}
