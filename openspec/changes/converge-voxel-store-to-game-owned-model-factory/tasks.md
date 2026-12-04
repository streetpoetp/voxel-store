# Tasks

## 1. Capture live baseline and explicit migration destinations

- [ ] 1.1 Capture current Git/submodule dirt, exact active model count/inventory, canonical source paths, legacy ids/UnitRefs, Source/Generated/Reference/Proof hashes, reusable profile/Collection dependencies, Catalog/health state, and active OpenSpec population/cutover progress; keep unrelated dirt separate.
- [ ] 1.2 Inspect actual consumer game projects and Hero.Voxel import paths; capture current canonical source paths, `.unitref`/ModelRef/UnitRef compatibility data, derived `VoxelModelId`, pose/socket conventions, and runtime consumption without inferring ownership from Store classification.
- [ ] 1.3 Produce one checked legacy disposition table covering every active Store model with only explicit `migrate -> <GameProject>`, approved `duplicate -> <GameProject>...`, or `retire`; block Store-content deletion while any active row is undecided.
- [ ] 1.4 Capture exact unfinished work in active reusable population/cutover changes and map each surviving requested ModelName to an explicit game-project requirement or retirement decision; do not reuse old Collection checkboxes as hidden game rosters.

## 2. Establish the deterministic game-project Voxel contract

- [ ] 2.1 Define/validate the fixed `<GameProject>/Voxel/` structural contract for `Requirements/`, `Models/<ModelName>/`, optional game-local `Poses/`, `References/`, `Palettes/`, and `Templates/`; verify no GameId or classification inference is required.
- [ ] 2.2 Define requirement parsing for explicit ModelName, concrete visual/topology/interface/pose constraints, and explicit referenced game-local inputs; verify identity is absent from requirement metadata and is derived solely from the canonical discovered source path.
- [ ] 2.3 Define the model-folder artifact contract: `asset.yaml`, `Source/`, `Reference/`, `Proof/`, and final runtime artifacts directly under `Models/<ModelName>/`; verify `Generated/` and `Published/` are not target output locations.
- [ ] 2.4 Define canonical source-path normalization and deterministic `VoxelModelId` derivation, then define input-closure/fingerprint semantics over canonical source identity + requirement + source bytes + explicit game-local inputs + accepted target/reference + factory revision/config + pinned Hero.Voxel revision.
- [ ] 2.5 Update `AGENTS.md`, `WORKFLOW.md`, maintained authoring docs, and examples to state that game projects own all production content/local reuse and voxel-store owns only factory machinery.

## 3. Converge Tool around explicit project-root scanning and in-place build

- [ ] 3.1 Replace Store-owned model discovery/model-intent entrypoints with explicit `build <GameProject> [ModelName]` resolution that scans only the selected project's `Voxel/` tree; verify no sibling/project-name/classification discovery path exists.
- [ ] 3.2 Replace domain/role/morphology/styleProfile/interfaceProfile/poseProfile resolution with the selected requirement and explicit game-local dependency resolution.
- [ ] 3.3 Make generation write final `.vox` and optional `.animation.yaml` directly to the target model root while deriving/baking `VoxelModelId` from canonical source identity; write no `.unitref` or other identity sidecar.
- [ ] 3.4 Make Product Target, proof, compatibility evidence, and readiness state resolve/store under the selected game project; verify changing one explicit shared local input stales exactly its dependent models.
- [ ] 3.5 Preserve exact model-local named-pose identity and generic Hero.Voxel attachment/reference lifecycle without introducing global pose/interface profiles.
- [ ] 3.6 Update focused tests for explicit project-root scanning, same-name/different-path source uniqueness, canonical path normalization, deterministic `VoxelModelId` derivation, rename/move identity change, input closure, in-place outputs, game-local reuse, and failure on implicit Store authority.

## 4. Migrate explicitly approved production content into game projects

