# Tasks

## 1. Horizontal choice-strip foundation

- [x] 1.1 Add a reusable runtime horizontal choice-strip view/state primitive that owns logical item count, selected index, horizontal scroll position, visible/overscan window, and direct cell activation without owning reviewer navigation state; verify runtime tests cover deterministic window calculation, selection visibility, wrap-independent scrolling, and no selection change from scroll alone.
- [x] 1.2 Add compact text-cell presentation for Socket and Pose with persistent selected styling and authoritative identity metadata; verify UI/runtime tests cover Root-first socket order, exact pose order, one-choice disabled navigation, and long-label compaction without identity loss.
- [x] 1.3 Update Focus UXML/USS from DropdownField-based rows to flat horizontal strip containers while retaining previous/next, model position, Manual/Auto, tools, safe-area ownership, and one-deck/no-dialog structure; verify Editor UXML/style tests reject the old Focus DropdownFields and require all four strip hosts in the bottom deck.
- [x] 1.4 Keep Socket visible for every Focus root model and show Root as the sole selected structural target when no authored sockets exist; verify runtime tests cover root-only static and pose-authored models with Content omitted and no fabricated socket choices.

## 2. Bounded visual Model/Content cells

- [x] 2.1 Add a runtime thumbnail-render service that renders canonical static baked model geometry from `VoxelPreviewCatalog` into pooled offscreen render targets without Editor capture dependencies or persistent thumbnail assets; verify tests/proof show a requested model produces a non-stale visual slot keyed to the exact model identity.
- [x] 2.2 Bound thumbnail resources to the visible visual-cell window plus fixed overscan and recycle render instances/targets when logical indices leave the window; verify runtime tests with a synthetic 336-model inventory assert active render slots stay bounded independently from total model count.
- [x] 2.3 Implement Model visual cells using the thumbnail service, secondary model identity text, persistent selected treatment, and current catalog position; verify direct cell selection routes through existing `SelectModel`/`ModelChanged` behavior and retains model-load auto-fit semantics.
- [x] 2.4 Implement Content visual cells with Empty as a non-visual baseline and compatible child models rendered from the same thumbnail path; verify repeated child-model choices remain distinct by child-anchor identity and changing one socket preserves unrelated assignments/camera framing.
- [x] 2.5 Clear or mark recycled visual slots pending before rebinding so an old model image cannot masquerade as a new logical choice; verify a forced rapid-scroll/rebind test never reports a slot ready with mismatched model identity.

## 3. Controller integration and input ownership

- [x] 3.1 Replace Focus selector callbacks/choice-list refresh with strip binding to the existing `VoxelPreviewFocusNavigation` indices and `ApplyNavigationResult` pipeline; verify previous/next, direct cell activation, keyboard Model/Pose navigation, and Auto progression all converge on the same state transitions.
- [x] 3.2 Ensure manual or automatic selection changes scroll only the affected strip enough to reveal its selected cell while preserving unrelated row selection, socket assignments, Auto flags, and camera state; verify runtime tests cover Model, Socket, Content, and Pose transitions independently.
- [x] 3.3 Give horizontal drag/swipe/wheel gestures inside strips to the strip rather than Hero Camera/viewport selection, while tap/click activates a cell only when the gesture stays within tap tolerance; verify pointer tests cover touch-style swipe, mouse wheel over strip, cell tap, and unchanged viewport gestures outside the deck.
- [x] 3.4 Remove obsolete DropdownField-specific selector formatting/text-fitting code only after strip parity is proven; verify runtime/editor compilation and reviewer tests contain no dead Focus selector bindings while retaining responsive label handling for row/tool text.

## 4. Responsive layout and proof

- [x] 4.1 Adapt responsive layout so Model/Content visual strips remain single-row and readable at wide/medium/narrow widths, reducing visible neighbor count before shrinking thumbnails excessively; verify layout tests preserve the existing safe-area and 25%-of-usable-height deck budget.
- [x] 4.2 Extend the real Focus proof to capture visual Model/Content cells, Root-only Socket monitoring, selected-cell emphasis, direct strip selection, scroll/recycle behavior, and unchanged camera behavior for Socket/Content/Pose changes; verify the proof passes in Editor Play Mode using runtime rendering paths.
- [x] 4.3 Run the affected runtime and Editor reviewer suites plus strict OpenSpec validation and `git diff --check`; verify ordinary-frame tests show no repeated thumbnail rebuild/choice rebuild/text measurement when strip inputs are unchanged, preserve unrelated dirty work, and do not invoke any Android Player/APK build.
  - Verification: runtime 51/51, editor 53/53, graphics-enabled Focus proof PASS, strict OpenSpec PASS, intended-change diff check clean. Full-worktree diff check reports only preserved pre-existing trailing whitespace in `Preview/Unity/ProjectSettings/ProjectSettings.asset`.

## Workflow follow-up

- Sync/archive `unify-reviewer-row-navigation-controls` before archiving this change, or explicitly reconcile its overlapping `runtime-model-reviewer` requirement blocks during archive.
- Archive this change only after implementation proof and project review requirements are satisfied.
