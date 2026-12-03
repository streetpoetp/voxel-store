# Design

## Context

See `proposal.md` for motivation and `specs/runtime-model-reviewer/spec.md` for observable behavior.

Focus currently places Model/root Pose in a left Subject lane and Socket/Content/child Pose in a right Attachment lane. Every selector already uses `VoxelPreviewChoiceStrip`, which provides horizontal scrolling, fixed per-strip cell widths, bounded visible/overscan virtualization, rendered-model thumbnail targets, tap-vs-drag suppression, selected styling, and selected-cell reveal. The controller's responsive logic still halves deck width into `laneWidth` and adapts row labels around that split.

The reviewer already owns the richer data needed for more informative cells without a new data source: models expose kind, authored poses, root sockets, triangle count, and baked assembly; socket choices expose child model and anchor; root sockets expose capability and side; poses expose exact name and loop state. Socket beacons, camera behavior, status fitting, root/child pose separation, and deterministic Auto progression can remain unchanged.

## Goals / Non-Goals

**Goals:**
- Make all Focus selectors use one predictable `KEY | swipe list | A/M` geometry.
- Give every selector essentially the full deck width while keeping fixed choice-cell widths and bounded virtualization.
- Surface more useful truth about visible choices using existing preview/catalog data and the existing thumbnail renderer.
- Separate selection controls from Grid/Projection/Reference/Fit tools without introducing another screen or depth level.
- Simplify responsive behavior so viewport width controls only how many fixed-width cells are visible.

**Non-Goals:**
- No navigation-state rewrite or change to root Pose versus child Pose ownership.
- No change to deterministic Auto ordering, timing, socket assignment semantics, owned-part references, or root-only composition depth.
- No new image assets, thumbnail cache format, external preview service, or persistent generated UI data.
- No change to socket-beacon projection/hit testing, camera fit/orbit behavior, top status semantics, or Store/provider authority.
- No Android/APK build as part of ordinary implementation or validation.

## Decisions

### 1. Replace semantic lanes with one selection-row stack

Focus UXML will place the five possible rows directly in one ordered stack:

```text
M  | [ fixed-width model cells................ ] | A/M
P  | [ fixed-width root-pose cells............ ] | A/M
S  | [ fixed-width socket cells............... ] | A/M
C  | [ fixed-width content cells.............. ] | A/M
CP | [ fixed-width child-pose cells........... ] | A/M
-----------------------------------------------------
     [ Grid ] [ Projection ] [ Reference ] [ Fit ]
```

Rows remain contextually visible exactly as today: M always; P only for a pose-authored root; S according to the existing structural-target policy; C only for an authored selected socket; CP only for assigned pose-authored content. Removing a row never repurposes another row.

The current `focus-lanes`, `subject-lane`, and `attachment-lane` wrappers become obsolete. Shared USS classes define one `selection-row` geometry rather than separate semantic-lane geometry.

Alternative rejected: retain two visual lanes and only enlarge cells. Half-width lane allocation is the primary reason the swipe lists reveal too little information and would continue to produce different spatial grammar for otherwise identical selectors.

### 2. Keep one fixed cell width per presentation class

Choice width is stable and independent from device width or label density. Initial logical targets are:

- visual Model/Content cells: `116px` pitch;
- compact Pose/Socket/child-Pose cells: `124px` pitch;
- row key reservation: approximately `24px`;
- A/M reservation: existing fixed `28px`.

These values are fixed presentation constants, not fit-to-count calculations. Portrait therefore shows fewer complete cells plus a partial neighbor; landscape shows more cells. The partial trailing cell is desirable because it communicates horizontal reachability without another affordance.

Implementation may tune a constant by a few logical pixels during graphics proof if required for the existing height/touch constraints, but it must remain fixed for that presentation class across screen widths.

Alternative rejected: calculate card width from available row width. Fit-width cards make selection geometry change across devices and inventories, weaken muscle memory, and make virtualization/scroll offsets less predictable.

### 3. Reuse `VoxelPreviewChoiceStrip`; do not add a second selector implementation

`VoxelPreviewChoiceStrip` remains the single scrolling/virtualization primitive. Preserve fixed pitch positioning, visible + overscan window calculation, recycled cells/render targets, drag-suppressing activation, authoritative-index selection, and `EnsureSelectedVisible()` for direct and programmatic changes. The internal horizontal `ScrollView` remains only as the clipped content viewport; its built-in scrollers stay hidden.

