using Hero.Build.Editor;
using UnityEditor;

namespace VoxelStore.Preview.Editor
{
    internal static class RuntimeModelReviewerBuild
    {
        internal static PlayerBuildRequest CreateAndroidRequest() =>
            new PlayerBuildRequest(
                BuildTarget.Android,
                GameBuildMode.Development,
                GameApplicationProfile.Production,
                PlayerReleaseStage.Working,
                PlayerStartupStrategy.Direct,
                PlayerArtifactKind.AndroidApk,
                overrides: new PlayerBuildOverrides(
                    companyName: "Hero Studio",
                    productName: "VoxelStoreModelReviewer",
                    applicationId: "com.herostudio.voxelstore.preview"));

        [MenuItem(
            "Voxel Store/Build Model Reviewer/Android APK")]
        private static void BuildAndroid()
        {
            RuntimeModelReviewerCommand.PrepareForBatch();
            GameBuildRunner.Build(CreateAndroidRequest());
        }
    }
}
