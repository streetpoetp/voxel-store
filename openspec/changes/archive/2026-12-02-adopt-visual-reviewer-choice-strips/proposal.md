# Proposal

## Why

The runtime reviewer is now structurally consistent, but its combobox-oriented navigation is still form-like and scales poorly for visual asset review, especially with a 300+ model catalog and large compatible-content sets. The reviewer should make visual comparison the primary interaction while preserving the current flat bottom-deck workflow and deterministic navigation state.

## What Changes

- Replace Focus-mode combobox navigation with horizontal scrollable choice strips while retaining previous/next stepping and row-owned Manual/Auto behavior.
- Render actual voxel-model previews as the primary cells for Model and Content choices; keep authoritative identity as secondary metadata.
- Keep Socket visible for structural monitoring even when a model has no authored sockets, showing Root as the sole disabled baseline choice.
- Present Socket and Pose as compact horizontal text choice strips rather than visual-model cells.
- Keep all choice strips inside the existing bottom interaction deck with no modal, nested window, or secondary reviewer screen.
- Bound Model and Content visual rendering through virtualization/recycling so large inventories do not create one live preview instance per choice.
- Preserve existing camera-fit semantics, deterministic ordering, per-socket assignment isolation, pose ownership, and automatic traversal order.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `runtime-model-reviewer`: Focus navigation changes from combobox selectors to flat horizontal choice strips, adds visual model/content cells, keeps Root visible for socket monitoring, and requires bounded rendering for large visual inventories.

## Impact

- Runtime reviewer UI Toolkit hierarchy and styles under `Preview/Unity/Assets/Preview/Runtime/UI/`.
- Focus navigation/controller presentation under `Preview/Unity/Assets/Preview/Runtime/`.
- Likely a small reusable choice-strip/visual-cell presentation component built on current baked preview assets and `VoxelRenderWorld`.
- Runtime and Editor reviewer tests plus Focus proof coverage.
- No catalog schema, Store authority, socket compatibility rules, pose definitions, provider contracts, or Android-build policy changes.
