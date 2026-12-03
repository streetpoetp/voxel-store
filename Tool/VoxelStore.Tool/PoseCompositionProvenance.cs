using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Hero.Voxel.Tool;

namespace VoxelStore.Tool;

internal sealed class PoseOverrideFile
{
    public int Version { get; set; }
    public List<PoseOverride> Takes { get; set; } = new();
}

internal sealed class PoseOverride
{
    public string PoseSetId { get; set; } = "";
    public int Revision { get; set; }
    public string PoseSetSha256 { get; set; } = "";
    public string Rationale { get; set; } = "";
    // Provider representation of one Store pose; never changes geometry,
    // pose-profile authority, or loop policy.
    public AnimationClipSpec Pose { get; set; } = new();
}

internal sealed record PoseSelection(
    string Pose,
    string Family,
    string PoseSetId,
    int Revision,
    string PoseSetSha256,
    string? OverrideSha256);

internal static class PoseOverrides
{
    internal static string PathFor(AssetRecord asset) =>
        asset.SourceBase + ".pose-overrides.yaml";

    internal static IReadOnlyDictionary<string, PoseOverride> Load(
        AssetRecord asset,
        PoseGeometry geometry,
        IReadOnlyList<ResolvedPose> poses)
    {
        string path = PathFor(asset);
        if (!File.Exists(path))
            return new Dictionary<string, PoseOverride>(StringComparer.Ordinal);

        var document = ContractYaml.Load<PoseOverrideFile>(path);
        if (document.Version != 1 ||
            document.Takes == null ||
            document.Takes.Count == 0)
            throw new InvalidDataException(
                $"Invalid pose override document for '{asset.Manifest.Id}'.");

        var selected = poses.ToDictionary(
            pose => pose.Take.Name,
            StringComparer.Ordinal);
        var result =
            new Dictionary<string, PoseOverride>(StringComparer.Ordinal);

        foreach (var item in document.Takes)
        {
            string? name = item?.Pose?.Clip;
            if (item == null ||
                string.IsNullOrWhiteSpace(name) ||
                !selected.TryGetValue(name, out var pose) ||
                !result.TryAdd(name, item))
                throw new InvalidDataException(
                    $"Unknown or duplicate pose override '{name}' for '{asset.Manifest.Id}'.");

            if (item.PoseSetId != pose.Id ||
                item.Revision != pose.Revision ||
                item.PoseSetSha256 != pose.PoseSetSha256)
                throw new InvalidDataException(
                    $"Stale pose override '{name}' for '{asset.Manifest.Id}'; explicitly rebase the override.");

            if (string.IsNullOrWhiteSpace(item.Rationale) ||
                item.Pose.Family != pose.Family ||
                item.Pose.Loop != pose.Loop ||
                item.Pose.Tracks == null ||
                item.Pose.Tracks.Count != 1 ||
                item.Pose.Tracks[0].Part != geometry.PartName)
                throw new InvalidDataException(
                    $"Invalid pose override '{name}' for '{asset.Manifest.Id}'.");
        }

        return result;
    }

    internal static string Hash(PoseOverride item) =>
        PoseCompositionProvenance.Hash(
            JsonSerializer.SerializeToUtf8Bytes(item));
}

internal sealed class PoseCompositionEvidence
{
    public int Version { get; set; } = 2;
    public string AssetId { get; set; } = "";
    public string PoseProfile { get; set; } = "";
    public string? Form { get; set; }
    public string ProviderRevision { get; set; } = "";
    public string ProviderWorkflowSha256 { get; set; } = "";
    public string AdaptationContract { get; set; } = "";
    public string GeometrySha256 { get; set; } = "";
    public string EffectiveProviderAnimationSha256 { get; set; } = "";
    public string? PoseOverrideFileSha256 { get; set; }
    public bool Provisional { get; set; }
    public List<PoseSelection> Selections { get; set; } = new();
}

internal static class PoseCompositionProvenance
{
    private static readonly JsonSerializerOptions JsonOptions =
        new() { WriteIndented = true };

    internal static string PathFor(AssetRecord asset) =>
        Path.Combine(
            asset.ProofDirectory,
            "Pose",
            "pose-composition.generated.json");

    internal static PoseCompositionEvidence? Read(AssetRecord asset)
    {
        string path = PathFor(asset);
        return File.Exists(path)
            ? JsonSerializer.Deserialize<PoseCompositionEvidence>(
                  File.ReadAllText(path),
                  JsonOptions)
              ?? throw new InvalidDataException(
                  $"Invalid pose composition evidence for '{asset.Manifest.Id}'.")
            : null;
    }

