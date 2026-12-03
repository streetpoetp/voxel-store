# Design

## Context

See `proposal.md` for motivation.

The v5 Store already has the correct model authority: all active assets are `kind: model`, purpose is `domain -> role -> morphology`, style is family/profile based, interface profile is optional, and pose profile is explicit. The remaining mismatch is workflow execution.

Current Tool data types already contain `Domain`, `Role`, and `Morphology` in pose intent/profile requests, but the CLI does not populate those fields for new-intent pose resolution or pose-profile creation. Current maintenance `plan` also collapses a `CoverageGap` into `MaintenanceJob(Target = requirement.Id)` and loses selector/count provenance. For `dungeon-city-foundation.v1`, that means the deterministic Tool reports only `model.humanoid` deficit 32 even though a valid new v5 model must resolve combat-vs-city purpose before Product Target.

The active population campaigns already own explicit creative rosters in OpenSpec tasks. `populate-dungeon-humanoid-wave` currently selects `BoneKnight01` next; structure and prop waves likewise contain fixed rosters. Therefore the missing architecture is not another backlog. It is a deterministic bridge between derived coverage, campaign-owned ModelName, and the existing v5 Intent contract.

## Goals / Non-Goals

**Goals:**

- Make one executable Model Intent contract the pre-Product-Target boundary for direct creation and maintenance.
- Preserve Collection coverage as derived truth and OpenSpec campaign tasks as creative-roster truth.
- Make the maintenance handoff explainable and deterministic: target Collection + requirement selector + campaign ModelName + resolved Model Intent.
- Remove active workflow dependence on retired avatar/equipment kind routing while preserving stable legacy pose-profile ids as opaque identifiers.
- Update the three active population waves and final cutover plan without changing completed task progress or roster order.

**Non-Goals:**

- No new model taxonomy, style redesign, socket redesign, pose-family redesign, or asset identity migration.
- No Tool dependency on the OpenSpec parser or OpenSpec internal APIs.
- No generated creative backlog or second roster database.
- No project-name domain routing.
- No Hero Studio provider/runtime change.
- No APK/AAB/Player build.

## Decisions

### 1. Model Intent becomes a first-class Tool contract

Add a Store-owned request/result contract above the existing pose resolver.

Conceptually:

```text
ModelIntentRequest
  ModelName
  Domain
  Role
  Morphology
  Traits[]
  Form?
  StyleFamily
  StyleProfile
  InterfaceProfile?
  Presentation = static | pose
  PoseProfile?
  RequiredPoseFamilies[]
  OptionalPoseFamilies[]
  ProposedPoseProfile?
  TargetCollection?
  TargetRequirement?

ModelIntentResolution
  ModelName / ModelKey
  CanonicalId / UnitRef / CanonicalPath
  Domain / Role / Morphology / Form
  Traits[]
  StyleFamily / StyleProfile
  InterfaceProfile?
  Presentation
  PoseResolution
  TargetCoverageMatch?
  MissingIntent[]
  Conflicts[]
  ReadyForProductTarget
```

Resolution validates `Store/model-purpose.yaml`, style profile applicability, interface profile applicability, canonical identity/path, and pose intent. Pose resolution remains delegated to the existing pose-profile resolver; Model Intent does not duplicate pose taxonomy logic.

A static model explicitly resolves `Presentation=static` and does not fabricate pose families/profile. A pose-authored model either supplies an applicable existing pose profile or enough family/choreography intent for the existing resolver to return reuse/extend/create/new-family state.

**Why:** the current pose intent already has most v5 purpose fields, but it is only one subdecision. Product Target needs the complete presentation contract, not a pose-only object.

**Alternative rejected:** make `pose-profile-resolution` itself the entire Intent API. That cannot express static intent, style profile, interface profile, canonical path, or Collection contribution cleanly.

### 2. Add one `model-intent` CLI entrypoint and fix lower-level CLI parity

Add a non-mutating command shaped approximately as:

```text
model-intent <ModelName>
  --domain <domain>
  --role <role>
  --morphology <morphology>
  [--form <form>]
  --style-family <family>
  --style-profile <profile>
  [--interface-profile <profile>]
  --presentation <static|pose>
  [--pose-profile <profile>]
  [--required <families>]
  [--optional <families>]
  [--proposed <profile>]
  [--collection <collection-id> --requirement <requirement-id>]
```

It emits `ModelIntentResolution` and exits non-zero when the intent is incomplete, contradictory, or does not satisfy the named target requirement.

The existing lower-level commands remain useful for repair/profile policy work, but their active CLI must become v5-correct:

- `pose-profile-resolution` new-intent mode parses `--domain`, `--role`, and `--morphology`, fixes active kind to `model`, and no longer documents avatar/equipment kind routing.
- `pose-profile-create` parses domain, role, morphologies, forms, families, and fixes active kind to `model`.
- Existing `--asset <id>` resolution remains for current published assets.

