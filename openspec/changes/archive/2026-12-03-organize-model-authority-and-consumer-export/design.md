# Design

## Context

See `proposal.md` for motivation.

Current Store discovery already walks `Assets/**/asset.yaml` recursively, but canonical identity validation still requires exactly `Assets/<Catalog>/<ModelName>`. General models therefore remain flat even though all 213 current `model.*` assets already declare one of four morphologies: humanoid, creature, structure, or prop.

Spec-driven assets currently use one extensionless `SourceBase`; provider generation writes `.generated.vox` and `.animation.generated.yaml` beside the authored VoxelSpec/palette. Preview, proof fingerprints, and several Tool paths infer those generated siblings from `SourceBase`.

Consumer verification against the pinned Hero Studio revision established two constraints:

- consumer model discovery is recursive and reads stable `.unitref` identity;
- the default runtime loader resolves models from flat `Resources/VoxelUnits/<stable-id>`, while consumer bake output preserves relative source directories.

Therefore Store organization can become hierarchical, but that hierarchy must not be exported into ordinary game model-source layout.

The current Store has 238 active asset roots and no duplicate `ModelName` across avatar/equipment/model kinds. That is current data, not a permanent identity guarantee, so flat consumer export must still detect future collisions.

## Goals / Non-Goals

**Goals:**

- Make general-model navigation scale with one deterministic morphology grouping level.
- Make `Source/` mean editable authority only and `Generated/` mean deterministic machine output.
- Preserve every existing published id, UnitRef, ModelKey, provider model identity, pose identity, and compatible runtime behavior through the migration.
- Give game projects a Store-owned export boundary that carries complete published voxel presentation without exposing Store internals.
- Keep preview/proof and consumer export as separate projections of the same Store publication authority.

**Non-Goals:**

- No deeper taxonomy such as Dungeon/Undead/Bone or City/Building/Shop.
- No change to collection selectors, gameplay semantics, or classification meaning.
- No migration of legacy `avatar.*` or `equipment.*` identities to `model.*`.
- No Hero Studio package, consumer-pipeline, Resources loader, or `VoxelModelId` change.
- No game-owned routing catalog or Store-owned production runtime API.
- No APK/AAB or Player build as part of this change.

## Decisions

### 1. General models get exactly one morphology directory

Canonical current mapping:

```text
humanoid  -> Assets/Models/Humanoids/<ModelName>/
creature  -> Assets/Models/Creatures/<ModelName>/
structure -> Assets/Models/Structures/<ModelName>/
prop      -> Assets/Models/Props/<ModelName>/
```

The first path segment remains the catalog (`Models`), the final path segment remains canonical `ModelName`, and the middle segment is validated organization only. `ModelKey`, `id`, and `unitRef` continue to derive from kind + ModelName.

Future morphology values require an explicit canonical group mapping before becoming valid production layout; the Tool must not pluralize arbitrary strings heuristically.

**Why:** morphology is already authoritative, stable, gameplay-neutral metadata and currently partitions 213 models into manageable sets. Form/traits/collection/game usage are multi-dimensional and would create unstable deep trees.

**Alternative rejected:** keep all models flat. This preserves implementation simplicity but leaves the root increasingly unusable for humans and agents.

**Alternative rejected:** multi-level semantic taxonomy. It duplicates metadata and makes ordinary classification changes filesystem migrations.

### 2. Source and Generated are separate model-local domains

Canonical spec-driven asset shape:

```text
<AssetRoot>/
├─ asset.yaml
├─ Source/
│  ├─ <ModelName>.voxel.yaml
│  ├─ <ModelName>.palette.yaml
│  └─ optional authored override inputs allowed by existing Store contracts
├─ Generated/
│  ├─ <ModelName>.vox
│  └─ <ModelName>.animation.yaml       # only when effective animation exists
├─ Reference/
└─ Proof/
```

`asset.yaml source.base` remains `./Source/<ModelName>` and `source.palette` remains Source-relative. No new manifest `generated` field is added. The generated base is deterministic from asset root + ModelName, just as identity is deterministic from kind + ModelName.

