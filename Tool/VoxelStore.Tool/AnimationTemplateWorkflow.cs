using System.Text.Json;
using Hero.Voxel.Tool;

namespace VoxelStore.Tool;

internal sealed class AnimationTemplateWorkflow
{
    private readonly string root;
    private readonly HeroVoxelProvider provider;

    internal AnimationTemplateWorkflow(string root, HeroVoxelProvider provider)
    {
        this.root = root;
        this.provider = provider;
    }

    private AnimationTemplateApprovalContext Context()
    {
        var pinned = provider.Resolve().Lock;
        return new(pinned.HeroStudioRevision, pinned.WorkflowSha256,
            AnimationTemplateApplicator.AdaptationContract);
    }

    private IReadOnlyList<AnimationTemplateApproval> ReadApprovals()
    {
        string directory = Path.Combine(root, "Store", "AnimationTemplates", "Approvals");
        if (!Directory.Exists(directory)) return Array.Empty<AnimationTemplateApproval>();
        return Directory.EnumerateFiles(directory, "*.json")
            .OrderBy(path => path, StringComparer.Ordinal)
            .Select(path =>
            {
                AnimationTemplateApproval approval =
                    JsonSerializer.Deserialize<AnimationTemplateApproval>(
                        File.ReadAllText(path))
                    ?? throw new InvalidDataException(
                        $"Invalid template approval: {path}");
                RequireStoredApproval(path, approval);
                return approval;
            })
            .ToArray();
    }

