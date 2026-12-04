# Design

## Context

Current voxel-store is a source-authoritative reusable asset library. Its code assumes one repository root owns production content, Store policy, Collections, pose profiles, generated artifacts, proof, Preview inputs, and the Hero.Voxel provider lock.

The approved target makes voxel-store an external factory over game-owned files. The code audit showed that this requires more than moving directories: the current foundation derives runtime model identity from ModelRef/UnitRef, generated VOX naming can collide with folder-import source discovery, Preview bakes from UnitRef, and `StoreEngine._root` conflates factory and content authority.

This design therefore establishes the foundation boundary first, then removes reusable Store authority.

## Goals / Non-Goals

**Goals:**

- Make each game project own all production voxel content and all game-local reuse.
- Make voxel-store own only deterministic factory machinery and technical factory policy.
- Separate `FactoryRoot` and `GameRoot` explicitly.
- Make canonical source file location the sole authored model-identity authority.
- Implement canonical-source identity derivation in Hero.Voxel so Tool, Unity import, streaming, and Config use one algorithm.
- Keep generated artifacts in each model folder without making them source authorities.
- Preserve game-owned Unity bake assets and generated Config/model index as disposable projections.
- Replace Store pose profiles with explicit game-local file dependencies.
- Remove target `asset.yaml` unless a future change demonstrates a unique responsibility.
- Migrate legacy Store content only after explicit destination/disposition.

**Non-Goals:**

- Do not standardize one game schema, humanoid topology, socket convention, pose inventory, or visual style.
- Do not create a global game registry in voxel-store.
- Do not make one game's local reusable content available to another game implicitly.
- Do not preserve old identity by hidden aliases when a canonical source path changes.
- Do not make Unity-generated assets authoritative voxel content.
- Do not redesign every migrated visual.
- Do not build a Unity Player, APK, or AAB.

## Decisions

### 1. Execution has two explicit roots

Every target factory operation has:

```text
FactoryRoot = voxel-store checkout
GameRoot    = explicitly selected consumer game checkout
```

`FactoryRoot` owns:

```text
Tool/
Factory/
Preview/
Dependencies/hero-studio/
toolchain/
factory technical policy
tests
openspec/
AGENTS.md
WORKFLOW.md
```

`GameRoot` owns:

```text
Voxel/
game Unity project and its derived voxel assets
game Config/runtime consumption
```

No API may use one ambiguous `root` for both responsibilities after cutover.

Conceptual invocation:

```text
voxel build <GameRoot>
voxel build <GameRoot> <ModelName>
```

The executable already knows its FactoryRoot; GameRoot is explicit input. The factory SHALL NOT discover sibling projects, infer GameRoot from classification, or redirect production output into FactoryRoot.

### 2. GameRoot owns the complete production-content tree

Canonical target structure:

```text
<GameRoot>/
  Voxel/
    Requirements/
      <ModelName>.yaml

    Models/
      <ModelName>/
        Source/
          <ModelName>.voxel.yaml     # or editable <ModelName>.vox
          <ModelName>.animation.yaml # optional editable/local animation input
        Reference/
        Proof/
        <ModelName>.generated.vox
        <ModelName>.generated.animation.yaml # only when animated

    Poses/          # optional game-local reusable inputs
    References/     # optional game-local reusable inputs
    Palettes/       # optional game-local reusable inputs
    Templates/      # optional game-local reusable inputs
```

There is no target `asset.yaml`.

Legacy `asset.yaml` may be read during migration to recover source/reference/interface/identity information, but no target workflow depends on it after cutover.

### 3. Requirement owns what the game needs; source owns the model

`Voxel/Requirements/<ModelName>.yaml` is the production request/job authority. It may declare:

- ModelName;
- target/reference requirements;
- required parts/topology;
- required sockets/anchors/reference targets;
- required named poses/runtime metadata;
- stricter game/model technical constraints;
- exact `Voxel/`-relative game-local dependencies;
- explicit same-game composition peers when proof requires them.

It SHALL NOT declare ModelRef/UnitRef/VoxelModelId, Store classification, reusable profiles, or generated output paths.

The canonical source under `Models/<ModelName>/Source/` owns actual model geometry/frames/local animation data.

### 4. Canonical source path is the sole model identity authority

Hero.Voxel SHALL own one canonical-source identity function used by Tool and Unity consumers.

A discovered authoritative source is either:

```text
*.voxel.yaml
editable *.vox
```

Generated-only `*.generated.vox` is never authoritative source.

The canonical identity is the **extensionless source path relative to `<GameRoot>/Voxel/`**.

Example:

```text
<GameRoot>/Voxel/Models/BoneSentinel01/Source/BoneSentinel01.voxel.yaml
                                 ↓ strip authoritative extension
Models/BoneSentinel01/Source/BoneSentinel01
                                 ↓ canonical normalization
models/bonesentinel01/source/bonesentinel01
                                 ↓ Hero.Voxel deterministic hash
VoxelModelId
```

