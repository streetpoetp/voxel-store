# Proposal

## Why

Focus already uses direct horizontal choice tables, but the current two-lane Subject/Attachment deck gives each table only about half the available width and makes the input grammar depend on semantic grouping. The reviewer should instead use one consistent full-width selection-row pattern so every selectable dimension is easier to scan, swipe, and understand while preserving the 3D viewport and existing deterministic review behavior.

## What Changes

- Replace the visual Subject/Attachment lane split with one vertical stack of uniform Focus selection rows: Model (`M`), root Pose (`P`), Socket (`S`), Content (`C`), and contextual child Pose (`CP`).
- Standardize every applicable row as `KEY | fixed-width horizontal ScrollView | A/M`, with the selected value represented by the selected cell inside the list rather than a separate value field.
- Use Unity UI Toolkit's native horizontal scrollbar as the authoritative desktop list navigation surface. Touch/native ScrollView panning remains available, while tap/click intentionally selects; no custom strip-level mouse-drag or wheel scrolling layer is added.
- Preserve existing bounded virtualization and rendered-model thumbnails for visual Model and Content cells; both visual rows reserve at least 70px of rendered-model height so equipment/weapon choices remain visually recognizable.
- Keep root Pose and child Pose semantically distinct, keep all five Focus rows visible at fixed geometry, disable non-applicable rows instead of removing them, and preserve manual/keyboard/beacon selected-cell reveal while Auto leaves list scroll position unchanged.
- Keep one fixed A/M button at the right edge of each applicable row and preserve the existing deterministic Auto progression order internally even though Subject/Attachment no longer defines deck geometry.
- Move Grid, Projection, Reference, and Fit into a structurally separate stable bottom tools bar using equal interaction grammar rather than mixing tools with selection rows.
- Preserve safe-area positioning without imposing a max-height that can clip applicable rows; keep socket beacons, camera semantics, status geometry, no-dropdown/no-arrow navigation, and no implicit Android/APK build.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `runtime-model-reviewer`: Replace the two-lane Subject/Attachment Focus deck with uniform full-width fixed-cell swipe selection rows and a separate bottom tools bar while preserving existing selection, Auto, camera, composition, virtualization, and contextual-row semantics.

## Impact

- Focus UXML/USS hierarchy and responsive layout under `Preview/Unity/Assets/Preview/Runtime/UI/`.
- `VoxelPreviewChoiceStrip`, `VoxelPreviewController`, and responsive sizing/label helpers used by Focus selection rows.
- Runtime/Editor reviewer tests and the graphics-enabled Focus proof that currently assert two-lane geometry.
- `Preview/README.md` reviewer controls documentation.
- No catalog schema, Store authority, socket compatibility, composition depth, pose contract, thumbnail source, Hero Camera behavior, publication flow, or Android build-policy changes.
