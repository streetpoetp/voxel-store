# Voxel Store Workflow

## Bootstrap

1. Read `AGENTS.md`.
2. Use the repository-owned Hero Studio provider already present at `Dependencies/hero-studio`; that directory plus `toolchain/hero-voxel.lock.yaml` is the single Hero.Voxel dependency authority. Store Tool/preview execution does not invoke Git or inspect version-control history.
3. Use OpenSpec for architecture, ownership, schema, workflow, or other cross-cutting changes.
4. Start maintenance from deterministic Tool state; do not choose work from generated catalog/status files by hand.

Repository domain roots are explicit: `Assets` is reusable product content; `Styles` is visual authority; `Collections` is desired coverage; `Store` is global policy/history, including reusable visual named-pose profiles; `Catalog` is derived state. Physical compatibility remains model-owned socket/anchor data and is independent of classification or visual pose-profile selection.

### Canonical model identity

Active model identity is mechanically tied only to canonical ModelName; purpose folders are validated organization, not identity:

```text
Assets/Models/Combat/Actors/Humanoids/Wraith01
  source.base = ./Source/Wraith01
  ModelKey    = wraith-01
  id          = model.wraith-01
  unitRef     = voxel-store/model/wraith-01

Assets/Models/Combat/Equipment/Items/Rifle02
  source.base = ./Source/Rifle02
  ModelKey    = rifle-02
  id          = model.rifle-02
  unitRef     = voxel-store/model/rifle-02

Assets/Models/City/Buildings/Structures/TownHall01
  source.base = ./Source/TownHall01
  ModelKey    = town-hall-01
  id          = model.town-hall-01
  unitRef     = voxel-store/model/town-hall-01
```

`ModelKey` is the deterministic lowercase-kebab projection of UpperCamel words, acronym runs, and decimal runs in `ModelName`; decimal digits, including leading zeroes, are preserved. Every active asset is manifest v5, `kind: model`, and lives at exactly `Assets/Models/<Domain>/<Role>/<Morphology>/<ModelName>` using mappings from `Store/model-purpose.yaml`. Domain/role/morphology and style/interface/pose profiles never enter ModelKey/id/UnitRef. Former avatar/equipment identity pairs are retired rather than retained as aliases. Changing ModelName requires explicit identity migration; changing purpose classification does not.

Each spec-driven asset keeps durable domains separate:

```text
<AssetRoot>/
├─ asset.yaml
├─ Source/       # authored VoxelSpec/palette/explicit editable overrides
├─ Generated/    # machine-owned <Model>.vox and optional <Model>.animation.yaml
├─ Reference/    # accepted visual authority
└─ Proof/        # downstream evidence
```

`Source/` never owns generated Hero.Voxel output. `Generated/` is reproducible and may be deleted/rebuilt from current Store authority without changing identity.

## Canonical asset pipeline

`.agents/skills/voxel-store-pipeline/SKILL.md` is the single end-to-end coordinator for one asset job.

- A direct request such as `create an axe` enters through `voxel-store-create-model`, which establishes and Tool-validates one complete v5 Model Intent before delegating that same job to the pipeline.
- Autonomous maintenance enters through `voxel-store-maintain`. Existing-asset repairs are immediately asset-scoped; a `coverage-gap` is only coverage provenance and must first be joined with an explicit user ModelName or approved campaign `tasks.md` ModelName plus `campaign.yaml` defaults, then validated by `model-intent` before an asset job exists. An explicit campaign first queries its own target with `plan --collection <id> --requirement <id>` so independent waves do not inherit another requirement's default priority.
- Neither entrypoint owns a second lifecycle. Detailed validity remains with the Tool, OpenSpec specs, `voxel-store-product-target`, store policy, and the pinned Hero.Voxel workflow.

```text
INTENT
  -> PRODUCT TARGET
  -> CONSTRUCTION
  -> DENSITY
  -> SOURCE
  -> GENERATE
  -> RUNTIME PRESENTATION PROOF
  -> COMPATIBILITY
  -> SEAL
  -> PUBLISH
```

The pipeline always evaluates that order for the same asset. A stage is not applicable only when its owning contract explicitly permits that result.

Stage ownership is deliberately delegated:

