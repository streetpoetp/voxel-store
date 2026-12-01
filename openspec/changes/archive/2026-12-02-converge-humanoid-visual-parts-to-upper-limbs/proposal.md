# Proposal

## Why

The owned-part reference foundation currently proves weapon-driven composition with tiny `Hand.Left` / `Hand.Right` visual parts while shoulder, arm, and forearm geometry remain fixed in `Body`. That produces an unnatural visual boundary during weapon motion: the hand follows the weapon but the rest of the limb does not.

Before continuing the humanoid population wave, converge the humanoid visual partition so each externally referenced side is one rigid upper-limb part containing shoulder-through-hand geometry, without changing any attachment, pose, provider, or consumer architecture.

## What Changes

- Replace the current humanoid pilot visual partition `Hand.Left` / `Hand.Right` with `UpperLimb.Left` / `UpperLimb.Right`.
- Move each side's existing shoulder, upper-arm, forearm, and hand voxels out of `Body` into its corresponding `UpperLimb.*` rigid child part.
- Keep `Body` as the canonical assembly origin, placement authority, body-pose track target, and parent of `Equip.Hand.Left.0` / `Equip.Hand.Right.0`.
- Correct canonical root-pivot validation for multipart general models to derive the bottom-center from the complete assembled occupied bounds, so moving visual voxels between `Body` and owned children does not change placement authority when the assembled model is unchanged.
- Keep the physical grip-point socket names `Hand.Left.Anchor` / `Hand.Right.Anchor`; they remain directly parented to the corresponding owned visual part.
- Keep existing manifest `partReferences`, equipment `Mount` / `Grip.*` frames, Hero Studio Composite behavior, pose-profile architecture, model identity, and consumer APIs unchanged.
- Update source/publication/compatibility evidence so the referenced owned part is `UpperLimb.*` while the exact physical anchor remains `Hand.*.Anchor`.
- Update the humanoid authoring convention before resuming `populate-dungeon-humanoid-wave`, so later weapon-capable humanoids use the final visual partition instead of repeating the hand-only pilot structure.
- No skeletal rig, no shoulder/arm/hand articulation chain, no provider change, and no APK/AAB build.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `asset-compatibility`: Change the reusable humanoid owned-part convention from hand-only rigid descendants to left/right upper-limb rigid descendants containing shoulder-through-hand geometry, while preserving Body-owned attachment sockets and the existing generic owned-part reference mechanics.
- `asset-publication`: Change the publishable/reference-authority example and humanoid source convention from an owned-hand split to an owned-upper-limb split without requiring new standalone Part Sheets or changing model identity/reference authority; clarify that multipart canonical root pivots are derived from complete assembled occupied bounds rather than root-part-only bounds.

## Impact

- `Assets/Models/BoneSentinel01/Source/BoneSentinel01.voxel.yaml` and its regenerated deterministic source/proof/compatibility evidence.
- BoneSentinel's resolved derived catalog/preview part identity changes from `Hand.Left/Right` to `UpperLimb.Left/Right`; manifest `partAnchor: Hand.*.Anchor` declarations remain unchanged.
- Humanoid authoring guidance/specs used by the active dungeon-humanoid population wave.
- Tool root validation changes only for multipart general-model pivot derivation; no changes to Hero Studio, `VoxelComposite*` APIs, manifest schema, preview/reviewer contracts, equipment source contracts, pose profiles, stable ids, or consumer integration.
- Preserve all unrelated dirty worktree state, including the existing SDF/preview-derived/provider-submodule residue.
