# Spec Delta

## MODIFIED Requirements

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

## ADDED Requirements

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

## REMOVED Requirements

### Requirement: Preview verification covers store-wide required V1 availability
**Reason**: Required animation coverage is no longer expressed as a base clip plus ordinal V1/V2/V3 variants.
**Migration**: Use explicit family metadata and the exact descriptive named-pose inventory defined by `Preview verification covers required named-pose availability`.
