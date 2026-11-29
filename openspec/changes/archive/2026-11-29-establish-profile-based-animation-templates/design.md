# Design

## Context

See proposal.md. Store/animation-profiles.yaml already resolves six avatar and five equipment profiles with form restrictions, family coverage and loop rules. Actual animations are embedded in model-owned *.voxel.yaml (optional editable animation sidecars are also supported); generated animation siblings are provider-owned. The existing one-asset pipeline, candidate preview, independent compatibility and sealed motion review are the integration points. Axe03 Attack source uses identical phase times and influence keys across all four takes. SkeletonGrunt01 Death uses nearly identical falling sequences. The existing checks cannot substitute for artistic judgment.

## Goals / Non-Goals

**Goals:** author and approve choreography once per applicable profile/form, adapt it repeatably to each model, preserve independent review and the existing asset lifecycle.

**Non-Goals:** new runtime abstractions, Hero.Voxel compiler/schema replacement, articulated anatomy, procedural physics, gameplay animation selection, asset geometry changes, or a second production pipeline.

## Decisions

### 1. One policy with reusable motion authority

Extend Store/animation-profiles.yaml to resolve template sets; proposed Store/AnimationTemplates/ holds versioned editable motion data, not model geometry or a duplicate profile policy. Use explicit profile/form/family/take mapping, with explicit form specialization preferred to ambiguous inheritance. Preserve existing family and loop definitions and base/V1/V2/V3 names. Optional/side families only when meaningful; any declared family must have all four approved takes. Do not infer profile or form from model names.

Each template contains actual ordered channel keys in normalized phase and semantic directions, duration, motion scale rules, easing, intended action beats, terminal intent and (equipment only) reference influence where appropriate. Stable template IDs plus content fingerprints identify revision. No free-form executable expressions or new runtime animation language. Prefer shared choreography across compatible forms; specialize where the rigid shape and action require it. Template revision changes are explicit, not silent edits that retain approval.

### 2. Choreography catalog

Author each take as its own sequence rather than a single parametric generator that changes angles and durations. The following is a design starting point for visual iteration, not a claim that clips already exist.

| Profile | Motion language and distinguishing examples |
|---|---|
| avatar.grounded | compact weight shifts, single/double hop or uneven cadence, forward lunge or twist or jump strike, directional stagger, backward fall/forward trip/side fall/stagger-collapse |
| avatar.heavy | weight transfer, slow heavy hop, delayed slam, braced shove, double impact, delayed recoil and heavy settling |
| avatar.agile | restless stance, quick bounds, feint and pounce, lateral dodge-like recoil, abrupt tumble and rest |
| avatar.floating | hover patterns, flowing glide, spectral surge, retreat-and-return, contraction/ascent/descent/spiral contraction death with positive scale |
| avatar.winged | rigid silhouette hover, lift and bank, dive/swoop, aerial recoil, stall and fall; no fictional wing joints |
| avatar.caster | ritual sway, measured steps, charge/release, circular cast, interrupted ritual, collapse or finite magical contraction |
| equipment.blade | horizontal cut, thrust, rising cut, descending cut; form-aware grip-relative idle and release |
| equipment.heavy | axe chop, sweep, rising strike, throw-return; hammer/mace impact rather than blade cutting; pick-specific action |
| equipment.polearm | long thrust, sweeping arc, rising or hooking action where form permits; tip-aware trajectory and rest |
| equipment.ranged | bow whole-object draw-like anticipation/release, crossbow aim/recoil, rifle single/burst/brace; no fictional string or trigger articulation |
| equipment.magical | staff channel, forward cast, rising cast, circular cast and release |

Every required and declared optional family receives four distinct actual templates, including Idle, locomotion, Hit, Death and Drop as applicable. Avoid four copies of one beat structure, direction-only mirrors, and exaggerated idle translations. Keep readable anticipation, action, recovery or rest, appropriate weight, loop seams and stable bind-relative endpoints. Distinctness is a pairwise visual judgment, not just different labels.

### 3. Compose templates at the Tool boundary, not into model source

Tool resolves approved revision and current model physical dimensions from authoritative source/provider geometry; derive model-unit translation scales from body height/width or equipment length and bounds. Semantic Unity axes are Right +X, Up +Y, Forward -Z; use pinned Hero.Voxel conversion to source units/rotation convention, not a new guessed conversion. Respect actual assembly origin and noncentral pivot, socket/Mount. For avatar collapse evaluate transformed occupied bounds or conservative support geometry against the reference rest plane, adjusting translation rather than compressing the model. For equipment Drop compute an authored relative release/settle trajectory; actual world floor contact remains consumer-owned. Equipment Attack may stay attached, release, or fully detach visually and return through the existing influence channel. No topology mutation or gameplay event.

