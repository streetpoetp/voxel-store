using VoxelStore.Tool;

internal static class CampaignDefaultsTests
{
    internal static void Run(string repositoryRoot)
    {
        var engine = new StoreEngine(repositoryRoot);
        string temp = Path.Combine(
            Path.GetTempPath(),
            "voxel-campaign-defaults-" +
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        try
        {
            string validPath = Write(
                temp,
                "valid.yaml",
                """
                version: 1
                target:
                  collection: dungeon-city-foundation.v1
                  requirement: model.humanoid
                intent:
                  domain: combat
                  role: actor
                  morphology: humanoid
                  traits: [general-model-style]
                  style:
                    family: low-resolution-voxel.v1
                    profile: combat.dungeon.v1
                  presentation: pose
                  poseProfile: model.humanoid-combat
                """);
            CampaignDefaults valid =
                CampaignDefaults.Load(validPath, engine);
            ModelIntentResolution boneKnight =
                engine.ResolveModelIntent(
                    valid.ForModel("BoneKnight01"));
            Require(boneKnight.ReadyForProductTarget &&
                    boneKnight.TargetCoverageMatch == true &&
                    boneKnight.Traits.SequenceEqual(
                        new[] { "general-model-style" }),
                "valid campaign defaults must project a target-matching Model Intent");

            string realHumanoidCampaign = Path.Combine(
                repositoryRoot,
                "openspec",
                "changes",
                "populate-dungeon-humanoid-wave",
                "campaign.yaml");
            if (File.Exists(realHumanoidCampaign))
            {
                CampaignDefaults actual =
                    CampaignDefaults.Load(
                        realHumanoidCampaign,
                        engine);
                ModelIntentResolution actualBoneKnight =
                    engine.ResolveModelIntent(
                        actual.ForModel("BoneKnight01"));
                Require(
                    actualBoneKnight.ReadyForProductTarget &&
                    actualBoneKnight.TargetCoverageMatch == true &&
                    actualBoneKnight.Domain == "combat" &&
                    actualBoneKnight.Role == "actor" &&
                    actualBoneKnight.Morphology == "humanoid",
                    "real humanoid campaign must resolve BoneKnight01 through current v5 intent authority");
            }

            ValidateRealStaticCampaign(
                repositoryRoot,
                engine,
                "populate-dungeon-structure-wave",
                "CryptDoor01",
                "environment",
                "structure");
            ValidateRealStaticCampaign(
                repositoryRoot,
                engine,
                "populate-dungeon-prop-wave",
                "IronBrazierTall01",
                "environment",
                "prop");

            ExpectInvalid(
                () => CampaignDefaults.Load(
                    Write(
                        temp,
                        "missing-target.yaml",
                        """
                        version: 1
                        target:
                          collection: dungeon-city-foundation.v1
                        intent:
                          domain: combat
                          role: actor
                          morphology: humanoid
                          traits: [general-model-style]
                          style:
                            family: low-resolution-voxel.v1
                            profile: combat.dungeon.v1
                          presentation: pose
                          poseProfile: model.humanoid-combat
                        """),
                    engine),
                "target.collection and target.requirement");

            ExpectInvalid(
                () => CampaignDefaults.Load(
                    Write(
                        temp,
                        "project-domain.yaml",
                        """
                        version: 1
                        target:
                          collection: dungeon-city-foundation.v1
                          requirement: model.humanoid
                        intent:
                          domain: core-raid
                          role: actor
                          morphology: humanoid
                          traits: [general-model-style]
                          style:
                            family: low-resolution-voxel.v1
                            profile: combat.dungeon.v1
                          presentation: pose
                          poseProfile: model.humanoid-combat
                        """),
                    engine),
                "Unknown model purpose domain");

            ExpectInvalid(
                () => CampaignDefaults.Load(
                    Write(
                        temp,
                        "bad-profile.yaml",
                        """
                        version: 1
                        target:
                          collection: dungeon-city-foundation.v1
                          requirement: model.humanoid
                        intent:
                          domain: combat
                          role: actor
                          morphology: humanoid
                          traits: [general-model-style]
                          style:
                            family: low-resolution-voxel.v1
                            profile: city.simulation.v1
                          presentation: pose
                          poseProfile: model.humanoid-combat
                        """),
                    engine),
                "no matching selector scope");

            ExpectInvalid(
                () => CampaignDefaults.Load(
                    Write(
                        temp,
                        "duplicate-trait.yaml",
                        """
                        version: 1
                        target:
                          collection: dungeon-city-foundation.v1
                          requirement: model.humanoid
                        intent:
                          domain: combat
                          role: actor
                          morphology: humanoid
                          traits: [general-model-style, general-model-style]
                          style:
                            family: low-resolution-voxel.v1
                            profile: combat.dungeon.v1
                          presentation: pose
                          poseProfile: model.humanoid-combat
                        """),
                    engine),
                "traits must be non-empty and unique");

            ExpectInvalid(
                () => CampaignDefaults.Load(
                    Write(
                        temp,
                        "shadow-roster.yaml",
                        """
                        version: 1
                        target:
                          collection: dungeon-city-foundation.v1
                          requirement: model.humanoid
                        intent:
                          domain: combat
                          role: actor
                          morphology: humanoid
                          traits: [general-model-style]
                          style:
                            family: low-resolution-voxel.v1
                            profile: combat.dungeon.v1
                          presentation: pose
                          poseProfile: model.humanoid-combat
                        roster: [BoneKnight01]
                        """),
                    engine),
                "must not contain a model roster");

            Console.WriteLine(
                "PASS: campaign defaults validate target + reusable Model Intent without owning a roster");
        }
        finally
        {
            Directory.Delete(temp, recursive: true);
        }
    }

    private static string Write(
        string root,
        string name,
        string content)
    {
        string path = Path.Combine(root, name);
        File.WriteAllText(path, content);
        return path;
    }

    private static void ValidateRealStaticCampaign(
        string repositoryRoot,
        StoreEngine engine,
        string changeName,
        string modelName,
        string role,
        string morphology)
    {
        string path = Path.Combine(
            repositoryRoot,
            "openspec",
            "changes",
            changeName,
            "campaign.yaml");
        if (!File.Exists(path))
            return;

        CampaignDefaults defaults =
            CampaignDefaults.Load(path, engine);
        ModelIntentResolution result =
            engine.ResolveModelIntent(
                defaults.ForModel(modelName));
        Require(
            result.ReadyForProductTarget &&
            result.TargetCoverageMatch == true &&
            result.Domain == "combat" &&
            result.Role == role &&
            result.Morphology == morphology &&
            result.Presentation == "static" &&
            result.PoseResolution == null &&
            result.InterfaceProfile == null,
            $"real campaign '{changeName}' must resolve static v5 intent without fabricated pose/interface authority");
    }

    private static void ExpectInvalid(
        Action action,
        string contains)
    {
        try
        {
            action();
        }
        catch (InvalidDataException ex)
            when (ex.Message.Contains(
                contains,
                StringComparison.OrdinalIgnoreCase))
        {
            return;
        }
        throw new InvalidOperationException(
            "Expected InvalidDataException containing: " +
            contains);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
