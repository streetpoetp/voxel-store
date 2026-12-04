# Spec Delta

## ADDED Requirements

### Requirement: Maintenance scans one explicit game project
Maintenance SHALL receive one explicit game-project root and derive work only from that project's `Voxel/Requirements/`, `Voxel/Models/`, and explicit local dependencies. It SHALL NOT scan voxel-store production inventory or infer target projects.

#### Scenario: Core Raid is selected
- **WHEN** maintenance is invoked for Core Raid
- **THEN** only Core Raid voxel requirements/models participate in planning

### Requirement: Requirement/model state is deterministic
For every explicit requirement, maintenance SHALL derive a deterministic state from the current model folder and effective input closure, including missing, pending, stale, blocked, or ready. Derived state SHALL NOT become a second creative roster.

#### Scenario: Requirement exists but model does not
- **WHEN** an explicit requirement has no model folder
- **THEN** maintenance reports that exact requirement as missing

#### Scenario: Effective input changes
- **WHEN** an explicit dependency fingerprint changes
- **THEN** only dependent model state becomes stale

### Requirement: Maintenance remains one-model bounded
One ordinary maintenance invocation SHALL own at most one exact model requirement and SHALL continue that same model until ready, blocked, or intentionally stopped.

#### Scenario: Many models are pending
- **WHEN** a selected game project has several pending requirements
- **THEN** one invocation selects at most one deterministic next model

### Requirement: Broken current models precede later missing models
Within the selected game project, unhealthy/stale previously ready models SHALL be repaired before later missing requirements according to the deterministic contract.

#### Scenario: Ready model regresses
- **WHEN** one existing model becomes stale and a later requirement is still missing
- **THEN** maintenance repairs the stale model first

### Requirement: Global reusable coverage does not create work
Maintenance SHALL NOT create model jobs from global counts, Collection selectors, domain/role/morphology deficits, or Store profile coverage.

#### Scenario: Former humanoid target is below count
- **WHEN** no selected game requirement is missing/stale but an old Collection would report a deficit
- **THEN** maintenance is a no-op

### Requirement: Legacy reusable campaigns require explicit destination
An unfinished campaign based on Store-owned Collection/profile authority SHALL NOT continue production after cutover until each surviving requested model has an explicit destination game-project requirement or retirement decision.

#### Scenario: Old dungeon wave has unchecked tasks
- **WHEN** unchecked tasks remain
- **THEN** they are frozen until explicitly migrated or retired

## REMOVED Requirements

### Requirement: Reusable assets are independent of collection ownership
**Reason**: Voxel-store no longer owns consumer production assets.

**Migration**: Discover production content only inside the explicitly selected game project.

### Requirement: Store domain roots reflect current authority
**Reason**: Store production roots are removed.

**Migration**: Use the selected project's `Voxel/` contract.

### Requirement: Selected collection drives autonomous expansion
**Reason**: Global Collection coverage is retired.

**Migration**: Build only explicit game-project requirements.

### Requirement: Intentional collection baseline replacement updates current authority atomically
**Reason**: Collection baselines are not production authority.

**Migration**: Change explicit requirements in the owning game project.

### Requirement: Baseline replacement converges to a healthy no-op state
**Reason**: Collection baseline state is retired.

**Migration**: The selected game project is healthy when all explicit requirements are current/ready.

### Requirement: Combat collection provides ten distinct general catalog forms
**Reason**: Global reusable form coverage is retired.

**Migration**: Games request only concrete models they need.

### Requirement: Creation and maintenance share profile resolution
**Reason**: Store profile resolution is removed.

**Migration**: Direct build and maintenance share the exact same game-project requirement/dependency resolution.

### Requirement: Quantitative collection deficits are deterministic
**Reason**: Collection deficits are removed.

**Migration**: Report exact requirement/model state.

### Requirement: Target collection planning is non-activating
**Reason**: Collection planning is retired.

**Migration**: Plan against one explicit selected game project.

### Requirement: Collection cutover validates target health atomically
**Reason**: There is no global selected Collection after cutover.

**Migration**: Validate each game project independently.

### Requirement: Maintenance jobs preserve coverage selector provenance
**Reason**: Selector-based coverage is retired.

**Migration**: Preserve selected project, ModelName, canonical source identity, derived `VoxelModelId`, and exact dependency closure.

### Requirement: Coverage deficits do not invent creative model identity
**Reason**: Coverage deficits are removed.

**Migration**: Identity is derived from the canonical source path inside the explicitly selected game project.

### Requirement: Campaign-selected Model Intent must satisfy the target requirement
**Reason**: Reusable Model Intent/Collection authority is retired.

**Migration**: The selected model job must satisfy its explicit game-project requirement.

### Requirement: Explicit campaigns can plan one Collection requirement
**Reason**: Collection requirements are retired.

**Migration**: Plan one explicit game-model requirement.

### Requirement: Population campaigns recheck owned coverage around each asset job
**Reason**: Collection coverage is not the stopping condition.

**Migration**: Re-evaluate selected-project model states after each model job.

### Requirement: New production models are target-first and template-independent
**Reason**: The existing requirement is framed around Store-owned reusable style/interface authority.

**Migration**: Use the game-project target-first contract; game-local templates may assist only when explicitly referenced.

### Requirement: Maintenance prioritizes broken published assets before collection expansion
**Reason**: Collection expansion is retired.

**Migration**: Use the new broken-current-before-later-missing requirement above.
