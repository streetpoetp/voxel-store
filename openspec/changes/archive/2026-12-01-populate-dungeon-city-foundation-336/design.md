# Design

## Context

See proposal.md - Why. The completed foundation change already implements manifest v4 general models, selector-based Collection v2/style v4 support, generic interfaces, static-model handling, and generalized preview plumbing, but it is still an unarchived OpenSpec change. The current published store remains 11 avatars + 14 equipment models, `low-resolution-voxel.v1` is still authored as style v3, and current pose take identity is validated by parsing `<PoseFamily>.V<n>`.

Hero.Voxel already bakes geometry and animation separately: `VoxelAssemblyAsset` owns assembly data while `VoxelAnimationAsset` owns clips and references its assembly. Runtime playback already supports pre-resolved `VoxelActorResolvedClip` values, so the hot path does not need a new animation abstraction.

## Goals / Non-Goals

**Goals:**

- Establish the contract and population infrastructure needed to reach 336 healthy reusable assets while keeping reusable identity independent from dungeon/city consumer ownership.
- Prove the foundation with eight representative models before expanding the remaining 303 assets.
- Make baked animation expose descriptive real pose names and explicit family metadata end-to-end.
- Keep gameplay intent and cross-model pose orchestration consumer-owned.
- Keep animation/playback hot paths free of avoidable GC allocation.
- Preserve the current 25 published identities and preserve their effective legacy style authority during the style-schema migration.
- Keep the store healthy during population by delaying Collection selection until the target foundation is complete.
- Scale maintenance so one-asset campaign work can use focused validation without weakening full-store gates.

**Non-Goals:**

- Generalizing reference-driven density beyond equipment.
- Creating game balance, AI, class, profession, faction, economy, or combat-role metadata in reusable model identity.
- Creating a voxel-store runtime or a second animation engine.
- Forcing physical attachment interfaces onto citizens, buildings, props, or creatures merely because of classification.
- Building an APK.
- Replacing valid multipart Hero.Voxel models with one-part geometry when multipart structure is genuinely required.

## Decisions

### 1. Implement only after the foundation change is archived/synced

`populate-dungeon-city-foundation-336` is designed against the completed behavior of `establish-dungeon-city-catalog-foundation`. Before apply work begins, archive/sync that completed change so these deltas modify one coherent durable specification baseline.

Alternative considered: implement both active changes concurrently. Rejected because both touch the same publication, maintenance, and preview capabilities and would make delta ordering ambiguous.

### 2. Make the target Collection generic and make the campaign roster thematic

The durable Collection is `dungeon-city-foundation.v1` with six disjoint coverage requirements:

| Requirement | Selector | Minimum |
| --- | --- | ---: |
| legacy avatars | `kind: avatar` | 11 |
| legacy equipment | `kind: equipment` | 14 |
| general humanoids | `kind: model, morphology: humanoid` | 88 |
| general creatures | `kind: model, morphology: creature` | 72 |
| general structures | `kind: model, morphology: structure` | 80 |
| general props | `kind: model, morphology: prop` | 71 |

These minima total 336 and do not overlap among `model.*` assets because morphology is singular.

The creative campaign roster is thematic but not identity authority:

| Slice | Count |
| --- | ---: |
| dungeon humanoids | 40 |
| dungeon creatures | 48 |
| dungeon structures | 32 |
| dungeon props | 36 |
| city citizens | 48 |
| city creatures | 24 |
| city buildings | 48 |
| city props | 35 |
| **new models** | **311** |

The exact 311 ModelNames are distributed across the eight population-wave task files so each wave has a finite deterministic creative backlog without adding a new Store schema for campaign names.

Alternative considered: encode dungeon/city into ids or Collection selectors. Rejected because it would make consumer/theme ownership part of reusable identity and permanent Store taxonomy.

### 3. Keep the current Collection selected until final cutover

