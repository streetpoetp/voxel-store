# Spec Delta

## MODIFIED Requirements

### Requirement: Preview remains Editor-only
The canonical all-model grid, bake/discovery orchestration, validation, and capture proof SHALL remain Editor-owned and non-authoritative. The preview project MAY additionally host an explicitly launched focused reviewer Player that consumes derived baked content for human inspection, but SHALL NOT introduce production-game runtime authority, gameplay semantics, or persistent Store state.

#### Scenario: Developer inspects a baked unit
- **WHEN** a developer selects or previews a baked assembly or animation directly outside the runtime grid
- **THEN** existing Hero.Voxel Editor preview and Scene Debug behavior can be used without adding gameplay semantics or store-owned production runtime authority

#### Scenario: Grid is generated
- **WHEN** the all-units grid is realized during Play Mode
- **THEN** its provider runtime objects remain disposable Editor review state and are not treated as production runtime content or serialized scene authority

#### Scenario: Proof requires Play Mode execution
- **WHEN** a registered capture scenario or the canonical interactive grid enters Play Mode to exercise the real provider runtime
- **THEN** Editor or capture orchestration drives Hero Studio directly and does not depend on the focused reviewer runtime as proof authority

#### Scenario: Focused reviewer is built
- **WHEN** an explicit reviewer Player build is requested
- **THEN** the resulting Player contains only review-time runtime behavior over derived preview content and does not become a production game runtime, Store authority, or implicit output of ordinary preview/proof flows

### Requirement: Preview proof exposes no voxel-store runtime surface
The Unity preview SHALL NOT publish a reusable voxel-store runtime API, voxel runtime model, gameplay playback abstraction, actor/presenter wrapper, streaming abstraction, pool, or duplicated model-frame/motion convention. A private runtime assembly MAY exist only to host the focused review application and SHALL consume pinned Hero Studio render, Actor, animation, and camera capabilities directly.

#### Scenario: Preview assemblies are inspected
- **WHEN** the Unity preview project is refreshed after this change
- **THEN** any non-Editor voxel-store assembly is limited to the focused review application and exposes no reusable game/client voxel API or alternate provider abstraction

#### Scenario: A proof needs voxel execution
- **WHEN** a store-specific proof needs rendering, animation, actor composition, attachment mutation, streaming, or pooling
- **THEN** the proof consumes the pinned Hero Studio capability directly instead of using the focused reviewer runtime as a reusable proof/provider abstraction

#### Scenario: Reviewer needs voxel execution
- **WHEN** the focused reviewer presents or animates a subject
- **THEN** it invokes pinned Hero Studio public render/Actor/animation surfaces directly and owns only transient review selection, sequencing, UI, and camera composition

### Requirement: Baked animation inspection uses provider Editor capability
Interactive animation inspection SHALL continue to use provider-owned model tracks and authored clip inventory. Direct baked-asset/Edit Mode inspection MAY use provider asset or Scene Debug tooling, the canonical all-model Play Mode grid SHALL use provider runtime inspection, and the focused reviewer SHALL sequence exact Tool-planned clips over the same provider tracks without defining a second motion vocabulary or animation engine.

#### Scenario: Developer inspects authored variants
- **WHEN** a realized grid model's baked animation contains baseline and variant clips
- **THEN** provider runtime inspection exposes the model's actual authored clip inventory and supports selecting or scrubbing those clips through its canonical track without a store-maintained motion list

#### Scenario: Developer inspects a baked asset directly in Edit Mode
- **WHEN** a developer opens a baked assembly or animation outside the canonical runtime grid
- **THEN** existing Hero.Voxel asset Inspector or Scene Debug behavior remains available as separate provider tooling

#### Scenario: Baked clip inventory changes
- **WHEN** rebaking adds or removes authored clips
- **THEN** both provider runtime inspection and the focused reviewer reflect the current Tool-planned/baked clip inventory without adding a local semantic candidate-resolution engine

#### Scenario: Focused reviewer advances a clip
- **WHEN** manual navigation or autoplay selects the next exact planned clip
- **THEN** the reviewer switches the current provider model track to that authored clip and does not synthesize, rename, or reinterpret its motion semantics