- **Intent:** explicit user intent, or maintenance after a coverage gap has been joined to explicit creative ownership. Resolve one complete v5 Model Intent: ModelName, reusable domain -> role -> morphology, reusable classification traits, optional form, style family/profile, optional interface profile, static/pose presentation, and pose profile/families when pose-authored. Project names never become Store domains. Run non-mutating `model-intent` before Product Target; maintenance also passes the owning Collection/requirement and requires `TargetCoverageMatch=true`. Static models declare `presentation=static` and do not manufacture pose authority. Pose-profile resolution remains a subdecision: reuse when appropriate, extend compatible form coverage when only form coverage is missing, create a profile only for a genuinely new choreography archetype, and stop on `new-family-required`.
- **Product Target:** `voxel-store-product-target` plus current target/style/provenance contracts.
- **Construction:** the pinned Hero.Voxel `voxel-art-workflow.md` plus target/style fidelity contracts.
- **Density:** `reference-density-selection`, active policy, and deterministic Tool evaluation when applicable.
- **Source:** pinned Hero.Voxel authoring semantics plus deterministic Tool/source validation. Author the model as geometry-only VoxelSpec (geometry, VPU, pivots and sockets), consume the pose profile already resolved at Intent, and let Tool compose current Store reusable poses in memory. A newly extended form or newly created pose profile uses the same exact-candidate path: provisional composition, comparative capture, visual review, pose approval, then production composition. Use `compose-poses <asset-id> --candidate --write` only to record provisional candidate provenance; production uses approved revisions via `compose-poses <asset-id> --write`. The command does not copy reusable pose curves into model YAML.

### Pose profile resolution

Pose-profile resolution is authoring-time Store workflow for pose-authored content, not runtime/model-source metadata. Tool enumerates structurally compatible candidates after purpose/style/interface intent is known; the agent/human makes the choreography choice from the asset Intent and pose-profile briefs. Static v5 models do not enter pose-profile resolution unless their presentation intent changes to pose-authored.

```text
pose-profile-resolution
  -> reuse                  existing compatible purpose/form/family structure; no Store policy mutation
  -> extend-form            existing choreography archetype; add only the missing physical form
  -> create-profile         genuinely new choreography archetype using existing pose families
  -> new-family-required    stop for explicit global-family design
```

Do not create choreography-named global families when an existing pose family already owns the capability. Bite/pounce/chop may remain descriptive model-local takes under existing families such as `Commit`, `Strike`, or `Swing`; a new global family is justified only when the presentation capability itself is missing.
- **Generate:** Tool/Hero.Voxel generation refreshes only deterministic generated VOX plus generated animation metadata from current authoritative source. It does not render standalone/part proof.
- **Runtime Presentation Proof:** `unity-baked-preview` and current proof/compatibility contracts when they require provider-backed runtime evidence.
- **Compatibility:** `asset-compatibility` plus Tool evaluation.
- **Seal:** current accepted reference/proof evidence plus Tool sealing commands.
- **Publish:** `asset-publication` plus Tool scan/verify and derived publication state.

### Maintenance selection

Maintenance planning is a preface to the shared pipeline, not a second lifecycle. Run deterministic scan/plan state and distinguish repair work from coverage provenance.

- If no job exists, the store is healthy: stop.
- If Tool returns `repair`, claim only that asset and its earliest unresolved/current gate; never skip an earlier gate.
- For an explicit population campaign, plan the exact `campaign.yaml` target requirement before taking the next unchecked ModelName. If that scoped plan returns `null`, stop for roster review instead of producing beyond satisfied coverage.
- If Tool returns `coverage-gap`, preserve its Collection/requirement selector and counts but do not invent ModelName or omitted purpose/style fields. Join it only with an explicit user identity or an approved campaign's next unchecked ModelName plus `campaign.yaml` defaults.
- If no explicit user/campaign creative owner exists for a gap, report the gap and stop without creating an asset job.
- Validate the joined candidate with `model-intent --collection ... --requirement ...`; only a Product-Target-ready, target-matching result becomes the one asset owned by this invocation.
- After any stage progress, re-derive Tool state for that same asset before advancing. After an explicit campaign asset publishes, re-plan that exact Collection requirement and verify its matched count advanced / deficit decreased before selecting another ModelName.

