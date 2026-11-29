# Spec Delta

## MODIFIED Requirements

### Requirement: Store domain roots reflect current authority
The active repository layout SHALL separate reusable Assets, Styles, Collections, Store policy/history, and derived Catalog outputs. Product discovery SHALL remain restricted to Assets. Model-owned sockets/Mount and metadata remain physical compatibility authority. Store policy SHALL own reusable animation profiles/templates, asset manifests SHALL select profiles, and template-managed model source SHALL remain geometry-only while Tool composes effective animation plus explicit local overrides.

#### Scenario: Model-owned compatibility metadata changes
- **WHEN** an avatar socket contract or equipment attachment metadata changes
- **THEN** compatibility and health derive the physical result from current model-owned inputs independently of collection policy

#### Scenario: Animation profile policy changes
- **WHEN** an applicable motion family, profile form scope, or coverage rule changes
- **THEN** Tool derives new validation and proof requirements from current policy and each asset's selected profile without treating derived catalog, copied model curves, or Unity as policy authority

### Requirement: One maintenance run owns one bounded asset job
An autonomous maintenance invocation SHALL select at most one asset-scoped design or repair job and delegate that same job into the shared asset-authoring pipeline at its authoritative current stage. Establishing reusable profile or template authority required by that selected asset MAY mutate shared Store policy/evidence, but SHALL remain owned by the same asset job and SHALL NOT start unrelated asset work.

#### Scenario: Healthy store has one highest-priority gap
- **WHEN** a scan finds no higher-priority failures and selects one uncovered required asset slot
- **THEN** the maintenance run establishes that one asset job and delegates it to the shared pipeline while leaving other uncovered slots for later runs

#### Scenario: Selected job requires existing-profile reuse
- **WHEN** the selected asset's motion intent fits an existing profile and current form coverage
- **THEN** maintenance reuses that profile and continues the same asset job without creating reusable animation policy

#### Scenario: Selected equipment job requires form extension
- **WHEN** the selected equipment form fits an existing profile's semantic motion archetype but is not yet covered by that profile
- **THEN** maintenance extends only that profile's form authority and completes required form-scoped template review within the same selected asset job before production continuation

#### Scenario: Selected job requires a new profile
- **WHEN** no existing profile fits the selected asset's motion archetype but current semantic families are sufficient
- **THEN** maintenance establishes the new reusable profile and candidate template authority as part of that same selected asset job and does not advance another asset while review is pending

#### Scenario: Selected job requires a new global family
- **WHEN** the selected asset needs a semantic animation capability that the current family vocabulary cannot express
- **THEN** maintenance reports explicit new-family work and stops at that unresolved authority decision rather than inventing a family or silently switching to another asset

#### Scenario: Selected job fails a gate
- **WHEN** the active asset fails a reference, generation, visual, budget, compatibility, or publication gate
- **THEN** the run records the failing evidence and stops or repairs that same selected asset through the shared pipeline rather than silently skipping to another asset

#### Scenario: Maintenance selects an existing repair
- **WHEN** deterministic Tool state selects an existing asset and its earliest unresolved/current gate
- **THEN** maintenance enters the shared pipeline at the corresponding owning stage for that same asset without replaying already-current upstream authority

## ADDED Requirements

### Requirement: Creation and maintenance share profile resolution
Direct creation and maintenance-selected asset work SHALL use the same reusable-animation resolution semantics and SHALL produce equivalent reuse, extend-form, create-profile, or explicit new-family outcomes from equivalent asset intent.

#### Scenario: Same equipment intent enters from different entrypoints
- **WHEN** direct creation and autonomous maintenance evaluate equivalent kind, form, semantic-family, and choreography intent against the same Store policy
- **THEN** both entrypoints resolve the same profile decision and neither defines a separate taxonomy policy

#### Scenario: Shared authority is established for one asset
- **WHEN** either entrypoint creates or extends reusable profile/template authority for its current asset
- **THEN** the resulting Store authority is reusable by later assets only after its normal approval requirements pass, while the original asset remains the owner of the in-progress job
