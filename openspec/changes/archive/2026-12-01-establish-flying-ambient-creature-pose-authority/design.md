# Design

## Context

See `proposal.md` for motivation. `Store/pose-profiles.yaml` already declares `model.creature-flying-ambient` for general models with required families `Idle` and `Fly`, but `Store/Poses/` contains no reusable pose set for that profile. `PoseLibrary.ResolveCandidate()` intentionally fails when a required reusable pose is absent, and `populate-city-creature-wave` is existing-authority-only and ordered, so `Pigeon01` cannot be skipped or silently downgraded to grounded presentation.

The repository already has approved aerial choreography vocabulary in `avatar.winged`, and the parallel dungeon work established the same model-profile separation rule for flying combat creatures: avatar choreography may inform motion semantics, but model-creature authority must be independently authored and approved.

## Goals / Non-Goals

**Goals:**

- Establish complete reusable authority for the existing `model.creature-flying-ambient` profile.
- Keep the choreography geometry-neutral and suitable for rigid whole-creature adaptation across small city birds.
- Prove the authority on the real planned `Pigeon01` candidate through provisional composition, provider-backed comparison capture, explicit visual review, and family-scoped approvals.
- Prove the same candidate can then resolve ordinary production composition without provisional authority.

**Non-Goals:**

- No new pose profile or pose family.
- No Tool, Hero.Voxel, adaptation-contract, publication-gate, runtime-API, or Collection changes.
- No wing-bone/limb-specific choreography; the reusable pose set remains whole-model transform choreography.
- No final `Pigeon01` publication or city-wave checkbox completion in this prerequisite.
- No APK or Player build.

## Decisions

### 1. Add one independent ambient flying creature pose set

Add `Store/Poses/model.creature-flying-ambient.yaml` with id `model.creature-flying-ambient.base`, revision 1, empty form specialization, and exactly the existing required families `Idle` and `Fly`. Each family contains four descriptive, structurally distinct takes to satisfy the current reusable-pose quality contract.

`Idle` emphasizes calm city-bird hover/airborne attention rather than combat readiness. `Fly` emphasizes ordinary cruise, climb, arc/bank, and cautious/easy aerial locomotion rather than evasive or attack motion.

**Alternative considered:** reuse `avatar.winged` directly. Rejected because profile applicability and approvals are profile-specific, and general creature authority must not inherit avatar authority.

### 2. Use `Pigeon01` as the representative candidate, but stop at the authority boundary

The prerequisite authors only the minimum valid `Pigeon01` Product Target/reference, gameplay-neutral manifest, geometry-only source, profile selection, generated candidate, and capture evidence needed to review the reusable pose set. It does not claim the city-wave task complete.

After reusable approvals are established, re-compose `Pigeon01` in production mode to prove the Store authority is consumable. The city wave then resumes at task 9.4 and owns final proof, seal, publication, and checkbox completion.

**Alternative considered:** use a disposable synthetic bird fixture. Rejected because reusable artistic approval should be demonstrated on production-grade city-bird geometry.

### 3. Keep ambient choreography distinct from flying combat choreography

The new set may use existing aerial motion as semantic reference, but it must avoid combat intent. No `Commit`, `Recoil`, or `Collapse` families are added, and `Fly` takes avoid dive-strike/evasive semantics. This keeps the existing profile boundary meaningful.

### 4. Approval remains provider/current-input bound

Run candidate composition, generation, focused Unity pose-gallery capture, explicit visual review of every take and family comparisons, then the canonical approval command. Production composition is attempted only after those approvals exist.

## Risks / Trade-offs

- **[Whole-body motion may not express wing flapping]** -> keep this authority intentionally geometry-neutral; later morphology-specific visual systems can add wing articulation without changing the current named-pose contract.
- **[Ambient takes become visually redundant]** -> use four materially different motion paths per family and inspect comparison captures before approval.
- **[Representative work is mistaken for city-wave completion]** -> prerequisite stops before final proof/seal/publication; task 9.4 remains unchecked until the city wave resumes.
- **[Approval becomes stale after pose/provider changes]** -> rely on existing hash/provider/adaptation validation so stale authority blocks production.

## Migration Plan

1. Author the reusable `Idle` and `Fly` pose set.
2. Bring `Pigeon01` only to a valid provisional candidate boundary.
3. Capture and visually review all eight takes, then establish Store approvals through the canonical command.
4. Re-compose `Pigeon01` in production mode and verify focused status/preview planning can resolve the approved authority.
5. Strictly validate this prerequisite change.
6. Resume `populate-city-creature-wave` at task 9.4 for final `Pigeon01` proof/seal/publication.

Rollback removes the new reusable pose set/reviews/approvals and prerequisite-only `Pigeon01` candidate artifacts. The city wave correctly returns to blocked state until equivalent approved authority exists.