The selected item remains a normal cell with selected styling; no separate selected-value label is introduced. Manual selection caused by direct tapping, keyboard navigation, or beacon synchronization uses the selected-index reveal path. Auto progression updates the same authoritative selected index but suppresses `EnsureSelectedVisible()` so a user can browse elsewhere in the list while Auto continues cycling. Responsive/layout refreshes also preserve the current horizontal offset; they only resynchronize native-scroller range/thumb geometry and visible-cell virtualization.

Alternative rejected: snapping selection to the centered card after swipe. Browsing would then mutate model/socket/content/pose state unintentionally, especially dangerous for Content because selection has composition side effects.

### 4. Use visual space for recognition before metadata

`VoxelPreviewChoiceItem` already carries `Label`, `Secondary`, and optional `VisualModel`. The screenshot review showed that filling every available line makes the deck denser without improving scan speed. Keep the existing data model, but reserve secondary text for Content anchor disambiguation where it directly changes the selectable physical pairing.

Planned presentation:
- Model visual cell: rendered model preview + short model identity; no normal-card pose/socket summary.
- Content visual cell: rendered child-model preview + short child identity + compact child-anchor identity, shown even when that model contributes only one compatible anchor.
- Socket text cell: compact frame identity only.
- root/child Pose text cell: exact pose name only.
- Empty Content and Root remain explicit semantic cells without fabricated preview metadata.

The visual thumbnail receives the reclaimed vertical space, and the selected cell receives stronger contrast without changing its border box. Long text still ellipsizes inside the fixed cell; authoritative identities stay unchanged.

Alternative rejected: add tooltips/popovers as the primary home for extra information. They are poor mobile affordances and reintroduce interaction depth.

### 5. Row keys and A/M are stable; only tool labels remain responsive

Selection rows always use `M`, `P`, `S`, `C`, and `CP`. A/M remains one fixed-width button displaying only `A` or `M`.

The controller no longer needs to choose Full/Compact/Tight density for row-key text or calculate row required width from half-lane geometry. Socket display compaction is based on the fixed socket-cell presentation rather than current deck width.

Tool labels may continue adapting between descriptive and compact forms because they do not affect choice-list pitch. Responsive measurement therefore narrows to the tools bar plus existing status fitting.

Alternative rejected: expand row keys to Model/Pose/Socket/Content on wide layouts. That spends width without revealing additional selectable information and makes the supposedly universal row grammar visually unstable.

### 6. Make the tools bar a separate equal-share row

Grid, Projection, Reference, and Fit remain at the bottom but become a structurally separate sibling after the selection-row stack. Each tool receives an equal flex share of the available tools-bar width, while label density chooses the best fitting text (`Grid`/`G`, `Orthographic`/`Ortho`/`O`, etc.).

The tools bar has no choice-strip semantics and no A/M control. This keeps two clear interaction types in Focus: selection rows and global review tools.

Alternative rejected: keep tools centered at intrinsic button widths. Equal shares are easier to scan/tap and make the bar independent from label-length changes.

### 7. Preserve Auto progression as navigation logic, not layout logic

The existing deterministic coordinator remains behaviorally unchanged:

1. root Pose cycle when enabled;
2. child Pose cycle for selected assigned content when enabled;
3. Content advance when enabled;
4. Socket advance when enabled;
5. Model advance when enabled.

The implementation may retain internal phase names if they remain useful, but no UXML/USS geometry, responsive calculation, or user-facing label depends on `Subject` versus `Attachment` lanes.

Alternative rejected: refactor Auto coordination while redesigning the deck. It would mix a proven state-machine concern into a presentation change and greatly enlarge regression risk.

### 8. Let visible rows own their natural height

The screenshot review showed two failures in the capped layout: Model thumbnails remained too small, and Content/weapon thumbnails were effectively icons. Model and Content therefore share the same visual-list geometry: `108px` row, `106px` strip shell, `94px` clipped content viewport, `92px` visual cell, `70px` rendered-model thumbnail, and a separate themed `10px` native `Scroller` below the viewport with a `2px` gap. Text rows use a `34px` row, `32px` strip shell, `20px` content viewport/chip, and the same `10px` scroller.

The deck no longer receives a runtime `maxHeight`. Safe-area code positions the root/deck but does not truncate it. Focus always reserves the full five-row stack (`M/P/S/C/CP`); semantic applicability changes only enabled state, never row visibility. This makes Root-to-authored-socket transitions height-stable while keeping unavailable controls visibly disabled. When width is constrained, the reviewer changes only visible horizontal neighbor count.

Alternative rejected: keep any percentage/minimum deck-height cap. The screenshots demonstrate that clipping an applicable list is worse than allowing the deck to consume the height required by its review controls.

### 9. Use a separate themed Unity native horizontal `Scroller`

