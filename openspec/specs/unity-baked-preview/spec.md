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
The preview workspace SHALL consume the complete repository-owned `hero.studio` Unity package at `Dependencies/hero-studio` as one whole embedded package and SHALL use that provider for assembly baking, animation baking, and baked-asset interpretation without creating a selective Hero.Voxel package projection or parallel voxel implementation. Provider execution SHALL validate current files and the declared workflow fingerprint without invoking Git or inspecting version-control history.

#### Scenario: Pinned provider is available
- **WHEN** preview refresh finds the repository-owned Hero Studio provider and its declared Hero.Voxel workflow fingerprint matches the current provider workflow file
- **THEN** Unity loads the complete `hero.studio` package from that submodule and bakes the unit's current publication-validated generated geometry and animation artifacts through its canonical Hero.Voxel APIs

#### Scenario: Repository-owned provider is available
- **WHEN** the provider files required by the lock are present under `Dependencies/hero-studio`
- **THEN** bootstrap exposes the complete `hero.studio` package as one embedded package junction and does not select, copy, or replace individual Hero Studio modules

#### Scenario: Provider is missing or contract-incompatible
- **WHEN** the Hero Studio provider files are missing or the declared workflow fingerprint does not match the current provider workflow
- **THEN** preview refresh fails before baking or presenting new results

#### Scenario: Git is unavailable
- **WHEN** Git is not installed, is absent from `PATH`, or the working directory has no available version-control metadata
- **THEN** provider resolution, preview-plan, bootstrap verification, and preview refresh continue from repository files and declared fingerprints without invoking Git

#### Scenario: Full provider requires its declared render pipeline
- **WHEN** the complete Hero Studio Unity package declares and uses its supported render pipeline
- **THEN** the preview project configures that render pipeline rather than patching or replacing provider-owned preview shaders

### Requirement: Store source remains authoritative
The preview workspace SHALL derive selected assets and their generated bake inputs from current authoritative store publication state and SHALL NOT require a copied Unity-side authoring source, alternate identity record, or preview-time source regeneration.

#### Scenario: Published source is outside the Unity project
- **WHEN** a published asset has current generated Hero.Voxel geometry/animation artifacts beside its authoritative source under voxel-store `Assets/**/Source/**`
- **THEN** preview baking reads those publication-validated generated artifacts in place and writes only derived Unity outputs inside the preview project

#### Scenario: Preview outputs are deleted
- **WHEN** baked Unity preview outputs are removed while store sources remain intact
- **THEN** the preview can reconstruct them without changing store publication or source authority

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
The canonical all-model grid, bake/discovery orchestration, validation, and capture proof SHALL remain Editor-owned and non-authoritative. The preview project MAY additionally host an explicitly launched focused reviewer Player that consumes derived baked content for human inspection, but SHALL NOT introduce production-game runtime authority, gameplay semantics, or persistent Store state.

#### Scenario: Developer inspects a baked unit
- **WHEN** a developer selects or previews a baked assembly or animation directly outside the runtime grid
- **THEN** existing Hero.Voxel Editor preview and Scene Debug behavior can be used without adding gameplay semantics or store-owned production runtime authority

#### Scenario: Grid is generated
- **WHEN** the all-units grid is realized during Play Mode
- **THEN** its provider runtime objects remain disposable Editor review state and are not treated as production runtime content or serialized scene authority

#### Scenario: Proof requires Play Mode execution
- **WHEN** a registered capture scenario or the canonical interactive grid enters Play Mode to exercise the real provider runtime
- **THEN** Editor or capture orchestration drives Hero Studio directly and does not depend on the focused reviewer runtime as proof authority

#### Scenario: Focused reviewer is built
- **WHEN** an explicit reviewer Player build is requested
- **THEN** the resulting Player contains only review-time runtime behavior over derived preview content and does not become a production game runtime, Store authority, or implicit output of ordinary preview/proof flows

### Requirement: Canonical interactive grid runs through Play Mode Hero.Voxel runtime
The canonical all-model interactive grid SHALL realize current baked content during Unity Play Mode through the pinned Hero.Voxel render and Actor runtime, and SHALL use provider-owned runtime inspection for interactive animation controls instead of rebuilding the grid through Scene Debug.

