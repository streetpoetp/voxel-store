# Design

## Context

See proposal.md for motivation.

The current lower runtime is already close to the desired boundary. `hero.voxel.actor` owns one independent `VoxelModelAnimationTrack` for the root and one for each attachment, and `VoxelActorClipResolver` resolves opaque exact clip-name candidates. It explicitly owns no cross-model animation semantics.

The semantic coupling exists above and beside that layer:

- `hero.voxel.game/Runtime.Unity/VoxelGameConventions.cs` defines `VoxelStandardMotion`, `VoxelMotionSide`, `VoxelMotionRequest`, and the implicit `M.S.V -> M.V -> M.S -> M` candidate grammar.
- Voxel Store `SemanticAnimationClipName` parses `Motion`, `Side`, and `Variant`, projects `SemanticMotionCoverage`, and hard-codes standard motion/side concepts.
- animation profile/template tooling uses that parser to validate family ownership and loop policy.
- preview capture still recognizes names beginning with `Attack` or `Drop` to decide when attachment-reference proof should move the body reference.
- durable compatibility specs currently say cross-model coordination is consumer-owned ordinary per-model commands and explicitly reject a shared orchestration surface.

Voxel Store remains a content provider and proof workspace; it MUST NOT acquire a reusable runtime layer. The pinned Hero Studio dependency remains the owner of runtime composition and playback.

## Goals / Non-Goals

**Goals:**

- Make an opaque model-local pose name the universal address for authored voxel animation.
- Add one reusable Hero Studio orchestration contract above independent actor tracks.
- Let a plan target root and arbitrary attachment bindings with required, optional, or preserved participation.
- Resolve all required selections before changing any planned track.
- Keep every model track's phase, duration, speed, loop state, and playback lifecycle independent after plan application.
- Make Store authoring understand pose families and model-local variants without globally parsing `Left`, `Right`, `Center`, `Attack`, `Death`, or other semantic words.
- Preserve existing authored clip names when they remain useful pose names and avoid evidence churn caused only by terminology.
- Keep gameplay-to-pose mapping in the consuming game.

**Non-Goals:**

- No animation blending, additive layers, IK, root-motion gameplay, shared phase clock, synchronization groups, or Unity Animator state machines.
- No procedural derivation of body transforms from a weapon trajectory.
- No pair-specific avatar/equipment choreography records.
- No gameplay events, damage, combo, weapon-class, cooldown, or AI semantics in Hero.Voxel modules.
- No voxel-store runtime facade or duplicate orchestration implementation.
- No repository-wide rename of `Idle`, `Attack`, `Drop`, or other existing clips solely because the runtime terminology changes.

## Decisions

### 1. Keep the orchestration layer above Actor

The ownership boundary is:

```text
Consumer game
    gameplay intent -> explicit pose plan
            |
            v
hero.voxel.game
    generic pose-plan contract + orchestration execution
            |
            v
hero.voxel.actor
    root/attachment bindings + independent tracks
            |
            v
hero.voxel
    clip data, sampling, VoxelAssemblyPose evaluation
            |
            v
hero.voxel.render
    rendering

voxel-store
    authors/publishes model-local pose names and visual proof
```

`hero.voxel.actor` stays semantic-blind. It MUST NOT know `Attack`, `Chop`, body reaction, equipment role, or gameplay intent.

The consumer owns the mapping from gameplay state to a pose plan. `hero.voxel.game` owns the reusable plan representation and safe coordinated application of that supplied plan; it does not choose game-specific pose names on the consumer's behalf.

Alternative considered: add body-reaction inference to `VoxelActorInstance`. Rejected because it would reverse the current independent-track architecture and make generic composition combat-aware.

Alternative considered: keep orchestration entirely in each consumer. Rejected because every combat/tool-using consumer would repeat required/optional target handling, preflight, and track-safe application even though those mechanics are presentation-generic.

### 2. Pose names are opaque runtime addresses

Introduce a small `VoxelPoseName` value type in `hero.voxel.game` that wraps one non-empty exact authored name. It is a presentation address, not a gameplay enum.

The runtime does not parse or reserve segments inside:

