# Spec Delta

## MODIFIED Requirements

### Requirement: Consumer package preserves stable UnitRef identity
Every exported model SHALL include its current published `unitRef` as the consumer identity handoff, and export SHALL NOT derive replacement identity from Store domain, role, morphology, style profile, interface profile, Collection membership, or repository path. Legacy avatar/equipment UnitRefs SHALL NOT be emitted after their explicit migration to `model.*` identity.

#### Scenario: Morphology-grouped model is exported
- **WHEN** `BoneArcher01` is stored beneath its canonical combat/actor/humanoid organization and publishes `voxel-store/model/bone-archer-01`
- **THEN** its exported `BoneArcher01.unitref` contains exactly `voxel-store/model/bone-archer-01`
- **AND** no domain, role, morphology, style-profile, or interface-profile segment is added

#### Scenario: Store path changes without identity migration
- **WHEN** a published model moves within allowed Store organizational paths while preserving ModelName and active model identity
- **THEN** repeated export preserves the same UnitRef and therefore the same derived `VoxelModelId`

#### Scenario: Legacy avatar or equipment has migrated
- **WHEN** a former `avatar.*` or `equipment.*` asset has been explicitly migrated to `model.*` identity
- **THEN** export writes only the new `voxel-store/model/<ModelKey>` UnitRef and does not emit the retired legacy UnitRef as an alias

### Requirement: Consumer model export is flat
Exported model source files SHALL be materialized directly beneath the selected consumer model-source root rather than reproducing Store domain, role, morphology, style/profile, Reference, Proof, Source, or Generated organization.

#### Scenario: Multiple morphologies are exported
- **WHEN** combat, city, shared, or defense models with different roles and morphologies are exported to one consumer root
- **THEN** each model's `.vox`, optional `.animation.yaml`, and `.unitref` files are directly discoverable from that root
- **AND** no Store domain/role/morphology hierarchy is required by the consumer package

#### Scenario: Store evidence exists
- **WHEN** a published Store model has domain/role classification, style/interface/pose profiles, `Reference/`, `Proof/`, manifest, Catalog, or other Store-only authority
- **THEN** those Store organization/evidence files are not copied into the ordinary consumer model package

#### Scenario: Flat export names collide
- **WHEN** two requested published models would materialize the same consumer filename stem in one export root
- **THEN** export fails with the colliding model identities
- **AND** it does not invent domain, role, morphology, kind, numeric, or routing suffixes to hide the collision
