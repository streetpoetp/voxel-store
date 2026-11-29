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

namespace VoxelStore.Preview.Editor
{
    [InitializeOnLoad]
    public static class RuntimeModelReviewerProofRunner
    {
        private const string RunKey =
            "VoxelStore.Preview.ModelReviewerProof.Run";
        private const string StartedKey =
            "VoxelStore.Preview.ModelReviewerProof.Started";
        private const string ResultKey =
            "VoxelStore.Preview.ModelReviewerProof.Result";
        private const string ErrorKey =
            "VoxelStore.Preview.ModelReviewerProof.Error";

        static RuntimeModelReviewerProofRunner()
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

                RuntimeModelReviewerCommand.PrepareForBatch();
                EditorSceneManager.OpenScene(
                    RuntimeModelReviewerPaths.Scene,
                    OpenSceneMode.Single);

                SessionState.SetBool(RunKey, true);
                SessionState.SetBool(StartedKey, false);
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
            Exception failure = null;
            try
            {
                RuntimeModelReviewerController controller =
                    UnityEngine.Object.FindFirstObjectByType<
                        RuntimeModelReviewerController>();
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
                        "Reviewer shell did not create its runtime components.");
                }

                controller.InitializeIfNeeded();
                ValidateUi(document);
                world.SubmitNow();
                if (world.SubmittedPartCount <= 0)
                {
                    throw new InvalidOperationException(
                        "Reviewer submitted no voxel parts.");
                }
                if (!controller.IsInitialized ||
                    string.IsNullOrWhiteSpace(
                        controller.CurrentModelId) ||
                    string.IsNullOrWhiteSpace(
                        controller.CurrentClipName))
                {
                    throw new InvalidOperationException(
                        "Reviewer did not realize the prepared current subject.");
                }

                Matrix4x4 stationary =
                    controller.Session.SubjectWorldMatrix;
                bool autoplay = controller.AutoplayClips;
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
                if (controller.AutoplayClips != autoplay ||
                    controller.AutoNextModel != autoNext)
                {
                    throw new InvalidOperationException(
                        "Manual Hero Camera interaction changed autoplay state.");
                }

                ValidateProjectionSwitch(controller);
                ValidateClipPreservesCamera(controller);
                ValidateModelChangeFits(controller);
                ValidateFitAndKeyboard(controller);
                ValidateEquipmentContext(controller);
                ValidateAutoplay(controller);

                world.SubmitNow();
                if (world.SubmittedPartCount <= 0 ||
                    world.InstanceCount <= 0)
                {
                    throw new InvalidOperationException(
                        "Reviewer lost render submission after interaction.");
                }

