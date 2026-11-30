# Design

## Context

See `proposal.md` for motivation and the `runtime-model-reviewer` delta for required behavior.

The current Focus reviewer already has:
- one flat bottom deck with M/S/C/P rows;
- fixed 32 px row height and a 28 px G/O/R/F tool strip;
- an event-driven `VoxelPreviewTextFitter` that shrinks value labels from 16 px to 12 px then relies on ellipsis;
- safe-area layout caching inside `UpdateSafeAreaLayout()`, even though the method is called from `Update()`;
- direct generic root-socket composition state and stable autoplay/navigation semantics.

The current weakness is presentation. Socket and Content still require repeated previous/next stepping, row/tool labels are permanently single-character, and the deck max-width is 680 px even when desktop/tablet width could show more descriptive text.

## Goals / Non-Goals

**Goals:**
- Optimize the Focus deck for human comprehension on wide screens without losing the current compact mobile behavior.
- Replace Socket/Content stepping with direct selectors while preserving the same navigation state and Auto behavior.
- Select full/compact/tight label density from resolved available width, not device-name or screen-width breakpoints.
- Keep all density/text fitting invalidation-driven and allocation-conscious.
- Preserve one interaction layer and the existing 25% usable-height ceiling.

**Non-Goals:**
- No searchable content selector in this change.
- No model selector combobox; Model remains sequential transport.
- No pose selector combobox; Pose remains sequential transport/autoplay.
- No change to socket compatibility, composition, camera, telemetry, autoplay order, Store assets, or Hero.Voxel.
- No persistent inspector/dialog/window opened from a selector.
- No implicit Android build.

## Decisions

### 1. Use direct UI Toolkit selectors for Socket and Content

Socket and Content rows become selector rows:

```text
wide:
Socket   [ Equip.Hand.Right.0          ▾ ]  Manual
Content  [ equipment.axe-03            ▾ ]  Auto

tight:
S        [ Hand.R.0                    ▾ ]  -
C        [ equipment.axe-03            ▾ ]  A
```

Use UI Toolkit `DropdownField`/popup behavior already available in the Unity runtime UI stack. The selector remains inside the existing row; only the transient choice popup leaves the deck's rectangle while open.

The controller owns index/identity mapping. Selection callbacks call the same navigation state transitions that previous/next buttons currently invoke, so composition/autoplay semantics remain centralized in `VoxelPreviewFocusNavigation`.

**Why:** direct selection scales better than repeated taps once socket/content inventories grow.

**Alternative considered:** keep arrows and add a long-press menu. Rejected because it introduces two interaction models for the same dimension and is less discoverable.

### 2. Keep Model and Pose as transport rows

Model and Pose retain previous/current/next controls because:
- model browsing is intentionally sequential across the catalog;
- pose browsing/autoplay is a sequence;
- existing keyboard navigation maps naturally to these dimensions.

The row skeleton stays fixed-height and single-line.

### 3. Separate authoritative identity from display formatting

Selection state always stores canonical identity/index, never the compact label.

Socket:
- authoritative: `Equip.Hand.Right.0`
- full display: `Equip.Hand.Right.0`
- compact display: `Hand.Right.0`
- tight display: `Hand.R.0`

Only known structural transformations are allowed:
1. remove a known leading namespace such as `Equip.` when necessary;
2. compact known side tokens such as `Right -> R`, `Left -> L`, `Center -> C`, `Any -> Any`;
3. preserve frame ordinal and remaining tokens.

If compaction still does not fit, ordinary font shrink/ellipsis applies.

Content:
- the underlying choice remains `(ChildModelId, ChildAnchorFrame)`;
- if a child occurs only once in the current compatible set, closed display uses its model id;
- if the same child appears with multiple compatible anchors, display uses `model-id · anchor`;
- no invented abbreviation of model ids.

The popup list uses full authoritative/disambiguated labels regardless of closed-state density. Tooltip/descriptive metadata also retains the complete identity.

### 4. Introduce three semantic density tiers

Define stable presentation tiers:

```text
FULL
  Model / Socket / Content / Pose
  Auto / Manual
  Grid / Orthographic|Perspective / Reference / Fit

COMPACT
  M / S / C / P
  A / M
  Grid / Ortho|Persp / Ref / Fit

TIGHT
  M / S / C / P
  A / -
  G / O|P / R / F
```

Row chrome density and tool-strip density are computed independently from their own resolved widths. This avoids forcing row labels to become terse merely because the projection tool has a long full label.

**Why:** independent density maximizes readability while keeping each horizontal group internally consistent.

### 5. Choose density by measured fit, not breakpoints

For each responsive group, maintain immutable label descriptors for all states and tiers.

A density candidate fits only when:

```text
fixed tap-target widths
+ inter-control gaps
+ candidate label widths
+ required selector/value minimum width
<= resolved available width
```

Evaluate FULL first, then COMPACT, then TIGHT.

