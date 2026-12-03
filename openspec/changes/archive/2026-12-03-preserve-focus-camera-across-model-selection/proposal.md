# Proposal

## Why

Changing the root model in Focus previously auto-fit the new model, which recentered and re-zoomed the camera and made side-by-side visual comparison unstable. Once Focus is entered, the reviewer should treat the user's camera framing as authoritative unless the user explicitly enables persistent Fit-lock.

## What Changes

- Preserve Focus camera framing when manual, keyboard, or Auto model navigation selects another root model.
- Keep automatic fitting when entering Focus from Grid.
- Make the Fit tool a persistent toggle: enabling it immediately fits and keeps framing synchronized with model/composition/projection/review-viewport changes; manual camera manipulation disables it.
- Keep viewport double-click as a one-shot fit that does not enable persistent Fit-lock.
- Fit against the unobstructed review viewport derived from safe area, top status bar, and bottom deck rather than the whole camera output.
- Preserve existing camera behavior for Pose, Socket, and Content changes.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `runtime-model-reviewer`: change model-selection camera authority, add persistent Fit-lock semantics, and fit against the unobstructed review viewport.

## Impact

- `Preview/Unity/Assets/Preview/Runtime/VoxelPreviewController.cs`
- reviewer runtime tests and graphics proof expectations
- `runtime-model-reviewer` durable camera semantics
- additive Hero Camera normalized-sub-viewport Fit API in the pinned provider
