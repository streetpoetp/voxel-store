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
                StoreSnapshot snapshot = engine.Scan(writeDerived: false, writeCompatibility: false);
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
        case "apply-templates":
            {
                if (args.Length < 2)
                    throw new ArgumentException(
                        "apply-templates requires <asset-id> [--candidate] [--write].");
                bool provisional =
                    args.Contains("--candidate", StringComparer.Ordinal);
                AnimationTemplateApplicationEvidence evidence =
                    engine.ApplyAnimationTemplates(args[1], provisional, write);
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
        case "approve-templates":
            {
                if (args.Length < 4)
                    throw new ArgumentException(
                        "approve-templates requires <asset-id> <game-view-capture.json> <visual-review.json>.");
                IReadOnlyList<AnimationTemplateApproval> approvals =
                    engine.ApproveAnimationTemplates(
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
        case "accept-animation-review":
            {
                if (args.Length < 3)
                    throw new ArgumentException(
                        "accept-animation-review requires <asset-id> <game-view-capture.json> [visual-review.json].");
                AnimationReviewEvidence evidence =
                    engine.AcceptAnimationReview(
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
