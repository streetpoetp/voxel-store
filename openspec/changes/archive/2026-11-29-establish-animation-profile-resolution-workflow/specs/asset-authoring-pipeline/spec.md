# Spec Delta

## MODIFIED Requirements

### Requirement: Source authoring resolves applicable animation profile
The canonical pipeline SHALL establish reusable animation authority at Intent through an explainable reuse/extend/create decision before Source composition. It SHALL reuse matching semantic motion, extend only compatible equipment-form coverage when form alone is missing, create a profile only for a new motion archetype, and require explicit new-family work only when current semantic families cannot express the capability. Creation and maintenance SHALL share this policy.

#### Scenario: New reusable equipment is requested
- **WHEN** a new weapon enters the canonical pipeline and its kind, physical form, required semantic families, and choreography intent fit an existing profile with current form coverage
- **THEN** Intent resolves that existing profile and Source uses its applicable approved templates without creating new profile authority

#### Scenario: New equipment form fits an existing motion archetype
- **WHEN** a new equipment form is not listed by an otherwise compatible existing profile and its semantic families and choreography intent fit that profile
- **THEN** Intent resolves an extend-profile-form decision for that existing profile rather than creating a new profile, and production remains blocked until current form-scoped template applicability is reviewed and approved

#### Scenario: No existing profile fits the motion archetype
- **WHEN** the asset's required semantic families can be expressed by the current global family vocabulary but no existing profile represents the intended locomotion, weight, or choreography archetype
- **THEN** Intent resolves a create-profile decision, the same asset becomes the explicit representative candidate for reusable template development, and the normal pipeline resumes only after required template coverage is current and approved

#### Scenario: Existing semantic family can express specific choreography
- **WHEN** an asset needs choreography such as bite, pounce, chop, or cast that can be expressed under an existing semantic family such as Attack or Cast
- **THEN** Intent keeps the existing global family vocabulary and represents the difference through profile/template choreography rather than creating a choreography-named global family

#### Scenario: Existing semantic vocabulary cannot express a required capability
- **WHEN** the asset requires a reusable semantic capability that cannot be represented by any existing global animation family without changing that family's meaning
- **THEN** Intent reports explicit new-family work as the unresolved reusable-authority decision and SHALL NOT silently add the family or continue production composition

#### Scenario: Existing model receives animation-only upgrade
- **WHEN** an explicit catalog migration or a maintenance repair changes only animation authority
- **THEN** the same asset re-enters at its earliest affected stage, retaining current accepted upstream reference/construction/density evidence only when its owning validation confirms that evidence remains applicable and current

#### Scenario: Animation source is ready but not published
- **WHEN** current source/generation is valid but new visual proof is pending
- **THEN** the pipeline uses explicit candidate proof, completes applicable compatibility, accepts current evidence and seals before publication

#### Scenario: Visual review fails
- **WHEN** an authored variant fails profile choreography, physical-form or composition review
- **THEN** the same asset returns to Source or the earliest affected stage and is not sealed or published as complete

### Requirement: Source consumes approved profile motion templates
The Source stage SHALL consume the profile resolved at Intent and resolve its physical form to versioned, visually approved reusable templates for every declared animation family. It SHALL compose templates against the current model's dimensions, semantic frame, VPU and actual pivot or Mount rather than inventing unrelated curves per asset or copying template curves into authoritative model YAML.

#### Scenario: New model uses an existing approved profile
- **WHEN** a model enters Source with a valid resolved profile and an applicable approved template set
- **THEN** effective composition contains the required default and V1/V2/V3 takes with preserved names and loop policy and no irrelevant families while authoritative model source remains geometry-only

#### Scenario: A physical form needs different choreography
- **WHEN** a generic profile take is inappropriate for the model form
- **THEN** Source resolves an approved form-specific take or reports a blocked template requirement instead of applying an inappropriate motion

#### Scenario: Template is not yet approved
- **WHEN** the resolved profile or newly extended form lacks applicable approved template coverage
- **THEN** production composition is blocked while the exact current asset can be used as the explicit representative candidate for provisional template development and review without publication

#### Scenario: Newly created profile completes reusable authority
- **WHEN** a create-profile decision has established valid profile policy and the representative asset has passed required template capture, visual review, and approval
- **THEN** Source resumes through the same approved-template composition path used by pre-existing profiles rather than entering a separate model-authoring lane

## ADDED Requirements

### Requirement: Profile resolution is explainable
The workflow SHALL expose the resolved profile decision for the current asset with its outcome, selected or proposed profile identity, semantic family set, and concise reasons for reuse, extension, creation, or explicit new-family work.

#### Scenario: Existing profile is reused
- **WHEN** profile resolution selects an existing profile
- **THEN** workflow state identifies the selected profile and reports that no new reusable profile authority is required

#### Scenario: New profile is required
- **WHEN** profile resolution finds no compatible existing motion archetype
- **THEN** workflow state identifies create-profile as the decision, reports the proposed reusable profile identity and existing semantic families, and does not report the asset as Source-ready until that authority is established

#### Scenario: Resolution cannot decide safely
- **WHEN** available asset intent is insufficient to distinguish reuse, form extension, profile creation, or new-family work
- **THEN** workflow state reports the missing intent needed for the decision and SHALL NOT guess a reusable taxonomy change
