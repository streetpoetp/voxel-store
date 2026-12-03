---
name: voxel-store-maintain
description: Select one deterministic voxel-store repair or coverage gap, join coverage with explicit creative ownership when needed, then delegate exactly one validated asset to voxel-store-pipeline until healthy, published, or blocked.
---

# Voxel Store Maintain

Use this skill only inside the `voxel-store` repository.

1. Read `AGENTS.md` and `WORKFLOW.md`.
2. Choose the planning mode without changing Store authority:
   - for an explicit approved population campaign, read its `campaign.yaml` target first and run `plan --collection <TargetCollection> --requirement <RequirementId>`; if the result is `null`, report that the campaign requirement is already satisfied, stop, and review remaining unchecked roster tasks instead of overproducing;
   - otherwise run ordinary deterministic scan/plan state. If there is no job, report healthy/no-op and stop.
3. If Tool returns an existing-asset `repair` job, claim only that asset and its earliest unresolved/current gate. Never select a second asset.
4. If Tool returns `coverage-gap`, treat it as **coverage provenance, not creative identity**:
   - preserve `TargetCollection`, `RequirementId`, the full `Selector`, `MatchedCount`, `Minimum`, and `Deficit`;
   - do not infer a ModelName, domain, role, traits, style profile, or interface profile from fields the selector does not declare;
   - obtain the ModelName only from an explicit user request or an approved active population campaign. For a campaign, use the already-scoped `campaign.yaml` requirement/defaults and the next unchecked ModelName in its OpenSpec `tasks.md`; `campaign.yaml` must not contain a roster;
   - if there is no explicit ModelName or approved campaign for this gap, report the gap and stop. Never invent a creative identity just to make maintenance continue;
   - run the non-mutating Tool `model-intent <ModelName> ... --collection <TargetCollection> --requirement <RequirementId>` using the explicit/campaign defaults. Continue only when `ReadyForProductTarget=true` and `TargetCoverageMatch=true`.
5. Once one asset identity has been established, keep that asset as the only creative/repair owner for this invocation and delegate it to `voxel-store-pipeline`:
   - a validated coverage-selected model enters at **Intent** with the exact resolved Model Intent;
   - an existing repair enters at the earliest matching pipeline stage without replaying already-current upstream authority.
   - missing/stale pose composition or provenance remains a **Source** repair; provisional/unreviewed comparative evidence remains **Runtime Presentation Proof**. Do not bypass either by editing generated provider-animation or proof files.
6. Let the pipeline dispatch the stage to its existing Tool/OpenSpec/Hero.Voxel/specialized-skill owner. Do not restate those detailed validity rules here.
7. After progress, re-derive deterministic scan/plan state for the same asset. If authoritative state reports an earlier unresolved gate, delegate that earlier stage; otherwise continue from the newly reported stage.
   - after an explicit campaign asset publishes, also re-run `plan --collection <TargetCollection> --requirement <RequirementId>` and verify the owned requirement's matched count increased and deficit decreased before advancing to another ModelName. If it is now satisfied, stop the campaign for roster review.
8. If the current gate remains blocked, report its owning authority/evidence and stop. Do not select a second asset.
9. Stop when the claimed asset is healthy/published or explicitly blocked.

Maintenance owns deterministic repair/gap selection and the explicit gap-to-creative-owner join; `voxel-store-pipeline` owns the shared one-asset stage navigation. Collection health never becomes a creative backlog, and neither skill replaces the underlying validation authorities.
