# Design

## Context

See `proposal.md` for motivation.

The live Store has 238 active assets: 213 current `model.*` assets plus 11 `avatar.*` and 14 `equipment.*` assets. Existing general-model purpose is already visible through pose profiles and traits: 48 humanoid civilians, 24 ambient creatures, 48 city structures, and 35 city props are city-oriented; 8 combat humanoids, 48 combat creatures, `CryptArch01`, and `IronBrazier01` are combat-oriented. The 25 legacy avatar/equipment assets are also combat-oriented but remain on separate manifest kinds and identity namespaces.

All 238 assets currently share `style.family: low-resolution-voxel.v1`. Style v4 already supports selector-scoped visual authority, while pose profiles are explicit reusable authority in `Store/pose-profiles.yaml`. Physical interfaces are manifest/source-owned and concrete compatibility is frame-based. Consumer export is flat and UnitRef-driven.

The repository is actively populating additional assets, so this migration must preserve unrelated campaign progress and pre-existing dirty content rather than treating structural movement as creative completion.

## Goals / Non-Goals

**Goals:**

- Converge every active asset onto one manifest/model authority with one deterministic purpose-first repository structure.
- Make reusable game-purpose domain and role first-class enough to select style/interface/pose presentation contracts without owning consumer gameplay mechanics.
- Preserve ModelName identity for the 213 current models and explicitly migrate the 25 legacy identity pairs with retired-history protection.
- Preserve current effective geometry, animation, physical frames, and accepted artistic evidence whenever the migration changes only schema/path/profile routing.
- Keep Collections free to reuse models across games while supporting purpose-aware coverage selectors.

**Non-Goals:**

- No project-specific folders such as `CoreRaid`, `PVZ`, or `CityBuilder`.
- No new City or Defense socket semantics are invented by this migration.
- No pose-family choreography redesign and no bulk pose-profile renaming.
- No geometry/style redesign solely to make a model look more domain-specific.
- No Hero Studio provider/runtime change.
- No Unity Player, APK, or AAB build.

## Decisions

### 1. All active assets converge on manifest v5 and `kind: model`

The cutover introduces one active manifest schema:

```yaml
version: 5
id: model.bone-archer-01
kind: model
unitRef: voxel-store/model/bone-archer-01
classification:
  domain: combat
  role: actor
  morphology: humanoid
  traits: [...]
poseProfile: model.humanoid-combat
interfaces:
  profile: combat.handheld-holder.v1   # optional
  sockets: [...]
  anchors: [...]
style:
  family: low-resolution-voxel.v1
  profile: combat.dungeon.v1
```

After cutover, active v3 avatar/equipment and v4 morphology-only manifests are rejected. Historical examples/retired identity records may still mention them.

**Why:** one schema eliminates permanent branching in discovery, Collection matching, style resolution, compatibility, and export.

**Alternative rejected:** keep `avatar` and `equipment` as valid kinds inside purpose folders. That preserves the exact legacy identities but keeps two overlapping model systems and leaves role encoded partly by kind and partly by classification.

### 2. One registry owns domain/role/path compatibility

Add `Store/model-purpose.yaml` as the authority for valid reusable domains and domain-local roles. It maps stable lowercase ids to canonical path segments and allowed morphologies; Tool never pluralizes or derives paths heuristically.

Initial registry shape is conceptually:

```text
combat
├─ actor       -> Humanoid | Creature
├─ equipment   -> Item
└─ environment -> Structure | Prop

city
├─ citizen     -> Humanoid
├─ ambient     -> Creature
├─ building    -> Structure
└─ object      -> Prop

defense        # valid future domain, no current assets assigned
shared         # valid future domain, no current assets assigned
```

Canonical filesystem organization is:

```text
Assets/Models/<DomainPath>/<RolePath>/<MorphologyPath>/<ModelName>/
```

The registry explicitly maps ids such as `combat/actor/humanoid` to path segments such as `Combat/Actors/Humanoids`; classification segments never enter ModelKey/id/UnitRef.

**Why:** this centralizes path and compatibility policy instead of scattering `if combat` and pluralization logic through Tool code.

**Alternative rejected:** free-form domain/role strings. That makes typos silently create new taxonomy and prevents deterministic path validation.

### 3. Current migration assignments are evidence-driven and explicit

For the 213 existing v4 models, purpose assignment follows current authoritative pose/trait evidence:

