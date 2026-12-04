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

### Requirement: Source consumes approved reusable poses
The Source stage SHALL consume the pose profile resolved at Intent and resolve every declared family to versioned, visually approved reusable pose data whose takes have explicit family membership and descriptive runtime names. Composition SHALL preserve those identities while adapting motion to the current model without copying reusable curves into authoritative geometry source.

#### Scenario: New model uses an existing approved pose profile
- **WHEN** a model enters Source with a valid pose profile and applicable approved reusable poses
- **THEN** effective provider composition contains the required descriptive named takes with explicit family association and preserved loop policy while authoritative model geometry source remains geometry-only

#### Scenario: A physical form needs different choreography
- **WHEN** shared pose choreography is inappropriate for one supported physical form
- **THEN** Source resolves approved form-specific pose data or reports a blocked pose-authority requirement instead of applying inappropriate choreography

#### Scenario: Reusable pose data is not yet approved
- **WHEN** the resolved pose profile or newly extended applicability lacks current approved reusable pose coverage
- **THEN** production composition is blocked while the exact current asset may be used as the representative candidate for provisional pose development and review

### Requirement: Pose family and take identity are authored separately
Intent and reusable-pose authoring SHALL treat pose family as classification and pose take name as the exact model-local runtime address. A take name MUST be descriptive of visible motion and MUST NOT use an ordinal alias as its only distinguishing identity.

#### Scenario: Multiple takes share one family
- **WHEN** a blade profile needs several sweep motions
- **THEN** authoring may declare family `Sweep` with descriptive takes such as `Sweep.Horizontal`, `Sweep.Reverse`, and `Sweep.Wide`

#### Scenario: Ordinal alias is proposed
- **WHEN** a new take is named only by an abstract ordinal such as `Attack.V2` or `Sweep.V3`
- **THEN** authoring rejects that identity and requires a descriptive motion name plus explicit owning family

#### Scenario: Gameplay action wording differs from motion
- **WHEN** a consumer gameplay action named Attack is visually represented by body `Commit.Left` and weapon `Sweep.Horizontal`
- **THEN** Store authoring retains those model-local pose identities and does not rename either take to match the gameplay action

### Requirement: Generated animation preserves exact named-pose identity
Generation SHALL emit each approved take using its exact descriptive pose name and explicit family metadata. It SHALL NOT synthesize ordinal aliases or require runtime consumers to parse the clip name to recover family membership.

#### Scenario: Named pose is generated
- **WHEN** approved reusable authority resolves take `Thrust.Forward` in family `Thrust`
- **THEN** generated animation data preserves `Thrust.Forward` as the runtime clip identity and `Thrust` as explicit family metadata

#### Scenario: Re-generation is deterministic
- **WHEN** pose authority, model adaptation inputs, and local overrides are unchanged
- **THEN** generation reproduces the same named-pose identities and family associations without renumbering takes

### Requirement: Pose composition preserves model authority
Pose composition SHALL keep authoritative model geometry source free of copied reusable pose curves and SHALL NOT modify geometry, identity, palette, VPU, sockets, Mount, or other placement authority. Model-local pose overrides SHALL be explicit, traceable, and separately reviewed. Hero.Voxel SHALL remain the sole compiler and runtime animation authority.

#### Scenario: Reusable pose data is applied to different model dimensions
- **WHEN** the same approved pose authority is composed for two compatible models with different dimensions or VPU
- **THEN** each receives adapted provider animation data without copying raw coordinates or mutating model geometry authority

#### Scenario: Unchanged pose authority is recomposed
- **WHEN** selected pose revisions, model adaptation inputs, and local overrides are unchanged
- **THEN** composition produces equivalent effective provider animation output and does not rewrite model geometry source

#### Scenario: Model source duplicates reusable pose animation
- **WHEN** a pose-managed model source contains copied provider animation curves that duplicate Store reusable pose authority
- **THEN** Source reports duplicate authority and requires migration back to geometry-only model source

### Requirement: Pose profile resolution is explainable
The workflow SHALL expose the pose-profile decision for the current asset with its outcome, selected or proposed profile identity, pose-family set, and concise reasons for reuse, applicability extension, profile creation, or explicit new-family work.

#### Scenario: Existing pose profile is reused
- **WHEN** pose-profile resolution selects an existing profile
- **THEN** workflow state identifies the profile and reports that no new reusable pose-profile authority is required

