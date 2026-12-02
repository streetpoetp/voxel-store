# Tasks

## 1. Remove per-target owned-part weighting at the provider boundary

- [x] 1.1 In Hero Studio, create and publish the companion provider change that removes VoxelSpec/compiled/generated/baked/runtime `partReferenceInfluence(s)` support and weighted root-part external-bind sampling while preserving generic exact owned-part references, attachment `referenceInfluence`, release-basis behavior, and shared transform validation; verify the affected Hero.Voxel Tool plus direct/streamed Composite and Game/Scene suites pass and record the published provider revision.
- [x] 1.2 Advance voxel-store's `Dependencies/hero-studio` pin and `toolchain/hero-voxel.lock.yaml` to that published provider revision through the normal consumer upgrade/bootstrap path; verify provider contract/bootstrap succeeds and focused generic `Hand.Left` / `Hand.Right` exact-reference preview/runtime tests remain green without local provider residue.

## 2. Converge the production humanoid convention to pure hands

- [x] 2.1 Update durable voxel-store humanoid guidance and convention-focused Tool/Unity tests from `UpperLimb.Left/Right` to `Hand.Left/Right`, preserving `Body` root/attachment authority and exact `Hand.*.Anchor -> Grip.*` semantics; verify no production guidance still requires shoulder-through-hand owned parts while generic arbitrary owned-part fixtures remain generic.
- [x] 2.2 Migrate `BoneSentinel01` source from `UpperLimb.Left/Right` to pure `Hand.Left/Right`: move every non-hand shoulder/arm/forearm/armor voxel back into `Body`, keep only hand voxels in the hand parts, reparent unchanged `Hand.*.Anchor` frames, and preserve `Equip.Hand.*`, root pivot, manifest reference intent, id/unitRef, and pose profile; verify focused compile/generate/proof plus one-handed exact-hand reference tests pass.
- [x] 2.3 Regenerate and visually inspect BoneSentinel neutral proof after the partition change; verify Body retains an intentional shoulder/arm silhouette, both hands remain small independent parts, no visual gaps/duplicate limb voxels appear, and accepted reference/Product Target authority remains valid without new standalone hand Part Sheets.
- [x] 2.4 Migrate `BoneSpearman01` to the same pure-hand hierarchy and preserve its current accepted target, root authority, manifest reference intent, and `model.humanoid-combat` pose composition; verify focused status returns all base publication gates green before compatibility refresh.
- [x] 2.5 Regenerate and visually inspect BoneSpearman neutral/equipped proof, including `Spear02`; verify the approved stylized floating/pure-hand concept reads intentionally, no UpperLimb part remains, and hand placement remains usable for external equipment composition.

## 3. Remove store-authored hand weighting and prove binary grip lifetime

- [x] 3.1 Inspect `Rifle02 Release.Straight` against current reusable pose authority, remove its `Grip.Secondary` `partReferenceInfluences` channel, and keep or remove the remaining local transform override only according to independently justified current visual intent; verify pose composition/generation contains no per-target influence field and Rifle02 still publishes exact `Mount`, `Grip.Primary`, and `Grip.Secondary`.
- [x] 3.2 Replace real-content weighted-secondary assertions with binary exact-reference behavior: primary/secondary hands follow their exact grips while references are active, clearing a hand reference restores its authored Body hierarchy, and no hand/reference scalar is sampled; verify focused Editor/Runtime tests pass.
- [x] 3.3 Add/adjust release-return proof so applicable hand references are cleared before attachment `referenceInfluence` releases the equipment from the Body socket and are re-established after the attachment returns to the held relation; verify released equipment does not drag cleared hands and ordinary detach/reset restores reference-free authored hierarchy.
- [x] 3.4 Run provider-attested two-hand proof with `BoneSentinel01 + Rifle02`; verify one physical Body-owned attachment can drive exact `Hand.Right -> Grip.Primary` and `Hand.Left -> Grip.Secondary`, both references remain binary, release/re-grip ordering is visually coherent, and no pair-specific correction, IK, or follower state is introduced.

## 4. Refresh publication evidence for the affected closure

- [x] 4.1 Refresh BoneSentinel's deterministic pose/proof/compatibility evidence and affected catalog/health projection under the new provider/convention; verify all applicable compatibility rows pass, derived root-part identities are `Hand.Left/Right`, and no tracked evidence still records `UpperLimb.*`.
- [x] 4.2 Refresh BoneSpearman's deterministic pose/proof/compatibility evidence and affected catalog/health projection; verify the asset is fully published with zero compatibility failures and the generated preview projects pure-hand references only.
- [x] 4.3 Refresh Rifle02's generated animation/proof/compatibility evidence after removal of per-target weighting; verify no tracked or generated store content contains `partReferenceInfluence` / `partReferenceInfluences` and attachment-level `referenceInfluence` evidence remains valid.

## 5. Integration verification

- [x] 5.1 Run the complete VoxelStore.Tool test suite and strict OpenSpec validation for `converge-humanoid-presentation-to-pure-hand-references`; verify the pure-hand convention, binary reference semantics, reference-package behavior, and affected publication rules pass.
- [x] 5.2 Run the relevant Unity Editor/Runtime preview, direct/streamed Composite, and VoxelScene regressions under the newly pinned provider; verify exact owned-hand references, attach/replace/clear/detach/reset, attachment `referenceInfluence`, and warmed lifecycle behavior remain green with no per-target weighting API.
- [x] 5.3 Run full store verification plus focused `asset-status` for BoneSentinel, BoneSpearman, and Rifle02; verify all three are current/published, no compatibility failure remains, and `populate-dungeon-humanoid-wave` is still paused at 6/40.
- [x] 5.4 Run final repository hygiene and diff review; verify unrelated AshAcolyte/BloodAcolyte, provider/SDF/preview residue, and other active changes are preserved, only intended provider-pin/convention/content/evidence files are selected, `git diff --check` passes, and no APK/AAB was built.

## Workflow follow-up

- Sync the approved deltas into canonical voxel-store specs/guidance and archive the change after all tracked tasks pass.
- Commit/rebase/publish the completed convergence and verify local/remote revision parity.
- Resume `populate-dungeon-humanoid-wave` at task 4.7 `BoneArcher01`, authored directly against the pure-hand convention.