Canonical normalization SHALL:

- use `/` separators;
- be relative to the selected `Voxel/` root;
- remove only the recognized authoritative source suffix;
- collapse no semantic path segments;
- reject absolute paths and `.` / `..` traversal;
- normalize case deterministically;
- reject case-only duplicate canonical identities;
- produce one stable string before hashing.

The exact normalization/hash implementation belongs in Hero.Voxel, not voxel-store.

No separately authored:

```text
UnitRef
.unitref
ModelRef
numeric ModelId
```

exists in the target production contract.

Same canonical path + changed bytes => same `VoxelModelId`.
Different canonical path => different `VoxelModelId`.
Move/rename => intentional identity migration.

### 5. Generated artifact naming must not become source authority

Final factory artifacts live directly under the model folder:

```text
Voxel/Models/BoneSentinel01/
  Source/
  Reference/
  Proof/
  BoneSentinel01.generated.vox
  BoneSentinel01.generated.animation.yaml
```

The `.generated.vox` suffix is intentional: current `VoxelFolderImport` already excludes `*.generated.vox` while discovering source `*.vox`.

The target importer/generator SHALL similarly treat `*.generated.animation.yaml` as derived output, never editable source authority.

There is no `Generated/` handoff directory and no `Published/` directory. "Ready" is state, not a move/copy operation.

### 6. Hero.Voxel foundation converges before consumer cutover

The pinned Hero Studio/Hero.Voxel foundation SHALL gain a source-identity contract that replaces ModelRef as model-id input.

Conceptually:

```csharp
VoxelModelId.FromSourceIdentity(canonicalSourceIdentity)
```

The same canonicalization/id implementation SHALL be used by:

- voxel-store Tool generation/proof;
- Hero.Voxel consumer folder import;
- Unity assembly baking;
- generated game model-index/code projection;
- runtime/catalog validation where identity is checked.

The current `ConsumerVoxelPipeline` `.unitref` lookup and `VoxelArtPipelineRequest.ModelRef` identity path SHALL be removed/superseded for the target flow.

Voxel-store updates `toolchain/hero-voxel.lock.yaml` only after the Hero Studio foundation change is published and verified.

### 7. Unity bake is derived game-owned state, not export

Removing voxel-store consumer export does not remove the Unity import/bake boundary.

Target flow:

```text
GameRoot/Voxel source + requirement
        ↓
voxel-store factory
        ↓
<Model>.generated.vox / animation
        ↓
Hero.Voxel Unity import/bake
        ↓
<Game Unity Project>/Assets/<derived voxel root>/
    VoxelAssemblyAsset
    VoxelAnimationAsset
    generated model index/code
        ↓
Config.Neutral / VoxelScene / streaming
```

The derived Unity directory is disposable and regenerable. It SHALL NOT become source authority.

A generated game-side model index/code projection SHALL expose model names/keys to path-derived `VoxelModelId` values so game Config does not manually duplicate canonical source strings.

Conceptually:

```csharp
// generated projection, not authority
GameVoxelModels.Walker
GameVoxelModels.Shooter
```

The projection is regenerated from canonical source discovery. Deleting it and rebuilding SHALL preserve the same ids while canonical source paths are unchanged.

### 8. Factory policy contains only factory-owned technical limits

Current Store policy mixes technical limits with Store-content authority.

Target factory policy keeps only genuine factory constraints, for example:

```yaml
version: 1
limits:
  maxVoxelsPerModel: 65536
  maxPartsPerModel: 16
```

Collection selection, default style, and optional expansion are removed.

A game requirement MAY declare a stricter model-specific technical constraint. It SHALL NOT weaken a FactoryRoot hard limit.

### 9. Game-local reuse is explicit dependency, not profile resolution

A game may own reusable:

- poses/motion inputs;
- palettes;
- visual references;
- templates;
- socket/construction conventions.

A requirement references exact normalized `Voxel/`-relative input paths.

Example:

```yaml
poses:
  - Poses/Humanoid/Idle.yaml
  - Poses/Humanoid/Move.yaml
  - Poses/Humanoid/Commit.yaml
palette: Palettes/Undead.yaml
```

Voxel-store does not interpret `Humanoid` or `Undead` as global semantic categories. They are paths.

No replacement game-local `poseProfile`, pose-family registry, form coverage registry, or global pose approval authority is introduced.

The factory may compose those explicit inputs into one model-specific effective animation. Proof/acceptance of the resulting animation lives under that model's `Proof/`.

### 10. Product Target and proof remain model-owned

Target-first flow remains:

```text
Requirement
  -> Product Target / Reference
  -> Source
  -> generation
  -> proof
  -> ready
```

