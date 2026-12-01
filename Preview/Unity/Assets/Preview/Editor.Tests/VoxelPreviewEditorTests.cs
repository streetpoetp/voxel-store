using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Hero.Build.Editor;
using Hero.Camera.Control;
using Hero.Consumer.Editor;
using Hero.Voxel.Editor.Preview;
using Hero.Voxel.Render.Runtime.Unity;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TextCoreFontAsset = UnityEngine.TextCore.Text.FontAsset;
using UnityEngine.UIElements;
using VoxelStore.Preview.Runtime;

namespace VoxelStore.Preview.Editor.Tests
{
    public sealed class VoxelPreviewEditorTests
    {
        private VoxelPreviewCatalog _catalog;
        private PreviewPlanContract _plan;

        [OneTimeSetUp]
        public void PrepareReviewer()
        {
            _plan = new PreviewPlanContract
            {
                Units = new[]
                {
                    new PreviewUnitContract
                    {
                        Id = "avatar.skeleton-grunt-01",
                        Kind = "avatar",
                        UnitRef = "voxel-store/avatar/skeleton-grunt-01",
                        SourceBase =
                            "Assets/Avatars/SkeletonGrunt01/Source/SkeletonGrunt01",
                        Palette =
                            "Assets/Avatars/SkeletonGrunt01/Source/SkeletonGrunt01.palette.yaml",
                        GeneratedVox =
                            "Assets/Avatars/SkeletonGrunt01/Source/SkeletonGrunt01.generated.vox",
                        GeneratedAnimation =
                            "Assets/Avatars/SkeletonGrunt01/Source/SkeletonGrunt01.animation.generated.yaml",
                        PoseProfile = "avatar.grounded",
                        Presentation = "pose-authored",
                        ParentSockets = new[]
                        {
                            new PreviewInterfaceContract
                            {
                                Capability = "Hand",
                                Side = "Right",
                                Frame = "Equip.Hand.Right.0"
                            }
                        },
                        RequiredPoses = new[]
                        {
                            new PreviewPoseContract
                            {
                                Name = "Idle.ReadyLift",
                                Loop = true
                            }
                        }
                    },
                    new PreviewUnitContract
                    {
                        Id = "equipment.axe-03",
                        Kind = "equipment",
                        UnitRef = "voxel-store/equipment/axe-03",
                        SourceBase =
                            "Assets/Equipment/Axe03/Source/Axe03",
                        Palette =
                            "Assets/Equipment/Axe03/Source/Axe03.palette.yaml",
                        GeneratedVox =
                            "Assets/Equipment/Axe03/Source/Axe03.generated.vox",
                        GeneratedAnimation =
                            "Assets/Equipment/Axe03/Source/Axe03.animation.generated.yaml",
                        PoseProfile = "equipment.heavy",
                        Presentation = "pose-authored",
                        ChildAnchors = new[]
                        {
                            new PreviewInterfaceContract
                            {
                                Capability = "Hand",
                                Side = "Any",
                                Frame = "Mount"
                            }
                        },
                        RequiredPoses = new[]
                        {
                            new PreviewPoseContract
                            {
                                Name = "Idle.Sway",
                                Loop = true
                            }
                        }
                    }
                }
            };

            List<BakedPreviewUnit> baked =
                PreviewBake.BakeFocused(_plan);
            _catalog =
                VoxelPreviewPreparation.RebuildCatalog(
                    _plan,
                    baked);
            VoxelPreviewSceneAuthoring.EnsureShellScene();
        }

        [Test]
        public void CatalogMatchesCurrentPlanOrderAndClipContracts()
        {
            Assert.AreEqual(_plan.Units.Length, _catalog.Count);
            for (int i = 0; i < _plan.Units.Length; i++)
            {
                PreviewUnitContract planned = _plan.Units[i];
                VoxelPreviewModel model =
                    _catalog.GetModel(i);
                Assert.AreEqual(planned.Id, model.Id);
                CollectionAssert.AreEqual(
                    planned.RequiredPoses
                        .Select(x => x.Name)
                        .ToArray(),
                    model.Poses
                        .Select(x => x.Name)
                        .ToArray());
                CollectionAssert.AreEqual(
                    planned.RequiredPoses
                        .Select(x => x.Loop)
                        .ToArray(),
                    model.Poses
                        .Select(x => x.Loop)
                        .ToArray());
            }
        }

        [Test]
        public void CatalogCarriesGenericRootSocketTopologyFromCurrentPlan()
        {
            bool foundCompatibleChoice = false;
            for (int i = 0; i < _plan.Units.Length; i++)
            {
                PreviewUnitContract planned = _plan.Units[i];
                VoxelPreviewModel model = _catalog.GetModel(i);
                string[] expectedFrames =
                    (planned.ParentSockets ??
                     Array.Empty<PreviewInterfaceContract>())
                    .Where(x =>
                        x != null &&
                        !string.IsNullOrWhiteSpace(x.Capability) &&
                        !string.IsNullOrWhiteSpace(x.Side) &&
                        !string.IsNullOrWhiteSpace(x.Frame))
                    .OrderBy(x => x.Frame, StringComparer.Ordinal)
                    .Select(x => x.Frame)
                    .ToArray();
                CollectionAssert.AreEqual(
                    expectedFrames,
                    model.RootSockets.Select(x => x.Frame).ToArray(),
                    model.Id);
                foundCompatibleChoice |=
                    model.RootSockets.Any(x => x.Choices.Length > 0);
            }

            Assert.IsTrue(
                foundCompatibleChoice,
                "Current preview plan should expose at least one compatible root-socket content choice.");
        }

