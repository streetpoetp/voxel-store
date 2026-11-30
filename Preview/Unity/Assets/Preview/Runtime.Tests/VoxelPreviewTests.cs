using System;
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
            Assert.IsTrue(model.SupportsIsolatedContext);
            Assert.IsFalse(model.SupportsMountedContext);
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
                focus.Load(model, VoxelPreviewContext.Isolated);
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
        public void Catalog_ValidatesFocusedTriangleCountAndPrimaryWeaponChoices()
        {
            VoxelPreviewModel model = ValidModel("avatar.a");
            model.BakedTriangleCount = 1234;
            model.MountedEquipment = new[]
            {
                WeaponBinding("equipment.default")
            };
            model.PrimaryWeaponChoices = new[]
            {
                WeaponBinding("equipment.default"),
                WeaponBinding("equipment.alternate")
            };
            _catalog.Configure("plan-weapons", new[] { model });

            Assert.DoesNotThrow(_catalog.Validate);
            Assert.AreEqual(1234, model.BakedTriangleCount);
            Assert.AreEqual(2, model.PrimaryWeaponChoices.Length);
            Assert.AreEqual(
                model.MountedEquipment[0].Id,
                model.PrimaryWeaponChoices[0].Id);
        }

        [Test]
        public void Catalog_AllowsAvatarWithoutPrimaryWeaponChoices()
        {
            VoxelPreviewModel model = ValidModel("avatar.unarmed");
            model.PrimaryWeaponChoices =
                Array.Empty<VoxelPreviewMountedEquipment>();
            _catalog.Configure("plan-unarmed", new[] { model });

            Assert.DoesNotThrow(_catalog.Validate);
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
        public void Catalog_RejectsDuplicatePrimaryWeaponChoices()
        {
            VoxelPreviewModel model = ValidModel("avatar.a");
            model.MountedEquipment = new[]
            {
                WeaponBinding("equipment.default")
            };
            model.PrimaryWeaponChoices = new[]
            {
                WeaponBinding("equipment.default"),
                WeaponBinding("equipment.default")
            };
            _catalog.Configure("plan-weapons", new[] { model });

            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(_catalog.Validate);
            StringAssert.Contains("primary weapon choice", exception.Message);
        }

        [Test]
        public void Catalog_RejectsPrimaryWeaponChoiceThatDoesNotStartWithMountedDefault()
        {
            VoxelPreviewModel model = ValidModel("avatar.a");
            model.MountedEquipment = new[]
            {
                WeaponBinding("equipment.default")
            };
            model.PrimaryWeaponChoices = new[]
            {
                WeaponBinding("equipment.alternate")
            };
            _catalog.Configure("plan-weapons", new[] { model });

            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(_catalog.Validate);
            StringAssert.Contains(
                "deterministic mounted default",
                exception.Message);
        }

        [Test]
        public void GridPresenter_MapsRootCarriedAndStandaloneInstancesToGridEntries()
        {
            VoxelPreviewModel avatar =
                ValidModel("avatar.a");
            avatar.MountedEquipment =
                new[]
                {
                    new VoxelPreviewMountedEquipment
                    {
                        Id = "equipment.b",
                        ParentSocket =
                            "Equip.Hand.Right.0",
                        Assembly = _assembly,
                        Animation = _animation
                    }
                };
            VoxelPreviewModel equipment =
                ValidModel("equipment.b");
            equipment.Kind =
                VoxelPreviewModelKind.Equipment;
            equipment.Holder = null;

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
                Assert.AreEqual(
                    1,
                    presenter.CarriedEquipmentCount);
                Assert.AreEqual(
                    3,
                    presenter.RenderInstanceCount);
                Assert.AreEqual(
                    3,
                    presenter.Tracks.Count);
                Assert.AreEqual(
                    3,
                    world.InstanceCount);
                Assert.AreEqual(
                    0,
                    VoxelPreviewGridLayout
                        .CountXZOverlaps(
                            presenter.WorldBounds));
                Assert.AreEqual(
                    0,
                    root.GetComponentsInChildren<Collider>(
                        true).Length);

                Assert.IsTrue(
                    presenter.TryGetModelId(
                        presenter.Instances[0],
                        out string rootId));
                Assert.AreEqual(
                    "avatar.a",
                    rootId);
                Assert.IsTrue(
                    presenter.TryGetModelId(
                        presenter.Instances[1],
                        out string carriedId));
                Assert.AreEqual(
                    "avatar.a",
                    carriedId);
                Assert.IsTrue(
                    presenter.TryGetModelId(
                        presenter.Instances[2],
                        out string standaloneId));
                Assert.AreEqual(
                    "equipment.b",
                    standaloneId);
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
        public void Navigation_SelectModelResetsPoseAndClock()
        {
            var navigation =
                new VoxelPreviewFocusNavigation(
                    new[] { 2, 3 });
            navigation.MovePose(1);
            navigation.AdvanceAutoplay(
                0.25f,
                1f,
                true);

            navigation.SelectModel(1);

            Assert.AreEqual(1, navigation.ModelIndex);
            Assert.AreEqual(0, navigation.PoseIndex);
            Assert.AreEqual(0f, navigation.PoseElapsed);
        }

        [Test]
        public void Navigation_StaticModelAllowsZeroPosesAndAutoNextsIndependently()
        {
            var navigation = new VoxelPreviewFocusNavigation(
                new[] { 0, 2 });

            Assert.IsFalse(navigation.HasPoses);
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.None,
                navigation.MovePose(1));
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.None,
                navigation.AdvanceStatic(1.99f));
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.AdvanceStatic(0.01f));
            Assert.AreEqual(1, navigation.ModelIndex);
            Assert.IsTrue(navigation.HasPoses);

            navigation.SelectModel(0);
            navigation.AutoNextModel = false;
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.None,
                navigation.AdvanceStatic(100f));
            Assert.AreEqual(0, navigation.ModelIndex);
        }

        [Test]
        public void GridSelectionDragThresholdSeparatesTapFromCameraGesture()
        {
            Vector2 start = new Vector2(10f, 10f);
            Assert.IsFalse(
                VoxelPreviewController
                    .ExceedsGridSelectionDrag(
                        start,
                        new Vector2(16f, 10f)));
            Assert.IsTrue(
                VoxelPreviewController
                    .ExceedsGridSelectionDrag(
                        start,
                        new Vector2(16.1f, 10f)));
        }

        [Test]
        public void Navigation_WrapsManualModelAndClipSelection()
        {
            var navigation =
                new VoxelPreviewFocusNavigation(
                    new[] { 2, 3 });

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.MoveModel(-1));
            Assert.AreEqual(1, navigation.ModelIndex);
            Assert.AreEqual(0, navigation.PoseIndex);

            navigation.MovePose(-1);
            Assert.AreEqual(2, navigation.PoseIndex);
            navigation.MoveModel(1);
            Assert.AreEqual(0, navigation.ModelIndex);
            Assert.AreEqual(0, navigation.PoseIndex);
        }

        [Test]
        public void Navigation_WrapsWeaponsAndResetsSelectionWithoutChangingAutoModes()
        {
            var navigation =
                new VoxelPreviewFocusNavigation(
                    new[] { 2, 1 },
                    new[] { 3, 2 })
                {
                    ModelAuto = true,
                    PoseAuto = false,
                    WeaponAuto = true
                };

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.WeaponChanged,
                navigation.MoveWeapon(-1));
            Assert.AreEqual(2, navigation.WeaponIndex);

            navigation.MovePose(1);
            navigation.SelectModel(1);
            Assert.AreEqual(1, navigation.ModelIndex);
            Assert.AreEqual(0, navigation.PoseIndex);
            Assert.AreEqual(0, navigation.WeaponIndex);
            Assert.IsTrue(navigation.ModelAuto);
            Assert.IsFalse(navigation.PoseAuto);
            Assert.IsTrue(navigation.WeaponAuto);

            navigation.MoveWeapon(1);
            Assert.AreEqual(1, navigation.WeaponIndex);
            navigation.MoveModel(1);
            Assert.AreEqual(0, navigation.ModelIndex);
            Assert.AreEqual(0, navigation.PoseIndex);
            Assert.AreEqual(0, navigation.WeaponIndex);
        }

        [Test]
        public void NavigationResult_AutoFitsModelButNotWeaponChange()
        {
            Assert.IsTrue(
                VoxelPreviewController
                    .NavigationResultRequestsAutoFit(
                        VoxelPreviewAdvanceResult.ModelChanged));
            Assert.IsFalse(
                VoxelPreviewController
                    .NavigationResultRequestsAutoFit(
                        VoxelPreviewAdvanceResult.WeaponChanged));
            Assert.IsFalse(
                VoxelPreviewController
                    .NavigationResultRequestsAutoFit(
                        VoxelPreviewAdvanceResult.PoseChanged));
        }

        [Test]
        public void TextFitInvalidation_OnlyChangesOnTextOrGeometry()
        {
            Assert.IsFalse(
                VoxelPreviewController.TextFitInputsChanged(
                    "avatar.foundation-guard-01",
                    240f,
                    "avatar.foundation-guard-01",
                    240f));
            Assert.IsFalse(
                VoxelPreviewController.TextFitInputsChanged(
                    "avatar.foundation-guard-01",
                    240.2f,
                    "avatar.foundation-guard-01",
                    240f));
            Assert.IsTrue(
                VoxelPreviewController.TextFitInputsChanged(
                    "avatar.foundation-guard-02",
                    240f,
                    "avatar.foundation-guard-01",
                    240f));
            Assert.IsTrue(
                VoxelPreviewController.TextFitInputsChanged(
                    "avatar.foundation-guard-01",
                    239f,
                    "avatar.foundation-guard-01",
                    240f));
        }

        [Test]
        public void CompactRows_OnlyAppearWhenTheirReviewDimensionApplies()
        {
            VoxelPreviewModel avatar = ValidModel("avatar.a");
            Assert.IsTrue(
                VoxelPreviewController.IsPoseRowApplicable(
                    false,
                    avatar));
            Assert.IsFalse(
                VoxelPreviewController.IsWeaponRowApplicable(
                    false,
                    avatar));

            avatar.PrimaryWeaponChoices = new[]
            {
                WeaponBinding("equipment.default")
            };
            Assert.IsTrue(
                VoxelPreviewController.IsWeaponRowApplicable(
                    false,
                    avatar));

            var staticModel = new VoxelPreviewModel
            {
                Id = "model.static",
                Kind = VoxelPreviewModelKind.Model,
                PoseAuthored = false,
                Assembly = _assembly,
                Poses = Array.Empty<VoxelPreviewPose>()
            };
            Assert.IsFalse(
                VoxelPreviewController.IsPoseRowApplicable(
                    false,
                    staticModel));
            Assert.IsFalse(
                VoxelPreviewController.IsWeaponRowApplicable(
                    false,
                    staticModel));
            Assert.IsFalse(
                VoxelPreviewController.IsPoseRowApplicable(
                    true,
                    avatar));
            Assert.IsFalse(
                VoxelPreviewController.IsWeaponRowApplicable(
                    true,
                    avatar));
        }

        [Test]
        public void Navigation_LoopAdvancesAfterTwoCycles()
        {
            var navigation =
                new VoxelPreviewFocusNavigation(
                    new[] { 2 });

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.None,
                navigation.AdvanceAutoplay(
                    1.99f,
                    1f,
                    true));
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.PoseChanged,
                navigation.AdvanceAutoplay(
                    0.01f,
                    1f,
                    true));
            Assert.AreEqual(1, navigation.PoseIndex);
        }

        [Test]
        public void Navigation_NonLoopHoldsTerminalPoseBeforeAdvance()
        {
            var navigation =
                new VoxelPreviewFocusNavigation(
                    new[] { 2 });

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.None,
                navigation.AdvanceAutoplay(
                    0.89f,
                    0.5f,
                    false));
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.PoseChanged,
                navigation.AdvanceAutoplay(
                    0.01f,
                    0.5f,
                    false));
        }

        [Test]
        public void Navigation_LastClipHonorsAutoNextModelToggle()
        {
            var navigation =
                new VoxelPreviewFocusNavigation(
                    new[] { 1, 1 });
            navigation.AutoNextModel = false;

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.PoseChanged,
                navigation.AdvanceAutoplay(
                    2f,
                    1f,
                    true));
            Assert.AreEqual(0, navigation.ModelIndex);

            navigation.AutoNextModel = true;
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.AdvanceAutoplay(
                    2f,
                    1f,
                    true));
            Assert.AreEqual(1, navigation.ModelIndex);
        }

        [Test]
        public void Navigation_AllAutoCarriesPoseToWeaponToModel()
        {
            var navigation = new VoxelPreviewFocusNavigation(
                new[] { 2, 1 },
                new[] { 2, 1 })
            {
                ModelAuto = true,
                PoseAuto = true,
                WeaponAuto = true
            };

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.PoseChanged,
                navigation.AdvanceAuto(2f, 1f, true));
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.WeaponChanged,
                navigation.AdvanceAuto(2f, 1f, true));
            navigation.AdvanceAuto(2f, 1f, true);
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.AdvanceAuto(2f, 1f, true));
            Assert.AreEqual(1, navigation.ModelIndex);
            Assert.AreEqual(0, navigation.PoseIndex);
            Assert.AreEqual(0, navigation.WeaponIndex);
        }

        [Test]
        public void Navigation_PoseOnlyAutoWrapsWithoutOuterChanges()
        {
            var navigation = new VoxelPreviewFocusNavigation(
                new[] { 2 },
                new[] { 2 })
            {
                ModelAuto = false,
                PoseAuto = true,
                WeaponAuto = false
            };

            navigation.AdvanceAuto(2f, 1f, true);
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.PoseChanged,
                navigation.AdvanceAuto(2f, 1f, true));
            Assert.AreEqual(0, navigation.ModelIndex);
            Assert.AreEqual(0, navigation.PoseIndex);
            Assert.AreEqual(0, navigation.WeaponIndex);
        }

        [Test]
        public void Navigation_WeaponOnlyAutoUsesStableHold()
        {
            var navigation = new VoxelPreviewFocusNavigation(
                new[] { 2 },
                new[] { 2 })
            {
                ModelAuto = false,
                PoseAuto = false,
                WeaponAuto = true
            };

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.WeaponChanged,
                navigation.AdvanceAuto(2f, 1f, true));
            Assert.AreEqual(1, navigation.WeaponIndex);
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.WeaponChanged,
                navigation.AdvanceAuto(2f, 1f, true));
            Assert.AreEqual(0, navigation.WeaponIndex);
        }

        [Test]
        public void Navigation_ModelOnlyAutoUsesStableHold()
        {
            var navigation = new VoxelPreviewFocusNavigation(
                new[] { 2, 2 },
                new[] { 2, 2 })
            {
                ModelAuto = true,
                PoseAuto = false,
                WeaponAuto = false
            };

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.AdvanceAuto(2f, 1f, true));
            Assert.AreEqual(1, navigation.ModelIndex);
        }

        [Test]
        public void Navigation_PoseAndModelAutoSkipsManualWeapon()
        {
            var navigation = new VoxelPreviewFocusNavigation(
                new[] { 1, 1 },
                new[] { 3, 3 })
            {
                ModelAuto = true,
                PoseAuto = true,
                WeaponAuto = false
            };

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.AdvanceAuto(2f, 1f, true));
            Assert.AreEqual(1, navigation.ModelIndex);
            Assert.AreEqual(0, navigation.WeaponIndex);
        }

        [Test]
        public void Navigation_WeaponAndModelAutoCarriesAfterWeaponWrap()
        {
            var navigation = new VoxelPreviewFocusNavigation(
                new[] { 2, 2 },
                new[] { 2, 1 })
            {
                ModelAuto = true,
                PoseAuto = false,
                WeaponAuto = true
            };

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.WeaponChanged,
                navigation.AdvanceAuto(2f, 1f, true));
            Assert.AreEqual(
                VoxelPreviewAdvanceResult.ModelChanged,
                navigation.AdvanceAuto(2f, 1f, true));
            Assert.AreEqual(1, navigation.ModelIndex);
            Assert.AreEqual(0, navigation.WeaponIndex);
        }

        [Test]
        public void Navigation_DisabledAutoplayDoesNotAdvance()
        {
            var navigation =
                new VoxelPreviewFocusNavigation(
                    new[] { 2 })
                {
                    AutoplayPoses = false
                };

            Assert.AreEqual(
                VoxelPreviewAdvanceResult.None,
                navigation.AdvanceAutoplay(
                    100f,
                    1f,
                    true));
            Assert.AreEqual(0, navigation.PoseIndex);
        }

        [Test]
        public void Session_LoadAvatarOverridesPrimaryWeaponAndPreservesOtherBindings()
        {
            VoxelPreviewModel model = ValidModel("avatar.weapon-swap");
            model.MountedEquipment = new[]
            {
                WeaponBinding("equipment.default"),
                WeaponBinding("equipment.offhand")
            };
            VoxelPreviewMountedEquipment alternate =
                WeaponBinding("equipment.alternate");

            var root = new GameObject("reviewer-weapon-swap");
            try
            {
                VoxelRenderWorld world =
                    root.AddComponent<VoxelRenderWorld>();
                using var presenter =
                    new VoxelPreviewFocusPresenter(world);
                presenter.Load(
                    model,
                    VoxelPreviewContext.Mounted,
                    alternate);

                Assert.AreEqual(
                    "equipment.alternate",
                    presenter.PrimaryWeaponId);
                Assert.AreEqual(2, presenter.BindingCount);
                Assert.IsTrue(presenter.HasReferenceMetrics);
                Assert.AreEqual(
                    _assembly.VoxelsPerUnit,
                    presenter.ReferenceMetrics.VoxelsPerUnit);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        [Test]
        public void Session_CapturesFocusedMetricsForAvatarMountedAndIsolatedEquipment()
        {
            Mesh avatarMesh = CreateBoundsMesh(
                new Bounds(
                    new Vector3(0f, 1f, 0f),
                    new Vector3(2f, 2f, 2f)));
            Mesh equipmentMesh = CreateBoundsMesh(
                new Bounds(
                    new Vector3(0f, 0.5f, 0f),
                    new Vector3(0.5f, 1f, 0.25f)));
            VoxelAssemblyAsset avatarAssembly = null;
            VoxelAnimationAsset avatarAnimation = null;
            VoxelAssemblyAsset equipmentAssembly = null;
            VoxelAnimationAsset equipmentAnimation = null;
            GameObject root = null;
            try
            {
                avatarAssembly = VoxelAssemblyAsset.Create(
                    "avatar-holder",
                    8,
                    new[]
                    {
                        new VoxelAssemblyPart(
                            "Body",
                            avatarMesh,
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
                            new Vector3(3f, 1f, 0f),
                            Quaternion.Euler(0f, 90f, 0f))
                    });
                equipmentAssembly = VoxelAssemblyAsset.Create(
                    "equipment-focus",
                    12,
                    new[]
                    {
                        new VoxelAssemblyPart(
                            "Item",
                            equipmentMesh,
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
                avatarAnimation = VoxelAnimationAsset.Create(
                    avatarAssembly,
                    new[]
                    {
                        new VoxelAnimationClip(
                            "Idle",
                            1f,
                            true,
                            StaticTracks())
                    });
                equipmentAnimation = VoxelAnimationAsset.Create(
                    equipmentAssembly,
                    new[]
                    {
                        new VoxelAnimationClip(
                            "Idle",
                            1f,
                            true,
                            StaticTracks())
                    });

                VoxelPreviewModel avatarModel =
                    new VoxelPreviewModel
                    {
                        Id = "avatar.focus",
                        Kind = VoxelPreviewModelKind.Avatar,
                        Assembly = avatarAssembly,
                        Animation = avatarAnimation,
                        Poses = SingleIdlePose()
                    };
                VoxelPreviewModel equipmentModel =
                    new VoxelPreviewModel
                    {
                        Id = "equipment.focus",
                        Kind = VoxelPreviewModelKind.Equipment,
                        Assembly = equipmentAssembly,
                        Animation = equipmentAnimation,
                        Poses = SingleIdlePose(),
                        Holder = new VoxelPreviewHolder
                        {
                            Id = "avatar-holder",
                            ParentSocket = "Equip.Hand.Right.0",
                            Assembly = avatarAssembly,
                            Animation = avatarAnimation
                        }
                    };

                root = new GameObject("reviewer-reference-metrics");
                VoxelRenderWorld world =
                    root.AddComponent<VoxelRenderWorld>();
                using var session =
                    new VoxelPreviewFocusPresenter(world);

                session.Load(
                    avatarModel,
                    VoxelPreviewContext.Mounted);
                Assert.AreEqual(
                    8,
                    session.ReferenceMetrics.VoxelsPerUnit);
                AssertVectorNear(
                    new Vector3(2f, 2f, 2f),
                    session.ReferenceMetrics.Size);

                session.Load(
                    equipmentModel,
                    VoxelPreviewContext.Mounted);
                Bounds composition = session.GetWorldBounds();
                Assert.AreEqual(
                    12,
                    session.ReferenceMetrics.VoxelsPerUnit);
                AssertVectorNear(
                    new Vector3(0.5f, 1f, 0.25f),
                    session.ReferenceMetrics.Size);
                Assert.That(
                    composition.size.x,
                    Is.GreaterThan(
                        session.ReferenceMetrics.Size.x));

                session.Load(
                    equipmentModel,
                    VoxelPreviewContext.Isolated);
                Assert.AreEqual(
                    12,
                    session.ReferenceMetrics.VoxelsPerUnit);
                AssertVectorNear(
                    new Vector3(0.5f, 1f, 0.25f),
                    session.ReferenceMetrics.Size);
            }
            finally
            {
                if (root != null)
                    UnityEngine.Object.DestroyImmediate(root);
                DestroyImmediate(equipmentAnimation);
                DestroyImmediate(avatarAnimation);
                DestroyImmediate(equipmentAssembly);
                DestroyImmediate(avatarAssembly);
                DestroyImmediate(equipmentMesh);
                DestroyImmediate(avatarMesh);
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
                session.Load(
                    model,
                    VoxelPreviewContext.Mounted);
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

        [Test]
        public void InteractionDeckBudget_IsTwentyFivePercentOfUsablePanelHeight()
        {
            var insets =
                new VoxelPreviewSafeAreaInsets(
                    20f,
                    60f,
                    20f,
                    40f);
            Assert.That(
                VoxelPreviewController
                    .ComputeInteractionDeckMaxHeight(
                        1600f,
                        insets),
                Is.EqualTo(375f)
                    .Within(0.0001f));
            Assert.That(
                VoxelPreviewController
                    .ComputeInteractionDeckMaxHeight(
                        800f,
                        new VoxelPreviewSafeAreaInsets(
                            60f,
                            20f,
                            60f,
                            20f)),
                Is.EqualTo(190f)
                    .Within(0.0001f));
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

        private VoxelPreviewMountedEquipment WeaponBinding(
            string id)
        {
            return new VoxelPreviewMountedEquipment
            {
                Id = id,
                ParentSocket = "Equip.Hand.Right.0",
                ChildAnchor = "Mount",
                Assembly = _assembly,
                Animation = _animation
            };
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
