# Tasks

## Workflow prerequisite

- Before starting tracked implementation, archive/sync `establish-dungeon-city-catalog-foundation` so this change applies on top of its durable general-model foundation. Do not absorb unrelated dirty state while doing so.

## 1. Named-pose contract and provider migration

- [x] 1.1 Replace Store ordinal take-name parsing with explicit family + descriptive take identity, and verify Tool unit tests reject ordinal-only aliases while accepting dotted descriptive names without parsing their segments.
- [x] 1.2 Carry explicit pose family through resolved pose data and generated animation manifests, and verify regeneration preserves exact take names/family metadata deterministically.
- [x] 1.3 Implement the corresponding pinned Hero.Voxel animation contract in a clean upstream Hero Studio change so baked `VoxelAnimationClip` exposes exact `Name` + `Family`; publish/pin the provider revision and verify provider parser/baker/bridge/runtime tests pass without touching unrelated dirty submodule state.
- [x] 1.4 Migrate reusable pose profiles/pose sets from abstract `<Family>.V<n>` takes toward descriptive motion families/takes, and verify every required profile has explicit family coverage with visually distinct approved takes.
- [x] 1.5 Migrate the existing 25 published models to the new named-pose authority where applicable, regenerate animation siblings/evidence, and verify no production Store pose authority depends on terminal `.V<n>` parsing.
- [x] 1.6 Add a hot-path allocation regression test that warms resolution first, repeatedly plays pre-resolved `VoxelActorResolvedClip` handles and advances animation, and verifies zero avoidable managed allocation in the measured playback loop.
- [x] 1.7 Update Store/Hero.Voxel authoring documentation and `AGENTS.md` to describe explicit family metadata, descriptive take names, independent body/attachment poses, and setup-time resolution; verify docs no longer prescribe canonical `.V<n>` identity.
- [x] 1.8 Run Tool tests plus Hero.Voxel/Unity runtime and editor animation tests after migration and verify named-pose generation, bake, inspection, independent attachment playback, and graphical proof all pass.

## 2. Population infrastructure and authority

- [x] 2.1 Add canonical general-model root/origin validation with bottom-centered grounded pivot rules and explicit multipart root authority; verify focused tests accept legitimate multipart models and reject consumer-corrective root offsets.
- [x] 2.2 Add explicit target-Collection planning that evaluates an inactive Collection without changing `Store/policy.yaml`; verify `combat-foundation.v1` remains selected while `dungeon-city-foundation.v1` deficits and one next job are reported.
- [x] 2.3 Add bounded asset-scoped health/status evaluation reusing canonical validators and affected compatibility checks; verify it reports only asset-scoped health and full `verify` remains required for store health.
- [x] 2.4 Migrate `low-resolution-voxel.v1` to style v4 while reproducing existing avatar/equipment resolved refs/traits; verify legacy style-authority digests remain unchanged before adding model scopes.
- [x] 2.5 Add and visually accept reusable humanoid, creature, structure, and prop style reference scopes without changing legacy scope resolution; verify style resolution for one representative asset of each morphology.
- [x] 2.6 Add reusable general-model pose profiles for combat humanoids, civilian humanoids, grounded/flying/floating combat creatures, and grounded/flying ambient creatures; verify each profile declares only meaningful families and static models require none.
- [x] 2.7 Add inactive `dungeon-city-foundation.v1` Collection v2 with minima avatar=11, equipment=14, humanoid=88, creature=72, structure=80, prop=71; verify target coverage totals 336 and `combat-foundation.v1` remains selected.
- [x] 2.8 Verify general `model.*` assets can run the canonical pipeline with Density N/A, and verify compatibility participation comes only from explicit interfaces rather than morphology or campaign slice.

## 3. Eight-model pilot

- [x] 3.1 Author `BoneSentinel01` as a dungeon humanoid through the canonical pipeline with descriptive named poses and physically justified hand sockets; verify focused status and applicable equipment compatibility pass.
- [x] 3.2 Author `CaveSpider01` as an animated grounded dungeon creature; verify its creature pose profile, canonical root, focused status, and preview named-pose inventory pass.
- [x] 3.3 Author `CryptArch01` as a static dungeon structure; verify no pose profile/animation is fabricated and focused status plus Grid/Focus preview pass.
- [x] 3.4 Author `IronBrazier01` as a static dungeon prop; verify no pose profile/animation is fabricated and focused status plus style/root checks pass.
- [x] 3.5 Author `TownDoctor01` as an animated civilian humanoid with no automatic combat/tool interface; verify civilian named poses, focused status, and preview pass.
- [x] 3.6 Author `AlleyCat01` as an animated ambient city creature; verify ambient creature profile, focused status, and preview pass.
- [x] 3.7 Author `BrickTownhouse01` as a static city building; verify structure classification, canonical root, no fabricated animation, and preview pass.
- [x] 3.8 Author `CopperStreetLamp01` as a static city prop; verify prop classification, canonical root, no fabricated animation, and preview pass.
- [x] 3.9 Run full Tool verify, Unity runtime/editor tests, and graphical reviewer capture across all eight pilot models; verify target coverage is 1/40 dungeon humanoids, 1/48 dungeon creatures, 1/32 dungeon structures, 1/36 dungeon props, 1/48 city citizens, 1/24 city creatures, 1/48 city buildings, and 1/35 city props with no APK build.

## Workflow follow-up

- Archive `populate-dungeon-city-foundation-336` only after implementation review and all tracked tasks are complete.
- Verify the archived specs reflect the explicit named-pose contract, target-Collection maintenance behavior, and the completed eight-model bootstrap foundation.
