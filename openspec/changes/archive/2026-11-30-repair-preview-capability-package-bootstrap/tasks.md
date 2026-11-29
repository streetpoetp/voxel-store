# Tasks

## 1. Provider path migration

- [x] 1.1 Update the active Hero.Voxel lock and MSBuild references to the `hero.studio.voxel` package path, and verify the VoxelStore Tool test project builds and runs against the pinned provider.
- [x] 1.2 Update workflow documentation for the new package-family path and verify no active voxel-store integration reference still points at `Packages/hero.studio/hero.voxel`.

## 2. Preview package bootstrap

- [x] 2.1 Replace the single-package bootstrap with dependency-closure junction convergence rooted at `hero.studio`, reusing the provider capability resolver; verify normal bootstrap creates every expected embedded package junction, a second run is idempotent, and verify-only succeeds.
- [x] 2.2 Make bootstrap remove stale generated Hero Studio junctions but reject non-link package paths, and add focused bootstrap regression tests that exercise closure creation, wrong-target repair, stale-link cleanup, verify-only failure, and non-link protection.
- [x] 2.3 Broaden generated package ignore coverage and update the `unity-baked-preview` contract/workflow text; verify strict OpenSpec validation passes.

## 3. Integration

- [x] 3.1 Regenerate/resolve the Preview Unity package state from the corrected bootstrap and verify Unity opens/imports without unresolved `hero.studio.*` package errors.
- [x] 3.2 Run `git diff --check`, the focused Tool/bootstrap tests, and confirm unrelated pre-existing Preview Unity dirty files remain unstaged and unchanged.

## Workflow follow-up

- Sync and archive the OpenSpec change after verification.
- Commit/publish only the task-owned voxel-store changes while preserving unrelated Unity-generated state.
