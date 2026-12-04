# Spec Delta

## Purpose

Defines the deterministic boundary between a consuming game project and voxel-store: the game owns all voxel production content and game-local reuse; voxel-store owns only factory machinery.

## ADDED Requirements

### Requirement: The game project owns the complete voxel production namespace
All production model requirements, model authoring state, production references, production proof, final runtime artifacts, and game-local reusable voxel content SHALL live in the consuming game project. Voxel-store SHALL NOT be the persistent owner of consumer production content after cutover.

#### Scenario: Core Raid reuses combat poses
- **WHEN** Core Raid maintains reusable poses for several of its own models
- **THEN** those poses live under the Core Raid project and remain Core Raid authority

#### Scenario: Another game needs similar poses
- **WHEN** City Builder needs visually similar movement
- **THEN** it owns an independent local pose input rather than consuming Core Raid or voxel-store production pose authority

### Requirement: Game-project discovery uses one explicit deterministic root
A factory operation SHALL receive one explicit game-project root and SHALL resolve production content only from that project's fixed `Voxel/` contract. It SHALL NOT infer the target game from Store classification, repository name, sibling projects, or filesystem search.

#### Scenario: Project root is selected
- **WHEN** the factory is invoked for `H:\projects\core-raid`
- **THEN** requirement/model discovery is bounded to `H:\projects\core-raid\Voxel\`

#### Scenario: Another repository has matching model names
- **WHEN** a sibling repository contains an equal ModelName
- **THEN** it is invisible to this factory operation unless explicitly selected in a separate operation

### Requirement: The model folder is the artifact boundary
A production model SHALL use `Voxel/Models/<ModelName>/` as its complete model boundary. Model-specific Source, Reference, Proof, metadata, and final runtime artifacts SHALL remain beneath that folder, and final runtime artifacts SHALL live directly at the model root rather than under a separate `Published/` directory.

#### Scenario: Animated model is ready
- **WHEN** `BoneSentinel01` is built successfully
- **THEN** its final `.vox` and animation artifact are directly discoverable from `Voxel/Models/BoneSentinel01/`, while runtime `VoxelModelId` is deterministically derived from the canonical source identity

#### Scenario: Published folder is proposed
- **WHEN** a production flow attempts to copy the model to `Voxel/Published/`
- **THEN** the target contract rejects that extra publication location

### Requirement: Game-local reusable content remains game authority
A game MAY maintain reusable poses, references, palettes, templates, presets, or conventions for its own models. Such content SHALL remain within the selected game project and SHALL NOT become a voxel-store production profile or implicit cross-game input.

#### Scenario: Shared palette is used by several models
- **WHEN** three models explicitly reference one game-local palette
- **THEN** the palette is a shared dependency inside that game project only

### Requirement: Canonical source path is the sole model identity authority
The factory SHALL derive `VoxelModelId` from one normalized extensionless canonical source path relative to the selected game project's `Voxel/` root. The target contract SHALL NOT require or accept separately authored `UnitRef`, `.unitref`, `ModelRef`, or numeric model-id authority.

#### Scenario: Same filename exists at two paths
- **WHEN** two authoritative source files share the same filename but have different canonical project-relative paths
- **THEN** they are distinct model identities and derive distinct `VoxelModelId` values

#### Scenario: Canonical source is moved or renamed
- **WHEN** the authoritative source path changes
- **THEN** the derived `VoxelModelId` intentionally changes and no alias sidecar silently preserves the old identity

#### Scenario: Identity sidecar is proposed
- **WHEN** production attempts to add `.unitref`, authored `ModelRef`, authored `UnitRef`, or a separately authored numeric model id
- **THEN** the target contract rejects that second identity authority

### Requirement: Factory output is deterministic over explicit inputs
For a model, the effective output SHALL depend only on its normalized canonical source identity, requirement, model source bytes, explicitly referenced game-local production inputs, accepted visual inputs, factory revision/configuration, and pinned Hero.Voxel revision. Unrelated Store or sibling-project content SHALL NOT affect the result.

#### Scenario: Effective inputs are unchanged
- **WHEN** the same effective input closure is built again
- **THEN** the factory resolves the same effective model and runtime artifacts

#### Scenario: Unrelated game-local file changes
- **WHEN** an unreferenced pose/reference/template changes
- **THEN** the model does not become stale solely from that unrelated change

### Requirement: Cross-game final-model reuse is not production authority
One game's built model SHALL NOT satisfy another game's production requirement by identity or shared authority. Copying/adapting content into another game is a new game-owned model decision.

#### Scenario: Two games need Doctor01
- **WHEN** both games require a model named `Doctor01`
- **THEN** each owns its own requirement/model folder and runtime identity independently
