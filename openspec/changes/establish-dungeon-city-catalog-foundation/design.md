# Design

## Context

See `proposal.md` for motivation. The current store has 25 healthy published assets (11 avatars, 14 equipment) and one selected `combat-foundation.v1` Collection. Current identity, manifest, Collection, style, pose, compatibility, and preview contracts still branch on `avatar|equipment`; preview requires a pose profile/animation for every published unit; compatibility evaluates every healthy avatar against every healthy equipment asset; and generated health is already very large at 25 models. Pinned Hero.Voxel rendering already supports `VoxelRenderInstance` with an optional animation asset, so static assembly rendering does not require a provider-runtime redesign.

The foundation must preserve current published identities and accepted content while making future dungeon-combat and city-life models (citizens, creatures, props, buildings, environment, tools) first-class reusable content.

## Goals / Non-Goals

**Goals:**
- Introduce one taxonomy-neutral identity path for all new general models without migrating current published identities.
- Separate identity from physical/visual classification, pose capability, and attachment capability.
- Let static and pose-authored models share the same publication/catalog/preview lifecycle without fake animations.
- Reuse one deterministic selector model for Collection/style/profile applicability where appropriate.
- Keep concrete attachment correctness while avoiding compatibility work for unrelated non-attachable models.
- Keep maintenance asset-scoped even when Collection coverage describes hundreds of missing models.
- Make generated catalog/health practical for 300+ models without moving detailed proof into authority.

**Non-Goals:**
- Do not create the 300+/336 dungeon-city production models in this change.
- Do not rename/retire the existing 25 avatar/equipment identities.
- Do not make citizen, monster, building, weapon, shop, faction, dungeon role, or City Builder role identity namespaces/gameplay metadata.
- Do not introduce a production voxel runtime or duplicate Hero Studio rendering/attachment/animation ownership.
- Do not weaken current concrete avatar/equipment compatibility correctness.
- Do not force the current `low-resolution-voxel.v1` style file to migrate before new dungeon/city style references exist.

## Decisions

### 1. Add a versioned general-model manifest while retaining legacy v3 manifests

Current v3 avatar/equipment manifests remain valid. New general models use:

```text
Assets/Models/<ModelName>/asset.yaml
Assets/Models/<ModelName>/Source/<ModelName>.voxel.yaml
```

with canonical identity:

```text
id:      model.<ModelKey>
unitRef: voxel-store/model/<ModelKey>
kind:    model
```

The new manifest version adds gameplay-neutral classification and generic interfaces:

```yaml
version: 4
id: model.town-hall-01
kind: model
unitRef: voxel-store/model/town-hall-01
classification:
  morphology: structure
  form: building
  traits: [civic, static]
interfaces:
  sockets: []
  anchors: []
# omitted/null for static models
poseProfile: null
source:
  base: ./Source/TownHall01
  palette: ./Source/TownHall01.palette.yaml
style:
  family: low-resolution-voxel.v1
```

`morphology` is one coarse physical/visual class; `form` is an optional specific reusable physical form; `traits` is a sorted unique set of orthogonal gameplay-neutral descriptors. None are identity.

Interface metadata declares logical compatibility; exact socket/anchor transforms remain model-owned Hero.Voxel source. Manifest interface entries name capability and exact source-frame name, and validation requires that frame in compiled source.

Legacy adapters normalize current content into the same internal view: avatar `Equip.*` sockets become parent-socket interfaces; equipment attachment metadata plus `Mount` becomes a child-anchor interface; legacy kind/form remain usable selectors.

**Why:** this creates a general model surface without an identity migration or a second runtime model.

**Alternatives:** migrating all 25 assets to `model.*` was rejected because it adds identity risk without foundation value. Adding `Props`, `Structures`, `Creatures`, `Citizens`, etc. as top-level kinds was rejected because overlapping taxonomy would again make classification changes identity migrations.

### 2. Use one normalized selector engine for Collection/style/profile applicability

A shared selector contract supports only gameplay-neutral fields required here:

```yaml
selector:
  kind: model
  morphology: humanoid
  form: citizen
  traitsAll: [grounded]
```

Matching is conjunctive; omitted fields are unconstrained; trait matching is set-based/order-independent. Selectors never inspect game project, faction, economy, AI, combat role, or collection ownership.

The matcher is reused by Collection v2, style v4, and future general-model pose-profile applicability. Legacy Collection v1/style v3 normalize to equivalent selectors internally. Existing pose profiles keep current kind/form rules; new general-model profiles may use selector applicability when population work introduces them.

