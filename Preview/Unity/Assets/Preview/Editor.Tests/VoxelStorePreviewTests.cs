using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Hero.Voxel.Actor.Editor;
using Hero.Voxel.Actor.Runtime.Unity;
using Hero.Voxel.Editor.Preview.Scene;
using Hero.Voxel.Render.Runtime.Unity;
using Hero.Voxel.Runtime.Animation;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using VoxelStore.Preview.Runtime;

namespace VoxelStore.Preview.Editor.Tests
{
    public sealed class VoxelStorePreviewTests
    {
        private const string ValidUnitJson =
            "{\"Id\":\"a\",\"Kind\":\"avatar\",\"UnitRef\":\"u/a\"," +
            "\"SourceBase\":\"Assets/A/Source/A\",\"Palette\":\"Assets/A/Source/A.palette.yaml\"," +
            "\"GeneratedVox\":\"Assets/A/Generated/A.vox\"," +
            "\"GeneratedAnimation\":\"Assets/A/Generated/A.animation.yaml\"," +
            "\"PoseProfile\":\"avatar.grounded\",\"Presentation\":\"pose-authored\",\"RequiredPoses\":[" +
            "{\"Name\":\"Idle\",\"Loop\":true},{\"Name\":\"Idle.V1\",\"Loop\":true}," +
            "{\"Name\":\"Idle.V2\",\"Loop\":true},{\"Name\":\"Idle.V3\",\"Loop\":true}]," +
            "\"Comparisons\":[{\"Family\":\"Idle\",\"Loop\":true," +
            "\"Takes\":[\"Idle\",\"Idle.V1\",\"Idle.V2\",\"Idle.V3\"]," +
            "\"Phases\":[0,0.5,1],\"Views\":[\"front-three-quarter\",\"alternate-three-quarter\"]}]}";

        [Test]
        public void PreviewRuntimeAssemblyIsReviewerOnlyAndPlayerCompatible()
        {
            string projectRoot =
                Path.GetDirectoryName(Application.dataPath);
            Assert.That(projectRoot, Is.Not.Null);

            string runtimeDirectory = Path.Combine(
                projectRoot,
                "Assets",
                "Preview",
                "Runtime");
            Assert.IsTrue(Directory.Exists(runtimeDirectory));

            string asmdef = Path.Combine(
                runtimeDirectory,
                "VoxelStore.Preview.Runtime.asmdef");
            Assert.IsTrue(File.Exists(asmdef));
            string json = File.ReadAllText(asmdef);
            StringAssert.Contains(
                "\"name\": \"VoxelStore.Preview.Runtime\"",
                json);
            StringAssert.DoesNotContain("UnityEditor", json);

            foreach (string source in Directory.GetFiles(
                         runtimeDirectory,
                         "*.cs",
                         SearchOption.TopDirectoryOnly))
            {
                string code = File.ReadAllText(source);
                StringAssert.DoesNotContain("using UnityEditor", code);
                StringAssert.DoesNotContain("AssetDatabase", code);
            }
        }

        [Test]
        public void CaptureRegistryContainsOnlyStoreContentScenario()
        {
            string registryPath = Path.Combine(
                VoxelStorePreviewPaths.ProjectRoot,
                "Assets",
                "Preview",
                "Capture",
                "CaptureRegistry.json");
            string json = File.ReadAllText(registryPath);
            StringAssert.Contains(
                "\"name\": \"pose-gallery\"",
                json);
            StringAssert.Contains(
                "\"name\": \"model-reviewer\"",
                json);
            StringAssert.DoesNotContain(
                "mutable-streamed-actor-" + "gallery",
                json);
            StringAssert.DoesNotContain(
                "MutableStreamedActorCaptureRunner",
                json);
        }

        [Test]
        public void BakedVariantCoverageUsesExactToolResolvedInventory()
        {
            PreviewUnitContract unit = PreviewPlanClient.Parse(
                "{\"Units\":[" + ValidUnitJson + "]}").Units[0];
            Assert.DoesNotThrow(
                () => PreviewVariantCoverage.ValidateInventory(
                    unit,
                    new[]
                    {
                        ("Idle", true),
                        ("Idle.V1", true),
                        ("Idle.V2", true),
                        ("Idle.V3", true)
                    }));
            InvalidOperationException missing =
                Assert.Throws<InvalidOperationException>(
                    () => PreviewVariantCoverage.ValidateInventory(
                        unit,
                        new[]
                        {
                            ("Idle", true),
                            ("Idle.V1", true),
                            ("Idle.V2", true)
                        }));
            StringAssert.Contains("Idle.V3", missing.Message);
            InvalidOperationException wrongLoop =
                Assert.Throws<InvalidOperationException>(
                    () => PreviewVariantCoverage.ValidateInventory(
                        unit,
                        new[]
                        {
                            ("Idle", false),
                            ("Idle.V1", true),
                            ("Idle.V2", true),
                            ("Idle.V3", true)
                        }));
            StringAssert.Contains("wrongLoop=[Idle]", wrongLoop.Message);
            InvalidOperationException unexpected =
                Assert.Throws<InvalidOperationException>(
                    () => PreviewVariantCoverage.ValidateInventory(
                        unit,
                        new[]
                        {
                            ("Idle", true),
                            ("Idle.V1", true),
                            ("Idle.V2", true),
                            ("Idle.V3", true),
                            ("Death", false)
                        }));
            StringAssert.Contains("unexpected=[Death]", unexpected.Message);
        }
        [Test]
        public void ReferenceReturnPoseSelectionUsesAuthoredInfluenceNotPoseName()
        {
            var poses = new[]
            {
                new PreviewPoseContract { Name = "Calm", Loop = true },
                new PreviewPoseContract { Name = "VisualArc", Loop = false }
            };

            bool selected = PreviewReferenceReturnPoseSelector.TrySelect(
                poses,
                (candidatePose, phase) =>
                    candidatePose == "VisualArc" &&
                    phase > 0f &&
                    phase < 0.75f
                        ? 0.25f
                        : 1f,
                out string poseName);

            Assert.IsTrue(selected);
            Assert.AreEqual("VisualArc", poseName);
        }

        [Test]
        public void ReferenceReturnPoseSelectionRejectsInvalidInfluence()
        {
            var poses = new[]
            {
                new PreviewPoseContract { Name = "VisualArc", Loop = false }
            };

            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(
                    () => PreviewReferenceReturnPoseSelector.TrySelect(
                        poses,
                        (_, _) => 1.25f,
                        out _));

            StringAssert.Contains(
                "Pose reference influence is invalid",
                exception.Message);
        }


        [Test]
        public void ParsePlanAcceptsValidAndEmptyPlans()
        {
            PreviewPlanContract valid = PreviewPlanClient.Parse(
                "{\"Units\":[" + ValidUnitJson + "]}");
            Assert.AreEqual(1, valid.Units.Length);
            Assert.AreEqual(
                0,
                PreviewPlanClient.Parse("{\"Units\":[]}").Units.Length);
        }

