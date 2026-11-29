# Spec Delta

## ADDED Requirements

### Requirement: Reusable models publish named pose authority
Every model SHALL declare a valid Store pose profile through poseProfile. Required and optional pose families, loop policy, variant coverage, and reusable choreography authority SHALL come from that profile. Pose-family names remain model-local presentation addresses and SHALL NOT acquire weapon, combat, body-reaction, or gameplay meaning from the Store.

#### Scenario: Pose profile coverage is complete
- **WHEN** a model publishes every pose family and required take declared by its selected pose profile with valid loop policy and distinct choreography
- **THEN** publication accepts the pose-profile coverage

#### Scenario: Required pose is missing
- **WHEN** a required family, baseline take, required variant, or profile applicability is missing or invalid
- **THEN** publication fails with the specific missing or invalid pose authority

#### Scenario: Equipment and body use unrelated pose families
- **WHEN** a body publishes Commit.Left and attached equipment publishes Chop
- **THEN** publication treats those as independent model-local pose families and does not require matching names or cross-model semantics

#### Scenario: Gameplay meaning resembles a pose name
- **WHEN** a consumer interprets a model pose such as Attack, Fire, or Reload as part of gameplay
- **THEN** that gameplay meaning remains consumer-owned and does not change the Store pose-profile contract

### Requirement: Attached-model pose may author attachment-reference influence
A pose for a model used as an attachment MAY author finite attachment-reference influence in [0,1] with supported interpolation. Omission SHALL mean influence 1. The channel SHALL describe only presentation contribution from the current attachment reference and SHALL NOT depend on the model being a weapon, equipment class, combat item, or other gameplay role.

#### Scenario: Attached model omits reference influence
- **WHEN** an attached model pose contains no reference-influence channel
- **THEN** publication accepts the pose with default influence 1

#### Scenario: Attached model releases and returns
- **WHEN** an attached model pose authors reference influence from 1 toward 0 and later back toward 1
- **THEN** publication accepts the channel when its values, timing, interpolation, and ordinary provider animation data are valid

#### Scenario: Non-weapon attachment authors reference influence
- **WHEN** an attachable model is used as a tool, prop, shield, carried object, or other non-weapon presentation and authors valid reference influence
- **THEN** publication evaluates the channel by the same attachment-presentation rules without requiring weapon semantics

#### Scenario: Reference influence attempts gameplay ownership
- **WHEN** authored content attempts to use reference influence as damage, target selection, attack result, inventory state, AI state, or another gameplay signal
- **THEN** publication rejects that ownership

### Requirement: Generated state reports pose-profile authority
Catalog and health outputs SHALL report resolved pose-profile identity, declared pose families, exact pose/take availability, missing or invalid takes, duplicate choreography diagnostics, and completeness from current Store authority while keeping provider animation representation derived.

#### Scenario: Required pose variant is missing
- **WHEN** a pose profile requires Attack.V3 and the effective model lacks that take
- **THEN** health identifies the exact missing pose take and fails publication

#### Scenario: Pose profile is projected
- **WHEN** a conforming model publishes
- **THEN** generated state exposes its poseProfile and pose-family coverage without exposing animationProfile as parallel Store authority

### Requirement: Pose evidence is current and reviewed before sealing
Publication SHALL require current per-asset reviewed pose evidence for authored takes, bound to effective pose authority, model adaptation inputs, provider identity, and capture identity. Sealing SHALL NOT substitute for visual acceptance.

#### Scenario: Effective pose changes
- **WHEN** authored pose data, applicable pose-profile policy, local override, adaptation input, or effective provider animation changes
- **THEN** stale pose evidence is rejected until current capture and visual acceptance are recorded

#### Scenario: All poses are captured but not reviewed
- **WHEN** capture is complete but required visual acceptance is absent or failing
- **THEN** the asset cannot publish

### Requirement: Reusable pose authority is visually approved
The Store SHALL own versioned reusable pose authority resolved by pose profile, physical applicability, pose family, and take. Production composition SHALL require current visual approval for the applicable reusable pose revision.

#### Scenario: Reusable pose family is reviewed
- **WHEN** a representative model renders every required take of one reusable pose family through the pinned provider
- **THEN** approval records the reviewed reusable pose revision, applicability scope, representative model, and current visual evidence