**Why:** one matcher prevents Collection/style/profile classification semantics from drifting.

### 3. Collection v2 uses selector + minimum count, but maintenance stays one asset job

```yaml
version: 2
id: dungeon-city-foundation.v1
requirements:
  - id: city.structure
    selector:
      morphology: structure
    minimum: 36
    required: true
```

Coverage records requirement id, selector, matched healthy ids/count, minimum, and deficit. A model may satisfy multiple requirements; Collection never owns/copies it.

Maintenance still repairs unhealthy authority first, then fills required coverage. For a quantitative deficit it selects one requirement and emits one bounded model-intent job. Tie-breaking uses Collection declaration order then stable requirement/model-intent keys. No 336-model transaction or manual campaign state is introduced.

The current `combat-foundation.v1` remains selected during this foundation. The exact dungeon-city 300+/336 matrix belongs to the later population change.

**Why:** Collection can describe a large destination while the proven one-asset pipeline remains the creative/failure-recovery unit.

### 4. Static is first-class and represented by absence of poseProfile

For v4 `model.*` manifests:

```text
poseProfile present -> pose-authored
poseProfile absent  -> static
```

Static models still pass manifest, reference, source, deterministic geometry generation, budget, applicable visual proof, seal, and publication. They do not require composed poses, generated animation YAML, variants, pose review, baked `VoxelAnimationAsset`, or pose controls.

Pose-authored general models retain exact profile/variant/review behavior; existing avatar/equipment still require current pose profiles. Preview-plan fields for pose profile, generated animation, required poses, and comparisons therefore become optional/empty. This matches Hero.Voxel's existing optional-animation render instance.

**Alternative:** synthetic Idle for static content was rejected because it fabricates presentation authority.

### 5. Generic physical interfaces adapt legacy avatar/equipment compatibility rather than replace it

Compatibility normalizes each model into:

```text
ParentSocket(capability, side?, frameName)
ChildAnchor(capability, side?, frameName)
```

A pair is eligible only when a child anchor and parent socket have compatible capability/side policy. Classification alone never creates a relationship.

Eligible pairs keep concrete verification: compile current models/poses, resolve exact frames, run attachment-reference checks and applicable motion samples, and persist pair evidence bound to authoritative/provider fingerprints. Models with no eligible interface relationship produce no pair work and no compatibility publication requirement.

Legacy avatar/equipment behavior is implemented through the generic adapter while preserving current socket-to-Mount correctness and evidence semantics.

**Why:** 300+ total models must not imply 300x300 compatibility, but attachable content still needs real pair proof.

**Alternative:** signature-only certification was rejected because it can hide model-specific frame/orientation defects.

### 6. Compatibility evidence is incrementally current; generated health stores summaries

Each pair evidence file gets a deterministic input fingerprint containing both model identities/source/interface authority, applicable pose authority, provider identity, and compatibility convention. Unchanged current evidence can be reused; adding unrelated models does not stale/rewrite existing pairs. Relevant authority changes stale only affected pairs.

`Catalog/health.generated.json` stops serializing full compatibility sample detail and instead projects compact summary counts, for example:

```text
model:
  applicablePairs
  passingPairs
  failingPairs
  stalePairs
  failedGate
store:
  compatibilityPairCount
  compatibilityFailureCount
```

Detailed pair evidence remains separately addressable. `catalog.generated.json` projects classification, interfaces, `presentation: static|pose-authored`, collection coverage, and compact compatibility state.

**Why:** generated health is already hundreds of thousands of lines at 25 models; duplicating every pair sample is not viable at 300+ models.

**Alternative:** removing concrete pair evidence was rejected. Compact projection plus incremental currentness scales without weakening correctness.

### 7. Style v4 adds selector scopes while current style v3 remains valid

The resolver accepts current v3 and selector-capable v4 styles. A v4 form uses common authority plus ordered selector scopes:

```yaml
version: 4
id: low-resolution-voxel.v1
commonReferences: [...]
scopes:
  - id: avatar
    selector: { kind: avatar }
    references: [...]
    targetReferences: [...]
    traits: [...]
  - id: structure
    selector: { morphology: structure }
    references: [...]
    targetReferences: [...]
    traits: [...]
```

Applicable authority is common plus every matching scope in declaration order with deterministic path deduplication. Provenance includes only resolved inputs applicable to that asset.

