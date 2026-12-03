# Proposal

## Why

The dungeon-city-foundation.v1 Collection must remain inactive until every population wave is complete and the full target coverage is healthy. A separate cutover change makes the final coverage audit, selection switch, rollback behavior, and final integration proof independently reviewable.

## What Changes

- Verify the inactive target Collection contains exactly 336 unique healthy published models: humanoid=99, creature=72, structure=80, prop=71, and combat equipment-role item=14, while the combat rigid-holder=11 requirement is verified separately as an overlapping subset of humanoids.
- Audit repository/proof growth, compatibility pairs, generated catalog size, and focused/full-scan consistency.
- Atomically select dungeon-city-foundation.v1 only after the target-health precondition passes.
- Run final full Tool, pinned Hero.Voxel, Unity runtime/editor, and graphical reviewer verification; preserve rollback to combat-foundation.v1 until verification succeeds.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

None. The guarded target-Collection planning and cutover behavior are already specified by the archived population-foundation contract.

## Impact

- Store/policy.yaml selected Collection, derived Catalog/health, full Tool verification, Hero.Voxel provider tests, Unity preview/reviewer proof.
- All prerequisite population-wave changes must be complete before this change is applied.
- No APK build.
