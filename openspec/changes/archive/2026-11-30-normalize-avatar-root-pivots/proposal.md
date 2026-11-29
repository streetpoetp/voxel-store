# Proposal

## Why

Published rigid-body avatars can currently author any Body pivot and still pass Store validation, so their assembly origin may appear far from the neutral body's physical center and ground plane in runtime review and consumer composition. The current catalog already contains this defect across multiple avatars, so the Store needs an explicit reusable origin contract rather than asset-by-asset visual compensation.

## What Changes

- Define a canonical root-origin rule for reusable rigid-body avatars: the authored Body pivot is the center of the neutral occupied Body bounds in source X/Y and the minimum occupied source Z plane.
- Enforce that rule in deterministic Store compatibility validation, including fractional half-voxel centers when required by even/odd occupied extents.
- Migrate all current avatar Body pivots to the canonical root origin without changing geometry, identity, palette, VPU, equipment socket coordinates, or gameplay semantics.
- Regenerate and revalidate derived pose-composition, generated provider output, runtime proof, compatibility evidence, catalog/health state, and preview bake artifacts affected by the authoritative pivot changes.
- Keep the correction source-owned in VoxelSpec; do not add reviewer offsets, consumer-specific transforms, socket compensation, or Hero Studio runtime behavior.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `asset-compatibility`: add a canonical rigid-body avatar root-origin requirement so reusable avatar assembly origins are physically predictable and validation rejects off-center or non-grounded Body pivots.

## Impact

- `Tool/VoxelStore.Tool/StoreEngine.cs` rigid-body avatar validation and corresponding Tool tests.
- The authoritative `Assets/Avatars/*/Source/*.voxel.yaml` Body pivots for the current avatar catalog.
- Derived pose-composition provenance and generated animation/provider artifacts whose hashes include pivot/adaptation geometry.
- Runtime proof, avatar/equipment compatibility evidence, generated catalog/health output, and Unity preview-derived baked content for migrated avatars.
- No change is required to Hero Studio's pivot/runtime model, equipment Mount semantics, consumer APIs, or the runtime reviewer spatial-reference contract.
