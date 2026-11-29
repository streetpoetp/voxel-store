using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Hero.Voxel.Tool;

namespace VoxelStore.Tool;

internal sealed class AnimationTemplateOverrideFile
{
    public int Version { get; set; }
    public List<AnimationTemplateOverride> Takes { get; set; } = new();
}

internal sealed class AnimationTemplateOverride
{
    public string TemplateId { get; set; } = "";
    public int Revision { get; set; }
    public string TemplateSha256 { get; set; } = "";
    public string Rationale { get; set; } = "";
    // Explicit source-coordinate clip; never changes geometry, profile or loop policy.
    public AnimationClipSpec Clip { get; set; } = new();
}

internal sealed record AnimationTemplateSelection(
    string Clip, string TemplateId, int Revision, string TemplateSha256, string? OverrideSha256);

internal static class AnimationTemplateOverrides
{
    internal static string PathFor(AssetRecord asset) => asset.SourceBase + ".template-overrides.yaml";

    internal static IReadOnlyDictionary<string, AnimationTemplateOverride> Load(
        AssetRecord asset, AnimationTemplateGeometry geometry,
        IReadOnlyList<ResolvedAnimationTemplate> templates)
    {
        string path = PathFor(asset);
        if (!File.Exists(path))
            return new Dictionary<string, AnimationTemplateOverride>(StringComparer.Ordinal);
        var document = ContractYaml.Load<AnimationTemplateOverrideFile>(path);
        if (document.Version != 1 || document.Takes == null || document.Takes.Count == 0)
            throw new InvalidDataException($"Invalid template override document for '{asset.Manifest.Id}'.");
        var selected = templates.ToDictionary(t => t.Take.Name, StringComparer.Ordinal);
        var result = new Dictionary<string, AnimationTemplateOverride>(StringComparer.Ordinal);
        foreach (var item in document.Takes)
        {
            string? name = item?.Clip?.Clip;
            if (item == null || string.IsNullOrWhiteSpace(name) || !selected.TryGetValue(name, out var template) ||
                !result.TryAdd(name, item))
                throw new InvalidDataException($"Unknown or duplicate template override '{name}' for '{asset.Manifest.Id}'.");
            if (item.TemplateId != template.Id || item.Revision != template.Revision ||
                item.TemplateSha256 != template.TemplateSha256)
                throw new InvalidDataException($"Stale template override '{name}' for '{asset.Manifest.Id}'; explicitly rebase the override.");
            if (string.IsNullOrWhiteSpace(item.Rationale) || item.Clip.Loop != template.Loop ||
                item.Clip.Tracks == null || item.Clip.Tracks.Count != 1 ||
                item.Clip.Tracks[0].Part != geometry.PartName)
                throw new InvalidDataException($"Invalid template override '{name}' for '{asset.Manifest.Id}'.");
        }
        return result;
    }

    internal static string Hash(AnimationTemplateOverride item) =>
        AnimationTemplateProvenance.Hash(JsonSerializer.SerializeToUtf8Bytes(item));
}

internal sealed class AnimationTemplateApplicationEvidence
{
    public int Version { get; set; } = 1;
    public string AssetId { get; set; } = "";
    public string Profile { get; set; } = "";
    public string? Form { get; set; }
    public string ProviderRevision { get; set; } = "";
    public string ProviderWorkflowSha256 { get; set; } = "";
    public string AdaptationContract { get; set; } = "";
    public string GeometrySha256 { get; set; } = "";
    public string EffectiveAnimationSha256 { get; set; } = "";
    public string? OverrideFileSha256 { get; set; }
    public bool Provisional { get; set; }
    public List<AnimationTemplateSelection> Selections { get; set; } = new();
}

