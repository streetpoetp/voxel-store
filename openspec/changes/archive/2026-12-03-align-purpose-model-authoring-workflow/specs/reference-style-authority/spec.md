# Spec Delta

## REMOVED Requirements

### Requirement: Active style families resolve to concrete repository-owned references
**Reason**: The requirement still declares legacy avatar/equipment kind scopes as active routing authority even though all active assets are unified v5 models with explicit style profiles and purpose classification.

**Migration**: Use the added `Active style profiles resolve to concrete repository-owned references` requirement below.

## ADDED Requirements

### Requirement: Active style profiles resolve to concrete repository-owned references
The store SHALL resolve visual style authority from the model's declared style family/profile plus applicable domain, role, morphology, form, and trait selectors. Retired avatar/equipment kind SHALL NOT be an active style-routing discriminator.

#### Scenario: Combat actor style authority resolves
- **WHEN** a combat actor model declares an active style family/profile and matching scoped references are complete
- **THEN** the store exposes only applicable common plus matching profile/purpose references for generation and audit

#### Scenario: Combat equipment-role style authority resolves
- **WHEN** a combat equipment-role model declares an active style family/profile and matching form/purpose references are complete
- **THEN** those references resolve without requiring legacy `kind: equipment` authority

#### Scenario: City style authority resolves
- **WHEN** a city citizen, ambient creature, building, or object resolves its declared city-compatible style profile
- **THEN** only common plus matching city purpose/physical scopes apply and combat-only scopes do not

#### Scenario: Applicable scoped style authority is incomplete
- **WHEN** the declared style profile has no usable applicable scope required by its schema or an applicable reference image is missing
- **THEN** reference generation and publication fail closed instead of falling back to an unrelated profile, retired kind scope, or invented style

#### Scenario: Project identity is offered as style routing
- **WHEN** workflow input attempts to route style authority by consuming project or Collection name instead of model purpose/profile authority
- **THEN** style resolution rejects that routing and requires reusable model-owned style intent
