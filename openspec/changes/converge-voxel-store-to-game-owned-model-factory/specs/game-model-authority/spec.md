# Spec Delta

## Purpose

Defines the deterministic boundary between voxel-store factory machinery and game-owned voxel production content.

## ADDED Requirements

### Requirement: FactoryRoot and GameRoot are separate authorities
Every target factory operation SHALL distinguish `FactoryRoot` from one explicitly selected `GameRoot`. Factory/toolchain/provider policy SHALL resolve from FactoryRoot; production requirement/source/reference/proof/generated content SHALL resolve from GameRoot.

#### Scenario: Core Raid is selected
- **WHEN** voxel-store operates on `H:\projects\core-raid`
- **THEN** Hero.Voxel/toolchain/factory policy resolve from voxel-store while production content resolves only from `H:\projects\core-raid\Voxel`

#### Scenario: Sibling game exists
- **WHEN** another repository contains matching model names
- **THEN** it is invisible to this operation unless explicitly selected as a separate GameRoot

### Requirement: The game owns the complete voxel production namespace
All production requirements, model source, references, proof, generated model artifacts, and game-local reusable voxel content SHALL live in the selected GameRoot. Voxel-store SHALL NOT persist consumer production content after cutover.

#### Scenario: Game reuses poses
- **WHEN** several models depend on one local pose file
- **THEN** that pose remains game-owned input and is referenced explicitly by those requirements

### Requirement: The target model contract has no catch-all asset manifest
The target model folder SHALL NOT require `asset.yaml` or equivalent metadata that duplicates requirement, source, identity, profile, or dependency authority.

#### Scenario: Legacy asset is migrated
- **WHEN** legacy `asset.yaml` contains useful migration information
- **THEN** migration translates that information into the destination requirement/source/dependency contract and does not copy the manifest as target authority

### Requirement: Canonical source path is the sole authored model identity
Hero.Voxel SHALL derive `VoxelModelId` from one normalized extensionless canonical source path relative to the selected `GameRoot/Voxel` root. The target contract SHALL NOT require separately authored `UnitRef`, `.unitref`, `ModelRef`, or numeric model-id authority.

#### Scenario: Same filename exists at two paths
- **WHEN** two authoritative sources share a filename but have different canonical project-relative paths
- **THEN** they derive different `VoxelModelId` values

#### Scenario: Source bytes change in place
- **WHEN** model bytes change but canonical source path is unchanged
- **THEN** `VoxelModelId` remains unchanged

#### Scenario: Source is moved or renamed
- **WHEN** canonical source path changes
- **THEN** `VoxelModelId` intentionally changes and no identity alias sidecar preserves the old value

### Requirement: Canonical source normalization is platform-independent
The canonical-source function SHALL normalize path separators, recognized source suffix, case, and containment identically across supported environments and SHALL reject absolute, escaping, or case-colliding identities.

#### Scenario: Windows and another supported environment scan the same repository
- **WHEN** the same source tree is scanned
- **THEN** each canonical source resolves the same canonical identity string and `VoxelModelId`

### Requirement: Generated artifacts cannot become source authority
Factory output SHALL use `<ModelName>.generated.vox` and optional `<ModelName>.generated.animation.yaml` directly under the model folder. Source discovery SHALL exclude those generated artifacts.

#### Scenario: Generated VOX exists beside Source
- **WHEN** folder discovery scans the game Voxel root
- **THEN** the generated VOX does not create a second model

### Requirement: Unity consumer state is derived and game-owned
Hero.Voxel Unity import/bake SHALL create disposable game-owned Unity assets and a generated model-id projection from canonical source discovery. Those outputs SHALL NOT become voxel source or identity authority.

#### Scenario: Derived Unity assets are deleted
- **WHEN** they are regenerated with unchanged canonical sources and provider revision
- **THEN** the same `VoxelModelId` values and equivalent bake outputs are restored

### Requirement: Cross-game final-model reuse is not production authority
One game's built model SHALL NOT satisfy another game's production requirement by shared identity or authority.

#### Scenario: Two games need a similarly named model
- **WHEN** each owns a canonical source under its own GameRoot
- **THEN** each model is independently owned and identified within its own source namespace
