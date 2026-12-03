# Tasks

## 1. Fixed-width choice presentation

- [x] 1.1 Define stable visual/text choice-cell pitches for Focus and update choice-window/selected-reveal tests to verify the pitch remains fixed while viewport width changes only the visible/overscan count.
- [x] 1.2 Keep swipe/wheel browsing selection-neutral and verify pointer drag still suppresses activation while intentional tap/click selects the authoritative item.
- [x] 1.3 Keep Model/Pose/Socket/CP presentation focused on recognizable identity, retain truthful Content anchor context where it disambiguates the physical pairing, and verify no new image asset path is introduced.
- [x] 1.4 Preserve bounded rendered-model thumbnail recycling for the wider Model/Content cells and verify the large-inventory visible-plus-overscan window remains bounded independently from total choice count.

## 2. Universal Focus selection-row deck

- [x] 2.1 Restructure Focus UXML so Model, root Pose, Socket, Content, and child Pose use one shared `KEY | choice strip | A/M` row structure and remove `focus-lanes`/Subject/Attachment layout wrappers; verify Editor UI-tree tests find exactly one instance of each row and no arrow/dropdown/value-field replacement control.
- [x] 2.2 Update Focus USS so M/P/S/C/CP keys and A/M controls reserve stable widths, visual/text rows remain compact, fixed-width cells do not resize with the screen, and selected cells remain visually distinct; verify Editor style tests assert the new shared classes and absence of two-lane classes.
- [x] 2.3 Make Grid, Projection, Reference, and Fit a structurally separate equal-share bottom tools bar and verify responsive Editor tests cover descriptive and compact tool labels without altering selection-row geometry.
- [x] 2.4 Preserve semantic applicability for static roots, Root structural target, empty Content, static assigned children, and pose-authored assigned children while keeping all five Focus rows visible; verify non-applicable rows are disabled rather than removed.
- [x] 2.5 Update `Preview/README.md` to document the universal rows, separate tools bar, fixed deck geometry, enabled/disabled applicability, and Auto order; verify the documented controls match the actual UXML hierarchy.
- [x] 2.6 Refine the implemented deck from screenshot review: remove non-essential Model/Pose/Socket/CP secondary metadata, retain Content anchor disambiguation, and strengthen selected-cell contrast.
- [x] 2.7 Give both Model and Content visual rows a fixed 70px rendered-model thumbnail, reserve native-scrollbar space in the row height, and remove runtime deck max-height clipping so applicable lists stay visible.
- [x] 2.8 Keep M/P/S/C/CP row geometry permanently reserved in Focus and use enabled state for applicability so Root-to-authored-socket selection cannot resize the deck; add graphics-proof height equality across that transition.

## 3. Responsive and synchronized selection behavior

- [x] 3.1 Simplify responsive row allocation from half-lane width to full selection-row width, keep row keys fixed as M/P/S/C/CP, and retain responsive density only for tool/status text; verify fixed-pitch calculations at narrow/wide viewports and stable row keys in Editor tests.
- [x] 3.2 Keep direct tap, keyboard Model/root-Pose navigation, Auto progression, and socket-beacon selection on the same authoritative row selection paths, but reveal changed selection only for manual/keyboard/beacon changes; Auto changes preserve the user's current horizontal list position.
- [x] 3.3 Preserve the deterministic Auto order root Pose → child Pose → Content → Socket → Model independently from the removed visual lanes; verify navigation tests cover carry/wrap behavior, manual selection while Auto, and static-root participation without changing existing timing rules.
- [x] 3.4 Preserve safe-area positioning while letting the visible selection rows determine natural deck height; verify no runtime max-height calculation can hide an applicable row.
- [x] 3.5 Keep the ScrollView as a clipped content viewport, add a separate themed 10px Unity native horizontal `Scroller` sibling for every list, synchronize it with scroll offset/virtualization, remove custom strip-level wheel/mouse-drag scrolling, and retain only cell-level tap-vs-drag suppression.

## 4. Focus graphics proof and integration

- [x] 4.1 Update the graphics-enabled Focus proof to assert the stacked universal row pattern, separate tight themed native horizontal scrollers, fixed cell widths, 70px Model/Content previews, selected-cell reveal, fixed deck height across Root/socket applicability changes, separate tools bar, socket table↔beacon synchronization, and stable camera behavior; verify the proof emits its PASS marker.
- [x] 4.2 Run the affected runtime reviewer test suite and verify all tests pass with no new per-frame allocation/rebuild path in ordinary unchanged strip/status frames.
- [x] 4.3 Run the affected Editor reviewer test suite and verify all UI structure, style, responsive, thumbnail, and safe-area tests pass.
- [x] 4.4 Run `openspec validate unify-reviewer-inputs-on-swipe-selection-rows --strict` and intended-diff/worktree checks; verify this change touched only intended reviewer files, preserve known pre-existing unrelated dirty files, and do not build an APK.

## Workflow follow-up

- Archive/sync the change only after implementation and project review requirements are satisfied.
- Publish only after final validation and explicit publish workflow.
