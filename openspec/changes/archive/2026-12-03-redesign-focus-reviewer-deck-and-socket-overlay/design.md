# Design

## Context

See `proposal.md` for motivation and `specs/runtime-model-reviewer/spec.md` for observable behavior.

Focus currently renders four full-width rows (`Model`, `Socket`, `Content`, context-sensitive `Pose`) plus tools. `VoxelPreviewFocusNavigation` already stores root-pose indices separately from child-pose indices, but exposes one context-sensitive `PoseIndex` and one `PoseAuto` flag. `VoxelPreviewController` therefore hides the Pose row when the selected socket is empty and repurposes it to child pose when content is assigned.

The current choice-strip implementation already provides bounded visual rendering, direct cell activation, horizontal scrolling, selection visibility, and no-selection-on-scroll. The current Focus presenter owns the root `VoxelRenderInstance`, whose baked assembly exposes authored socket indices and whose render instance can return the current animated socket world matrix. The reviewer already has camera-to-UI projection helpers for world labels.

## Goals / Non-Goals

**Goals:**
- Make root-subject review spatially and semantically stable while attachment inspection changes.
- Recover horizontal choice-table space by removing arrow transport and using fixed one-character A/M controls.
- Keep the maximum Focus deck compact by laying Subject and Attachment out as two lanes rather than adding another full-width stacked row.
- Make authored sockets easy to locate on the animated model and selectable from either viewport or Socket table.
- Keep beacon projection, hit testing, status fitting, and responsive layout allocation-free in ordinary frames.
- Preserve current camera-fit semantics, Store/provider authority, root-only composition depth, and bounded thumbnail rendering.

**Non-Goals:**
- No catalog, source YAML, socket compatibility, pose-profile, baking, or publication schema changes.
- No recursive child-socket editing.
- No separate socket inspector window, modal, popover, or second reviewer screen.
- No persistent thumbnail or socket-overlay assets.
- No automatic camera refit when Socket, Content, root Pose, or child Pose changes.
- No Android/APK build as part of ordinary validation.

## Decisions

### 1. Use a two-lane split deck instead of five full-width stacked rows

Focus will use one flat bottom deck with two sibling lanes above the existing tool strip:

```text
┌──────────────────────── Focus deck ────────────────────────┐
│ SUBJECT                         ATTACHMENT                 │
│ M  [ visual model table...... ] A │ S  [ socket table.. ] M │
│ P  [ root pose table......... ] A │ C  [ visual content ] M │
│                                  │ CP [ child pose..... ] A │
│                    [G] [O] [R] [F]                         │
└────────────────────────────────────────────────────────────┘
```

`SUBJECT` and `ATTACHMENT` are semantic lane names, not mandatory extra header rows. The normal UI should use a subtle divider/background difference so the grouping costs essentially no vertical space.

Visual rows target about 50 logical px height; text rows remain about 30 px; tools remain about 26–28 px. Because the lanes are side by side, worst-case deck height is driven by the three-row Attachment lane instead of the sum of all five rows. Even on narrow widths, each lane can degrade to roughly one visible choice cell plus row key and A/M button while remaining horizontally scrollable.

Alternative rejected: stack Model, root Pose, Socket, Content, and child Pose as five full-width rows. It is simpler but increases deck height precisely when the redesign is supposed to protect the 3D viewport.

### 2. Horizontal tables are the navigation surface; Focus arrow buttons are removed

The existing `VoxelPreviewChoiceStrip` remains the base interaction primitive. Focus UXML removes all eight previous/next buttons. Model position such as `27/336` moves out of the row and into a reserved status slot so the Model table receives the recovered width.

Keyboard stepping remains: Up/Down changes Model and Left/Right changes root Pose. Child Pose stays directly selectable from its table for this change; no new keyboard chord is introduced.

Scrolling never selects. Direct cell activation and Auto progression update the same authoritative navigation state and only scroll the affected table enough to reveal its selection.

Alternative rejected: keep arrows as optional edge controls. They duplicate scrolling/direct selection and permanently consume roughly two cell-widths of useful horizontal space.

### 3. Split persistent root Pose from contextual child Pose without duplicating model state

`VoxelPreviewFocusNavigation` will evolve rather than be replaced. Its existing `_rootPoseIndices` and `_childPoseIndices` remain authoritative storage. The public/context API separates:

