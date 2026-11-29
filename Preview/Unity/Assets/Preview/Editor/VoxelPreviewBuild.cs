using Hero.Build.Editor;
using UnityEditor;

namespace VoxelStore.Preview.Editor
{
    internal static class VoxelPreviewBuild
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
                    productName: "VoxelStorePreview",
                    applicationId: "com.herostudio.voxelstore.preview"));

        [MenuItem(
            "Voxel Store/Build Preview/Android APK")]
        private static void BuildAndroid()
        {
            VoxelPreviewCommand.PrepareForBatch();
            GameBuildRunner.Build(CreateAndroidRequest());
        }
    }
}
