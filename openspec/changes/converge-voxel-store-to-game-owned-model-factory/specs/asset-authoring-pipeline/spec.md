# Spec Delta

## ADDED Requirements

### Requirement: Authoring starts from one explicit game-project requirement
Before Product Target or Source work, the pipeline SHALL receive an explicit game-project root and resolve exactly one `Voxel/Requirements/<ModelName>.yaml`. It SHALL NOT infer game ownership or route through Store domain, role, morphology, style, interface, or pose profiles.

#### Scenario: Scoped model build begins
- **WHEN** the factory is invoked for one project and `BoneSentinel01`
- **THEN** authoring resolves only that project's `Voxel/Requirements/BoneSentinel01.yaml`

#### Scenario: Required production information is absent
- **WHEN** the requirement and its explicit dependencies do not provide enough authority to build safely
- **THEN** the pipeline stops rather than selecting a Store profile or inspecting another game project

### Requirement: Authoring resolves only explicit game-local reusable inputs
A model MAY reference reusable poses, references, palettes, templates, or presets owned by the selected game project. Every such dependency that affects production SHALL be explicitly resolvable from that project and included in the model's effective input closure.

#### Scenario: Model uses a local pose template
- **WHEN** a model explicitly references `Voxel/Poses/Humanoid/Commit.yaml`
- **THEN** the factory may consume that file as game-local input and records it in dependency/provenance state

#### Scenario: Unreferenced template exists
- **WHEN** another template exists in the same game project but the model does not reference it
- **THEN** it does not affect the model's resolved state

### Requirement: Product Target remains target-first and game-owned
A new model SHALL accept its asset-specific Product Target before construction, density, Source, proof, compatibility, or readiness. The accepted target and concrete production references SHALL live in the selected game project rather than voxel-store.

#### Scenario: New model is requested
- **WHEN** a requirement exists but no accepted Product Target exists
- **THEN** Source construction does not begin

### Requirement: Model-specific authoring state remains under the model folder
Model-specific Source, Reference, Proof, metadata, and other production state SHALL remain under `Voxel/Models/<ModelName>/`. An ordinary one-model authoring/build invocation SHALL NOT mutate unrelated model folders.

#### Scenario: One model is authored
- **WHEN** the factory works on `Doctor01`
- **THEN** unrelated model folders remain unchanged

### Requirement: Generation writes final artifacts directly to the model root
Hero.Voxel generation SHALL write the model's final runtime artifacts directly beneath `Voxel/Models/<ModelName>/`. The target architecture SHALL NOT require a `Generated/`, `Published/`, or export package as a second authoritative output location.

#### Scenario: Static model builds
- **WHEN** a static model builds successfully
- **THEN** its final `.vox` is directly available at the model root and its runtime `VoxelModelId` is derived from the canonical source identity

#### Scenario: Animated model builds
- **WHEN** an animated model builds successfully
- **THEN** its final `.vox` and animation artifact are directly available at the model root and its runtime `VoxelModelId` is derived from the canonical source identity

### Requirement: Game model generation preserves exact named-pose identity
When animation is required, generation SHALL preserve the exact model-local runtime pose names and explicit runtime metadata required by the game. It SHALL NOT synthesize Store pose-profile aliases or require global pose-family coverage.

#### Scenario: Exact game poses are authored
- **WHEN** the model requires `Idle.Breathing`, `Commit.Right`, and `Collapse.Forward`
- **THEN** the generated animation preserves those exact names

### Requirement: Detached-object motion remains consumer-owned
An attached model SHALL NOT encode independent model-root drop, throw, flight, or settle motion while attached. Independent world motion begins only after the consuming game explicitly detaches/removes that model from the attachment relationship.

#### Scenario: Weapon is thrown
- **WHEN** gameplay requires a weapon to fly independently
- **THEN** the game detaches it before owning its world trajectory

## REMOVED Requirements

### Requirement: Source authoring resolves applicable pose profile
**Reason**: Store-owned pose profiles are retired.

**Migration**: Resolve explicit game-local pose/motion inputs only when the selected model requirement references them.

### Requirement: Source consumes approved reusable poses
**Reason**: Reusable cross-game Store poses are no longer production authority.

**Migration**: Keep shared motion inputs game-local and explicit.

### Requirement: Pose family and take identity are authored separately
**Reason**: Global Store pose-family taxonomy is not required by the deterministic game-project contract.

**Migration**: Preserve exact model-local pose names and runtime metadata required by the game.

### Requirement: Pose profile resolution is explainable
**Reason**: No Store pose-profile decision exists after cutover.

**Migration**: Explain the selected requirement and its explicit game-local dependencies.

### Requirement: Reusable pose review authority is independent from unrelated provider runtime revisions
**Reason**: Reusable Store pose approvals are retired.

**Migration**: Bind proof to the selected model's exact effective input closure and provider revision.

### Requirement: Intent resolves reusable purpose and presentation profiles
**Reason**: Reusable purpose/style/interface/pose routing is removed.

**Migration**: Resolve one explicit game-project model requirement.

### Requirement: Model Intent is one complete executable contract
**Reason**: The old Model Intent is defined around Store-owned reusable authority.

**Migration**: The game-project requirement plus its explicit dependency closure is the executable production intent.

### Requirement: Model Intent state is explainable before Product Target
**Reason**: The old explainability contract reports reusable profile resolution.

**Migration**: Report the exact game project, requirement, canonical source identity, derived `VoxelModelId`, and explicit production inputs instead.

### Requirement: Generated animation preserves exact named-pose identity
**Reason**: The existing requirement is coupled to reusable Store pose-family authority.

**Migration**: Use the new game-model exact named-pose requirement above.

### Requirement: Pose composition preserves model authority
**Reason**: The existing requirement assumes Store-owned reusable pose composition.

**Migration**: Any factory-assisted motion remains an explicit game-local input or accepted model-specific result.

### Requirement: Detached-object motion is outside attached Store pose authority
**Reason**: Store pose authority is removed.

**Migration**: Use the new consumer-owned detached-motion requirement above.
