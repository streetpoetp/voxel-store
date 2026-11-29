using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Player;
using UnityEngine;

namespace VoxelStore.Preview.Editor
{
    public static class RuntimeModelReviewerPlayerCompile
    {
        public static void CompileAndroidScriptsForBatch()
        {
            try
            {
                if (!BuildPipeline.IsBuildTargetSupported(
                        BuildTargetGroup.Android,
                        BuildTarget.Android))
                {
                    throw new InvalidOperationException(
                        "Unity Android build support is not installed.");
                }

                RuntimeModelReviewerCommand.PrepareForBatch();

                string projectRoot =
                    Path.GetDirectoryName(Application.dataPath) ??
                    throw new InvalidOperationException(
                        "Unity project root is unavailable.");
                string output = Path.Combine(
                    projectRoot,
                    "Library",
                    "VoxelStorePreview",
                    "AndroidPlayerScripts");
                if (Directory.Exists(output))
                    Directory.Delete(output, true);
                Directory.CreateDirectory(output);

                var settings =
                    new ScriptCompilationSettings
                    {
                        group = BuildTargetGroup.Android,
                        target = BuildTarget.Android,
                        subtarget = 0,
                        options =
                            ScriptCompilationOptions.None,
                        extraScriptingDefines =
                            Array.Empty<string>()
                    };

                ScriptCompilationResult result =
                    PlayerBuildInterface.CompilePlayerScripts(
                        settings,
                        output);
                var assemblies = result.assemblies;
                if (assemblies == null)
                    throw new InvalidOperationException(
                        "Android Player script compilation returned no assembly collection.");
                bool hasReviewer =
                    assemblies.Any(path =>
                        string.Equals(
                            Path.GetFileName(path),
                            "VoxelStore.Preview.Runtime.dll",
                            StringComparison.OrdinalIgnoreCase));
                if (!hasReviewer)
                {
                    throw new InvalidOperationException(
                        "Android Player script compilation omitted VoxelStore.Preview.Runtime.dll.");
                }

                string reportDirectory = Path.Combine(
                    projectRoot,
                    "Library",
                    "VoxelStorePreview");
                Directory.CreateDirectory(reportDirectory);
                File.WriteAllText(
                    Path.Combine(
                        reportDirectory,
                        "runtime-model-reviewer-android-scripts.json"),
                    JsonUtility.ToJson(
                        new AndroidCompileReport
                        {
                            Target = BuildTarget.Android.ToString(),
                            AssemblyCount = assemblies.Count,
                            ReviewerAssemblyPresent = hasReviewer,
                            OutputDirectory = output
                        },
                        true));

                Debug.Log(
                    "VOXEL_RUNTIME_MODEL_REVIEWER_ANDROID_SCRIPTS_PASS");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
                return;
            }

            EditorApplication.Exit(0);
        }

        [Serializable]
        private sealed class AndroidCompileReport
        {
            public string Target;
            public int AssemblyCount;
            public bool ReviewerAssemblyPresent;
            public string OutputDirectory;
        }
    }
}