The Store's generated filenames do not need a second `.generated` marker because directory ownership already makes them machine-owned. Existing authored/manual override semantics, where supported, remain Source authority and are not silently reclassified as generated output.

**Why:** this makes the authority boundary visible from the filesystem without expanding manifest authority or coupling identity to generated paths.

**Alternative rejected:** retain generated siblings under `Source/`. It conflicts with the desired meaning of Source and causes agents to distinguish authority only by filename suffix.

**Alternative rejected:** one repository-global Generated tree. Model-local output keeps moves, deletion/rebuild, proof currentness, and asset-scoped work bounded.

### 3. Asset records carry resolved generated paths explicitly

Store discovery should resolve, for each asset, model root, authored source base, palette, deterministic generated base, Reference, and Proof as separate paths. Downstream generation/proof/preview code consumes those resolved paths rather than rebuilding generated filenames from `SourceBase`.

The provider remains the compiler/runtime-format authority. Store orchestration chooses where deterministic bytes are persisted.

**Why:** the old `SourceBase + generated suffix` convention is the coupling this change is removing. Central path resolution prevents new scattered assumptions.

**Alternative rejected:** teach every caller to replace `/Source/` with `/Generated/`. That recreates path policy across the codebase.

### 4. Consumer export is a publication projection, not an authoring copy

The Tool gains one asset-scoped export surface, conceptually:

```text
voxel-store export <asset-id> --consumer <consumer-model-root>
```

It evaluates the requested asset through current publication authority, then materializes:

```text
<consumer-model-root>/
├─ <ModelName>.vox
├─ <ModelName>.animation.yaml     # when published animation exists
└─ <ModelName>.unitref
```

The exported `.vox` and optional animation are the effective publication-validated presentation, not copied Store VoxelSpec/reference/proof authority. This is essential for pose-managed Store models because authoritative geometry Source intentionally omits reusable pose curves while generated animation contains the composed named-pose result.

No palette is required in the ordinary export package because the effective VOX already carries the geometry/material result consumed by pure-VOX Hero.Voxel mode. Store-specific manifest, morphology, Reference, Proof, catalog, seal, and generated naming are not exported.

Export is asset-scoped so a game or higher-level workflow can explicitly choose its content set without creating a second Store-owned game roster. Repeated calls may populate one consumer root.

**Why:** games need complete published presentation, not Store authoring machinery. Pure `.vox + .animation.yaml + .unitref` is already a supported Hero.Voxel consumer source shape.

**Alternative rejected:** copy `Source/` into the game. Pose-managed models would lose composed animation and games would inherit Store authority conventions.

**Alternative rejected:** point games directly at `Assets/Models/**`. That couples games to Store organization and exposes evidence/generated lifecycle as runtime integration.

### 5. Consumer export is deliberately flat

Morphology groups stop at the Store boundary. Export places model files directly under the supplied consumer model root.

This keeps the subsequent Hero Studio bake compatible with the current default flat runtime location:

```text
Assets/_Game/Art/Resources/VoxelUnits/<stable-id>.asset
Assets/_Game/Art/Resources/VoxelUnits/<stable-id>.animation.asset
```

If two selected assets would produce the same `<ModelName>` file stem in one root, export fails with both identities. It does not add kind/morphology/numeric suffixes because such suffixes would become a hidden routing convention.

**Why:** Hero Studio discovery can recurse, but it preserves relative source directories into bake output while the default Resources provider addresses a flat `VoxelUnits/<id>` location. Flat export avoids changing that provider contract.

### 6. Repository-layout migration does not create identity or artistic migration

Moving a model into its morphology group and moving byte-equivalent generated content into `Generated/` are repository/evidence-path migrations, not model redesign.

Before migration, capture a machine-readable baseline of active ids, UnitRefs, kinds, ModelNames, classifications, publication status, pose inventories, compatibility summaries, and collection coverage. After migration/regeneration, compare those semantic projections.