`combat-foundation.v1` stays selected while the 311 new models are authored. Maintenance gains an explicit target-Collection mode so coverage and one next job can be evaluated against `dungeon-city-foundation.v1` without making the store intentionally unhealthy for the whole campaign.

Cutover occurs only when target coverage is complete and full verification passes. Selection update and verification are treated as one controlled migration; failure leaves the previous selection unchanged.

Alternative considered: select the new Collection immediately and let deficits represent progress. Rejected because normal store health would remain intentionally red for most of the campaign.

### 4. Migrate the existing style family to v4 without changing legacy effective authority

Keep the style id `low-resolution-voxel.v1`. Convert its manifest to v4 selector scopes while preserving the exact effective avatar/equipment reference sets and ordered traits used by the current resolver.

The migration shall reproduce current legacy resolution:

- legacy source-style common references remain empty;
- avatar/equipment source-style references remain the same files;
- target common reference remains the current common target reference;
- avatar/equipment target references remain the same files;
- existing global and equipment-scoped trait order remains equivalent.

Add new `kind: model` + morphology scopes for humanoid, creature, structure, and prop using accepted reusable reference boards. New model-scoped references/traits do not participate in legacy avatar/equipment resolution.

Because the current style authority digest is derived from resolved effective inputs rather than YAML schema bytes, tests must prove legacy resolution/digest preservation before accepting the migration. Do not assume preservation merely from schema equivalence.

Alternative considered: create dungeon and city style families. Rejected because the desired art grammar is one reusable low-resolution voxel style; theme-specific appearance belongs to each asset Product Target.

### 5. Keep family explicit in authoring and carry it into the baked animation asset

Current reusable pose YAML already structurally knows the family because takes are nested under `families:`. The problem is that `PoseTakeName` re-derives family from the take name and generated/baked animation drops the family field.

Change the data flow to:

```text
Store/Poses
family: Sweep
take.name: Sweep.Horizontal
        |
        v
ResolvedPose
Family = Sweep
Name   = Sweep.Horizontal
        |
        v
generated animation manifest
clip:
  name: Sweep.Horizontal
  family: Sweep
        |
        v
VoxelAnimationAsset
VoxelAnimationClip
  Name   = Sweep.Horizontal
  Family = Sweep
```

Take names are unique within one model and are opaque runtime identities. Dots are allowed but are not parsed. Family membership comes only from the explicit field.

The old `<PoseFamily>.V<n>` grammar and `PoseTakeName.Parse` family inference are removed from production authority. Coverage groups by explicit family and exact take names.

Alternative considered: keep `Attack.V1` as the baked name and add a display label such as `Sweep.Horizontal`. Rejected because consumers would still depend on an abstract runtime identity and the real pose name would remain secondary metadata.

### 6. Descriptive pose families describe motion, not gameplay actions

Migration of the current reusable pose library should converge gameplay-looking aggregate families toward model-local presentation/motion families where the actual choreography warrants it.

Examples:

```text
body
Attack.*      -> Commit.* / Lunge.* / other actual body motion
Hit.*         -> Recoil.*
Death.*       -> Fall.* / Collapse.*

blade
Attack.*      -> Slash.* / Sweep.* / Thrust.* / Cut.*

heavy
Attack.*      -> Chop.* / Smash.* / Swing.*

polearm
Attack.*      -> Thrust.* / Sweep.*

ranged
Attack.*      -> Release.* / Recoil.* where appropriate
Aim / Reload  -> remain valid presentation families

magical
Cast.*        -> Cast.* with descriptive take names
Drop.*        -> Drop.* with descriptive take names
```

This is not a requirement that every model expose every family. Profiles declare only presentation capabilities that make sense for that physical archetype. Static models omit `poseProfile`.

Existing take choreography is not automatically accepted under a new name: migration preserves a motion only when its visual quality is still acceptable, and changed pose authority refreshes the relevant generated/proof evidence.

