# Spec Delta

## ADDED Requirements

### Requirement: Readiness is validated in-place state
A model SHALL be ready only when its current GameRoot requirement, canonical source, explicit dependency closure, generated-only artifacts, and required proof agree. Readiness SHALL NOT require a Store publication package or file move.

#### Scenario: Current model passes all gates
- **WHEN** current inputs/generated artifacts/proof agree
- **THEN** the model is ready in place

#### Scenario: An authoritative input changes
- **WHEN** source, requirement, or an explicit dependency changes
- **THEN** the model becomes stale until rebuilt/reproved

### Requirement: Ready artifacts use generated-only model-root names
Readiness SHALL require `<ModelName>.generated.vox` and optional `<ModelName>.generated.animation.yaml` directly beneath the model folder and SHALL reject a second Published/export authority.

#### Scenario: Runtime content is current
- **WHEN** a model is ready
- **THEN** its game-owned generated interchange artifacts are current under its model folder

### Requirement: Runtime identity is derived from canonical source path
Readiness SHALL validate that every baked/runtime `VoxelModelId` equals Hero.Voxel's deterministic id derived from normalized canonical source identity.

#### Scenario: Source bytes change at the same path
- **WHEN** content changes without source move/rename
- **THEN** model proof/artifacts may become stale but id remains unchanged

#### Scenario: Canonical source changes
- **WHEN** source is moved or renamed
- **THEN** readiness requires the newly derived id and records an intentional identity migration

### Requirement: Unity bake and model index are disposable projections
Consumer Unity assembly/animation assets and generated model-index/code SHALL be reproducible from current generated model artifacts, canonical source identities, and pinned provider revision. They SHALL NOT become publication authority.

#### Scenario: Derived Unity state is removed
- **WHEN** consumer bake/index is regenerated
- **THEN** readiness/identity is restored without authored ref metadata

### Requirement: Production metadata omits retired Store authority
A ready model SHALL NOT require Store domain, role, morphology, form, style profile, interface profile, pose profile, Collection authority, asset Id, UnitRef, or target asset manifest.

#### Scenario: Game-owned model validates
- **WHEN** requirement/source/dependencies/generated/proof satisfy the target contract
- **THEN** readiness does not depend on legacy Store metadata

### Requirement: Proof is game-owned
Required proof SHALL live beneath the selected GameRoot model/evidence paths and bind to exact effective inputs plus provider/factory revision.

#### Scenario: Visual proof passes
- **WHEN** acceptance is sealed
- **THEN** evidence remains game-owned and voxel-store keeps no authoritative copy

### Requirement: Factory diagnostics are derived
Voxel-store MAY derive readiness/health diagnostics for the selected GameRoot but SHALL NOT persist a global cross-game production Catalog.

#### Scenario: Two games are scanned
- **WHEN** Core Raid and City Builder are evaluated separately
- **THEN** neither scan changes the other's production authority

## REMOVED Requirements

### Requirement: Asset records own stable placement-neutral semantic identity
**Reason**: Runtime identity is derived from canonical source path.

**Migration**: Preserve/change identity by preserving/changing canonical destination source path.

### Requirement: Published identity is independent of repository collection paths
**Reason**: Store Collection identity is retired.

**Migration**: Canonical source path is identity by design.

### Requirement: Asset metadata remains gameplay-neutral
**Reason**: Legacy asset manifest/profile metadata is retired.

**Migration**: Keep game production needs in requirement and actual model data in source.

### Requirement: Reusable models publish named pose authority
**Reason**: Cross-game reusable pose/model authority is retired.

**Migration**: Validate exact poses in the selected game model.

### Requirement: Generated catalog projects attachment and pose coverage
**Reason**: Global Store Catalog authority is retired.

**Migration**: Derive selected-GameRoot diagnostics.

### Requirement: Animation variants inherit pose-family loop policy
**Reason**: Global pose-family policy is retired.

**Migration**: Keep required playback metadata in explicit game-local/model-local animation inputs.

### Requirement: Active asset identity follows canonical model structure
**Reason**: Old Store hierarchy/manifest identity is retired.

**Migration**: Derive id from canonical GameRoot source path.

### Requirement: General models declare gameplay-neutral classification and interfaces
**Reason**: Reusable classification/profile authority is retired.

**Migration**: Keep concrete interfaces in source/requirement.

### Requirement: General model grouping matches declared morphology
**Reason**: Morphology is not target filesystem authority.

**Migration**: Organize by game-owned model boundary.
