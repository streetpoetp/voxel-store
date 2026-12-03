using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Hero.Camera.Control;
using Hero.Voxel.Actor.Runtime.Unity;
using Hero.Voxel.Render.Runtime.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using VoxelStore.Preview.Runtime;

namespace VoxelStore.Preview.Editor
{
    internal readonly struct ShadowProofEvidence
    {
        internal ShadowProofEvidence(
            int groundSampleCount,
            int darkenedSampleCount,
            float meanDarkening,
            float maximumDarkening)
        {
            GroundSampleCount = groundSampleCount;
            DarkenedSampleCount = darkenedSampleCount;
            MeanDarkening = meanDarkening;
            MaximumDarkening = maximumDarkening;
        }

        internal int GroundSampleCount { get; }
        internal int DarkenedSampleCount { get; }
        internal float MeanDarkening { get; }
        internal float MaximumDarkening { get; }
    }

    [InitializeOnLoad]
    public static class VoxelPreviewFocusProofRunner
    {
        private const string RunKey =
            "VoxelStore.Preview.FocusProof.Run";
        private const string StartedKey =
            "VoxelStore.Preview.FocusProof.Started";
        private const string ReadyFrameKey =
            "VoxelStore.Preview.FocusProof.ReadyFrame";
        private const string ResultKey =
            "VoxelStore.Preview.FocusProof.Result";
        private const string ErrorKey =
            "VoxelStore.Preview.FocusProof.Error";

        static VoxelPreviewFocusProofRunner()
        {
            EditorApplication.update -= Poll;
            EditorApplication.update += Poll;
        }

        public static void RunFromCommandLine()
        {
            try
            {
                if (EditorApplication.isPlaying)
                {
                    throw new InvalidOperationException(
                        "Model reviewer proof must start outside Play Mode.");
                }

                VoxelPreviewCommand.PrepareForBatch();
                EditorSceneManager.OpenScene(
                    VoxelPreviewPaths.Scene,
                    OpenSceneMode.Single);

                SessionState.SetBool(RunKey, true);
                SessionState.SetBool(StartedKey, false);
                SessionState.SetInt(ReadyFrameKey, -1);
                SessionState.SetString(ResultKey, string.Empty);
                SessionState.SetString(ErrorKey, string.Empty);
                EditorApplication.isPlaying = true;
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                ClearState();
                EditorApplication.Exit(1);
            }
        }

        private static void Poll()
        {
            if (!SessionState.GetBool(RunKey, false))
                return;

            if (EditorApplication.isPlaying)
            {
                if (!SessionState.GetBool(StartedKey, false))
                {
                    int readyFrame =
                        SessionState.GetInt(ReadyFrameKey, -1);
                    if (readyFrame < 0)
                    {
                        SessionState.SetInt(
                            ReadyFrameKey,
                            Time.frameCount + 2);
                        return;
                    }
                    if (Time.frameCount < readyFrame)
                        return;
                    SessionState.SetBool(StartedKey, true);
                    EditorApplication.delayCall +=
                        RunProofInPlayMode;
                }
                return;
            }

            string result =
                SessionState.GetString(ResultKey, string.Empty);
            if (string.IsNullOrWhiteSpace(result))
                return;

            string error =
                SessionState.GetString(ErrorKey, string.Empty);
            ClearState();

            bool success = string.Equals(
                result,
                "success",
                StringComparison.Ordinal);
            if (!success &&
                !string.IsNullOrWhiteSpace(error))
            {
                Debug.LogError(error);
            }

            EditorApplication.Exit(success ? 0 : 1);
        }

        private static void RunProofInPlayMode()
        {
            try
            {
                VoxelPreviewController controller =
                    UnityEngine.Object.FindFirstObjectByType<
                        VoxelPreviewController>();
                VoxelRenderWorld world =
                    UnityEngine.Object.FindFirstObjectByType<
                        VoxelRenderWorld>();
                UIDocument document =
                    UnityEngine.Object.FindFirstObjectByType<
                        UIDocument>();

                if (controller == null ||
                    world == null ||
                    document == null)
                {
                    throw new InvalidOperationException(
                        "Voxel Preview Focus shell did not create its runtime components.");
                }

                controller.InitializeIfNeeded();
                if (controller.Mode ==
                    VoxelPreviewMode.Grid)
                {
                    controller.EnterFocus();
                }
                if (controller.Mode !=
                    VoxelPreviewMode.Focus)
                {
                    throw new InvalidOperationException(
                        "Unified Voxel Preview did not enter Focus mode.");
                }
                ValidateUi(controller, document);
                ValidateResponsiveSteadyState(controller);
                ValidateResponsivePolicyCoverage(controller, document);
                ValidateLongSelectorInventory(controller, document);
                ValidateRootOnlySocketMonitoring(controller, document);
                ValidateSpatialReference(controller, document);
                ValidateGameStage(controller);
                world.SubmitNow();
                if (world.SubmittedPartCount <= 0)
                {
                    throw new InvalidOperationException(
                        "Voxel Preview Focus submitted no voxel parts.");
                }
                if (!controller.IsInitialized ||
                    string.IsNullOrWhiteSpace(
                        controller.CurrentModelId) ||
                    string.IsNullOrWhiteSpace(
                        controller.CurrentPoseName))
                {
                    throw new InvalidOperationException(
                        "Voxel Preview Focus did not realize the prepared current subject.");
                }

                Matrix4x4 stationary =
                    controller.Session.SubjectWorldMatrix;
                bool autoplay = controller.AutoplayPoses;
                bool autoNext = controller.AutoNextModel;
                float yaw = controller.CameraControl.Yaw;
                float pitch = controller.CameraControl.Pitch;
                controller.CameraControl.SetOrbit(
                    yaw + 17f,
                    pitch + 4f);
                RequireMatrix(
                    stationary,
                    controller.Session.SubjectWorldMatrix,
                    "Hero Camera orbit moved the reviewed subject.");
                if (controller.AutoplayPoses != autoplay ||
                    controller.AutoNextModel != autoNext)
                {
                    throw new InvalidOperationException(
                        "Manual Hero Camera interaction changed autoplay state.");
                }

                ValidateProjectionSwitch(controller);
                ValidatePosePreservesCamera(controller, document);
                ValidateSocketContentPreservesCamera(controller, document);
                ValidateRepeatedChildAssignments(controller);
                ValidateModelChangeFits(controller, document);
                ValidateFitAndKeyboard(controller, document);
                ValidateReferenceToggleAndFit(controller);
                ValidateAutoplay(controller);

                world.SubmitNow();
                if (world.SubmittedPartCount <= 0 ||
                    world.InstanceCount <= 0)
                {
                    throw new InvalidOperationException(
                        "Voxel Preview Focus lost render submission after interaction.");
                }

                var driverObject =
                    new GameObject(
                        "[Voxel Preview Shadow Proof]");
                driverObject.hideFlags =
                    HideFlags.HideAndDontSave;
                VoxelPreviewShadowProofDriver driver =
                    driverObject.AddComponent<
                        VoxelPreviewShadowProofDriver>();
                driver.Begin(
                    controller,
                    (evidence, error) =>
                        CompleteProof(
                            controller,
                            world,
                            evidence,
                            error));
            }
            catch (Exception exception)
            {
                CompleteProof(
                    null,
                    null,
                    default,
                    exception);
            }
        }

        private static void CompleteProof(
            VoxelPreviewController controller,
            VoxelRenderWorld world,
            ShadowProofEvidence evidence,
            Exception failure)
        {
            try
            {
                if (failure != null)
                {
                    Debug.LogException(failure);
                    SessionState.SetString(
                        ResultKey,
                        "failure");
                    SessionState.SetString(
                        ErrorKey,
                        failure.ToString());
                    return;
                }

                if (controller == null ||
                    world == null)
                {
                    throw new InvalidOperationException(
                        "Voxel Preview Focus proof completion lost runtime state.");
                }

                WriteReport(
                    controller,
                    world,
                    evidence);
                SessionState.SetString(
                    ResultKey,
                    "success");
                Debug.Log(
                    "VOXEL_PREVIEW_FOCUS_PROOF_PASS");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                SessionState.SetString(
                    ResultKey,
                    "failure");
                SessionState.SetString(
                    ErrorKey,
                    exception.ToString());
            }
            finally
            {
                Time.timeScale = 1f;
                EditorApplication.isPlaying = false;
            }
        }

        private static void ValidateUi(
            VoxelPreviewController controller,
            UIDocument document)
        {
            if (document.panelSettings == null)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus UIDocument has no PanelSettings and cannot render.");
            }

            VisualElement root = document.rootVisualElement;
            if (root.panel == null)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus UI tree is not attached to a runtime panel.");
            }

