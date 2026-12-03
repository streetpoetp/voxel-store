# unity-baked-preview Specification

## Purpose

Defines a non-authoritative Unity Editor workspace for inspecting the real Hero.Voxel baked outputs of voxel-store assets and comparing every currently published unit together in one scene grid.

## Requirements

### Requirement: Preview uses current published store state
The preview workflow SHALL derive its unit set from the store's current authoritative publication evaluation and SHALL include only assets that currently satisfy publication.

#### Scenario: Published avatars and equipment exist
- **WHEN** preview refresh evaluates the store and published avatar and equipment assets are present
- **THEN** every published asset of both kinds is selected for preview exactly once

#### Scenario: An asset is not currently published
- **WHEN** an asset fails any current publication requirement
- **THEN** preview refresh excludes that asset rather than treating existing baked output as proof of publication

### Requirement: Preview delegates voxel semantics to pinned Hero.Voxel
The preview workspace SHALL consume the repository-owned Hero Studio compatibility package family from `Dependencies/hero-studio`, exposing `hero.studio` and its complete dependency closure as embedded packages, and SHALL delegate voxel bake/interpretation to that provider. Provider validation SHALL use current files plus the semantic workflow fingerprint without Git or version-control history. Package-root relocation alone SHALL NOT invalidate existing workflow evidence.

#### Scenario: Pinned provider is available
- **WHEN** preview refresh finds the repository-owned Hero Studio provider and its declared Hero.Voxel workflow fingerprint matches the current provider workflow file
- **THEN** Unity loads the complete compatibility package closure from that provider and bakes the unit's current publication-validated generated geometry and animation artifacts through its canonical Hero.Voxel APIs

#### Scenario: Repository-owned provider is available
- **WHEN** the provider files required by the lock are present under `Dependencies/hero-studio`
- **THEN** bootstrap exposes `hero.studio` and every required `hero.studio.*` transitive package as embedded package junctions
- **AND** those junctions point directly at the matching package roots in the pinned provider
- **AND** bootstrap does not copy or replace provider package source

#### Scenario: Package closure changes at the pinned provider
- **WHEN** the `hero.studio` aggregate gains or loses Hero Studio package dependencies
- **THEN** repeated bootstrap converges the embedded package junction set to the current dependency closure
- **AND** a stale generated Hero Studio junction outside that closure is removed
- **AND** a real non-link package directory is never deleted or replaced

#### Scenario: Hero.Voxel moves between Hero Studio package roots
- **WHEN** the provider only relocates Hero.Voxel from the former aggregate path to the `hero.studio.voxel` package without changing workflow behavior
- **THEN** provider workflow fingerprint validation preserves the existing semantic lock identity
- **AND** active Tool resolution uses the new physical package path

#### Scenario: Provider is missing or contract-incompatible
- **WHEN** the Hero Studio provider files are missing, the compatibility package graph is invalid, or the declared workflow fingerprint does not match the current provider workflow
- **THEN** preview refresh fails before baking or presenting new results

#### Scenario: Git is unavailable
- **WHEN** Git is not installed, is absent from `PATH`, or the working directory has no available version-control metadata
- **THEN** provider resolution, preview-plan, bootstrap verification, and preview refresh continue from repository files and declared fingerprints without invoking Git

#### Scenario: Full provider requires its declared render pipeline
- **WHEN** the resolved Hero Studio compatibility package closure declares and uses its supported render pipeline
- **THEN** the preview project configures that render pipeline rather than patching or replacing provider-owned preview shaders

### Requirement: Store source remains authoritative
The preview workspace SHALL derive selected assets and bake inputs from current authoritative Store publication state. It SHALL consume publication-validated model-local Generated artifacts in place and SHALL NOT require copied Unity-side authoring source, consumer-export packages, alternate identity records, or preview-time source regeneration.

#### Scenario: Published source is outside the Unity project
- **WHEN** a published asset has current generated Hero.Voxel geometry and optional animation under its model-local `Generated/` directory
- **THEN** preview baking reads those publication-validated generated artifacts in place and writes only derived Unity outputs inside the preview project

#### Scenario: Consumer export also exists
- **WHEN** the same published asset has been exported for a game consumer
- **THEN** preview continues to consume Store publication state directly and does not treat the consumer package as preview authority

#### Scenario: Preview outputs are deleted
- **WHEN** baked Unity preview outputs are removed while Store sources and generated publication inputs remain intact
- **THEN** the preview can reconstruct them without changing Store publication, Source authority, Generated authority, or consumer exports

### Requirement: Canonical scene shows all published units in a grid
The canonical preview scene SHALL display every unit selected by the current preview refresh in one deterministic, non-overlapping grid while preserving each baked unit's authored world scale.

