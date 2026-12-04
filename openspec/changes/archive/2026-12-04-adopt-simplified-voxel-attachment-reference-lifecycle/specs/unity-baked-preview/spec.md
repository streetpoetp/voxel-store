# Spec Delta

## ADDED Requirements

### Requirement: Canonical proof covers exact-mounted held motion
Provider-attested composed proof SHALL demonstrate held attachment motion under the exact-mounted provider contract: the attachment root follows the live binding reference while model-local part animation remains independent.

#### Scenario: Parent reference moves during held motion
- **WHEN** a selected held attachment pose is sampled while the parent attachment socket moves
- **THEN** ordered checkpoints show the attachment model root following the live socket/bind reference exactly
- **AND** the attachment's authored local part motion remains visible

#### Scenario: Sword02 slash is reviewed under exact mounting
- **WHEN** proof selects `Sword02/Slash.DiagonalDown` on a compatible pure-hand humanoid
- **THEN** the Sword part performs the authored slash using model-local position/rotation tracks
- **AND** the attachment root stays exactly mounted
- **AND** the active hand reference follows `Grip.Primary` exactly

#### Scenario: Independent detached motion is requested
- **WHEN** proof needs a model-root drop, throw, flight, or settle trajectory
- **THEN** the proof explicitly detaches/removes the child before that trajectory
- **AND** attached pose playback is not used as the detached-object motion authority

### Requirement: Preview proof covers exact owned-part follow while attached
Canonical composed proof SHALL demonstrate exact root-owned-part reference behavior against a currently attached target without an attachment-influence channel.

#### Scenario: Referenced hand follows held grip
- **WHEN** a compatible held child remains attached and `Hand.Right` references its `Grip.Primary`
- **THEN** attested preview shows the hand following the current grip exactly as the child performs model-local held motion

#### Scenario: Referenced content is detached
- **WHEN** the child targeted by an active owned-part reference is explicitly detached
- **THEN** the existing authored-hierarchy restoration proof remains the authority for hand fallback
- **AND** no release/return scalar proof is required before detach

## MODIFIED Requirements

### Requirement: Preview proof demonstrates pose-authored attachment spatial variants
Canonical proof SHALL include applicable attached-model content whose baseline and variant poses produce observably different model-local spatial trajectories while the attachment root remains governed by exact provider composition.

#### Scenario: Attached idle-like pose remains reference-relative
- **WHEN** an attached model plays an idle-like local pose while its parent reference moves
- **THEN** provider-backed preview keeps the attachment root exactly on the current reference while showing the authored local pose

#### Scenario: Attached active pose uses authored spatial motion
- **WHEN** an attached model pose contains finite authored position or rotation tracks and is sampled at declared checkpoints
- **THEN** provider-backed evaluation shows the model-local pose trajectory without weakening the attachment root binding or inferring a body reaction/gameplay event

#### Scenario: Variant pose is spatially distinct
- **WHEN** a variant take is sampled at the same normalized checkpoint as its family baseline
- **THEN** the visible local trajectory remains observably distinct while using the same exact-mounted attachment contract

### Requirement: Preview consumes provider attachment composition directly
Store-specific avatar/equipment proof SHALL use pinned Hero Studio attachment composition directly and SHALL NOT insert a voxel-store runtime owner or mirrored composition state between proof inputs and provider objects.

#### Scenario: Avatar equipment proof is composed
- **WHEN** a proof composes a Body with one or more equipment assets
- **THEN** Hero Studio owns root/attachment bindings, exact current-reference placement, model tracks, refresh/reset, owned-part references, and bounds while voxel-store supplies only selected assets, socket/anchor names, and exact proof clips/phases

#### Scenario: Provider capability is unavailable
- **WHEN** the pinned Hero Studio revision lacks a capability required by an existing proof
- **THEN** the proof fails clearly or is redesigned around available provider behavior rather than restoring, copying, or locally emulating the missing runtime abstraction

### Requirement: Graphical capture proves store content composition
Canonical composed-animation capture SHALL demonstrate explicit provider-executed pose plans, independently owned root/attachment playback, descriptive model-local named poses, and valid attachment composition through pinned provider-attested pixels.

#### Scenario: Mixed motions are captured
- **WHEN** a proof plan requests body `Commit.Left` and active equipment `Sweep.Horizontal`
- **THEN** capture shows both authored poses composed on the same actor without either model inheriting the other's pose name or playback state

#### Scenario: Independent phases are captured
- **WHEN** root and attachment poses started by one plan are later sampled at different normalized phases
- **THEN** attested pixels preserve the requested independent phases and valid composition without a shared animation clock

#### Scenario: Separate Death clips are captured
- **WHEN** a proof plan explicitly selects body `Fall.Backward` while held equipment keeps an independently selected local pose
- **THEN** attested pixels demonstrate body terminal motion and equipment-local playback while the held attachment continues to follow the current body socket exactly

### Requirement: Visual motion review covers all declared takes
Current provider-attested ordered captures SHALL cover every authored take of each selected model, standalone and composed as applicable, with adequate views/checkpoints for readable weight, model-local trajectory, orientation, loop seam or terminal hold, and exact mounted composition when applicable.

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
- **WHEN** an attached pose contains significant model-local spatial motion
- **THEN** comparison includes composed evidence against a moving parent reference to prove the attachment root remains exact-mounted while the local choreography remains readable

### Requirement: Comparative pose evidence supports artistic approval
Reusable pose and per-asset review SHALL inspect current provider-attested ordered multi-view evidence covering meaningful pose phases, loop closure or terminal holds, and exact mounted composition when applicable. Approval SHALL explicitly assess individual take quality and required pairwise choreographic distinction.

#### Scenario: Candidate reusable poses are not yet approved
- **WHEN** a representative model is selected for reusable pose development and current upstream/source/generated inputs are valid
- **THEN** candidate review can compare provisional poses without conferring reusable-pose approval or publication

#### Scenario: Similar pose takes have valid captures
- **WHEN** attested images exist but reviewed takes are visually repetitive or physically inappropriate
- **THEN** review fails and the affected reusable pose or model-local override is corrected before acceptance

## REMOVED Requirements

### Requirement: Canonical proof covers pose-authored attachment release and return
**Reason**: The pinned provider no longer supports animation-authored release/return of a still-bound attachment model root.

**Migration**: Prove exact-mounted held motion instead. Independent model-root motion requires explicit detach/remove and a separate presentation lifetime.

### Requirement: Preview proof covers owned-part follow and release-return composition
**Reason**: Owned-part references remain exact/binary, but attachment reference-influence release/return no longer exists.

**Migration**: Prove exact owned-part follow while the child is attached and use the existing detach/fallback proof to verify authored-hierarchy restoration.
