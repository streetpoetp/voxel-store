using System;
using Hero.Voxel.Runtime.Animation;
using Hero.Voxel.Runtime.Assets;
using Hero.Voxel.Render.Runtime.Unity;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace VoxelStore.Preview.Runtime.Tests
{
    public sealed class RuntimeModelReviewerTests
    {
        private Mesh _mesh;
        private VoxelAssemblyAsset _assembly;
        private VoxelAnimationAsset _animation;
        private RuntimeModelReviewerCatalog _catalog;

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
                Array.Empty<VoxelAssemblySocket>());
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
                    RuntimeModelReviewerCatalog>();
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
        public void Catalog_RejectsMissingBakedReferences()
        {
            RuntimeReviewerModel model =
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
            RuntimeReviewerModel model =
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
        public void Navigation_WrapsManualModelAndClipSelection()
        {
            var navigation =
                new RuntimeReviewerNavigation(
                    new[] { 2, 3 });

            Assert.AreEqual(
                RuntimeReviewerAdvanceResult.ModelChanged,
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
        public void Navigation_LoopAdvancesAfterTwoCycles()
        {
            var navigation =
                new RuntimeReviewerNavigation(
                    new[] { 2 });

            Assert.AreEqual(
                RuntimeReviewerAdvanceResult.None,
                navigation.AdvanceAutoplay(
                    1.99f,
                    1f,
                    true));
            Assert.AreEqual(
                RuntimeReviewerAdvanceResult.PoseChanged,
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
                new RuntimeReviewerNavigation(
                    new[] { 2 });

            Assert.AreEqual(
                RuntimeReviewerAdvanceResult.None,
                navigation.AdvanceAutoplay(
                    0.89f,
                    0.5f,
                    false));
            Assert.AreEqual(
                RuntimeReviewerAdvanceResult.PoseChanged,
                navigation.AdvanceAutoplay(
                    0.01f,
                    0.5f,
                    false));
        }

        [Test]
        public void Navigation_LastClipHonorsAutoNextModelToggle()
        {
            var navigation =
                new RuntimeReviewerNavigation(
                    new[] { 1, 1 });
            navigation.AutoNextModel = false;

            Assert.AreEqual(
                RuntimeReviewerAdvanceResult.PoseChanged,
                navigation.AdvanceAutoplay(
                    2f,
                    1f,
                    true));
            Assert.AreEqual(0, navigation.ModelIndex);

            navigation.AutoNextModel = true;
            Assert.AreEqual(
                RuntimeReviewerAdvanceResult.ModelChanged,
                navigation.AdvanceAutoplay(
                    2f,
                    1f,
                    true));
            Assert.AreEqual(1, navigation.ModelIndex);
        }

        [Test]
        public void Navigation_DisabledAutoplayDoesNotAdvance()
        {
            var navigation =
                new RuntimeReviewerNavigation(
                    new[] { 2 })
                {
                    AutoplayPoses = false
                };

            Assert.AreEqual(
                RuntimeReviewerAdvanceResult.None,
                navigation.AdvanceAutoplay(
                    100f,
                    1f,
                    true));
            Assert.AreEqual(0, navigation.PoseIndex);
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

                RuntimeReviewerModel avatarModel =
                    new RuntimeReviewerModel
                    {
                        Id = "avatar.focus",
                        Kind = RuntimeReviewerModelKind.Avatar,
                        Assembly = avatarAssembly,
                        Animation = avatarAnimation,
                        Poses = SingleIdlePose()
                    };
                RuntimeReviewerModel equipmentModel =
                    new RuntimeReviewerModel
                    {
                        Id = "equipment.focus",
                        Kind = RuntimeReviewerModelKind.Equipment,
                        Assembly = equipmentAssembly,
                        Animation = equipmentAnimation,
                        Poses = SingleIdlePose(),
                        Holder = new RuntimeReviewerHolder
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
                    new RuntimeModelReviewerSession(world);

                session.Load(
                    avatarModel,
                    RuntimeReviewerContext.Mounted);
                Assert.AreEqual(
                    8,
                    session.ReferenceMetrics.VoxelsPerUnit);
                AssertVectorNear(
                    new Vector3(2f, 2f, 2f),
                    session.ReferenceMetrics.Size);

                session.Load(
                    equipmentModel,
                    RuntimeReviewerContext.Mounted);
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
                    RuntimeReviewerContext.Isolated);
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
                RuntimeReviewerModel model =
                    new RuntimeReviewerModel
                    {
                        Id = "avatar.floating",
                        Kind = RuntimeReviewerModelKind.Avatar,
                        Assembly = assembly,
                        Animation = animation,
                        Poses = new[]
                        {
                            new RuntimeReviewerPose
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
                    new RuntimeModelReviewerSession(world);
                session.Load(
                    model,
                    RuntimeReviewerContext.Mounted);
                RuntimeReviewerReferenceMetrics neutral =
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
                RuntimeReviewerSpatialReference reference =
                    root.AddComponent<
                        RuntimeReviewerSpatialReference>();
                Shader shader =
                    Shader.Find(
                        "VoxelStore/ReviewerSpatialReference");
                Assert.That(shader, Is.Not.Null);
                reference.SetShader(shader);

                var envelope =
                    new Bounds(
                        new Vector3(1f, 1f, -2f),
                        new Vector3(6f, 2f, 4f));
                var metrics =
                    new RuntimeReviewerReferenceMetrics(
                        new Bounds(
                            new Vector3(0f, 1f, 0f),
                            new Vector3(1f, 2f, 1f)),
                        8);
                reference.Configure(
                    envelope,
                    metrics);

                Assert.AreEqual(
                    1f,
                    RuntimeReviewerSpatialReference.MajorCadence);
                Assert.AreEqual(
                    0.25f,
                    RuntimeReviewerSpatialReference.MinorCadence);
                Assert.AreEqual(
                    0f,
                    RuntimeReviewerSpatialReference.ReferencePlaneY);
                Assert.AreEqual(
                    6f,
                    reference.BoardHalfExtent);
                AssertVectorNear(
                    Vector3.right,
                    RuntimeReviewerSpatialReference.WorldRight);
                AssertVectorNear(
                    Vector3.up,
                    RuntimeReviewerSpatialReference.WorldUp);
                AssertVectorNear(
                    Vector3.back,
                    RuntimeReviewerSpatialReference.WorldForward);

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
        public void SpatialReference_RebuildsAndDisposesOwnedResources()
        {
            var root =
                new GameObject("reviewer-spatial-reference-disposal");
            VoxelRenderWorld world =
                root.AddComponent<VoxelRenderWorld>();
            world.Initialize();
            RuntimeReviewerSpatialReference reference =
                root.AddComponent<
                    RuntimeReviewerSpatialReference>();
            reference.SetShader(
                Shader.Find(
                    "VoxelStore/ReviewerSpatialReference"));
            var metrics =
                new RuntimeReviewerReferenceMetrics(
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
                    RuntimeReviewerSpatialReference
                        .TryProjectWorldPoint(
                            camera,
                            Vector3.zero,
                            out Vector2 origin));
                Assert.That(origin.x, Is.InRange(0f, 1f));
                Assert.That(origin.y, Is.InRange(0f, 1f));
                Assert.IsFalse(
                    RuntimeReviewerSpatialReference
                        .TryProjectWorldPoint(
                            camera,
                            camera.transform.position -
                            camera.transform.forward,
                            out _));
                Assert.IsFalse(
                    RuntimeReviewerSpatialReference
                        .TryProjectWorldPoint(
                            camera,
                            new Vector3(1000f, 0f, 0f),
                            out _));

                Vector2 before =
                    RuntimeReviewerSpatialReference
                        .ProjectWorldDirection(
                            camera,
                            RuntimeReviewerSpatialReference.WorldRight);
                camera.transform.rotation =
                    Quaternion.Euler(
                        camera.transform.eulerAngles +
                        new Vector3(0f, 45f, 0f));
                Vector2 after =
                    RuntimeReviewerSpatialReference
                        .ProjectWorldDirection(
                            camera,
                            RuntimeReviewerSpatialReference.WorldRight);
                Assert.That(
                    Vector2.Distance(before, after),
                    Is.GreaterThan(0.05f));

                Vector2 perspective =
                    RuntimeReviewerSpatialReference
                        .ProjectWorldDirection(
                            camera,
                            RuntimeReviewerSpatialReference.WorldUp);
                camera.orthographic = true;
                Vector2 orthographic =
                    RuntimeReviewerSpatialReference
                        .ProjectWorldDirection(
                            camera,
                            RuntimeReviewerSpatialReference.WorldUp);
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
            RuntimeReviewerGameStage stage =
                root.AddComponent<
                    RuntimeReviewerGameStage>();
            Shader shader =
                Shader.Find(
                    "VoxelStore/ReviewerGameStage");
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
                    RuntimeReviewerGameStage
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
                    RuntimeReviewerGameStage
                        .KeyLightIntensity,
                    keyLight.intensity);
                Assert.That(
                    Quaternion.Angle(
                        Quaternion.Euler(
                            RuntimeReviewerGameStage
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
            RuntimeReviewerGameStage stage =
                root.AddComponent<
                    RuntimeReviewerGameStage>();
            stage.SetShader(
                Shader.Find(
                    "VoxelStore/ReviewerGameStage"));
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
            RuntimeReviewerSafeAreaInsets insets =
                RuntimeModelReviewerController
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
            RuntimeReviewerSafeAreaInsets zero =
                RuntimeModelReviewerController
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

            RuntimeReviewerSafeAreaInsets invalid =
                RuntimeModelReviewerController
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
            RuntimeReviewerSafeAreaInsets portrait =
                RuntimeModelReviewerController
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
            RuntimeReviewerSafeAreaInsets landscape =
                RuntimeModelReviewerController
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
        public void InteractionDeckBudget_IsFortyPercentOfUsablePanelHeight()
        {
            var insets =
                new RuntimeReviewerSafeAreaInsets(
                    20f,
                    60f,
                    20f,
                    40f);
            Assert.That(
                RuntimeModelReviewerController
                    .ComputeInteractionDeckMaxHeight(
                        1600f,
                        insets),
                Is.EqualTo(600f)
                    .Within(0.0001f));
            Assert.That(
                RuntimeModelReviewerController
                    .ComputeInteractionDeckMaxHeight(
                        800f,
                        new RuntimeReviewerSafeAreaInsets(
                            60f,
                            20f,
                            60f,
                            20f)),
                Is.EqualTo(304f)
                    .Within(0.0001f));
        }

        private RuntimeReviewerModel ValidModel(
            string id)
        {
            return new RuntimeReviewerModel
            {
                Id = id,
                Kind = RuntimeReviewerModelKind.Avatar,
                Assembly = _assembly,
                Animation = _animation,
                Poses = new[]
                {
                    new RuntimeReviewerPose
                    {
                        Name = "Idle",
                        Loop = true
                    },
                    new RuntimeReviewerPose
                    {
                        Name = "Attack",
                        Loop = false
                    }
                }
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

        private static RuntimeReviewerPose[] SingleIdlePose()
        {
            return new[]
            {
                new RuntimeReviewerPose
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
