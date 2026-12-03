# store-maintenance Specification

## Purpose

Defines how the voxel asset store continuously derives asset health and selected-collection coverage, chooses bounded maintenance work, and repairs or expands reusable assets without relying on manually curated status lists.

## Requirements

### Requirement: Store state is derived by scanning current authoritative inputs
The maintenance workflow SHALL recursively scan authoritative Assets, Styles, Collections, Store policy/history, model-local Source/Reference files, deterministic Generated artifacts, and verification evidence to derive current health, compatibility, publication, and selected-collection coverage. Generated Catalog outputs SHALL remain non-authoritative.

#### Scenario: Store scan runs with stale generated outputs
- **WHEN** generated catalog or health files are missing or stale but authoritative repository inputs are valid
- **THEN** the scan derives current state from authoritative inputs and can regenerate the derived outputs

#### Scenario: General models are grouped by morphology
- **WHEN** reusable models live beneath canonical morphology groups under `Assets/Models/**`
- **THEN** maintenance discovers each model recursively exactly once and evaluates it by manifest identity rather than by a flat-directory assumption

#### Scenario: Deterministic model output is missing
- **WHEN** a spec-driven asset has valid authored Source but required model-local `Generated/` output is missing or stale
- **THEN** maintenance reports generation repair for that same asset before later proof/publication work

### Requirement: Reusable assets are independent of collection ownership
Published reusable assets SHALL be discovered from the repository's asset root independently of the currently selected collection. Collections SHALL express desired coverage over reusable asset properties and SHALL NOT own the asset filesystem identity or require assets to live under a collection-specific directory.

#### Scenario: Combat collection selects reusable equipment
- **WHEN** `combat-foundation.v1` requires a sword and a healthy reusable sword asset exists under the asset root with matching physical form
- **THEN** that asset satisfies the collection requirement without being stored beneath a CombatFoundation directory

#### Scenario: Collection is replaced
- **WHEN** the store selects a different collection while existing assets remain valid reusable content
- **THEN** those assets retain their ids, UnitRefs, source/proof authority, and publication identity; only derived collection coverage changes

### Requirement: Store domain roots reflect current authority
The active repository layout SHALL separate reusable Assets, Styles, Collections, Store policy/history, and derived Catalog outputs. Each spec-driven model SHALL separate Source, Generated, Reference, and Proof domains. Product discovery SHALL remain restricted to Assets, while domain/role/morphology grouping remains organizational and SHALL NOT become identity or Collection ownership.

#### Scenario: Model-owned compatibility metadata changes
- **WHEN** a model socket/anchor contract or interface-profile assignment changes
- **THEN** compatibility and health derive the physical result from current model-owned inputs independently of Collection policy

#### Scenario: Animation profile policy changes
- **WHEN** an applicable pose family, profile form scope, or coverage rule changes
- **THEN** Tool derives new validation and proof requirements from current policy and each model's selected profile without treating derived Catalog, copied curves, or Unity as policy authority

#### Scenario: General model changes morphology
- **WHEN** a `model.*` asset intentionally changes authoritative domain, role, or morphology
- **THEN** maintenance requires repository grouping to converge to the corresponding canonical domain/role/morphology path while preserving identity when ModelName remains unchanged

#### Scenario: Generated artifacts are rebuilt
- **WHEN** maintenance regenerates a spec-driven model from unchanged authoritative inputs
- **THEN** only deterministic `Generated/` outputs and downstream stale evidence are refreshed
- **AND** authored `Source/` is not rewritten merely because repository classification changed

### Requirement: New production models are target-first and template-independent
New production asset authoring SHALL begin from the selected collection requirement or explicit user-requested form, current reusable style authority, applicable model-owned compatibility contract, and a new asset-specific design intent. It SHALL acquire and accept a new Product Target before construction, density, VoxelSpec, proof, compatibility, or publication, and SHALL NOT depend on another asset as visual/model authority.

#### Scenario: Agent is asked to create a new weapon
- **WHEN** the requested physical form, style authority, and intended attachment capability are known
- **THEN** the agent establishes a distinct asset identity and acquires/accepts a new Product Target before authoring VoxelSpec source

#### Scenario: Existing asset could be copied as a shortcut
- **WHEN** another asset has similar geometry, palette, materials, or decorative motifs
- **THEN** the agent may inspect it for repository conventions but does not treat its visual/model choices as authority for the new asset

