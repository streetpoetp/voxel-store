# Spec Delta

## ADDED Requirements

### Requirement: Published attached pose authority excludes detached-object lifecycle
Published reusable/local pose authority for an attachable model SHALL contain only provider-supported model-local animation. It SHALL NOT require `Drop` as an attached-equipment family or contain clip-level `referenceInfluence`.

#### Scenario: Attached pose authors retired reference influence
- **WHEN** reusable pose data, a local pose override, or effective generated animation contains clip-level `referenceInfluence`
- **THEN** publication rejects the stale pose authority
- **AND** the field is not treated as an optional legacy channel

#### Scenario: Equipment pose profile still requires Drop
- **WHEN** an equipment pose profile or applicable reusable pose set still declares Store-owned `Drop` coverage for attached presentation
- **THEN** publication reports obsolete pose authority and does not count that family toward healthy coverage

#### Scenario: Derived animation was generated under the old provider contract
- **WHEN** generated animation or pose-composition evidence was produced from the retired attachment-influence/Drop convention
- **THEN** the affected generated/evidence state is stale until rebuilt from current authoritative source under the pinned provider

## MODIFIED Requirements

### Requirement: Compatibility evidence must be current for publication
Repository-tracked compatibility evidence SHALL match the current compatibility convention and current authoritative inputs. Store verification SHALL fail when required compatibility evidence is missing, stale, or encoded under an obsolete convention even if an in-memory compatibility recomputation passes.

#### Scenario: Current evidence matches current compatibility contract
- **WHEN** tracked compatibility evidence was generated from the current avatar/equipment sources and current provider/tool contract
- **THEN** verification accepts that evidence when its recorded compatibility samples also pass

#### Scenario: Evidence uses the retired socket-lock convention
- **WHEN** tracked compatibility evidence declares an older socket-lock, attachment-reference-influence, or attached-Drop convention after the repository has adopted exact-mounted attachment composition
- **THEN** verification reports stale compatibility proof and the affected published assets are not healthy

#### Scenario: Authoritative animation input changes
- **WHEN** an avatar or equipment source that participates in compatibility proof changes after evidence was generated
- **THEN** verification rejects the stale evidence until compatibility proof is regenerated under the current convention

#### Scenario: In-memory compatibility passes but tracked proof is stale
- **WHEN** current compatibility evaluation passes but the repository evidence does not match the current contract or input identity
- **THEN** the store remains unhealthy rather than reporting publication success from recomputation alone

### Requirement: Authored takes are visually distinct within each family
Publication SHALL reject duplicate or no-op choreography, including duration-only differences. Every authored take SHALL pass current visual acceptance for its profile, form, supported transforms and coherent trajectory.

#### Scenario: Duration changes but normalized pose trajectory does not
- **WHEN** two takes differ only in duration or redundant key encoding and have equivalent sampled normalized model-local transforms
- **THEN** validation rejects duplicate choreography

#### Scenario: Variant changes meaningful trajectory
- **WHEN** a take differs observably from every other take in its family, including non-base variants
- **THEN** mechanical distinctness can pass but visual review is still required

#### Scenario: Loop or terminal pose is visually invalid
- **WHEN** a loop snaps at its seam or a terminal clip has unexplained distortion, unsupported transforms or an implausible resting pose
- **THEN** visual proof fails rather than counting the clip as accepted coverage

### Requirement: Pose-domain migration preserves unchanged visual acceptance
A Store terminology or evidence-path migration SHALL NOT require new artistic acceptance when authoritative pose choreography and effective generated provider animation remain unchanged. The migration SHALL still regenerate or re-key deterministic evidence needed by the new schema.

#### Scenario: Only Store terminology changes
- **WHEN** animationProfile and template/evidence vocabulary migrate to Pose-domain equivalents while effective provider animation content and reviewed capture identity remain unchanged
- **THEN** existing artistic PASS judgments remain reusable and the migration refreshes only schema-bound deterministic evidence

#### Scenario: Effective provider animation changes during migration
- **WHEN** the migration changes compiled pose trajectory, duration, loop behavior, pose-family membership, supported provider animation channels, or other effective provider animation data
- **THEN** prior visual acceptance is stale and the affected pose requires current capture and review

### Requirement: Published owned-hand references are binary
Production humanoid owned-hand presentation SHALL use exact set/clear references only. Published source and generated animation evidence SHALL NOT depend on attachment, per-target, or per-hand scalar influence channels.

#### Scenario: Humanoid and equipment use exact hand reference
- **WHEN** a production humanoid hand reference targets an authored `Grip.Primary` or `Grip.Secondary`
- **THEN** publication accepts the reference without requiring a scalar hand/reference influence channel
- **AND** the resolved hand part is identified by the source hierarchy and exact authored anchor

#### Scenario: Pose authors per-target hand influence
- **WHEN** production source or composed pose content contains a per-target owned-part influence such as `partReferenceInfluence` or `partReferenceInfluences`
- **THEN** publication rejects that content under the pure-hand convention
- **AND** the author SHALL express reference lifetime through explicit set/clear topology rather than scalar weighting

#### Scenario: Attached model authors attachment reference influence
- **WHEN** an attached model pose authors clip-level `referenceInfluence`
- **THEN** publication rejects the pose as stale provider-incompatible animation authority
- **AND** the channel is not preserved as a separate attachment-vs-parent weight

#### Scenario: Rifle secondary grip retains exact target without weighting
- **WHEN** Rifle02 or another two-hand attachment exposes exact `Grip.Primary` and `Grip.Secondary`
- **THEN** publication may accept both exact grip targets
- **AND** no scalar influence channel is required to keep or clear either hand reference

## REMOVED Requirements

### Requirement: Attached-model pose may author attachment-reference influence
**Reason**: The pinned Hero.Voxel provider has removed clip-level attachment reference influence and no longer accepts it as animation data.

**Migration**: Remove the channel from reusable pose sets and local overrides, regenerate provider animation, and use explicit attachment topology for attached versus detached model-root ownership.
