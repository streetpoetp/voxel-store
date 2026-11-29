# Design

## Context

See proposal.md. Voxel-store currently creates one embedded junction at `Preview/Unity/Packages/hero.studio`. That worked while Hero Studio was physically monolithic. After the provider split, `hero.studio` is a dependency-only compatibility aggregate whose dependencies are sibling `hero.studio.*` packages. Unity treats the aggregate as embedded but has no source for those siblings, so package resolution fails before compilation. Active Tool references also still use the old pre-split Hero.Voxel path.

## Goals / Non-Goals

**Goals:**
- Preserve compatibility-full preview behavior.
- Resolve the package family from the pinned provider's own package graph rather than duplicating a package list in voxel-store.
- Keep embedded-package behavior that previously proved reliable for the preview project.
- Keep bootstrap deterministic, idempotent, Git-independent, and fail-closed around real package directories.

**Non-Goals:**
- Minimize the preview to a smaller selective capability root.
- Change Hero Studio package manifests or runtime APIs.
- Change voxel content, reviewer behavior, rendering semantics, or Android build behavior.

## Decisions

### 1. Expose the compatibility aggregate closure as sibling embedded junctions

`Preview/Bootstrap.ps1` will load the provider-owned capability resolver and resolve the closure rooted at `hero.studio`. For each package in that closure, it creates or verifies one junction under `Preview/Unity/Packages/<package-name>` pointing to the matching provider package root.

This preserves the preview's compatibility-full intent while matching Hero Studio's new physical package topology. It also lets Unity satisfy the aggregate's semantic-version sibling dependencies through embedded packages.

Alternative: add local `file:` dependencies for every package to the preview manifest. Rejected because the preview previously standardized on embedded package junctions after file-package integration proved less reliable, and it would duplicate Hero Studio's closure into project state.

Alternative: change the aggregate's package.json dependencies to relative file paths. Rejected because package manifests are provider distribution contracts and should not encode one consumer's filesystem topology.

### 2. Bootstrap owns only generated Hero Studio package junctions

The bootstrap may create, verify, retarget, or remove reparse-point entries whose names start with `hero.studio`. It must fail rather than replace a non-link path. Stale generated Hero Studio junctions outside the resolved closure are removed during normal bootstrap and reported as invalid during verify-only mode.

### 3. Reuse the provider-owned closure resolver

Voxel-store will source `Dependencies/hero-studio/tools/hero-studio-capability-packages.ps1` and call its closure resolver. This keeps package dependency semantics centralized in Hero Studio and avoids a second hand-maintained capability graph.

### 4. Migrate active Hero.Voxel tool references to the new package owner

The lock and MSBuild project references move from `Packages/hero.studio/hero.voxel/...` to `Packages/hero.studio.voxel/hero.voxel/...`. No Tool API changes are required.

### 5. Preserve semantic workflow identity across the physical package move

The provider workflow file changed only by replacing old Hero.Voxel package paths with the new `hero.studio.voxel` paths. Bootstrap and Tool provider validation normalize that exact package-path relocation before hashing the workflow. This reproduces the existing semantic workflow hash exactly while still detecting any other workflow text change, avoiding false invalidation of existing compatibility/review evidence.

## Risks / Trade-offs

- [Provider resolver becomes a bootstrap dependency] → bootstrap verifies the resolver exists before mutation and fails clearly if it is absent.
- [More junctions are visible under Preview/Unity/Packages] → all are generated, ignored, deterministic, and derived from one pinned provider graph.
- [Stale package-manager lock state may survive the failed import] → validation runs bootstrap first and lets Unity regenerate the lock from the corrected embedded closure; no hand-authored lock dependency graph is introduced.

## Migration Plan

1. Update the lock/MSBuild Hero.Voxel paths.
2. Replace single-junction bootstrap logic with closure-driven junction convergence.
3. Broaden the ignore rule and update workflow/spec text.
4. Run bootstrap twice plus verify-only mode, Tool tests, strict OpenSpec validation, and a Unity package refresh/open proof.
5. If validation fails, revert the voxel-store changes; the provider submodule remains unchanged.
