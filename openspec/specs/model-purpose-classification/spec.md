# model-purpose-classification Specification

## Purpose
Defines reusable gameplay-purpose classification for voxel models so repository organization and presentation profiles reflect why an asset exists without coupling model identity to a specific game project.

## Requirements

### Requirement: Models declare one reusable purpose domain
Every active model SHALL declare exactly one Store-owned presentation domain from the current domain registry. The initial registry SHALL contain `combat`, `city`, `defense`, and `shared`; project names SHALL NOT be valid domain identities.

#### Scenario: Combat model declares reusable domain
- **WHEN** a reusable dungeon fighter is authored for combat presentation
- **THEN** its manifest declares `domain: combat` rather than a project name such as Core Raid

#### Scenario: Project name is used as domain
- **WHEN** an asset attempts to declare a consuming project name such as `core-raid`, `pvz`, or `city-builder` as Store domain authority
- **THEN** validation rejects that domain rather than making project ownership part of reusable model classification

### Requirement: Domain-local role describes reusable purpose
Every active model SHALL declare one role valid for its domain, and that role SHALL describe reusable presentation purpose rather than project-specific mechanics. Morphology SHALL remain the physical-shape classification independent from role.

#### Scenario: City citizen is classified
- **WHEN** a humanoid exists to present an ordinary city resident
- **THEN** its classification can resolve `domain: city`, a citizen role, and `morphology: humanoid` as separate authorities

#### Scenario: Same morphology has different purpose
- **WHEN** two humanoids serve city-civilian and combat-actor presentation respectively
- **THEN** they may share humanoid morphology while declaring different domain/role classification

### Requirement: Canonical organization follows domain role and morphology
An active model SHALL live at `Assets/Models/<Domain>/<Role>/<Morphology>/<ModelName>/`, with each classification segment matching manifest authority. Domain, role, and morphology SHALL NOT enter ModelKey, id, or UnitRef.

#### Scenario: Model path matches classification
- **WHEN** a combat actor humanoid named `BoneArcher01` is active
- **THEN** its repository path uses the matching combat/actor/humanoid classification hierarchy while its identity remains `model.bone-archer-01` / `voxel-store/model/bone-archer-01`

#### Scenario: Classification path drifts from manifest
- **WHEN** a model is stored beneath a domain, role, or morphology directory that disagrees with its manifest
- **THEN** validation fails before publication

### Requirement: Purpose selects explicit presentation profiles
Every active model SHALL declare a `style.profile` compatible with its domain/role. A model SHALL declare `interface.profile` only when it adopts a reusable physical-interface contract, while `poseProfile` remains the existing explicit reusable motion contract.

#### Scenario: City civilian resolves presentation contracts
- **WHEN** a city civilian is authored
- **THEN** its manifest resolves a city-compatible style profile and its explicit pose profile without inferring combat interfaces

#### Scenario: Model has no reusable interface contract
- **WHEN** a building, prop, creature, or other model has no applicable reusable physical-interface profile
- **THEN** it omits `interface.profile` and does not fabricate sockets or anchors

### Requirement: Purpose classification remains mechanics-neutral
Domain, role, style profile, interface profile, and pose profile SHALL describe reusable presentation contracts only. They SHALL NOT own damage, AI, balance, economy, progression, attack results, inventory occupancy, targeting, or other consuming-game mechanics.

#### Scenario: Combat domain is declared
- **WHEN** a model declares `domain: combat`
- **THEN** Store authority may select combat presentation contracts but does not infer damage, attack behavior, faction, AI, or balance

### Requirement: Cross-domain reuse does not create conditional model authority
A published model MAY satisfy multiple Collections when its geometry and presentation contracts are unchanged. If a new purpose requires different geometry, style profile, or physical-interface contract, the Store SHALL use a distinct model variant rather than conditional per-game behavior inside one asset.

#### Scenario: Same model is reusable by two Collections
- **WHEN** two Collections can consume the same published geometry, style, pose, and interface contracts
- **THEN** both may select the same model identity without duplicating it

#### Scenario: Defense presentation needs different silhouette or sockets
- **WHEN** a defense use requires a materially different silhouette, style profile, or physical-interface contract from an existing combat model
- **THEN** the Store requires a distinct model variant rather than adding game-dependent branches to the original model
