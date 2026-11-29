# Spec Delta

## ADDED Requirements

### Requirement: Generated catalog projects attachment and pose coverage
Generated catalog/health output SHALL project attachment capability, anchor identity, side-aware slot addresses, counts by capability and side, compatible equipment-side policy, resolved animation profile, and structured model-local pose coverage with each declared pose family and its available authored variants.

#### Scenario: Equipment is cataloged with pose coverage
- **WHEN** a conforming equipment asset publishes
- **THEN** generated catalog state reports its form, attachment capability, Mount anchor, pose families, and model-local variant coverage without becoming their authority

#### Scenario: Avatar is cataloged with pose coverage
- **WHEN** a conforming avatar publishes
- **THEN** generated catalog state reports equipment slot capability separately from structured pose-family coverage for the avatar's authored poses

#### Scenario: Dotted pose family is projected
- **WHEN** a model declares pose family `Commit.Left` and publishes `Commit.Left`, `Commit.Left.V1`, and `Commit.Left.V2`
- **THEN** generated catalog state reports one pose family named `Commit.Left` with V1 and V2 takes and does not decompose `Left` into an animation-side semantic

### Requirement: Animation variants inherit pose-family loop policy
Every authored take SHALL follow the loop policy of its declared pose family. Loop behavior SHALL come from profile policy rather than from hard-coded interpretation of pose names such as Idle, Attack, Hit, Death, Drop, or locomotion names.

#### Scenario: Looping pose-family variant is valid
- **WHEN** a declared pose family has loop policy true and its `.V2` take is authored as looping
- **THEN** publication accepts that loop policy regardless of the pose family's name

#### Scenario: Non-looping pose-family variant has wrong loop policy
- **WHEN** a declared pose family has loop policy false and one of its variant takes is authored as looping
- **THEN** source validation fails

### Requirement: Named pose families may publish model-local animation variants
Every required or authored pose family SHALL publish its default take and the profile-required distinct variant takes. Additional takes MAY use canonical positive `V<n>` suffixes and SHALL remain local to their owning pose family and model.

#### Scenario: Pose family publishes multiple authored takes
- **WHEN** a model declares pose family `Chop` and authors `Chop`, `Chop.V1`, `Chop.V2`, and `Chop.V3`
- **THEN** publication projects one `Chop` pose family with three authored variants

#### Scenario: Dotted pose family publishes variants
- **WHEN** a model declares pose family `Commit.Left` and authors `Commit.Left` plus `Commit.Left.V1` through `Commit.Left.V3`
- **THEN** publication treats `Commit.Left` as the complete family name and the `V<n>` suffixes as that family's variants

#### Scenario: Variant identifier is malformed
- **WHEN** a take suffix does not match canonical `V<n>` with n greater than zero
- **THEN** publication rejects the variant identity

### Requirement: Pose family names are opaque except for canonical variant suffixes
Publication SHALL treat the declared pose-family name as an opaque model-local address. Dotted segments such as `Left`, `Right`, `Forward`, `Fire`, or other words MUST NOT acquire global side, gameplay, or fallback semantics; only a terminal canonical `.V<n>` suffix is interpreted as a variant take.

#### Scenario: Left is part of a pose-family name
- **WHEN** a profile declares `Commit.Left` and the model publishes `Commit.Left.V2`
- **THEN** publication records family `Commit.Left` variant V2 without creating a separate physical-side field for that animation

#### Scenario: Similar names are independent pose families
- **WHEN** one model declares both `Commit` and `Commit.Left`
- **THEN** publication treats them as two independent pose families unless profile policy explicitly requires both

#### Scenario: Existing semantic-looking name remains valid
- **WHEN** an equipment profile continues to declare pose family `Attack`
- **THEN** `Attack` remains a valid opaque pose-family name without becoming a privileged runtime event

## REMOVED Requirements

### Requirement: Generated catalog projects attachment and motion coverage
**Reason**: Catalog animation coverage is converging from globally parsed semantic motions/sides to opaque model-local pose families and variants.

**Migration**: Consume the replacement pose-family coverage projection; physical attachment side remains available through slot/attachment metadata.

### Requirement: Reusable semantic motions may publish model-local animation variants
**Reason**: Animation publication no longer relies on a global semantic-motion vocabulary or generic/side-qualified motion grammar.

**Migration**: Declare model-local pose families in the animation profile and publish the required default and `V<n>` takes for each family.

### Requirement: Animation variants inherit semantic loop policy
**Reason**: Loop policy remains required but no longer derives meaning from semantic motion names.

**Migration**: Use the replacement pose-family loop-policy requirement keyed by the profile's declared family.

### Requirement: Physical side and authored variant are independent animation qualifiers
**Reason**: Physical side must not be a globally parsed animation qualifier once pose names become opaque model-local addresses.

**Migration**: Encode any useful side distinction directly in a declared pose-family name such as `Commit.Left`; only the final canonical `.V<n>` suffix remains a structured authoring variant.
