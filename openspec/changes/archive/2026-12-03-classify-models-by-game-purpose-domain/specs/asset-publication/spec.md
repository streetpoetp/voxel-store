# Spec Delta

## MODIFIED Requirements

### Requirement: Asset records own stable placement-neutral semantic identity
Each authored asset SHALL have one repository-owned manifest that declares a unique stable asset id, immutable semantic `UnitRef`, canonical source/reference locations, and reusable purpose/physical classification plus interfaces when applicable. Active production assets SHALL use taxonomy-neutral model identity; published identity SHALL NOT depend on domain, role, morphology, profile selection, collection membership, Body placement ratios, or consumer-selected indices.

#### Scenario: New asset declares a valid identity
- **WHEN** a model is added with canonical `model.<ModelKey>` id and `voxel-store/model/<ModelKey>` UnitRef plus applicable reusable classification/profiles/interfaces
- **THEN** the Store accepts those values as stable authoring identity and projects reusable metadata without making it an identity namespace

#### Scenario: Ratio-composed equipment keeps placement-neutral identity
- **WHEN** an attachable model is composed at one or more normalized Body-bounds ratios
- **THEN** its stable id and `UnitRef` remain independent of the ratio or consumer-selected attachment index

#### Scenario: Published semantic identity changes
- **WHEN** a previously published asset changes its stable asset id or `UnitRef` without an explicit migration
- **THEN** validation fails instead of silently treating the changed value as the same published asset

#### Scenario: Published equipment changes physical form
- **WHEN** a published model changes reusable physical-form classification while preserving identity
- **THEN** the Store treats that as classification authority change requiring current downstream profile, compatibility, coverage, style, and evidence evaluation rather than deriving a new identity

#### Scenario: General model classification changes
- **WHEN** a published model changes domain, role, morphology, style profile, interface profile, or pose profile while preserving ModelName, id, and UnitRef
- **THEN** the Store treats that as presentation/classification authority change requiring current downstream evaluation rather than deriving a new identity

### Requirement: Asset metadata remains gameplay-neutral
Store-level asset contracts SHALL allow reusable gameplay-purpose classification and presentation profiles while remaining neutral to consuming-game mechanics. They MAY own domain, role, physical form, style profile, pose profile, physical-interface profile, visual identity, construction, compatibility, bounds, and evidence, but SHALL NOT own damage, rarity, AI, progression, economy, balance, attack results, targeting, inventory occupancy, or project-specific behavior.

#### Scenario: Gameplay metadata is placed in an asset manifest
- **WHEN** an asset manifest attempts to declare damage, rarity, attack result, AI behavior, economy, progression, targeting, or required inventory occupancy as Store authority
- **THEN** Store validation rejects that ownership rather than publishing it as reusable voxel metadata

#### Scenario: Combat purpose is declared
- **WHEN** a model declares reusable combat domain/role and a combat presentation profile
- **THEN** the Store accepts that presentation-purpose metadata without inferring damage, attack behavior, balance, faction, or AI

#### Scenario: Equipment declares a physical form
- **WHEN** a model declares a physical form such as sword, bow, spear, or rifle solely to distinguish reusable visual, interface, style, or coverage contracts
- **THEN** the Store accepts that classification without assigning combat mechanics or handed inventory meaning

### Requirement: Generated catalog projects attachment and pose coverage
Generated catalog/health output SHALL project domain, role, morphology, reusable physical classification, style profile, optional interface profile, physical interfaces, static/pose-authored state, resolved pose profile, and explicit pose-family-to-named-take coverage when applicable. Static models SHALL not fabricate pose or attachment fields, and catalog projection SHALL not infer semantics by parsing names.

#### Scenario: Equipment is cataloged with pose coverage
- **WHEN** a conforming handheld combat model publishes
- **THEN** generated catalog state reports its purpose classification, style/interface profiles, attachment capability/anchor, explicit pose families, and named takes without becoming their authority

#### Scenario: Avatar is cataloged with pose coverage
- **WHEN** a conforming combat holder model publishes
- **THEN** generated catalog state reports its purpose classification, style/interface profiles, hand-slot capability separately from explicit pose-family and take coverage

#### Scenario: Dotted pose family is projected
- **WHEN** a model publishes family `Sweep` with takes `Sweep.Horizontal` and `Sweep.Reverse`
- **THEN** generated catalog state reports both exact take names under explicit family `Sweep` without parsing dotted name segments

#### Scenario: Static general model is cataloged
- **WHEN** a published model has purpose/physical classification but no pose profile or physical interfaces
- **THEN** generated catalog/health state reports its classification, style profile, and static state without empty fabricated pose, slot, anchor, or mounted-context authority

### Requirement: Active asset identity follows canonical model structure
Every active production asset SHALL use `kind: model`, one canonical `ModelName` shared by model directory and authored source base, and taxonomy-neutral `model.<ModelKey>` / `voxel-store/model/<ModelKey>` identity. Active models SHALL live under `Assets/Models/<Domain>/<Role>/<Morphology>/<ModelName>` without classification segments entering ModelKey, id, or UnitRef.

