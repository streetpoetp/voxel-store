# Tasks

## 1. Preserve campaign state and add scoped planning

- [x] 1.1 Capture baseline checkbox vectors and ModelName roster order for humanoid/structure/prop/cutover changes plus the current default `dungeon-city-foundation.v1` plan; verify humanoid remains 7/40 complete and next ModelName remains `BoneKnight01`.
- [x] 1.2 Add requirement-scoped Collection planning in StoreEngine and `plan --collection <id> --requirement <id>` CLI; preserve default plan behavior and centralize coverage-gap job projection.
- [x] 1.3 Add focused tests proving humanoid/structure/prop scoped gaps, satisfied-requirement null, unknown-requirement failure, selector/count provenance, and unchanged default first-gap behavior.

## 2. Align active campaign workflows in place

- [x] 2.1 Update `voxel-store-maintain` so explicit campaigns pre-plan their exact `campaign.yaml` requirement, stop when it is satisfied, and re-plan the same requirement after one published asset before advancing.
- [x] 2.2 Correct `populate-dungeon-humanoid-wave` from 40 to 39 listed ModelNames, remove obsolete bootstrap/worktree text, and add exact-requirement pre/post checks without changing roster order or checkbox progress.
- [x] 2.3 Add exact-requirement pre/post checks and early-stop semantics to structure and prop waves without changing their rosters or checkbox progress.
- [x] 2.4 Update humanoid/structure/prop/cutover workflow follow-up text to the repository's automatic finalization contract; keep cutover coverage numbers/semantics unchanged.

## 3. Integration and publication readiness

- [x] 3.1 Run full `VoxelStore.Tool.Tests` plus focused scoped-planning tests; verify default target plan still returns humanoid deficit 32, explicit structure returns deficit 31, explicit prop returns deficit 35, and a satisfied creature requirement returns null.
- [x] 3.2 Verify active campaign checkbox vectors and roster order exactly match baseline, humanoid task 4.8 remains `BoneKnight01`, and no asset/Collection/Store/style/provider content changed.
- [x] 3.3 Run strict OpenSpec validation, `git diff --check`, Hero Studio gitlink/submodule and APK/AAB hygiene, then final diff review.

## Workflow follow-up

- After all tasks pass, apply automatically syncs specs, archives this change, commits only change-owned work, fetches/reconciles upstream without force-push, pushes, and verifies publication.
