# Spec Delta

## ADDED Requirements

### Requirement: Production visual authority lives in the game project
A model's Product Target, production references, palettes, and other visual inputs SHALL live in or be explicitly owned by the selected game project. Voxel-store SHALL NOT own reusable production style/reference content for consumer models after cutover.

#### Scenario: Core Raid uses a dungeon reference set
- **WHEN** several Core Raid models use the same visual references
- **THEN** those references are Core Raid-local production content

### Requirement: Game-local reusable visual content is explicit input
A game MAY reuse references, palettes, templates, or visual conventions among its own models. A model SHALL be affected only by the local resources it explicitly references or that the game contract deterministically pins.

#### Scenario: Shared local palette changes
- **WHEN** a model explicitly depends on a changed game-local palette
- **THEN** that model becomes stale

#### Scenario: Unused local reference changes
- **WHEN** an unrelated local reference changes
- **THEN** the model remains current

### Requirement: Voxel-store implementation resources are not production authority
Voxel-store MAY contain schemas, algorithms, tests, test fixtures, reviewer assets, or other implementation resources needed to operate the factory. Such resources SHALL NOT silently become consumer production references, style profiles, or cross-game model authority.

#### Scenario: Tool test fixture resembles a production model
- **WHEN** a factory test fixture is present
- **THEN** no game model may depend on it unless the game project explicitly owns a copied/adopted production input

### Requirement: Visual provenance records exact selected-project inputs
Accepted visual proof SHALL record the exact Product Target and concrete game-project inputs used by the model plus relevant factory/toolchain revision. It SHALL NOT depend on Store style-profile ids or purpose selectors.

#### Scenario: Exact referenced image changes
- **WHEN** one referenced image changes
- **THEN** only models whose provenance includes that image become stale

## REMOVED Requirements

### Requirement: Assets resolve reusable style authority independently of collections
**Reason**: Voxel-store no longer owns reusable production style authority.

**Migration**: Resolve exact visual inputs from the selected game project.

### Requirement: Low-resolution voxel style is the V1 reference-image authority
**Reason**: A Store-owned production style family would recreate cross-game content authority.

**Migration**: Any production style/reference guidance needed by a game is owned locally by that game.

### Requirement: Style authority is included in visual evidence provenance
**Reason**: Store style-family/profile ids are retired.

**Migration**: Record exact game-project inputs and factory/toolchain revision.

### Requirement: Style profiles specialize one reusable style family
**Reason**: Reusable style profiles are retired.

**Migration**: Use game-local explicit inputs/conventions.

### Requirement: Active style profiles resolve to concrete repository-owned references
**Reason**: Store profile routing is removed.

**Migration**: Resolve concrete references directly from the selected game project.
