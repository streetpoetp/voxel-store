# Spec Delta

## ADDED Requirements

### Requirement: Interface profiles define reusable physical contract expectations
An `interface.profile` SHALL identify a reusable physical-interface contract for models that adopt one. The profile MAY require named capabilities/frames, but concrete compatibility SHALL still be established only from the model's authored sockets, anchors, owned-part references, and exact target frames.

#### Scenario: Combat holder adopts handheld-holder profile
- **WHEN** a combat actor declares a handheld-holder interface profile
- **THEN** validation checks the authored holder frames required by that profile before the model can publish

#### Scenario: Profile names are compatible but frames are absent
- **WHEN** two models declare semantically related interface profiles but their authored socket/anchor frames do not form a compatible pair
- **THEN** compatibility does not infer or fabricate an attachment relationship

#### Scenario: Model has no interface profile
- **WHEN** a model has no reusable physical-interface contract
- **THEN** it may omit `interface.profile` and remains outside profile-driven attachment validation

## MODIFIED Requirements

### Requirement: Physical interfaces determine general-model compatibility participation
A reusable model SHALL participate in attachment compatibility only through explicitly authored parent-socket and child-anchor interfaces that satisfy any declared interface profile. Domain, role, morphology, form, traits, style profile, pose profile, naming, or Collection membership SHALL NOT by themselves create an attachment relationship.

#### Scenario: Parent and child capabilities match
- **WHEN** one model exposes a parent socket capability compatible with another model's child anchor capability
- **THEN** the pair is eligible for concrete physical compatibility evaluation using their authored socket/anchor frames

#### Scenario: Model exposes no attachment interfaces
- **WHEN** a building, prop, environment piece, creature, or other reusable model exposes neither a relevant parent socket nor child anchor
- **THEN** that model does not enter attachment-pair compatibility proof and can publish without fabricated attachment evidence

#### Scenario: Classification suggests a relationship but interfaces do not
- **WHEN** domain/role/morphology or interface-profile naming suggests a holder/attachment relationship but authored frames do not form a compatible capability pair
- **THEN** compatibility does not infer a relationship from classification, profile identity, naming, game purpose, or Collection membership

#### Scenario: Model exposes both socket and anchor interfaces
- **WHEN** a reusable modular model can host one child and attach as a child to another model
- **THEN** each declared interface is evaluated independently and the model is not forced into an exclusive legacy avatar/equipment kind

### Requirement: Legacy avatar and equipment interfaces remain compatible
Physical interfaces authored by the 25 legacy avatar/equipment assets SHALL survive their explicit migration to unified `model.*` identities. Existing `Equip.*`, `Mount`, `Grip.Primary`, `Grip.Secondary`, owned-hand references, and compatible concrete pair behavior SHALL remain valid unless an explicit interface redesign changes them.

#### Scenario: Legacy avatar and equipment are evaluated
- **WHEN** a migrated former avatar exposes its existing compatible `Equip.*` socket and a migrated former equipment model exposes its existing `Mount` anchor
- **THEN** compatibility continues to evaluate that concrete pair using the same authored socket-to-Mount physical contract under their new model identities

#### Scenario: Generalization is adopted
- **WHEN** a legacy avatar/equipment pair changes only kind, id/UnitRef, purpose classification, path, and profile metadata
- **THEN** its physical interface frames are preserved and compatibility evidence is re-keyed or regenerated rather than replaced by classification-only assumptions

### Requirement: Hand-held grip targets define pure-hand presentation
A humanoid hand-slot convention SHALL map the slot-owning `Hand.*` part to exact target `Grip.Primary` on the selected hand-compatible attached model and MAY map the opposite `Hand.*` part to exact target `Grip.Secondary` on that same attachment.

#### Scenario: Right-hand slot holds one-handed equipment
- **WHEN** a compatible handheld model is attached through a right-hand parent socket and exposes `Grip.Primary` but no `Grip.Secondary`
- **THEN** `Hand.Right` is eligible to reference `Grip.Primary`
- **AND** `Hand.Left` remains in its authored root hierarchy
- **AND** the physical attachment still uses the existing parent socket to `Mount` contract

#### Scenario: Left-hand slot holds one-handed equipment
- **WHEN** a compatible handheld model is attached through a left-hand parent socket and exposes `Grip.Primary` but no `Grip.Secondary`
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
- **WHEN** form, domain, role, classification, model name, interface profile, or nearby socket names appear to imply a primary or secondary grip
- **THEN** compatibility uses only exact authored `Grip.Primary` and `Grip.Secondary` targets declared by the holder reference contract
- **AND** no alternative grip target is inferred