    private void RequireStoredApproval(
        string approvalPath,
        AnimationTemplateApproval approval)
    {
        if (string.IsNullOrWhiteSpace(approval.VisualReviewPath) ||
            approval.CaptureCheckpointSha256.Count == 0 ||
            approval.CaptureCheckpointSha256.Values.Any(
                hash => hash.Length != 64 ||
                        hash.Any(character =>
                            !Uri.IsHexDigit(character))))
            throw new InvalidDataException(
                $"Stored template approval is missing durable review provenance: {approvalPath}");
        string review = Path.GetFullPath(
            Path.Combine(
                root,
                approval.VisualReviewPath.Replace(
                    '/',
                    Path.DirectorySeparatorChar)));
        string rootPrefix =
            root.TrimEnd(
                Path.DirectorySeparatorChar,
                Path.AltDirectorySeparatorChar) +
            Path.DirectorySeparatorChar;
        if (!review.StartsWith(
                rootPrefix,
                StringComparison.OrdinalIgnoreCase) ||
            !File.Exists(review) ||
            !string.Equals(
                EvidenceHash.HashFile(review),
                approval.VisualReviewSha256,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException(
                $"Stored template approval visual review is missing or stale: {approvalPath}");
    }

    private IReadOnlyList<ResolvedAnimationTemplate> Resolve(
        AssetRecord asset,
        AnimationProfilePolicy policy,
        bool provisional)
    {
        policy.Resolve(asset.Manifest);
        var library = AnimationTemplateLibrary.Load(root, policy);
        return provisional
            ? library.ResolveCandidate(
                asset.Manifest,
                asset.Manifest.Id,
                Array.Empty<string>())
            : library.ResolveForProduction(
                asset.Manifest,
                Array.Empty<string>(),
                Context(),
                ReadApprovals());
    }

    internal AnimationTemplateSourcePlan Compose(
        AssetRecord asset,
        AnimationProfilePolicy policy,
        bool provisional)
    {
        var selected = Resolve(asset, policy, provisional);
        var plan = AnimationTemplateSource.Prepare(asset, selected);
        var quality = ProfileAnimationQuality.Evaluate(
            policy,
            asset.Manifest,
            plan.Compilation);
        if (!quality.Complete)
            throw new InvalidDataException(
                "Invalid template choreography: " +
                string.Join(
                    "; ",
                    quality.InvalidTakes.Concat(
                        quality.DuplicateTakes)));
        return plan;
    }

    internal AnimationTemplateApplicationEvidence Apply(
        AssetRecord asset, AnimationProfilePolicy policy, bool provisional, bool write)
    {
        var plan = Compose(asset, policy, provisional);
        var evidence = AnimationTemplateProvenance.Create(asset, plan, Context(), provisional);
        if (write) AnimationTemplateProvenance.Write(asset, plan, evidence);
        return evidence;
    }

    internal IReadOnlyList<AnimationTemplateApproval> Approve(
        AssetRecord asset,
        AnimationProfilePolicy policy,
        AnimationVisualReviewValidation review,
        string visualReviewPath)
    {
        AnimationTemplateApplicationEvidence provenance =
            AnimationTemplateProvenance.Read(asset)
            ?? throw new InvalidDataException(
                $"Missing template application evidence for '{asset.Manifest.Id}'.");
        if (!provenance.Provisional)
            throw new InvalidDataException(
                $"Template approval requires an explicit provisional candidate for '{asset.Manifest.Id}'.");
        Validate(
            asset,
            policy,
            allowProvisional: true);

        IReadOnlyList<ResolvedAnimationTemplate> selected =
            Resolve(asset, policy, provisional: true);
        string reviewDirectory =
            Path.Combine(
                root,
                "Store",
                "AnimationTemplates",
                "Reviews");
        Directory.CreateDirectory(reviewDirectory);
        string storedReview =
            Path.Combine(
                reviewDirectory,
                asset.Manifest.Id + ".visual-review.json");
        File.Copy(
            Path.GetFullPath(visualReviewPath),
            storedReview,
            overwrite: true);
        string relativeReview =
            Path.GetRelativePath(root, storedReview)
                .Replace(
                    Path.DirectorySeparatorChar,
                    '/');
        if (!string.Equals(
                EvidenceHash.HashFile(storedReview),
                review.VisualReviewSha256,
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException(
                "Stored template visual review changed while approving.");

        AnimationTemplateApprovalContext context = Context();
        var approvals = new List<AnimationTemplateApproval>();
        foreach (var group in selected
                     .GroupBy(
                         take => (
                             take.Id,
                             take.Revision,
                             take.Family,
                             take.TemplateSha256))
                     .OrderBy(
                         group => group.Key.Family,
                         StringComparer.Ordinal))
        {
            List<string> comparisonCheckpoints =
                review.ComparisonCheckpoints[group.Key.Family];
            var approval = new AnimationTemplateApproval
            {
                Version = 1,
                TemplateId = group.Key.Id,
                Revision = group.Key.Revision,
                TemplateSha256 = group.Key.TemplateSha256,
                Profile = asset.Manifest.AnimationProfile ?? string.Empty,
                Form = asset.Manifest.Form,
                Family = group.Key.Family,
                ProviderRevision = context.ProviderRevision,
                ProviderWorkflowSha256 = context.ProviderWorkflowSha256,
                AdaptationContract = context.AdaptationContract,
                ReviewedAssetId = asset.Manifest.Id,
                CaptureReportSha256 = review.CaptureReportSha256,
                VisualReviewSha256 = review.VisualReviewSha256,
                VisualReviewPath = relativeReview,
                CaptureCheckpointSha256 = comparisonCheckpoints.ToDictionary(
                    checkpoint => checkpoint,
                    checkpoint => review.CaptureCheckpointSha256[checkpoint],
                    StringComparer.Ordinal),
                Outcome = "PASS",
                ReviewedClips = group
                    .Select(take => take.Take.Name)
                    .OrderBy(name => name, StringComparer.Ordinal)
                    .ToList()
            };
            approvals.Add(approval);
        }

        string approvalDirectory =
            Path.Combine(
                root,
                "Store",
                "AnimationTemplates",
                "Approvals");
        Directory.CreateDirectory(approvalDirectory);
        foreach (AnimationTemplateApproval approval in approvals)
        {
            string form =
                string.IsNullOrWhiteSpace(approval.Form)
                    ? "avatar"
                    : approval.Form;
            string file =
                approval.TemplateId +
                "__" +
                form +
                "__" +
                approval.Family.Replace('.', '-') +
                ".json";
            File.WriteAllText(
                Path.Combine(approvalDirectory, file),
                JsonSerializer.Serialize(
                    approval,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    }));
        }
        return approvals;
    }

    internal AnimationTemplateSourcePlan Validate(
        AssetRecord asset,
        AnimationProfilePolicy policy,
        bool allowProvisional)
    {
        var evidence = AnimationTemplateProvenance.Read(asset)
            ?? throw new InvalidDataException($"Missing template application evidence for '{asset.Manifest.Id}'.");
        if (evidence.Provisional && !allowProvisional)
            throw new InvalidDataException($"Provisional template application cannot publish '{asset.Manifest.Id}'.");
        var expected = Compose(asset, policy, evidence.Provisional);
        AnimationTemplateProvenance.RequireCurrent(
            asset,
            expected,
            expected.Compilation,
            Context(),
            evidence,
            allowProvisional);
        return expected;
    }
}