Accepted reference material and proof stay beneath the model or explicit game-local input roots. Factory code owns how to generate/validate evidence, not the evidence's production ownership.

### 11. Compatibility is game-local and concrete

Hero.Voxel continues to own generic sockets, anchors, exact attachment mounting, owned-part references, animation/runtime representation, rendering, and streaming.

The factory validates composition only when explicit selected-game requirements make the relationship relevant. Matching names in another GameRoot never create compatibility.

No Store interface profile is needed to make concrete authored frames valid.

### 12. Maintenance is requirement-driven

Scanning one GameRoot derives:

```text
requirement exists, source absent       -> missing
source exists, generated artifact absent -> pending
explicit input closure changed           -> stale
proof/validation fails                   -> blocked
all current                               -> ready
```

Maintenance repairs stale/broken existing models before later missing requirements and owns at most one model per ordinary invocation.

No Collection count/selector/profile coverage creates work.

### 13. Preview/reviewer follows the new identity and two-root contract

Preview remains factory machinery but its selected model/content root is GameRoot.

Preview contract SHALL use:

- canonical source identity;
- derived `VoxelModelId`;
- source/generated artifact paths relative to GameRoot;
- concrete poses/interfaces;
- provider/toolchain revision.

It SHALL NOT require Store Id, UnitRef, domain/role/morphology, poseProfile, or old `Assets/Models/<Domain>/<Role>/<Morphology>/...` paths.

Preview Unity baking SHALL use the same Hero.Voxel source-identity function as consumer baking.

### 14. There is no steady-state consumer export

Old flow:

```text
game request
→ Store-owned model
→ publish
→ export + .unitref
→ game
```

Target flow:

```text
game-owned requirement/source
→ external factory operates in GameRoot
→ game-owned generated artifacts/proof
→ game-owned derived Unity bake
```

Legacy cross-repository copying is migration tooling only.

### 15. Legacy migration is explicit and non-inferential

The current 238 Store models are captured from live state during Apply.

Each receives exactly one explicit disposition:

```text
migrate -> <GameRoot>
duplicate -> <GameRoot>...  # explicit approval only
retire
```

Old classification is migration evidence only.

For every migrated model, record:

```text
legacy Store path / Id / UnitRef / ModelRef
→ destination canonical source path
→ derived VoxelModelId
```

No Store content is deleted before the destination requirement/source/generated/proof/consumer-bake path is verified.

### 16. Active reusable population changes are frozen

Unfinished population/cutover changes built on Store Collection/profile authority are not silently translated.

During Apply:

- capture exact progress and files;
- preserve completed authored work;
- map each surviving requested model to an explicit GameRoot requirement or retirement;
- do not mark old unchecked tasks complete merely because the architecture changed.

## Risks / Trade-offs

- **Hero.Voxel foundation must change first.** Mitigation: publish and pin the source-identity foundation before removing legacy identity paths.
- **Source move/rename changes runtime identity.** Intentional; migration reports the resulting id change and requires explicit review.
- **Generated files beside source can confuse discovery.** Mitigation: mandatory `*.generated.*` convention and importer tests proving generated artifacts are excluded.
- **Two repositories are mutated during migration.** Mitigation: independent commits/workflows and destination verification before Store deletion.
- **Generated Unity code can look authoritative.** Mitigation: generated path/header/tests and reproducibility from canonical source scan.
- **Game-local reuse may duplicate across games.** Intentional decoupling.
- **Removing asset.yaml may expose a missing responsibility.** If a unique responsibility is discovered during Apply, stop and revise the contract rather than recreate a catch-all manifest.

## Migration Plan

1. Capture live voxel-store and consumer baseline, including 238 legacy assets, old identities, active changes, and actual consumer model usage.
2. Implement/publish Hero Studio foundation support for canonical-source identity and no-`.unitref` consumer bake; pin that revision in voxel-store.
3. Introduce explicit FactoryRoot/GameRoot execution context and technical-only factory policy.
4. Define/validate target GameRoot `Voxel/` structure with no target `asset.yaml`.
5. Implement canonical source discovery and `*.generated.*` output rules; test same-name/different-path identity and generated-file exclusion.
6. Implement requirement/direct-dependency resolution and remove Store profile/classification routing from the target execution path.
7. Implement model-local generation/proof/readiness against GameRoot.
8. Update Preview/reviewer to the two-root, path-derived-id contract.
9. Implement game-owned Unity bake and generated model index/code projection; prove Config/runtime consume the derived `VoxelModelId` without authored ref duplication.
10. Produce explicit legacy disposition/destination mapping and migrate only approved content/reuse into each GameRoot.
11. Remove legacy Store content/profile/Collection/catalog/export authority after all surviving destinations are verified.
12. Verify deterministic rebuilds, Unity consumer bake, representative static/animated/composed models, strict OpenSpec, git/submodule hygiene, and absence of APK/AAB build output.
