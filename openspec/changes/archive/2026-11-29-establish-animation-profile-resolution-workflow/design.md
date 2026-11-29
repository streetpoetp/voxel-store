# Design

## Context

See proposal.md for motivation. The current Store owns animation families/profiles in `Store/animation-profiles.yaml`; each asset manifest already stores one `animationProfile`. `AnimationProfilePolicy.Resolve()` validates only an already-selected profile and fails on missing/unknown/incompatible values. Template development already supports an explicit candidate asset, provisional composition, graphical review, and approval.

Several avatar profiles intentionally share the same semantic family set while differing in choreography archetype (for example grounded, heavy, agile, and caster). Therefore a deterministic Tool cannot infer the correct semantic profile from kind/form/family inventory alone. The workflow needs deterministic candidate enumeration and mutation validation while leaving the semantic choice to the agent/human operating from Intent.

## Goals / Non-Goals

**Goals:**
- Make missing reusable animation authority a bounded continuation of the same asset job rather than a manual blocker.
- Prefer existing profiles and profile-form extension before new profile creation.
- Make the reuse/extend/create/new-family decision explicit, inspectable, and validated by Tool.
- Reuse the current template candidate/review/approval pipeline after profile creation or form extension.
- Keep model YAML geometry-only and Hero Studio unchanged.

**Non-Goals:**
- Infer motion archetype from free-form text with heuristics or an embedded model.
- Automatically approve a profile/template because Tool created or scaffolded it.
- Add runtime profile lookup or runtime animation taxonomy.
- Automatically invent new global family semantics.
- Redesign the broader reference, density, compatibility, seal, or publication gates in this change.

## Decisions

### 1. Tool enumerates candidates; coordinator makes the semantic decision

Add a Tool-owned profile-resolution query for an asset intent. Its input is explicit authoring intent: kind, optional equipment form, required semantic families, optional semantic families, and optionally a proposed profile id for a create decision.

Tool returns existing candidates grouped by structural applicability:

- `reuse`: kind matches, equipment form is already covered, and requested semantic families are permitted by the profile.
- `extend-form`: equipment kind/families fit but the requested form is not yet covered.
- `create-profile`: available as an explicit decision when the coordinator judges that no listed profile represents the intended choreography archetype.
- `new-family-required`: explicit unresolved outcome when requested semantic capabilities are not in the current global family vocabulary.

Each candidate includes profile id, kind, forms, required/optional families, and brief. The result also includes reasons candidates were excluded structurally.

The coordinator (agent/human) chooses among structurally valid candidates using the model Intent and profile briefs. Tool validates and echoes the recorded decision; it does not claim semantic certainty it cannot derive.

**Why:** grounded/heavy/agile/caster can share identical family sets, so an automatic family-set matcher would make false semantic choices.

**Alternatives considered:**
- Auto-select by family set: rejected because multiple profiles can legitimately match.
- Add a new trait taxonomy solely to automate matching: rejected for now because it creates another reusable ontology without evidence it is needed.
- Let agents edit policy directly with no Tool support: rejected because it makes proliferation and form-extension mistakes hard to detect.

### 2. Resolution is authoring-time state, not runtime/model-source state

Do not add animation intent or resolution fields to Hero.Voxel source. The authoritative production asset manifest continues to store the selected `animationProfile`; Store policy continues to own profiles/families/templates.

For new assets before a manifest is complete, the resolution command accepts intent directly through a small JSON/stdin or CLI request contract. For existing assets, it may prefill kind/form/current profile from the manifest while still requiring explicit semantic-family intent for a taxonomy-changing decision.

A resolution result is output as structured JSON suitable for agent workflow/status reporting. If persisted evidence is useful for an in-progress asset, keep it under asset-owned authoring/evidence space rather than adding runtime metadata; the selected profile in `asset.yaml` remains the production authority.

**Why:** profile resolution is an authoring decision and should not leak into the runtime contract.

### 3. Add bounded Store-policy mutation operations

Provide Tool operations for the two safe reusable-authority mutations:

- extend an existing equipment profile with one new physical form;
- create a new profile with validated id, kind, forms, required/optional existing families, and non-empty brief.

Both operations are fail-closed and validate the entire resulting `animation-profiles.yaml` before atomic write. They reject duplicate forms within a profile, invalid ids/kinds/families, and incompatible avatar/equipment form rules.