- [ ] 4.1 For each approved destination, create/merge `Voxel/Requirements/<ModelName>.yaml` and `Voxel/Models/<ModelName>/` in the destination game project from verified legacy authority; preserve content hashes when effective content is unchanged.
- [ ] 4.2 Move any surviving pose/reference/palette/template dependencies into the owning game project as game-local reuse and rewrite model dependencies explicitly; verify no migrated model still reads production inputs from voxel-store.
- [ ] 4.3 Choose/verify the canonical destination source path for every migrated model and generate a deterministic legacy id/UnitRef/ModelRef -> destination canonical source -> derived `VoxelModelId` report; remove identity sidecars/aliases after verified cutover.
- [ ] 4.4 Rebuild/reprove only where changed authority or output layout requires it; preserve valid visual evidence only when exact effective inputs/output remain equivalent.
- [ ] 4.5 Verify each migrated destination game consumes representative static, animated, and composed models directly from its own model folders through the pinned Hero.Voxel pipeline before deleting corresponding Store-owned production content.

## 5. Remove voxel-store production-content authority

- [ ] 5.1 Remove `Store/model-purpose.yaml` and reusable domain/role/morphology/form/trait production routing.
- [ ] 5.2 Remove `Store/interface-profiles.yaml`, interface-profile resolution, and profile-based compatibility while retaining generic concrete-frame validation.
- [ ] 5.3 Remove `Store/pose-profiles.yaml`, reusable production `Store/Poses/**`, and pose-profile resolution after surviving pose content has moved to explicit game-local authority.
- [ ] 5.4 Remove reusable production style/reference/profile authority from `Styles/**`; retain only true factory implementation/test resources that are not consumer production inputs.
- [ ] 5.5 Remove `Collections/**` production coverage, selected-Collection policy, selector/count deficits, and population planning.
- [ ] 5.6 Remove Store-owned active production `Assets/**` after every surviving model has verified destination/disposition.
- [ ] 5.7 Remove or rewrite global Catalog/health projections so voxel-store persists no consumer game-content catalog; diagnostics derive from the explicitly selected game project.
- [ ] 5.8 Run stale-authority searches for `Assets/Models`, `Games/<GameId>`, `model-purpose`, `style.profile`, `interfaces.profile`, `poseProfile`, Collection planning, Store production poses, active `.unitref`, separately authored `ModelRef`/`UnitRef`, and separately authored numeric model ids.

## 6. Remove export and converge maintenance/readiness

- [ ] 6.1 Replace Store maintenance planning with deterministic per-selected-project requirement/model state and one-model next-job selection; repair stale/broken current models before later missing requirements according to the game-project contract.
- [ ] 6.2 Retire steady-state consumer export/copy commands and code paths; verify the consumer reads artifacts directly from its own `Voxel/Models/<ModelName>/` tree.
- [ ] 6.3 Define readiness/publication only as validated current in-place state; verify no `Published/`, export package, or Store-owned consumer copy is produced.
- [ ] 6.4 Update Preview/reviewer selection to operate against an explicitly selected game project/model and explicit same-project compatible peers without Store classification/profile/Collection projections.

## 7. Integration and cutover verification

- [ ] 7.1 Run the complete `VoxelStore.Tool.Tests` suite plus focused project-contract, deterministic-input, in-place artifact, migration, animation, compatibility, maintenance, and no-export tests.
- [ ] 7.2 Run repeated scan/build/verify on representative game projects and verify idempotence: unchanged effective inputs produce no semantic output drift and no unrelated model mutations.
- [ ] 7.3 Run relevant Unity Preview Runtime/Editor tests and representative provider-attested captures for migrated animated/composed models; verify game-specific topology remains local to the game.
- [ ] 7.4 Run strict OpenSpec validation, `git diff --check`, submodule/gitlink verification, stale-path/profile/export searches, workspace hygiene, and explicit changed/untracked `*.apk`/`*.aab` checks.
- [ ] 7.5 Perform final authority review proving voxel-store contains only factory-owned machinery and every surviving production content file/local reusable resource lives under an explicitly owning game project.

## Workflow follow-up

- Sync/archive/publish the voxel-store change only after change-owned validation passes and unrelated dirt remains separate.
- Finalize destination consumer-project commits independently under each project's own workflow; never hide cross-repository migrations inside a voxel-store commit.
- Archive or explicitly supersede old reusable population/cutover changes only after their surviving work has explicit destination/disposition.