#### Scenario: Product Target creation is blocked
- **WHEN** no acquisition path can establish repository-owned Product Target bytes that pass current provenance, style, and visual acceptance
- **THEN** production model creation stops before Composition, density, or VoxelSpec authoring rather than fabricating a model-first substitute

#### Scenario: Blocked production creation has no sample fallback
- **WHEN** Product Target authority remains blocked for a new production asset
- **THEN** the workflow reports the blocked Product Target gate and does not continue the asset as Samples content, experimental source, or any alternate publication lane

### Requirement: Maintenance prioritizes broken published assets before collection expansion
The maintenance workflow SHALL rank unhealthy or regressed published reusable assets ahead of creating assets for uncovered collection requirements. Missing required generated artifacts, failed verification, broken compatibility, and invalid manifests SHALL be treated as repair work before optional expansion gaps.

#### Scenario: Broken asset and uncovered slot coexist
- **WHEN** the store contains a failed published asset and also has an uncovered optional content slot
- **THEN** the next maintenance selection targets the failed published asset before generating a new asset for the optional slot

### Requirement: Selected collection drives autonomous expansion
The selected Collection SHALL declare desired reusable model coverage independently from generated Catalog state using selectors and minimum counts. The active Collection schema SHALL support `domain`, `role`, `morphology`, `form`, and `traitsAll` discriminators, and maintenance SHALL derive matching healthy population plus exact deficit from every declared discriminator.

#### Scenario: Required equipment coverage is missing
- **WHEN** a selected Collection requires models matching `domain: combat`, equipment role, and one physical form but no healthy published model matches all discriminators
- **THEN** the scan reports that exact purpose/form gap as eligible for autonomous asset design after higher-priority repairs

#### Scenario: Different form does not satisfy requirement
- **WHEN** a healthy model matches domain and morphology but not the required role
- **THEN** it does not satisfy that Collection requirement

#### Scenario: Selector-based population is below minimum
- **WHEN** a selected Collection requires at least 36 models matching city domain plus building role and only 21 healthy published models match
- **THEN** the scan reports 21 of 36 satisfied with a deficit of 15 eligible model slots after higher-priority repairs

#### Scenario: Classification outside selector does not satisfy requirement
- **WHEN** a healthy published model does not satisfy every discriminator declared by a selector-based requirement
- **THEN** that model does not count toward the requirement even when it belongs to a nearby visual category

#### Scenario: Static and animated models can satisfy the same physical selector
- **WHEN** a Collection selector declares purpose/physical classification and does not require pose authority
- **THEN** both static and pose-authored healthy models count when all declared classification matches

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

### Requirement: Deterministic Tool state routes maintenance by current gate
The maintenance workflow SHALL use deterministic scan/plan state to select one asset-scoped job and its earliest unresolved/current gate. The agent coordinator SHALL execute the owner of that gate and SHALL NOT manually advance to a later lifecycle stage while the earlier gate remains unresolved.

#### Scenario: Tool reports a reference gate
- **WHEN** deterministic maintenance state selects an asset whose earliest unresolved gate is reference
- **THEN** the coordinator executes the applicable reference owner for that same asset and does not begin density, source, proof, or publication work first

#### Scenario: Current gate passes
- **WHEN** the active asset's current gate is repaired and deterministic validation passes
- **THEN** maintenance re-derives state for that same asset and follows the newly reported next gate rather than relying on a manually maintained stage sequence

#### Scenario: Current gate remains blocked
- **WHEN** the active gate cannot safely advance because required authority, evidence, dependency, or visual acceptance is unavailable
- **THEN** maintenance reports that gate and its blocking evidence and stops without selecting another asset

### Requirement: Human-facing lifecycle groups gates without replacing them
The repository MAY present asset execution through the shared lifecycle `Intent -> Product Target -> Construction -> Density -> Source -> Generate -> Runtime Presentation Proof -> Compatibility -> Seal -> Publish`, with Density or Runtime Presentation Proof explicitly not applicable when their owning contracts allow. Maintenance Plan remains the deterministic job-selection preface. These labels SHALL NOT redefine or bypass Tool, OpenSpec, policy, preview, or Hero.Voxel validation contracts.

#### Scenario: Workflow groups Product Target and construction sheets under Reference
- **WHEN** human-facing documentation describes Product Target, Composition, and Part work through the shared Product Target and Construction stages
- **THEN** the underlying target-fidelity, style-authority, provenance, and Hero.Voxel construction requirements remain independently authoritative

