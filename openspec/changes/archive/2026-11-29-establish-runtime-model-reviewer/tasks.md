# Tasks

## 1. Adopt the published Hero Camera capability without invalidating voxel proof

- [x] 1.1 Compare the current `Dependencies/hero-studio` snapshot against the published `dd4993e3` snapshot for every lock-owned Hero.Voxel workflow/provider input, verify the target contains `Hero.Camera.Control.Runtime.Unity.OrbitCameraControl`, and record a byte/fingerprint equivalence result; continue as a camera-only adoption only when the Hero.Voxel contract is unchanged, otherwise stop and route the provider change through the existing proof-upgrade workflow.
- [x] 1.2 Advance the complete repository-owned Hero Studio dependency snapshot only after 1.1 passes, keep existing Hero.Voxel proof/approval identity unchanged only under that proven equivalence, run provider bootstrap/Tool verification, and verify current Store validation remains healthy with no bulk proof JSON rewrite.

## 2. Build the private runtime reviewer model/session layer

- [x] 2.1 Add a Player-compatible `VoxelStore.Preview.Runtime` assembly plus runtime review-catalog types that serialize exact baked assembly/animation references, Tool-planned clips with loop flags, model identity/kind, and deterministic mounted-equipment references; verify runtime assembly compilation contains no `UnityEditor` or `AssetDatabase` dependency and catalog validation tests reject missing/ambiguous references.
- [x] 2.2 Implement one current-subject runtime session that directly owns a Hero.Voxel `VoxelRenderWorld`, root/standalone render instance, optional `VoxelActorInstance`, attachment bindings, and canonical model tracks without publishing a reusable voxel API; verify runtime tests cover avatar + mounted equipment, isolated equipment, disposal/replacement, exact authored clip selection, Actor refresh, bounds, and zero pair-specific correction transforms.
- [x] 2.3 Implement deterministic model/clip navigation and independent `Autoplay Clips` / `Auto Next Model` state over the catalog order; verify tests cover ↑/↓ model navigation, ←/→ clip navigation, ~2-cycle looping progression, one-shot + ~0.4 s terminal hold, last-clip behavior with auto-next on/off, and manual camera interaction leaving autoplay state unchanged.
- [x] 2.4 Add bounded current-motion-envelope calculation for reviewer fitting using provider world bounds sampled from the selected exact clip, and verify tests show model changes request auto-fit, clip-only changes do not request fit, and explicit Fit can recompute the envelope without mutating Store/proof state.

## 3. Add the UI Toolkit portrait reviewer and Hero Camera composition

- [x] 3.1 Add one authored runtime reviewer shell scene with Camera, `UIDocument`, `OrbitCameraControl`, reviewer bootstrap/controller, and no serialized model content; verify a Play Mode test loads the scene, realizes the prepared subject dynamically, and confirms the subject transform remains stationary while Hero Camera changes view state.
- [x] 3.2 Add one UI Toolkit UXML/USS reviewer HUD exposing model/clip identity and previous/next controls, `Autoplay Clips`, `Auto Next Model`, Perspective/Orthographic, Fit, and Mounted/Isolated context where applicable; verify runtime/UI tests invoke every required action without Editor-only APIs and keyboard shortcuts map ↑/↓ to models and ←/→ to clips.
- [x] 3.3 Compose camera interaction only through Hero Camera normalized input: one-pointer orbit, desktop/touch pan, pinch/wheel zoom, projection switching, Fit, and double-tap Fit; verify Play Mode tests cover perspective↔orthographic framing preservation, new-model auto-fit, clip camera preservation, manual fit, and no raw reviewer orbit/pan/zoom implementation.
- [x] 3.4 Exercise mounted avatar and isolated equipment review in the real Play Mode scene with autoplay enabled, change model/clip/projection while running, and verify render submission, attachment composition, track advancement, camera control, and UI remain usable together through the same runtime code path.

## 4. Prepare Editor launch/build orchestration and protect existing proof paths

- [x] 4.1 Add Editor preparation that derives the ignored runtime review catalog from current `PreviewPlanContract` + baked assets, preserving exact planned clip order/loop flags and deterministic equipment choices; verify Editor tests rebuild the catalog from current published state and stale derived reviewer data cannot survive a changed plan.
- [x] 4.2 Add an explicit `Voxel Store/Open Model Reviewer` Play Mode launch path that bakes/prepares current published content and opens the reviewer shell while leaving `Voxel Store/Refresh Preview Grid` behavior unchanged; verify both launch paths independently realize their intended surfaces and the existing provider Runtime Inspector delegation remains canonical for the grid.
- [x] 4.3 Add an explicit reviewer Player-build preparation/command surface that includes the reviewer scene/catalog and is Android-compatible but never runs from ordinary refresh, Tool verification, or capture commands; verify Unity Player compilation/platform checks pass without starting an APK build unless separately requested.
- [x] 4.4 Update `WORKFLOW.md` and focused preview documentation to describe the reviewer as additive non-authoritative tooling, Hero Camera ownership, autoplay/camera rules, Editor-vs-runtime boundaries, and explicit APK policy; verify documentation keeps existing `tools/capture-game-view.ps1 -Scenario avatar-motion-gallery` and canonical grid proof authority unchanged.
- [x] 4.5 Run focused runtime/Editor/Play Mode reviewer tests, existing preview-grid regression tests, applicable Tool/Store validation, strict `openspec validate establish-runtime-model-reviewer --strict`, and `git diff --check`; verify all pass while the pre-existing completed `establish-animation-profile-resolution-workflow` working-tree changes remain preserved and unmodified.

## Workflow follow-up

- Sync the new `runtime-model-reviewer` capability and the modified `unity-baked-preview` requirements after implementation/verification.
- Archive this change only after runtime reviewer Play Mode proof and all existing preview/proof regressions pass.
- Build/run an Android APK only on an explicit user request; APK proof is not an implicit completion requirement for this Apply.
