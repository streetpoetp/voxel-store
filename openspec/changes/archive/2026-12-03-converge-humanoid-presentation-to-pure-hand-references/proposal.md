# Proposal

## Why

The current weapon-capable humanoid convention moves an entire rigid shoulder-through-hand `UpperLimb.*` part to follow equipment grips. That solves wrist separation, but it over-couples body silhouette to weapon motion and is unnecessary for the approved stylized voxel language.

Before authoring the remaining dungeon humanoid wave, converge on a simpler presentation model: Body owns the humanoid silhouette, only independent hands follow equipment grips, and hand-to-grip references are exact/binary rather than independently weighted.

## What Changes

- **BREAKING:** Replace the production humanoid owned-part convention `UpperLimb.Left` / `UpperLimb.Right` with `Hand.Left` / `Hand.Right`.
- Keep shoulder, upper-arm, forearm, sleeve, and shoulder-armor silhouette geometry in `Body`; only hand geometry belongs to `Hand.*`.
- Keep `Body` as canonical assembly origin, placement authority, pose-track authority, and parent of `Equip.Hand.Left.0` / `Equip.Hand.Right.0`.
- Preserve the physical contact anchors `Hand.Left.Anchor` / `Hand.Right.Anchor`, now directly parented to their corresponding `Hand.*` parts.
- Preserve equipment `Mount`, required `Grip.Primary`, optional `Grip.Secondary`, capability/side matching, exact-target filtering, stable model identity, and consumer-facing attachment semantics.
- Make an active owned-hand reference exact/binary: when a valid reference exists the hand follows the exact grip target; when the reference is cleared/absent the hand stays on its authored Body-relative hierarchy.
- Remove voxel-store content use of per-target `partReferenceInfluence(s)`; specifically remove the Rifle02 secondary-hand weighting override and its derived evidence.
- Preserve clip-level attachment `referenceInfluence`: it continues to control equipment relative to the Body-owned attachment socket for temporary release/return. It does not become a hand/grip weight.
- Define temporary weapon release as two independent operations: equipment attachment influence controls weapon-vs-Body presentation, while Set/Clear owned-part reference controls hand-vs-grip presentation.
- Migrate the only current production `UpperLimb.*` humanoids, `BoneSentinel01` and `BoneSpearman01`, before resuming `BoneArcher01`.
- Require a Hero Studio provider revision that removes per-target owned-part weighting while preserving generic exact owned-part references and existing attachment `referenceInfluence`; voxel-store consumes that revision through its normal pinned-submodule upgrade path.
- No skeletal rig, IK, elbow solving, gameplay semantics, model-id migration, manifest-version fork, or APK/AAB build.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `asset-compatibility`: Replace the canonical weapon-capable humanoid owned-part convention with pure independent hand parts; define grip references as exact/binary and keep attachment `referenceInfluence` separate from hand reference lifetime.
- `asset-publication`: Make Body reference authority cover the pure-hand runtime partition, reject production humanoid dependence on `UpperLimb.*`, and require authored/generated content to omit per-target owned-part influence channels.

## Impact

- Canonical guidance/specs: `WORKFLOW.md`, `openspec/specs/asset-compatibility/spec.md`, and `openspec/specs/asset-publication/spec.md`.
- Current production humanoids: `Assets/Models/BoneSentinel01/**` and `Assets/Models/BoneSpearman01/**`, including regenerated proof/compatibility/catalog evidence.
- Rifle02 pose content: remove the current `Grip.Secondary` `partReferenceInfluences` override while retaining its geometry, `Mount`, `Grip.Primary`, and `Grip.Secondary` frames.
- Real-content preview/Composite tests that currently assert `UpperLimb.*` become `Hand.*`; generic tests already using `Hand.*` remain valid.
- Hero Studio dependency: paired provider cleanup removes per-target owned-part influence data/sampling/weighted external-bind behavior while preserving generic exact owned-part references and attachment-level `referenceInfluence`.
- The active `populate-dungeon-humanoid-wave` remains paused at 6/40 until this convergence is published.
- Preserve unrelated worktree changes and do not build APK/AAB.
