# Spec Delta

## ADDED Requirements

### Requirement: Style profiles specialize one reusable style family
A model style profile SHALL resolve beneath one reusable style family and SHALL define narrower presentation-purpose authority without replacing the family's shared visual grammar. Profile identity SHALL be reusable across projects and SHALL NOT be a Collection or game-project name.

#### Scenario: Combat and city share one voxel family
- **WHEN** combat and city models both use `low-resolution-voxel.v1` but require different silhouette/material/readability emphasis
- **THEN** they may resolve different style profiles beneath the same family while retaining the common voxel grammar

#### Scenario: Project-specific style profile is proposed
- **WHEN** a style profile is named for one consuming project rather than a reusable presentation purpose
- **THEN** style authority rejects that profile as project ownership rather than reusable Store style

## MODIFIED Requirements

### Requirement: Assets resolve reusable style authority independently of collections
Each model SHALL declare a reusable style family and style profile that resolve from repository-owned `Styles/**` authority. Collection identity SHALL NOT substitute for either style identity, and domain/role SHALL constrain profile applicability without making a consuming project the style owner.

#### Scenario: Combat collection uses low-resolution voxel assets
- **WHEN** a combat model declares `low-resolution-voxel.v1` plus a compatible combat style profile
- **THEN** its visual provenance resolves from that family/profile authority without requiring a combat Collection or project name to become the style id

#### Scenario: City model uses a different profile in the same family
- **WHEN** a city model declares the same family but a city-compatible style profile
- **THEN** validation resolves the city profile and shared family authority rather than inheriting combat-specific style scope

#### Scenario: Store default style differs from an asset style
- **WHEN** a valid model explicitly declares a different supported family/profile combination from the Store authoring default
- **THEN** validation resolves the model-declared style authority rather than rejecting it solely for differing from the default

### Requirement: Low-resolution voxel style is the V1 reference-image authority
The `low-resolution-voxel.v1` family SHALL preserve shared high-fidelity voxel-art language through common references while allowing reusable domain/role style profiles to select narrower combat, city, defense, shared, and physical-form examples. Product Target generation SHALL consume common plus all matching profile authority without letting narrower examples reduce shared visual quality.

#### Scenario: Agent generates a new V1 reference sheet
- **WHEN** an authored model selects `low-resolution-voxel.v1` and a valid style profile
- **THEN** generation uses the shared grammar plus every applicable profile/scoped style input while canonical Hero.Voxel construction rules remain authoritative

#### Scenario: Agent generates a new V1 Product Target
- **WHEN** a target-driven model uses `low-resolution-voxel.v1`
- **THEN** Product Target generation uses applicable common high-fidelity references together with every matching style-profile and physical-classification scope

#### Scenario: Equipment-specific board is simpler than common style authority
- **WHEN** a handheld-model construction board communicates form clearly but is materially less visually rich than applicable common/profile style references
- **THEN** the board remains supplemental construction guidance and does not cap Product Target silhouette richness, material hierarchy, or meaningful detail density

#### Scenario: Agent generates a V1 avatar reference
- **WHEN** a combat actor model uses a combat style profile
- **THEN** generation uses common V1 grammar plus matching combat/actor and physical-form examples without requiring legacy avatar style ownership

#### Scenario: Agent generates a V1 equipment reference
- **WHEN** a combat equipment-role model uses a compatible handheld style profile
- **THEN** generation uses common V1 grammar plus matching combat/equipment and physical-form examples without requiring legacy equipment kind authority

#### Scenario: Agent generates a V1 building reference
- **WHEN** a city building model with structure morphology uses its city style profile
- **THEN** generation uses common low-resolution grammar plus matching city/building/structure authority without requiring combat examples

#### Scenario: Equipment reference stops at a primitive primary silhouette
- **WHEN** a handheld model has recognizable overall form but omits useful secondary construction supported by its applicable style authority
- **THEN** the reference does not satisfy V1 style authority until purposeful secondary construction detail is restored

#### Scenario: Equipment reference becomes realistically or noisily over-detailed
- **WHEN** added detail reduces chunky voxel readability through realistic micro-detail, dense noise, or accents that do not clarify construction
- **THEN** the reference does not satisfy V1 style authority until simplified back to the approved family/profile grammar

#### Scenario: Equipment uses detail-count as a substitute for visual quality
- **WHEN** a model reaches an arbitrary box, voxel, or accent count without improving readable construction or reference fidelity
- **THEN** that count alone does not satisfy V1 style authority

### Requirement: Style authority is included in visual evidence provenance
Accepted reference evidence SHALL identify both active style family and style profile plus only concrete common/scoped inputs applicable to the model. A change to applicable family/profile authority SHALL stale that model's visual acceptance; unrelated profile changes SHALL NOT stale it.

#### Scenario: Style-reference input changes after acceptance
- **WHEN** any family/profile style input applicable to an accepted model changes after reference acceptance
- **THEN** that model's previous visual acceptance becomes stale until re-audited against current applicable style authority

#### Scenario: Common style authority changes
- **WHEN** a common family reference or mapping changes
- **THEN** previously accepted models using that family become stale until visually re-audited

#### Scenario: Equipment-only style authority changes
- **WHEN** only combat-profile style authority changes
- **THEN** accepted matching combat models become stale while city/defense/shared models outside that profile remain current

#### Scenario: Avatar-only style authority changes
- **WHEN** only city-profile style authority changes
- **THEN** accepted matching city models become stale while unrelated combat/defense/shared models remain current

#### Scenario: Building style scope changes
- **WHEN** only a style scope matching city/building/structure changes
- **THEN** accepted models matching that scope become stale while other models under the same family/profile remain current unless another changed scope also applies
