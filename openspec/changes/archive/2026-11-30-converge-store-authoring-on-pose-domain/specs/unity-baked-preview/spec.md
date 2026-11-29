# Spec Delta

## ADDED Requirements

### Requirement: Preview presents authored poses for every composed model
The interactive preview SHALL expose each model's Store-authored pose inventory through its associated Hero.Voxel baked animation asset and independent provider track. Store-facing selection, labels, diagnostics, and review SHALL use pose terminology while provider animation assets and tracks remain implementation detail.

#### Scenario: Composed models expose independent poses
- **WHEN** two composed models have current baked provider animation assets for their published poses
- **THEN** preview exposes each model's exact pose inventory on its own provider track for independent inspection

#### Scenario: Required provider animation backing is unavailable
- **WHEN** a model is selected for pose review but its current baked provider animation asset cannot be resolved
- **THEN** pose review fails for that model instead of synthesizing poses or creating a Store-owned playback implementation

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
Canonical graphical capture SHALL exercise every authored pose family and required take from the current pose-profile plan using deterministic ordered checkpoints and exact pose identities.

#### Scenario: Looping pose takes are captured
- **WHEN** a looping pose family is reviewed
- **THEN** attested ordered views cover its visible poses, intermediate trajectory, and loop seam

#### Scenario: Non-looping pose takes are captured
- **WHEN** a non-looping pose family is reviewed
- **THEN** attested views cover meaningful anticipation, action, recovery, or terminal hold as applicable to that pose

#### Scenario: Dotted pose family variant is captured
- **WHEN** a model publishes Commit.Left.V2 and a proof case selects it
- **THEN** the exact authored pose is sampled without parsing Left as physical-side or gameplay semantics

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

### Requirement: Pose-family review compares a complete pose family
The preview SHALL compare the baseline and required variants of one pose family on the same model with consistent viewing conditions and synchronized start. Review SHALL support real-time playback and ordered normalized-phase comparison without requiring identical durations.

#### Scenario: Reviewer selects a pose family
- **WHEN** an explicit candidate or published model and pose family are selected
- **THEN** comparison shows the exact required takes with readable pose labels, comparable camera/scale, and independent authored durations and loop policy

#### Scenario: Reviewer examines pose timing
- **WHEN** the reviewer starts playback or requests a normalized-phase checkpoint
- **THEN** provider tracks display the selected poses in real time or at corresponding normalized phases without time-stretching real-time playback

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

## REMOVED Requirements

### Requirement: Animation verification uses registered provider-attested Game View capture
**Reason**: The public Store proof surface is now pose-domain authority and the registered scenario/runner no longer expose avatar-motion or animation-domain naming.
**Migration**: Use `tools/capture-game-view.ps1 -Scenario pose-gallery`; the provider-backed implementation still uses Hero.Voxel animation assets/tracks beneath the Store pose boundary.



### Requirement: Preview loads authored animation for every composed model
**Reason**: Store-facing review authority is Pose; animation remains the Hero.Voxel backing representation.
**Migration**: Present exact Store-authored poses while continuing to load the same provider baked animation assets and independent tracks.

### Requirement: Canonical proof covers continuous reference release and return
**Reason**: The existing proof is tied to equipment action examples even though release/return is generic attachment-presentation behavior.
**Migration**: Select release/return proof from explicit attached-model pose and reference-influence data.

### Requirement: Graphical capture proves generalized animation variant resolution
**Reason**: Store capture now validates pose-family take coverage rather than animation-domain variant resolution.
**Migration**: Capture exact pose names and required variants from the current pose profile.

### Requirement: Preview proof demonstrates animation-authored equipment spatial variants
**Reason**: Spatial pose proof is generic to attached models and must not be owned by the equipment/weapon feature.
**Migration**: Exercise applicable attached-model poses through the same provider track and reference-influence contract.

### Requirement: Variant review compares a complete animation family
**Reason**: Store review groups authored content by pose family.
**Migration**: Compare baseline and required pose-family variants with the same camera, timing, and provider-track rules.

### Requirement: Comparative evidence supports artistic approval
**Reason**: Template terminology is retired from Store-facing artistic approval.
**Migration**: Review reusable pose authority and model-specific pose evidence through the existing provider-attested capture process.
