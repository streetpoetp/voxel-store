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
                        Id = "model.skeleton-grunt-01",
                        Kind = "model",
                        UnitRef = "voxel-store/model/skeleton-grunt-01",
                        SourceBase =
                            "Assets/Models/Combat/Actors/Humanoids/SkeletonGrunt01/Source/SkeletonGrunt01",
                        Palette =
                            "Assets/Models/Combat/Actors/Humanoids/SkeletonGrunt01/Source/SkeletonGrunt01.palette.yaml",
                        GeneratedVox =
                            "Assets/Models/Combat/Actors/Humanoids/SkeletonGrunt01/Generated/SkeletonGrunt01.vox",
                        GeneratedAnimation =
                            "Assets/Models/Combat/Actors/Humanoids/SkeletonGrunt01/Generated/SkeletonGrunt01.animation.yaml",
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
                        Id = "model.axe-03",
                        Kind = "model",
                        UnitRef = "voxel-store/model/axe-03",
                        SourceBase =
                            "Assets/Models/Combat/Equipment/Items/Axe03/Source/Axe03",
                        Palette =
                            "Assets/Models/Combat/Equipment/Items/Axe03/Source/Axe03.palette.yaml",
                        GeneratedVox =
                            "Assets/Models/Combat/Equipment/Items/Axe03/Generated/Axe03.vox",
                        GeneratedAnimation =
                            "Assets/Models/Combat/Equipment/Items/Axe03/Generated/Axe03.animation.yaml",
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
                    x.Id == "model.skeleton-grunt-01");
            VoxelPreviewModel equipment =
                _catalog.Models.First(x =>
                    x.Id == "model.axe-03");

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
                    x.Id == "model.skeleton-grunt-01");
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
        public void ReviewerUxmlUsesUniversalSwipeRowsAndSeparateToolsBar()
        {
            VisualTreeAsset tree =
                AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
                    VoxelPreviewPaths.Ui);
            Assert.That(tree, Is.Not.Null);
            TemplateContainer root = tree.CloneTree();
            VisualElement deck =
                root.Q<VisualElement>("bottom-interaction-deck");
            VisualElement focusControls =
                root.Q<VisualElement>("focus-controls");
            VisualElement selectionRows =
                root.Q<VisualElement>("focus-selection-rows");
            VisualElement tools =
                root.Q<VisualElement>("tool-strip");
            Assert.That(deck, Is.Not.Null);
            Assert.That(focusControls, Is.Not.Null);
            Assert.That(selectionRows, Is.Not.Null);
            Assert.That(tools, Is.Not.Null);
            AssertInside(focusControls, deck, "focus-controls");
            AssertInside(selectionRows, focusControls, "focus-selection-rows");
            Assert.AreSame(
                focusControls,
                tools.parent,
                "The global tools bar must be a sibling of the selection-row stack.");

            string[] rows =
            {
                "model-row",
                "root-pose-row",
                "socket-row",
                "content-row",
                "child-pose-row"
            };
            foreach (string name in rows)
            {
                VisualElement row = root.Q<VisualElement>(name);
                Assert.That(row, Is.Not.Null, name);
                AssertInside(row, selectionRows, name);
                Assert.IsTrue(
                    row.ClassListContains("selection-row"),
                    name + " must use the shared selection-row geometry.");
            }

            string[] buttons =
            {
                "model-auto",
                "root-pose-auto",
                "socket-auto",
                "content-auto",
                "child-pose-auto",
                "projection",
                "reference",
                "fit",
                "grid",
                "focus"
            };
            foreach (string name in buttons)
            {
                Button button = root.Q<Button>(name);
                Assert.That(button, Is.Not.Null, name);
                AssertInside(button, deck, name);
            }

            string[] removedArrows =
            {
                "previous-model",
                "next-model",
                "previous-socket",
                "next-socket",
                "previous-content",
                "next-content",
                "previous-pose",
                "next-pose"
            };
            foreach (string name in removedArrows)
                Assert.That(root.Q<Button>(name), Is.Null, name);

            AssertInside(
                root.Q<VisualElement>("model-strip"),
                selectionRows,
                "model-strip");
            AssertInside(
                root.Q<VisualElement>("root-pose-strip"),
                selectionRows,
                "root-pose-strip");
            AssertInside(
                root.Q<VisualElement>("socket-strip"),
                selectionRows,
                "socket-strip");
            AssertInside(
                root.Q<VisualElement>("content-strip"),
                selectionRows,
                "content-strip");
            AssertInside(
                root.Q<VisualElement>("child-pose-strip"),
                selectionRows,
                "child-pose-strip");

            Assert.That(
                root.Query<DropdownField>().ToList(),
                Is.Empty,
                "Focus navigation must remain flat and table-based.");
            Assert.That(root.Q<Label>("model-navigation-position"), Is.Null);
            Assert.That(root.Q<VisualElement>("pose-row"), Is.Null);

            VisualElement beaconOverlay =
                root.Q<VisualElement>("socket-beacon-overlay");
            Assert.That(beaconOverlay, Is.Not.Null);
            Assert.That(
                beaconOverlay.pickingMode,
                Is.EqualTo(PickingMode.Ignore));

            VisualElement status =
                root.Q<VisualElement>("viewport-status");
            Assert.That(status, Is.Not.Null);
            Assert.That(status.pickingMode, Is.EqualTo(PickingMode.Ignore));
            Assert.That(root.Q<Label>("model-name"), Is.Not.Null);
            Assert.That(root.Q<Label>("model-size"), Is.Not.Null);
            Assert.That(root.Q<Label>("model-vpu"), Is.Not.Null);
            Assert.That(root.Q<Label>("model-tris"), Is.Not.Null);
            Assert.That(root.Q<Label>("mode-name"), Is.Null);
            Assert.That(root.Q<Label>("model-position"), Is.Null);
            Assert.That(root.Q<Label>("model-facing"), Is.Null);

            Assert.That(root.Query<Toggle>().ToList(), Is.Empty);
            Assert.That(
                root.Query<Button>().ToList().Count,
                Is.EqualTo(deck.Query<Button>().ToList().Count),
                "Every explicit button must live inside the bottom deck.");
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
            Assert.IsFalse(
                IsInside(statuses[0], decks[0]),
                "Viewport status must remain outside the bottom deck.");
            Assert.AreEqual(
                1,
                root.Query<VisualElement>("grid-controls")
                    .ToList().Count);
            Assert.AreEqual(
                1,
                root.Query<VisualElement>("focus-controls")
                    .ToList().Count);
            Assert.AreEqual(
                1,
                root.Query<VisualElement>("focus-selection-rows")
                    .ToList().Count);
            Assert.AreEqual(
                1,
                root.Query<VisualElement>("model-row")
                    .ToList().Count);
            Assert.AreEqual(
                1,
                root.Query<VisualElement>("root-pose-row")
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
                root.Query<VisualElement>("child-pose-row")
                    .ToList().Count);
            Assert.AreEqual(
                1,
                root.Query<VisualElement>("tool-strip")
                    .ToList().Count);
            Assert.AreSame(
                root.Q<VisualElement>("focus-controls"),
                root.Q<VisualElement>("tool-strip").parent);
        }

        [Test]
        public void ReviewerChoiceTablesUseVisualAndTextPresentations()
        {
            VisualTreeAsset tree =
                AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(
                    VoxelPreviewPaths.Ui);
            Assert.That(tree, Is.Not.Null);
            TemplateContainer root = tree.CloneTree();

            VisualElement model =
                root.Q<VisualElement>("model-strip");
            VisualElement rootPose =
                root.Q<VisualElement>("root-pose-strip");
            VisualElement socket =
                root.Q<VisualElement>("socket-strip");
            VisualElement content =
                root.Q<VisualElement>("content-strip");
            VisualElement childPose =
                root.Q<VisualElement>("child-pose-strip");

            Assert.That(model, Is.Not.Null);
            Assert.That(rootPose, Is.Not.Null);
            Assert.That(socket, Is.Not.Null);
            Assert.That(content, Is.Not.Null);
            Assert.That(childPose, Is.Not.Null);
            Assert.AreEqual("M", root.Q<Label>("model-key").text);
            Assert.AreEqual("P", root.Q<Label>("root-pose-key").text);
            Assert.AreEqual("S", root.Q<Label>("socket-key").text);
            Assert.AreEqual("C", root.Q<Label>("content-key").text);
            Assert.AreEqual("CP", root.Q<Label>("child-pose-key").text);
            Assert.IsTrue(
                model.ClassListContains("visual-choice-strip"));
            Assert.IsTrue(
                content.ClassListContains("visual-choice-strip"));
            Assert.IsTrue(
                rootPose.ClassListContains("text-choice-strip"));
            Assert.IsTrue(
                socket.ClassListContains("text-choice-strip"));
            Assert.IsTrue(
                childPose.ClassListContains("text-choice-strip"));
            Assert.That(root.Query<DropdownField>().ToList(), Is.Empty);

            foreach (string name in new[]
                     {
                         "model-auto",
                         "root-pose-auto",
                         "socket-auto",
                         "content-auto",
                         "child-pose-auto"
                     })
            {
                string text = root.Q<Button>(name).text;
                Assert.That(
                    text == "A" || text == "M",
                    Is.True,
                    name + " must reserve fixed A/M width.");
            }
        }

        [Test]
        public void ReviewerUssDefinesUniversalRowsEqualToolsAndStableBeacons()
        {
            string uss = File.ReadAllText(
                "Assets/Preview/Runtime/UI/VoxelPreview.uss");

            StringAssert.Contains(
                ".bottom-interaction-deck",
                uss);
            StringAssert.Contains(
                "max-width: 820px;",
                uss);
            StringAssert.Contains(".focus-selection-rows", uss);
            StringAssert.Contains(".selection-row", uss);
            StringAssert.Contains(".reviewer-tools-bar > .compact-tool-button", uss);
            StringAssert.Contains("flex-basis: 0;", uss);
            StringAssert.Contains("width: 0;", uss);
            StringAssert.Contains("min-width: 0;", uss);
            StringAssert.Contains("height: 70px;", uss);
            StringAssert.Contains("height: 20px;", uss);
            StringAssert.Contains(".choice-cell-visual.has-secondary > .choice-thumbnail", uss);
            StringAssert.Contains("height: 16px;", uss);
            StringAssert.Contains("overflow: visible;", uss);
            StringAssert.Contains(".choice-scroll-shell", uss);
            StringAssert.Contains(".choice-native-scroller", uss);
            StringAssert.Contains(".choice-native-scroller .unity-base-slider__tracker", uss);
            StringAssert.Contains(".choice-native-scroller .unity-base-slider__dragger", uss);
            StringAssert.Contains("height: 10px;", uss);
            StringAssert.Contains("height: 8px;", uss);
            StringAssert.Contains("height: 4px;", uss);
            StringAssert.Contains(".choice-layout-sizer", uss);
            StringAssert.Contains(".choice-viewport-host", uss);
            StringAssert.Contains("background-color: rgb(92, 112, 132);", uss);
            StringAssert.DoesNotContain("#model-row", uss);
            StringAssert.DoesNotContain(".focus-lanes", uss);
            StringAssert.DoesNotContain(".subject-lane", uss);
            StringAssert.DoesNotContain(".attachment-lane", uss);
            StringAssert.Contains(".visual-choice-strip", uss);
            StringAssert.Contains(".text-choice-strip", uss);
            StringAssert.Contains(".choice-cell-visual", uss);
            StringAssert.Contains(".choice-thumbnail", uss);
            StringAssert.Contains(".choice-cell.selected", uss);
            StringAssert.Contains(".socket-beacon-overlay", uss);
            StringAssert.Contains(".socket-beacon.selected", uss);
            StringAssert.Contains(".socket-edge-locator", uss);
            StringAssert.Contains(".status-model", uss);
            StringAssert.Contains("flex-direction: column;", uss);
            StringAssert.Contains(
                "background-color: rgba(0, 0, 0, 0);",
                uss);
            StringAssert.Contains("margin-top: -2px;", uss);
            StringAssert.Contains("padding-left: 24px;", uss);
            StringAssert.Contains("font-size: 16px;", uss);
            StringAssert.Contains("margin-right: 4px;", uss);
            StringAssert.DoesNotContain("min-height: 60px;", uss);
            StringAssert.DoesNotContain("max-height: 60px;", uss);
            StringAssert.DoesNotContain("height: 108px;", uss);
            StringAssert.DoesNotContain("height: 106px;", uss);
            StringAssert.DoesNotContain("height: 34px;", uss);
            StringAssert.Contains("width: 100%;", uss);
            StringAssert.DoesNotContain("width: 320px;", uss);
            StringAssert.Contains("white-space: nowrap;", uss);
            StringAssert.Contains("text-overflow: ellipsis;", uss);
            StringAssert.DoesNotContain(".selector-field", uss);

            string choiceStrip = File.ReadAllText(
                "Assets/Preview/Runtime/VoxelPreviewChoiceStrip.cs");
            StringAssert.Contains(
                "new Scroller(",
                choiceStrip);
            StringAssert.Contains("choice-native-scroller", choiceStrip);
            StringAssert.Contains("choice-layout-sizer", choiceStrip);
            StringAssert.Contains("choice-viewport-host", choiceStrip);
            StringAssert.Contains("_layoutSizer.style.height = _cellHeight;", choiceStrip);
            StringAssert.Contains("float viewportHeight = _cellHeight + 2f;", choiceStrip);
            StringAssert.Contains("_viewportHost.style.height = viewportHeight;", choiceStrip);
            StringAssert.Contains("Button.style.height = height;", choiceStrip);
            StringAssert.Contains("Button.style.top = 0f;", choiceStrip);
            StringAssert.Contains("ScrollerVisibility.Hidden", choiceStrip);
            StringAssert.Contains("_nativeScroller.Adjust", choiceStrip);
            StringAssert.DoesNotContain("DragOffset(", choiceStrip);
            StringAssert.DoesNotContain("OnScrollPointerMove", choiceStrip);

            string controller = File.ReadAllText(
                "Assets/Preview/Runtime/VoxelPreviewController.cs");
            StringAssert.Contains("\"size=\" +", controller);
            StringAssert.Contains("\"vpu=\" +", controller);
            StringAssert.Contains("\"tris=\" +", controller);
            StringAssert.Contains("\"models=\" + _catalog.Count + \",\"", controller);
            StringAssert.Contains("\"mode=grid\"", controller);
            StringAssert.Contains(
                "revealSelection: false",
                controller);
            StringAssert.Contains(
                "ShouldRevealChoice(",
                controller);
            StringAssert.Contains(
                "VoxelPreviewAdvanceResult.ContentChanged",
                controller);
            StringAssert.Contains(
                "_contentRow.style.display = focusRowDisplay;",
                controller);
            StringAssert.Contains(
                "_childPoseRow.style.display = focusRowDisplay;",
                controller);
            StringAssert.Contains(
                "_contentRow.SetEnabled(hasContentRow);",
                controller);
            StringAssert.Contains(
                "_childPoseRow.SetEnabled(hasChildPoseRow);",
                controller);
            StringAssert.Contains(
                "LoadCurrentModel(autoFit: true);",
                controller);
            StringAssert.Contains(
                "LoadCurrentModel(autoFit: _fitLocked);",
                controller);
            StringAssert.DoesNotContain(
                "NavigationResultRequestsAutoFit",
                controller);
            StringAssert.DoesNotContain("FitStatusLabel(", controller);
            StringAssert.DoesNotContain("FitStatusLabelsIfNeeded", controller);
            StringAssert.DoesNotContain(
                "_viewportStatus.style.width =",
                controller);
            StringAssert.DoesNotContain(
                "Mathf.Min(320f",
                controller);
            StringAssert.Contains(
                "_fitButton.clicked += ToggleFitLocked;",
                controller);
            StringAssert.Contains(
                "SetCompactButtonActive(_fitButton, _fitLocked);",
                controller);
            StringAssert.Contains(
                "ComputeReviewViewport(",
                controller);
            StringAssert.Contains(
                "NormalizeReviewViewport(",
                controller);
            StringAssert.Contains(
                "RefreshFocusPresentation(autoFit: _fitLocked);",
                controller);
            StringAssert.Contains(
                "ScheduleFitAfterLayout(requireFitLock: true);",
                controller);
            StringAssert.Contains(
                "evt.pressedButtons != 0",
                controller);
            StringAssert.DoesNotContain(
                "ComputeSocketBeaconViewport(",
                controller);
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
