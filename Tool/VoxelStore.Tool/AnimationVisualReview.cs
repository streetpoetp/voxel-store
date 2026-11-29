using System.Text.Json;

namespace VoxelStore.Tool;

internal sealed class AnimationVisualReviewDocument
{
    public int Version { get; set; }
    public string AssetId { get; set; } = string.Empty;
    public string Outcome { get; set; } = string.Empty;
    public List<AnimationFamilyVisualReview> Families { get; set; } = new();
}

internal sealed class AnimationFamilyVisualReview
{
    public string Family { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public Dictionary<string, string> Individual { get; set; } =
        new(StringComparer.Ordinal);
    public List<AnimationPairwiseVisualReview> Pairwise { get; set; } = new();
}

internal sealed class AnimationPairwiseVisualReview
{
    public string Left { get; set; } = string.Empty;
    public string Right { get; set; } = string.Empty;
    public string Outcome { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
}

internal sealed record AnimationVisualReviewValidation(
    AnimationVisualReviewDocument Document,
    string VisualReviewSha256,
    string CaptureReportSha256,
    IReadOnlyDictionary<string, List<string>> ComparisonCheckpoints,
    IReadOnlyDictionary<string, string> CaptureCheckpointSha256);

internal static class AnimationVisualReview
{
    private static readonly JsonSerializerOptions JsonOptions =
        new() { PropertyNameCaseInsensitive = true };