                WriteReport(controller, world);
                SessionState.SetString(ResultKey, "success");
            }
            catch (Exception exception)
            {
                failure = exception;
                Debug.LogException(exception);
                SessionState.SetString(ResultKey, "failure");
                SessionState.SetString(
                    ErrorKey,
                    exception.ToString());
            }
            finally
            {
                EditorApplication.isPlaying = false;
            }

            if (failure == null)
            {
                Debug.Log(
                    "VOXEL_RUNTIME_MODEL_REVIEWER_PROOF_PASS");
            }
        }

        private static void ValidateUi(
            UIDocument document)
        {
            if (document.panelSettings == null)
            {
                throw new InvalidOperationException(
                    "Reviewer UIDocument has no PanelSettings and cannot render.");
            }

            VisualElement root =
                document.rootVisualElement;
            if (root.panel == null)
            {
                throw new InvalidOperationException(
                    "Reviewer UI tree is not attached to a runtime panel.");
            }
            string[] buttons =
            {
                "previous-model",
                "next-model",
                "previous-clip",
                "next-clip",
                "projection",
                "fit",
                "context"
            };
            for (int i = 0; i < buttons.Length; i++)
            {
                if (root.Q<Button>(buttons[i]) == null)
                {
                    throw new InvalidOperationException(
                        "Reviewer UI is missing button: " +
                        buttons[i]);
                }
            }
            if (root.Q<Toggle>("autoplay-clips") == null ||
                root.Q<Toggle>("auto-next-model") == null)
            {
                throw new InvalidOperationException(
                    "Reviewer UI is missing autoplay controls.");
            }
        }

        private static void ValidateProjectionSwitch(
            RuntimeModelReviewerController controller)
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

            controller.ToggleProjection();

            if (camera.Projection == before)
            {
                throw new InvalidOperationException(
                    "Projection toggle did not switch mode.");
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
        }

        private static void ValidateClipPreservesCamera(
            RuntimeModelReviewerController controller)
        {
            CameraState camera =
                CameraState.Capture(controller.CameraControl);
            int fitCount = controller.FitCount;
            string clip = controller.CurrentClipName;

            controller.NextClip();

            if (string.Equals(
                    clip,
                    controller.CurrentClipName,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Next clip did not change selection.");
            }
            if (controller.FitCount != fitCount)
            {
                throw new InvalidOperationException(
                    "Clip-only navigation triggered auto-fit.");
            }
            camera.RequireSame(
                controller.CameraControl,
                "Clip-only navigation changed the camera.");
        }

        private static void ValidateModelChangeFits(
            RuntimeModelReviewerController controller)
        {
            string model = controller.CurrentModelId;
            int fitCount = controller.FitCount;

            controller.NextModel();

            if (string.Equals(
                    model,
                    controller.CurrentModelId,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Next model did not change selection.");
            }
            if (controller.FitCount <= fitCount)
            {
                throw new InvalidOperationException(
                    "Model change did not auto-fit.");
            }
        }

        private static void ValidateFitAndKeyboard(
            RuntimeModelReviewerController controller)
        {
            int fit = controller.FitCount;
            controller.HandleViewportClick(2);
            if (controller.FitCount != fit + 1)
            {
                throw new InvalidOperationException(
                    "Double-click Fit did not use the normal fit path.");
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

            string clip = controller.CurrentClipName;
            if (!controller.HandleNavigationKey(
                    KeyCode.RightArrow) ||
                string.Equals(
                    clip,
                    controller.CurrentClipName,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Right arrow did not navigate clips.");
            }
            if (!controller.HandleNavigationKey(
                    KeyCode.LeftArrow) ||
                !string.Equals(
                    clip,
                    controller.CurrentClipName,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Left arrow did not restore the prior clip.");
            }
        }

        private static void ValidateEquipmentContext(
            RuntimeModelReviewerController controller)
        {
            const int MaxNavigation = 128;
            int steps = 0;
            while (controller.Session.Model.Kind !=
                   RuntimeReviewerModelKind.Equipment)
            {
                controller.NextModel();
                steps++;
                if (steps > MaxNavigation)
                {
                    throw new InvalidOperationException(
                        "Reviewer catalog contains no equipment model.");
                }
            }

            if (!controller.Session.Model.SupportsMountedContext)
            {
                throw new InvalidOperationException(
                    "Prepared equipment lacks deterministic mounted context.");
            }
            RuntimeReviewerContext before =
                controller.CurrentContext;
            controller.ToggleContext();
            if (controller.CurrentContext == before)
            {
                throw new InvalidOperationException(
                    "Mounted/isolated equipment context did not switch.");
            }
            controller.ToggleContext();
            if (controller.CurrentContext != before)
            {
                throw new InvalidOperationException(
                    "Equipment context did not round-trip.");
            }
        }

        private static void ValidateAutoplay(
            RuntimeModelReviewerController controller)
        {
            controller.SetAutoplayClips(true);
            controller.SetAutoNextModel(true);
            string model = controller.CurrentModelId;
            string clip = controller.CurrentClipName;
            var selected =
                controller.Session.ActiveTrack.SelectedClip;
            float delta =
                selected.Loop
                    ? selected.Duration * 2f + 0.01f
                    : selected.Duration + 0.41f;

            controller.Tick(delta);

            if (string.Equals(
                    model,
                    controller.CurrentModelId,
                    StringComparison.Ordinal) &&
                string.Equals(
                    clip,
                    controller.CurrentClipName,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Autoplay did not advance after the configured clip interval.");
            }

            controller.SetAutoplayClips(false);
            string frozenModel = controller.CurrentModelId;
            string frozenClip = controller.CurrentClipName;
            controller.Tick(100f);
            if (!string.Equals(
                    frozenModel,
                    controller.CurrentModelId,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    frozenClip,
                    controller.CurrentClipName,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Disabled autoplay still changed model/clip selection.");
            }
            controller.SetAutoplayClips(true);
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
            RuntimeModelReviewerController controller,
            VoxelRenderWorld world)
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
            var report = new ReviewerProofReport
            {
                ModelId = controller.CurrentModelId,
                ClipName = controller.CurrentClipName,
                Context = controller.CurrentContext.ToString(),
                Projection =
                    controller.CameraControl.Projection.ToString(),
                FitCount = controller.FitCount,
                InstanceCount = world.InstanceCount,
                SubmittedPartCount = world.SubmittedPartCount,
                AutoplayClips = controller.AutoplayClips,
                AutoNextModel = controller.AutoNextModel
            };
            File.WriteAllText(
                Path.Combine(
                    directory,
                    "runtime-model-reviewer-report.json"),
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

        private static void ClearState()
        {
            SessionState.EraseBool(RunKey);
            SessionState.EraseBool(StartedKey);
            SessionState.EraseString(ResultKey);
            SessionState.EraseString(ErrorKey);
        }

        [Serializable]
        private sealed class ReviewerProofReport
        {
            public string ModelId;
            public string ClipName;
            public string Context;
            public string Projection;
            public int FitCount;
            public int InstanceCount;
            public int SubmittedPartCount;
            public bool AutoplayClips;
            public bool AutoNextModel;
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
}
