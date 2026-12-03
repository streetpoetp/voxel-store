using System.Text.Json;
using VoxelStore.Tool;

internal static class ModelIntentTests
{
    internal static void Run(string repositoryRoot)
    {
        var engine = new StoreEngine(repositoryRoot);

        ModelIntentRequest poseRequest = CombatHumanoid("BoneKnight01");
        ModelIntentResolution pose = engine.ResolveModelIntent(poseRequest);
        Require(pose.ReadyForProductTarget,
            "complete combat humanoid pose intent must be Product-Target ready");
        Require(pose.Id == "model.bone-knight-01" &&
                pose.UnitRef == "voxel-store/model/bone-knight-01" &&
                pose.CanonicalPath ==
                    "Assets/Models/Combat/Actors/Humanoids/BoneKnight01",
            "Model Intent must derive canonical identity and purpose-owned path");
        Require(pose.PoseResolution?.Outcome == "reuse" &&
                pose.PoseResolution.SelectedProfile == "model.humanoid-combat",
            "explicit compatible pose profile must delegate to reusable pose resolution");
        Require(pose.Traits.SequenceEqual(new[] { "general-model-style" }),
            "classification traits must be normalized deterministically");

        var staticRequest = new ModelIntentRequest
        {
            ModelName = "DungeonGate01",
            Domain = "combat",
            Role = "environment",
            Morphology = "structure",
            StyleFamily = "low-resolution-voxel.v1",
            StyleProfile = "combat.dungeon.v1",
            Presentation = "static"
        };
        ModelIntentResolution staticResult =
            engine.ResolveModelIntent(staticRequest);
        Require(staticResult.ReadyForProductTarget &&
                staticResult.PoseResolution == null &&
                staticResult.CanonicalPath ==
                    "Assets/Models/Combat/Environment/Structures/DungeonGate01",
            "static Model Intent must resolve without fabricating pose authority");

        ModelIntentRequest missingDomain = CombatHumanoid("BoneKnight01");
        missingDomain.Domain = "";
        ModelIntentResolution incomplete =
            engine.ResolveModelIntent(missingDomain);
        Require(!incomplete.ReadyForProductTarget &&
                incomplete.MissingIntent.Contains("domain"),
            "missing purpose fields must remain explicit");

        ModelIntentRequest missingStyleTrait = CombatHumanoid("BoneKnight01");
        missingStyleTrait.Traits.Clear();
        ModelIntentResolution styleConflict =
            engine.ResolveModelIntent(missingStyleTrait);
        Require(!styleConflict.ReadyForProductTarget &&
                styleConflict.Conflicts.Any(x =>
                    x.Contains("no matching selector scope",
                        StringComparison.Ordinal)),
            "style-selector routing traits must not be inferred");

        ModelIntentRequest interfaceConflict = CombatHumanoid("BoneKnight01");
        interfaceConflict.InterfaceProfile = "combat.handheld-item.v1";
        ModelIntentResolution incompatibleInterface =
            engine.ResolveModelIntent(interfaceConflict);
        Require(!incompatibleInterface.ReadyForProductTarget &&
                incompatibleInterface.Conflicts.Any(x =>
                    x.Contains("incompatible",
                        StringComparison.OrdinalIgnoreCase)),
            "incompatible interface profile must block Model Intent");

        var staticWithPose = new ModelIntentRequest
        {
            ModelName = "DungeonGate01",
            Domain = "combat",
            Role = "environment",
            Morphology = "structure",
            StyleFamily = "low-resolution-voxel.v1",
            StyleProfile = "combat.dungeon.v1",
            Presentation = "static",
            PoseProfile = "model.humanoid-combat"
        };
        ModelIntentResolution staticPoseConflict =
            engine.ResolveModelIntent(staticWithPose);
        Require(!staticPoseConflict.ReadyForProductTarget &&
                staticPoseConflict.Conflicts.Any(x =>
                    x.Contains("static presentation",
                        StringComparison.Ordinal)),
            "static Model Intent must reject pose authority");

        var resolver = new ModelIntentResolver(engine);
        string direct = JsonSerializer.Serialize(
            resolver.Resolve(CombatHumanoid("BoneKnight01")));
        string maintenance = JsonSerializer.Serialize(
            engine.ResolveModelIntent(CombatHumanoid("BoneKnight01")));
        Require(direct == maintenance,
            "direct and maintenance entrypoints must resolve identical Model Intent");

        ModelIntentRequest rigid = CombatHumanoid("SkeletonGrunt01");
        rigid.Traits = new() { "legacy-rigid-holder" };
        rigid.InterfaceProfile = "combat.rigid-holder.v1";
        rigid.PoseProfile = "avatar.grounded";
        ModelIntentResolution rigidResult = engine.ResolveModelIntent(rigid);
        Require(rigidResult.ReadyForProductTarget,
            "legacy-rigid-holder remains a distinct valid style route under v5 model intent");

        Console.WriteLine(
            "PASS: Model Intent resolves canonical purpose/style/interface/pose authority without guessing");
    }

    private static ModelIntentRequest CombatHumanoid(string modelName) =>
        new()
        {
            ModelName = modelName,
            Domain = "combat",
            Role = "actor",
            Morphology = "humanoid",
            Traits = new() { "general-model-style" },
            StyleFamily = "low-resolution-voxel.v1",
            StyleProfile = "combat.dungeon.v1",
            Presentation = "pose",
            PoseProfile = "model.humanoid-combat"
        };

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