#### Scenario: New pose profile is required
- **WHEN** no compatible existing choreography archetype exists but current pose families are sufficient
- **THEN** workflow state identifies create-profile, reports the proposed pose profile and family set, and does not report Source ready until reusable pose authority is established

#### Scenario: Resolution cannot decide safely
- **WHEN** available asset intent is insufficient to distinguish reuse, applicability extension, profile creation, or new-family work
- **THEN** workflow state reports the missing intent and SHALL NOT guess a reusable pose taxonomy change

### Requirement: Reusable pose review authority is independent from unrelated provider runtime revisions
The authoring pipeline SHALL bind reusable pose approvals to an explicit pose-authority revision, semantic workflow authority, and adaptation contract rather than requiring every approved pose to match the full current Hero Studio runtime revision.

#### Scenario: Runtime provider advances without pose-authority change
- **WHEN** the pinned Hero Studio runtime revision advances but the lock retains the same reviewed pose-authority revision, semantic workflow authority, and adaptation contract
- **THEN** existing reusable pose approvals remain eligible for production resolution when their pose-set content and reviewed evidence are otherwise current

#### Scenario: Pose-authority revision changes
- **WHEN** the lock advances its explicit pose-authority revision
- **THEN** approvals recorded against the previous pose-authority revision become stale and production pose composition remains blocked until current review evidence exists

#### Scenario: Legacy lock omits pose-authority revision
- **WHEN** an existing provider lock has no explicit pose-authority revision
- **THEN** the pipeline treats its Hero Studio runtime revision as the pose-authority revision so prior lock semantics remain backward-compatible

### Requirement: Provider workflow authority ignores package-path-only relocation
The provider workflow fingerprint SHALL normalize supported historical and current Hero.Voxel package path spellings to one canonical semantic form before hashing, while preserving all non-path workflow content as authority.

#### Scenario: Hero.Voxel package root is flattened without workflow semantic changes
- **WHEN** workflow text changes only from the historical nested Hero.Voxel package path to the current flattened package path
- **THEN** both forms produce the same semantic workflow fingerprint and existing reviewed reference/pose evidence does not become stale solely because of that relocation

#### Scenario: Workflow semantics change
- **WHEN** normalized workflow content changes beyond supported package-path relocation
- **THEN** the workflow fingerprint changes and evidence governed by that workflow authority becomes stale normally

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

### Requirement: Pose composition excludes retired attachment reference influence
Reusable pose authority and model-local pose overrides SHALL author only provider-supported model-local transform animation and metadata. They SHALL NOT author clip-level `referenceInfluence`.

#### Scenario: Reusable pose authors retired attachment influence
- **WHEN** a reusable pose take declares clip-level `referenceInfluence`
- **THEN** Source/composition rejects the take as incompatible with the pinned Hero.Voxel contract
- **AND** generation does not silently omit or reinterpret the removed channel

#### Scenario: Local pose override authors retired attachment influence
- **WHEN** a model-local pose override declares clip-level `referenceInfluence`
- **THEN** composition rejects the stale override before generated provider animation is accepted

#### Scenario: Provider animation is generated from current pose authority
- **WHEN** current reusable pose data and local overrides pass composition under the pinned provider
- **THEN** generated animation contains only supported model-local animation data and explicit pose family metadata
- **AND** no attachment-influence channel is emitted

### Requirement: Detached-object motion is outside attached Store pose authority
Store pose profiles SHALL NOT require `Drop` as an attached-equipment pose family. A reusable pose take SHALL NOT represent independent model-root drop, throw, flight, or settle motion while the model remains attached.

#### Scenario: Equipment profile currently requires Drop
- **WHEN** an equipment pose profile is migrated to the exact-mounted provider contract
- **THEN** its required family set removes `Drop`
- **AND** its remaining held/local pose families keep their existing purpose

#### Scenario: Consumer needs true drop or throw motion
- **WHEN** a consuming game needs an equipment model to move independently from its holder
- **THEN** that motion begins after explicit detach/remove through consumer-owned scene presentation
- **AND** Store pose authoring does not create an attached replacement pose family for that trajectory

#### Scenario: Held action has large local motion
- **WHEN** a held pose such as Strike, Swing, Release, or Cast animates the equipment's authored part transforms
- **THEN** Store may retain that model-local choreography while the attachment root remains governed by provider attachment topology
