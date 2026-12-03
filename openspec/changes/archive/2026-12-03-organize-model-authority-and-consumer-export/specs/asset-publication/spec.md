# Spec Delta

## MODIFIED Requirements

### Requirement: Hero.Voxel source ownership remains canonical
Spec-driven assets SHALL keep editable VoxelSpec/palette authority under model-local `Source/` and machine-owned deterministic Hero.Voxel outputs under model-local `Generated/`. Generated outputs SHALL remain reproducible and SHALL NOT become manually edited authoring authority.

#### Scenario: Spec-driven asset is generated
- **WHEN** the store compiles a valid VoxelSpec asset
- **THEN** generated geometry is written beneath that asset's `Generated/` directory
- **AND** generated animation is written there when effective animation exists
- **AND** `Source/` remains free of machine-generated geometry or animation output

#### Scenario: Generated artifact differs from reproducible output
- **WHEN** a checked generated output does not match deterministic generation from its authoritative source inputs
- **THEN** the asset is unhealthy and cannot satisfy publication until the generated artifact is refreshed or the authoritative source is intentionally changed

#### Scenario: Generated directory is deleted
- **WHEN** model-local `Generated/` output is removed while authoritative Store inputs remain current
- **THEN** ordinary generation can reconstruct equivalent generated geometry and animation without changing identity or authoring authority

### Requirement: Active asset identity follows canonical model structure
Every active asset SHALL use one canonical `ModelName` shared by its model directory and authored source base. Existing avatar/equipment assets retain kind-derived identities; general models under `Assets/Models/<MorphologyGroup>/<ModelName>` SHALL retain taxonomy-neutral `model.<ModelKey>` and `voxel-store/model/<ModelKey>` identity without grouping or classification namespace segments.

#### Scenario: Avatar identity matches its model structure
- **WHEN** an avatar is authored at `Assets/Avatars/Wraith01/asset.yaml` with source base `./Source/Wraith01`
- **THEN** its canonical identity is `id: avatar.wraith-01` and `unitRef: voxel-store/avatar/wraith-01`

#### Scenario: Equipment identity matches its model structure
- **WHEN** equipment is authored at `Assets/Equipment/Rifle02/asset.yaml` with source base `./Source/Rifle02`
- **THEN** its canonical identity is `id: equipment.rifle-02` and `unitRef: voxel-store/equipment/rifle-02`

#### Scenario: General model identity matches its model structure
- **WHEN** a reusable humanoid model is authored at `Assets/Models/Humanoids/BoneArcher01/asset.yaml` with source base `./Source/BoneArcher01`
- **THEN** its canonical identity is `id: model.bone-archer-01` and `unitRef: voxel-store/model/bone-archer-01`
- **AND** `Humanoids` does not participate in ModelKey, id, or UnitRef

#### Scenario: Manifest identity drifts from the model structure
- **WHEN** an active asset's directory ModelName, source-base model name, id, or UnitRef does not resolve to one canonical ModelName/ModelKey identity
- **THEN** validation fails before the asset can publish or appear in preview-plan output

#### Scenario: Identity embeds a legacy ownership namespace
- **WHEN** an active asset id or UnitRef inserts a collection/origin/classification/grouping segment such as `dungeon`, `foundation`, `humanoid`, `citizen`, or `building` that is not part of the canonical ModelName
- **THEN** validation rejects the identity even when the value is otherwise unique

#### Scenario: Existing published avatar or equipment remains active
- **WHEN** the grouped general-model layout is adopted without an explicit identity migration for an existing published avatar/equipment asset
- **THEN** that asset keeps its current canonical `avatar.*` or `equipment.*` id and UnitRef and is not retired or renamed merely to match the new model organization

## ADDED Requirements

### Requirement: General model grouping matches declared morphology
Each active `model.*` asset SHALL live under the canonical one-level morphology group corresponding to its authoritative `classification.morphology`.

#### Scenario: Current morphology is grouped canonically
- **WHEN** a model declares morphology `humanoid`, `creature`, `structure`, or `prop`
- **THEN** its asset root is beneath `Humanoids`, `Creatures`, `Structures`, or `Props` respectively

#### Scenario: Group and morphology disagree
- **WHEN** a model's morphology does not match its enclosing canonical morphology group
- **THEN** validation fails before publication

#### Scenario: Semantic traits change
- **WHEN** collection membership, form, traits, origin, game usage, or other metadata changes while morphology stays the same
- **THEN** the model remains in the same morphology group and does not gain deeper semantic path nesting

### Requirement: Model-local durable domains remain separated
An active Store asset SHALL keep authored source, deterministic generated output, reference authority, and proof evidence in distinct model-local domains.

#### Scenario: Model asset root is inspected
- **WHEN** a spec-driven asset uses the canonical separated layout
- **THEN** editable authoring files are under `Source/`, generated provider outputs are under `Generated/`, reference authority is under `Reference/`, and downstream evidence is under `Proof/`

#### Scenario: Legacy proof alias duplicates canonical proof
- **WHEN** a legacy proof directory such as `Proof/PartReview` no longer owns publication authority and canonical `Proof/Parts` evidence exists
- **THEN** publication does not require the legacy alias and migration may remove it without changing accepted proof semantics

#### Scenario: Transient review input exists
- **WHEN** a review-input file is used only to drive a review interaction and accepted review evidence is recorded separately
- **THEN** publication does not require that transient input to remain as durable authority