internal static class AnimationTemplateProvenance
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    internal static string PathFor(AssetRecord asset) =>
        Path.Combine(asset.ProofDirectory, "Animation", "template-application.generated.json");

    internal static AnimationTemplateApplicationEvidence? Read(AssetRecord asset)
    {
        string path = PathFor(asset);
        return File.Exists(path)
            ? JsonSerializer.Deserialize<AnimationTemplateApplicationEvidence>(File.ReadAllText(path), JsonOptions)
                ?? throw new InvalidDataException($"Invalid template application evidence for '{asset.Manifest.Id}'.")
            : null;
    }

    internal static AnimationTemplateApplicationEvidence Create(
        AssetRecord asset, AnimationTemplateSourcePlan plan,
        AnimationTemplateApprovalContext context, bool provisional)
    {
        string overrides = AnimationTemplateOverrides.PathFor(asset);
        return new AnimationTemplateApplicationEvidence
        {
            AssetId = asset.Manifest.Id,
            Profile = asset.Manifest.AnimationProfile ?? throw new InvalidDataException("Animation profile is required."),
            Form = asset.Manifest.Form,
            ProviderRevision = context.ProviderRevision,
            ProviderWorkflowSha256 = context.ProviderWorkflowSha256,
            AdaptationContract = context.AdaptationContract,
            GeometrySha256 = GeometryHash(
                plan.Geometry,
                plan.GeometryCompilation),
            EffectiveAnimationSha256 = AnimationHash(plan.Compilation),
            OverrideFileSha256 = File.Exists(overrides) ? EvidenceHash.HashFile(overrides) : null,
            Provisional = provisional,
            Selections = plan.Selections.ToList()
        };
    }

    // Detect effective-motion drift independently from model source storage.
    // An intentional template/override revision can be recomposed as long as
    // the effective animation still matches its recorded output.
    internal static void RequireNoDrift(
        AssetRecord asset, VoxelCompilation current, AnimationTemplateApplicationEvidence? recorded)
    {
        if (recorded == null) return;
        if (recorded.Version != 1 || recorded.AssetId != asset.Manifest.Id ||
            recorded.EffectiveAnimationSha256 != AnimationHash(current))
            throw new InvalidDataException($"Unexplained animation source drift for '{asset.Manifest.Id}'; reconcile explicit overrides before reapplying.");
    }

    internal static void RequireCurrent(
        AssetRecord asset, AnimationTemplateSourcePlan expected,
        VoxelCompilation current, AnimationTemplateApprovalContext context,
        AnimationTemplateApplicationEvidence? recorded, bool allowProvisional)
    {
        if (recorded == null)
            throw new InvalidDataException($"Missing template application evidence for '{asset.Manifest.Id}'.");
        RequireNoDrift(asset, current, recorded);
        if (!allowProvisional && recorded.Provisional)
            throw new InvalidDataException($"Provisional template application cannot publish '{asset.Manifest.Id}'.");
        var desired = Create(asset, expected, context, recorded.Provisional);
        if (JsonSerializer.Serialize(recorded, JsonOptions) != JsonSerializer.Serialize(desired, JsonOptions) ||
            AnimationHash(current) != desired.EffectiveAnimationSha256)
            throw new InvalidDataException($"Stale template application evidence for '{asset.Manifest.Id}'.");
    }

    internal static void Write(AssetRecord asset, AnimationTemplateSourcePlan plan,
        AnimationTemplateApplicationEvidence evidence)
    {
        plan.RequireSourceUnchanged();
        if (evidence.AssetId != asset.Manifest.Id || evidence.EffectiveAnimationSha256 != AnimationHash(plan.Compilation))
            throw new InvalidDataException($"Template application evidence does not describe the prepared source for '{asset.Manifest.Id}'.");
        string path = PathFor(asset);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temp, JsonSerializer.Serialize(evidence, JsonOptions));
            plan.RequireSourceUnchanged();
            File.Move(temp, path, overwrite: true);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }

    internal static string AnimationHash(VoxelCompilation compilation) =>
        Hash(Encoding.UTF8.GetBytes(GeneratedAnimationManifestWriter.Serialize(compilation)
            .Replace("\r\n", "\n", StringComparison.Ordinal)));

    private static string GeometryHash(AnimationTemplateGeometry geometry, VoxelCompilation compilation)
    {
        float[] V(System.Numerics.Vector3 v) => new[] { v.X, v.Y, v.Z };
        return Hash(JsonSerializer.SerializeToUtf8Bytes(new
        {
            geometry.PartName, geometry.VoxelsPerUnit,
            Pivot = V(geometry.Pivot), Bind = V(geometry.BindPosition),
            Mount = geometry.MountPosition.HasValue ? V(geometry.MountPosition.Value) : null,
            Min = V(geometry.Min), Max = V(geometry.Max), Scale = V(geometry.TranslationScaleInVoxels),
            Geometry = Hash(MagicaVoxelWriter.WriteToBytes(compilation))
        }));
    }

    internal static string Hash(byte[] bytes) =>
        Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}
