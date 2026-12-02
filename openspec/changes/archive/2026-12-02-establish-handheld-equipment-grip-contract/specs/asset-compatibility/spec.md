# Spec Delta

## ADDED Requirements

### Requirement: Hand-held grip targets define upper-limb presentation
A humanoid hand-slot convention SHALL map the slot-owning upper limb to exact target `Grip.Primary` on the selected hand-compatible attachment and MAY map the opposite upper limb to exact target `Grip.Secondary` on that same attachment.

#### Scenario: Right-hand slot holds one-handed equipment
- **WHEN** compatible hand equipment is attached through a right-hand parent socket and exposes `Grip.Primary` but no `Grip.Secondary`
- **THEN** the right upper limb is eligible to reference `Grip.Primary`
- **AND** the left upper limb remains in its authored root hierarchy
- **AND** the physical attachment still uses the existing parent socket to `Mount` contract

#### Scenario: Left-hand slot holds one-handed equipment
- **WHEN** compatible hand equipment is attached through a left-hand parent socket and exposes `Grip.Primary` but no `Grip.Secondary`
- **THEN** the left upper limb is eligible to reference `Grip.Primary`
- **AND** the right upper limb remains in its authored root hierarchy
- **AND** the physical attachment still uses the existing parent socket to `Mount` contract

#### Scenario: Attached equipment exposes secondary grip
- **WHEN** a hand parent socket declares local-primary and opposite-secondary owned-part references and the selected attachment exposes both `Grip.Primary` and `Grip.Secondary`
- **THEN** the slot-owning upper limb may reference `Grip.Primary`
- **AND** the opposite upper limb may reference `Grip.Secondary`
- **AND** both presentation references target the same physical attachment identity

#### Scenario: Attached equipment omits secondary grip
- **WHEN** a hand parent socket declares an opposite-limb reference to `Grip.Secondary` but the selected compatible attachment omits that exact target
- **THEN** the slot-owning `Grip.Primary` reference remains eligible for presentation
- **AND** the missing secondary reference is omitted under existing partial-target semantics
- **AND** attachment compatibility remains governed by the existing capability and side contract

#### Scenario: Equipment semantics suggest another hand target
- **WHEN** form, classification, model name, gameplay role, or nearby socket names appear to imply a primary or secondary grip
- **THEN** compatibility uses only exact authored `Grip.Primary` and `Grip.Secondary` targets declared by the holder reference contract
- **AND** no alternative grip target is inferred