#### Scenario: Workflow groups density and VoxelSpec under Source
- **WHEN** human-facing documentation describes density selection before Source and VoxelSpec authoring within Source
- **THEN** existing reference-density-selection and source validation contracts remain unchanged and determine whether that work may advance

#### Scenario: Workflow reaches runtime presentation proof
- **WHEN** current proof or compatibility contracts require provider-backed runtime presentation evidence after generated source is current
- **THEN** Runtime Presentation Proof runs as derived downstream evidence and does not become source, compatibility, or publication authority

#### Scenario: A pipeline stage is not applicable
- **WHEN** the owning contract explicitly does not require Density or Runtime Presentation Proof for the active asset
- **THEN** the stage is recorded as not applicable and the pipeline advances without inventing new evidence requirements

### Requirement: Maintenance is idempotent when the store is healthy
Running maintenance against unchanged authoritative inputs with all required coverage healthy SHALL not invent new assets, mutate published identities, or create semantic changes merely to produce activity.

#### Scenario: No maintenance work is required
- **WHEN** current authoritative inputs satisfy all required health and selected-collection requirements
- **THEN** the maintenance workflow reports the store as healthy, regenerates derived outputs only when needed, and performs no asset design or repair mutation

### Requirement: Derived outputs explain health and next work
Generated health and Catalog outputs SHALL identify each model's purpose classification/profile projection, publication state, failed gate when unhealthy, and applicable compatibility health. They SHALL expose each Collection requirement with selector identity, matched count, minimum count, deficit, and deterministic next eligible maintenance target without becoming authority.

#### Scenario: Asset compatibility gate fails
- **WHEN** a scan detects a required physical-interface compatibility failure for a model
- **THEN** generated health data identifies the affected model/pair and compatibility gate as the reason the model is unhealthy

#### Scenario: Physical-form coverage is missing
- **WHEN** a Collection requirement is unmet because no healthy model matches its domain/role/form selector
- **THEN** generated health identifies the exact declared selector gap without inventing retired avatar/equipment ownership classes

#### Scenario: Quantitative collection coverage is incomplete
- **WHEN** a selector-based requirement has fewer matching healthy models than its declared minimum
- **THEN** generated health reports matched count, minimum count, exact deficit, and requirement id without expanding detailed pair proof into the Collection summary

#### Scenario: Large catalog is otherwise healthy
- **WHEN** hundreds of models are healthy but one Collection requirement still has a positive deficit
- **THEN** Store health reports the deficit and one deterministic next bounded model job rather than enumerating unrelated healthy models as maintenance work

### Requirement: Tool dependency resolution is explicit and portable
Maintenance SHALL resolve the Hero.Voxel authoring/tool contract from the repository-owned `Dependencies/hero-studio` directory and validate it against `toolchain/hero-voxel.lock.yaml` using declared files and fingerprints. Production maintenance SHALL NOT require Git, version-control metadata, a developer-local Hero Studio checkout, or `HERO_STUDIO_ROOT`.

#### Scenario: Repository is moved to another machine
- **WHEN** the same repository-owned provider files are available at a different filesystem location
- **THEN** maintenance resolves the declared Hero Studio/Hero.Voxel contract from `Dependencies/hero-studio` without requiring the original developer-local checkout path, environment variable, or version-control command

#### Scenario: Declared Hero.Voxel tool cannot be resolved
- **WHEN** maintenance requires Hero.Voxel verification but `Dependencies/hero-studio` or a required provider contract file is missing
- **THEN** the run fails closed with a dependency-resolution error and does not mark affected assets as healthy

#### Scenario: Version-control tooling is unavailable
- **WHEN** Git is absent from `PATH` or the provider directory has no available version-control metadata
- **THEN** maintenance resolves and validates the provider from repository files and declared fingerprints without changing its result

#### Scenario: Provider workflow does not match provider lock
- **WHEN** the current Hero.Voxel workflow file does not match the fingerprint declared by `toolchain/hero-voxel.lock.yaml`
- **THEN** maintenance fails closed with a workflow-fingerprint error before Hero.Voxel work proceeds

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

### Requirement: Combat collection provides ten distinct general catalog forms
`combat-foundation.v1` SHALL require ten independently published equipment forms through its Collection manifest. Each required form SHALL remain a reusable physical classification without assigning side-specific consumer behavior.

#### Scenario: General catalog is complete
- **WHEN** one healthy published equipment asset satisfies each of the ten required physical forms
- **THEN** the selected collection reports no general catalog coverage gap

