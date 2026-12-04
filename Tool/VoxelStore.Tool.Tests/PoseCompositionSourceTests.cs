using System.Text;
using Hero.Voxel.Tool;
using VoxelStore.Tool;

internal static class PoseCompositionSourceTests
{
    internal static void Run()
    {
        string root = Path.Combine(
            Path.GetTempPath(),
            "voxel-pose-source-" +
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

            var asset = new AssetRecord(
                new AssetManifest
                {
                    Version = 5,
                    Id = "model.fixture-actor",
                    Kind = "model",
                    UnitRef = "voxel-store/model/fixture-actor",
                    Classification = new AssetClassification
                    {
                        Domain = "combat",
                        Role = "actor",
                        Morphology = "humanoid",
                        Traits = new()
                    },
                    PoseProfile = "avatar.grounded"
                },
                manifestPath,
                root,
                basePath,
                palettePath,
                root,
                root);
            string generatedPath = asset.GeneratedVoxPath;
            string generatedAnimation =
                asset.GeneratedAnimationPath;
            Directory.CreateDirectory(
                Path.GetDirectoryName(generatedPath)!);
            File.WriteAllBytes(
                generatedPath,
                new byte[] { 1, 2, 3 });
            File.WriteAllText(
                generatedAnimation,
                "unchanged generated animation");
            var take = new PoseTake
            {
                Name = "Commit.Forward",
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
                new ResolvedPose(
                    "fixture",
                    1,
                    "Commit",
                    false,
                    "fixture",
                    take)
            };


            byte[] sourceBefore = File.ReadAllBytes(specPath);
            var plan =
                PoseCompositionSource.Prepare(
                    asset,
                    resolved);
            Require(
                File.ReadAllBytes(specPath)
                    .SequenceEqual(sourceBefore),
                "pose composition must not rewrite model YAML");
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
                PoseCompositionSource.Prepare(
                    asset,
                    resolved);
            Require(
                PoseCompositionProvenance.ProviderAnimationHash(
                    repeated.Compilation) ==
                PoseCompositionProvenance.ProviderAnimationHash(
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
                "changed after pose composition");
            File.WriteAllBytes(
                specPath,
                sourceBefore);

            File.WriteAllText(
                specPath,
                (prefix + oldAnimation + suffix)
                    .Replace("\n", "\r\n"),
                new UTF8Encoding(true));
            ExpectFailure(
                () => PoseCompositionSource.Prepare(
                    asset,
                    resolved),
                "geometry-only");
            Require(
                PoseCompositionSource.StripInlineAnimations(
                    asset,
                    write: false),
                "legacy inline animation is detected");
            Require(
                VoxelSpecYaml.LoadSpec(specPath).Animations
                    is { Count: > 0 },
                "dry-run migration does not write source");
            Require(
                PoseCompositionSource.StripInlineAnimations(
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
                PoseOverrides.PathFor(asset);
            string overrideYaml = """
                version: 1
                takes:
                  - poseSetId: fixture
                    revision: 1
                    poseSetSha256: fixture
                    rationale: Adjust impact timing for this model.
                    pose:
                      clip: Commit.Forward
                      family: Commit
                      duration: 0.9
                      loop: false
                      tracks:
                        - part: Body
                          position:
                            keys:
                              - { time: 0, value: [0, 0, 0] }
                              - { time: 1, value: [0, 0, 0] }
                """;
            string retiredInfluenceOverride = overrideYaml.Replace(
                "      loop: false",
                "      loop: false\n      referenceInfluence:\n        keys:\n          - { time: 0, value: 1 }\n          - { time: 1, value: 0 }",
                StringComparison.Ordinal);
            File.WriteAllText(overrides, retiredInfluenceOverride);
            ExpectYamlFailure(
                () => PoseCompositionSource.Prepare(asset, resolved),
                "referenceInfluence");
            File.WriteAllText(
                overrides,
                overrideYaml);
            var context =
                new PoseApprovalContext(
                    "fixture-provider",
                    new string('a', 64),
                    PoseApplicator
                        .AdaptationContract);
            var overridden =
                PoseCompositionSource.Prepare(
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
                PoseCompositionProvenance.Create(
                    asset,
                    overridden,
                    context,
                    provisional: true);
            PoseCompositionProvenance.Write(
                asset,
                overridden,
                evidence);
            Require(
                File.ReadAllBytes(specPath)
                    .SequenceEqual(
                        geometrySourceBeforeEvidence),
                "provenance write does not rewrite model source");
            var recorded =
                PoseCompositionProvenance.Read(asset);
            repeated =
                PoseCompositionSource.Prepare(
                    asset,
                    resolved);
            PoseCompositionProvenance.RequireCurrent(
                asset,
                repeated,
                repeated.Compilation,
                context,
                recorded,
                true);
            ExpectFailure(
                () =>
                    PoseCompositionProvenance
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
                    PoseCompositionProvenance
                        .RequireCurrent(
                            asset,
                            repeated,
                            repeated.Compilation,
                            context,
                            null,
                            true),
                "Missing pose composition");

            File.WriteAllText(
                overrides,
                overrideYaml.Replace(
                    "revision: 1",
                    "revision: 2"));
            ExpectFailure(
                () => PoseCompositionSource.Prepare(
                    asset,
                    resolved),
                "Stale pose override");
            File.WriteAllText(
                overrides,
                overrideYaml.Replace(
                    "loop: false",
                    "loop: true"));
            ExpectFailure(
                () => PoseCompositionSource.Prepare(
                    asset,
                    resolved),
                "Invalid pose override");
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
                PoseCompositionSource.Prepare(
                    asset,
                    resolved);
            ExpectFailure(
                () =>
                    PoseCompositionProvenance
                        .RequireCurrent(
                            asset,
                            sourceChanged,
                            sourceChanged.Compilation,
                            context,
                            recorded,
                            true),
                "Stale pose composition evidence");

            File.WriteAllText(
                basePath + ".animation.yaml",
                "manual override");
            ExpectFailure(
                () => PoseCompositionSource.Prepare(
                    asset,
                    resolved),
                "effective source override");
            Require(
                File.ReadAllText(
                    basePath + ".animation.yaml") ==
                "manual override",
                "manual provider override preserved");

            Console.WriteLine(
                "PASS: geometry-only pose composition, provenance, overrides and explicit legacy migration");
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

    private static void ExpectYamlFailure(Action action, string expected)
    {
        try
        {
            action();
        }
        catch (Exception ex) when (
            ex.GetType().FullName?.StartsWith("YamlDotNet.", StringComparison.Ordinal) == true &&
            ex.Message.Contains(expected, StringComparison.Ordinal))
        {
            return;
        }

        throw new InvalidOperationException(
            $"Expected YAML source composition failure: {expected}");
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
