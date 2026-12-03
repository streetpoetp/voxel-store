# Design

## Context

The current Tool already projects complete `CoverageGap` provenance and default `plan --collection dungeon-city-foundation.v1` correctly returns `model.humanoid` first. Explicit population campaigns, however, already declare their own target requirement in `campaign.yaml`: humanoid -> `model.humanoid`, structure -> `model.structure`, prop -> `model.prop`. The missing piece is a read-only way to ask Tool for one of those later requirements without changing Collection order or autonomous maintenance priority.

## Goals / Non-Goals

**Goals:**

- Make independent population waves deterministically query their own coverage requirement.
- Keep one Collection coverage authority and one creative roster authority.
- Stop overproduction when another branch/process satisfies a requirement before the campaign consumes its full roster.
- Preserve current campaign roster order and completed checkbox state.

**Non-Goals:**

- No new campaign scheduler, backlog, reservation system, or parallel execution coordinator.
- No reordering Collection requirements.
- No changes to Model Intent, asset authoring, Collection minima, or target 336 accounting.

## Decisions

### 1. Requirement scope is a read-only filter on Collection coverage

CLI:

```text
plan --collection <collection-id> [--requirement <requirement-id>]
```

`--requirement` is valid only with `--collection`. Tool scans the named Collection exactly as today, then projects the named requirement's current `CoverageGap`. It does not mutate generated state, select a ModelName, or change Collection priority.

If the requirement is satisfied, output is JSON `null`. If the requirement id is unknown, Tool exits non-zero with an explicit error.

### 2. Default autonomous plan remains unchanged

`plan` and `plan --collection <id>` continue using the existing `snapshot.NextJob`, including repair priority and first outstanding gap order. Requirement scope is only an explicit caller request and therefore does not affect autonomous maintenance behavior.

### 3. StoreEngine exposes one requirement-scoped planner helper

Add a helper that receives the already-evaluated snapshot plus Collection/requirement identity, finds the named `CoverageGap`, and returns the same `MaintenanceJob` shape used by ordinary coverage planning. Centralize coverage-gap-to-job construction so default and scoped planning cannot drift in selector/count semantics.

### 4. Campaign workflow checks coverage before and after one asset

For an explicit campaign:

```text
campaign.yaml target
      |
      v
plan --collection C --requirement R
      |
      +-- null -> stop/review remaining roster
      |
      v
next unchecked tasks.md ModelName
      |
      v
model-intent ... --collection C --requirement R
      |
      v
author/publish exactly one asset
      |
      v
plan --collection C --requirement R
      |
      v
verify matched +1 / deficit -1 when the published asset contributes
```

A campaign never skips its current asset because another unrelated Collection requirement has higher default priority.

### 5. Active population plans are corrected in place

- Humanoid roster has 39 actual ModelNames (`4.1` through `4.39`); `4.40` is verification. Change proposal/design/final verification wording from 40 to 39 and remove obsolete bootstrap/worktree claims.
- Humanoid/structure/prop task headers and designs explicitly require exact-requirement pre-check and post-publication re-check.
- If exact requirement becomes satisfied early, stop and review unchecked roster tasks rather than automatically authoring them.
- Workflow follow-up text points to automatic apply finalization instead of manual archive instructions.
- Cutover keeps current 336 unique / overlapping rigid-holder semantics; only its terminal workflow wording changes.

## Risks / Trade-offs

- [Requirement-scoped plan bypasses repairs] -> it is intentionally a coverage query for an explicit campaign, not autonomous job selection; default `plan` remains the repair/priority authority.
- [Two branches concurrently consume the same deficit] -> post-publication re-plan detects changed coverage; this change does not add reservation/locking.
- [Unchecked roster remains after deficit reaches zero] -> stop and review rather than silently overproduce or rewrite the creative roster.

## Migration Plan

1. Capture active campaign checkbox vectors/roster order and current default target plan.
2. Add requirement-scoped planning helper/CLI and focused tests.
3. Update maintenance skill and active population/cutover artifacts in place.
4. Verify humanoid 39-model correction without changing `7/40` task progress.
5. Run full Tool tests, default/scoped target plans, strict OpenSpec, progress/roster drift checks, provider/APK hygiene.
6. Use automatic archive/commit/fetch-reconcile/push/publish finalization.