#### Scenario: Preview contains multiple units
- **WHEN** preview refresh completes with two or more published units
- **THEN** the scene contains one visible grid entry per unit in deterministic identity order with sufficient shared spacing to prevent entries from overlapping

#### Scenario: Avatars and equipment are both published
- **WHEN** the current published set includes both avatars and equipment
- **THEN** both kinds appear together in the canonical scene grid rather than requiring separate scenes

#### Scenario: Units have different authored sizes
- **WHEN** baked units have different world-space bounds
- **THEN** grid layout preserves their baked scale instead of independently normalizing each unit to the same visual size

### Requirement: Grid refresh removes stale preview entries
The canonical grid SHALL be reconstructed from the current preview unit set so saved or previously generated preview state cannot leave retired, unpublished, or removed units visible as current content.

#### Scenario: Published set changes
- **WHEN** a previously previewed unit is no longer published or a newly published unit is added
- **THEN** the next preview refresh removes the stale entry and adds the new entry so the grid exactly matches the current published set

#### Scenario: No units are published
- **WHEN** preview refresh finds no currently published units
- **THEN** the canonical scene contains no generated unit entries and reports the empty preview state

### Requirement: Baked preview assets are derived workspace state
Unity assembly assets, animation assets, captures, and generated grid objects SHALL be treated as disposable preview state and SHALL NOT become voxel-store authoring, publication, or compatibility authority.

#### Scenario: Derived bake differs after source change
- **WHEN** authoritative source changes and preview refresh produces different baked assets
- **THEN** the new derived preview replaces the old preview without requiring an asset identity migration

#### Scenario: Repository is checked out on another machine
- **WHEN** another machine resolves the pinned provider and rebuilds the preview workspace
- **THEN** machine-local baked outputs can be recreated without relying on committed Unity bake artifacts or developer-local paths

### Requirement: Preview remains Editor-only
Bake/discovery orchestration, validation, provider inspection integration, and capture proof SHALL remain Editor-owned and non-authoritative. The unified Voxel Preview MAY additionally run as an explicitly launched review Player with Grid and Focus modes over derived baked content, but SHALL NOT introduce production-game runtime authority, gameplay semantics, or persistent Store state.

#### Scenario: Developer inspects a baked unit
- **WHEN** a developer selects or previews a baked assembly or animation directly outside the unified runtime preview
- **THEN** existing Hero.Voxel Editor preview and Scene Debug behavior can be used without adding gameplay semantics or store-owned production runtime authority

#### Scenario: Grid is generated
- **WHEN** the unified preview realizes Grid mode during Play Mode
- **THEN** its provider runtime objects remain disposable review state and are not treated as production runtime content or serialized scene authority

#### Scenario: Proof requires Play Mode execution
- **WHEN** a registered capture scenario or the unified preview enters Play Mode to exercise the real provider runtime
- **THEN** Editor or capture orchestration drives Hero Studio directly and does not depend on Voxel Preview application state as proof authority

#### Scenario: Focused reviewer is built
- **WHEN** an explicit Voxel Preview Player build is requested
- **THEN** the resulting Player contains only review-time Grid/Focus behavior over derived preview content and does not become a production game runtime, Store authority, or implicit output of ordinary preview/proof flows

### Requirement: Canonical preview opens in Grid mode and drills into Focus
The canonical Voxel Preview SHALL open in Grid mode by default, present all current published models for comparison, and allow a selected rendered model to become the Focus-mode subject without launching a second preview application.

#### Scenario: Developer opens the canonical preview
- **WHEN** the canonical preview is launched from current published state
- **THEN** one runtime preview world opens in Grid mode with all current published models arranged deterministically

#### Scenario: Rendered model is selected
- **WHEN** the user selects a visible grid model through provider-backed runtime hit testing or provider inspection
- **THEN** that model becomes the preview's selected model without adding a collider or serialized selection-host object

#### Scenario: Selected model is activated
- **WHEN** the user double-clicks, double-taps, or invokes Focus for the selected model
- **THEN** the same preview application enters Focus mode for that model rather than opening a separate reviewer scene

### Requirement: Grid uses the canonical runtime preview camera and environment
Grid mode SHALL render through the same runtime camera, ground, lighting, shadow, background, and spatial-reference conventions used by Focus mode while fitting the combined model bounds rather than any stage or overlay geometry.

#### Scenario: Grid is fitted
- **WHEN** Grid mode is created or explicitly fitted
- **THEN** camera framing is derived from the combined model bounds and excludes game-stage, lighting-helper, and reference-overlay geometry

#### Scenario: Grid is reviewed on device
- **WHEN** the same preview runs in an explicitly built Player
- **THEN** Grid uses the same runtime camera interaction model and visual environment as Editor Play Mode rather than depending on Scene View