#### Scenario: One required form is missing
- **WHEN** nine required forms are satisfied but no healthy published asset satisfies the remaining form
- **THEN** maintenance reports that exact form as the next eligible required coverage gap after higher-priority repairs

### Requirement: Creation and maintenance share profile resolution
Direct creation and maintenance-selected asset work SHALL resolve the same complete v5 Model Intent and SHALL produce equivalent style/interface/pose profile decisions, including reuse, extend-form, create-profile, or explicit new-family outcomes, from equivalent reusable purpose and motion intent.

#### Scenario: Same equipment intent enters from different entrypoints
- **WHEN** direct creation and autonomous maintenance evaluate equivalent domain, role, morphology, physical form, style/interface intent, semantic-family, and choreography intent against the same Store policy
- **THEN** both entrypoints resolve the same Model Intent and profile decisions and neither defines a separate taxonomy policy

#### Scenario: Shared authority is established for one asset
- **WHEN** either entrypoint creates or extends reusable profile/template authority for its current asset
- **THEN** the resulting Store authority is reusable by later assets only after its normal approval requirements pass, while the original asset remains the owner of the in-progress job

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

### Requirement: Target collection planning is non-activating
Maintenance SHALL be able to evaluate and plan against an explicitly named Collection without changing the currently selected Collection. Target evaluation SHALL use the same authoritative selector and health semantics as selected-collection coverage.

#### Scenario: Population targets an inactive collection
- **WHEN** `combat-foundation.v1` remains selected and maintenance explicitly targets `dungeon-city-foundation.v1`
- **THEN** maintenance reports the target Collection's matched counts, deficits, and next bounded eligible asset job without changing active policy

#### Scenario: Target collection is invalid
- **WHEN** an explicitly targeted Collection cannot be resolved or its requirements are invalid
- **THEN** target planning fails closed and leaves the selected Collection unchanged

#### Scenario: Target collection has many deficits
- **WHEN** an inactive target Collection has hundreds of missing models
- **THEN** planning still returns at most one asset-scoped creative job for the current invocation

### Requirement: Collection cutover validates target health atomically
Changing the selected Collection for a population campaign SHALL require the target Collection to have no required coverage deficit and all matching published assets to satisfy current publication requirements. Failed validation SHALL leave selection unchanged.

#### Scenario: Target foundation is complete
- **WHEN** `dungeon-city-foundation.v1` resolves exactly its required healthy published coverage with no required deficit
- **THEN** the selection update may commit as one authority change and subsequent full-store verification evaluates that Collection as active

#### Scenario: Target foundation is incomplete
- **WHEN** any required target Collection minimum remains unsatisfied or a required matching asset is not publishable
- **THEN** cutover is rejected and the previously selected Collection remains authoritative

### Requirement: Asset-scoped health evaluation is bounded
Maintenance SHALL expose focused health evaluation for one named asset and compatibility relationships directly affected by that asset. Focused evaluation SHALL use canonical validation rules but SHALL NOT claim whole-store health or replace full verification.

#### Scenario: One model is checked during authoring
- **WHEN** maintenance requests focused status for one model
- **THEN** the result reports that model's current gates and directly affected compatibility state without requiring unrelated healthy assets to be re-evaluated for the focused result

#### Scenario: Focused result passes
- **WHEN** one asset passes focused evaluation
- **THEN** the result states only that asset-scoped status and does not imply that Collection coverage or the whole store is healthy

#### Scenario: Wave or final verification runs
- **WHEN** a population wave is accepted or final Collection cutover is attempted
- **THEN** maintenance runs canonical full-store verification before treating the wave or cutover as healthy

### Requirement: Population campaigns preserve one-asset creative ownership
A large Collection population campaign SHALL keep its exact creative roster outside generated health state, declare reusable v5 purpose intent for each roster class/model, and execute each creative model as one canonical asset-scoped job. Generated deficits SHALL remain derived coverage information rather than a second creative backlog authority.

#### Scenario: Campaign roster names a next model
- **WHEN** the approved campaign roster selects one model and its resolved Model Intent satisfies the outstanding target requirement owned by that job
- **THEN** maintenance executes that model through the shared pipeline as one asset-scoped job and re-derives target coverage afterward

#### Scenario: Generated deficit changes after publication
- **WHEN** a newly published model satisfies one target Collection minimum
- **THEN** generated coverage recomputes the remaining deficit without rewriting or inventing creative model identities in the campaign roster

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
