# Design

## Context

The repository currently treats voxel-store as a source-authoritative reusable asset library. The first version of this change improved ownership by introducing `Games/<GameId>/...` inside voxel-store, but that still leaves the factory owning game content and creates an unnecessary export step back to the consumer.

The approved architecture makes the actual game project the content authority. Voxel Store becomes an external deterministic factory over a fixed filesystem contract.

## Goals / Non-Goals

**Goals:**

- Make the game project own the complete production-content namespace under `Voxel/`.
- Keep all game-local reuse—poses, references, palettes, templates, conventions—inside that game project.
- Make voxel-store own only deterministic factory machinery.
- Make factory discovery explicit and deterministic from one selected game-project root.
- Build and validate final Hero.Voxel artifacts directly inside each model folder.
- Make the canonical source file path the single stable model-identity authority and derive runtime `VoxelModelId` deterministically from it.
- Remove Store-owned reusable classification, profiles, Collections, production content, and export.
- Preserve generic Hero.Voxel/runtime mechanisms and useful factory algorithms/tooling.
- Migrate existing Store content only after explicit destination/disposition decisions.

**Non-Goals:**

- Do not invent a universal gameplay schema for game projects.
- Do not standardize one humanoid topology, socket convention, pose inventory, or visual style across games.
- Do not make one game's local reusable content visible to another game implicitly.
- Do not scan arbitrary sibling projects or infer a game from repository names/classification.
- Do not redesign all legacy model visuals during migration.
- Do not build a Unity Player, APK, or AAB.

## Decisions

### 1. The game project owns the complete Voxel content tree

Canonical consumer-side structure is:

```text
<GameProject>/
  Voxel/
    Requirements/
      <ModelName>.yaml

    Models/
      <ModelName>/
        asset.yaml
        Source/
        Reference/
        Proof/
        <ModelName>.vox
        <ModelName>.animation.yaml   # when animated

    Poses/          # optional game-local reuse
    References/     # optional game-local reuse
    Palettes/       # optional game-local reuse
    Templates/      # optional game-local reuse
```

The optional reusable roots are not mandatory taxonomy. A game may organize or omit them as it needs. The key rule is ownership: if production content is specific to a game, it lives in that game project.

**Rejected:** `voxel-store/Games/<GameId>/...`. That still makes voxel-store the content owner.

### 2. Voxel Store owns machinery, not production content

Target voxel-store structure is machinery-oriented:

```text
voxel-store/
  Tool/
  Factory/
  Preview/
  Tests/
  Dependencies/
  toolchain/
  openspec/
  AGENTS.md
  WORKFLOW.md
```

Production models, game poses, game references, palettes, templates, rosters, and accepted game proof do not live here after cutover.

Factory-owned code may contain schemas, algorithms, validation rules, test fixtures, and implementation resources necessary to execute the factory. Test fixtures SHALL NOT become production authority for consumer models.

### 3. Factory selection is explicit

Canonical invocation concept:

```text
voxel build <GameProject>
voxel build <GameProject> <ModelName>
```

The selected project path is an explicit input. Factory discovery is then fixed beneath:

```text
<GameProject>/Voxel/
```

The factory does not search sibling repositories, infer a GameId, inspect classification to choose a project, or redirect output to a Store-owned location.

### 4. Requirements are the job queue

`Voxel/Requirements/<ModelName>.yaml` exists independently of whether a model has been built.

A requirement declares only what the game needs for production, including as applicable:

- ModelName;
- concrete visual target/input references;
- required parts/topology;
- required sockets/anchors/reference targets;
- required named poses/runtime metadata;
- density/technical constraints;
- explicit same-project composition peers when needed.

It does not route through Store-owned domain/role/morphology/style/interface/pose profiles.

Derived states are deterministic:

```text
requirement exists, model absent        -> missing
model/source exists, output absent      -> pending
authority/input fingerprint changed     -> stale
validation/proof fails                  -> blocked
current artifacts + proof satisfy input -> ready
```

These are derived states, not a second roster.

### 5. The model folder is the artifact boundary

