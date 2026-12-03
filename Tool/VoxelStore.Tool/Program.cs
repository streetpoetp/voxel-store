using System.Text.Json;
using VoxelStore.Tool;

var json = new JsonSerializerOptions { WriteIndented = true };
try
{
    string command = args.Length == 0 ? "scan" : args[0];
    string? rootArg = null;
    bool write = args.Contains("--write", StringComparer.Ordinal);
    int rootIndex = Array.IndexOf(args, "--root");
    if (rootIndex >= 0 && rootIndex + 1 < args.Length)
        rootArg = args[rootIndex + 1];
    string root = StoreEngine.FindRoot(rootArg);
    var engine = new StoreEngine(root);

    switch (command)
    {
        case "help":
        case "--help":
            {
                Console.WriteLine(
                    """
                    VoxelStore.Tool commands:
                      scan [--write]
                      verify
                      plan [--collection <collection-id> [--requirement <requirement-id>]]
                      model-intent <ModelName> --domain <domain> --role <role> --morphology <morphology> --style-family <family> --style-profile <profile> --presentation <static|pose> [--traits <traits>] [--form <form>] [--interface-profile <profile>] [--pose-profile <profile>] [--required <families>] [--optional <families>] [--proposed <profile>] [--collection <collection-id> --requirement <requirement-id>]
                      pose-profile-resolution [--asset <asset-id>] [--domain <domain> --role <role> --morphology <morphology> [--form <form>] --required <families> [--optional <families>] [--proposed <profile>]] [--decision <reuse|extend-form|create-profile>] [--profile <profile-id>]
                      pose-profile-create <profile-id> --domain <domain> --role <role> --morphologies <morphologies> --required <families> --brief <text> [--forms <forms>] [--optional <families>] [--write]
                      preview-plan [--candidate <asset-id>]...
                      asset-status <asset-id> [--collection <collection-id>]
                      generate <asset-id>        Refresh generated VOX/animation only.
                      export <asset-id> --consumer <model-source-root>
                      proof <asset-id>           Render standalone/parts proof from current generated output.
                      seal-reference <asset-id>
                      seal <asset-id>|--all
                    """);
                return 0;
            }
        case "scan":
            {
                StoreSnapshot snapshot = engine.Scan(writeDerived: write, writeCompatibility: write);
                Console.WriteLine(JsonSerializer.Serialize(snapshot, json));
                return 0;
            }
        case "verify":
            {
                StoreSnapshot snapshot = engine.Scan(writeDerived: false, writeCompatibility: false);
                Console.WriteLine(JsonSerializer.Serialize(snapshot, json));
                return snapshot.Healthy ? 0 : 2;
            }
        case "plan":
            {
                string? collectionId = ArgValue(args, "--collection");
                string? requirementId = ArgValue(args, "--requirement");
                if (!string.IsNullOrWhiteSpace(requirementId))
                {
                    if (string.IsNullOrWhiteSpace(collectionId))
                        throw new ArgumentException(
                            "plan --requirement requires --collection <collection-id>.");
                    MaintenanceJob? scoped =
                        engine.PlanForCollectionRequirement(
                            collectionId,
                            requirementId);
                    Console.WriteLine(JsonSerializer.Serialize(scoped, json));
                    return 0;
                }
                StoreSnapshot snapshot = string.IsNullOrWhiteSpace(collectionId)
                    ? engine.Scan(writeDerived: false, writeCompatibility: false)
                    : engine.ScanForCollection(collectionId);
                Console.WriteLine(JsonSerializer.Serialize(snapshot.NextJob, json));
                return 0;
            }
        case "preview-plan":
            {
                var candidateIds = new List<string>();
                for (int i = 0; i < args.Length - 1; i++)
                {
                    if (string.Equals(
                            args[i],
                            "--candidate",
                            StringComparison.Ordinal))
                        candidateIds.Add(args[++i]);
                }
                PreviewPlan plan = engine.BuildPreviewPlan(
                    candidateIds);
                Console.WriteLine(JsonSerializer.Serialize(plan, json));
                return 0;
            }
        case "asset-status":
            {
                if (args.Length < 2)
                    throw new ArgumentException(
                        "asset-status requires <asset-id> [--collection <collection-id>].");
                AssetStatusSnapshot status =
                    engine.AssetStatus(
                        args[1],
                        ArgValue(
                            args,
                            "--collection"));
                Console.WriteLine(
                    JsonSerializer.Serialize(
                        status,
                        json));
                return status.Asset.Published
                    ? 0
                    : 2;
            }
        case "model-intent":
            {
                if (args.Length < 2)
                    throw new ArgumentException(
                        "model-intent requires <ModelName> plus v5 purpose/style/presentation flags.");
                var request = new ModelIntentRequest
                {
                    ModelName = args[1],
                    Domain = ArgValue(args, "--domain") ?? string.Empty,
                    Role = ArgValue(args, "--role") ?? string.Empty,
                    Morphology = ArgValue(args, "--morphology") ?? string.Empty,
                    Traits = ListArg(args, "--traits"),
                    Form = ArgValue(args, "--form"),
                    StyleFamily = ArgValue(args, "--style-family") ?? string.Empty,
                    StyleProfile = ArgValue(args, "--style-profile") ?? string.Empty,
                    InterfaceProfile = ArgValue(args, "--interface-profile"),
                    Presentation = ArgValue(args, "--presentation") ?? string.Empty,
                    PoseProfile = ArgValue(args, "--pose-profile"),
                    RequiredPoseFamilies = ListArg(args, "--required"),
                    OptionalPoseFamilies = ListArg(args, "--optional"),
                    ProposedPoseProfile = ArgValue(args, "--proposed"),
                    TargetCollection = ArgValue(args, "--collection"),
                    TargetRequirement = ArgValue(args, "--requirement")
                };
                ModelIntentResolution resolution =
                    engine.ResolveModelIntent(request);
                Console.WriteLine(
                    JsonSerializer.Serialize(
                        resolution,
                        json));
                return resolution.ReadyForProductTarget
                    ? 0
                    : 2;
            }
        case "pose-profile-resolution":
            {
                string? assetId = ArgValue(args, "--asset");
                string? decision = ArgValue(args, "--decision");
                string? profileId = ArgValue(args, "--profile");
                PoseProfileResolution resolution;
                if (!string.IsNullOrWhiteSpace(assetId))
                {
                    resolution = engine.ResolvePoseProfileForAsset(
                        assetId,
                        decision,
                        profileId);
                }
                else
                {
                    var intent = new PoseProfileIntent
                    {
                        AssetId = ArgValue(args, "--asset-id"),
                        Kind = "model",
                        Domain = ArgValue(args, "--domain") ?? string.Empty,
                        Role = ArgValue(args, "--role") ?? string.Empty,
                        Morphology = ArgValue(args, "--morphology") ?? string.Empty,
                        Form = ArgValue(args, "--form"),
                        Required = ListArg(args, "--required"),
                        Optional = ListArg(args, "--optional"),
                        ProposedProfile = ArgValue(args, "--proposed")
                    };
                    resolution = engine.ResolvePoseProfile(
                        intent,
                        decision,
                        profileId);
                }
                Console.WriteLine(JsonSerializer.Serialize(resolution, json));
                return resolution.Outcome == "incomplete" ? 2 : 0;
            }
        case "pose-profile-extend-form":
            {
                if (args.Length < 3)
                    throw new ArgumentException(
                        "pose-profile-extend-form requires <profile-id> <form> [--write].");
                PoseProfileMutationResult result =
                    engine.ExtendPoseProfileForm(args[1], args[2], write);
                Console.WriteLine(JsonSerializer.Serialize(result, json));
                return 0;
            }
        case "pose-profile-create":
            {
                if (args.Length < 2)
                    throw new ArgumentException(
                        "pose-profile-create requires <profile-id> --domain <domain> --role <role> --morphologies <morphologies> --required <families> --brief <text> [--forms <forms>] [--optional <families>] [--write].");
                var request = new PoseProfileCreateRequest
                {
                    Profile = args[1],
                    Kind = "model",
                    Domain = ArgValue(args, "--domain") ?? string.Empty,
                    Role = ArgValue(args, "--role") ?? string.Empty,
                    Morphologies = ListArg(args, "--morphologies"),
                    Forms = ListArg(args, "--forms"),
                    Required = ListArg(args, "--required"),
                    Optional = ListArg(args, "--optional"),
                    Brief = ArgValue(args, "--brief") ?? string.Empty
                };
                PoseProfileMutationResult result =
                    engine.CreatePoseProfile(request, write);
                Console.WriteLine(JsonSerializer.Serialize(result, json));
                return 0;
            }
        case "compose-poses":
            {
                if (args.Length < 2)
                    throw new ArgumentException(
                        "compose-poses requires <asset-id> [--candidate] [--write].");
                bool provisional =
                    args.Contains("--candidate", StringComparer.Ordinal);
                PoseCompositionEvidence evidence =
                    engine.ComposePoses(args[1], provisional, write);
                Console.WriteLine(JsonSerializer.Serialize(evidence, json));
                return 0;
            }
        case "strip-inline-animations":
            {
                if (args.Contains("--all", StringComparer.Ordinal))
                {
                    IReadOnlyList<string> migrated =
                        engine.StripAllInlineAnimations(write);
                    Console.WriteLine(
                        JsonSerializer.Serialize(migrated, json));
                    return 0;
                }
                if (args.Length < 2)
                    throw new ArgumentException(
                        "strip-inline-animations requires <asset-id>|--all [--write].");
                bool changed = engine.StripInlineAnimations(
                    args[1],
                    write);
                Console.WriteLine(
                    changed
                        ? "inline animations removed"
                        : "source already geometry-only");
                return 0;
            }
        case "approve-poses":
            {
                if (args.Length < 4)
                    throw new ArgumentException(
                        "approve-poses requires <asset-id> <game-view-capture.json> <visual-review.json>.");
                IReadOnlyList<PoseApproval> approvals =
                    engine.ApprovePoses(
                        args[1],
                        args[2],
                        args[3]);
                Console.WriteLine(JsonSerializer.Serialize(approvals, json));
                return 0;
            }
        case "generate":
            {
                if (args.Length < 2)
                    throw new ArgumentException("generate requires <asset-id>.");
                engine.Generate(args[1]);
                Console.WriteLine($"generated {args[1]}");
                return 0;
            }
        case "export":
            {
                if (args.Length < 2)
                    throw new ArgumentException(
                        "export requires <asset-id> --consumer <model-source-root>.");
                string consumer =
                    ArgValue(args, "--consumer") ??
                    throw new ArgumentException(
                        "export requires --consumer <model-source-root>.");
                ConsumerExportResult result =
                    engine.ExportConsumer(args[1], consumer);
                Console.WriteLine(
                    JsonSerializer.Serialize(result, json));
                return 0;
            }
        case "proof":
            {
                if (args.Length < 2)
                    throw new ArgumentException("proof requires <asset-id>.");
                engine.Proof(args[1]);
                Console.WriteLine($"proof generated {args[1]}");
                return 0;
            }
        case "seal-reference":
            {
                if (args.Length < 2)
                    throw new ArgumentException("seal-reference requires <asset-id>.");
                engine.SealReference(args[1]);
                Console.WriteLine($"sealed reference {args[1]}");
                return 0;
            }
        case "seal":
            {
                if (args.Contains("--all", StringComparer.Ordinal))
                {
                    foreach (AssetRecord asset in engine.DiscoverAssets()
                                 .OrderBy(
                                     asset => asset.Manifest.Id,
                                     StringComparer.Ordinal))
                        engine.Seal(asset.Manifest.Id);
                    Console.WriteLine("sealed all assets");
                    return 0;
                }
                if (args.Length < 2)
                    throw new ArgumentException(
                        "seal requires <asset-id>|--all.");
                engine.Seal(args[1]);
                Console.WriteLine($"sealed {args[1]}");
                return 0;
            }
        case "accept-pose-review":
            {
                if (args.Length < 3)
                    throw new ArgumentException(
                        "accept-pose-review requires <asset-id> <game-view-capture.json> [visual-review.json].");
                PoseReviewEvidence evidence =
                    engine.AcceptPoseReview(
                        args[1],
                        args[2],
                        args.Length >= 4 ? args[3] : null);
                Console.WriteLine(JsonSerializer.Serialize(evidence, json));
                return 0;
            }
        case "density":
            {
                if (args.Length < 2)
                    throw new ArgumentException("density requires <asset-id>.");
                ReferenceDensityEvidence evidence = engine.SelectDensity(args[1], write);
                Console.WriteLine(JsonSerializer.Serialize(evidence, json));
                return evidence.SelectedVpu.HasValue ? 0 : 2;
            }
        case "provider":
            {
                Console.WriteLine(JsonSerializer.Serialize(engine.ResolveProvider(), json));
                return 0;
            }
        default:
            throw new ArgumentException($"Unknown command '{command}'.");
    }
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex.ToString());
    return 1;
}

static string? ArgValue(string[] commandArgs, string flag)
{
    int index = Array.IndexOf(commandArgs, flag);
    if (index < 0)
        return null;
    if (index + 1 >= commandArgs.Length ||
        commandArgs[index + 1].StartsWith("--", StringComparison.Ordinal))
        throw new ArgumentException($"{flag} requires a value.");
    return commandArgs[index + 1];
}

static List<string> ListArg(string[] commandArgs, string flag)
{
    string? value = ArgValue(commandArgs, flag);
    return string.IsNullOrWhiteSpace(value)
        ? new List<string>()
        : value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
}
