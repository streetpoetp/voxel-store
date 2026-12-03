# Spec Delta

## ADDED Requirements

### Requirement: Maintenance jobs preserve coverage selector provenance
When maintenance plans work for a Collection deficit, the job SHALL retain the requirement id, full selector, matched count, minimum, deficit, and target Collection identity that caused the selection. A requirement id alone SHALL NOT replace its selector semantics.

#### Scenario: Purpose-specific requirement is selected
- **WHEN** a Collection requirement selects `domain: combat`, `role: equipment`, and `form: sword` with a positive deficit
- **THEN** the maintenance job exposes that complete selector and deficit provenance alongside the selected asset work

#### Scenario: Aggregate morphology requirement is selected
- **WHEN** a Collection requirement declares only `morphology: humanoid`
- **THEN** the maintenance job preserves that aggregate selector exactly and does not invent domain, role, style profile, or ModelName from missing selector fields

### Requirement: Coverage deficits do not invent creative model identity
Generated Collection deficits SHALL remain derived coverage state. They SHALL NOT create ModelNames, choose domain/role/traits omitted by the selector, or become a hidden creative roster. New model identity SHALL come from an explicit user request or approved population campaign roster.

#### Scenario: Generic humanoid deficit exists without campaign selection
- **WHEN** target coverage reports a positive humanoid deficit but no explicit model request or campaign roster selects a ModelName
- **THEN** maintenance reports the coverage gap and does not fabricate a new humanoid identity or purpose classification

#### Scenario: Explicit user request names one model
- **WHEN** a user directly requests one ModelName with sufficient reusable purpose intent
- **THEN** that request may establish the creative identity while Collection coverage remains derived validation rather than backlog authority

### Requirement: Campaign-selected Model Intent must satisfy the target requirement
Before a population campaign model enters Product Target, maintenance SHALL resolve its v5 Model Intent and verify that the resulting published classification would match the outstanding Collection requirement owned by that campaign job.

#### Scenario: Campaign model contributes to the selected deficit
- **WHEN** the campaign selects `BoneKnight01`, resolves it as combat/actor/humanoid, and the owned target requirement accepts humanoid models under its declared selector
- **THEN** maintenance may delegate `BoneKnight01` into the shared authoring pipeline and records the matched requirement provenance

#### Scenario: Campaign model does not satisfy the owned deficit
- **WHEN** the resolved Model Intent fails one or more discriminators of the requirement the campaign job claims to satisfy
- **THEN** maintenance stops before Product Target and reports the selector mismatch instead of authoring the model against unrelated coverage

## MODIFIED Requirements

### Requirement: Creation and maintenance share profile resolution
Direct creation and maintenance-selected asset work SHALL resolve the same complete v5 Model Intent and SHALL produce equivalent style/interface/pose profile decisions, including reuse, extend-form, create-profile, or explicit new-family outcomes, from equivalent reusable purpose and motion intent.

#### Scenario: Same equipment intent enters from different entrypoints
- **WHEN** direct creation and autonomous maintenance evaluate equivalent domain, role, morphology, physical form, style/interface intent, semantic-family, and choreography intent against the same Store policy
- **THEN** both entrypoints resolve the same Model Intent and profile decisions and neither defines a separate taxonomy policy

#### Scenario: Shared authority is established for one asset
- **WHEN** either entrypoint creates or extends reusable profile/template authority for its current asset
- **THEN** the resulting Store authority is reusable by later assets only after its normal approval requirements pass, while the original asset remains the owner of the in-progress job

### Requirement: Population campaigns preserve one-asset creative ownership
A large Collection population campaign SHALL keep its exact creative roster outside generated health state, declare reusable v5 purpose intent for each roster class/model, and execute each creative model as one canonical asset-scoped job. Generated deficits SHALL remain derived coverage information rather than a second creative backlog authority.

#### Scenario: Campaign roster names a next model
- **WHEN** the approved campaign roster selects one model and its resolved Model Intent satisfies the outstanding target requirement owned by that job
- **THEN** maintenance executes that model through the shared pipeline as one asset-scoped job and re-derives target coverage afterward

#### Scenario: Generated deficit changes after publication
- **WHEN** a newly published model satisfies one target Collection minimum
- **THEN** generated coverage recomputes the remaining deficit without rewriting or inventing creative model identities in the campaign roster