        [Test]
        public void ParsePlanAcceptsStaticGeneralModel()
        {
            const string json =
                "{\"Units\":[{\"Id\":\"model.town-hall-01\",\"Kind\":\"model\"," +
                "\"UnitRef\":\"voxel-store/model/town-hall-01\"," +
                "\"SourceBase\":\"Assets/Models/City/Buildings/Structures/TownHall01/Source/TownHall01\"," +
                "\"Palette\":\"Assets/Models/City/Buildings/Structures/TownHall01/Source/TownHall01.palette.yaml\"," +
                "\"GeneratedVox\":\"Assets/Models/City/Buildings/Structures/TownHall01/Generated/TownHall01.vox\"," +
                "\"GeneratedAnimation\":null,\"PoseProfile\":null,\"Presentation\":\"static\"," +
                "\"Morphology\":\"structure\",\"Form\":\"building\"," +
                "\"Traits\":[\"civic\",\"static\"],\"ParentSockets\":[],\"ChildAnchors\":[]," +
                "\"RequiredPoses\":[],\"Comparisons\":[],\"Candidate\":false}]}";

            PreviewUnitContract unit =
                PreviewPlanClient.Parse(json).Units.Single();
            Assert.AreEqual("model", unit.Kind);
            Assert.AreEqual("static", unit.Presentation);
            Assert.IsTrue(string.IsNullOrEmpty(unit.PoseProfile));
            Assert.IsTrue(string.IsNullOrEmpty(unit.GeneratedAnimation));
            Assert.AreEqual(0, unit.RequiredPoses.Length);
            Assert.AreEqual(0, unit.Comparisons.Length);
            Assert.AreEqual(0, unit.SocketFrames.Length);
            Assert.AreEqual(0, unit.ParentSockets.Length);
            Assert.AreEqual(0, unit.ChildAnchors.Length);

            PreviewBakePaths paths = PreviewBake.CreatePaths(
                unit,
                VoxelStorePreviewPaths.StoreRoot);
            Assert.IsNull(paths.AnimationManifest);
            Assert.AreEqual(
                "Assets/__VoxelStorePreview/Baked/Models/TownHall01",
                paths.OutputDirectory);
        }

        [Test]
        public void GeneralModelRootUsesModelsCatalogAndDoesNotRequireHolder()
        {
            var unit = new PreviewUnitContract
            {
                Id = "model.bone-sentinel-01",
                Kind = "model",
                SourceBase =
                    "Assets/Models/Combat/Actors/Humanoids/BoneSentinel01/Source/BoneSentinel01",
                ParentSockets = new[]
                {
                    new PreviewInterfaceContract
                    {
                        Capability = "Hand",
                        Side = "Right",
                        Frame = "Equip.Hand.Right.0"
                    }
                },
                ChildAnchors =
                    Array.Empty<PreviewInterfaceContract>()
            };

            Assert.AreEqual(
                "Models",
                VoxelPreviewPreparation.CatalogForKind(unit));
            Assert.IsTrue(
                VoxelPreviewPreparation.IsRootSubject(unit));
            Assert.IsFalse(
                VoxelPreviewPreparation.IsAttachedSubject(unit));
        }

        [Test]
        public void GenericAttachmentBindingUsesCompatiblePlannedInterfaces()
        {
            var holder = new PreviewUnitContract
            {
                Id = "model.holder",
                Kind = "model",
                ParentSockets = new[]
                {
                    new PreviewInterfaceContract
                    {
                        Capability = "Hand",
                        Side = "Right",
                        Frame = "Hand.Right"
                    }
                },
                ChildAnchors =
                    Array.Empty<PreviewInterfaceContract>()
            };
            var child = new PreviewUnitContract
            {
                Id = "model.child",
                Kind = "model",
                ParentSockets =
                    Array.Empty<PreviewInterfaceContract>(),
                ChildAnchors = new[]
                {
                    new PreviewInterfaceContract
                    {
                        Capability = "Hand",
                        Side = "Any",
                        Frame = "Mount"
                    }
                }
            };

            Assert.IsTrue(
                VoxelPreviewPreparation.IsAttachedSubject(child));
            Assert.IsTrue(
                VoxelPreviewPreparation.TryResolveAttachmentBinding(
                    child,
                    new[] { child, holder },
                    out PreviewAttachmentBinding binding));
            Assert.AreSame(holder, binding.Holder);
            Assert.AreEqual(
                "Hand.Right",
                binding.ParentSocket);
            Assert.AreEqual(
                "Mount",
                binding.ChildAnchor);
        }

        [Test]
        public void ParsePlanCarriesOwnedPartReferencesAndFingerprintTracksReferenceInputs()
        {
            const string json =
                "{\"Units\":[{\"Id\":\"model.parent\",\"Kind\":\"model\"," +
                "\"UnitRef\":\"voxel-store/model/parent\",\"SourceBase\":\"Assets/Models/Humanoids/Parent/Source/Parent\"," +
                "\"Palette\":\"Assets/Models/Humanoids/Parent/Source/Parent.palette.yaml\",\"GeneratedVox\":\"Assets/Models/Humanoids/Parent/Generated/Parent.vox\"," +
                "\"GeneratedAnimation\":null,\"PoseProfile\":null,\"Presentation\":\"static\"," +
                "\"Traits\":[],\"SocketFrames\":[\"Equip.Hand.Right.0\",\"Hand.Right.Anchor\"]," +
                "\"ParentSockets\":[{\"Capability\":\"Hand\",\"Side\":\"Right\",\"Frame\":\"Equip.Hand.Right.0\"," +
                "\"PartReferences\":[{\"RootPartName\":\"Hand.Right\",\"PartAnchor\":\"Hand.Right.Anchor\",\"TargetSocket\":\"Grip.Primary\"}]}]," +
                "\"ChildAnchors\":[],\"RequiredPoses\":[],\"Comparisons\":[],\"Candidate\":false}]}";

            PreviewPlanContract plan = PreviewPlanClient.Parse(json);
            PreviewUnitContract unit = plan.Units.Single();
            PreviewPartReferenceContract reference =
                unit.ParentSockets.Single().PartReferences.Single();
            Assert.AreEqual("Hand.Right", reference.RootPartName);
            Assert.AreEqual("Hand.Right.Anchor", reference.PartAnchor);
            Assert.AreEqual("Grip.Primary", reference.TargetSocket);
            CollectionAssert.AreEqual(
                new[] { "Equip.Hand.Right.0", "Hand.Right.Anchor" },
                unit.SocketFrames);

            string original = VoxelPreviewPreparation.ComputePlanFingerprint(plan);
            reference.TargetSocket = "Grip.Secondary";
            string changedReference =
                VoxelPreviewPreparation.ComputePlanFingerprint(plan);
            Assert.AreNotEqual(original, changedReference);
            reference.TargetSocket = "Grip.Primary";
            unit.SocketFrames = new[]
            {
                "Equip.Hand.Right.0",
                "Grip.Debug",
                "Hand.Right.Anchor"
            };
            string changedFrames =
                VoxelPreviewPreparation.ComputePlanFingerprint(plan);
            Assert.AreNotEqual(original, changedFrames);
        }

