# Proposal

## Why

Current voxel animation contracts privilege a shared semantic motion vocabulary such as `Attack`, `Hit`, and `Death` even though root and attachment tracks are intentionally independent. This makes reusable composition ambiguous: a weapon action does not imply that the body should play the same semantic motion, and some attachments should not participate at all.

## What Changes

- **BREAKING**: converge reusable animation addressing on opaque model-local pose names instead of `VoxelStandardMotion` / `VoxelMotionSide` semantic requests.
- Add a Hero Studio pose-orchestration surface above independent actor tracks that applies explicit per-track pose selections without introducing a shared clock or actor-wide animation state.
- Keep `hero.voxel.actor` semantic-blind: it continues to own root/attachment composition and independent `VoxelModelAnimationTrack` instances only.
- Make pose participation explicit: an orchestration plan may require a pose, optionally resolve a pose, preserve an existing track, or omit a model entirely.
- Remove implicit cross-model fallback such as `M.S.V -> M.V -> M.S -> M` from the general runtime contract; fallback candidates become explicit pose-name lists supplied by orchestration policy.
- Reframe Voxel Store animation publication from semantic motions to named pose families/coverage while preserving model-local variants and profile-driven authoring policy.
- Preserve existing authored clip names where they remain useful pose names; avoid a repository-wide rename solely for terminology.
- Update preview/proof to validate pose orchestration and independent playback through the pinned Hero Studio provider rather than locally inferring shared semantic motion behavior.

## Capabilities

### New Capabilities

- None.

### Modified Capabilities

- `asset-compatibility`: replace shared semantic-motion request/fallback assumptions with model-local pose-name selection and provider-owned cross-track pose orchestration while preserving independent playback.
- `asset-publication`: publish and validate named pose families/variants instead of treating `Attack`, `Hit`, `Death`, and similar names as privileged runtime semantics.
- `unity-baked-preview`: exercise pinned Hero Studio pose orchestration directly and prove composed pose plans without adding a voxel-store runtime surface.

## Impact

- Pinned Hero Studio dependency: `hero.voxel.game` gains generic pose-name/orchestration contracts; `hero.voxel.actor` may gain only a semantic-blind optional clip-resolution helper if required.
- Voxel Store Tool: semantic-motion parsing/projection and profile terminology migrate toward pose-family/pose-coverage concepts.
- Store animation profiles/templates and generated health/catalog output adopt pose terminology while retaining existing authored clip names unless a content-specific rename is justified.
- Preview/capture tests and compatibility proofs move from independently hard-coded semantic motions to explicit pose plans.
- Existing consumers of `VoxelStandardMotion`, `VoxelMotionSide`, `VoxelMotionRequest`, or `VoxelMotionCandidates` require migration to explicit pose-name selection/orchestration.