- `model.humanoid-civilian` -> city / citizen / humanoid (48).
- `model.creature-grounded-ambient` and `model.creature-flying-ambient` -> city / ambient / creature (24).
- structure with current `city` trait -> city / building / structure (48).
- prop with current `city` trait -> city / object / prop (35).
- `model.humanoid-combat` -> combat / actor / humanoid (8).
- grounded/flying/floating combat creature profiles -> combat / actor / creature (48).
- `CryptArch01` -> combat / environment / structure.
- `IronBrazier01` -> combat / environment / prop.

The 11 legacy avatars migrate through an explicit checked table to combat/actor plus audited physical morphology; no name heuristic is used. The 14 legacy equipment assets migrate to combat/equipment/item while retaining their existing physical `form`. Apply must prove the final totals still cover exactly all 238 active assets and must not assign existing content to defense/shared simply to populate those domains.

**Why:** current Store evidence already expresses purpose for general models; explicit migration tables are safer than parsing asset names.

### 4. Style family remains shared; style profile becomes purpose-specific

Keep `low-resolution-voxel.v1` as the common visual grammar. Extend style authority to a profile layer inside the existing Style system rather than creating a second style tree.

Initial active profiles are:

```text
combat.dungeon.v1
city.simulation.v1
```

Style profiles may reuse the same concrete reference images where current authority is genuinely shared, but their applicability/provenance is independent so they can diverge later. Current v4 morphology scopes migrate into profile-scoped selectors using domain/role/morphology. No empty defense/shared visual profile is created until real accepted visual authority exists.

If profile introduction changes only selector organization while a model resolves the same concrete style inputs, existing artistic acceptance remains reusable. A changed concrete input set follows normal stale-style evidence rules.

**Why:** this creates the desired game-purpose visual boundary now without fabricating new art or invalidating accepted work unnecessarily.

### 5. Interface profiles validate contracts; they do not create sockets

Add `Store/interface-profiles.yaml`. `interfaces.profile` is optional and validates reusable expected physical frames/capabilities; exact authored sockets/anchors remain compatibility authority.

Initial profiles cover only behavior that already exists:

- `combat.handheld-holder.v1`: canonical pure-hand combat holders using `Hand.*`, `Equip.Hand.*`, and exact grip references.
- `combat.rigid-holder.v1`: migrated former avatars whose existing rigid holder/socket contract is preserved without forcing pure-hand redesign.
- `combat.handheld-item.v1`: migrated/active handheld attachments using existing Hand capability, `Mount`, and current Grip targets required by the compatibility contract.

Combat actors/creatures without such interfaces omit the profile. City assets omit it because current Store authority does not define City carry/work/seat/building sockets. Defense profiles are not invented in this migration.

**Why:** the user-facing architecture gains purpose-specific interface contracts without turning classification into implicit attachment topology.

**Alternative rejected:** derive sockets from role. That would fabricate physical authority and break the existing exact-frame compatibility model.

### 6. Existing pose-profile ids stay stable

`poseProfile` remains explicit. This change updates legacy profile applicability from `kind: avatar/equipment` to unified model-compatible selectors as needed, but it does not rename profile ids such as `avatar.grounded`, `equipment.blade`, or `model.humanoid-combat`.

Where pose-profile applicability must become purpose-aware, domain/role/morphology may constrain the existing profile without changing choreography identity. Existing reusable-pose approvals are re-keyed only when schema/input fingerprints require it.

**Why:** profile naming cleanup is orthogonal and would create unnecessary evidence churn during a structural migration.

### 7. The 25 legacy identity migrations are explicit and alias-free

For each legacy asset:

```text
avatar.<key>      -> model.<key>
equipment.<key>   -> model.<key>
voxel-store/avatar/<key>     -> voxel-store/model/<key>
voxel-store/equipment/<key>  -> voxel-store/model/<key>
```

Every previous pair is appended to `Store/retired-assets.yaml`. Active aliases are not retained. Identity-bearing compatibility records, pose/reference review paths where keyed by asset id, Catalog/health/preview state, and consumer export are regenerated/re-keyed from current authority.

Before applying the migration, Tool must check for collisions between each new `model.<key>` / model UnitRef and all active plus retired identities. Any collision blocks migration rather than inventing a suffix.

### 8. Collection migration preserves coverage semantics

Collection selector support expands to `domain` and `role` in addition to existing morphology/form/traits fields.

`combat-foundation.v1` migrates from kind-based v1 requirements to purpose selectors: combat actor coverage plus combat/equipment form coverage. `dungeon-city-foundation.v1` removes the legacy avatar/equipment kind requirements and represents migrated equipment through combat/equipment selectors.

For aggregate population targets whose intended combat/city split is not independently authoritative, the migration preserves aggregate morphology coverage rather than guessing a new split. Minimums are adjusted only as required to keep the pre-migration matched population and deficit semantics equivalent after the 25 legacy assets enter `kind: model`.

