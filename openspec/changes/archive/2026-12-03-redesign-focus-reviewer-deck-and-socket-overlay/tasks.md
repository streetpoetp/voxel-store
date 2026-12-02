# Tasks

## 1. Split Subject and Attachment pose state

- [x] 1.1 Extend `VoxelPreviewFocusNavigation` to expose root-pose and selected-child-pose indices/counts independently while preserving existing per-model root pose and per-socket child pose storage; verify runtime navigation tests show Socket selection never changes root Pose and Content replacement resets only the affected child pose baseline.
- [x] 1.2 Replace the single context-sensitive Pose Auto state with explicit root-Pose and child-Pose A/M state plus a deterministic Subject/Attachment coordinator phase; verify runtime tests cover root-pose wrap, child-pose→Content→Socket carry, all-Auto model carry, Model-only Auto, static root/child cases, and manual selection restarting only the relevant phase without disabling Auto.
- [x] 1.3 Update Focus pose application so root Pose always targets the root animation track and child Pose targets only the selected assigned-child track; verify runtime tests prove each pose change preserves playback state on every unrelated instance and never triggers camera fit.

## 2. Redesign Focus as a compact two-lane scroll-table deck

- [x] 2.1 Restructure Focus UXML into side-by-side Subject and Attachment lanes above the shared tool strip, with `M`/root `P` on Subject and `S`/`C`/`CP` on Attachment; verify Editor UXML tests require both lane containers, keep one flat deck, and reject a second-level window/dialog surface.
- [x] 2.2 Remove all Focus previous/next arrow buttons and the row-owned model-position field, keeping horizontal choice tables as the pointer/touch navigation surface while Up/Down still steps Model and Left/Right steps root Pose; verify runtime/editor tests find no obsolete arrow bindings and direct table selection preserves existing model-fit/camera semantics.
- [x] 2.3 Bind every applicable row to one fixed-width `A`/`M` button and remove responsive `Manual`/`Auto`/`-` label variants from Focus rows; verify responsive/UI tests assert A/M text is stable across Full/Compact/Tight densities and recovered width belongs to the table.
- [x] 2.4 Adapt two-lane responsive sizing so visual rows, text rows, lane divider, and tools remain single-line inside safe area while the worst applicable Attachment lane stays within the existing 25%-of-usable-height budget; verify portrait, landscape, narrow-width, and safe-area layout tests including a width where each lane exposes only one useful visual cell.

## 3. Stabilize the top Focus status panel

- [x] 3.1 Give `viewport-status` a layout-owned preferred width bounded by safe area, move Model position (for example `27/336`) into a reserved status slot, and divide metrics into stable single-line slots; verify Editor layout tests show changing model/inspection metrics cannot change outer status-panel width at fixed geometry.
- [x] 3.2 Add event-driven status text fitting with preferred/minimum font sizes and ellipsis fallback, invalidated only by text/slot/font/density changes; verify unit/proof instrumentation shows ordinary animation frames do not repeat status text measurement when inputs are unchanged.

## 4. Add spatial socket-beacon layout and presentation

- [x] 4.1 Expose read-only current root-socket world transforms from the Focus presenter using authoritative root socket frames without exposing mutable renderer/provider state; verify runtime tests compare returned socket matrices with the root render instance and show pose playback moves the reported socket position.
- [x] 4.2 Add a pure socket-overlay layout helper for world-to-panel projection, compact unique display labels, visible/off-screen classification, edge-locator clamping, label-side/overlap decisions, and nearest-marker hit testing; verify unit tests cover `Equip.Hand.Right.0`→`Hand.R` when unique, retained disambiguation when not unique, behind/off-screen sockets, overlap degradation, and hit-radius/tap selection.
- [x] 4.3 Add a pooled non-picking Focus socket-beacon overlay that creates/reuses one record per authored root socket, updates marker positions from animated socket transforms, shows selected emphasis plus one-shot locate pulse, degrades crowded unselected labels to markers, and shows a selected edge locator; verify runtime/editor tests assert Root has no fabricated marker, no-socket models allocate no beacons, and steady-state frames do not rebuild beacon elements or label strings.
- [x] 4.4 Keep socket beacons independent from the world Reference overlay and outside camera-fit bounds; verify tests show Reference off hides grid/ruler/axes but not beacons, and selecting/locating a beacon never changes Focus camera framing.

## 5. Synchronize viewport socket spotting with the Attachment lane

- [x] 5.1 Extend Focus viewport pointer tracking so beacon UI remains `PickingMode.Ignore`, drag/orbit gestures continue to Hero Camera, and only a primary-pointer tap within tolerance performs nearest-beacon hit testing; verify pointer tests cover tap-select, drag-across-beacon with no selection, double-click Fit preservation, and deck gestures remaining isolated.
- [x] 5.2 Route beacon activation through the same authoritative Socket selection path as the Socket table and route table selection back to beacon emphasis; verify tests show table→beacon and beacon→table synchronization, selected-cell reveal, no assignment mutation on other sockets, and no root-Pose change.
- [x] 5.3 Bind contextual Content and `CP` visibility to the selected Socket assignment while keeping Subject `M`/root `P` stable; verify tests cover Root, empty socket, pose-authored child, static child, and socket-to-socket transitions without root Pose disappearance.

## 6. Real Focus proof and integration validation

- [x] 6.1 Extend the graphics-enabled Focus proof to capture the two-lane deck, arrow-free scroll tables, fixed A/M controls, persistent root Pose, contextual child Pose, stable status width/text fitting, animated socket beacons, selected pulse/label, crowded-label degradation, off-screen locator, and table↔beacon synchronization while confirming camera preservation.
- [x] 6.2 Run the affected runtime reviewer suite and verify all navigation, Auto-phase, socket-layout, pointer-hit, status-fit, and steady-state allocation/measurement tests pass after the complete integration.
- [x] 6.3 Run the affected Editor reviewer suite, strict OpenSpec validation, and intended-change `git diff --check`; verify unrelated pre-existing dirty work remains untouched and no Android Player/APK build is invoked.

## Workflow follow-up

- Sync/archive this change only after implementation proof and project review requirements are satisfied.
- Preserve the already archived `adopt-visual-reviewer-choice-strips` history; this change evolves its main-spec behavior rather than rewriting that archive.
