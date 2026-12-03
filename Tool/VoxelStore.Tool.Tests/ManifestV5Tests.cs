using VoxelStore.Tool;

internal static class ManifestV5Tests
{
    internal static void Run(string repositoryRoot)
    {
        VerifyValidCombatAndCity(repositoryRoot);
        VerifyRequiredFields(repositoryRoot);
        VerifyLegacySchemasRejected(repositoryRoot);
        VerifyCanonicalIdentity(repositoryRoot);
        Console.WriteLine(
            "PASS: manifest v5 unified model schema and purpose-first identity contract");
    }

    private static void VerifyValidCombatAndCity(string repositoryRoot)
    {
        string temp = NewRepo(repositoryRoot, "valid");
        try
        {
            WriteModel(
                temp,
                "Combat",
                "Actors",
                "Humanoids",
                "FixtureFighter01",
                Manifest(
                    "FixtureFighter01",
                    "combat",
                    "actor",
                    "humanoid",
                    "combat.dungeon.v1"));
            WriteModel(
                temp,
                "City",
                "Buildings",
                "Structures",
                "FixtureBakery01",
                Manifest(
                    "FixtureBakery01",
                    "city",
                    "building",
                    "structure",
                    "city.simulation.v1"));

            IReadOnlyList<AssetRecord> assets =
                new StoreEngine(temp).DiscoverAssets();
            Require(
                assets.Count == 2 &&
                assets.All(x =>
                    x.Manifest.Version == 5 &&
                    x.Manifest.Kind == "model"),
                "valid combat/city v5 manifests must discover as unified models");
            Require(
                assets.Select(x => x.Manifest.Style.Profile)
                    .OrderBy(x => x, StringComparer.Ordinal)
                    .SequenceEqual(
                        new[] { "city.simulation.v1", "combat.dungeon.v1" },
                        StringComparer.Ordinal),
                "v5 style.profile must be preserved on discovered models");
            Require(
                assets.All(x =>
                    string.IsNullOrWhiteSpace(x.Manifest.Interfaces?.Profile)),
                "interfaces.profile must remain optional for models without a reusable physical contract");
        }
        finally
        {
            Delete(temp);
        }
    }

    private static void VerifyRequiredFields(string repositoryRoot)
    {
        string temp = NewRepo(repositoryRoot, "required");
        try
        {
            string path = WriteModel(
                temp,
                "Combat",
                "Actors",
                "Humanoids",
                "FixtureActor01",
                Manifest(
                    "FixtureActor01",
                    "combat",
                    "actor",
                    "humanoid",
                    "combat.dungeon.v1"));

            string valid = File.ReadAllText(path);
            File.WriteAllText(
                path,
                valid.Replace(
                    "  domain: combat\n",
                    "  domain: \n",
                    StringComparison.Ordinal));
            ExpectInvalid(
                () => new StoreEngine(temp).DiscoverAssets(),
                "classification.domain/role/morphology are required");

            File.WriteAllText(
                path,
                valid.Replace(
                    "  role: actor\n",
                    "  role: \n",
                    StringComparison.Ordinal));
            ExpectInvalid(
                () => new StoreEngine(temp).DiscoverAssets(),
                "classification.domain/role/morphology are required");

            File.WriteAllText(
                path,
                valid.Replace(
                    "  morphology: humanoid\n",
                    "  morphology: \n",
                    StringComparison.Ordinal));
            ExpectInvalid(
                () => new StoreEngine(temp).DiscoverAssets(),
                "classification.domain/role/morphology are required");

            File.WriteAllText(
                path,
                valid.Replace(
                    "profile: combat.dungeon.v1",
                    "profile: ",
                    StringComparison.Ordinal));
            ExpectInvalid(
                () => new StoreEngine(temp).DiscoverAssets(),
                "style profile is required");
        }
        finally
        {
            Delete(temp);
        }
    }

