# Spec Delta

## MODIFIED Requirements

### Requirement: Reference RequiredParts describe visual construction authority rather than rigid runtime partitioning
For target-driven reusable models, every declared `RequiredParts` id SHALL exist in the compiled assembly and retain exactly one accepted Part Sheet, while additional owned rigid child parts MAY exist under the same model identity when accepted Composition/Product Target/fidelity evidence governs the complete assembled visual.

#### Scenario: Body reference authority covers owned hand split
- **WHEN** an existing accepted humanoid package previously split only hand geometry into owned child parts under `RequiredParts: [Body]`
- **THEN** migration to the upper-limb partition does not require new standalone limb Part Sheets or a new reference-authority model

#### Scenario: Body reference authority covers owned upper-limb split
- **WHEN** an accepted humanoid reference package declares `RequiredParts: [Body]` and the compiled v4 model moves existing shoulder-through-hand geometry into `UpperLimb.Left` and/or `UpperLimb.Right` without changing the intended assembled visual
- **THEN** publication accepts those rigid owned upper-limb parts without requiring fabricated standalone upper-limb Part Sheets
- **AND** the Composition Sheet, Product Target, fidelity evidence, and `Body` Part Sheet remain the visual construction authority for the assembled model

#### Scenario: Declared required part is missing from compilation
- **WHEN** a reference package declares a required part id that does not exist in the current compiled assembly
- **THEN** publication fails before generated output can qualify as current

#### Scenario: RequiredParts mapping is incomplete or ambiguous
- **WHEN** a declared required part lacks exactly one accepted Part Sheet or a Part Sheet claims an id outside `RequiredParts`
- **THEN** the existing strict reference-package coverage gate still fails

### Requirement: General model root authority is canonical
Every newly populated general model SHALL publish a stable assembly origin and root pivot derived from its authored occupied geometry and declared root part so placement does not depend on consumer corrective offsets.

#### Scenario: Standalone grounded model publishes
- **WHEN** a standalone general model uses one canonical root part and has occupied geometry
- **THEN** its root pivot is horizontally centered on occupied bounds and grounded at the minimum authored vertical extent according to the canonical voxel-axis mapping

#### Scenario: Consumer corrective root offset would be required
- **WHEN** a model can only stand or align correctly after a consumer-specific root translation
- **THEN** publication fails until the authoritative model root/pivot is corrected

#### Scenario: Legitimate multipart model is authored
- **WHEN** a reusable model requires multiple authored parts for generic composition or motion
- **THEN** publication still requires one explicit assembly origin/root authority and does not require collapsing valid multipart structure into one rigid part
- **AND** canonical root-pivot validation derives horizontal center and grounded minimum from the complete assembled occupied bounds in bind pose rather than from root-part-only geometry
