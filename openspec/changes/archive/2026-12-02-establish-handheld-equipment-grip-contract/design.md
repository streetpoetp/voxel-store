# Design

## Context

See proposal.md - Why.

The store currently contains 14 equipment assets and all 14 declare attachment capability `Hand`. Their physical contract is stable: the manifest points to `Mount`, compatibility matches Hand capability/side, and the provider attaches equipment through the holder's `Equip.Hand.*` socket.

Presentation is less complete. BoneSentinel's hand slots already declare owned-part references to exact target `Grip.Primary`, but only Sword02 and the current uncommitted Axe03 pilot expose that target. The preview/reviewer already iterates every resolved owned-part reference and Composite already supports multiple referenced root-owned parts targeting one attachment. Therefore the missing behavior is primarily store authoring/publication policy, not runtime architecture.

## Goals / Non-Goals

**Goals:**

- Make every published `Hand` equipment asset usable as an explicit primary-hand presentation target.
- Keep physical attachment (`Mount`) independent from visual hand contact (`Grip.Primary`).
- Support optional two-hand presentation through `Grip.Secondary` using the existing multi-reference Composite path.
- Preserve candidate authoring/review workflows while enforcing the stricter contract at publication.
- Migrate the complete current 14-asset Hand equipment pool without changing stable ids or gameplay-facing semantics.

**Non-Goals:**

- Split `UpperLimb.Left` / `UpperLimb.Right` into shoulder, arm, forearm, or hand runtime parts.
- Add skeletal IK, elbow solving, joint constraints, or a separate hand model.
- Add a new equipment classification such as one-handed/two-handed.
- Infer grip targets from model/form names.
- Change Hero Studio Composite APIs, reviewer attachment APIs, or consumer APIs.
- Add per-reference/per-hand influence channels in this change.

## Decisions

### 1. Treat Mount and Grip.Primary as distinct authored frames

Every `Hand` equipment asset keeps:

```text
Mount
  = physical attachment authority

Grip.Primary
  = exact primary hand presentation target
```

The frames MAY initially share the same transform when the current Mount is already the correct holding point, as with the Axe03 pilot and Sword02. They remain separate names because future art can move the grip without changing attachment topology.

**Alternative considered:** use `Mount` directly as the hand target. Rejected because it collapses attachment and presentation semantics and prevents independent grip tuning.

**Alternative considered:** runtime fallback `Grip.Primary -> Mount`. Rejected because it silently hides incomplete asset authoring and recreates the current catalog inconsistency.

### 2. Enforce the primary grip at Store publication, not in the provider compiler

The low-level VoxelSpec/provider compiler continues to accept arbitrary authored sockets. The Store Tool evaluates compiled sockets together with manifest attachment metadata and applies the new rule:

```text
manifest attachment.capability == Hand
              |
              v
compiled sockets must contain:
  Mount
  Grip.Primary
```

A missing primary grip makes the asset non-publishable/current, but candidate compilation and focused preview remain available so an author can inspect and repair the asset.

This validation belongs beside existing Store equipment publication checks rather than inside Hero Studio.

**Alternative considered:** reject missing grip in the VoxelSpec compiler. Rejected because the compiler does not own Store-specific Hand-equipment policy and would make incomplete candidate assets harder to author/review.

### 3. Use holder-side references to define primary and optional secondary hands

For a humanoid with the established rigid upper-limb structure, each Hand parent socket can declare two presentation intents:

```text
Equip.Hand.Right.0
  UpperLimb.Right / Hand.Right.Anchor -> Grip.Primary
  UpperLimb.Left  / Hand.Left.Anchor  -> Grip.Secondary

Equip.Hand.Left.0
  UpperLimb.Left  / Hand.Left.Anchor  -> Grip.Primary
  UpperLimb.Right / Hand.Right.Anchor -> Grip.Secondary
```

The attachment itself remains physically parented once through the selected Body-owned `Equip.Hand.* -> Mount` relation.

Existing exact-target filtering already gives the desired behavior:

- child has only `Grip.Primary` -> only the slot-owning upper limb follows;
- child has both grips -> both upper limbs follow the same attachment;
- no second attachment identity is created.

No runtime branching by equipment form is needed.

### 4. Grip.Secondary is authored only from concrete visual evidence

`Grip.Secondary` is optional. Apply must inspect each asset's current geometry/reference/density evidence and author the secondary target only when a genuine second-hand contact point is present.

Rifle02 is the required two-hand pilot because its current authoritative density input explicitly identifies an `angled-grip` feature. That gives the migration one evidence-backed secondary-hand example without inferring two-handed behavior from its model name.

Other long/pole/bow/crossbow equipment is reviewed individually. Form or classification alone never creates `Grip.Secondary`.

### 5. Adopt the existing Axe03 working-tree sample as the primary-grip pilot

