# Design

## Context

See proposal.md - Why.

The current BoneSentinel pilot already uses the correct architecture for provider composition: one stable model identity, canonical `Body` root, Body-owned `Equip.Hand.*` attachment sockets, hand-point anchors, optional manifest part references, and Hero Studio Composite-owned external part binding.

The only problematic boundary is visual ownership. `Body` still contains shoulder/arm/forearm voxels while the externally referenced owned children contain only hand voxels. During weapon-driven motion the hand can follow the equipment while the visible arm remains fixed in the Body presentation.

The provider resolves the referenced owned part structurally from the parent of `Hand.*.Anchor`; the manifest does not encode `Hand.Left` or `Hand.Right` as part names. Therefore changing the owning source part to `UpperLimb.*` requires no manifest-schema, provider, reviewer, or consumer API change.

## Goals / Non-Goals

**Goals:**

- Make each weapon-driven humanoid side one rigid owned visual part containing shoulder-through-hand geometry.
- Preserve the neutral/unarmed assembled silhouette and source coordinates as closely as possible.
- Preserve Body as root, pose, placement, and attachment-parent authority.
- Keep physical hand-point anchor names and equipment interface names unchanged.
- Establish `UpperLimb.Left` / `UpperLimb.Right` as the authoring convention for later weapon-capable v4 humanoids.

**Non-Goals:**

- Introduce shoulder, upper-arm, forearm, and hand as separate articulated parts.
- Add IK, skeletal rigging, joint constraints, or runtime limb solving.
- Change weapon animation ownership, reference influence, attachment topology, pose profiles, or gameplay semantics.
- Migrate legacy `Assets/Avatars/**` or all existing humanoids in this change.
- Change Hero Studio or consumer code.

## Decisions

### 1. Use one rigid `UpperLimb.*` part per side

The target source hierarchy is:

```text
Body
├─ UpperLimb.Left
└─ UpperLimb.Right
```

Each upper-limb part owns the complete visible side chain from shoulder through hand:

```text
UpperLimb.Left
  shoulder + upper arm + forearm + hand

UpperLimb.Right
  shoulder + upper arm + forearm + hand
```

This is deliberately one rigid part, not a visual skeleton. Weapon-driven external binding moves the whole visible limb as one unit, avoiding the current wrist-only motion boundary.

**Alternative considered:** retain `Hand.Left/Right` only. Rejected because the visible arm remains fixed when the hand follows a moving weapon.

**Alternative considered:** split shoulder/arm/hand into an articulated hierarchy. Rejected because it introduces unnecessary authoring/runtime complexity and a skeletal-rig problem that is outside the current low-resolution voxel presentation model.

### 2. Preserve Body-owned attachment sockets and hand-point anchor names

The physical frames remain:

```text
Body
├─ Equip.Hand.Left.0
└─ Equip.Hand.Right.0

UpperLimb.Left
└─ Hand.Left.Anchor

UpperLimb.Right
└─ Hand.Right.Anchor
```

The parent attachment sockets remain on `Body` so the dependency remains cycle-safe:

```text
Body socket -> weapon Mount
weapon Grip -> UpperLimb hand anchor presentation
```

`Hand.*.Anchor` continues to name the exact physical hand/grip point even though the owned visual part is now `UpperLimb.*`.

**Alternative considered:** rename anchors to `UpperLimb.*.Anchor`. Rejected because the anchor describes the physical contact point, not the owning visual region, and renaming would create unnecessary manifest/equipment/consumer churn.

### 3. Keep source coordinates and the existing Body-space pivot convention

For the pilot, move the side-specific shoulder, arm, forearm, and hand voxel declarations into the corresponding `UpperLimb.*` part without re-authoring their source coordinates.

The new upper-limb parts should use the same effective source-space basis as the current Body/Hand pilot so the neutral hierarchy reconstructs the same assembled silhouette before any external reference is active.

This minimizes geometry drift and keeps the change a partition rather than an artistic redesign.

**Alternative considered:** repivot each limb at the shoulder. Rejected for this change because the external reference is defined by the exact hand anchor and the provider already computes the effective bind basis from that anchor; repivoting would add coordinate migration without solving a current requirement.

### 4. Canonical multipart root pivot uses complete assembled occupied bounds

`ValidateGeneralRoot` currently derives the expected root pivot from `Body` voxels only. That is correct for a single-part model but wrong for a multipart model whose visual envelope is intentionally distributed across owned children: moving unchanged shoulder geometry from `Body` into `UpperLimb.*` shrinks Body-only bounds and incorrectly makes the unchanged root pivot appear stale.

For every general model, evaluate the bind-pose assembly and derive canonical bottom-center from the complete occupied bounds. For single-part models this is equivalent to the existing rule. For multipart models it makes pivot authority follow the assembled model rather than an arbitrary partition boundary.

