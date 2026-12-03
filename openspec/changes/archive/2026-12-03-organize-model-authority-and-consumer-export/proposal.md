# Proposal

## Why

The Store now has 213 general models in one flat `Assets/Models` directory, while each asset's `Source/` folder mixes editable authority with machine-generated Hero.Voxel outputs. This scales poorly for human/agent navigation and makes consumer integration depend too closely on Store-internal file placement.

## What Changes

- **BREAKING** reorganize general `model.*` assets under one morphology grouping level: `Assets/Models/Humanoids|Creatures|Structures|Props/<ModelName>/`, while keeping morphology out of `id` and `unitRef`.
- **BREAKING** make `Source/` authored-only and move deterministic Hero.Voxel outputs into model-local `Generated/` for every spec-driven Store asset.
- Keep `asset.yaml`, `Reference/`, and `Proof/` model-local; remove obsolete proof-layout residue such as legacy `Proof/PartReview` where it is no longer authoritative, and stop treating transient visual-review input as durable authority.
- Add a Store-owned consumer export boundary that exports only healthy published content into a flat Hero.Voxel consumer source package: `<Model>.vox`, optional `<Model>.animation.yaml`, and `<Model>.unitref`.
- Export effective published geometry/animation rather than copying Store authoring source, so pose-managed models retain composed named-pose animation while Store `Reference/`, `Proof/`, manifest, morphology folders, and generated-file naming remain private to the Store.
- Preserve consumer/runtime identity: existing `id`, `unitRef`, `VoxelModelId`, and flat `Resources/VoxelUnits/<stable-id>` lookup remain unchanged; no Hero Studio provider behavior or game-side routing catalog is introduced.

## Capabilities

### New Capabilities

- `consumer-export`: Defines how healthy published Store assets are materialized as consumer-ready Hero.Voxel source packages without exposing Store authoring/proof layout or changing stable runtime identity.

### Modified Capabilities

- `asset-publication`: Replace the current generated-sibling source layout with authored `Source/` plus deterministic `Generated/`, and allow morphology-grouped general-model paths without morphology entering identity.
- `store-maintenance`: Make recursive model discovery, health derivation, repair, and population work operate across the morphology-grouped layout and the new generated-output location.
- `unity-baked-preview`: Read publication-validated generated bake inputs from `Generated/` rather than assuming generated siblings beside `Source/`.

## Impact

- `Tool/VoxelStore.Tool`: asset discovery/identity validation, generated-path resolution, generation/proof fingerprints, scan/verify/plan, new consumer export operation.
- `Tool/VoxelStore.Tool.Tests`: canonical-path, migration, deterministic regeneration, export, and consumer-boundary coverage.
- `Assets/Models/**`: one-level morphology relocation for all current general models.
- `Assets/**/Source/**` and new `Assets/**/Generated/**`: generated VOX/animation migration for spec-driven avatars, equipment, and general models.
- Preview planning/bootstrap inputs and documentation/workflow examples that encode the old generated-sibling layout.
- No change to Hero Studio packages, `VoxelModelId` derivation, game Config identity, or default flat `Resources/VoxelUnits/<id>` runtime lookup.