For stateful controls, width calculation uses the widest possible state at that tier:
- Full projection reserves max(`Orthographic`, `Perspective`);
- Compact projection reserves max(`Ortho`, `Persp`);
- Tight projection reserves max(`O`, `P`);
- mode state reserves the widest Auto/Manual representation for that tier.

Therefore toggling projection or Auto/Manual cannot by itself cause width oscillation.

### 6. Preserve value space before label verbosity

Horizontal priority is:

1. minimum usable/touch target sizes;
2. required gaps/padding;
3. minimum model/socket/content/pose value field width;
4. descriptive label verbosity.

The density engine shortens control labels before it reduces the semantic value field below its configured minimum.

After density is chosen, the existing value fitter remains responsible for:
- preferred font size;
- decreasing to readable minimum;
- ellipsis.

This keeps the concerns separate: density handles UI chrome; text fitting handles identities.

### 7. Use geometry/state invalidation instead of per-frame measurement

Add a small responsive-layout controller/state object with cached inputs:
- resolved deck width;
- resolved tool-strip width;
- row visibility mask;
- font/language revision or equivalent display-source revision;
- safe-area/layout revision;
- current state labels that affect display candidates.

Register `GeometryChangedEvent` on the deck/tool strip and invalidate when:
- selector/pose row visibility changes;
- panel/safe-area geometry changes;
- font/language changes;
- a display state changes whose label set differs.

Apply recomputation once after layout stabilization, not directly in a loop of geometry callbacks.

`Update()` may continue calling the cheap safe-area guard, but density measurement SHALL remain behind cached invalidation and SHALL NOT execute ordinary-frame text measurement.

**Alternative considered:** fixed width thresholds. Rejected because fonts, localization, safe areas, and actual resolved panel size make hard-coded breakpoints unreliable.

### 8. Add small hysteresis around density transitions

To prevent repeated FULL/COMPACT flipping from sub-pixel layout changes, the current density remains active until:
- it no longer fits by more than a small tolerance; or
- the next more descriptive tier has a small positive spare-width margin.

The exact tolerance is an implementation constant validated by deterministic tests, not a user-facing breakpoint.

### 9. Increase the desktop/tablet deck width budget

Raise the Focus deck maximum width from the current 680 px to approximately 820 px while still clamping to usable safe-area width.

This increases horizontal readability without increasing vertical viewport occupation. The 25% usable-height ceiling remains unchanged.

The exact final max width may be tuned slightly during implementation if tests show Tiny5 Duo measurement requires a nearby value, but it should remain in this wider desktop/tablet range.

### 10. Keep selectors bounded and non-modal

The selector popup is transient and belongs to the same interaction task:
- no secondary full-screen surface;
- no dialog confirmation;
- no persistent nested navigation state;
- long lists scroll within available panel space.

Opening/dismissing a selector must not change camera, autoplay mode, pose, or assignments unless an actual value is selected.

### 11. Preserve Auto semantics with direct selection

Selecting Socket/Content from a dropdown is treated exactly like manual stepping of an Auto row:
- selection takes effect immediately;
- that row's cycle clock resets from the new value;
- Auto remains enabled;
- unrelated rows keep their states.

No special combobox-owned review state is introduced.

## Risks / Trade-offs

- **[Dropdown popup styling differs from existing custom buttons]** → Keep popup behavior native to UI Toolkit and style the closed field to match the reviewer; avoid custom menu infrastructure.
- **[Very long content lists become cumbersome]** → Keep lists bounded/scrollable now; searchable selection is a separate future change if real catalog size proves it necessary.
- **[Responsive density could oscillate after text changes]** → Reserve widest state labels, cache measurements, and use a small hysteresis margin.
- **[Socket compaction could hide meaningful identity]** → Only apply deterministic structural token compaction; full identity remains in the popup and tooltip.
- **[Wider deck could dominate small landscape screens]** → Clamp to usable safe-area width and preserve the existing height ceiling; max-width is only an upper bound.
- **[Geometry callbacks can cascade]** → Coalesce invalidations and recompute after layout settles rather than measuring synchronously from every callback.
- **[Tests become font-sensitive]** → Test density selection using deterministic width inputs/pure measurement policy where possible, and use integration tests only for rendered hierarchy/behavior.

## Migration Plan

1. Add pure responsive-label descriptors/density selection policy with runtime tests before changing UXML.
2. Replace Socket/Content arrow groups with selector fields while adapting controller bindings to existing navigation state.
3. Add authoritative/display label formatting and selector synchronization.
4. Add responsive row/mode/tool labels and widen the deck max-width.
5. Integrate geometry invalidation with existing text fitting/safe-area caching.
6. Update Editor UI-tree/responsive tests and the real Focus Play Mode proof.
7. Run full runtime/Editor reviewer suites, Focus proof, strict OpenSpec validation, allocation checks, and no-APK verification.

Rollback can restore the previous Socket/Content transport controls and tight-only labels without changing review-state/catalog/provider data.
