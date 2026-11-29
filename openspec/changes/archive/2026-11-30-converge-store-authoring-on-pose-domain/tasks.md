# Tasks

## 1. Establish the pose-domain baseline

- [x] 1.1 Validate and sync/archive the already-complete `converge-animation-contracts-on-named-pose-orchestration` change before product-code edits, and verify durable specs now contain opaque pose-name selection/PosePlan orchestration with no remaining active delta from that change.
- [x] 1.2 Record the current Hero Studio submodule index revision and checked-out revision without resetting either, and verify later work preserves the pre-existing mismatch unless the user separately authorizes provider changes.
- [x] 1.3 Capture a migration baseline for every current asset containing its effective provider-animation hash plus current reusable-motion approval/review identities, and verify the baseline can be recomputed from the current Store Tool without building an APK.

## 2. Converge Store schema and workflow on Pose

- [x] 2.1 Replace manifest `animationProfile` with `poseProfile`, rename `Store/animation-profiles.yaml` to `Store/pose-profiles.yaml`, and migrate profile policy/resolution/editor contracts to `PoseProfile*`; verify manifest/policy/profile tests reject the old field and resolve all current assets through the new field.
- [x] 2.2 Replace Store-facing template abstractions with reusable pose authority under `Store/Poses/**` and `PoseSet`/resolved-pose concepts while keeping Hero.Voxel `AnimationClipSpec` at the materialization boundary; verify reusable-pose library tests preserve every current family/take, duration, loop rule, and choreography channel.
- [x] 2.3 Replace Store-facing CLI/workflow commands with `pose-profile-resolution`, `pose-profile-extend-form`, `pose-profile-create`, `compose-poses`, `approve-poses`, and `accept-pose-review` without long-lived old aliases; update WORKFLOW.md and Store pose authoring docs, and verify each documented command parses and reaches the intended dry-run/read path.
- [x] 2.4 Migrate all current asset manifests and reusable pose source files atomically to the Pose schema and verify Store discovery/profile resolution reports the complete current catalog with no mixed AnimationProfile/AnimationTemplate authority.

## 3. Converge pose composition, overrides, and attachment presentation

- [x] 3.1 Rename template application/composition internals to pose composition while preserving the existing single-rigid-root applicator and provider compilation path; verify Tool tests show the same effective Hero.Voxel animation output for representative avatar and attachment assets.
- [x] 3.2 Migrate `*.template-overrides.yaml` to pose overrides and enforce equivalent revision/fingerprint/rationale/target-track provenance; verify stale override detection and valid local override composition still fail/pass under the same conditions.
- [x] 3.3 Move reference-influence applicability from the `equipment` kind check to the asset attachment contract, keeping production model-kind rules otherwise unchanged; verify unit tests prove reference influence acceptance depends on attachment metadata rather than a weapon/equipment semantic and root-only models still reject meaningless use.
- [x] 3.4 Audit Store-facing code and diagnostics for weapon/body semantic coupling in pose composition, and verify no Store pose rule infers body reaction, attack meaning, primary/secondary role, damage, AI, inventory, or matching pose names across models.

## 4. Migrate pose approval and evidence without artificial visual churn

- [x] 4.1 Introduce a canonical reusable-pose fingerprint over stable pose identity, applicability, family/take data, channels, loop policy, terminal intent, reference influence, and adaptation contract while excluding path/terminology-only names; verify equivalent old/new pose data produces the same semantic fingerprint and a visual-data change does not.
- [x] 4.2 Migrate `Store/AnimationTemplates/Approvals|Reviews` to Pose-domain approval/review storage using the fingerprint rules, and verify prior artistic PASS can be carried forward only when provider revision/workflow, adaptation contract, capture/image/review hashes, and effective provider-animation hash all remain current.
- [x] 4.3 Migrate per-asset `Proof/Animation/**` to `Proof/Pose/**`, including pose-composition and pose-review evidence contracts, and verify stale-evidence checks still invalidate changed pose/profile/override/adaptation inputs.
- [x] 4.4 Rename generated catalog/health fields and diagnostics from animation-profile/template authority to pose-profile/pose authority, regenerate derived state, and verify no parallel `animationProfile` or template-authority projection remains.
- [x] 4.5 Recompute every asset's effective provider-animation hash after migration and compare with the task 1.3 baseline; verify unchanged assets are identical and stop for explicit review on any mismatch rather than accepting rename churn.

## 5. Converge preview and visual review on Pose

- [x] 5.1 Update reviewer UI, capture metadata, family comparison, missing-pose diagnostics, and proof labels/paths to Pose terminology while continuing to load Hero.Voxel baked animation assets/tracks directly; verify Editor/Play Mode tests expose exact pose names with no Store-owned playback layer.
- [x] 5.2 Replace weapon/Axe/Attack/Drop-driven release-return proof selection with explicit attached-model pose/reference-influence data, and verify tests choose a valid proof case from authored data while unrelated root/attachment tracks remain independent.
- [x] 5.3 Update pose-family comparison and artistic-review flow to approve reusable poses and per-asset pose evidence rather than templates/animation families; verify baseline plus required variants remain comparable at synchronized start and normalized-phase checkpoints.
- [x] 5.4 Run the canonical Unity Play Mode preview/capture for representative root+attachment PosePlans and release/return behavior, and verify provider-attested pixels, independent playback clocks, and migrated pose evidence are current without building an APK.

## 6. Integration validation

- [x] 6.1 Run the complete Voxel Store Tool test harness and affected preview Editor/Play Mode tests, and verify all suites pass with no Hero Studio provider source or pin changes introduced by this change.
- [x] 6.2 Run Store scan/verify and publication health over the migrated catalog, and verify every current asset resolves one pose profile, complete pose coverage, current pose evidence, and unchanged effective provider animation unless explicitly reviewed.
- [x] 6.3 Run `openspec validate converge-store-authoring-on-pose-domain --strict`, repository workspace hygiene, and `git diff --check`; verify the final diff contains only the intended Pose-domain migration plus generated evidence required by it and preserves unrelated pre-existing work.

## Workflow follow-up

- Archive this change only after implementation, rendered review requirements, strict OpenSpec validation, and repository health all pass.
- After archive, verify durable specs use Pose as the Store authoring/publication domain while Hero.Voxel retains animation terminology only below the provider boundary.
