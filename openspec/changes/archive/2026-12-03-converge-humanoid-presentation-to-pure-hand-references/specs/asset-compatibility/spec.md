# Spec Delta

## MODIFIED Requirements

### Requirement: General models may own externally referenceable visual parts
A reusable v4 general model SHALL keep one canonical `Body` root while allowing additional rigid child parts whose presentation may be externally referenced without changing root placement or attachment authority.

#### Scenario: Humanoid owns rigid hand parts
- **WHEN** a v4 general humanoid exposes weapon-driven owned-part references for its left or right hand
- **THEN** it authors `Hand.Left` and/or `Hand.Right` as rigid descendants of `Body`
- **AND** each `Hand.*` contains only that side's hand geometry and its exact `Hand.*.Anchor`
- **AND** shoulder, upper-arm, forearm, sleeve, and shoulder-armor silhouette geometry remains owned by `Body`
- **AND** compatibility accepts the multipart model when `Body` remains the single root/placement and attachment-parent authority
- **AND** the hand parts remain inside the same stable model identity

#### Scenario: Weapon-capable humanoid owns rigid upper-limb parts
- **WHEN** a v4 general humanoid uses `UpperLimb.Left` and/or `UpperLimb.Right` as weapon-driven owned parts
- **THEN** that partition is treated as obsolete for the canonical humanoid convention
- **AND** it SHALL be migrated to pure `Hand.Left` / `Hand.Right` parts before it is used as the standard for new weapon-capable humanoids

#### Scenario: Legacy avatar remains single-body
- **WHEN** an existing legacy `avatar` participates in reusable equipment compatibility
- **THEN** its existing single-rigid-`Body` contract remains valid and no owned-part migration is required

## ADDED Requirements

### Requirement: Owned hand references are exact and binary
An active humanoid owned-hand reference SHALL place the referenced hand from its authored anchor onto the exact target grip. Hand reference lifetime SHALL be set/clear state, not a scalar blend, and SHALL remain independent from attachment-level `referenceInfluence`.

#### Scenario: Active hand reference follows exact grip
- **WHEN** a compatible attachment exposes the exact target socket for an active `Hand.*` reference
- **THEN** the referenced hand follows that exact target through the owned-part reference contract
- **AND** no per-hand or per-target influence scalar changes the result

#### Scenario: Hand reference is absent or cleared
- **WHEN** no satisfiable owned-hand reference is active for a hand
- **THEN** that `Hand.*` remains on its authored `Body` hierarchy
- **AND** no grip target is inferred from attachment type, model name, or nearby socket names

#### Scenario: Attachment temporarily releases from Body socket
- **WHEN** attached-model `referenceInfluence` reduces the attachment's contribution from its Body-owned attachment socket while a hand should remain with the humanoid
- **THEN** the hand-to-grip reference is cleared independently
- **AND** the hand remains on its authored Body hierarchy while the attachment follows its release basis or authored motion

#### Scenario: Attachment is re-gripped
- **WHEN** the attachment returns to a hold state and the exact authored grip target is available
- **THEN** the applicable hand-to-grip reference may be established again
- **AND** no per-hand blend channel is required for the transition

### Requirement: Hand-held grip targets define pure-hand presentation
A humanoid hand-slot convention SHALL map the slot-owning `Hand.*` part to exact target `Grip.Primary` on the selected hand-compatible attachment and MAY map the opposite `Hand.*` part to exact target `Grip.Secondary` on that same attachment.

#### Scenario: Right-hand slot holds one-handed equipment
- **WHEN** compatible hand equipment is attached through a right-hand parent socket and exposes `Grip.Primary` but no `Grip.Secondary`
- **THEN** `Hand.Right` is eligible to reference `Grip.Primary`
- **AND** `Hand.Left` remains in its authored root hierarchy
- **AND** the physical attachment still uses the existing parent socket to `Mount` contract

#### Scenario: Left-hand slot holds one-handed equipment
- **WHEN** compatible hand equipment is attached through a left-hand parent socket and exposes `Grip.Primary` but no `Grip.Secondary`
- **THEN** `Hand.Left` is eligible to reference `Grip.Primary`
- **AND** `Hand.Right` remains in its authored root hierarchy
- **AND** the physical attachment still uses the existing parent socket to `Mount` contract

#### Scenario: Attached equipment exposes secondary grip
- **WHEN** a hand parent socket declares local-primary and opposite-secondary owned-part references and the selected attachment exposes both `Grip.Primary` and `Grip.Secondary`
- **THEN** the slot-owning hand may reference `Grip.Primary`
- **AND** the opposite hand may reference `Grip.Secondary`
- **AND** both presentation references target the same physical attachment identity

#### Scenario: Attached equipment omits secondary grip
- **WHEN** a hand parent socket declares an opposite-hand reference to `Grip.Secondary` but the selected compatible attachment omits that exact target
- **THEN** the slot-owning `Grip.Primary` reference remains eligible for presentation
- **AND** the missing secondary reference is omitted under existing partial-target semantics
- **AND** attachment compatibility remains governed by the existing capability and side contract

#### Scenario: Equipment semantics suggest another hand target
- **WHEN** form, classification, model name, gameplay role, or nearby socket names appear to imply a primary or secondary grip
- **THEN** compatibility uses only exact authored `Grip.Primary` and `Grip.Secondary` targets declared by the holder reference contract
- **AND** no alternative grip target is inferred

## REMOVED Requirements

### Requirement: Hand-held grip targets define upper-limb presentation
**Reason**: The rigid shoulder-through-hand `UpperLimb.*` convention is replaced by pure independently referenced `Hand.*` parts; Body now owns the remaining humanoid silhouette.

**Migration**: Replace each production `UpperLimb.Left` / `UpperLimb.Right` owned reference with `Hand.Left` / `Hand.Right`, keep `Hand.*.Anchor` and `Grip.*` frame identities, and use the new pure-hand requirement above.
