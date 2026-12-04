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
The model's final `.vox`, optional animation artifact, and game-declared identity handoff SHALL live directly beneath `Voxel/Models/<ModelName>/`. The factory SHALL NOT flatten them into a separate consumer-root package.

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

**Migration**: The game declares identity and the in-place model artifact preserves it directly.

### Requirement: Consumer model export is flat
**Reason**: Flat export is replaced by the model-folder artifact boundary.

**Migration**: Consume runtime artifacts directly from `Voxel/Models/<ModelName>/`.