    private static void VerifyLegacySchemasRejected(string repositoryRoot)
    {
        string temp = NewRepo(repositoryRoot, "legacy");
        try
        {
            string path = WriteModel(
                temp,
                "Combat",
                "Actors",
                "Humanoids",
                "FixtureActor01",
                Manifest(
                    "FixtureActor01",
                    "combat",
                    "actor",
                    "humanoid",
                    "combat.dungeon.v1"));
            string valid = File.ReadAllText(path);

            File.WriteAllText(
                path,
                valid.Replace("version: 5", "version: 4", StringComparison.Ordinal));
            ExpectInvalid(
                () => new StoreEngine(temp).DiscoverAssets(),
                "must use version 5");

            File.WriteAllText(
                path,
                valid.Replace("kind: model", "kind: avatar", StringComparison.Ordinal));
            ExpectInvalid(
                () => new StoreEngine(temp).DiscoverAssets(),
                "kind must be 'model'");

            File.WriteAllText(
                path,
                valid.Replace("kind: model", "kind: equipment", StringComparison.Ordinal));
            ExpectInvalid(
                () => new StoreEngine(temp).DiscoverAssets(),
                "kind must be 'model'");
        }
        finally
        {
            Delete(temp);
        }
    }

    private static void VerifyCanonicalIdentity(string repositoryRoot)
    {
        string temp = NewRepo(repositoryRoot, "identity");
        try
        {
            string path = WriteModel(
                temp,
                "City",
                "Objects",
                "Props",
                "MarketStand01",
                Manifest(
                    "MarketStand01",
                    "city",
                    "object",
                    "prop",
                    "city.simulation.v1"));
            string valid = File.ReadAllText(path);

            File.WriteAllText(
                path,
                valid.Replace(
                    "id: model.market-stand-01",
                    "id: model.city.market-stand-01",
                    StringComparison.Ordinal));
            ExpectInvalid(
                () => new StoreEngine(temp).DiscoverAssets(),
                "identity does not match canonical model structure");

            File.WriteAllText(
                path,
                valid.Replace(
                    "base: ./Source/MarketStand01",
                    "base: ./Source/OtherName01",
                    StringComparison.Ordinal));
            ExpectInvalid(
                () => new StoreEngine(temp).DiscoverAssets(),
                "source.base must match ModelName");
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
            "voxel-store-v5-" + suffix + "-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path.Combine(temp, "Store"));
        File.Copy(
            Path.Combine(repositoryRoot, "Store", "model-purpose.yaml"),
            Path.Combine(temp, "Store", "model-purpose.yaml"));
        File.Copy(
            Path.Combine(repositoryRoot, "Store", "interface-profiles.yaml"),
            Path.Combine(temp, "Store", "interface-profiles.yaml"));
        return temp;
    }

    private static string WriteModel(
        string temp,
        string domainPath,
        string rolePath,
        string morphologyPath,
        string modelName,
        string manifest)
    {
        string root = Path.Combine(
            temp,
            "Assets",
            "Models",
            domainPath,
            rolePath,
            morphologyPath,
            modelName);
        Directory.CreateDirectory(root);
        string path = Path.Combine(root, "asset.yaml");
        File.WriteAllText(path, manifest);
        return path;
    }

    private static string Manifest(
        string modelName,
        string domain,
        string role,
        string morphology,
        string styleProfile)
    {
        string key = StoreEngine.CanonicalModelKey(modelName);
        return $$"""
            version: 5
            id: model.{{key}}
            kind: model
            unitRef: voxel-store/model/{{key}}
            classification:
              domain: {{domain}}
              role: {{role}}
              morphology: {{morphology}}
              traits: []
            interfaces:
              sockets: []
              anchors: []
            source:
              base: ./Source/{{modelName}}
              palette: ./Source/{{modelName}}.palette.yaml
            style:
              family: low-resolution-voxel.v1
              profile: {{styleProfile}}
            """;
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

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void Delete(string path)
    {
        if (Directory.Exists(path))
            Directory.Delete(path, recursive: true);
    }
}
