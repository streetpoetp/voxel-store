# reference-style-authority Specification

## Purpose

Defines how the voxel asset store owns concrete visual style references so generated construction sheets preserve an approved reusable art direction without replacing Hero.Voxel construction semantics.

## Requirements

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

### Requirement: Style authority and construction authority remain separate
Style-reference images SHALL control reusable art direction. For target-driven assets, the Product Target SHALL convert that art direction plus asset intent into asset-specific visual-fidelity authority. Canonical Hero.Voxel Composition/Part Sheets SHALL remain construction authority for part coverage, orientation, view requirements, and implementation-semantic exclusions. None of these layers SHALL silently replace another.

#### Scenario: Style example uses a different sheet layout
- **WHEN** a style-reference image presents characters or objects in a layout that differs from the canonical Hero.Voxel sheet contract
- **THEN** the Product Target preserves its visual language while Composition/Part Sheets use Hero.Voxel's canonical construction structure

#### Scenario: Generated Product Target is grounded in style authority
- **WHEN** an asset has no direct approved product image and a Product Target is generated from active style references plus asset form intent
- **THEN** the target remains traceable to those style inputs and becomes asset-specific visual authority without changing the global style family

#### Scenario: Product Target does not replace construction authority
- **WHEN** a Product Target is visually rich but does not provide canonical orthographic construction coverage
- **THEN** it cannot substitute for Composition/Part Sheets; those sheets must be derived and audited separately

#### Scenario: Construction sheet is structurally correct but visually off-style
- **WHEN** a Composition or Part Sheet follows Hero.Voxel layout rules but materially diverges from the Product Target and applicable style grammar
- **THEN** visual acceptance fails rather than treating structural compliance as sufficient

### Requirement: Shared style grammar does not implicitly own asset-specific visual identity
Shared style authority SHALL define reusable visual grammar and the family quality bar. Unless active style authority explicitly declares a palette, material hierarchy, accent family, decorative motif, or equivalent visual choice as a family-wide invariant, those choices SHALL remain asset-specific and SHALL be established by asset intent and the accepted Product Target. An agent SHALL NOT turn incidental choices from one or more style exemplars into undeclared global requirements.

#### Scenario: Two equipment assets share grammar but use different palettes
- **WHEN** two equipment Product Targets both preserve the active style's chunky low-resolution geometry, readable silhouette, detail restraint, and construction-quality language but use different coherent palettes and material hierarchies
- **THEN** both may satisfy the same shared style authority if no active style rule explicitly requires one common palette or material recipe

#### Scenario: Equipment exemplar contains recurring green wraps and brown wood
- **WHEN** an equipment style exemplar uses green wraps, brown wood, and gold accents but those choices are not declared family-wide invariants
- **THEN** a new equipment asset may use a different coherent grip material, palette, accent color, and motif while preserving the shared voxel grammar and quality bar

#### Scenario: Style authority explicitly fixes a family-wide visual invariant
- **WHEN** active style authority explicitly declares a visual property as global rather than merely depicting it in an exemplar
- **THEN** generated Product Targets preserve that declared invariant while remaining free to establish other asset-specific visual identity choices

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

### Requirement: Active style authority remains independent of retired asset outputs
An active style-reference scope SHALL resolve to repository-owned visual inputs that remain valid independently of any retired asset's generated source, proof, or construction-reference outputs.

#### Scenario: Retired asset-derived style board remains referenced
- **WHEN** an active style scope points only to an image derived from an asset that has been retired from the baseline
- **THEN** style authority is invalid until that dependency is removed or replaced by independent visual authority

#### Scenario: Supplied source image becomes equipment style authority
- **WHEN** an approved external source image is imported as a repository-owned style input and listed in the equipment scope
- **THEN** equipment reference generation may use that image without depending on any currently published equipment model

### Requirement: Style-source identity is preserved through import
A repository-owned copy of an approved supplied style image SHALL preserve the source image bytes or an explicitly recorded canonical derivative so visual provenance can be audited independently of generated asset evidence.

#### Scenario: Exact supplied image is imported
- **WHEN** the approved source image can be stored directly in the repository
- **THEN** its hash becomes the concrete equipment-style provenance input

#### Scenario: Canonical derivative is required
- **WHEN** repository constraints require a derivative rather than the exact source image
- **THEN** the derivative relationship and source hash are recorded so the style authority remains traceable to the supplied image

### Requirement: Style profiles specialize one reusable style family
A model style profile SHALL resolve beneath one reusable style family and SHALL define narrower presentation-purpose authority without replacing the family's shared visual grammar. Profile identity SHALL be reusable across projects and SHALL NOT be a Collection or game-project name.

#### Scenario: Combat and city share one voxel family
- **WHEN** combat and city models both use `low-resolution-voxel.v1` but require different silhouette/material/readability emphasis
- **THEN** they may resolve different style profiles beneath the same family while retaining the common voxel grammar

#### Scenario: Project-specific style profile is proposed
- **WHEN** a style profile is named for one consuming project rather than a reusable presentation purpose
- **THEN** style authority rejects that profile as project ownership rather than reusable Store style