        [Test]
        public void ParsePlanRejectsIncompleteComparisonInventory()
        {
            string invalid =
                "{\"Units\":[" +
                ValidUnitJson.Replace(
                    "\"Idle.V3\"],\"Phases\"",
                    "\"Idle.V2\"],\"Phases\"") +
                "]}";
            Assert.Throws<InvalidDataException>(
                () => PreviewPlanClient.Parse(invalid));
        }

        [Test]
        public void ParsePlanRejectsMalformedIncompleteAndFailedProcess()
        {
            Assert.Throws<InvalidDataException>(
                () => PreviewPlanClient.Parse(""));
            Assert.Throws<InvalidDataException>(
                () => PreviewPlanClient.Parse("{not-json"));
            Assert.Throws<InvalidDataException>(
                () => PreviewPlanClient.Parse(
                    "{\"Units\":[{\"Id\":\"a\"}]}"));
            InvalidOperationException failure =
                Assert.Throws<InvalidOperationException>(
                    () => PreviewPlanClient.CompleteProcess(
                        2,
                        string.Empty,
                        "provider failed"));
            StringAssert.Contains("provider failed", failure.Message);
        }

        [Test]
        public void ToolArgumentsUseRepositorySubmoduleWithoutProviderOverride()
        {
            string arguments = PreviewPlanClient.BuildToolArguments(
                "H:/repo/Tool/VoxelStore.Tool/VoxelStore.Tool.csproj",
                "H:/repo");
            StringAssert.Contains("preview-plan", arguments);
            StringAssert.DoesNotContain("HeroStudioRoot", arguments);
            StringAssert.DoesNotContain("HERO_STUDIO_ROOT", arguments);
        }

        [Test]
        public void BakePathsUsePublishedGeneratedArtifactsAndDerivedOutput()
        {
            var unit = new PreviewUnitContract
            {
                Id = "fixture.avatar",
                Kind = "avatar",
                UnitRef = "fixture/avatar",
                SourceBase = "Assets/Avatars/Fixture/Source/Fixture",
                Palette = "Assets/Avatars/Fixture/Source/Fixture.palette.yaml",
                GeneratedVox = "Assets/Avatars/Fixture/Generated/Fixture.vox",
                GeneratedAnimation =
                    "Assets/Avatars/Fixture/Generated/Fixture.animation.yaml"
            };
            PreviewBakePaths paths =
                PreviewBake.CreatePaths(
                    unit,
                    VoxelStorePreviewPaths.StoreRoot);
            StringAssert.EndsWith(
                Path.Combine(
                    "Assets",
                    "Avatars",
                    "Fixture",
                    "Generated",
                    "Fixture.vox"),
                paths.SourceVox);
            Assert.AreEqual(
                "Assets/__VoxelStorePreview/Baked/Avatars/Fixture",
                paths.OutputDirectory);
            StringAssert.EndsWith(
                "Fixture.animation.asset",
                paths.AnimationAsset);
            Assert.AreEqual(
                "Assets/__VoxelStorePreview/Baked/Avatars/Fixture/bake.fingerprint.json",
                paths.MetadataAsset);
        }

