# Tasks

## 1. Converge the BoneSentinel humanoid visual partition

- [x] 1.1 Rebaseline `BoneSentinel01` source, manifest, generated proof, and current dirty worktree state; record the exact shoulder/arm/forearm/hand voxel declarations that move per side and verify no unrelated asset or provider file is selected for modification.
- [x] 1.2 Replace owned `Hand.Left` / `Hand.Right` source parts with `UpperLimb.Left` / `UpperLimb.Right`, move each side's shoulder-through-hand voxels into the corresponding rigid child while preserving source coordinates/effective basis, reparent only `Hand.Left.Anchor` / `Hand.Right.Anchor`, and verify `Body`, `Equip.Hand.*`, manifest `partReferences`, stable id, and pose profile remain unchanged.
- [x] 1.3 Correct general-model canonical root-pivot validation to use complete assembled bind-pose occupied bounds for multipart models while preserving single-part behavior; add focused tests proving a multipart model can keep the same canonical root when geometry moves from `Body` into owned children and that a genuinely off-center root still fails.
- [x] 1.4 Run focused compile/pose/interface validation and update only production-convention tests/documentation that assert the BoneSentinel/humanoid owned-part identity; verify resolved references report `UpperLimb.Left/Right` with the unchanged `Hand.*.Anchor -> Grip.Primary` physical contract while generic owned-part fixtures remain generic.

## 2. Regenerate and visually validate the pilot closure

- [x] 2.1 Regenerate only BoneSentinel's affected deterministic source, pose, part-proof, compatibility, catalog/health, and preview closure; verify no unrelated model geometry/pose proof is regenerated and no APK/AAB build occurs.
- [x] 2.2 Review neutral/unarmed proof against the pre-partition target and verify the assembled silhouette, shoulder/body seam, grounding, bounds, and stable identity remain acceptable with no duplicated or stranded arm/hand geometry.
- [x] 2.3 Run provider-attested weapon composition proof with `Sword02` and verify the referenced `UpperLimb.*` moves as one shoulder-through-hand visual unit through grip follow/release/return and detach restoration, with no pair-specific transform correction, IK, or runtime follower introduced.
- [x] 2.4 Refresh BoneSentinel compatibility/publication evidence and focused asset status; verify all applicable compatibility rows remain passing, resolved derived identities use `UpperLimb.*`, physical anchor/target names remain unchanged, and the asset is current/publishable.

## 3. Integration verification

- [x] 3.1 Run the complete Tool test suite plus strict OpenSpec validation for `converge-humanoid-visual-parts-to-upper-limbs`; verify all tests pass and both modified requirement deltas validate without warnings.
- [x] 3.2 Run the relevant Unity Editor/Runtime preview and Composite regression suites used by owned-part references; verify existing attach/replace/empty/detach/reference-influence behavior remains green without any provider or consumer code change.
- [x] 3.3 Run final repository hygiene/diff review; verify only the intended BoneSentinel source/evidence, convention-coupled tests/docs/specs, and required derived publication state belong to this change, while the pre-existing Hero Studio submodule residue, runtime preview catalog residue, and Tiny5Duo SDF modification remain outside it.

## Workflow follow-up

- Sync the two modified delta specs into their canonical specs and archive the change after implementation and visual review are complete.
- Publish this foundation before resuming `populate-dungeon-humanoid-wave`.