**Why:** one command gives create/maintain skills an executable Intent gate while preserving specialized pose tools underneath.

### 3. Maintenance planning preserves the full CoverageGap

Expand maintenance job projection so coverage work retains:

```text
TargetCollection
RequirementId
Selector
MatchedCount
Minimum
Deficit
```

Repair jobs may leave these fields null.

A positive Collection deficit with no creative identity is reported as `kind: coverage-gap` rather than pretending it is already `kind: design` for an asset. `Target` may remain human-readable, but it is no longer the only machine-facing representation of the requirement.

For example the current target plan becomes conceptually:

```text
Priority: required-coverage
Kind: coverage-gap
Collection: dungeon-city-foundation.v1
Requirement: model.humanoid
Selector: { kind:model, morphology:humanoid }
Matched: 67
Minimum: 99
Deficit: 32
```

It does not invent `combat/actor` or a ModelName.

**Why:** generic morphology coverage is intentionally reusable across combat and city; deriving omitted purpose fields would violate v5 authority.

### 4. OpenSpec tasks remain the creative roster; `campaign.yaml` carries only campaign defaults

Each active population change gains a small visible `campaign.yaml` beside its standard OpenSpec artifacts. It does **not** enumerate ModelNames. `tasks.md` remains the only creative roster and ordering authority.

Conceptual shape:

```yaml
version: 1
target:
  collection: dungeon-city-foundation.v1
  requirement: model.humanoid
intent:
  domain: combat
  role: actor
  morphology: humanoid
  traits: [general-model-style]
  style:
    family: low-resolution-voxel.v1
    profile: combat.dungeon.v1
  presentation: pose
  poseProfile: model.humanoid-combat
```

Current campaign defaults become:

```text
populate-dungeon-humanoid-wave
  combat / actor / humanoid
  traits: general-model-style
  combat.dungeon.v1
  pose, model.humanoid-combat

populate-dungeon-structure-wave
  combat / environment / structure
  combat.dungeon.v1
  static

populate-dungeon-prop-wave
  combat / environment / prop
  combat.dungeon.v1
  static
```

No default interface profile is assigned to the humanoid wave because hand/socket applicability is model-specific and must remain explicit per asset. Campaign traits contain only reusable style-routing/classification traits such as `general-model-style`; asset-specific traits such as armor, species, faction, or silhouette details remain per-model intent and are never copied into campaign defaults.

If a future heterogeneous campaign needs an exception, the task itself must state the exceptional intent and the coordinator passes it explicitly; the campaign file must not grow into a shadow roster.

**Why:** machine-readable defaults remove agent guessing while preserving exactly one creative ModelName list.

**Alternative rejected:** add all 32 missing humanoid identities to generated health or a new Store backlog. That duplicates OpenSpec creative ownership and makes derived state authoritative.

### 5. The coordinator joins coverage + roster + Model Intent without Tool parsing OpenSpec

The maintenance skill performs this sequence:

```text
Tool plan --collection <target>
        |
        v
CoverageGap + full selector
        |
        +-- if no campaign/user ModelName -> report gap, stop
        |
        v
Read approved campaign.yaml + next unchecked tasks.md ModelName
        |
        v
Tool model-intent ... --collection ... --requirement ...
        |
        +-- selector mismatch/incomplete -> stop before Product Target
        |
        v
Canonical asset pipeline
```

The Tool knows Collections and Store policy, so it can validate the resolved intent against the named requirement. It does not need to understand OpenSpec task syntax. The agent skill knows OpenSpec and passes explicit inputs to Tool.

For repair jobs, no campaign join is needed: the existing asset id and failed gate remain sufficient.

### 6. Requirement-match validation uses projected publication classification

When `model-intent` receives a Collection/requirement pair, it builds the classification that the new model would publish and evaluates it with the same selector semantics used by Store coverage. This must reuse the Collection selector matcher rather than creating a second matching implementation.

The validation answers only:

> Would this resolved model contribute to this declared requirement if published healthy?

It does not reserve a slot, decrement generated deficit, or mutate Collection/Catalog state.

### 7. Active campaign plans are migrated in place without changing progress

`populate-dungeon-humanoid-wave` keeps its existing 40-name roster and completed checkboxes. Its proposal/design are updated to state reusable combat/actor/humanoid purpose instead of saying role metadata must not exist. Each remaining task inherits campaign defaults; task 4.8 remains `BoneKnight01`.

`populate-dungeon-structure-wave` and `populate-dungeon-prop-wave` gain the corresponding combat/environment static campaign defaults and current v5 language.

`cutover-dungeon-city-foundation-336` is updated to current unified coverage:

```text
unique target assets = 336
model humanoid       = 99
model creature       = 72
model structure      = 80
model prop           = 71
combat equipment     = 14
combat rigid-holder  = 11   # overlaps the humanoid population
```

