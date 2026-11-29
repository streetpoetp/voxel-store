# Tasks

## 1. Game-Preview Stage

- [x] 1.1 Add a reviewer-owned runtime game-stage surface at canonical world `Y=0` with a matte URP-compatible shadow-receiving material/shader, stable model/context-driven extent, and deterministic resource lifetime; verify runtime tests cover extent, `Y=0` anchoring, clip-stable sizing, disposal, and that the stage remains outside `VoxelRenderWorld`.
- [x] 1.2 Update reviewer scene authoring so the existing directional key light uses a fixed rotation/color/intensity with hard shadows enabled, and wire the game-stage component/material into both committed and regenerated reviewer scenes; verify Editor tests inspect the serialized/runtime light shadow mode, stage renderer receive-shadow state, and equivalent regenerated wiring.
- [x] 1.3 Keep game-stage state independent from Reference, projection, clip, autoplay, and camera state while allowing model/context changes to resize only the stage extent; verify controller/runtime tests prove Reference off/on does not hide or restyle the ground/light and clip navigation does not rebuild the stage.
- [x] 1.4 Document the always-on game stage, hard-shadow baseline, and distinction between game ground and optional Reference overlay in `Preview/README.md`; verify the documented behavior matches the runtime stage/controller contract.

## 2. Bottom Interaction Deck

- [x] 2.1 Refactor reviewer UXML/USS so the upper/central viewport contains only passive identity/measurement/orientation presentation and every explicit `Button`/`Toggle` action is inside one bottom interaction deck; verify Editor UI tests reject actionable controls outside the deck and confirm passive viewport elements are non-picking.
- [x] 2.2 Replace the current transport layout with two bottom semantic navigation rows—previous/current/next Model and previous/current/next Clip—and wire them to the existing navigation methods; verify model navigation still auto-fits, clip navigation still preserves camera framing, and desktop Up/Down/Left/Right mappings remain unchanged.
- [x] 2.3 Move context, projection, Reference, Fit, Autoplay Clips, and Auto Next Model into compact bottom-deck secondary controls without changing their semantics; verify controller tests cover each action from the new control tree and confirm no former top-toolbar action remains.
- [x] 2.4 Add runtime safe-area handling for the bottom deck using `Screen.safeArea`-derived bottom inset while preserving the same hierarchy on desktop; verify deterministic layout tests with synthetic viewport/safe-area values keep all actionable controls above the reserved system area.
- [x] 2.5 Remove the permanent gesture-help sentence from the normal HUD while preserving Hero Camera viewport gestures and explicit Fit/double-tap behavior; verify UI tests find no persistent gesture-help element and Play Mode proof confirms orbit/pan/zoom/double-tap input remains routed through the passive viewport.
- [x] 2.6 Update `Preview/README.md` with the bottom interaction model, two navigation rows, secondary controls, keyboard equivalents, and safe-area behavior; verify the documented control hierarchy matches the runtime UXML/controller.

## 3. Real Lighting and Shadow Proof

- [x] 3.1 Extend the real Play Mode reviewer proof so an opaque submitted voxel subject is shown under the fixed directional key light with a visible non-empty shadow on the matte ground; validate both runtime shadow configuration and rendered ground darkening/capture evidence rather than relying only on serialized light flags.
- [x] 3.2 Extend the proof to toggle Reference off/on and confirm the game ground, light configuration, and subject shadow remain unchanged while only inspection geometry/readouts/compass visibility changes; also verify Fit excludes stage and reference geometry.
- [x] 3.3 Extend Play Mode UX proof for the bottom deck: assert no actionable top/center controls, exercise Model/Clip rows and secondary controls, verify state semantics and passive viewport gesture ownership, and confirm the deck remains within a simulated/mobile safe area.
- [x] 3.4 Run Android Player script compilation for the reviewer runtime and stage/shadow shaders without building an APK; verify the Player compile marker passes and no runtime code depends on `UnityEditor`, Gizmos, Handles, or Editor-only rendering.

## 4. Integration Regression

- [x] 4.1 Run the existing canonical preview-grid Play Mode proof unchanged and verify the reviewer game stage/UI redesign does not alter canonical grid behavior, Store proof/publication authority, or provider rendering outside the focused reviewer.
- [x] 4.2 Run the full reviewer runtime + Editor test assemblies, reviewer Play Mode proof, Tool tests, Store verify/plan health checks, `openspec validate redesign-model-reviewer-as-game-preview --strict`, and `git diff --check`; verify all pass, dirty scope is limited to the intended reviewer/OpenSpec work, and no APK is built.

## Workflow follow-up

- Archive `add-reviewer-spatial-reference-overlay` and this change only after the project's normal review/publish requirements are satisfied.
