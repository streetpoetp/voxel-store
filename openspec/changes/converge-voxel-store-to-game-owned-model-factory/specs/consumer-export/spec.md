# Spec Delta

## ADDED Requirements

### Requirement: Steady-state production has no consumer export boundary
The selected game project SHALL already be the authoritative owner and consumer of its voxel artifacts. Voxel-store SHALL build/verify those artifacts in place and SHALL NOT require a second export/copy step for normal production.

#### Scenario: Model becomes ready
- **WHEN** a model passes generation and proof
- **THEN** the consuming game can use the artifacts directly from its own model folder

#### Scenario: Export command is requested by the normal pipeline
- **WHEN** steady-state production attempts to materialize a duplicate consumer package
- **THEN** the target architecture treats that step as unnecessary

### Requirement: Runtime artifact handoff stays inside the model folder
The model's final `.vox` and optional animation artifact SHALL live directly beneath `Voxel/Models/<ModelName>/`. Runtime `VoxelModelId` SHALL be derived from the canonical source identity; no `.unitref` or other identity handoff file SHALL be required.

#### Scenario: Several models exist
- **WHEN** a game owns several ready models
- **THEN** each model's runtime artifacts remain under its own model directory

### Requirement: Legacy cross-repository copying is migration only
Tooling MAY copy legacy Store-owned content into an explicitly approved destination game project during cutover, but such copying SHALL be classified as migration and SHALL NOT remain the steady-state consumer contract.

#### Scenario: Legacy model is adopted
- **WHEN** a Store-owned model is migrated to Core Raid
- **THEN** the migration verifies the destination model and then normal future builds happen in place in Core Raid

## REMOVED Requirements

### Requirement: Consumer package preserves stable UnitRef identity
**Reason**: There is no separate consumer package after cutover.

**Migration**: Remove the export sidecar and derive runtime identity from the canonical source path instead.

### Requirement: Consumer model export is flat
**Reason**: Flat export is replaced by the model-folder artifact boundary.

**Migration**: Consume runtime artifacts directly from `Voxel/Models/<ModelName>/`.
