# consumer-export Specification

## Purpose
Defines the stable handoff from healthy published voxel-store assets into consumer game projects without exposing Store authoring, proof, grouping, or generated-file layout as game authority.

## Requirements

### Requirement: Consumer export accepts only healthy published assets
The Store SHALL export an asset for game consumption only when that asset currently satisfies publication under the same authoritative Store state used by scan and verify.

#### Scenario: Published asset is exported
- **WHEN** a requested asset is healthy and currently published
- **THEN** consumer export may materialize its consumer-ready files

#### Scenario: Candidate is not published
- **WHEN** a requested asset is unpublished, unhealthy, stale, or fails a required publication gate
- **THEN** consumer export fails for that asset and does not treat existing generated files as sufficient authority

### Requirement: Consumer export materializes effective Hero.Voxel content
Consumer export SHALL materialize the publication-validated effective geometry and, when present, effective animation required to reproduce the published model in a Hero.Voxel consumer.

#### Scenario: Pose-authored model is exported
- **WHEN** a published model has composed generated animation
- **THEN** export includes consumer geometry plus the current effective named-pose animation content
- **AND** the consumer does not need Store pose-authoring files to retain the published animation

#### Scenario: Static model is exported
- **WHEN** a published model intentionally has no animation
- **THEN** export includes consumer geometry without fabricating an animation file

### Requirement: Consumer package uses editable consumer source semantics
Exported model files SHALL use consumer-facing Hero.Voxel source names rather than Store machine-generated names.

#### Scenario: Generated Store geometry is exported
- **WHEN** published geometry is held by the Store as a deterministic generated artifact
- **THEN** the consumer package exposes it as `<ModelName>.vox`
- **AND** it does not expose a `.generated.vox` filename

#### Scenario: Generated Store animation is exported
- **WHEN** published animation is held by the Store as a deterministic generated artifact
- **THEN** the consumer package exposes it as `<ModelName>.animation.yaml`
- **AND** it does not expose a `.animation.generated.yaml` filename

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

### Requirement: Consumer export is deterministic and replaceable
Equivalent published Store inputs SHALL produce equivalent consumer package content, and repeated export SHALL converge without creating a second routing or identity catalog.

#### Scenario: Export repeats without authority changes
- **WHEN** the same published assets are exported again with unchanged effective content and identity
- **THEN** the resulting consumer files are equivalent and no additional identity mapping is introduced

#### Scenario: Published content changes behind stable identity
- **WHEN** a model is republished with changed valid geometry or animation while preserving its published UnitRef
- **THEN** the next export replaces the consumer content behind that same UnitRef without requiring a game-side identity migration
