# Tasks

## 1. General-model contracts and normalization

- [x] 1.1 Add manifest v4 support for `Assets/Models/<ModelName>` with canonical `model.<ModelKey>` / `voxel-store/model/<ModelKey>` identity, gameplay-neutral classification, optional generic interfaces, and optional `poseProfile`; keep current v3 avatar/equipment manifests valid and verify Tool tests cover valid/invalid v4 identity plus unchanged discovery/publication of all current v3 assets.
- [x] 1.2 Introduce one normalized model-classification/selector matcher for optional kind, morphology, form, and all-of traits; normalize legacy kind/form into the same view and verify tests cover conjunctive matching, trait order independence, unsupported selectors, and classification changes that do not rename identity.
- [x] 1.3 Add generic interface normalization/validation for parent sockets and child anchors, requiring declared frame names to exist in compiled source; adapt legacy avatar `Equip.*` sockets and equipment attachment/`Mount` into the same internal interface view and verify legacy rigid-body/socket/Mount validation remains unchanged.
- [x] 1.4 Generalize pose-profile applicability for `model.*` fixtures while preserving current avatar/equipment profile rules, and make absence of `poseProfile` an explicit static-model state; verify static fixtures skip pose composition/review requirements while pose-authored fixtures still fail on missing required takes.
- [x] 1.5 Add selector-capable style v4 parsing/resolution while preserving current style v3 semantics unchanged; verify fixture tests resolve common plus ordered matching scopes, reject incomplete/missing applicable references, and prove the repository's current `low-resolution-voxel.v1` style bytes/effective authority are not modified by this task group.

## 2. Quantitative Collection coverage and scalable derived state

- [x] 2.1 Add Collection v2 requirements with selector + positive `minimum` count while preserving Collection v1 form coverage; verify fixture scans report deterministic matched ids/count, minimum, and exact deficit, including one model satisfying multiple independent requirements.
- [x] 2.2 Extend maintenance planning so selector/count deficits produce exactly one deterministic bounded model-intent job after higher-priority repairs, with stable tie-breaking; verify repeated plans over unchanged inputs select the same requirement/job and never create a multi-model batch transaction.
- [x] 2.3 Generalize publication/catalog records to project classification, normalized interfaces, and `static|pose-authored` presentation state; verify legacy avatar/equipment catalog fields remain available and static fixtures contain no fabricated pose/slot/anchor data.
- [x] 2.4 Replace monolithic generated health compatibility-sample projection with compact per-model/store compatibility summaries plus quantitative Collection summaries while keeping detailed proof separately addressable; verify deleting `Catalog/catalog.generated.json` and `Catalog/health.generated.json` and rescanning recreates byte/semantic-equivalent derived outputs and all repository consumers/tests use the new projection.

## 3. Generic attachment compatibility without all-catalog pairing

- [x] 3.1 Route compatibility candidates from normalized parent-socket/child-anchor capability/side matches instead of fixed avatar/equipment loops; verify unrelated static/building/prop fixtures produce zero attachment pairs and classification alone never creates compatibility.
- [x] 3.2 Preserve concrete pair evaluation for every eligible pair using exact current source/baked frames and applicable pose samples; verify current avatar/equipment pairs still produce the same socket-to-Mount correctness and pair-specific corrective transforms remain forbidden.
- [x] 3.3 Bind pair evidence currentness to only the two models' relevant source/interface/pose/provider/convention fingerprints and reuse unchanged current evidence; verify adding an unrelated model neither stales nor rewrites existing pair evidence, while changing one side's relevant authority stales only affected pairs.
- [x] 3.4 Regenerate current compatibility/catalog/health derived state and run the full Tool compatibility regression suite; verify all 25 existing production assets remain published under their original ids/UnitRefs and no production asset is migrated to `model.*`.

## 4. Static/general preview-plan and Unity bake path

- [x] 4.1 Generalize Tool preview-plan units to carry classification/capabilities, `static|pose-authored` presentation, optional pose profile/generated animation, and optional composition candidates; verify a static `model.*` fixture enters preview with an assembly path and empty/absent animation/pose data while current avatar/equipment plans remain valid.
- [x] 4.2 Update Unity bake/catalog preparation to bake/load assembly-only static subjects without requiring `VoxelAnimationAsset`, while pose-authored subjects keep current animation assets/tracks; verify Editor tests cover both paths using pinned Hero.Voxel `VoxelRenderInstance` and no Store-owned fake animation.
- [x] 4.3 Replace Avatar/Equipment-only runtime preview catalog assumptions with capability-oriented model/context data while preserving existing deterministic avatar-mounted-equipment and equipment-isolated contexts; verify general models receive composed context only from explicit compatible interfaces.
- [x] 4.4 Extend Grid integration tests/capture fixtures so static general models render at authored scale with the same camera, ground, lighting, shadow, and spatial-reference conventions; verify no Player or APK build is invoked.

## 5. Capability-aware Focus reviewer

- [x] 5.1 Make Focus model navigation work for every reviewable model while pose navigation exists only for pose-authored subjects; verify static subjects expose no synthetic current pose/previous-next pose state and animated subjects retain exact Tool-planned pose navigation.
- [x] 5.2 Make `Autoplay Poses` capability-dependent while `Auto Next Model` remains independently usable for static and animated models; verify static-to-next-model progression works without creating a pose cycle and current loop/non-loop timing behavior remains unchanged for animated subjects.
- [x] 5.3 Generalize reviewer context controls and validation so isolated/composed options appear only when preview data supplies compatible interfaces; verify legacy avatar/equipment review behavior remains unchanged and a static building/prop fixture has no mounted/holder controls.
- [x] 5.4 Run reviewer Editor tests plus the registered graphical preview/capture path against representative static and pose-authored fixtures/current content; verify Grid/Focus selection, measurements, fit, orientation, lighting, and animation behavior without building an APK.

## 6. Documentation and integrated foundation proof

- [x] 6.1 Update `AGENTS.md`, `WORKFLOW.md`, and relevant Catalog/Collection/style documentation to describe `Assets/Models`, taxonomy-neutral identity, gameplay-neutral classification/selectors/interfaces, static-vs-pose-authored lifecycle, Collection v2 quantitative coverage, and the rule that this change does not populate the 300+/336 dungeon-city catalog; verify documented commands/contracts match implemented Tool behavior.
- [x] 6.2 Run `dotnet run --project Tool/VoxelStore.Tool.Tests` and `dotnet run --project Tool/VoxelStore.Tool -- verify`; verify the current selected `combat-foundation.v1` remains healthy, all 25 existing production assets remain published with unchanged identities, and no new production filler model is required for foundation verification.
- [x] 6.3 Run applicable Unity Editor/preview tests and registered graphical proof for legacy animated/composed content plus static/general fixtures; verify pinned Hero Studio is consumed directly, current provider behavior is not duplicated, and no APK/Player artifact is produced unless explicitly requested.
- [x] 6.4 Run `openspec validate establish-dungeon-city-catalog-foundation --strict`, `git diff --check`, and a final task-owned workspace/diff audit; verify no unrelated dirty Hero Studio submodule/preview state is adopted, no current asset identity/style authority is unintentionally migrated, and all implementation changes stay within the approved foundation scope.

## Workflow follow-up

- After implementation review, archive `establish-dungeon-city-catalog-foundation` so the six capability deltas become durable project authority.
- Create a separate population change for the exact dungeon-combat + city-life 300+/336 model matrix, style references, Collection selection, and iterative content campaign.
