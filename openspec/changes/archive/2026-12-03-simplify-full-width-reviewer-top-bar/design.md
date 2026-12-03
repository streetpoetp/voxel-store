# Design

## Context

The current `viewport-status` is capped at 320px by both USS and `UpdateSafeAreaLayout()`. It contains Mode and model Index in a heading, Model identity in a separate row, and Size/VPU/Tris/Facing metrics. `FitStatusLabel()` already provides cached per-label text measurement and bounded font shrinking.

## Goals / Non-Goals

**Goals:**
- Use the full safe-area content width for the status bar.
- Keep one stable top-bar height independent from text values.
- Remove Mode, Facing, and Index rather than hiding them.
- Reuse the existing cached label-fit mechanism for Model, Size, VPU, and Tris.

**Non-Goals:**
- No change to bottom-deck Grid/Focus controls.
- No removal of the orientation compass or world-axis reference.
- No new responsive framework or per-frame measurement path.

## Decisions

### 1. Keep one horizontal four-slot bar

`viewport-status` becomes a fixed-height horizontal bar. Model receives flexible remaining width; Size grows within the metrics group; VPU and Tris remain compact bounded slots. No automatic wrapping is allowed.

### 2. Safe-area width is authoritative

`UpdateSafeAreaLayout()` assigns the full root content width (`panelWidth - root horizontal padding - safe-area insets`) instead of clamping to 320px. Current label text never participates in outer width or height calculation.

### 3. Reuse per-slot autosizing

`FitStatusLabelsIfNeeded()` tracks Model/Size/VPU/Tris text and resolved widths. Model gets a larger preferred size but each slot independently shrinks to its own minimum. Existing overflow/ellipsis remains the terminal fallback.

### 4. Remove redundant label ownership

`mode-name`, `model-position`, and `model-facing` are removed from UXML and controller state. Grid/Focus state remains in the bottom deck; world facing remains represented by the orientation compass/reference system.

## Risks / Trade-offs

- [Very narrow screens can still force small text] → Preserve readable minimum sizes and then ellipsize rather than changing bar height or wrapping.
- [Model identity now duplicates the selected Model row in Focus] → This is deliberate: the top bar is the passive asset identity/measurement surface, while the deck remains the manipulation surface.
