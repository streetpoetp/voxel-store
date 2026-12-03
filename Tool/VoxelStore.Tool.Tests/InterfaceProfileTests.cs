using Hero.Voxel.Tool;
using VoxelStore.Tool;

internal static class InterfaceProfileTests
{
    internal static void Run(string repositoryRoot)
    {
        InterfaceProfilePolicy policy =
            InterfaceProfilePolicy.Load(repositoryRoot);
        Require(
            policy.Profiles.Keys.OrderBy(x => x, StringComparer.Ordinal)
                .SequenceEqual(
                    new[]
                    {
                        "combat.handheld-holder.v1",
                        "combat.handheld-item.v1",
                        "combat.rigid-holder.v1"
                    },
                    StringComparer.Ordinal),
            "interface registry must expose exactly the approved existing combat contracts");

        VerifyHandheldHolder(policy);
        VerifyRigidHolder(policy);
        VerifyHandheldItem(policy);
        VerifyProfilesDoNotInventInterfaces(policy);
        Console.WriteLine(
            "PASS: interface profiles validate authored contracts without fabricating topology");
    }

    private static void VerifyHandheldHolder(InterfaceProfilePolicy policy)
    {
        AssetManifest manifest = Actor(
            "combat.handheld-holder.v1",
            new[]
            {
                Socket("Hand", "Left", "Equip.Hand.Left.0"),
                Socket("Hand", "Right", "Equip.Hand.Right.0")
            });
        policy.ValidateDeclaration(manifest);
        policy.ValidateCompiledFrames(
            manifest,
            Compilation(
                "Equip.Hand.Left.0",
                "Equip.Hand.Right.0",
                "Hand.Left.Anchor",
                "Hand.Right.Anchor"));

        manifest.Interfaces!.Sockets.RemoveAt(1);
        ExpectInvalid(
            () => policy.ValidateDeclaration(manifest),
            "requires socket 'Hand/Right/Equip.Hand.Right.0'");
    }

    private static void VerifyRigidHolder(InterfaceProfilePolicy policy)
    {
        AssetManifest manifest = Actor(
            "combat.rigid-holder.v1",
            new[]
            {
                Socket("Hand", "Left", "Equip.Hand.Left.0"),
                Socket("Hand", "Right", "Equip.Hand.Right.0")
            });
        policy.ValidateDeclaration(manifest);
        policy.ValidateCompiledFrames(
            manifest,
            Compilation(
                "Equip.Hand.Left.0",
                "Equip.Hand.Right.0"));
    }

    private static void VerifyHandheldItem(InterfaceProfilePolicy policy)
    {
        AssetManifest item = new()
        {
            Version = 5,
            Id = "model.fixture-sword-01",
            Kind = "model",
            UnitRef = "voxel-store/model/fixture-sword-01",
            Classification = new AssetClassification
            {
                Domain = "combat",
                Role = "equipment",
                Morphology = "item",
                Form = "sword",
                Traits = new()
            },
            Interfaces = new AssetInterfaces
            {
                Profile = "combat.handheld-item.v1",
                Anchors = new()
                {
                    Socket("Hand", "Any", "Mount")
                }
            },
            Source = new AssetSource
            {
                Base = "./Source/FixtureSword01",
                Palette = "./Source/FixtureSword01.palette.yaml"
            },
            Style = new AssetStyle
            {
                Family = "low-resolution-voxel.v1",
                Profile = "combat.dungeon.v1"
            }
        };
        policy.ValidateDeclaration(item);
        policy.ValidateCompiledFrames(
            item,
            Compilation("Mount", "Grip.Primary"));
        ExpectInvalid(
            () => policy.ValidateCompiledFrames(
                item,
                Compilation("Mount")),
            "requires compiled frame 'Grip.Primary'");
    }

    private static void VerifyProfilesDoNotInventInterfaces(
        InterfaceProfilePolicy policy)
    {
        AssetManifest empty = Actor(
            "combat.handheld-holder.v1",
            Array.Empty<AssetInterface>());
        VoxelCompilation compilation =
            Compilation(
                "Equip.Hand.Left.0",
                "Equip.Hand.Right.0",
                "Hand.Left.Anchor",
                "Hand.Right.Anchor");
        Require(
            ModelFoundation.ResolveInterfaces(empty, compilation).Count == 0,
            "interface.profile must not create parent sockets, anchors or part references");
        ExpectInvalid(
            () => policy.ValidateDeclaration(empty),
            "requires socket");

        AssetManifest wrongPurpose = new()
        {
            Version = 5,
            Id = "model.fixture-building-01",
            Kind = "model",
            UnitRef = "voxel-store/model/fixture-building-01",
            Classification = new AssetClassification
            {
                Domain = "city",
                Role = "building",
                Morphology = "structure",
                Traits = new()
            },
            Interfaces = new AssetInterfaces
            {
                Profile = "combat.handheld-holder.v1"
            },
            Source = new AssetSource(),
            Style = new AssetStyle
            {
                Family = "low-resolution-voxel.v1",
                Profile = "city.simulation.v1"
            }
        };
        ExpectInvalid(
            () => policy.ValidateDeclaration(wrongPurpose),
            "is incompatible with 'city/building/structure'");
    }

    private static AssetManifest Actor(
        string profile,
        IEnumerable<AssetInterface> sockets) =>
        new()
        {
            Version = 5,
            Id = "model.fixture-actor-01",
            Kind = "model",
            UnitRef = "voxel-store/model/fixture-actor-01",
            Classification = new AssetClassification
            {
                Domain = "combat",
                Role = "actor",
                Morphology = "humanoid",
                Traits = new()
            },
            Interfaces = new AssetInterfaces
            {
                Profile = profile,
                Sockets = sockets.ToList()
            },
            Source = new AssetSource
            {
                Base = "./Source/FixtureActor01",
                Palette = "./Source/FixtureActor01.palette.yaml"
            },
            Style = new AssetStyle
            {
                Family = "low-resolution-voxel.v1",
                Profile = "combat.dungeon.v1"
            }
        };

    private static AssetInterface Socket(
        string capability,
        string side,
        string frame) =>
        new()
        {
            Capability = capability,
            Side = side,
            Frame = frame
        };

    private static VoxelCompilation Compilation(params string[] frames)
    {
        var body = new CompiledPart(
            "Body",
            null,
            "opaque",
            new CompiledTransform(default),
            new Float3(0.5f, 0.5f, 0f),
            new Int3(1, 1, 1),
            new[] { new VoxelCell(0, 0, 0, 0) });
        return new VoxelCompilation(
            "InterfaceProfileFixture",
            8,
            Array.Empty<PaletteEntry>(),
            new[] { body },
            frames.Select(
                    name => new CompiledSocket(
                        name,
                        "Body",
                        new CompiledTransform(default)))
                .ToArray(),
            Array.Empty<CompiledAnimationClip>())
        {
            AssemblyOrigin = new CompiledAssemblyOrigin("Body")
        };
    }

    private static void ExpectInvalid(Action action, string contains)
    {
        try
        {
            action();
        }
        catch (InvalidDataException ex) when (
            ex.Message.Contains(contains, StringComparison.Ordinal))
        {
            return;
        }
        throw new InvalidOperationException(
            "Expected InvalidDataException containing: " + contains);
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