#### Scenario: Developer refreshes the interactive grid
- **WHEN** Voxel Store/Refresh Preview Grid completes baking from current published state
- **THEN** the preview opens its disposable shell, enters Play Mode, and realizes the grid through a provider VoxelRenderWorld

#### Scenario: Avatar entry carries equipment
- **WHEN** an avatar grid entry is assigned deterministic carried equipment
- **THEN** the avatar and equipment are composed through one existing VoxelActorInstance using the authored avatar socket and equipment Mount frame

#### Scenario: Developer selects a runtime grid host
- **WHEN** a developer previously relied on a per-model hierarchy selection host
- **THEN** the grid contains no such host and the developer selects the realized model directly using the provider Inspector

#### Scenario: Developer selects a rendered grid model
- **WHEN** a developer picks or browses an avatar, carried equipment, or standalone equipment using the provider runtime Inspector
- **THEN** the provider selects its real render instance and exposes its existing canonical track, with preview playback delegated by the grid owner and no selection hosts or store-owned player

#### Scenario: Play Mode ends
- **WHEN** the Editor leaves Play Mode
- **THEN** runtime grid instances and actors are disposed and preview authority is revoked without being serialized as current preview or store authority

#### Scenario: Required provider inspection capability is unavailable
- **WHEN** the pinned Hero Studio provider cannot supply the required Play Mode runtime inspection contract
- **THEN** canonical grid refresh fails clearly rather than restoring a voxel-store playback component or falling back to Scene Debug as a second grid runtime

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

### Requirement: Animation verification uses registered provider-attested Game View capture
Canonical animation proof SHALL run through `tools/capture-game-view.ps1`, backed by a preview-owned schema-v2 registry and graphical `Capture.Editor` runner. Accepted images SHALL use `Hero.Consumer.Editor.GameViewCapture` and current provider attestation under `Library/Capture/**`; direct camera/RenderTexture output is diagnostic only.

#### Scenario: Capture scenario is discovered
- **WHEN** avatar-motion visual verification is requested
- **THEN** the launcher resolves the declared preview capture scenario from schema-v2 registry metadata rather than requiring an agent to know or type an arbitrary runner/output pair

#### Scenario: Caller uses only the repository command
- **WHEN** automated verification needs avatar-motion captures
- **THEN** the caller SHALL NOT need to invoke Unity `-executeMethod`, know the fully-qualified runner class, hard-code the output directory, or operate Editor menus/buttons; those details SHALL remain behind `tools/capture-game-view.ps1` and the capture registry

#### Scenario: Capture is invoked by command
- **WHEN** an agent or developer runs `tools/capture-game-view.ps1 -Scenario avatar-motion-gallery`
- **THEN** that command resolves the non-consumer preview workspace/registry, reuses pinned capture-attestation helpers, launches an owned graphical Editor, rejects stale/unattested output, and reports current capture artifacts plus `CAPTURE_ATTESTED`

#### Scenario: Play Mode reload occurs
- **WHEN** the registered `Capture.Editor` runner enters Play Mode and Unity reloads the domain
- **THEN** capture state survives and resumes against the live runtime gallery without manual Play/menu interaction

#### Scenario: Representative combat motion is captured
- **WHEN** any declared body or equipment motion family or take requires visual proof
- **THEN** the runner drives the same independent model-track path used by interactive playback to declared deterministic checkpoints before invoking Game View capture

#### Scenario: Semantic translation must be visible in pixels
- **WHEN** a captured model motion translates along semantic Forward or opposite Forward
- **THEN** the capture runner uses an evidence-only oblique Game View camera pose around the same runtime gallery bounds so that motion has a visible screen-space component without changing the ordinary gallery camera contract

#### Scenario: Capture completes
- **WHEN** all declared checkpoints have been acquired
- **THEN** the runner resets declared preview track state, exits Play Mode cleanly, clears persisted capture state, exits the owned Editor with success, and reports success only after validating current provider attestation and readable current PNGs

#### Scenario: Capture pixels are reviewed
- **WHEN** the shared capture contract reports `CAPTURE_ATTESTED`
- **THEN** that result proves only current graphical Game View acquisition and file integrity; agent or human inspection remains responsible for judging whether the motion is visually correct