The validator should reuse the same provider-evaluated complete occupied-bounds meaning already used by pose adaptation, with a small floating-point tolerance for transformed child parts.

**Alternative considered:** change BoneSentinel's root pivot to the new Body-only center. Rejected because the assembled geometry and intended placement did not change; doing so would turn a visual partition into a placement migration and could require downstream corrective offsets.

### 5. Keep pose ownership unchanged

The humanoid pose profile continues to generate the existing Body track only. `UpperLimb.*` receives no new independent pose track.

Without equipment reference:

```text
Body pose
  -> UpperLimb children inherit authored hierarchy
```

With a satisfiable equipment reference:

```text
weapon final Grip socket
  -> externally binds UpperLimb through Hand.*.Anchor
```

This means the whole upper limb follows weapon presentation while the rest of the character continues using the existing Body pose.

No pose-profile or pose-family contract changes are required.

### 6. Manifest part-reference declarations stay byte-for-byte semantically equivalent

BoneSentinel's manifest remains conceptually:

```yaml
partReferences:
  - partAnchor: Hand.Right.Anchor
    targetSocket: Grip.Primary
```

The Tool resolves the owning root part from source hierarchy. After the source partition change the same declaration resolves:

```text
RootPartName = UpperLimb.Right
PartAnchor   = Hand.Right.Anchor
TargetSocket = Grip.Primary
```

The same applies on the left.

Do not add a part-name field or migration alias.

### 7. Visual acceptance focuses on both neutral continuity and weapon-driven motion

The pilot must prove two opposite states:

1. **Neutral/unarmed:** moving geometry between source parts does not materially change the assembled BoneSentinel silhouette, shoulder/body seam, grounding, model bounds, or stable identity.
2. **Referenced weapon motion:** the complete shoulder-through-hand limb follows the weapon grip instead of only the hand.

If weapon motion produces an unacceptable shoulder/body separation, fix the visual partition or authored weapon/model presentation evidence. Do not add pair-specific runtime correction, IK, or transform-follow code.

### 8. Update only tests/docs coupled to the humanoid convention

Generic owned-part-reference fixtures may continue using arbitrary names such as `Hand.Right` when they are testing generic structural behavior rather than the production humanoid convention.

Update tests/evidence only where they assert BoneSentinel's production resolved part identity or where they document the standard v4 humanoid visual structure.

This avoids turning a naming convention migration into unrelated generic test churn.

## Risks / Trade-offs

- **Rigid upper-limb motion can open a visible shoulder/body seam during extreme weapon trajectories** → verify attack/release poses visually; adjust the authored partition/presentation if needed, never add runtime pair correction.
- **Moving shoulder voxels changes Body-only occupied bounds** → canonical root validation now uses complete bind-pose assembly bounds; verify single-part behavior remains unchanged and BoneSentinel retains the same root pivot/grounding.
- **Derived compatibility/catalog evidence records the resolved part name** → regenerate only the BoneSentinel-affected closure and confirm `RootPartName` changes to `UpperLimb.*` while anchor/target identities remain unchanged.
- **Broad search-and-replace could rename physical hand sockets/anchors** → explicitly preserve every `Equip.Hand.*` and `Hand.*.Anchor` frame; only visual part ids change.
- **Existing dirty provider/preview-derived/SDF files could be captured accidentally** → preserve all pre-existing worktree changes outside this change.

## Migration Plan

1. Rebaseline the current BoneSentinel source/evidence and preserve unrelated dirty state.
2. Rename its owned child parts to `UpperLimb.Left` / `UpperLimb.Right` and move the side-specific shoulder/arm/forearm/hand geometry out of `Body`.
3. Reparent the existing `Hand.Left.Anchor` / `Hand.Right.Anchor` sockets to the corresponding upper-limb parts; keep Body-owned `Equip.Hand.*` sockets and manifest declarations unchanged.
4. Correct multipart root-pivot validation to use complete assembled bind-pose occupied bounds and cover single-/multipart cases with focused tests.
5. Run focused source/pose/interface validation and verify resolved owned-part identities become `UpperLimb.*`.
6. Regenerate only BoneSentinel's affected deterministic proof/compatibility/catalog closure and review neutral plus weapon-driven presentation.
7. Update the durable humanoid authoring guidance and tests that are specifically coupled to the production visual-part convention.
8. Run focused Tool/Unity regression proof, strict OpenSpec validation, and repository hygiene checks; do not build APK/AAB.
9. Publish this foundation before resuming the dungeon-humanoid wave.

Rollback is straightforward: restore the prior BoneSentinel source partition and regenerate its affected derived evidence. No schema, provider, or consumer rollback is required.
