using System.Text;
using System.Text.Json;
using Hero.Voxel.Tool;
using YamlDotNet.RepresentationModel;

namespace VoxelStore.Tool;

// Reusable poses compose with geometry in memory. Authoritative model YAML remains
// geometry-only; Hero.Voxel still compiles the effective VoxelSpec.
internal sealed record PoseCompositionPlan(
    string Path, byte[] SourceBytes, VoxelSpecDocument EffectiveSource,
    PoseGeometry Geometry, VoxelCompilation GeometryCompilation,
    VoxelCompilation Compilation,
    IReadOnlyList<PoseSelection> Selections)
{
    internal void RequireSourceUnchanged()
    {
        if (!File.ReadAllBytes(Path).AsSpan().SequenceEqual(SourceBytes))
            throw new InvalidDataException(
                $"Geometry source changed after pose composition: '{Path}'.");
    }
}

internal static class PoseCompositionSource
{
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);

    internal static PoseCompositionPlan Prepare(
        AssetRecord asset, IReadOnlyList<ResolvedPose> poses)
    {
        // Current catalog has inline VoxelSpec authority only. A provider
        // editable override would supersede the generated sibling: do not
        // silently edit an inactive source or infer its effective geometry.
        if (File.Exists(asset.SourceBase + ".vox") || File.Exists(asset.SourceBase + ".animation.yaml"))
            throw new InvalidDataException($"Pose composition requires explicit reconciliation of the effective source override for '{asset.Manifest.Id}'.");
        if (poses.Count == 0)
            throw new InvalidDataException($"No reusable poses selected for '{asset.Manifest.Id}'.");

        string path = asset.SourceBase + ".voxel.yaml";
        byte[] original = File.ReadAllBytes(path);
        bool bom = original.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf });
        string yaml = StrictUtf8.GetString(original, bom ? 3 : 0, original.Length - (bom ? 3 : 0));
        VoxelSpecDocument source = VoxelSpecYaml.ParseSpec(yaml);
        if (source.Animations is { Count: > 0 })
            throw new InvalidDataException(
                $"Pose-managed model source must be geometry-only; remove duplicated inline animations for '{asset.Manifest.Id}'.");
        PaletteSpec palette = VoxelSpecYaml.LoadPalette(asset.PalettePath);
        VoxelCompilation geometryCompilation = VoxelSpecCompiler.Compile(source, palette);
        PoseGeometry geometry =
            PoseGeometry.Resolve(asset.Manifest, geometryCompilation);
        var ordered = poses.OrderBy(t => t.Take.Name, StringComparer.Ordinal).ToArray();
        bool attachable = asset.Manifest.Interfaces?.Anchors.Any(anchor =>
            !string.IsNullOrWhiteSpace(anchor.Capability) &&
            !string.IsNullOrWhiteSpace(anchor.Frame)) == true;
        if (ordered.Any(pose => pose.Take.ReferenceInfluence != null) &&
            !attachable)
            throw new InvalidDataException(
                $"Pose reference influence requires an attachable model contract for '{asset.Manifest.Id}'.");
        if (ordered.Select(t => t.Take.Name).Distinct(StringComparer.Ordinal).Count() != ordered.Length)
            throw new InvalidDataException($"Duplicate selected poses for '{asset.Manifest.Id}'.");
        var overrides = PoseOverrides.Load(asset, geometry, ordered);
        var clips = ordered.Select(t => overrides.TryGetValue(t.Take.Name, out var item)
            ? item.Pose : PoseApplicator.Materialize(geometry, source, palette, t)).ToList();
        var selections = ordered.Select(t => new PoseSelection(t.Take.Name, t.Family, t.Id,
            t.Revision, t.PoseSetSha256, overrides.TryGetValue(t.Take.Name, out var item)
                ? PoseOverrides.Hash(item) : null)).ToArray();
        var effective = new VoxelSpecDocument
        {
            Name = source.Name,
            VoxelsPerUnit = source.VoxelsPerUnit,
            AssemblyOrigin = source.AssemblyOrigin,
            Parts = source.Parts,
            Sockets = source.Sockets,
            Animations = clips
        };
        VoxelCompilation after = VoxelSpecCompiler.Compile(effective, palette);
        if (GeometryContract(source) != GeometryContract(effective) ||
            !MagicaVoxelWriter.WriteToBytes(geometryCompilation).AsSpan()
                .SequenceEqual(MagicaVoxelWriter.WriteToBytes(after)))
            throw new InvalidDataException(
                $"Pose composition changed non-animation geometry for '{asset.Manifest.Id}'.");
        if (!after.Animations
                .Select(clip => (clip.Name, clip.Family))
                .SequenceEqual(
                    clips.Select(clip => (clip.Clip ?? string.Empty, clip.Family))))
            throw new InvalidDataException(
                $"Composed pose name/family inventory did not round-trip for '{asset.Manifest.Id}'.");
        return new(
            path,
            original,
            effective,
            geometry,
            geometryCompilation,
            after,
            selections);
    }

    internal static bool StripInlineAnimations(AssetRecord asset, bool write)
    {
        string path = asset.SourceBase + ".voxel.yaml";
        byte[] original = File.ReadAllBytes(path);
        bool bom = original.AsSpan().StartsWith(new byte[] { 0xef, 0xbb, 0xbf });
        string yaml = StrictUtf8.GetString(
            original,
            bom ? 3 : 0,
            original.Length - (bom ? 3 : 0));
        VoxelSpecDocument beforeSource = VoxelSpecYaml.ParseSpec(yaml);
        if (beforeSource.Animations is not { Count: > 0 })
            return false;
        PaletteSpec palette = VoxelSpecYaml.LoadPalette(asset.PalettePath);
        VoxelCompilation before = VoxelSpecCompiler.Compile(beforeSource, palette);
        string geometryOnlyYaml = RemoveAnimationBlock(yaml);
        VoxelSpecDocument afterSource = VoxelSpecYaml.ParseSpec(geometryOnlyYaml);
        if (afterSource.Animations is { Count: > 0 })
            throw new InvalidDataException(
                $"Inline animation removal failed for '{asset.Manifest.Id}'.");
        VoxelCompilation after = VoxelSpecCompiler.Compile(afterSource, palette);
        if (GeometryContract(beforeSource) != GeometryContract(afterSource) ||
            !MagicaVoxelWriter.WriteToBytes(before).AsSpan()
                .SequenceEqual(MagicaVoxelWriter.WriteToBytes(after)))
            throw new InvalidDataException(
                $"Inline animation removal changed geometry for '{asset.Manifest.Id}'.");
        if (!write)
            return true;
        byte[] updated = StrictUtf8.GetBytes(geometryOnlyYaml);
        if (bom)
            updated = new byte[] { 0xef, 0xbb, 0xbf }.Concat(updated).ToArray();
        if (!File.ReadAllBytes(path).AsSpan().SequenceEqual(original))
            throw new InvalidDataException(
                $"Geometry source changed while removing inline animations: '{path}'.");
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllBytes(temp, updated);
            File.Move(temp, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temp))
                File.Delete(temp);
        }
        return true;
    }

    private static string GeometryContract(VoxelSpecDocument source) => JsonSerializer.Serialize(new
    {
        source.Name, source.VoxelsPerUnit, source.AssemblyOrigin, source.Parts, source.Sockets
    });

    private static string RemoveAnimationBlock(string yaml)
    {
        var stream = new YamlStream();
        stream.Load(new StringReader(yaml));
        if (stream.Documents.Count != 1 || stream.Documents[0].RootNode is not YamlMappingNode root)
            throw new InvalidDataException("Pose composition requires one VoxelSpec YAML mapping.");
        var keys = root.Children.Keys.OfType<YamlScalarNode>().ToArray();
        var animationKeys = keys.Where(key => key.Value == "animations").ToArray();
        if (animationKeys.Length > 1)
            throw new InvalidDataException("Duplicate animation source block.");

        if (animationKeys.Length == 0)
            return yaml;
        int keyIndex = checked((int)animationKeys[0].Start.Index);
        int start = LineStart(yaml, keyIndex);
        if (yaml.AsSpan(start, keyIndex - start).Trim().Length != 0)
            throw new InvalidDataException("Pose composition requires a top-level block-style animations key.");
        int next = keys.Where(key => key.Start.Index > keyIndex)
            .Select(key => LineStart(yaml, checked((int)key.Start.Index))).DefaultIfEmpty(yaml.Length).Min();

        // Preserve standalone trailing comments and whitespace belonging to
        // the next section (or document footer); only replace animation data.
        int end = next;
        while (end > start)
        {
            int previousEnd = end;
            if (yaml[previousEnd - 1] == '\n') previousEnd--;
            if (previousEnd > start && yaml[previousEnd - 1] == '\r') previousEnd--;
            int lineStart = LineStart(yaml, previousEnd);
            if (lineStart < start || lineStart >= end) break;
            ReadOnlySpan<char> line = yaml.AsSpan(lineStart, previousEnd - lineStart).Trim();
            if (line.Length != 0 && line[0] != '#') break;
            end = lineStart;
        }
        return yaml[..start] + yaml[end..];
    }

    private static int LineStart(string text, int index) =>
        index == 0 ? 0 : text.LastIndexOf('\n', index - 1) + 1;
}
