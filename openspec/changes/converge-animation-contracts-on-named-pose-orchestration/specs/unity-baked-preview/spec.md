# Spec Delta

## MODIFIED Requirements

### Requirement: Store proof consumes Hero Studio directly
Store-specific composition and capture SHALL operate directly on pinned Hero Studio public render, Actor, animation, pose-orchestration, and Editor-preview capabilities. Voxel-store SHALL supply only proof-case content choices, socket/anchor names, explicit pose selections or pose plans, phases, layout, checkpoints, and visual acceptance rules.

#### Scenario: Avatar equipment proof is composed
- **WHEN** capture composes a published avatar with equipment and supplies a multi-track pose plan
- **THEN** Hero Studio owns render instances, actor bindings, pose-plan execution, animation tracks, attachment composition, and bounds while voxel-store owns only the selected store assets and proof inputs

#### Scenario: Provider behavior is already covered upstream
- **WHEN** a proof would only restate pose-plan resolution, track lifecycle, handle staleness, pool reuse, warm reacquire, or mutable-topology semantics already owned by Hero Studio
- **THEN** voxel-store does not add or retain a separate behavioral implementation for that provider mechanism

### Requirement: Preview proof retains only content selection
The preview SHALL own only proof-case choices such as asset, socket, exact pose name or explicit pose candidate list, target binding, phase, and acceptance checkpoint. Pose-plan execution and model-local playback semantics SHALL remain provider-owned, and voxel-store SHALL NOT maintain a second motion vocabulary, pose resolver, or orchestration engine.

#### Scenario: Proof selects a side-qualified clip
- **WHEN** a capture case selects an authored pose such as `Commit.Left.V1`
- **THEN** that exact baked pose name is requested for the selected model without a voxel-store candidate builder or actor-wide animation state

#### Scenario: The same equipment asset is inspected twice
- **WHEN** two proof placements use one equipment asset with different pose names or phases
- **THEN** the provider instances remain independent while voxel-store retains only the two proof-case selections

#### Scenario: Required authored clip is missing
- **WHEN** a proof plan requires a pose name that is absent from the selected baked animation asset
- **THEN** preview validation identifies the model and missing pose without procedural fallback or local semantic substitution

### Requirement: Graphical capture proves store content composition
Canonical composed-animation capture SHALL demonstrate explicit provider-executed pose plans, independently owned body/equipment playback, and valid attachment composition through pinned provider-attested pixels.

#### Scenario: Mixed motions are captured
- **WHEN** a proof plan requests body `Commit.Left` and active equipment `Chop.V1`
- **THEN** capture shows both authored poses composed on the same actor without either model inheriting the other's pose name or playback state

#### Scenario: Independent phases are captured
- **WHEN** root and attachment poses started by one plan are later sampled at different normalized phases
- **THEN** attested pixels preserve the requested independent phases and valid composition without a shared animation clock

#### Scenario: Separate Death clips are captured
- **WHEN** a proof plan explicitly selects an avatar terminal pose and an equipment release/drop pose with different names
- **THEN** attested pixels demonstrate the two model-local terminal motions without requiring a shared Death, Drop, or synchronization API

## ADDED Requirements

### Requirement: Equipment-only pose plans preserve unrelated tracks
A composed proof SHALL be able to target an attachment without requiring a root pose or commands for other attachments.

#### Scenario: Equipment-only action preserves body
- **WHEN** a proof plan targets only an attachment pose while the body already has a selected pose
- **THEN** capture shows the attachment action while body playback remains unchanged
