# Design

## Context

See proposal.md - Why.

The current production convention has two layers that were added independently:

1. Voxel-store weapon-capable humanoids use `Body + UpperLimb.Left + UpperLimb.Right`, where each rigid `UpperLimb.*` contains shoulder-through-hand geometry and is externally referenced through `Hand.*.Anchor`.
2. The pinned Hero Studio provider additionally supports per-target `partReferenceInfluences`, allowing one referenced root-owned part to blend between its authored hierarchy and an exact attachment target.

The store currently has only two production models using the UpperLimb convention (`BoneSentinel01`, `BoneSpearman01`) and only one authored use of per-target weighting (`Rifle02 Release.Straight -> Grip.Secondary`). Generic preview/runtime fixtures already prove that `Hand.Left` / `Hand.Right` work as exact referenced root-owned parts.

Attachment-level clip `referenceInfluence` is a different contract. It resolves the attachment itself relative to its current Body-owned attachment socket/release basis and remains useful for drop/throw/release/return presentation.

## Goals / Non-Goals

**Goals:**

- Make `Body + Hand.Left + Hand.Right` the final weapon-capable humanoid visual partition.
- Keep all non-hand humanoid silhouette geometry in `Body`.
- Make hand-to-grip references exact and binary: reference present/cleared, never scalar weighted.
- Preserve `Mount`, `Grip.Primary`, optional `Grip.Secondary`, `Hand.*.Anchor`, Body-owned `Equip.Hand.*`, and stable model identity.
- Preserve attachment-level `referenceInfluence` and its existing release-basis semantics.
- Remove the provider and store content surface that exists only for per-target owned-part weighting.
- Finish convergence before task 4.7 `BoneArcher01` begins.

**Non-Goals:**

- Add skeletal joints, IK, elbow solving, arm stretching, or articulated limb chains.
- Move equipment attachment authority from `Body` to `Hand.*`.
- Replace `Mount` with a grip target.
- Infer one-handed/two-handed behavior from equipment names or classification.
- Change pose-profile families, model ids, consumer gameplay semantics, RPC/protocol, or network state.
- Remove attachment-level `referenceInfluence`.
- Build APK/AAB.

## Decisions

### 1. Canonical humanoid partition is Body plus pure hands

The final production hierarchy is:

```text
Body
├─ Hand.Left
│  └─ Hand.Left.Anchor
├─ Hand.Right
│  └─ Hand.Right.Anchor
├─ Equip.Hand.Left.0
└─ Equip.Hand.Right.0
```

`Hand.Left` / `Hand.Right` contain hand geometry only.

Shoulder, upper arm, forearm, sleeve, bracer/armor silhouette that visually bridges torso-to-hand space, and every other non-hand body feature remain in `Body`. Body animation therefore owns the complete humanoid silhouette except for the small independent hands.

This deliberately embraces the approved stylized visual language rather than approximating realistic arm articulation with one rigid shoulder-through-hand block.

**Alternative considered:** keep `UpperLimb.*`. Rejected because weapon motion unnecessarily moves shoulder/arm silhouette and can open shoulder/body seams.

**Alternative considered:** articulated arm hierarchy. Rejected because it turns a low-resolution presentation problem into a skeleton/IK system.

### 2. Physical attachment stays Body-owned

The physical attachment relation remains:

```text
Body.Equip.Hand.Right.0
        |
        v
Equipment.Mount
```

and equivalently for the left side.

The dependency graph stays cycle-safe because the attachment parent never depends on the referenced hand subtree.

Hand presentation remains a separate relation:

```text
Hand.Right / Hand.Right.Anchor -> Grip.Primary
Hand.Left  / Hand.Left.Anchor  -> Grip.Secondary?
```

No `Equip.Hand.*` socket is moved under `Hand.*`.

**Alternative considered:** attach the weapon physically through `Hand.*`. Rejected because it couples attachment authority to a referenced presentation subtree and weakens the current cycle-safe topology.

### 3. Hand-to-grip reference is set/clear state only

An active owned-hand reference is exact:

```text
reference active
    Hand.* anchor == exact Grip.* target

reference absent / cleared
    Hand.* inherits authored Body hierarchy
```

There is no per-hand/per-target scalar between these states.

