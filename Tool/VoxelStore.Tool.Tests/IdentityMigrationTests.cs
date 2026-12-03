using VoxelStore.Tool;

internal static class IdentityMigrationTests
{
    internal static void Run(string repositoryRoot)
    {
        VerifyRetiredIdentityCollision(repositoryRoot);
        VerifyRetiredUnitRefCollision(repositoryRoot);
        Console.WriteLine(
            "PASS: unified-model migration fails closed on active/retired identity collisions");
    }

    private static void VerifyRetiredIdentityCollision(string repositoryRoot)
    {
        string temp = NewRepo(repositoryRoot, "id");
        try
        {
            WriteModel(temp);
            File.WriteAllText(
                Path.Combine(temp, "Store", "retired-assets.yaml"),
                """
                version: 1
                assets:
                  - id: model.fixture-actor-01
                    unitRef: voxel-store/avatar/retired-other-01
                """);
            ExpectInvalid(
                () => new StoreEngine(temp).DiscoverAssets(),
                "reuses a retired published identity");
        }
        finally
        {
            Delete(temp);
        }
    }

    private static void VerifyRetiredUnitRefCollision(string repositoryRoot)
    {
        string temp = NewRepo(repositoryRoot, "unitref");
        try
        {
            WriteModel(temp);
            File.WriteAllText(
                Path.Combine(temp, "Store", "retired-assets.yaml"),
                """
                version: 1
                assets:
                  - id: avatar.retired-other-01
                    unitRef: voxel-store/model/fixture-actor-01
                """);
            ExpectInvalid(
                () => new StoreEngine(temp).DiscoverAssets(),
                "reuses a retired published identity");
        }
        finally
        {
            Delete(temp);
        }
    }

    private static string NewRepo(string repositoryRoot, string suffix)
    {
        string temp = Path.Combine(
            Path.GetTempPath(),
            "voxel-store-identity-migration-" +
            suffix +
            "-" +
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(temp, "Store"));
        File.Copy(
            Path.Combine(repositoryRoot, "Store", "model-purpose.yaml"),
            Path.Combine(temp, "Store", "model-purpose.yaml"));
        File.Copy(
            Path.Combine(repositoryRoot, "Store", "interface-profiles.yaml"),
            Path.Combine(temp, "Store", "interface-profiles.yaml"));
        return temp;
    }

    private static void WriteModel(string temp)
    {
        string root = Path.Combine(
            temp,
            "Assets",
            "Models",
            "Combat",
            "Actors",
            "Humanoids",
            "FixtureActor01");
        Directory.CreateDirectory(root);
        File.WriteAllText(
            Path.Combine(root, "asset.yaml"),
            """
            version: 5
            id: model.fixture-actor-01
            kind: model
            unitRef: voxel-store/model/fixture-actor-01
            classification:
              domain: combat
              role: actor
              morphology: humanoid
              traits: []
            interfaces:
              sockets: []
              anchors: []
            source:
              base: ./Source/FixtureActor01
              palette: ./Source/FixtureActor01.palette.yaml
            style:
              family: low-resolution-voxel.v1
              profile: combat.dungeon.v1
            """);
    }

    private static void ExpectInvalid(Action action, string contains)
    {
        try
        {
            action();
        }
        catch (InvalidDataException ex) when (
            ex.Message.Contains(contains, StringComparison.Ordinal))
        {
            return;
        }
        throw new InvalidOperationException(
            "Expected InvalidDataException containing: " + contains);
    }

    private static void Delete(string path)
    {
        if (Directory.Exists(path))
            Directory.Delete(path, recursive: true);
    }
}
