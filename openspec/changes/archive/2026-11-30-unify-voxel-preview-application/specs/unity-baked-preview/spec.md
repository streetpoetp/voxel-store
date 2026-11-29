# Spec Delta

## ADDED Requirements

### Requirement: Canonical preview opens in Grid mode and drills into Focus
The canonical Voxel Preview SHALL open in Grid mode by default, present all current published models for comparison, and allow a selected rendered model to become the Focus-mode subject without launching a second preview application.

#### Scenario: Developer opens the canonical preview
- **WHEN** the canonical preview is launched from current published state
- **THEN** one runtime preview world opens in Grid mode with all current published models arranged deterministically

#### Scenario: Rendered model is selected
- **WHEN** the user selects a visible grid model through provider-backed runtime hit testing or provider inspection
- **THEN** that model becomes the preview's selected model without adding a collider or serialized selection-host object

#### Scenario: Selected model is activated
- **WHEN** the user double-clicks, double-taps, or invokes Focus for the selected model
- **THEN** the same preview application enters Focus mode for that model rather than opening a separate reviewer scene

### Requirement: Grid uses the canonical runtime preview camera and environment
Grid mode SHALL render through the same runtime camera, ground, lighting, shadow, background, and spatial-reference conventions used by Focus mode while fitting the combined model bounds rather than any stage or overlay geometry.

#### Scenario: Grid is fitted
- **WHEN** Grid mode is created or explicitly fitted
- **THEN** camera framing is derived from the combined model bounds and excludes game-stage, lighting-helper, and reference-overlay geometry

#### Scenario: Grid is reviewed on device
- **WHEN** the same preview runs in an explicitly built Player
- **THEN** Grid uses the same runtime camera interaction model and visual environment as Editor Play Mode rather than depending on Scene View

## MODIFIED Requirements

### Requirement: Preview remains Editor-only
Bake/discovery orchestration, validation, provider inspection integration, and capture proof SHALL remain Editor-owned and non-authoritative. The unified Voxel Preview MAY additionally run as an explicitly launched review Player with Grid and Focus modes over derived baked content, but SHALL NOT introduce production-game runtime authority, gameplay semantics, or persistent Store state.

#### Scenario: Developer inspects a baked unit
- **WHEN** a developer selects or previews a baked assembly or animation directly outside the unified runtime preview
- **THEN** existing Hero.Voxel Editor preview and Scene Debug behavior can be used without adding gameplay semantics or store-owned production runtime authority

#### Scenario: Grid is generated
- **WHEN** the unified preview realizes Grid mode during Play Mode
- **THEN** its provider runtime objects remain disposable review state and are not treated as production runtime content or serialized scene authority

#### Scenario: Proof requires Play Mode execution
- **WHEN** a registered capture scenario or the unified preview enters Play Mode to exercise the real provider runtime
- **THEN** Editor or capture orchestration drives Hero Studio directly and does not depend on Voxel Preview application state as proof authority

#### Scenario: Focused reviewer is built
- **WHEN** an explicit Voxel Preview Player build is requested
- **THEN** the resulting Player contains only review-time Grid/Focus behavior over derived preview content and does not become a production game runtime, Store authority, or implicit output of ordinary preview/proof flows

### Requirement: Canonical interactive grid runs through Play Mode Hero.Voxel runtime
The canonical all-model Grid mode SHALL realize current baked content through pinned Hero.Voxel render and Actor runtime in the unified Voxel Preview, use the shared runtime camera/environment, and retain provider-owned runtime inspection for animation controls instead of rebuilding the grid through Scene Debug.

#### Scenario: Developer refreshes the interactive grid
- **WHEN** Voxel Store/Refresh Preview Grid completes baking from current published state
- **THEN** the unified preview opens its disposable shell, enters Play Mode in Grid mode, and realizes the grid through a provider VoxelRenderWorld

#### Scenario: Avatar entry carries equipment
- **WHEN** an avatar grid entry is assigned deterministic carried equipment
- **THEN** the avatar and equipment are composed through one existing VoxelActorInstance using the authored avatar socket and equipment Mount frame

#### Scenario: Developer selects a runtime grid host
- **WHEN** a developer previously relied on a per-model hierarchy selection host
- **THEN** Grid contains no such host and rendered-model selection uses the live provider render world or provider Inspector

#### Scenario: Developer selects a rendered grid model
- **WHEN** a developer picks or browses an avatar, carried equipment, or standalone equipment
- **THEN** provider-backed selection identifies the real render instance and the grid owner preserves its model identity for inspection or Focus transition without a store-owned playback abstraction

#### Scenario: Play Mode ends
- **WHEN** the Editor leaves Play Mode
- **THEN** runtime preview instances and actors are disposed and preview authority is revoked without being serialized as current preview or store authority

#### Scenario: Required provider inspection capability is unavailable
- **WHEN** the pinned Hero Studio provider cannot supply required Play Mode rendering, inspection, or runtime hit-testing behavior
- **THEN** canonical preview launch fails clearly rather than restoring selection hosts, colliders, or Scene Debug as a second grid runtime

### Requirement: Preview proof exposes no voxel-store runtime surface
The Unity preview SHALL NOT publish a reusable voxel-store runtime API, voxel runtime model, gameplay playback abstraction, actor/presenter wrapper, streaming abstraction, pool, or duplicated model-frame/motion convention. A private runtime assembly MAY exist only to host the unified Voxel Preview application and SHALL consume pinned Hero Studio capabilities directly.

#### Scenario: Preview assemblies are inspected
- **WHEN** the Unity preview project is refreshed after this change
- **THEN** any non-Editor voxel-store assembly is limited to the unified review application and exposes no reusable game/client voxel API or alternate provider abstraction

#### Scenario: A proof needs voxel execution
- **WHEN** a store-specific proof needs rendering, animation, actor composition, attachment mutation, streaming, pooling, or picking
- **THEN** the proof consumes the pinned Hero Studio capability directly instead of using the Voxel Preview runtime as a reusable proof/provider abstraction

#### Scenario: Reviewer needs voxel execution
- **WHEN** Grid or Focus presents, animates, or selects voxel content
- **THEN** the preview invokes pinned Hero Studio public runtime surfaces directly and owns only transient review selection, layout, sequencing, UI, camera composition, and mode state
