# Design

## Context

See `proposal.md` for motivation. Voxel Store currently resolves Hero.Voxel through the repository-owned `Dependencies/hero-studio` submodule plus `toolchain/hero-voxel.lock.yaml`. The lock separates exact runtime/provider identity from reusable pose-review authority. That separation may preserve approvals across runtime-only provider changes, but only when pose-critical compiler/workflow/adaptation semantics are unchanged.

This migration is pose-critical. Hero Studio `f2854246` removes `referenceInfluence` from VoxelSpec, generated manifests, bake/runtime animation, and Composite composition. Store currently mirrors that removed concept in `PoseTake`, materialization, quality comparison, compatibility sample planning, reusable equipment pose sets, preview proof, and Sword02 local override.

Generated `Assets/**/Generated/**` files and proof/evidence are derived state and must be regenerated through Store Tool/provider workflows rather than edited manually.

## Goals / Non-Goals

**Goals:**

- Adopt Hero Studio `f2854246` as the exact pinned provider and make Store Tool compile against its current animation contract.
- Remove Store's clip-level attachment-influence schema and all quality/compatibility/proof logic that samples it.
- Make attached compatibility/proof consistently mean exact current socket-to-Mount placement plus independent model-local part animation.
- Retire `Drop` from attached-equipment reusable pose authority instead of renaming its old detached-world choreography.
- Preserve exact/binary owned-hand references and prove automatic authored-hierarchy fallback on detach.
- Migrate Sword02 as the representative held-motion proof without reproducing the retired release-basis world path.
- Regenerate deterministic derived outputs/evidence from authoritative Store content.

**Non-Goals:**

- No Store-owned detached-object runtime, projectile, physics, ballistic, loot, or trajectory system.
- No new replacement family that encodes “detached while logically attached.”
- No gameplay semantics in Store pose or compatibility metadata.
- No change to model ids, UnitRefs, Mount, Grip.Primary/Secondary, or compatibility capability naming.
- No manual edits to machine-owned `Generated/**` files.
- No APK/Player build.

## Decisions

### 1. Advance provider, pose authority, workflow authority, and adaptation contract together

`Dependencies/hero-studio` will be pinned to `f28542462d816a3c37b16a88fec291f496e32fb3`. The lock's `heroStudioRevision` and `poseAuthorityRevision` will both advance to that exact revision, and `workflowSha256` will be recomputed from the pinned provider workflow.

This is intentionally broader than a runtime-only bump. The provider's pose/compiler contract changed by deleting an authored channel; retaining `poseAuthorityRevision: c7eeb1d7...` would violate the existing rule that old pose-review authority may be retained only when pose-critical semantics are verified unchanged.

`PoseApplicator.AdaptationContract` will advance from `rigid-named-motion.v2` to `rigid-named-motion.v3`. Store composition no longer adapts scalar attachment authority or terminal attached Drop behavior, so the adaptation identity must reflect the new source-to-provider contract.

These identity changes intentionally stale reusable pose approvals/evidence recorded against the old provider/workflow/adaptation context. Repair uses current canonical capture/review rather than compatibility shims.

**Alternative considered:** advance only `heroStudioRevision` and preserve old pose authority. Rejected because the provider VoxelSpec/compiler/workflow semantics changed materially.

### 2. Delete Store attachment influence end-to-end instead of accepting-and-dropping it

The Store source contract will remove:

- `PoseTake.ReferenceInfluence`;
- `PoseScalarChannel` / `PoseScalarKey` if no unrelated use remains;
- PoseApplicator scalar conversion to provider `AnimationScalarChannelSpec`;
- attachability checks that exist only because reference influence required an attachment;
- influence-key phase collection and validation in pose quality;
- influence sampling/equivalence in choreography distinctness;
- `StoreEngine.SampleReferenceInfluence`;
- compatibility samples selected by “influence below one,” such as `moving-reference:<pose>`;
- tests/fixtures that fabricate scalar influence.

Stale reusable-pose or local-override YAML containing `referenceInfluence` must fail explicitly through the typed/strict source path or a focused Store validation before provider generation. It must not be silently ignored, because silent omission would make old detached-world choreography appear valid under a different meaning.

**Alternative considered:** keep the field in Store DTOs but omit it when calling Hero.Voxel. Rejected because that creates dead compatibility state and changes authored meaning silently.

### 3. Retire Drop from attached equipment pose taxonomy

`Drop` will be removed from the global Store pose-family policy and from required families of all equipment pose profiles. The six current equipment pose sets will remove their `Drop.*` takes and increment revisions because their family coverage/applicability changes.

The old `Drop.ForwardTip`, `Drop.SideTumble`, `Drop.FlatSettle`, and `Drop.EndOverEnd` takes are not renamed into another attached family. Their defining visual idea is independent world-space release/settle, which no longer belongs to an attached model track.

Remaining equipment families retain their current purpose:

- blade/polearm: held `Strike`;
- heavy: held `Swing`;
- ranged: held `Release`, optional `Aim`/`Reload`;
- magical: held `Cast`;
- all equipment: held/local `Idle`.

