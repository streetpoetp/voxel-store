using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Hero.Voxel.Editor.Baking;
using Hero.Voxel.Actor.Runtime.Unity;
using Hero.Voxel.Render.Runtime.Unity;
using Hero.Voxel.Runtime.Assets;
using Hero.Voxel.Runtime.Data.Models;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

namespace VoxelStore.Preview.Editor
{
    [Serializable]
    internal sealed class PreviewPlanContract
    {
        public PreviewUnitContract[] Units = Array.Empty<PreviewUnitContract>();
    }

    [Serializable]
    internal sealed class PreviewUnitContract
    {
        public string Id;
        public string Kind;
        public string UnitRef;
        public string SourceBase;
        public string Palette;
        public string GeneratedVox;
        public string GeneratedAnimation;
        public string PoseProfile;
        public string Presentation;
        public string Morphology;
        public string Form;
        public string[] Traits = Array.Empty<string>();
        public PreviewInterfaceContract[] ParentSockets =
            Array.Empty<PreviewInterfaceContract>();
        public PreviewInterfaceContract[] ChildAnchors =
            Array.Empty<PreviewInterfaceContract>();
        public string[] SocketFrames = Array.Empty<string>();
        public PreviewPoseContract[] RequiredPoses =
            Array.Empty<PreviewPoseContract>();
        public PreviewPoseFamilyContract[] Comparisons =
            Array.Empty<PreviewPoseFamilyContract>();
        public bool Candidate;
        public string ProviderRevision;
        public string ProviderWorkflowSha256;
    }

    [Serializable]
    internal sealed class PreviewPartReferenceContract
    {
        public string RootPartName;
        public string PartAnchor;
        public string TargetSocket;
    }

    [Serializable]
    internal sealed class PreviewInterfaceContract
    {
        public string Capability;
        public string Side;
        public string Frame;
        public PreviewPartReferenceContract[] PartReferences =
            Array.Empty<PreviewPartReferenceContract>();
    }

    [Serializable]
    internal sealed class PreviewPoseContract
    {
        public string Name;
        public bool Loop;
    }

    [Serializable]
    internal sealed class PreviewPoseFamilyContract
    {
        public string Family;
        public bool Loop;
        public string[] Takes = Array.Empty<string>();
        public float[] Phases = Array.Empty<float>();
        public string[] Views = Array.Empty<string>();
    }

    internal sealed class BakedPreviewUnit
    {
        public PreviewUnitContract Unit;
        public VoxelAssemblyAsset Assembly;
        public VoxelAnimationAsset Animation;
    }

    internal sealed class PreviewBakePaths
    {
        public string SourceVox;
        public string AnimationManifest;
        public string OutputDirectory;
        public string AssemblyAsset;
        public string AnimationAsset;
        public string MetadataAsset;
    }

    [Serializable]
    internal sealed class PreviewBakeMetadata
    {
        public int Version;
        public string Fingerprint;
    }

    internal static class VoxelStorePreviewPaths
    {
        internal const string BakedRoot = "Assets/__VoxelStorePreview/Baked";

        internal static string ProjectRoot =>
            Directory.GetParent(Application.dataPath)?.FullName ??
            throw new InvalidOperationException("Unable to resolve Unity project root.");

        internal static string StoreRoot
        {
            get
            {
                string current = ProjectRoot;
                while (true)
                {
                    if (File.Exists(Path.Combine(current, "Store", "policy.yaml")))
                        return current;
                    DirectoryInfo parent = Directory.GetParent(current);
                    if (parent == null)
                        throw new DirectoryNotFoundException(
                            "Could not locate voxel-store root from Unity preview project.");
                    current = parent.FullName;
                }
            }
        }


