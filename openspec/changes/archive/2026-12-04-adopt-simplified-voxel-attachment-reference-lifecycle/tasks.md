# Tasks

## 1. Adopt the simplified Hero Studio provider authority

- [x] 1.1 Rebaseline `Dependencies/hero-studio` to exact Hero Studio revision `f28542462d816a3c37b16a88fec291f496e32fb3`, update `toolchain/hero-voxel.lock.yaml` so `heroStudioRevision` and `poseAuthorityRevision` match that revision and `workflowSha256` matches the pinned provider workflow, and verify submodule HEAD, lock identity, and `HeroVoxelProvider.Resolve()` agree without using a developer-local provider checkout.
- [x] 1.2 Advance the Store pose adaptation identity from `rigid-named-motion.v2` to `rigid-named-motion.v3`, update provider/pose-authority tests and workflow documentation for the semantic provider bump, and verify old provider/workflow/adaptation approval contexts are reported stale rather than silently reused.

## 2. Remove attachment reference influence from Store Tool contracts

- [x] 2.1 Update focused Tool tests first to require reusable pose YAML and local pose overrides containing `referenceInfluence` to fail explicitly, require current pose materialization/generated animation to expose no scalar attachment channel, and verify these tests fail for the intended old-contract reasons before implementation.
- [x] 2.2 Remove `PoseTake.ReferenceInfluence`, Store scalar influence DTOs/helpers, PoseApplicator scalar materialization, PoseCompositionSource influence-only attachability validation, PoseProfileQuality influence phases/validation/equivalence, and `StoreEngine.SampleReferenceInfluence`; verify pose library/composition/applicator/quality tests compile and pass against Hero Studio `f2854246`.
- [x] 2.3 Replace compatibility sample planning that discovers `moving-reference:*`, release/return, or Death/Drop cases from attachment influence with exact-mounted moving-parent and independent-phase samples plus existing explicit detach/fallback coverage; verify compatibility-planning tests prove attachment roots follow the current socket/Mount reference while local equipment motion remains independent.
- [x] 2.4 Update `Store/Poses/README.md`, `WORKFLOW.md`, and relevant Tool fixtures/docs to describe exact-mounted attached motion and explicit-detach independent motion, and verify active Store/Tool documentation no longer presents clip-level attachment influence as supported.

## 3. Migrate reusable equipment pose authority and Sword02

- [x] 3.1 Remove global `Drop` family authority and remove `Drop` from all equipment pose-profile required-family sets; update policy/resolution tests and verify equipment profiles remain complete with their held/local families only.
- [x] 3.2 Remove `Drop.*` takes from the six affected reusable equipment pose sets (`equipment.blade`, `equipment.heavy`, `equipment.heavy.axe`, `equipment.polearm`, `equipment.ranged`, `equipment.magical`), increment their revisions, retain no renamed attached detached-motion substitute, and verify pose-library quality/coverage tests pass with the new family inventories.
- [x] 3.3 Migrate `Sword02/Slash.DiagonalDown` local override by deleting `referenceInfluence`, rewriting its rationale for exact-mounted held motion, and preserving its existing local Sword position/rotation choreography as the initial candidate; verify composition succeeds against the new provider and generated animation contains the exact `Slash.DiagonalDown` / `Strike` identity with no retired channel.
- [x] 3.4 Produce provider-attested candidate proof for Sword02 on a compatible pure-hand humanoid and verify the attachment root remains exact-mounted, `Hand.Right` follows `Grip.Primary` exactly, and the committed slash is visually readable; retune only Sword-local keys through the normal override/review flow if that proof fails visual quality.

## 4. Regenerate current derived animation and evidence

- [x] 4.1 Use canonical Tool composition/generation to regenerate every affected pose-authored equipment asset whose effective profile/set/override/provider input changed; verify machine-owned `Generated/*.animation.yaml` contains no `referenceInfluence` and do not hand-edit generated files.
- [x] 4.2 Refresh reusable-pose approval/review evidence required by the new pose-authority/workflow/adaptation identity using current representative captures, and verify production pose resolution accepts only current v3 authority rather than rewritten old hashes.
- [x] 4.3 Refresh affected model-specific pose composition/proof/seal evidence, including Sword02, and verify current effective animation fingerprints, selected pose-set revisions, provider identity, and reviewed captures all agree.
- [x] 4.4 Regenerate affected concrete compatibility evidence under the exact-mounted convention and verify tracked proof contains current provider/source identities, independent body/equipment phases, exact held placement, exact hand/grip references where applicable, and no old release/Drop sample convention.

## 5. Verify preview integration and repository health

- [x] 5.1 Update focused Preview/Capture tests and proof cases to demonstrate exact-mounted held spatial variants, Sword02 local slash + exact grip following, and explicit detach restoring authored hand hierarchy; verify the relevant Unity Editor suites/capture proof pass without adding a Store runtime trajectory owner.
- [x] 5.2 Audit active authoritative Store source, Tool code/tests, generated provider animation, current preview plans, and current compatibility/proof evidence for `referenceInfluence`, attached `Drop.*` authority, `moving-reference:`, and obsolete release/return assumptions; verify remaining mentions are only intentional archived/migration history.
- [x] 5.3 Run focused Tool tests plus repository scan/verification and the applicable provider-backed Unity preview/capture gates; verify affected assets are healthy/current under the new provider and no APK/Player build is invoked.
- [x] 5.4 Run `openspec validate adopt-simplified-voxel-attachment-reference-lifecycle --strict`, `git diff --check`, and final scope/hygiene review; verify the diff contains only this provider/pose lifecycle migration and does not absorb unrelated active dungeon population changes.

## Workflow follow-up

- Sync the four capability deltas into main OpenSpec specs and archive the change after all tracked tasks pass.
- Commit the isolated voxel-store migration, reconcile a clean upstream advance if necessary, push normally, and verify the remote branch points to the published commit.
