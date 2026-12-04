# Spec Delta

## ADDED Requirements

### Requirement: Readiness is validated in-place state
A model SHALL be considered ready/published only when its current game requirement, explicit input closure, Source, final runtime artifacts, and required proof agree. Readiness SHALL be state over the game-owned model folder, not a Store-owned package or separate publication directory.

#### Scenario: Current model passes all gates
- **WHEN** current artifacts and proof satisfy the exact current requirement/input closure
- **THEN** the model is ready in place

#### Scenario: An authoritative input changes
- **WHEN** the requirement, Source, or an explicitly referenced production input changes
- **THEN** the model becomes stale until rebuilt/reproved

### Requirement: Final runtime artifacts live directly under the model root
Publication/readiness SHALL require the final runtime artifacts directly beneath `<GameProject>/Voxel/Models/<ModelName>/`. A `Published/` or Store export location SHALL NOT be required.

#### Scenario: Runtime consumes a model
- **WHEN** the game loads a ready model
- **THEN** it consumes the artifact from its own model folder

### Requirement: Runtime identity is derived from canonical source path
Readiness SHALL validate that the baked/runtime `VoxelModelId` equals the deterministic identity derived from the model's normalized canonical source path. Publication SHALL NOT preserve a separately authored UnitRef/ModelRef/numeric identity.

#### Scenario: Source bytes change at the same canonical path
- **WHEN** model content changes without moving or renaming its canonical source
- **THEN** the derived `VoxelModelId` remains unchanged while content/proof may become stale

#### Scenario: Canonical source path changes
- **WHEN** the canonical source file is moved or renamed
- **THEN** readiness requires the new derived `VoxelModelId` and treats the change as an intentional identity migration

### Requirement: Production metadata omits retired Store classification and profiles
A ready model SHALL NOT require Store domain, role, morphology, form, style-profile, interface-profile, pose-profile, or Collection authority. Concrete model-local interfaces and exact game-required poses remain valid production data.

#### Scenario: Game-owned model is validated
- **WHEN** the requirement/source/artifacts satisfy the selected game contract
- **THEN** readiness does not depend on retired Store metadata

### Requirement: Proof is stored with the game model
Required proof/evidence SHALL be written beneath the selected game project's model/evidence paths and bound to the exact effective input closure. Voxel-store SHALL NOT retain a separate authoritative copy of consumer proof.

#### Scenario: Visual proof is accepted
- **WHEN** a model passes visual acceptance
- **THEN** the accepted proof remains in that game project's model boundary

### Requirement: Factory diagnostics do not become a Store-owned game catalog
Voxel-store MAY derive health/readiness diagnostics while scanning a selected game project, but SHALL NOT persist a global authoritative consumer-model Catalog in voxel-store after cutover. Any persisted game-specific derived state SHALL be owned by that game project.

#### Scenario: Two games are scanned separately
- **WHEN** the factory scans Core Raid and City Builder
- **THEN** neither scan creates a cross-game production catalog that can affect the other

## REMOVED Requirements

### Requirement: Asset records own stable placement-neutral semantic identity
**Reason**: Runtime identity is now derived from the canonical game-owned source path, not reusable Store identity or separate metadata.

**Migration**: Preserve or intentionally change identity by preserving or changing the canonical destination source path.

### Requirement: Published identity is independent of repository collection paths
**Reason**: Store collection organization is retired and game-project ownership is explicit.

**Migration**: Identity follows the normalized canonical source path by design; any move/rename is an explicit identity migration.

### Requirement: Asset metadata remains gameplay-neutral
**Reason**: The existing requirement blesses retired reusable classification/profile metadata.

**Migration**: Keep voxel production requirements presentation-focused while gameplay business logic remains outside the factory.

### Requirement: Reusable models publish named pose authority
**Reason**: Cross-game reusable model/pose authority is retired.

**Migration**: Validate exact poses required by the selected game model.

### Requirement: Generated catalog projects attachment and pose coverage
**Reason**: Global Store Catalog authority is retired.

**Migration**: Derive selected-project diagnostics from concrete model state.

### Requirement: Animation variants inherit pose-family loop policy
**Reason**: Global Store pose-family policy is retired.

**Migration**: Store required playback metadata with the game-local/model-local animation authority.

### Requirement: Active asset identity follows canonical model structure
**Reason**: The old Store-owned model hierarchy is retired.

**Migration**: Use `<GameProject>/Voxel/Models/<ModelName>/` and derive `VoxelModelId` from the canonical source path.

### Requirement: General models declare gameplay-neutral classification and interfaces
**Reason**: Reusable classification/profile metadata is retired.

**Migration**: Keep concrete authored interfaces and explicit game production requirements.

### Requirement: General model grouping matches declared morphology
**Reason**: Morphology is no longer canonical production organization.

**Migration**: Organize by the game-owned model boundary.