#### Scenario: Reusable pose revision changes
- **WHEN** authored pose motion, applicability, or effective adaptation contract changes
- **THEN** previous approval does not authorize the changed reusable pose authority

#### Scenario: One reusable pose is not credible for every physical form
- **WHEN** shared choreography cannot express acceptable presentation for one declared physical form
- **THEN** approval remains scoped to demonstrated forms and missing forms require appropriate reusable pose authority before production composition

### Requirement: Pose variants differ in choreography
Each pose family SHALL retain its required distinct takes with separately authored, visibly recognizable choreography. Duration, amplitude, mirrored direction, or rotation-angle changes alone SHALL NOT establish distinct choreography. Numerical validation remains necessary but insufficient for visual acceptance.

#### Scenario: Variants use different action paths
- **WHEN** the required takes of one pose family are compared
- **THEN** each take is recognizably distinct in action path or phase sequence and passes the family's visual review

#### Scenario: Formula variants are only numerically different
- **WHEN** takes share substantially the same choreography and differ only by scalar parameters, sign, or timing
- **THEN** visual acceptance fails even if sampled trajectories are numerically different

### Requirement: Pose composition evidence remains current
Publication SHALL require traceable current reusable-pose selection, effective provider animation output, geometry/adaptation inputs, explicit local pose overrides, and reviewed per-asset evidence. Reusable-pose approval alone SHALL NOT replace model-specific proof, compatibility, or sealing.

#### Scenario: Model uses a reviewed local pose override
- **WHEN** an explicit local override replaces or adapts one reusable pose take
- **THEN** publication requires its identity and content in provenance plus current model-specific visual acceptance

#### Scenario: Pose composition provenance is stale
- **WHEN** reusable pose revision, geometry/adaptation input, local override, or effective provider animation differs from accepted evidence
- **THEN** Tool identifies the affected asset and invalidates downstream evidence until canonical repair succeeds

### Requirement: Pose-domain migration preserves unchanged visual acceptance
A Store terminology or evidence-path migration SHALL NOT require new artistic acceptance when authoritative pose choreography and effective generated provider animation remain unchanged. The migration SHALL still regenerate or re-key deterministic evidence needed by the new schema.

#### Scenario: Only Store terminology changes
- **WHEN** animationProfile and template/evidence vocabulary migrate to Pose-domain equivalents while effective provider animation content and reviewed capture identity remain unchanged
- **THEN** existing artistic PASS judgments remain reusable and the migration refreshes only schema-bound deterministic evidence

#### Scenario: Effective provider animation changes during migration
- **WHEN** the migration changes any compiled pose trajectory, duration, loop behavior, reference influence, or other effective provider animation data
- **THEN** prior visual acceptance is stale and the affected pose requires current capture and review

## REMOVED Requirements

### Requirement: Reusable models publish semantic animation clips
**Reason**: Store publication now owns named pose authority rather than semantic animation as a domain model.
**Migration**: Replace manifest animationProfile with poseProfile and validate model-local named pose families and takes.

### Requirement: Published equipment animation may author attachment-reference influence
**Reason**: Reference influence is generic attachment-presentation data and must not be owned by the equipment or weapon feature.
**Migration**: Author the channel on any applicable attached model pose and validate it through the generic attachment-reference contract.

### Requirement: Generated state reports profile-driven animation coverage
**Reason**: Store-generated state must expose Pose-domain authority instead of parallel animation-profile terminology.
**Migration**: Consume pose-profile identity and pose-family/take coverage from generated catalog and health output.

### Requirement: Animation evidence is current and reviewed before sealing
**Reason**: The evidence behavior remains, but Store-owned review authority is now named pose evidence.
**Migration**: Use pose evidence bound to effective pose authority and provider animation output.

### Requirement: Reusable animation templates are approved visual authority
**Reason**: Animation template is no longer a first-class Store-domain concept.
**Migration**: Resolve and approve versioned reusable pose authority; provider animation remains the compiled representation.

### Requirement: Animation variants differ in choreography
**Reason**: Variant quality remains required but belongs to a pose family.
**Migration**: Review pose-family takes under the replacement pose-variant choreography requirement.

### Requirement: Template application evidence remains current
**Reason**: Template application is replaced by pose composition as Store authority.
**Migration**: Track reusable-pose selection, local pose overrides, adaptation inputs, and effective provider animation in pose composition evidence.
