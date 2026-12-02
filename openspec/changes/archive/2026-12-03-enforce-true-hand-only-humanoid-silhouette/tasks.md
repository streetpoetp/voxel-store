# Tasks

## 1. Freeze the true hand-only convention

- [x] 1.1 Rebaseline the current voxel-store worktree and keep `populate-dungeon-humanoid-wave` at 7/40 while this correction is active; verify unrelated Ash/Blood/SDF/preview/provider residue is identified and remains outside the intended change.
- [x] 1.2 Update the “UpperLimb vs. Hand-Only Voxel Redesign” board into repository-owned **torso-only** Hand-Only construction evidence and update nearby authoring guidance so `Body` terminates at the torso with no lateral arm-root silhouette; verify the reference is discoverable from the documented authoring path.
- [x] 1.3 Add focused Tool/spec regression coverage for the canonical pure-hand convention so fixtures/guidance no longer encode “full arm remains in Body”; verify the focused test selection passes and still accepts exact `Hand.*` references with Body-owned `Equip.Hand.*`.

## 2. Correct BoneSentinel01

- [x] 2.1 Audit `BoneSentinel01` Product Target, Composition/Part authority, and fidelity evidence against the approved Hand-Only board; refresh only conflicting reference material and verify the required `silhouette` fidelity criterion can pass without continuous arms.
- [x] 2.2 Remove the broad Body-owned lateral armor blocks together with the upper-arm and guarded-forearm geometry from `BoneSentinel01`, keeping armor detail confined to a clean torso-only Body while preserving `Hand.*` geometry/anchors, model identity, root pivot, pose profile, and `Equip.Hand.*` sockets; verify source/manifest compilation succeeds.
- [x] 2.3 Run the canonical asset-scoped generation/publication flow for `BoneSentinel01`, regenerate affected proof/compatibility evidence, and graphically verify neutral plus equipped views show visible Body-to-hand separation with correct exact grip following.

## 3. Correct BoneSpearman01

- [x] 3.1 Audit `BoneSpearman01` Product Target, Composition/Part authority, and fidelity evidence against the approved Hand-Only board; refresh only conflicting reference material and verify the required `silhouette` fidelity criterion can pass without the current lateral arm chain.
- [x] 3.2 Remove `BoneSpearman01` Body-owned lateral armor caps plus the upper-arm/forearm/wrist chain so the torso ends cleanly before the floating hands, while preserving `Hand.*` geometry/anchors, model identity, root pivot, pose profile, and `Equip.Hand.*` sockets; verify source/manifest compilation succeeds.
- [x] 3.3 Run the canonical asset-scoped generation/publication flow for `BoneSpearman01`, regenerate affected proof/compatibility evidence, and graphically verify neutral plus Spear/equipment composition shows visible Body-to-hand separation and exact primary/secondary grip behavior where applicable.

## 4. Correct BoneArcher01

- [x] 4.1 Audit `BoneArcher01` Product Target, Composition/Part authority, and fidelity evidence against the approved Hand-Only board; refresh only conflicting reference material and verify the required `silhouette` fidelity criterion can pass without its current full descending arm stack.
- [x] 4.2 Remove `BoneArcher01` lateral cowl blocks together with the Body-owned upper-arm/forearm/wrist stack so leather/armor detail remains torso-confined, while preserving `Hand.*` geometry/anchors, model identity, root pivot, pose profile, and `Equip.Hand.*` sockets; verify source/manifest compilation succeeds.
- [x] 4.3 Run the canonical asset-scoped generation/publication flow for `BoneArcher01`, regenerate affected proof/compatibility evidence, and graphically verify neutral plus equipped pose families show visible Body-to-hand separation without regressing its accepted 20-take pose profile.

## 5. Re-seal the convention and affected publication closure

- [x] 5.1 Refresh affected catalog/health/reference/pose/compatibility closure for the three corrected models and their concrete compatible equipment pairs; verify no unrelated model evidence is rewritten and every affected health gate reports current PASS evidence.
- [x] 5.2 Verify one-handed and two-handed composition after correction: exact `Hand.* -> Grip.Primary/Grip.Secondary` references move only the independent hands, clearing references restores authored hand hierarchy, and attachment `referenceInfluence` release remains visually independent from the torso-only `Body`.
- [x] 5.3 Run the complete relevant VoxelStore.Tool suite plus targeted Unity Editor/Runtime/Composite regressions and strict OpenSpec validation; verify no `UpperLimb.*`, per-target hand weighting, arm-bridge convention text, or APK/AAB output is introduced.
- [x] 5.4 Run final repository hygiene and diff review; verify the change contains only the intended convention/reference/model/evidence/spec work, `git diff --check` passes, and `populate-dungeon-humanoid-wave` still reads 7/40 with 4.8 `BoneKnight01` untouched.

## Workflow follow-up

- Sync the approved spec deltas into canonical specs and archive this correction after all tracked tasks pass.
- Commit/rebase/publish the completed correction and verify local/remote parity.
- Resume `populate-dungeon-humanoid-wave` at task 4.8 `BoneKnight01`, authored directly against the corrected true hand-only silhouette.
