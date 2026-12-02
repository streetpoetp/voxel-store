# Tasks

## 1. Navigation state

- [x] 1.1 Make direct Model selection return the same ModelChanged/None result semantics as Model arrows, preserve deterministic model baseline reset, and add direct Pose selection with range checks, no-op behavior, and shared-clock reset; verify runtime tests cover Auto preservation and exact selected indices.
- [x] 1.2 Add runtime navigation tests proving Model/Pose direct selection is equivalent to arrows, Socket/Content arrows wrap in deterministic order, one-choice dimensions do not move, and unrelated socket assignments remain intact.

## 2. Unified four-row UI

- [x] 2.1 Replace passive Model/Pose values with DropdownFields and add previous/next buttons to Socket/Content; preserve all four Auto buttons and the Model position indicator.
- [x] 2.2 Bind all four selectors and eight navigation buttons; populate selector choices from the correct catalog/model/socket context and route every action through existing navigation transitions.
- [x] 2.3 Refresh selector choices and values after Model, Socket, Content, or Pose changes without callback recursion; add Model/Pose selected-value text fitting.
- [x] 2.4 Enable/disable arrows and selectors according to available choice counts while preserving existing row visibility rules for missing sockets, empty content, and static/no-pose models.

## 3. Proof and responsive integration

- [x] 3.1 Update Editor UXML tests to require all four DropdownFields and all eight arrows inside the single bottom deck, and reject the old passive Model/Pose labels.
- [x] 3.2 Update the real Focus proof to verify all four selector inventories/selected identities, direct Model/Pose selection, Socket/Content arrow wrap, Auto preservation, camera behavior, and selector refresh after target changes.
- [x] 3.3 Verify responsive layout retains single-line rows and adequate selector width at wide/medium/narrow widths; prove a 336-model dropdown and large pose/content inventories do not increase deck height.
- [x] 3.4 Run runtime and Editor reviewer suites, real Focus proof, strict OpenSpec validation, and diff/hygiene checks; verify no ordinary-frame allocations/measurements are introduced and no Android Player/APK build is invoked.
