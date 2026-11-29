# Tasks

## 1. Enforce the canonical rigid-body avatar origin

- [x] 1.1 Extend rigid-body avatar validation to derive the exact expected Body pivot from compiled neutral occupied-cell bounds using `(minX + maxX + 1) / 2`, `(minY + maxY + 1) / 2`, and `minZ`; verify existing single-Body, assembly-origin, socket, and equipment Mount contracts remain unchanged.
- [x] 1.2 Add Store Tool regression coverage for integer-centered and half-voxel-centered valid avatars plus lateral-offset and above/below-base invalid pivots; run `dotnet run --project Tool/VoxelStore.Tool.Tests` and verify the new cases and the full suite pass.

## 2. Migrate the current avatar catalog through existing authority owners

- [x] 2.1 Update only the Body pivot in all 11 current `Assets/Avatars/*/Source/*.voxel.yaml` files to the geometry-derived targets in `design.md`; verify a focused diff shows no voxel geometry, identity, palette, VPU, socket coordinate, or equipment-source edits.
- [x] 2.2 Regenerate each affected avatar's effective pose composition and provider-generated source through the existing Store/Hero.Voxel pipeline; verify generated outputs are current from authoritative source and no generated artifact was manually edited.
- [x] 2.3 Refresh required runtime presentation proof for the migrated avatars and inspect the current reviewer/capture evidence; verify each neutral avatar is centered on the canonical origin/ground plane and authored equipment remains correctly positioned relative to Body geometry, without building a Player or APK.
- [x] 2.4 Recompute pivot-dependent avatar/equipment compatibility evidence and regenerate catalog/health plus Unity preview-derived baked state; verify every migrated avatar/equipment pair uses the authored socket-to-Mount path with no pair-specific or reviewer compensation transform.

## 3. Integrated verification and scope hygiene

- [x] 3.1 Run `dotnet run --project Tool/VoxelStore.Tool.Tests` and `dotnet run --project Tool/VoxelStore.Tool -- verify`; verify all affected avatars return to healthy/published state, required collection coverage remains complete, and no compatibility regression remains.
- [x] 3.2 Run `openspec validate normalize-avatar-root-pivots --strict`, `git diff --check`, and a task-owned final diff/workspace review; verify the change contains no Hero Studio runtime modification, no equipment pivot policy change, no socket compensation, no Unity presentation offset, no unrelated dirty-worktree adoption, and no Player/APK artifact.

## Workflow follow-up

- After implementation review, archive `normalize-avatar-root-pivots` so the `asset-compatibility` requirement becomes durable project authority.
