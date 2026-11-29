using System;
using Hero.Voxel.Runtime.Animation;
using Hero.Voxel.Runtime.Assets;
using NUnit.Framework;
using UnityEngine;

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
        public void Catalog_ValidatesExactBakedClipsAndLoopFlags()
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
            model.Clips[0].Loop = false;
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
            Assert.AreEqual(0, navigation.ClipIndex);

            navigation.MoveClip(-1);
            Assert.AreEqual(2, navigation.ClipIndex);
            navigation.MoveModel(1);
            Assert.AreEqual(0, navigation.ModelIndex);
            Assert.AreEqual(0, navigation.ClipIndex);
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
                RuntimeReviewerAdvanceResult.ClipChanged,
                navigation.AdvanceAutoplay(
                    0.01f,
                    1f,
                    true));
            Assert.AreEqual(1, navigation.ClipIndex);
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
                RuntimeReviewerAdvanceResult.ClipChanged,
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
                RuntimeReviewerAdvanceResult.ClipChanged,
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
                    AutoplayClips = false
                };

            Assert.AreEqual(
                RuntimeReviewerAdvanceResult.None,
                navigation.AdvanceAutoplay(
                    100f,
                    1f,
                    true));
            Assert.AreEqual(0, navigation.ClipIndex);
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
                Clips = new[]
                {
                    new RuntimeReviewerClip
                    {
                        Name = "Idle",
                        Loop = true
                    },
                    new RuntimeReviewerClip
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
    }
}
