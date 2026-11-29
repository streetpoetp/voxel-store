# Proposal

## Why

Hero Studio was split from one monolithic Unity package into a compatibility aggregate plus sibling capability packages, but voxel-store's preview bootstrap still exposes only the aggregate as one embedded package. Unity therefore cannot resolve the aggregate's `hero.studio.*` dependencies, and the active Tool integration also still points at the pre-split Hero.Voxel path.

## What Changes

- Update preview bootstrap so compatibility-full preview consumption exposes the `hero.studio` aggregate and its complete Hero Studio dependency closure as ignored embedded-package junctions from the pinned provider checkout.
- Fail closed on missing/invalid package graph entries and on non-link package paths; keep repeated bootstrap idempotent.
- Update the active Hero.Voxel Tool project path to `Packages/hero.studio.voxel/hero.voxel/Tool~/...`.
- Preserve the existing semantic Hero.Voxel workflow identity by normalizing the package-path-only relocation during fingerprint validation rather than invalidating reviewed evidence.
- Keep existing provider source-pin dependencies and unrelated Unity project state unchanged.
- Update the durable preview contract and workflow documentation to describe capability-package closure rather than one monolithic package.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `unity-baked-preview`: preview provider bootstrap now exposes the dependency-closed Hero Studio compatibility package family instead of a single monolithic package junction.

## Impact

Affected surfaces are `Preview/Bootstrap.ps1`, preview package ignore/documentation, the active Hero.Voxel lock/MSBuild references, and the `unity-baked-preview` spec. No Hero Studio runtime API, voxel asset format, model content, reviewer behavior, or APK workflow changes.
