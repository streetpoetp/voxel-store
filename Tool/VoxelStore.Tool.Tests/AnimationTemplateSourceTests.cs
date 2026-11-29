using System.Text;
using Hero.Voxel.Tool;
using VoxelStore.Tool;

internal static class AnimationTemplateSourceTests
{
    internal static void Run()
    {
        string root = Path.Combine(
            Path.GetTempPath(),
            "voxel-template-source-" +
            Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            string prefix = """
                # Keep this geometry and comment
                name: Fixture
                voxelsPerUnit: 8
                assemblyOrigin:
                  part: Body
                parts:
                  - part: Body
                    pivot: [1, 2, 0]
                    voxels:
                      - box: { min: [0, 0, 0], size: [3, 4, 5], color: stone }
                """ + "\n";
            string suffix = """
                # Keep this socket comment
                sockets:
                  - socket: Equip.Hand.Right.0
                    parent: Body
                    transform:
                      translate: [1, 2, 0]
                """ + "\n";
            string oldAnimation = """
                animations:
                  - clip: Attack
                    duration: 0.7
                    loop: false
                    tracks:
                      - part: Body
                        position:
                          keys:
                            - { time: 0, value: [0, 0, 0] }
                            - { time: 1, value: [0, 0, 0] }
                """ + "\n";

            string basePath = Path.Combine(root, "Fixture");
            string specPath = basePath + ".voxel.yaml";
            string palettePath = basePath + ".palette.yaml";
            string manifestPath = Path.Combine(root, "asset.yaml");
            string generatedPath = basePath + ".generated.vox";
            string generatedAnimation =
                basePath + ".animation.generated.yaml";
            File.WriteAllText(
                specPath,
                (prefix + suffix).Replace("\n", "\r\n"),
                new UTF8Encoding(true));
            File.WriteAllText(
                palettePath,
                "version: 1\ncolors:\n  stone: '#778899'\n");
            File.WriteAllText(
                manifestPath,
                "id: fixture.avatar\n");
            File.WriteAllBytes(
                generatedPath,
                new byte[] { 1, 2, 3 });
            File.WriteAllText(
                generatedAnimation,
                "unchanged generated animation");

            var asset = new AssetRecord(
                new AssetManifest
                {
                    Id = "fixture.avatar",
                    Kind = "avatar",
                    AnimationProfile = "avatar.grounded"
                },
                manifestPath,
                root,
                basePath,
                palettePath,
                root,
                root);
            var take = new AnimationTemplateTake
            {
                Name = "Attack",
                Duration = 0.5f,
                Choreography = "composition fixture",
                Position = new()
                {
                    Keys = new()
                    {
                        new()
                        {
                            Time = 0,
                            Value = new() { 0, 0, 0 }
                        },
                        new()
                        {
                            Time = 0.5f,
                            Value = new() { 0, 0, 0.2f }
                        },
                        new()
                        {
                            Time = 1,
                            Value = new() { 0, 0, 0 }
                        }
                    }
                }
            };
            var resolved = new[]
            {
                new ResolvedAnimationTemplate(
                    "fixture",
                    1,
                    "Attack",
                    false,
                    "fixture",
                    take)
            };

            byte[] sourceBefore = File.ReadAllBytes(specPath);
            var plan =
                AnimationTemplateSource.Prepare(
                    asset,
                    resolved);
            Require(
                File.ReadAllBytes(specPath)
                    .SequenceEqual(sourceBefore),
                "template composition must not rewrite model YAML");
            Require(
                VoxelSpecYaml.LoadSpec(specPath).Animations
                    is not { Count: > 0 },
                "authoritative model source remains geometry-only");
            Require(
                plan.EffectiveSource.Animations?.Single().Duration ==
                0.5f,
                "effective VoxelSpec contains composed motion");
            Require(
                plan.Compilation.Animations.Single().Duration ==
                0.5f,
                "composed motion compiles through provider");
            Require(
                MagicaVoxelWriter
                    .WriteToBytes(plan.GeometryCompilation)
                    .SequenceEqual(
                        MagicaVoxelWriter.WriteToBytes(
                            plan.Compilation)),
                "composition preserves exact generated geometry");
            plan.RequireSourceUnchanged();

            var repeated =
                AnimationTemplateSource.Prepare(
                    asset,
                    resolved);
            Require(
                AnimationTemplateProvenance.AnimationHash(
                    repeated.Compilation) ==
                AnimationTemplateProvenance.AnimationHash(
                    plan.Compilation),
                "repeated composition is deterministic");
            Require(
                File.ReadAllBytes(generatedPath)
                    .SequenceEqual(new byte[] { 1, 2, 3 }),
                "generated VOX untouched by composition");
            Require(
                File.ReadAllText(generatedAnimation) ==
                "unchanged generated animation",
                "generated animation untouched by composition");
            Require(
                File.ReadAllText(manifestPath) ==
                "id: fixture.avatar\n",
                "manifest untouched");
            Require(
                File.ReadAllText(palettePath) ==
                "version: 1\ncolors:\n  stone: '#778899'\n",
                "palette untouched");

            File.AppendAllText(
                specPath,
                "# concurrent edit\r\n");
            ExpectFailure(
                plan.RequireSourceUnchanged,
                "changed after template composition");
            File.WriteAllBytes(
                specPath,
                sourceBefore);

            File.WriteAllText(
                specPath,
                (prefix + oldAnimation + suffix)
                    .Replace("\n", "\r\n"),
                new UTF8Encoding(true));
            ExpectFailure(
                () => AnimationTemplateSource.Prepare(
                    asset,
                    resolved),
                "geometry-only");
            Require(
                AnimationTemplateSource.StripInlineAnimations(
                    asset,
                    write: false),
                "legacy inline animation is detected");
            Require(
                VoxelSpecYaml.LoadSpec(specPath).Animations
                    is { Count: > 0 },
                "dry-run migration does not write source");
            Require(
                AnimationTemplateSource.StripInlineAnimations(
                    asset,
                    write: true),
                "legacy inline animation is removed explicitly");
            VoxelSpecDocument geometryOnly =
                VoxelSpecYaml.LoadSpec(specPath);
            Require(
                geometryOnly.Animations
                    is not { Count: > 0 },
                "migrated model source is geometry-only");
            string migratedText =
                File.ReadAllText(specPath);
            Require(
                migratedText.Contains(
                    "# Keep this geometry and comment",
                    StringComparison.Ordinal) &&
                migratedText.Contains(
                    "# Keep this socket comment",
                    StringComparison.Ordinal),
                "migration preserves non-animation text and comments");

            string overrides =
                AnimationTemplateOverrides.PathFor(asset);
            string overrideYaml = """
                version: 1
                takes:
                  - templateId: fixture
                    revision: 1
                    templateSha256: fixture
                    rationale: Adjust impact timing for this model.
                    clip:
                      clip: Attack
                      duration: 0.9
                      loop: false
                      tracks:
                        - part: Body
                          position:
                            keys:
                              - { time: 0, value: [0, 0, 0] }
                              - { time: 1, value: [0, 0, 0] }
                """;
            File.WriteAllText(
                overrides,
                overrideYaml);
            var context =
                new AnimationTemplateApprovalContext(
                    "fixture-provider",
                    new string('a', 64),
                    AnimationTemplateApplicator
                        .AdaptationContract);
            var overridden =
                AnimationTemplateSource.Prepare(
                    asset,
                    resolved);
            Require(
                overridden.Compilation.Animations
                    .Single().Duration == 0.9f,
                "explicit override participates in composition");
            Require(
                overridden.Selections.Single()
                    .OverrideSha256 != null,
                "override fingerprint recorded");
            byte[] geometrySourceBeforeEvidence =
                File.ReadAllBytes(specPath);
            var evidence =
                AnimationTemplateProvenance.Create(
                    asset,
                    overridden,
                    context,
                    provisional: true);
            AnimationTemplateProvenance.Write(
                asset,
                overridden,
                evidence);
            Require(
                File.ReadAllBytes(specPath)
                    .SequenceEqual(
                        geometrySourceBeforeEvidence),
                "provenance write does not rewrite model source");
            var recorded =
                AnimationTemplateProvenance.Read(asset);
            repeated =
                AnimationTemplateSource.Prepare(
                    asset,
                    resolved);
            AnimationTemplateProvenance.RequireCurrent(
                asset,
                repeated,
                repeated.Compilation,
                context,
                recorded,
                true);
            ExpectFailure(
                () =>
                    AnimationTemplateProvenance
                        .RequireCurrent(
                            asset,
                            repeated,
                            repeated.Compilation,
                            context,
                            recorded,
                            false),
                "Provisional");
            ExpectFailure(
                () =>
                    AnimationTemplateProvenance
                        .RequireCurrent(
                            asset,
                            repeated,
                            repeated.Compilation,
                            context,
                            null,
                            true),
                "Missing template application");

            File.WriteAllText(
                overrides,
                overrideYaml.Replace(
                    "revision: 1",
                    "revision: 2"));
            ExpectFailure(
                () => AnimationTemplateSource.Prepare(
                    asset,
                    resolved),
                "Stale template override");
            File.WriteAllText(
                overrides,
                overrideYaml.Replace(
                    "loop: false",
                    "loop: true"));
            ExpectFailure(
                () => AnimationTemplateSource.Prepare(
                    asset,
                    resolved),
                "Invalid template override");
            File.WriteAllText(
                overrides,
                overrideYaml);

            File.WriteAllText(
                specPath,
                File.ReadAllText(specPath).Replace(
                    "size: [3, 4, 5]",
                    "size: [3, 4, 6]",
                    StringComparison.Ordinal));
            var sourceChanged =
                AnimationTemplateSource.Prepare(
                    asset,
                    resolved);
            ExpectFailure(
                () =>
                    AnimationTemplateProvenance
                        .RequireCurrent(
                            asset,
                            sourceChanged,
                            sourceChanged.Compilation,
                            context,
                            recorded,
                            true),
                "Stale template application evidence");

            File.WriteAllText(
                basePath + ".animation.yaml",
                "manual override");
            ExpectFailure(
                () => AnimationTemplateSource.Prepare(
                    asset,
                    resolved),
                "effective source override");
            Require(
                File.ReadAllText(
                    basePath + ".animation.yaml") ==
                "manual override",
                "manual provider override preserved");

            Console.WriteLine(
                "PASS: geometry-only template composition, provenance, overrides and explicit legacy migration");
        }
        finally
        {
            Directory.Delete(root, true);
        }
    }

    private static void Require(
        bool condition,
        string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void ExpectFailure(
        Action action,
        string expected)
    {
        try
        {
            action();
        }
        catch (InvalidDataException ex)
            when (ex.Message.Contains(
                expected,
                StringComparison.Ordinal))
        {
            return;
        }

        throw new InvalidOperationException(
            $"Expected source composition failure: {expected}");
    }
}

