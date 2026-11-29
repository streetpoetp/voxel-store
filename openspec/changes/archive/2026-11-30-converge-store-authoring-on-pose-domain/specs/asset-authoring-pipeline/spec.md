# Spec Delta

## ADDED Requirements

### Requirement: Source authoring resolves applicable pose profile
The canonical pipeline SHALL establish reusable pose authority at Intent through an explainable reuse/extend/create decision before Source composition. It SHALL reuse matching pose capability and choreography, extend only compatible physical-form coverage, create a profile only for a new pose archetype, and stop for explicit new-family design when current pose families cannot express the capability.

#### Scenario: New reusable model reuses an existing pose profile
- **WHEN** a model's kind, physical form, required pose families, and choreography intent fit an existing pose profile with current applicability
- **THEN** Intent resolves that existing pose profile and Source uses its approved reusable pose authority without creating another profile

#### Scenario: New physical form fits an existing pose archetype
- **WHEN** a physical form is not yet covered by an otherwise compatible pose profile and the required pose families and choreography intent fit that profile
- **THEN** Intent resolves an extend-profile-form decision and production remains blocked until the new applicability has current pose review and approval

#### Scenario: No existing pose profile fits
- **WHEN** current pose families can express the required capabilities but no existing profile represents the intended choreography archetype
- **THEN** Intent resolves a create-profile decision and the current asset becomes the explicit representative candidate for reusable pose development and approval

#### Scenario: Existing pose family can express specific choreography
- **WHEN** an asset needs choreography such as bite, pounce, chop, cast, open, or recoil that can be represented by an existing declared pose family
- **THEN** Intent keeps that pose family and expresses the difference through reusable pose choreography rather than creating a new global family only for the action wording

#### Scenario: Existing pose vocabulary cannot express a required capability
- **WHEN** an asset requires a reusable presentation capability that cannot be represented by any existing pose family without changing that family's meaning
- **THEN** Intent reports explicit new-family work and SHALL NOT silently add the family or continue production composition

### Requirement: Source consumes approved reusable poses
The Source stage SHALL consume the pose profile resolved at Intent and resolve every declared family to versioned, visually approved reusable pose data. Composition SHALL adapt that pose data to the current model's supported geometry, semantic frame, VPU, pivots, anchors, and provider channels without copying reusable curves into authoritative model geometry source.

#### Scenario: New model uses an existing approved pose profile
- **WHEN** a model enters Source with a valid pose profile and applicable approved reusable poses
- **THEN** effective provider composition contains the required named poses and variants with preserved names and loop policy while authoritative model geometry source remains geometry-only

#### Scenario: A physical form needs different choreography
- **WHEN** shared pose choreography is inappropriate for one supported physical form
- **THEN** Source resolves approved form-specific pose data or reports a blocked pose-authority requirement instead of applying inappropriate choreography

#### Scenario: Reusable pose data is not yet approved
- **WHEN** the resolved pose profile or newly extended applicability lacks current approved reusable pose coverage
- **THEN** production composition is blocked while the exact current asset may be used as the representative candidate for provisional pose development and review

### Requirement: Pose composition preserves model authority
Pose composition SHALL keep authoritative model geometry source free of copied reusable pose curves and SHALL NOT modify geometry, identity, palette, VPU, sockets, Mount, or other placement authority. Model-local pose overrides SHALL be explicit, traceable, and separately reviewed. Hero.Voxel SHALL remain the sole compiler and runtime animation authority.

#### Scenario: Reusable pose data is applied to different model dimensions
- **WHEN** the same approved pose authority is composed for two compatible models with different dimensions or VPU
- **THEN** each receives adapted provider animation data without copying raw coordinates or mutating model geometry authority

#### Scenario: Unchanged pose authority is recomposed
- **WHEN** selected pose revisions, model adaptation inputs, and local overrides are unchanged
- **THEN** composition produces equivalent effective provider animation output and does not rewrite model geometry source

#### Scenario: Model source duplicates reusable pose animation
- **WHEN** a pose-managed model source contains copied provider animation curves that duplicate Store reusable pose authority
- **THEN** Source reports duplicate authority and requires migration back to geometry-only model source

### Requirement: Pose profile resolution is explainable
The workflow SHALL expose the pose-profile decision for the current asset with its outcome, selected or proposed profile identity, pose-family set, and concise reasons for reuse, applicability extension, profile creation, or explicit new-family work.

#### Scenario: Existing pose profile is reused
- **WHEN** pose-profile resolution selects an existing profile
- **THEN** workflow state identifies the profile and reports that no new reusable pose-profile authority is required

#### Scenario: New pose profile is required
- **WHEN** no compatible existing choreography archetype exists but current pose families are sufficient
- **THEN** workflow state identifies create-profile, reports the proposed pose profile and family set, and does not report Source ready until reusable pose authority is established

#### Scenario: Resolution cannot decide safely
- **WHEN** available asset intent is insufficient to distinguish reuse, applicability extension, profile creation, or new-family work
- **THEN** workflow state reports the missing intent and SHALL NOT guess a reusable pose taxonomy change

## REMOVED Requirements

### Requirement: Source authoring resolves applicable animation profile
**Reason**: Store authoring now uses Pose as its first-class domain concept; the old animation-profile wording duplicates provider implementation terminology.
**Migration**: Use the replacement pose-profile requirement and preserve the same reuse/extend/create decision semantics.

### Requirement: Source consumes approved profile motion templates
**Reason**: Reusable Store authority is modeled as named poses rather than animation templates.
**Migration**: Resolve approved reusable poses from the selected pose profile and materialize them into Hero.Voxel animation data only at the provider boundary.

### Requirement: Template composition preserves asset authority
**Reason**: Template is no longer a first-class Store-domain concept.
**Migration**: Use pose composition while preserving geometry-only model source, explicit local overrides, and provider-owned compilation/runtime animation.

### Requirement: Profile resolution is explainable
**Reason**: The behavior remains required but its public Store-domain identity is pose-profile resolution.
**Migration**: Consume the replacement pose-profile resolution result and terminology.