The provider continues to own generic root-owned-part reference topology, validation, detach/rebind/replace lifecycle, pooling reset, and exact external bind calculation. Voxel-store does not add a follower, interpolation layer, or second state graph.

**Alternative considered:** keep `partReferenceInfluence` as an optional capability. Rejected because the approved pure-hand presentation does not need a blended arm/hand state and retaining the channel creates two competing meanings for “release.”

### 4. Attachment referenceInfluence remains separate and unchanged

Clip-level attachment `referenceInfluence` continues to mean:

```text
1 -> attachment follows current Body attachment reference
0 -> attachment stays on release basis / authored attachment motion
```

It is sampled on the attachment track and resolves before hand references.

It never becomes a hand-to-grip weight.

This separation yields two independent controls:

```text
equipment <-> Body socket
    attachment referenceInfluence

hand <-> equipment Grip
    Set/ClearRootPartReference
```

The existing shared transform validation/blending used by attachment release remains required even after per-part weighting is removed.

### 5. Temporary release uses deterministic binary ordering

When an authored presentation requires the weapon to leave the Body socket while the humanoid hand stays with the body:

Release:

```text
1. Clear applicable Hand -> Grip reference(s)
2. Animate attachment referenceInfluence 1 -> 0
3. Attachment follows release basis / authored motion
```

Re-grip:

```text
1. Return attachment referenceInfluence toward 1
2. Once the grip is back in its held relation, establish Hand -> Grip reference(s)
```

This prevents a pure hand from being pulled away with a released attachment.

For a persistent world drop/throw that should cease being an attachment, ordinary detach remains the terminal topology operation; `referenceInfluence = 0` is presentation release, not permanent detach.

The Store does not encode release timing as gameplay meaning. Proof/reviewer orchestration may exercise the set/clear sequence from authored presentation evidence.

### 6. Hero Studio removes only per-target owned-part weighting

This change requires a companion Hero Studio revision before voxel-store apply can complete.

Provider cleanup scope:

- remove VoxelSpec `partReferenceInfluences` authoring/data contract;
- remove compiled/generated-manifest per-target influence representation;
- remove baked `VoxelAnimationPartReferenceInfluence` data and target-index sampling;
- remove `VoxelAnimationSampler.SamplePartReferenceInfluence`;
- remove Composite track `GetPartReferenceInfluence`;
- remove weighted external-bind application for root-owned-part references;
- keep the hard/exact external-bind path used by generic owned-part references;
- keep attachment `ReferenceInfluence`, `VoxelAttachmentReferenceResolver`, release-basis lifecycle, and generic transform validation/blending;
- keep `SetRootPartReference` / clear/remove reference topology semantics.

Voxel-store must not directly patch a dirty provider submodule as a durable solution. The Hero Studio change is published first; voxel-store then advances its gitlink/lock through the normal consumer upgrade path.

**Alternative considered:** leave the provider feature unused. Rejected because this decision explicitly removes the unnecessary concept and keeping it would preserve schema/runtime complexity with no approved consumer.

### 7. Migrate both current production UpperLimb models in one convergence

The migration set is exactly:

```text
BoneSentinel01
BoneSpearman01
```

For each model:

- replace `UpperLimb.Left` / `UpperLimb.Right` with `Hand.Left` / `Hand.Right`;
- move all non-hand voxels from the old upper-limb parts back into `Body`;
- keep only hand voxels in `Hand.*`;
- reparent the unchanged `Hand.*.Anchor` to the corresponding `Hand.*`;
- keep `Equip.Hand.*` on `Body`;
- keep manifest `partAnchor: Hand.*.Anchor` and exact `Grip.*` targets unchanged;
- preserve root pivot, assembly origin, model id, unitRef, pose profile, and accepted Product Target/reference authority.

The existing complete-assembled-bounds root-pivot rule remains valid and does not need to be reverted.

### 8. Rifle02 loses per-target weighting but keeps independently justified pose motion

`Rifle02.pose-overrides.yaml` currently contains the only store-authored `partReferenceInfluences` entry, on `Release.Straight -> Grip.Secondary`.

Apply removes that influence channel.

Do not assume the rest of the local `Release.Straight` transform override is unnecessary. Compare it to current reusable pose authority and keep it only if its equipment trajectory remains independently justified by current visual intent. If the local transform override becomes redundant, remove it through the normal pose-composition workflow rather than by incidental text deletion.

