# Spec Delta

## ADDED Requirements

### Requirement: Active attachments are exact-mounted to the current binding reference
While a reusable child remains attached, compatibility SHALL treat its model root as exactly placed from the current parent socket and authored child Mount/bind anchor. Model-local part animation SHALL NOT weaken that binding.

#### Scenario: Body socket moves while child remains attached
- **WHEN** body animation or body movement changes the selected equipment socket while the child remains attached
- **THEN** provider composition places the child model root from the current socket and bind-Mount reference
- **AND** the child keeps its independent model-local playback

#### Scenario: Held equipment animates its authored part
- **WHEN** a held equipment pose animates position or rotation on its authored visible part
- **THEN** compatibility permits that local motion
- **AND** the equipment model root remains exactly mounted to the current binding reference

#### Scenario: Independent model-root motion is required
- **WHEN** a consumer needs the equipment model root to move independently from the holder
- **THEN** the attachment is explicitly removed or detached before that independent motion begins
- **AND** compatibility does not represent the detached trajectory as an attached pose state

## MODIFIED Requirements

### Requirement: Compatibility uses independent authored motion pairs
Compatibility SHALL evaluate current compatible physical pairs and slots with independently selected exact body and equipment clips and phases. Every authored attached take SHALL be exercised at meaningful ordered checkpoints without requiring shared motion names or a Cartesian product of all takes.

#### Scenario: Body and equipment use different motion families
- **WHEN** the body plays WalkForward, Glide, Fly, Hit or Death and equipment lacks that family
- **THEN** compatibility uses an applicable independently selected held/local equipment take such as Idle, Strike, Swing, Release, Cast, Aim, or Reload rather than fabricating a matching family

#### Scenario: Each authored take has compatibility coverage
- **WHEN** compatibility evaluates a physical pair and slot
- **THEN** each body take is covered with held equipment, each attached equipment take with a compatible body state, and mixed scenarios include independent phases plus exact-mounted behavior while the body reference moves

#### Scenario: Proof requests an absent exact clip
- **WHEN** an explicit compatibility case names a clip absent from the selected model
- **THEN** validation fails with the exact model and clip rather than substituting a fallback

#### Scenario: Compatibility evidence is stale
- **WHEN** a profile, source, applicable effective animation, provider or compatibility convention changes
- **THEN** evidence records exact clip names, ordered independent phases, current input identity and results and obsolete shared-motion evidence cannot satisfy publication

### Requirement: Owned hand references are exact and binary
An active humanoid owned-hand reference SHALL place the referenced hand from its authored anchor onto the exact target grip. Hand reference lifetime SHALL be explicit set/clear state; no attachment, hand, or per-target scalar influence participates in the relationship.

#### Scenario: Active hand reference follows exact grip
- **WHEN** a compatible attachment exposes the exact target socket for an active `Hand.*` reference
- **THEN** the referenced hand follows that exact target through the owned-part reference contract
- **AND** no per-hand or per-target influence scalar changes the result

#### Scenario: Hand reference is absent or cleared
- **WHEN** no satisfiable owned-hand reference is active for a hand
- **THEN** that `Hand.*` remains on its authored `Body` hierarchy
- **AND** no grip target is inferred from attachment type, model name, or nearby socket names

#### Scenario: Attachment temporarily releases from Body socket
- **WHEN** a consumer explicitly removes or detaches the attachment targeted by an active hand reference
- **THEN** the hand-to-grip reference is cleared as part of the topology transition
- **AND** the hand resumes its authored Body hierarchy without retaining the detached target transform

#### Scenario: Attachment is re-gripped
- **WHEN** compatible equipment is attached again and the exact authored grip target is available
- **THEN** the applicable hand-to-grip reference may be explicitly established again
- **AND** no scalar blend channel is required for the transition

## REMOVED Requirements

### Requirement: Animated attachment uses current body socket and equipment bind Mount
**Reason**: The old requirement allowed sampled reference influence to weaken a live binding and retain a release basis. The pinned provider now makes every current binding exact to the live socket/bind anchor.

**Migration**: Use the new exact-mounted attachment requirement. Keep held motion in model-local part tracks; use explicit detach/remove before independent model-root motion.

### Requirement: Attachment-reference influence is model-local presentation data
**Reason**: Clip-level attachment reference influence no longer exists in Hero.Voxel and must not remain as Store presentation authority.

**Migration**: Remove the channel from reusable/local pose content. Attachment authority is represented only by topology.

### Requirement: Drop is terminal equipment presentation
**Reason**: The old Store Drop family encoded detached world motion while the equipment remained logically attached, duplicating detached-object lifecycle inside pose animation.

**Migration**: Remove Drop from attached equipment pose profiles/sets. Consumers that need a drop, throw, flight, or settle presentation explicitly detach the model and own its independent scene trajectory.