### Requirement: Canonical interactive grid runs through Play Mode Hero.Voxel runtime
The canonical all-model Grid mode SHALL realize current baked content through pinned Hero.Voxel render and Actor runtime in the unified Voxel Preview, use the shared runtime camera/environment, and retain provider-owned runtime inspection for animation controls instead of rebuilding the grid through Scene Debug.

#### Scenario: Developer refreshes the interactive grid
- **WHEN** Voxel Store/Refresh Preview Grid completes baking from current published state
- **THEN** the unified preview opens its disposable shell, enters Play Mode in Grid mode, and realizes the grid through a provider VoxelRenderWorld

#### Scenario: Avatar entry carries equipment
- **WHEN** an avatar grid entry is assigned deterministic carried equipment
- **THEN** the avatar and equipment are composed through one existing VoxelActorInstance using the authored avatar socket and equipment Mount frame

#### Scenario: Developer selects a runtime grid host
- **WHEN** a developer previously relied on a per-model hierarchy selection host
- **THEN** Grid contains no such host and rendered-model selection uses the live provider render world or provider Inspector

#### Scenario: Developer selects a rendered grid model
- **WHEN** a developer picks or browses an avatar, carried equipment, or standalone equipment
- **THEN** provider-backed selection identifies the real render instance and the grid owner preserves its model identity for inspection or Focus transition without a store-owned playback abstraction

#### Scenario: Play Mode ends
- **WHEN** the Editor leaves Play Mode
- **THEN** runtime preview instances and actors are disposed and preview authority is revoked without being serialized as current preview or store authority

#### Scenario: Required provider inspection capability is unavailable
- **WHEN** the pinned Hero Studio provider cannot supply required Play Mode rendering, inspection, or runtime hit-testing behavior
- **THEN** canonical preview launch fails clearly rather than restoring selection hosts, colliders, or Scene Debug as a second grid runtime

### Requirement: Preview proves canonical equipment frame behavior
The Unity preview SHALL preserve the shared canonical Unity model frame (+X Right, +Y Up, -Z Forward) through authored socket-to-Mount binding. It SHALL expose incorrectly authored model orientation rather than applying pair-specific corrective transforms.

#### Scenario: Canonical equipment frame composes correctly
- **WHEN** a published equipment asset is placed against the required authored socket evidence set
- **THEN** its derived Unity presentation follows the provider's socket-to-bind-anchor transform and evidence identifies the evaluated placement and forward direction

#### Scenario: Composition needs a pair-specific correction
- **WHEN** the preview would require an avatar/equipment-specific correction to look acceptable
- **THEN** proof reports the composition as failing rather than persisting the correction as preview or store authority

### Requirement: Preview captures dense deterministic presentation trajectories
The preview proof workflow SHALL support deterministic temporal sampling of independently declared model trajectories at enough ordered times and views to reveal discontinuities, reversals, hidden equipment, weak body motion, and attachment separation.

#### Scenario: Presentation motion is evaluated
- **WHEN** a presentation proof is captured for a body or equipment motion
- **THEN** the preview emits ordered samples covering the declared model-local trajectory states from deterministic views

#### Scenario: Key poses hide a trajectory defect
- **WHEN** sparse key-pose samples appear acceptable but intermediate temporal samples reveal a discontinuity or reversal
- **THEN** the dense capture evidence remains available to classify the presentation as visually failing

### Requirement: WalkForward follows a Crossy Road-style hop grammar
Grounded, heavy, agile and grounded caster avatars SHALL use profile-appropriate readable launch, apex, landing and recovery in WalkForward. Floating and winged profiles SHALL use Glide and Fly respectively instead of a compulsory hop.

#### Scenario: WalkForward presentation is played
- **WHEN** the preview plays WalkForward on an applicable grounded body
- **THEN** its authored motion presents a coherent profile-specific hop and equipment playback stays independently selected

#### Scenario: Gallery demonstrates forward travel
- **WHEN** the preview visualizes a logical forward step or aerial travel
- **THEN** preview-only root motion can show canonical Forward without turning model tracks into movement authority

#### Scenario: A floating or winged avatar is reviewed
- **WHEN** the profile declares Glide or Fly
- **THEN** proof shows its own movement language rather than requiring WalkForward

### Requirement: Attack and hit respect canonical forward direction
Authored body and equipment Attack/Hit motions SHALL use semantic Forward rather than raw axis guesses, but playing one model's Attack/Hit SHALL NOT implicitly command another model.

#### Scenario: Attack is played
- **WHEN** the preview independently plays Attack on the body
- **THEN** the authored body clip performs its semantic-forward trajectory while equipment tracks keep their independently selected state

#### Scenario: Equipment Attack is played
- **WHEN** the preview independently plays Attack on a weapon
- **THEN** that weapon performs its semantic-forward authored motion while body playback remains unchanged

