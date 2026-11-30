using Hero.Voxel.Tool;

namespace VoxelStore.Tool;

internal sealed record NormalizedModelClassification(
    string Kind,
    string? Morphology,
    string? Form,
    IReadOnlyList<string> Traits);

internal sealed record ModelPhysicalInterface(
    string Capability,
    string Side,
    string Frame,
    bool IsParentSocket,
    CompiledSocket Socket);

internal static class ModelFoundation
{
    private static readonly HashSet<string> InterfaceSides =
        new(StringComparer.Ordinal) { "Any", "Left", "Right", "Center" };

    internal static NormalizedModelClassification NormalizeClassification(
        AssetManifest manifest)
    {
        if (manifest.Kind == "model")
        {
            AssetClassification classification = manifest.Classification
                ?? throw new InvalidDataException(
                    $"General model '{manifest.Id}' requires classification metadata.");
            return new NormalizedModelClassification(
                manifest.Kind,
                classification.Morphology.Trim(),
                NormalizeOptional(classification.Form),
                NormalizeTraits(classification.Traits));
        }

        return new NormalizedModelClassification(
            manifest.Kind,
            null,
            NormalizeOptional(manifest.Form),
            Array.Empty<string>());
    }

    internal static bool Matches(
        ModelSelector selector,
        AssetManifest manifest)
    {
        NormalizedModelClassification classification =
            NormalizeClassification(manifest);
        if (!string.IsNullOrWhiteSpace(selector.Kind) &&
            !string.Equals(
                selector.Kind.Trim(),
                classification.Kind,
                StringComparison.Ordinal))
            return false;
        if (!string.IsNullOrWhiteSpace(selector.Morphology) &&
            !string.Equals(
                selector.Morphology.Trim(),
                classification.Morphology,
                StringComparison.Ordinal))
            return false;
        if (!string.IsNullOrWhiteSpace(selector.Form) &&
            !string.Equals(
                selector.Form.Trim(),
                classification.Form,
                StringComparison.Ordinal))
            return false;

        HashSet<string> traits =
            new(classification.Traits, StringComparer.Ordinal);
        return NormalizeTraits(selector.TraitsAll)
            .All(traits.Contains);
    }

    internal static void ValidateSelector(
        ModelSelector selector,
        string label,
        bool requireDiscriminator = true)
    {
        if (selector == null)
            throw new InvalidDataException($"{label} selector is required.");
        string? kind = NormalizeOptional(selector.Kind);
        string? morphology = NormalizeOptional(selector.Morphology);
        string? form = NormalizeOptional(selector.Form);
        string[] traits = NormalizeTraits(selector.TraitsAll);
        if (requireDiscriminator &&
            kind == null &&
            morphology == null &&
            form == null &&
            traits.Length == 0)
        {
            throw new InvalidDataException(
                $"{label} selector must declare at least one discriminator.");
        }
        if (selector.TraitsAll.Count != traits.Length)
        {
            throw new InvalidDataException(
                $"{label} selector traitsAll must be non-empty and unique.");
        }
    }

    internal static void ValidateGeneralManifest(
        AssetManifest manifest,
        string path)
    {
        if (manifest.Kind != "model")
            throw new InvalidDataException(
                $"Version 4 asset manifest kind must be 'model' in {path}.");
        if (manifest.Classification == null ||
            string.IsNullOrWhiteSpace(manifest.Classification.Morphology))
        {
            throw new InvalidDataException(
                $"General model classification.morphology is required in {path}.");
        }
        if (manifest.Classification.Form != null &&
            string.IsNullOrWhiteSpace(manifest.Classification.Form))
        {
            throw new InvalidDataException(
                $"General model classification.form cannot be blank in {path}.");
        }
        string[] normalizedTraits =
            NormalizeTraits(manifest.Classification.Traits);
        if (normalizedTraits.Length != manifest.Classification.Traits.Count)
        {
            throw new InvalidDataException(
                $"General model classification.traits must be non-empty and unique in {path}.");
        }
        if (!manifest.Classification.Traits.SequenceEqual(
                normalizedTraits,
                StringComparer.Ordinal))
        {
            throw new InvalidDataException(
                $"General model classification.traits must use deterministic ordinal order in {path}.");
        }
        if (!string.IsNullOrWhiteSpace(manifest.Form) ||
            manifest.Attachment != null)
        {
            throw new InvalidDataException(
                $"General model v4 uses classification/interfaces instead of legacy form/attachment metadata in {path}.");
        }
        if (!string.IsNullOrWhiteSpace(manifest.Density) &&
            !string.Equals(
                manifest.Density,
                "reference-driven",
                StringComparison.Ordinal))
        {
            throw new InvalidDataException(
                $"General model density must be 'reference-driven' when declared in {path}.");
        }

        ValidateInterfaces(manifest.Interfaces, path);
    }

