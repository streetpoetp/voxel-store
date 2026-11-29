# Design

## Context

See proposal.md for motivation. Today the all-model grid and focused reviewer are separate applications:

- Grid is Editor-orchestrated, builds transient content from `PreviewPlanClient`, renders through a provider `VoxelRenderWorld`, frames Unity Scene View, and opens the provider Runtime Inspector.
- Focused review uses a derived runtime catalog, a serialized runtime scene, UI Toolkit, one runtime Camera with Hero `OrbitCameraControl`, a game stage, spatial reference, pose navigation, and optional Player execution.
- Both already consume the same baked Hero.Voxel assets. The reviewer catalog already contains every current model plus pose and composition information, so it can serve both modes.
- Hero.Voxel exposes public runtime ray picking through `VoxelRenderWorld.RaycastDynamic`; Grid therefore does not need colliders or selection-host GameObjects.

The existing authority boundary remains: voxel-store owns transient review application state and content choices; Hero Studio owns rendering, actor composition, animation tracks, camera behavior, and voxel hit testing.

## Goals / Non-Goals

**Goals:**
- Replace the two preview applications/scenes with one Voxel Preview runtime application.
- Make Grid the default catalog view and Focus the drill-down view.
- Share one preview world, runtime camera, stage, spatial-reference contract, and UI shell across both modes.
- Preserve specialized Grid and Focus presenters with small mode-specific responsibilities.
- Use one derived runtime catalog as the content manifest for Editor Play Mode and explicit Player review.
- Support runtime Grid selection without colliders by using provider voxel ray picking.
- Preserve provider Runtime Inspector as optional Editor integration, not preview authority.
- Remove duplicated Scene View camera/framing conventions.

**Non-Goals:**
- Create a reusable voxel-store game/runtime API.
- Replace Hero Camera, Hero.Voxel rendering, provider inspection, actor composition, or pose playback.
- Add gameplay semantics, persistent selection, publication state, or Store mutation.
- Make proof/capture depend on Voxel Preview application state.
- Build an Android APK during ordinary implementation or validation.

## Decisions

### 1. One canonical scene and one preview controller

Converge the serialized reviewer scene into one canonical `VoxelPreview.unity` shell and retire the separate empty grid scene and reviewer scene identity.

The shell owns only shared runtime infrastructure:
- one `VoxelRenderWorld`;
- one runtime Camera + Hero `OrbitCameraControl`;
- one preview game stage;
- one spatial-reference component;
- one UI Toolkit document;
- one `VoxelPreviewController`.

The controller owns transient application state and delegates content realization to the active presenter. It does not own Hero.Voxel internals.

Alternative: keep two scenes while sharing environment components. Rejected because it preserves duplicated lifecycle, launch, camera, and UI state and does not satisfy the user's one-preview workflow.

### 2. One derived catalog is the runtime content manifest

Generalize `RuntimeModelReviewerCatalog` into a preview-owned catalog used by both modes. Editor preparation continues to derive it from the current preview plan and baked provider assets.

The catalog contains:
- stable model identity and kind;
- assembly/animation assets;
- exact planned poses;
- deterministic mounted-equipment bindings;
- holder information required for mounted equipment review.

Grid must not call Editor-only `PreviewPlanClient` at runtime. Editor orchestration prepares the catalog before entering Play Mode; explicit Player review consumes the same derived catalog.

Alternative: maintain a separate grid plan and reviewer catalog. Rejected because it duplicates model identity/composition inputs and prevents one runtime application from being Player-capable.

### 3. Shared application state is small and semantic

Introduce transient preview state containing only application-level review intent:

```text
mode = Grid | Focus
selectedModelId
selectedPoseName
reviewContext
referenceVisible
autoplay settings
projection/camera preferences
```

Do not store render handles, actor bindings, tracks, or model transforms in application state.

Grid -> Focus:
1. preserve selected model id;
2. dispose Grid-presenter content;
3. build Focus-presenter content from the catalog;
4. refit the shared camera to focused bounds while preserving projection/orbit convention.

Focus -> Grid:
1. dispose Focus-presenter content;
2. rebuild Grid-presenter content;
3. restore selected model id;
4. refit the shared camera to combined grid bounds.

Alternative: physically move the selected Grid instance into the center. Rejected because it couples mode transition to mutable render topology and makes restoration fragile.

### 4. Keep GridPresenter and FocusPresenter separate

`GridPresenter` owns:
- deterministic all-model layout;
- avatar/equipment composition used by the grid;
- mapping live provider instances to grid-entry model ids;
- combined content bounds;
- provider playback delegation for grid tracks.

`FocusPresenter` owns:
- one focused model/composition;
- focused pose track selection and autoplay;
- mounted/isolated context;
- focused measurements and motion envelope.

Both consume the same catalog and shared `VoxelRenderWorld`. Neither owns camera, stage, reference, or UI shell.

Alternative: one presenter with mode branches throughout. Rejected because Grid and Focus have fundamentally different layout/lifecycle responsibilities.

### 5. Runtime Grid selection uses provider voxel ray picking

The shared runtime Camera produces a screen ray. Grid selection calls public `VoxelRenderWorld.RaycastDynamic` and asks `GridPresenter` to map the hit `VoxelRenderInstance` to its grid entry.

No colliders or selection hosts are added.

For composed avatar entries, body and carried-equipment instances map to the avatar grid entry. Standalone equipment maps to its own entry. Thus clicking carried equipment on an avatar selects that avatar cell, while the standalone equipment cell remains independently selectable.