The existing `Styles/low-resolution-voxel.v1/style.yaml` stays v3 and unchanged in this foundation, avoiding needless visual-evidence churn. The population change may migrate it to v4 when it supplies accepted citizen/building/creature style references.

**Why:** schema readiness should not create empty visual authority or force re-review before new art exists.

### 8. Preview/reviewer becomes capability-oriented rather than Avatar/Equipment-only

Preview-plan units carry:

```text
id / unitRef / source
assembly path
optional animation path
presentation = static | pose-authored
poses[]
interfaces/composition candidates (when applicable)
legacy kind/classification for labels/filtering
```

Unity runtime catalog removes mandatory animation validation. Static entries use assembly-only `VoxelRenderInstance`; pose-authored entries use existing provider animation tracks. Existing avatar composed-equipment review remains available through explicit compatible interfaces rather than source-authority special cases.

Reviewer behavior:
- model navigation always exists;
- pose row/autoplay exists only for pose-authored subjects;
- Auto Next Model works for static subjects;
- context/composition controls appear only when current preview data supports them;
- Grid and Focus keep the same stage/camera/reference contract.

**Why:** preview should reflect real model capabilities rather than force buildings/props into combat-animation concepts.

### 9. Foundation is proven with fixtures, not production catalog filler

Tool tests create temporary fixtures for at least one legacy avatar/equipment pair, one static `model.*` structure, one pose-authored general model, one generic parent socket, one generic child anchor, one unrelated non-compatible model, Collection v2, and style v4.

Unity/editor tests prove assembly-only and pose-authored preview/reviewer paths using derived fixture data. No production asset created here counts toward the later 300+/336 target.

**Why:** every new lifecycle branch should be proven before high-volume content authoring begins.

## Risks / Trade-offs

- [Dual manifest/schema generations increase parser complexity] -> Use explicit version dispatch and normalize legacy/general inputs into one internal model record; add invalid-version/equivalence tests.
- [Classification vocabulary can sprawl] -> This change provides mechanics, not a huge ontology; the population proposal owns the initial controlled dungeon-city vocabulary.
- [Optional animation can expose hidden assumptions] -> Make optionality explicit in Tool/preview/runtime catalog types and test static models through bake/Grid/Focus/capture paths.
- [Generic interfaces could weaken legacy validation] -> Keep current rigid Body/socket/Mount validation and compatibility regression suite; generic eligibility changes only pair routing.
- [Selectors can become gameplay taxonomy] -> Limit schema to gameplay-neutral classification fields and reject unsupported discriminators.
- [Compact health format can break repository consumers/tests] -> Treat Catalog files as versioned derived projections and update all in-repo consumers/tests atomically while preserving CLI diagnostics.
- [Style v4 without references could create fake authority] -> Keep current v3 style unchanged and exercise v4 only with fixtures until population work supplies real visual references.
- [Compatibility count can still become large] -> Reuse current fingerprinted pair evidence and recompute only affected pairs; do not use unsafe signature-only proof.
- [Existing dirty workspace can be accidentally adopted] -> Preserve unrelated dirty Hero Studio submodule and preview-derived/untracked state.

## Migration Plan

1. Add versioned contracts/normalization for manifest v4 `model.*`, Collection v2 selectors/minimums, style v4 selector scopes, optional pose authority, and generic interfaces while keeping current v3/v1/v3 legacy inputs valid.
2. Add deterministic fixture tests for identity, selector matching, quantitative coverage, static publication, generic interface matching, and legacy equivalence before changing generated projections.
3. Generalize compatibility routing/evidence currentness and compact catalog/health projections; regenerate current Catalog files and verify all 25 existing production assets remain published with unchanged identities and concrete compatibility behavior.
4. Generalize preview-plan/bake/runtime catalog/reviewer handling for assembly-only static models and generic interface composition; prove static and pose-authored fixture paths in Editor tests and existing graphical flows without building an APK.
5. Update workflow/docs for the general-model boundary and keep the later dungeon-city population matrix explicitly outside this change.
6. Run full Tool tests, store verify, preview/editor tests, strict OpenSpec validation, and diff hygiene. Keep `combat-foundation.v1` selected until the later population change intentionally introduces/selects the dungeon-city Collection.

Rollback is compatibility-first: revert generalized schemas/code/projections together. Because no current production identity is migrated and the selected Collection/current style remain legacy-compatible, rollback requires no retirement or rename of the 25 existing models.
