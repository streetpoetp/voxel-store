using System;
using Hero.Voxel.Actor.Runtime.Unity;
using Hero.Voxel.Runtime.Animation;
using Hero.Voxel.Runtime.Assets;
using Hero.Voxel.Render.Runtime.Unity;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace VoxelStore.Preview.Runtime.Tests
{
    public sealed class VoxelPreviewTests
    {
        private Mesh _mesh;
        private VoxelAssemblyAsset _assembly;
        private VoxelAnimationAsset _animation;
        private VoxelPreviewCatalog _catalog;

        [SetUp]
        public void SetUp()
        {
            _mesh = new Mesh
            {
                name = "reviewer-test"
            };
            _assembly = VoxelAssemblyAsset.Create(
                "reviewer-test",
                16,
                new[]
                {
                    new VoxelAssemblyPart(
                        "Body",
                        _mesh,
                        -1,
                        Vector3.zero,
                        Quaternion.identity,
                        Vector3.one)
                },
                new[]
                {
                    new VoxelAssemblySocket(
                        "Equip.Hand.Right.0",
                        0,
                        Vector3.zero,
                        Quaternion.identity),
                    new VoxelAssemblySocket(
                        "Mount",
                        0,
                        Vector3.zero,
                        Quaternion.identity),
                    new VoxelAssemblySocket(
                        "Socket.A.0",
                        0,
                        Vector3.left,
                        Quaternion.identity),
                    new VoxelAssemblySocket(
                        "Socket.B.0",
                        0,
                        Vector3.right,
                        Quaternion.identity)
                });
            _animation = VoxelAnimationAsset.Create(
                _assembly,
                new[]
                {
                    new VoxelAnimationClip(
                        "Idle",
                        1f,
                        true,
                        StaticTracks()),
                    new VoxelAnimationClip(
                        "Attack",
                        0.5f,
                        false,
                        StaticTracks())
                });
            _catalog =
                ScriptableObject.CreateInstance<
                    VoxelPreviewCatalog>();
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_catalog);
            UnityEngine.Object.DestroyImmediate(_animation);
            UnityEngine.Object.DestroyImmediate(_assembly);
            UnityEngine.Object.DestroyImmediate(_mesh);
        }

        [Test]
        public void Catalog_ValidatesExactBakedPosesAndLoopFlags()
        {
            _catalog.Configure(
                "plan-1",
                new[]
                {
                    ValidModel("avatar.a")
                });

            Assert.DoesNotThrow(_catalog.Validate);
        }

        [Test]
        public void Catalog_ValidatesStaticGeneralModelWithoutAnimationOrPoses()
        {
            var model = new VoxelPreviewModel
            {
                Id = "model.town-hall-01",
                Kind = VoxelPreviewModelKind.Model,
                PoseAuthored = false,
                Assembly = _assembly,
                Animation = null,
                Poses = Array.Empty<VoxelPreviewPose>()
            };
            _catalog.Configure("plan-static", new[] { model });

            Assert.DoesNotThrow(_catalog.Validate);
        }

        [Test]
        public void Catalog_TreatsDeserializedNullRootSocketsAsAbsent()
        {
            var model = new VoxelPreviewModel
            {
                Id = "model.town-hall-01",
                Kind = VoxelPreviewModelKind.Model,
                PoseAuthored = false,
                Assembly = _assembly,
                Animation = null,
                Poses = Array.Empty<VoxelPreviewPose>(),
                RootSockets = null
            };
            _catalog.Configure(
                "plan-null-root-sockets",
                new[] { model });

            Assert.DoesNotThrow(_catalog.Validate);
        }

        [Test]
        public void Catalog_RejectsPartiallyPopulatedRootSocket()
        {
            var model = new VoxelPreviewModel
            {
                Id = "model.town-hall-01",
                Kind = VoxelPreviewModelKind.Model,
                PoseAuthored = false,
                Assembly = _assembly,
                Animation = null,
                Poses = Array.Empty<VoxelPreviewPose>(),
                RootSockets = new[]
                {
                    new VoxelPreviewRootSocket
                    {
                        Frame = "Socket.A",
                        Capability = "Hand",
                        Side = string.Empty,
                        Choices = Array.Empty<VoxelPreviewSocketChoice>()
                    }
                }
            };
            _catalog.Configure(
                "plan-malformed-root-socket",
                new[] { model });

            Assert.Throws<InvalidOperationException>(
                _catalog.Validate);
        }

        [Test]
        public void Catalog_ValidatesOwnedPartReferencesAgainstRootAndChildAssemblies()
        {
            Mesh rootMesh = new Mesh { name = "reference-root" };
            Mesh childMesh = new Mesh { name = "reference-child" };
            VoxelAssemblyAsset rootAssembly = null;
            VoxelAnimationAsset rootAnimation = null;
            VoxelAssemblyAsset childAssembly = null;
            VoxelAnimationAsset childAnimation = null;
            try
            {
                rootAssembly = CreateReferenceRootAssembly(rootMesh, includeLeftHand: false);
                childAssembly = CreateReferenceChildAssembly(childMesh, includeSecondaryGrip: false);
                rootAnimation = VoxelAnimationAsset.Create(
                    rootAssembly,
                    new[] { new VoxelAnimationClip("Idle", 1f, true, StaticTracks()) });
                childAnimation = VoxelAnimationAsset.Create(
                    childAssembly,
                    new[] { new VoxelAnimationClip("Idle", 1f, true, StaticTracks()) });
                var choice = Choice("model.reference-child", "Mount");
                choice.PartReferences = new[]
                {
                    PartReference(
                        "Hand.Right",
                        "Hand.Right.Anchor",
                        "Grip.Primary")
                };
                var rootModel = new VoxelPreviewModel
                {
                    Id = "model.reference-root",
                    Kind = VoxelPreviewModelKind.Model,
                    Assembly = rootAssembly,
                    Animation = rootAnimation,
                    Poses = SingleIdlePose(),
                    RootSockets = new[]
                    {
                        RootSocket(
                            "Equip.Hand.Right.0",
                            "Hand",
                            "Right",
                            choice)
                    }
                };
                var childModel = new VoxelPreviewModel
                {
                    Id = "model.reference-child",
                    Kind = VoxelPreviewModelKind.Model,
                    Assembly = childAssembly,
                    Animation = childAnimation,
                    Poses = SingleIdlePose()
                };
                _catalog.Configure(
                    "plan-owned-part-reference",
                    new[] { rootModel, childModel });

                Assert.DoesNotThrow(_catalog.Validate);

                choice.PartReferences[0].TargetSocketFrame = "Grip.Missing";
                Assert.Throws<InvalidOperationException>(_catalog.Validate);
                choice.PartReferences[0].TargetSocketFrame = "Grip.Primary";
                choice.PartReferences[0].RootPartAnchorFrame = string.Empty;
                Assert.Throws<InvalidOperationException>(_catalog.Validate);
            }
            finally
            {
                DestroyImmediate(childAnimation);
                DestroyImmediate(rootAnimation);
                DestroyImmediate(childAssembly);
                DestroyImmediate(rootAssembly);
                DestroyImmediate(childMesh);
                DestroyImmediate(rootMesh);
            }
        }

        [Test]
        public void Focus_OwnedPartReferencesFollowChoiceLifecycleWithoutMirroredState()
        {
            Mesh rootMesh = new Mesh { name = "reference-focus-root" };
            Mesh childMesh = new Mesh { name = "reference-focus-child" };
            VoxelAssemblyAsset rootAssembly = null;
            VoxelAnimationAsset rootAnimation = null;
            VoxelAssemblyAsset childAssembly = null;
            VoxelAnimationAsset childAnimation = null;
            GameObject root = null;
            VoxelPreviewCatalog catalog = null;
            try
            {
                rootAssembly = CreateReferenceRootAssembly(rootMesh, includeLeftHand: true);
                childAssembly = CreateReferenceChildAssembly(childMesh, includeSecondaryGrip: true);
                rootAnimation = VoxelAnimationAsset.Create(
                    rootAssembly,
                    new[] { new VoxelAnimationClip("Idle", 1f, true, StaticTracks()) });
                childAnimation = VoxelAnimationAsset.Create(
                    childAssembly,
                    new[] { new VoxelAnimationClip("Idle", 1f, true, StaticTracks()) });
                VoxelPreviewSocketChoice first = Choice("model.reference-child-a", "Mount");
                first.PartReferences = new[]
                {
                    PartReference("Hand.Right", "Hand.Right.Anchor", "Grip.Primary"),
                    PartReference("Hand.Left", "Hand.Left.Anchor", "Grip.Secondary")
                };
                VoxelPreviewSocketChoice second = Choice("model.reference-child-b", "Mount");
                second.PartReferences = new[]
                {
                    PartReference("Hand.Right", "Hand.Right.Anchor", "Grip.Primary"),
                    PartReference("Hand.Left", "Hand.Left.Anchor", "Grip.Secondary")
                };
                var rootModel = new VoxelPreviewModel
                {
                    Id = "model.reference-focus-root",
                    Kind = VoxelPreviewModelKind.Model,
                    Assembly = rootAssembly,
                    Animation = rootAnimation,
                    Poses = SingleIdlePose(),
                    RootSockets = new[]
                    {
                        RootSocket(
                            "Equip.Hand.Right.0",
                            "Hand",
                            "Right",
                            first,
                            second)
                    }
                };
                var childA = new VoxelPreviewModel
                {
                    Id = "model.reference-child-a",
                    Kind = VoxelPreviewModelKind.Model,
                    Assembly = childAssembly,
                    Animation = childAnimation,
                    Poses = SingleIdlePose()
                };
                var childB = new VoxelPreviewModel
                {
                    Id = "model.reference-child-b",
                    Kind = VoxelPreviewModelKind.Model,
                    Assembly = childAssembly,
                    Animation = childAnimation,
                    Poses = SingleIdlePose()
                };
                catalog = ScriptableObject.CreateInstance<VoxelPreviewCatalog>();
                catalog.Configure(
                    "plan-owned-part-focus",
                    new[] { rootModel, childA, childB });
                catalog.Validate();

                root = new GameObject("reviewer-owned-part-reference");
                VoxelRenderWorld world = root.AddComponent<VoxelRenderWorld>();
                using var presenter = new VoxelPreviewFocusPresenter(world);
                presenter.Load(rootModel, catalog);
                Assert.AreEqual(0, presenter.RootPartReferenceCount);

                presenter.SetContent(0, first);
                Assert.AreEqual(1, presenter.BindingCount);
                Assert.AreEqual(2, presenter.RootPartReferenceCount);

                presenter.SetContent(0, second);
                Assert.AreEqual(1, presenter.BindingCount);
                Assert.AreEqual(2, presenter.RootPartReferenceCount);
                Assert.AreSame(childB, presenter.GetSocketModel(0));

                presenter.SetContent(0, null);
                Assert.AreEqual(0, presenter.BindingCount);
                Assert.AreEqual(0, presenter.RootPartReferenceCount);
            }
            finally
            {
                if (root != null)
                    DestroyImmediate(root);
                if (catalog != null)
                    DestroyImmediate(catalog);
                DestroyImmediate(childAnimation);
                DestroyImmediate(rootAnimation);
                DestroyImmediate(childAssembly);
                DestroyImmediate(rootAssembly);
                DestroyImmediate(childMesh);
                DestroyImmediate(rootMesh);
            }
        }

        [Test]
        public void CompositeOwnedPartReference_FollowsReleasedChildSocketAndRestoresOnDetach()
        {
            Mesh rootMesh = new Mesh { name = "owned-part-release-root" };
            Mesh childMesh = new Mesh { name = "owned-part-release-child" };
            VoxelAssemblyAsset rootAssembly = null;
            VoxelAssemblyAsset childAssembly = null;
            VoxelAnimationAsset childAnimation = null;
            GameObject worldRoot = null;
            try
            {
                rootAssembly = CreateReferenceRootAssembly(
                    rootMesh,
                    includeLeftHand: false);
                childAssembly = CreateReferenceChildAssembly(
                    childMesh,
                    includeSecondaryGrip: false);
                childAnimation = VoxelAnimationAsset.Create(
                    childAssembly,
                    new[] { ReferenceInfluenceClip("Release.Return") });

                worldRoot = new GameObject("owned-part-release-world");
                VoxelRenderWorld world =
                    worldRoot.AddComponent<VoxelRenderWorld>();
                world.Initialize();
                using VoxelRenderInstance root = world.Spawn(rootAssembly);
                using VoxelRenderInstance child =
                    world.Spawn(childAssembly, childAnimation);
                using var composite = new VoxelCompositeInstance(root);
                VoxelCompositeBindingId binding = composite.Attach(
                    child,
                    "Equip.Hand.Right.0",
                    "Mount");
                VoxelModelAnimationTrack childTrack =
                    composite.GetAttachmentTrack(binding);
                childTrack.Select(new[] { "Release.Return" });
                composite.SetRootPartReference(
                    "Hand.Right",
                    "Hand.Right.Anchor",
                    binding,
                    "Grip.Primary");

                int handPart = root.RequirePart("Hand.Right");
                int gripSocket = child.RequireSocket("Grip.Primary");
                Vector3[] handPositions = new Vector3[3];
                float[] phases = { 0f, 0.5f, 1f };
                float[] expectedInfluence = { 1f, 0f, 1f };
                for (int i = 0; i < phases.Length; i++)
                {
                    childTrack.SampleNormalized(phases[i]);
                    composite.Refresh();
                    Assert.That(
                        childTrack.ReferenceInfluence,
                        Is.EqualTo(expectedInfluence[i]).Within(0.0001f));
                    Vector3 hand = root.GetPartWorldMatrix(handPart)
                        .MultiplyPoint3x4(Vector3.zero);
                    Vector3 grip = child.GetSocketWorldMatrix(gripSocket)
                        .MultiplyPoint3x4(Vector3.zero);
                    AssertVectorNear(grip, hand);
                    handPositions[i] = hand;
                }

                Assert.That(
                    Vector3.Distance(handPositions[0], handPositions[1]),
                    Is.GreaterThan(0.1f));
                Assert.That(
                    Vector3.Distance(handPositions[1], handPositions[2]),
                    Is.GreaterThan(0.1f));
                Assert.That(composite.RootPartReferenceCount, Is.EqualTo(1));

                Assert.That(composite.Remove(binding), Is.True);
                composite.Refresh();
                Assert.That(composite.RootPartReferenceCount, Is.Zero);
                AssertVectorNear(
                    Vector3.right,
                    root.GetPartWorldMatrix(handPart)
                        .MultiplyPoint3x4(Vector3.zero));
            }
            finally
            {
                if (worldRoot != null)
                    DestroyImmediate(worldRoot);
                DestroyImmediate(childAnimation);
                DestroyImmediate(childAssembly);
                DestroyImmediate(rootAssembly);
                DestroyImmediate(childMesh);
                DestroyImmediate(rootMesh);
            }
        }

        [Test]
        public void StaticGeneralModel_GridAndFocusRenderWithoutTrack()
        {
            _mesh.vertices = new[]
            {
                Vector3.zero,
                Vector3.right,
                Vector3.up
            };
            _mesh.triangles = new[] { 0, 1, 2 };
            _mesh.RecalculateBounds();
            var model = new VoxelPreviewModel
            {
                Id = "model.town-hall-01",
                Kind = VoxelPreviewModelKind.Model,
                PoseAuthored = false,
                Assembly = _assembly,
                Animation = null,
                Poses = Array.Empty<VoxelPreviewPose>()
            };
            _catalog.Configure("plan-static", new[] { model });
            _catalog.Validate();

            var root = new GameObject("static-general-preview-test");
            try
            {
                VoxelRenderWorld world = root.AddComponent<VoxelRenderWorld>();
                using (var grid = new VoxelPreviewGridPresenter(world, _catalog))
                {
                    grid.Load();
                    Assert.AreEqual(1, grid.RenderInstanceCount);
                    Assert.AreEqual(0, grid.Tracks.Count);
                    Assert.AreEqual(1, world.InstanceCount);
                    Assert.That(
                        grid.CombinedBounds.size.sqrMagnitude,
                        Is.GreaterThan(0f));
                    Assert.IsTrue(float.IsFinite(grid.CombinedBounds.center.x));
                    Assert.IsTrue(float.IsFinite(grid.CombinedBounds.center.y));
                    Assert.IsTrue(float.IsFinite(grid.CombinedBounds.center.z));
                }

                using var focus = new VoxelPreviewFocusPresenter(world);
                focus.Load(model, _catalog);
                Assert.IsTrue(focus.HasSubject);
                Assert.IsNull(focus.ActiveTrack);
                Assert.AreEqual(1, focus.RenderInstanceCount);
                Assert.DoesNotThrow(() => focus.Advance(1f));
                Bounds envelope = focus.ComputeMotionEnvelope();
                Assert.IsTrue(float.IsFinite(envelope.center.x));
                Assert.IsTrue(float.IsFinite(envelope.center.y));
                Assert.IsTrue(float.IsFinite(envelope.center.z));
                Assert.IsTrue(float.IsFinite(envelope.size.x));
                Assert.IsTrue(float.IsFinite(envelope.size.y));
                Assert.IsTrue(float.IsFinite(envelope.size.z));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void Catalog_RejectsMissingBakedReferences()
        {
            VoxelPreviewModel model =
                ValidModel("avatar.a");
            model.Assembly = null;
            _catalog.Configure(
                "plan-1",
                new[] { model });

            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(
                    _catalog.Validate);
            StringAssert.Contains(
                "requires baked assembly and animation",
                exception.Message);
        }

        [Test]
        public void Catalog_RejectsDuplicateModelIdentity()
        {
            _catalog.Configure(
                "plan-1",
                new[]
                {
                    ValidModel("avatar.a"),
                    ValidModel("avatar.a")
                });

            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(
                    _catalog.Validate);
            StringAssert.Contains(
                "unique",
                exception.Message);
        }

        [Test]
        public void Catalog_RejectsPlannedLoopMismatch()
        {
            VoxelPreviewModel model =
                ValidModel("avatar.a");
            model.Poses[0].Loop = false;
            _catalog.Configure(
                "plan-1",
                new[] { model });

            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(
                    _catalog.Validate);
            StringAssert.Contains(
                "loop flag differs",
                exception.Message);
        }

        [Test]
        public void Catalog_ValidatesFocusedTriangleCount()
        {
            VoxelPreviewModel model = ValidModel("avatar.a");
            model.BakedTriangleCount = 1234;
            _catalog.Configure("plan-triangles", new[] { model });

            Assert.DoesNotThrow(_catalog.Validate);
            Assert.AreEqual(1234, model.BakedTriangleCount);
        }

        [Test]
        public void Catalog_RejectsNegativeFocusedTriangleCount()
        {
            VoxelPreviewModel model = ValidModel("avatar.a");
            model.BakedTriangleCount = -1;
            _catalog.Configure("plan-triangles", new[] { model });

            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(_catalog.Validate);
            StringAssert.Contains("triangle count", exception.Message);
        }

        [Test]
        public void Catalog_ValidatesGenericRootSocketsAndRepeatedChildModels()
        {
            VoxelPreviewModel root = ValidModel("model.root");
            VoxelPreviewModel child = ValidModel("model.child");
            root.RootSockets = new[]
            {
                RootSocket(
                    "Socket.Left.0",
                    "Prop",
                    "Left",
                    Choice("model.child", "Mount.Left"),
                    Choice("model.child", "Mount.Shared")),
                RootSocket(
                    "Socket.Right.0",
                    "Prop",
                    "Right",
                    Choice("model.child", "Mount.Shared"))
            };
            _catalog.Configure("plan-root-sockets", new[] { root, child });

            Assert.DoesNotThrow(_catalog.Validate);
            Assert.AreEqual(2, root.RootSockets.Length);
            Assert.AreEqual(2, root.RootSockets[0].Choices.Length);
            Assert.AreEqual(
                "model.child",
                root.RootSockets[1].Choices[0].ChildModelId);
        }

        [Test]
        public void Catalog_AllowsRootSocketWithNoCompatibleContent()
        {
            VoxelPreviewModel root = ValidModel("model.root");
            root.RootSockets = new[]
            {
                RootSocket("Socket.Empty.0", "Decoration", "Any")
            };
            _catalog.Configure("plan-empty-socket", new[] { root });

            Assert.DoesNotThrow(_catalog.Validate);
        }

        [Test]
        public void Catalog_RejectsDuplicateSocketContentPair()
        {
            VoxelPreviewModel root = ValidModel("model.root");
            VoxelPreviewModel child = ValidModel("model.child");
            root.RootSockets = new[]
            {
                RootSocket(
                    "Socket.0",
                    "Prop",
                    "Any",
                    Choice("model.child", "Mount"),
                    Choice("model.child", "Mount"))
            };
            _catalog.Configure("plan-duplicate-choice", new[] { root, child });

            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(_catalog.Validate);
            StringAssert.Contains("content choices must be unique", exception.Message);
        }

        [Test]
        public void Catalog_RejectsUnknownSocketContentModel()
        {
            VoxelPreviewModel root = ValidModel("model.root");
            root.RootSockets = new[]
            {
                RootSocket(
                    "Socket.0",
                    "Prop",
                    "Any",
                    Choice("model.missing", "Mount"))
            };
            _catalog.Configure("plan-missing-choice", new[] { root });

            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(_catalog.Validate);
            StringAssert.Contains("content choice is invalid", exception.Message);
        }

        [Test]
        public void GridPresenter_MapsOneRootInstancePerCatalogModel()
        {
            VoxelPreviewModel avatar =
                ValidModel("avatar.a");
            VoxelPreviewModel equipment =
                ValidModel("equipment.b");
            equipment.Kind =
                VoxelPreviewModelKind.Equipment;

            _catalog.Configure(
                "plan-grid",
                new[] { avatar, equipment });
            Assert.DoesNotThrow(_catalog.Validate);

            var root =
                new GameObject("grid-presenter-test");
            try
            {
                VoxelRenderWorld world =
                    root.AddComponent<VoxelRenderWorld>();
                using var presenter =
                    new VoxelPreviewGridPresenter(
                        world,
                        _catalog);
                presenter.Load();

                CollectionAssert.AreEqual(
                    new[]
                    {
                        "avatar.a",
                        "equipment.b"
                    },
                    presenter.EntryIds);
                Assert.AreEqual(2, presenter.RenderInstanceCount);
                Assert.AreEqual(2, presenter.Tracks.Count);
                Assert.AreEqual(2, world.InstanceCount);
                Assert.AreEqual(
                    0,
                    VoxelPreviewGridLayout
                        .CountXZOverlaps(
                            presenter.WorldBounds));
                Assert.AreEqual(
                    0,
                    root.GetComponentsInChildren<Collider>(true).Length);

                Assert.IsTrue(
                    presenter.TryGetModelId(
                        presenter.Instances[0],
                        out string firstId));
                Assert.AreEqual("avatar.a", firstId);
                Assert.IsTrue(
                    presenter.TryGetModelId(
                        presenter.Instances[1],
                        out string secondId));
                Assert.AreEqual("equipment.b", secondId);
                Assert.That(
                    presenter.CombinedBounds.size.sqrMagnitude,
                    Is.GreaterThan(0f));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }
        [Test]
        public void Navigation_SelectModelPreservesModelSelectionsAndAutoModes()
        {
            VoxelPreviewModel[] models = StructuralNavigationModels();
            var navigation = new VoxelPreviewFocusNavigation(models)
            {
                ModelAuto = true,
                SocketAuto = true,
                ContentAuto = true,
                RootPoseAuto = false,
                ChildPoseAuto = true
            };
            navigation.SelectRootPose(1);
            navigation.MoveStructuralTarget(1);
            navigation.MoveContent(1);
            navigation.MoveChildPose(1);
            navigation.AdvanceAuto(
                0.25f,
                1f,
                true,
                1f,
                true);

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.SelectModel(3));

            Assert.AreEqual(3, navigation.ModelIndex);
            Assert.IsTrue(navigation.IsRootTarget);
            Assert.AreEqual(0, navigation.RootPoseIndex);
            Assert.AreEqual(0f, navigation.PoseElapsed);
            Assert.IsTrue(navigation.ModelAuto);
            Assert.IsTrue(navigation.SocketAuto);
            Assert.IsTrue(navigation.ContentAuto);
            Assert.IsFalse(navigation.RootPoseAuto);
            Assert.IsTrue(navigation.ChildPoseAuto);

            navigation.SelectModel(0);
            Assert.AreEqual(1, navigation.RootPoseIndex);
            navigation.SelectStructuralTarget(1);
            Assert.AreEqual(1, navigation.CurrentContentIndex);
            Assert.AreEqual(1, navigation.SelectedChildPoseIndex);
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.SelectModel(3));
        }

        [Test]
        public void Navigation_ContentSelectionRestoresPoseForEachContent()
        {
            VoxelPreviewModel[] models = StructuralNavigationModels();
            var navigation = new VoxelPreviewFocusNavigation(models);

            navigation.SelectStructuralTarget(1);
            navigation.SelectContent(1);
            navigation.SelectChildPose(1);
            Assert.AreEqual(1, navigation.SelectedChildPoseIndex);

            navigation.SelectContent(2);
            Assert.AreEqual(0, navigation.SelectedChildPoseIndex);
            navigation.SelectContent(1);
            Assert.AreEqual(1, navigation.SelectedChildPoseIndex);
        }

        [Test]
        public void Navigation_RootPoseRemainsStableWhileSocketsAndChildPosesChange()
        {
            VoxelPreviewModel[] models = StructuralNavigationModels();
            var navigation = new VoxelPreviewFocusNavigation(models);

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.RootPoseChanged,
                navigation.SelectRootPose(1));
            Assert.AreEqual(1, navigation.RootPoseIndex);

            navigation.SelectStructuralTarget(1);
            navigation.SelectContent(1);
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ChildPoseChanged,
                navigation.SelectChildPose(1));
            Assert.AreEqual(1, navigation.GetChildPoseIndex(0));
            Assert.AreEqual(1, navigation.RootPoseIndex);

            navigation.SelectStructuralTarget(2);
            navigation.SelectContent(1);
            Assert.AreEqual(1, navigation.GetContentIndex(1));
            Assert.AreEqual(1, navigation.GetContentIndex(0));
            Assert.AreEqual(1, navigation.GetChildPoseIndex(0));
            Assert.AreEqual(1, navigation.RootPoseIndex);

            navigation.SelectContent(0);
            Assert.AreEqual(0, navigation.GetContentIndex(1));
            Assert.AreEqual(1, navigation.GetContentIndex(0));
            Assert.AreEqual(1, navigation.RootPoseIndex);
            Assert.IsFalse(navigation.HasSelectedChildPoses);
        }

        [Test]
        public void Navigation_AttachedChildSocketsDoNotExpandRootStructuralTargets()
        {
            VoxelPreviewModel root = ValidModel("model.root-depth");
            VoxelPreviewModel child = ValidModel("model.child-depth");
            VoxelPreviewModel grandchild = ValidModel("model.grandchild-depth");
            root.RootSockets = new[]
            {
                RootSocket(
                    "Root.Socket.0",
                    "Prop",
                    "Any",
                    Choice(child.Id, "Mount"))
            };
            child.RootSockets = new[]
            {
                RootSocket(
                    "Child.Socket.0",
                    "Decoration",
                    "Any",
                    Choice(grandchild.Id, "Mount"))
            };
            var navigation = new VoxelPreviewFocusNavigation(
                new[] { root, child, grandchild });

            Assert.AreEqual(2, navigation.CurrentStructuralTargetCount);
            navigation.MoveStructuralTarget(1);
            navigation.MoveContent(1);
            Assert.AreEqual(2, navigation.CurrentStructuralTargetCount);
        }

        [Test]
        public void Navigation_ManualDimensionsWrapDeterministically()
        {
            VoxelPreviewModel[] models = StructuralNavigationModels();
            var navigation = new VoxelPreviewFocusNavigation(models);

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.MoveModel(-1));
            Assert.AreEqual(3, navigation.ModelIndex);
            navigation.SelectModel(0);

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.RootPoseChanged,
                navigation.MoveRootPose(-1));
            Assert.AreEqual(1, navigation.RootPoseIndex);

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.StructuralTargetChanged,
                navigation.MoveStructuralTarget(-1));
            Assert.AreEqual(2, navigation.StructuralTargetIndex);
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ContentChanged,
                navigation.MoveContent(-1));
            Assert.AreEqual(2, navigation.CurrentContentIndex);
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.None,
                navigation.MoveChildPose(-1),
                "Child B has one pose and cannot step.");
            Assert.AreEqual(0, navigation.SelectedChildPoseIndex);
            Assert.AreEqual(1, navigation.RootPoseIndex);
        }

        [Test]
        public void Navigation_AllAutoRunsSubjectThenAttachmentThenModel()
        {
            VoxelPreviewModel[] models = StructuralNavigationModels();
            var navigation = new VoxelPreviewFocusNavigation(models)
            {
                ModelAuto = true,
                SocketAuto = true,
                ContentAuto = true,
                RootPoseAuto = true,
                ChildPoseAuto = true
            };

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.RootPoseChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, true));
            Assert.AreEqual(1, navigation.RootPoseIndex);
            Assert.IsTrue(navigation.IsRootTarget);

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.RootPoseChanged,
                navigation.AdvanceAuto(2f, 1f, false, 1f, true));
            Assert.AreEqual(0, navigation.RootPoseIndex);
            Assert.IsTrue(navigation.IsRootTarget);

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.StructuralTargetChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, true));
            Assert.AreEqual(1, navigation.StructuralTargetIndex);

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ContentChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, true));
            Assert.AreEqual(1, navigation.CurrentContentIndex);

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ChildPoseChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, true));
            Assert.AreEqual(1, navigation.SelectedChildPoseIndex);
            Assert.AreEqual(0, navigation.RootPoseIndex);

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ContentChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, false));
            Assert.AreEqual(2, navigation.CurrentContentIndex);

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.StructuralTargetChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, true));
            Assert.AreEqual(2, navigation.StructuralTargetIndex);
            Assert.AreEqual(
                2,
                navigation.GetContentIndex(0),
                "Advancing Socket must preserve the prior socket assignment.");

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ContentChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, true));
            Assert.AreEqual(1, navigation.CurrentContentIndex);
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ChildPoseChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, true));
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ContentChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, false));
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, true));
            Assert.AreEqual(1, navigation.ModelIndex);
            Assert.IsTrue(navigation.IsRootTarget);
        }

        [Test]
        public void Navigation_IndividualAutoModesUseStableHoldAndSkipInapplicableRows()
        {
            VoxelPreviewModel[] models = StructuralNavigationModels();
            var navigation = new VoxelPreviewFocusNavigation(models)
            {
                ModelAuto = false,
                SocketAuto = true,
                ContentAuto = false,
                RootPoseAuto = false,
                ChildPoseAuto = false
            };

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.StructuralTargetChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, true));
            Assert.AreEqual(1, navigation.StructuralTargetIndex);

            navigation.SocketAuto = false;
            navigation.ContentAuto = true;
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ContentChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, true));
            Assert.AreEqual(1, navigation.CurrentContentIndex);

            navigation.ContentAuto = false;
            navigation.ChildPoseAuto = true;
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ChildPoseChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, true));
            Assert.AreEqual(1, navigation.SelectedChildPoseIndex);

            navigation.SelectModel(3);
            navigation.ChildPoseAuto = false;
            navigation.ModelAuto = true;
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, true));
        }

        [Test]
        public void Navigation_RootPoseAndModelAutoSkipManualAttachmentLane()
        {
            VoxelPreviewModel[] models = StructuralNavigationModels();
            var navigation = new VoxelPreviewFocusNavigation(models)
            {
                ModelAuto = true,
                SocketAuto = false,
                ContentAuto = false,
                RootPoseAuto = true,
                ChildPoseAuto = false
            };

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.RootPoseChanged,
                navigation.AdvanceAuto(2f, 1f, true, 1f, true));
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.AdvanceAuto(2f, 1f, false, 1f, true));
            Assert.AreEqual(1, navigation.ModelIndex);
            Assert.IsTrue(navigation.IsRootTarget);
        }

        [Test]
        public void Navigation_ManualMoveKeepsIndependentAutoModesAndRestartsClock()
        {
            VoxelPreviewModel[] models = StructuralNavigationModels();
            var navigation = new VoxelPreviewFocusNavigation(models)
            {
                SocketAuto = true,
                ContentAuto = true,
                RootPoseAuto = true,
                ChildPoseAuto = true
            };

            navigation.AdvanceAuto(0.5f, 1f, true, 1f, true);
            navigation.MoveRootPose(1);
            Assert.AreEqual(0f, navigation.PoseElapsed);
            Assert.IsTrue(navigation.RootPoseAuto);

            navigation.MoveStructuralTarget(1);
            Assert.AreEqual(0f, navigation.PoseElapsed);
            Assert.IsTrue(navigation.SocketAuto);

            navigation.MoveContent(1);
            Assert.IsTrue(navigation.ContentAuto);
            navigation.MoveChildPose(1);
            Assert.IsTrue(navigation.ChildPoseAuto);
            Assert.IsTrue(navigation.RootPoseAuto);
        }

        [Test]
        public void Navigation_DirectSelectorsPreserveIndependentStateAndRestartClock()
        {
            VoxelPreviewModel[] models = StructuralNavigationModels();
            var navigation = new VoxelPreviewFocusNavigation(models)
            {
                ModelAuto = true,
                SocketAuto = true,
                ContentAuto = true,
                RootPoseAuto = true,
                ChildPoseAuto = true
            };

            navigation.AdvanceAuto(0.25f, 1f, true, 1f, true);
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.RootPoseChanged,
                navigation.SelectRootPose(1));
            Assert.AreEqual(1, navigation.RootPoseIndex);
            Assert.AreEqual(0f, navigation.PoseElapsed);

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.StructuralTargetChanged,
                navigation.SelectStructuralTarget(1));
            Assert.AreEqual(1, navigation.RootPoseIndex);
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ContentChanged,
                navigation.SelectContent(1));
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ChildPoseChanged,
                navigation.SelectChildPose(1));
            Assert.AreEqual(1, navigation.SelectedChildPoseIndex);
            Assert.AreEqual(1, navigation.RootPoseIndex);
            Assert.IsTrue(navigation.RootPoseAuto);
            Assert.IsTrue(navigation.ChildPoseAuto);

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.SelectModel(1));
            Assert.AreEqual(1, navigation.ModelIndex);
            Assert.IsTrue(navigation.IsRootTarget);
            Assert.AreEqual(0, navigation.RootPoseIndex);
            Assert.AreEqual(0f, navigation.PoseElapsed);
            Assert.IsTrue(navigation.ModelAuto);
            Assert.IsTrue(navigation.SocketAuto);
            Assert.IsTrue(navigation.ContentAuto);
            Assert.IsTrue(navigation.RootPoseAuto);
            Assert.IsTrue(navigation.ChildPoseAuto);
        }

        [Test]
        public void Navigation_SingleChoiceDimensionsDoNotNavigate()
        {
            var model = ValidModel("model.single-choice");
            model.Poses = SingleIdlePose();
            var navigation = new VoxelPreviewFocusNavigation(
                new[] { model });

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.None,
                navigation.MoveModel(1));
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.None,
                navigation.MoveStructuralTarget(1));
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.None,
                navigation.MoveContent(1));
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.None,
                navigation.MoveRootPose(1));
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.SelectModel(0));
        }

        [Test]
        public void Navigation_DisabledAutomaticReviewDoesNotAdvance()
        {
            VoxelPreviewModel[] models = StructuralNavigationModels();
            var navigation = new VoxelPreviewFocusNavigation(models)
            {
                ModelAuto = false,
                SocketAuto = false,
                ContentAuto = false,
                PoseAuto = false
            };

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.None,
                navigation.AdvanceAuto(100f, 1f, true));
            Assert.AreEqual(0, navigation.ModelIndex);
            Assert.IsTrue(navigation.IsRootTarget);
        }

        [Test]
        public void Navigation_SteadyStateAdvanceAllocatesZeroBytes()
        {
            VoxelPreviewModel[] models = StructuralNavigationModels();
            var navigation = new VoxelPreviewFocusNavigation(models)
            {
                ModelAuto = false,
                SocketAuto = false,
                ContentAuto = false,
                PoseAuto = true
            };
            for (int i = 0; i < 8; i++)
                navigation.AdvanceAuto(0.001f, 1f, true);

            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 256; i++)
                navigation.AdvanceAuto(0.001f, 1f, true);
            long allocated =
                GC.GetAllocatedBytesForCurrentThread() - before;

            Assert.AreEqual(0, allocated);
        }

        [Test]
        public void ChoiceWindow_BoundsLargeCatalogToVisibleCellsPlusOverscan()
        {
            VoxelPreviewChoiceWindowRange range =
                VoxelPreviewChoiceWindow.Calculate(
                    336,
                    960f,
                    480f,
                    96f,
                    1);

            Assert.AreEqual(9, range.First);
            Assert.AreEqual(8, range.Count);
            Assert.AreEqual(17, range.EndExclusive);
            Assert.Less(range.Count, 336);
        }

        [Test]
        public void ChoiceStrip_UsesFixedVisualAndTextCellPitchesAcrossViewports()
        {
            Assert.AreEqual(
                116f,
                VoxelPreviewResponsiveUi.VisualChoiceCellWidth);
            Assert.AreEqual(
                92f,
                VoxelPreviewResponsiveUi.VisualChoiceCellHeight);
            Assert.AreEqual(
                124f,
                VoxelPreviewResponsiveUi.TextChoiceCellWidth);
            Assert.AreEqual(
                22f,
                VoxelPreviewResponsiveUi.TextChoiceCellHeight);

            VoxelPreviewChoiceWindowRange portrait =
                VoxelPreviewChoiceWindow.Calculate(
                    336,
                    0f,
                    300f,
                    VoxelPreviewResponsiveUi.VisualChoiceCellWidth,
                    1);
            VoxelPreviewChoiceWindowRange landscape =
                VoxelPreviewChoiceWindow.Calculate(
                    336,
                    0f,
                    600f,
                    VoxelPreviewResponsiveUi.VisualChoiceCellWidth,
                    1);

            Assert.AreEqual(0, portrait.First);
            Assert.AreEqual(0, landscape.First);
            Assert.Less(
                portrait.Count,
                landscape.Count,
                "A wider viewport must reveal more cells without resizing the cells.");
            Assert.AreEqual(
                20f * VoxelPreviewResponsiveUi.VisualChoiceCellWidth +
                VoxelPreviewResponsiveUi.VisualChoiceCellWidth -
                300f,
                VoxelPreviewChoiceWindow.EnsureVisibleOffset(
                    20,
                    336,
                    0f,
                    300f,
                    VoxelPreviewResponsiveUi.VisualChoiceCellWidth));
        }

        [Test]
        public void ChoiceWindow_OnlyMovesEnoughToRevealSelectedCell()
        {
            Assert.AreEqual(
                0f,
                VoxelPreviewChoiceWindow.EnsureVisibleOffset(
                    0,
                    336,
                    0f,
                    480f,
                    96f));
            Assert.AreEqual(
                31776f,
                VoxelPreviewChoiceWindow.EnsureVisibleOffset(
                    335,
                    336,
                    0f,
                    480f,
                    96f));
            Assert.AreEqual(
                960f,
                VoxelPreviewChoiceWindow.EnsureVisibleOffset(
                    11,
                    336,
                    960f,
                    480f,
                    96f));
        }

        [Test]
        public void ChoiceWindow_DistinguishesTapFromHorizontalScrollGesture()
        {
            Vector2 start = new Vector2(10f, 10f);
            Assert.IsTrue(
                VoxelPreviewChoiceWindow.IsTap(
                    start,
                    new Vector2(17.9f, 10f)));
            Assert.IsFalse(
                VoxelPreviewChoiceWindow.IsTap(
                    start,
                    new Vector2(18.1f, 10f)));
        }

        [Test]
        public void SocketOverlay_CompactsUniqueSocketIdentityButKeepsAmbiguousIndex()
        {
            VoxelPreviewRootSocket right =
                RootSocket(
                    "Equip.Hand.Right.0",
                    "Hand",
                    "Right");
            Assert.AreEqual(
                "Hand.R",
                VoxelPreviewSocketOverlayLayout.CompactLabel(
                    right.Frame,
                    new[] { right }));

            VoxelPreviewRootSocket duplicate =
                RootSocket(
                    "Socket.Hand.Right.0",
                    "Hand",
                    "Right");
            Assert.AreEqual(
                "Hand.R.0",
                VoxelPreviewSocketOverlayLayout.CompactLabel(
                    right.Frame,
                    new[] { right, duplicate }));
        }

        [Test]
        public void SocketOverlay_HitTestingUsesNearestVisibleMarkerOnly()
        {
            var points = new[]
            {
                new Vector2(10f, 10f),
                new Vector2(22f, 10f),
                new Vector2(100f, 100f)
            };
            var visible = new[] { true, true, false };

            Assert.IsTrue(
                VoxelPreviewSocketOverlayLayout.TryHit(
                    points,
                    visible,
                    new Vector2(19f, 10f),
                    18f,
                    out int index));
            Assert.AreEqual(1, index);
            Assert.IsFalse(
                VoxelPreviewSocketOverlayLayout.TryHit(
                    points,
                    visible,
                    new Vector2(100f, 100f),
                    18f,
                    out _));
        }

        [Test]
        public void SocketOverlay_ClampsOffscreenLocatorInsidePassiveViewport()
        {
            Rect viewport =
                new Rect(12f, 20f, 300f, 400f);
            Vector2 clamped =
                VoxelPreviewSocketOverlayLayout.ClampToViewport(
                    new Vector2(-100f, 900f),
                    viewport);

            Assert.That(
                clamped.x,
                Is.EqualTo(viewport.xMin + 18f)
                    .Within(0.001f));
            Assert.That(
                clamped.y,
                Is.EqualTo(viewport.yMax - 18f)
                    .Within(0.001f));
        }

        [Test]
        public void SocketOverlay_LabelVisibilityPrioritizesShownLabelsOnly()
        {
            var shown = new[]
            {
                new Vector2(20f, 20f)
            };

            Assert.IsFalse(
                VoxelPreviewSocketOverlayLayout.ShouldShowUnselectedLabel(
                    false,
                    shown,
                    new Vector2(200f, 200f)));
            Assert.IsFalse(
                VoxelPreviewSocketOverlayLayout.ShouldShowUnselectedLabel(
                    true,
                    shown,
                    new Vector2(40f, 20f)));
            Assert.IsTrue(
                VoxelPreviewSocketOverlayLayout.ShouldShowUnselectedLabel(
                    true,
                    shown,
                    new Vector2(100f, 20f)));
            Assert.IsTrue(
                VoxelPreviewSocketOverlayLayout.ShouldShowUnselectedLabel(
                    true,
                    Array.Empty<Vector2>(),
                    new Vector2(40f, 20f)));
        }

        [Test]
        public void SocketOverlay_LabelSideStaysInsideViewport()
        {
            Rect viewport = new Rect(10f, 20f, 300f, 400f);

            Assert.That(
                VoxelPreviewSocketOverlayLayout.ResolveLabelLeft(
                    new Vector2(40f, 100f),
                    viewport),
                Is.EqualTo(51f).Within(0.001f));
            Assert.That(
                VoxelPreviewSocketOverlayLayout.ResolveLabelLeft(
                    new Vector2(300f, 100f),
                    viewport),
                Is.EqualTo(207f).Within(0.001f));
            Assert.That(
                VoxelPreviewSocketOverlayLayout.ResolveLabelLeft(
                    new Vector2(15f, 100f),
                    viewport,
                    82f,
                    11f),
                Is.EqualTo(26f).Within(0.001f));
        }

        [Test]
        public void ReviewViewport_ExcludesSafeAreaTopBarAndBottomDeck()
        {
            Rect viewport =
                VoxelPreviewController.ComputeReviewViewport(
                    800f,
                    600f,
                    44f,
                    120f,
                    new VoxelPreviewSafeAreaInsets(
                        10f,
                        20f,
                        30f,
                        40f));

            Assert.That(viewport.xMin, Is.EqualTo(22f));
            Assert.That(viewport.yMin, Is.EqualTo(76f));
            Assert.That(viewport.xMax, Is.EqualTo(758f));
            Assert.That(viewport.yMax, Is.EqualTo(428f));
        }

        [Test]
        public void ReviewViewport_NormalizesPanelCoordinatesForCameraFit()
        {
            Rect panelViewport =
                VoxelPreviewController.ComputeReviewViewport(
                    800f,
                    600f,
                    44f,
                    120f,
                    new VoxelPreviewSafeAreaInsets(
                        10f,
                        20f,
                        30f,
                        40f));

            Rect normalized =
                VoxelPreviewController.NormalizeReviewViewport(
                    panelViewport,
                    800f,
                    600f);

            Assert.That(normalized.x, Is.EqualTo(0.0275f).Within(0.0001f));
            Assert.That(normalized.y, Is.EqualTo(0.2866667f).Within(0.0001f));
            Assert.That(normalized.width, Is.EqualTo(0.92f).Within(0.0001f));
            Assert.That(normalized.height, Is.EqualTo(0.5866667f).Within(0.0001f));
        }

        [Test]
        public void ViewportTapTolerance_DistinguishesSocketTapFromCameraDrag()
        {
            Vector2 start = new Vector2(100f, 100f);
            Assert.IsFalse(
                VoxelPreviewController.ExceedsViewportTapDrag(
                    start,
                    new Vector2(105f, 100f)));
            Assert.IsTrue(
                VoxelPreviewController.ExceedsViewportTapDrag(
                    start,
                    new Vector2(107f, 100f)));
        }

        [Test]
        public void ChoiceCellContext_CompactsContentAnchorWithoutChangingIdentity()
        {
            Assert.AreEqual(
                "Hand.R.0",
                VoxelPreviewResponsiveUi.FormatCompactFrame(
                    "Equip.Hand.Right.0"));
            Assert.AreEqual(
                string.Empty,
                VoxelPreviewResponsiveUi.FormatCompactFrame(string.Empty));
        }

        [Test]
        public void ResponsiveUi_ChoosesDensityWithHysteresis()
        {
            Assert.AreEqual(
                VoxelPreviewLabelDensity.Full,
                VoxelPreviewResponsiveUi.ChooseDensity(
                    500f, 480f, 360f, 240f,
                    VoxelPreviewLabelDensity.Full));
            Assert.AreEqual(
                VoxelPreviewLabelDensity.Compact,
                VoxelPreviewResponsiveUi.ChooseDensity(
                    400f, 480f, 360f, 240f,
                    VoxelPreviewLabelDensity.Full));
            Assert.AreEqual(
                VoxelPreviewLabelDensity.Tight,
                VoxelPreviewResponsiveUi.ChooseDensity(
                    230f, 480f, 360f, 240f,
                    VoxelPreviewLabelDensity.Compact));
            Assert.AreEqual(
                VoxelPreviewLabelDensity.Tight,
                VoxelPreviewResponsiveUi.ChooseDensity(
                    362f, 480f, 360f, 240f,
                    VoxelPreviewLabelDensity.Tight));
            Assert.AreEqual(
                VoxelPreviewLabelDensity.Compact,
                VoxelPreviewResponsiveUi.ChooseDensity(
                    365f, 480f, 360f, 240f,
                    VoxelPreviewLabelDensity.Tight));
        }

        [Test]
        public void ResponsiveUi_LayoutInputsOnlyChangeOnInvalidation()
        {
            Assert.IsFalse(
                VoxelPreviewResponsiveUi.LayoutInputsChanged(
                    500f, 500.2f, 7, 7, 3, 3));
            Assert.IsTrue(
                VoxelPreviewResponsiveUi.LayoutInputsChanged(
                    499f, 500f, 7, 7, 3, 3));
            Assert.IsTrue(
                VoxelPreviewResponsiveUi.LayoutInputsChanged(
                    500f, 500f, 6, 7, 3, 3));
            Assert.IsTrue(
                VoxelPreviewResponsiveUi.LayoutInputsChanged(
                    500f, 500f, 7, 7, 4, 3));
        }

        [Test]
        public void ResponsiveUi_FormatsSocketAndContentIdentity()
        {
            Assert.AreEqual(
                "Equip.Hand.Right.0",
                VoxelPreviewResponsiveUi.FormatSocket(
                    "Equip.Hand.Right.0",
                    VoxelPreviewLabelDensity.Full));
            Assert.AreEqual(
                "Hand.Right.0",
                VoxelPreviewResponsiveUi.FormatSocket(
                    "Equip.Hand.Right.0",
                    VoxelPreviewLabelDensity.Compact));
            Assert.AreEqual(
                "Hand.R.0",
                VoxelPreviewResponsiveUi.FormatSocket(
                    "Equip.Hand.Right.0",
                    VoxelPreviewLabelDensity.Tight));

            VoxelPreviewSocketChoice first =
                Choice("equipment.staff-01", "Grip");
            VoxelPreviewSocketChoice second =
                Choice("equipment.staff-01", "AltGrip");
            Assert.AreEqual(
                "equipment.staff-01 · Grip",
                VoxelPreviewResponsiveUi.FormatContent(
                    first,
                    new[] { first, second }));
            VoxelPreviewSocketChoice axe =
                Choice("equipment.axe-03", "Mount");
            Assert.AreEqual(
                "equipment.axe-03",
                VoxelPreviewResponsiveUi.FormatContent(
                    axe,
                    new[] { axe }));
        }

        [Test]
        public void CompactRows_ReflectRootSocketContentAndPoseApplicability()
        {
            VoxelPreviewModel root = StructuralNavigationModels()[0];
            Assert.IsTrue(
                VoxelPreviewController.IsSocketRowApplicable(false, root));
            Assert.IsFalse(
                VoxelPreviewController.IsContentRowApplicable(false, true, null));
            Assert.IsTrue(
                VoxelPreviewController.IsContentRowApplicable(
                    false,
                    false,
                    root.RootSockets[0]));
            Assert.IsTrue(
                VoxelPreviewController.IsPoseRowApplicable(false, root));

            var staticModel = new VoxelPreviewModel
            {
                Id = "model.static",
                Kind = VoxelPreviewModelKind.Model,
                PoseAuthored = false,
                Assembly = _assembly,
                Poses = Array.Empty<VoxelPreviewPose>()
            };
            Assert.IsFalse(
                VoxelPreviewController.IsPoseRowApplicable(false, staticModel));
            Assert.IsTrue(
                VoxelPreviewController.IsSocketRowApplicable(
                    false,
                    staticModel),
                "Root-only models keep Socket visible for structural monitoring.");
            Assert.IsFalse(
                VoxelPreviewController.IsSocketRowApplicable(true, root));
            Assert.IsFalse(
                VoxelPreviewController.IsContentRowApplicable(
                    true,
                    false,
                    root.RootSockets[0]));
        }

        [Test]
        public void GridSelectionDragThresholdSeparatesTapFromCameraGesture()
        {
            Vector2 start = new Vector2(10f, 10f);
            Assert.IsFalse(
                VoxelPreviewController.ExceedsGridSelectionDrag(
                    start,
                    new Vector2(16f, 10f)));
            Assert.IsTrue(
                VoxelPreviewController.ExceedsGridSelectionDrag(
                    start,
                    new Vector2(16.1f, 10f)));
        }
        [Test]
        public void Session_ComposesRepeatedChildInstancesAndPreservesUnrelatedPlayback()
        {
            VoxelPreviewModel rootModel = ValidModel("model.root-composition");
            VoxelPreviewModel childModel = ValidModel("model.child-composition");
            VoxelPreviewSocketChoice choice =
                Choice(childModel.Id, "Mount");
            rootModel.RootSockets = new[]
            {
                RootSocket(
                    "Socket.A.0",
                    "Prop",
                    "Any",
                    choice),
                RootSocket(
                    "Socket.B.0",
                    "Prop",
                    "Any",
                    Choice(childModel.Id, "Mount"))
            };
            _catalog.Configure(
                "plan-generic-composition",
                new[] { rootModel, childModel });
            _catalog.Validate();

            var root = new GameObject("reviewer-generic-composition");
            try
            {
                VoxelRenderWorld world =
                    root.AddComponent<VoxelRenderWorld>();
                using var presenter =
                    new VoxelPreviewFocusPresenter(world);
                presenter.Load(rootModel, _catalog);
                presenter.SetContent(0, choice);
                presenter.SetContent(
                    1,
                    rootModel.RootSockets[1].Choices[0]);

                Assert.AreEqual(2, presenter.BindingCount);
                Assert.AreEqual(3, presenter.RenderInstanceCount);
                Assert.AreSame(childModel, presenter.GetSocketModel(0));
                Assert.AreSame(childModel, presenter.GetSocketModel(1));

                VoxelModelAnimationTrack first =
                    presenter.GetSocketTrack(0);
                VoxelModelAnimationTrack second =
                    presenter.GetSocketTrack(1);
                Assert.AreNotSame(first, second);

                presenter.SelectInspectionTarget(1);
                presenter.SelectPose(childModel.Poses[1]);
                Assert.AreEqual("Attack", first.SelectedClip.Clip.Name);

                presenter.SelectInspectionTarget(2);
                presenter.SelectPose(childModel.Poses[0]);
                Assert.AreEqual("Idle", second.SelectedClip.Clip.Name);
                Assert.AreEqual("Attack", first.SelectedClip.Clip.Name);

                presenter.SetContent(0, null);
                Assert.AreEqual(1, presenter.BindingCount);
                Assert.AreSame(second, presenter.GetSocketTrack(1));
                Assert.AreEqual("Idle", second.SelectedClip.Clip.Name);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void Session_ReferenceMetricsFollowRootOrSelectedChildWhileBoundsCoverComposition()
        {
            Mesh rootMesh = CreateBoundsMesh(
                new Bounds(
                    new Vector3(0f, 1f, 0f),
                    new Vector3(2f, 2f, 2f)));
            Mesh childMesh = CreateBoundsMesh(
                new Bounds(
                    new Vector3(0f, 0.5f, 0f),
                    new Vector3(0.5f, 1f, 0.25f)));
            VoxelAssemblyAsset rootAssembly = null;
            VoxelAnimationAsset rootAnimation = null;
            VoxelAssemblyAsset childAssembly = null;
            VoxelAnimationAsset childAnimation = null;
            GameObject root = null;
            try
            {
                rootAssembly = VoxelAssemblyAsset.Create(
                    "root-focus",
                    8,
                    new[]
                    {
                        new VoxelAssemblyPart(
                            "Body",
                            rootMesh,
                            -1,
                            Vector3.zero,
                            Quaternion.identity,
                            Vector3.one)
                    },
                    new[]
                    {
                        new VoxelAssemblySocket(
                            "Socket.A.0",
                            0,
                            new Vector3(3f, 1f, 0f),
                            Quaternion.identity)
                    });
                childAssembly = VoxelAssemblyAsset.Create(
                    "child-focus",
                    12,
                    new[]
                    {
                        new VoxelAssemblyPart(
                            "Item",
                            childMesh,
                            -1,
                            Vector3.zero,
                            Quaternion.identity,
                            Vector3.one)
                    },
                    new[]
                    {
                        new VoxelAssemblySocket(
                            "Mount",
                            0,
                            Vector3.zero,
                            Quaternion.identity)
                    });
                rootAnimation = VoxelAnimationAsset.Create(
                    rootAssembly,
                    new[]
                    {
                        new VoxelAnimationClip(
                            "Idle",
                            1f,
                            true,
                            StaticTracks())
                    });
                childAnimation = VoxelAnimationAsset.Create(
                    childAssembly,
                    new[]
                    {
                        new VoxelAnimationClip(
                            "Idle",
                            1f,
                            true,
                            StaticTracks())
                    });

                var rootModel = new VoxelPreviewModel
                {
                    Id = "model.root-focus",
                    Kind = VoxelPreviewModelKind.Model,
                    Assembly = rootAssembly,
                    Animation = rootAnimation,
                    Poses = SingleIdlePose(),
                    RootSockets = new[]
                    {
                        RootSocket(
                            "Socket.A.0",
                            "Prop",
                            "Any",
                            Choice("model.child-focus", "Mount"))
                    }
                };
                var childModel = new VoxelPreviewModel
                {
                    Id = "model.child-focus",
                    Kind = VoxelPreviewModelKind.Model,
                    Assembly = childAssembly,
                    Animation = childAnimation,
                    Poses = SingleIdlePose()
                };
                VoxelPreviewCatalog catalog =
                    ScriptableObject.CreateInstance<VoxelPreviewCatalog>();
                catalog.Configure(
                    "plan-reference-metrics",
                    new[] { rootModel, childModel });
                catalog.Validate();

                root = new GameObject("reviewer-reference-metrics");
                VoxelRenderWorld world =
                    root.AddComponent<VoxelRenderWorld>();
                using var session =
                    new VoxelPreviewFocusPresenter(world);
                session.Load(rootModel, catalog);
                Assert.AreEqual(8, session.ReferenceMetrics.VoxelsPerUnit);
                AssertVectorNear(
                    new Vector3(2f, 2f, 2f),
                    session.ReferenceMetrics.Size);

                session.SetContent(
                    0,
                    rootModel.RootSockets[0].Choices[0]);
                Bounds composition = session.GetWorldBounds();
                Assert.That(composition.size.x, Is.GreaterThan(2f));

                session.SelectInspectionTarget(1);
                Assert.AreSame(childModel, session.InspectedModel);
                Assert.AreEqual(12, session.ReferenceMetrics.VoxelsPerUnit);
                AssertVectorNear(
                    new Vector3(0.5f, 1f, 0.25f),
                    session.ReferenceMetrics.Size);

                session.SelectInspectionTarget(0);
                Assert.AreSame(rootModel, session.InspectedModel);
                Assert.AreEqual(8, session.ReferenceMetrics.VoxelsPerUnit);

                UnityEngine.Object.DestroyImmediate(catalog);
            }
            finally
            {
                if (root != null)
                    UnityEngine.Object.DestroyImmediate(root);
                DestroyImmediate(childAnimation);
                DestroyImmediate(rootAnimation);
                DestroyImmediate(childAssembly);
                DestroyImmediate(rootAssembly);
                DestroyImmediate(childMesh);
                DestroyImmediate(rootMesh);
            }
        }
        [Test]
        public void Session_ReferenceMetricsStayNeutralAcrossPlayback()
        {
            Mesh mesh = CreateBoundsMesh(
                new Bounds(
                    new Vector3(0f, 1.5f, 0f),
                    Vector3.one));
            VoxelAssemblyAsset assembly = null;
            VoxelAnimationAsset animation = null;
            GameObject root = null;
            try
            {
                assembly = VoxelAssemblyAsset.Create(
                    "floating-reference",
                    10,
                    new[]
                    {
                        new VoxelAssemblyPart(
                            "Body",
                            mesh,
                            -1,
                            Vector3.zero,
                            Quaternion.identity,
                            Vector3.one)
                    },
                    Array.Empty<VoxelAssemblySocket>());
                animation = VoxelAnimationAsset.Create(
                    assembly,
                    new[]
                    {
                        new VoxelAnimationClip(
                            "Move",
                            1f,
                            true,
                            new[]
                            {
                                new VoxelAnimationTrack(
                                    0,
                                    new VoxelVectorChannel(
                                        VoxelAnimationInterpolation.Linear,
                                        new[]
                                        {
                                            new VoxelVectorKey(
                                                0f,
                                                Vector3.zero),
                                            new VoxelVectorKey(
                                                1f,
                                                new Vector3(0f, 2f, 0f))
                                        }),
                                    rotation: null,
                                    scale: null)
                            })
                    });
                VoxelPreviewModel model =
                    new VoxelPreviewModel
                    {
                        Id = "avatar.floating",
                        Kind = VoxelPreviewModelKind.Avatar,
                        Assembly = assembly,
                        Animation = animation,
                        Poses = new[]
                        {
                            new VoxelPreviewPose
                            {
                                Name = "Move",
                                Loop = true
                            }
                        }
                    };

                root = new GameObject("reviewer-neutral-metrics");
                VoxelRenderWorld world =
                    root.AddComponent<VoxelRenderWorld>();
                using var session =
                    new VoxelPreviewFocusPresenter(world);
                _catalog.Configure("plan-neutral-metrics", new[] { model });
                _catalog.Validate();
                session.Load(
                    model,
                    _catalog);
                VoxelPreviewReferenceMetrics neutral =
                    session.ReferenceMetrics;

                Assert.That(
                    neutral.NeutralBounds.min.y,
                    Is.GreaterThan(0f));
                Assert.AreEqual(
                    0f,
                    neutral.ReferencePlaneY);

                session.SelectPose(model.Poses[0]);
                session.Advance(0.5f);

                AssertVectorNear(
                    neutral.Size,
                    session.ReferenceMetrics.Size);
                Assert.AreEqual(
                    neutral.VoxelsPerUnit,
                    session.ReferenceMetrics.VoxelsPerUnit);
                Assert.AreEqual(
                    0f,
                    session.ReferenceMetrics.ReferencePlaneY);
                Assert.That(
                    session.GetWorldBounds().center.y,
                    Is.GreaterThan(
                        neutral.NeutralBounds.center.y));
            }
            finally
            {
                if (root != null)
                    UnityEngine.Object.DestroyImmediate(root);
                DestroyImmediate(animation);
                DestroyImmediate(assembly);
                DestroyImmediate(mesh);
            }
        }


        [Test]
        public void Session_RootSocketWorldPositionFollowsAnimatedRootPose()
        {
            VoxelAnimationAsset movingAnimation = null;
            GameObject root = null;
            try
            {
                movingAnimation =
                    VoxelAnimationAsset.Create(
                        _assembly,
                        new[]
                        {
                            new VoxelAnimationClip(
                                "Move",
                                1f,
                                true,
                                new[]
                                {
                                    new VoxelAnimationTrack(
                                        0,
                                        new VoxelVectorChannel(
                                            VoxelAnimationInterpolation.Linear,
                                            new[]
                                            {
                                                new VoxelVectorKey(
                                                    0f,
                                                    Vector3.zero),
                                                new VoxelVectorKey(
                                                    1f,
                                                    new Vector3(
                                                        0f,
                                                        2f,
                                                        0f))
                                            }),
                                        rotation: null,
                                        scale: null)
                                })
                        });
                VoxelPreviewModel model =
                    new VoxelPreviewModel
                    {
                        Id = "model.socket-motion",
                        Kind = VoxelPreviewModelKind.Model,
                        PoseAuthored = true,
                        Assembly = _assembly,
                        Animation = movingAnimation,
                        Poses = new[]
                        {
                            new VoxelPreviewPose
                            {
                                Name = "Move",
                                Loop = true
                            }
                        },
                        RootSockets = new[]
                        {
                            RootSocket(
                                "Equip.Hand.Right.0",
                                "Hand",
                                "Right")
                        }
                    };
                _catalog.Configure(
                    "socket-motion",
                    new[] { model });
                _catalog.Validate();

                root = new GameObject("reviewer-socket-motion");
                VoxelRenderWorld world =
                    root.AddComponent<VoxelRenderWorld>();
                using var presenter =
                    new VoxelPreviewFocusPresenter(world);
                presenter.Load(model, _catalog);
                presenter.SelectRootPose(model.Poses[0]);

                Assert.IsTrue(
                    presenter.TryGetRootSocketWorldPosition(
                        0,
                        out Vector3 before));
                presenter.Advance(0.5f);
                Assert.IsTrue(
                    presenter.TryGetRootSocketWorldPosition(
                        0,
                        out Vector3 after));

                Assert.That(
                    after.y - before.y,
                    Is.EqualTo(1f).Within(0.01f));
            }
            finally
            {
                if (root != null)
                    UnityEngine.Object.DestroyImmediate(root);
                if (movingAnimation != null)
                    UnityEngine.Object.DestroyImmediate(movingAnimation);
            }
        }

        [Test]
        public void SpatialReference_BuildsCanonicalWorldGridAndAxes()
        {
            var root =
                new GameObject("reviewer-spatial-reference");
            try
            {
                VoxelPreviewSpatialReference reference =
                    root.AddComponent<
                        VoxelPreviewSpatialReference>();
                Shader shader =
                    Shader.Find(
                        "VoxelStore/PreviewSpatialReference");
                Assert.That(shader, Is.Not.Null);
                reference.SetShader(shader);

                var envelope =
                    new Bounds(
                        new Vector3(1f, 1f, -2f),
                        new Vector3(6f, 2f, 4f));
                var metrics =
                    new VoxelPreviewReferenceMetrics(
                        new Bounds(
                            new Vector3(0f, 1f, 0f),
                            new Vector3(1f, 2f, 1f)),
                        8);
                reference.Configure(
                    envelope,
                    metrics);

                Assert.AreEqual(
                    1f,
                    VoxelPreviewSpatialReference.MajorCadence);
                Assert.AreEqual(
                    0.25f,
                    VoxelPreviewSpatialReference.MinorCadence);
                Assert.AreEqual(
                    0f,
                    VoxelPreviewSpatialReference.ReferencePlaneY);
                Assert.AreEqual(
                    6f,
                    reference.BoardHalfExtent);
                AssertVectorNear(
                    new Vector3(-1.25f, 0f, 0.75f),
                    reference.RulerBasePoint);
                AssertVectorNear(
                    reference.RulerBasePoint +
                    Vector3.right * 0.36f,
                    reference.RulerLabelPoint(0f));
                CollectionAssert.Contains(
                    reference.GuideMesh.vertices,
                    reference.RulerBasePoint);
                AssertVectorNear(
                    Vector3.right,
                    VoxelPreviewSpatialReference.WorldRight);
                AssertVectorNear(
                    Vector3.up,
                    VoxelPreviewSpatialReference.WorldUp);
                AssertVectorNear(
                    Vector3.back,
                    VoxelPreviewSpatialReference.WorldForward);

                Bounds board =
                    reference.BoardMesh.bounds;
                Assert.That(
                    board.min.x,
                    Is.EqualTo(-6f).Within(0.0001f));
                Assert.That(
                    board.max.x,
                    Is.EqualTo(6f).Within(0.0001f));
                Assert.That(
                    board.min.z,
                    Is.EqualTo(-6f).Within(0.0001f));
                Assert.That(
                    board.max.z,
                    Is.EqualTo(6f).Within(0.0001f));
                Assert.That(
                    reference.GuideMesh.vertexCount,
                    Is.GreaterThan(0));
                Assert.AreEqual(
                    2,
                    reference.OwnedMeshCount);
                Assert.That(
                    reference.OwnedMaterial,
                    Is.Not.Null);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void SpatialReference_RulerAnchorIgnoresExpandedReviewEnvelope()
        {
            var root =
                new GameObject("reviewer-ruler-envelope");
            try
            {
                VoxelPreviewSpatialReference reference =
                    root.AddComponent<
                        VoxelPreviewSpatialReference>();
                reference.SetShader(
                    Shader.Find(
                        "VoxelStore/PreviewSpatialReference"));
                var measurementBounds =
                    new Bounds(
                        new Vector3(0f, 1f, 0f),
                        new Vector3(2f, 2f, 2f));
                reference.Configure(
                    measurementBounds,
                    measurementBounds);
                Vector3 rulerBase =
                    reference.RulerBasePoint;
                float compactHalfExtent =
                    reference.BoardHalfExtent;

                reference.Configure(
                    new Bounds(
                        new Vector3(0f, 4f, 0f),
                        new Vector3(30f, 8f, 28f)),
                    measurementBounds);

                Assert.That(
                    reference.BoardHalfExtent,
                    Is.GreaterThan(compactHalfExtent));
                AssertVectorNear(
                    new Vector3(-1.75f, 0f, 1.25f),
                    rulerBase);
                AssertVectorNear(
                    rulerBase,
                    reference.RulerBasePoint);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void SpatialReference_RulerAnchorTracksMeasurementBounds()
        {
            var root =
                new GameObject("reviewer-ruler-measurement");
            try
            {
                VoxelPreviewSpatialReference reference =
                    root.AddComponent<
                        VoxelPreviewSpatialReference>();
                reference.SetShader(
                    Shader.Find(
                        "VoxelStore/PreviewSpatialReference"));
                var envelope =
                    new Bounds(
                        new Vector3(0f, 1f, 0f),
                        new Vector3(6f, 2f, 6f));

                reference.Configure(
                    envelope,
                    new Bounds(
                        new Vector3(0f, 1f, 0f),
                        new Vector3(2f, 2f, 2f)));
                float boardHalfExtent =
                    reference.BoardHalfExtent;
                AssertVectorNear(
                    new Vector3(-1.75f, 0f, 1.25f),
                    reference.RulerBasePoint);

                reference.Configure(
                    envelope,
                    new Bounds(
                        new Vector3(3f, 2f, -4f),
                        new Vector3(4f, 4f, 2f)));

                Assert.That(
                    reference.BoardHalfExtent,
                    Is.EqualTo(boardHalfExtent));
                AssertVectorNear(
                    new Vector3(0.25f, 0f, -2.75f),
                    reference.RulerBasePoint);
                Assert.AreEqual(
                    VoxelPreviewSpatialReference.ReferencePlaneY,
                    reference.RulerBasePoint.y);
                Assert.AreEqual(
                    1f,
                    VoxelPreviewSpatialReference.MajorCadence);
                Assert.AreEqual(
                    0.25f,
                    VoxelPreviewSpatialReference.MinorCadence);
                AssertVectorNear(
                    Vector3.right,
                    VoxelPreviewSpatialReference.WorldRight);
                AssertVectorNear(
                    Vector3.up,
                    VoxelPreviewSpatialReference.WorldUp);
                AssertVectorNear(
                    Vector3.back,
                    VoxelPreviewSpatialReference.WorldForward);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void SpatialReference_RebuildsAndDisposesOwnedResources()
        {
            var root =
                new GameObject("reviewer-spatial-reference-disposal");
            VoxelRenderWorld world =
                root.AddComponent<VoxelRenderWorld>();
            world.Initialize();
            VoxelPreviewSpatialReference reference =
                root.AddComponent<
                    VoxelPreviewSpatialReference>();
            reference.SetShader(
                Shader.Find(
                    "VoxelStore/PreviewSpatialReference"));
            var metrics =
                new VoxelPreviewReferenceMetrics(
                    new Bounds(
                        Vector3.up,
                        Vector3.one),
                    8);
            reference.Configure(
                new Bounds(
                    Vector3.up,
                    Vector3.one),
                metrics);
            Mesh firstBoard =
                reference.BoardMesh;
            Mesh firstGuides =
                reference.GuideMesh;

            reference.SetReferenceVisible(false);
            Assert.IsFalse(reference.ReferenceVisible);
            reference.SetReferenceVisible(true);
            Assert.IsTrue(reference.ReferenceVisible);

            reference.Configure(
                new Bounds(
                    new Vector3(5f, 1f, 0f),
                    new Vector3(2f, 2f, 2f)),
                metrics);
            Assert.That(firstBoard == null, Is.True);
            Assert.That(firstGuides == null, Is.True);
            Assert.That(
                reference.BoardHalfExtent,
                Is.EqualTo(8f));
            Assert.AreEqual(
                0,
                world.InstanceCount,
                "Spatial reference must remain outside VoxelRenderWorld.");

            Mesh finalBoard =
                reference.BoardMesh;
            Mesh finalGuides =
                reference.GuideMesh;
            Material material =
                reference.OwnedMaterial;
            reference.Dispose();

            Assert.That(finalBoard == null, Is.True);
            Assert.That(finalGuides == null, Is.True);
            Assert.That(material == null, Is.True);
            Assert.AreEqual(0, world.InstanceCount);
            UnityEngine.Object.DestroyImmediate(root);
        }

        [Test]
        public void SpatialReference_ProjectsWorldReferenceAgainstCamera()
        {
            var cameraObject =
                new GameObject("reviewer-reference-camera");
            try
            {
                Camera camera =
                    cameraObject.AddComponent<Camera>();
                camera.transform.position =
                    new Vector3(0f, 1f, -10f);
                camera.transform.rotation =
                    Quaternion.LookRotation(
                        Vector3.zero -
                        camera.transform.position,
                        Vector3.up);
                camera.orthographic = false;
                camera.fieldOfView = 40f;

                Assert.IsTrue(
                    VoxelPreviewSpatialReference
                        .TryProjectWorldPoint(
                            camera,
                            Vector3.zero,
                            out Vector2 origin));
                Assert.That(origin.x, Is.InRange(0f, 1f));
                Assert.That(origin.y, Is.InRange(0f, 1f));
                Assert.IsFalse(
                    VoxelPreviewSpatialReference
                        .TryProjectWorldPoint(
                            camera,
                            camera.transform.position -
                            camera.transform.forward,
                            out _));
                Assert.IsFalse(
                    VoxelPreviewSpatialReference
                        .TryProjectWorldPoint(
                            camera,
                            new Vector3(1000f, 0f, 0f),
                            out _));

                Vector2 before =
                    VoxelPreviewSpatialReference
                        .ProjectWorldDirection(
                            camera,
                            VoxelPreviewSpatialReference.WorldRight);
                camera.transform.rotation =
                    Quaternion.Euler(
                        camera.transform.eulerAngles +
                        new Vector3(0f, 45f, 0f));
                Vector2 after =
                    VoxelPreviewSpatialReference
                        .ProjectWorldDirection(
                            camera,
                            VoxelPreviewSpatialReference.WorldRight);
                Assert.That(
                    Vector2.Distance(before, after),
                    Is.GreaterThan(0.05f));

                Vector2 perspective =
                    VoxelPreviewSpatialReference
                        .ProjectWorldDirection(
                            camera,
                            VoxelPreviewSpatialReference.WorldUp);
                camera.orthographic = true;
                Vector2 orthographic =
                    VoxelPreviewSpatialReference
                        .ProjectWorldDirection(
                            camera,
                            VoxelPreviewSpatialReference.WorldUp);
                Assert.That(
                    Vector2.Distance(
                        perspective,
                        orthographic),
                    Is.LessThan(0.0001f));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(
                    cameraObject);
            }
        }

        [Test]
        public void GameStage_BuildsCanonicalShadowReceivingGroundAndHardKeyLight()
        {
            var root =
                new GameObject("reviewer-game-stage");
            VoxelRenderWorld world =
                root.AddComponent<VoxelRenderWorld>();
            world.Initialize();
            VoxelPreviewGameStage stage =
                root.AddComponent<
                    VoxelPreviewGameStage>();
            Shader shader =
                Shader.Find(
                    "VoxelStore/PreviewGameStage");
            Assert.That(shader, Is.Not.Null);
            stage.SetShader(shader);

            var lightObject =
                new GameObject("reviewer-key-light");
            Light keyLight =
                lightObject.AddComponent<Light>();
            stage.SetKeyLight(keyLight);
            try
            {
                var envelope =
                    new Bounds(
                        new Vector3(1f, 1f, -2f),
                        new Vector3(6f, 2f, 4f));
                stage.Configure(envelope);

                Assert.AreEqual(
                    0f,
                    VoxelPreviewGameStage
                        .ReferencePlaneY);
                Assert.AreEqual(
                    8f,
                    stage.GroundHalfExtent);
                Assert.That(
                    stage.GroundMesh,
                    Is.Not.Null);
                Assert.That(
                    stage.OwnedMaterial,
                    Is.Not.Null);
                Assert.That(
                    stage.GroundRenderer,
                    Is.Not.Null);
                Assert.IsTrue(
                    stage.GroundRenderer
                        .receiveShadows);
                Assert.AreEqual(
                    ShadowCastingMode.Off,
                    stage.GroundRenderer
                        .shadowCastingMode);
                Assert.AreEqual(
                    LightShadows.Hard,
                    keyLight.shadows);
                Assert.AreEqual(
                    VoxelPreviewGameStage
                        .KeyLightIntensity,
                    keyLight.intensity);
                Assert.That(
                    Quaternion.Angle(
                        Quaternion.Euler(
                            VoxelPreviewGameStage
                                .KeyLightEuler),
                        keyLight.transform.rotation),
                    Is.LessThan(0.0001f));

                Bounds ground =
                    stage.GroundMesh.bounds;
                Assert.That(
                    ground.min.x,
                    Is.EqualTo(-8f)
                        .Within(0.0001f));
                Assert.That(
                    ground.max.x,
                    Is.EqualTo(8f)
                        .Within(0.0001f));
                Assert.That(
                    ground.min.z,
                    Is.EqualTo(-8f)
                        .Within(0.0001f));
                Assert.That(
                    ground.max.z,
                    Is.EqualTo(8f)
                        .Within(0.0001f));
                Assert.That(
                    ground.center.y,
                    Is.EqualTo(0f)
                        .Within(0.0001f));
                Assert.AreEqual(
                    0,
                    world.InstanceCount,
                    "Game stage must remain outside VoxelRenderWorld.");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(
                    lightObject);
                UnityEngine.Object.DestroyImmediate(
                    root);
            }
        }

        [Test]
        public void GameStage_ClipStableConfigurationReusesResourcesAndDisposes()
        {
            var root =
                new GameObject(
                    "reviewer-game-stage-lifetime");
            VoxelPreviewGameStage stage =
                root.AddComponent<
                    VoxelPreviewGameStage>();
            stage.SetShader(
                Shader.Find(
                    "VoxelStore/PreviewGameStage"));
            var lightObject =
                new GameObject(
                    "reviewer-game-stage-light");
            stage.SetKeyLight(
                lightObject.AddComponent<Light>());
            try
            {
                var envelope =
                    new Bounds(
                        Vector3.up,
                        new Vector3(2f, 2f, 2f));
                stage.Configure(envelope);
                int revision =
                    stage.ConfigurationRevision;
                Mesh first =
                    stage.GroundMesh;

                stage.Configure(envelope);
                Assert.AreEqual(
                    revision,
                    stage.ConfigurationRevision);
                Assert.AreSame(
                    first,
                    stage.GroundMesh);

                stage.Configure(
                    new Bounds(
                        new Vector3(
                            8f,
                            2f,
                            0f),
                        new Vector3(
                            2f,
                            4f,
                            2f)));
                Assert.Greater(
                    stage.ConfigurationRevision,
                    revision);
                Assert.That(first == null, Is.True);

                Mesh final =
                    stage.GroundMesh;
                Material material =
                    stage.OwnedMaterial;
                stage.Dispose();
                Assert.That(final == null, Is.True);
                Assert.That(
                    material == null,
                    Is.True);
                Assert.AreEqual(
                    0,
                    stage.OwnedMeshCount);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(
                    lightObject);
                UnityEngine.Object.DestroyImmediate(
                    root);
            }
        }

        [Test]
        public void SafeAreaInsets_MapAllScreenEdgesIntoPanelSpace()
        {
            VoxelPreviewSafeAreaInsets insets =
                VoxelPreviewController
                    .ComputeSafeAreaInsets(
                        new Rect(
                            30f,
                            120f,
                            1020f,
                            1760f),
                        1080f,
                        2000f,
                        800f,
                        1400f);

            Assert.That(
                insets.Left,
                Is.EqualTo(22.2222f)
                    .Within(0.001f));
            Assert.That(
                insets.Right,
                Is.EqualTo(22.2222f)
                    .Within(0.001f));
            Assert.That(
                insets.Bottom,
                Is.EqualTo(84f)
                    .Within(0.001f));
            Assert.That(
                insets.Top,
                Is.EqualTo(84f)
                    .Within(0.001f));
        }

        [Test]
        public void SafeAreaInsets_ZeroAndInvalidGeometryAreSafe()
        {
            VoxelPreviewSafeAreaInsets zero =
                VoxelPreviewController
                    .ComputeSafeAreaInsets(
                        new Rect(
                            0f,
                            0f,
                            1920f,
                            1080f),
                        1920f,
                        1080f,
                        1422f,
                        800f);
            Assert.AreEqual(0f, zero.Left);
            Assert.AreEqual(0f, zero.Top);
            Assert.AreEqual(0f, zero.Right);
            Assert.AreEqual(0f, zero.Bottom);

            VoxelPreviewSafeAreaInsets invalid =
                VoxelPreviewController
                    .ComputeSafeAreaInsets(
                        new Rect(),
                        0f,
                        1080f,
                        800f,
                        800f);
            Assert.AreEqual(0f, invalid.Left);
            Assert.AreEqual(0f, invalid.Top);
            Assert.AreEqual(0f, invalid.Right);
            Assert.AreEqual(0f, invalid.Bottom);
        }

        [Test]
        public void SafeAreaInsets_RecomputeAcrossPortraitAndLandscapeGeometry()
        {
            VoxelPreviewSafeAreaInsets portrait =
                VoxelPreviewController
                    .ComputeSafeAreaInsets(
                        new Rect(
                            0f,
                            90f,
                            1080f,
                            2220f),
                        1080f,
                        2400f,
                        800f,
                        1777.7778f);
            VoxelPreviewSafeAreaInsets landscape =
                VoxelPreviewController
                    .ComputeSafeAreaInsets(
                        new Rect(
                            90f,
                            0f,
                            2220f,
                            1080f),
                        2400f,
                        1080f,
                        1777.7778f,
                        800f);

            Assert.That(
                portrait.Bottom,
                Is.EqualTo(66.6667f)
                    .Within(0.001f));
            Assert.That(
                portrait.Top,
                Is.EqualTo(66.6667f)
                    .Within(0.001f));
            Assert.That(
                landscape.Left,
                Is.EqualTo(66.6667f)
                    .Within(0.001f));
            Assert.That(
                landscape.Right,
                Is.EqualTo(66.6667f)
                    .Within(0.001f));
        }

        private VoxelPreviewModel ValidModel(
            string id)
        {
            return new VoxelPreviewModel
            {
                Id = id,
                Kind = VoxelPreviewModelKind.Avatar,
                Assembly = _assembly,
                Animation = _animation,
                Poses = new[]
                {
                    new VoxelPreviewPose
                    {
                        Name = "Idle",
                        Loop = true
                    },
                    new VoxelPreviewPose
                    {
                        Name = "Attack",
                        Loop = false
                    }
                }
            };
        }

        private VoxelPreviewModel[] StructuralNavigationModels()
        {
            VoxelPreviewModel root = ValidModel("model.root");
            root.RootSockets = new[]
            {
                RootSocket(
                    "Socket.A.0",
                    "Prop",
                    "Any",
                    Choice("model.child-a", "Mount"),
                    Choice("model.child-b", "Mount")),
                RootSocket(
                    "Socket.B.0",
                    "Prop",
                    "Any",
                    Choice("model.child-a", "Mount"),
                    Choice("model.child-b", "Mount"))
            };
            VoxelPreviewModel childA = ValidModel("model.child-a");
            VoxelPreviewModel childB = ValidModel("model.child-b");
            childB.Poses = SingleIdlePose();
            var staticRoot = new VoxelPreviewModel
            {
                Id = "model.static-root",
                Kind = VoxelPreviewModelKind.Model,
                PoseAuthored = false,
                Assembly = _assembly,
                Poses = Array.Empty<VoxelPreviewPose>()
            };
            return new[] { root, childA, childB, staticRoot };
        }

        private static VoxelPreviewPartReference PartReference(
            string rootPartName,
            string rootPartAnchorFrame,
            string targetSocketFrame)
        {
            return new VoxelPreviewPartReference
            {
                RootPartName = rootPartName,
                RootPartAnchorFrame = rootPartAnchorFrame,
                TargetSocketFrame = targetSocketFrame
            };
        }

        private static VoxelAssemblyAsset CreateReferenceRootAssembly(
            Mesh mesh,
            bool includeLeftHand)
        {
            var parts = new System.Collections.Generic.List<VoxelAssemblyPart>
            {
                new VoxelAssemblyPart(
                    "Body", mesh, -1, Vector3.zero,
                    Quaternion.identity, Vector3.one),
                new VoxelAssemblyPart(
                    "Hand.Right", mesh, 0, Vector3.right,
                    Quaternion.identity, Vector3.one)
            };
            var sockets = new System.Collections.Generic.List<VoxelAssemblySocket>
            {
                new VoxelAssemblySocket(
                    "Equip.Hand.Right.0", 0, Vector3.right,
                    Quaternion.identity),
                new VoxelAssemblySocket(
                    "Hand.Right.Anchor", 1, Vector3.zero,
                    Quaternion.identity)
            };
            if (includeLeftHand)
            {
                parts.Add(new VoxelAssemblyPart(
                    "Hand.Left", mesh, 0, Vector3.left,
                    Quaternion.identity, Vector3.one));
                sockets.Add(new VoxelAssemblySocket(
                    "Hand.Left.Anchor", 2, Vector3.zero,
                    Quaternion.identity));
            }
            return VoxelAssemblyAsset.Create(
                "reference-root",
                16,
                parts.ToArray(),
                sockets.ToArray());
        }

        private static VoxelAssemblyAsset CreateReferenceChildAssembly(
            Mesh mesh,
            bool includeSecondaryGrip)
        {
            var sockets = new System.Collections.Generic.List<VoxelAssemblySocket>
            {
                new VoxelAssemblySocket(
                    "Mount", 0, Vector3.zero,
                    Quaternion.identity),
                new VoxelAssemblySocket(
                    "Grip.Primary", 0, Vector3.up,
                    Quaternion.identity)
            };
            if (includeSecondaryGrip)
            {
                sockets.Add(new VoxelAssemblySocket(
                    "Grip.Secondary", 0, Vector3.down,
                    Quaternion.identity));
            }
            return VoxelAssemblyAsset.Create(
                "reference-child",
                16,
                new[]
                {
                    new VoxelAssemblyPart(
                        "Item", mesh, -1, Vector3.zero,
                        Quaternion.identity, Vector3.one)
                },
                sockets.ToArray());
        }

        private static VoxelPreviewRootSocket RootSocket(
            string frame,
            string capability,
            string side,
            params VoxelPreviewSocketChoice[] choices)
        {
            return new VoxelPreviewRootSocket
            {
                Frame = frame,
                Capability = capability,
                Side = side,
                Choices = choices ??
                    Array.Empty<VoxelPreviewSocketChoice>()
            };
        }

        private static VoxelPreviewSocketChoice Choice(
            string modelId,
            string anchor)
        {
            return new VoxelPreviewSocketChoice
            {
                ChildModelId = modelId,
                ChildAnchorFrame = anchor
            };
        }

        private static VoxelAnimationClip ReferenceInfluenceClip(string name)
        {
            return new VoxelAnimationClip(
                name,
                1f,
                false,
                new[]
                {
                    new VoxelAnimationTrack(
                        0,
                        new VoxelVectorChannel(
                            VoxelAnimationInterpolation.Linear,
                            new[]
                            {
                                new VoxelVectorKey(0f, Vector3.zero),
                                new VoxelVectorKey(1f, Vector3.right * 4f)
                            }),
                        rotation: null,
                        scale: null)
                },
                new VoxelScalarChannel(
                    VoxelAnimationInterpolation.Linear,
                    new[]
                    {
                        new VoxelScalarKey(0f, 1f),
                        new VoxelScalarKey(0.5f, 0f),
                        new VoxelScalarKey(1f, 1f)
                    }));
        }

        private static VoxelAnimationTrack[] StaticTracks()
        {
            return new[]
            {
                new VoxelAnimationTrack(
                    0,
                    position: null,
                    rotation: null,
                    scale: null)
            };
        }

        private static VoxelPreviewPose[] SingleIdlePose()
        {
            return new[]
            {
                new VoxelPreviewPose
                {
                    Name = "Idle",
                    Loop = true
                }
            };
        }

        private static Mesh CreateBoundsMesh(Bounds bounds)
        {
            var mesh = new Mesh
            {
                name = "reviewer-bounds"
            };
            Vector3 min = bounds.min;
            Vector3 max = bounds.max;
            mesh.vertices = new[]
            {
                new Vector3(min.x, min.y, min.z),
                new Vector3(max.x, min.y, min.z),
                new Vector3(min.x, max.y, max.z),
                new Vector3(max.x, max.y, max.z)
            };
            mesh.triangles = new[]
            {
                0, 2, 1,
                1, 2, 3
            };
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AssertVectorNear(
            Vector3 expected,
            Vector3 actual)
        {
            Assert.That(
                actual.x,
                Is.EqualTo(expected.x).Within(0.0001f));
            Assert.That(
                actual.y,
                Is.EqualTo(expected.y).Within(0.0001f));
            Assert.That(
                actual.z,
                Is.EqualTo(expected.z).Within(0.0001f));
        }

        private static void DestroyImmediate(UnityEngine.Object value)
        {
            if (value != null)
                UnityEngine.Object.DestroyImmediate(value);
        }
    }
}
