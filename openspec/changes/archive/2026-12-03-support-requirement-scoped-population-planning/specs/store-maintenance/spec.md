# Spec Delta

## ADDED Requirements

### Requirement: Explicit campaigns can plan one Collection requirement
The maintenance Tool SHALL allow a caller to plan one named requirement within one named Collection without changing default autonomous planning priority. Requirement-scoped planning SHALL use the same authoritative Collection definition, published-model health, selector matching, matched count, minimum, and deficit semantics as ordinary Collection coverage planning.

#### Scenario: Explicit campaign plans a later outstanding requirement
- **WHEN** a Collection has an earlier humanoid gap and a later structure gap, and an explicit structure campaign plans the structure requirement
- **THEN** the Tool reports the structure coverage gap with its complete selector and count provenance rather than returning the earlier humanoid gap

#### Scenario: Explicit campaign plans a satisfied requirement
- **WHEN** the named Collection requirement currently has zero deficit
- **THEN** requirement-scoped planning returns no maintenance job and does not invent a creative identity or optional extra slot

#### Scenario: Explicit campaign names an unknown requirement
- **WHEN** a caller requests a requirement id not declared by the named Collection
- **THEN** planning fails explicitly rather than silently falling back to another requirement

#### Scenario: Autonomous planning omits requirement scope
- **WHEN** maintenance plans a Collection without an explicit requirement id
- **THEN** existing autonomous priority remains unchanged and the first outstanding gap after higher-priority repairs is reported

### Requirement: Population campaigns recheck owned coverage around each asset job
An explicit population campaign SHALL plan its exact target Collection requirement before selecting the next unchecked ModelName and SHALL re-plan that same requirement after publishing a contributing model. Generated coverage remains authoritative for whether more population work is required; task checkboxes SHALL NOT force production beyond a satisfied requirement.

#### Scenario: Campaign requirement has positive deficit
- **WHEN** the campaign's exact requirement reports a positive deficit
- **THEN** the campaign may select its next approved ModelName, validate Model Intent against that requirement, and execute one canonical asset job

#### Scenario: Campaign requirement is already satisfied
- **WHEN** requirement-scoped planning returns no gap before the next unchecked roster task
- **THEN** the campaign stops for roster review and does not author another model merely to complete remaining task checkboxes

#### Scenario: Published model contributes to campaign requirement
- **WHEN** one campaign asset publishes healthy and matches the owned requirement
- **THEN** the campaign re-plans that exact requirement and verifies the matched count increases and deficit decreases accordingly before advancing to another ModelName
