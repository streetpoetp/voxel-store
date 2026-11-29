using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace VoxelStore.Tool;

// The record is evidence of an explicit review, not an approval generator.
// Capture review acceptance and evidence persistence remain the proof owner's responsibility.
internal sealed record AnimationTemplateApprovalContext(
    string ProviderRevision, string ProviderWorkflowSha256, string AdaptationContract);

internal sealed class AnimationTemplateApproval
{
    public int Version { get; set; }
    public string TemplateId { get; set; } = "";
    public int Revision { get; set; }
    public string TemplateSha256 { get; set; } = "";
    public string Profile { get; set; } = "";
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
    public List<string> ReviewedClips { get; set; } = new();

    internal static string Fingerprint(AnimationTemplateSet set, string family, bool loop)
    {
        // Family-scoped, order-stable fingerprint. Any motion or applicability edit
        // invalidates an old approval, even if the author forgot to bump the revision.
        var content = new
        {
            set.Version, set.Id, set.Revision, set.Profile,
            Forms = set.Forms.OrderBy(form => form, StringComparer.Ordinal).ToArray(),
            Family = family, Loop = loop,
            Takes = set.Families[family].OrderBy(take => take.Name, StringComparer.Ordinal).ToArray()
        };
        return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(content))).ToLowerInvariant();
    }

    internal static void RequireCurrent(
        AssetManifest asset,
        IReadOnlyList<ResolvedAnimationTemplate> resolved,
        AnimationTemplateApprovalContext context,
        IReadOnlyCollection<AnimationTemplateApproval> approvals)
    {
        if (string.IsNullOrWhiteSpace(context.ProviderRevision) ||
            !IsSha256(context.ProviderWorkflowSha256) ||
            string.IsNullOrWhiteSpace(context.AdaptationContract))
            throw new InvalidDataException("Current template approval context is incomplete.");

        foreach (var group in resolved.GroupBy(take => (take.Id, take.Revision, take.Family, take.TemplateSha256)))
        {
            var matching = approvals.Where(approval =>
                approval.TemplateId == group.Key.Id &&
                approval.Profile == asset.AnimationProfile &&
                approval.Form == asset.Form &&
                approval.Family == group.Key.Family).ToArray();
            if (matching.Length != 1)
                throw new InvalidDataException($"Missing or ambiguous approved template evidence for '{asset.Id}/{group.Key.Family}'.");
            var approval = matching[0];
            var names = group.Select(take => take.Take.Name).OrderBy(name => name, StringComparer.Ordinal);
            if (approval.Version != 1 ||
                approval.Revision != group.Key.Revision ||
                approval.TemplateSha256 != group.Key.TemplateSha256 ||
                approval.ProviderRevision != context.ProviderRevision ||
                approval.ProviderWorkflowSha256 != context.ProviderWorkflowSha256 ||
                approval.AdaptationContract != context.AdaptationContract ||
                approval.Outcome != "PASS" ||
                string.IsNullOrWhiteSpace(approval.ReviewedAssetId) ||
                !IsSha256(approval.CaptureReportSha256) ||
                !IsSha256(approval.VisualReviewSha256) ||
                approval.ReviewedClips == null ||
                !approval.ReviewedClips.OrderBy(name => name, StringComparer.Ordinal).SequenceEqual(names, StringComparer.Ordinal))
                throw new InvalidDataException($"Stale or incomplete approved template evidence for '{asset.Id}/{group.Key.Family}'.");
        }
    }

    private static bool IsSha256(string value) =>
        value != null && Regex.IsMatch(value, "^[0-9a-f]{64}$", RegexOptions.CultureInvariant);
}