        internal static string BakedModelDirectory(
            PreviewUnitContract unit)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));

            string expectedCatalog =
                string.Equals(
                    unit.Kind,
                    "avatar",
                    StringComparison.Ordinal)
                    ? "Avatars"
                    : string.Equals(
                        unit.Kind,
                        "equipment",
                        StringComparison.Ordinal)
                        ? "Equipment"
                        : string.Equals(
                            unit.Kind,
                            "model",
                            StringComparison.Ordinal)
                            ? "Models"
                        : throw new InvalidDataException(
                            "Unsupported preview unit kind: " +
                            unit.Kind);

            if (string.IsNullOrWhiteSpace(unit.SourceBase))
            {
                throw new InvalidDataException(
                    "Preview unit SourceBase is required.");
            }

            string normalized = unit.SourceBase
                .Replace('\\', '/')
                .Trim('/');
            string[] segments = normalized.Split(
                new[] { '/' },
                StringSplitOptions.RemoveEmptyEntries);

            bool generalModel =
                string.Equals(
                    expectedCatalog,
                    "Models",
                    StringComparison.Ordinal);
            int modelDirectoryIndex = generalModel ? 5 : 2;
            int sourceIndex = generalModel ? 6 : 3;
            int modelNameIndex = generalModel ? 7 : 4;
            int expectedSegmentCount = generalModel ? 8 : 5;

            if (segments.Length != expectedSegmentCount ||
                !string.Equals(
                    segments[0],
                    "Assets",
                    StringComparison.Ordinal) ||
                !string.Equals(
                    segments[1],
                    expectedCatalog,
                    StringComparison.Ordinal) ||
                !string.Equals(
                    segments[sourceIndex],
                    "Source",
                    StringComparison.Ordinal))
            {
                string expectedSourceBase =
                    generalModel
                        ? "Assets/Models/<Domain>/<Role>/<Morphology>/<Model>/Source/<Model>"
                        : $"Assets/{expectedCatalog}/<Model>/Source/<Model>";
                throw new InvalidDataException(
                    "Preview SourceBase must match " +
                    expectedSourceBase +
                    ": " +
                    unit.SourceBase);
            }

            string modelName = segments[modelNameIndex];
            string modelDirectory = segments[modelDirectoryIndex];
            if (!string.Equals(
                    modelName,
                    modelDirectory,
                    StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    "Preview SourceBase model folder and source name " +
                    "must match: " +
                    unit.SourceBase);
            }

            return BakedRoot +
                   "/" +
                   expectedCatalog +
                   "/" +
                   modelName;
        }

        internal static string ToAbsoluteStorePath(string relative, string storeRoot = null)
        {
            string root = storeRoot ?? StoreRoot;
            string combined = Path.GetFullPath(Path.Combine(
                root,
                relative.Replace('/', Path.DirectorySeparatorChar)));
            string prefix = Path.GetFullPath(root)
                                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                            + Path.DirectorySeparatorChar;
            if (!combined.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Preview source escaped voxel-store root: " + relative);
            return combined;
        }


        internal static string RequireDerivedAssetPath(string assetPath)
        {
            string normalized = assetPath.Replace('\\', '/').TrimEnd('/');
            string root = BakedRoot + "/";
            if (!normalized.StartsWith(root, StringComparison.Ordinal))
                throw new InvalidOperationException(
                    "Refusing preview mutation outside derived baked root: " + assetPath);
            if (normalized.Contains("/../", StringComparison.Ordinal) ||
                normalized.EndsWith("/..", StringComparison.Ordinal))
                throw new InvalidOperationException(
                    "Refusing preview path traversal: " + assetPath);            return normalized;
        }
    }

    internal static class PreviewPlanClient
    {
        internal static PreviewPlanContract Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                throw new InvalidDataException("preview-plan returned empty output.");

            PreviewPlanContract plan;
            try
            {
                plan = JsonUtility.FromJson<PreviewPlanContract>(json);
            }
            catch (Exception ex)
            {
                throw new InvalidDataException("preview-plan returned invalid JSON.", ex);
            }

            if (plan == null || plan.Units == null)
                throw new InvalidDataException("preview-plan is missing Units.");

            var ids = new HashSet<string>(StringComparer.Ordinal);
            foreach (PreviewUnitContract unit in plan.Units)
            {
                if (unit != null)
                {
                    unit.Traits ??= Array.Empty<string>();
                    unit.ParentSockets ??= Array.Empty<PreviewInterfaceContract>();
                    unit.ChildAnchors ??= Array.Empty<PreviewInterfaceContract>();
                    unit.SocketFrames ??= Array.Empty<string>();
                    NormalizeInterfaces(unit.ParentSockets);
                    NormalizeInterfaces(unit.ChildAnchors);
                }

                bool poseAuthored = string.Equals(
                    unit?.Presentation,
                    "pose-authored",
                    StringComparison.Ordinal);
                bool staticModel = string.Equals(
                    unit?.Presentation,
                    "static",
                    StringComparison.Ordinal);
                if (unit == null ||
                    string.IsNullOrWhiteSpace(unit.Id) ||
                    string.IsNullOrWhiteSpace(unit.Kind) ||
                    string.IsNullOrWhiteSpace(unit.UnitRef) ||
                    string.IsNullOrWhiteSpace(unit.SourceBase) ||
                    string.IsNullOrWhiteSpace(unit.Palette) ||
                    string.IsNullOrWhiteSpace(unit.GeneratedVox) ||
                    (!poseAuthored && !staticModel) ||
                    (poseAuthored && string.IsNullOrWhiteSpace(unit.PoseProfile)) ||
                    (staticModel && !string.IsNullOrWhiteSpace(unit.PoseProfile)) ||
                    (poseAuthored && string.IsNullOrWhiteSpace(unit.GeneratedAnimation)) ||
                    unit.RequiredPoses == null ||
                    (poseAuthored && unit.RequiredPoses.Length == 0) ||
                    (staticModel && unit.RequiredPoses.Length != 0) ||
                    unit.RequiredPoses.Any(pose =>
                        pose == null ||
                        string.IsNullOrWhiteSpace(pose.Name)))
                    throw new InvalidDataException("preview-plan contains an incomplete unit.");
                if (unit.Comparisons == null ||
                    (poseAuthored && unit.Comparisons.Length == 0) ||
                    (staticModel && unit.Comparisons.Length != 0) ||
                    unit.Comparisons.Any(comparison =>
                        comparison == null ||
                        string.IsNullOrWhiteSpace(comparison.Family) ||
                        comparison.Takes == null ||
                        comparison.Takes.Length != 4 ||
                        comparison.Takes.Any(string.IsNullOrWhiteSpace) ||
                        comparison.Takes.Distinct(StringComparer.Ordinal).Count() != 4 ||
                        comparison.Phases == null ||
                        comparison.Phases.Length < 2 ||
                        comparison.Phases[0] < 0f ||
                        comparison.Phases[^1] > 1f ||
                        comparison.Phases.Zip(
                            comparison.Phases.Skip(1),
                            (left, right) => left >= right).Any(invalid => invalid) ||
                        comparison.Views == null ||
                        comparison.Views.Length < 2))
                    throw new InvalidDataException(
                        "preview-plan contains an incomplete comparison family.");
                if (unit.SocketFrames.Any(string.IsNullOrWhiteSpace) ||
                    unit.SocketFrames.Distinct(StringComparer.Ordinal).Count() !=
                    unit.SocketFrames.Length ||
                    !unit.SocketFrames.SequenceEqual(
                        unit.SocketFrames.OrderBy(x => x, StringComparer.Ordinal),
                        StringComparer.Ordinal))
                {
                    throw new InvalidDataException(
                        "preview-plan contains invalid socket-frame inventory.");
                }
                foreach (PreviewInterfaceContract item in
                         unit.ParentSockets.Concat(unit.ChildAnchors))
                {
                    if (item == null ||
                        string.IsNullOrWhiteSpace(item.Capability) ||
                        string.IsNullOrWhiteSpace(item.Side) ||
                        string.IsNullOrWhiteSpace(item.Frame) ||
                        item.PartReferences.Any(reference =>
                            reference == null ||
                            string.IsNullOrWhiteSpace(reference.RootPartName) ||
                            string.IsNullOrWhiteSpace(reference.PartAnchor) ||
                            string.IsNullOrWhiteSpace(reference.TargetSocket)))
                    {
                        throw new InvalidDataException(
                            "preview-plan contains invalid physical-interface projection.");
                    }
                }
                if (!ids.Add(unit.Id))
                    throw new InvalidDataException("preview-plan contains duplicate asset id: " + unit.Id);
            }

            return plan;
        }

        private static void NormalizeInterfaces(
            PreviewInterfaceContract[] interfaces)
        {
            for (int i = 0; i < interfaces.Length; i++)
            {
                if (interfaces[i] != null)
                    interfaces[i].PartReferences ??=
                        Array.Empty<PreviewPartReferenceContract>();
            }
        }

        internal static PreviewPlanContract CompleteProcess(
            int exitCode,
            string stdout,
            string stderr)
        {
            if (exitCode != 0)
                throw new InvalidOperationException(
                    "voxel-store preview-plan failed: " + (stderr ?? string.Empty).Trim());
            return Parse(stdout);
        }

        internal static string BuildToolArguments(
            string toolProject,
            string storeRoot,
            IEnumerable<string> candidates = null)
        {
            string arguments =
                "run --project " + Quote(toolProject) +
                " -- preview-plan --root " + Quote(storeRoot);
            if (candidates != null)
                foreach (string candidate in candidates)
                    if (!string.IsNullOrWhiteSpace(candidate))
                        arguments +=
                            " --candidate " +
                            Quote(candidate);
            return arguments;
        }

        internal static PreviewPlanContract Load(
            IEnumerable<string> candidates = null)
        {
            string storeRoot = VoxelStorePreviewPaths.StoreRoot;
            string toolProject = Path.Combine(
                storeRoot, "Tool", "VoxelStore.Tool", "VoxelStore.Tool.csproj");

            var start = new ProcessStartInfo("dotnet")
            {
                WorkingDirectory = storeRoot,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                Arguments = BuildToolArguments(
                    toolProject,
                    storeRoot,
                    candidates)
            };

            using Process process = Process.Start(start) ??
                throw new InvalidOperationException("Failed to start voxel-store preview-plan.");
            string stdout = process.StandardOutput.ReadToEnd();
            string stderr = process.StandardError.ReadToEnd();
            process.WaitForExit();
            return CompleteProcess(process.ExitCode, stdout, stderr);
        }
        private static string Quote(string value) =>
            "\"" + value.Replace("\"", "\\\"") + "\"";
    }

    internal static class PreviewBake
    {
        internal const int BakeSchemaVersion = 1;

        internal static PreviewBakePaths CreatePaths(
            PreviewUnitContract unit,
            string storeRoot)
        {
            string output =
                VoxelStorePreviewPaths.BakedModelDirectory(unit);
            string modelName = Path.GetFileName(
                unit.SourceBase
                    .Replace('\\', '/')
                    .TrimEnd('/'));
            return new PreviewBakePaths
            {
                SourceVox = VoxelStorePreviewPaths.ToAbsoluteStorePath(
                    unit.GeneratedVox, storeRoot),
                AnimationManifest = string.IsNullOrWhiteSpace(unit.GeneratedAnimation)
                    ? null
                    : VoxelStorePreviewPaths.ToAbsoluteStorePath(
                        unit.GeneratedAnimation, storeRoot),
                OutputDirectory = output,
                AssemblyAsset =
                    output + "/" + modelName + ".assembly.asset",
                AnimationAsset =
                    output + "/" + modelName + ".animation.asset",
                MetadataAsset =
                    output + "/bake.fingerprint.json"
            };
        }

        internal static string ComputeFingerprint(
            PreviewUnitContract unit,
            PreviewBakePaths paths)
        {
            if (unit == null)
                throw new ArgumentNullException(nameof(unit));
            if (paths == null)
                throw new ArgumentNullException(nameof(paths));
            if (!File.Exists(paths.SourceVox))
                throw new FileNotFoundException(
                    "Generated VOX is missing.",
                    paths.SourceVox);

            string sourceHash = HashFile(paths.SourceVox);
            string animationHash =
                string.IsNullOrWhiteSpace(paths.AnimationManifest)
                    ? "<none>"
                    : File.Exists(paths.AnimationManifest)
                        ? HashFile(paths.AnimationManifest)
                        : throw new FileNotFoundException(
                            "Generated animation manifest is missing.",
                            paths.AnimationManifest);
            string material =
                BakeSchemaVersion + "\n" +
                (unit.UnitRef ?? string.Empty) + "\n" +
                (unit.ProviderRevision ?? string.Empty) + "\n" +
                (unit.ProviderWorkflowSha256 ?? string.Empty) + "\n" +
                sourceHash + "\n" +
                animationHash;
            using SHA256 sha = SHA256.Create();
            return ToHex(
                sha.ComputeHash(
                    Encoding.UTF8.GetBytes(material)));
        }

        private static string HashFile(string path)
        {
            using SHA256 sha = SHA256.Create();
            using FileStream stream = File.OpenRead(path);
            return ToHex(sha.ComputeHash(stream));
        }

        private static string ToHex(byte[] bytes) =>
            BitConverter.ToString(bytes)
                .Replace("-", string.Empty)
                .ToLowerInvariant();

        private static string AssetPathToAbsolute(
            string assetPath) =>
            Path.Combine(
                VoxelStorePreviewPaths.ProjectRoot,
                assetPath.Replace(
                    '/',
                    Path.DirectorySeparatorChar));

        internal static bool TryReuse(
            PreviewUnitContract unit,
            PreviewBakePaths paths,
            string fingerprint,
            out BakedPreviewUnit baked)
        {
            baked = null;
            string metadataPath =
                AssetPathToAbsolute(paths.MetadataAsset);
            if (!File.Exists(metadataPath))
                return false;

            PreviewBakeMetadata metadata;
            try
            {
                metadata = JsonUtility.FromJson<PreviewBakeMetadata>(
                    File.ReadAllText(metadataPath));
            }
            catch
            {
                return false;
            }
            if (metadata == null ||
                metadata.Version != BakeSchemaVersion ||
                !string.Equals(
                    metadata.Fingerprint,
                    fingerprint,
                    StringComparison.Ordinal))
                return false;

            VoxelAssemblyAsset assembly =
                AssetDatabase.LoadAssetAtPath<VoxelAssemblyAsset>(
                    paths.AssemblyAsset);
            if (assembly == null)
                return false;

            bool expectsAnimation =
                !string.IsNullOrWhiteSpace(
                    paths.AnimationManifest);
            VoxelAnimationAsset animation =
                AssetDatabase.LoadAssetAtPath<VoxelAnimationAsset>(
                    paths.AnimationAsset);
            if (expectsAnimation && animation == null)
                return false;
            if (!expectsAnimation && animation != null)
                return false;

            baked = new BakedPreviewUnit
            {
                Unit = unit,
                Assembly = assembly,
                Animation = animation
            };
            return true;
        }

        internal static List<BakedPreviewUnit> BakeAll(PreviewPlanContract plan) =>
            BakeAll(plan, CleanupStale, BakeUnit);

        internal static List<BakedPreviewUnit> BakeFocused(
            PreviewPlanContract plan) =>
            BakeAll(plan, _ => { }, BakeUnit);

        internal static List<BakedPreviewUnit> BakeAll(
            PreviewPlanContract plan,
            Action<PreviewPlanContract> cleanup,
            Func<PreviewUnitContract, BakedPreviewUnit> bakeOne)
        {
            cleanup(plan);
            var baked = new List<BakedPreviewUnit>(plan.Units.Length);
            foreach (PreviewUnitContract unit in plan.Units)
            {
                try
                {
                    baked.Add(bakeOne(unit));
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        "Preview bake failed for " + unit.Id + ": " + ex.Message,
                        ex);
                }
            }
            return baked;
        }

        internal static BakedPreviewUnit BakeUnit(PreviewUnitContract unit)
        {
            PreviewBakePaths paths = CreatePaths(unit, VoxelStorePreviewPaths.StoreRoot);
            if (!File.Exists(paths.SourceVox))
                throw new FileNotFoundException(
                    "Published generated VOX is missing.", paths.SourceVox);
            if (!string.IsNullOrWhiteSpace(paths.AnimationManifest) &&
                !File.Exists(paths.AnimationManifest))
                throw new FileNotFoundException(
                    "Published generated animation manifest is missing.",
                    paths.AnimationManifest);

            string fingerprint =
                ComputeFingerprint(
                    unit,
                    paths);
            if (TryReuse(
                    unit,
                    paths,
                    fingerprint,
                    out BakedPreviewUnit reused))
                return reused;

            VoxelStorePreviewPaths.RequireDerivedAssetPath(paths.OutputDirectory);
            if (AssetDatabase.IsValidFolder(paths.OutputDirectory))
                AssetDatabase.DeleteAsset(paths.OutputDirectory);

            string absoluteOutput = Path.Combine(
                VoxelStorePreviewPaths.ProjectRoot,
                paths.OutputDirectory.Replace('/', Path.DirectorySeparatorChar));
            Directory.CreateDirectory(absoluteOutput);
            AssetDatabase.Refresh();

            VoxelAssemblyAsset assembly = VoxelAssemblyBaker.Bake(
                paths.SourceVox,
                paths.AssemblyAsset,
                VoxelUnitId.FromRef(unit.UnitRef),
                unit.UnitRef);

            VoxelAnimationAsset animation = null;
            if (!string.IsNullOrWhiteSpace(paths.AnimationManifest))
            {
                animation = VoxelAnimationBaker.Bake(
                    paths.AnimationManifest,
                    assembly,
                    paths.AnimationAsset);
            }

            AssetDatabase.SaveAssets();
            File.WriteAllText(
                AssetPathToAbsolute(
                    paths.MetadataAsset),
                JsonUtility.ToJson(
                    new PreviewBakeMetadata
                    {
                        Version =
                            BakeSchemaVersion,
                        Fingerprint =
                            fingerprint
                    },
                    prettyPrint: true));
            AssetDatabase.Refresh();
            return new BakedPreviewUnit
            {
                Unit = unit,
                Assembly = assembly,
                Animation = animation
            };
        }

        internal static string[] PlanStaleDirectories(
            PreviewPlanContract plan,
            IEnumerable<string> existingDirectories)
        {
            var desired = new HashSet<string>(
                plan.Units.Select(VoxelStorePreviewPaths.BakedModelDirectory),
                StringComparer.Ordinal);
            return existingDirectories
                .Select(VoxelStorePreviewPaths.RequireDerivedAssetPath)
                .Where(x => !desired.Contains(x))
                .OrderBy(x => x, StringComparer.Ordinal)
                .ToArray();
        }

        internal static bool LooksLikeGeneratedUnitDirectory(
            string absoluteDirectory)
        {
            if (string.IsNullOrWhiteSpace(absoluteDirectory) ||
                !Directory.Exists(absoluteDirectory))
            {
                return false;
            }

            return Directory
                .GetFiles(
                    absoluteDirectory,
                    "*.assembly.asset",
                    SearchOption.TopDirectoryOnly)
                .Length > 0;
        }

        internal static void CleanupStale(
            PreviewPlanContract plan)
        {
            string absoluteBakedRoot = Path.Combine(
                VoxelStorePreviewPaths.ProjectRoot,
                VoxelStorePreviewPaths.BakedRoot.Replace(
                    '/',
                    Path.DirectorySeparatorChar));
            if (!Directory.Exists(absoluteBakedRoot))
                return;

            string[] existing = Directory
                .GetDirectories(
                    absoluteBakedRoot,
                    "*",
                    SearchOption.AllDirectories)
                .Where(LooksLikeGeneratedUnitDirectory)
                .Select(directory =>
                    "Assets/" + Path.GetRelativePath(
                        Application.dataPath,
                        directory).Replace('\\', '/'))
                .ToArray();

            foreach (string stale in
                     PlanStaleDirectories(plan, existing))
            {
                AssetDatabase.DeleteAsset(stale);
            }
        }
    }

    public static class VoxelStorePreviewCommand
    {

        [MenuItem("Voxel Store/Refresh Preview Grid")]
        public static void RefreshAllAndOpenGrid()
        {
            VoxelPreviewCommand.Open();
        }

        public static void BakeAllForBatch()
        {
            PreviewPlanContract plan =
                PreviewPlanClient.Load();
            List<BakedPreviewUnit> baked =
                PreviewBake.BakeAll(plan);
            PreviewVariantCoverage.ValidateAll(baked);
            if (baked.Count != plan.Units.Length)
            {
                throw new InvalidOperationException(
                    "Preview bake count mismatch. plan=" +
                    plan.Units.Length +
                    " baked=" +
                    baked.Count);
            }

            Debug.Log(
                "Voxel Store preview bake ready: " +
                baked.Count +
                " published units.");
        }

        internal static List<BakedPreviewUnit> BakeCandidatesForBatch(
            IEnumerable<string> candidateIds)
        {
            PreviewPlanContract plan =
                PreviewPlanClient.Load(candidateIds);
            List<BakedPreviewUnit> baked =
                PreviewBake.BakeFocused(plan);
            PreviewVariantCoverage.ValidateAll(baked);
            return baked;
        }

        public static void CreateShellSceneForBatch()
        {
            VoxelPreviewSceneAuthoring.EnsureShellScene();
        }

    }
}
