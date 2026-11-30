# Proposal

## Why

The current reviewer is compact and structurally generic, but its M/S/C/P rows and G/O/R/F tool strip are optimized for density rather than immediate human readability. As the model catalog and socket/content choice sets grow, humans should be able to select structure directly and read meaningful control labels whenever screen width permits, while still retaining the same compact mobile footprint.

## What Changes

- Replace previous/next transport controls for Socket and Content with direct one-layer combobox selectors.
- Keep Model and Pose as previous/current/next transport rows because sequential browsing and autoplay remain useful for those dimensions.
- Make row labels, Auto/Manual labels, and bottom tool labels responsive to the actual available width rather than fixed screen-size breakpoints.
- Introduce three presentation densities that preserve semantics while progressively shortening labels: human-readable full labels, compact abbreviations, and single-character tight labels.
- Make the bottom tool strip choose the longest common label set that fits its measured width, reserving width using the widest possible label for stateful controls such as Orthographic/Perspective.
- Let Socket display use structure-aware compaction such as `Equip.Hand.Right.0 -> Hand.Right.0 -> Hand.R.0` while preserving the full authored socket frame in the selector and tooltip.
- Preserve Model/Content/Pose identity text as authoritative strings; when space is insufficient, shrink within the readable range then ellipsize rather than inventing semantic abbreviations.
- Increase the desktop/tablet interaction deck width allowance so meaningful labels are shown when horizontal room exists without consuming more vertical viewport space.
- Keep responsive recomputation invalidation-driven: geometry, safe area, visible controls, language/font, and relevant state changes may trigger layout recalculation, but ordinary frames SHALL NOT.
- Preserve one-layer interaction: combobox popovers are transient selectors, not dialogs, nested windows, or secondary reviewer screens.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `runtime-model-reviewer`: change the human interaction contract for Socket/Content selection and make transport/tool labels responsive to measured available width while preserving compact mobile behavior and the existing one-layer Focus deck.

## Impact

- `VoxelPreview.uxml` will replace Socket/Content transport button groups with UI Toolkit selector controls and add readable row/tool label surfaces.
- `VoxelPreview.uss` will gain wider desktop deck sizing plus responsive full/compact/tight presentation classes.
- `VoxelPreviewController` will populate and synchronize Socket/Content selectors, compute responsive label density from actual geometry, and preserve event-driven text-fit behavior.
- Existing navigation state, generic root-socket composition, autoplay order, camera behavior, and provider/rendering architecture remain unchanged.
- Editor/runtime UI tests and the real Focus proof will be updated to cover direct selector behavior and responsive label trimming across wide, medium, narrow, portrait, landscape, and safe-area layouts.
- No Store asset format, compatibility rule, Hero.Voxel composition behavior, or implicit Android APK build changes are included.