```text
Commit.Left
Commit.Left.V2
Chop
Fire
Reload
Attack
Death
```

`Attack` and `Death` remain valid names when content publishes them, but they have no privileged runtime meaning.

`VoxelAssemblyPose` keeps its current meaning: the sampled per-part transform state at one instant. Documentation and APIs use the explicit term `VoxelPoseName` whenever referring to an authored animation address so the two concepts are not conflated.

Alternative considered: reuse plain strings everywhere. Rejected for the upper contract because a dedicated value type makes the public boundary explicit while still unwrapping to ordinary exact strings before calling Actor.

### 3. Plans contain explicit per-target pose selections

The intended upper API shape is conceptually:

```text
VoxelPoseName
    exact authored address

VoxelPoseSelection
    ordered PoseName candidates
    required | optional
    playback options (loop override / speed when supplied)

VoxelActorPoseTarget
    root | VoxelActorBindingId

VoxelActorPoseCommand
    target
    play selection | preserve

VoxelActorPosePlan
    commands[]

VoxelActorPoseOrchestrator
    Apply(actor, plan)
```

Omitting a target preserves it. An explicit preserve command is allowed so callers can build declarative plans that enumerate known participants without changing them.

Candidate ordering is caller-owned data. There is no generated `Motion/Side/Variant` fallback. For example, a consumer may deliberately supply:

```text
root:        optional [Commit.Left.V1, Commit.Left, Commit]
left weapon: required [Chop.V2, Chop]
right item:  preserve
```

The two candidate lists do not need related names or aligned variants.

Alternative considered: retain `VoxelMotionRequest` and merely rename it to `PoseRequest`. Rejected because it would preserve the same hidden global grammar under new terminology.

### 4. Plan application preflights before mutating tracks

The orchestrator performs two phases:

1. resolve all non-preserve commands against the target model's own animation catalog;
2. if every required selection resolves, apply the resolved commands.

A missing optional selection becomes a no-op for that target. A missing required selection fails the plan before any track named by that plan is changed.

Once applied, each `VoxelModelAnimationTrack` continues independently. The orchestrator does not retain a shared clock or advance tracks itself.

To support non-throwing preflight without coupling Actor to `hero.voxel.game`, add a semantic-blind `TryResolve` capability beside existing `ResolveRequired` in `VoxelActorClipResolver` / `VoxelModelAnimationTrack`. It accepts arbitrary exact candidate strings and returns a resolved clip if one exists.

Alternative considered: catch `ResolveRequired` exceptions during orchestration. Rejected because expected optional absence should not use exceptions as control flow and would make clean all-target preflight harder to express.

### 5. Store authoring parses pose family + terminal variant only

Replace `SemanticAnimationClipIdentity(Motion, Side, Variant)` with a pose-oriented identity:

```text
PoseFamily
Variant?
```

A declared family is matched as a complete opaque name. A terminal canonical `.V<n>` suffix is the only structured take qualifier.

Examples:

```text
Chop             -> family Chop, base
Chop.V2          -> family Chop, V2
Commit.Left      -> family Commit.Left, base
Commit.Left.V2   -> family Commit.Left, V2
Attack           -> family Attack, base
```

`Left` is not parsed as a side. If both `Commit` and `Commit.Left` are useful, the profile declares them as two families.

Update profile family-name validation to permit dotted opaque family segments while continuing to reject empty/malformed names and variant suffixes as family identities. Loop policy remains keyed by declared family rather than hard-coded motion names.

Existing published names are audited during migration. If an existing dotted base name is legitimate content, add that exact family to its profile instead of renaming the clip merely to satisfy the new parser.

Alternative considered: stop parsing names entirely in Store. Rejected because authoring still needs profile-owned family coverage and canonical V<n> variant validation; those are useful content-authoring constraints and do not need to leak into runtime semantics.

### 6. Generated catalog converges on pose terminology

Replace Tool concepts such as:

```text
SemanticAnimationClipName
SemanticAnimationClipIdentity
SemanticMotionCoverage
SemanticMotions
semanticMotionCoverage
```

with pose-family equivalents.