#### Scenario: Interactive controls are unavailable
- **WHEN** the custom Editor window is closed and no hierarchy object is manually selected
- **THEN** registered Game View capture remains fully executable and does not lose coverage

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

### Requirement: Preview loads authored animation for every composed model
The interactive preview SHALL load the Hero.Voxel baked animation asset associated with each discovered body and equipment assembly so every realized model owns an independent canonical provider model track available to the shared runtime Inspector.

#### Scenario: Avatar and weapon are composed
- **WHEN** both models have required baked semantic clips
- **THEN** the preview realizes each baked animation asset on its own provider model track and registers those tracks for independent inspection

#### Scenario: Required animation asset is unavailable
- **WHEN** a model assembly exists but its current semantic animation asset cannot be resolved
- **THEN** independent playback proof fails for that model instead of synthesizing canonical motion procedurally or creating a local playback controller

### Requirement: Canonical proof covers continuous reference release and return
Provider-attested preview proof SHALL demonstrate a moving Body together with an attachment release interval and a continuous return interval so a terminal snap cannot satisfy the proof.

#### Scenario: Axe attack releases from a moving body
- **WHEN** Axe03 Attack is captured while the Body socket moves after the attack begins
- **THEN** attested checkpoints show the Axe trajectory continuing independently during its low-influence interval while logical binding identity remains unchanged

#### Scenario: Axe attack returns continuously
- **WHEN** Axe03 Attack reference influence rises toward `1` after the Body socket has moved
- **THEN** ordered checkpoints show the Axe converging toward the current socket over multiple phases rather than teleporting only at phase `1`

#### Scenario: Axe V1 remains spatially distinct
- **WHEN** Axe03 Attack.V1 is captured at the same ordered phases as baseline Attack
- **THEN** its authored position/rotation trajectory remains observably distinct while both takes use the same generic reference-influence contract

### Requirement: Graphical capture proves generalized animation variant resolution
Canonical graphical capture SHALL exercise every authored family and take, including optional and side-qualified families, from the current profile-driven plan using deterministic ordered checkpoints and exact clip identities.

#### Scenario: Looping variants are captured
- **WHEN** Idle or applicable locomotion variants are reviewed
- **THEN** attested ordered views cover their poses, intermediate trajectory and loop seam

#### Scenario: Non-looping variants are captured
- **WHEN** a non-looping Attack, Hit, Death, Drop or optional motion is reviewed
- **THEN** attested views cover anticipation, action, recovery or terminal hold as applicable

#### Scenario: Side-qualified variant is captured
- **WHEN** a model publishes Attack.Left.V2 and a proof case selects it
- **THEN** exact authored motion is sampled with independent attachment/reference identity

### Requirement: Preview verification covers store-wide required V1 availability
Preview SHALL consume the Tool-resolved exact family/take coverage and loop policy rather than duplicate kind-specific requirements. Every baked asset in its declared proof plan SHALL match that resolved inventory and include base plus V1/V2/V3 for each declared family.

#### Scenario: All baked models satisfy required coverage
- **WHEN** the published grid or a candidate proof plan is baked
- **THEN** each model reports the exact resolved required clips and loop settings

#### Scenario: One baked model loses a required clip
- **WHEN** a required V1, V2, V3 or default clip is missing
- **THEN** validation fails with the asset and missing clip, without inventing a replacement

#### Scenario: Graphical integration proof runs
- **WHEN** graphical capture executes after coverage passes
- **THEN** it proves current authored content through the existing provider path, not a duplicate lifecycle proof

### Requirement: Preview proof demonstrates animation-authored equipment spatial variants
The canonical preview proof SHALL include current equipment content whose baseline and variant takes produce observably different authored spatial trajectories without a separate placement-mode state machine.

#### Scenario: Axe idle remains a stable socket-relative hold
- **WHEN** `Axe03` `Idle` is sampled in composed preview
- **THEN** the equipment model track consumes the current attachment reference and the authored Idle pose remains a stable carried presentation

