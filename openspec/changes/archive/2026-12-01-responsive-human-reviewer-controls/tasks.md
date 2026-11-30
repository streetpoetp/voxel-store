# Tasks

## 1. Responsive density policy

- [x] 1.1 Add full/compact/tight label descriptors for row keys, Manual/Auto state, and Grid/Projection/Reference/Fit, plus a pure measured-width density selector that reserves the widest stateful label per tier; verify runtime tests cover full→compact→tight fallback, width growth promotion, projection-state stability, and hysteresis near thresholds.
- [x] 1.2 Separate chrome-density fitting from existing identity text fitting, preserve minimum value-field/tap-target widths before label verbosity, and verify runtime tests prove unchanged geometry/state does not recompute density or value fitting.
- [x] 1.3 Add deterministic socket display compaction and content disambiguation helpers without mutating authoritative identities; verify tests cover full socket frame, known-prefix removal, side-token compaction, unique child display, duplicate-anchor disambiguation, and ellipsis fallback.

## 2. Direct Socket and Content selectors

- [x] 2.1 Replace Socket and Content previous/next controls in the Focus UXML with UI Toolkit selector fields while keeping Model/Pose transport controls and row-owned mode buttons; verify Editor UI-tree tests prove the old S/C arrow buttons are gone, both selectors live inside the single bottom deck, and no persistent nested control surface is introduced.
- [x] 2.2 Populate Socket with Root plus every authored root socket and Content with empty plus every compatible child/anchor choice, maintain index/identity mappings independently from display labels, and verify runtime/controller tests cover Root, empty socket, assigned content, multiple anchors for one child, and selector refresh when Model/Socket changes.
- [x] 2.3 Route selector value changes through the existing navigation state so direct S/C selection resets that row's automatic cycle clock while preserving Auto and unrelated row state; verify tests cover manual selector changes in Manual and Auto modes without changing camera framing or composition outside the selected dimension.
- [x] 2.4 Bound long selector lists to usable panel space with scroll behavior and preserve full authoritative choice text in the popup/tooltip even when the closed selector is compacted; verify Editor/Focus proof coverage with long synthetic Socket/Content inventories.

## 3. Human-readable responsive deck

- [x] 3.1 Replace fixed one-character row/mode/tool text with responsive label surfaces and apply independently measured row-chrome and tool-strip densities; verify UI/controller tests cover wide full labels, medium compact labels, and narrow tight labels with stable control order and state.
- [x] 3.2 Increase the Focus deck desktop/tablet max-width from the current 680 px to the wider human-readable design range while clamping to safe-area width and preserving the 25% usable-height ceiling; verify portrait/landscape/safe-area tests keep all visible rows single-line and the 3D viewport dominant.
- [x] 3.3 Integrate density invalidation with GeometryChangedEvent, safe-area/layout caching, row visibility, and display-state changes, coalescing recalculation after layout stabilization; verify focused tests prove no ordinary-frame text measurement/density recomputation and no oscillation across small sub-pixel width changes.
- [x] 3.4 Preserve the existing shrink→minimum-font→ellipsis behavior for Model/Content/Pose identities after density selection and apply structure-aware Socket compaction before generic shrink/ellipsis; verify long-value tests do not resize neighboring controls or increase deck height.

## 4. Integrated human reviewer proof

- [x] 4.1 Update the real Focus Play Mode proof to exercise direct Socket/Content selection, full authoritative popup choices, compact closed labels, direct selection while Auto remains enabled, and unchanged camera/composition semantics; verify the proof exits successfully through the canonical reviewer scene.
- [x] 4.2 Extend responsive proof coverage across representative wide, medium, narrow, portrait, landscape, and safe-area widths, including projection state changes that must not change density unexpectedly and selector lists that require scrolling.
- [x] 4.3 Run the complete runtime reviewer and Editor reviewer suites, real Focus proof, strict OpenSpec validation, and git diff checks; verify no new steady-state per-frame allocation/measurement path, validation-generated Unity scene/font noise is excluded from intended changes, and no Android Player/APK build is invoked.