Path-bound deterministic audit/seal/proof metadata may need regeneration or re-keying. Existing artistic acceptance remains reusable when the effective rendered/generated content is byte/semantically equivalent; any effective geometry/animation change follows normal stale-evidence rules.

**Why:** requiring fresh artistic review for path-only moves would make a structural migration unnecessarily expensive, while silently keeping path-bound deterministic evidence would be incorrect.

### 7. Legacy proof residue is removed only when non-authoritative

`Proof/PartReview` cleanup is limited to legacy aliases proven unused by current publication/proof resolution. Transient `visual-review.input.json` files are removed from durable model state only where accepted/current review evidence is independently represented.

The migration must not delete unique evidence merely because a newer directory or accepted-review file exists.

**Why:** the goal is semantic cleanup, not evidence loss.

### 8. Consumer compatibility is verified with a four-shape game simulation

Acceptance includes at least one exported humanoid, creature, structure, and prop:

```text
BoneArcher01
CaveBat01
BakeryShop01
MarketCart01
```

The proof checks:

- stable exported UnitRefs;
- animated models carry named-pose animation while static models do not fabricate it;
- no Store-only Reference/Proof/manifest/generated naming leaks;
- the package is flat;
- pinned Hero Studio consumer discovery recognizes the exported source shape;
- baking/runtime identity remains the same stable `VoxelModelId` contract.

This integration proof uses the pinned provider already in `Dependencies/hero-studio`; it does not modify provider source.

## Risks / Trade-offs

- [Mass filesystem migration creates noisy diffs and can obscure real content edits] → inventory current worktree dirt first, use mechanical moves, compare pre/post content hashes and semantic store projections, and keep unrelated active population content changes distinct.
- [Generated-path assumptions are scattered beyond generation itself] → centralize resolved generated paths in the asset record and search/audit all `.generated.vox`, `.animation.generated.yaml`, and `SourceBase` sibling assumptions before migration completion.
- [Moving assets stales path-bearing proof/audit records] → distinguish content identity from evidence-path identity; regenerate deterministic path-bound records while reusing artistic acceptance only when effective presentation is unchanged.
- [Flat consumer export can collide on ModelName] → detect collisions before writes and fail closed; current 238 active assets have no duplicate ModelName.
- [A partial migration leaves mixed old/new layouts] → make validation reject old flat `model.*` roots and generated siblings in Source after cutover; migrate repository content and Tool support atomically in this change.
- [Consumer export accidentally becomes a second catalog] → export is requested by asset id, derives UnitRef from current manifest authority, writes no routing database, and never owns game selection semantics.
- [Active population work is already dirty] → preserve unrelated source/evidence edits byte-for-byte during structural moves and do not claim population-task completion as part of this change.

## Migration Plan

1. Add tests/fixtures for grouped model identity, morphology-group validation, separate Generated paths, deterministic regeneration, and flat consumer export before moving production assets.
2. Refactor Store path resolution so generation, proof, preview-plan, compatibility fingerprints, scan/verify/plan, and sealing consume explicit model-local Generated paths.
3. Add consumer export and prove static/animated pure-VOX package behavior against the pinned Hero Studio consumer contract without changing Hero Studio.
4. Capture the pre-migration semantic baseline for all active assets and selected/target collection coverage.
5. Mechanically relocate all current general models into the canonical morphology groups.
6. Move/recreate deterministic provider outputs for all spec-driven assets under model-local `Generated/`; keep authored Source inputs unchanged.
7. Remove only proven-obsolete `Proof/PartReview` aliases and transient review inputs, then regenerate path-bound deterministic evidence required by current contracts.
8. Regenerate catalog/health/preview-plan state and compare identities, publication state, pose coverage, compatibility summaries, and collection coverage against the baseline.
9. Run the complete Tool regression, focused preview/consumer integration proof, strict OpenSpec validation, diff hygiene, and explicit no-APK/AAB check.

Rollback before publication restores the former directory layout and sibling generated paths mechanically while preserving the captured source/evidence bytes. Because published ids/UnitRefs do not change, rollback does not require retired-identity migration.
