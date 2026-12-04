# Proposal

## Why

Voxel Store currently mixes two responsibilities: reusable production-content ownership and voxel-production machinery. The approved target separates them completely.

The **game project owns all voxel production content, game-local reuse, proof, and generated model artifacts**. Voxel Store owns only deterministic factory machinery and its pinned Hero.Voxel/toolchain foundation.

The code audit also exposed four contracts that must be explicit in this change rather than deferred to implementation:

1. factory authority root and game-content root are different roots;
2. canonical source-file identity must become a Hero.Voxel foundation contract;
3. generated model artifacts must use names that current folder discovery cannot mistake for source authority;
4. Unity bake/code projection remains a disposable game-owned derived layer even though the old voxel-store export boundary disappears.

## What Changes

- **BREAKING** redefine voxel-store as a deterministic external voxel factory, not a reusable model/content repository.
- **BREAKING** introduce an explicit two-root execution model:
  - `FactoryRoot` is voxel-store and owns Tool, factory policy, Preview/reviewer machinery, tests, `Dependencies/hero-studio`, and `toolchain/**`;
  - `GameRoot` is the selected consuming project and owns all production content under `<GameRoot>/Voxel/**`.
- **BREAKING** move production authority into each consuming game project:
  - `Voxel/Requirements/**` owns explicit model requests;
  - `Voxel/Models/<ModelName>/Source/**` owns model source;
  - `Reference/**` and `Proof/**` remain model-owned;
  - `Voxel/Poses/**`, `Voxel/References/**`, `Voxel/Palettes/**`, `Voxel/Templates/**`, and similar reusable content are game-local only.
- **BREAKING** remove target `asset.yaml`. The target contract SHALL NOT create another manifest that repeats requirement, source, identity, style, interface, or pose authority. Existing `asset.yaml` files are legacy migration input only.
- **BREAKING** remove Store-owned reusable model classification/profile authority: no production `domain`, `role`, `morphology`, `style.profile`, `interfaces.profile`, `poseProfile`, Collection selector/count coverage, or Store-owned purpose/profile registries.
- **BREAKING** make canonical source identity a Hero.Voxel foundation contract:
  - authoritative source is discovered from `*.voxel.yaml` or editable `*.vox`;
  - identity is the normalized extensionless source path relative to `<GameRoot>/Voxel/`;
  - `VoxelModelId` is deterministically derived from that canonical source identity;
  - `UnitRef`, `.unitref`, separately authored `ModelRef`, and separately authored numeric model ids are removed from the target contract.
- Canonical path normalization SHALL be platform-independent: forward slash separators, extension removed, no `.`/`..` traversal, deterministic case normalization, and no case-only distinct identities.
- Moving or renaming the canonical source intentionally changes `VoxelModelId`.
- **BREAKING** generated model artifacts live directly under the model folder with generated-only names:
  - `<ModelName>.generated.vox`;
  - optional `<ModelName>.generated.animation.yaml`.
  Current Hero.Voxel folder discovery already excludes `*.generated.vox` from source authority; the target contract preserves that distinction.
- There is no `Generated/` handoff folder, `Published/` folder, `.unitref`, or steady-state voxel-store-to-consumer export/copy step.
- Unity consumption remains a derived game-owned layer:
  - Hero.Voxel import/bake consumes the game-owned generated artifact and canonical source identity;
  - derived Unity `VoxelAssemblyAsset` / animation assets live under the consumer Unity project;
  - a generated model-index/code projection exposes path-derived `VoxelModelId` values to game Config without manually duplicating identity strings;
  - all such Unity/code projections are disposable and regenerable.
- Game-local pose reuse becomes explicit direct file dependency rather than a local copy of Store pose-profile machinery. A model requirement references exact game-local pose/motion files; the resulting effective animation remains model-specific and proof remains model-owned.
- Voxel Store retains only factory-owned policy that is genuinely technical, including hard voxel/part limits. Collection/default-style/optional-expansion policy is removed. A game requirement may impose stricter model constraints but cannot redefine factory hard limits.
- Voxel Store retains only machinery: schemas/contracts, scanning, authoring/generation algorithms, validation, proof/reviewer tooling, Hero.Voxel integration, tests, technical limits, and pinned toolchain dependencies.
- Determinism is input-closed: the same canonical source identity, requirement, source bytes, explicit game-local inputs, accepted references, factory revision/policy, and pinned Hero.Voxel revision SHALL resolve the same `VoxelModelId` and effective artifacts.
- Existing 238 Store-owned models require explicit disposition before removal: migrate to an explicitly chosen game project, intentionally duplicate to explicitly approved game projects, or retire. Existing combat/city classification SHALL NOT infer ownership.
- Existing population/cutover changes based on reusable Store authority are frozen until their surviving work has explicit game-project disposition.
- No Unity Player, APK, or AAB build is part of this change.

## Capabilities

### New Capabilities

- `game-model-authority`: Defines the two-root deterministic factory boundary, game-owned `Voxel/` contract, file-derived identity, generated-only artifact convention, and derived Unity-consumer projection.

### Modified Capabilities

- `model-purpose-classification`: Retire reusable Store purpose/classification/profile authority.
- `asset-authoring-pipeline`: Start from one explicit game-project requirement, resolve exact game-local inputs, author one canonical source, and generate `*.generated.*` artifacts in place.
- `asset-compatibility`: Validate only explicit relationships inside the selected game project from concrete authored frames and requirements.
- `asset-publication`: Treat readiness as validated in-place state over game-owned source/generated/proof inputs, not Store publication/export.
- `reference-style-authority`: Move all production visual/reference/style inputs into the owning game project.
- `store-maintenance`: Replace Store inventory/Collection expansion with deterministic scanning of one explicit GameRoot.
- `consumer-export`: Remove the content export boundary while preserving game-owned derived Unity bake/code projection.

## Impact

- Requires a Hero Studio/Hero.Voxel foundation revision before consumer migration can complete: canonical-source normalization/id derivation and no-`.unitref` consumer bake support.
- Requires Tool to separate `FactoryRoot` from `GameRoot`; current `StoreEngine._root` conflates content, policy, provider, proof, and toolchain authority.
- Requires Preview/reviewer to stop depending on Store `Id`/`UnitRef`/classification/old path shapes and to operate on GameRoot canonical source identity + derived `VoxelModelId`.
- Requires generated artifact naming to converge from current `Generated/<Model>.vox` to model-root `<Model>.generated.vox` without becoming folder-import source authority.
- Removes or rewrites production authority under `Assets/**`, `Styles/**`, `Collections/**`, reusable `Store/**` registries/poses, global Catalog projections, Model Intent profile routing, and consumer export.
- Requires deterministic migration mapping from each surviving legacy asset to an explicit destination GameRoot and canonical destination source path before Store content deletion. Legacy Id/UnitRef/ModelRef/asset manifests are migration evidence only.
- Retains generic Hero.Voxel runtime mechanisms, streaming, sockets, anchors, attachment lifecycle, and rendering.