    internal static AnimationVisualReviewValidation Validate(
        string assetId,
        IReadOnlyList<PreviewPlanPoseFamily> comparisons,
        string captureReportPath,
        string visualReviewPath)
    {
        string report = Path.GetFullPath(captureReportPath);
        string review = Path.GetFullPath(visualReviewPath);
        if (!File.Exists(report))
            throw new FileNotFoundException(
                "Animation capture report is missing.", report);
        if (!File.Exists(review))
            throw new FileNotFoundException(
                "Animation visual review is missing.", review);

        AnimationVisualReviewDocument document =
            JsonSerializer.Deserialize<AnimationVisualReviewDocument>(
                File.ReadAllText(review),
                JsonOptions)
            ?? throw new InvalidDataException(
                "Animation visual review is invalid JSON.");
        if (document.Version != 1 ||
            !string.Equals(document.AssetId, assetId, StringComparison.Ordinal) ||
            !string.Equals(document.Outcome, "PASS", StringComparison.Ordinal))
            throw new InvalidDataException(
                "Animation visual review must be version 1, exact-asset, explicit PASS.");

        var expectedByFamily = comparisons.ToDictionary(
            x => x.Family,
            StringComparer.Ordinal);
        if (document.Families.Count != expectedByFamily.Count ||
            document.Families.Select(x => x.Family)
                .Distinct(StringComparer.Ordinal).Count() !=
            document.Families.Count)
            throw new InvalidDataException(
                "Animation visual review must contain every comparison family exactly once.");

        foreach (AnimationFamilyVisualReview family in document.Families)
        {
            if (!expectedByFamily.TryGetValue(
                    family.Family,
                    out PreviewPlanPoseFamily? expected))
                throw new InvalidDataException(
                    $"Animation visual review contains unexpected family '{family.Family}'.");
            if (string.IsNullOrWhiteSpace(family.Summary))
                throw new InvalidDataException(
                    $"Animation visual review requires a written family judgment for '{family.Family}'.");
            string[] individualKeys = family.Individual.Keys
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToArray();
            if (!individualKeys.SequenceEqual(
                    expected.Takes.OrderBy(x => x, StringComparer.Ordinal),
                    StringComparer.Ordinal) ||
                family.Individual.Values.Any(
                    outcome => !string.Equals(
                        outcome, "PASS", StringComparison.Ordinal)))
                throw new InvalidDataException(
                    $"Animation visual review must explicitly PASS every take in '{family.Family}'.");

            var expectedPairs = new HashSet<string>(
                StringComparer.Ordinal);
            for (int i = 0; i < expected.Takes.Count; i++)
            for (int j = i + 1; j < expected.Takes.Count; j++)
                expectedPairs.Add(
                    PairKey(expected.Takes[i], expected.Takes[j]));
            var actualPairs = new HashSet<string>(
                StringComparer.Ordinal);
            foreach (AnimationPairwiseVisualReview pair in family.Pairwise)
            {
                if (!expected.Takes.Contains(pair.Left, StringComparer.Ordinal) ||
                    !expected.Takes.Contains(pair.Right, StringComparer.Ordinal) ||
                    pair.Left == pair.Right ||
                    !string.Equals(pair.Outcome, "PASS", StringComparison.Ordinal) ||
                    string.IsNullOrWhiteSpace(pair.Note) ||
                    !actualPairs.Add(PairKey(pair.Left, pair.Right)))
                    throw new InvalidDataException(
                        $"Animation visual review contains invalid pairwise judgment in '{family.Family}'.");
            }
            if (!actualPairs.SetEquals(expectedPairs))
                throw new InvalidDataException(
                    $"Animation visual review must record all six pairwise distinctions in '{family.Family}'.");
        }

        string captureDirectory =
            Path.GetDirectoryName(report)
            ?? throw new InvalidDataException(
                "Animation capture report has no directory.");
        string capturePrefix =
            captureDirectory.TrimEnd(
                Path.DirectorySeparatorChar,
                Path.AltDirectorySeparatorChar) +
            Path.DirectorySeparatorChar;
        using JsonDocument json =
            JsonDocument.Parse(File.ReadAllText(report));
        if (!json.RootElement.TryGetProperty(
                "captures",
                out JsonElement captures) ||
            captures.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException(
                "Animation capture report has no captures array.");

        var checkpoints = new Dictionary<string, string>(
            StringComparer.Ordinal);
        var imageHashes = new Dictionary<string, string>(
            StringComparer.Ordinal);
        foreach (JsonElement capture in captures.EnumerateArray())
        {
            string checkpoint =
                capture.GetProperty("checkpoint").GetString()
                ?? string.Empty;
            string file =
                capture.GetProperty("file").GetString()
                ?? string.Empty;
            if (checkpoint.Length == 0 || file.Length == 0)
                throw new InvalidDataException(
                    "Animation capture report contains an empty checkpoint/file.");
            string image = Path.GetFullPath(
                Path.Combine(captureDirectory, file));
            if (!image.StartsWith(
                    capturePrefix,
                    StringComparison.OrdinalIgnoreCase) ||
                !File.Exists(image))
                throw new InvalidDataException(
                    $"Animation capture image is missing or escapes its report directory: '{file}'.");
            if (!checkpoints.TryAdd(checkpoint, file))
                throw new InvalidDataException(
                    $"Animation capture report contains duplicate checkpoint '{checkpoint}'.");
            imageHashes[file] = EvidenceHash.HashFile(image);
        }

        var byFamily = new Dictionary<string, List<string>>(
            StringComparer.Ordinal);
        foreach (PreviewPlanPoseFamily family in comparisons)
        {
            List<string> required =
                ExpectedCheckpoints(assetId, family).ToList();
            foreach (string checkpoint in required)
                if (!checkpoints.ContainsKey(checkpoint))
                    throw new InvalidDataException(
                        $"Animation comparative capture is incomplete: '{checkpoint}'.");
            byFamily.Add(family.Family, required);
        }

        var checkpointHashes = checkpoints.ToDictionary(
            pair => pair.Key,
            pair => imageHashes[pair.Value],
            StringComparer.Ordinal);

        return new AnimationVisualReviewValidation(
            document,
            EvidenceHash.HashFile(review),
            EvidenceHash.HashFile(report),
            byFamily,
            checkpointHashes);
    }

    internal static IReadOnlyList<string> ExpectedCheckpoints(
        string assetId,
        PreviewPlanPoseFamily family)
    {
        if (string.IsNullOrWhiteSpace(assetId))
            throw new ArgumentException(
                "Asset id is required.",
                nameof(assetId));
        if (family == null ||
            family.Views.Count == 0 ||
            family.Phases.Count == 0)
            throw new InvalidDataException(
                "Comparison family has no review checkpoints.");

        var required = new List<string>
        {
            ComparisonCheckpoint(
                assetId,
                family.Family,
                "realtime-250ms",
                family.Views[0])
        };
        foreach (float phase in family.Phases)
        foreach (string view in family.Views)
            required.Add(
                ComparisonCheckpoint(
                    assetId,
                    family.Family,
                    "p" +
                    ((int)MathF.Round(phase * 1000f))
                        .ToString("D4"),
                    view));
        return required;
    }

    internal static string Serialize(
        AnimationVisualReviewDocument document) =>
        JsonSerializer.Serialize(
            document,
            new JsonSerializerOptions { WriteIndented = true });

    private static string PairKey(string left, string right) =>
        string.CompareOrdinal(left, right) < 0
            ? left + "\n" + right
            : right + "\n" + left;

    private static string ComparisonCheckpoint(
        string assetId,
        string family,
        string phase,
        string view) =>
        assetId +
        "__compare__" +
        family +
        "__" +
        phase +
        "__" +
        view;
}

