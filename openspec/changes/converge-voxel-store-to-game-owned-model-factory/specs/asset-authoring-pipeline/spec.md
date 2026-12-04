# Spec Delta

## ADDED Requirements

### Requirement: Authoring starts from one explicit GameRoot requirement
Before target/source work, the pipeline SHALL receive an explicit GameRoot and resolve exactly one `Voxel/Requirements/<ModelName>.yaml`. It SHALL NOT infer GameRoot or route through Store classification/profile authority.

#### Scenario: Scoped model build begins
- **WHEN** the factory is invoked for one GameRoot and `BoneSentinel01`
- **THEN** it resolves only that GameRoot's requirement and explicit dependencies

### Requirement: Requirement contains no identity authority
A model requirement SHALL describe what the game needs but SHALL NOT author UnitRef, ModelRef, numeric VoxelModelId, Store profile identity, or generated output identity.

#### Scenario: Requirement attempts to declare ModelRef
- **WHEN** target validation sees separately authored identity metadata
- **THEN** it rejects the duplicate authority

### Requirement: Authoring resolves only exact game-local dependencies
A model SHALL depend on game-local poses, references, palettes, templates, or conventions only through exact normalized `Voxel/`-relative paths declared by its requirement or canonical source contract.

#### Scenario: Model uses local poses
- **WHEN** a requirement references `Poses/Humanoid/Commit.yaml`
- **THEN** that exact file participates in the model input closure

#### Scenario: Unreferenced local file changes
- **WHEN** an unrelated local pose/reference/template changes
- **THEN** the model does not become stale solely from that change

### Requirement: Product Target remains target-first and game-owned
A new model SHALL accept its asset-specific Product Target before final construction/proof/readiness. Target/reference authority SHALL live in the selected GameRoot.

#### Scenario: Requirement exists without accepted target
- **WHEN** a target is required but not accepted
- **THEN** source cannot become ready

### Requirement: Canonical source is the only authored model source identity
The factory SHALL discover authoritative `*.voxel.yaml` or editable `*.vox` source and use Hero.Voxel canonical-source identity derivation. Generated-only `*.generated.vox` SHALL never be selected as source.

#### Scenario: Editable VOX source is used
- **WHEN** the model is authored as `Source/Prop01.vox`
- **THEN** its extensionless source path supplies the same class of canonical identity as a VoxelSpec source

### Requirement: Generation writes generated-only artifacts to the model root
Generation SHALL write `<ModelName>.generated.vox` and, when animated, `<ModelName>.generated.animation.yaml` directly under `Voxel/Models/<ModelName>/`.

#### Scenario: Static model builds
- **WHEN** generation succeeds
- **THEN** only the generated VOX is required at model root

#### Scenario: Animated model builds
- **WHEN** generation succeeds with animation
- **THEN** generated VOX and generated animation manifest are both current at model root

### Requirement: Direct game-local pose inputs produce model-specific animation
The target path SHALL NOT resolve Store or game-local pose profiles. It MAY compose exact referenced pose/motion files into one model-specific effective animation while preserving exact game-required runtime pose names.

#### Scenario: Three local pose files are referenced
- **WHEN** the model requires Idle, Move, and Commit from explicit local files
- **THEN** only those explicit inputs participate in effective animation/proof

### Requirement: Factory hard limits remain factory authority
Generation/readiness SHALL enforce FactoryRoot technical limits. A game requirement MAY be stricter but SHALL NOT weaken those limits.

#### Scenario: Game requests a larger part budget
- **WHEN** requirement limit exceeds the factory hard limit
- **THEN** factory validation still enforces the factory limit

### Requirement: Ordinary model build is bounded
A one-model build SHALL mutate only that model's generated/proof state plus explicitly defined derived consumer projections; it SHALL NOT rewrite unrelated Source/Reference/model content.

#### Scenario: One model is rebuilt
- **WHEN** BoneSentinel01 is selected
- **THEN** BoneArcher01 authored content remains unchanged

## REMOVED Requirements

### Requirement: Source authoring resolves applicable pose profile
**Reason**: Store pose profiles are retired.

**Migration**: Resolve exact game-local pose/motion file dependencies.

### Requirement: Source consumes approved reusable poses
**Reason**: Cross-game Store pose authority is retired.

**Migration**: Keep reusable motion inputs game-local and explicit.

### Requirement: Pose family and take identity are authored separately
**Reason**: Global Store pose-family taxonomy is not required.

**Migration**: Preserve exact runtime pose names required by the game.

### Requirement: Pose profile resolution is explainable
**Reason**: No target pose-profile decision exists.

**Migration**: Explain exact dependency paths and effective model animation.

### Requirement: Reusable pose review authority is independent from unrelated provider runtime revisions
**Reason**: Global Store pose approval authority is retired.

**Migration**: Bind proof to the model's exact input closure and provider revision.

### Requirement: Intent resolves reusable purpose and presentation profiles
**Reason**: Store purpose/style/interface/pose routing is removed.

**Migration**: Resolve one explicit GameRoot requirement.

### Requirement: Model Intent is one complete executable contract
**Reason**: Old Model Intent is coupled to Store reusable authority.

**Migration**: Requirement + canonical source + explicit dependency closure is the executable production contract.

### Requirement: Model Intent state is explainable before Product Target
**Reason**: Old explainability reports Store profile resolution.

**Migration**: Report GameRoot, requirement, canonical source identity, derived `VoxelModelId`, and explicit inputs.

### Requirement: Generated animation preserves exact named-pose identity
**Reason**: Existing wording is coupled to Store pose-family authority.

**Migration**: Preserve exact model-specific named poses from explicit inputs.

### Requirement: Pose composition preserves model authority
**Reason**: Existing wording assumes Store-owned reusable pose composition.

**Migration**: Compose only explicit game-local inputs into the model-specific result.

### Requirement: Detached-object motion is outside attached Store pose authority
**Reason**: Store pose authority is removed.

**Migration**: Keep detached world motion consumer-owned through generic Hero.Voxel attachment lifecycle.
