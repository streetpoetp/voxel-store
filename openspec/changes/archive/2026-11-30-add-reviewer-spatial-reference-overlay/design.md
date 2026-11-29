# Design

## Context

See `proposal.md` for motivation and `specs/runtime-model-reviewer/spec.md` for the observable contract.

The current runtime reviewer owns one selected subject, a Hero.Voxel render session, Hero Camera orbit/fitting, and a UI Toolkit HUD. Subjects are loaded at world origin with identity root transform. The Store convention is Unity `+X Right`, `+Y Up`, `-Z Forward`. Current assets use that model frame meaningfully: grounded avatars can touch `Y=0`, while floating avatars can intentionally remain above it. The baked `VoxelAssemblyAsset` already exposes `VoxelsPerUnit`.

Mounted-equipment review currently uses a holder avatar for composition and camera framing, so composition bounds and the selected equipment asset's own bounds are different concepts. The overlay must preserve that distinction.

## Goals / Non-Goals

**Goals:**

- Add a runtime/Player-compatible spatial reference that makes world scale, origin clearance, dimensions, VPU, facing, and camera viewing direction immediately readable.
- Keep reference semantics stable across animation and camera manipulation.
- Keep focused-asset measurement separate from composed review framing.
- Reuse current Hero.Voxel and Hero Camera contracts without provider changes.

**Non-Goals:**

- Do not change Store source, pivots, sockets, model transforms, animation templates, proof/publication authority, or canonical preview-grid behavior.
- Do not add terrain/collision semantics to isolated equipment.
- Do not make the grid voxel-sized or derive world scale from VPU.
- Do not make the spatial reference participate in camera Fit.
- Do not add a general Hero Studio measurement/grid module in this change.

## Decisions

### 1. Keep the feature reviewer-owned

Add a `RuntimeReviewerSpatialReference` runtime component in `VoxelStore.Preview.Runtime`. It owns spatial-reference rendering/state only and receives subject metrics plus the active review camera from the existing controller/session.

Hero.Voxel remains authority for baked model geometry/bounds/VPU. Hero Camera remains authority for orbit, pan, zoom, projection, and Fit. The reviewer composes those authorities into inspection UX.

Alternative considered: add a reusable Hero Studio spatial grid. Rejected because this is inspection-specific presentation with reviewer HUD semantics rather than reusable game/runtime behavior.

### 2. Use canonical world Y=0 as the reference plane

The chessboard/grid is semantically anchored at world `Y=0`, centered on the canonical model origin. It does not use `bounds.min.y`.

This preserves authored hover/clearance. A floating avatar whose model geometry begins above origin remains visibly above the plane; a grounded avatar can touch it naturally. Isolated equipment uses the same model-origin plane as a coordinate reference, not as a claim about terrain contact.

The rendered ground may use a tiny depth/render offset to avoid z-fighting with geometry that touches `Y=0`, but its semantic coordinates remain exactly `Y=0`.

Alternative considered: place the floor at neutral `bounds.min.y`. Rejected because it erases meaningful authored clearance and makes every asset appear grounded.

### 3. Use world units for the board and ruler; keep VPU informational

The board uses:

- 1.0 world-unit major checker/grid cadence.
- 0.25 world-unit minor subdivisions.
- a vertical ruler from the reference plane with the same cadence.

VPU is displayed separately from the baked focused assembly via `VoxelAssemblyAsset.VoxelsPerUnit`.

Alternative considered: one checker cell per voxel. Rejected because VPU is per asset; voxel-sized cells would change apparent world scale between assets.

### 4. Capture focused-asset neutral metrics separately from composition bounds

Extend the reviewer session with an explicit focused render instance and immutable per-load reference metrics:

- focused neutral world bounds,
- focused baked VPU,
- focused model-frame orientation.

Capture the neutral focused bounds immediately after subject/context load and before selected clip playback mutates the pose. For an avatar, the focused instance is the avatar root. For mounted equipment, the focused instance is the selected attachment, while the holder remains part of the composed camera envelope. For isolated equipment, the standalone equipment is focused.

Existing composition/motion bounds continue to drive camera Fit.

Alternative considered: use current `GetWorldBounds()` for both HUD size and Fit. Rejected because mounted equipment would report avatar-holder dimensions and animation would make the displayed size unstable.

### 5. Size the reference board per model/context load, not per clip