#### Scenario: General model identity matches its model structure
- **WHEN** `BoneArcher01` is authored beneath its canonical combat/actor/humanoid path with source base `./Source/BoneArcher01`
- **THEN** its identity remains `model.bone-archer-01` / `voxel-store/model/bone-archer-01`
- **AND** combat, actor, and humanoid do not participate in identity

#### Scenario: City building identity matches its model structure
- **WHEN** `BakeryShop01` is authored beneath its canonical city/building/structure path
- **THEN** its identity remains `model.bakery-shop-01` / `voxel-store/model/bakery-shop-01`

#### Scenario: Avatar identity matches its model structure
- **WHEN** former avatar `Wraith01` is explicitly migrated into the unified model tree
- **THEN** its active identity becomes `model.wraith-01` / `voxel-store/model/wraith-01` and no `avatar.*` identity remains active

#### Scenario: Equipment identity matches its model structure
- **WHEN** former equipment `Rifle02` is explicitly migrated into the unified model tree
- **THEN** its active identity becomes `model.rifle-02` / `voxel-store/model/rifle-02` and no `equipment.*` identity remains active

#### Scenario: Manifest identity drifts from the model structure
- **WHEN** an active model's directory ModelName, source-base model name, id, or UnitRef does not resolve to one canonical ModelName/ModelKey identity
- **THEN** validation fails before the asset can publish or appear in preview-plan output

#### Scenario: Identity embeds a legacy ownership namespace
- **WHEN** an active model id or UnitRef inserts domain, role, morphology, collection, project, or other grouping segments not present in canonical ModelName
- **THEN** validation rejects the identity even when the value is otherwise unique

#### Scenario: Existing published avatar or equipment remains active
- **WHEN** an active manifest still declares `kind: avatar`, `kind: equipment`, `avatar.*`, or `equipment.*` identity after the approved unified-model migration
- **THEN** validation rejects it and requires the explicit legacy-to-model identity migration

### Requirement: Legacy active identities migrate explicitly and remain reserved
When an active published asset moves onto the unified model identity convention, migration SHALL replace id and UnitRef as one explicit authority change and SHALL reserve the complete previous identity pair in retired history. Legacy avatar/equipment pairs SHALL NOT remain active aliases.

#### Scenario: Existing published asset adopts the canonical identity
- **WHEN** a published legacy avatar or equipment asset is explicitly migrated while preserving its canonical ModelName
- **THEN** the active manifest adopts canonical `model.<ModelKey>` / `voxel-store/model/<ModelKey>` identity and the complete previous pair is recorded as retired

#### Scenario: Existing avatar adopts unified model identity
- **WHEN** published `avatar.wraith-01` / `voxel-store/avatar/wraith-01` is migrated while canonical ModelName remains `Wraith01`
- **THEN** the active manifest becomes `model.wraith-01` / `voxel-store/model/wraith-01` and the previous pair is recorded as retired

#### Scenario: Existing equipment adopts unified model identity
- **WHEN** published `equipment.rifle-02` / `voxel-store/equipment/rifle-02` is migrated while canonical ModelName remains `Rifle02`
- **THEN** the active manifest becomes `model.rifle-02` / `voxel-store/model/rifle-02` and the previous pair is recorded as retired

#### Scenario: Migrated legacy identity is reused later
- **WHEN** a future asset attempts to declare an id or UnitRef reserved by this migration
- **THEN** validation fails under the retired-identity rule

#### Scenario: Migration updates identity-bearing evidence
- **WHEN** an active id or UnitRef changes under this migration
- **THEN** compatibility evidence and derived catalog/health/preview/export projections are regenerated or renamed from current authority so no active derived record retains the legacy identity

#### Scenario: Migration does not redesign the model
- **WHEN** an asset receives only the approved identity/classification migration
- **THEN** its ModelName, effective geometry, effective animation, authored physical frames, and accepted visual authority remain unchanged unless another explicit design task changes them

### Requirement: General models declare gameplay-neutral classification and interfaces
A reusable model SHALL declare reusable purpose classification, physical classification, style profile, optional interface profile, and optional physical interfaces independently from published identity and consuming-game mechanics. Purpose classification may select presentation contracts but SHALL NOT create attachment relationships or gameplay behavior by itself.

#### Scenario: General model declares reusable classification
- **WHEN** a model declares domain, role, morphology, form, or traits
- **THEN** the Store uses those values for reusable presentation, organization, profile resolution, and coverage without inferring damage, economy, AI, balance, or progression

#### Scenario: General model exposes parent sockets
- **WHEN** a model can physically host another reusable model
- **THEN** its manifest/source may expose named socket interfaces consistent with its optional interface profile without changing model identity

#### Scenario: General model exposes child anchors
- **WHEN** a model can physically attach to another reusable model
- **THEN** its manifest/source may expose named anchor interfaces consistent with its optional interface profile without requiring a legacy equipment kind

#### Scenario: General model has no physical interfaces
- **WHEN** a building, prop, environment piece, creature, or other model exposes no reusable attachment interface
- **THEN** it remains valid, omits `interface.profile`, and does not fabricate sockets, anchors, or equipment metadata
