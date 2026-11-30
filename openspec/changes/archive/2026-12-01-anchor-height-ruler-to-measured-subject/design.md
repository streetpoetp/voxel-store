# Design

## Context

See `proposal.md` for motivation and the `runtime-model-reviewer` delta for required behavior.

Today `VoxelPreviewSpatialReference` derives the chessboard half-extent from the review envelope, then derives `RulerBasePoint` from that board extent. The minimum board half-extent is 4 units, so even a small subject places the ruler near a board corner several units from the subject. Focus camera Fit correctly uses only the subject motion envelope and excludes reference geometry.

The existing configure path already receives both values needed to separate these responsibilities:

- review/motion envelope for board coverage and ruler height coverage;
- stable neutral measurement bounds for subject-relative measurement placement.

## Goals / Non-Goals

**Goals:**
- Keep the chessboard sized from the review/motion envelope.
- Position the vertical ruler close to the stable measured subject.
- Preserve a canonical world-space ruler that does not move when the camera orbits or a pose plays.
- Reuse one ruler base point for rendered guide geometry and projected UI labels.
- Preserve existing Fit behavior and allocation characteristics.

**Non-Goals:**
- Do not make ruler placement camera-relative.
- Do not change Hero Camera Fit, orbit, projection, or gesture behavior.
- Do not change model measurement authority, VPU, authoring, baking, or publication.
- Do not build or alter Android packaging.

## Decisions

### 1. Persist an explicit ruler base point computed during spatial-reference configuration

`VoxelPreviewSpatialReference.Configure(reviewEnvelope, measurementBounds)` will compute three independent outputs:

1. board half-extent from `reviewEnvelope`;
2. ruler height from the existing review/measurement height logic;
3. ruler base point from `measurementBounds`.

The component will retain the computed ruler base point as configuration state. `BuildGuideMesh` and `RulerLabelPoint` will consume that same value instead of recomputing placement from board extent.

This prevents rendered ticks and screen-space labels from drifting apart.

**Alternative considered:** derive the ruler location lazily from `BoardHalfExtent`. Rejected because it preserves the current coupling that caused the defect.

### 2. Anchor the ruler on a canonical subject-relative side, not a camera-relative side

Use the stable neutral measurement bounds to place the ruler near the subject in the same canonical quadrant currently used by the board-corner ruler:

- X: slightly outside `measurementBounds.min.x`;
- Y: fixed `ReferencePlaneY` (`0`);
- Z: slightly outside `measurementBounds.max.z`.

A small fixed world-space gap will keep ticks and labels clear of the measured geometry while remaining visually associated with it. The initial constants should preserve room for the existing 0.28-unit major tick and 0.36-unit label offset; a roughly 0.75-unit X gap and 0.25-unit Z clearance is sufficient without introducing scale-dependent behavior.

**Alternative considered:** choose the nearest screen side from the current camera. Rejected because orbiting would make the ruler jump in world space and would violate the stable spatial-reference contract.

### 3. Keep motion envelope and neutral measurement bounds deliberately separate

A large pose envelope may expand the chessboard and may increase ruler height coverage, but it must not change the ruler's horizontal anchor. Neutral measurement bounds remain the authority for ruler placement because they already remain stable across playback and represent the focused asset rather than transient animation/composition framing.

Grid mode may continue passing its combined grid bounds as both envelope and measurement bounds; this keeps the same algorithm usable in both modes without a separate Grid-specific path.

### 4. Keep camera Fit unchanged

`FitCurrent()` continues fitting only the Grid combined bounds or Focus motion envelope. Spatial-reference meshes remain excluded from fit inputs.

Moving the ruler closer must not enlarge or recenter the camera framing.

### 5. Protect the decoupling with focused runtime tests

Extend the spatial-reference runtime tests to verify:

- ruler base point is derived from measurement bounds, not board extent;
- enlarging only the review envelope increases board extent while leaving ruler base unchanged;
- changing measurement bounds changes ruler base predictably;
- ruler baseline stays at `Y=0`;
- guide geometry and label point calculations use the same configured ruler base.

The regression test should use deliberately exaggerated envelope dimensions so reintroducing board-corner anchoring fails clearly.

## Risks / Trade-offs

- **[Fixed world-space gap may feel slightly different across extremely large or tiny assets]** → Keep the gap in reviewer world units because the ruler itself is a world-unit measurement device; avoid screen-space or camera-dependent tuning.
- **[Ruler labels can project near the subject at some orbit angles]** → Keep the current canonical placement stable; visibility/projection rules already hide labels outside the viewport, and camera-relative relocation would be more disruptive.
- **[Existing tests may encode the old board-corner placement implicitly]** → Update only assertions that describe ruler placement while preserving board, axes, cadence, and resource-lifecycle expectations.

## Migration Plan

No data migration is required. The change is runtime-only reviewer behavior.

Implementation can be rolled back by restoring board-derived ruler placement; no authored assets, baked outputs, or persistent project data are modified.
