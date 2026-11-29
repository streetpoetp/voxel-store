# Proposal

## Why

Voxel Store runtime-facing contracts already converge on opaque named poses, but Store authoring still exposes the older animation-centric vocabulary through `animationProfile`, `AnimationTemplates`, animation review/evidence, and equipment-specific pose-authoring rules. This leaves two competing domain models and keeps generic presentation data such as reference influence coupled to the weapon/equipment feature even though Hero.Voxel already treats playback and attachment composition generically.

## What Changes

- **BREAKING**: make `Pose` the first-class Voxel Store authoring/publication concept and migrate Store-facing `AnimationProfile` terminology to `PoseProfile`, including manifest schema, policy, Tool contracts, workflow commands, generated state, proof/evidence, and documentation.
- **BREAKING**: replace the Store `AnimationTemplates` authoring abstraction with reusable pose authority (pose sets/families/takes). Template remains at most an implementation detail during migration; it is not a public Store-domain peer of Model or Pose.
- Keep exact authored pose names, family identities, `.V<n>` variants, durations, curves, loop policy, terminal intent, and effective generated Hero.Voxel animation content unchanged unless an existing defect is discovered.
- Keep Hero.Voxel implementation terminology unchanged: `AnimationClipSpec`, animation tracks/assets/sampling, and Actor playback remain provider-owned technical concepts beneath the Store Pose boundary.
- Remove equipment/weapon-specific ownership from generic pose presentation channels such as `referenceInfluence`; applicability is determined by whether a composed/attached model can use the provider channel, not by combat or weapon semantics.
- Converge pose review, approval, provenance, health/catalog projection, candidate composition, and proof paths on pose terminology while preserving the existing visual-review and stale-evidence guarantees.
- Preserve consumer ownership of gameplay meaning: weapon class, attack behavior, damage, body reaction, primary/secondary role, AI, and inventory semantics remain outside Voxel Store. Cross-model presentation continues through explicit provider `PosePlan` orchestration established by the prior named-pose change.
- Treat this as a content-neutral authority/schema migration. Effective generated animation hashes should remain identical for unchanged authored poses; unchanged visual motion must not require artificial artistic re-review solely because terminology or evidence paths changed.
- Do not generalize the current single-rigid-part authoring applicator or add new model kinds in this change; multi-part/general-model pose authoring is separate follow-up work.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `asset-authoring-pipeline`: replace animation-profile/template intent and source composition requirements with pose-profile and reusable-pose authority while preserving the existing one-asset lifecycle and review gates.
- `asset-publication`: publish, validate, review, seal, and project Pose-domain authority; migrate profile/template/evidence terminology and allow generic attachment-reference influence without equipment/weapon ownership.
- `unity-baked-preview`: present and review Store-authored poses using pose-domain labels/evidence while continuing to execute pinned Hero Studio animation/Actor/pose-orchestration capabilities directly.

## Impact

- Store schema and content authority: `Store/animation-profiles.yaml`, `Store/AnimationTemplates/**`, asset manifest `animationProfile`, local template override/provenance records, and per-asset animation proof/evidence paths require an atomic migration to Pose-domain equivalents.
- Tool code/tests: `AnimationProfile*`, `AnimationTemplate*`, animation review/evidence contracts, CLI commands, catalog/health fields, hashes, diagnostics, and workflow text require coordinated renaming and behavior-preserving migration.
- Preview/capture: reviewer labels, candidate/review commands, reports, and proof paths move to Pose terminology; provider execution remains Hero.Voxel animation plus `hero.voxel.game` PosePlan orchestration.
- Hero Studio runtime APIs are not redesigned by this change. The checked-out Hero Studio submodule is already dirty relative to the repository pin and must be preserved/reconciled separately before any apply step that would touch provider state.
- Existing authored content should retain the same pose names and effective provider animation output. Migration validation must distinguish schema/evidence-path churn from real motion changes.