Collection v2 may express a large destination with `selector` plus positive `minimum`. Selectors may constrain `kind`, reusable `domain`, `role`, `morphology`, `form`, and all-of traits; every declared discriminator must match. Tool derives sorted matching healthy model ids, matched count, minimum, and exact deficit. A model may satisfy several independent requirements without becoming collection-owned. A generic deficit is never a creative backlog and may legitimately stop with no selected model.

### Physical model composition

Migrated rigid-holder models preserve their existing authored `Body` and socket contracts; migration to the combat/actor role does not force a pure-hand redesign.

- A combat actor with `combat.rigid-holder.v1` preserves its existing concrete `Equip.*` holder frames. A combat equipment-role model with `combat.handheld-item.v1` preserves its authoritative `Mount` child anchor. Generic socket-to-Mount composition remains their placement contract.
- A v5 model keeps one canonical root/assembly authority, normally `Body` for pose-authored humanoids, and MAY own additional rigid visual child parts. A weapon-capable humanoid with `combat.handheld-holder.v1` follows `Styles/low-resolution-voxel.v1/model-humanoid-hand-only-convention.md`: `Body` is visually torso-only, `Hand.Left` / `Hand.Right` contain hand geometry only, and the neutral silhouette preserves clear empty separation between torso and hands. Those hand children stay inside the same stable model identity and inherit the authored hierarchy unless Hero Studio Composite applies an exact external part reference; the physical contact frames remain `Hand.Left.Anchor` / `Hand.Right.Anchor`.
- V5 models declare parent-socket and/or child-anchor interfaces by capability, side, and exact Hero.Voxel frame name. An optional `interfaces.profile` validates expected existing frames but never creates them. A parent socket MAY additionally declare zero or more `partReferences`, each mapping an authored direct child-part anchor to an exact socket on the already selected attached child. Omitting `partReferences` or leaving a socket empty is valid and preserves ordinary attachment behavior.
- A parent socket with `partReferences` remains parented to canonical `Body`; the referenced owned part is a non-root descendant with its own direct part-anchor socket. The attached child still binds through the ordinary compatible child anchor such as `Mount`; an exact target such as `Grip.Primary` is only a presentation reference target and does not become another compatibility capability or attachment anchor unless separately declared by the normal interface contract.
- A handheld item whose child-anchor capability is `Hand` authors both the physical `Mount` anchor and exact presentation target `Grip.Primary`. `Mount` remains attachment authority even when both frames share a transform. `Grip.Secondary` is optional and is authored only when the model has an explicit second-hand contact point; domain/role/classification never synthesizes it. A humanoid hand slot maps its local `Hand.*` part to `Grip.Primary` and MAY map the opposite hand to `Grip.Secondary`; exact-target filtering keeps one-handed items on the local hand only. Owned-hand references are exact/binary: active references hard-follow the exact grip and clearing the reference or removing the target attachment restores authored `Body` hierarchy. While attached, the child model root follows the live parent socket and `Mount` exactly; clip-level attachment influence is not part of Store or Hero.Voxel animation authority. Independent model-root drop/throw/flight motion begins only after explicit detach/remove and belongs to the consumer scene presentation.
- Compatibility first selects a general-model pair by declared socket/anchor capability and side policy. Owned-part targets then enrich that concrete pair only when the exact child socket exists: a missing target omits only that reference and leaves the ordinary attachment pair valid, with the affected root-owned part on its authored hierarchy. Morphology, form, traits, naming, Collection membership, consuming-game role, or near-matching frame names never invent attachment/reference relationships or corrective transforms.
- Every published reusable model uses one semantic canonical Unity local frame: Right `+X`, Up `+Y`, Forward `-Z`. This facing contract is independent of Hero.Voxel source-coordinate conversion. Forward is the outward normal of semantic FRONT: actor face/gaze/chest for character models, and intended game-facing/action direction for equipment-role models when mounted on a forward-facing holder. Projectile items use launch/target direction; directional melee items use intended cut/thrust/strike direction. Do not infer Forward from the longest dimension, a broad presentation face, an arbitrary mesh axis, or a coordinate-conversion label alone. Correct source geometry/pivot asset-by-asset before publication; consumers must not store corrective placement rotation.
- Multiple attached item instances bind independently to concrete compatible sockets. Adding another item instance does not change holder or item source.
- Primary/secondary, left/right, weapon class, inventory occupancy, damage, and attack behavior are consumer gameplay semantics and are not voxel-store metadata.
### Proof evidence notes

