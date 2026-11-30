# Spec Delta

## MODIFIED Requirements

### Requirement: Active style families resolve to concrete repository-owned references
The store SHALL allow an active reference-image style family to declare ordered repository-owned PNG authority through optional common inputs plus gameplay-neutral selector scopes. Legacy avatar/equipment kind scopes remain valid. For any asset, only common inputs and scopes whose selectors match that asset SHALL apply; unrelated scopes SHALL NOT be required.

#### Scenario: Active style authority resolves successfully
- **WHEN** an asset uses an active style family whose applicable selector scopes are complete and any declared common references are available
- **THEN** the store exposes only the applicable common plus matching selector references as visual style authority for generation and audit

#### Scenario: Active style authority is incomplete
- **WHEN** an active style family has no usable applicable scope required by its schema or any applicable common/scoped image is missing
- **THEN** reference generation/publication for that asset fails closed instead of falling back to an unrelated scope or an invented style

#### Scenario: Avatar style authority resolves
- **WHEN** an avatar uses an active style family with a complete legacy `avatar` reference scope and any declared `common` references are available
- **THEN** the store exposes only those applicable references as the avatar's visual style authority for generation and audit

#### Scenario: Equipment style authority resolves
- **WHEN** equipment uses an active style family with a complete legacy `equipment` reference scope and any declared `common` references are available
- **THEN** the store exposes only those applicable references as the equipment's visual style authority for generation and audit

#### Scenario: General model style selector resolves
- **WHEN** a `model.*` asset's gameplay-neutral classification matches a style scope such as morphology `humanoid`, morphology `structure`, or trait `mechanical`
- **THEN** that scope's references join applicable common authority without changing the asset's identity or assigning gameplay meaning

#### Scenario: Applicable scoped style authority is incomplete
- **WHEN** an asset's required matching style scope is missing/empty, or any applicable common/scoped reference image is missing
- **THEN** reference generation/publication for that asset fails closed instead of falling back to an unrelated scope or an invented style

### Requirement: Low-resolution voxel style is the V1 reference-image authority
The `low-resolution-voxel.v1` family SHALL preserve shared high-fidelity voxel-art language through applicable `common` references, retain current avatar/equipment examples, and allow additional gameplay-neutral model-classification scopes for dungeon/city content. Product Target generation SHALL consume common plus all matching scoped authority without letting narrower examples reduce shared visual quality.

#### Scenario: Agent generates a new V1 reference sheet
- **WHEN** the active store policy selects `low-resolution-voxel.v1` for a supported authored model
- **THEN** generation uses the shared grammar plus applicable style authority while canonical Hero.Voxel construction rules remain authoritative

#### Scenario: Agent generates a new V1 Product Target
- **WHEN** a target-driven asset uses `low-resolution-voxel.v1`
- **THEN** Product Target generation uses applicable common high-fidelity references together with every matching scoped example

#### Scenario: Equipment-specific board is simpler than common style authority
- **WHEN** an equipment construction board communicates form clearly but is materially less visually rich than an applicable common style reference
- **THEN** the board remains supplemental construction guidance and does not cap Product Target silhouette richness, material hierarchy, or meaningful detail density

#### Scenario: Agent generates a V1 avatar reference
- **WHEN** the active store policy selects `low-resolution-voxel.v1` for an avatar
- **THEN** generation uses the shared grammar plus applicable common and avatar-scoped examples while canonical Hero.Voxel construction rules remain authoritative

#### Scenario: Agent generates a V1 equipment reference
- **WHEN** the active store policy selects `low-resolution-voxel.v1` for equipment
- **THEN** generation uses the shared grammar plus applicable common and equipment-scoped examples while canonical Hero.Voxel construction rules remain authoritative

#### Scenario: Agent generates a V1 building reference
- **WHEN** a general model classified as a structure/building uses `low-resolution-voxel.v1`
- **THEN** generation uses common low-resolution grammar plus every matching structure/building scope and does not require avatar/equipment-specific examples

#### Scenario: Equipment reference stops at a primitive primary silhouette
- **WHEN** an equipment reference has a recognizable overall form but omits visually useful secondary construction such as taper, thickness variation, shaped grip regions, stepped contours, structural transitions, or material separation that the approved style examples support
- **THEN** the equipment reference does not satisfy the V1 style authority until purposeful secondary construction detail is restored

#### Scenario: Equipment reference becomes realistically or noisily over-detailed
- **WHEN** added equipment detail reduces chunky voxel readability through realistic micro-detail, dense surface noise, texture-like decoration, or accents that do not clarify construction
- **THEN** the equipment reference does not satisfy the V1 style authority until detail is simplified back to the approved low-resolution grammar

#### Scenario: Equipment uses detail-count as a substitute for visual quality
- **WHEN** an equipment asset reaches an arbitrary box, voxel, or accent count without improving readable construction or reference fidelity
- **THEN** that count alone does not satisfy the V1 style authority

### Requirement: Style authority is included in visual evidence provenance
Accepted reference evidence SHALL identify the active style family and only the concrete common/scoped style inputs applicable to the asset. A change to any applicable selector scope SHALL stale that asset's visual acceptance; a change only to a scope that no longer matches that asset SHALL NOT stale it.

#### Scenario: Style-reference input changes after acceptance
- **WHEN** any style input applicable to an accepted asset changes after reference acceptance
- **THEN** that asset's previous visual acceptance becomes stale until it is re-audited against current applicable style authority

#### Scenario: Common style authority changes
- **WHEN** a common style reference or common style mapping changes after avatar or equipment reference acceptance
- **THEN** previously accepted assets using that style family become stale until visually re-audited

#### Scenario: Equipment-only style authority changes
- **WHEN** only an equipment-scoped style reference or mapping changes
- **THEN** accepted equipment using that style becomes stale while assets not matching that scope remain current

#### Scenario: Avatar-only style authority changes
- **WHEN** only an avatar-scoped style reference or mapping changes
- **THEN** accepted avatars using that style become stale while assets not matching that scope remain current

#### Scenario: Building style scope changes
- **WHEN** only a style scope matching structure/building classification changes
- **THEN** accepted models matching that scope become stale while unrelated creatures, citizens, legacy avatars, or equipment remain current unless another changed scope also applies
