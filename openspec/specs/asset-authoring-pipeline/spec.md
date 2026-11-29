# asset-authoring-pipeline Specification

## Purpose

Defines the single reusable one-asset authoring pipeline that coordinates voxel-store intent, visual authority, source, provider presentation proof, compatibility, evidence sealing, and publication without duplicating stage validity rules.

## Requirements

### Requirement: One pipeline owns one asset job
The asset-authoring pipeline SHALL own exactly one asset-scoped job from its accepted intent until that asset is published, blocked, or intentionally stopped. It SHALL NOT switch to another asset to bypass an unresolved stage.

#### Scenario: New asset request enters the pipeline
- **WHEN** a user request or deterministic maintenance selection establishes one new production asset intent
- **THEN** the pipeline keeps that asset as the sole job through all applicable downstream stages

#### Scenario: Current asset is blocked
- **WHEN** the active asset cannot satisfy the authority or evidence required by its current stage
- **THEN** the pipeline reports that stage and blocking evidence and does not select or create another asset

### Requirement: Pipeline stages have one canonical order
The pipeline SHALL evaluate stages in this order: Intent, Product Target, Construction, Density, Source, Generate, Runtime Presentation Proof, Compatibility, Seal, Publish. A stage MAY be not applicable only when its owning contract explicitly permits that result.

#### Scenario: Earlier stage is unresolved
- **WHEN** Product Target or Construction authority is not accepted
- **THEN** the pipeline does not advance to Density, Source, Generate, proof, compatibility, sealing, or publication

#### Scenario: Density is not applicable
- **WHEN** the active asset's current density contract does not require reference-driven density selection
- **THEN** Density is recorded as not applicable and Source remains governed by the asset's existing source contract

#### Scenario: A stage is applicable
- **WHEN** the owning contract requires evidence for a pipeline stage
- **THEN** the pipeline completes and validates that evidence before advancing to the next stage

### Requirement: Pipeline delegates stage authority
The pipeline SHALL coordinate existing authority owners rather than restating or replacing their validity rules. Product Target, construction, density, source/generation, runtime presentation proof, compatibility, sealing, and publication remain governed by their current Tool, OpenSpec, Hero.Voxel, preview, or specialized-skill contracts.

#### Scenario: Product Target is required
- **WHEN** the active asset enters Product Target
- **THEN** the pipeline delegates acquisition and visual acceptance to the current Product Target authority and advances only after its required evidence is current

#### Scenario: Construction is required
- **WHEN** accepted Product Target authority exists and the asset requires Composition or Part construction evidence
- **THEN** the pipeline follows the pinned Hero.Voxel construction workflow and current target/style fidelity contracts

#### Scenario: Publication validation disagrees with pipeline progress
- **WHEN** deterministic Tool/spec validation reports an earlier unresolved gate than the pipeline's apparent stage
- **THEN** the earlier authoritative gate wins and the pipeline resumes from that owner rather than overriding it

### Requirement: Runtime presentation proof remains downstream evidence
Runtime Presentation Proof SHALL exercise the pinned Hero Studio presentation behavior needed by the current asset while remaining derived preview/evidence state. It SHALL NOT become Product Target, construction, source, compatibility, or publication authority by itself.

#### Scenario: Composed asset requires runtime presentation evidence
- **WHEN** the current asset's proof or compatibility contracts require composed/provider presentation behavior
- **THEN** the pipeline runs the applicable provider-backed preview/capture proof before advancing

#### Scenario: Runtime presentation proof is not required
- **WHEN** no current contract requires additional runtime presentation evidence for the active asset
- **THEN** the stage is explicitly not applicable and the pipeline does not invent a new proof requirement

#### Scenario: Runtime capture passes visually
- **WHEN** a provider-attested capture succeeds
- **THEN** that evidence may satisfy its owning proof contract but does not replace upstream source/reference or downstream compatibility/publication validation

### Requirement: Sealing follows accepted evidence
The pipeline SHALL seal reference or proof evidence only after the evidence has passed its owning visual and deterministic acceptance checks. It SHALL NOT use sealing as a substitute for inspection or validation.

#### Scenario: Proof exists but is not accepted
- **WHEN** generated or runtime proof files exist but required visual acceptance has not passed
- **THEN** the pipeline does not seal or publish that evidence

#### Scenario: Evidence changes after sealing
- **WHEN** an authoritative input changes and invalidates previously sealed evidence
- **THEN** the pipeline returns to the earliest affected stage and requires fresh acceptance before resealing

### Requirement: Creation and maintenance share the same pipeline
Direct model-creation requests and maintenance-selected asset work SHALL converge on the same asset-authoring pipeline. Compatibility entrypoints MAY select the initial intent/current stage, but SHALL NOT define a second end-to-end stage sequence.

#### Scenario: User directly requests a new model
- **WHEN** a create-model entrypoint receives one valid production asset request
- **THEN** it establishes the asset intent and delegates the job to the shared pipeline

#### Scenario: Maintenance selects an existing repair
- **WHEN** deterministic maintenance selects one asset and its earliest current gate
- **THEN** maintenance delegates that same asset into the shared pipeline at the corresponding owning stage

#### Scenario: Entry-point documentation changes
- **WHEN** create-model or maintenance guidance describes the workflow
- **THEN** it references the shared pipeline and does not copy a divergent stage definition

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

### Requirement: Template composition preserves asset authority
Application SHALL keep authoritative model *.voxel.yaml geometry-only and compose reusable motion into an in-memory effective VoxelSpec without modifying geometry, identity, palette, VPU, sockets or Mount. Model-local overrides SHALL be explicit, traceable and separately reviewed. Hero.Voxel SHALL remain the sole compiler and runtime authority.

#### Scenario: Applying a template to a different size model
- **WHEN** the same template is applied to two valid models of different dimensions or VPU
- **THEN** each receives adapted semantic motion and appropriate reference-plane alignment without copied raw voxel coordinates

#### Scenario: Reapplying an unchanged template
- **WHEN** the selected revisions, model adaptation inputs and overrides are unchanged
- **THEN** application produces equivalent effective composed motion and does not erase approved local overrides or copy template curves into model YAML

#### Scenario: Model source contains duplicated animation curves
- **WHEN** a template-managed model *.voxel.yaml contains an animations block
- **THEN** Source reports duplicate animation authority and requires migration to geometry-only source rather than merging or preferring the copied curves

#### Scenario: Existing model receives an updated template
- **WHEN** an applicable template revision changes
- **THEN** the same asset returns to its earliest affected pipeline stage and completes generation, visual proof, compatibility, seal and publication in canonical order

#### Scenario: Local adaptation is unsupported
- **WHEN** adaptation cannot preserve the intended trajectory using the existing rigid geometry and supported channels
- **THEN** application reports the specific limitation and does not synthesize a placeholder or change the model construction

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