Generated deterministic proof remains downstream evidence. `front.png` is semantic-frame evidence: its camera stands on Unity `-Z` and looks toward `+Z`, so a conforming model's outward semantic Forward points toward the viewer at Unity `-Z`.
The generated Hero.Voxel `Proof/.../front.png` owns this semantic-frame proof. A `FRONT` label embedded in `Reference/Parts/*.png` is reference/Product Target evidence and is not, by itself, model-frame authority; for ranged equipment it may intentionally show a broad side view while the generated semantic front is muzzle/target-facing.

Compilation is not visual acceptance. If evidence fails its owning proof contract, repair the same asset/stage.

## Gate loop

After every stage for the same asset:

```text
PASS           -> re-derive authoritative state and continue
NOT APPLICABLE -> continue only when the stage owner permits it
FAIL           -> repair the same stage
BLOCKED        -> report the blocking authority/evidence/dependency and stop
PUBLISHED      -> stop
```

Do not maintain a second manual stage tracker or validation checklist beside deterministic Tool state and the owning contracts.


## Common commands

From the repository root:

```text
dotnet run --project Tool/VoxelStore.Tool -- plan
dotnet run --project Tool/VoxelStore.Tool -- scan --write
dotnet run --project Tool/VoxelStore.Tool -- verify
dotnet run --project Tool/VoxelStore.Tool -- model-intent <ModelName> --domain <domain> --role <role> --morphology <morphology> --style-family <family> --style-profile <profile> --presentation <static|pose> [--traits <trait1,trait2,...>] [--form <form>] [--interface-profile <profile>] [--pose-profile <profile>] [--required <Family1,Family2,...>] [--optional <Family...>] [--proposed <profile-id>] [--collection <collection-id> --requirement <requirement-id>]
dotnet run --project Tool/VoxelStore.Tool -- pose-profile-resolution --asset <asset-id>
dotnet run --project Tool/VoxelStore.Tool -- pose-profile-resolution --domain <domain> --role <role> --morphology <morphology> [--form <form>] --required <Family1,Family2,...> [--optional <Family...>] [--proposed <profile-id>] [--decision <reuse|extend-form|create-profile> --profile <profile-id>]
dotnet run --project Tool/VoxelStore.Tool -- pose-profile-extend-form <profile-id> <form> [--write]
dotnet run --project Tool/VoxelStore.Tool -- pose-profile-create <profile-id> --domain <domain> --role <role> --morphologies <morphology1,morphology2,...> --required <Family1,Family2,...> --brief "<brief>" [--forms <form1,form2,...>] [--optional <Family...>] [--write]
dotnet run --project Tool/VoxelStore.Tool -- density <asset-id> [--write]
dotnet run --project Tool/VoxelStore.Tool -- compose-poses <asset-id> [--candidate] [--write]
dotnet run --project Tool/VoxelStore.Tool -- strip-inline-animations <asset-id>|--all [--write]
dotnet run --project Tool/VoxelStore.Tool -- generate <asset-id>
dotnet run --project Tool/VoxelStore.Tool -- proof <asset-id>
dotnet run --project Tool/VoxelStore.Tool -- approve-poses <asset-id> <game-view-capture.json> <visual-review.json>
dotnet run --project Tool/VoxelStore.Tool -- accept-pose-review <asset-id> <game-view-capture.json> [<visual-review.json>]
dotnet run --project Tool/VoxelStore.Tool -- seal-reference <asset-id>
dotnet run --project Tool/VoxelStore.Tool -- seal <asset-id>
```

Current Tool builds resolve Hero.Voxel directly from `Dependencies/hero-studio`; no `HERO_STUDIO_ROOT` or developer-local provider checkout is required.

