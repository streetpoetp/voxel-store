# Tasks

## 1. Hero Studio pose runtime contract

- [x] 1.1 Add semantic-blind optional clip resolution beside existing required resolution in `hero.voxel.actor`, and verify Actor Editor tests cover exact ordered candidates, missing optional resolution, and unchanged independent root/attachment playback.
- [x] 1.2 Replace `VoxelStandardMotion`, `VoxelMotionSide`, `VoxelMotionRequest`, and `VoxelMotionCandidates` in `hero.voxel.game` with `VoxelPoseName`, explicit pose selections, target commands, pose plans, and a generic actor pose orchestrator; verify Voxel Game tests cover exact names, explicit candidate order, root/binding targets, preserve/omit behavior, and no semantic-name parsing.
- [x] 1.3 Implement required/optional preflight so all required pose selections resolve before any planned track mutates, and verify tests prove required failure is atomic while missing optional poses preserve their target and successful tracks continue on independent clocks.
- [x] 1.4 Update Hero Studio voxel-game/actor documentation and durable specs to state the module boundary and breaking migration from standard motions to named poses, then verify the provider spec validation and affected Actor/Voxel Game test suites pass.

## 2. Adopt the validated Hero Studio provider

- [x] 2.1 Advance `Dependencies/hero-studio` and `toolchain/hero-voxel.lock.yaml` to the validated provider revision using the existing provider-update workflow, and verify the submodule HEAD, lock revision, workflow hash, and repository provider checks agree.
- [x] 2.2 Verify Voxel Store still has no runtime animation/orchestration assembly after the provider update by running the existing store/runtime-boundary checks and confirming preview code consumes the pinned provider directly.

## 3. Converge Store animation authoring on pose families

- [x] 3.1 Replace `SemanticAnimationClipName` / `SemanticAnimationClipIdentity` parsing with pose-family identity that treats the declared family name as opaque and parses only a terminal canonical `.V<n>` suffix; verify unit tests cover `Chop`, `Chop.V2`, `Commit.Left`, `Commit.Left.V2`, malformed variants, and no special Left/Right/Center handling.
- [x] 3.2 Update animation profile validation, template resolution, coverage, and quality code to use complete pose-family names and family-owned loop policy, including dotted family names; verify profile/template tests prove dotted families work and no hard-coded Idle/Attack/Death loop semantics remain.
- [x] 3.3 Replace `SemanticMotionCoverage`, `SemanticMotions`, `semanticMotionCoverage`, side animation coverage, and related generated catalog fields with pose-family coverage and variant sets while keeping physical attachment-side metadata separate; verify Tool catalog/health tests assert the new schema and no duplicate semantic-motion projection remains.
- [x] 3.4 Audit current profiles, templates, and compiled clip inventories for existing dotted animation names; explicitly declare legitimate dotted pose families where needed without mass-renaming valid clips, then verify every published asset has complete profile coverage and no new missing/invalid take diagnostics.

## 4. Move preview and proof to provider pose orchestration

- [x] 4.1 Update composed avatar/equipment preview and capture flows to build explicit provider pose plans for root and attachment bindings instead of coordinating model tracks through shared semantic-motion assumptions, and verify a body-reaction plan and an equipment-only plan both render through the pinned Hero Studio orchestrator.
- [x] 4.2 Remove `Attack`/`Drop` string-prefix checks from `AvatarMotionCaptureRunner` and related proof code; derive moving-reference proof from authored attachment reference-influence data, and verify released poses move independently of a moving body reference while fully attached poses remain reference-bound.
- [x] 4.3 Update preview labels, family comparison, missing-pose diagnostics, and capture metadata to use pose terminology while preserving independent phase/speed/loop inspection; verify provider-attested capture can start one plan and later sample root and attachment at different normalized phases.

## 5. Regeneration and integration proof

- [x] 5.1 Regenerate affected catalog, generated animation, compatibility, and proof inputs after the provider/tool migration, and verify generated output contains pose-family coverage only, valid provider identity, and no stale semantic-motion schema.
- [x] 5.2 Run the complete Voxel Store Tool tests plus affected Hero.Voxel Actor/Voxel Game tests and fix all regressions; verify the full suites pass without building an APK.
- [x] 5.3 Run the canonical Unity Play Mode preview/capture for representative avatar + axe orchestration and an attachment-only action, and verify rendered evidence shows coordinated pose selection, preserved unrelated tracks, attachment reference release/return, and independent playback clocks.
- [x] 5.4 Refresh visual review/seal evidence only for assets whose provider revision, effective animation/profile policy, generated content, or capture contract invalidated prior evidence, then verify publication/compatibility health passes for the affected catalog.
- [x] 5.5 Run `openspec validate converge-animation-contracts-on-named-pose-orchestration --strict` and repository workspace hygiene checks, and verify only the intended planning/implementation/provider-pin/generated-evidence files remain changed.

## Workflow follow-up

- Sync/archive the change after implementation and rendered review requirements are satisfied.
- Verify the archived durable specs describe pose-name publication, independent tracks, and provider pose orchestration without restoring semantic-motion fallback.