#### Scenario: Axe baseline attack uses authored spatial motion
- **WHEN** `Axe03` baseline `Attack` is sampled at its declared deterministic checkpoints
- **THEN** provider-backed evaluation and Game View proof show authored position plus rotation changing the visible axe trajectory relative to Idle while concurrent body motion does not alter the latched attack root

#### Scenario: Axe V1 attack is spatially distinct
- **WHEN** `Axe03` `Attack.V1` is sampled at the same normalized checkpoint used for baseline `Attack`
- **THEN** its authored visible position/rotation trajectory is observably distinct from baseline `Attack` while using the same logical attachment/reference contract and returning to the then-current reference when its terminal authored translation reaches zero

### Requirement: Preview proof exposes no voxel-store runtime surface
The Unity preview SHALL NOT publish a reusable voxel-store runtime API, voxel runtime model, gameplay playback abstraction, actor/presenter wrapper, streaming abstraction, pool, or duplicated model-frame/motion convention. A private runtime assembly MAY exist only to host the focused review application and SHALL consume pinned Hero Studio render, Actor, animation, and camera capabilities directly.

#### Scenario: Preview assemblies are inspected
- **WHEN** the Unity preview project is refreshed after this change
- **THEN** any non-Editor voxel-store assembly is limited to the focused review application and exposes no reusable game/client voxel API or alternate provider abstraction

#### Scenario: A proof needs voxel execution
- **WHEN** a store-specific proof needs rendering, animation, actor composition, attachment mutation, streaming, or pooling
- **THEN** the proof consumes the pinned Hero Studio capability directly instead of using the focused reviewer runtime as a reusable proof/provider abstraction

#### Scenario: Reviewer needs voxel execution
- **WHEN** the focused reviewer presents or animates a subject
- **THEN** it invokes pinned Hero Studio public render/Actor/animation surfaces directly and owns only transient review selection, sequencing, UI, and camera composition

### Requirement: Preview gallery discovery remains Editor-owned
The preview gallery SHALL discover current baked catalog assets and construct deterministic review layouts through Editor-only orchestration without requiring runtime components to retain model identity, composition state, or playback state.

#### Scenario: Imported baked model is discovered
- **WHEN** a baked assembly exists under the preview baked catalog tree
- **THEN** Editor discovery derives its catalog/model identity and includes it in review without adding a runtime registration layer

#### Scenario: Gallery is refreshed
- **WHEN** the current published/baked set changes
- **THEN** Editor orchestration rebuilds the generated review state from current data without relying on serialized runtime wrapper state from the previous gallery

### Requirement: Store proof consumes Hero Studio directly
Store-specific composition and capture SHALL operate directly on pinned Hero Studio public render, Actor, animation, and Editor-preview capabilities. Voxel-store SHALL supply only proof-case content choices, socket/anchor names, exact authored clips/phases, layout, checkpoints, and visual acceptance rules.

#### Scenario: Avatar equipment proof is composed
- **WHEN** capture composes a published avatar with equipment
- **THEN** Hero Studio owns render instances, actor bindings, animation tracks, attachment composition, and bounds while voxel-store owns only the selected store assets and proof inputs

#### Scenario: Provider behavior is already covered upstream
- **WHEN** a proof would only restate track lifecycle, handle staleness, pool reuse, warm reacquire, or mutable-topology semantics already owned by Hero Studio
- **THEN** voxel-store does not add or retain a separate behavioral proof for that provider mechanism

### Requirement: Baked animation inspection uses provider Editor capability
Interactive animation inspection SHALL continue to use provider-owned model tracks and authored clip inventory. Direct baked-asset/Edit Mode inspection MAY use provider asset or Scene Debug tooling, the canonical all-model Play Mode grid SHALL use provider runtime inspection, and the focused reviewer SHALL sequence exact Tool-planned clips over the same provider tracks without defining a second motion vocabulary or animation engine.

#### Scenario: Developer inspects authored variants
- **WHEN** a realized grid model's baked animation contains baseline and variant clips
- **THEN** provider runtime inspection exposes the model's actual authored clip inventory and supports selecting or scrubbing those clips through its canonical track without a store-maintained motion list