`toolchain/hero-voxel.lock.yaml` separates actual runtime/provider identity from reusable pose-review authority. `heroStudioRevision` is the exact provider revision used for build/preview/proof. Optional `poseAuthorityRevision` identifies the reviewed pose/compiler authority consumed by reusable pose approvals and defaults to `heroStudioRevision` for older locks. A runtime-only provider update may retain the existing pose authority only after pose-critical provider semantics are verified unchanged; any provider change that changes VoxelSpec/compiler/workflow semantics must advance `poseAuthorityRevision` and intentionally stale prior pose approvals. The semantic workflow fingerprint normalizes supported historical nested and current flattened Hero.Voxel package paths, so package relocation alone does not invalidate reviewed evidence while real normalized workflow changes still do.

`preview-plan` has two deliberately different scopes. With no `--candidate`, it derives the complete currently published preview plan for full Grid review. With one or more `--candidate <asset-id>` arguments, it validates only those candidates plus the smallest deterministic compatible peer set required by their requested presentation. Focused planning does not regenerate Catalog/health state and a passing result does not claim whole-store or Collection health; wave/cutover acceptance still requires full verification.

During source iteration run `generate <asset-id>` as often as needed. Run `proof <asset-id>` only when current generated output is ready for standalone/part evidence; `proof` fails if generated output is missing or stale rather than repairing it implicitly.

## Unity baked preview
The Unity workspace under `Preview/Unity/` is Editor-owned inspection/validation tooling for real baked Hero.Voxel outputs. Its canonical all-model review grid executes the pinned provider runtime only while Unity is in Play Mode; the workspace is not voxel-store source authority, publication authority, a production game runtime, or a reusable voxel runtime API.

From the repository root:

```powershell
./Preview/Bootstrap.ps1
```

The bootstrap requires the repository-owned Hero Studio provider files to already exist, verifies the semantic Hero.Voxel workflow fingerprint declared by `toolchain/hero-voxel.lock.yaml`, resolves the explicit capability closure rooted at `hero.studio.build`, `hero.studio.camera`, `hero.studio.voxel.game`, and `hero.studio.voxel.workbench`, then exposes that closure through ignored embedded-package junctions under `Preview/Unity/Packages/`. Physical `hero.studio.voxel` path relocation is normalized for workflow fingerprint compatibility, so package topology changes alone do not invalidate existing reviewed voxel evidence. The bootstrap does not initialize/fetch a dependency, invoke Git, inspect `HEAD`, copy provider code, or patch provider-owned shaders; every junction points directly to the matching package under `Dependencies/hero-studio/src/client/unity/Packages/`.
Open `Preview/Unity/` with Unity `6000.3.24f1`.

The visible `Voxel Store` menu exposes two store-owned interactive review actions:

- `Voxel Store/Refresh Preview Grid`
- `Voxel Store/Open Model Reviewer`

### Editor preview and content proof

`Voxel Store/Refresh Preview Grid` bakes every currently published model, opens the disposable shell at `Assets/Preview/VoxelStorePreview.unity`, records only a transient Editor-session launch intent, and enters Play Mode. After Play Mode begins, Editor orchestration reloads the current preview-plan and realizes the canonical grid through one pinned Hero.Voxel `VoxelRenderWorld`. Pose-authored models use provider animation tracks; static general models use assembly-only `VoxelRenderInstance` with no fabricated animation asset or pose inventory. Compatible composed models use direct `VoxelCompositeInstance` attachment. The saved scene remains a shell and never serializes the generated runtime grid.

Compatible holder grid entries also show deterministic attachment-model composition for review: the first compatible attachment is attached by Hero Studio through `Equip.Hand.Right.0 -> Mount`, and when another compatible attachment exists a second deterministic attachment may use `Equip.Hand.Left.0 -> Mount`. No GameObject transform correction or pair-specific placement record is maintained by voxel-store. Attachment models still keep their own standalone grid entries, so the grid remains a complete published-content review surface.