        [Test]
        public void CatalogCarriesBakedTriangleCounts()
        {
            foreach (VoxelPreviewModel model in _catalog.Models)
            {
                Assert.AreEqual(
                    VoxelAssemblyEditorMetrics
                        .Calculate(model.Assembly)
                        .TriangleCount,
                    model.BakedTriangleCount,
                    model.Id);
            }
        }

        [Test]
        public void GenericRootSocketPreparationEnumeratesAllCompatiblePairsWithoutWeaponSemantics()
        {
            var parent = new PreviewUnitContract
            {
                Id = "model.parent",
                Kind = "model",
                ParentSockets = new[]
                {
                    new PreviewInterfaceContract
                    {
                        Capability = "Decoration",
                        Side = "Left",
                        Frame = "Decor.Left.0"
                    },
                    new PreviewInterfaceContract
                    {
                        Capability = "Decoration",
                        Side = "Right",
                        Frame = "Decor.Right.0"
                    }
                }
            };
            var child = new PreviewUnitContract
            {
                Id = "model.child",
                Kind = "model",
                ChildAnchors = new[]
                {
                    new PreviewInterfaceContract
                    {
                        Capability = "Decoration",
                        Side = "Any",
                        Frame = "Anchor.A"
                    },
                    new PreviewInterfaceContract
                    {
                        Capability = "Decoration",
                        Side = "Left",
                        Frame = "Anchor.Left"
                    }
                }
            };
            var incompatible = new PreviewUnitContract
            {
                Id = "model.other",
                Kind = "model",
                ChildAnchors = new[]
                {
                    new PreviewInterfaceContract
                    {
                        Capability = "Light",
                        Side = "Any",
                        Frame = "Mount"
                    }
                }
            };

            VoxelPreviewRootSocket[] sockets =
                VoxelPreviewPreparation.BuildRootSockets(
                    parent,
                    new[] { parent, child, incompatible });

            Assert.AreEqual(2, sockets.Length);
            Assert.AreEqual("Decor.Left.0", sockets[0].Frame);
            CollectionAssert.AreEqual(
                new[]
                {
                    "model.child@Anchor.A",
                    "model.child@Anchor.Left"
                },
                sockets[0].Choices
                    .Select(x =>
                        x.ChildModelId + "@" + x.ChildAnchorFrame)
                    .ToArray());
            CollectionAssert.AreEqual(
                new[] { "model.child@Anchor.A" },
                sockets[1].Choices
                    .Select(x =>
                        x.ChildModelId + "@" + x.ChildAnchorFrame)
                    .ToArray());
            Assert.IsFalse(
                sockets.SelectMany(x => x.Choices)
                    .Any(x => x.ChildModelId == parent.Id));
        }

        [Test]
        public void OwnedPartReferenceChoiceKeepsCompatibleChildrenAndCarriesSatisfiableReferences()
        {
            var parent = new PreviewUnitContract
            {
                Id = "model.parent-reference",
                Kind = "model",
                ParentSockets = new[]
                {
                    new PreviewInterfaceContract
                    {
                        Capability = "Hand",
                        Side = "Right",
                        Frame = "Equip.Hand.Right.0",
                        PartReferences = new[]
                        {
                            new PreviewPartReferenceContract
                            {
                                RootPartName = "Hand.Right",
                                PartAnchor = "Hand.Right.Anchor",
                                TargetSocket = "Grip.Primary"
                            },
                            new PreviewPartReferenceContract
                            {
                                RootPartName = "Hand.Left",
                                PartAnchor = "Hand.Left.Anchor",
                                TargetSocket = "Grip.Secondary"
                            }
                        }
                    }
                }
            };
            var good = new PreviewUnitContract
            {
                Id = "model.good-child",
                Kind = "model",
                ChildAnchors = new[]
                {
                    new PreviewInterfaceContract
                    {
                        Capability = "Hand",
                        Side = "Any",
                        Frame = "Mount"
                    }
                },
                SocketFrames = new[]
                {
                    "Grip.Primary",
                    "Grip.Secondary",
                    "Mount"
                }
            };
            var missing = new PreviewUnitContract
            {
                Id = "model.missing-child",
                Kind = "model",
                ChildAnchors = new[]
                {
                    new PreviewInterfaceContract
                    {
                        Capability = "Hand",
                        Side = "Any",
                        Frame = "Mount"
                    }
                },
                SocketFrames = new[]
                {
                    "Grip.Primary",
                    "Grip.Secondaryish",
                    "Mount"
                }
            };
            var legacy = new PreviewUnitContract
            {
                Id = "model.legacy-child",
                Kind = "model",
                ChildAnchors = new[]
                {
                    new PreviewInterfaceContract
                    {
                        Capability = "Hand",
                        Side = "Any",
                        Frame = "Mount"
                    }
                },
                SocketFrames = new[] { "Mount" }
            };

            VoxelPreviewRootSocket socket =
                VoxelPreviewPreparation.BuildRootSockets(
                    parent,
                    new[] { parent, missing, legacy, good }).Single();

            Assert.AreEqual(3, socket.Choices.Length);
            VoxelPreviewSocketChoice goodChoice = socket.Choices.Single(
                choice => choice.ChildModelId == "model.good-child");
            VoxelPreviewSocketChoice missingChoice = socket.Choices.Single(
                choice => choice.ChildModelId == "model.missing-child");
            VoxelPreviewSocketChoice legacyChoice = socket.Choices.Single(
                choice => choice.ChildModelId == "model.legacy-child");

            Assert.AreEqual("Mount", goodChoice.ChildAnchorFrame);
            Assert.AreEqual(2, goodChoice.PartReferences.Length);
            Assert.AreEqual(
                "Hand.Right",
                goodChoice.PartReferences[0].RootPartName);
            Assert.AreEqual(
                "Hand.Right.Anchor",
                goodChoice.PartReferences[0].RootPartAnchorFrame);
            Assert.AreEqual(
                "Grip.Primary",
                goodChoice.PartReferences[0].TargetSocketFrame);
            Assert.AreEqual(
                "Grip.Secondary",
                goodChoice.PartReferences[1].TargetSocketFrame);

            Assert.AreEqual(1, missingChoice.PartReferences.Length);
            Assert.AreEqual(
                "Grip.Primary",
                missingChoice.PartReferences[0].TargetSocketFrame);
            Assert.AreEqual(0, legacyChoice.PartReferences.Length);

            Assert.IsTrue(
                VoxelPreviewPreparation.TryResolveAttachmentBinding(
                    good,
                    new[] { parent, good },
                    out PreviewAttachmentBinding goodBinding));
            Assert.AreEqual(2, goodBinding.PartReferences.Length);
            Assert.IsTrue(
                VoxelPreviewPreparation.TryResolveAttachmentBinding(
                    missing,
                    new[] { parent, missing },
                    out PreviewAttachmentBinding missingBinding));
            Assert.AreEqual(1, missingBinding.PartReferences.Length);
            Assert.IsTrue(
                VoxelPreviewPreparation.TryResolveAttachmentBinding(
                    legacy,
                    new[] { parent, legacy },
                    out PreviewAttachmentBinding legacyBinding));
            Assert.AreEqual(0, legacyBinding.PartReferences.Length);
        }

