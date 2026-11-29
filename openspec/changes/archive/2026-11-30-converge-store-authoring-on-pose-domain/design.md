# Design

## Context

See proposal.md for motivation. The lower runtime boundary is already correct: the completed named-pose change introduced opaque VoxelPoseName addressing, explicit provider PosePlan orchestration, and independent root/attachment tracks. Voxel Store still stores the older authoring vocabulary in manifest schema, policy, reusable motion files, Tool types/commands, proof paths, and review evidence.

Current Store reusable motion is geometry-independent authoring data composed into an effective Hero.Voxel VoxelSpec in memory. The current applicator still supports one rigid root and avatar/equipment kinds only; that limitation is deliberately unchanged here. Hero.Voxel remains the owner of AnimationClipSpec, compiled animation assets, tracks, sampling, and Actor playback.

The previous change converge-animation-contracts-on-named-pose-orchestration is implementation-complete but not yet synced/archived into durable specs. This change assumes that pose-name/orchestration contract as its baseline. The Hero Studio submodule checkout is also already different from the repository-recorded pin, so this change must not reset, advance, or absorb that provider state.

## Goals / Non-Goals

**Goals:**
- Establish one Store vocabulary: PoseProfile, PoseFamily, Pose/variant, reusable pose authority, pose review, and pose evidence.
- Make the Store-to-provider boundary explicit: Store Pose data materializes Hero.Voxel animation data; provider animation terminology begins below that adapter.
- Remove equipment/weapon ownership from attachment-reference influence while retaining validation that the target model has an attachment contract.
- Migrate manifests, policy, reusable pose data, Tool commands/types, generated projections, proof paths, and evidence atomically without changing effective provider animation for unchanged content.
- Reuse accepted visual judgments when canonical pose content and rendered/capture identity are unchanged.

**Non-Goals:**
- No Hero.Voxel runtime redesign, new PosePlan behavior, shared animation clock, blending, IK, or gameplay semantics.
- No new model kinds, articulated/multi-part reusable pose authoring, or general-model catalog redesign.
- No change to existing pose names, take counts, curves, durations, loop policy, terminal intent, or reference influence unless migration validation reveals a real defect.
- No compatibility alias layer that keeps AnimationProfile/AnimationTemplate as parallel Store authority.

## Decisions

### 1. Pose is the Store domain; animation starts at the Hero.Voxel boundary

The ownership boundary is:

    Voxel Store
        PoseProfile
        PoseFamily
        Pose / Pose.V<n>
        reusable pose authority
        pose review/evidence
             |
             | materialize
             v
    Hero.Voxel
        AnimationClipSpec
        animation tracks/assets/sampling
             |
             v
    hero.voxel.actor / hero.voxel.game
        independent tracks + PosePlan
             |
             v
    Consumer
        gameplay intent

Store code may mention AnimationClipSpec only where it directly creates, validates, hashes, or consumes provider representation. Store-facing schema, workflow, diagnostics, evidence, and review use Pose terminology.

Alternative considered: rename Hero.Voxel animation types too. Rejected because those types accurately describe time-varying runtime implementation and are not the source of Store/weapon coupling.

### 2. Migrate Store authority atomically with no long-lived aliases

Target authority names:

- asset manifest animationProfile -> poseProfile
- Store/animation-profiles.yaml -> Store/pose-profiles.yaml
- Store/AnimationTemplates/ -> Store/Poses/
- AnimationProfile* -> PoseProfile*
- AnimationTemplateSet / resolved template concepts -> PoseSet / resolved reusable pose concepts
- template-overrides.yaml -> pose-overrides.yaml
- Proof/Animation/ -> Proof/Pose/
- template-application.generated.json -> pose-composition.generated.json
- AnimationReviewEvidence -> PoseReviewEvidence

Inside Store/Poses, reusable files retain stable ids/revisions and family/take data. The profile selector is poseProfile; families remain opaque pose-family names and each take retains its exact authored pose name.

Tool workflow converges to pose-facing commands:
- pose-profile-resolution
- pose-profile-extend-form
- pose-profile-create
- compose-poses
- approve-poses
- accept-pose-review

Provider-source migration commands that explicitly operate on Hero.Voxel source syntax, such as stripping an inline animations block, may retain the word animation because they address provider representation rather than Store authority.

Alternative considered: keep old commands/fields as aliases. Rejected because two accepted vocabularies would preserve the ambiguity this change is intended to remove.

### 3. Reusable pose authority replaces template as the public authoring abstraction

The existing reusable data model is retained structurally: a versioned set selects a pose profile, optional physical forms, pose families, and named takes with choreography/channels. It becomes a PoseSet in Store terminology rather than an AnimationTemplate.

A PoseSet is authoring-only reusable pose data. It is not a runtime object and does not become a new Hero.Voxel layer. Composition still creates an effective in-memory VoxelSpec and passes it to the pinned provider compiler.

Alternative considered: copy pose curves into each model source. Rejected because it duplicates reusable authority and weakens current provenance/staleness checks.

### 4. Reference influence is attachment capability, not equipment semantics

Current reusable-pose validation rejects referenceInfluence unless profile kind is equipment. That check moves away from kind/weapon semantics.

