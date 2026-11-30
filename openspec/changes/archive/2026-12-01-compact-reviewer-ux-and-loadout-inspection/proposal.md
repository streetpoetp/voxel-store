# Proposal

## Why

The runtime reviewer gives too much permanent screen space to UI chrome, duplicates model identity between the viewport HUD and bottom deck, and exposes autoplay as detached controls instead of state owned by the item being reviewed. The reviewer also cannot switch an avatar's mounted weapon interactively or show the focused baked model's triangle count, which limits fast visual inspection of the growing catalog.

## What Changes

- Replace the tall Focus interaction panel with a compact, single-layer transport dock built around one-line Model, Pose, and Weapon rows.
- Give each applicable row an inline Manual/Auto mode using compact single-character state, with automatic review traversal ordered Pose -> Weapon -> Model.
- Keep all secondary reviewer actions visible in one flat, one-character tool strip; do not introduce popup menus, dialogs, or nested navigation.
- Hide Pose or Weapon rows when they are not meaningful for the current subject.
- Remove duplicate model identity from the passive viewport HUD and keep the HUD focused on compact measurements.
- Add the focused baked assembly's triangle count beside Size and VPU.
- Auto-fit long model, pose, and weapon values within their single-line center field before falling back to ellipsis, without allowing text wrapping to increase dock height.
- Let avatar Focus review switch the primary-hand mounted equipment across compatible prepared equipment choices while preserving the existing deterministic default loadout and current Store composition authority.
- Keep manual previous/next navigation available while a row is in Auto mode, and keep camera behavior independent from pose/weapon iteration.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `runtime-model-reviewer`: compact the bottom interaction deck, replace detached autoplay controls with row-owned review modes, add weapon navigation and deterministic nested auto traversal, expose baked triangle telemetry, and require single-line auto-fitting review labels.

## Impact

- Runtime UI Toolkit tree and styles in `VoxelPreview.uxml` / `VoxelPreview.uss`.
- Runtime reviewer navigation/state and UI binding in `VoxelPreviewController`.
- Runtime preview catalog data for baked triangle metrics and compatible avatar equipment choices.
- Focus presenter composition for a selected primary-hand equipment override.
- Editor catalog preparation that derives geometry metrics and compatible equipment choices from existing baked assemblies and interface contracts.
- Runtime, Editor, and Focus proof coverage for compact layout, telemetry, row visibility, weapon switching, and auto traversal.
- No Store authoring/publication contract changes, no Hero Studio runtime dependency expansion, and no implicit Android APK build.
