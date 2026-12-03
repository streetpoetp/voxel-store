# Proposal

## Why

The v5 model architecture now requires one coherent purpose intent (`domain -> role -> morphology`) plus style/interface/pose presentation profiles before Product Target, but the current CLI, maintenance planner, agent skills, and several active population/cutover plans still use the retired kind/form or morphology-only workflow. This creates a real P0 gap: a Collection can report `model.humanoid` deficit 32, but neither the Tool job nor the current CLI carries enough purpose intent to deterministically author the next valid v5 model.

## What Changes

- Make the existing pipeline Intent stage the single authoritative **Model Intent** boundary for both direct creation and maintenance-selected work. It resolves domain, role, morphology, reusable classification traits, optional physical form, style family/profile, optional interface profile, static/pose decision, required pose families, and pose-profile resolution before Product Target.
- Extend Tool CLI/request contracts so new-intent pose resolution and pose-profile creation can actually carry the v5 purpose fields already required by the data model; remove active workflow examples that still advertise `avatar|equipment|model` kind routing.
- Make maintenance campaign-aware: generated Collection deficits remain derived coverage truth, while an active population campaign owns the exact creative roster and next ModelName. Maintenance SHALL verify that the campaign-selected model's resolved Model Intent contributes to the outstanding requirement before entering the shared pipeline.
- Preserve generic Collection requirements when they intentionally measure aggregate coverage, but prevent morphology-only deficits from inventing domain/role/model identity on their own.
- Carry the selected Collection requirement selector and campaign/job provenance into deterministic maintenance job state so the agent can explain why the chosen asset contributes to the deficit.
- Remove retired avatar/equipment-kind semantics from active style/maintenance workflow requirements and examples while preserving legacy pose-profile ids such as `avatar.grounded` and `equipment.blade` as opaque stable profile identities.
- Update `voxel-store-pipeline`, `voxel-store-create-model`, `voxel-store-maintain`, and `voxel-store-product-target` skills plus `WORKFLOW.md`/`AGENTS.md` to the same v5 Intent contract.
- Revise the active dungeon humanoid/structure/prop population plans and final cutover plan so they declare reusable v5 purpose intent and current unified-model coverage instead of legacy avatar/equipment or morphology-only assumptions.
- Revise any other in-flight workflow plan that still describes active preview/compatibility behavior in legacy avatar/equipment terms, without changing its completed task progress or implementation scope.
- Keep one canonical asset lifecycle, one Collection coverage authority, and one creative roster authority; do not introduce a parallel routing database or hidden backlog.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `asset-authoring-pipeline`: Make Model Intent a complete executable v5 contract shared by direct creation and maintenance, and require CLI/workflow state to expose the resolved purpose/profile decision before Product Target.
- `store-maintenance`: Join derived Collection deficits with explicit population-campaign rosters, preserve selector provenance in maintenance jobs, and prohibit generic deficits from inventing creative model identity or missing purpose fields.
- `reference-style-authority`: Remove active legacy avatar/equipment kind-scope workflow semantics and require style lookup/guidance to resolve through v5 style profile plus purpose/physical selectors.

## Impact

- Tool CLI/request parsing for pose-profile resolution/profile creation and deterministic maintenance job projection.
- Maintenance planner/job contracts and tests; generated health remains derived and does not become creative backlog authority.
- Repo-local agent skills and human workflow docs.
- Active OpenSpec population/cutover changes are revised in place to current v5 semantics without changing their completed task progress or creative rosters.
- No model identity migration, no asset geometry/style redesign, no Hero Studio provider/runtime change, and no APK/AAB/Player build.
- The existing automatic apply -> archive -> scoped commit -> fetch/reconcile -> push/publish finalization remains unchanged.
