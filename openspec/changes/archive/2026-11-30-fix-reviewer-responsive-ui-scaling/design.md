# Design

## Context

See proposal.md for motivation. The reviewer currently uses one UI Toolkit document for Editor Play Mode and Player. Its committed PanelSettings serializes `m_ScaleMode: 1`; in Unity 6 that is `ConstantPhysicalSize`, with a 96 DPI reference. On high-DPI Android devices this multiplies logical UI size by device DPI and causes the bottom deck to occupy most of a portrait screen.

The UXML hierarchy is already appropriate for responsive layout: passive viewport status, a flex spacer, then a bottom interaction deck with two navigation rows and wrapping secondary controls. Current safe-area handling maps only the bottom inset into panel space.

## Goals / Non-Goals

**Goals:**
- Make reviewer UI density depend on screen geometry rather than reported physical DPI.
- Use one orientation-neutral scaling policy for portrait and landscape.
- Keep the existing UXML interaction model and Hero Camera ownership.
- Make the canonical PanelSettings policy reproducible by reviewer scene authoring.
- Apply safe-area constraints for all four edges and update them when runtime screen geometry changes.
- Add deterministic tests for scaling configuration and representative portrait/landscape layout budgets.

**Non-Goals:**
- Redesign reviewer navigation, model/pose semantics, camera interaction, game-stage rendering, or reference-overlay behavior.
- Add device-specific layouts or separate portrait/landscape UXML trees.
- Change Hero.Voxel or provider APIs.
- Build an Android APK as part of normal implementation or validation.

## Decisions

### 1. Use ScaleWithScreenSize instead of ConstantPhysicalSize

Set the reviewer PanelSettings to `PanelScaleMode.ScaleWithScreenSize`. Physical DPI must not participate in reviewer sizing.

Alternative considered: keep ConstantPhysicalSize and tune ReferenceDpi. Rejected because Android DPI reports vary by device and would preserve the same root failure mode.

### 2. Use a square 800 x 800 reference with Expand

Use reference resolution `800 x 800` and `PanelScreenMatchMode.Expand`.

A square reference makes the short screen edge the stable density constraint. Expand keeps the logical panel at least 800 units on the short edge:
- portrait screens gain vertical logical space;
- landscape screens gain horizontal logical space;
- autorotation does not require changing panel policy.

Alternative considered: a portrait reference such as 1080 x 1920 with MatchWidthOrHeight. Rejected because the project permits portrait and landscape autorotation and that policy biases one orientation.

### 3. Keep the current UXML hierarchy and constrain the deck

Do not create a second mobile layout. Preserve the existing flex column and wrapping secondary controls. Add only responsive USS constraints needed after screen-relative scaling, including a compact deck maximum width around 760 logical units so tablets/landscape displays do not stretch the interaction deck across the full screen.

The deck height is validated against a 40% usable-panel-height budget in representative portrait/landscape layouts. This is a regression guard, not a fixed runtime height.

### 4. Make scene authoring authoritative for panel scaling

`RuntimeModelReviewerSceneAuthoring.EnsureShellScene()` shall configure the loaded/created PanelSettings to the canonical scale mode, reference resolution, and screen-match mode before persisting the scene shell. The committed asset remains the checked-in runtime value; authoring code prevents regeneration from drifting.

### 5. Generalize safe-area mapping to four edges

Replace bottom-only mapping with a screen-to-panel inset calculation:
- left = safeArea.xMin
- right = screenWidth - safeArea.xMax
- bottom = safeArea.yMin
- top = screenHeight - safeArea.yMax

Map horizontal insets by panelWidth/screenWidth and vertical insets by panelHeight/screenHeight. Apply the resulting inset budget to the reviewer root/deck without changing selection, camera, context, or autoplay state. Recompute when screen dimensions or safe-area geometry change.

### 6. Test configuration and layout separately

Editor tests assert the persisted PanelSettings and scene-authoring policy. Runtime tests cover inset conversion and responsive layout-budget calculations using representative portrait and landscape dimensions. Existing reviewer UXML tests continue to prove every explicit control remains in the bottom deck.

A real-device screenshot can be used as final visual evidence when available, but implementation validation must not require building an APK unless explicitly requested.

## Risks / Trade-offs

- **Risk: 800 logical units makes controls too small on very small phones** -> Preserve existing touch target sizes in logical units and validate representative narrow portrait widths before reducing any control size.
- **Risk: wrapped secondary controls still create a tall deck on narrow screens** -> Add width constraints and layout-budget tests; change secondary-control grouping only if the existing wrap cannot meet the 40% contract.
- **Risk: safe-area mapping is wrong after rotation** -> Cache the last screen/safe-area geometry and recompute whenever any component changes; test asymmetric edge insets.
- **Risk: authoring rewrites PanelSettings unexpectedly** -> Limit authoring to the canonical reviewer PanelSettings fields and cover them with Editor tests.

## Migration Plan

1. Update the committed reviewer PanelSettings to the canonical screen-relative policy.
2. Make scene authoring enforce the same policy.
3. Generalize safe-area/layout calculations and add responsive USS constraints.
4. Run reviewer EditMode/runtime tests and Play Mode proof where the current Unity project state permits it.
5. Preserve the no-APK default; device validation is optional unless explicitly requested.

Rollback is a normal source revert of the reviewer PanelSettings/layout changes; no Store content or provider data migration is involved.
