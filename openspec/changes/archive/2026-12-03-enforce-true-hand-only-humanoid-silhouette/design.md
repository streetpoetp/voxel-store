# Design

## Context

See proposal.md - Why.

The current repository already has the correct runtime/composition topology: `Body + Hand.Left + Hand.Right`, Body-owned `Equip.Hand.*` sockets, exact `Hand.*.Anchor -> Grip.*` references, and no per-target hand weighting. The defect is entirely in visual authoring authority: the three current pure-hand humanoids still place shoulder-through-forearm/full-arm geometry inside `Body`.

Current examples make the mismatch explicit:

- `BoneSentinel01` keeps broad shoulders plus separate Body-owned upper-arm and guarded-forearm boxes.
- `BoneSpearman01` keeps a complete shoulder/upper-arm/forearm/wrist chain in `Body`.
- `BoneArcher01` documents and implements “the full arm silhouette” as Body-owned.

The existing reference-fidelity pipeline already treats `silhouette` as a required reviewed criterion and seals that evidence by hash. This change should reuse that authority rather than invent a brittle generic voxel classifier for “arm-ness.”

## Goals / Non-Goals

**Goals:**

- Make the approved floating-hand visual language unambiguous for every new weapon-capable humanoid.
- Make `Body` visually torso-only so it terminates cleanly and the independent hands cannot be confused with a conventional arm chain.
- Correct the three already-converted production models without changing their identity, hand anchors, equipment sockets, pose families, or provider behavior.
- Make the approved Hand-Only redesign board a durable construction/convention reference and re-seal affected model evidence against the corrected silhouette.
- Block task 4.8 `BoneKnight01` until the corrected convention is published.

**Non-Goals:**

- Add arm joints, bones, IK, elbows, stretching, procedural limb solving, or hand followers.
- Move `Equip.Hand.*` from `Body` to `Hand.*`.
- Change `Grip.Primary`, optional `Grip.Secondary`, exact root-part reference semantics, or attachment `referenceInfluence`.
- Introduce a global coordinate threshold such as “all voxels below Z=N are arm geometry.”
- Redesign unrelated humanoids that do not use the pure-hand owned-part convention.
- Build APK/AAB.

## Decisions

### 1. Define hand-only by visual separation, not by part names

The canonical hierarchy remains:

```text
Body
├─ Hand.Left
│  └─ Hand.Left.Anchor
├─ Hand.Right
│  └─ Hand.Right.Anchor
├─ Equip.Hand.Left.0
└─ Equip.Hand.Right.0
```

That topology is necessary but no longer sufficient for acceptance.

`Body` must terminate at the torso. It may keep ordinary torso thickness, chest armor, cloak surface, and torso decoration, but no lateral extension may visually read as an arm root or arm segment.

The visual target is:

```text
          torso
        [ Body ]

     visible separation

   [Hand.Left] [Hand.Right]
```

**Alternative considered:** declare the existing implementation correct because only `Hand.*` is externally referenceable. Rejected because the approved design is visual, not merely topological.

### 2. Enforce torso-only Body model-by-model

Each affected model removes all Body-owned lateral arm-root and arm-continuity geometry:

- `BoneSentinel01`: remove the broad lateral armor blocks together with the exposed upper arms and guarded forearms; reshape only the torso edge if needed so it still reads intentionally.
- `BoneSpearman01`: remove the lateral armor caps and the current left/right arm chain; keep the torso silhouette compact.
- `BoneArcher01`: remove the lateral cowl blocks and the full descending arm stack; keep leather/armor detail confined to the torso.

The existing `Hand.Left` / `Hand.Right` voxel geometry remains the owned movable hand content unless graphical review shows a small hand-shape correction is necessary to preserve the approved concept. Anchors and socket transforms are not moved merely to compensate for deleted arm geometry.

**Alternative considered:** retain a small lateral arm-root mass as torso decoration. Rejected because it still suggests a conventional arm and makes the hand-only language ambiguous.

### 3. Use the approved Hand-Only board as structural convention authority

The existing “UpperLimb vs. Hand-Only Voxel Redesign” image remains useful for the independent-hand topology, but its lateral arm-root depiction is superseded by this stricter decision. Apply should create/update the repository-owned structural reference so the final convention explicitly shows a torso-only `Body` with detached hands.

For each of the three affected models, current Product Target / Composition / Part Sheet authority must be audited before resealing:

- if current reference material is compatible with the torso-only floating-hand silhouette, retain it and regenerate fidelity hashes/evidence as needed;
- if it materially depicts or requires lateral arm-root mass, continuous arms, or another arm silhouette, refresh the affected reference construction material to a traceable stricter hand-only derivative before source can be accepted.