A machine-readable pre/post coverage baseline proves no campaign requirement is accidentally satisfied or reopened solely because kind taxonomy changed.

**Why:** purpose-aware selectors become available immediately while population campaigns remain the authority for future target splits.

### 9. Cross-domain reuse happens through Collections, not conditional assets

A model has one authoring domain/role. Collections may select it from any consuming game if its published geometry and presentation contracts are acceptable unchanged.

If a new use needs different geometry, style profile, or physical interface profile, author a distinct ModelName/identity and optionally record shared conceptual provenance outside identity. Do not put `if game == ...` branches into one model manifest/source.

`shared` exists for intentionally general presentation authority, not as a dumping ground for models that have not been classified.

### 10. Consumer export remains flat

The Store path hierarchy and purpose/profile metadata do not propagate into ordinary consumer model-source layout. Export remains:

```text
<consumer-root>/
├─ <ModelName>.vox
├─ <ModelName>.animation.yaml   # optional
└─ <ModelName>.unitref
```

The 25 migrated assets export only their new model UnitRefs. Consumer adoption proof must include at least one migrated holder, one migrated handheld item, one city model, and one existing combat v4 model.

## Risks / Trade-offs

- [Legacy UnitRef migration breaks game references] -> retire every old pair explicitly, produce a deterministic old-to-new migration report, re-export representative content, and require consumer projects to adopt new UnitRefs rather than relying on hidden aliases.
- [Purpose taxonomy becomes project taxonomy] -> domain registry permits reusable presentation domains only; project names are invalid and Collections remain the game/content-set layer.
- [Style profiles are labels without visual meaning] -> each active profile must resolve concrete Style authority; do not create empty defense/shared profiles before accepted inputs exist.
- [Interface profiles accidentally infer topology] -> profiles validate authored frames only; compatibility continues to depend on exact sockets/anchors and concrete pair evidence.
- [Mass path migration invalidates thousands of evidence paths] -> capture pre-migration semantic/file baselines, move mechanically, preserve content hashes, and regenerate/re-key only deterministic path/id-bound evidence.
- [Legacy avatar visuals are forced into pure-hand redesign] -> use the separate rigid-holder interface profile and preserve existing physical frames; visual redesign is out of scope.
- [Collection deficits change because 25 assets enter model kind] -> compare pre/post requirement populations and deficits and adjust baseline selectors/minimums atomically rather than accepting incidental count changes.
- [Active population work overlaps moved directories] -> inventory pre-existing dirt and preserve it byte-for-byte; structural migration does not mark creative tasks complete.

## Migration Plan

1. Capture Git dirt, all 238 manifest/id/UnitRef/classification/profile projections, Collection coverage/deficits, effective generated hashes, Source/Reference/Proof hashes, compatibility summaries, and active population progress.
2. Add v5 manifest/schema tests, `Store/model-purpose.yaml`, domain/role selector support, style-profile support, interface-profile registry support, and migration validation before moving production assets.
3. Establish `combat.dungeon.v1` and `city.simulation.v1` by mapping current concrete Style authority into profile-scoped selectors; prove unchanged models resolve equivalent concrete style inputs where intended.
4. Add current interface profiles from existing holder/attachment contracts without changing authored frames.
5. Build and validate an explicit 238-asset migration table, including collision checks and exact old-to-new identities for all 25 legacy assets.
6. Atomically migrate manifests to v5, move all assets to domain/role/morphology paths, update pose-profile applicability, and append retired legacy identity pairs.
7. Update `combat-foundation.v1` and `dungeon-city-foundation.v1` selectors/minimums so pre/post coverage semantics remain intentional and active campaigns retain their existing task progress.
8. Regenerate/re-key path/id/profile-bound deterministic evidence, Catalog, health, preview-plan, compatibility, seals, and review provenance while retaining artistic PASS evidence only where effective content/style inputs remain unchanged.
9. Re-export and run pinned Hero Studio consumer proof for migrated holder + handheld item + city + combat models; verify new UnitRefs derive expected stable runtime ids and no Store hierarchy leaks.
10. Run full Tool tests, focused schema/profile/coverage/migration tests, Store verify/scan idempotence, strict OpenSpec, diff/submodule/APK hygiene, and the repository's automatic archive/commit/push/publish workflow.

Rollback before publication restores the prior directory/manifests and removes newly added retired-identity entries/profile metadata using the captured baseline. After publication, legacy UnitRefs remain retired permanently even if a later model structure is changed again.
