using Hero.Voxel.Tool;

namespace VoxelStore.Tool;

internal sealed record NormalizedModelClassification(
    string Kind,
    string? Morphology,
    string? Form,
    IReadOnlyList<string> Traits);

internal sealed record ModelOwnedPartReference(
    string RootPartName,
    string PartAnchor,
    string TargetSocket);

internal sealed record ModelPhysicalInterface(
    string Capability,
    string Side,
    string Frame,
    bool IsParentSocket,
    CompiledSocket Socket,
    IReadOnlyList<ModelOwnedPartReference> PartReferences);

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
                    x.Socket,
                    Array.Empty<ModelOwnedPartReference>()))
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
                    socket,
                    Array.Empty<ModelOwnedPartReference>())
            };
        }

        AssetInterfaces interfaces = manifest.Interfaces ?? new AssetInterfaces();
        var result = new List<ModelPhysicalInterface>();
        foreach (AssetInterface declared in interfaces.Sockets)
        {
            CompiledSocket socket = RequireSocket(
                compilation,
                declared.Frame,
                manifest.Id);
            IReadOnlyList<ModelOwnedPartReference> partReferences =
                ResolveOwnedPartReferences(
                    manifest,
                    compilation,
                    declared,
                    socket);
            result.Add(new ModelPhysicalInterface(
                declared.Capability,
                declared.Side,
                declared.Frame,
                true,
                socket,
                partReferences));
        }
        foreach (AssetInterface declared in interfaces.Anchors)
        {
            if (declared.PartReferences is { Count: > 0 })
            {
                throw new InvalidDataException(
                    $"General model child anchor '{declared.Frame}' cannot declare partReferences.");
            }
            result.Add(new ModelPhysicalInterface(
                declared.Capability,
                declared.Side,
                declared.Frame,
                false,
                RequireSocket(compilation, declared.Frame, manifest.Id),
                Array.Empty<ModelOwnedPartReference>()));
        }
        return result;
    }

    internal static IReadOnlyList<string>
        MissingOwnedPartReferenceTargets(
            ModelPhysicalInterface parentSocket,
            VoxelCompilation childCompilation)
    {
        if (!parentSocket.IsParentSocket)
            throw new ArgumentException(
                "Owned-part references can only be checked from a parent socket.",
                nameof(parentSocket));

        HashSet<string> childSockets = childCompilation.Sockets
            .Select(socket => socket.Name)
            .ToHashSet(StringComparer.Ordinal);
        return parentSocket.PartReferences
            .Select(reference => reference.TargetSocket)
            .Where(target => !childSockets.Contains(target))
            .Distinct(StringComparer.Ordinal)
            .OrderBy(target => target, StringComparer.Ordinal)
            .ToArray();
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

        VoxelCompiledPoseEvaluation bind =
            VoxelCompiledPoseEvaluator.Evaluate(compilation, null, 0f);
        var occupied = PoseGeometry.OccupiedBounds(compilation, bind);
        var expectedPivot = new Float3(
            root.Pivot.X + (occupied.Min.X + occupied.Max.X) / 2f,
            root.Pivot.Y + (occupied.Min.Y + occupied.Max.Y) / 2f,
            root.Pivot.Z + occupied.Min.Z);
        if (!NearlyEqual(root.Pivot, expectedPivot))
        {
            throw new InvalidDataException(
                $"General model root pivot must be canonical bottom-center " +
                $"of complete assembled occupied bounds " +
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

    private static bool NearlyEqual(Float3 left, Float3 right) =>
        MathF.Abs(left.X - right.X) <= 0.0001f &&
        MathF.Abs(left.Y - right.Y) <= 0.0001f &&
        MathF.Abs(left.Z - right.Z) <= 0.0001f;

    private static void ValidateInterfaces(
        AssetInterfaces? interfaces,
        string path)
    {
        if (interfaces == null)
            return;
        ValidateInterfaceList(
            interfaces.Sockets,
            "socket",
            path,
            allowPartReferences: true);
        ValidateInterfaceList(
            interfaces.Anchors,
            "anchor",
            path,
            allowPartReferences: false);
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
        string path,
        bool allowPartReferences)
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

            IReadOnlyList<AssetPartReference> references =
                item.PartReferences ??
                throw new InvalidDataException(
                    $"General model {role} partReferences cannot be null in {path}.");
            if (!allowPartReferences && references.Count > 0)
            {
                throw new InvalidDataException(
                    $"General model {role} '{item.Frame}' cannot declare partReferences in {path}.");
            }

            var seenPartAnchors = new HashSet<string>(StringComparer.Ordinal);
            foreach (AssetPartReference reference in references)
            {
                if (reference == null ||
                    string.IsNullOrWhiteSpace(reference.PartAnchor) ||
                    string.IsNullOrWhiteSpace(reference.TargetSocket))
                {
                    throw new InvalidDataException(
                        $"General model {role} '{item.Frame}' partReferences require partAnchor and targetSocket in {path}.");
                }
                if (!seenPartAnchors.Add(reference.PartAnchor))
                {
                    throw new InvalidDataException(
                        $"General model {role} '{item.Frame}' declares duplicate partAnchor '{reference.PartAnchor}' in {path}.");
                }
            }
        }
    }

    private static IReadOnlyList<ModelOwnedPartReference>
        ResolveOwnedPartReferences(
            AssetManifest manifest,
            VoxelCompilation compilation,
            AssetInterface declared,
            CompiledSocket parentSocket)
    {
        IReadOnlyList<AssetPartReference> references =
            declared.PartReferences ?? new List<AssetPartReference>();
        if (references.Count == 0)
            return Array.Empty<ModelOwnedPartReference>();

        if (compilation.AssemblyOrigin == null ||
            !string.Equals(
                compilation.AssemblyOrigin.PartName,
                "Body",
                StringComparison.Ordinal))
        {
            throw new InvalidDataException(
                $"Model '{manifest.Id}' partReferences require canonical assemblyOrigin 'Body'.");
        }
        if (!string.Equals(
                parentSocket.ParentName,
                "Body",
                StringComparison.Ordinal))
        {
            throw new InvalidDataException(
                $"Model '{manifest.Id}' parent socket '{declared.Frame}' with partReferences must be parented directly to Body.");
        }

        var result = new ModelOwnedPartReference[references.Count];
        var seenParts = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < references.Count; i++)
        {
            AssetPartReference reference = references[i];
            if (reference == null ||
                string.IsNullOrWhiteSpace(reference.PartAnchor) ||
                string.IsNullOrWhiteSpace(reference.TargetSocket))
            {
                throw new InvalidDataException(
                    $"Model '{manifest.Id}' partReferences require non-blank partAnchor and targetSocket.");
            }

            CompiledSocket partAnchor = RequireSocket(
                compilation,
                reference.PartAnchor,
                manifest.Id);
            CompiledPart owner = compilation.Parts.SingleOrDefault(part =>
                string.Equals(
                    part.Name,
                    partAnchor.ParentName,
                    StringComparison.Ordinal))
                ?? throw new InvalidDataException(
                    $"Model '{manifest.Id}' part anchor '{reference.PartAnchor}' has no unambiguous owning part.");
            if (string.Equals(owner.Name, "Body", StringComparison.Ordinal) ||
                owner.ParentName == null)
            {
                throw new InvalidDataException(
                    $"Model '{manifest.Id}' part anchor '{reference.PartAnchor}' must be parented directly to a non-root owned part.");
            }
            if (!seenParts.Add(owner.Name))
            {
                throw new InvalidDataException(
                    $"Model '{manifest.Id}' parent socket '{declared.Frame}' references owned part '{owner.Name}' more than once.");
            }

            result[i] = new ModelOwnedPartReference(
                owner.Name,
                reference.PartAnchor,
                reference.TargetSocket);
        }
        return result;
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