There is no `Published/` or `Generated/` handoff directory in the target contract.

```text
Voxel/Models/BoneSentinel01/
  asset.yaml
  Source/
  Reference/
  Proof/
  BoneSentinel01.vox
  BoneSentinel01.animation.yaml
```

Editable/authoring authority stays in the game project. Machine-produced final artifacts live directly at the model root and are replaced deterministically when rebuilt.

A build for one model may mutate only that model's allowed output/evidence paths plus explicitly defined game-owned shared state when the command itself is a shared-content operation. Ordinary model build SHALL NOT rewrite unrelated models.

### 6. Canonical source path is model identity

The sole authored identity authority is the canonical model source file discovered by the Hero.Voxel-style folder import contract. The factory normalizes the extensionless source path relative to the selected game project's fixed `Voxel/` root and derives `VoxelModelId` deterministically from that normalized identity.

For example:

```text
Voxel/Models/BoneSentinel01/Source/BoneSentinel01.voxel.yaml
                            ↓
Models/BoneSentinel01/Source/BoneSentinel01
                            ↓ deterministic identity function
VoxelModelId
```

The target contract contains no separately authored `UnitRef`, `.unitref`, `ModelRef`, or numeric model id. Two same-named source files at different canonical paths are distinct models, matching existing `VoxelFolderImport` behavior. Moving or renaming the canonical source intentionally changes `VoxelModelId`; preserving identity therefore means preserving canonical source identity, not carrying an alias sidecar.

### 7. Reuse is game-local

A game may reuse:

- pose definitions;
- motion inputs;
- palettes;
- visual references;
- model/construction templates;
- socket naming conventions;
- generation presets;
- composition conventions.

Those resources live under that game's `Voxel/` tree (or another explicit path inside that same game project if the contract later allows it).

Voxel-store treats them as explicit inputs. It does not promote them into global profiles or automatically make them available to another game.

**Rejected:** moving old `Store/Poses/**`, `Styles/**`, or generic production templates into a new voxel-store `Factory/References` content library. That would recreate cross-game production authority.

### 8. Determinism is defined over an explicit input closure

For one model, effective output is a function of:

```text
game requirement
+ model source
+ explicitly referenced game-local reusable inputs
+ accepted Product Target/reference inputs
+ factory revision/config
+ pinned Hero.Voxel revision
```

Given the same effective inputs, the factory SHALL resolve the same model state and Hero.Voxel artifacts.

No hidden dependency may come from:

- current Store inventory;
- unrelated model count;
- sibling game projects;
- reusable Store profile selection;
- implicit latest reference/template lookup;
- repository-name inference.

Every production input that affects the model must be explicit or deterministically pinned.

### 9. Product Target and proof live with the game model

The target-first workflow remains:

```text
Requirement
  -> Product Target
  -> Source
  -> Hero.Voxel generation
  -> Proof
  -> ready artifact
```

Accepted target/reference material and proof are stored beneath the game project, normally the target model's `Reference/` and `Proof/`.

Proof is evidence generated/validated by factory machinery, but its storage belongs to the game project so the model is self-contained.

### 10. Animation and pose reuse are game-local

A model may author animation directly in its Source, or consume/adapt an explicit game-local pose/motion input.

Core Raid may maintain:

```text
core-raid/Voxel/Poses/Humanoid/...
```

while City Builder has unrelated:

```text
city-builder/Voxel/Poses/Citizen/...
```

No relationship is required between them.

The accepted effective animation for a model remains model-specific. Named poses required by the game are preserved exactly into the final artifact.

### 11. Compatibility is project-local and explicit

Hero.Voxel keeps generic sockets, anchors, exact mounting, owned-part references, and attachment lifecycle.

The factory validates a pair only when the selected game project's explicit requirements make the relationship relevant. Matching frame names across projects never create compatibility.

Pure-hand combat presentation is valid for a game that requests it; full limbs are equally valid for another game.

### 12. There is no consumer export stage

The consumer is already the content owner.

Old flow:

```text
game -> voxel-store content -> publish -> export -> game
```