Interaction contract:
- tap/click selects the grid entry;
- double-tap/double-click, or explicit Focus action, enters Focus for the selected entry;
- camera drag/pan/pinch/wheel gestures do not trigger selection.

Provider Runtime Inspector remains available in Editor and may independently browse/control live tracks. It is not required for Grid -> Focus selection and does not become preview state authority.

Alternative: add colliders or per-entry selection GameObjects. Rejected because provider render-world ray picking already supplies the required capability and existing specs prohibit selection hosts.

### 6. One runtime camera serves both modes

Retire Grid's Scene View framing as the primary preview camera.

The shared runtime camera uses the same canonical defaults in both modes:
- orthographic default;
- common yaw/pitch convention;
- common background;
- common projection switching and fit policy;
- Hero `OrbitCameraControl` for desktop/mobile interaction.

Grid Fit uses combined Grid-presenter content bounds.
Focus Fit uses focused composition/motion bounds.
Game-stage and reference-overlay geometry never contribute to fit bounds.

Editor Scene View remains optional debugging tooling only.

### 7. Generalize reviewer environment components into preview environment components

Converge reviewer-specific names/ownership:
- `RuntimeReviewerGameStage` -> preview-owned game stage;
- reviewer spatial reference -> preview-owned spatial reference;
- reviewer camera defaults -> preview camera configuration/framing authority.

The game stage is always on and owns:
- canonical world `Y=0` ground;
- stable key light and hard shadows;
- ambient/background presentation.

The reference overlay is independently toggleable and owns:
- measurement grid;
- ruler;
- orientation axes/compass;
- focused/grid measurement presentation.

Grid configures stage/reference extent from combined grid bounds. Focus configures them from focused content/reference metrics.

### 8. One responsive UI shell with mode-specific sections

Use one UI Toolkit document and PanelSettings.

Common shell owns:
- viewport/input surface;
- mode indicator;
- selected-model state;
- Reference and Fit actions;
- safe-area and responsive layout.

Grid section owns only Grid-relevant controls, such as selected model and Focus action.

Focus section owns model/pose navigation, context, projection, autoplay, and Grid/back action.

Mode switches toggle sections; they do not create a second UIDocument or camera input surface.

### 9. Editor orchestration remains outside runtime authority

Editor commands continue to:
1. load current preview plan;
2. bake/validate;
3. rebuild the derived preview catalog;
4. open the canonical preview scene;
5. request initial mode (normally Grid);
6. enter Play Mode.

The provider Runtime Inspector may be opened automatically in Editor after Grid realization, preserving the current inspection workflow.

Runtime code consumes only the prepared catalog and provider runtime APIs. Capture/proof continues to drive Hero Studio directly where the existing specs require it.

### 10. Converge proof around one application while retaining provider-boundary checks

Update the Grid proof to verify:
- canonical scene starts in Grid;
- one world/camera/stage/reference exists;
- grid instances do not overlap;
- no colliders/selection hosts exist;
- provider ray picking resolves the intended entry;
- shared camera fits combined model bounds;
- Grid -> Focus -> Grid preserves selected identity.

Update focused proof to run Focus mode inside the same scene and retain:
- pose navigation/autoplay assertions;
- game-stage shadow evidence;
- reference behavior;
- camera/framing behavior;
- responsive UI behavior.

Proofs must not build an APK unless explicitly requested.

## Risks / Trade-offs

- **Risk: Grid runtime catalog increases Player payload** -> The reviewer already prepares a catalog containing all current models; reuse it rather than creating another asset graph.
- **Risk: camera gestures conflict with click selection** -> Treat selection as a completed low-movement pointer gesture and keep Hero Camera responsible for drag/pan/pinch/wheel.
- **Risk: hit on mounted equipment chooses an unexpected model** -> GridPresenter explicitly maps every instance in one composed grid entry to that entry's model id.
- **Risk: rebuilding presenters causes transient allocation cost** -> This is inspection tooling; deterministic/simple lifecycle is preferred over complex instance migration. Reuse provider pooling only if already available without new voxel-store abstractions.
- **Risk: Editor provider Inspector and preview selection diverge** -> They are intentionally independent inspection surfaces; runtime selected model remains preview authority.
- **Risk: scene/path rename breaks tooling** -> Centralize canonical preview paths first, migrate commands/tests/proofs together, and remove stale scene references before completion.

## Migration Plan

1. Generalize the catalog/path/environment names without changing behavior and establish the canonical `VoxelPreview.unity` scene.
2. Extract Focus behavior behind `FocusPresenter` while keeping existing focused tests green.
3. Move Grid realization behind `GridPresenter` using the shared catalog and `VoxelRenderWorld`.
4. Introduce shared preview state/controller and Grid/Focus mode transitions.
5. Move Grid from Scene View framing to the shared runtime Camera/Hero Camera.
6. Add provider raycast-based Grid selection and Focus transition.
7. Merge UI into one mode-aware shell and preserve responsive/safe-area behavior.
8. Converge Grid and Focus proofs on the single scene.
9. Remove obsolete grid shell/reviewer scene, duplicated Scene View camera framing, and stale commands/names.
10. Run focused Editor/runtime/Play Mode proofs. Do not build APK unless explicitly requested.

Rollback is a source revert: all new state is transient and all catalog/scene artifacts are derived review tooling, so no Store data migration is involved.
