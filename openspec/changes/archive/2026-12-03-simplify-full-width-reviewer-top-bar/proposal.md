# Proposal

## Why

The reviewer status card is capped at 320px and spends scarce width on Mode, Facing, and Index values that are redundant with existing deck/navigation context. The top bar should use the full safe-area width for the asset identity and core review metrics while keeping stable geometry.

## What Changes

- Make the reviewer top status bar fill the available safe-area width with fixed height.
- Remove Mode, Facing, and Index from the top bar.
- Keep exactly Model, Size, VPU, and Tris as top-bar text values.
- Auto-fit each remaining label independently to its resolved slot width, with single-line ellipsis only after the minimum font size is reached.
- Keep status text measurement cached so unchanged frames do not remeasure.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `runtime-model-reviewer`: simplify the stable Focus status panel into a full-width four-value top bar with independent text autosizing.

## Impact

- `Preview/Unity/Assets/Preview/Runtime/UI/VoxelPreview.uxml`
- `Preview/Unity/Assets/Preview/Runtime/UI/VoxelPreview.uss`
- `Preview/Unity/Assets/Preview/Runtime/VoxelPreviewController.cs`
- reviewer Editor/graphics proof coverage and `Preview/README.md`
