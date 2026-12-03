# Tasks

## 1. Establish unified v5 model authority

- [x] 1.1 Capture the pre-migration baseline for all 238 active assets, including Git dirt, manifest/id/UnitRef/kind/classification/profile data, Collection coverage/deficits, Source/Generated/Reference/Proof hashes, compatibility summaries, and active population-task progress; verify every current manifest and both Collection projections are represented exactly once.
- [x] 1.2 Add `Store/model-purpose.yaml` plus parser/validation fixtures for `combat`, `city`, `defense`, and `shared`, domain-local roles, explicit path-segment mappings, and allowed morphologies; verify unknown domains/roles, invalid role-morphology pairs, project-name domains, and heuristic/deeper paths are rejected.
- [x] 1.3 Add manifest-v5 validation for unified `kind: model`, required domain/role/morphology and `style.profile`, optional `interfaces.profile`, canonical ModelName identity, and purpose-first path agreement; verify focused fixtures accept valid combat/city models and reject active v3/v4/legacy-kind manifests after cutover.
- [x] 1.4 Update `AGENTS.md`, `WORKFLOW.md`, model/Collection/Style guidance, and maintained examples for the v5 domain -> role -> morphology structure and mechanics-neutral purpose contract; verify active documentation no longer presents `Assets/Avatars`, `Assets/Equipment`, or morphology-only model grouping as canonical production layout.

## 2. Establish purpose-bound presentation profiles

- [x] 2.1 Extend Style authority with explicit `style.profile` resolution beneath `style.family`; verify tests resolve common + profile + matching scoped inputs deterministically and reject missing/incompatible profiles without using Collection/project identity as style authority.
- [x] 2.2 Establish `combat.dungeon.v1` and `city.simulation.v1` from current concrete `low-resolution-voxel.v1` inputs; verify the migration records the exact pre/post applicable reference set per current model and reuses artistic acceptance only when those concrete inputs are unchanged.
- [x] 2.3 Add `Store/interface-profiles.yaml` and validation for `combat.handheld-holder.v1`, `combat.rigid-holder.v1`, and `combat.handheld-item.v1`; verify profiles validate existing required frames/capabilities but do not create sockets, anchors, owned-part references, or compatible pairs when authored frames are absent.
- [x] 2.4 Update legacy pose-profile applicability so former avatar/equipment profiles can apply to unified v5 models without renaming profile ids or choreography; verify the existing profile inventory/take identities remain unchanged and current reusable-pose approvals remain valid unless an actual pose input fingerprint changes.

## 3. Prepare deterministic identity and coverage migration

- [x] 3.1 Extend Collection selector parsing/matching with `domain` and `role` while preserving morphology/form/traitsAll behavior; verify selected and target planning count only models matching every declared discriminator and still support selectors that intentionally omit domain/role.
- [x] 3.2 Produce a checked 238-row migration table from current authoritative evidence, including old path/kind/id/UnitRef, new domain/role/morphology/path/style profile/interface profile, and exact old-to-new identity for all 25 legacy assets; verify every active asset appears once, no current asset is assigned to defense/shared, and no name heuristic is used for legacy morphology.
- [x] 3.3 Run active+retired identity collision checks for every proposed `model.<ModelKey>` / `voxel-store/model/<ModelKey>` pair; verify all 25 migrations are collision-free before any production manifest/path mutation and fail closed on a collision fixture.
- [x] 3.4 Migrate `combat-foundation.v1` and `dungeon-city-foundation.v1` requirements to unified purpose-aware selectors/minimums using the baseline projection; verify pre/post intended matched populations and deficits remain equivalent rather than changing merely because 25 assets enter `kind: model`.
- [x] 3.5 Add consumer-export migration fixtures for former avatar/equipment identities; verify export emits only new model UnitRefs, never aliases retired UnitRefs, remains flat, and keeps collision behavior unchanged.

## 4. Cut over all production assets

- [x] 4.1 Mechanically move all 238 active assets into canonical `Assets/Models/<Domain>/<Role>/<Morphology>/<ModelName>` paths and convert manifests to v5 using the checked migration table; verify exactly 238 v5 model manifests are discovered, `Assets/Avatars` and `Assets/Equipment` contain no active assets, and all ModelNames remain unchanged.
- [x] 4.2 Apply the 25 explicit legacy id/UnitRef migrations and append every old pair to `Store/retired-assets.yaml`; verify no legacy avatar/equipment identity remains active, every retired pair is unique/reserved, and the 213 pre-existing model identities are unchanged.
- [x] 4.3 Apply style/interface-purpose metadata and pose-profile applicability to production assets without changing effective geometry, animation, or authored physical frames; verify baseline hashes/effective provider output remain equal for path/schema-only migrations and any changed concrete style input is surfaced as intentionally stale rather than silently accepted.
- [x] 4.4 Re-key/regenerate identity/path/profile-bound compatibility, pose/reference provenance, seals, Catalog, health, and preview-plan data; verify Store `scan --write` is idempotent, `verify` is healthy, profile projections are complete, and all pre-existing population campaigns retain exactly their baseline task progress.
- [x] 4.5 Re-run concrete Hand/Mount/Grip compatibility for affected migrated holder/item pairs and preserve existing pure-hand versus rigid-holder behavior; verify current applicable pairs pass under new model identities/interface profiles with no pair inferred from role/profile alone.

## 5. Integration and publication readiness

- [x] 5.1 Run the complete `VoxelStore.Tool.Tests` suite plus focused v5 schema, purpose registry, style profile, interface profile, Collection selector, identity migration, compatibility, scan/verify/plan, and preview-plan regressions; verify all Store-owned tests pass without legacy-kind or morphology-only active-layout fallbacks.
- [x] 5.2 Export and consume at least one migrated former avatar holder, one migrated former equipment item, one city model, and one existing combat model through the pinned Hero Studio consumer pipeline; verify flat package discovery/bake succeeds, new UnitRefs derive the expected `VoxelModelId` values, static/animated behavior is preserved, and no Hero Studio source modification is required.
- [x] 5.3 Run strict OpenSpec validation, `git diff --check`, stale-layout/legacy-identity searches, submodule/gitlink verification, and explicit changed/untracked `*.apk`/`*.aab` checks; verify no provider pin drift, project-specific domain, hidden identity alias/routing catalog, Player build, or unrelated work is included.
- [x] 5.4 Perform final repository/diff review against proposal/design and the pre-migration baseline; verify only the approved purpose/profile/identity migration plus required deterministic evidence refresh is owned by this change and all pre-existing unrelated dirt is still separable for automatic finalization.

## Workflow follow-up

- After all tracked tasks pass, the project apply workflow automatically syncs specs, archives this change, stages only change-owned work, commits, fetches/reconciles upstream without force-push, pushes, and verifies the published commit.
- If pre-existing dirty paths overlap the migration and cannot be separated exactly, automatic Git publication stops at the scope guard instead of absorbing unrelated work.