- root pose index/count/state, independent from structural target;
- selected child pose index/count/state, valid only for an assigned selected socket;
- `RootPoseAuto` and `ChildPoseAuto` instead of one context-sensitive `PoseAuto`.

The controller binds the left-lane `P` row only to root pose. The right-lane `CP` row binds only to the selected assigned child. Selecting an empty socket can therefore hide only `CP`; it never hides or changes the meaning of `P`.

Root and child playback still run on the same actor instance tree, but selection calls target the explicit root track or selected attachment track. No attachment must be selected merely to operate root Pose.

Alternative rejected: keep one Pose row visible and change its label between `P` and `CP`. That fixes disappearance but retains the hidden semantic switch that caused the UX problem.

### 4. Keep deterministic Auto review with an explicit Subject/Attachment phase

Automatic review stays single-threaded and deterministic rather than introducing racing independent timers. Add explicit auto state for Model, root Pose, Socket, Content, and child Pose plus a small coordinator phase (`Subject` or `Attachment`).

The progression contract is:
1. Subject phase: root Pose is the inner cycle when enabled.
2. On Subject completion, enter Attachment phase when any applicable attachment Auto row is enabled.
3. Attachment phase: child Pose → Content → Socket.
4. When enabled Attachment review completes, Model is the outer advance when Model is Auto.
5. If Model is Manual, the coordinator returns to the first enabled phase and continues that root model.

Manual selection resets only the relevant phase clock and preserves every A/M state. Model selection resets both lanes to the new model's deterministic baseline. The existing looping-pose and one-shot timing rules remain unchanged.

Alternative rejected: run root Pose Auto and child Pose Auto on independent clocks. It is simpler locally but makes Model Auto race against attachment review and makes complete-review ordering nondeterministic.

### 5. A/M controls are fixed-width semantic state buttons

Every applicable Auto-capable row uses a fixed-width button that displays only `A` or `M`. The letter never expands to `Auto`, `Manual`, `-`, or another density-dependent token. Tooltip/accessibility text carries the full state description.

Row-key density and tool-label density may still adapt to measured width, but the A/M reservation is constant. This removes responsive width churn and makes the remaining width belong to the table.

Alternative rejected: preserve full/compact/tight Manual/Auto labels. They spend width on information already encoded by a binary state button and make table width change across density levels.

### 6. Socket spotting uses pooled screen-space beacons projected from animated root sockets

Add one absolute, non-modal `socket-beacon-overlay` covering only the passive Focus viewport. On root-model change, it builds/reuses one beacon record per authored root socket. Ordinary frames update positions from the root render instance's current socket world matrices.

`VoxelPreviewFocusPresenter` exposes read-only root-socket world transforms by authoritative frame name/index; it does not expose renderer internals or mutate Store/provider data.

Beacon presentation:
- unselected socket: small neutral marker;
- selected socket: stronger marker/ring plus compact label;
- selection change: one short 0.5–0.8 s locate pulse, then static selected emphasis;
- Root pseudo-target: no spatial beacon;
- low density (normally up to four non-overlapping sockets): compact labels may be shown for all;
- crowded projection: unselected labels degrade to markers; selected label remains;
- label displacement may occur to avoid overlap, but the marker never moves away from the true projected socket position;
- selected off-screen socket: show one edge locator clamped to the passive viewport and avoiding the status/deck exclusion rectangles.

Compact beacon labels reuse socket compaction rules but may drop a trailing `.0` only when the resulting label remains unique for the current root model. For example, `Equip.Hand.Right.0` can display as `Hand.R`; if multiple sockets would collide under that shorthand, the distinguishing index remains. Authoritative frame identity is never changed.

Alternative rejected: permanently show every full authored frame over the model. Real names such as `Equip.Hand.Right.0` are too verbose and become unreadable as socket density grows.

### 7. Beacon overlay is visually interactive but not a picking surface

Beacon VisualElements use `PickingMode.Ignore`. This is deliberate: Hero Camera must continue receiving the original pointer stream even when a drag starts over a marker.

The controller extends its existing root pointer tracking in Focus mode:
- record pointer-down position when the event is in the passive viewport;
- mark the gesture moved once it exceeds the existing/tight tap tolerance;
- on pointer-up for an unmoved primary-pointer gesture, hit-test the nearest currently projected beacon within a small logical hit radius;
- if a beacon wins, select its authoritative Socket; otherwise preserve existing single/double-click viewport behavior.

Because hit testing happens after the gesture is classified, drag/orbit remains camera-owned. The overlay itself never stops propagation.

