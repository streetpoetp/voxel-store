using System.Text.Json;
using Hero.Voxel.Tool;

namespace VoxelStore.Tool;

internal sealed class PoseWorkflow
{
    private readonly string root;
    private readonly HeroVoxelProvider provider;
    private PoseApprovalContext? cachedContext;
    private IReadOnlyList<PoseApproval>? cachedApprovals;
    private PoseLibrary? cachedLibrary;
    private PoseProfilePolicy? cachedLibraryPolicy;

    internal PoseWorkflow(string root, HeroVoxelProvider provider)
    {
        this.root = root;
        this.provider = provider;
    }

    internal static string ResolvePoseAuthorityRevision(HeroVoxelLock pinned)
    {
        ArgumentNullException.ThrowIfNull(pinned);
        string revision = string.IsNullOrWhiteSpace(pinned.PoseAuthorityRevision)
            ? pinned.HeroStudioRevision
            : pinned.PoseAuthorityRevision;
        if (string.IsNullOrWhiteSpace(revision))
            throw new InvalidDataException(
                "Hero.Voxel pose authority revision is missing.");
        return revision;
    }

    private PoseApprovalContext Context()
    {
        if (cachedContext != null)
            return cachedContext;
        var pinned = provider.Resolve().Lock;
        cachedContext = new(
            ResolvePoseAuthorityRevision(pinned),
            pinned.WorkflowSha256,
            PoseApplicator.AdaptationContract);
        return cachedContext;
    }

    private IReadOnlyList<PoseApproval> ReadApprovals()
    {
        if (cachedApprovals != null)
            return cachedApprovals;
        string directory = Path.Combine(root, "Store", "Poses", "Approvals");
        if (!Directory.Exists(directory))
        {
            cachedApprovals = Array.Empty<PoseApproval>();
            return cachedApprovals;
        }
        cachedApprovals = Directory.EnumerateFiles(directory, "*.json")
            .OrderBy(path => path, StringComparer.Ordinal)
            .Select(path =>
            {
                PoseApproval approval =
                    JsonSerializer.Deserialize<PoseApproval>(
                        File.ReadAllText(path))
                    ?? throw new InvalidDataException(
                        $"Invalid pose approval: {path}");
                RequireStoredApproval(path, approval);
                return approval;
            })
            .ToArray();
        return cachedApprovals;
    }

    private PoseLibrary Library(PoseProfilePolicy policy)
    {
        if (cachedLibrary != null &&
            ReferenceEquals(cachedLibraryPolicy, policy))
            return cachedLibrary;
        cachedLibraryPolicy = policy;
        cachedLibrary = PoseLibrary.Load(root, policy);
        return cachedLibrary;
    }

    private void RequireStoredApproval(
        string approvalPath,
        PoseApproval approval)
    {
        if (string.IsNullOrWhiteSpace(approval.VisualReviewPath) ||
            approval.CaptureCheckpointSha256.Count == 0 ||
            approval.CaptureCheckpointSha256.Values.Any(
                hash => hash.Length != 64 ||
                        hash.Any(character =>
                            !Uri.IsHexDigit(character))))
            throw new InvalidDataException(
                $"Stored pose approval is missing durable review provenance: {approvalPath}");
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
                $"Stored pose approval visual review is missing or stale: {approvalPath}");
    }

    private IReadOnlyList<ResolvedPose> Resolve(
        AssetRecord asset,
        PoseProfilePolicy policy,
        bool provisional)
    {
        policy.Resolve(asset.Manifest);
        var library = Library(policy);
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

    internal PoseCompositionPlan Compose(
        AssetRecord asset,
        PoseProfilePolicy policy,
        bool provisional)
    {
        var selected = Resolve(asset, policy, provisional);
        var plan = PoseCompositionSource.Prepare(asset, selected);
        var quality = PoseProfileQuality.Evaluate(
            policy,
            asset.Manifest,
            plan.Compilation);
        if (!quality.Complete)
            throw new InvalidDataException(
                "Invalid pose choreography: " +
                string.Join(
                    "; ",
                    quality.InvalidTakes.Concat(
                        quality.DuplicateTakes)));
        return plan;
    }

    internal PoseCompositionEvidence Apply(
        AssetRecord asset, PoseProfilePolicy policy, bool provisional, bool write)
    {
        var plan = Compose(asset, policy, provisional);
        var evidence = PoseCompositionProvenance.Create(asset, plan, Context(), provisional);
        if (write) PoseCompositionProvenance.Write(asset, plan, evidence);
        return evidence;
    }

    internal IReadOnlyList<PoseApproval> Approve(
        AssetRecord asset,
        PoseProfilePolicy policy,
        PoseVisualReviewValidation review,
        string visualReviewPath)
    {
        PoseCompositionEvidence provenance =
            PoseCompositionProvenance.Read(asset)
            ?? throw new InvalidDataException(
                $"Missing pose composition evidence for '{asset.Manifest.Id}'.");
        if (!provenance.Provisional)
            throw new InvalidDataException(
                $"Pose approval requires an explicit provisional candidate for '{asset.Manifest.Id}'.");
        Validate(
            asset,
            policy,
            allowProvisional: true);

        IReadOnlyList<ResolvedPose> selected =
            Resolve(asset, policy, provisional: true);
        string reviewDirectory =
            Path.Combine(
                root,
                "Store",
                "Poses",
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
                "Stored pose visual review changed while approving.");

        PoseApprovalContext context = Context();
        var approvals = new List<PoseApproval>();
        foreach (var group in selected
                     .GroupBy(
                         take => (
                             take.Id,
                             take.Revision,
                             take.Family,
                             take.PoseSetSha256))
                     .OrderBy(
                         group => group.Key.Family,
                         StringComparer.Ordinal))
        {
            List<string> comparisonCheckpoints =
                review.ComparisonCheckpoints[group.Key.Family];
            var approval = new PoseApproval
            {
                Version = PoseApproval.CurrentVersion,
                PoseSetId = group.Key.Id,
                Revision = group.Key.Revision,
                PoseSetSha256 = group.Key.PoseSetSha256,
                PoseFingerprintSha256 = PoseApproval.Fingerprint(
                    group.Key.PoseSetSha256,
                    context.AdaptationContract),
                PoseProfile = asset.Manifest.PoseProfile ?? string.Empty,
                Form = asset.Manifest.Kind == "model"
                    ? asset.Manifest.Classification?.Form
                    : asset.Manifest.Form,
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
                ReviewedPoses = group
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
                "Poses",
                "Approvals");
        Directory.CreateDirectory(approvalDirectory);
        foreach (PoseApproval approval in approvals)
        {
            string form =
                string.IsNullOrWhiteSpace(approval.Form)
                    ? "avatar"
                    : approval.Form;
            string file =
                approval.PoseSetId +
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

    internal PoseCompositionPlan Validate(
        AssetRecord asset,
        PoseProfilePolicy policy,
        bool allowProvisional)
    {
        var evidence = PoseCompositionProvenance.Read(asset)
            ?? throw new InvalidDataException($"Missing pose composition evidence for '{asset.Manifest.Id}'.");
        if (evidence.Provisional && !allowProvisional)
            throw new InvalidDataException($"Provisional pose composition cannot publish '{asset.Manifest.Id}'.");
        var expected = Compose(asset, policy, evidence.Provisional);
        PoseCompositionProvenance.RequireCurrent(
            asset,
            expected,
            expected.Compilation,
            Context(),
            evidence,
            allowProvisional);
        return expected;
    }
}