Target flow:

```text
game requirement -> external factory -> game model folder
```

Therefore the existing export command becomes obsolete for target production. If temporary migration tooling copies legacy Store content into a destination game project, that is migration, not the steady-state production contract.

### 13. Readiness/publication is state, not location

Existing publication gates remain useful as validation semantics, but they no longer materialize a Store-owned published package.

A model is ready when its current requirement/input closure, source, generated artifacts, and proof agree. Changing an authoritative input makes the model stale until rebuilt/reproved.

### 14. Existing Store-owned assets require explicit destination/disposition

The current 238-model inventory SHALL be captured from live state during apply.

Each active legacy model receives one explicit disposition:

```text
migrate -> <GameProject>
duplicate -> <GameProject>...   # only when explicitly approved
retire
```

Classification such as `combat` or `city` is evidence about old organization only and SHALL NOT assign a destination automatically.

No Store-owned production model is deleted until its disposition is complete and any migration target is verified.

### 15. Active reusable population changes are frozen

Population/cutover changes based on Store Collections/profiles cannot continue as production instructions after this cutover.

During apply:

- capture exact task/file state;
- preserve already-authored work;
- map surviving requested models to explicit game-project requirements or retire them;
- do not mark unchecked old tasks complete merely because the architecture changed;
- keep the incremental authoring fast path only where independent of old Store content authority.

## Risks / Trade-offs

- **Cross-repository migration is larger than a Store-only move.** Mitigation: gate every legacy asset on an explicit destination and verify destination content before Store deletion.
- **Game projects may duplicate poses/references/templates.** This is intentional decoupling; local reuse is preferred over hidden cross-game coupling.
- **Game project structure can drift.** Mitigation: a small versioned structural contract and deterministic validation, without introducing semantic profiles.
- **Machine outputs live next to authored files.** Mitigation: define exact machine-owned filenames/paths and never rewrite Source/Reference except through explicit authoring operations.
- **Shared local inputs can stale many models in one game.** Mitigation: explicit dependency closure/provenance lets the factory stale only models that actually reference the changed input.
- **Source moves/renames change runtime identity.** This is intentional. Mitigation: migration produces an old source/UnitRef-to-new canonical-source/`VoxelModelId` report and requires explicit review; no hidden aliases or sidecars preserve old identity.
- **Legacy active waves become obsolete.** Mitigation: freeze and disposition them explicitly rather than silently translating old Collection intent.

## Migration Plan

1. Capture live Git/submodule dirt, current active OpenSpec work, and exact legacy model inventory/hashes/identity/profile dependencies.
2. Inspect actual consumer projects and existing voxel/runtime identity usage; produce explicit legacy-model destination/disposition table without classification inference.
3. Define and validate the game-project `Voxel/` contract and explicit project-root build invocation.
4. Teach Tool to scan one selected game project and derive requirement/model state without Store-owned production roots.
5. Teach authoring/generation/proof/readiness flows to read and write only the target game project's model/local-reuse paths.
6. Derive runtime `VoxelModelId` only from the normalized canonical source identity; remove `UnitRef`, `.unitref`, separately authored `ModelRef`/numeric ids, and factory-generated namespaces.
7. Move/adopt explicitly approved legacy content into destination game projects; preserve source/reference/proof bytes when authority remains equivalent.
8. Move any surviving reusable poses/references/palettes/templates needed by a game into that game project and rewrite explicit dependencies.
9. Remove Store-owned production content, reusable classification/profile registries, Collection production authority, and global game-content Catalog state after all surviving content has explicit destinations.
10. Remove steady-state consumer export and converge commands around in-place game-project build/verify.
11. Verify representative static, animated, and composed models in each adopted game through pinned Hero.Voxel/Unity consumption without copying from a Store package.
12. Run Tool tests, deterministic repeat-build/idempotence tests, strict OpenSpec validation, diff/submodule hygiene, and explicit APK/AAB absence checks.

Rollback before publication restores captured Store content and leaves destination game-project migrations isolated for review. No destructive Store deletion occurs before destination verification.