Alternative considered: retain family `Attack` but rename only takes. Rejected as the long-term default because it preserves unnecessary gameplay-shaped grouping, although existing semantic-looking family names may remain temporarily where migration cannot be completed safely in one step.

### 7. Consumer orchestration resolves names once and plays handles on the hot path

Store and Hero.Voxel do not own gameplay action mapping. A consuming game owns a presentation profile such as:

```text
Attack intent
  body candidates   = Commit.Left, Commit.Forward
  weapon candidates = Sweep.Horizontal, Slash.DiagonalDown
```

Resolution occurs at actor creation, model binding, loadout change, or presentation-profile change. The consumer resolves the ordered names against each model's `VoxelAnimationAsset` and caches `VoxelActorResolvedClip` handles.

Runtime action:

```text
actor.RootTrack.Play(resolvedBodyClip)
weaponTrack.Play(resolvedWeaponClip)
```

No per-action `new[]`, `List<T>`, LINQ, closures, string parsing, or repeated name-to-clip resolution is required. Existing `Play(VoxelActorResolvedClip)` remains the preferred hot-path API. Family queries are setup/reviewer concerns, not frame/update concerns.

Body and attachments keep independent tracks and may run different named poses and normalized phases.

Alternative considered: add a global `PlayAttack` or Store-owned pose orchestrator. Rejected because gameplay intent and loadout semantics differ by consumer and would couple the reusable provider to one game's action vocabulary.

### 8. Canonical general-model root authority is explicit but does not forbid multipart models

For a normal standalone grounded general model, use one explicit assembly origin/root part (normally `Body`) and normalize its pivot from occupied source bounds:

```text
pivot.x = (minOccupiedX + maxOccupiedX + 1) / 2
pivot.y = (minOccupiedY + maxOccupiedY + 1) / 2
pivot.z = minOccupiedZ
```

Source Z maps to Unity Up, so this is horizontal center + vertical bottom in runtime semantics.

A legitimate multipart model may keep multiple parts, but must still have one explicit assembly origin/root authority. Consumers must not need corrective placement offsets to make the model stand or align normally.

Alternative considered: require every `model.*` asset to be one rigid `Body`. Rejected because future reusable structures such as turret assemblies, articulated doors, or generic multipart actors need valid composition/motion.

### 9. Focused status reuses canonical validation and never becomes a second health system

Add an asset-scoped Tool query (for example `asset-status <id>`) that evaluates:

- the named asset's manifest/reference/style/pose/source/generated/proof/seal/publication gates;
- compatibility pairs directly affected by its declared interfaces;
- optionally its contribution to an explicitly named target Collection.

It must call the same validation/evidence functions used by full scan/verify rather than reimplementing rules. It reports asset-scoped status only.

Run full verification at least after the pilot, after each thematic wave, before Collection cutover, and after cutover.

Alternative considered: optimize the existing full scan internally only. That remains desirable, but an explicit focused query gives campaign tooling a clear bounded contract without changing the meaning of full-store health.

### 10. Use an 8-model pilot before the remaining 303 models

Pilot models:

| Slice | ModelName | Presentation / interface purpose |
| --- | --- | --- |
| dungeon humanoid | `BoneSentinel01` | animated humanoid; standard hand sockets |
| dungeon creature | `CaveSpider01` | animated grounded creature |
| dungeon structure | `CryptArch01` | static structure |
| dungeon prop | `IronBrazier01` | static prop |
| city citizen | `TownDoctor01` | animated civilian; no automatic combat socket |
| city creature | `AlleyCat01` | animated ambient creature |
| city building | `BrickTownhouse01` | static building |
| city prop | `CopperStreetLamp01` | static prop |

The pilot proves style-v4 scopes, named-pose generation/bake, static handling, canonical roots, explicit interfaces, compatibility routing, preview/reviewer behavior, focused status, and full verification before bulk authoring.

The remaining 303 models are executed in eight thematic waves:

