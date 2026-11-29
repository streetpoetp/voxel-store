# Tasks

## 1. Establish one canonical preview shell and content manifest

- [x] 1.1 Generalize the derived runtime reviewer catalog/preparation/path naming into a Voxel Preview catalog consumed by both modes, preserving model ids, exact planned poses, mounted-equipment bindings, and holder data; verify catalog/preparation Editor and runtime tests pass with the same current published model count and provider asset bindings.
- [x] 1.2 Converge the serialized preview scenes onto one canonical `VoxelPreview.unity` shell by retaining the existing runtime reviewer infrastructure and retiring the separate empty grid/reviewer scene identities; verify scene-authoring tests find exactly one preview camera, render world, UI document, game stage, and spatial reference with no serialized model content.
- [x] 1.3 Generalize reviewer-owned game-stage, spatial-reference, and camera-default ownership into preview-owned shared environment components; verify existing hard-shadow, Y=0 ground, reference-axis, projection, and fit-exclusion tests pass under the generalized names.

## 2. Split content presentation into Grid and Focus presenters

- [x] 2.1 Extract focused model realization, mounted/isolated composition, pose selection/autoplay, focused measurements, and motion-envelope behavior behind a Focus presenter without changing existing focused-review behavior; verify the existing focused reviewer runtime tests remain green against the presenter boundary.
- [x] 2.2 Move deterministic all-model realization from `PreviewGridRuntimeBuilder` behind a Grid presenter that consumes the shared preview catalog and shared `VoxelRenderWorld`, maps every live body/carried/standalone provider instance to its owning grid-entry model id, and exposes combined model bounds; verify grid layout, carried-equipment, non-overlap, instance-count, and no-selection-host/collider tests pass.
- [x] 2.3 Introduce transient preview state and one preview controller with `Grid` and `Focus` modes, preserving selected model identity across presenter disposal/rebuild while keeping provider handles/tracks out of application state; verify runtime tests cover Grid -> Focus -> Grid, selected-id preservation, presenter disposal, and state reset on preview shutdown.

## 3. Unify camera interaction and runtime Grid selection

- [x] 3.1 Make the shared runtime Camera + Hero `OrbitCameraControl` authoritative in both modes, remove Grid's primary Scene View framing path, and fit Grid from combined content bounds while Focus continues to fit focused content bounds; verify camera tests cover common initial orientation/projection, Grid fit, Focus fit, projection switching, and exclusion of stage/reference geometry.
- [x] 3.2 Add Grid runtime selection using camera screen rays plus provider `VoxelRenderWorld.RaycastDynamic`, with low-movement click/tap selection and double-click/double-tap or explicit Focus activation; verify tests prove no colliders/selection hosts are introduced, camera drag/pan/pinch does not select, carried equipment maps to its avatar grid entry, and standalone equipment maps to itself.
- [x] 3.3 Preserve provider Runtime Inspector as an Editor-only adapter over the unified live world rather than preview authority; verify Editor tests can still open/browse provider inspection while runtime Grid -> Focus selection works without the Inspector or Scene View.

## 4. Merge the UI and launch workflow

- [x] 4.1 Replace separate reviewer/grid presentation surfaces with one responsive UI Toolkit shell containing common viewport controls plus mode-specific Grid and Focus sections; verify UI tests find one UIDocument/input surface, Grid exposes selected-model/Focus actions, Focus exposes model/pose/context/autoplay/Grid-back actions, and existing DPI/safe-area/deck-budget tests remain green.
- [x] 4.2 Change preview launch/preparation orchestration so the normal preview command prepares the shared catalog, opens the canonical scene, and enters Grid mode by default while explicit review Player builds use the same scene/catalog; verify Editor command tests prove no ordinary preview/proof path builds an APK and no runtime path calls Editor-only `PreviewPlanClient`.
- [x] 4.3 Remove stale separate-scene paths, duplicated Scene View camera constants/framing code, obsolete reviewer-only/grid-only launch state, and retired component names after all callers migrate; verify repository search and Editor tests find no active references to the old scene identities or duplicate preview camera/environment authority.

## 5. Cross-mode integration proof

- [x] 5.1 Extend the canonical runtime grid proof to verify one preview world/camera/stage/reference, deterministic Grid content, provider-backed ray selection, and Grid -> Focus -> Grid identity preservation in the unified scene; verify the proof emits its pass marker and report with zero overlaps, zero selection hosts/colliders, and the expected render-instance counts.
- [x] 5.2 Run the focused graphical Play Mode proof through Focus mode of the same canonical scene and verify pose navigation, responsive UI, reference behavior, runtime camera, ground/light, and measurable hard-shadow evidence still pass without a second reviewer scene.
- [x] 5.3 Run affected Editor/runtime test assemblies, `openspec validate unify-voxel-preview-application --strict`, and `git diff --check`; verify all are green and confirm no Store authoring/model/pose changes, provider implementation changes, or APK build occurred.