`Grip.Primary` and `Grip.Secondary` sockets remain exact authored targets.

### 9. Update only production-convention tests; preserve generic hand fixtures

Generic preview/runtime tests that already use arbitrary exact `Hand.Left` / `Hand.Right` root parts are evidence for the new convention and should remain generic.

Update/remove tests specifically coupled to:

- BoneSentinel/BoneSpearman resolved part identity `UpperLimb.*`;
- “whole upper limb follows weapon” assertions;
- Rifle02 per-target weighted secondary-hand behavior;
- provider per-target influence serialization/sampling/weighted-bind behavior.

New real-content acceptance must prove:

- neutral Body + floating/pure-hand silhouette remains visually intentional;
- one-handed equipment moves only the primary hand;
- two-handed Rifle02 can drive both exact hands while both references are active;
- clearing one/both hand references restores authored hand hierarchy;
- attachment `referenceInfluence` release after clearing hand references does not drag hands with the released attachment;
- detach/reset restores reference-free authored hierarchy.

### 10. Resume humanoid population only after convergence is published

`populate-dungeon-humanoid-wave` remains at 6/40 during this change.

After provider cleanup, consumer pin advancement, both model migrations, evidence refresh, and strict validation are published, task 4.7 `BoneArcher01` becomes the first new humanoid authored directly against the pure-hand convention.

## Risks / Trade-offs

- **Pure hands may read as visually disconnected on some humanoids** → keep torso/shoulder/arm silhouette mass in Body and require graphical review of neutral plus equipped poses before publication.
- **Removing upper-limb geometry changes source/evidence hashes broadly for two models** → refresh only their affected proof/compatibility/catalog closure and preserve all unrelated dirty wave work.
- **Provider cleanup can stale Rifle02 generated animation and pose evidence** → publish the Hero Studio cleanup first, update the pinned provider, then recompute affected consumer evidence under one revision.
- **Release sequencing can momentarily pull a hand with a weapon if reference clear happens late** → proof the explicit clear-before-release / return-before-regrip ordering; do not reintroduce scalar hand weighting.
- **Deleting Rifle02 weighting could accidentally delete useful recoil choreography** → audit the remaining transform override independently before removing anything beyond the weight channel.
- **Canonical specs currently state the opposite UpperLimb decision** → this change explicitly supersedes that convention and updates durable guidance before new humanoid authoring resumes.
- **Existing Ash/Blood/humanoid-wave work is dirty and unrelated** → preserve it exactly; do not fold those assets into this convergence.
- **Provider submodule may contain local residue** → use the published Hero Studio revision and normal pin update; never treat local dependency dirt as the durable provider change.

## Migration Plan

1. Freeze the humanoid wave at 6/40 and rebaseline all pre-existing dirty state.
2. In Hero Studio, create/apply the companion provider cleanup that removes per-target owned-part weighting while retaining exact owned-part references and attachment `referenceInfluence`; publish and verify that provider revision.
3. Advance voxel-store's Hero Studio pin/lock through the normal upgrade path and prove generic exact `Hand.*` reference behavior remains green.
4. Migrate `BoneSentinel01` from `UpperLimb.*` to pure `Hand.*`, preserving Body sockets, hand-anchor names, manifest reference intent, root authority, and stable identity.
5. Migrate `BoneSpearman01` identically and visually review the newer target/model against the approved pure-hand concept.
6. Remove Rifle02 `Grip.Secondary` per-target weighting; audit whether its remaining local release trajectory still warrants a model-local override.
7. Regenerate only affected generated animation/proof/compatibility/catalog evidence and update real-content tests from upper-limb motion to exact-hand motion.
8. Run provider-attested graphical proof for at least BoneSpearman + Spear02 and BoneSentinel + Rifle02, including binary hand clear/re-grip around attachment release/return.
9. Run complete Tool tests, relevant Unity Editor/Runtime/Composite suites, full store verification, strict OpenSpec validation, and git hygiene; do not build APK/AAB.
10. Sync durable specs/guidance, archive/publish this convergence, then resume `populate-dungeon-humanoid-wave` at `BoneArcher01`.

Rollback restores the prior voxel-store source partitions and Rifle02 authored weighting only together with a provider revision that still supports per-target owned-part influence. Because this change intentionally removes the provider capability, partial rollback across mismatched provider/store revisions is not supported.
