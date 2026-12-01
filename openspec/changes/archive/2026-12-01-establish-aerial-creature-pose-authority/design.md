# Design

## Context

See `proposal.md` for motivation. `Store/pose-profiles.yaml` already declares both `model.creature-flying-combat` (`Idle`, `Fly`, `Commit`, `Recoil`, `Collapse`) and `model.creature-floating-combat` (`Idle`, `Glide`, `Commit`, `Recoil`, `Fade`). The reusable pose library currently has no pose-set YAML or approval records for either profile, so `PoseLibrary.Resolve()` correctly blocks production with missing reusable pose authority.

The repository already contains approved `avatar.winged` and `avatar.floating` choreography with the same family vocabulary, but profile kind/applicability is authoritative: avatar approval does not authorize general creature models. Existing publication rules require at least four descriptive, visually distinct takes per family and representative provider-backed visual approval.

## Goals / Non-Goals

**Goals:**

- Establish complete reusable pose-set coverage for both existing aerial creature combat profiles.
- Keep every take geometry-neutral and suitable for rigid whole-creature adaptation across varied aerial morphologies.
- Prove each profile on a physically credible representative creature through provisional composition, provider-backed comparative capture, explicit visual review, and Store approval.
- Leave the resulting authority reusable by later dungeon/city creature population without changing profile/family semantics.

**Non-Goals:**

- No new pose profiles or pose families.
- No changes to Tool, Hero.Voxel, adaptation contracts, minimum-take rules, publication gates, or runtime APIs.
- No copying avatar approvals into model-creature authority.
- No new sockets, attachment semantics, gameplay actions, or Collection selection.
- No APK or Player build.

## Decisions

### 1. Author two independent creature pose sets under existing profiles

Add one Store-owned reusable pose set for `model.creature-flying-combat` and one for `model.creature-floating-combat`. Each required family contains at least four descriptive takes with visibly different action paths or phase sequences, matching current `PoseLibrary` and publication rules.

`avatar.winged` and `avatar.floating` may be used as choreography references because they already demonstrate the intended family meanings, but the new creature sets are independently authored and receive their own ids, revisions, hashes, captures, reviews, and approvals. This prevents avatar-specific applicability from leaking into general model authority.

**Alternative considered:** reuse avatar pose-set files directly for model profiles. Rejected because profile kind/applicability and approval provenance are intentionally separate authority, and creature morphology may require different amplitudes/trajectories.

### 2. Use real production creatures as representative candidates

Use `CaveBat01` as the representative candidate for `model.creature-flying-combat` and `SpectralSerpent01` as the representative candidate for `model.creature-floating-combat`. Both are real planned dungeon creatures with physical presentation that directly exercises the profile they approve.

The prerequisite change authors only the minimum valid asset authority needed to reach provisional pose capture: Product Target/reference, geometry-only source, manifest/profile selection, and generated candidate presentation. Reusable approvals are established with `compose-poses --candidate --write`, provider-backed pose-gallery capture, explicit visual-review JSON, and `approve-poses`. After approval, production composition is rerun without provisional mode to prove that the same representatives can consume the new authority.

The prerequisite change does not claim the corresponding population-wave task complete merely because a representative candidate exists. When the dungeon creature wave resumes, it owns final proof/seal/publication and marks its task complete only after focused status and named-pose preview pass under the wave contract.

**Alternative considered:** create disposable synthetic test fixtures. Rejected because reusable artistic approval should demonstrate believable aerial motion on production-grade creature geometry, not a fixture that hides morphology problems.

### 3. Keep flying and floating choreography semantically distinct

Flying-combat choreography preserves active lift/bank/flight energy:

- `Idle`: sustained hover variations with lift/bank/readiness differences.
- `Fly`: cruising, banking, climbing/diving or evasive aerial locomotion loops.
- `Commit`: committed aerial attack paths such as dive, swoop, ram, or banked pass.
- `Recoil`: impact reactions that remain aerial before recovering.
- `Collapse`: finite loss-of-lift paths terminating in grounded-rest.

Floating-combat choreography preserves spectral hover/drift behavior:

- `Idle`: calm hover, orbit, pulse, or offset drift loops.
- `Glide`: continuous spectral translation with distinct steady, rising, zig-zag, or cautious paths.
- `Commit`: surge, lateral sweep, vertical strike, or phase-like committed motion.
- `Recoil`: spectral displacement/compression/twist reactions that recover to hover.
- `Fade`: finite spectral terminal motions using supported `terminalIntent: spectral`, including descend, ascend, spiral, or stutter/contraction patterns.

Take names remain descriptive model-local runtime addresses; family membership remains explicit and Tool does not infer semantics from the dotted name.

### 4. Approvals are family-scoped and provider/current-input bound

For each profile, capture every required take through the pinned Hero.Voxel/Unity presentation path and review all per-take and pairwise distinctions. `approve-poses` writes the existing durable family-scoped approval records bound to pose-set revision/content, provider revision/workflow identity, adaptation contract, representative asset, capture report, and review hash.

Production composition is attempted only after those approvals exist. This is the acceptance proof that the new data satisfies existing authority rather than bypassing it.

**Alternative considered:** manually author approval JSON from hashes. Rejected because approval must come from the existing Tool command after actual rendered comparative review.

### 5. Keep this change independent from the blocked population tracker

`populate-dungeon-creature-wave` remains at 1/48 while this prerequisite is being implemented. Its design still means "existing authority only"; after this change establishes that authority, the wave can resume at task 5.2 without changing its proposal/design.

This also lets later flying/floating creatures reuse the same approved authority without repeatedly stopping the population wave.

## Risks / Trade-offs

- **[Creature pose curves look acceptable on the representative but poor on another morphology]** -> keep translations normalized through the existing adaptation contract, avoid anatomy-specific limb assumptions, and require each later model's existing per-asset pose review before publication.
- **[New takes are numerically different but visually redundant]** -> review full family comparison captures and require explicit per-take plus pairwise PASS evidence before `approve-poses`.
- **[Avatar choreography is copied too literally]** -> treat avatar sets as semantic references only; author independent creature trajectories and names where creature silhouette/flight behavior benefits.
- **[Representative candidate work is mistaken for population completion]** -> do not mark dungeon-wave tasks from this prerequisite change; the wave later re-derives focused status and owns proof/seal/publication completion.
- **[Approval becomes stale after pose/provider/adaptation edits]** -> rely on current fingerprint/approval validation; stale authority blocks production and must be recaptured/reviewed.

## Migration Plan

1. Author `model.creature-flying-combat` reusable pose-set data with four distinct takes for each required family.
2. Bring `CaveBat01` only to the provisional candidate stage, capture all family comparisons, visually review them, and establish Store approvals via `approve-poses`.
3. Re-compose `CaveBat01` in production mode and verify all required named poses resolve from approved authority.
4. Author `model.creature-floating-combat` reusable pose-set data with four distinct takes for each required family.
5. Bring `SpectralSerpent01` only to the provisional candidate stage, capture/review all families, establish approvals, then prove production composition.
6. Run focused Tool validation plus relevant Unity capture/preview checks for both representatives and strict OpenSpec validation.
7. Leave final proof/seal/publication of the representative models to their dungeon creature wave tasks, then resume that wave at `CaveBat01`.

Rollback deletes the new reusable pose sets/reviews/approvals and any prerequisite-only representative candidate artifacts. Any model that already consumed the authority will correctly become unpublished/blocked until equivalent approved reusable authority is restored.
