# Spec Delta

## ADDED Requirements

### Requirement: General models declare gameplay-neutral classification and interfaces
A general reusable model SHALL describe physical/visual classification and optional physical interfaces independently from published identity and consuming-game semantics.

#### Scenario: General model declares reusable classification
- **WHEN** a general model declares morphology, form, or traits such as humanoid, building, creature, rooted, mechanical, sword, static, or grounded
- **THEN** the Store treats those values as reusable physical/visual classification and does not infer gameplay role, faction, damage, economy, AI, or progression

#### Scenario: General model exposes parent sockets
- **WHEN** a model can physically host another reusable model
- **THEN** its manifest/source may expose named socket interfaces with gameplay-neutral capabilities without changing the model's identity

#### Scenario: General model exposes child anchors
- **WHEN** a model can physically attach to another reusable model
- **THEN** its manifest/source may expose named anchor interfaces with gameplay-neutral capabilities without requiring the model to be classified as equipment

#### Scenario: General model has no physical interfaces
- **WHEN** a building, prop, environment piece, or other model exposes no reusable attachment interface
- **THEN** it remains a valid reusable model and does not fabricate sockets, anchors, or equipment metadata

## MODIFIED Requirements

### Requirement: Asset records own stable placement-neutral semantic identity
Each authored asset SHALL have one repository-owned manifest that declares a unique stable asset id, immutable semantic `UnitRef`, canonical source/reference locations, and any applicable gameplay-neutral classification/interfaces. New general models SHALL use taxonomy-neutral model identity; published identity SHALL NOT depend on classification, collection membership, Body placement ratios, or consumer-selected equipment indices.

#### Scenario: New asset declares a valid identity
- **WHEN** an avatar, equipment, or general model is added with a valid canonical id and `UnitRef` plus any applicable reusable classification/interfaces
- **THEN** the store accepts those values as the asset's stable authoring identity and includes reusable classification/interfaces in derived publication data without making them identity namespaces

#### Scenario: Ratio-composed equipment keeps placement-neutral identity
- **WHEN** equipment is composed at one or more normalized Body-bounds ratios
- **THEN** its stable id and `UnitRef` remain independent of the ratio or consumer-selected equipment index

#### Scenario: Published semantic identity changes
- **WHEN** a previously published asset changes its stable asset id or `UnitRef` without an explicit migration
- **THEN** validation fails instead of silently treating the changed value as the same published asset

#### Scenario: Published equipment changes physical form
- **WHEN** previously published equipment changes its reusable physical-form classification without an explicit migration
- **THEN** validation fails instead of silently moving the same published identity between coverage forms

#### Scenario: General model classification changes
- **WHEN** a published `model.*` asset changes gameplay-neutral classification while preserving the same ModelName, id, and UnitRef
- **THEN** the Store treats that as a classification authority change requiring current downstream coverage/style/evidence evaluation rather than deriving a new identity

### Requirement: Reusable models publish named pose authority
A reusable model that declares `poseProfile` SHALL publish current named pose authority from that Store profile. A reusable model that intentionally omits `poseProfile` SHALL be treated as static and SHALL NOT be required to fabricate animation, pose families, variants, or pose-review evidence solely to publish.

#### Scenario: Pose profile coverage is complete
- **WHEN** a model publishes every pose family and required take declared by its selected pose profile with valid loop policy and distinct choreography
- **THEN** publication accepts the pose-profile coverage

#### Scenario: Required pose is missing
- **WHEN** a model declares a pose profile but a required family, baseline take, required variant, or profile applicability is missing or invalid
- **THEN** publication fails with the specific missing or invalid pose authority

#### Scenario: Equipment and body use unrelated pose families
- **WHEN** a body publishes Commit.Left and attached equipment publishes Chop
- **THEN** publication treats those as independent model-local pose families and does not require matching names or cross-model semantics

#### Scenario: Gameplay meaning resembles a pose name
- **WHEN** a consumer interprets a model pose such as Attack, Fire, or Reload as part of gameplay
- **THEN** that gameplay meaning remains consumer-owned and does not change the Store pose-profile contract

