# Spec Delta

## MODIFIED Requirements

### Requirement: Source consumes approved reusable poses
The Source stage SHALL consume the pose profile resolved at Intent and resolve every declared family to versioned, visually approved reusable pose data whose takes have explicit family membership and descriptive runtime names. Composition SHALL preserve those identities while adapting motion to the current model without copying reusable curves into authoritative geometry source.

#### Scenario: New model uses an existing approved pose profile
- **WHEN** a model enters Source with a valid pose profile and applicable approved reusable poses
- **THEN** effective provider composition contains the required descriptive named takes with explicit family association and preserved loop policy while authoritative model geometry source remains geometry-only

#### Scenario: A physical form needs different choreography
- **WHEN** shared pose choreography is inappropriate for one supported physical form
- **THEN** Source resolves approved form-specific pose data or reports a blocked pose-authority requirement instead of applying inappropriate choreography

#### Scenario: Reusable pose data is not yet approved
- **WHEN** the resolved pose profile or newly extended applicability lacks current approved reusable pose coverage
- **THEN** production composition is blocked while the exact current asset may be used as the representative candidate for provisional pose development and review

## ADDED Requirements

### Requirement: Pose family and take identity are authored separately
Intent and reusable-pose authoring SHALL treat pose family as classification and pose take name as the exact model-local runtime address. A take name MUST be descriptive of visible motion and MUST NOT use an ordinal alias as its only distinguishing identity.

#### Scenario: Multiple takes share one family
- **WHEN** a blade profile needs several sweep motions
- **THEN** authoring may declare family `Sweep` with descriptive takes such as `Sweep.Horizontal`, `Sweep.Reverse`, and `Sweep.Wide`

#### Scenario: Ordinal alias is proposed
- **WHEN** a new take is named only by an abstract ordinal such as `Attack.V2` or `Sweep.V3`
- **THEN** authoring rejects that identity and requires a descriptive motion name plus explicit owning family

#### Scenario: Gameplay action wording differs from motion
- **WHEN** a consumer gameplay action named Attack is visually represented by body `Commit.Left` and weapon `Sweep.Horizontal`
- **THEN** Store authoring retains those model-local pose identities and does not rename either take to match the gameplay action

### Requirement: Generated animation preserves exact named-pose identity
Generation SHALL emit each approved take using its exact descriptive pose name and explicit family metadata. It SHALL NOT synthesize ordinal aliases or require runtime consumers to parse the clip name to recover family membership.

#### Scenario: Named pose is generated
- **WHEN** approved reusable authority resolves take `Thrust.Forward` in family `Thrust`
- **THEN** generated animation data preserves `Thrust.Forward` as the runtime clip identity and `Thrust` as explicit family metadata

#### Scenario: Re-generation is deterministic
- **WHEN** pose authority, model adaptation inputs, and local overrides are unchanged
- **THEN** generation reproduces the same named-pose identities and family associations without renumbering takes