### Requirement: Intentional collection baseline replacement updates current authority atomically
An approved Collection-baseline migration SHALL update Collection selectors and active model inventory/identity as one coherent authority change so retired requirements do not remain autonomous repair targets.

#### Scenario: General reusable equipment baseline replaces side-specific coverage
- **WHEN** an approved baseline migration replaces one selector taxonomy with unified model-purpose selectors
- **THEN** maintenance evaluates coverage only against the new current selectors and does not recreate identities or ownership classes retired by the migration

#### Scenario: Retired equipment files are removed before collection authority changes
- **WHEN** active model inventory has already moved to a replacement taxonomy but the selected Collection still requires the retired selector contract
- **THEN** Store health reports the resulting required coverage gap until the same approved migration updates Collection authority

### Requirement: Baseline replacement converges to a healthy no-op state
After an intentional baseline migration, maintenance SHALL converge when replacement assets satisfy the selected collection and all publication/compatibility gates pass.

#### Scenario: Bow satisfies the replacement baseline
- **WHEN** one healthy reusable combat holder and all ten required combat equipment-role forms satisfy the selected Collection and compatibility evidence passes across required attachment instances and representative poses
- **THEN** coverage gaps are empty and the next maintenance job is null

#### Scenario: Replacement bow is not yet publishable
- **WHEN** a required form exists but its active replacement model fails a required publication or compatibility gate
- **THEN** maintenance targets that model's earliest failing gate rather than creating a duplicate model for the same form or restoring a retired ownership identity

## REMOVED Requirements

### Requirement: Maintenance resolves style authority before reference generation
**Reason**: The requirement mixes active target-driven v5 behavior with retired v2/legacy-kind branching. Current model authoring must resolve visual authority from Model Intent and the model's declared reference-package contract instead of asset kind.

**Migration**: Use the added `Maintenance resolves v5 visual authority before reference generation` requirement below.

### Requirement: Maintenance resolves reference density before equipment source authoring
**Reason**: Density selection is a model/reference-package contract, not an `equipment` kind workflow, and all active assets are unified v5 models.

**Migration**: Use the added `Maintenance resolves reference density before source authoring` requirement below.

### Requirement: Explicit animation migration converges existing catalog through bounded asset jobs
**Reason**: The 25-asset avatar/equipment animation migration is complete and its transitional counts no longer describe active v5 maintenance behavior.

**Migration**: Ongoing animation/profile work follows the canonical one-asset pipeline, Model Intent, and reusable pose requirements.

## ADDED Requirements

### Requirement: Maintenance resolves v5 visual authority before reference generation
Before reference generation or repair, maintenance SHALL resolve the active model's complete Model Intent, applicable style authority, Product Target requirement, and pinned construction workflow. Active model kind SHALL NOT select a separate legacy reference path.

#### Scenario: New model requires target-driven reference generation
- **WHEN** a campaign or direct-creation model has complete Model Intent and requires a new reference package
- **THEN** maintenance resolves applicable style inputs, establishes and accepts Product Target, then advances through canonical construction evidence

#### Scenario: Existing model requires reference repair
- **WHEN** a published v5 model has stale or failed reference evidence
- **THEN** maintenance resumes from the earliest current reference gate under that model's declared authority without routing by retired avatar/equipment kind

#### Scenario: Style or target authority cannot be resolved
- **WHEN** Model Intent, applicable style inputs, Product Target provenance, or visual acceptance is unresolved
- **THEN** maintenance fails closed on the current model before accepting downstream construction, density, or source evidence

### Requirement: Maintenance resolves reference density before source authoring
When a model's accepted reference package declares `density: reference-driven`, maintenance SHALL resolve current density evidence before creating or repairing VoxelSpec source. Models without that density contract SHALL follow their declared source contract without fabricated density work.

#### Scenario: Reference-driven density is applicable
- **WHEN** an accepted model reference package declares `density: reference-driven`
- **THEN** the next applicable authoring stage resolves density evidence before VoxelSpec source

#### Scenario: Reference-driven density is not applicable
- **WHEN** the active model's declared reference/source contract does not require reference-driven density
- **THEN** Density is not applicable and maintenance proceeds according to the model's current Source contract

#### Scenario: Density selection fails
- **WHEN** no candidate VPU preserves all declared meaningful features within the hard constraints
- **THEN** density remains the blocking gate for that same model and maintenance does not guess another VPU or select another asset
