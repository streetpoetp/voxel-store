# Proposal

## Why

Voxel Store currently owns reusable production content and the existing proposal only moved that content under a Store-owned `Games/<GameId>/...` hierarchy. That still makes voxel-store a content repository and still requires an export boundary back to the real consumer.

The stronger contract is simpler: the **game project owns all voxel content and all game-local reuse**. Voxel Store owns only deterministic factory machinery that reads one explicit game project, builds one model in place, proves it in place, and leaves the final Hero.Voxel artifacts directly under that model folder.

## What Changes

- **BREAKING** redefine voxel-store as a **deterministic external voxel factory**, not a reusable model/content repository.
- **BREAKING** move production authority into each consuming game project under a fixed `Voxel/` root:
  - `Voxel/Requirements/**` owns explicit model requests;
  - `Voxel/Models/<ModelName>/**` owns model-specific source, reference, proof, and final artifacts;
  - `Voxel/Poses/**`, `Voxel/References/**`, `Voxel/Palettes/**`, `Voxel/Templates/**`, and similar reusable content are game-local when that game chooses to use them.
- **BREAKING** voxel-store SHALL NOT own production models, reusable game poses, reusable game references, reusable palettes, reusable model templates, game rosters, or other game content after cutover.
- **BREAKING** remove Store-owned reusable model classification/profile authority: no production `domain`, `role`, `morphology`, `style.profile`, `interfaces.profile`, `poseProfile`, Collection selector/count coverage, or Store-owned purpose/profile registries.
- The factory is invoked with an explicit game-project root and scans only the deterministic `<GameProject>/Voxel/` contract. It SHALL NOT infer a game from model classification, repository name, sibling projects, or arbitrary filesystem discovery.
- **BREAKING** the canonical model source file path is the sole model identity authority. The factory deterministically normalizes that path relative to the selected game project's `Voxel/` root and derives `VoxelModelId` from it; `UnitRef`, `.unitref`, separately authored `ModelRef`, and separately authored numeric model ids are removed from the target contract.
- The model folder is the artifact boundary. Final `.vox` and optional `.animation.yaml` live directly under `Voxel/Models/<ModelName>/`; there is no `.unitref`, `Published/` directory, or consumer export/copy step.
- `Source/`, `Reference/`, and `Proof/` remain beneath the model folder as game-owned production state. Machine-owned final artifacts are regenerated in place from current authority.
- Reuse remains local to the game project. Core Raid may reuse its own poses, references, palettes, templates, or conventions without making them voxel-store or cross-game production authority.
- Voxel Store retains only factory-owned machinery: schemas/contracts, deterministic scanning, authoring/generation algorithms, validation, proof/reviewer tooling, Hero.Voxel integration, tests, and pinned toolchain dependencies.
- The deterministic contract is input-closed: the same canonical source identity, requirement, model source bytes, explicitly referenced game-local inputs, factory revision, and pinned Hero.Voxel revision SHALL resolve the same `VoxelModelId` and effective output.
- Existing 238 Store-owned models require explicit disposition before removal: migrate to an explicitly chosen game project, intentionally duplicate to explicitly approved game projects, or retire. Current combat/city classification SHALL NOT be used to infer ownership.
- Existing population/cutover changes based on reusable Store authority are frozen until their surviving work has explicit game-project disposition.
- No Unity Player, APK, or AAB build is part of this change.

## Capabilities

### New Capabilities

- `game-model-authority`: Defines the deterministic game-project `Voxel/` contract, game ownership of all production content and local reuse, in-place model artifacts, and factory-only voxel-store ownership.

### Modified Capabilities

- `model-purpose-classification`: Retire reusable Store purpose/classification/profile authority.
- `asset-authoring-pipeline`: Start from one explicit game-project requirement, resolve only explicit game-local inputs, and build the target model in place.
- `asset-compatibility`: Validate only explicit relationships inside the selected game project from authored frames and requirements.
- `asset-publication`: Treat publication/readiness as validated in-place artifact state, not Store publication/export.
- `reference-style-authority`: Move all production visual/reference/style inputs and reusable content into the owning game project.
- `store-maintenance`: Replace Store inventory/Collection expansion with deterministic scanning of one explicit game project's requirements and model state.
- `consumer-export`: Remove the export boundary; the consumer project already owns the model folder and runtime artifacts.

## Impact

- Affects all current Store-owned production models and the Tool paths that discover, classify, profile, publish, catalog, maintain, or export them.
- Removes or rewrites production authority under `Assets/**`, `Styles/**`, `Collections/**`, reusable `Store/**` registries/poses, global Catalog projections, model-intent profile routing, and consumer export.
- Adds a cross-repository game-project contract that Tool can scan and mutate only under the selected project's `Voxel/` root.
- Requires deterministic migration mapping from each adopted legacy asset to an explicit destination game project and canonical destination source path before deleting Store-owned content; old UnitRef/ModelRef values are migration evidence only, not target authority.
- Retains generic Hero.Voxel mechanisms and factory tooling; this change does not move gameplay simulation, AI, inventory, damage, economy, or other runtime business logic into voxel-store.
