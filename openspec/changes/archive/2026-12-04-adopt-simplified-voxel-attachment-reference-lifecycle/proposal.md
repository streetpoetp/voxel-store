# Proposal

## Why

Hero Studio `f2854246` removes clip-level attachment `referenceInfluence` and makes current Composite bindings exact to the live socket. Voxel Store is still pinned to `04a6443d` and its reusable equipment pose authority, compatibility rules, preview proof, and Sword02 override still depend on the retired “logically attached but visually released” contract.

## What Changes

- **BREAKING** adopt Hero Studio `f2854246` as the pinned Hero.Voxel provider and refresh the lock/workflow authority required by that semantic provider change.
- **BREAKING** remove `referenceInfluence` from Store reusable pose schema/composition and reject stale reusable/local override content that still declares it.
- Retire Store-owned `Drop` as an attached-equipment pose family: remove it from the equipment pose profiles and reusable equipment pose sets instead of renaming its old release/settle choreography.
- Keep held equipment motion as ordinary model-local part animation while the attachment remains exactly mounted.
- Migrate `Sword02/Slash.DiagonalDown` to the new contract by preserving/retuning only its local Sword position/rotation tracks and removing its release/return scalar semantics.
- Update compatibility/publication/preview proof so an attached item is always exact-mounted, owned hands follow exact grip targets while references are active, and true drop/throw/flight presentation begins only after explicit detach outside Store pose animation.
- Regenerate deterministic generated animation and refresh only evidence invalidated by the provider/pose-authority migration; do not hand-edit machine-owned `Generated/**` output.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `asset-authoring-pipeline`: reusable pose authoring/composition must emit only provider-supported model-local transform animation and reject the removed attachment-influence channel.
- `asset-compatibility`: active attachments become exact-mounted; the old reference-influence/release contract and Store-owned terminal Drop behavior are removed while exact binary hand/grip references remain.
- `asset-publication`: publication must reject attachment `referenceInfluence`, stop requiring Store Drop pose coverage, and require generated/proof evidence to match the new exact-mounted provider contract.
- `unity-baked-preview`: canonical preview/proof must demonstrate exact mounted held motion plus detach/fallback behavior rather than attachment release/return through clip influence.

## Impact

Affected authority includes `Dependencies/hero-studio`, `toolchain/hero-voxel.lock.yaml`, `Store/pose-profiles.yaml`, the six equipment pose sets under `Store/Poses/`, pose schema/composition/compatibility Tool code and tests, Sword02 local pose override, generated animation for affected pose-authored equipment, pose approvals/reviews and compatibility/proof evidence invalidated by the semantic change, and the canonical Unity preview scenarios. Model ids, physical sockets/anchors, `Mount`, `Grip.Primary/Secondary`, package identity, and consuming-game mechanics remain unchanged. No APK/Player build is part of this change.