Preview bake paths mirror the authoritative asset root, never the asset id. Preview-plan supplies publication-validated `<AssetRoot>/Generated/<Model>.vox` plus optional `<Model>.animation.yaml` directly; the Unity workspace does not regenerate Store source and does not consume a game-export package as authority. Derived preview assets remain under `Assets/__VoxelStorePreview/Baked/**` with disposable fingerprints over generated geometry, optional generated animation, UnitRef, pinned provider identity/workflow, and preview bake-schema version. Matching current inputs reuse the existing bake; any mismatch or missing derived asset rebakes that model. Focused candidate preparation never performs global stale-directory cleanup, while explicit full Grid refresh may remove derived directories absent from the complete published plan. Deleting `Assets/__VoxelStorePreview/Baked` remains a valid clean-rebuild escape hatch. Baked output remains disposable and reconstructable from authoritative Store inputs.

Published v5 holder models may own a `Body` part and authored attachment sockets such as `Equip.Hand.Left.0` and `Equip.Hand.Right.0`; compatible attachment models own exact child anchors such as `Mount`. V5 models may additionally own rigid visual child parts and Tool-resolved optional part references from a Body-owned attachment socket to exact sockets on the selected child. These are content contracts. Generic exact attachment composition, owned-part reference lifecycle, model animation tracks, bounds, and render lifetime are Hero Studio responsibilities.

Pose-authored reusable models satisfy the Tool-resolved pose profile: every declared family exposes its required default/variant takes while irrelevant families are absent. Static v5 models legitimately expose no pose profile, generated animation, pose inventory, or runtime animation track. After the grid realizes ordinary render instances and any canonical tracks, the grid owner delegates one disposable preview scope to Hero Studio through `VoxelRuntimeInspectionController.BeginPreview(world)`. The provider window `Hero/Voxel/Debug/Runtime Inspector` opens on interactive launch; select the actual model using opt-in Scene View picking or the live-world browser. The provider owns clip selection, play/pause, reset, scrubbing, speed, and loop controls for tracks that exist. There are no per-model hierarchy hosts, colliders, store-owned picker, player, timer, synthetic pose inventory, or mirrored playback state. Direct baked-asset inspection outside the canonical grid may still use Hero.Voxel asset Inspector / Scene Debug in Edit Mode as separate provider tooling.

### Runtime model reviewer

`Voxel Store/Open Model Reviewer` is an additive, non-authoritative Play Mode review surface for inspecting one current published model in motion. Editor preparation reuses the current preview-plan and baked assets to regenerate an ignored `Assets/__VoxelStorePreview/Reviewer/Resources/RuntimeModelReviewerCatalog.asset`; the authored `Assets/Preview/Runtime/RuntimeModelReviewer.unity` shell contains no serialized model content. The private Player-compatible `VoxelStore.Preview.Runtime` assembly consumes exact Tool-planned pose names/loop flags and direct Hero.Voxel runtime assets. It does not create Store/source/pose-profile/pose/proof/publication authority and does not replace the canonical grid or Runtime Inspector delegation.

Automated reviewer capture with explicit candidate ids uses the focused candidate preview plan and focused bake path, so it prepares only the requested models plus required compatible peers and does not run full-grid stale cleanup. Interactive full-grid launch remains the explicit path for complete published-catalog review.

The reviewer UI is runtime UI Toolkit. `Auto Next Model` works for every reviewable model. `Autoplay Poses`, pose buttons, and left/right pose navigation are enabled only for pose-authored subjects; static subjects have no synthetic pose and may auto-advance after their static hold. Looping poses advance after roughly two cycles; non-looping poses play once and hold the terminal pose for roughly 0.4 seconds. Up/down and model buttons move between models. A model change auto-fits the new review envelope, while a pose-only change preserves the camera. Explicit Fit and viewport double-click recompute the current motion envelope. Composition/context controls appear only when current preview data exposes compatible physical interfaces. Holder subjects may show deterministic compatible attachment pairing; attachment subjects can switch between mounted and isolated review when that reviewer mode is applicable.

All orbit/pan/zoom/projection mechanics remain Hero Camera responsibilities through `OrbitCameraControl` and the existing normalized desktop/mobile input adapters. The reviewed subject remains stationary while the camera moves around its focus. Orthographic and perspective are first-class runtime modes and projection switching preserves apparent framing. Voxel-store does not implement a parallel raw-pointer camera path.

