# Proposal

## Why

The published Model Intent workflow correctly separates Collection coverage from creative campaign identity, but explicit population campaigns still call the default Collection planner, which returns only the first outstanding requirement. As long as `model.humanoid` is the first gap, the independent structure and prop campaigns cannot deterministically query their own target requirement through the same maintenance workflow. The active humanoid wave also still contains stale `40`-model/bootstrap wording even though its roster contains 39 ModelNames and the current remaining deficit is 32 after seven completed models.

## What Changes

- Add non-mutating requirement-scoped planning: `plan --collection <collection-id> --requirement <requirement-id>`.
- Keep default `plan --collection <collection-id>` behavior unchanged: autonomous maintenance still reports the first outstanding requirement after higher-priority repairs.
- Requirement-scoped planning reports only the named Collection requirement's current coverage gap with the same selector/count provenance used by ordinary planning; a satisfied requirement returns no job, and an unknown requirement fails explicitly.
- Update `voxel-store-maintain` so an explicit population campaign plans its exact `campaign.yaml` target requirement before choosing the next unchecked ModelName.
- Require each population asset job to re-plan the same requirement after publication. If the requirement is already satisfied before starting, the wave stops for roster review rather than overproducing to finish unchecked tasks.
- Update the active humanoid, structure, and prop changes in place; preserve roster order and checkbox progress.
- Correct the humanoid wave from 40 to 39 listed ModelNames and remove obsolete bootstrap/worktree status text.
- Align population/cutover workflow follow-up wording with the repository's automatic apply -> validate -> archive -> commit -> fetch/reconcile -> push/publish flow.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `store-maintenance`: Add requirement-scoped Collection planning for explicit campaigns while preserving default autonomous planning and derived coverage authority.

## Impact

- `VoxelStore.Tool` plan CLI and StoreEngine planning helpers/tests.
- `.agents/skills/voxel-store-maintain/SKILL.md`.
- Active `populate-dungeon-humanoid-wave`, `populate-dungeon-structure-wave`, `populate-dungeon-prop-wave`, and `cutover-dungeon-city-foundation-336` planning artifacts.
- No asset content, Collection selector/minimum, model identity, style/pose/interface authority, Hero Studio provider/runtime, or APK/AAB/Player build changes.
