# Proposal

## Why

The store is healthy but its active model, collection, style, pose, compatibility, and preview contracts are still specialized around 11 avatars and 14 equipment models. Before populating a 300+ reusable catalog focused on dungeon combat and city life (citizens, buildings, props, creatures), the store needs a backward-compatible general-model foundation that can represent static and animated reusable content without forcing every asset into `avatar` or `equipment`.

## What Changes

- Add a taxonomy-neutral canonical path for new reusable models under `Assets/Models/<ModelName>` with identity `model.<model-key>` / `voxel-store/model/<model-key>`, while preserving all currently published `avatar.*` and `equipment.*` identities and paths as valid legacy active content.
- Extend model manifests with gameplay-neutral physical/visual classification and generic physical interfaces so morphology/form/traits, parent sockets, and child anchors are independent from published identity and consuming-game meaning.
- Allow reusable models to be explicitly static or pose-authored: a model with no pose profile remains publishable without fabricated animation/pose evidence, while pose-authored models continue to use Store-owned reusable pose authority and existing Hero.Voxel animation contracts.
- Replace kind/form-only Collection coverage with deterministic selector-and-count coverage over gameplay-neutral model properties, so a foundation Collection can require minimum populations such as humanoids, creatures, props, structures, and buildings without owning asset identity.
- Generalize style scoping from hard-coded avatar/equipment buckets to selectors over current gameplay-neutral model classification while preserving existing style behavior for legacy models.
- Generalize physical compatibility participation to declared socket/anchor interfaces. Models without compatible interfaces do not enter attachment-pair proof; applicable attachment pairs retain concrete current pair verification and repository-tracked evidence rather than being approximated by game roles.
- Make generated catalog/health state scale to large model populations by projecting compact per-model classification, interface, pose/static state, collection coverage counts, and compatibility summaries while keeping detailed proof/evidence separately addressable and derived.
- Generalize Unity preview and the runtime reviewer so static/general models can be displayed and inspected without avatar/equipment-specific composition assumptions; existing avatar/equipment composed review remains supported.
- Keep the existing one-asset authoritative authoring/maintenance lifecycle. Collection expansion may expose many missing model slots, but each maintenance invocation still owns one bounded asset job.
- Explicitly defer the actual 300+/336-model dungeon-city population matrix and content creation to a subsequent population change.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `asset-publication`: support taxonomy-neutral new model identity, gameplay-neutral classification/interfaces, and valid static models while preserving current published avatar/equipment identities and pose-authored publication behavior.
- `store-maintenance`: support selector-and-count Collection coverage, deterministic large-catalog gap reporting, and bounded one-model expansion from quantitative coverage gaps.
- `reference-style-authority`: resolve style authority from gameplay-neutral model selectors in addition to preserving legacy avatar/equipment style scopes.
- `asset-compatibility`: evaluate attachment compatibility only for models exposing compatible generic interfaces while retaining concrete pair proof and current-evidence requirements for applicable pairs.
- `unity-baked-preview`: preview static/general models alongside legacy composed avatar/equipment content without requiring fabricated pose or mounted-context state.
- `runtime-model-reviewer`: review static/general models as first-class subjects while preserving focused animated/composed review for models that actually expose those capabilities.

## Impact

- `Tool/VoxelStore.Tool` manifest contracts, canonical identity validation, Collection schema/coverage evaluation, health/catalog projection, pose-profile resolution, compatibility routing/evidence, preview-plan generation, and corresponding Tool tests.
- `Styles/**` style-scope schema and resolution, while the current v3 low-resolution voxel style remains valid unchanged; dungeon/city selector scopes and their concrete visual references are added by the later population change.
- `Collections/**` and `Store/policy.yaml` coverage authority, with the current combat foundation remaining usable during migration and a generalized dungeon-city foundation prepared for later population.
- `Preview/Unity/**` generated catalog/bake/reviewer plumbing so assembly-only static models and generalized models do not depend on avatar/equipment enums or mandatory animation state.
- Existing `Assets/Avatars/**` and `Assets/Equipment/**` remain valid active content; this foundation does not rename, retire, or artistically redesign the 25 current models.
- No production game runtime, gameplay semantics, consumer-specific class/role taxonomy, or 300+/336-model population content is introduced by this change.