`terminalIntent: relative-settle` is not deleted globally merely because old Drop poses used it. Its remaining callers are audited separately; only unused/obsolete paths are removed.

**Alternative considered:** rename Drop to Release/Fall/Settle while keeping the curves. Rejected because that preserves a logically attached detached-object trajectory under a different name.

### 4. Sword02 proves held local motion, not old world trajectory

`Sword02/Slash.DiagonalDown` remains a `Strike` take and keeps the Sword part's local position/rotation animation as the starting choreography. The local override removes `referenceInfluence` and rewrites its rationale around exact-mounted held motion.

Acceptance is:

- attachment root stays exact to the live parent socket + Mount bind anchor;
- Sword local part motion remains a readable committed diagonal slash;
- active `Hand.Right -> Grip.Primary` follows the grip exactly;
- no release/return scalar or detached model-root interval exists.

If exact mounting makes the slash visually weak or distorted, only the local Sword keys may be retuned through the normal candidate/review flow. Exact reproduction of the former release-basis world path is explicitly not the target.

### 5. Compatibility sampling proves moving-reference exactness rather than release

Compatibility planning will continue to cover independent body/equipment clips and phases, but it will stop discovering “released poses” by scalar influence and stop generating release/return-specific sample labels/cases.

Replacement coverage is structural:

- sample held equipment while the body/socket moves;
- assert exact current socket-to-Mount composition;
- exercise independent equipment local phases while body phase differs;
- preserve existing exact hand/grip reference checks;
- use explicit detach/remove proof for authored-hierarchy hand fallback.

No Store compatibility case owns detached-object flight/settle after removal.

### 6. Regenerate derived state from current authoritative source

After provider/schema/taxonomy changes:

1. compose affected reusable pose authority with the new provider;
2. regenerate affected model-local `Generated/*.vox` / `*.animation.yaml` through Tool;
3. regenerate pose-composition provenance and compatibility inputs whose hashes changed;
4. capture/review current visual evidence required by the changed pose-authority/workflow/adaptation identity;
5. reseal/rebuild publication evidence through existing lifecycle commands.

The broad current grep count (176 files containing `referenceInfluence`) is not an edit list. Many are generated animation or tracked evidence. Authoritative changes are made at Store policy/pose source/local override/Tool/spec layers; derived files are replaced only by canonical regeneration.

### 7. Evidence invalidation follows existing authority boundaries

Because `poseAuthorityRevision`, workflow hash, and adaptation contract change, old reusable pose approvals are stale by existing policy. Equipment pose-set revision changes additionally stale their pose approvals and model-specific evidence. Sword02's local override change requires current model-specific capture/review.

Where an asset's effective visual animation remains identical after canonical recomposition, existing policy may allow reuse only if the current evidence schema/authority accepts it. The implementation must not manually rewrite provider ids/hashes into old review JSON to bypass validation.

## Risks / Trade-offs

- **[Provider/submodule/lock divergence]** -> move gitlink and lock together and verify provider resolution before content migration.
- **[Broad pose approval invalidation]** -> accept intentional staleness from the semantic provider/workflow/adaptation change; refresh through canonical review, not hash editing.
- **[Drop removal changes profile completeness]** -> update policy, six equipment pose sets, tests, generated inventory, approvals/reviews, and health/publication expectations coherently.
- **[Sword02 loses apparent reach under exact mounting]** -> retune only local Sword position/rotation if candidate capture proves it necessary.
- **[Derived-file fan-out becomes mistaken for source authority]** -> never bulk-edit grep results; regenerate from authoritative Store inputs and inspect the resulting diff.
- **[Compatibility proof loses useful moving-parent coverage]** -> replace scalar-release discovery with explicit exact-mounted moving-reference samples and retain detach/fallback proof separately.
- **[Unrelated active populate changes are absorbed]** -> keep this change isolated from existing dungeon population OpenSpec changes and unrelated workspace work.

## Migration Plan

1. Rebaseline the Hero Studio submodule to `f2854246`; update runtime revision, pose-authority revision, workflow fingerprint, and pose adaptation contract; prove provider resolution.
2. Add failing Tool tests for removed `referenceInfluence`, retired attached Drop family, exact-mounted compatibility sampling, and Sword02 local-only override.
3. Delete Store scalar influence schema/materialization/quality/sampling logic and migrate compatibility planning.
4. Remove Drop from pose policy and six equipment pose sets, increment affected pose-set revisions, and update Store pose documentation.
5. Migrate Sword02 override to local-only Strike choreography; run candidate generation/capture and retune local keys only if required.
6. Regenerate affected generated animation/provenance/compatibility state through canonical Tool commands.
7. Refresh required reusable-pose and model-specific visual evidence under the new provider/workflow/adaptation authority, then verify/seal affected assets.
8. Run focused Tool tests, full Store verification, provider-backed Unity preview/capture tests, stale-contract audits, and strict OpenSpec validation. Do not build Player/APK.
9. After verification, sync/archive the change and publish through normal Git workflow.

Rollback before publication is a normal repository revert including submodule gitlink/lock and Store source. After publishing new generated/evidence state, rollback also requires restoring the corresponding prior provider pin and authority/evidence set; no dual-format compatibility is maintained.
