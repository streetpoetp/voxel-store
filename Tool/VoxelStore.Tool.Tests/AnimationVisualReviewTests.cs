using System.Text.Json;
using VoxelStore.Tool;

internal static class AnimationVisualReviewTests
{
    internal static void Run()
    {
        string root = Path.Combine(
            Path.GetTempPath(),
            "voxel-store-visual-review-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var family = new PreviewPlanPoseFamily(
                "Attack",
                false,
                new[] { "Attack", "Attack.V1", "Attack.V2", "Attack.V3" },
                new[] { 0.15f, 0.55f, 1f },
                new[] { "front-three-quarter", "alternate-three-quarter" });
            string assetId = "fixture.visual-review";
            string report = Path.Combine(root, "game-view-capture.json");
            WriteCapture(report, root, assetId, family, false);
            string review = Path.Combine(root, "visual-review.json");
            AnimationVisualReviewDocument document =
                CreateDocument(assetId, family);
            File.WriteAllText(
                review,
                AnimationVisualReview.Serialize(document));

            AnimationVisualReviewValidation valid =
                AnimationVisualReview.Validate(
                    assetId,
                    new[] { family },
                    report,
                    review);
            Require(
                valid.ComparisonCheckpoints["Attack"].Count ==
                AnimationVisualReview.ExpectedCheckpoints(assetId, family).Count,
                "valid visual review must bind exact comparative checkpoints");

            document.Families[0].Pairwise.RemoveAt(
                document.Families[0].Pairwise.Count - 1);
            File.WriteAllText(
                review,
                AnimationVisualReview.Serialize(document));
            ExpectFailure(
                () => AnimationVisualReview.Validate(
                    assetId,
                    new[] { family },
                    report,
                    review),
                "all six pairwise distinctions");

            document = CreateDocument(assetId, family);
            document.Outcome = "FAIL";
            File.WriteAllText(
                review,
                AnimationVisualReview.Serialize(document));
            ExpectFailure(
                () => AnimationVisualReview.Validate(
                    assetId,
                    new[] { family },
                    report,
                    review),
                "explicit PASS");

            document = CreateDocument(assetId, family);
            File.WriteAllText(
                review,
                AnimationVisualReview.Serialize(document));
            WriteCapture(report, root, assetId, family, true);
            ExpectFailure(
                () => AnimationVisualReview.Validate(
                    assetId,
                    new[] { family },
                    report,
                    review),
                "comparative capture is incomplete");

            Console.WriteLine(
                "PASS: visual review rejects incomplete pairwise, explicit FAIL and incomplete capture evidence");
        }
        finally
        {
            if (Directory.Exists(root))
                Directory.Delete(root, true);
        }
    }

    private static AnimationVisualReviewDocument CreateDocument(
        string assetId,
        PreviewPlanPoseFamily family)
    {
        var takes = family.Takes.ToArray();
        var result = new AnimationFamilyVisualReview
        {
            Family = family.Family,
            Summary = "Rendered comparison has four distinct attack paths.",
            Individual = takes.ToDictionary(
                take => take,
                _ => "PASS",
                StringComparer.Ordinal)
        };
        for (int i = 0; i < takes.Length; i++)
        for (int j = i + 1; j < takes.Length; j++)
            result.Pairwise.Add(
                new AnimationPairwiseVisualReview
                {
                    Left = takes[i],
                    Right = takes[j],
                    Outcome = "PASS",
                    Note = "Fixture pair has a distinct rendered trajectory."
                });
        return new AnimationVisualReviewDocument
        {
            Version = 1,
            AssetId = assetId,
            Outcome = "PASS",
            Families = { result }
        };
    }

    private static void WriteCapture(
        string report,
        string root,
        string assetId,
        PreviewPlanPoseFamily family,
        bool omitLast)
    {
        string[] checkpoints =
            AnimationVisualReview.ExpectedCheckpoints(assetId, family)
                .ToArray();
        if (omitLast)
            checkpoints = checkpoints.Take(checkpoints.Length - 1).ToArray();
        var captures = new List<object>();
        for (int i = 0; i < checkpoints.Length; i++)
        {
            string file = "capture-" + i + ".png";
            File.WriteAllText(Path.Combine(root, file), "fixture-" + i);
            captures.Add(
                new
                {
                    checkpoint = checkpoints[i],
                    file
                });
        }
        File.WriteAllText(
            report,
            JsonSerializer.Serialize(new { captures }));
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void ExpectFailure(Action operation, string message)
    {
        try
        {
            operation();
        }
        catch (InvalidDataException ex)
            when (ex.Message.Contains(
                message,
                StringComparison.Ordinal))
        {
            return;
        }
        throw new InvalidOperationException(
            "Expected visual-review failure: " + message);
    }
}