#### Scenario: Hit is played
- **WHEN** the preview independently plays Hit on the body
- **THEN** the authored body clip recoils opposite semantic Forward without implicitly changing equipment tracks

### Requirement: Pose verification uses registered provider-attested Game View capture
Canonical pose proof SHALL run through `tools/capture-game-view.ps1`, backed by a preview-owned schema-v2 registry and graphical `Capture.Editor` runner. Accepted images SHALL use `Hero.Consumer.Editor.GameViewCapture` and current provider attestation under `Library/Capture/**`; direct camera/RenderTexture output is diagnostic only.

#### Scenario: Pose capture scenario is discovered
- **WHEN** Store pose visual verification is requested
- **THEN** the launcher resolves the declared `pose-gallery` scenario from schema-v2 registry metadata rather than requiring the caller to know a runner or output path

#### Scenario: Caller uses only the repository command
- **WHEN** automated verification needs pose captures
- **THEN** the caller SHALL NOT need to invoke Unity `-executeMethod`, know the fully-qualified runner class, hard-code the output directory, or operate Editor menus/buttons

#### Scenario: Pose capture is invoked by command
- **WHEN** an agent or developer runs `tools/capture-game-view.ps1 -Scenario pose-gallery`
- **THEN** the command resolves the preview workspace and registry, launches an owned graphical Editor, requires current provider attestation, rejects stale output, and reports current capture artifacts plus `CAPTURE_ATTESTED`

#### Scenario: Play Mode reload occurs
- **WHEN** the registered `Capture.Editor` pose runner enters Play Mode and Unity reloads the domain
- **THEN** capture state survives and resumes against the live pose proof without manual Play/menu interaction

#### Scenario: Declared pose is captured
- **WHEN** any declared pose family or take requires visual proof
- **THEN** the runner drives the same independent provider model-track path used by interactive playback to declared deterministic checkpoints before Game View capture

#### Scenario: Pose translation must be visible in pixels
- **WHEN** a captured pose translates along semantic Forward or opposite Forward
- **THEN** the runner uses an evidence-only oblique Game View camera around the runtime bounds so the translation has a visible screen-space component without changing ordinary reviewer camera authority

#### Scenario: Pose capture completes
- **WHEN** all declared checkpoints have been acquired
- **THEN** the runner resets preview track state, exits Play Mode cleanly, clears persisted capture state, exits the owned Editor with success, and reports success only after validating current provider attestation and readable PNGs

#### Scenario: Capture pixels are reviewed
- **WHEN** the shared capture contract reports `CAPTURE_ATTESTED`
- **THEN** that result proves only current graphical Game View acquisition and file integrity; agent or human inspection remains responsible for judging pose quality

### Requirement: Preview composes equipment from baked socket frames
The Unity preview SHALL resolve carried equipment from the selected avatar equipment socket and the equipment's baked Mount socket. When published equipment exists, every avatar entry in the canonical Editor grid SHALL visibly include deterministic carried equipment while published equipment remains independently visible in its own grid entries.

#### Scenario: Equipment is attached in the canonical grid
- **WHEN** the canonical Editor grid contains published avatars and equipment
- **THEN** it resolves a compatible `Equip.<Capability>.<Side>.<Instance>` socket and aligns the equipment's `Mount` frame without a Body-ratio placement offset

#### Scenario: Avatar remains visibly armed
- **WHEN** at least one published equipment model is available
- **THEN** every avatar grid entry carries one deterministic right-hand equipment model, and when at least two equipment models are available it also carries a deterministic left-hand equipment model, while standalone equipment entries remain present

#### Scenario: Attachment cannot be solved
- **WHEN** required socket/Mount data is missing, singular, or requires pair-specific correction
- **THEN** preview composition fails visibly instead of falling back to the prior Body-ratio path

### Requirement: Preview presents authored poses for every composed model
The interactive preview SHALL expose the exact Store-authored pose inventory for each pose-authored model through its associated Hero.Voxel baked animation asset and independent provider track. Static models SHALL remain reviewable without pose inventory or animation backing. Store-facing pose labels remain presentation authority while provider animation assets/tracks remain implementation detail.

#### Scenario: Composed models expose independent poses
- **WHEN** two composed pose-authored models have current baked provider animation assets for their published poses
- **THEN** preview exposes each model's exact pose inventory on its own provider track for independent inspection

#### Scenario: Required provider animation backing is unavailable
- **WHEN** a pose-authored model is selected for pose review but its current baked provider animation asset cannot be resolved
- **THEN** pose review fails for that model instead of synthesizing poses or creating a Store-owned playback implementation

#### Scenario: Static model is selected
- **WHEN** a model intentionally publishes with no pose profile
- **THEN** preview treats it as static and does not fail solely because no animation asset or pose inventory exists

