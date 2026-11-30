# Tasks

## 1. Prepared review metadata and compatible weapon choices

- [x] 1.1 Extend runtime preview-model data with focused baked triangle count and deterministic compatible primary-weapon bindings, preserve the current deterministic mounted defaults, and verify catalog validation/runtime tests cover valid counts, empty choices, duplicate/invalid bindings, and focused-asset semantics.
- [x] 1.2 Update Editor preview preparation to compute triangle count from baked assembly triangle-topology indices and derive ordered primary-hand choices from existing authored interface compatibility, then verify Editor tests prove no hard-coded weapon ids, the deterministic right-hand default is present in the choice set, and rebuilt catalog data is stable.
- [x] 1.3 Rebuild the generated preview catalog through the normal preparation path and verify representative avatar, equipment, and static-model entries carry correct triangle telemetry and only applicable avatars carry weapon choices without modifying Store source assets.

## 2. Deterministic Model/Pose/Weapon review navigation

- [x] 2.1 Extend Focus navigation with Model/Pose/Weapon Manual/Auto modes, per-model weapon counts, current weapon index, and a WeaponChanged result while preserving existing model/pose manual navigation; verify pure runtime tests cover wrapping, model reset to first pose/default weapon, and manual navigation while Auto remains enabled.
- [x] 2.2 Replace independent autoplay timers with one allocation-free carry-based sequence ordered Pose -> Weapon -> Model, using existing pose completion timing and a stable hold interval when Pose is Manual; verify runtime tests cover all-Auto traversal plus mixed mode combinations such as Pose-only, Weapon-only, Model-only, Pose+Model, and Weapon+Model.
- [x] 2.3 Update Focus presenter/controller composition so avatar weapon changes apply the selected compatible primary-hand binding, preserve deterministic offhand policy and current pose, refresh spatial-reference data, and do not implicitly Fit; verify runtime tests prove camera state is unchanged for weapon-only changes while model changes still auto-fit.

## 3. Compact single-layer Focus transport UI

- [x] 3.1 Replace the current Focus navigation/secondary-control hierarchy with single-line M/P/W transport rows and one directly visible one-character tool strip (G, context M/I, projection O/P, R, F), remove detached autoplay toggles and duplicate Focus model identity, and verify Editor UI-tree tests prove every action remains in one bottom deck with no popup/dialog/nested control surface.
- [x] 3.2 Make Pose and Weapon rows disappear when non-applicable, reduce Focus row/tool heights and padding to the compact design while keeping usable hit targets and safe-area ownership, lower the Focus deck ceiling to 25% of usable height, and verify responsive Editor/runtime tests cover avatar, equipment, static model, portrait, landscape, and safe-area cases.
- [x] 3.3 Add event-driven single-line value fitting for Model/Pose/Weapon center labels with preferred-to-minimum font sizing then ellipsis, fixed neighboring controls, and cached text/geometry invalidation; verify focused tests prove long ids do not wrap or grow the dock and unchanged frames do not repeatedly refit.
- [x] 3.4 Update passive Focus telemetry to show compact Size, VPU, and baked triangle count while retaining reference/compass behavior, wire one-character Manual/Auto row state (A / -) and active tool styling, and verify UI/controller tests cover displayed text/state transitions without restoring duplicated model identity.

## 4. Integrated reviewer proof

- [x] 4.1 Update the Focus Play Mode proof to exercise compact row presence/absence, primary weapon switching, nested automatic review progression, triangle telemetry, text-fit stability, direct one-layer tools, and camera preservation across pose/weapon changes; verify the proof exits successfully through the real reviewer scene.
- [x] 4.2 Run the complete runtime reviewer tests plus relevant Editor reviewer tests and strict OpenSpec validation, verify steady-state review introduces no new per-frame allocation path in navigation/text fitting, confirm the pre-existing local scene state is not accidentally committed, and confirm no Android Player/APK build is invoked.
