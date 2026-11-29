# Proposal

## Why

The runtime model reviewer currently renders the selected model without a stable spatial reference, making world scale, dimensions, ground clearance, and facing direction difficult to judge. Add a runtime spatial-reference overlay so the same reviewer can communicate model size and orientation consistently in Editor Play Mode and Android Player.

## What Changes

- Add a reviewer-owned spatial reference overlay enabled by default and controlled by one `Reference` toggle.
- Render a chessboard/grid on the canonical world `Y=0` model-origin plane using 1-world-unit major cells and 0.25-unit subdivisions.
- Render a vertical dimension ruler plus world orientation for `+X Right`, `+Y Up`, and `-Z Forward`.
- Add a camera-relative screen-corner orientation compass derived from the same fixed world axes.
- Show stable focused-asset dimensions, baked VPU, and forward orientation in the reviewer HUD.
- Keep dimensions/reference geometry stable while clips animate; recompute only when the selected model or review context changes.
- Keep camera Fit based on the current subject motion/composition envelope and exclude all reference-overlay geometry from fitting.
- Keep the feature runtime/Player-compatible and reviewer-only; do not change Store source authority, Hero.Voxel contracts, Hero Camera behavior, canonical preview-grid behavior, or publication proof.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `runtime-model-reviewer`: require stable world-scale, dimension, and orientation references for focused runtime review while preserving current camera, animation, composition, and cross-platform behavior.

## Impact

- Runtime reviewer session/controller and UI Toolkit HUD gain spatial-reference state and presentation.
- A small reviewer-only runtime rendering component/material or shader will render the grid/ruler/world axes without UnityEditor or Gizmos.
- Existing baked `VoxelAssemblyAsset.VoxelsPerUnit` supplies VPU; the generated reviewer catalog does not need a new VPU field.
- Runtime and Editor reviewer tests/proof must verify fixed reference-frame behavior, focused-asset dimensions, orientation, toggle behavior, Fit exclusion, and Player-compatible wiring.