The internal horizontal `ScrollView` remains the content viewport but both built-in scrollers are hidden. A separate Unity UI Toolkit `Scroller` is created as a sibling below the viewport. Its range/value stay synchronized with `ScrollView.scrollOffset`, viewport width, and total fixed-pitch content width. `Scroller.Adjust(visibleRatio)` keeps the thumb proportional to the visible fraction. The low/high arrow buttons are hidden, and USS themes the remaining track/drag handle as a compact 10px dark control. Custom strip-level wheel/mouse-drag handlers remain removed. The existing per-cell tap-versus-drag suppression remains only to prevent accidental cell activation during native panning.

### 10. Frame thumbnails by projected orthographic extents

The old thumbnail camera used `bounds.extents.magnitude`, effectively a bounding-sphere radius. That leaves excessive empty space for long, thin weapons. `FrameCamera` now projects the world-axis-aligned bounds extents onto the chosen thumbnail camera right/up/forward axes. Orthographic size is based on the larger projected half-width/half-height with a small 6% margin, while depth controls camera distance and clipping planes. This keeps the entire object visible while making equipment fill substantially more of the fixed 70px thumbnail.

## Risks / Trade-offs

- **[Two 70px visual rows consume more viewport]** → Accept the cost because Model/equipment recognition and stable deck geometry are core reviewer functions; non-applicable C/CP rows remain visible but disabled.
- **[Native panning can accidentally select a card]** → Keep the existing per-cell 8px tap tolerance so movement suppresses cell activation without duplicating viewport scrolling logic.
- **[Scrollbar steals content height]** → Keep the Unity `Scroller` outside the clipped viewport in its own fixed 10px slot; never rely on the `ScrollView`'s overlaid internal scroller geometry.
- **[Thin weapons still look tiny inside a 70px Image]** → Frame from projected orthographic extents rather than bounding-sphere radius.
- **[Wider fixed visual cells reduce neighbor count on small phones]** → Preserve a partial next cell and horizontal swipe; never make cell width responsive just to show more complete items.
- **[Secondary metadata makes the compact deck visually noisy]** → Show secondary text only where it disambiguates Content anchor selection; keep Model, Pose, Socket, and child Pose focused on recognition and identity.
- **[Always showing Content anchor shortens model-label space]** → Keep the anchor on the secondary line, compact it deterministically, and preserve full authoritative identity internally.
- **[Removing row-label density could leave stale responsive code]** → Collapse row responsiveness to fixed key/control reservations and retain only tool/status measurement paths; cover steady-state recomputation counts in tests/proof.
- **[Layout-only work accidentally changes Auto or composition state]** → Leave `VoxelPreviewFocusNavigation`, presenter attachment state, and owned-part-reference behavior untouched unless a strictly necessary integration adjustment is proven.
- **[Choice-strip width changes invalidate virtualization assumptions]** → Keep window calculation pitch-based and update synthetic long-inventory tests to the new fixed constants while preserving the bounded active-target limit.

## Migration Plan

1. Add/adjust pure choice-strip tests for selected-cell reveal and fixed-pitch windows using the new presentation constants.
2. Restructure Focus UXML from two lanes to one selection-row stack plus a separate tools bar, with shared row classes and no Subject/Attachment layout nodes.
3. Update USS for fixed visual/text cell pitches, compact stacked-row heights, selected styling, and equal-share tool buttons.
4. Simplify controller responsive allocation from half-lane width to full-row width; make M/P/S/C/CP stable and keep only tool-label density adaptive.
5. Prioritize Model/Content thumbnail recognition, keep Pose/Socket/child-Pose cells single-line, and reserve secondary text for Content anchor context while preserving thumbnail rendering/recycling.
6. Update `Preview/README.md` so the documented reviewer controls match the fixed five-row order, enabled/disabled applicability grammar, and Auto progression.
7. Update Editor tests that currently assert two-lane classes and add structure/geometry assertions for the universal row pattern and separate tools bar.
8. Update the graphics-enabled Focus proof for fixed cell widths, separate themed native horizontal scrollers, 70px Model/Content previews, selected-cell reveal, bounded 336-model resources, fixed deck height across Root/socket transitions, tool-bar separation, and safe-area positioning without deck clipping.
9. Add native-scroller structure/theme checks, assert custom strip-level drag scrolling remains removed, and validate projected thumbnail framing through the graphics proof.
10. Run affected runtime/editor suites, graphics proof, strict OpenSpec validation, and intended-diff hygiene. Do not build an APK.

Rollback is a direct revert of the Focus UXML/USS/controller/choice-strip/test changes; no persisted reviewer or Store data requires migration.