    internal static IReadOnlyList<ModelPhysicalInterface> ResolveInterfaces(
        AssetManifest manifest,
        VoxelCompilation compilation)
    {
        if (manifest.Kind == "avatar")
        {
            return compilation.Sockets
                .Select(ParseLegacyAvatarSocket)
                .Select(x => new ModelPhysicalInterface(
                    x.Capability,
                    x.Side,
                    x.Socket.Name,
                    true,
                    x.Socket))
                .ToArray();
        }

        if (manifest.Kind == "equipment")
        {
            AssetAttachment attachment = manifest.Attachment
                ?? throw new InvalidDataException(
                    $"Equipment '{manifest.Id}' requires attachment metadata.");
            CompiledSocket socket = RequireSocket(
                compilation,
                attachment.Anchor,
                manifest.Id);
            return new[]
            {
                new ModelPhysicalInterface(
                    attachment.Capability,
                    attachment.Side,
                    attachment.Anchor,
                    false,
                    socket)
            };
        }

        AssetInterfaces interfaces = manifest.Interfaces ?? new AssetInterfaces();
        var result = new List<ModelPhysicalInterface>();
        foreach (AssetInterface declared in interfaces.Sockets)
        {
            result.Add(new ModelPhysicalInterface(
                declared.Capability,
                declared.Side,
                declared.Frame,
                true,
                RequireSocket(compilation, declared.Frame, manifest.Id)));
        }
        foreach (AssetInterface declared in interfaces.Anchors)
        {
            result.Add(new ModelPhysicalInterface(
                declared.Capability,
                declared.Side,
                declared.Frame,
                false,
                RequireSocket(compilation, declared.Frame, manifest.Id)));
        }
        return result;
    }

    internal static bool InterfaceSidesCompatible(
        string parentSide,
        string childSide) =>
        string.Equals(parentSide, "Any", StringComparison.Ordinal) ||
        string.Equals(childSide, "Any", StringComparison.Ordinal) ||
        string.Equals(parentSide, childSide, StringComparison.Ordinal);

    internal static bool IsPoseAuthored(AssetManifest manifest) =>
        manifest.Version != 4 ||
        manifest.Kind != "model" ||
        !string.IsNullOrWhiteSpace(manifest.PoseProfile);