Alternative rejected: make each beacon a Button. Buttons are convenient but steal pointer ownership and make camera drags that begin on a socket marker unreliable.

### 8. Reuse projection math but separate socket layout from world-reference visibility

Socket projection can share the camera/world-to-viewport math used by reference labels, but socket beacons are their own Focus structure overlay. Turning Reference off hides grid/ruler/axis UI only; it does not hide socket beacons.

A small pure layout helper should own:
- world → panel projection;
- inside/outside classification;
- edge-locator clamping;
- compact label anchor side;
- overlap/density decisions;
- nearest-beacon hit testing.

This keeps projection behavior directly unit-testable without a live UI document.

### 9. Make the Focus status panel layout-owned, not text-owned

The top status panel gets a preferred fixed logical width (about 320 px) bounded only by available safe-area width; its current text never determines outer width.

Use stable slots:
- first line: `FOCUS` plus Model position such as `27/336`;
- second line: Size (flex slot), VPU, Tris, Facing (bounded slots).

Each slot has a preferred and minimum font size. Text fitting is invalidated only by value change, slot geometry change, font/language revision, or density revision. After the minimum size, single-line ellipsis is the fallback. Ordinary animation frames update neither width nor text measurement unless one of those inputs changed.

Alternative rejected: let `viewport-status` keep `align-self:flex-start` with intrinsic text width. It makes passive telemetry visibly jump as measurements/identity change.

### 10. Preserve current visual-choice virtualization and camera semantics

Model and Content keep the current bounded thumbnail window and pooled render targets. The split deck only changes their hosts and available width; it does not create a second renderer or change thumbnail authority.

Only Model change triggers automatic Fit. Socket beacon/table selection, Content, root Pose, and child Pose preserve camera framing. A beacon locate pulse is visual emphasis only and never moves the camera.

## Risks / Trade-offs

- **[Two lanes become narrow on small portrait screens]** → Keep row key + A/M reservations small, allow visual tables to show only one useful cell plus partial neighbor, and rely on horizontal swipe rather than stacking lanes.
- **[Five independent A/M states make automatic review harder to reason about]** → Use one explicit Subject/Attachment coordinator phase and cover every carry transition in pure navigation tests.
- **[Animated socket projection adds per-frame work]** → Pool beacon records/UI elements on model change; update only numeric positions/emphasis each frame; do not allocate strings, rebuild elements, or measure text in ordinary frames.
- **[Socket labels obscure a small model]** → Always keep markers small, show all labels only at low density, prioritize selected label, and degrade unselected labels to markers on overlap.
- **[Beacon tap conflicts with orbit]** → Keep overlay non-picking and perform tap-only hit testing in root pointer handling after movement classification.
- **[Off-screen locator overlaps HUD/deck]** → Clamp against a passive-viewport rectangle with top-status and bottom-deck exclusions.
- **[Status auto-fit becomes another per-frame measurement path]** → Cache text/geometry/font inputs and assert steady-state measurement counts in proof/tests.
- **[Navigation refactor accidentally changes camera or assignment behavior]** → Keep existing model-load/fit and per-socket assignment paths; change only pose addressing/auto coordination, with regression proof for unrelated state preservation.

## Migration Plan

1. Extend navigation state/tests to separate root Pose and child Pose plus Subject/Attachment Auto coordination while preserving existing model/socket/content storage.
2. Restructure Focus UXML into two lanes, remove arrow buttons/model-position row field, and bind fixed A/M controls.
3. Move model position into the stable status panel and add event-driven status text fitting.
4. Expose read-only root socket world transforms from the Focus presenter and add pure socket projection/layout tests.
5. Add the pooled socket-beacon overlay and Focus pointer hit testing; synchronize table ↔ beacon selection.
6. Update responsive layout tests for two-lane width allocation and the existing deck-height/safe-area budget.
7. Extend the graphics-enabled Focus proof for root Pose persistence, child Pose context, socket animation tracking, beacon tap/drag separation, off-screen locator, A/M labels, and stable status geometry.
8. Remove obsolete Focus arrow bindings/formatting only after parity is proven.
9. Run affected runtime/editor suites, strict OpenSpec validation, and intended-diff hygiene without invoking an Android/APK build.

Rollback can restore the prior single-column UXML/controller bindings and context-sensitive Pose projection while leaving catalog/provider data untouched; no persistent data migration is involved.