The same runtime reviewer scene/catalog is Player-compatible. Android preparation and Player-script compilation may be used as compatibility proof, but an APK build is explicit-only through `Voxel Store/Build Model Reviewer/Android APK...` or an equally explicit user request. Ordinary preview refresh, model review launch, Tool verification, Store validation, and capture commands never build an APK.

Canonical composed-content proof remains command-driven from the repository root:

```powershell
powershell -ExecutionPolicy Bypass -File tools\capture-game-view.ps1 -Scenario pose-gallery
```

The capture runner performs the bake-only refresh, enters an empty Play Mode scene, discovers current baked holder/attachment models from their physical interfaces, then creates a temporary Hero.Voxel `VoxelRenderWorld`, caller-owned render instances, and one direct `VoxelCompositeInstance` per composed root. Voxel-store supplies only selected store assets, socket/`Mount`, explicit model-local pose selections, deterministic phases, camera/layout, checkpoints, and visual acceptance. Held-motion proof keeps current attachments exactly mounted while local part animation and independently phased parent motion are exercised; explicit detach/fallback proof covers the transition back to authored hierarchy. Provider runtime state is scenario-local and disposed when capture completes.

Voxel-store does not own or re-prove streamed Composite pooling, attach/detach/rebind/replace transactionality, owned-part reference lifecycle, activation-handle staleness, warm reacquire, or provider track lifecycle. Those are Hero Studio contracts. A missing provider capability fails closed and is evaluated separately; it is not recreated in voxel-store.

`CAPTURE_ATTESTED` proves acquisition integrity only. For reusable pose candidates, inspect the labeled four-take comparison PNGs and record a visual-review JSON with a family summary, an explicit judgment for every take, and all six pairwise distinctions. Run `approve-poses` only after that rendered review passes. Then record the approved composition for production with `compose-poses --write` and run `accept-pose-review` with the same current capture plus visual-review JSON. Every Tool-planned take must remain readable and physically appropriate to its pose profile; loops, terminal poses, exact-mounted held composition, and explicit detach/fallback behavior must be visually acceptable where applicable. Capture alone never approves a reusable pose or publishes an asset.

Generated Play Mode world objects, provider runtime instances, baked Unity assets, reports, and captures remain derived evidence. Rebuilding or leaving Play Mode revokes the preview scope before disposing the runtime grid; none of them become voxel-store authoring, publication, compatibility, or runtime authority.
## Finalization
- Run the applicable deterministic validation and Tool tests when the pinned provider is available.
- Run strict OpenSpec validation for spec/workflow changes.
- Run `git diff --check`.
- Preserve unrelated dirty work.

### Direct mutation publication

A successful **Direct** repository mutation owns its full terminal Git workflow. Do
not stop after changing files or after tests pass, and do not require a second
user command such as `commit`, `publish`, or `push`.

Before the first Direct mutation, capture enough Git baseline to separate the
task from work that already exists: current HEAD, branch/upstream, full dirty
status, and the pre-mutation state of any path the task may overlap.

After the Direct mutation verifies successfully:

1. Stage only the exact Direct-owned delta. Never use automatic publication as
   permission to `git add -A` across unrelated pre-existing dirt.
2. If a task-owned path was already dirty, publish it automatically only when
   the Direct-owned delta can be isolated exactly. If exact separation is not
   possible, stop publication and report the overlapping path instead of
   stashing, resetting, discarding, or guessing.
3. Commit the scoped delta using the repository's normal conventional commit
   style.
4. Fetch the configured upstream immediately before publication. If upstream
   advanced, replay only the Direct-owned commit(s) onto the new upstream tip.
   When the primary worktree contains unrelated dirt, perform that integration
   in a clean temporary Git worktree rather than rewriting or stashing the
   unrelated work. Stop on a real merge conflict.
5. Push the resulting fast-forward commit to the configured upstream and verify
   that the upstream branch resolves to the published commit.

In this repository, **publish** means that verified upstream push. Direct
finalization does not create tags, releases, version bumps, new remotes, new
branches, or force-pushes unless the user explicitly requests them.

OpenSpec Apply keeps its additional spec-sync/archive steps, but after those
steps it follows the same scoped commit/reconcile/push/remote-verification
terminal policy.

Never build a Unity Player, APK, or AAB as part of Direct finalization unless the
user explicitly requested that build.
