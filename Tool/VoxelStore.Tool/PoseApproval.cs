using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace VoxelStore.Tool;

// The record is evidence of an explicit review, not an approval generator.
// Capture review acceptance and evidence persistence remain the proof owner's responsibility.
internal sealed record PoseApprovalContext(
    string ProviderRevision, string ProviderWorkflowSha256, string AdaptationContract);

internal sealed class PoseApproval
{
    internal const int CurrentVersion = 2;
    public int Version { get; set; }
    public string PoseSetId { get; set; } = "";
    public int Revision { get; set; }
    public string PoseSetSha256 { get; set; } = "";
    public string PoseFingerprintSha256 { get; set; } = "";
    public string PoseProfile { get; set; } = "";
    public string? Form { get; set; }
    public string Family { get; set; } = "";
    public string ProviderRevision { get; set; } = "";
    public string ProviderWorkflowSha256 { get; set; } = "";
    public string AdaptationContract { get; set; } = "";
    public string ReviewedAssetId { get; set; } = "";
    public string CaptureReportSha256 { get; set; } = "";
    public string VisualReviewSha256 { get; set; } = "";
    public string VisualReviewPath { get; set; } = "";
    public Dictionary<string, string> CaptureCheckpointSha256 { get; set; } =
        new(StringComparer.Ordinal);
    public string Outcome { get; set; } = "";
    public List<string> ReviewedPoses { get; set; } = new();

    internal static string ContentHash(PoseSet set, string family, bool loop)
    {
        // Preserve the previous family-scoped content hash for equivalent pose data.
        // "Profile" is a canonical hash member name, not public Store schema.
        var content = new
        {
            set.Version,
            set.Id,
            set.Revision,
            Profile = set.PoseProfile,
            Forms = set.Forms.OrderBy(form => form, StringComparer.Ordinal).ToArray(),
            Family = family,
            Loop = loop,
            Takes = set.Families[family]
                .OrderBy(take => take.Name, StringComparer.Ordinal)
                .ToArray()
        };
        return Hash(content);
    }

    internal static string Fingerprint(
        string poseSetSha256,
        string adaptationContract)
    {
        if (!IsSha256(poseSetSha256) ||
            string.IsNullOrWhiteSpace(adaptationContract))
            throw new InvalidDataException(
                "Pose fingerprint requires current content and adaptation identity.");
        return Hash(new
        {
            PoseSetSha256 = poseSetSha256,
            AdaptationContract = adaptationContract
        });
    }

    internal static void RequireCurrent(
        AssetManifest asset,
        IReadOnlyList<ResolvedPose> resolved,
        PoseApprovalContext context,
        IReadOnlyCollection<PoseApproval> approvals)
    {
        if (string.IsNullOrWhiteSpace(context.ProviderRevision) ||
            !IsSha256(context.ProviderWorkflowSha256) ||
            string.IsNullOrWhiteSpace(context.AdaptationContract))
            throw new InvalidDataException("Current pose approval context is incomplete.");

        foreach (var group in resolved.GroupBy(
                     pose => (
                         pose.Id,
                         pose.Revision,
                         pose.Family,
                         pose.PoseSetSha256)))
        {
            var matching = approvals.Where(approval =>
                approval.PoseSetId == group.Key.Id &&
                approval.PoseProfile == asset.PoseProfile &&
                approval.Form == (asset.Kind == "model" ? asset.Classification?.Form : asset.Form) &&
                approval.Family == group.Key.Family).ToArray();
            if (matching.Length != 1)
                throw new InvalidDataException(
                    $"Missing or ambiguous approved pose evidence for '{asset.Id}/{group.Key.Family}'.");

            var approval = matching[0];
            var names = group.Select(pose => pose.Take.Name)
                .OrderBy(name => name, StringComparer.Ordinal);
            string expectedFingerprint =
                Fingerprint(group.Key.PoseSetSha256, context.AdaptationContract);

            if (approval.Version != CurrentVersion ||
                approval.Revision != group.Key.Revision ||
                approval.PoseSetSha256 != group.Key.PoseSetSha256 ||
                approval.PoseFingerprintSha256 != expectedFingerprint ||
                approval.ProviderRevision != context.ProviderRevision ||
                approval.ProviderWorkflowSha256 != context.ProviderWorkflowSha256 ||
                approval.AdaptationContract != context.AdaptationContract ||
                approval.Outcome != "PASS" ||
                string.IsNullOrWhiteSpace(approval.ReviewedAssetId) ||
                !IsSha256(approval.CaptureReportSha256) ||
                !IsSha256(approval.VisualReviewSha256) ||
                approval.ReviewedPoses == null ||
                !approval.ReviewedPoses
                    .OrderBy(name => name, StringComparer.Ordinal)
                    .SequenceEqual(names, StringComparer.Ordinal))
                throw new InvalidDataException(
                    $"Stale or incomplete approved pose evidence for '{asset.Id}/{group.Key.Family}'.");
        }
    }

    private static string Hash(object content) =>
        Convert.ToHexString(
                SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(content)))
            .ToLowerInvariant();

    private static bool IsSha256(string value) =>
        value != null &&
        Regex.IsMatch(
            value,
            "^[0-9a-f]{64}$",
            RegexOptions.CultureInvariant);
}