Keep each model's *.voxel.yaml geometry-only: name, VPU, assembly origin, parts, pivots and sockets remain authoritative there, while asset.yaml selects animationProfile and Store/AnimationTemplates owns reusable motion. Tool resolves templates plus optional model-local overrides, materializes Hero.Voxel AnimationClipSpec objects in memory, attaches them to an effective VoxelSpecDocument, and passes that effective document through the existing pinned Hero.Voxel compiler. The authoritative model YAML SHALL NOT receive copied template curves. Generated VOX and animation manifests remain provider-owned derived outputs.

Record exact selected template identities/revisions, adaptation version and inputs, effective animation fingerprint and explicit local override data in asset-owned provenance. Recomposition is repeatable and preserves explicit overrides; inline model animations are diagnosed as duplicate authority rather than silently merged. Overrides are scoped to a take, reviewed against template intent and current family policy, and do not become upstream model geometry authority. Preview/proof code may use an ephemeral serialized effective spec only as an adapter for existing provider APIs that require a path; it is derived and never an authoritative asset. This avoids changing Hero Studio while keeping model generation geometry-focused.

### 4. Approval and evidence lifecycle

Reuse existing explicit candidate proof planning. A template-development candidate may materialize a provisional revision for review while remaining ineligible for production application/publication; separate candidate status from approved revisions to avoid a circular dependency. Upstream source/geometry/reference/density validity is still mandatory. Approve template revision only after actual provider-backed comparison on representative models covering its claimed forms. Bind approval to motion data, applicability/adaptation contract, provider identity and reviewed capture evidence. Store compact durable review provenance consistent with existing evidence policy. Then apply approved motion to each production asset and independently review its actual geometry, composition and every take. Reuse upstream accepted evidence only when current under its owning validation.

Tool scan/plan/verify must report stale or missing template coverage/provenance, inline duplicated animation authority, and return the same asset to Source or earliest affected gate. Update motion evidence and seals to include applicable template revision, adaptation inputs, overrides and effective composed animation; no blanket invalidation of unrelated geometry evidence and no weakening of existing hashes. Numeric trajectory checks remain a mechanical floor. Review records must attest actual observed differences and quality per family/take and all six pairwise comparisons of the four core takes; attestation alone never passes artistic review. Fail on identical choreography, penetration, implausible slide, looping snap, ungrounded terminal pose or bad return. No auto-pass based on fingerprints.

### 5. Comparison layout using provider playback

Extend existing Preview/Unity Editor orchestration and registered capture scenario, not the Hero Studio runtime or its Inspector. Tool supplies exact candidate/published asset, family/takes, view and ordered phase inventory. Instantiate four independent provider render/Actor tracks with consistent scale, camera and lighting, readable exact names, synchronized elapsed-time start, plus normalized-phase comparison. Respect each clip's authored duration and loop behavior; do not stretch real-time playback. Compare multi-view ordered phases including distinct beats, seams and terminal holds; include composed moving-body equipment release/return. Dispose preview scope on exit. The ordinary published-only grid and shared Inspector remain unchanged. Evidence uses existing registered Game View capture/attestation; any comparison controls are only Editor proof orchestration, never a store playback implementation.

## Risks / Trade-offs

- A reusable template can propagate low quality widely: approve representative motion before migration and require asset-level comparison.
- Single rigid parts cannot articulate independently: constrain choreography to believable rigid motion and report unsupported cases.
- Different pivots and VPU can cause clipping or floating: use actual geometry and provider convention, test off-center pivots and varying sizes, inspect reference-ground contact.
- Template/provenance drift can invalidate publication: diagnose exact affected inputs and make reapplication explicit and repeatable.
- Previously completed profile change is unarchived: reconcile its delta specs before applying this change; do not modify or archive it as an implicit side effect of proposal.
- Comparison adds capture/review work: group families visually while retaining exact take coverage; no reduction of required proof.

## Migration Plan

1. Reconcile the completed predecessor specs; capture baseline model inventory, source/geometry and current validation state. Implement template resolution, adaptation, provenance, review gates and comparison with tests.
2. Develop provisional templates on SkeletonGrunt01, ZombieBrute01, Wraith01 and Axe03. Inspect actual rendered side-by-side playback and ordered evidence; approve only successful sets and complete those assets through the normal pipeline.
3. Author and approve remaining profile/form sets using representative candidates before broad application. Migrate the other 21 models one asset at a time to geometry-only model YAML plus composed effective animation, preserving exact model identity and geometry. Review all declared takes, regenerate compatibility and reseal current evidence.
4. Verify all 25 published and healthy, all required 388 core takes plus any declared optional/side takes present and visibly distinct; run Tool and Editor tests, attested capture, strict OpenSpec validation and diff hygiene. No APK.
5. On failure keep the affected template or asset blocked at its owning stage. Roll back coherent template/source/evidence changes together; never reuse stale seals or substitute unreviewed templates.