#### Scenario: Static model omits pose profile
- **WHEN** a reusable building, prop, environment piece, or other intentionally static model declares no pose profile and its generated geometry is otherwise current
- **THEN** publication does not require animation generation, pose-family coverage, pose variants, pose comparison, or pose-review evidence for that model

### Requirement: Generated catalog projects attachment and pose coverage
Generated catalog/health output SHALL project gameplay-neutral classification, physical interfaces, static/pose-authored state, resolved pose profile when present, and structured pose coverage when applicable. Legacy avatar/equipment slot/attachment projections SHALL remain available, while static models SHALL not fabricate pose or attachment fields.

#### Scenario: Equipment is cataloged with pose coverage
- **WHEN** a conforming equipment asset publishes
- **THEN** generated catalog state reports its form, attachment capability, Mount anchor, pose families, and model-local variant coverage without becoming their authority

#### Scenario: Avatar is cataloged with pose coverage
- **WHEN** a conforming avatar publishes
- **THEN** generated catalog state reports equipment slot capability separately from structured pose-family coverage for the avatar's authored poses

#### Scenario: Dotted pose family is projected
- **WHEN** a model declares pose family `Commit.Left` and publishes `Commit.Left`, `Commit.Left.V1`, and `Commit.Left.V2`
- **THEN** generated catalog state reports one pose family named `Commit.Left` with V1 and V2 takes and does not decompose `Left` into an animation-side semantic

#### Scenario: Static general model is cataloged
- **WHEN** a published general model has classification but no pose profile or physical interfaces
- **THEN** generated catalog/health state reports its classification and static state without empty fabricated pose, slot, anchor, or mounted-context authority

### Requirement: Active asset identity follows canonical model structure
Every active asset SHALL use one canonical `ModelName` shared by its model directory and source base. Existing avatar/equipment assets retain their canonical kind-derived identities; new general models under `Assets/Models/<ModelName>` SHALL use taxonomy-neutral `model.<ModelKey>` and `voxel-store/model/<ModelKey>` identity without collection, morphology, gameplay-domain, or other classification namespace segments.

#### Scenario: Avatar identity matches its model structure
- **WHEN** an avatar is authored at `Assets/Avatars/Wraith01/asset.yaml` with source base `./Source/Wraith01`
- **THEN** its canonical identity is `id: avatar.wraith-01` and `unitRef: voxel-store/avatar/wraith-01`

#### Scenario: Equipment identity matches its model structure
- **WHEN** equipment is authored at `Assets/Equipment/Rifle02/asset.yaml` with source base `./Source/Rifle02`
- **THEN** its canonical identity is `id: equipment.rifle-02` and `unitRef: voxel-store/equipment/rifle-02`

#### Scenario: General model identity matches its model structure
- **WHEN** a new reusable model is authored at `Assets/Models/TownHall01/asset.yaml` with source base `./Source/TownHall01`
- **THEN** its canonical identity is `id: model.town-hall-01` and `unitRef: voxel-store/model/town-hall-01` regardless of whether collections classify it as a building, civic structure, dungeon landmark, or other reusable visual category

#### Scenario: Manifest identity drifts from the model structure
- **WHEN** an active asset's directory name, source-base model name, id, or UnitRef does not resolve to one canonical ModelName/ModelKey identity
- **THEN** validation fails before the asset can publish or appear in preview-plan output

#### Scenario: Identity embeds a legacy ownership namespace
- **WHEN** an active asset id or UnitRef inserts a collection/origin/classification segment such as `dungeon`, `foundation`, `humanoid`, `citizen`, or `building` that is not part of the canonical ModelName
- **THEN** validation rejects the identity even when the value is otherwise unique

#### Scenario: Existing published avatar or equipment remains active
- **WHEN** this general-model foundation is adopted without an explicit identity migration for an existing published avatar/equipment asset
- **THEN** that asset keeps its current canonical `avatar.*` or `equipment.*` id and UnitRef and is not retired or renamed merely to match new-model identity