Coverage reports one opaque family plus its variant set; it no longer publishes `Sides` or `SideVariants` derived from animation names. Physical attachment side remains available separately from socket/slot metadata and does not disappear from composition compatibility.

Do not keep a second long-lived semantic-motion projection beside pose coverage. This change is intentionally breaking and all repo-owned consumers/tests migrate in the same change.

### 7. Preview proof derives behavior from animation data, not pose words

Current capture logic treats `Attack*` and `Drop*` families specially when deciding whether to move the attachment reference during proof.

That logic must not become `Chop*`, `Throw*`, or another growing list of pose-name checks. Instead, reference-motion proof is driven by authored animation data: if the selected equipment pose contains or samples attachment reference influence below 1, the proof moves the body reference at the relevant checkpoint and validates release/return behavior.

Composed proof that specifically demonstrates orchestration supplies an explicit provider pose plan, for example body `Commit.Left` plus equipment `Chop.V1`. After the plan starts the tracks, capture may sample them at different normalized phases to prove they remain independent.

### 8. Hero Studio and Voxel Store change together, but ownership stays separate

The implementation touches the pinned Hero Studio submodule because the runtime API belongs there. The Voxel Store repository then advances its provider pin/lock and migrates Store tooling, profiles, preview, and proof to the new API.

No runtime types are copied into Voxel Store. If the required provider surface cannot be implemented cleanly upstream, the Store side stops rather than introducing a local substitute.

## Risks / Trade-offs

- **[Risk] `Pose` is confused with `VoxelAssemblyPose`** -> Use `VoxelPoseName` for authored addresses and keep `VoxelAssemblyPose` exclusively for sampled transforms.
- **[Risk] Required orchestration partially changes an actor before a later target fails** -> Resolve every required target first, then mutate tracks.
- **[Risk] Dotted existing clip names fail once side parsing is removed** -> Audit actual published names and explicitly declare any legitimate dotted pose family in profile policy before regeneration.
- **[Risk] Removing standard-motion APIs breaks external Hero Studio consumers** -> Treat this as an intentional breaking provider migration, update provider specs/tests and repo-owned usages, and document the direct mapping to explicit pose selections.
- **[Risk] Renaming generated catalog fields creates two vocabularies if compatibility aliases linger** -> Migrate repo-owned consumers atomically and remove the semantic-motion projection rather than maintaining parallel fields.
- **[Risk] Visual proof still smuggles semantics through pose-name string checks** -> Drive special capture behavior from authored channels/metadata such as reference influence, not `Attack`/`Drop` prefixes.
- **[Risk] Store proof changes invalidate accepted evidence** -> Preserve clip names and choreography where possible; regenerate/review only evidence whose effective policy, generated animation, provider revision, or capture contract actually changed.

## Migration Plan

1. In the pinned Hero Studio source, add semantic-blind optional clip resolution to Actor and prove it does not alter independent-track behavior.
2. Replace `VoxelStandardMotion`, `VoxelMotionSide`, `VoxelMotionRequest`, and `VoxelMotionCandidates` in `hero.voxel.game` with the pose-name, pose-selection, pose-plan, and orchestrator surface; update Hero Studio durable specs and tests.
3. Validate/publish the Hero Studio provider change, then advance the Voxel Store submodule revision and provider lock through the existing provider-update workflow.
4. Replace Store semantic motion parsing/coverage with opaque pose-family + terminal-variant parsing; migrate catalog/health output and tests.
5. Audit current animation profiles/templates/assets for dotted pose names. Explicitly declare legitimate dotted families; do not rename valid existing clips solely for the migration.
6. Update preview/capture to execute provider pose plans and replace `Attack`/`Drop` name checks with authored reference-influence evidence.
7. Regenerate affected catalog/generated animation/proof inputs and run Tool, provider, Unity preview, compatibility, and visual-review validation required by the existing publication workflow.
8. Update durable specs from this delta and publish only after current rendered evidence passes.

Rollback is a repository revert of the Store migration plus restoration of the previous Hero Studio submodule/lock revision. Because the old and new runtime contracts are intentionally not maintained in parallel, rollback must restore both sides together.
