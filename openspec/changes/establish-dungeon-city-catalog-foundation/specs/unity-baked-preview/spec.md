# Spec Delta

## ADDED Requirements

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

## MODIFIED Requirements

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

### Requirement: Preview verification covers store-wide required V1 availability
Preview SHALL consume Tool-resolved exact family/take coverage and loop policy for every pose-authored model rather than duplicate kind-specific requirements. Each pose-authored baked asset in a proof plan SHALL match its resolved inventory and include required base/V1/V2/V3 takes; static models SHALL have no fabricated take-coverage requirement.

#### Scenario: All baked models satisfy required coverage
- **WHEN** the published grid or a candidate proof plan is baked
- **THEN** each pose-authored model reports its exact resolved required clips/loop settings and each static model reports no pose-coverage requirement

#### Scenario: One baked model loses a required clip
- **WHEN** a pose-authored model is missing a required V1, V2, V3 or default clip
- **THEN** validation fails with the asset and missing clip, without inventing a replacement

#### Scenario: Graphical integration proof runs
- **WHEN** graphical capture executes after applicable pose coverage passes
- **THEN** it proves current authored content through the existing provider path, not a duplicate lifecycle proof

#### Scenario: Static model participates in general preview capture
- **WHEN** graphical preview/capture includes a static model
- **THEN** capture may prove its current rendered assembly, orientation, scale, lighting, and spatial presentation without requiring pose-family checkpoints