The cutover must not sum overlapping requirement minima to infer unique asset count. It verifies 336 unique healthy published models plus each requirement's zero deficit.

Completed task progress in all active campaigns is preserved except wording needed to align current semantics.

### 8. Skills and docs use Model Intent vocabulary consistently

Update these surfaces together:

- `.agents/skills/voxel-store-pipeline/SKILL.md`
- `.agents/skills/voxel-store-create-model/SKILL.md`
- `.agents/skills/voxel-store-maintain/SKILL.md`
- `.agents/skills/voxel-store-product-target/SKILL.md`
- `WORKFLOW.md`
- `AGENTS.md` where workflow examples are affected

Required changes:

- Intent lists domain, role, morphology, style profile, optional interface profile, static/pose decision, and pose profile/families.
- Intent also carries deterministic reusable classification traits used by active style selectors; campaign defaults may supply only shared routing traits, while asset-specific traits remain explicit per model.
- Create/maintain examples use current pose families (`Commit`, `Recoil`, `Collapse`, etc.), not retired `Attack/Hit/Death` aliases.
- Product Target resolves style by family/profile + purpose/physical selectors, not asset kind.
- Maintenance distinguishes `coverage-gap` from an asset job and documents the campaign join.
- Active CLI examples use v5 model intent flags and never advertise `--kind <avatar|equipment|model>`.

### 9. Transitional durable maintenance requirements are retired, not perpetuated

The delta specs remove completed/retired active workflow contracts for:

- legacy v2 kind-selected reference flow,
- equipment-kind density routing,
- the completed 25-asset avatar/equipment animation migration.

Current density behavior remains as a model reference-package contract. Stable pose-profile ids such as `avatar.grounded` and `equipment.blade` remain valid ids; their names do not reintroduce legacy asset kinds.

### 10. Tests prove deterministic equivalence between direct and campaign entrypoints

Add focused tests for:

- complete/incomplete/conflicting Model Intent;
- static vs pose Model Intent;
- style/interface/profile applicability;
- `pose-profile-resolution` and `pose-profile-create` v5 CLI parity;
- maintenance `coverage-gap` projection retaining selector/count provenance;
- generic humanoid deficit not inventing domain/role/ModelName;
- campaign `BoneKnight01` defaults resolving combat/actor/humanoid and matching `model.humanoid` requirement;
- mismatched campaign intent failing before Product Target;
- direct and campaign entrypoints resolving equivalent Model Intent/profile outcomes;
- active campaign progress unchanged after planning migration;
- cutover unique-count and overlapping-requirement semantics.

## Risks / Trade-offs

- [A new `campaign.yaml` becomes a second backlog] -> it contains only target requirement + shared intent defaults; ModelNames/order remain exclusively in `tasks.md`.
- [Tool becomes coupled to OpenSpec] -> Tool accepts explicit intent/Collection inputs only; the agent skill reads OpenSpec campaign artifacts.
- [Generic Collection deficits become less "automatic"] -> this is intentional: coverage can be deterministic without inventing creative identity. A campaign or direct user request is required to choose the model.
- [Old CLI scripts depend on `--kind`] -> active v5 examples move to model-only flags; tests identify any maintained callers before removing/ignoring retired kind routing.
- [Campaign wording edits accidentally alter progress] -> capture task checkbox hashes/counts first and assert completed/total state is unchanged after migration.
- [Cutover count is miscomputed because rigid-holder coverage overlaps humanoids] -> verify unique model count independently from per-requirement matched counts/minima.

## Migration Plan

1. Capture current Tool/CLI behavior, active change task progress/hashes, target coverage, and skill/doc stale-term baseline.
2. Add Model Intent request/resolution and focused tests using existing purpose/style/interface/pose policy owners.
3. Add `model-intent` CLI and v5 field parity to pose-profile resolution/create commands.
4. Extend maintenance job coverage projection with Collection/requirement selector/count provenance and change unowned deficits from `design` to `coverage-gap`.
5. Add campaign requirement-match validation using the existing Collection selector matcher.
6. Add `campaign.yaml` defaults to the three active population waves and update their proposal/design/tasks language without changing roster order or checkbox progress.
7. Update final cutover to unified v5 requirement counts and unique-336 semantics.
8. Update stale legacy-kind wording in other active workflow changes such as `establish-incremental-model-authoring-fast-path` without changing completed task progress.
9. Update four agent skills plus `WORKFLOW.md`/`AGENTS.md`; remove maintained retired kind/form workflow examples.
10. Run full Tool tests, focused workflow/CLI/campaign tests, current Collection plans, strict OpenSpec validation, stale-term searches, and no-APK/provider hygiene.
11. Use the repository's automatic archive/commit/fetch-reconcile/push/publish workflow.

Rollback before publication restores the previous Tool/skills/docs/active-change wording and removes campaign metadata files. No asset or identity migration is part of this change, so rollback does not require content restoration.