        [Test]
        public void LegacyHandMountInterfacesUseTheSameGenericSocketPreparation()
        {
            var avatar = new PreviewUnitContract
            {
                Id = "avatar.test",
                Kind = "avatar",
                ParentSockets = new[]
                {
                    new PreviewInterfaceContract
                    {
                        Capability = "Hand",
                        Side = "Right",
                        Frame = "Equip.Hand.Right.0"
                    }
                }
            };
            var equipment = new PreviewUnitContract
            {
                Id = "equipment.test",
                Kind = "equipment",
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

            VoxelPreviewRootSocket socket =
                VoxelPreviewPreparation.BuildRootSockets(
                    avatar,
                    new[] { avatar, equipment })[0];

            Assert.AreEqual("Equip.Hand.Right.0", socket.Frame);
            Assert.AreEqual("Hand", socket.Capability);
            Assert.AreEqual("Right", socket.Side);
            Assert.AreEqual(1, socket.Choices.Length);
            Assert.AreEqual(
                "equipment.test",
                socket.Choices[0].ChildModelId);
            Assert.AreEqual(
                "Mount",
                socket.Choices[0].ChildAnchorFrame);
        }

        [Test]
        public void RebuildCatalogReplacesStaleDerivedPlanState()
        {
            List<BakedPreviewUnit> full =
                BakedFromCatalog(_plan, _catalog);
            string originalFingerprint =
                _catalog.PlanFingerprint;
            var subset = new PreviewPlanContract
            {
                Units = new[]
                {
                    _plan.Units[0]
                }
            };

            try
            {
                VoxelPreviewCatalog one =
                    VoxelPreviewPreparation
                        .RebuildCatalog(
                            subset,
                            new[] { full[0] });
                Assert.AreEqual(1, one.Count);
                Assert.AreNotEqual(
                    originalFingerprint,
                    one.PlanFingerprint);
                Assert.AreEqual(
                    subset.Units[0].Id,
                    one.GetModel(0).Id);
            }
            finally
            {
                _catalog =
                    VoxelPreviewPreparation
                        .RebuildCatalog(
                            _plan,
                            full);
            }
        }

        [Test]
        public void RuntimeSessionReplacesDifferentRootModelsCleanly()
        {
            VoxelPreviewModel avatar =
                _catalog.Models.First(x =>
                    x.Kind ==
                    VoxelPreviewModelKind.Avatar);
            VoxelPreviewModel equipment =
                _catalog.Models.First(x =>
                    x.Kind ==
                    VoxelPreviewModelKind.Equipment);

            var root =
                new GameObject("runtime-reviewer-session-test");
            VoxelRenderWorld world =
                root.AddComponent<VoxelRenderWorld>();
            var session =
                new VoxelPreviewFocusPresenter(world);
            try
            {
                session.Load(
                    avatar,
                    _catalog);
                session.SelectPose(avatar.Poses[0]);
                Assert.AreEqual(0, session.BindingCount);
                Assert.AreEqual(1, session.RenderInstanceCount);
                Assert.AreEqual(
                    avatar.Poses[0].Name,
                    session.ActiveTrack.SelectedClip.Clip.Name);
                AssertFinite(session.GetWorldBounds());

                session.Load(
                    equipment,
                    _catalog);
                session.SelectPose(equipment.Poses[0]);
                Assert.AreEqual(0, session.BindingCount);
                Assert.AreEqual(1, session.RenderInstanceCount);
                Assert.AreEqual(1, world.InstanceCount);
                Assert.AreEqual(
                    equipment.Poses[0].Name,
                    session.ActiveTrack.SelectedClip.Clip.Name);
                AssertFinite(session.GetWorldBounds());
            }
            finally
            {
                session.Dispose();
                Assert.AreEqual(0, world.InstanceCount);
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void MotionEnvelopeRestoresPlaybackPhaseAndSubjectTransform()
        {
            VoxelPreviewModel avatar =
                _catalog.Models.First(x =>
                    x.Kind ==
                    VoxelPreviewModelKind.Avatar);
            var root =
                new GameObject("runtime-reviewer-envelope-test");
            VoxelRenderWorld world =
                root.AddComponent<VoxelRenderWorld>();
            var session =
                new VoxelPreviewFocusPresenter(world);
            try
            {
                session.Load(
                    avatar,
                    _catalog);
                session.SelectPose(avatar.Poses[0]);
                session.Advance(0.13f);
                float phase =
                    session.ActiveTrack.NormalizedPhase;
                Matrix4x4 worldMatrix =
                    session.SubjectWorldMatrix;

                Bounds envelope =
                    session.ComputeMotionEnvelope();

                AssertFinite(envelope);
                Assert.That(
                    session.ActiveTrack.NormalizedPhase,
                    Is.EqualTo(phase).Within(0.0001f));
                AssertMatrixEqual(
                    worldMatrix,
                    session.SubjectWorldMatrix);
            }
            finally
            {
                session.Dispose();
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void ReviewerUxmlContainsAllRequiredRuntimeControls()
        {
            VisualTreeAsset tree =
                AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
                    VoxelPreviewPaths.Ui);
            Assert.That(tree, Is.Not.Null);
            TemplateContainer root = tree.CloneTree();
            VisualElement deck =
                root.Q<VisualElement>(
                    "bottom-interaction-deck");
            Assert.That(deck, Is.Not.Null);
            string[] buttons =
            {
                "previous-model",
                "next-model",
                "previous-socket",
                "next-socket",
                "previous-content",
                "next-content",
                "previous-pose",
                "next-pose",
                "model-auto",
                "socket-auto",
                "content-auto",
                "pose-auto",
                "projection",
                "reference",
                "fit",
                "grid"
            };
            foreach (string name in buttons)
            {
                Button button =
                    root.Q<Button>(name);
                Assert.That(
                    button,
                    Is.Not.Null,
                    name);
                AssertInside(
                    button,
                    deck,
                    name);
            }
            Assert.That(
                root.Query<Toggle>().ToList(),
                Is.Empty,
                "Compact Focus controls must not introduce detached toggle rows.");
            Assert.That(
                deck.Q<DropdownField>("model-selector"),
                Is.Not.Null);
            Assert.That(
                deck.Q<DropdownField>("socket-selector"),
                Is.Not.Null);
            Assert.That(
                deck.Q<DropdownField>("content-selector"),
                Is.Not.Null);
            Assert.That(
                deck.Q<DropdownField>("pose-selector"),
                Is.Not.Null);
            Assert.That(root.Q<Label>("model-navigation-current"), Is.Null);
            Assert.That(root.Q<Label>("pose-name"), Is.Null);
            Assert.That(
                deck.Q<VisualElement>("tool-strip"),
                Is.Not.Null);
            Assert.That(
                root.Q<Label>("model-size"),
                Is.Not.Null);
            Assert.That(
                root.Q<Label>("model-vpu"),
                Is.Not.Null);
            Assert.That(
                root.Q<Label>("model-tris"),
                Is.Not.Null);
            Assert.That(
                root.Q<Label>("model-facing"),
                Is.Not.Null);
            Assert.That(
                root.Q<VisualElement>("reference-overlay"),
                Is.Not.Null);
            Assert.That(
                root.Q<VisualElement>("orientation-compass"),
                Is.Not.Null);
            Assert.That(
                root.Q<VisualElement>("ruler-labels"),
                Is.Not.Null);
            Assert.That(
                root.Q<VisualElement>(
                    "viewport-status")
                    .pickingMode,
                Is.EqualTo(PickingMode.Ignore));
            Assert.That(
                root.Query<Button>()
                    .ToList()
                    .Count,
                Is.EqualTo(
                    deck.Query<Button>()
                        .ToList()
                        .Count),
                "Every explicit button must live inside the bottom interaction deck.");
            Assert.That(
                root.Query<Toggle>().ToList().Count,
                Is.EqualTo(0));
        }

        [Test]
        public void ReviewerUsesSingleResponsiveInteractionTree()
        {
            VisualTreeAsset tree =
                AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
                    VoxelPreviewPaths.Ui);
            Assert.That(tree, Is.Not.Null);

            TemplateContainer root = tree.CloneTree();
            List<VisualElement> decks =
                root.Query<VisualElement>(
                        "bottom-interaction-deck")
                    .ToList();
            List<VisualElement> statuses =
                root.Query<VisualElement>(
                        "viewport-status")
                    .ToList();

            Assert.AreEqual(1, decks.Count);
            Assert.AreEqual(1, statuses.Count);
            AssertInside(
                root.Q<Button>("previous-model"),
                decks[0],
                "previous-model");
            Assert.IsFalse(
                IsInside(
                    statuses[0],
                    decks[0]),
                "Viewport status must remain outside the bottom interaction deck.");
            Assert.AreEqual(
                1,
                root.Query<VisualElement>(
                        "grid-controls")
                    .ToList()
                    .Count);
            Assert.AreEqual(
                1,
                root.Query<VisualElement>(
                        "focus-controls")
                    .ToList()
                    .Count);
            AssertInside(
                root.Q<Button>("focus"),
                decks[0],
                "focus");
            AssertInside(
                root.Q<Button>("grid"),
                decks[0],
                "grid");
            AssertInside(
                root.Q<DropdownField>("model-selector"),
                decks[0],
                "model-selector");
            AssertInside(
                root.Q<DropdownField>("socket-selector"),
                decks[0],
                "socket-selector");
            AssertInside(
                root.Q<DropdownField>("content-selector"),
                decks[0],
                "content-selector");
            AssertInside(
                root.Q<DropdownField>("pose-selector"),
                decks[0],
                "pose-selector");
            AssertInside(
                root.Q<Button>("previous-socket"),
                decks[0],
                "previous-socket");
            AssertInside(
                root.Q<Button>("next-socket"),
                decks[0],
                "next-socket");
            AssertInside(
                root.Q<Button>("previous-content"),
                decks[0],
                "previous-content");
            AssertInside(
                root.Q<Button>("next-content"),
                decks[0],
                "next-content");
            Assert.AreEqual(
                1,
                root.Query<VisualElement>("model-row")
                    .ToList().Count);
            Assert.AreEqual(
                1,
                root.Query<VisualElement>("socket-row")
                    .ToList().Count);
            Assert.AreEqual(
                1,
                root.Query<VisualElement>("content-row")
                    .ToList().Count);
            Assert.AreEqual(
                1,
                root.Query<VisualElement>("pose-row")
                    .ToList().Count);
            Assert.AreEqual(
                1,
                root.Query<VisualElement>("tool-strip")
                    .ToList().Count);
        }

        [Test]
        public void ReviewerSelectorsRetainLongAuthoritativeChoiceInventories()
        {
            VisualTreeAsset tree =
                AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
                    VoxelPreviewPaths.Ui);
            Assert.That(tree, Is.Not.Null);
            TemplateContainer root = tree.CloneTree();
            DropdownField socket =
                root.Q<DropdownField>("socket-selector");
            DropdownField content =
                root.Q<DropdownField>("content-selector");
            Assert.That(socket, Is.Not.Null);
            Assert.That(content, Is.Not.Null);

            var socketChoices = new List<string>(128);
            var contentChoices = new List<string>(192);
            for (int i = 0; i < 128; i++)
                socketChoices.Add(
                    "Socket.Namespace.VeryLongStructuralTarget." + i);
            for (int i = 0; i < 192; i++)
                contentChoices.Add(
                    "model.catalog.long-child-" + i + " · Anchor." + i);

            socket.choices = socketChoices;
            content.choices = contentChoices;
            socket.SetValueWithoutNotify(socketChoices[127]);
            content.SetValueWithoutNotify(contentChoices[191]);

            Assert.AreEqual(128, socket.choices.Count);
            Assert.AreEqual(192, content.choices.Count);
            Assert.AreEqual(socketChoices[127], socket.value);
            Assert.AreEqual(contentChoices[191], content.value);
            Assert.IsTrue(socket.ClassListContains("selector-field"));
            Assert.IsTrue(content.ClassListContains("selector-field"));
        }

        [Test]
        public void ReviewerUssConstrainsInteractionDeckWidth()
        {
            string uss = File.ReadAllText(
                "Assets/Preview/Runtime/UI/VoxelPreview.uss");

            StringAssert.Contains(
                ".bottom-interaction-deck",
                uss);
            StringAssert.Contains(
                "max-width: 820px;",
                uss);
            StringAssert.Contains(".selector-field", uss);
            StringAssert.Contains("height: 32px;", uss);
            StringAssert.Contains("white-space: nowrap;", uss);
            StringAssert.Contains("text-overflow: ellipsis;", uss);
        }

        [Test]
        public void ProjectThemeUsesTiny5DuoAsGlobalUiFont()
        {
            Font font = AssetDatabase.LoadAssetAtPath<Font>(
                VoxelPreviewPaths.Font);
            TextCoreFontAsset fontAsset =
                VoxelPreviewSceneAuthoring.EnsureGlobalFontAsset(font);
            ThemeStyleSheet theme =
                AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(
                    VoxelPreviewPaths.Theme);
            PanelSettings panel =
                AssetDatabase.LoadAssetAtPath<PanelSettings>(
                    VoxelPreviewPaths.PanelSettings);
            string themeSource = File.ReadAllText(
                VoxelPreviewPaths.Theme);
            string reviewerStyle = File.ReadAllText(
                "Assets/Preview/Runtime/UI/VoxelPreview.uss");

            Assert.That(font, Is.Not.Null,
                "Tiny5 Duo source font must be imported by Unity.");
            Assert.That(fontAsset, Is.Not.Null,
                "Tiny5 Duo must have a persistent TextCore FontAsset.");
            Assert.That(
                AssetDatabase.GetAssetPath(fontAsset.sourceFontFile),
                Is.EqualTo(VoxelPreviewPaths.Font));
            Assert.That(
                AssetDatabase.GetAssetPath(fontAsset),
                Is.EqualTo(VoxelPreviewPaths.FontAsset));
            Assert.That(fontAsset.material, Is.Not.Null,
                "Global TextCore font asset must own a render material.");
            Assert.That(
                fontAsset.material.shader.name,
                Is.EqualTo("Hidden/TextCore/Distance Field SSD"));
            Assert.That(fontAsset.material.mainTexture, Is.Not.Null);
            Assert.That(
                fontAsset.material.mainTexture.name,
                Is.EqualTo(fontAsset.atlasTexture.name));
            Assert.That(
                AssetDatabase.GetAssetPath(fontAsset.material.mainTexture),
                Is.EqualTo(
                    AssetDatabase.GetAssetPath(fontAsset.atlasTexture)));
            Assert.That(theme, Is.Not.Null,
                "Project runtime theme must be imported by Unity.");
            Assert.That(theme.importedWithErrors, Is.False,
                "Project runtime theme must import without errors.");
            Assert.That(panel, Is.Not.Null);
            Assert.That(panel.themeStyleSheet, Is.SameAs(theme),
                "Every reviewer UIDocument must inherit the project runtime theme through PanelSettings.");
            StringAssert.Contains(
                "@import url(\"unity-theme://default\");",
                themeSource);
            StringAssert.Contains(
                "-unity-font-definition: url(\"/" +
                VoxelPreviewPaths.FontAsset + "\");",
                themeSource);
            StringAssert.DoesNotContain(
                "Tiny5Duo-Regular",
                reviewerStyle,
                "Font ownership belongs to the project theme, not one screen stylesheet.");
        }

        [Test]
        public void ReviewerOpenCommandDoesNotBuildAndroid()
        {
            string source = File.ReadAllText(
                "Assets/Preview/Editor/VoxelPreviewCommand.cs");

            StringAssert.DoesNotContain(
                "CreateAndroidRequest",
                source);
            StringAssert.DoesNotContain(
                "GameBuildRunner.Build",
                source);
            StringAssert.DoesNotContain(
                "BuildPipeline.BuildPlayer",
                source);
        }

        [Test]
        public void ReviewerPanelSettingsUseScreenRelativeScaling()
        {
            PanelSettings panel =
                AssetDatabase.LoadAssetAtPath<PanelSettings>(
                    VoxelPreviewPaths.PanelSettings);

            Assert.That(panel, Is.Not.Null);
            Assert.AreEqual(
                PanelScaleMode.ScaleWithScreenSize,
                panel.scaleMode);
            Assert.AreEqual(
                new Vector2Int(600, 600),
                panel.referenceResolution);
            Assert.AreEqual(
                PanelScreenMatchMode.Expand,
                panel.screenMatchMode);
        }

        [Test]
        public void ReviewerSceneAuthoringRepairsPanelScalingDrift()
        {
            PanelSettings panel =
                AssetDatabase.LoadAssetAtPath<PanelSettings>(
                    VoxelPreviewPaths.PanelSettings);
            Assert.That(panel, Is.Not.Null);

            panel.scaleMode =
                PanelScaleMode.ConstantPhysicalSize;
            panel.referenceResolution =
                new Vector2Int(1200, 800);
            panel.screenMatchMode =
                PanelScreenMatchMode.MatchWidthOrHeight;
            EditorUtility.SetDirty(panel);
            AssetDatabase.SaveAssets();

            VoxelPreviewSceneAuthoring
                .EnsureShellScene();

            panel =
                AssetDatabase.LoadAssetAtPath<PanelSettings>(
                    VoxelPreviewPaths.PanelSettings);
            Assert.AreEqual(
                PanelScaleMode.ScaleWithScreenSize,
                panel.scaleMode);
            Assert.AreEqual(
                new Vector2Int(600, 600),
                panel.referenceResolution);
            Assert.AreEqual(
                PanelScreenMatchMode.Expand,
                panel.screenMatchMode);
        }

        [Test]
        public void ReviewerSceneBindsRuntimePanelSettingsAndVisualTree()
        {
            EditorSceneManager.OpenScene(
                VoxelPreviewPaths.Scene,
                OpenSceneMode.Single);
            UIDocument document =
                UnityEngine.Object.FindFirstObjectByType<UIDocument>();
            VoxelPreviewController controller =
                UnityEngine.Object.FindFirstObjectByType<
                    VoxelPreviewController>();

            Assert.That(document, Is.Not.Null);
            Assert.That(controller, Is.Not.Null);

            var serialized =
                new SerializedObject(controller);
            Assert.That(
                serialized
                    .FindProperty("_panelSettings")
                    ?.objectReferenceValue,
                Is.Not.Null,
                "Reviewer controller must serialize PanelSettings fallback for runtime UI binding.");
            Assert.That(
                serialized
                    .FindProperty("_visualTreeAsset")
                    ?.objectReferenceValue,
                Is.Not.Null,
                "Reviewer controller must serialize UXML fallback for runtime UI binding.");
        }

        [Test]
        public void CanonicalSceneContainsOneUnifiedPreviewInfrastructure()
        {
            EditorSceneManager.OpenScene(
                VoxelPreviewPaths.Scene,
                OpenSceneMode.Single);

            Assert.AreEqual(
                1,
                UnityEngine.Object
                    .FindObjectsByType<VoxelPreviewController>(
                        FindObjectsSortMode.None)
                    .Length);
            Assert.AreEqual(
                1,
                UnityEngine.Object
                    .FindObjectsByType<VoxelRenderWorld>(
                        FindObjectsSortMode.None)
                    .Length);
            Assert.AreEqual(
                1,
                UnityEngine.Object
                    .FindObjectsByType<OrbitCameraControl>(
                        FindObjectsSortMode.None)
                    .Length);
            Assert.AreEqual(
                1,
                UnityEngine.Object
                    .FindObjectsByType<UIDocument>(
                        FindObjectsSortMode.None)
                    .Length);
            Assert.AreEqual(
                1,
                UnityEngine.Object
                    .FindObjectsByType<VoxelPreviewGameStage>(
                        FindObjectsSortMode.None)
                    .Length);
            Assert.AreEqual(
                1,
                UnityEngine.Object
                    .FindObjectsByType<VoxelPreviewSpatialReference>(
                        FindObjectsSortMode.None)
                    .Length);

            Assert.That(
                AssetDatabase.LoadAssetAtPath<SceneAsset>(
                    "Assets/Preview/VoxelStorePreview.unity"),
                Is.Null,
                "The obsolete separate Grid scene must be retired.");
        }

        [Test]
        public void RuntimePreviewHasNoEditorPlanOrSceneViewDependency()
        {
            string[] runtimeFiles =
                Directory.GetFiles(
                    "Assets/Preview/Runtime",
                    "*.cs",
                    SearchOption.AllDirectories);
            Assert.That(runtimeFiles.Length, Is.GreaterThan(0));

            foreach (string file in runtimeFiles)
            {
                string source = File.ReadAllText(file);
                StringAssert.DoesNotContain(
                    "PreviewPlanClient",
                    source,
                    file);
                StringAssert.DoesNotContain(
                    "SceneView",
                    source,
                    file);
                StringAssert.DoesNotContain(
                    "using UnityEditor",
                    source,
                    file);
            }

            string adapter = File.ReadAllText(
                "Assets/Preview/Editor/VoxelPreviewEditorAdapter.cs");
            StringAssert.Contains(
                "VoxelRuntimeInspectionController.BeginPreview",
                adapter);
            StringAssert.Contains(
                "VoxelRuntimeInspectionInspector.Open",
                adapter);
            StringAssert.DoesNotContain(
                "PreviewPlanClient",
                adapter);
            StringAssert.DoesNotContain(
                "SceneView",
                adapter);
        }

        [Test]
        public void RefreshPreviewGridLaunchesUnifiedPreviewCommand()
        {
            string source = File.ReadAllText(
                "Assets/Preview/Editor/VoxelStorePreview.cs");

            StringAssert.Contains(
                "VoxelPreviewCommand.Open();",
                source);
            StringAssert.DoesNotContain(
                "PreviewGridPlayModeOrchestrator",
                source);
            StringAssert.DoesNotContain(
                "PreviewGridRuntimeBuilder",
                source);
        }

        [Test]
        public void GridScreenSelectionBuildsHeroCameraRayAndDelegates()
        {
            string source = File.ReadAllText(
                "Assets/Preview/Runtime/VoxelPreviewController.cs");

            StringAssert.Contains(
                ".ScreenPointToRay(",
                source);
            StringAssert.Contains(
                "return TrySelectGrid(ray, clickCount);",
                source);
            StringAssert.Contains(
                "_gridPresenter.TryPick(",
                source);
        }

        [Test]
        public void ReviewerSceneBindsSpatialReferenceAndShader()
        {
            EditorSceneManager.OpenScene(
                VoxelPreviewPaths.Scene,
                OpenSceneMode.Single);
            VoxelPreviewSpatialReference reference =
                UnityEngine.Object.FindFirstObjectByType<
                    VoxelPreviewSpatialReference>();

            Assert.That(reference, Is.Not.Null);
            var serialized =
                new SerializedObject(reference);
            SerializedProperty shader =
                serialized.FindProperty("_referenceShader");
            Assert.That(shader, Is.Not.Null);
            Assert.That(
                shader.objectReferenceValue,
                Is.Not.Null,
                "Reviewer spatial reference must serialize its runtime shader.");
            Assert.AreEqual(
                "VoxelStore/PreviewSpatialReference",
                ((Shader)shader.objectReferenceValue).name);
        }

        [Test]
        public void ReviewerSceneBindsGameStageAndHardShadowLight()
        {
            EditorSceneManager.OpenScene(
                VoxelPreviewPaths.Scene,
                OpenSceneMode.Single);
            VoxelPreviewGameStage stage =
                UnityEngine.Object.FindFirstObjectByType<
                    VoxelPreviewGameStage>();

            Assert.That(stage, Is.Not.Null);
            var serialized =
                new SerializedObject(stage);
            SerializedProperty shader =
                serialized.FindProperty(
                    "_groundShader");
            SerializedProperty light =
                serialized.FindProperty(
                    "_keyLight");
            Assert.That(
                shader?.objectReferenceValue,
                Is.Not.Null);
            Assert.AreEqual(
                "VoxelStore/PreviewGameStage",
                ((Shader)shader.objectReferenceValue)
                    .name);
            Assert.That(
                light?.objectReferenceValue,
                Is.Not.Null);
            var keyLight =
                (Light)light.objectReferenceValue;
            Assert.AreEqual(
                LightType.Directional,
                keyLight.type);
            Assert.AreEqual(
                LightShadows.Hard,
                keyLight.shadows);
            Assert.That(
                keyLight.intensity,
                Is.EqualTo(
                    VoxelPreviewGameStage
                        .KeyLightIntensity)
                    .Within(0.0001f));
        }

        [Test]
        public void ReviewerSceneContainsNoSerializedModelContent()
        {
            string scene = File.ReadAllText(
                VoxelPreviewPaths.Scene);
            StringAssert.Contains(
                "Voxel Preview",
                scene);
            StringAssert.Contains(
                "Voxel Preview Camera",
                scene);
            StringAssert.DoesNotContain(
                "VoxelPreviewCatalog.asset",
                scene);
            StringAssert.DoesNotContain(
                "__VoxelStorePreview/Baked",
                scene);
        }

        [Test]
        public void AndroidBuildUsesCanonicalHeroBuildRequest()
        {
            PlayerBuildRequest request =
                VoxelPreviewBuild.CreateAndroidRequest();

            Assert.AreEqual(BuildTarget.Android, request.Target);
            Assert.AreEqual(
                GameBuildMode.Development,
                request.Mode);
            Assert.AreEqual(
                GameApplicationProfile.Production,
                request.ApplicationProfile);
            Assert.AreEqual(
                PlayerReleaseStage.Working,
                request.ReleaseStage);
            Assert.AreEqual(
                PlayerStartupStrategy.Direct,
                request.StartupStrategy);
            Assert.AreEqual(
                PlayerArtifactKind.AndroidApk,
                request.ArtifactKind);
            Assert.AreEqual(
                "VoxelStorePreview",
                request.Overrides.ProductName);
            Assert.AreEqual(
                "com.herostudio.voxelstore.preview",
                request.Overrides.ApplicationId);
            CollectionAssert.AreEqual(
                new[] { VoxelPreviewPaths.Scene },
                GameBuildRunner.GetBuildScenes(
                    request.ApplicationProfile));
        }

        [Test]
        public void HeroBuildConsumerArchitectureAcceptsPreviewProject()
        {
            ConsumerArchitectureGraph graph =
                ConsumerArchitectureValidator.ValidateCanonical();

            Assert.AreEqual(
                "Assets/_Game",
                graph.GameRootAssetPath);
            CollectionAssert.AreEquivalent(
                new[]
                {
                    "VoxelStorePreview.Runtime.Neutral",
                    "VoxelStorePreview.Runtime.Unity"
                },
                graph.ProductionAssemblies
                    .Select(assembly => assembly.Name)
                    .ToArray());
        }

        [Test]
        public void AndroidBuildEntryDoesNotBypassHeroBuild()
        {
            string source = File.ReadAllText(
                "Assets/Preview/Editor/VoxelPreviewBuild.cs");
            StringAssert.Contains(
                "GameBuildRunner.Build",
                source);
            StringAssert.DoesNotContain(
                "BuildPipeline.BuildPlayer",
                source);
            StringAssert.DoesNotContain(
                "SaveFilePanel",
                source);
        }

        [Test]
        public void HybridClrIsDisabledForPreviewProject()
        {
            string settings = File.ReadAllText(
                "ProjectSettings/HybridCLRSettings.asset");
            StringAssert.Contains(
                "enable: 0",
                settings);
        }


        private static List<BakedPreviewUnit> BakedFromCatalog(
            PreviewPlanContract plan,
            VoxelPreviewCatalog catalog)
        {
            var models = catalog.Models.ToDictionary(
                x => x.Id,
                StringComparer.Ordinal);
            return plan.Units
                .Select(unit =>
                {
                    VoxelPreviewModel model =
                        models[unit.Id];
                    return new BakedPreviewUnit
                    {
                        Unit = unit,
                        Assembly = model.Assembly,
                        Animation = model.Animation
                    };
                })
                .ToList();
        }

        private static void AssertFinite(Bounds bounds)
        {
            Assert.IsTrue(float.IsFinite(bounds.center.x));
            Assert.IsTrue(float.IsFinite(bounds.center.y));
            Assert.IsTrue(float.IsFinite(bounds.center.z));
            Assert.IsTrue(float.IsFinite(bounds.size.x));
            Assert.IsTrue(float.IsFinite(bounds.size.y));
            Assert.IsTrue(float.IsFinite(bounds.size.z));
        }

        private static bool IsInside(
            VisualElement element,
            VisualElement ancestor)
        {
            VisualElement current = element;
            while (current != null &&
                   current != ancestor)
            {
                current = current.parent;
            }
            return current == ancestor;
        }

        private static void AssertInside(
            VisualElement element,
            VisualElement ancestor,
            string name)
        {
            VisualElement current = element;
            while (current != null &&
                   current != ancestor)
            {
                current = current.parent;
            }
            Assert.AreSame(
                ancestor,
                current,
                name +
                " must be inside the bottom interaction deck.");
        }

        private static void AssertMatrixEqual(
            Matrix4x4 expected,
            Matrix4x4 actual)
        {
            for (int row = 0; row < 4; row++)
            for (int column = 0; column < 4; column++)
            {
                Assert.That(
                    actual[row, column],
                    Is.EqualTo(
                        expected[row, column])
                        .Within(0.0001f));
            }
        }
    }
}