### Requirement: Canonical proof covers pose-authored attachment release and return
Provider-attested proof SHALL demonstrate an attached model pose with an authored reference-release interval and, when the pose returns to the live reference, a continuous return interval. The proof subject SHALL be selected from applicable attached-model pose data rather than from weapon-specific names or a hard-coded equipment action.

#### Scenario: Attached model releases from a moving reference
- **WHEN** a selected attached-model pose reduces reference influence while its parent attachment reference moves
- **THEN** ordered checkpoints show the model continuing on its pose-authored basis without changing logical binding identity

#### Scenario: Attached model returns continuously
- **WHEN** the same pose raises reference influence back toward 1 after the parent reference has moved
- **THEN** ordered checkpoints show continuous convergence toward the current reference rather than a terminal snap

#### Scenario: Proof subject is not selected by weapon semantics
- **WHEN** multiple attached models or pose families can demonstrate release/return
- **THEN** the proof chooses from explicit pose/reference-influence data and does not require a weapon class or gameplay-oriented identifier

### Requirement: Graphical capture proves pose-family take coverage
Canonical graphical capture SHALL exercise every authored pose family and required named take from the current pose-profile plan using deterministic ordered checkpoints, exact take identities, and explicit family membership.

#### Scenario: Looping pose takes are captured
- **WHEN** a looping pose family is reviewed
- **THEN** attested ordered views cover its visible named takes, intermediate trajectory, and loop seam

#### Scenario: Non-looping pose takes are captured
- **WHEN** a non-looping pose family is reviewed
- **THEN** attested views cover meaningful anticipation, action, recovery, or terminal hold as applicable to each required named take

#### Scenario: Dotted pose family variant is captured
- **WHEN** a model publishes family `Thrust` with take `Thrust.Forward` and a proof case selects it
- **THEN** the exact authored pose is sampled and its family association comes from explicit metadata rather than parsing `Forward`

### Requirement: Preview verification covers required named-pose availability
Preview SHALL consume Tool-resolved explicit family/take coverage and loop policy for every pose-authored model. Each baked asset in a proof plan SHALL contain every exact required descriptive take name assigned to its family; static models SHALL have no fabricated pose-coverage requirement.

#### Scenario: All baked models satisfy required named poses
- **WHEN** the published grid or a candidate proof plan is baked
- **THEN** each pose-authored model reports its exact required family/take inventory and loop settings while each static model reports no pose requirement

#### Scenario: One baked model loses a required named pose
- **WHEN** a required descriptive take is absent from a pose-authored model's baked animation asset
- **THEN** validation fails with the asset, family, and missing exact pose name without inventing an ordinal or fallback alias

#### Scenario: Graphical integration proof runs
- **WHEN** graphical capture executes after applicable named-pose coverage passes
- **THEN** it proves current authored content through the existing provider path, not a duplicate lifecycle proof

#### Scenario: Static model participates in general preview capture
- **WHEN** graphical preview/capture includes a static model
- **THEN** capture may prove its current rendered assembly, orientation, scale, lighting, and spatial presentation without requiring pose-family checkpoints

### Requirement: Preview proof demonstrates pose-authored attachment spatial variants
Canonical proof SHALL include applicable attached-model content whose baseline and variant poses produce observably different authored spatial trajectories without a Store-owned placement mode or weapon-specific state machine.

#### Scenario: Attached idle-like pose remains reference-relative
- **WHEN** an attached model pose keeps reference influence at 1
- **THEN** provider-backed preview shows its authored local pose relative to the current attachment reference

#### Scenario: Attached active pose uses authored spatial motion
- **WHEN** an attached model pose contains finite authored position or rotation tracks and is sampled at declared checkpoints
- **THEN** provider-backed evaluation shows the pose-authored trajectory without inferring a body reaction or gameplay event

#### Scenario: Variant pose is spatially distinct
- **WHEN** a variant take is sampled at the same normalized checkpoint as its family baseline
- **THEN** the visible trajectory remains observably distinct while using the same generic attachment/reference contract

### Requirement: Preview proof exposes no voxel-store runtime surface
The Unity preview SHALL NOT publish a reusable voxel-store runtime API, voxel runtime model, gameplay playback abstraction, actor/presenter wrapper, streaming abstraction, pool, or duplicated model-frame/motion convention. A private runtime assembly MAY exist only to host the unified Voxel Preview application and SHALL consume pinned Hero Studio capabilities directly.

#### Scenario: Preview assemblies are inspected
- **WHEN** the Unity preview project is refreshed after this change
- **THEN** any non-Editor voxel-store assembly is limited to the unified review application and exposes no reusable game/client voxel API or alternate provider abstraction

