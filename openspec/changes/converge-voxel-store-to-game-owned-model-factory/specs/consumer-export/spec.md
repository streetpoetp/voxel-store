# Spec Delta

## ADDED Requirements

### Requirement: Steady-state production has no voxel-store consumer export boundary
The selected GameRoot SHALL already own requirement, source, generated model artifacts, and proof. Voxel-store SHALL operate in place and SHALL NOT copy a published package or `.unitref` into the game during normal production.

#### Scenario: Model becomes ready
- **WHEN** generation/proof succeed
- **THEN** the game-owned model folder already contains the current generated interchange artifacts

### Requirement: Generated model artifacts stay in their model folder
The model's `<ModelName>.generated.vox` and optional generated animation manifest SHALL remain under `Voxel/Models/<ModelName>/`.

#### Scenario: Several models are ready
- **WHEN** a game owns several models
- **THEN** each model's generated interchange artifacts remain under its own model directory

### Requirement: Unity import/bake is a derived consumer projection
Hero.Voxel SHALL consume the game-owned generated model artifact plus canonical source identity and produce disposable Unity assembly/animation assets under the game Unity project. This derived bake is not a voxel-store export and is not source authority.

#### Scenario: Consumer Unity assets are missing
- **WHEN** the import/bake pipeline runs
- **THEN** it recreates them from current game-owned model artifacts and provider revision

### Requirement: Game Config receives derived model ids without authored ref duplication
A generated consumer model index/code projection SHALL map discovered model names/keys to canonical-source-derived `VoxelModelId` values. Game Config SHALL consume that projection or the derived id, not manually duplicate UnitRef/ModelRef/source-identity strings.

#### Scenario: PVZ config uses Walker
- **WHEN** Walker's canonical source exists
- **THEN** generated consumer projection supplies Walker's `VoxelModelId` to Config/runtime without a hand-authored ref string

### Requirement: Legacy cross-repository copying is migration only
Tooling MAY copy legacy Store content into an explicitly approved GameRoot during cutover, but that copying SHALL not remain the steady-state contract.

#### Scenario: Legacy model is adopted
- **WHEN** Store-owned source/reference/proof is copied into an approved destination GameRoot
- **THEN** later normal production rebuilds in place inside that GameRoot without a Store export step

## REMOVED Requirements

### Requirement: Consumer package preserves stable UnitRef identity
**Reason**: There is no separate consumer package or UnitRef authority.

**Migration**: Derive id from canonical source identity and regenerate consumer projection.

### Requirement: Consumer model export is flat
**Reason**: Flat Store export is replaced by in-place game-owned model folders plus derived Unity bake.

**Migration**: Keep generated interchange artifacts with the model and derive Unity assets separately.
