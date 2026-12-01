# Proposal

## Why

Hero Studio now supports Composite-owned root-part references, but voxel-store is still pinned to an older provider revision and its authoring/preview contracts still assume pose-authored humanoids are single-part bodies. Without adopting the new provider capability now, the active dungeon-humanoid wave would keep producing hand geometry embedded in `Body` and later require avoidable re-authoring.

## What Changes

- Update the pinned Hero Studio dependency and provider lock to a revision that exposes canonical `VoxelComposite*` owned-part reference APIs, and migrate voxel-store preview/proof code away from removed Actor-named compatibility types.
- Allow v4 general models with one canonical `Body` root to own additional rigid visual child parts such as `Hand.Left` and `Hand.Right` without changing root placement authority or model identity.
- Keep pose-profile motion rooted in `Body`; owned child parts may remain trackless and inherit authored hierarchy unless Composite temporarily supplies an external reference.
- Extend gameplay-neutral physical-interface metadata so a parent socket may optionally declare zero or more owned-part references using an authored part anchor and an exact target socket on the attached child model. A socket with no reference metadata remains valid.
- Preserve attachment compatibility as socket-to-child-anchor matching. Owned-part references are additional presentation relationships and do not create compatibility capability, gameplay role, pair-specific correction, model identity, or another attachment graph.
- Allow attached child models to expose additional exact reference-target sockets while retaining their existing attachment anchor such as `Mount`.
- Carry resolved owned-part reference metadata through publication/preview-plan data and apply it through Hero Studio Composite in Grid/Focus/capture proof without introducing a voxel-store runtime abstraction.
- Pilot the contract with `BoneSentinel01` and `Sword02`, including unarmed fallback, one-hand follow, reference-release/return, detach restoration, empty-socket behavior, and invalid-target failure.
- Land this foundation before resuming `populate-dungeon-humanoid-wave` task 4.3 so later humanoids can use the final composition contract.
- No APK build.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `asset-authoring-pipeline`: Separate the actual Hero Studio provider revision from reusable pose-review authority so runtime-only provider changes that preserve pose generation semantics do not invalidate approved pose choreography.
- `asset-compatibility`: Extend reusable general-model compatibility so a canonical `Body` root may own rigid visual child parts and parent sockets may optionally declare generic owned-part references to exact sockets on an attached child while preserving legacy rigid-avatar behavior and cycle-safe attachment authority.
- `asset-publication`: Publish and project optional gameplay-neutral owned-part reference metadata and permit additional exact reference-target sockets without changing stable asset identity, attachment-anchor authority, or empty-interface validity.
- `runtime-model-reviewer`: Apply resolved owned-part references for selected root-socket content through Hero Studio Composite while preserving independent empty assignments, per-socket state, and semantic-blind review behavior.
- `unity-baked-preview`: Consume the updated Hero Studio Composite API directly in baked preview/capture proof and demonstrate owned-part follow, release/return, detach restoration, and fail-closed invalid references without a local runtime owner.

## Impact

- `Dependencies/hero-studio` gitlink and `toolchain/hero-voxel.lock.yaml`.
- Provider lock authority gains an explicit pose-authority revision, defaulting to the actual Hero Studio revision for backward compatibility.
- Tool contracts/validation, pose geometry/materialization, compatibility evidence, preview-plan projection, and focused incremental dependency inputs.
- Preview Editor/runtime contracts, Grid/Focus composition, capture proof, and tests migrating from removed `VoxelActor*` names to canonical `VoxelComposite*` / `VoxelModel*` names.
- `BoneSentinel01` and `Sword02` authoritative source/manifest content as the first multipart/reference pilot.
- Durable workflow/spec documentation describing Body-root ownership, optional owned-part references, and the distinction between attachment anchors and reference-target sockets.
- Legacy `Assets/Avatars/**` rigid-body contracts remain valid and do not require immediate migration.
- The existing unrelated dirty `Preview/Unity/Assets/Preview/Runtime/UI/Tiny5Duo-Regular SDF.asset` remains outside this change.
