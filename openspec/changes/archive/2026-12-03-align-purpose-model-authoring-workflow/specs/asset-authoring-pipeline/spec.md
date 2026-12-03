# Spec Delta

## ADDED Requirements

### Requirement: Model Intent is one complete executable contract
The workflow SHALL represent Model Intent as one complete contract containing reusable purpose, reusable classification traits, physical classification, presentation-profile decisions, and motion intent needed to enter Product Target. Entry points SHALL expose the same contract rather than routing new models through retired kind-only or form-only intent.

#### Scenario: Direct creation provides complete v5 intent
- **WHEN** a direct model-creation request supplies domain, role, morphology, applicable reusable classification traits, applicable form, style family/profile, interface intent, and motion requirements
- **THEN** the workflow resolves one Model Intent and delegates that same intent into the canonical asset pipeline before Product Target

#### Scenario: Maintenance provides equivalent intent
- **WHEN** maintenance selects a campaign model with the same reusable purpose and presentation requirements as a direct request
- **THEN** it resolves the same Model Intent fields and downstream profile decisions rather than using a maintenance-specific intent shape

#### Scenario: Retired kind-only intent is supplied
- **WHEN** a new-model workflow provides only legacy `avatar`, `equipment`, or generic `model` kind plus form without required v5 purpose classification
- **THEN** Intent remains unresolved and reports the missing domain, role, or morphology instead of guessing them

### Requirement: Model Intent state is explainable before Product Target
The workflow SHALL expose the resolved domain, role, morphology, reusable classification traits, style family/profile, optional interface profile, static-or-pose decision, required pose families, and pose-profile resolution outcome before Product Target begins.

#### Scenario: Intent resolves successfully
- **WHEN** all reusable purpose and presentation authorities are compatible
- **THEN** workflow state exposes the resolved Model Intent and Product Target may begin

#### Scenario: Intent is incomplete or contradictory
- **WHEN** purpose, style, interface, or motion inputs cannot resolve one valid Model Intent
- **THEN** workflow state identifies the unresolved fields or conflict and downstream authoring does not begin

## MODIFIED Requirements

### Requirement: Intent resolves reusable purpose and presentation profiles
Before Product Target or Source work, Intent SHALL resolve one coherent Model Intent containing the model's domain, role, morphology, reusable classification traits, optional physical form, style family/profile, optional interface profile, static-or-pose decision, required pose families, and pose-profile decision. The workflow SHALL stop when those authorities conflict or when available intent is insufficient to choose safely.

#### Scenario: New combat actor has complete purpose intent
- **WHEN** an asset request clearly describes a reusable combat actor with known physical form and presentation needs
- **THEN** Intent resolves compatible combat domain/role, morphology, style profile, applicable interface profile, static-or-pose decision, required pose families, and pose-profile decision before downstream authoring

#### Scenario: Purpose and requested interface conflict
- **WHEN** requested role/style/interface intent cannot be satisfied by one valid reusable presentation contract
- **THEN** Intent reports the conflict and does not continue to Product Target or Source

#### Scenario: Project name is the only purpose information
- **WHEN** a request identifies only a consuming project without enough reusable purpose information
- **THEN** Intent does not convert the project name into Store domain authority and reports the missing reusable classification
