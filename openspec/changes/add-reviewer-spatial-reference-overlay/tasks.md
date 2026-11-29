# Tasks

## 1. Focused Reference Metrics

- [x] 1.1 Extend `RuntimeModelReviewerSession` to retain the focused render instance separately from the composed review subject and capture immutable neutral focused-asset bounds plus baked VPU on each model/context load; verify runtime tests distinguish avatar, mounted-equipment, and isolated-equipment focused metrics from composition bounds.
- [x] 1.2 Preserve existing composition/motion-envelope behavior for Hero Camera Fit while exposing focused neutral size as `W x H x D`; verify clip selection/advance cannot change the captured dimensions or VPU for the same model/context.
- [x] 1.3 Add runtime regression coverage for canonical model-frame semantics, including a subject whose neutral geometry is above `Y=0`, and verify reference metrics preserve authored clearance rather than normalizing the floor to `bounds.min.y`.

## 2. Runtime Spatial Reference Geometry

- [x] 2.1 Add `RuntimeReviewerSpatialReference` with procedural checkerboard/grid, vertical ruler/ticks, and world-axis arrow geometry anchored to canonical `Y=0`, with 1u major cadence and 0.25u subdivisions; verify unit tests inspect generated extents/vertices and confirm the reference origin/axes are stable.
- [x] 2.2 Size/rebuild the board only when model/context reference state changes using the review envelope, whole-unit outward rounding, approximately 2u margin, and minimum 4u half-extent; verify clip changes do not resize/reanchor the board.
- [x] 2.3 Add a reviewer-only runtime unlit material/shader with depth bias suitable for the preview Player path and ensure the overlay stays outside `VoxelRenderWorld`; verify the runtime assembly contains no `UnityEditor`/Gizmos/Handles dependencies and Player script compilation succeeds without producing an APK.
- [x] 2.4 Own and dispose procedural mesh/material resources deterministically across model changes and component destruction; verify repeated rebuild/dispose tests leave no stale owned runtime resources or voxel render instances.

## 3. Reviewer UI, Orientation, and Wiring

- [x] 3.1 Extend the runtime UXML/USS with a default-on `Reference` control plus focused size, VPU, and `Facing -Z Forward` readouts; verify Editor UI tests find every required element and confirm reference controls remain touch-accessible without stealing normal viewport gestures.
- [x] 3.2 Add UI Toolkit projected world-axis/ruler labels and a screen-corner compass derived from camera-relative projections of canonical `+X`, `+Y`, and `-Z`; verify runtime tests cover orbit/projection changes, behind-camera/off-screen label handling, and fixed world orientation.
- [x] 3.3 Wire `RuntimeModelReviewerController` so Reference toggles the full spatial aid without changing model, clip, context, autoplay, camera, or Store state; verify controller tests cover off/on transitions and state preservation.
- [x] 3.4 Update reviewer scene authoring/runtime shell wiring so the spatial-reference component and UI are generated consistently in Play Mode/Player; verify the committed scene and regenerated scene contain equivalent runtime wiring with no serialized Store model content.
- [x] 3.5 Update `Preview/README.md` with the Reference overlay, world-unit/VPU distinction, axis convention, and model-origin-plane semantics; verify the documented reviewer controls match the runtime UXML/controller behavior.

## 4. Integration Proof

- [x] 4.1 Extend the real Play Mode reviewer proof to verify default-visible reference geometry, fixed `Y=0`/world axes through animation, focused mounted-equipment measurements, camera-relative compass updates, Reference toggle state isolation, and Fit exclusion; require the focused proof to pass with submitted voxel content still intact.
- [x] 4.2 Run the existing canonical preview-grid Play Mode proof unchanged and verify the new reviewer reference overlay does not alter grid behavior, Store proof authority, or preview publication evidence.
- [x] 4.3 Run the reviewer runtime + Editor test assemblies, applicable Player script compile, Tool/Store health checks, `openspec validate add-reviewer-spatial-reference-overlay --strict`, and `git diff --check`; verify all pass and no APK is built.
