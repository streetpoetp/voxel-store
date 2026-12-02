# Proposal

## Why

The current pure-hand migration changed humanoid part topology but preserved lateral arm geometry inside `Body`, so converted models still read visually as rigid full-arm characters instead of the approved floating-hand design. This must be corrected before `BoneKnight01` and the remaining humanoid wave reuse the wrong silhouette convention.

## What Changes

- Refine the canonical weapon-capable humanoid visual contract to a **torso-only Body**: `Body` terminates at the torso and contains no lateral arm-root or arm-segment geometry. `Hand.Left` and `Hand.Right` remain visually detached with clear empty space between torso and hands.
- Keep `Hand.Left` / `Hand.Right` as the only detached weapon-driven body parts, each containing hand geometry only and preserving the existing `Hand.*.Anchor` contract.
- Correct `BoneSentinel01`, `BoneSpearman01`, and `BoneArcher01` to the true hand-only silhouette while preserving model identity, Body-owned equipment sockets, exact hand-to-grip references, pose-profile semantics, and attachment `referenceInfluence`.
- Regenerate affected source/publication/compatibility/pose evidence and require graphical review proving visible Body-to-hand separation in neutral and equipped states.
- Pause `populate-dungeon-humanoid-wave` at 7/40 until the three corrected models and the updated durable convention pass validation; resume at `BoneKnight01` only after this correction is published.
- Do not reintroduce `UpperLimb.*`, articulated arms, IK, weighted owned-part references, or APK/AAB builds.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `asset-compatibility`: change the canonical owned-hand humanoid morphology requirement from “all non-hand arm geometry remains in Body” to a strict floating-hand silhouette where `Body` terminates at the torso.
- `asset-publication`: change publication acceptance for Body-authoritative hand splits so a model cannot qualify as canonical pure-hand content while retaining any Body-owned lateral geometry that can visually imply an arm root or arm segment.

## Impact

- Affects the authored voxel source and derived evidence for `BoneSentinel01`, `BoneSpearman01`, and `BoneArcher01`.
- Updates the reusable humanoid convention consumed by the active `populate-dungeon-humanoid-wave` before task 4.8.
- Updates canonical OpenSpec requirements and any focused Tool/Unity checks that encode the current incorrect Body-owned full-arm assumption.
- Does not change Hero Studio APIs, provider pinning, model ids, equipment `Mount` / `Grip.*` contracts, exact hand-reference lifecycle, gameplay semantics, or network/runtime data contracts.