#### Scenario: A proof needs voxel execution
- **WHEN** a store-specific proof needs rendering, animation, actor composition, attachment mutation, streaming, pooling, or picking
- **THEN** the proof consumes the pinned Hero Studio capability directly instead of using the Voxel Preview runtime as a reusable proof/provider abstraction

#### Scenario: Reviewer needs voxel execution
- **WHEN** Grid or Focus presents, animates, or selects voxel content
- **THEN** the preview invokes pinned Hero Studio public runtime surfaces directly and owns only transient review selection, layout, sequencing, UI, camera composition, and mode state

### Requirement: Preview gallery discovery remains Editor-owned
The preview gallery SHALL discover current baked catalog assets and construct deterministic review layouts through Editor-only orchestration without requiring runtime components to retain model identity, composition state, or playback state.

#### Scenario: Imported baked model is discovered
- **WHEN** a baked assembly exists under the preview baked catalog tree
- **THEN** Editor discovery derives its catalog/model identity and includes it in review without adding a runtime registration layer

#### Scenario: Gallery is refreshed
- **WHEN** the current published/baked set changes
- **THEN** Editor orchestration rebuilds the generated review state from current data without relying on serialized runtime wrapper state from the previous gallery

### Requirement: Store proof consumes Hero Studio directly
Store-specific composition and capture SHALL operate directly on pinned Hero Studio public render, Actor, animation, pose-orchestration, and Editor-preview capabilities. Voxel-store SHALL supply only proof-case content choices, socket/anchor names, explicit pose selections or pose plans, phases, layout, checkpoints, and visual acceptance rules.

#### Scenario: Avatar equipment proof is composed
- **WHEN** capture composes a published avatar with equipment and supplies a multi-track pose plan
- **THEN** Hero Studio owns render instances, actor bindings, pose-plan execution, animation tracks, attachment composition, and bounds while voxel-store owns only the selected store assets and proof inputs

#### Scenario: Provider behavior is already covered upstream
- **WHEN** a proof would only restate pose-plan resolution, track lifecycle, handle staleness, pool reuse, warm reacquire, or mutable-topology semantics already owned by Hero Studio
- **THEN** voxel-store does not add or retain a separate behavioral implementation for that provider mechanism

### Requirement: Baked animation inspection uses provider Editor capability
Interactive animation inspection SHALL use provider-owned model tracks and the baked descriptive named-pose inventory. The reviewer SHALL group takes by explicit Store family metadata and sequence exact Tool-planned names without defining a second motion vocabulary or inferring family from clip-name syntax.

#### Scenario: Developer inspects authored variants
- **WHEN** a realized grid model's baked animation contains multiple descriptive takes in one explicit family
- **THEN** provider runtime inspection exposes the exact authored clip names and supports selecting or scrubbing them through its canonical track

#### Scenario: Developer inspects a baked asset directly in Edit Mode
- **WHEN** a developer opens a baked assembly or animation outside the canonical runtime grid
- **THEN** existing Hero.Voxel asset Inspector or Scene Debug behavior remains available as separate provider tooling

#### Scenario: Baked clip inventory changes
- **WHEN** rebaking adds, removes, or renames an authored take
- **THEN** provider runtime inspection and the focused reviewer reflect the current Tool-planned named-pose inventory without local alias or semantic resolution

#### Scenario: Focused reviewer advances a clip
- **WHEN** manual navigation or autoplay selects the next exact planned named take
- **THEN** the reviewer switches the current provider model track to that authored clip and does not synthesize, rename, or reinterpret its motion semantics

### Requirement: Preview consumes provider attachment composition directly
Store-specific avatar/equipment proof SHALL use pinned Hero Studio attachment composition directly and SHALL NOT insert a voxel-store runtime owner or mirrored composition state between proof inputs and provider objects.

#### Scenario: Avatar equipment proof is composed
- **WHEN** a proof composes a Body with one or more equipment assets
- **THEN** Hero Studio owns root/attachment bindings, model tracks, reference-influence composition, refresh/reset, and bounds while voxel-store supplies only selected assets, socket/anchor names, and exact proof clips/phases

#### Scenario: Provider capability is unavailable
- **WHEN** the pinned Hero Studio revision lacks a capability required by an existing proof
- **THEN** the proof fails clearly or is redesigned around available provider behavior rather than restoring, copying, or locally emulating the missing runtime abstraction

### Requirement: Preview proof retains only content selection
The preview SHALL own only proof-case choices such as asset, socket, exact descriptive pose name, explicit pose candidate list, target binding, phase, and acceptance checkpoint. Pose-plan execution and model-local playback semantics SHALL remain provider-owned, and voxel-store SHALL NOT maintain a second motion vocabulary, pose resolver, or orchestration engine.

