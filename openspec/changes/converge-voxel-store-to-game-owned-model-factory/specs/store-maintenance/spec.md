# Spec Delta

## ADDED Requirements

### Requirement: Maintenance receives explicit FactoryRoot and GameRoot authorities
Maintenance SHALL use FactoryRoot only for factory/toolchain/policy and SHALL derive production state only from the explicitly selected GameRoot.

#### Scenario: GameRoot is selected
- **WHEN** maintenance runs for Core Raid
- **THEN** no other game or voxel-store production inventory participates

### Requirement: Requirement/model state is deterministic
For each explicit requirement, maintenance SHALL derive missing, pending, stale, blocked, or ready state from requirement, canonical source, explicit dependencies, generated-only artifacts, proof, and relevant provider/factory revision.

#### Scenario: Requirement exists but source does not
- **WHEN** no canonical source exists
- **THEN** that exact requirement is missing

#### Scenario: Explicit dependency changes
- **WHEN** a referenced local input changes
- **THEN** dependent models become stale and unrelated models remain current

### Requirement: Generated artifacts do not create maintenance identities
Maintenance discovery SHALL exclude `*.generated.vox` and other generated-only outputs from canonical source/model discovery.

#### Scenario: Generated VOX exists at model root
- **WHEN** source scan runs
- **THEN** it does not create a second requirement/model job

### Requirement: Maintenance remains one-model bounded
One ordinary invocation SHALL own at most one exact model requirement until it reaches ready, blocked, or intentionally stopped state.

#### Scenario: Several models need work
- **WHEN** multiple requirements are missing or stale
- **THEN** one ordinary invocation selects at most one model job

### Requirement: Broken current models precede later missing models
Within one GameRoot, stale/blocked previously current models SHALL be repaired before later missing requirements.

#### Scenario: Current model regresses while another is missing
- **WHEN** one existing model is stale and a later requirement is missing
- **THEN** maintenance selects the stale existing model first

### Requirement: Global reusable coverage does not create work
Collection counts, selectors, domain/role/morphology deficits, Store style/interface/pose profiles, and cross-game inventory SHALL NOT create jobs.

#### Scenario: Legacy Collection reports a deficit
- **WHEN** all explicit requirements in the selected GameRoot are ready
- **THEN** maintenance is a no-op even if legacy Store coverage would report missing models

### Requirement: Legacy reusable campaigns require explicit destination
An unfinished Store campaign SHALL remain frozen until each surviving requested model has an explicit GameRoot requirement or retirement decision.

#### Scenario: Old population wave has unchecked tasks
- **WHEN** a surviving requested model has no explicit destination GameRoot requirement
- **THEN** that campaign work remains blocked rather than creating a target model implicitly

## REMOVED Requirements

### Requirement: Reusable assets are independent of collection ownership
**Reason**: Voxel-store no longer owns production assets.

**Migration**: Discover selected GameRoot requirements/source only.

### Requirement: Store domain roots reflect current authority
**Reason**: Store production roots are removed.

**Migration**: Use GameRoot/Voxel.

### Requirement: Selected collection drives autonomous expansion
**Reason**: Collections are retired.

**Migration**: Build only explicit requirements.

### Requirement: Intentional collection baseline replacement updates current authority atomically
**Reason**: Collection baseline is retired.

**Migration**: Change requirements in the owning game.

### Requirement: Baseline replacement converges to a healthy no-op state
**Reason**: Collection state is retired.

**Migration**: GameRoot is healthy when its explicit requirements are ready.

### Requirement: Combat collection provides ten distinct general catalog forms
**Reason**: Global reusable form coverage is retired.

**Migration**: Games request concrete models only.

### Requirement: Creation and maintenance share profile resolution
**Reason**: Profile resolution is removed.

**Migration**: Creation and maintenance share exact requirement/dependency/source resolution.

### Requirement: Quantitative collection deficits are deterministic
**Reason**: Collection deficits are removed.

**Migration**: Report exact requirement/model state.

### Requirement: Target collection planning is non-activating
**Reason**: Collection planning is retired.

**Migration**: Plan against one GameRoot.

### Requirement: Collection cutover validates target health atomically
**Reason**: No selected Collection remains.

**Migration**: Validate each GameRoot independently.

### Requirement: Maintenance jobs preserve coverage selector provenance
**Reason**: Selector coverage is retired.

**Migration**: Preserve GameRoot, ModelName, canonical source identity, derived `VoxelModelId`, and exact dependency closure.

### Requirement: Coverage deficits do not invent creative model identity
**Reason**: Coverage deficits are retired.

**Migration**: Identity derives from canonical source.

### Requirement: Campaign-selected Model Intent must satisfy the target requirement
**Reason**: Old Model Intent/Collection authority is retired.

**Migration**: Selected work satisfies explicit game requirement.

### Requirement: Explicit campaigns can plan one Collection requirement
**Reason**: Collection requirements are retired.

**Migration**: Plan one explicit model requirement.

### Requirement: Population campaigns recheck owned coverage around each asset job
**Reason**: Coverage is not target stopping condition.

**Migration**: Re-evaluate GameRoot model states after each job.

### Requirement: New production models are target-first and template-independent
**Reason**: Existing wording is Store-style/profile centric.

**Migration**: Use target-first game requirement; explicit local templates may assist.

### Requirement: Maintenance prioritizes broken published assets before collection expansion
**Reason**: Collection expansion is retired.

**Migration**: Use stale/blocked-before-missing ordering.
