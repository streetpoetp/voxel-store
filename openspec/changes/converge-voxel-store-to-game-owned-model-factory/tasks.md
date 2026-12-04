# Tasks

## 1. Capture live baseline and migration decisions

- [ ] 1.1 Capture current Git/submodule dirt, exact active model inventory/count, legacy Store paths, canonical source paths, Id/UnitRef/ModelRef compatibility data, Source/Generated/Reference/Proof hashes, profile/Collection dependencies, Catalog state, and active OpenSpec population/cutover progress.
- [ ] 1.2 Inspect actual consumer projects and capture current source folders, `.unitref` files, Config ref strings, derived `VoxelModelId`, Unity bake locations, pose/socket usage, and runtime consumption.
- [ ] 1.3 Produce one checked legacy disposition table covering every active Store model with only explicit `migrate -> <GameRoot>`, approved `duplicate -> <GameRoot>...`, or `retire`; block Store deletion while any row is undecided.
- [ ] 1.4 Capture unfinished work in active reusable population/cutover changes and map each surviving requested ModelName to an explicit GameRoot requirement or retirement.

## 2. Establish Hero.Voxel canonical-source identity foundation

- [ ] 2.1 In the Hero Studio foundation, define one canonical source identity normalization contract over extensionless paths relative to a supplied Voxel root: forward slashes, deterministic case normalization, no absolute/`.`/`..` paths, no case-only duplicate identities.
- [ ] 2.2 Add/replace the Hero.Voxel identity API so `VoxelModelId` derives from canonical source identity rather than authored ModelRef/UnitRef for the target consumer flow.
- [ ] 2.3 Update Hero.Voxel folder import/consumer pipeline/bake contracts to stop requiring `.unitref`/ModelRef and to use the exact same source-identity implementation.
- [ ] 2.4 Add foundation tests for same-name/different-path uniqueness, same-path byte changes preserving id, rename/move changing id, case normalization/collision, and generated artifact exclusion.
- [ ] 2.5 Publish the Hero Studio foundation change, update voxel-store `Dependencies/hero-studio` and `toolchain/hero-voxel.lock.yaml`, and verify the pinned workflow/provider contract before proceeding.

## 3. Split FactoryRoot from GameRoot

- [ ] 3.1 Replace the ambiguous one-root execution model with an explicit context carrying `FactoryRoot` and `GameRoot`.
- [ ] 3.2 Keep provider/toolchain resolution, Tool/Preview/tests, and factory policy under FactoryRoot; resolve production requirement/source/reference/proof/generated paths only under GameRoot.
- [ ] 3.3 Replace `StoreEngine.FindRoot`/CLI assumptions with explicit GameRoot build/scan commands while keeping FactoryRoot self-resolution deterministic.
- [ ] 3.4 Add containment tests proving ordinary factory operations cannot write game production content into FactoryRoot or escape the selected GameRoot/Voxel root.

## 4. Converge factory policy to technical limits only

- [ ] 4.1 Replace Store policy fields for Collection/defaultStyle/optionalExpansion with factory-owned hard technical limits that are actually used by generation/proof.
- [ ] 4.2 Preserve max voxel/part validation and related density safeguards without retaining Store content/style authority.
- [ ] 4.3 Allow explicit game/model requirements to be stricter than factory hard limits; reject any attempted weakening of factory limits.
- [ ] 4.4 Update tests and docs so factory policy cannot create models, select styles, or choose game-local content.

## 5. Establish the game-owned Voxel contract without asset.yaml

- [ ] 5.1 Define/validate `<GameRoot>/Voxel/Requirements/`, `Models/<ModelName>/Source|Reference|Proof`, and optional game-local `Poses|References|Palettes|Templates` roots.
- [ ] 5.2 Define requirement parsing for ModelName, concrete visual/topology/interface/pose needs, stricter technical constraints, exact game-local dependencies, and explicit composition peers; reject identity/profile/classification authority in requirements.
- [ ] 5.3 Remove target `asset.yaml` from examples/schemas/workflow. During migration, read legacy manifests only as input for translating existing authority.
- [ ] 5.4 If Apply discovers any responsibility not representable by requirement, source, explicit dependency, reference, proof, or generated state, stop and revise the contract instead of recreating a catch-all manifest.

## 6. Establish generated-only artifact semantics

- [ ] 6.1 Generate final model artifacts directly under `Models/<ModelName>/` as `<ModelName>.generated.vox` and optional `<ModelName>.generated.animation.yaml`.
- [ ] 6.2 Ensure source discovery treats `*.voxel.yaml` and editable `*.vox` as authority but never treats `*.generated.vox` or generated animation as source.
- [ ] 6.3 Remove target `Generated/`, `Published/`, identity-sidecar, and export-package output paths.
- [ ] 6.4 Add idempotence tests proving rebuild replaces only model-owned generated/proof state and leaves Source/Reference/unrelated models unchanged.

## 7. Replace Store profiles with explicit game-local dependencies

- [ ] 7.1 Resolve exact game-local pose/reference/palette/template paths from the selected requirement; normalize them relative to `GameRoot/Voxel` and fail closed on missing/escaping inputs.
- [ ] 7.2 Replace Store pose-profile/family/form resolution in the target path with direct pose/motion file composition while preserving exact required named poses in the model-specific effective animation.
- [ ] 7.3 Bind proof/readiness to the exact dependency closure so changing one shared local input stales only its dependent models.
- [ ] 7.4 Keep concrete Hero.Voxel socket/anchor/owned-part mechanics generic and validate explicit same-game composition without Store interface profiles.