    internal static void ValidateGeneralRoot(VoxelCompilation compilation)
    {
        if (compilation.VoxelsPerUnit <= 0)
            throw new InvalidDataException(
                "General model voxelsPerUnit must be positive.");
        if (compilation.Parts.Count == 0)
            throw new InvalidDataException(
                "General model must contain at least one authored part.");
        if (compilation.AssemblyOrigin == null ||
            string.IsNullOrWhiteSpace(compilation.AssemblyOrigin.PartName))
        {
            throw new InvalidDataException(
                "General model requires one explicit assemblyOrigin root part.");
        }

        CompiledPart root = compilation.Parts.SingleOrDefault(
            part => string.Equals(
                part.Name,
                compilation.AssemblyOrigin.PartName,
                StringComparison.Ordinal))
            ?? throw new InvalidDataException(
                "General model assemblyOrigin must reference an authored part.");
        CompiledPart[] roots = compilation.Parts
            .Where(part => part.ParentName == null)
            .ToArray();
        if (roots.Length != 1 ||
            !string.Equals(
                roots[0].Name,
                root.Name,
                StringComparison.Ordinal))
        {
            throw new InvalidDataException(
                "General model must have one unambiguous root part matching assemblyOrigin.");
        }
        if (root.Transform.Translation != default ||
            root.Transform.Rotation != default)
        {
            throw new InvalidDataException(
                "General model assemblyOrigin root part must use a neutral authored transform.");
        }
        if (root.Voxels.Count == 0)
            throw new InvalidDataException(
                "General model assemblyOrigin root part must contain voxel geometry.");

        int minX = root.Voxels.Min(voxel => voxel.X);
        int maxX = root.Voxels.Max(voxel => voxel.X);
        int minY = root.Voxels.Min(voxel => voxel.Y);
        int maxY = root.Voxels.Max(voxel => voxel.Y);
        int minZ = root.Voxels.Min(voxel => voxel.Z);
        var expectedPivot = new Float3(
            (minX + maxX + 1) / 2f,
            (minY + maxY + 1) / 2f,
            minZ);
        if (root.Pivot != expectedPivot)
        {
            throw new InvalidDataException(
                $"General model root pivot must be canonical bottom-center " +
                $"[{expectedPivot.X}, {expectedPivot.Y}, {expectedPivot.Z}], " +
                $"actual=[{root.Pivot.X}, {root.Pivot.Y}, {root.Pivot.Z}].");
        }

        if (compilation.Parts.Count == 1 &&
            !string.Equals(root.Name, "Body", StringComparison.Ordinal))
        {
            throw new InvalidDataException(
                "Standalone general model must use the canonical root part name 'Body'.");
        }
    }

    private static void ValidateInterfaces(
        AssetInterfaces? interfaces,
        string path)
    {
        if (interfaces == null)
            return;
        ValidateInterfaceList(interfaces.Sockets, "socket", path);
        ValidateInterfaceList(interfaces.Anchors, "anchor", path);
        string? duplicate = interfaces.Sockets
            .Concat(interfaces.Anchors)
            .GroupBy(x => x.Frame, StringComparer.Ordinal)
            .FirstOrDefault(group => group.Count() > 1)?.Key;
        if (duplicate != null)
        {
            throw new InvalidDataException(
                $"General model interface frame '{duplicate}' is declared more than once in {path}.");
        }
    }

    private static void ValidateInterfaceList(
        IReadOnlyList<AssetInterface> interfaces,
        string role,
        string path)
    {
        foreach (AssetInterface item in interfaces)
        {
            if (string.IsNullOrWhiteSpace(item.Capability) ||
                string.IsNullOrWhiteSpace(item.Frame))
            {
                throw new InvalidDataException(
                    $"General model {role} capability/frame are required in {path}.");
            }
            if (!InterfaceSides.Contains(item.Side))
            {
                throw new InvalidDataException(
                    $"General model {role} side '{item.Side}' is unsupported in {path}.");
            }
        }
    }

    private static CompiledSocket RequireSocket(
        VoxelCompilation compilation,
        string frame,
        string assetId) =>
        compilation.Sockets.SingleOrDefault(
            socket => string.Equals(
                socket.Name,
                frame,
                StringComparison.Ordinal))
        ?? throw new InvalidDataException(
            $"Model '{assetId}' declares interface frame '{frame}' but compiled source does not expose that socket.");

    private static (string Capability, string Side, CompiledSocket Socket)
        ParseLegacyAvatarSocket(CompiledSocket socket)
    {
        string[] parts = socket.Name.Split('.');
        if (parts.Length != 4 ||
            parts[0] != "Equip" ||
            string.IsNullOrWhiteSpace(parts[1]) ||
            parts[2] is not ("Left" or "Right" or "Center") ||
            !int.TryParse(parts[3], out int instance) ||
            instance < 0)
        {
            throw new InvalidDataException(
                $"Equipment slot '{socket.Name}' must match Equip.<Capability>.<Side>.<Instance>.");
        }
        return (parts[1], parts[2], socket);
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();

    private static string[] NormalizeTraits(IEnumerable<string>? values) =>
        (values ?? Array.Empty<string>())
        .Where(value => !string.IsNullOrWhiteSpace(value))
        .Select(value => value.Trim())
        .Distinct(StringComparer.Ordinal)
        .OrderBy(value => value, StringComparer.Ordinal)
        .ToArray();
}
