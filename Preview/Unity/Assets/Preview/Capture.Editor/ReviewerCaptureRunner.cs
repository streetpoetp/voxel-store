using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Hero.Consumer.Editor;
using UnityEditor;
using UnityEngine;
using VoxelStore.Preview.Editor;
using VoxelStore.Preview.Runtime;

namespace VoxelStore.Preview.Capture.Editor
{
    [InitializeOnLoad]
    public static class ReviewerCaptureRunner
    {
        private const string RunKey =
            "VoxelStore.ReviewerCapture.Run";
        private const string StartedKey =
            "VoxelStore.ReviewerCapture.Started";
        private const string ResultKey =
            "VoxelStore.ReviewerCapture.Result";
        private const string ErrorKey =
            "VoxelStore.ReviewerCapture.Error";
        private const string ReviewAssetIdsKey =
            "VoxelStore.ReviewerCapture.ReviewAssetIds";
        private const string OutputDirectory =
            "Library/Capture/ModelReviewer";
        private const string CandidateEnvironment =
            "VOXEL_STORE_PREVIEW_CANDIDATES";

        static ReviewerCaptureRunner()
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
                        "Model reviewer capture must start outside Play Mode.");
                }

                string projectRoot =
                    Path.GetDirectoryName(Application.dataPath) ??
                    throw new InvalidOperationException(
                        "Preview project root could not be resolved.");
                string outputRoot = Path.Combine(
                    projectRoot,
                    OutputDirectory.Replace(
                        '/',
                        Path.DirectorySeparatorChar));
                if (Directory.Exists(outputRoot))
                    Directory.Delete(outputRoot, recursive: true);
                Directory.CreateDirectory(outputRoot);

                string[] candidateIds = ReadCandidateIds();
                if (candidateIds.Length == 0)
                {
                    throw new InvalidOperationException(
                        "Model reviewer capture requires at least one explicit candidate asset id.");
                }

                SessionState.SetBool(RunKey, true);
                SessionState.SetBool(StartedKey, false);
                SessionState.SetString(ResultKey, string.Empty);
                SessionState.SetString(ErrorKey, string.Empty);
                SessionState.SetString(
                    ReviewAssetIdsKey,
                    string.Join(";", candidateIds));
                VoxelPreviewCommand.OpenCandidates(candidateIds);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                ClearSessionState();
                EditorApplication.Exit(1);
            }
        }

        private static string[] ReadCandidateIds()
        {
            string raw =
                Environment.GetEnvironmentVariable(
                    CandidateEnvironment) ??
                string.Empty;
            return raw
                .Split(
                    new[] { ';' },
                    StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x.Length != 0)
                .Distinct(StringComparer.Ordinal)
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToArray();
        }

        private static void Poll()
        {
            if (!SessionState.GetBool(RunKey, false))
                return;

            if (EditorApplication.isPlaying)
            {
                if (!SessionState.GetBool(
                        StartedKey,
                        false))
                {
                    SessionState.SetBool(
                        StartedKey,
                        true);
                    _ = CaptureAllAsync();
                }
                return;
            }

            string result =
                SessionState.GetString(
                    ResultKey,
                    string.Empty);
            if (string.IsNullOrWhiteSpace(result))
                return;

            string error =
                SessionState.GetString(
                    ErrorKey,
                    string.Empty);
            ClearSessionState();
            bool success = string.Equals(
                result,
                "success",
                StringComparison.Ordinal);
            if (!success &&
                !string.IsNullOrWhiteSpace(error))
                Debug.LogError(error);
            EditorApplication.Exit(success ? 0 : 1);
        }

        private static async Task CaptureAllAsync()
        {
            Exception failure = null;
            try
            {
                VoxelPreviewController controller =
                    UnityEngine.Object.FindFirstObjectByType<
                        VoxelPreviewController>() ??
                    throw new InvalidOperationException(
                        "Model reviewer capture could not find the runtime reviewer controller.");
                controller.InitializeIfNeeded();

                string[] candidateIds =
                    SessionState.GetString(
                            ReviewAssetIdsKey,
                            string.Empty)
                        .Split(
                            new[] { ';' },
                            StringSplitOptions.RemoveEmptyEntries)
                        .OrderBy(
                            id => id,
                            StringComparer.Ordinal)
                        .ToArray();

                foreach (string candidateId in candidateIds)
                {
                    controller.EnterGrid();
                    controller.SelectGridModel(candidateId);
                    if (!string.Equals(
                            controller.State.SelectedModelId,
                            candidateId,
                            StringComparison.Ordinal))
                    {
                        throw new InvalidOperationException(
                            "Model reviewer capture candidate is not present in the current catalog: " +
                            candidateId);
                    }

                    controller.EnterFocus();
                    if (controller.Mode != VoxelPreviewMode.Focus ||
                        !string.Equals(
                            controller.CurrentModelId,
                            candidateId,
                            StringComparison.Ordinal))
                    {
                        throw new InvalidOperationException(
                            "Model reviewer failed to focus candidate: " +
                            candidateId);
                    }

                    controller.FitCurrent();
                    controller.World.SubmitNow();
                    await GameViewCapture.CaptureAsync(
                        OutputDirectory,
                        candidateId + "__reviewer__focus",
                        stableFrames: 2);
                }
            }
            catch (Exception exception)
            {
                failure = exception;
                Debug.LogException(exception);
            }
            finally
            {
                SessionState.SetString(
                    ResultKey,
                    failure == null
                        ? "success"
                        : "failure");
                SessionState.SetString(
                    ErrorKey,
                    failure?.ToString() ??
                    string.Empty);
                EditorApplication.isPlaying = false;
            }
        }

        private static void ClearSessionState()
        {
            SessionState.EraseBool(RunKey);
            SessionState.EraseBool(StartedKey);
            SessionState.EraseString(ResultKey);
            SessionState.EraseString(ErrorKey);
            SessionState.EraseString(ReviewAssetIdsKey);
        }
    }
}
