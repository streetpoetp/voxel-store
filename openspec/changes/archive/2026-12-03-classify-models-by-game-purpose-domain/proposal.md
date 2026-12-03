# Proposal

## Why

The Store currently organizes general models primarily by morphology even though the live catalog already separates into distinct reusable gameplay-purpose families with different presentation contracts: 155 city-oriented assets and 83 combat-oriented assets. Morphology-first layout therefore groups assets that share shape but not purpose, while 25 legacy avatar/equipment assets remain outside the unified model tree even though their animation and physical-interface behavior belongs to the combat presentation domain.

## What Changes

- Introduce reusable **game-purpose domain** and **role** classification above morphology. Initial domains are `combat`, `city`, `defense`, and `shared`; they are reusable presentation domains, not project names such as Core Raid, PVZ, or City Builder.
- Define the canonical model organization as `Assets/Models/<Domain>/<Role>/<Morphology>/<ModelName>/`, while keeping ModelName-based identity independent from domain, role, morphology, Collection membership, and repository path.
- Add explicit purpose-bound presentation profiles:
  - `style.profile` selects domain/role visual language beneath the existing shared `style.family`.
  - `interface.profile` optionally selects a reusable physical socket/interface contract.
  - existing `poseProfile` remains the explicit reusable motion contract.
- Keep domain/role authority reusable and presentation-oriented. It may select visual, pose, and physical-interface contracts but SHALL NOT own damage, AI, economy, progression, balance, attack results, inventory rules, or project-specific gameplay behavior.
- Establish variant policy: one model may be reused by multiple Collections when its geometry, style profile, interface contract, and pose authority are unchanged; a purpose-specific change to geometry, style, or physical interfaces requires a distinct model variant rather than conditional per-game behavior inside one asset.
- **BREAKING** migrate all 25 legacy `avatar` / `equipment` assets into the unified `model` kind and `Assets/Models/**` authority. Their old active id/UnitRef pairs are retired and replaced by canonical `model.<ModelKey>` / `voxel-store/model/<ModelKey>` identities; consumer projects must adopt the new exported UnitRefs.
- **BREAKING** replace morphology-only general-model grouping with domain/role/morphology grouping and validate that path classification agrees with manifest authority.
- Migrate current assets by existing authoritative evidence rather than name heuristics:
  - city: 48 civilian humanoids, 24 ambient creatures, 48 city structures, 35 city props;
  - combat: 8 combat humanoids, 48 combat creatures, `CryptArch01`, `IronBrazier01`, plus the 11 legacy avatars and 14 legacy equipment assets;
  - defense/shared remain available for future assets and are not populated by inventing current assignments.
- Extend Collection selectors and maintenance projections to understand domain and role so a game/content set can request purpose-specific reusable coverage without owning model identity or filesystem placement.
- Keep consumer export flat and Store-layout-independent; domain/role/morphology directories and profile-routing metadata remain Store authority rather than consumer source paths.

## Capabilities

### New Capabilities

- `model-purpose-classification`: Defines reusable game-purpose domains, domain-local roles, canonical domain/role/morphology organization, purpose-bound style/interface profile semantics, cross-domain reuse, and when purpose differences require a distinct model variant.

### Modified Capabilities

- `asset-publication`: Generalizes active publication to one `model` kind, permits reusable purpose classification while keeping consumer mechanics out of Store authority, migrates legacy avatar/equipment identities explicitly, and validates domain/role/morphology structure plus profile authority.
- `asset-compatibility`: Replaces legacy avatar/equipment role assumptions with explicit model interface-profile and authored socket/anchor contracts while preserving concrete Hand/Mount/Grip compatibility semantics.
- `reference-style-authority`: Adds reusable style-profile resolution beneath `low-resolution-voxel.v1` so combat/city/defense visual language is explicit without making Collection or project identity style authority.
- `asset-authoring-pipeline`: Resolves domain, role, morphology, style profile, optional interface profile, and pose profile at Intent before visual/source authoring.
- `store-maintenance`: Extends deterministic Collection coverage and planning with domain/role selectors and removes legacy avatar/equipment coverage as a separate inventory class after migration.
- `consumer-export`: Keeps exported source flat and identity-driven while adopting the migrated `model.*` UnitRefs and explicitly preventing Store domain/role/morphology organization from leaking into consumer paths.

## Impact

- Affects all 238 active asset manifests and general model paths, with path/evidence regeneration across Catalog, health, preview-plan, seals, compatibility records, and pose/reference provenance where path or identity participates in fingerprints.
- Explicitly identity-migrates 25 legacy avatar/equipment assets and updates `Store/retired-assets.yaml`; game consumers using their old UnitRefs require re-export/adoption.
- Requires Tool changes for discovery/validation, Collection selectors, generated projections, export, and migration verification.
- Requires style/profile policy additions and compatibility migration for existing Hand/Mount/Grip content, but does not require Hero Studio provider/runtime changes.
- Existing artistic acceptance remains reusable when effective geometry, animation, style inputs, and physical interfaces are unchanged; schema/path/identity-bound deterministic evidence is regenerated.
- Current population campaigns remain separate work and SHALL NOT gain task progress merely because their assets move or receive classification/profile metadata.
- No Unity Player, APK, or AAB build is part of this change.