On model/context load, compute a square board half-extent from the current review envelope projected to X/Z:

1. take the larger planar distance from origin needed to contain the review envelope,
2. round outward to a whole world unit,
3. add approximately 2 world units of margin,
4. enforce a minimum half-extent of 4 world units.

The resulting board is at least 8x8 world units and can grow for large subjects. Clip changes do not resize it. Model/context changes may rebuild it.

The board extent is presentation-only and never becomes part of the subject envelope.

### 6. Render spatial geometry procedurally with a reviewer-only runtime material

Use a small number of procedural meshes/submeshes instead of per-cell/per-line GameObjects:

- checkerboard surface,
- major/minor grid and ruler ticks,
- world-axis lines/arrowheads.

Use a reviewer-only unlit runtime shader/material compatible with the preview project's Player path. Do not use `UnityEditor`, Gizmos, Handles, SceneView drawing, or generated Editor-only objects.

Keep the overlay non-interactive and outside voxel rendering; it must not register with `VoxelRenderWorld`.

Alternative considered: many primitive GameObjects/LineRenderers. Rejected because the overlay is static per load and can be represented more cheaply and predictably as compact procedural geometry.

### 7. Use UI Toolkit for labels, measurements, toggle, and camera-relative compass

Extend the runtime UXML/USS with:

- one `Reference` toggle/button, enabled by default,
- focused-asset `W x H x D u` readout,
- `VPU N` readout,
- `Facing -Z Forward` readout,
- a screen-corner compass.

World ruler/axis labels are UI Toolkit elements positioned from projected world reference points rather than runtime font/TextMesh dependencies. The compass projects canonical world `+X`, `+Y`, and `-Z` through the current camera orientation into 2D screen directions. It updates when the camera changes but never changes world orientation.

All overlay UI elements use picking mode/placement that does not steal viewport camera gestures except the explicit Reference control.

Alternative considered: a second camera or 3D text system for the compass/ruler. Rejected because UI Toolkit is already the reviewer UI authority and avoids another rendering/input stack.

### 8. One Reference control owns the complete inspection aid

The Reference control toggles, as one unit:

- board/grid,
- ruler and world axes,
- projected world labels,
- dimension/VPU/facing readout,
- corner compass.

It defaults on at reviewer initialization. Toggling it does not mutate selection, context, animation, autoplay, camera, or Store state.

### 9. Fit remains subject-only

Do not feed overlay geometry into `RuntimeModelReviewerSession.ComputeMotionEnvelope()` or Hero Camera `Fit()`. Automatic model/context fitting and explicit Fit continue using the existing subject/composition envelope only.

Tests must explicitly prove that enabling/disabling or resizing the reference overlay cannot change fitted focus/orbit/framing.

## Risks / Trade-offs

- **[Projected labels can overlap the subject or leave the viewport at extreme camera angles]** -> Clamp/hide label elements when projected points are behind the camera or outside a small safe viewport margin; keep the corner compass and HUD as the always-readable fallback.
- **[Grid density can create visual noise or aliasing when zoomed out]** -> Keep minor subdivisions visually subordinate and generate only the current board extent; use an unlit material with conservative line widths/alpha.
- **[Ground faces touching Y=0 can z-fight with the board]** -> Use render/depth bias in the overlay material while keeping semantic coordinates at Y=0.
- **[Mounted-equipment focused bounds are easy to confuse with composed bounds]** -> Make the session expose separate focused neutral metrics and composition/motion envelope APIs and cover both with tests.
- **[Procedural mesh/material resources could leak across model changes]** -> Reuse/rebuild owned meshes deterministically and dispose runtime-created meshes/material instances on component destruction.

## Migration Plan

1. Add focused neutral measurement state to the existing reviewer session without changing current navigation/camera behavior.
2. Add the runtime spatial-reference renderer and wire it to the reviewer controller.
3. Extend UI Toolkit with Reference, measurement readout, labels, and compass.
4. Extend reviewer runtime/Editor/Play Mode proof to cover fixed world reference, mounted-equipment focused metrics, orientation projection, toggle behavior, and Fit exclusion.
5. Keep the existing reviewer scene/generator Player-compatible and do not build an APK unless explicitly requested.

Rollback is local: remove the reviewer overlay component/UI wiring and focused reference metrics; existing Hero.Voxel subject playback and Hero Camera behavior remain unchanged.
