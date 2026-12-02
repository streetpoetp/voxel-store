# Spec Delta

## MODIFIED Requirements

### Requirement: General models may own externally referenceable visual parts
A reusable v4 general model SHALL keep one canonical `Body` root while allowing additional rigid child parts whose presentation may be externally referenced without changing root placement or attachment authority.

#### Scenario: Humanoid owns rigid hand parts
- **WHEN** a v4 general humanoid exposes weapon-driven owned-part references for its left or right hand
- **THEN** it authors `Hand.Left` and/or `Hand.Right` as rigid descendants of `Body`
- **AND** each `Hand.*` contains only that side's hand geometry and its exact `Hand.*.Anchor`
- **AND** `Body` SHALL terminate at the torso and SHALL NOT contain lateral geometry that visually reads as an arm root or arm segment
- **AND** the torso SHALL terminate with a clear visual break before either independent `Hand.*`
- **AND** compatibility accepts the multipart model when `Body` remains the single root/placement and attachment-parent authority
- **AND** the hand parts remain inside the same stable model identity

#### Scenario: Body geometry implies an arm
- **WHEN** a weapon-capable humanoid uses `Hand.Left` or `Hand.Right` but its `Body` still contains lateral mass that can be read as the root or continuation of an arm
- **THEN** compatibility rejects that model as non-conforming to the canonical pure-hand humanoid convention
- **AND** moving or renaming the geometry inside `Body` does not make the model compliant while that arm reading remains

#### Scenario: Weapon-capable humanoid owns rigid upper-limb parts
- **WHEN** a v4 general humanoid uses `UpperLimb.Left` and/or `UpperLimb.Right` as weapon-driven owned parts
- **THEN** that partition is treated as obsolete for the canonical humanoid convention
- **AND** it SHALL be migrated to pure `Hand.Left` / `Hand.Right` parts before it is used as the standard for new weapon-capable humanoids

#### Scenario: Legacy avatar remains single-body
- **WHEN** an existing legacy `avatar` participates in reusable equipment compatibility
- **THEN** its existing single-rigid-`Body` contract remains valid and no owned-part migration is required