Reusable pose data may contain reference influence. During asset composition/publication, a pose using that channel is valid only when the target asset exposes the Store attachment contract required to participate as an attachment. With the current catalog this still normally selects equipment assets, but the rule no longer depends on the string equipment and does not need redesign when another attachable model kind is introduced later.

The channel remains provider presentation data only. It does not imply detach/reattach topology, weapon state, attack result, body reaction, or gameplay events.

Alternative considered: permit reference influence on every model with no applicability check. Rejected because root-only models would accept presentation data that has no attachment reference to influence.

### 5. Effective provider animation is the migration invariant

Before schema/content migration, record the effective generated-animation hash for every current asset using the same canonical provider serialization already used by motion provenance. After migration and recomposition, unchanged assets must produce the same hash.

A mismatch is treated as a real content/runtime change, not as expected rename churn. The migration stops on that asset until the difference is explained and reviewed.

This allows broad Store schema changes while proving that Pose-domain convergence did not silently alter trajectories, duration, loop policy, part tracks, or reference influence.

### 6. Evidence migration uses semantic pose identity, not renamed file bytes

Existing approvals are tied partly to template file identity. Renaming directories and schema keys would otherwise make every accepted pose look artistically new.

Introduce a canonical reusable-pose fingerprint over the semantic fields that affect visual output and applicability: stable pose-set id/revision, profile/applicability, family, take name, duration, channels, terminal intent, reference influence, loop policy, and adaptation contract. It excludes repository path and terminology-only key names.

Old approved template evidence may migrate to pose approval without new artistic review only when:
- the old and new canonical pose fingerprints are equivalent;
- effective provider animation hash is unchanged;
- provider revision/workflow and adaptation contract are unchanged;
- referenced capture, image, and visual-review hashes are still current.

Schema-bound proof/provenance files are regenerated under Pose paths/names even when the artistic PASS is reused.

Alternative considered: invalidate every review because filenames changed. Rejected because that confuses authority-schema churn with visual-content change.

### 7. Preview changes labels/evidence ownership, not playback implementation

Reviewer UI, capture metadata, family comparison, diagnostics, and proof paths use pose terminology. Baked Hero.Voxel animation assets and model tracks remain the actual playback implementation.

Release/return proof chooses an explicit attached-model pose whose authored reference influence demonstrates the required behavior. It must not choose the proof case by checking weapon type or pose-name strings such as Attack or Drop. Existing representative assets may still be used when selected by data, but they are not semantic authority.

### 8. Apply is sequenced after the prior named-pose change

Before product-code mutation, sync/archive converge-animation-contracts-on-named-pose-orchestration so durable specs describe the already-implemented PosePlan baseline. Then validate this change against that durable baseline.

Do not reset or modify the pre-existing Hero Studio submodule checkout while doing this. This change should require no provider code or pin update; any discovered provider requirement is a scope stop and requires a separate decision.

## Risks / Trade-offs

- **[Risk] Atomic schema rename temporarily makes all assets unreadable mid-change** -> Perform policy/parser/manifest/content/evidence migration in one controlled branch and validate only the completed schema; do not publish an intermediate mixed state.
- **[Risk] Renaming evidence forces unnecessary visual review** -> Use canonical pose fingerprints plus unchanged provider/capture hashes to migrate artistic acceptance safely.
- **[Risk] Broad mechanical renaming leaks into provider types** -> Keep an explicit Store-to-Hero.Voxel adapter boundary and audit remaining Animation* names by ownership rather than search-and-replace.
- **[Risk] Generic reference influence becomes meaningless on root-only models** -> Validate channel applicability against the asset attachment contract at composition/publication time.
- **[Risk] New change conflicts with the still-active prior pose change** -> Sync/archive the prior completed change first and revalidate deltas before implementation.
- **[Risk] Existing dirty Hero Studio state is overwritten** -> Treat the submodule mismatch as pre-existing user work; no reset, checkout, pin change, or provider edit belongs to this change.
- **[Trade-off] Single-rigid-part authoring remains** -> Accept the limitation here; general multi-part pose authoring follows after terminology/ownership is clean.

## Migration Plan

1. Finish validation and sync/archive of the completed named-pose orchestration change; confirm its durable specs are the baseline and preserve the existing Hero Studio submodule checkout.
2. Capture per-asset effective provider-animation hashes and current reusable-pose/review identities as migration baseline.
3. Introduce PoseProfile/PoseSet/Pose review/evidence contracts and migrate Tool APIs/commands atomically, keeping provider AnimationClipSpec adapters unchanged.
4. Move Store policy/reusable data and asset manifests/proof paths to Pose-domain schema; migrate local overrides and approvals using canonical pose fingerprints.
5. Remove equipment-kind checks for reference influence and validate it through attachment applicability instead.
6. Regenerate catalog/health/provenance/evidence and assert unchanged assets retain identical effective provider-animation hashes.
7. Update preview/reviewer/capture labels and data-driven release/return proof; reuse existing artistic acceptance only when the fingerprint/hash criteria hold.
8. Run Tool tests, strict OpenSpec validation, Unity preview/capture tests required by affected contracts, repository hygiene, and diff review. Do not build an APK.
9. Rollback, if required, restores the Store schema/content/evidence rename as one unit; Hero Studio provider state remains untouched.