            VisualElement deck =
                root.Q<VisualElement>("bottom-interaction-deck");
            VisualElement viewportStatus =
                root.Q<VisualElement>("viewport-status");
            VisualElement focusControls =
                deck?.Q<VisualElement>("focus-controls");
            VisualElement selectionRows =
                deck?.Q<VisualElement>("focus-selection-rows");
            VisualElement tools =
                deck?.Q<VisualElement>("tool-strip");
            VisualElement beaconOverlay =
                root.Q<VisualElement>("socket-beacon-overlay");
            if (deck == null ||
                viewportStatus == null ||
                viewportStatus.pickingMode != PickingMode.Ignore ||
                focusControls == null ||
                selectionRows == null ||
                tools == null ||
                selectionRows.parent != focusControls ||
                tools.parent != focusControls ||
                beaconOverlay == null ||
                beaconOverlay.pickingMode != PickingMode.Ignore)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus selection-row deck, passive status, or socket overlay is missing.");
            }

            float availableTopWidth =
                root.resolvedStyle.width -
                root.resolvedStyle.paddingLeft -
                root.resolvedStyle.paddingRight;
            if (!float.IsFinite(availableTopWidth) ||
                Mathf.Abs(
                    viewportStatus.resolvedStyle.width -
                    availableTopWidth) > 1f ||
                Mathf.Abs(viewportStatus.resolvedStyle.height - 44f) > 0.5f)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus top bar does not fill safe-area content width at fixed height. " +
                    $"root={root.resolvedStyle.width:0.###} " +
                    $"padding=({root.resolvedStyle.paddingLeft:0.###},{root.resolvedStyle.paddingRight:0.###}) " +
                    $"available={availableTopWidth:0.###} " +
                    $"status={viewportStatus.resolvedStyle.width:0.###}x{viewportStatus.resolvedStyle.height:0.###}.");
            }

            string[] buttons =
            {
                "model-auto",
                "root-pose-auto",
                "socket-auto",
                "content-auto",
                "child-pose-auto",
                "projection",
                "reference",
                "fit",
                "grid"
            };
            for (int i = 0; i < buttons.Length; i++)
            {
                Button button = root.Q<Button>(buttons[i]);
                if (button == null || !IsInside(button, deck))
                {
                    throw new InvalidOperationException(
                        "Voxel Preview Focus action is missing or escaped the bottom deck: " +
                        buttons[i]);
                }
            }

            string[] removedArrows =
            {
                "previous-model",
                "next-model",
                "previous-socket",
                "next-socket",
                "previous-content",
                "next-content",
                "previous-pose",
                "next-pose"
            };
            for (int i = 0; i < removedArrows.Length; i++)
            {
                if (root.Q<Button>(removedArrows[i]) != null)
                {
                    throw new InvalidOperationException(
                        "Voxel Preview Focus still contains obsolete arrow transport: " +
                        removedArrows[i]);
                }
            }

            if (root.Query<Toggle>().ToList().Count != 0 ||
                root.Query<DropdownField>().ToList().Count != 0)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus must use flat choice tables, not detached toggles or comboboxes.");
            }

            VisualElement modelStrip =
                selectionRows.Q<VisualElement>("model-strip");
            VisualElement rootPoseStrip =
                selectionRows.Q<VisualElement>("root-pose-strip");
            VisualElement socketStrip =
                selectionRows.Q<VisualElement>("socket-strip");
            VisualElement contentStrip =
                selectionRows.Q<VisualElement>("content-strip");
            VisualElement childPoseStrip =
                selectionRows.Q<VisualElement>("child-pose-strip");
            if (modelStrip == null ||
                rootPoseStrip == null ||
                socketStrip == null ||
                contentStrip == null ||
                childPoseStrip == null ||
                !modelStrip.ClassListContains("visual-choice-strip") ||
                !contentStrip.ClassListContains("visual-choice-strip") ||
                !rootPoseStrip.ClassListContains("text-choice-strip") ||
                !socketStrip.ClassListContains("text-choice-strip") ||
                !childPoseStrip.ClassListContains("text-choice-strip"))
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus did not realize the universal five-row choice grammar.");
            }

            if (root.Q<Label>("model-name") == null ||
                root.Q<Label>("model-size") == null ||
                root.Q<Label>("model-vpu") == null ||
                root.Q<Label>("model-tris") == null ||
                root.Q<Label>("mode-name") != null ||
                root.Q<Label>("model-facing") != null ||
                root.Q<Label>("model-position") != null ||
                root.Q<VisualElement>("orientation-compass") == null ||
                deck.Q<VisualElement>("tool-strip") == null)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus is missing passive status or tool state.");
            }

            VisualElement viewportIdentity =
                root.Q<VisualElement>("viewport-identity");
            if (viewportIdentity == null ||
                viewportIdentity.resolvedStyle.display != DisplayStyle.Flex)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus top bar does not expose the current model identity.");
            }

            VisualElement rootPoseRow =
                deck.Q<VisualElement>("root-pose-row");
            VisualElement socketRow =
                deck.Q<VisualElement>("socket-row");
            VisualElement contentRow =
                deck.Q<VisualElement>("content-row");
            VisualElement childPoseRow =
                deck.Q<VisualElement>("child-pose-row");

            bool expectRootPose =
                VoxelPreviewController.IsPoseRowApplicable(
                    false,
                    controller.Session.Model);
            bool expectSocket =
                VoxelPreviewController.IsSocketRowApplicable(
                    false,
                    controller.Session.Model);
            bool rootTarget =
                string.Equals(
                    controller.CurrentSocketName,
                    "Root",
                    StringComparison.Ordinal);
            VoxelPreviewRootSocket currentSocket =
                rootTarget
                    ? null
                    : controller.Session.Model.RootSockets
                        .FirstOrDefault(x =>
                            string.Equals(
                                x.Frame,
                                controller.CurrentSocketName,
                                StringComparison.Ordinal));
            bool expectContent =
                VoxelPreviewController.IsContentRowApplicable(
                    false,
                    rootTarget,
                    currentSocket);
            bool expectChildPose =
                !rootTarget &&
                VoxelPreviewController.IsPoseRowApplicable(
                    false,
                    controller.Session.InspectedModel);

            if (rootPoseRow == null ||
                rootPoseRow.resolvedStyle.display != DisplayStyle.Flex ||
                rootPoseRow.enabledSelf != expectRootPose ||
                socketRow == null ||
                socketRow.resolvedStyle.display != DisplayStyle.Flex ||
                socketRow.enabledSelf != expectSocket ||
                contentRow == null ||
                contentRow.resolvedStyle.display != DisplayStyle.Flex ||
                contentRow.enabledSelf != expectContent ||
                childPoseRow == null ||
                childPoseRow.resolvedStyle.display != DisplayStyle.Flex ||
                childPoseRow.enabledSelf != expectChildPose)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus rows must stay visible while enabled state matches applicability.");
            }

            if (controller.ModelActiveVisualCellCount <= 0 ||
                controller.ThumbnailRenderRevision <= 0 ||
                modelStrip.Query<Image>()
                    .ToList()
                    .All(image => image.image == null))
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus Model table did not realize actual voxel thumbnails.");
            }

            if (controller.SocketBeaconCount !=
                (controller.Session.Model.RootSockets?.Length ?? 0))
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus socket beacon inventory does not match authored root sockets.");
            }

            ValidateResponsiveLabels(controller, deck);
            if (root.Query<Label>()
                .ToList()
                .Any(label =>
                    label.text != null &&
                    label.text.IndexOf(
                        "Drag to orbit",
                        StringComparison.OrdinalIgnoreCase) >= 0))
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus still shows persistent gesture-help text.");
            }
        }

        private static void ValidateResponsiveLabels(
            VoxelPreviewController controller,
            VisualElement deck)
        {
            VisualElement focusControls =
                deck.Q<VisualElement>("focus-controls");
            VisualElement selectionRows =
                deck.Q<VisualElement>("focus-selection-rows");
            VisualElement tools =
                deck.Q<VisualElement>("tool-strip");
            string[] expectedRows =
            {
                "model-row",
                "root-pose-row",
                "socket-row",
                "content-row",
                "child-pose-row"
            };
            if (focusControls == null ||
                selectionRows == null ||
                tools == null ||
                selectionRows.parent != focusControls ||
                tools.parent != focusControls ||
                !selectionRows.Children()
                    .Select(child => child.name)
                    .SequenceEqual(expectedRows))
            {
                throw new InvalidOperationException(
                    "Focus must expose the five universal selection rows in order and a separate sibling tools bar.");
            }

            RequireText(
                deck.Q<Label>("model-key"),
                "M");
            RequireText(
                deck.Q<Label>("root-pose-key"),
                "P");
            RequireText(
                deck.Q<Label>("socket-key"),
                "S");
            RequireText(
                deck.Q<Label>("content-key"),
                "C");
            RequireText(
                deck.Q<Label>("child-pose-key"),
                "CP");

            RequireText(
                deck.Q<Button>("model-auto"),
                ExpectedModeText(
                    controller.AutoNextModel));
            RequireText(
                deck.Q<Button>("root-pose-auto"),
                ExpectedModeText(
                    controller.RootPoseAuto));
            RequireText(
                deck.Q<Button>("socket-auto"),
                ExpectedModeText(
                    controller.SocketAuto));
            RequireText(
                deck.Q<Button>("content-auto"),
                ExpectedModeText(
                    controller.ContentAuto));
            RequireText(
                deck.Q<Button>("child-pose-auto"),
                ExpectedModeText(
                    controller.ChildPoseAuto));

            ExpectedToolLabels(
                controller.ToolLabelDensity,
                out string grid,
                out string orthographic,
                out string perspective,
                out string reference,
                out string fit);
            RequireText(deck.Q<Button>("grid"), grid);
            RequireText(
                deck.Q<Button>("projection"),
                controller.CameraControl.Projection ==
                OrbitCameraProjection.Orthographic
                    ? orthographic
                    : perspective);
            RequireText(deck.Q<Button>("reference"), reference);
            RequireText(deck.Q<Button>("fit"), fit);

            Button[] toolButtons =
            {
                deck.Q<Button>("grid"),
                deck.Q<Button>("projection"),
                deck.Q<Button>("reference"),
                deck.Q<Button>("fit")
            };
            float minimumToolWidth = float.PositiveInfinity;
            float maximumToolWidth = 0f;
            for (int i = 0; i < toolButtons.Length; i++)
            {
                if (toolButtons[i] == null)
                    throw new InvalidOperationException(
                        "Focus tools bar is missing an action.");
                float width = toolButtons[i].resolvedStyle.width;
                minimumToolWidth = Mathf.Min(minimumToolWidth, width);
                maximumToolWidth = Mathf.Max(maximumToolWidth, width);
            }
            if (maximumToolWidth > 1f &&
                maximumToolWidth - minimumToolWidth > 1f)
            {
                throw new InvalidOperationException(
                    "Focus tools bar actions do not share equal-width touch regions: " +
                    string.Join(
                        ", ",
                        toolButtons.Select(button =>
                            button.name + "=" +
                            button.resolvedStyle.width.ToString("0.###"))));
            }

            if (controller.SocketSelectorChoiceCount !=
                controller.Session.Model.RootSockets.Length + 1 ||
                deck.Q<VisualElement>("socket-strip") == null)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus Socket table lost Root-first structural inventory.");
            }
        }

        private static void ValidateResponsiveSteadyState(
            VoxelPreviewController controller)
        {
            int applyCount = controller.ResponsiveLayoutApplyCount;
            int thumbnailRevision = controller.ThumbnailRenderRevision;
            int statusFitRevision = controller.StatusFitRevision;
            int beaconRevision = controller.SocketBeaconRebuildRevision;
            for (int i = 0; i < 64; i++)
                controller.Tick(0f);
            if (controller.ResponsiveLayoutApplyCount != applyCount)
            {
                throw new InvalidOperationException(
                    "Ordinary reviewer ticks recomputed responsive layout without an invalidation.");
            }
            if (controller.ThumbnailRenderRevision != thumbnailRevision)
            {
                throw new InvalidOperationException(
                    "Ordinary reviewer ticks rerendered choice thumbnails without a table invalidation.");
            }
            if (controller.StatusFitRevision != statusFitRevision)
            {
                throw new InvalidOperationException(
                    "Ordinary reviewer ticks remeasured status text without an input change.");
            }
            if (controller.SocketBeaconRebuildRevision != beaconRevision)
            {
                throw new InvalidOperationException(
                    "Ordinary reviewer ticks rebuilt socket beacon elements without a model/socket inventory change.");
            }
        }

        private static void ValidateResponsivePolicyCoverage(
            VoxelPreviewController controller,
            UIDocument document)
        {
            if (VoxelPreviewResponsiveUi.ChooseDensity(
                    760f,
                    700f,
                    500f,
                    300f,
                    VoxelPreviewLabelDensity.Full) !=
                VoxelPreviewLabelDensity.Full ||
                VoxelPreviewResponsiveUi.ChooseDensity(
                    560f,
                    700f,
                    500f,
                    300f,
                    VoxelPreviewLabelDensity.Full) !=
                VoxelPreviewLabelDensity.Compact ||
                VoxelPreviewResponsiveUi.ChooseDensity(
                    280f,
                    700f,
                    500f,
                    300f,
                    VoxelPreviewLabelDensity.Compact) !=
                VoxelPreviewLabelDensity.Tight)
            {
                throw new InvalidOperationException(
                    "Responsive reviewer did not preserve wide/medium/narrow density ordering.");
            }

            VoxelPreviewSafeAreaInsets portrait =
                VoxelPreviewController.ComputeSafeAreaInsets(
                    new Rect(0f, 90f, 1080f, 2220f),
                    1080f,
                    2400f,
                    800f,
                    1777.7778f);
            VoxelPreviewSafeAreaInsets landscape =
                VoxelPreviewController.ComputeSafeAreaInsets(
                    new Rect(90f, 0f, 2220f, 1080f),
                    2400f,
                    1080f,
                    1777.7778f,
                    800f);
            if (portrait.Bottom <= 0f ||
                portrait.Top <= 0f ||
                landscape.Left <= 0f ||
                landscape.Right <= 0f)
            {
                throw new InvalidOperationException(
                    "Responsive reviewer safe-area policy did not cover portrait and landscape insets.");
            }

            VoxelPreviewLabelDensity density =
                controller.ToolLabelDensity;
            OrbitCameraProjection projection =
                controller.CameraControl.Projection;
            controller.ToggleProjection();
            if (controller.ToolLabelDensity != density)
            {
                throw new InvalidOperationException(
                    "Projection state unexpectedly changed tool-label density.");
            }
            controller.ToggleProjection();
            if (controller.CameraControl.Projection != projection ||
                controller.ToolLabelDensity != density)
            {
                throw new InvalidOperationException(
                    "Projection round-trip did not preserve responsive density/state.");
            }

            ValidateResponsiveLabels(
                controller,
                document.rootVisualElement.Q<VisualElement>(
                    "bottom-interaction-deck"));
        }

        private static void ValidateLongSelectorInventory(
            VoxelPreviewController controller,
            UIDocument document)
        {
            VisualElement root = document.rootVisualElement;
            VisualElement deck =
                root.Q<VisualElement>("bottom-interaction-deck");
            VisualElement model =
                root.Q<VisualElement>("model-strip");
            VisualElement rootPose =
                root.Q<VisualElement>("root-pose-strip");
            VisualElement socket =
                root.Q<VisualElement>("socket-strip");
            VisualElement content =
                root.Q<VisualElement>("content-strip");
            VisualElement childPose =
                root.Q<VisualElement>("child-pose-strip");
            if (deck == null ||
                model == null ||
                rootPose == null ||
                socket == null ||
                content == null ||
                childPose == null)
            {
                throw new InvalidOperationException(
                    "Responsive reviewer table proof is missing its deck or tables.");
            }

            if (root.Query<DropdownField>().ToList().Count != 0 ||
                root.Q<Button>("previous-model") != null ||
                root.Q<Button>("next-model") != null ||
                root.Q<Button>("previous-socket") != null ||
                root.Q<Button>("next-socket") != null)
            {
                throw new InvalidOperationException(
                    "Responsive reviewer still contains combobox or arrow navigation.");
            }

            if (controller.ModelSelectorChoiceCount <= 0 ||
                controller.ModelActiveVisualCellCount <= 0 ||
                controller.ModelActiveVisualCellCount >
                    controller.ModelSelectorChoiceCount)
            {
                throw new InvalidOperationException(
                    "Model table failed to expose a bounded live visual window.");
            }
            if (controller.ModelActiveVisualCellCount > 16 ||
                (controller.ModelSelectorChoiceCount > 16 &&
                 controller.ModelActiveVisualCellCount >=
                    controller.ModelSelectorChoiceCount))
            {
                throw new InvalidOperationException(
                    "Model table visual resources scale with total catalog size.");
            }

            VoxelPreviewChoiceWindowRange synthetic =
                VoxelPreviewChoiceWindow.Calculate(
                    336,
                    960f,
                    480f,
                    VoxelPreviewResponsiveUi.VisualChoiceCellWidth,
                    1);
            if (synthetic.Count <= 0 ||
                synthetic.Count >= 336)
            {
                throw new InvalidOperationException(
                    "336-model table virtualization did not remain bounded.");
            }

            if (controller.ThumbnailRenderRevision <= 0 ||
                !string.Equals(
                    controller.ModelSelectedVisualId,
                    controller.CurrentModelId,
                    StringComparison.Ordinal) ||
                model.Query<Image>()
                    .ToList()
                    .All(image => image.image == null))
            {
                throw new InvalidOperationException(
                    "Visual Model table did not contain rendered voxel imagery.");
            }

            ScrollView modelScroll = model.Q<ScrollView>();
            ScrollView contentScroll = content.Q<ScrollView>();
            Scroller modelNativeScroller =
                model.Q<Scroller>(className: "choice-native-scroller");
            Scroller contentNativeScroller =
                content.Q<Scroller>(className: "choice-native-scroller");
            if (modelScroll == null ||
                contentScroll == null ||
                modelNativeScroller == null ||
                contentNativeScroller == null ||
                modelScroll.horizontalScrollerVisibility !=
                    ScrollerVisibility.Hidden ||
                contentScroll.horizontalScrollerVisibility !=
                    ScrollerVisibility.Hidden)
            {
                throw new InvalidOperationException(
                    "Visual choice rows are not using separate Unity native horizontal scrollers.");
            }
            if (modelNativeScroller.resolvedStyle.height > 10.5f ||
                contentNativeScroller.resolvedStyle.height > 10.5f)
            {
                throw new InvalidOperationException(
                    "Choice native scroller theme exceeded the approved tight 10px height.");
            }

            Image modelImage =
                model.Query<Image>()
                    .ToList()
                    .FirstOrDefault(image => image.image != null);
            if (modelImage == null ||
                modelImage.resolvedStyle.height < 69.5f)
            {
                throw new InvalidOperationException(
                    "Model choice imagery is below the required 70px review height.");
            }

            if (content.resolvedStyle.display != DisplayStyle.None)
            {
                Image contentImage =
                    content.Query<Image>()
                        .ToList()
                        .FirstOrDefault(image => image.image != null);
                if (contentImage != null &&
                    contentImage.resolvedStyle.height < 69.5f)
                {
                    throw new InvalidOperationException(
                        "Content choice imagery is below the required 70px review height.");
                }
            }
        }

        private static string ExpectedModeText(
            bool auto) =>
            auto ? "A" : "M";

        private static void ExpectedToolLabels(
            VoxelPreviewLabelDensity density,
            out string grid,
            out string orthographic,
            out string perspective,
            out string reference,
            out string fit)
        {
            if (density == VoxelPreviewLabelDensity.Full)
            {
                grid = "Grid";
                orthographic = "Orthographic";
                perspective = "Perspective";
                reference = "Reference";
                fit = "Fit";
                return;
            }
            if (density == VoxelPreviewLabelDensity.Compact)
            {
                grid = "Grid";
                orthographic = "Ortho";
                perspective = "Persp";
                reference = "Ref";
                fit = "Fit";
                return;
            }
            grid = "G";
            orthographic = "O";
            perspective = "P";
            reference = "R";
            fit = "F";
        }

        private static void RequireText(TextElement element, string expected)
        {
            if (element == null ||
                !string.Equals(
                    element.text,
                    expected,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus responsive label mismatch. Expected '" +
                    expected + "'.");
            }
        }

        private static void ValidateSpatialReference(
            VoxelPreviewController controller,
            UIDocument document)
        {
            VoxelPreviewSpatialReference reference =
                controller.SpatialReference;
            if (reference == null ||
                !controller.ReferenceVisible ||
                !reference.ReferenceVisible ||
                reference.ConfigurationRevision <= 0 ||
                reference.BoardMesh == null ||
                reference.GuideMesh == null)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus spatial reference is not realized by default.");
            }
            if (VoxelPreviewSpatialReference.ReferencePlaneY != 0f ||
                VoxelPreviewSpatialReference.WorldRight != Vector3.right ||
                VoxelPreviewSpatialReference.WorldUp != Vector3.up ||
                VoxelPreviewSpatialReference.WorldForward != Vector3.back)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus spatial reference does not use the canonical model frame.");
            }

            VisualElement root =
                document.rootVisualElement;
            Label size = root.Q<Label>("model-size");
            Label vpu = root.Q<Label>("model-vpu");
            Label tris = root.Q<Label>("model-tris");
            Label model = root.Q<Label>("model-name");
            if (model == null ||
                string.IsNullOrWhiteSpace(model.text) ||
                string.IsNullOrWhiteSpace(size.text) ||
                string.IsNullOrWhiteSpace(vpu.text) ||
                tris == null ||
                !string.Equals(
                    tris.text,
                    "Tris " +
                    controller.Session.Model.BakedTriangleCount.ToString(
                        "N0",
                        System.Globalization.CultureInfo.InvariantCulture),
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus four-value top bar is not populated.");
            }

            int revision = reference.ConfigurationRevision;
            float halfExtent = reference.BoardHalfExtent;
            VoxelPreviewReferenceMetrics metrics =
                controller.Session.ReferenceMetrics;
            controller.Tick(0.01f);
            if (reference.ConfigurationRevision != revision ||
                Mathf.Abs(reference.BoardHalfExtent - halfExtent) >
                0.0001f ||
                controller.Session.ReferenceMetrics.VoxelsPerUnit !=
                metrics.VoxelsPerUnit ||
                (controller.Session.ReferenceMetrics.Size -
                 metrics.Size).sqrMagnitude > 0.000001f)
            {
                throw new InvalidOperationException(
                    "Animation changed stable spatial-reference state.");
            }

            Camera camera =
                controller.CameraControl.targetCamera;
            Vector2 before =
                VoxelPreviewSpatialReference.ProjectWorldDirection(
                    camera,
                    VoxelPreviewSpatialReference.WorldRight);
            float yaw = controller.CameraControl.Yaw;
            float pitch = controller.CameraControl.Pitch;
            controller.CameraControl.SetOrbit(
                yaw + 21f,
                pitch);
            Vector2 after =
                VoxelPreviewSpatialReference.ProjectWorldDirection(
                    camera,
                    VoxelPreviewSpatialReference.WorldRight);
            if (Vector2.Distance(before, after) <= 0.05f)
            {
                throw new InvalidOperationException(
                    "Camera-relative orientation compass did not respond to orbit.");
            }
            controller.CameraControl.SetOrbit(yaw, pitch);
        }

        private static void ValidateGameStage(
            VoxelPreviewController controller)
        {
            VoxelPreviewGameStage stage =
                controller.GameStage;
            if (stage == null ||
                stage.ConfigurationRevision <= 0 ||
                stage.GroundMesh == null ||
                stage.OwnedMaterial == null ||
                stage.GroundRenderer == null ||
                stage.KeyLight == null)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus game-preview stage is not realized.");
            }
            if (VoxelPreviewGameStage.ReferencePlaneY != 0f ||
                !stage.GroundRenderer.receiveShadows ||
                stage.GroundRenderer.shadowCastingMode !=
                ShadowCastingMode.Off)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus game ground does not use the canonical shadow-receiving contract.");
            }

            Light light = stage.KeyLight;
            if (light.type != LightType.Directional ||
                light.shadows != LightShadows.Hard ||
                Mathf.Abs(
                    light.intensity -
                    VoxelPreviewGameStage
                        .KeyLightIntensity) >
                0.0001f ||
                Quaternion.Angle(
                    Quaternion.Euler(
                        VoxelPreviewGameStage
                            .KeyLightEuler),
                    light.transform.rotation) >
                0.0001f)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus key light is not the stable hard-shadow baseline.");
            }

            Bounds groundBounds =
                stage.GroundMesh.bounds;
            if (Mathf.Abs(groundBounds.center.y) >
                0.0001f ||
                groundBounds.extents.x <= 0f ||
                groundBounds.extents.z <= 0f)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus game ground is not anchored to world Y=0.");
            }
        }

        private static void ValidateProjectionSwitch(
            VoxelPreviewController controller)
        {
            OrbitCameraControl camera =
                controller.CameraControl;
            Vector3 focus = camera.FocusPoint;
            float yaw = camera.Yaw;
            float pitch = camera.Pitch;
            float visibleHeight =
                VisibleHeight(camera);
            Matrix4x4 subject =
                controller.Session.SubjectWorldMatrix;
            OrbitCameraProjection before =
                camera.Projection;
            VoxelPreviewLabelDensity toolDensity =
                controller.ToolLabelDensity;

            controller.ToggleProjection();

            if (camera.Projection == before)
            {
                throw new InvalidOperationException(
                    "Projection toggle did not switch mode.");
            }
            if (controller.ToolLabelDensity != toolDensity)
            {
                throw new InvalidOperationException(
                    "Projection state change unexpectedly changed responsive tool density.");
            }
            RequireNear(
                focus,
                camera.FocusPoint,
                "Projection switch changed focus.");
            RequireNear(
                yaw,
                camera.Yaw,
                "Projection switch changed yaw.");
            RequireNear(
                pitch,
                camera.Pitch,
                "Projection switch changed pitch.");
            RequireNear(
                visibleHeight,
                VisibleHeight(camera),
                "Projection switch changed apparent focus-plane height.",
                0.002f);
            RequireMatrix(
                subject,
                controller.Session.SubjectWorldMatrix,
                "Projection switch moved the subject.");

            controller.ToggleProjection();
            if (camera.Projection != before)
            {
                throw new InvalidOperationException(
                    "Projection did not round-trip.");
            }
            if (controller.ToolLabelDensity != toolDensity)
            {
                throw new InvalidOperationException(
                    "Projection round-trip changed responsive tool density.");
            }
        }

        private static void ValidatePosePreservesCamera(
            VoxelPreviewController controller,
            UIDocument document)
        {
            VisualElement strip =
                document.rootVisualElement.Q<VisualElement>("root-pose-strip");
            if (strip == null ||
                controller.PoseSelectorChoiceCount <= 0)
            {
                throw new InvalidOperationException(
                    "Pose strip did not expose the current inspected instance's planned poses.");
            }

            bool autoplay = controller.AutoplayPoses;
            controller.SetAutoplayPoses(true);
            if (controller.PoseSelectorChoiceCount > 1)
            {
                int originalIndex = controller.CurrentPoseIndex;
                string originalPose = controller.CurrentPoseName;
                int nextIndex =
                    (originalIndex + 1) %
                    controller.PoseSelectorChoiceCount;
                int directFitCount = controller.FitCount;
                CameraState directCamera =
                    CameraState.Capture(controller.CameraControl);

                controller.SelectPoseIndex(nextIndex);
                if (string.Equals(
                        controller.CurrentPoseName,
                        originalPose,
                        StringComparison.Ordinal) ||
                    !controller.AutoplayPoses ||
                    controller.FitCount != directFitCount)
                {
                    throw new InvalidOperationException(
                        "Direct Pose strip selection did not preserve Auto or avoid an unnecessary fit.");
                }
                directCamera.RequireSame(
                    controller.CameraControl,
                    "Direct Pose strip selection changed the camera.");

                controller.SelectPoseIndex(originalIndex);
                if (!string.Equals(
                        controller.CurrentPoseName,
                        originalPose,
                        StringComparison.Ordinal) ||
                    !controller.AutoplayPoses)
                {
                    throw new InvalidOperationException(
                        "Pose strip could not restore the previous pose while Auto remained enabled.");
                }
            }
            controller.SetAutoplayPoses(autoplay);

            CameraState camera =
                CameraState.Capture(controller.CameraControl);
            int fitCount = controller.FitCount;
            string clip = controller.CurrentPoseName;
            int referenceRevision =
                controller.SpatialReference.ConfigurationRevision;
            int stageRevision =
                controller.GameStage.ConfigurationRevision;
            float stageHalfExtent =
                controller.GameStage.GroundHalfExtent;
            VoxelPreviewReferenceMetrics metrics =
                controller.Session.ReferenceMetrics;

            controller.NextPose();

            if (string.Equals(
                    clip,
                    controller.CurrentPoseName,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Next pose did not change selection.");
            }
            if (controller.FitCount != fitCount)
            {
                throw new InvalidOperationException(
                    "Pose-only navigation triggered auto-fit.");
            }
            camera.RequireSame(
                controller.CameraControl,
                "Pose-only navigation changed the camera.");
            if (controller.SpatialReference.ConfigurationRevision !=
                referenceRevision ||
                controller.Session.ReferenceMetrics.VoxelsPerUnit !=
                metrics.VoxelsPerUnit ||
                (controller.Session.ReferenceMetrics.Size -
                 metrics.Size).sqrMagnitude > 0.000001f)
            {
                throw new InvalidOperationException(
                    "Pose-only navigation rebuilt or changed the spatial reference.");
            }
            if (controller.GameStage.ConfigurationRevision !=
                    stageRevision ||
                Mathf.Abs(
                    controller.GameStage.GroundHalfExtent -
                    stageHalfExtent) >
                0.0001f)
            {
                throw new InvalidOperationException(
                    "Pose-only navigation rebuilt or resized the game stage.");
            }
        }

        private static void ValidateModelChangeFits(
            VoxelPreviewController controller,
            UIDocument document)
        {
            VisualElement strip =
                document.rootVisualElement.Q<VisualElement>("model-strip");
            if (strip == null ||
                controller.ModelSelectorChoiceCount <= 0)
            {
                throw new InvalidOperationException(
                    "Model strip did not expose the catalog.");
            }

            if (controller.ModelSelectorChoiceCount > 1)
            {
                int originalIndex = controller.CurrentModelIndex;
                string originalModel = controller.CurrentModelId;
                bool autoplay = controller.AutoNextModel;
                controller.SetAutoNextModel(true);
                int nextIndex =
                    (originalIndex + 1) %
                    controller.ModelSelectorChoiceCount;
                int directFitCount = controller.FitCount;
                CameraState directCamera =
                    CameraState.Capture(controller.CameraControl);

                controller.SelectModelIndex(nextIndex);
                if (!string.Equals(
                        controller.ModelSelectedVisualId,
                        controller.CurrentModelId,
                        StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        "Recycled Model strip cell retained a stale visual identity.");
                }
                if (string.Equals(
                        controller.CurrentModelId,
                        originalModel,
                        StringComparison.Ordinal) ||
                    !controller.AutoNextModel ||
                    controller.FitCount != directFitCount)
                {
                    throw new InvalidOperationException(
                        "Direct Model strip selection changed Fit state or failed to preserve Auto.");
                }
                directCamera.RequireSame(
                    controller.CameraControl,
                    "Direct Model strip selection changed Focus camera framing.");

                controller.SelectModelIndex(originalIndex);
                if (!string.Equals(
                        controller.CurrentModelId,
                        originalModel,
                        StringComparison.Ordinal) ||
                    !controller.AutoNextModel)
                {
                    throw new InvalidOperationException(
                        "Model strip could not restore the original model while Auto remained enabled.");
                }
                if (controller.FitCount != directFitCount)
                {
                    throw new InvalidOperationException(
                        "Restoring the original Model unexpectedly refit the camera.");
                }
                directCamera.RequireSame(
                    controller.CameraControl,
                    "Restoring the original Model changed Focus camera framing.");
                controller.SetAutoNextModel(autoplay);
            }

            string model = controller.CurrentModelId;
            int fitCount = controller.FitCount;
            CameraState camera =
                CameraState.Capture(controller.CameraControl);
            int referenceRevision =
                controller.SpatialReference.ConfigurationRevision;

            controller.NextModel();

            if (string.Equals(
                    model,
                    controller.CurrentModelId,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Next model did not change selection.");
            }
            if (controller.FitCount != fitCount)
            {
                throw new InvalidOperationException(
                    "Model change unexpectedly auto-fit.");
            }
            camera.RequireSame(
                controller.CameraControl,
                "Keyboard Model navigation changed Focus camera framing.");
            if (controller.SpatialReference.ConfigurationRevision <=
                referenceRevision)
            {
                throw new InvalidOperationException(
                    "Model change did not rebuild the spatial reference.");
            }
        }

        private static void ValidateRootOnlySocketMonitoring(
            VoxelPreviewController controller,
            UIDocument document)
        {
            VoxelPreviewCatalog catalog =
                Resources.Load<VoxelPreviewCatalog>(
                    VoxelPreviewController.CatalogResourceName);
            if (catalog == null)
            {
                throw new InvalidOperationException(
                    "Prepared catalog unavailable for Root-only socket proof.");
            }

            int targetIndex = -1;
            for (int i = 0; i < catalog.Count; i++)
            {
                VoxelPreviewModel model = catalog.GetModel(i);
                if (model != null &&
                    (model.RootSockets == null ||
                     model.RootSockets.Length == 0))
                {
                    targetIndex = i;
                    break;
                }
            }
            if (targetIndex < 0)
                return;

            int originalIndex = controller.CurrentModelIndex;
            controller.SelectModelIndex(targetIndex);

            VisualElement root =
                document.rootVisualElement;
            VisualElement rootPoseRow =
                root.Q<VisualElement>("root-pose-row");
            VisualElement socketRow =
                root.Q<VisualElement>("socket-row");
            VisualElement contentRow =
                root.Q<VisualElement>("content-row");
            VisualElement childPoseRow =
                root.Q<VisualElement>("child-pose-row");
            bool expectRootPose =
                VoxelPreviewController.IsPoseRowApplicable(
                    false,
                    controller.Session.Model);
            if (rootPoseRow == null ||
                rootPoseRow.resolvedStyle.display != DisplayStyle.Flex ||
                rootPoseRow.enabledSelf != expectRootPose ||
                socketRow == null ||
                socketRow.resolvedStyle.display != DisplayStyle.Flex ||
                !socketRow.enabledSelf ||
                controller.SocketSelectorChoiceCount != 1 ||
                !string.Equals(
                    controller.CurrentSocketName,
                    "Root",
                    StringComparison.Ordinal) ||
                contentRow == null ||
                contentRow.resolvedStyle.display != DisplayStyle.Flex ||
                contentRow.enabledSelf ||
                childPoseRow == null ||
                childPoseRow.resolvedStyle.display != DisplayStyle.Flex ||
                childPoseRow.enabledSelf ||
                controller.SocketBeaconCount != 0)
            {
                throw new InvalidOperationException(
                    "Root-only model did not preserve Subject pose semantics while exposing Root as sole structural monitoring evidence.");
            }

            controller.SelectModelIndex(originalIndex);
        }

        private static void ValidateSocketContentPreservesCamera(
            VoxelPreviewController controller,
            UIDocument document)
        {
            const int MaxNavigation = 512;
            int steps = 0;
            while ((controller.Session.Model.RootSockets == null ||
                    !controller.Session.Model.RootSockets.Any(
                        socket => socket != null &&
                                  socket.Choices != null &&
                                  socket.Choices.Length > 0)))
            {
                controller.NextModel();
                if (++steps > MaxNavigation)
                {
                    throw new InvalidOperationException(
                        "Voxel Preview Focus catalog contains no model with compatible root-socket content.");
                }
            }

            VoxelPreviewRootSocket[] sockets =
                controller.Session.Model.RootSockets;
            int socketIndex = Array.FindIndex(
                sockets,
                socket =>
                    socket != null &&
                    socket.Choices != null &&
                    socket.Choices.Length > 0);
            VoxelPreviewRootSocket target = sockets[socketIndex];

            controller.SetRootPoseAuto(false);
            controller.SetChildPoseAuto(true);
            controller.SetAutoNextModel(false);
            controller.SetSocketAuto(true);
            controller.SetContentAuto(true);

            VisualElement root =
                document.rootVisualElement;
            VisualElement deck =
                root.Q<VisualElement>("bottom-interaction-deck");
            VisualElement rootPoseRow =
                root.Q<VisualElement>("root-pose-row");
            VisualElement socketStrip =
                root.Q<VisualElement>("socket-strip");
            VisualElement contentStrip =
                root.Q<VisualElement>("content-strip");
            VisualElement contentRow =
                root.Q<VisualElement>("content-row");
            VisualElement childPoseRow =
                root.Q<VisualElement>("child-pose-row");
            VisualElement beaconOverlay =
                root.Q<VisualElement>("socket-beacon-overlay");
            VisualElement status =
                root.Q<VisualElement>("viewport-status");
            if (deck == null ||
                rootPoseRow == null ||
                socketStrip == null ||
                contentStrip == null ||
                contentRow == null ||
                childPoseRow == null ||
                beaconOverlay == null ||
                status == null)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus redesigned Subject/Attachment surfaces are unavailable in Play Mode.");
            }

            string model = controller.CurrentModelId;
            string rootPose = controller.CurrentPoseName;
            int fitCount = controller.FitCount;
            float statusWidth = status.resolvedStyle.width;
            CameraState camera =
                CameraState.Capture(controller.CameraControl);
            int bindingCount = controller.Session.BindingCount;

            controller.SelectSocketTarget(0);
            controller.Tick(0f);
            float rootDeckHeight = deck.resolvedStyle.height;
            if (contentRow.resolvedStyle.display != DisplayStyle.Flex ||
                contentRow.enabledSelf ||
                childPoseRow.resolvedStyle.display != DisplayStyle.Flex ||
                childPoseRow.enabledSelf)
            {
                throw new InvalidOperationException(
                    "Root target must preserve fixed Content/Child-Pose row geometry while disabling unavailable controls.");
            }

            controller.SelectSocketTarget(socketIndex + 1);
            controller.Tick(0f);
            float socketDeckHeight = deck.resolvedStyle.height;
            if (float.IsFinite(rootDeckHeight) &&
                float.IsFinite(socketDeckHeight) &&
                Mathf.Abs(socketDeckHeight - rootDeckHeight) > 0.5f)
            {
                throw new InvalidOperationException(
                    "Focus deck height changed when switching from Root to an authored socket.");
            }
            if (!string.Equals(
                    controller.CurrentSocketName,
                    target.Frame,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    controller.CurrentPoseName,
                    rootPose,
                    StringComparison.Ordinal) ||
                !controller.SocketAuto ||
                controller.SocketBeaconCount != sockets.Length)
            {
                throw new InvalidOperationException(
                    "Direct Socket table selection changed root Pose, disabled Socket Auto, or lost socket beacons.");
            }
            camera.RequireSame(
                controller.CameraControl,
                "Direct Socket table selection changed the camera.");
            if (controller.FitCount != fitCount)
            {
                throw new InvalidOperationException(
                    "Socket selection triggered auto-fit.");
            }

            int selectedBeaconCount =
                beaconOverlay.Query<VisualElement>()
                    .ToList()
                    .Count(element =>
                        element.ClassListContains("selected"));
            if (selectedBeaconCount != 1)
            {
                throw new InvalidOperationException(
                    "Socket table selection did not synchronize one selected viewport beacon.");
            }

            bool referenceVisible = controller.ReferenceVisible;
            controller.SetReferenceVisible(false);
            controller.Tick(0f);
            if (controller.SocketBeaconCount != sockets.Length ||
                beaconOverlay.resolvedStyle.display != DisplayStyle.Flex)
            {
                throw new InvalidOperationException(
                    "Socket beacons incorrectly depend on the world Reference overlay.");
            }
            controller.SetReferenceVisible(referenceVisible);

            Vector3 originalFocus =
                controller.CameraControl.FocusPoint;
            controller.CameraControl.SetFocus(
                originalFocus + Vector3.right * 1000f);
            controller.Tick(0f);
            Label edgeLocator =
                beaconOverlay.Query<Label>()
                    .ToList()
                    .FirstOrDefault(label =>
                        label.ClassListContains(
                            "socket-edge-locator"));
            if (edgeLocator == null ||
                edgeLocator.resolvedStyle.display != DisplayStyle.Flex)
            {
                controller.CameraControl.SetFocus(originalFocus);
                throw new InvalidOperationException(
                    "Selected off-screen socket did not expose an edge locator.");
            }
            controller.CameraControl.SetFocus(originalFocus);
            controller.Tick(0f);
            camera.RequireSame(
                controller.CameraControl,
                "Socket edge-locator proof failed to restore the camera.");

            int renderRevision = controller.ThumbnailRenderRevision;
            controller.SelectContentIndex(1);
            VoxelPreviewSocketChoice selected = target.Choices[0];
            string expectedContent =
                selected.ChildModelId + "@" + selected.ChildAnchorFrame;
            if (!string.Equals(
                    controller.CurrentContentLabel,
                    expectedContent,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    model,
                    controller.CurrentModelId,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    target.Frame,
                    controller.CurrentSocketName,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    controller.CurrentPoseName,
                    rootPose,
                    StringComparison.Ordinal) ||
                !controller.ContentAuto)
            {
                throw new InvalidOperationException(
                    "Direct Content table selection changed root Subject state or disabled Content Auto.");
            }
            if (controller.FitCount != fitCount)
            {
                throw new InvalidOperationException(
                    "Socket-content navigation triggered auto-fit.");
            }
            camera.RequireSame(
                controller.CameraControl,
                "Socket-content navigation changed the camera.");
            if (controller.Session.BindingCount != bindingCount + 1 ||
                controller.Session.InspectedModel == null)
            {
                throw new InvalidOperationException(
                    "Selected socket content was not realized as one root attachment.");
            }
            if (controller.CurrentStructuralTargetCount !=
                controller.Session.Model.RootSockets.Length + 1)
            {
                throw new InvalidOperationException(
                    "Attached child expanded structural navigation beyond root sockets.");
            }
            if (!string.Equals(
                    controller.ContentSelectedVisualId,
                    selected.ChildModelId,
                    StringComparison.Ordinal) ||
                controller.ContentSelectorChoiceCount !=
                    target.Choices.Length + 1 ||
                controller.ContentActiveVisualCellCount <= 0 ||
                controller.ThumbnailRenderRevision < renderRevision ||
                contentStrip.Query<Image>()
                    .ToList()
                    .All(image => image.image == null))
            {
                throw new InvalidOperationException(
                    "Content table did not expose bounded actual-model visual choices.");
            }

            bool childHasPoses =
                controller.ChildPoseSelectorChoiceCount > 0;
            if (childPoseRow.resolvedStyle.display != DisplayStyle.Flex ||
                childPoseRow.enabledSelf != childHasPoses)
            {
                throw new InvalidOperationException(
                    "Child Pose row must remain visible while enabled state matches the assigned child.");
            }
            if (childHasPoses)
            {
                string rootPoseBeforeChild = controller.CurrentPoseName;
                string childPoseBefore = controller.CurrentChildPoseName;
                int childFit = controller.FitCount;
                if (controller.ChildPoseSelectorChoiceCount > 1)
                {
                    int nextChildPose =
                        (controller.CurrentChildPoseIndex + 1) %
                        controller.ChildPoseSelectorChoiceCount;
                    controller.SelectChildPoseIndex(nextChildPose);
                    if (string.Equals(
                            controller.CurrentChildPoseName,
                            childPoseBefore,
                            StringComparison.Ordinal) ||
                        !string.Equals(
                            controller.CurrentPoseName,
                            rootPoseBeforeChild,
                            StringComparison.Ordinal))
                    {
                        throw new InvalidOperationException(
                            "Child Pose table did not change only the assigned child pose.");
                    }
                }
                if (!controller.ChildPoseAuto ||
                    controller.FitCount != childFit)
                {
                    throw new InvalidOperationException(
                        "Child Pose direct selection disabled Auto or triggered Fit.");
                }
                camera.RequireSame(
                    controller.CameraControl,
                    "Child Pose selection changed the camera.");
            }

            float statusWidthAfterContent =
                status.resolvedStyle.width;
            if (float.IsFinite(statusWidth) &&
                float.IsFinite(statusWidthAfterContent) &&
                Mathf.Abs(
                    statusWidthAfterContent - statusWidth) > 0.25f)
            {
                throw new InvalidOperationException(
                    "Focus status panel width changed with inspected content.");
            }

            controller.SelectContentIndex(0);
            if (!string.Equals(
                    controller.CurrentContentLabel,
                    "-",
                    StringComparison.Ordinal) ||
                controller.Session.BindingCount != bindingCount ||
                childPoseRow.resolvedStyle.display != DisplayStyle.Flex ||
                childPoseRow.enabledSelf ||
                !string.Equals(
                    controller.CurrentPoseName,
                    rootPose,
                    StringComparison.Ordinal) ||
                rootPoseRow.resolvedStyle.display != DisplayStyle.Flex ||
                rootPoseRow.enabledSelf !=
                    VoxelPreviewController.IsPoseRowApplicable(
                        false,
                        controller.Session.Model))
            {
                throw new InvalidOperationException(
                    "Clearing socket content did not remove only child state while preserving root Pose.");
            }

            controller.SelectSocketTarget(0);
            if (!string.Equals(
                    controller.CurrentSocketName,
                    "Root",
                    StringComparison.Ordinal) ||
                !string.Equals(
                    controller.CurrentPoseName,
                    rootPose,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Socket table could not return to Root without changing root Pose.");
            }

            controller.SetSocketAuto(false);
            controller.SetContentAuto(false);
            controller.SetRootPoseAuto(true);
            controller.SetChildPoseAuto(true);
            controller.SetAutoNextModel(true);
        }

        private static void ValidateRepeatedChildAssignments(
            VoxelPreviewController controller)
        {
            const int MaxNavigation = 512;
            int steps = 0;
            VoxelPreviewRootSocket firstSocket = null;
            VoxelPreviewRootSocket secondSocket = null;
            VoxelPreviewSocketChoice firstChoice = null;
            VoxelPreviewSocketChoice secondChoice = null;

            while (firstChoice == null)
            {
                VoxelPreviewRootSocket[] sockets =
                    controller.Session.Model.RootSockets ??
                    Array.Empty<VoxelPreviewRootSocket>();
                for (int i = 0; i < sockets.Length && firstChoice == null; i++)
                for (int j = i + 1; j < sockets.Length && firstChoice == null; j++)
                {
                    VoxelPreviewSocketChoice[] left =
                        sockets[i].Choices ?? Array.Empty<VoxelPreviewSocketChoice>();
                    VoxelPreviewSocketChoice[] right =
                        sockets[j].Choices ?? Array.Empty<VoxelPreviewSocketChoice>();
                    for (int a = 0; a < left.Length && firstChoice == null; a++)
                    for (int b = 0; b < right.Length; b++)
                    {
                        if (!string.Equals(
                                left[a].ChildModelId,
                                right[b].ChildModelId,
                                StringComparison.Ordinal))
                            continue;
                        firstSocket = sockets[i];
                        secondSocket = sockets[j];
                        firstChoice = left[a];
                        secondChoice = right[b];
                        break;
                    }
                }

                if (firstChoice != null)
                    break;
                controller.NextModel();
                if (++steps > MaxNavigation)
                {
                    throw new InvalidOperationException(
                        "Voxel Preview Focus catalog contains no root with two sockets accepting the same child model.");
                }
            }

            controller.SetAutoplayPoses(false);
            controller.SetAutoNextModel(false);
            controller.SetSocketAuto(false);
            controller.SetContentAuto(false);

            SelectSocketContent(controller, firstSocket, firstChoice);
            int firstIndex = Array.IndexOf(
                controller.Session.Model.RootSockets,
                firstSocket);
            SelectSocketContent(controller, secondSocket, secondChoice);
            int secondIndex = Array.IndexOf(
                controller.Session.Model.RootSockets,
                secondSocket);

            if (controller.Session.BindingCount != 2 ||
                controller.Session.GetSocketModel(firstIndex) == null ||
                controller.Session.GetSocketModel(secondIndex) == null ||
                !string.Equals(
                    controller.Session.GetSocketModel(firstIndex).Id,
                    controller.Session.GetSocketModel(secondIndex).Id,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Repeated compatible child asset was not instantiated independently on two root sockets.");
            }
            if (controller.CurrentStructuralTargetCount !=
                controller.Session.Model.RootSockets.Length + 1)
            {
                throw new InvalidOperationException(
                    "Repeated child assignments exposed recursive child sockets.");
            }

            while (!string.Equals(
                       controller.CurrentSocketName,
                       "Root",
                       StringComparison.Ordinal))
                controller.PreviousSocket();
            controller.SetAutoplayPoses(true);
            controller.SetAutoNextModel(true);
        }

        private static void SelectSocketContent(
            VoxelPreviewController controller,
            VoxelPreviewRootSocket socket,
            VoxelPreviewSocketChoice choice)
        {
            int socketIndex = Array.FindIndex(
                controller.Session.Model.RootSockets,
                candidate => ReferenceEquals(candidate, socket));
            if (socketIndex < 0)
            {
                throw new InvalidOperationException(
                    "Could not resolve proof socket: " + socket.Frame);
            }
            controller.SelectSocketTarget(socketIndex + 1);

            int choiceIndex = Array.FindIndex(
                socket.Choices,
                candidate => ReferenceEquals(candidate, choice));
            if (choiceIndex < 0)
            {
                throw new InvalidOperationException(
                    "Could not resolve proof socket content: " +
                    choice.ChildModelId + "@" + choice.ChildAnchorFrame);
            }
            controller.SelectContentIndex(choiceIndex + 1);
        }

        private static void ValidateFitAndKeyboard(
            VoxelPreviewController controller,
            UIDocument document)
        {
            VisualElement root = document.rootVisualElement;
            VisualElement status =
                root.Q<VisualElement>("viewport-status");
            VisualElement deck =
                root.Q<VisualElement>("bottom-interaction-deck");
            Button fitButton = root.Q<Button>("fit");
            if (status == null || deck == null || fitButton == null)
            {
                throw new InvalidOperationException(
                    "Fit-lock proof requires top bar, deck, and Fit button.");
            }

            controller.SetFitLocked(false);
            int fit = controller.FitCount;
            controller.SetFitLocked(true);
            if (!controller.FitLocked ||
                controller.FitCount != fit + 1 ||
                !fitButton.ClassListContains("active"))
            {
                throw new InvalidOperationException(
                    "Fit toggle did not enable persistent fit-lock and active state.");
            }

            Rect panelViewport =
                VoxelPreviewController.ComputeReviewViewport(
                    root.resolvedStyle.width,
                    root.resolvedStyle.height,
                    status.resolvedStyle.height,
                    deck.resolvedStyle.height,
                    controller.SafeAreaInsets);
            Rect normalizedViewport =
                VoxelPreviewController.NormalizeReviewViewport(
                    panelViewport,
                    root.resolvedStyle.width,
                    root.resolvedStyle.height);
            Bounds envelope =
                controller.FocusPresenter.ComputeMotionEnvelope();
            Vector3 min = envelope.min;
            Vector3 max = envelope.max;
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = new Vector3(
                    (i & 1) == 0 ? min.x : max.x,
                    (i & 2) == 0 ? min.y : max.y,
                    (i & 4) == 0 ? min.z : max.z);
                Vector3 projected =
                    controller.CameraControl.targetCamera
                        .WorldToViewportPoint(corner);
                if (projected.z <=
                        controller.CameraControl.targetCamera.nearClipPlane ||
                    projected.x < normalizedViewport.xMin - 0.001f ||
                    projected.x > normalizedViewport.xMax + 0.001f ||
                    projected.y < normalizedViewport.yMin - 0.001f ||
                    projected.y > normalizedViewport.yMax + 0.001f)
                {
                    throw new InvalidOperationException(
                        "Fit-lock did not contain the review envelope inside the unobstructed review viewport.");
                }
            }

            CameraState lockedCamera =
                CameraState.Capture(controller.CameraControl);
            int lockedFitCount = controller.FitCount;
            controller.SetFitLocked(false);
            if (controller.FitLocked ||
                controller.FitCount != lockedFitCount ||
                fitButton.ClassListContains("active"))
            {
                throw new InvalidOperationException(
                    "Disabling Fit-lock changed fit state or left the Fit button active.");
            }
            lockedCamera.RequireSame(
                controller.CameraControl,
                "Disabling Fit-lock moved the camera.");

            fit = controller.FitCount;
            controller.HandleViewportClick(2);
            if (controller.FitCount != fit + 1 ||
                controller.FitLocked)
            {
                throw new InvalidOperationException(
                    "Double-click Fit did not remain a one-shot fit.");
            }

            string model = controller.CurrentModelId;
            if (!controller.HandleNavigationKey(
                    KeyCode.DownArrow) ||
                string.Equals(
                    model,
                    controller.CurrentModelId,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Down arrow did not navigate models.");
            }
            if (!controller.HandleNavigationKey(
                    KeyCode.UpArrow) ||
                !string.Equals(
                    model,
                    controller.CurrentModelId,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Up arrow did not restore the prior model.");
            }

            string clip = controller.CurrentPoseName;
            if (!controller.HandleNavigationKey(
                    KeyCode.RightArrow) ||
                string.Equals(
                    clip,
                    controller.CurrentPoseName,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Right arrow did not navigate poses.");
            }
            if (!controller.HandleNavigationKey(
                    KeyCode.LeftArrow) ||
                !string.Equals(
                    clip,
                    controller.CurrentPoseName,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Left arrow did not restore the prior pose.");
            }
        }

        private static void ValidateReferenceToggleAndFit(
            VoxelPreviewController controller)
        {
            string model = controller.CurrentModelId;
            string clip = controller.CurrentPoseName;
            string socket = controller.CurrentSocketName;
            string content = controller.CurrentContentLabel;
            bool autoplay = controller.AutoplayPoses;
            bool autoNext = controller.AutoNextModel;
            int revision =
                controller.SpatialReference.ConfigurationRevision;
            VoxelPreviewGameStage stage =
                controller.GameStage;
            int stageRevision =
                stage.ConfigurationRevision;
            Mesh stageMesh = stage.GroundMesh;
            Material stageMaterial =
                stage.OwnedMaterial;
            Light stageLight =
                stage.KeyLight;
            Quaternion lightRotation =
                stageLight.transform.rotation;
            Color lightColor = stageLight.color;
            float lightIntensity =
                stageLight.intensity;
            LightShadows lightShadows =
                stageLight.shadows;

            controller.FitCurrent();
            CameraState fitted =
                CameraState.Capture(controller.CameraControl);
            controller.SetReferenceVisible(false);
            if (controller.ReferenceVisible ||
                controller.SpatialReference.ReferenceVisible)
            {
                throw new InvalidOperationException(
                    "Reference control did not hide the spatial aid.");
            }
            if (stage.ConfigurationRevision !=
                    stageRevision ||
                stage.GroundMesh != stageMesh ||
                stage.OwnedMaterial != stageMaterial ||
                stage.GroundRenderer == null ||
                !stage.GroundRenderer.gameObject
                    .activeInHierarchy ||
                !stage.GroundRenderer.receiveShadows ||
                stageLight.shadows != lightShadows ||
                stageLight.color != lightColor ||
                Mathf.Abs(
                    stageLight.intensity -
                    lightIntensity) >
                0.0001f ||
                Quaternion.Angle(
                    stageLight.transform.rotation,
                    lightRotation) >
                0.0001f)
            {
                throw new InvalidOperationException(
                    "Reference visibility changed game-stage ground or lighting.");
            }
            controller.FitCurrent();
            fitted.RequireSame(
                controller.CameraControl,
                "Reference visibility changed Fit framing.");
            controller.SetReferenceVisible(true);

            if (!controller.ReferenceVisible ||
                !controller.SpatialReference.ReferenceVisible ||
                controller.SpatialReference.ConfigurationRevision !=
                revision ||
                !string.Equals(
                    model,
                    controller.CurrentModelId,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    clip,
                    controller.CurrentPoseName,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    socket,
                    controller.CurrentSocketName,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    content,
                    controller.CurrentContentLabel,
                    StringComparison.Ordinal) ||
                controller.AutoplayPoses != autoplay ||
                controller.AutoNextModel != autoNext ||
                stage.ConfigurationRevision !=
                    stageRevision ||
                stage.GroundMesh != stageMesh ||
                stage.OwnedMaterial != stageMaterial ||
                stageLight.shadows != lightShadows)
            {
                throw new InvalidOperationException(
                    "Reference toggle changed reviewer state.");
            }
        }

        private static void ValidateAutoplay(
            VoxelPreviewController controller)
        {
            const int MaxNavigation = 512;
            controller.SetRootPoseAuto(false);
            controller.SetChildPoseAuto(false);
            controller.SetAutoNextModel(false);
            controller.SetSocketAuto(false);
            controller.SetContentAuto(false);

            int navigation = 0;
            while (controller.Session.Model.Poses == null ||
                   controller.Session.Model.Poses.Length == 0 ||
                   controller.Session.Model.RootSockets == null ||
                   !controller.Session.Model.RootSockets.Any(
                       socket => socket != null &&
                                 socket.Choices != null &&
                                 socket.Choices.Length > 1))
            {
                controller.NextModel();
                if (++navigation > MaxNavigation)
                {
                    throw new InvalidOperationException(
                        "Voxel Preview Focus catalog contains no model suitable for structural autoplay proof.");
                }
            }

            while (!string.Equals(
                       controller.CurrentSocketName,
                       "Root",
                       StringComparison.Ordinal))
                controller.PreviousSocket();

            VoxelPreviewModel reviewModel = controller.Session.Model;
            string finalRootPose =
                reviewModel.Poses[reviewModel.Poses.Length - 1].Name;
            navigation = 0;
            while (!string.Equals(
                       controller.CurrentPoseName,
                       finalRootPose,
                       StringComparison.Ordinal))
            {
                controller.NextPose();
                if (++navigation > reviewModel.Poses.Length)
                    throw new InvalidOperationException(
                        "Could not select final root pose for structural autoplay proof.");
            }

            controller.SetRootPoseAuto(true);
            controller.SetChildPoseAuto(true);
            controller.SetSocketAuto(true);
            controller.SetContentAuto(true);
            controller.SetAutoNextModel(true);
            string model = controller.CurrentModelId;
            VoxelModelResolvedClip selected =
                controller.Session.ActiveTrack.SelectedClip;
            float delta = selected.Loop
                ? selected.Duration * 2f + 0.01f
                : selected.Duration + 0.41f;

            controller.Tick(delta);
            if (!string.Equals(
                    model,
                    controller.CurrentModelId,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    controller.CurrentSocketName,
                    "Root",
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Root Pose autoplay did not complete the Subject phase before Attachment review.");
            }

            controller.Tick(2.01f);
            if (!string.Equals(
                    model,
                    controller.CurrentModelId,
                    StringComparison.Ordinal) ||
                string.Equals(
                    controller.CurrentSocketName,
                    "Root",
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Attachment autoplay did not advance Socket after the Subject phase completed.");
            }

            navigation = 0;
            while (string.Equals(
                       controller.CurrentContentLabel,
                       "-",
                       StringComparison.Ordinal))
            {
                controller.Tick(2.01f);
                if (!string.Equals(
                        model,
                        controller.CurrentModelId,
                        StringComparison.Ordinal) ||
                    ++navigation > reviewModel.RootSockets.Length + 1)
                {
                    throw new InvalidOperationException(
                        "Structural autoplay did not reach compatible socket Content before advancing Model.");
                }
            }
            string socket = controller.CurrentSocketName;

            if (controller.Session.ActiveTrack != null &&
                controller.Session.InspectedModel?.Poses != null &&
                controller.Session.InspectedModel.Poses.Length > 0)
            {
                int finalChildPoseIndex =
                    controller.Session.InspectedModel.Poses.Length - 1;
                controller.SelectChildPoseIndex(finalChildPoseIndex);
                string finalChildPose =
                    controller.Session.InspectedModel.Poses[
                        finalChildPoseIndex].Name;
                if (!string.Equals(
                        controller.CurrentChildPoseName,
                        finalChildPose,
                        StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        "Could not select final child pose for structural autoplay proof.");
                }
            }

            string content = controller.CurrentContentLabel;
            VoxelModelResolvedClip? childSelected =
                controller.Session.ActiveTrack?.SelectedClip;
            delta = childSelected.HasValue
                ? (childSelected.Value.Loop
                    ? childSelected.Value.Duration * 2f + 0.01f
                    : childSelected.Value.Duration + 0.41f)
                : 2.01f;
            controller.Tick(delta);
            if (!string.Equals(
                    socket,
                    controller.CurrentSocketName,
                    StringComparison.Ordinal) ||
                string.Equals(
                    content,
                    controller.CurrentContentLabel,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Structural autoplay did not carry Pose to Content on the selected socket.");
            }

            controller.SetRootPoseAuto(false);
            controller.SetChildPoseAuto(false);
            controller.SetSocketAuto(false);
            controller.SetContentAuto(false);
            controller.SetAutoNextModel(false);
            string frozenModel = controller.CurrentModelId;
            string frozenSocket = controller.CurrentSocketName;
            string frozenContent = controller.CurrentContentLabel;
            string frozenRootPose = controller.CurrentPoseName;
            string frozenChildPose = controller.CurrentChildPoseName;
            controller.Tick(100f);
            if (!string.Equals(frozenModel, controller.CurrentModelId, StringComparison.Ordinal) ||
                !string.Equals(frozenSocket, controller.CurrentSocketName, StringComparison.Ordinal) ||
                !string.Equals(frozenContent, controller.CurrentContentLabel, StringComparison.Ordinal) ||
                !string.Equals(frozenRootPose, controller.CurrentPoseName, StringComparison.Ordinal) ||
                !string.Equals(frozenChildPose, controller.CurrentChildPoseName, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Disabled automatic review still changed structural state.");
            }

            controller.SetRootPoseAuto(true);
            controller.SetChildPoseAuto(true);
            controller.SetAutoNextModel(true);
        }
        private static float VisibleHeight(
            OrbitCameraControl control)
        {
            if (control.Projection ==
                OrbitCameraProjection.Orthographic)
            {
                return 2f * control.OrthographicSize;
            }

            Camera camera = control.targetCamera;
            return 2f *
                   control.PerspectiveDistance *
                   Mathf.Tan(
                       camera.fieldOfView *
                       Mathf.Deg2Rad *
                       0.5f);
        }

        private static void WriteReport(
            VoxelPreviewController controller,
            VoxelRenderWorld world,
            ShadowProofEvidence shadowEvidence)
        {
            string root =
                Path.GetDirectoryName(Application.dataPath) ??
                throw new InvalidOperationException(
                    "Unity project root unavailable.");
            string directory = Path.Combine(
                root,
                "Library",
                "VoxelStorePreview");
            Directory.CreateDirectory(directory);
            var report = new FocusProofReport
            {
                ModelId = controller.CurrentModelId,
                PoseName = controller.CurrentPoseName,
                SocketName = controller.CurrentSocketName,
                ContentLabel = controller.CurrentContentLabel,
                Projection =
                    controller.CameraControl.Projection.ToString(),
                FitCount = controller.FitCount,
                InstanceCount = world.InstanceCount,
                SubmittedPartCount = world.SubmittedPartCount,
                AutoplayPoses = controller.AutoplayPoses,
                AutoNextModel = controller.AutoNextModel,
                ReferenceVisible = controller.ReferenceVisible,
                ReferenceHalfExtent =
                    controller.SpatialReference.BoardHalfExtent,
                GameStageHalfExtent =
                    controller.GameStage.GroundHalfExtent,
                KeyLightShadows =
                    controller.GameStage.KeyLight
                        .shadows.ToString(),
                FocusedSize =
                    controller.Session.ReferenceMetrics.Size,
                FocusedVpu =
                    controller.Session.ReferenceMetrics.VoxelsPerUnit,
                ShadowGroundSamples =
                    shadowEvidence.GroundSampleCount,
                ShadowDarkenedSamples =
                    shadowEvidence.DarkenedSampleCount,
                ShadowMeanDarkening =
                    shadowEvidence.MeanDarkening,
                ShadowMaximumDarkening =
                    shadowEvidence.MaximumDarkening
            };
            File.WriteAllText(
                Path.Combine(
                    directory,
                    "voxel-preview-focus-report.json"),
                JsonUtility.ToJson(report, true));
        }

        private static void RequireMatrix(
            Matrix4x4 expected,
            Matrix4x4 actual,
            string message)
        {
            for (int row = 0; row < 4; row++)
            for (int column = 0; column < 4; column++)
            {
                if (Mathf.Abs(
                        expected[row, column] -
                        actual[row, column]) >
                    0.0001f)
                {
                    throw new InvalidOperationException(message);
                }
            }
        }

        private static void RequireNear(
            Vector3 expected,
            Vector3 actual,
            string message,
            float tolerance = 0.0001f)
        {
            if ((expected - actual).sqrMagnitude >
                tolerance * tolerance)
            {
                throw new InvalidOperationException(message);
            }
        }

        private static void RequireNear(
            float expected,
            float actual,
            string message,
            float tolerance = 0.0001f)
        {
            if (Mathf.Abs(expected - actual) > tolerance)
                throw new InvalidOperationException(message);
        }

        private static bool IsInside(
            VisualElement element,
            VisualElement ancestor)
        {
            if (element == null ||
                ancestor == null)
            {
                return false;
            }

            VisualElement current = element;
            while (current != null)
            {
                if (current == ancestor)
                    return true;
                current = current.parent;
            }
            return false;
        }

        private static void ClearState()
        {
            SessionState.EraseBool(RunKey);
            SessionState.EraseBool(StartedKey);
            SessionState.EraseInt(ReadyFrameKey);
            SessionState.EraseString(ResultKey);
            SessionState.EraseString(ErrorKey);
        }

        [Serializable]
        private sealed class FocusProofReport
        {
            public string ModelId;
            public string PoseName;
            public string SocketName;
            public string ContentLabel;
            public string Projection;
            public int FitCount;
            public int InstanceCount;
            public int SubmittedPartCount;
            public bool AutoplayPoses;
            public bool AutoNextModel;
            public bool ReferenceVisible;
            public float ReferenceHalfExtent;
            public float GameStageHalfExtent;
            public string KeyLightShadows;
            public Vector3 FocusedSize;
            public int FocusedVpu;
            public int ShadowGroundSamples;
            public int ShadowDarkenedSamples;
            public float ShadowMeanDarkening;
            public float ShadowMaximumDarkening;
        }

        private readonly struct CameraState
        {
            private CameraState(
                Vector3 focus,
                float yaw,
                float pitch,
                float perspectiveDistance,
                float orthographicSize,
                OrbitCameraProjection projection)
            {
                Focus = focus;
                Yaw = yaw;
                Pitch = pitch;
                PerspectiveDistance = perspectiveDistance;
                OrthographicSize = orthographicSize;
                Projection = projection;
            }

            private Vector3 Focus { get; }
            private float Yaw { get; }
            private float Pitch { get; }
            private float PerspectiveDistance { get; }
            private float OrthographicSize { get; }
            private OrbitCameraProjection Projection { get; }

            internal static CameraState Capture(
                OrbitCameraControl control)
            {
                return new CameraState(
                    control.FocusPoint,
                    control.Yaw,
                    control.Pitch,
                    control.PerspectiveDistance,
                    control.OrthographicSize,
                    control.Projection);
            }

            internal void RequireSame(
                OrbitCameraControl control,
                string message)
            {
                RequireNear(Focus, control.FocusPoint, message);
                RequireNear(Yaw, control.Yaw, message);
                RequireNear(Pitch, control.Pitch, message);
                RequireNear(
                    PerspectiveDistance,
                    control.PerspectiveDistance,
                    message);
                RequireNear(
                    OrthographicSize,
                    control.OrthographicSize,
                    message);
                if (Projection != control.Projection)
                    throw new InvalidOperationException(message);
            }
        }
    }

    internal sealed class VoxelPreviewShadowProofDriver :
        MonoBehaviour
    {
        private const int CaptureSize = 384;

        private VoxelPreviewController _controller;
        private Action<ShadowProofEvidence, Exception>
            _completion;
        private Camera _camera;
        private VoxelPreviewGameStage _stage;
        private RenderTexture _renderTexture;
        private RenderTexture _originalTarget;
        private Texture2D _shadowed;
        private Texture2D _unshadowed;
        private LightShadows _originalShadows;
        private bool _originalReferenceVisible;
        private float _originalTimeScale;
        private ShadowProofEvidence _evidence;

        internal void Begin(
            VoxelPreviewController controller,
            Action<ShadowProofEvidence, Exception>
                completion)
        {
            _controller = controller ??
                throw new ArgumentNullException(
                    nameof(controller));
            _completion = completion ??
                throw new ArgumentNullException(
                    nameof(completion));
            StartCoroutine(RunProtected());
        }

        private IEnumerator RunProtected()
        {
            IEnumerator sequence =
                CaptureSequence();
            Exception failure = null;
            while (true)
            {
                bool moved;
                object current = null;
                try
                {
                    moved = sequence.MoveNext();
                    if (moved)
                        current = sequence.Current;
                }
                catch (Exception exception)
                {
                    failure = exception;
                    break;
                }

                if (!moved)
                    break;
                yield return current;
            }

            try
            {
                Cleanup();
            }
            catch (Exception cleanupFailure)
            {
                failure ??= cleanupFailure;
            }

            Action<ShadowProofEvidence, Exception>
                completion = _completion;
            _completion = null;
            completion?.Invoke(
                _evidence,
                failure);
            Destroy(gameObject);
        }

        private IEnumerator CaptureSequence()
        {
            _stage = _controller.GameStage ??
                throw new InvalidOperationException(
                    "Voxel Preview Focus shadow proof has no game stage.");
            _camera =
                _controller.CameraControl
                    .targetCamera ??
                throw new InvalidOperationException(
                    "Voxel Preview Focus shadow proof has no camera.");
            Light light = _stage.KeyLight ??
                throw new InvalidOperationException(
                    "Voxel Preview Focus shadow proof has no key light.");

            _stage.ApplyKeyLightContract();
            _originalShadows = light.shadows;
            _originalReferenceVisible =
                _controller.ReferenceVisible;
            _originalTimeScale = Time.timeScale;
            _originalTarget = _camera.targetTexture;
            Time.timeScale = 0f;
            _controller.SetReferenceVisible(false);

            _renderTexture =
                new RenderTexture(
                    CaptureSize,
                    CaptureSize,
                    24,
                    RenderTextureFormat.ARGB32)
                {
                    name =
                        "Voxel Preview Focus Shadow Proof"
                };
            _renderTexture.Create();
            _camera.targetTexture =
                _renderTexture;

            yield return WaitForPreviewCameraRender();
            _shadowed =
                Capture(_renderTexture);

            light.shadows =
                LightShadows.None;
            yield return WaitForPreviewCameraRender();
            _unshadowed =
                Capture(_renderTexture);

            light.shadows =
                _originalShadows;
            WriteCaptureEvidence(
                _shadowed,
                _unshadowed);
            _evidence =
                AnalyzeShadowDifference(
                    _shadowed,
                    _unshadowed,
                    _camera,
                    _controller.Session
                        .ComputeMotionEnvelope(),
                    _stage.GroundHalfExtent);
        }

        private IEnumerator WaitForPreviewCameraRender()
        {
            bool rendered = false;
            void OnEndCameraRendering(
                ScriptableRenderContext context,
                Camera renderedCamera)
            {
                if (renderedCamera == _camera)
                    rendered = true;
            }

            RenderPipelineManager.endCameraRendering +=
                OnEndCameraRendering;
            int startFrame = Time.frameCount;
            try
            {
                while (!rendered)
                {
                    if (Time.frameCount - startFrame > 120)
                    {
                        throw new InvalidOperationException(
                            "Voxel Preview Focus shadow proof did not observe the preview camera render.");
                    }
                    yield return null;
                }
            }
            finally
            {
                RenderPipelineManager.endCameraRendering -=
                    OnEndCameraRendering;
            }
        }

        private static Texture2D Capture(
            RenderTexture target)
        {
            RenderTexture previous =
                RenderTexture.active;
            try
            {
                RenderTexture.active = target;
                var texture =
                    new Texture2D(
                        target.width,
                        target.height,
                        TextureFormat.RGBA32,
                        false);
                texture.ReadPixels(
                    new Rect(
                        0f,
                        0f,
                        target.width,
                        target.height),
                    0,
                    0,
                    false);
                texture.Apply(false, false);
                return texture;
            }
            finally
            {
                RenderTexture.active = previous;
            }
        }

        private static ShadowProofEvidence
            AnalyzeShadowDifference(
                Texture2D shadowed,
                Texture2D unshadowed,
                Camera camera,
                Bounds subjectEnvelope,
                float stageHalfExtent)
        {
            if (shadowed == null ||
                unshadowed == null ||
                shadowed.width != unshadowed.width ||
                shadowed.height != unshadowed.height)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus shadow captures are invalid.");
            }

            Color32[] withShadow =
                shadowed.GetPixels32();
            Color32[] withoutShadow =
                unshadowed.GetPixels32();
            int width = shadowed.width;
            int height = shadowed.height;
            int stride =
                Mathf.Max(
                    1,
                    Mathf.Min(width, height) /
                    192);
            int groundSamples = 0;
            int darkenedSamples = 0;
            double darkeningTotal = 0d;
            float maximumDarkening = 0f;

            for (int y = stride / 2;
                 y < height;
                 y += stride)
            {
                for (int x = stride / 2;
                     x < width;
                     x += stride)
                {
                    Ray ray =
                        camera.ViewportPointToRay(
                            new Vector3(
                                (x + 0.5f) /
                                width,
                                (y + 0.5f) /
                                height,
                                0f));
                    if (!TryIntersectGround(
                            ray,
                            stageHalfExtent,
                            out Vector3 groundPoint))
                    {
                        continue;
                    }
                    if (groundPoint.x >=
                            subjectEnvelope.min.x -
                            0.05f &&
                        groundPoint.x <=
                            subjectEnvelope.max.x +
                            0.05f &&
                        groundPoint.z >=
                            subjectEnvelope.min.z -
                            0.05f &&
                        groundPoint.z <=
                            subjectEnvelope.max.z +
                            0.05f)
                    {
                        continue;
                    }

                    int index = y * width + x;
                    float shadowedLuma =
                        Luminance(
                            withShadow[index]);
                    float unshadowedLuma =
                        Luminance(
                            withoutShadow[index]);
                    float darkening =
                        unshadowedLuma -
                        shadowedLuma;
                    groundSamples++;
                    if (darkening <= 0.008f)
                        continue;

                    darkenedSamples++;
                    darkeningTotal += darkening;
                    maximumDarkening =
                        Mathf.Max(
                            maximumDarkening,
                            darkening);
                }
            }

            if (groundSamples < 64)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus shadow proof could not sample enough visible game ground.");
            }
            int minimumDarkened =
                Mathf.Max(
                    4,
                    groundSamples / 1500);
            if (darkenedSamples <
                    minimumDarkened ||
                maximumDarkening < 0.015f)
            {
                throw new InvalidOperationException(
                    "Voxel Preview Focus game ground showed no measurable subject shadow.");
            }

            return new ShadowProofEvidence(
                groundSamples,
                darkenedSamples,
                (float)(
                    darkeningTotal /
                    darkenedSamples),
                maximumDarkening);
        }

        private static bool TryIntersectGround(
            Ray ray,
            float stageHalfExtent,
            out Vector3 point)
        {
            point = default;
            if (Mathf.Abs(ray.direction.y) <=
                0.000001f)
            {
                return false;
            }

            float distance =
                -ray.origin.y /
                ray.direction.y;
            if (distance <= 0f)
                return false;

            point =
                ray.origin +
                ray.direction * distance;
            const float edgeMargin = 0.05f;
            return
                Mathf.Abs(point.x) <=
                    stageHalfExtent -
                    edgeMargin &&
                Mathf.Abs(point.z) <=
                    stageHalfExtent -
                    edgeMargin;
        }

        private static float Luminance(
            Color32 color)
        {
            return
                (0.2126f * color.r +
                 0.7152f * color.g +
                 0.0722f * color.b) /
                255f;
        }

        private static void WriteCaptureEvidence(
            Texture2D shadowed,
            Texture2D unshadowed)
        {
            string root =
                Path.GetDirectoryName(
                    Application.dataPath) ??
                throw new InvalidOperationException(
                    "Unity project root unavailable.");
            string directory =
                Path.Combine(
                    root,
                    "Library",
                    "VoxelStorePreview");
            Directory.CreateDirectory(directory);
            File.WriteAllBytes(
                Path.Combine(
                    directory,
                    "voxel-preview-focus-shadowed.png"),
                shadowed.EncodeToPNG());
            File.WriteAllBytes(
                Path.Combine(
                    directory,
                    "voxel-preview-focus-unshadowed.png"),
                unshadowed.EncodeToPNG());
        }

        private void Cleanup()
        {
            if (_stage != null &&
                _stage.KeyLight != null)
            {
                _stage.KeyLight.shadows =
                    _originalShadows;
            }
            if (_camera != null)
            {
                _camera.targetTexture =
                    _originalTarget;
            }
            if (_controller != null)
            {
                _controller.SetReferenceVisible(
                    _originalReferenceVisible);
            }
            Time.timeScale = _originalTimeScale;

            if (_shadowed != null)
                Destroy(_shadowed);
            if (_unshadowed != null)
                Destroy(_unshadowed);
            if (_renderTexture != null)
            {
                _renderTexture.Release();
                Destroy(_renderTexture);
            }
        }
    }
}
