# Spec Delta

## REMOVED Requirements

### Requirement: Models declare one reusable purpose domain
**Reason**: Voxel-store no longer owns production models or cross-game reusable model taxonomy.

**Migration**: The selected game project owns an explicit model requirement and model folder.

### Requirement: Domain-local role describes reusable purpose
**Reason**: Reusable Store role classification is not production authority.

**Migration**: Keep any game-specific semantics in the game project when that game needs them.

### Requirement: Canonical organization follows domain role and morphology
**Reason**: Canonical production organization is now `<GameProject>/Voxel/Models/<ModelName>/`.

**Migration**: Move surviving models only to explicitly approved game projects; do not translate classification into ownership.

### Requirement: Purpose selects explicit presentation profiles
**Reason**: Store-owned style/interface/pose profile routing is retired.

**Migration**: Resolve concrete production requirements and explicit game-local inputs directly from the selected game project.

### Requirement: Purpose classification remains mechanics-neutral
**Reason**: The classification layer is removed.

**Migration**: Keep gameplay mechanics in the game and keep voxel production requirements focused on presentation/runtime model output.

### Requirement: Cross-domain reuse does not create conditional model authority
**Reason**: Cross-game final-model reuse is not a production goal.

**Migration**: Each game project owns independent models and any local reusable inputs it chooses.
