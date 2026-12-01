# Proposal

## Why

Dungeon creature population is blocked at `CaveBat01`: pose-profile resolution correctly selects the existing `model.creature-flying-combat` profile, but the Store has no reusable pose-set data or current approvals for that profile. The same authority gap exists for the already-declared floating-combat creature profile and would block later spectral/floating creatures.

## What Changes

- Author reusable named-pose sets for the existing `model.creature-flying-combat` and `model.creature-floating-combat` profiles without changing profile or family contracts.
- Use explicit representative creature candidates to render every required take through the pinned provider and record current visual review/approval evidence.
- Keep reusable pose source Store-owned and geometry-neutral; production models continue to consume approved pose authority through the existing composition workflow.
- Verify the new reusable authority with Tool validation, provider-backed Unity capture, pose distinctness review, and representative production composition.
- Resume blocked creature population only after the reusable pose authority is demonstrably current.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

None. Existing `asset-authoring-pipeline` and `asset-publication` requirements already define reusable-pose development, representative visual approval, and production blocking when reusable coverage is absent.

## Impact

- `Store/Poses/**` reusable aerial-creature pose sets, approvals, and reviews.
- One or more representative creature assets/capture evidence used only to establish and verify reusable pose authority.
- No Tool, Hero.Voxel, pose-profile, pose-family, runtime API, Collection selection, or APK workflow changes.