    internal static PoseCompositionEvidence Create(
        AssetRecord asset,
        PoseCompositionPlan plan,
        PoseApprovalContext context,
        bool provisional)
    {
        string overrides = PoseOverrides.PathFor(asset);
        return new PoseCompositionEvidence
        {
            AssetId = asset.Manifest.Id,
            PoseProfile = asset.Manifest.PoseProfile
                ?? throw new InvalidDataException(
                    "Pose profile is required."),
            Form = asset.Manifest.Kind == "model"
                ? asset.Manifest.Classification?.Form
                : asset.Manifest.Form,
            ProviderRevision = context.ProviderRevision,
            ProviderWorkflowSha256 = context.ProviderWorkflowSha256,
            AdaptationContract = context.AdaptationContract,
            GeometrySha256 = GeometryHash(
                plan.Geometry,
                plan.GeometryCompilation),
            EffectiveProviderAnimationSha256 =
                ProviderAnimationHash(plan.Compilation),
            PoseOverrideFileSha256 =
                File.Exists(overrides)
                    ? EvidenceHash.HashFile(overrides)
                    : null,
            Provisional = provisional,
            Selections = plan.Selections.ToList()
        };
    }

    // Detect effective provider-animation drift independently from Store
    // pose-authority storage or terminology.
    internal static void RequireNoDrift(
        AssetRecord asset,
        VoxelCompilation current,
        PoseCompositionEvidence? recorded)
    {
        if (recorded == null)
            return;

        if (recorded.Version != 2 ||
            recorded.AssetId != asset.Manifest.Id ||
            recorded.EffectiveProviderAnimationSha256 !=
                ProviderAnimationHash(current))
            throw new InvalidDataException(
                $"Unexplained provider-animation drift for '{asset.Manifest.Id}'; reconcile explicit pose overrides before recomposing.");
    }

    internal static void RequireCurrent(
        AssetRecord asset,
        PoseCompositionPlan expected,
        VoxelCompilation current,
        PoseApprovalContext context,
        PoseCompositionEvidence? recorded,
        bool allowProvisional)
    {
        if (recorded == null)
            throw new InvalidDataException(
                $"Missing pose composition evidence for '{asset.Manifest.Id}'.");

        RequireNoDrift(asset, current, recorded);

        if (!allowProvisional && recorded.Provisional)
            throw new InvalidDataException(
                $"Provisional pose composition cannot publish '{asset.Manifest.Id}'.");

        var desired =
            Create(asset, expected, context, recorded.Provisional);
        if (JsonSerializer.Serialize(recorded, JsonOptions) !=
                JsonSerializer.Serialize(desired, JsonOptions) ||
            ProviderAnimationHash(current) !=
                desired.EffectiveProviderAnimationSha256)
            throw new InvalidDataException(
                $"Stale pose composition evidence for '{asset.Manifest.Id}'.");
    }

    internal static void Write(
        AssetRecord asset,
        PoseCompositionPlan plan,
        PoseCompositionEvidence evidence)
    {
        plan.RequireSourceUnchanged();

        if (evidence.AssetId != asset.Manifest.Id ||
            evidence.EffectiveProviderAnimationSha256 !=
                ProviderAnimationHash(plan.Compilation))
            throw new InvalidDataException(
                $"Pose composition evidence does not describe the prepared source for '{asset.Manifest.Id}'.");

        string path = PathFor(asset);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temp =
            path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(
                temp,
                JsonSerializer.Serialize(evidence, JsonOptions));
            plan.RequireSourceUnchanged();
            File.Move(temp, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
    }

    internal static string ProviderAnimationHash(
        VoxelCompilation compilation) =>
        Hash(
            Encoding.UTF8.GetBytes(
                GeneratedAnimationManifestWriter
                    .Serialize(compilation)
                    .Replace(
                        "\r\n",
                        "\n",
                        StringComparison.Ordinal)));

    private static string GeometryHash(
        PoseGeometry geometry,
        VoxelCompilation compilation)
    {
        float[] V(System.Numerics.Vector3 value) =>
            new[] { value.X, value.Y, value.Z };

        return Hash(
            JsonSerializer.SerializeToUtf8Bytes(
                new
                {
                    geometry.PartName,
                    geometry.VoxelsPerUnit,
                    Pivot = V(geometry.Pivot),
                    Bind = V(geometry.BindPosition),
                    Mount =
                        geometry.MountPosition.HasValue
                            ? V(geometry.MountPosition.Value)
                            : null,
                    Min = V(geometry.Min),
                    Max = V(geometry.Max),
                    Scale = V(
                        geometry.TranslationScaleInVoxels),
                    Geometry = Hash(
                        MagicaVoxelWriter.WriteToBytes(compilation))
                }));
    }

    internal static string Hash(byte[] bytes) =>
        Convert.ToHexString(SHA256.HashData(bytes))
            .ToLowerInvariant();
}
