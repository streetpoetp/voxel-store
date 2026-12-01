# Design

## Current Behavior

The Focus deck already has the core navigation state transitions for all four dimensions:
- `MoveModel`, `MoveStructuralTarget`, `MoveContent`, and `MovePose` all wrap in deterministic order.
- Socket and Content selectors are already populated from the selected root model/socket.
- Model and Pose currently display passive labels and only have previous/next buttons.
- Socket and Content currently have selectors but no visible previous/next controls.
- Direct Socket/Content selection already uses the existing navigation result pipeline, preserving row Auto state and restarting the shared review clock.

The missing pieces are the Model/Pose selectors, the Socket/Content arrow controls, and one explicit direct-pose selection transition.

## Goals

- Give all four dimensions the same human interaction grammar.
- Keep direct selection and sequential browsing as two front-ends to the same navigation state.
- Preserve the catalog's deterministic order and the existing model/socket/content/pose ownership boundaries.
- Keep the deck single-line, responsive, and free of nested dialogs/windows.
- Avoid per-frame selector rebuilding or text measurement.

## UI Contract

Each applicable row uses:

```text
M  ‹  [ current value ▾ ]  ›  27/336  A
S  ‹  [ current value ▾ ]  ›           -
C  ‹  [ current value ▾ ]  ›           A
P  ‹  [ current value ▾ ]  ›           A
```

Full row labels and Manual/Auto words continue to be selected by the existing responsive density policy. The Model position indicator remains outside the selector so it does not become part of the model identity.

## Deterministic Choice Order

- Model: existing `VoxelPreviewCatalog.Models` order.
- Socket: Root first, followed by the current root model's authored root sockets in their validated catalog order.
- Content: Empty first, followed by the selected socket's compatible `(ChildModelId, ChildAnchorFrame)` choices in their validated catalog order.
- Pose: the currently inspected instance's `Poses` array order.

Selectors display authoritative identities in their choice lists. Closed-value formatting can use the existing responsive socket/content formatters; Model and Pose retain their full names and rely on the existing shrink/ellipsis fitter.

## Navigation and State

### Model

Add a direct Model selector. Selecting an index routes through the same `ModelChanged` result used by arrows. The navigation state resets the selected model's structural target, socket assignments, and pose indices to the deterministic baseline. The controller uses the existing `LoadCurrentModel(autoFit: true)` path. Auto remains enabled or disabled exactly as before.

### Socket

Wire the existing `PreviousSocket` and `NextSocket` controller methods to new buttons. They use `MoveStructuralTarget`, cycling Root then authored root sockets. Existing socket assignments are preserved.

### Content

Wire the existing `PreviousContent` and `NextContent` methods to new buttons. They use `MoveContent`, cycling Empty then compatible choices. Only the currently selected socket assignment changes; other socket assignments and child pose indices remain isolated.

### Pose

Add a direct Pose selector populated from `CurrentInspectedModel.Poses`. Add `SelectPose(index)` to navigation, returning `PoseChanged` and resetting the shared Auto clock. The controller routes it through `ApplyNavigationResult`, the same path as Pose arrows. It does not refit the camera.

### Auto and manual interaction

Arrow clicks and selector changes share the same navigation methods. They restart the shared review clock while leaving the row's Auto flag untouched. Existing Auto carry order remains Pose → Content → Socket → Model.

## Availability

- Model selector/arrows are disabled when the catalog contains only one model.
- Socket remains visible with Root as its sole baseline target when there are no authored root sockets; its selector/arrows are disabled when there is only one structural target.
- Content selector/arrows are disabled when the selected socket has only the Empty option; the Content row remains hidden for Root.
- Pose selector/arrows are disabled when the inspected model instance has only one pose; the Pose row remains hidden when the instance has no poses.

## Responsive Layout

- Reuse the existing `DropdownField` and `selector-field` style for all four rows.
- Preserve the current 30 px transport buttons and mode buttons.
- Preserve the existing model position indicator.
- Keep all selectors flexible with `min-width: 0`; the existing responsive density policy and text fitters continue to manage compact display.
- Add Model/Pose selector text fitters and reuse Socket/Content fitters.
- The Model row already accounts for two arrows, model position, and Auto in the existing responsive chrome budget. Socket/Content gain two arrow buttons but remain within that same maximum fixed-chrome budget.
- Native UI Toolkit dropdown lists remain transient and bounded; no persistent window or dialog is introduced.

## Files Expected to Change

- `Preview/Unity/Assets/Preview/Runtime/UI/VoxelPreview.uxml`
- `Preview/Unity/Assets/Preview/Runtime/UI/VoxelPreview.uss` only if the common selector/arrow layout needs adjustment
- `Preview/Unity/Assets/Preview/Runtime/VoxelPreviewController.cs`
- `Preview/Unity/Assets/Preview/Runtime/VoxelPreviewFocusNavigation.cs`
- `Preview/Unity/Assets/Preview/Runtime.Tests/VoxelPreviewTests.cs`
- `Preview/Unity/Assets/Preview/Editor.Tests/VoxelPreviewEditorTests.cs`
- `Preview/Unity/Assets/Preview/Editor/VoxelPreviewFocusProofRunner.cs`
- This OpenSpec change's proposal/design/spec/tasks files

## Risks and Mitigations

- **Large Model dropdown inventory:** native dropdown remains scrollable; all catalog models stay reachable and the bottom deck height is unchanged.
- **Pose selector target changes:** repopulate from the currently inspected root/attached model whenever Model, Socket, or Content changes; never reuse a stale pose index.
- **Selector callbacks during programmatic refresh:** continue using `SetValueWithoutNotify` and the existing `_syncingSelectors` guard.
- **Duplicate row semantics:** arrows and dropdown callbacks must call the same navigation state transitions, not duplicate selection logic in the view.
- **Model framing:** retain existing model-load/fit semantics; Socket, Content, and Pose navigation must not auto-fit.
- **Generated Unity asset noise:** preserve unrelated user changes and exclude generated scene/font changes from this feature's intended diff.