The existing `silhouette` fidelity criterion remains the acceptance mechanism; this change does not add another parallel visual-review schema.

**Alternative considered:** bypass model reference fidelity because the structural board is newer. Rejected because that would create two conflicting visual authorities and weaken the existing target-driven pipeline.

### 4. Do not add a generic geometric “arm detector”

The Store does not have semantic skeletal regions, and different humanoids intentionally vary in width, armor, and robes. A hard coordinate or connected-component rule would either reject valid torso shapes or allow visually wrong shoulder/arm silhouettes.

Enforcement therefore combines:

1. durable spec/convention text;
2. repository-owned structural reference;
3. model source review during the asset-scoped job;
4. existing target-fidelity `silhouette` evidence;
5. graphical neutral/equipped proof for the three corrected production models;
6. focused regression tests that ensure the canonical source/examples no longer encode the old “full arm remains in Body” convention.

**Alternative considered:** infer compliance from `Hand.*` part existence alone. Rejected because that is exactly how the current defect passed.

### 5. Preserve runtime and equipment behavior exactly

No provider/runtime contract changes are required. The corrected models continue to use:

```text
equipment <-> Body socket
    attachment referenceInfluence

hand <-> equipment Grip
    Set/ClearRootPartReference
```

Deleting Body arm geometry must not move attachment authority, change `Mount`, change grip targets, or reintroduce weighted hand references.

Because the hands are already independent rigid parts, their pose/grip movement should become visually clearer after the fixed arm geometry is removed.

### 6. Treat all current proof for affected models as stale after geometry correction

Changing Body geometry invalidates source hashes, generated VOX, standalone renders, target/reference evidence where applicable, pose captures, compatibility evidence that fingerprints geometry/provider inputs, catalog health, and graphical acceptance.

Regenerate only the closure affected by these three models and their concrete compatible equipment pairs. Preserve unrelated Ash/Blood/SDF/preview residue and the rest of the active humanoid-wave work.

### 7. Resume the humanoid wave only after corrected convention proof

`populate-dungeon-humanoid-wave` stays at 7/40 during this change.

The correction is complete only when:

- all three models show a torso-only Body plus visible Body-to-hand separation in neutral review;
- equipped one-hand/two-hand examples still place hands correctly through exact grips;
- no `UpperLimb.*` or weighted owned-part behavior returns;
- affected publication/compatibility/health gates are current and passing;
- strict OpenSpec validation passes.

Only then should task 4.8 `BoneKnight01` be authored directly against the corrected convention.

## Risks / Trade-offs

- **Removing lateral arm-root mass may make some models visually narrower** → improve torso surface detail, chest width, cloak/torso construction, or head/helmet balance without recreating arm-root geometry.
- **Torso decoration may accidentally recreate an arm-root silhouette** → require front/three-quarter graphical review against the updated torso-only Hand-Only reference, not only source topology.
- **Existing Product Targets may conflict with the new structural convention** → audit and refresh only conflicting reference construction material before re-accepting silhouette fidelity.
- **Existing pose captures can look “better” merely because the old arm stays fixed** → invalidate and recapture all affected pose/compatibility evidence after geometry change.
- **A generic geometry rule could overfit the current skeleton dimensions** → do not add coordinate-based arm detection; keep semantic visual acceptance in the established reference-fidelity workflow.
- **Active wave/unrelated dirty files may be accidentally swept into the correction** → scope edits and evidence regeneration to the three affected models, convention/reference artifacts, and directly affected generated closures.

## Migration Plan

1. Freeze `populate-dungeon-humanoid-wave` at 7/40 and record current unrelated dirty state.
2. Update the Hand-Only redesign board into repository-owned torso-only structural convention evidence and update durable convention/spec guidance.
3. Audit the reference package for `BoneSentinel01`, `BoneSpearman01`, and `BoneArcher01`; refresh only material that conflicts with the corrected floating-hand silhouette.
4. Correct `BoneSentinel01` Body geometry, regenerate the asset-scoped closure, and visually verify neutral plus equipped composition.
5. Correct `BoneSpearman01` identically, removing all lateral arm-root mass as well as the arm chain.
6. Correct `BoneArcher01` identically, removing the full descending arm stack before it becomes the template for later wave assets.
7. Refresh affected compatibility, pose, reference, catalog, and health evidence and update focused tests/guidance that encoded the old Body-owned full-arm assumption.
8. Run full relevant Tool/Unity verification, strict OpenSpec validation, and repository hygiene checks; do not build APK/AAB.
9. Publish/archive this correction, then resume `populate-dungeon-humanoid-wave` at 4.8 `BoneKnight01`.

Rollback restores the prior three model geometry and their matching evidence together. A partial rollback that keeps the corrected specs while restoring continuous Body-owned arms is non-conforming and must not be published.