## 8. Converge generation, proof, readiness, and maintenance

- [ ] 8.1 Make generation/proof consume FactoryRoot provider/policy plus GameRoot requirement/source/dependencies and write only GameRoot model-owned generated/proof paths.
- [ ] 8.2 Define deterministic model states: missing, pending, stale, blocked, ready; readiness is state and never a file move.
- [ ] 8.3 Replace Store/Collection maintenance planning with one-GameRoot requirement/model scanning and one-model bounded next-job selection.
- [ ] 8.4 Repair stale/broken existing models before later missing requirements; global counts/selectors/profile coverage SHALL NOT create work.
- [ ] 8.5 Remove global Store Catalog authority; persist only game-owned derived diagnostics if a concrete consumer need remains.

## 9. Migrate Preview/reviewer to the new contract

- [ ] 9.1 Replace Preview contract fields `Id`, `UnitRef`, Store classification/profile assumptions, and old `Assets/Models/<Domain>/<Role>/<Morphology>` path validation with canonical source identity, derived `VoxelModelId`, GameRoot paths, concrete interfaces/poses, and provider revision.
- [ ] 9.2 Make Preview resolve FactoryRoot tooling and selected GameRoot content independently.
- [ ] 9.3 Make Preview bake/fingerprinting use the same Hero.Voxel canonical-source id function as production consumer bake.
- [ ] 9.4 Update Preview tests/captures for static, animated, and composed models under the new generated-only artifact convention.

## 10. Preserve the Unity consumer boundary as disposable projection

- [ ] 10.1 Update Hero.Voxel consumer import/bake to consume GameRoot generated artifacts plus canonical source identity and create game-owned derived `VoxelAssemblyAsset` / animation assets without `.unitref`.
- [ ] 10.2 Generate a deterministic game-side model index/code projection from canonical source discovery so Config can reference named entries without manually authored source/ref strings.
- [ ] 10.3 Prove deleting/regenerating the Unity derived assets/index preserves identical `VoxelModelId` values when canonical source paths are unchanged.
- [ ] 10.4 Update representative PVZ/Core Raid consumer Config/runtime paths to use the generated projection and `VoxelModelId`, with no second identity authority.
- [ ] 10.5 Verify streaming/VoxelScene continue to carry numeric `VoxelModelId` only on runtime hot paths.

## 11. Migrate explicitly approved production content

- [ ] 11.1 For each approved destination, create/merge `Voxel/Requirements/<ModelName>.yaml` and `Voxel/Models/<ModelName>/Source|Reference|Proof` from verified legacy authority without creating target asset manifests.
- [ ] 11.2 Move surviving reusable pose/reference/palette/template dependencies into the owning GameRoot and rewrite dependencies as explicit normalized paths.
- [ ] 11.3 For every migrated model produce deterministic mapping: legacy Store path/Id/UnitRef/ModelRef -> destination canonical source identity -> derived `VoxelModelId`.
- [ ] 11.4 Rebuild/reprove only where changed authority/output/provider requires it and verify representative Unity consumer bake before deleting corresponding Store-owned production content.

## 12. Remove obsolete Store authority

- [ ] 12.1 Remove reusable model-purpose/domain/role/morphology/form/trait routing and target Model Intent profile semantics.
- [ ] 12.2 Remove Store interface profiles and profile-based compatibility.
- [ ] 12.3 Remove Store pose profiles, reusable production Store poses/approvals/reviews, and pose-profile editing commands after surviving game-local inputs are migrated.
- [ ] 12.4 Remove Store style/reference production authority after surviving references/palettes/templates are migrated.
- [ ] 12.5 Remove Collections coverage/selectors/population planning and Store production Assets after every surviving model has verified disposition.
- [ ] 12.6 Retire steady-state `export` and `.unitref` code paths.
- [ ] 12.7 Remove/rewrite global Catalog/health projections and run stale-authority searches for legacy identity/profile/path/export contracts.

## 13. Integration and cutover verification

- [ ] 13.1 Run complete `VoxelStore.Tool.Tests` plus focused two-root, canonical-id, generated-file discovery, direct-dependency, readiness, maintenance, migration, and no-export tests.
- [ ] 13.2 Run pinned Hero.Voxel foundation tests and representative consumer Unity import/bake tests.
- [ ] 13.3 Rebuild representative static, animated, and composed models twice and verify no semantic output drift or unrelated mutations.
- [ ] 13.4 Run relevant Preview Runtime/Editor tests and provider-attested captures.
- [ ] 13.5 Run strict OpenSpec validation, `git diff --check`, submodule/gitlink verification, stale-authority searches, workspace hygiene, and explicit changed/untracked `*.apk`/`*.aab` checks.
- [ ] 13.6 Perform final authority review proving FactoryRoot contains only machinery/technical policy and every surviving production content/local-reuse file lives under an explicit GameRoot.

## Workflow follow-up

- Publish the Hero Studio foundation revision independently before pinning it in voxel-store.
- Commit destination consumer-project migrations independently under each project's workflow.
- Do not absorb unrelated `Dependencies/hero-studio` dirt into voxel-store changes.
- Archive/supersede old reusable population/cutover changes only after their surviving work has explicit disposition.
