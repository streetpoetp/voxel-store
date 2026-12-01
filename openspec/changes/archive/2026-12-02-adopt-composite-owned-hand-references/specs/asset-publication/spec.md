# Spec Delta

## ADDED Requirements

### Requirement: General model manifests may declare owned-part reference intent on parent sockets
A reusable general-model parent socket SHALL be allowed to declare zero or more owned-part reference entries using an authored part anchor and an exact target socket name, while the root-owned part itself remains identified by source hierarchy.

#### Scenario: Manifest declares a referenced hand anchor
- **WHEN** a v4 model parent socket declares `partAnchor: Hand.Right.Anchor` and `targetSocket: Grip.Primary`
- **THEN** publication resolves the owned part from the authored parent of `Hand.Right.Anchor`
- **AND** it does not require duplicating a separate hand model identity or gameplay role in the manifest

#### Scenario: Manifest socket omits reference metadata
- **WHEN** a parent socket declares no owned-part references
- **THEN** publication accepts it under the existing interface contract without fabricating reference fields

#### Scenario: Part anchor is not directly owned by a part
- **WHEN** a declared part anchor is missing or is not authored directly on one unambiguous root-owned part
- **THEN** publication fails with the invalid authored frame instead of inferring a part from naming

### Requirement: Attached models may expose reference-target sockets in addition to their attachment anchor
An attachable model SHALL retain its existing attachment anchor authority while allowing additional authored sockets that can serve as exact owned-part reference targets.

#### Scenario: Equipment exposes Mount and Grip.Primary
- **WHEN** equipment authors `Mount` as its attachment anchor and also authors `Grip.Primary` as a reference-target socket
- **THEN** publication keeps `Mount` as the sole attachment anchor for that equipment contract
- **AND** `Grip.Primary` is available only as an exact presentation reference target

#### Scenario: Additional socket resembles an attachment capability
- **WHEN** an additional reference-target socket has a name that resembles a hand, grip, weapon, or other semantic concept
- **THEN** publication does not promote it to a compatibility capability or child anchor unless separately declared by the existing physical-interface contract

### Requirement: Publication validates owned-part references against concrete compatible content
Owned-part reference declarations SHALL be validated against current source hierarchy and exact target frames for each concrete compatible pair that uses them.

#### Scenario: Compatible child satisfies every target
- **WHEN** a parent/child pair matches existing physical interfaces and the child exposes all exact target sockets required by the selected parent socket
- **THEN** publication may retain that pair as valid owned-part-reference composition evidence

#### Scenario: Compatible child misses a reference target
- **WHEN** a pair matches existing attachment interfaces but the child lacks one or more exact sockets named by optional owned-part references
- **THEN** publication keeps the attachment pair valid
- **AND** derived composition data exposes only the owned-part references whose exact target sockets are present on that child
- **AND** the missing target remains represented in pair fingerprint/evidence identity so adding it later invalidates the affected pair

### Requirement: Reference RequiredParts describe visual construction authority rather than rigid runtime partitioning
For target-driven reusable models, every declared `RequiredParts` id SHALL exist in the compiled assembly and retain exactly one accepted Part Sheet, while additional owned rigid child parts MAY exist under the same model identity when accepted Composition/Product Target/fidelity evidence governs the complete assembled visual.

#### Scenario: Body reference authority covers owned hand split
- **WHEN** an accepted humanoid reference package declares `RequiredParts: [Body]` and the compiled v4 model splits existing hand geometry into owned child parts without changing the intended assembled visual
- **THEN** publication accepts the rigid child parts without requiring fabricated standalone hand Part Sheets
- **AND** the Composition Sheet, Product Target, fidelity evidence, and `Body` Part Sheet remain the visual construction authority for the assembled model

#### Scenario: Declared required part is missing from compilation
- **WHEN** a reference package declares a required part id that does not exist in the current compiled assembly
- **THEN** publication fails before generated output can qualify as current

#### Scenario: RequiredParts mapping is incomplete or ambiguous
- **WHEN** a declared required part lacks exactly one accepted Part Sheet or a Part Sheet claims an id outside `RequiredParts`
- **THEN** the existing strict reference-package coverage gate still fails

### Requirement: Derived publication data projects owned-part reference identity without becoming authority
Generated catalog, health, and preview-plan data SHALL project resolved owned-part reference frames needed by downstream review while keeping source manifest and VoxelSpec hierarchy authoritative.

#### Scenario: Referenced socket is projected
- **WHEN** a published or candidate model socket has valid owned-part references
- **THEN** derived data exposes the parent socket, resolved root-owned part, authored part-anchor frame, and exact child target frame needed for deterministic preview composition

#### Scenario: Empty socket is projected
- **WHEN** a valid parent socket has no reference declarations or currently has no compatible child choices
- **THEN** derived data preserves that empty state without synthesizing a visual model, reference target, or pair-specific correction
