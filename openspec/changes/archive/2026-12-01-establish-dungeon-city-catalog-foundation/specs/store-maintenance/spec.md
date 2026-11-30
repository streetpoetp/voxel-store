# Spec Delta

## ADDED Requirements

### Requirement: Quantitative collection deficits are deterministic
A Collection requirement with a minimum count SHALL resolve its matching healthy published models deterministically from current authoritative selectors and SHALL report the exact remaining deficit without creating duplicate ownership or hidden manual backlog state.

#### Scenario: Minimum population is partially satisfied
- **WHEN** a collection requirement selects healthy published humanoid models with `minimum: 60` and 47 current models match
- **THEN** coverage reports 47 satisfied and a deficit of 13 for that exact requirement

#### Scenario: One model matches multiple collection requirements
- **WHEN** one healthy published model satisfies selectors in more than one collection requirement
- **THEN** it may count toward each independently declared coverage requirement without being copied, renamed, or made collection-owned

#### Scenario: Requirement selector changes
- **WHEN** authoritative selector criteria or minimum count change
- **THEN** the next scan recomputes coverage from current published model metadata and does not preserve stale generated deficit counts as authority

## MODIFIED Requirements

### Requirement: Selected collection drives autonomous expansion
The selected Collection SHALL declare desired reusable model coverage independently from generated Catalog state using gameplay-neutral selectors and minimum counts. A maintenance scan SHALL derive each requirement's matching healthy population and exact deficit from every discriminator declared by the active Collection schema, while preserving legacy form-based requirements during migration.

#### Scenario: Required equipment coverage is missing
- **WHEN** a legacy selected collection requires an equipment physical form and no healthy published equipment asset matches that declared form
- **THEN** the scan reports that exact coverage gap as eligible for autonomous asset design after higher-priority repairs are resolved

#### Scenario: Different form does not satisfy requirement
- **WHEN** a healthy published equipment asset declares a different physical form than a legacy form-specific requirement
- **THEN** that asset does not satisfy the form-specific coverage requirement

#### Scenario: Selector-based population is below minimum
- **WHEN** a selected collection requires at least 36 models matching `morphology: structure` and only 21 healthy published models match
- **THEN** the scan reports that requirement as 21 of 36 satisfied with a deficit of 15 eligible model slots after higher-priority repairs

#### Scenario: Classification outside selector does not satisfy requirement
- **WHEN** a healthy published model does not satisfy every discriminator declared by one selector-based requirement
- **THEN** that model does not count toward that requirement even when it belongs to a nearby visual category

#### Scenario: Static and animated models can satisfy the same physical selector
- **WHEN** a collection selector declares only physical/visual classification and does not require pose authority
- **THEN** both static and pose-authored healthy models count when their classification matches

### Requirement: Derived outputs explain health and next work
Generated health and catalog outputs SHALL identify each model's current publication state and failed gate when unhealthy, summarize applicable compatibility health, and expose each selected-collection requirement with selector identity, matched count, minimum count, deficit, and deterministic next eligible maintenance target without embedding generated state as authority.

#### Scenario: Asset compatibility gate fails
- **WHEN** a scan detects a required physical-interface compatibility failure for a model
- **THEN** generated health data identifies the affected model/pair and compatibility gate as the reason the model is unhealthy

#### Scenario: Physical-form coverage is missing
- **WHEN** a legacy coverage requirement is unmet because its required physical form has no healthy published match
- **THEN** generated health data identifies that form without inventing retired discriminators not present in the Collection contract

#### Scenario: Quantitative collection coverage is incomplete
- **WHEN** a selector-based requirement has fewer matching healthy models than its declared minimum
- **THEN** generated health data reports matched count, minimum count, exact deficit, and requirement id without expanding detailed per-pair proof into the collection summary

#### Scenario: Large catalog is otherwise healthy
- **WHEN** hundreds of models are healthy but one collection requirement still has a positive deficit
- **THEN** store health reports the collection deficit and one deterministic next bounded model job rather than enumerating unrelated healthy models as maintenance work