#### Scenario: Proof selects a side-qualified clip
- **WHEN** a capture case selects authored pose `Commit.Left`
- **THEN** that exact baked pose name is requested for the selected model without a voxel-store alias builder or actor-wide animation state

#### Scenario: The same equipment asset is inspected twice
- **WHEN** two proof placements use one equipment asset with different pose names or phases
- **THEN** the provider instances remain independent while voxel-store retains only the two proof-case selections

#### Scenario: Required authored clip is missing
- **WHEN** a proof plan requires a pose name that is absent from the selected baked animation asset
- **THEN** preview validation identifies the model and missing pose without procedural fallback or local semantic substitution

### Requirement: Graphical capture proves store content composition
Canonical composed-animation capture SHALL demonstrate explicit provider-executed pose plans, independently owned root/attachment playback, descriptive model-local named poses, and valid attachment composition through pinned provider-attested pixels.

#### Scenario: Mixed motions are captured
- **WHEN** a proof plan requests body `Commit.Left` and active equipment `Sweep.Horizontal`
- **THEN** capture shows both authored poses composed on the same actor without either model inheriting the other's pose name or playback state

#### Scenario: Independent phases are captured
- **WHEN** root and attachment poses started by one plan are later sampled at different normalized phases
- **THEN** attested pixels preserve the requested independent phases and valid composition without a shared animation clock

#### Scenario: Separate Death clips are captured
- **WHEN** a proof plan explicitly selects body `Fall.Backward` and equipment `Drop.Tumble`
- **THEN** attested pixels demonstrate the two model-local terminal motions without requiring shared Death, Drop, numbering, or synchronization semantics

### Requirement: Equipment-only pose plans preserve unrelated tracks
A composed proof SHALL be able to target an attachment without requiring a root pose or commands for other attachments.

#### Scenario: Equipment-only action preserves body
- **WHEN** a proof plan targets only an attachment pose while the body already has a selected pose
- **THEN** capture shows the attachment action while body playback remains unchanged

### Requirement: Authoring candidate preview precedes publication
An explicit candidate proof plan SHALL accept only named assets with current upstream authority, valid profile/source and matching generated artifacts, while allowing pending proof, seal or compatibility gates. Ordinary preview SHALL remain published-only; candidate proof SHALL NOT mark assets published.

#### Scenario: Animation edit invalidates a proof seal
- **WHEN** the selected asset has valid current source and generation but stale visual evidence
- **THEN** candidate capture can bake and inspect it before resealing

#### Scenario: Candidate has invalid upstream evidence
- **WHEN** a candidate fails reference, applicable density, source or profile validation
- **THEN** candidate proof fails with that gate rather than bypassing it

#### Scenario: Candidate pair composition is required
- **WHEN** a named candidate needs a compatible peer
- **THEN** capture can use a valid published peer or separately validated named candidate without publishing either

### Requirement: Visual motion review covers all declared takes
Current provider-attested ordered captures SHALL cover every authored take of each selected model, standalone and composed as applicable, with adequate views and checkpoints for readable weight, trajectory, orientation, seam or terminal rest and reference release/return.

#### Scenario: Capture succeeds without visual review
- **WHEN** all checkpoints are acquired but no current per-asset review accepts the motion
- **THEN** the asset remains blocked at its proof gate

#### Scenario: A variant differs only by timing
- **WHEN** review reveals repeated choreography despite different clip durations or angles
- **THEN** that take must be repaired before acceptance

### Requirement: Pose-family review compares a complete pose family
The preview SHALL compare all required descriptive named takes of one explicit pose family on the same model with consistent viewing conditions and synchronized start. Review SHALL support real-time playback and ordered normalized-phase comparison without requiring identical durations or ordinal variant names.

#### Scenario: Reviewer selects a pose family
- **WHEN** an explicit candidate or published model and pose family are selected
- **THEN** comparison shows the exact required named takes with readable labels, comparable camera/scale, and independent authored durations and loop policy

#### Scenario: Reviewer examines pose timing
- **WHEN** the reviewer starts playback or requests a normalized-phase checkpoint
- **THEN** provider tracks display the selected named poses in real time or at corresponding normalized phases without time-stretching real-time playback

#### Scenario: Attached pose is reviewed in context
- **WHEN** a pose uses attachment-reference release or return
- **THEN** comparison includes composed evidence against an independently moving parent reference as well as standalone views when applicable

### Requirement: Comparative pose evidence supports artistic approval
Reusable pose and per-asset review SHALL inspect current provider-attested ordered multi-view evidence covering meaningful pose phases, loop closure or terminal holds, and attachment release/return when applicable. Approval SHALL explicitly assess individual take quality and required pairwise choreographic distinction.

#### Scenario: Candidate reusable poses are not yet approved
- **WHEN** a representative model is selected for reusable pose development and current upstream/source/generated inputs are valid
- **THEN** candidate review can compare provisional poses without conferring reusable-pose approval or publication