        [Test]
        public void BakeFingerprintCoversGeneratedProviderAndIdentityInputs()
        {
            string root = Path.Combine(
                Path.GetTempPath(),
                "voxel-store-preview-fingerprint-" +
                Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(root);
            string vox = Path.Combine(root, "model.vox");
            string animation = Path.Combine(root, "animation.yaml");
            File.WriteAllBytes(vox, new byte[] { 1, 2, 3, 4 });
            File.WriteAllText(animation, "pose: one");

            try
            {
                var unit = new PreviewUnitContract
                {
                    UnitRef = "voxel-store/model/fingerprint-a",
                    ProviderRevision = "provider-a",
                    ProviderWorkflowSha256 = "workflow-a"
                };
                var paths = new PreviewBakePaths
                {
                    SourceVox = vox,
                    AnimationManifest = animation
                };

                string baseline =
                    PreviewBake.ComputeFingerprint(unit, paths);
                Assert.AreEqual(
                    baseline,
                    PreviewBake.ComputeFingerprint(unit, paths));

                unit.UnitRef = "voxel-store/model/fingerprint-b";
                Assert.AreNotEqual(
                    baseline,
                    PreviewBake.ComputeFingerprint(unit, paths));
                unit.UnitRef = "voxel-store/model/fingerprint-a";

                unit.ProviderRevision = "provider-b";
                Assert.AreNotEqual(
                    baseline,
                    PreviewBake.ComputeFingerprint(unit, paths));
                unit.ProviderRevision = "provider-a";

                unit.ProviderWorkflowSha256 = "workflow-b";
                Assert.AreNotEqual(
                    baseline,
                    PreviewBake.ComputeFingerprint(unit, paths));
                unit.ProviderWorkflowSha256 = "workflow-a";

                File.WriteAllBytes(vox, new byte[] { 1, 2, 3, 5 });
                string changedVox =
                    PreviewBake.ComputeFingerprint(unit, paths);
                Assert.AreNotEqual(baseline, changedVox);

                File.WriteAllBytes(vox, new byte[] { 1, 2, 3, 4 });
                File.WriteAllText(animation, "pose: two");
                Assert.AreNotEqual(
                    baseline,
                    PreviewBake.ComputeFingerprint(unit, paths));
            }
            finally
            {
                Directory.Delete(root, true);
            }
        }

        [Test]
        public void StaticGeneralModelBakesAssemblyWithoutAnimationAsset()
        {
            var unit = new PreviewUnitContract
            {
                Id = "model.static-bake-fixture-01",
                Kind = "model",
                UnitRef = "voxel-store/model/static-bake-fixture-01",
                SourceBase = "Assets/Models/City/Buildings/Structures/StaticBakeFixture01/Source/StaticBakeFixture01",
                Palette = "Assets/Models/City/Buildings/Structures/TownHall01/Source/TownHall01.palette.yaml",
                GeneratedVox = "Assets/Models/Combat/Actors/Humanoids/SkeletonGrunt01/Generated/SkeletonGrunt01.vox",
                GeneratedAnimation = null,
                PoseProfile = null,
                Presentation = "static",
                Morphology = "structure",
                Form = "building",
                Traits = new[] { "static" },
                RequiredPoses = Array.Empty<PreviewPoseContract>(),
                Comparisons = Array.Empty<PreviewPoseFamilyContract>()
            };
            PreviewBakePaths paths = PreviewBake.CreatePaths(
                unit,
                VoxelStorePreviewPaths.StoreRoot);

            try
            {
                BakedPreviewUnit baked = PreviewBake.BakeUnit(unit);
                Assert.That(baked.Assembly, Is.Not.Null);
                Assert.That(baked.Animation, Is.Null);
                string fingerprint =
                    PreviewBake.ComputeFingerprint(
                        unit,
                        paths);
                Assert.IsTrue(
                    PreviewBake.TryReuse(
                        unit,
                        paths,
                        fingerprint,
                        out BakedPreviewUnit reused));
                Assert.AreSame(
                    baked.Assembly,
                    reused.Assembly);
                Assert.That(reused.Animation, Is.Null);
                BakedPreviewUnit cachedBake =
                    PreviewBake.BakeUnit(unit);
                Assert.AreSame(
                    baked.Assembly,
                    cachedBake.Assembly,
                    "a repeated bake with the same fingerprint must reuse the imported assembly");

                Assert.IsTrue(
                    AssetDatabase.DeleteAsset(
                        paths.AssemblyAsset));
                Assert.IsFalse(
                    PreviewBake.TryReuse(
                        unit,
                        paths,
                        fingerprint,
                        out _),
                    "missing derived assembly must invalidate an otherwise matching fingerprint");
                baked = PreviewBake.BakeUnit(unit);
                Assert.That(baked.Assembly, Is.Not.Null);

                string absoluteMetadata =
                    Path.Combine(
                        VoxelStorePreviewPaths.ProjectRoot,
                        paths.MetadataAsset.Replace(
                            '/',
                            Path.DirectorySeparatorChar));
                File.WriteAllText(
                    absoluteMetadata,
                    JsonUtility.ToJson(
                        new PreviewBakeMetadata
                        {
                            Version =
                                PreviewBake.BakeSchemaVersion + 1,
                            Fingerprint =
                                fingerprint
                        }));
                Assert.IsFalse(
                    PreviewBake.TryReuse(
                        unit,
                        paths,
                        fingerprint,
                        out _));
                BakedPreviewUnit rebuilt =
                    PreviewBake.BakeUnit(unit);
                Assert.That(rebuilt.Assembly, Is.Not.Null);
                baked = rebuilt;

                AssetDatabase.DeleteAsset(
                    paths.OutputDirectory);
                AssetDatabase.Refresh();
                Assert.IsFalse(
                    AssetDatabase.IsValidFolder(
                        paths.OutputDirectory));
                baked = PreviewBake.BakeUnit(unit);
                Assert.That(
                    baked.Assembly,
                    Is.Not.Null,
                    "deleting the disposable baked root for a model must allow a deterministic clean rebuild");
                Assert.DoesNotThrow(
                    () => PreviewVariantCoverage.ValidateAll(
                        new[] { baked }));
                var plan = new PreviewPlanContract
                {
                    Units = new[] { unit }
                };
                VoxelPreviewModel[] models =
                    VoxelPreviewPreparation.BuildModels(
                        plan,
                        new Dictionary<string, BakedPreviewUnit>(
                            StringComparer.Ordinal)
                        {
                            [unit.Id] = baked
                        });
                Assert.AreEqual(1, models.Length);
                Assert.AreEqual(VoxelPreviewModelKind.Model, models[0].Kind);
                Assert.IsFalse(models[0].PoseAuthored);
                Assert.IsNull(models[0].Animation);
                Assert.IsTrue(
                    AssetDatabase.LoadAssetAtPath<Hero.Voxel.Runtime.Assets.VoxelAssemblyAsset>(
                        paths.AssemblyAsset) != null);
                Assert.IsNull(
                    AssetDatabase.LoadAssetAtPath<Hero.Voxel.Runtime.Assets.VoxelAnimationAsset>(
                        paths.AnimationAsset));
            }
            finally
            {
                AssetDatabase.DeleteAsset(paths.OutputDirectory);
                AssetDatabase.Refresh();
            }
        }

        [Test]
        public void DerivedPathGuardRejectsEscapes()
        {
            Assert.AreEqual(
                "Assets/__VoxelStorePreview/Baked/Avatars/a",
                VoxelStorePreviewPaths.RequireDerivedAssetPath(
                    "Assets/__VoxelStorePreview/Baked/Avatars/a"));
            Assert.Throws<InvalidOperationException>(
                () => VoxelStorePreviewPaths.RequireDerivedAssetPath(
                    "Assets/Preview"));
            Assert.Throws<InvalidOperationException>(
                () => VoxelStorePreviewPaths.RequireDerivedAssetPath(
                    "Assets/__VoxelStorePreview/Baked/../Preview"));
        }

        [Test]
        public void StalePlannerKeepsCurrentAndRemovesOnlyStaleDerivedDirectories()
        {
            var plan = new PreviewPlanContract
            {
                Units = new[]
                {
                    new PreviewUnitContract
                    {
                        Id = "dungeon.avatar.a",
                        Kind = "avatar",
                        SourceBase = "Assets/Avatars/A/Source/A"
                    },
                    new PreviewUnitContract
                    {
                        Id = "foundation.equipment.b",
                        Kind = "equipment",
                        SourceBase = "Assets/Equipment/B/Source/B"
                    }
                }
            };
            string[] stale = PreviewBake.PlanStaleDirectories(
                plan,
                new[]
                {
                    "Assets/__VoxelStorePreview/Baked/Avatars/A",
                    "Assets/__VoxelStorePreview/Baked/Avatars/dungeon.avatar.a",
                    "Assets/__VoxelStorePreview/Baked/Avatars/Stale",
                    "Assets/__VoxelStorePreview/Baked/Equipment/B"
                });
            CollectionAssert.AreEqual(
                new[]
                {
                    "Assets/__VoxelStorePreview/Baked/Avatars/Stale",
                    "Assets/__VoxelStorePreview/Baked/Avatars/dungeon.avatar.a"
                },
                stale);
        }

        [Test]
        public void EmptyPlanBakesNoUnits()
        {
            int calls = 0;
            List<BakedPreviewUnit> baked = PreviewBake.BakeAll(
                new PreviewPlanContract
                {
                    Units = Array.Empty<PreviewUnitContract>()
                },
                _ => { },
                _ =>
                {
                    calls++;
                    return null;
                });
            Assert.AreEqual(0, calls);
            Assert.AreEqual(0, baked.Count);
        }

        [Test]
        public void FocusedBakeDoesNotRunGlobalStaleCleanup()
        {
            string assetDirectory =
                "Assets/__VoxelStorePreview/Baked/Models/FocusedKeepFixture";
            string absoluteDirectory =
                Path.Combine(
                    VoxelStorePreviewPaths.ProjectRoot,
                    assetDirectory.Replace(
                        '/',
                        Path.DirectorySeparatorChar));
            Directory.CreateDirectory(absoluteDirectory);
            AssetDatabase.Refresh();
            string markerAssetPath =
                assetDirectory +
                "/stale.assembly.asset";
            var markerAsset =
                ScriptableObject.CreateInstance<VoxelPreviewCatalog>();
            AssetDatabase.CreateAsset(
                markerAsset,
                markerAssetPath);
            AssetDatabase.SaveAssets();

            try
            {
                List<BakedPreviewUnit> baked =
                    PreviewBake.BakeFocused(
                        new PreviewPlanContract
                        {
                            Units =
                                Array.Empty<PreviewUnitContract>()
                        });
                Assert.AreEqual(0, baked.Count);
                Assert.That(
                    AssetDatabase.LoadAssetAtPath<VoxelPreviewCatalog>(
                        markerAssetPath),
                    Is.Not.Null,
                    "focused bake must leave unrelated derived directories untouched");
            }
            finally
            {
                AssetDatabase.DeleteAsset(assetDirectory);
                AssetDatabase.Refresh();
            }
        }

        [Test]
        public void PreviewCatalogComesFromImportedFolderStructure()
        {
            Assert.IsTrue(
                PreviewCatalogDiscovery.TryDescribeAssetPath(
                    "Assets/__VoxelStorePreview/Baked/HumanImport/Avatars/ZombieBrute01/Source/ZombieBrute01.asset",
                    out string avatarCatalog,
                    out string avatarName));
            Assert.AreEqual("Avatars", avatarCatalog);
            Assert.AreEqual("ZombieBrute01", avatarName);

            Assert.IsTrue(
                PreviewCatalogDiscovery.TryDescribeProviderAssetPath(
                    "Assets/__VoxelStorePreview/Baked",
                    "Assets/__VoxelStorePreview/Baked/Avatars/ZombieBrute01/ZombieBrute01.assembly.asset",
                    out string catalog,
                    out string modelName,
                    out string animationAssetPath));
            Assert.AreEqual("Avatars", catalog);
            Assert.AreEqual("ZombieBrute01", modelName);
            Assert.AreEqual(
                "Assets/__VoxelStorePreview/Baked/Avatars/ZombieBrute01/ZombieBrute01.animation.asset",
                animationAssetPath);
        }

        [Test]
        public void MissingBakedAnimationFailsPreviewCatalogLoad()
        {
            var model = new PreviewCatalogModel
            {
                Catalog = "Avatars",
                Name = "MissingAnimation",
                AssetPath =
                    "Assets/__VoxelStorePreview/Baked/Avatars/MissingAnimation/MissingAnimation.assembly.asset",
                AnimationAssetPath =
                    "Assets/__VoxelStorePreview/Baked/Avatars/MissingAnimation/MissingAnimation.animation.asset"
            };

            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(
                    () => PreviewCatalogDiscovery.LoadAnimation(model));
            StringAssert.Contains(
                "requires the baked authored animation asset",
                exception.Message);
        }

        [Test]
        public void GridMathUsesFiveColumnsForTwentyFiveWithoutOverlap()
        {
            Assert.AreEqual(5, VoxelPreviewGridLayout.ColumnsForCount(25));
            var source = Enumerable.Range(0, 25)
                .Select(i => new Bounds(
                    new Vector3(i == 0 ? 1f : 0f, 1f, 0f),
                    new Vector3(
                        i == 0 ? 4f : 1f,
                        2f,
                        i == 1 ? 3f : 1f)))
                .ToArray();
            Vector3[] positions =
                VoxelPreviewGridLayout.Calculate(source, 1f);
            var placed = new Bounds[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                placed[i] = source[i];
                placed[i].center += positions[i];
            }
            Assert.AreEqual(
                0,
                VoxelPreviewGridLayout.CountXZOverlaps(placed));
        }

        [Test]
        public void BakedModelDirectoryMirrorsCanonicalModelPath()
        {
            Assert.AreEqual(
                "Assets/__VoxelStorePreview/Baked/Avatars/ZombieBrute01",
                VoxelStorePreviewPaths.BakedModelDirectory(
                    new PreviewUnitContract
                    {
                        Id = "avatar.zombie-brute-01",
                        Kind = "avatar",
                        SourceBase =
                            "Assets/Avatars/ZombieBrute01/Source/ZombieBrute01"
                    }));
            Assert.AreEqual(
                "Assets/__VoxelStorePreview/Baked/Models/AlleyCat01",
                VoxelStorePreviewPaths.BakedModelDirectory(
                    new PreviewUnitContract
                    {
                        Id = "model.alley-cat-01",
                        Kind = "model",
                        SourceBase =
                            "Assets/Models/City/Ambient/Creatures/AlleyCat01/Source/AlleyCat01"
                    }));
            Assert.Throws<InvalidDataException>(
                () => VoxelStorePreviewPaths.BakedModelDirectory(
                    new PreviewUnitContract
                    {
                        Id = "bad",
                        Kind = "avatar",
                        SourceBase =
                            "Assets/Avatars/Wrong/Source/Other"
                    }));
            Assert.Throws<InvalidDataException>(
                () => VoxelStorePreviewPaths.BakedModelDirectory(
                    new PreviewUnitContract
                    {
                        Id = "model.alley-cat-01",
                        Kind = "model",
                        SourceBase =
                            "Assets/Models/Creatures/AlleyCat01/Source/AlleyCat01"
                    }));
        }

        [Test]
        public void CurrentBakedContentComposesDirectlyThroughProviderActor()
        {
            PreviewCatalogModel[] models =
                PreviewCatalogDiscovery.Discover();

            PreviewCatalogModel avatarModel = models.First(
                x => PreviewCatalogDiscovery.IsCatalog(x, "Avatars"));
            PreviewCatalogModel equipmentModel = models.First(
                x => PreviewCatalogDiscovery.IsCatalog(x, "Equipment"));

            var root = new GameObject("provider-integration-test");
            VoxelRenderWorld world =
                root.AddComponent<VoxelRenderWorld>();
            VoxelRenderInstance body = null;
            VoxelRenderInstance equipment = null;
            VoxelCompositeInstance actor = null;
            try
            {
                world.Initialize();
                body = world.Spawn(
                    PreviewCatalogDiscovery.LoadAssembly(avatarModel),
                    PreviewCatalogDiscovery.LoadAnimation(avatarModel));
                body.RequirePart("Body");
                equipment = world.Spawn(
                    PreviewCatalogDiscovery.LoadAssembly(equipmentModel),
                    PreviewCatalogDiscovery.LoadAnimation(equipmentModel));

                actor = new VoxelCompositeInstance(body);
                VoxelCompositeBindingId binding = actor.Attach(
                    equipment,
                    "Equip.Hand.Right.0",
                    "Mount");
                VoxelModelResolvedClip bodyPose =
                    actor.RootTrack.ResolveRequired(
                        new[] { "Idle.ReadyLift" });
                Assert.AreEqual("Idle", bodyPose.Clip.Family);
                actor.RootTrack.Play(bodyPose, true);
                actor.RootTrack.SampleNormalized(0.5f);
                VoxelModelAnimationTrack equipmentTrack =
                    actor.GetAttachmentTrack(binding);
                VoxelModelResolvedClip equipmentPose =
                    equipmentTrack.ResolveRequired(
                        new[] { "Idle.Sway" });
                Assert.AreEqual("Idle", equipmentPose.Clip.Family);
                equipmentTrack.Play(equipmentPose, true);
                equipmentTrack.SampleNormalized(0.5f);
                actor.Refresh();

                Assert.IsTrue(actor.ContainsBinding(binding));
                Assert.AreEqual(1, actor.BindingCount);
                Bounds bounds = actor.GetWorldBounds();
                Assert.IsTrue(float.IsFinite(bounds.center.x));
                world.SubmitNow();
                Assert.That(world.SubmittedPartCount, Is.GreaterThan(0));
            }
            finally
            {
                actor?.Dispose();
                equipment?.Dispose();
                body?.Dispose();
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void BoneSentinelHandReferenceClearsBeforeSword02AttachmentReleaseAndRegrips()
        {
            PreviewPlanContract plan = PreviewPlanClient.Load(
                new[]
                {
                    "model.bone-sentinel-01",
                    "model.sword-02"
                });
            List<BakedPreviewUnit> baked = PreviewBake.BakeFocused(plan);
            BakedPreviewUnit rootUnit = baked.Single(
                x => x.Unit.Id == "model.bone-sentinel-01");
            BakedPreviewUnit swordUnit = baked.Single(
                x => x.Unit.Id == "model.sword-02");
            PreviewInterfaceContract rightSocket = rootUnit.Unit.ParentSockets.Single(
                x => x.Frame == "Equip.Hand.Right.0");
            VoxelPreviewSocketChoice choice =
                VoxelPreviewPreparation.BuildRootSockets(rootUnit.Unit, plan.Units)
                    .Single(x => x.Frame == rightSocket.Frame)
                    .Choices.Single(x => x.ChildModelId == "model.sword-02");
            Assert.AreEqual(1, choice.PartReferences.Length);
            VoxelPreviewPartReference reference = choice.PartReferences.Single();

            Assert.AreEqual("Hand.Right", reference.RootPartName);
            Assert.AreEqual("Hand.Right.Anchor", reference.RootPartAnchorFrame);
            Assert.AreEqual("Grip.Primary", reference.TargetSocketFrame);

            var worldRoot = new GameObject("bone-sentinel-sword-reference-test");
            VoxelRenderWorld world = worldRoot.AddComponent<VoxelRenderWorld>();
            VoxelRenderInstance body = null;
            VoxelRenderInstance sword = null;
            VoxelCompositeInstance composite = null;
            try
            {
                world.Initialize();
                body = world.Spawn(rootUnit.Assembly, rootUnit.Animation);
                sword = world.Spawn(swordUnit.Assembly, swordUnit.Animation);

                int handPart = body.RequirePart(reference.RootPartName);
                int handAnchor = body.RequireSocket(reference.RootPartAnchorFrame);
                int grip = sword.RequireSocket(reference.TargetSocketFrame);
                Vector3 authoredHandOrigin =
                    body.GetPartWorldMatrix(handPart).MultiplyPoint3x4(Vector3.zero);
                Vector3 authoredHandAnchor =
                    body.GetSocketWorldMatrix(handAnchor).MultiplyPoint3x4(Vector3.zero);

                composite = new VoxelCompositeInstance(body);
                VoxelCompositeBindingId binding = composite.Attach(
                    sword,
                    rightSocket.Frame,
                    "Mount");
                composite.SetRootPartReference(
                    reference.RootPartName,
                    reference.RootPartAnchorFrame,
                    binding,
                    reference.TargetSocketFrame);

                VoxelModelAnimationTrack swordTrack =
                    composite.GetAttachmentTrack(binding);
                VoxelModelResolvedClip slash = swordTrack.ResolveRequired(
                    new[] { "Slash.DiagonalDown" });
                swordTrack.Play(slash, false);

                swordTrack.SampleNormalized(0f);
                composite.Refresh();
                Assert.That(
                    swordTrack.ReferenceInfluence,
                    Is.EqualTo(1f).Within(0.0001f));
                Assert.That(
                    Vector3.Distance(
                        body.GetSocketWorldMatrix(handAnchor).MultiplyPoint3x4(Vector3.zero),
                        sword.GetSocketWorldMatrix(grip).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f),
                    "referenced Hand.Right must exactly follow Sword02 Grip.Primary");
                Assert.That(composite.RootPartReferenceCount, Is.EqualTo(1));

                Assert.IsTrue(composite.ClearRootPartReference(reference.RootPartName));
                Assert.That(composite.RootPartReferenceCount, Is.Zero);
                swordTrack.SampleNormalized(0.46f);
                composite.Refresh();
                Assert.That(
                    swordTrack.ReferenceInfluence,
                    Is.EqualTo(0.15f).Within(0.0001f));
                Assert.That(
                    Vector3.Distance(
                        authoredHandOrigin,
                        body.GetPartWorldMatrix(handPart).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f),
                    "cleared Hand.Right must stay on its authored Body hierarchy during attachment release");
                Assert.That(
                    Vector3.Distance(
                        authoredHandAnchor,
                        body.GetSocketWorldMatrix(handAnchor).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f));
                Assert.That(
                    Vector3.Distance(
                        authoredHandAnchor,
                        sword.GetSocketWorldMatrix(grip).MultiplyPoint3x4(Vector3.zero)),
                    Is.GreaterThan(0.01f),
                    "Sword02 must be free to move away after the hand reference is cleared");

                swordTrack.SampleNormalized(1f);
                composite.Refresh();
                Assert.That(
                    swordTrack.ReferenceInfluence,
                    Is.EqualTo(1f).Within(0.0001f));
                composite.SetRootPartReference(
                    reference.RootPartName,
                    reference.RootPartAnchorFrame,
                    binding,
                    reference.TargetSocketFrame);
                composite.Refresh();
                Assert.That(composite.RootPartReferenceCount, Is.EqualTo(1));
                Assert.That(
                    Vector3.Distance(
                        body.GetSocketWorldMatrix(handAnchor).MultiplyPoint3x4(Vector3.zero),
                        sword.GetSocketWorldMatrix(grip).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f),
                    "re-gripped Hand.Right must return to exact Grip.Primary follow");

                Assert.IsTrue(composite.Remove(binding));
                composite.Refresh();
                Assert.That(composite.RootPartReferenceCount, Is.Zero);
                Assert.That(
                    Vector3.Distance(
                        authoredHandOrigin,
                        body.GetPartWorldMatrix(handPart).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f));
                Assert.That(
                    Vector3.Distance(
                        authoredHandAnchor,
                        body.GetSocketWorldMatrix(handAnchor).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f));
            }
            finally
            {
                composite?.Dispose();
                sword?.Dispose();
                body?.Dispose();
                UnityEngine.Object.DestroyImmediate(worldRoot);
            }
        }

        [Test]
        public void BoneSentinelLeftHandFollowsAxe03GripThroughProviderComposite()
        {
            PreviewPlanContract plan = PreviewPlanClient.Load(
                new[] { "model.bone-sentinel-01", "model.axe-03" });
            List<BakedPreviewUnit> baked = PreviewBake.BakeFocused(plan);
            BakedPreviewUnit rootUnit = baked.Single(
                x => x.Unit.Id == "model.bone-sentinel-01");
            BakedPreviewUnit axeUnit = baked.Single(
                x => x.Unit.Id == "model.axe-03");
            PreviewInterfaceContract leftSocket = rootUnit.Unit.ParentSockets.Single(
                x => x.Frame == "Equip.Hand.Left.0");
            VoxelPreviewSocketChoice choice =
                VoxelPreviewPreparation.BuildRootSockets(rootUnit.Unit, plan.Units)
                    .Single(x => x.Frame == leftSocket.Frame)
                    .Choices.Single(x => x.ChildModelId == "model.axe-03");
            Assert.AreEqual(1, choice.PartReferences.Length);
            VoxelPreviewPartReference reference = choice.PartReferences.Single();

            Assert.AreEqual("Hand.Left", reference.RootPartName);
            Assert.AreEqual("Hand.Left.Anchor", reference.RootPartAnchorFrame);
            Assert.AreEqual("Grip.Primary", reference.TargetSocketFrame);

            var worldRoot = new GameObject("bone-sentinel-axe-reference-test");
            VoxelRenderWorld world = worldRoot.AddComponent<VoxelRenderWorld>();
            VoxelRenderInstance body = null;
            VoxelRenderInstance axe = null;
            VoxelCompositeInstance composite = null;
            try
            {
                world.Initialize();
                body = world.Spawn(rootUnit.Assembly, rootUnit.Animation);
                axe = world.Spawn(axeUnit.Assembly, axeUnit.Animation);

                int handPart = body.RequirePart(reference.RootPartName);
                int handAnchor = body.RequireSocket(reference.RootPartAnchorFrame);
                int grip = axe.RequireSocket(reference.TargetSocketFrame);
                Vector3 authoredHandOrigin =
                    body.GetPartWorldMatrix(handPart).MultiplyPoint3x4(Vector3.zero);
                int oppositeHandPart = body.RequirePart("Hand.Right");
                Vector3 authoredOppositeHandOrigin =
                    body.GetPartWorldMatrix(oppositeHandPart).MultiplyPoint3x4(Vector3.zero);

                composite = new VoxelCompositeInstance(body);
                VoxelCompositeBindingId binding = composite.Attach(
                    axe,
                    leftSocket.Frame,
                    "Mount");
                composite.SetRootPartReference(
                    reference.RootPartName,
                    reference.RootPartAnchorFrame,
                    binding,
                    reference.TargetSocketFrame);

                VoxelModelAnimationTrack axeTrack = composite.GetAttachmentTrack(binding);
                VoxelModelResolvedClip chop = axeTrack.ResolveRequired(
                    new[] { "Chop.Downward" });
                axeTrack.Play(chop, false);

                axeTrack.SampleNormalized(0f);
                composite.Refresh();
                Vector3 start = body.GetPartWorldMatrix(handPart)
                    .MultiplyPoint3x4(Vector3.zero);

                axeTrack.SampleNormalized(0.5f);
                composite.Refresh();
                Vector3 hand = body.GetSocketWorldMatrix(handAnchor)
                    .MultiplyPoint3x4(Vector3.zero);
                Vector3 target = axe.GetSocketWorldMatrix(grip)
                    .MultiplyPoint3x4(Vector3.zero);
                Vector3 mid = body.GetPartWorldMatrix(handPart)
                    .MultiplyPoint3x4(Vector3.zero);

                Assert.That(Vector3.Distance(hand, target), Is.LessThan(0.0001f));
                Assert.That(
                    Vector3.Distance(start, mid),
                    Is.GreaterThan(0.1f),
                    "Axe03 Chop.Downward must move the exact Hand.Left part");
                Assert.That(
                    Vector3.Distance(
                        authoredOppositeHandOrigin,
                        body.GetPartWorldMatrix(oppositeHandPart).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f),
                    "one-handed Axe03 must not pull the opposite Hand.Right");
                Assert.That(composite.RootPartReferenceCount, Is.EqualTo(1));

                Assert.IsTrue(composite.Remove(binding));
                composite.Refresh();
                Assert.That(composite.RootPartReferenceCount, Is.Zero);
                Assert.That(
                    Vector3.Distance(
                        authoredHandOrigin,
                        body.GetPartWorldMatrix(handPart).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f));
            }
            finally
            {
                composite?.Dispose();
                axe?.Dispose();
                body?.Dispose();
                UnityEngine.Object.DestroyImmediate(worldRoot);
            }
        }

        [Test]
        public void BoneSentinelBothHandsFollowRifle02PrimaryAndSecondaryGrips()
        {
            PreviewPlanContract plan = PreviewPlanClient.Load(
                new[] { "model.bone-sentinel-01", "model.rifle-02" });
            List<BakedPreviewUnit> baked = PreviewBake.BakeFocused(plan);
            BakedPreviewUnit rootUnit = baked.Single(
                x => x.Unit.Id == "model.bone-sentinel-01");
            BakedPreviewUnit rifleUnit = baked.Single(
                x => x.Unit.Id == "model.rifle-02");
            PreviewInterfaceContract rightSocket = rootUnit.Unit.ParentSockets.Single(
                x => x.Frame == "Equip.Hand.Right.0");
            VoxelPreviewSocketChoice choice =
                VoxelPreviewPreparation.BuildRootSockets(rootUnit.Unit, plan.Units)
                    .Single(x => x.Frame == rightSocket.Frame)
                    .Choices.Single(x => x.ChildModelId == "model.rifle-02");
            Assert.AreEqual(2, choice.PartReferences.Length);
            VoxelPreviewPartReference primary = choice.PartReferences.Single(
                x => x.TargetSocketFrame == "Grip.Primary");
            VoxelPreviewPartReference secondary = choice.PartReferences.Single(
                x => x.TargetSocketFrame == "Grip.Secondary");

            Assert.AreEqual("Hand.Right", primary.RootPartName);
            Assert.AreEqual("Hand.Right.Anchor", primary.RootPartAnchorFrame);
            Assert.AreEqual("Hand.Left", secondary.RootPartName);
            Assert.AreEqual("Hand.Left.Anchor", secondary.RootPartAnchorFrame);

            var worldRoot = new GameObject("bone-sentinel-rifle-reference-test");
            VoxelRenderWorld world = worldRoot.AddComponent<VoxelRenderWorld>();
            VoxelRenderInstance body = null;
            VoxelRenderInstance rifle = null;
            VoxelCompositeInstance composite = null;
            try
            {
                world.Initialize();
                body = world.Spawn(rootUnit.Assembly, rootUnit.Animation);
                rifle = world.Spawn(rifleUnit.Assembly, rifleUnit.Animation);

                int primaryHand = body.RequirePart(primary.RootPartName);
                int secondaryHand = body.RequirePart(secondary.RootPartName);
                int primaryAnchor = body.RequireSocket(primary.RootPartAnchorFrame);
                int secondaryAnchor = body.RequireSocket(secondary.RootPartAnchorFrame);
                int primaryGrip = rifle.RequireSocket(primary.TargetSocketFrame);
                int secondaryGrip = rifle.RequireSocket(secondary.TargetSocketFrame);
                Vector3 authoredPrimary = body.GetPartWorldMatrix(primaryHand)
                    .MultiplyPoint3x4(Vector3.zero);
                Vector3 authoredSecondary = body.GetPartWorldMatrix(secondaryHand)
                    .MultiplyPoint3x4(Vector3.zero);
                Vector3 authoredSecondaryAnchor =
                    body.GetSocketWorldMatrix(secondaryAnchor).MultiplyPoint3x4(Vector3.zero);

                composite = new VoxelCompositeInstance(body);
                VoxelCompositeBindingId binding = composite.Attach(
                    rifle,
                    rightSocket.Frame,
                    "Mount");
                composite.SetRootPartReference(
                    primary.RootPartName,
                    primary.RootPartAnchorFrame,
                    binding,
                    primary.TargetSocketFrame);
                composite.SetRootPartReference(
                    secondary.RootPartName,
                    secondary.RootPartAnchorFrame,
                    binding,
                    secondary.TargetSocketFrame);

                VoxelModelAnimationTrack rifleTrack = composite.GetAttachmentTrack(binding);
                VoxelModelResolvedClip sway = rifleTrack.ResolveRequired(
                    new[] { "Idle.Sway" });
                rifleTrack.Play(sway, true);
                rifleTrack.SampleNormalized(0f);
                composite.Refresh();
                Vector3 primaryStart = body.GetPartWorldMatrix(primaryHand)
                    .MultiplyPoint3x4(Vector3.zero);
                Vector3 secondaryStart = body.GetPartWorldMatrix(secondaryHand)
                    .MultiplyPoint3x4(Vector3.zero);

                rifleTrack.SampleNormalized(0.5f);
                composite.Refresh();

                Assert.That(
                    Vector3.Distance(
                        body.GetSocketWorldMatrix(primaryAnchor).MultiplyPoint3x4(Vector3.zero),
                        rifle.GetSocketWorldMatrix(primaryGrip).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f));
                Assert.That(
                    Vector3.Distance(
                        body.GetSocketWorldMatrix(secondaryAnchor).MultiplyPoint3x4(Vector3.zero),
                        rifle.GetSocketWorldMatrix(secondaryGrip).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f));
                Assert.That(
                    Vector3.Distance(
                        primaryStart,
                        body.GetPartWorldMatrix(primaryHand).MultiplyPoint3x4(Vector3.zero)),
                    Is.GreaterThan(0.01f));
                Assert.That(
                    Vector3.Distance(
                        secondaryStart,
                        body.GetPartWorldMatrix(secondaryHand).MultiplyPoint3x4(Vector3.zero)),
                    Is.GreaterThan(0.01f));
                Assert.That(composite.RootPartReferenceCount, Is.EqualTo(2));

                VoxelModelResolvedClip release = rifleTrack.ResolveRequired(
                    new[] { "Release.Straight" });
                rifleTrack.Play(release, false);
                rifleTrack.SampleNormalized(0.34f);
                composite.Refresh();

                Assert.That(
                    Vector3.Distance(
                        body.GetSocketWorldMatrix(primaryAnchor).MultiplyPoint3x4(Vector3.zero),
                        rifle.GetSocketWorldMatrix(primaryGrip).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f),
                    "Grip.Primary must remain exact while Hand.Right is referenced.");
                Assert.That(
                    Vector3.Distance(
                        body.GetSocketWorldMatrix(secondaryAnchor).MultiplyPoint3x4(Vector3.zero),
                        rifle.GetSocketWorldMatrix(secondaryGrip).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f),
                    "Grip.Secondary must remain exact while Hand.Left is referenced.");
                Assert.That(composite.RootPartReferenceCount, Is.EqualTo(2));

                Assert.IsTrue(composite.ClearRootPartReference(secondary.RootPartName));
                composite.Refresh();
                Assert.That(composite.RootPartReferenceCount, Is.EqualTo(1));
                Assert.That(
                    Vector3.Distance(
                        body.GetSocketWorldMatrix(primaryAnchor).MultiplyPoint3x4(Vector3.zero),
                        rifle.GetSocketWorldMatrix(primaryGrip).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f),
                    "clearing Hand.Left must not disturb the primary exact reference.");
                Assert.That(
                    Vector3.Distance(
                        authoredSecondary,
                        body.GetPartWorldMatrix(secondaryHand).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f),
                    "cleared Hand.Left must return directly to authored Body hierarchy.");
                Assert.That(
                    Vector3.Distance(
                        authoredSecondaryAnchor,
                        body.GetSocketWorldMatrix(secondaryAnchor).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f));

                Assert.IsTrue(composite.ClearRootPartReference(primary.RootPartName));
                composite.Refresh();
                Assert.That(composite.RootPartReferenceCount, Is.Zero);
                Assert.That(
                    Vector3.Distance(
                        authoredPrimary,
                        body.GetPartWorldMatrix(primaryHand).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f));

                rifleTrack.SampleNormalized(1f);
                composite.Refresh();
                composite.SetRootPartReference(
                    primary.RootPartName,
                    primary.RootPartAnchorFrame,
                    binding,
                    primary.TargetSocketFrame);
                composite.SetRootPartReference(
                    secondary.RootPartName,
                    secondary.RootPartAnchorFrame,
                    binding,
                    secondary.TargetSocketFrame);
                composite.Refresh();
                Assert.That(composite.RootPartReferenceCount, Is.EqualTo(2));
                Assert.That(
                    Vector3.Distance(
                        body.GetSocketWorldMatrix(primaryAnchor).MultiplyPoint3x4(Vector3.zero),
                        rifle.GetSocketWorldMatrix(primaryGrip).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f));
                Assert.That(
                    Vector3.Distance(
                        body.GetSocketWorldMatrix(secondaryAnchor).MultiplyPoint3x4(Vector3.zero),
                        rifle.GetSocketWorldMatrix(secondaryGrip).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f));

                Assert.IsTrue(composite.Remove(binding));
                composite.Refresh();
                Assert.That(composite.RootPartReferenceCount, Is.Zero);
                Assert.That(
                    Vector3.Distance(
                        authoredPrimary,
                        body.GetPartWorldMatrix(primaryHand).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f));
                Assert.That(
                    Vector3.Distance(
                        authoredSecondary,
                        body.GetPartWorldMatrix(secondaryHand).MultiplyPoint3x4(Vector3.zero)),
                    Is.LessThan(0.0001f));
            }
            finally
            {
                composite?.Dispose();
                rifle?.Dispose();
                body?.Dispose();
                UnityEngine.Object.DestroyImmediate(worldRoot);
            }
        }

        [Test]
        public void HeroVoxelEditorBuildsCurrentBakedModelDebugHierarchy()
        {
            PreviewCatalogModel model =
                PreviewCatalogDiscovery.Discover().First();
            GameObject debug = VoxelSceneDebugBuilder.Create(
                PreviewCatalogDiscovery.LoadAssembly(model),
                Vector3.zero);
            try
            {
                Assert.AreEqual("EditorOnly", debug.tag);
                Assert.That(
                    debug.GetComponentsInChildren<MeshRenderer>(true).Length,
                    Is.GreaterThan(0));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(debug);
            }
        }
    }
}
