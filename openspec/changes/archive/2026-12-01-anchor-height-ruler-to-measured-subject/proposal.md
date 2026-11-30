# Proposal

## Why

The runtime reviewer currently anchors its vertical height ruler to a chessboard corner, so even a small focused model can have its ruler several world units away. This makes the measurement reference visually disconnected from the subject while the camera correctly frames only the subject envelope.

## What Changes

- Keep chessboard extent driven by the review/motion envelope.
- Anchor the vertical ruler beside the focused subject's stable neutral measurement bounds instead of the board edge.
- Keep ruler placement stable across pose playback and camera orbit.
- Keep reference-overlay geometry excluded from camera Fit.
- Add regression coverage proving a large animation envelope can expand the board without pushing the ruler away from the measured subject.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `runtime-model-reviewer`: refine the stable spatial-reference requirement so the vertical unit ruler is positioned relative to the focused subject's neutral measurement bounds while remaining fixed during animation.

## Impact

- Runtime spatial-reference placement in `VoxelPreviewSpatialReference`.
- Existing reviewer reference-label projection that consumes the ruler world anchor.
- Runtime reviewer tests for spatial-reference geometry and pose-stable measurement behavior.
- No Store authoring, baked content, camera-control, publication, or Android build behavior changes.
