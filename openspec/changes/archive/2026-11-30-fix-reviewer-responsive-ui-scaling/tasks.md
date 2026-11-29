# Tasks

## 1. Canonical screen-relative panel scaling

- [x] 1.1 Update `RuntimeModelReviewerPanelSettings.asset` to `ScaleWithScreenSize`, reference resolution `800 x 800`, and `Expand`; add/extend Editor coverage that loads the persisted asset and verifies those exact settings.
- [x] 1.2 Make `RuntimeModelReviewerSceneAuthoring.EnsureShellScene()` enforce the same canonical PanelSettings fields for existing or newly created assets; verify an Editor test exercises authoring/regeneration and confirms the persisted settings cannot drift back to DPI-based scaling.

## 2. Responsive deck and safe-area layout

- [x] 2.1 Replace bottom-only safe-area conversion in `RuntimeModelReviewerController` with four-edge screen-to-panel inset mapping and runtime geometry-change detection; verify runtime tests cover zero, asymmetric, portrait, landscape, and rotated safe-area inputs without changing reviewer state.
- [x] 2.2 Constrain `RuntimeModelReviewer.uss` so the existing bottom interaction deck remains compact and centered, including an approximately 760-unit maximum width while preserving wrapped secondary controls; verify reviewer UI tests cover representative portrait and landscape logical panel sizes and enforce the 40% usable-height deck budget plus unobscured viewport status.
- [x] 2.3 Preserve the existing UXML control hierarchy, model/pose navigation, camera gesture ownership, game-stage/reference behavior, and no-implicit-APK rule; verify existing UXML/editor tests still find every explicit action inside the bottom deck and no duplicate portrait/landscape UI tree is introduced.

## 3. Integration verification

- [x] 3.1 Run the affected reviewer EditMode/runtime test assemblies and `openspec validate fix-reviewer-responsive-ui-scaling --strict`; verify all pass with no Hero Studio provider or Store model/pose changes.
- [x] 3.2 Run the runtime reviewer Play Mode proof when the current Unity editor/project state permits it and verify the responsive panel initializes without layout/proof regression; do not build an Android APK unless explicitly requested.
