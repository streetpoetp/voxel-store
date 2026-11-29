using System;
using System.IO;
using System.Linq;
using Hero.Camera.Control;
using Hero.Voxel.Render.Runtime.Unity;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using VoxelStore.Preview.Runtime;

namespace VoxelStore.Preview.Editor
{
    [InitializeOnLoad]
    public static class VoxelPreviewGridProofRunner
    {
        private const string RunKey =
            "VoxelStore.Preview.UnifiedGridProof.Run";
        private const string StartedKey =
            "VoxelStore.Preview.UnifiedGridProof.Started";
        private const string ResultKey =
            "VoxelStore.Preview.UnifiedGridProof.Result";
        private const string ErrorKey =
            "VoxelStore.Preview.UnifiedGridProof.Error";

        static VoxelPreviewGridProofRunner()
        {
            EditorApplication.update -= Poll;
            EditorApplication.update += Poll;
        }

        public static void RunFromCommandLine()
        {
            try
            {
                if (EditorApplication.isPlaying)
                    throw new InvalidOperationException(
                        "Voxel Preview Grid proof must start outside Play Mode.");

                VoxelPreviewCommand.PrepareForBatch();
                EditorSceneManager.OpenScene(
                    VoxelPreviewPaths.Scene,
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
                ClearSessionState();
                EditorApplication.Exit(1);
            }
        }

        private static void Poll()
        {
            if (!SessionState.GetBool(RunKey, false))
                return;

            if (EditorApplication.isPlaying)
            {
                if (SessionState.GetBool(StartedKey, false))
                    return;

                VoxelPreviewController controller =
                    UnityEngine.Object.FindFirstObjectByType<
                        VoxelPreviewController>();
                if (controller == null)
                    return;

                try
                {
                    controller.InitializeIfNeeded();
                }
                catch (Exception exception)
                {
                    Fail(exception);
                    return;
                }

                if (!controller.IsInitialized ||
                    controller.Mode != VoxelPreviewMode.Grid ||
                    controller.GridPresenter == null)
                    return;

                SessionState.SetBool(StartedKey, true);
                RunProofInPlayMode(controller);
                return;
            }

            string result =
                SessionState.GetString(ResultKey, string.Empty);
            if (string.IsNullOrWhiteSpace(result))
                return;

            string error =
                SessionState.GetString(ErrorKey, string.Empty);
            bool success = string.Equals(
                result,
                "success",
                StringComparison.Ordinal);
            ClearSessionState();

            if (!success &&
                !string.IsNullOrWhiteSpace(error))
                Debug.LogError(error);

            EditorApplication.Exit(success ? 0 : 1);
        }

        private static void RunProofInPlayMode(
            VoxelPreviewController controller)
        {
            try
            {
                PreviewPlanContract plan =
                    PreviewPlanClient.Load();
                ValidateSharedInfrastructure(controller);
                ValidateGrid(plan, controller);
                ValidateSelectionAndTransition(controller);
                WriteReport(plan, controller);

                SessionState.SetString(
                    ResultKey,
                    "success");
                Debug.Log(
                    "VOXEL_PREVIEW_GRID_PROOF_PASS");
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
                EditorApplication.isPlaying = false;
            }
        }

        private static void ValidateSharedInfrastructure(
            VoxelPreviewController controller)
        {
            if (UnityEngine.Object.FindObjectsByType<
                    VoxelPreviewController>(
                    FindObjectsSortMode.None).Length != 1 ||
                UnityEngine.Object.FindObjectsByType<
                    VoxelRenderWorld>(
                    FindObjectsSortMode.None).Length != 1 ||
                UnityEngine.Object.FindObjectsByType<
                    OrbitCameraControl>(
                    FindObjectsSortMode.None).Length != 1 ||
                UnityEngine.Object.FindObjectsByType<
                    VoxelPreviewGameStage>(
                    FindObjectsSortMode.None).Length != 1 ||
                UnityEngine.Object.FindObjectsByType<
                    VoxelPreviewSpatialReference>(
                    FindObjectsSortMode.None).Length != 1)
            {
                throw new InvalidOperationException(
                    "Unified preview must own exactly one controller, render world, Hero Camera, game stage, and spatial reference.");
            }

            if (controller.Mode != VoxelPreviewMode.Grid)
                throw new InvalidOperationException(
                    "Unified preview must start in Grid mode.");
            if (controller.CameraControl?.targetCamera == null)
                throw new InvalidOperationException(
                    "Unified preview has no runtime camera.");
            if (controller.CameraControl.Projection !=
                OrbitCameraProjection.Orthographic)
            {
                throw new InvalidOperationException(
                    "Unified Grid must start with the shared orthographic preview camera.");
            }
            if (controller.FitCount <= 0)
            {
                throw new InvalidOperationException(
                    "Unified Grid did not fit the shared preview camera to combined content bounds.");
            }
            if (controller.GameStage == null ||
                controller.SpatialReference == null)
                throw new InvalidOperationException(
                    "Unified preview environment is incomplete.");
        }

        private static void ValidateGrid(
            PreviewPlanContract plan,
            VoxelPreviewController controller)
        {
            VoxelPreviewGridPresenter grid =
                controller.GridPresenter ??
                throw new InvalidOperationException(
                    "Grid presenter is unavailable.");

            string[] expectedIds =
                plan.Units.Select(x => x.Id).ToArray();
            if (!expectedIds.SequenceEqual(
                    grid.EntryIds,
                    StringComparer.Ordinal))
            {
                throw new InvalidOperationException(
                    "Grid identity/order differs from preview plan.");
            }

            int avatarCount = plan.Units.Count(x =>
                string.Equals(
                    x.Kind,
                    "avatar",
                    StringComparison.Ordinal));
            int equipmentCount = plan.Units.Count(x =>
                string.Equals(
                    x.Kind,
                    "equipment",
                    StringComparison.Ordinal));
            int expectedCarried =
                avatarCount * Math.Min(2, equipmentCount);
            if (grid.CarriedEquipmentCount !=
                expectedCarried)
            {
                throw new InvalidOperationException(
                    "Grid carried-equipment count mismatch. expected=" +
                    expectedCarried +
                    " actual=" +
                    grid.CarriedEquipmentCount);
            }

            int expectedInstances =
                plan.Units.Length + expectedCarried;
            if (grid.RenderInstanceCount != expectedInstances ||
                controller.World.InstanceCount != expectedInstances)
            {
                throw new InvalidOperationException(
                    "Grid render-instance count mismatch.");
            }
            if (grid.Tracks.Count != expectedInstances)
                throw new InvalidOperationException(
                    "Grid track count mismatch.");
            if (VoxelPreviewGridLayout.CountXZOverlaps(
                    grid.WorldBounds) != 0)
            {
                throw new InvalidOperationException(
                    "Grid contains overlapping model bounds.");
            }
            if (grid.SubmittedPartCount <= 0)
                throw new InvalidOperationException(
                    "Grid submitted no voxel parts.");
            if (UnityEngine.Object.FindObjectsByType<Collider>(
                    FindObjectsSortMode.None).Length != 0)
            {
                throw new InvalidOperationException(
                    "Unified Grid must not add collider selection hosts.");
            }

            foreach (VoxelRenderInstance instance in
                     grid.Instances)
            {
                if (!grid.TryGetModelId(
                        instance,
                        out string modelId) ||
                    string.IsNullOrWhiteSpace(modelId))
                {
                    throw new InvalidOperationException(
                        "Every live Grid instance must map to one grid-entry model id.");
                }
            }
        }

        private static void ValidateSelectionAndTransition(
            VoxelPreviewController controller)
        {
            VoxelPreviewGridPresenter grid =
                controller.GridPresenter;
            if (!TrySelectThroughProviderRay(
                    controller,
                    grid,
                    out string selectedId))
            {
                throw new InvalidOperationException(
                    "Provider-backed Grid ray selection found no rendered model.");
            }

            if (!string.Equals(
                    controller.State.SelectedModelId,
                    selectedId,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Grid selection did not become shared preview state.");
            }

            controller.EnterFocus();
            if (controller.Mode != VoxelPreviewMode.Focus ||
                controller.GridPresenter != null ||
                controller.FocusPresenter == null ||
                !string.Equals(
                    controller.CurrentModelId,
                    selectedId,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Grid -> Focus did not preserve selected model identity.");
            }

            controller.EnterGrid();
            if (controller.Mode != VoxelPreviewMode.Grid ||
                controller.GridPresenter == null ||
                controller.FocusPresenter != null ||
                !string.Equals(
                    controller.State.SelectedModelId,
                    selectedId,
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Focus -> Grid did not preserve selected model identity.");
            }
        }

        private static bool TrySelectThroughProviderRay(
            VoxelPreviewController controller,
            VoxelPreviewGridPresenter grid,
            out string selectedId)
        {
            selectedId = string.Empty;

            foreach (VoxelRenderInstance instance in
                     grid.Instances)
            {
                var assembly = instance.Assembly;
                for (int partIndex = 0;
                     partIndex < assembly.PartCount;
                     partIndex++)
                {
                    var part =
                        assembly.GetPart(partIndex);
                    if (part.Mesh == null)
                        continue;

                    Bounds partBounds =
                        TransformBounds(
                            part.Mesh.bounds,
                            instance.GetPartWorldMatrix(
                                partIndex));
                    Ray ray =
                        new Ray(
                            partBounds.center -
                            Vector3.right *
                            (partBounds.extents.x + 1f),
                            Vector3.right);

                    if (!grid.TryPick(
                            ray,
                            out string pickedId))
                        continue;
                    if (!controller.TrySelectGrid(ray))
                        continue;

                    selectedId =
                        controller.State.SelectedModelId;
                    return string.Equals(
                        selectedId,
                        pickedId,
                        StringComparison.Ordinal);
                }
            }
            return false;
        }

        private static Bounds TransformBounds(
            Bounds localBounds,
            Matrix4x4 matrix)
        {
            Vector3 center =
                matrix.MultiplyPoint3x4(
                    localBounds.center);
            Vector3 extents =
                localBounds.extents;
            Vector3 axisX =
                matrix.MultiplyVector(
                    new Vector3(
                        extents.x,
                        0f,
                        0f));
            Vector3 axisY =
                matrix.MultiplyVector(
                    new Vector3(
                        0f,
                        extents.y,
                        0f));
            Vector3 axisZ =
                matrix.MultiplyVector(
                    new Vector3(
                        0f,
                        0f,
                        extents.z));
            Vector3 worldExtents =
                Abs(axisX) +
                Abs(axisY) +
                Abs(axisZ);
            return new Bounds(
                center,
                worldExtents * 2f);
        }

        private static Vector3 Abs(Vector3 value) =>
            new Vector3(
                Mathf.Abs(value.x),
                Mathf.Abs(value.y),
                Mathf.Abs(value.z));

        private static void WriteReport(
            PreviewPlanContract plan,
            VoxelPreviewController controller)
        {
            VoxelPreviewGridPresenter grid =
                controller.GridPresenter;
            string projectRoot =
                Path.GetDirectoryName(Application.dataPath) ??
                throw new InvalidOperationException(
                    "Unity project root could not be resolved.");
            string reportDirectory =
                Path.Combine(
                    projectRoot,
                    "Library",
                    "VoxelStorePreview");
            Directory.CreateDirectory(reportDirectory);

            var report =
                new RuntimeGridProofReport
                {
                    PlanCount = plan.Units.Length,
                    GridCount = grid.EntryIds.Count,
                    RenderInstanceCount =
                        grid.RenderInstanceCount,
                    SelectionHostCount = 0,
                    ColliderCount =
                        UnityEngine.Object
                            .FindObjectsByType<Collider>(
                                FindObjectsSortMode.None)
                            .Length,
                    DelegatedTrackCount =
                        grid.Tracks.Count,
                    CarriedEquipmentCount =
                        grid.CarriedEquipmentCount,
                    OverlapCount =
                        VoxelPreviewGridLayout
                            .CountXZOverlaps(
                                grid.WorldBounds),
                    SubmittedPartCount =
                        grid.SubmittedPartCount,
                    Projection =
                        controller.CameraControl
                            .Projection.ToString(),
                    FitCount =
                        controller.FitCount,
                    SelectedModelId =
                        controller.State
                            .SelectedModelId,
                    UnitIds =
                        grid.EntryIds.ToArray()
                };

            File.WriteAllText(
                Path.Combine(
                    reportDirectory,
                    "runtime-grid-report.json"),
                JsonUtility.ToJson(report, true));
        }

        private static void Fail(Exception exception)
        {
            Debug.LogException(exception);
            SessionState.SetString(
                ResultKey,
                "failure");
            SessionState.SetString(
                ErrorKey,
                exception.ToString());
            EditorApplication.isPlaying = false;
        }

        private static void ClearSessionState()
        {
            SessionState.EraseBool(RunKey);
            SessionState.EraseBool(StartedKey);
            SessionState.EraseString(ResultKey);
            SessionState.EraseString(ErrorKey);
        }

        [Serializable]
        private sealed class RuntimeGridProofReport
        {
            public int PlanCount;
            public int GridCount;
            public int RenderInstanceCount;
            public int SelectionHostCount;
            public int ColliderCount;
            public int DelegatedTrackCount;
            public int CarriedEquipmentCount;
            public int OverlapCount;
            public int SubmittedPartCount;
            public string Projection;
            public int FitCount;
            public string SelectedModelId;
            public string[] UnitIds;
        }
    }
}
