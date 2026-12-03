using VoxelStore.Tool;

internal static class ModelPurposePolicyTests
{
    internal static void Run(string repositoryRoot)
    {
        ModelPurposePolicy policy = ModelPurposePolicy.Load(repositoryRoot);
        Require(
            policy.Domains.Keys.OrderBy(x => x, StringComparer.Ordinal)
                .SequenceEqual(
                    new[] { "city", "combat", "defense", "shared" },
                    StringComparer.Ordinal),
            "purpose registry must declare exactly the four approved reusable domains");

        ModelPurposePath combatActor = policy.Resolve(
            new AssetClassification
            {
                Domain = "combat",
                Role = "actor",
                Morphology = "humanoid"
            });
        Require(
            combatActor.DomainPath == "Combat" &&
            combatActor.RolePath == "Actors" &&
            combatActor.MorphologyPath == "Humanoids",
            "combat actor path mapping must be explicit and deterministic");

        ModelPurposePath cityBuilding = policy.Resolve(
            new AssetClassification
            {
                Domain = "city",
                Role = "building",
                Morphology = "structure"
            });
        Require(
            cityBuilding.DomainPath == "City" &&
            cityBuilding.RolePath == "Buildings" &&
            cityBuilding.MorphologyPath == "Structures",
            "city building path mapping must be explicit and deterministic");

        Require(
            policy.Domains["defense"].Roles.Count == 0 &&
            policy.Domains["shared"].Roles.Count == 0,
            "defense/shared must exist as approved future domains without invented current roles");

        ExpectInvalid(
            () => policy.Resolve(
                new AssetClassification
                {
                    Domain = "core-raid",
                    Role = "actor",
                    Morphology = "humanoid"
                }),
            "Unknown model purpose domain");
        ExpectInvalid(
            () => policy.Resolve(
                new AssetClassification
                {
                    Domain = "combat",
                    Role = "citizen",
                    Morphology = "humanoid"
                }),
            "Unknown model purpose role");
        ExpectInvalid(
            () => policy.Resolve(
                new AssetClassification
                {
                    Domain = "combat",
                    Role = "equipment",
                    Morphology = "humanoid"
                }),
            "is not valid for model purpose");

        VerifyCanonicalPathDepth(repositoryRoot);
        Console.WriteLine(
            "PASS: purpose registry domains, roles, morphology pairs and canonical path depth");
    }

    private static void VerifyCanonicalPathDepth(string repositoryRoot)
    {
        string temp = Path.Combine(
            Path.GetTempPath(),
            "voxel-store-purpose-policy-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(Path.Combine(temp, "Store"));
            File.Copy(
                Path.Combine(repositoryRoot, "Store", "model-purpose.yaml"),
                Path.Combine(temp, "Store", "model-purpose.yaml"));
            File.Copy(
                Path.Combine(repositoryRoot, "Store", "interface-profiles.yaml"),
                Path.Combine(temp, "Store", "interface-profiles.yaml"));

            string validRoot = Path.Combine(
                temp,
                "Assets",
                "Models",
                "Combat",
                "Actors",
                "Humanoids",
                "FixtureActor01");
            Directory.CreateDirectory(validRoot);
            File.WriteAllText(
                Path.Combine(validRoot, "asset.yaml"),
                Manifest("FixtureActor01"));

            IReadOnlyList<AssetRecord> assets =
                new StoreEngine(temp).DiscoverAssets();
            Require(
                assets.Count == 1 &&
                assets[0].Manifest.Id == "model.fixture-actor-01",
                "valid purpose-first path must discover one canonical model");

            string deeperRoot = Path.Combine(
                temp,
                "Assets",
                "Models",
                "Combat",
                "Actors",
                "Humanoids",
                "Dungeon",
                "FixtureActor01");
            Directory.CreateDirectory(Path.GetDirectoryName(deeperRoot)!);
            Directory.Move(validRoot, deeperRoot);
            ExpectInvalid(
                () => new StoreEngine(temp).DiscoverAssets(),
                "Assets/Models/<Domain>/<Role>/<Morphology>/<ModelName>");
        }
        finally
        {
            if (Directory.Exists(temp))
                Directory.Delete(temp, recursive: true);
        }
    }

    private static string Manifest(string modelName) => $$"""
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
          base: ./Source/{{modelName}}
          palette: ./Source/{{modelName}}.palette.yaml
        style:
          family: low-resolution-voxel.v1
          profile: combat.dungeon.v1
        """;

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

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
