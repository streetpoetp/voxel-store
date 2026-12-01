# Proposal

## Why

City creature population is blocked at `Pigeon01`: the existing `model.creature-flying-ambient` profile correctly requires `Idle` and `Fly`, but the Store has no reusable pose-set authority or approvals for that profile. The city-creature wave is intentionally existing-authority-only, so this missing reusable authority must be established independently before the wave can continue.

## What Changes

- Author one Store-owned reusable pose set for the existing `model.creature-flying-ambient` profile with descriptive, visually distinct `Idle` and `Fly` takes.
- Use `Pigeon01` only as the representative candidate needed to render and visually approve the reusable choreography through the pinned provider.
- Record durable family-scoped approval evidence through the existing pose review/approval workflow, then prove ordinary production composition resolves from that authority.
- Leave final `Pigeon01` proof, seal, publication, and city-wave checkbox completion to `populate-city-creature-wave`.
- Do not change pose profiles, pose families, Tool behavior, runtime APIs, Collection selection, or build an APK.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

None. Existing asset-authoring and publication contracts already define reusable-pose development, representative visual approval, and production blocking when reusable coverage is absent.

## Impact

- `Store/Poses/model.creature-flying-ambient.yaml` plus its generated review/approval evidence.
- Minimum `Assets/Models/Pigeon01/**` candidate authority required to render and approve the reusable pose set.
- Derived Unity pose-gallery capture evidence used by the existing approval workflow.
- No Tool/Hero.Voxel/profile/family/API/Collection/APK changes.
