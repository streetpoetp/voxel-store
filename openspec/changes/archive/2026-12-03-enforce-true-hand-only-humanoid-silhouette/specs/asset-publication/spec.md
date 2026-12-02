# Spec Delta

## MODIFIED Requirements

### Requirement: Reference RequiredParts describe visual construction authority rather than rigid runtime partitioning
For target-driven reusable models, every declared `RequiredParts` id SHALL exist in the compiled assembly and retain exactly one accepted Part Sheet, while additional owned rigid child parts MAY exist under the same model identity when accepted Composition/Product Target/fidelity evidence governs the complete assembled visual.

#### Scenario: Body reference authority covers owned hand split
- **WHEN** an accepted humanoid reference package declares `RequiredParts: [Body]` and the compiled v4 model splits only hand geometry into `Hand.Left` and/or `Hand.Right`
- **THEN** publication accepts those rigid owned hand parts without requiring fabricated standalone hand Part Sheets only when the assembled model preserves the accepted true hand-only silhouette
- **AND** `Body` SHALL terminate at the torso and SHALL NOT retain lateral geometry that can visually imply an arm root or arm continuation
- **AND** the assembled silhouette SHALL show a clean torso edge and visible empty separation before each independent hand
- **AND** the Composition Sheet, Product Target, fidelity evidence, and `Body` Part Sheet remain the visual construction authority for the assembled model

#### Scenario: Body-owned arm silhouette contradicts pure-hand authority
- **WHEN** a candidate weapon-capable humanoid exposes `Hand.Left` and/or `Hand.Right` but its compiled `Body` preserves lateral geometry that visually suggests an arm
- **THEN** publication rejects the candidate as non-conforming to the canonical pure-hand convention
- **AND** the candidate SHALL remain unpublished/current-failing until source and derived visual evidence are regenerated from a torso-only silhouette with visible Body-to-hand separation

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