New global animation-family creation is deliberately not an automatic mutation in this workflow. A resolution result can report `new-family-required`, but adding a family remains explicit design work because it changes the global semantic vocabulary and loop policy.

**Why:** form/profile creation is bounded by existing schema, while family creation changes the meaning of the store-wide animation API.

**Alternatives considered:**
- Direct YAML edits only: rejected because workflow convenience and validation are the goal.
- One operation that also creates global families: rejected because it makes taxonomy expansion too easy and unsafe.

### 4. Profile creation immediately routes into existing template development

Creating/extending profile policy does not make an asset Source-ready.

After `extend-form`:
1. inspect current profile templates for that form;
2. author form-specific template coverage only where shared templates are not applicable;
3. use the current asset as the exact representative candidate;
4. run provisional composition, candidate capture, visual review, and template approval;
5. record production composition and resume normal Source/generation/proof.

After `create-profile`:
1. author template sets covering every required family with base + V1/V2/V3;
2. use the same current asset as representative candidate;
3. complete the existing graphical approval path;
4. set/retain the manifest profile and resume normal pipeline.

No second lifecycle or approval mechanism is introduced.

### 5. Existing profile reuse never mutates Store policy

When the selected profile already covers the asset kind/form and the intended semantic family set, profile resolution returns `reuse`. The workflow only writes the asset's profile selection if needed and proceeds to template resolution.

A visual/model difference by itself is not grounds for profile creation. If only a particular form needs different choreography, prefer form-scoped template coverage under the existing profile over a new profile unless the choreography archetype itself differs.

### 6. Maintenance keeps one-asset ownership while shared authority changes

A maintenance-selected job remains the only active asset job. If that asset needs profile creation or form extension, the Store policy/template edits are considered dependencies of that same job. Maintenance must not skip to another coverage gap while reusable authority or candidate review for the selected asset is incomplete.

The maintenance/job output should surface the profile-resolution state when it is the current blocker rather than reducing it to an opaque `source` failure.

### 7. Correct ownership wording and workflow guidance

Update durable and agent-facing guidance so:

- Store policy owns animation families/profiles/templates.
- asset manifest selects the profile.
- model `*.voxel.yaml` owns geometry/VPU/pivots/sockets only.
- Tool composes effective animation in memory.
- create-model resolves animation authority at Intent.
- Source consumes the already-resolved profile and approved template authority.

## Risks / Trade-offs

- **Semantic decision still requires agent/human judgment** -> Tool exposes full candidate profiles and exclusion reasons, and the workflow requires an explicit decision rather than pretending structural matching proves semantics.
- **Profile proliferation remains possible through poor judgment** -> reuse and extend-form are presented first; create-profile requires explicit id/brief/family declaration and is never selected automatically.
- **Extending a form could incorrectly imply shared template applicability** -> form extension only changes profile eligibility; production still requires current form-scoped template approval where applicable.
- **New profile temporarily makes the asset unhealthy while templates are missing** -> this is intentional fail-closed behavior; candidate mode is the bounded development lane until approval.
- **Store policy mutation affects other assets** -> validate the full policy and current template library after mutation; existing assets must remain resolvable, and downstream evidence invalidation follows current policy hash rules.
- **A requested capability truly needs a new family** -> stop at explicit `new-family-required`; do not weaken existing family semantics or auto-create global vocabulary.

## Migration Plan

1. Add profile-resolution contracts/query and tests against the current profile catalog without changing existing policy.
2. Add validated atomic extend-form/create-profile mutations and regression tests that existing profiles/assets remain valid.
3. Route create-model and maintenance skills through profile resolution at Intent.
4. Route extend/create outcomes into the current candidate-template approval workflow; reuse existing approval/provenance formats.
5. Correct stale ownership wording in durable specs/docs and add workflow examples for reuse, form extension, profile creation, and explicit new-family block.
6. Run Tool regressions and representative workflow simulations for one existing-profile asset, one new equipment form, and one new profile. Existing 25 published assets must remain healthy when no policy change targets them.

Rollback is straightforward before publishing new profile authority: revert the policy/template edits and the in-progress asset selection. Once other assets intentionally adopt a newly approved profile, rollback must first migrate those assets to valid remaining profiles or preserve the new reusable authority.