The current uncommitted Axe03 source already adds:

```text
Mount        [2, 10, 6]
Grip.Primary [2, 10, 6]
```

Apply should rebaseline this diff and treat it as task-owned pilot input, not recreate or discard it. Its focused real-content regression test is also retained and completed once the project is available for batch Unity execution.

Sword02 remains the existing control asset because it already publishes `Mount + Grip.Primary`.

### 6. Keep one attachment-level referenceInfluence for all grip references

Composite presentation currently derives reference influence from the attached equipment animation track. If one attachment has both Primary and Secondary references, both upper limbs therefore share that attachment-level influence.

That is accepted for this change and covers synchronized hold/release/return choreography.

Independent behavior such as:

```text
primary hand stays attached
secondary hand releases
```

requires per-reference weighting and is deferred to a separate Hero Studio design only when an actual authored pose needs it.

### 7. Migrate all current Hand equipment explicitly

The current migration set is:

```text
Axe03
Bow02
Crossbow02
Dagger02
Halberd01
Hammer02
Kukri01
Mace02
Rifle02
Scythe01
Spear02
Staff02
Sword02
WarPick01
```

For each asset:

1. inspect existing source/reference/density evidence;
2. retain or author exact `Grip.Primary`;
3. record whether `Grip.Secondary` is visually justified;
4. author Secondary only when justified;
5. regenerate only the affected deterministic evidence.

Do not bulk-copy Mount coordinates without the per-model inspection. Sword02 is already structurally compliant; Axe03 is the current primary pilot.

### 8. Reuse existing preview/runtime architecture

The preview plan already projects exact resolved part-reference targets. The runtime reviewer already loops over all projected references and calls Composite for each. No reviewer control, scene facade, attachment API, or provider modification is planned.

The implementation should add/adjust tests at the Store boundary and real-content integration level rather than duplicate reference logic in reviewer code.

### 9. Visual acceptance remains authoritative for authored grip placement

Adding sockets changes source identity and invalidates deterministic downstream evidence even when geometry and animation trajectories are unchanged.

During migration:

- preserve existing artistic judgments when effective geometry/choreography is unchanged where current evidence policy permits;
- regenerate source/pose/proof provenance required by current hashes;
- use focused graphical capture/review when the current sealing workflow requires current capture evidence;
- visually inspect primary/secondary hand contact for the Axe03 and Rifle02 pilots;
- do not claim a grip correct solely because its frame exists.

## Risks / Trade-offs

- **A mechanically copied Mount may not be the visible hand contact point** -> inspect each asset and use current reference/density/geometry evidence before authoring the grip.
- **Enabling the publication rule before migration makes most current equipment unhealthy** -> migrate/pilot assets first, then enable the final publication gate and run the complete store scan.
- **A secondary grip can pull the opposite rigid upper limb into an implausible shoulder seam** -> require real-content Rifle02 two-hand visual proof and adjust the authored grip, not runtime corrective offsets.
- **Two grip references share one influence channel** -> accept synchronized release behavior now; defer independent per-hand weighting.
- **Source-only socket additions stale pose/proof evidence** -> refresh only affected evidence and batch capture/seal work where possible.
- **Existing Axe03/generated working-tree edits can be confused with unrelated residue** -> rebaseline before apply and explicitly classify Axe03 sample files as task-owned while preserving the pre-existing Hero Studio submodule, SDF, and runtime preview-catalog residue.

## Migration Plan

1. Rebaseline the existing working tree and adopt the Axe03 `Grip.Primary` sample plus its focused test as the first task-owned pilot.
2. Complete Axe03 candidate/proof/seal/runtime verification and confirm the left/right primary-limb reference works in the real reviewer/Composite path.
3. Author Rifle02 `Grip.Primary` and evidence-backed `Grip.Secondary`; add real-content proof that one physical attachment can drive both upper limbs through Primary/Secondary targets.
4. Update BoneSentinel hand-slot reference declarations to local-primary plus opposite-secondary intent and verify one-handed equipment still resolves only the primary reference.
5. Add the Store publication validation that every `Hand` equipment compilation contains exact `Grip.Primary`; keep candidate preview available for incomplete assets.
6. Inspect and migrate the remaining current Hand equipment one by one, authoring Primary everywhere and Secondary only where concrete evidence supports it.
7. Regenerate only affected pose/proof/compatibility/catalog closure, using batch graphical capture/sealing where current evidence hashes require it.
8. Run full Tool/OpenSpec/Unity/store health verification and review the final diff for unrelated/generated noise; do not build APK/AAB.
9. Sync/archive/publish the completed change before using the new grip contract as the basis for later humanoid population work.

Rollback restores the previous equipment source sockets, holder reference declarations, and Store publication rule, then regenerates affected derived evidence. No Hero Studio or consumer rollback is required.
