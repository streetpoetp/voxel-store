# Tasks

## 1. Make Model Intent executable

- [x] 1.1 Capture a machine-readable pre-change baseline of current Tool CLI help/behavior, `dungeon-city-foundation.v1` target plan, active OpenSpec task checkbox counts/hashes, active campaign roster order, and maintained stale workflow terms; verify the baseline includes all four other active changes and can detect task-progress drift.
- [x] 1.2 Add Store-owned Model Intent request/resolution contracts that validate canonical identity/path, model-purpose registry, reusable classification traits, style profile, optional interface profile, static-vs-pose intent, and delegated pose-profile resolution; verify focused tests cover complete combat/static/pose intents, missing domain/role/morphology, style/interface conflicts, style-selector trait requirements, static intent with no fabricated pose authority, and equivalent direct/maintenance inputs producing equivalent resolutions.
- [x] 1.3 Add non-mutating `model-intent` CLI support with optional Collection/requirement validation and current v5 flags; verify CLI tests return ready state for a valid combat actor, non-zero incomplete/conflict state for missing purpose fields, and no repository mutation.
- [x] 1.4 Fix `pose-profile-resolution` new-intent and `pose-profile-create` CLI parsing/help to pass v5 domain/role/morphology fields and use active `kind: model` semantics; verify command tests cover reuse, create-profile, missing-purpose rejection, and profile creation requests with domain/role/morphology rather than retired avatar/equipment kind routing.

## 2. Make maintenance coverage and campaign selection deterministic

- [x] 2.1 Extend maintenance coverage jobs to preserve target Collection, requirement id, full selector, matched count, minimum, and deficit; change unowned positive deficits from fake asset `design` jobs to `coverage-gap`, and verify `plan --collection dungeon-city-foundation.v1` still reports humanoid deficit 32 while exposing the complete `model.humanoid` selector and no invented ModelName/domain/role.
- [x] 2.2 Reuse the canonical Collection selector matcher to validate projected Model Intent against an explicitly named Collection requirement; verify a combat/actor/humanoid candidate matches the aggregate humanoid requirement, a structure/prop mismatch fails closed, and validation does not mutate Catalog/coverage.
- [x] 2.3 Add campaign-default metadata support for `campaign.yaml` containing target Collection/requirement plus shared Model Intent defaults including reusable style-routing traits but no roster; verify schema/loader checks reject missing target, invalid purpose/profile/trait defaults, any embedded model-name roster, and project-name domain values.
- [x] 2.4 Update `voxel-store-maintain` and `voxel-store-pipeline` skills to join Tool coverage-gap -> campaign defaults -> next unchecked OpenSpec task ModelName -> `model-intent` validation -> canonical pipeline, and verify their maintained examples stop rather than inventing identity when a gap has no campaign/user-selected ModelName.

## 3. Migrate active plans and human/agent guidance to v5 workflow

- [x] 3.1 Add `campaign.yaml` to `populate-dungeon-humanoid-wave` with combat/actor/humanoid + reusable `general-model-style` trait + `combat.dungeon.v1` + pose/`model.humanoid-combat` defaults, and revise its proposal/design/tasks wording to distinguish reusable purpose/style-routing metadata from forbidden project/gameplay mechanics; verify roster order is unchanged, task 4.8 remains `BoneKnight01`, and completed/total checkbox counts exactly match the baseline.
- [x] 3.2 Add purpose defaults to `populate-dungeon-structure-wave` and `populate-dungeon-prop-wave` as combat/environment structure|prop + `combat.dungeon.v1` + static, update their workflow wording, and verify roster names/order and task progress are unchanged while no interface/animation authority is fabricated.
- [x] 3.3 Revise `cutover-dungeon-city-foundation-336` to current unified coverage semantics: 336 unique healthy models, humanoid 99, creature 72, structure 80, prop 71, combat equipment 14, combat rigid-holder 11 overlapping humanoids; verify the cutover plan checks unique-count separately from requirement minima and contains no active avatar/equipment-kind accounting.
- [x] 3.4 Replace stale `legacy avatar/equipment` wording in `establish-incremental-model-authoring-fast-path` with unified holder/attachment model terminology without changing its implementation scope or completed checkbox state; verify its task progress/hash-normalized checkbox state matches the baseline.
- [x] 3.5 Update `voxel-store-create-model` and `voxel-store-product-target` skills plus `WORKFLOW.md`/`AGENTS.md` to the complete Model Intent vocabulary, current pose-family examples, style family/profile + purpose selector lookup, and v5 CLI commands; verify maintained workflow text no longer advertises `--kind <avatar|equipment|model>`, active kind-selected style routing, or `Attack/Hit/Death` as current pose families.

## 4. Integration and publication readiness

- [x] 4.1 Run the complete `VoxelStore.Tool.Tests` suite plus focused Model Intent, v5 pose CLI, maintenance provenance, coverage-gap, selector-match, and campaign metadata tests; verify all Tool-owned tests pass and Store `verify` remains healthy with 238 published models and `NextJob=null` for the selected Collection.
- [x] 4.2 Simulate the real next dungeon humanoid workflow end to end without authoring content: target-plan reports humanoid deficit 32, `populate-dungeon-humanoid-wave` selects `BoneKnight01`, campaign defaults resolve combat/actor/humanoid, `model-intent` proves contribution to `model.humanoid`, and the resulting state is ready for Product Target with no files under `Assets/` created or modified.
- [x] 4.3 Run target-plan checks for structure/prop campaigns and final cutover accounting; verify campaign defaults match their owned aggregate requirements, no generic deficit invents a creative identity, and the cutover computes 336 unique target assets independently from overlapping rigid-holder coverage.
- [x] 4.4 Run strict OpenSpec validation, `git diff --check`, active-change progress/hash comparison, stale workflow-term searches, Hero Studio submodule/gitlink verification, and changed/untracked `*.apk`/`*.aab` checks; verify no provider change, project-specific domain, hidden creative backlog/routing catalog, Player build, or unrelated work is included.
- [x] 4.5 Perform final diff/repository review against proposal/design and the baseline; verify only Tool workflow contracts/tests, campaign metadata/planning migrations, skills/docs, and required OpenSpec deltas are owned by this change and all active campaign roster/progress semantics remain intact.

## Workflow follow-up

- After all tracked tasks pass, the repository apply workflow automatically syncs specs, archives this change, stages only change-owned work, commits, fetches/reconciles upstream without force-push, pushes, and verifies the published commit.
- If automatic finalization detects overlapping unrelated dirt or a real upstream conflict, it stops rather than absorbing or rewriting that work.