#### Scenario: Similar pose takes have valid captures
- **WHEN** attested images exist but reviewed takes are visually repetitive or physically inappropriate
- **THEN** review fails and the affected reusable pose or model-local override is corrected before acceptance

### Requirement: Preview supports static general models without fabricated animation
The canonical preview SHALL render a published general model from its current baked assembly even when that model intentionally has no pose profile or baked animation asset. Static review SHALL not synthesize an Idle clip, pose inventory, mounted context, or Store-owned playback state.

#### Scenario: Static building appears in Grid
- **WHEN** a published building model has a current baked assembly and no pose profile
- **THEN** Grid includes the building at authored world scale and treats it as a static review subject without requiring an animation asset

#### Scenario: Static model enters Focus
- **WHEN** a static general model is selected and Focus is activated
- **THEN** Focus presents the assembly with normal camera, ground, lighting, measurements, and spatial reference while pose controls have no fabricated pose state

#### Scenario: Static model has no attachment interfaces
- **WHEN** a static model exposes no compatible socket/anchor interface
- **THEN** preview presents it in isolated model context and does not invent holder, mounted equipment, or attachment composition

### Requirement: Preview contexts derive from model capabilities
Preview composition/context choices SHALL derive from current model interfaces and pose/static capabilities rather than a mandatory avatar/equipment enum. Legacy avatar/equipment mounted/isolated behavior SHALL remain available through their current physical interfaces.

#### Scenario: Legacy avatar is previewed
- **WHEN** an existing published avatar has compatible equipment sockets and current equipment exists
- **THEN** preview may retain deterministic composed equipment presentation using current provider attachment composition

#### Scenario: General model has only static capability
- **WHEN** a general model exposes no pose authority and no compatible attachment interface
- **THEN** preview offers only its isolated static presentation rather than avatar/equipment-specific context controls

#### Scenario: General attachable model is previewed
- **WHEN** a general model exposes compatible physical interfaces
- **THEN** any composed preview uses those interfaces explicitly and does not infer composition from morphology, collection, or game role

### Requirement: Preview consumes provider-owned root-part references directly
Store-specific composed preview SHALL use the pinned Hero Studio Composite owned-part-reference capability directly and SHALL keep voxel-store limited to selected content identities and authored frame names.

#### Scenario: Preview composes a referenced root-owned hand
- **WHEN** a proof attaches compatible child content to a root socket whose derived plan includes an owned-part reference
- **THEN** the preview establishes the provider attachment and root-part reference from the exact planned frames
- **AND** voxel-store does not create a second hand model, reference graph, transform follower, or gameplay-semantic runtime layer

#### Scenario: Provider revision lacks the capability
- **WHEN** the pinned Hero Studio revision cannot establish the required owned-part reference
- **THEN** preview/proof fails clearly rather than locally emulating the missing provider behavior

### Requirement: Preview proof covers owned-part follow and release-return composition
Canonical composed proof SHALL demonstrate that a root-owned referenced part follows the final provider-composed attachment target, including attachment reference-influence release and return when applicable.

#### Scenario: Attached content remains reference-relative
- **WHEN** the selected child pose keeps reference influence at `1`
- **THEN** attested preview shows the referenced root-owned part following the child's exact target socket while retaining the root model's own animation ownership

#### Scenario: Attached content releases from the body socket reference
- **WHEN** a selected child pose lowers its authored reference influence and its final visual basis departs from the root attachment socket
- **THEN** attested preview shows the referenced root-owned part following the child's final target socket rather than remaining fixed to the authored Body hierarchy

#### Scenario: Attached content returns to the live reference
- **WHEN** the child pose returns its authored reference influence toward `1`
- **THEN** the referenced root-owned part returns continuously with the child without detach/reattach or pair-specific correction

### Requirement: Preview proof restores authored hierarchy when referenced content is removed
Canonical proof SHALL demonstrate that removing referenced socket content ends the external reference and restores the root-owned part to its authored hierarchy.

#### Scenario: Referenced child is detached
- **WHEN** a composed proof detaches the child currently targeted by an owned-part reference
- **THEN** the referenced part resumes authored root-model hierarchy evaluation
- **AND** root model identity, root animation track, and unrelated attachments remain current

### Requirement: Preview validation rejects unresolved owned-part reference frames
Preview preparation SHALL consume only Tool-resolved owned-part references whose root part, part anchor, attachment target, and exact target socket are valid current inputs.

#### Scenario: Derived plan contains an invalid reference
- **WHEN** a preview/capture plan would reference a missing root part, part anchor, attachment target, or target socket
- **THEN** preparation or provider composition fails with the affected model/frame identity before provider-attested proof is accepted
