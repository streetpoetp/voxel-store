# Spec Delta

## MODIFIED Requirements

### Requirement: Reference RequiredParts describe visual construction authority rather than rigid runtime partitioning
For target-driven reusable models, every declared `RequiredParts` id SHALL exist in the compiled assembly and retain exactly one accepted Part Sheet, while additional owned rigid child parts MAY exist under the same model identity when accepted Composition/Product Target/fidelity evidence governs the complete assembled visual.

#### Scenario: Body reference authority covers owned hand split
- **WHEN** an accepted humanoid reference package declares `RequiredParts: [Body]` and the compiled v4 model keeps shoulder-through-forearm silhouette geometry in `Body` while splitting only hand geometry into `Hand.Left` and/or `Hand.Right`
- **THEN** publication accepts those rigid owned hand parts without requiring fabricated standalone hand Part Sheets
- **AND** the Composition Sheet, Product Target, fidelity evidence, and `Body` Part Sheet remain the visual construction authority for the assembled model

#### Scenario: Body reference authority covers owned upper-limb split
- **WHEN** a production weapon-capable humanoid keeps shoulder-through-hand geometry in `UpperLimb.Left` and/or `UpperLimb.Right`
- **THEN** publication treats that partition as obsolete relative to the canonical pure-hand convention
- **AND** the model SHALL migrate the weapon-driven owned parts to `Hand.Left` / `Hand.Right` before the convention is reused for new humanoid authoring

#### Scenario: Declared required part is missing from compilation
- **WHEN** a reference package declares a required part id that does not exist in the current compiled assembly
- **THEN** publication fails before generated output can qualify as current

#### Scenario: RequiredParts mapping is incomplete or ambiguous
- **WHEN** a declared required part lacks exactly one accepted Part Sheet or a Part Sheet claims an id outside `RequiredParts`
- **THEN** the existing strict reference-package coverage gate still fails

## ADDED Requirements

### Requirement: Published owned-hand references are binary
Production humanoid owned-hand presentation SHALL use exact set/clear references only. Published source and generated animation evidence SHALL NOT depend on per-target or per-hand scalar influence channels; attachment-level `referenceInfluence` remains a separate valid attached-model pose channel.

#### Scenario: Humanoid and equipment use exact hand reference
- **WHEN** a production humanoid hand reference targets an authored `Grip.Primary` or `Grip.Secondary`
- **THEN** publication accepts the reference without requiring a scalar hand/reference influence channel
- **AND** the resolved hand part is identified by the source hierarchy and exact authored anchor

#### Scenario: Pose authors per-target hand influence
- **WHEN** production source or composed pose content contains a per-target owned-part influence such as `partReferenceInfluence` or `partReferenceInfluences`
- **THEN** publication rejects that content under the pure-hand convention
- **AND** the author SHALL express hand release/re-grip through owned-reference lifetime instead of scalar weighting

#### Scenario: Attached model authors attachment reference influence
- **WHEN** an attached model pose authors valid clip-level `referenceInfluence`
- **THEN** publication continues to evaluate that channel under the existing attachment-reference-influence requirement
- **AND** that channel controls attachment-vs-parent presentation only
- **AND** it does not become a hand-to-grip weight

#### Scenario: Rifle secondary grip retains exact target without weighting
- **WHEN** Rifle02 or another two-hand attachment exposes exact `Grip.Primary` and `Grip.Secondary`
- **THEN** publication may accept both exact grip targets
- **AND** no per-target influence channel is required to keep or release either hand
