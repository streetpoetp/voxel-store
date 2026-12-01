# Proposal

## Why

Single-model authoring is still paying whole-store planning and Unity rebake costs even though the workflow is explicitly asset-scoped. Current measurements show focused `asset-status` at about 4.1s while `preview-plan --candidate <id>` takes about 34.4s, effectively the same as the 30.9s full preview plan, so population work cannot scale efficiently to hundreds of models.

## What Changes

- Make explicit candidate preview planning evaluate only the requested asset plus directly required compatibility peers instead of performing a full-store scan first.
- Make Unity preview baking incremental and fingerprinted so unchanged derived assembly/animation assets are reused and candidate capture does not rebake unrelated published content.
- **BREAKING (repository Tool CLI):** make `generate <id>` refresh generated geometry/animation only and move expensive standalone/part proof rendering to a separate `proof <id>` operation, updating repository scripts/docs/tests in the same change.
- Share one per-command evaluation context for provider resolution, Store/pose policy, approvals, and compiled assets to remove duplicate compilation and repeated policy/evidence loading within one logical operation.
- Keep full scan, full verification, full Unity preview validation, current proof acceptance, sealing, compatibility, and publication gates unchanged as wave/final acceptance boundaries.
- Add measurable performance acceptance targets for the asset-scoped path, including candidate preview planning under 5 seconds on the current repository baseline and a normal warm-Editor single-model loop targeting a median of 5 minutes or less without weakening validation.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `store-maintenance`: strengthen bounded asset-scoped evaluation so focused authoring and candidate planning do not require unrelated whole-store reevaluation, while preserving full-store verification for wave/final acceptance.
- `unity-baked-preview`: make candidate preview/capture asset-scoped and allow fingerprinted reuse of unchanged derived baked content instead of unconditional rebake.
- `asset-authoring-pipeline`: distinguish fast generated-content refresh from downstream proof rendering while preserving the canonical stage order and proof/seal/publication requirements.

## Impact

- `Tool/VoxelStore.Tool/StoreEngine.cs`, `HeroVoxelProvider.cs`, pose workflow/evaluation support, and related Tool tests.
- Unity preview planning/baking and capture orchestration under `Preview/Unity/Assets/Preview/**`.
- `tools/capture-game-view.ps1` and workflow documentation where command semantics or focused authoring guidance changes.
- No consumer runtime API, Store authority model, publication identity, pose semantics, compatibility semantics, or APK workflow changes.
