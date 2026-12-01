# Spec Delta

## MODIFIED Requirements

### Requirement: General models may own externally referenceable visual parts
A reusable v4 general model SHALL keep one canonical `Body` root while allowing additional rigid child parts whose presentation may be externally referenced without changing root placement or attachment authority.

#### Scenario: Humanoid owns rigid hand parts
- **WHEN** an existing v4 humanoid still uses `Hand.Left` and/or `Hand.Right` as the externally referenced weapon-driven visual part
- **THEN** that hand-only partition is treated as the pre-convergence form and SHALL be migrated to the upper-limb convention before it is used as the standard for new weapon-capable humanoids

#### Scenario: Weapon-capable humanoid owns rigid upper-limb parts
- **WHEN** a v4 general humanoid exposes weapon-driven owned-part references for its left or right side
- **THEN** it authors `UpperLimb.Left` and/or `UpperLimb.Right` as rigid descendants of `Body`
- **AND** each `UpperLimb.*` contains that side's shoulder-through-hand visual geometry as one rigid owned part
- **AND** compatibility accepts the multipart model when `Body` remains the single root/placement and attachment-parent authority
- **AND** the upper-limb parts remain inside the same stable model identity

#### Scenario: Legacy avatar remains single-body
- **WHEN** an existing legacy `avatar` participates in reusable equipment compatibility
- **THEN** its existing single-rigid-`Body` contract remains valid and no owned-part migration is required
