# Tasks

## 1. Prepare generic model socket topology

- [x] 1.1 Replace weapon/holder-oriented preview-catalog composition fields with validated root-socket definitions and child-choice identities, including capability/side/frame metadata and deterministic choice ordering; verify runtime catalog tests cover empty sockets, duplicate pair rejection, invalid model/anchor references, multiple anchors on one child model, and repeated child model ids across different sockets.
- [x] 1.2 Update Editor preview preparation to build every compatible root-socket / child-model / child-anchor pairing from normalized interface projections, exclude root self-composition, remove the two-attachment/unique-child-id sample-picker policy, and verify Editor tests use synthetic non-Hand general-model interfaces plus legacy Hand/Mount content to prove there are no hard-coded weapon semantics.
- [x] 1.3 Rebuild the generated preview catalog through the normal preparation path and verify representative legacy avatar/equipment entries expose generic socket choices while models with no parent sockets remain valid root-only subjects; confirm Store/Catalog/Collections/Styles authoring sources are not modified by reviewer preparation.

## 2. Generalize transient Focus navigation state

- [x] 2.1 Replace global weapon state with root-model state, Root-or-socket structural target, independent per-root-socket content assignments, root pose state, and per-assigned-child pose state; verify pure runtime tests cover root-model reset to an all-empty deterministic baseline, independent socket mutation, repeated child asset assignments, and preservation of unrelated socket/pose state.
- [x] 2.2 Generalize Manual/Auto navigation to Model/Socket/Content/Pose with deterministic carry order Pose -> Content -> Socket -> Model, skipping Content for Root and Pose for empty/static targets; verify runtime tests cover each row alone, mixed Auto combinations, manual navigation while Auto remains enabled, wrapping, and proof that navigation never materializes or requires a Cartesian-product loadout list.
- [x] 2.3 Remove weapon-specific navigation result/state compatibility once the controller uses generic structural changes, and verify existing model/pose keyboard behavior plus allocation-sensitive steady-state navigation tests remain green.

## 3. Converge Focus presentation on root-socket composition

- [x] 3.1 Refactor Focus presentation so every reviewable asset loads through one root-model path and every non-empty socket assignment becomes an independent Hero.Voxel root attachment; verify runtime presenter tests cover multiple simultaneous root attachments, the same child asset instantiated on two sockets, exact parent-socket/child-anchor use, and no Avatar/Equipment/Model branch deciding composition.
- [x] 3.2 Make the active inspection target resolve to the root track or the selected socket binding track and preserve playback state on all non-target model instances; verify tests cover root pose changes, child pose changes, switching structural target without reset, child replacement resetting only the new child, and unaffected tracks retaining clip/phase/speed/playing state.
- [x] 3.3 Make Fit use the full composed root envelope while Size/VPU/Tris telemetry follows the selected model instance, and preserve camera framing for Socket/Content/Pose changes; verify runtime tests cover root telemetry, child telemetry, content replacement without implicit Fit, and explicit Fit including all current root attachments.
- [x] 3.4 Remove mounted/isolated context, holder preparation, deterministic avatar equipment pairing, primary-weapon choices, and generic sample-attachment branches after generic presenter coverage is green; verify no runtime/editor reviewer code contains hard-coded Hand/Right, Equip.Hand.Right.0, Equip.Hand.Left.0, Mount, primary/offhand, or holder behavior except legacy normalization/tests that intentionally prove backward compatibility.

## 4. Replace the compact Weapon UX with generic structure controls

- [x] 4.1 Replace the Focus Weapon row and mounted/isolated context control with flat M/S/C/P transport rows plus the existing one-character G/O/R/F tool strip; verify Editor UI-tree tests prove there is still one bottom interaction layer with no popup, dialog, nested selector, or detached toggle surface.
- [x] 4.2 Make S navigate Root plus authored root socket frames, make C show empty plus every compatible child@anchor choice only for authored sockets, and make P target only the model instance selected by S; verify controller/UI tests cover Root, empty socket, assigned animated child, assigned static child, and root models with zero sockets.
- [x] 4.3 Extend compact single-line text fitting/row visibility to Model/Socket/Content/Pose while retaining the 25% usable-height deck ceiling and safe-area behavior; verify portrait/landscape tests cover long socket frames, disambiguated child@anchor labels, conditional C/P rows, and unchanged text/geometry causing no repeated fit work.

## 5. Integrated model-structure reviewer proof

- [x] 5.1 Extend the real Focus Play Mode proof to exercise a root with multiple sockets, empty/assigned content, repeated child asset instances where compatible, root and child pose inspection, independent playback, camera preservation during structural manipulation, compact M/S/C/P UI, and explicit proof that sockets declared by an attached child are not recursively exposed.
- [x] 5.2 Run the complete runtime reviewer and relevant Editor suites, the real Focus proof, strict OpenSpec validation, and git diff checks; verify steady-state review adds no per-frame compatibility scan/choice allocation, validation-generated Unity scene/font noise is excluded from intended changes, and no Android Player/APK build is invoked.

## Workflow follow-up

- Archive/sync `compact-reviewer-ux-and-loadout-inspection` before archiving this change so its completed compact UI contract becomes part of the base reviewer spec.
- After that archive, reconcile this delta against the updated base: explicitly remove the now-base weapon-specific selection requirement and replace any remaining Weapon-only compact text-fitting language with Model/Socket/Content/Pose semantics, then run strict validation again.
- Archive `generalize-reviewer-model-socket-composition` only after that reconciliation passes; do not restore weapon-specific runtime behavior during spec reconciliation.
