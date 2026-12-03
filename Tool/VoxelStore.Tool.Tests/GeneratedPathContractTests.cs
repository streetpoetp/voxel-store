using VoxelStore.Tool;

internal static class GeneratedPathContractTests
{
    internal static void Run(string repositoryRoot)
    {
        string root = Path.Combine(
            Path.GetTempPath(),
            "voxel-store-generated-path-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            string toolchain = Path.Combine(root, "toolchain");
            Directory.CreateDirectory(toolchain);
            File.Copy(
                Path.Combine(repositoryRoot, "toolchain", "hero-voxel.lock.yaml"),
                Path.Combine(toolchain, "hero-voxel.lock.yaml"));
            string providerRoot =
                Path.Combine(repositoryRoot, "Dependencies", "hero-studio");

            VerifyAsset(root, providerRoot, "FixtureStatic01", animated: false);
            VerifyAsset(root, providerRoot, "FixtureAnimated01", animated: true);
            Console.WriteLine(
                "PASS: generated output is model-local, deterministic, and Source-preserving");
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static void VerifyAsset(
        string repositoryRoot,
        string providerRoot,
        string modelName,
        bool animated)
    {
        string assetRoot = Path.Combine(
            repositoryRoot,
            "Assets",
            "Avatars",
            modelName);
        string sourceRoot = Path.Combine(assetRoot, "Source");
        Directory.CreateDirectory(sourceRoot);
        string sourceBase = Path.Combine(sourceRoot, modelName);
        string specPath = sourceBase + ".voxel.yaml";
        string palettePath = sourceBase + ".palette.yaml";
        string manifestPath = Path.Combine(assetRoot, "asset.yaml");
        string animation = animated
            ? """
              animations:
                - clip: Idle.Test
                  family: Idle
                  duration: 1
                  loop: true
                  tracks:
                    - part: Body
                      position:
                        keys:
                          - { time: 0, value: [0, 0, 0] }
                          - { time: 1, value: [0, 0, 0] }
              """
            : string.Empty;
        File.WriteAllText(
            specPath,
            """
            name: Fixture
            voxelsPerUnit: 8
            assemblyOrigin:
              part: Body
            parts:
              - part: Body
                pivot: [1, 2, 0]
                voxels:
                  - box: { min: [0, 0, 0], size: [3, 4, 5], color: stone }
            """ + Environment.NewLine + animation);
        File.WriteAllText(
            palettePath,
            "version: 1\ncolors:\n  stone: '#778899'\n");
        File.WriteAllText(manifestPath, "id: fixture\n");

        var asset = new AssetRecord(
            new AssetManifest
            {
                Id = "avatar." + StoreEngine.CanonicalModelKey(modelName),
                Kind = "avatar",
                UnitRef =
                    "voxel-store/avatar/" +
                    StoreEngine.CanonicalModelKey(modelName)
            },
            manifestPath,
            assetRoot,
            sourceBase,
            palettePath,
            Path.Combine(assetRoot, "Reference"),
            Path.Combine(assetRoot, "Proof"));
        byte[] specBefore = File.ReadAllBytes(specPath);
        byte[] paletteBefore = File.ReadAllBytes(palettePath);

        var provider = new HeroVoxelProvider(repositoryRoot, providerRoot);
        HeroVoxelProvider.CompiledAsset first =
            provider.Compile(asset, writeGenerated: true);
        Require(
            first.GeneratedVoxPath == asset.GeneratedVoxPath &&
            File.Exists(asset.GeneratedVoxPath),
            "provider must write generated VOX under model-local Generated/");
        Require(
            first.GeneratedAnimationPath ==
            (animated ? asset.GeneratedAnimationPath : null),
            "provider must resolve optional animation under model-local Generated/");
        Require(
            animated == File.Exists(asset.GeneratedAnimationPath),
            "animated/static generation must create only applicable animation output");
        StoreEngine.ValidateGeneratedArtifacts(asset, first);

        byte[] voxBefore = File.ReadAllBytes(asset.GeneratedVoxPath);
        byte[]? animationBefore = animated
            ? File.ReadAllBytes(asset.GeneratedAnimationPath)
            : null;
        Directory.Delete(
            Path.GetDirectoryName(asset.GeneratedBase)!,
            recursive: true);
        HeroVoxelProvider.CompiledAsset second =
            provider.Compile(asset, writeGenerated: true);
        StoreEngine.ValidateGeneratedArtifacts(asset, second);
        Require(
            voxBefore.SequenceEqual(File.ReadAllBytes(asset.GeneratedVoxPath)),
            "deleting and rebuilding Generated VOX must be deterministic");
        if (animated)
        {
            Require(
                animationBefore!.SequenceEqual(
                    File.ReadAllBytes(asset.GeneratedAnimationPath)),
                "deleting and rebuilding generated animation must be deterministic");
        }
        Require(
            specBefore.SequenceEqual(File.ReadAllBytes(specPath)) &&
            paletteBefore.SequenceEqual(File.ReadAllBytes(palettePath)),
            "generation must not rewrite authored Source files");
        Require(
            !Directory.GetFiles(
                    sourceRoot,
                    "*.generated.*",
                    SearchOption.TopDirectoryOnly)
                .Any(),
            "Source must not receive machine-generated siblings");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
