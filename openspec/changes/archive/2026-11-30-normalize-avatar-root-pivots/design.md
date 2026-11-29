# Design

## Context

See `proposal.md` for motivation. The current Store already treats `Body` as the assembly origin for reusable rigid-body avatars, but `ValidateRigidBodyAvatar` does not constrain the authored Body pivot. Hero.Voxel supports exact fractional pivots, places the selected `assemblyOrigin` part pivot at model origin, and evaluates Body-parented sockets in the same source coordinate space. Pose-composition provenance also includes pivot-derived geometry, so changing an avatar pivot invalidates downstream generated/evidence state by design.

Current catalog inspection shows the defect is systematic rather than isolated: most avatar pivots are substantially offset from the geometric bottom center of their occupied neutral Body bounds.

## Goals / Non-Goals

**Goals:**
- Make rigid-body avatar model origin deterministic from authored neutral Body geometry.
- Keep the correction in authoritative VoxelSpec source and fail validation when future avatars violate the invariant.
- Preserve Body geometry, model identity, palette, VPU, authored socket coordinates, and equipment Mount semantics during migration.
- Let existing deterministic generation/proof/compatibility mechanisms invalidate and rebuild all pivot-dependent derived state.

**Non-Goals:**
- Do not define one universal pivot policy for equipment or future props/vehicles/structures.
- Do not change Hero.Voxel compiler/runtime pivot semantics.
- Do not add Unity reviewer offsets, consumer placement corrections, or pair-specific avatar/equipment transforms.
- Do not recenter geometry by rewriting voxel coordinates.

## Decisions

### Compute the canonical pivot from full neutral occupied Body bounds

For the single rigid `Body`, derive the occupied cell bounds from compiled neutral geometry:

```text
minX..maxX
minY..maxY
minZ..maxZ
```

The required source-space pivot is:

```text
pivot.x = (minX + maxX + 1) / 2
pivot.y = (minY + maxY + 1) / 2
pivot.z = minZ
```

The `+1` converts integer voxel-cell indices to geometric cell extents, so an occupied range `0..10` centers at `5.5`. Hero.Voxel's existing fractional-pivot contract is therefore used directly when the exact center lies between voxel coordinates.

Alternative considered: use the centroid or bounding box of only the voxels touching the bottom plane. Rejected because feet, robes, tails, sparse contact points, or asymmetric details would move the logical model origin even when the neutral Body silhouette is otherwise stable.

Alternative considered: use center of mass / average occupied cells. Rejected because visual detail density would affect model origin and make authoring changes unexpectedly alter placement semantics.

### Validate compiled authoritative geometry rather than infer from preview bounds

The Store validator should derive the expected pivot from the compiled `Body` occupied cells that already participate in compatibility validation. This keeps the rule independent from Unity meshes, reviewer framing, renderer bounds, animation poses, and platform-specific bake state.

The comparison should be exact for values representable by the compiled source contract; the expected center is integer or half-integer because voxel placement remains grid-aligned. No tolerance-based normalization or silent correction is needed.

Alternative considered: auto-correct the pivot during compilation or preview planning. Rejected because publication would then accept invalid authoritative source and consumers could observe different origin semantics depending on which path compiled the asset.

### Change only the Body pivot during catalog migration

Each current avatar source keeps all voxel positions and all Body-parented socket `transform.translate` values unchanged. With `assemblyOrigin: Body`, changing the Body pivot shifts geometry and sockets by the same amount relative to model origin, preserving their relative relationship:

```text
geometry world = voxelCoordinate - BodyPivot
socket world   = socketCoordinate - BodyPivot

socket - geometry relationship is unchanged
```

Therefore no compensating socket edit is part of the migration.

Alternative considered: subtract the pivot delta from socket coordinates to keep their old world positions. Rejected because that would move sockets relative to Body geometry and would encode compensation for the previously invalid origin.

### Keep the invariant scoped to the current rigid-body avatar compatibility contract

The new rule belongs to `asset-compatibility`, beside the existing requirements for exactly one untransformed `Body`, canonical model frame, and authored equipment sockets. Equipment continues to use its authored `Mount` frame, which intentionally need not coincide with a geometric center.

This avoids prematurely imposing avatar assumptions on the broader generic-model direction being explored separately.

### Treat all pivot-dependent outputs as derived and rebuild through existing owners

Changing an authoritative pivot affects effective pose adaptation and pose-composition provenance, generated VOX/animation output, proof hashes, compatibility evidence, catalog/health state, and Unity preview bake artifacts. The implementation should not patch these files manually; it should run the existing asset pipeline/verification owners so stale evidence fails naturally and is regenerated from the migrated sources.

## Risks / Trade-offs

- [Large evidence churn] Normalizing all 11 avatars changes pivot-dependent hashes and avatar/equipment compatibility evidence. -> Migrate the catalog as one explicit authority change and regenerate through existing deterministic commands rather than hand-editing evidence.
- [Visual motion shifts relative to world origin] Pose tracks are adapted against pivot-aware geometry, so generated animation output may change even though reusable pose intent is unchanged. -> Regenerate effective pose composition and perform the existing runtime visual review before resealing.
- [Fractional pivots expose provider regressions] Several avatars require `.5` centers. -> Rely on the already-tested Hero.Voxel fractional-pivot path and add Store tests covering half-voxel avatar centers.
- [Future non-humanoid avatars may have intentionally asymmetric contact] Full-bounds centering favors a stable visual/model frame over physical support centroid. -> Keep this explicit as the rigid-body avatar contract; a different future model category can define another origin policy rather than weakening this one.
- [Dirty working tree can obscure derived changes] The checkout currently contains unrelated local state in the Hero Studio submodule and preview output. -> Apply must scope edits and verification to this change and avoid absorbing unrelated workspace changes.

## Migration Plan

1. Add deterministic validation/tests for the canonical rigid-body avatar pivot before changing catalog sources, proving invalid offset pivots fail and integer/fractional centers pass.
2. Update the 11 current avatar Body pivots to their geometry-derived targets:

```text
CultistAcolyte01  [5.5, 2.5, 0]
FoundationGuard01 [6,   2.5, 0]
Gargoyle01        [9,   3.5, 0]
Ghoul01           [8,   3.5, 0]
LichLord01        [7,   3,   0]
Necromancer01     [6,   2.5, 0]
SkeletonArcher01  [6,   2.5, 0]
SkeletonGrunt01   [6,   2.5, 0]
SkeletonKnight01  [7.5, 2.5, 0]
Wraith01          [6.5, 2.5, 0]
ZombieBrute01     [9,   2.5, 0]
```

3. Regenerate effective pose composition and provider-generated source for each affected avatar using existing Tool/pipeline ownership.
4. Refresh runtime presentation proof and visually verify that each neutral avatar is centered over the model origin/`Y=0` ground while its authored equipment socket placement remains correct relative to the Body.
5. Recompute avatar/equipment compatibility evidence, then regenerate catalog/health and Unity preview-derived baked state.
6. Run normal Store verification and require every affected avatar to return to healthy/published state with no compatibility regression.

Rollback is source-first: revert the validator/spec implementation and avatar pivot edits together, then regenerate derived state from the restored authoritative sources. No runtime migration or persistent consumer data conversion is required.
