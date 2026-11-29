using System;
using UnityEditor;

namespace VoxelStore.Preview.Editor
{
    internal static class RuntimeModelReviewerBuild
    {
        internal static BuildPlayerOptions PrepareAndroidOptions(
            string outputPath)
        {
            RuntimeModelReviewerCommand.PrepareForBatch();
            return CreateAndroidOptions(outputPath);
        }

        internal static BuildPlayerOptions CreateAndroidOptions(
            string outputPath)
        {
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                throw new ArgumentException(
                    "Android reviewer output path is required.",
                    nameof(outputPath));
            }

            return new BuildPlayerOptions
            {
                scenes = new[]
                {
                    RuntimeModelReviewerPaths.Scene
                },
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.Development
            };
        }

        [MenuItem(
            "Voxel Store/Build Model Reviewer/Android APK...")]
        private static void BuildAndroid()
        {
            string output =
                EditorUtility.SaveFilePanel(
                    "Build Voxel Store Model Reviewer",
                    string.Empty,
                    "VoxelStoreModelReviewer",
                    "apk");
            if (string.IsNullOrWhiteSpace(output))
                return;

            BuildPipeline.BuildPlayer(
                PrepareAndroidOptions(output));
        }
    }
}
