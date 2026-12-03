# Spec Delta

## ADDED Requirements

### Requirement: Intent resolves reusable purpose and presentation profiles
Before Product Target or Source work, Intent SHALL resolve the model's domain, role, morphology, style family/profile, optional interface profile, and pose-profile decision as one coherent reusable presentation contract. The workflow SHALL stop when those authorities conflict or when available intent is insufficient to choose safely.

#### Scenario: New combat actor has complete purpose intent
- **WHEN** an asset request clearly describes a reusable combat actor with known physical form and presentation needs
- **THEN** Intent resolves compatible combat domain/role, morphology, style profile, applicable interface profile, and pose-profile decision before downstream authoring

#### Scenario: Purpose and requested interface conflict
- **WHEN** requested role/style/interface intent cannot be satisfied by one valid reusable presentation contract
- **THEN** Intent reports the conflict and does not continue to Product Target or Source

#### Scenario: Project name is the only purpose information
- **WHEN** a request identifies only a consuming project without enough reusable purpose information
- **THEN** Intent does not convert the project name into Store domain authority and reports the missing reusable classification

## MODIFIED Requirements

### Requirement: Source authoring resolves applicable pose profile
The canonical pipeline SHALL establish reusable pose authority at Intent after domain, role, morphology, and style/interface profile intent are resolved. It SHALL reuse matching pose capability/choreography, extend only compatible physical-form applicability, create a profile only for a new pose archetype, and stop for explicit new-family design when existing families cannot express the required presentation.

#### Scenario: New reusable model reuses an existing pose profile
- **WHEN** a model's domain, role, morphology, physical form, required pose families, and choreography intent fit an existing pose profile with current applicability
- **THEN** Intent resolves that existing pose profile and Source uses its approved reusable pose authority without creating another profile

#### Scenario: New physical form fits an existing pose archetype
- **WHEN** a physical form is not yet covered by an otherwise compatible pose profile and the resolved purpose plus required pose families/choreography fit that profile
- **THEN** Intent resolves an extend-profile-form decision and production remains blocked until the new applicability has current pose review and approval

#### Scenario: No existing pose profile fits
- **WHEN** current pose families can express the required capabilities but no existing profile represents the intended choreography archetype for the resolved purpose
- **THEN** Intent resolves a create-profile decision and the current asset becomes the explicit representative candidate for reusable pose development and approval

#### Scenario: Existing pose family can express specific choreography
- **WHEN** an asset needs choreography such as bite, pounce, chop, cast, open, or recoil that can be represented by an existing declared pose family
- **THEN** Intent keeps that pose family and expresses the difference through reusable pose choreography rather than creating a new global family only for action wording or domain name

#### Scenario: Existing pose vocabulary cannot express a required capability
- **WHEN** an asset requires a reusable presentation capability that cannot be represented by any existing pose family without changing that family's meaning
- **THEN** Intent reports explicit new-family work and SHALL NOT silently add the family or continue production composition