#### Scenario: Developer inspects a baked asset directly in Edit Mode
- **WHEN** a developer opens a baked assembly or animation outside the canonical runtime grid
- **THEN** existing Hero.Voxel asset Inspector or Scene Debug behavior remains available as separate provider tooling

#### Scenario: Baked clip inventory changes
- **WHEN** rebaking adds or removes authored clips
- **THEN** both provider runtime inspection and the focused reviewer reflect the current Tool-planned/baked clip inventory without adding a local semantic candidate-resolution engine

#### Scenario: Focused reviewer advances a clip
- **WHEN** manual navigation or autoplay selects the next exact planned clip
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
The preview SHALL own only proof-case choices such as asset, socket, exact authored clip, variant, phase, and acceptance checkpoint. Clip execution and model-local playback semantics SHALL remain provider-owned, and voxel-store SHALL NOT maintain a second motion vocabulary or candidate-resolution engine.

#### Scenario: Proof selects a side-qualified clip
- **WHEN** a capture case selects an authored clip such as `Attack.Left.V1`
- **THEN** that exact baked clip is requested for the selected model without a voxel-store candidate builder or actor-wide motion state

#### Scenario: The same equipment asset is inspected twice
- **WHEN** two proof placements use one equipment asset with different exact clips or phases
- **THEN** the provider instances remain independent while voxel-store retains only the two proof-case selections

#### Scenario: Required authored clip is missing
- **WHEN** a proof case names a clip that is absent from the selected baked animation asset
- **THEN** preview validation identifies the model and missing authored clip without procedural fallback or local semantic substitution

### Requirement: Graphical capture proves store content composition
Canonical composed-animation capture SHALL demonstrate independently selected authored body/equipment states and valid composition through pinned provider-attested pixels.

#### Scenario: Mixed motions are captured
- **WHEN** body Idle and weapon Attack are declared at independent checkpoints
- **THEN** capture shows both authored states without inferred reactions

#### Scenario: Independent phases are captured
- **WHEN** body and equipment are declared at different normalized phases
- **THEN** attested pixels preserve the requested states and composition

#### Scenario: Separate Death clips are captured
- **WHEN** capture independently samples avatar Death and equipment Drop
- **THEN** attested pixels demonstrate the distinct terminal motions without a shared synchronization API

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

### Requirement: Variant review compares a complete animation family
The preview SHALL offer a side-by-side comparison of the default and V1/V2/V3 on the same model with consistent viewing conditions and synchronized start, using independent pinned provider tracks. Review SHALL support real-time playback and ordered normalized phase comparison without requiring identical clip durations.

#### Scenario: Reviewer selects a family
- **WHEN** an explicit candidate or published model and a declared family are selected
- **THEN** the comparison shows the exact four takes with readable labels, comparable camera and scale, and independent authored durations and loop policies

#### Scenario: Reviewer examines motion timing
- **WHEN** the reviewer starts playback or requests a normalized phase checkpoint
- **THEN** the provider tracks display the requested clips in real time or at corresponding normalized phases respectively without time-stretching the real-time comparison

#### Scenario: Equipment is reviewed in context
- **WHEN** an equipment family uses release or return motion
- **THEN** comparison includes appropriate composed evidence against independently moving compatible body references as well as standalone views where applicable

### Requirement: Comparative evidence supports artistic approval
Template and asset review SHALL inspect current provider-attested ordered multi-view evidence covering meaningful action phases, loop closure or terminal holds, and attachment release/return where applicable. Approval SHALL explicitly assess both individual take quality and pairwise choreographic distinction.

#### Scenario: Candidate templates are not yet approved
- **WHEN** a representative model is explicitly selected for template development and current upstream/source/generated inputs are valid
- **THEN** the candidate review can compare provisional takes without relaxing source validity or conferring template approval or publication

#### Scenario: Four similar takes have valid captures
- **WHEN** attested images are available but reviewed sequences are visually repetitive or physically inappropriate
- **THEN** the review fails and the affected template or model is corrected before acceptance

#### Scenario: Preview lifecycle ends
- **WHEN** the comparison is closed or Play Mode ends
- **THEN** comparison-owned preview state is disposed via existing provider capabilities, leaving the ordinary published-only grid and shared Inspector unchanged
