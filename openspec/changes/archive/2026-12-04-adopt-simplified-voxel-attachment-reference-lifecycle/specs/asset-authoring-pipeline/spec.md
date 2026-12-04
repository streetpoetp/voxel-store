# Spec Delta

## ADDED Requirements

### Requirement: Pose composition excludes retired attachment reference influence
Reusable pose authority and model-local pose overrides SHALL author only provider-supported model-local transform animation and metadata. They SHALL NOT author clip-level `referenceInfluence`.

#### Scenario: Reusable pose authors retired attachment influence
- **WHEN** a reusable pose take declares clip-level `referenceInfluence`
- **THEN** Source/composition rejects the take as incompatible with the pinned Hero.Voxel contract
- **AND** generation does not silently omit or reinterpret the removed channel

#### Scenario: Local pose override authors retired attachment influence
- **WHEN** a model-local pose override declares clip-level `referenceInfluence`
- **THEN** composition rejects the stale override before generated provider animation is accepted

#### Scenario: Provider animation is generated from current pose authority
- **WHEN** current reusable pose data and local overrides pass composition under the pinned provider
- **THEN** generated animation contains only supported model-local animation data and explicit pose family metadata
- **AND** no attachment-influence channel is emitted

### Requirement: Detached-object motion is outside attached Store pose authority
Store pose profiles SHALL NOT require `Drop` as an attached-equipment pose family. A reusable pose take SHALL NOT represent independent model-root drop, throw, flight, or settle motion while the model remains attached.

#### Scenario: Equipment profile currently requires Drop
- **WHEN** an equipment pose profile is migrated to the exact-mounted provider contract
- **THEN** its required family set removes `Drop`
- **AND** its remaining held/local pose families keep their existing purpose

#### Scenario: Consumer needs true drop or throw motion
- **WHEN** a consuming game needs an equipment model to move independently from its holder
- **THEN** that motion begins after explicit detach/remove through consumer-owned scene presentation
- **AND** Store pose authoring does not create an attached replacement pose family for that trajectory

#### Scenario: Held action has large local motion
- **WHEN** a held pose such as Strike, Swing, Release, or Cast animates the equipment's authored part transforms
- **THEN** Store may retain that model-local choreography while the attachment root remains governed by provider attachment topology