1. remaining 39 dungeon humanoids;
2. remaining 47 dungeon creatures;
3. remaining 31 dungeon structures;
4. remaining 35 dungeon props;
5. remaining 47 city citizens;
6. remaining 23 city creatures;
7. remaining 47 city buildings;
8. remaining 34 city props.

Each individual model remains one canonical asset-scoped creative job.

### 11. Compatibility participation is interface-driven and deliberately sparse

Baseline new compatibility:

- dungeon humanoids receive standard hand parent sockets only where the authored model physically supports carried equipment;
- city citizens do not receive combat/tool interfaces merely because they are humanoid;
- creatures, structures, buildings, and props expose interfaces only for an actual reusable physical composition need.

This bounds compatibility evidence growth and avoids claiming reusable relationships that the campaign does not need.

Alternative considered: give every humanoid standard hand sockets. Rejected because it would create hundreds of unnecessary compatibility pairs and encode unsupported capability into city-life content.

### 12. General-model density is N/A for this campaign

Current reference-density selection is an equipment capability even though manifest v4 can syntactically represent `density: reference-driven` on models. New `model.*` assets therefore omit reference-driven density and use the normal Hero.Voxel authoring/VPU rules. The pipeline records Density as not applicable when allowed.

Generalizing density is a separate future change because doing so here would broaden specs/tooling without being required to populate the catalog.

## Risks / Trade-offs

- **[Breaking named-pose migration touches Store and pinned Hero.Voxel]** -> migrate authoring, generated manifest, bake asset, preview, tests, and existing content in one controlled compatibility step; do not leave mixed family-inference paths as permanent authority.
- **[Existing visual evidence may become stale after pose renames/family changes]** -> distinguish pure metadata/schema migrations from changed effective animation, reuse artistic acceptance only when effective motion bytes/identity rules permit, otherwise recapture/review.
- **[311 creative assets can create repository and proof bloat]** -> use one asset job, focused status during authoring, full verification per wave, and monitor repository/proof growth before proceeding to the next wave.
- **[Compatibility evidence can grow quickly]** -> add interfaces only when physically intended; do not infer from humanoid/citizen classification.
- **[Style-v4 migration could stale the existing 25 assets]** -> prove exact legacy resolved references/traits and style-authority digest before accepting the schema migration.
- **[A campaign roster can drift from Collection counts]** -> Collection remains quantitative authority; after every asset/wave, re-derive target coverage and reconcile only the remaining unimplemented roster, never generated identities.
- **[Focused validation could diverge from full scan]** -> implement it as a projection over shared validation functions and require full verification for wave/final acceptance.
- **[Consumer zero-GC promise can regress through convenience APIs]** -> tests/benchmarks cover repeated resolved-clip play/advance paths; setup-time name resolution is kept outside gameplay hot paths.

## Migration Plan

1. Archive/sync `establish-dungeon-city-catalog-foundation`; verify no unrelated working-tree state is absorbed.
2. Implement the named-pose schema/provider migration and migrate existing Store pose authority; verify Tool + Hero.Voxel + Unity before adding population content.
3. Implement canonical general-model root validation, target-Collection planning, focused asset status, and style-v4 legacy-preserving migration.
4. Add/accept the four reusable model morphology style boards and general-model pose profiles.
5. Add `dungeon-city-foundation.v1` but leave `combat-foundation.v1` selected.
6. Execute the 8-model pilot and run full Tool + Unity graphical verification.
7. Execute the remaining 303 models through eight independent population-wave changes, one asset-scoped job at a time, with full Tool/Unity verification after each wave.
8. Complete cutover-dungeon-city-foundation-336 only after all eight waves are complete and the six target minima are satisfied.
9. Atomically select `dungeon-city-foundation.v1`, run final full Tool + Unity verification, and keep rollback to the previous Collection selection available until final verification passes.

Rollback before final cutover is simply to keep `combat-foundation.v1` selected. If post-cutover verification fails, restore the previous selection; published reusable assets remain valid independent content and are not deleted merely because selection rolls back.
