# Spec Delta

## MODIFIED Requirements

### Requirement: Store domain roots reflect current authority
The active repository layout SHALL separate reusable Assets, Styles, Collections, Store policy/history, and derived Catalog outputs. Each spec-driven model SHALL separate Source, Generated, Reference, and Proof domains. Product discovery SHALL remain restricted to Assets, while domain/role/morphology grouping remains organizational and SHALL NOT become identity or Collection ownership.

#### Scenario: Model-owned compatibility metadata changes
- **WHEN** a model socket/anchor contract or interface-profile assignment changes
- **THEN** compatibility and health derive the physical result from current model-owned inputs independently of Collection policy

#### Scenario: Animation profile policy changes
- **WHEN** an applicable pose family, profile form scope, or coverage rule changes
- **THEN** Tool derives new validation and proof requirements from current policy and each model's selected profile without treating derived Catalog, copied curves, or Unity as policy authority

#### Scenario: General model changes morphology
- **WHEN** a `model.*` asset intentionally changes authoritative domain, role, or morphology
- **THEN** maintenance requires repository grouping to converge to the corresponding canonical domain/role/morphology path while preserving identity when ModelName remains unchanged

#### Scenario: Generated artifacts are rebuilt
- **WHEN** maintenance regenerates a spec-driven model from unchanged authoritative inputs
- **THEN** only deterministic `Generated/` outputs and downstream stale evidence are refreshed
- **AND** authored `Source/` is not rewritten merely because repository classification changed

### Requirement: Selected collection drives autonomous expansion
The selected Collection SHALL declare desired reusable model coverage independently from generated Catalog state using selectors and minimum counts. The active Collection schema SHALL support `domain`, `role`, `morphology`, `form`, and `traitsAll` discriminators, and maintenance SHALL derive matching healthy population plus exact deficit from every declared discriminator.

#### Scenario: Required equipment coverage is missing
- **WHEN** a selected Collection requires models matching `domain: combat`, equipment role, and one physical form but no healthy published model matches all discriminators
- **THEN** the scan reports that exact purpose/form gap as eligible for autonomous asset design after higher-priority repairs

#### Scenario: Different form does not satisfy requirement
- **WHEN** a healthy model matches domain and morphology but not the required role
- **THEN** it does not satisfy that Collection requirement

#### Scenario: Selector-based population is below minimum
- **WHEN** a selected Collection requires at least 36 models matching city domain plus building role and only 21 healthy published models match
- **THEN** the scan reports 21 of 36 satisfied with a deficit of 15 eligible model slots after higher-priority repairs

#### Scenario: Classification outside selector does not satisfy requirement
- **WHEN** a healthy published model does not satisfy every discriminator declared by a selector-based requirement
- **THEN** that model does not count toward the requirement even when it belongs to a nearby visual category

#### Scenario: Static and animated models can satisfy the same physical selector
- **WHEN** a Collection selector declares purpose/physical classification and does not require pose authority
- **THEN** both static and pose-authored healthy models count when all declared classification matches

### Requirement: Derived outputs explain health and next work
Generated health and Catalog outputs SHALL identify each model's purpose classification/profile projection, publication state, failed gate when unhealthy, and applicable compatibility health. They SHALL expose each Collection requirement with selector identity, matched count, minimum count, deficit, and deterministic next eligible maintenance target without becoming authority.

#### Scenario: Asset compatibility gate fails
- **WHEN** a scan detects a required physical-interface compatibility failure for a model
- **THEN** generated health data identifies the affected model/pair and compatibility gate as the reason the model is unhealthy

#### Scenario: Physical-form coverage is missing
- **WHEN** a Collection requirement is unmet because no healthy model matches its domain/role/form selector
- **THEN** generated health identifies the exact declared selector gap without inventing retired avatar/equipment ownership classes

#### Scenario: Quantitative collection coverage is incomplete
- **WHEN** a selector-based requirement has fewer matching healthy models than its declared minimum
- **THEN** generated health reports matched count, minimum count, exact deficit, and requirement id without expanding detailed pair proof into the Collection summary

#### Scenario: Large catalog is otherwise healthy
- **WHEN** hundreds of models are healthy but one Collection requirement still has a positive deficit
- **THEN** Store health reports the deficit and one deterministic next bounded model job rather than enumerating unrelated healthy models as maintenance work

### Requirement: Intentional collection baseline replacement updates current authority atomically
An approved Collection-baseline migration SHALL update Collection selectors and active model inventory/identity as one coherent authority change so retired requirements do not remain autonomous repair targets.

#### Scenario: General reusable equipment baseline replaces side-specific coverage
- **WHEN** the approved unified-model migration replaces `kind: avatar` / `kind: equipment` coverage with combat domain/role selectors
- **THEN** maintenance evaluates coverage only against the new model-purpose requirements and does not plan recreation of retired avatar/equipment kinds

#### Scenario: Retired equipment files are removed before collection authority changes
- **WHEN** a selected Collection still requires a retired avatar/equipment kind after those active identities have migrated
- **THEN** Store health reports a required coverage gap until the same approved migration updates Collection authority
