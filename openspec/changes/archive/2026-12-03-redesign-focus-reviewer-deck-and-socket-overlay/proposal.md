# Proposal

## Why

Focus mode still mixes root-subject review with attachment inspection: selecting a socket can hide or repurpose the only Pose row, arrow buttons consume horizontal space already handled by scrollable strips, and socket identity is visible in the deck but not spatially obvious on the 3D model. The reviewer should make the root subject stable, make attachment review explicitly contextual, and let users see and select sockets where they actually exist on the animated model.

## What Changes

- Redesign the Focus deck into two stable groups: Subject (`Model`, root `Pose`) and Attachment (`Socket`, `Content`, contextual child `Pose`).
- Keep root-model Pose independent from Socket selection so selecting an empty or populated socket never removes or repurposes the root Pose controls.
- Remove previous/next arrow buttons from Focus rows and use the existing horizontal scroll/selection tables as the primary direct-navigation surface.
- Use fixed compact `A` / `M` row-state buttons for Auto / Manual instead of responsive full-word Manual labels, reserving more width for choice tables.
- Add Focus socket beacons at each authored root socket's current animated world position, with a stronger selected marker, short human label, one-shot locate pulse, overlap-aware labels, and an edge locator when the selected socket is off-screen.
- Make viewport socket-beacon selection and the Socket table two synchronized views of the same authoritative socket selection.
- Keep authoritative socket frame identity unchanged while allowing compact viewport/table display labels such as `Hand.R`.
- Stabilize the top Focus status panel width and auto-fit its metric labels within fixed/flex slots so changing content does not resize the panel.
- Preserve the single flat bottom deck, safe-area limits, camera semantics, bounded visual cells, deterministic Auto traversal, and no implicit Android/APK build.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `runtime-model-reviewer`: Separate persistent root-subject controls from contextual attachment controls, replace arrow transport with direct scroll-table navigation, add synchronized spatial socket beacons, standardize compact A/M state controls, and stabilize the Focus status panel layout.

## Impact

- Focus UXML/USS hierarchy and responsive layout under `Preview/Unity/Assets/Preview/Runtime/UI/`.
- `VoxelPreviewController`, Focus navigation/presentation integration, and socket world-to-panel projection.
- `VoxelPreviewFocusPresenter` may expose root socket world transforms needed by the overlay without changing provider or Store authority.
- Runtime and Editor reviewer tests plus the graphics-enabled Focus proof.
- No catalog schema, socket compatibility policy, pose asset contract, publication flow, Hero Camera semantics, or Android build policy changes.
