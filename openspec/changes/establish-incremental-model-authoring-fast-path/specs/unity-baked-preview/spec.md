# Spec Delta

## ADDED Requirements

### Requirement: Candidate preview bakes only the requested proof set
An explicit candidate preview or capture SHALL prepare only the named candidate assets and any directly required preview peers. It SHALL NOT rebake or delete unrelated published models as a side effect of focused candidate proof.

#### Scenario: One candidate is captured
- **WHEN** graphical candidate proof is requested for one standalone model
- **THEN** preview preparation bakes that model only and leaves unrelated published baked directories unchanged

#### Scenario: Candidate composition needs a peer
- **WHEN** candidate proof explicitly requires a compatible composed peer
- **THEN** preview preparation includes that peer in the bounded proof set without expanding to the complete published catalog

#### Scenario: Full grid refresh is requested
- **WHEN** the developer explicitly refreshes the canonical all-model Grid
- **THEN** preview preparation evaluates and prepares the complete current published plan as before

### Requirement: Unchanged baked preview content is reused deterministically
Derived baked assembly and animation assets SHALL be reusable when a deterministic bake fingerprint matches all inputs that can affect their output. A mismatch or missing derived asset SHALL force rebake; reuse SHALL NOT make baked content authoring or publication authority.

#### Scenario: Candidate inputs are unchanged
- **WHEN** generated geometry, generated animation input when applicable, semantic unit identity, provider contract, and baker contract match the recorded bake fingerprint
- **THEN** preview preparation reuses the existing baked assembly and animation assets instead of deleting and rebuilding them

#### Scenario: Generated model input changes
- **WHEN** any generated model input covered by the bake fingerprint changes
- **THEN** the prior baked result is treated as stale and the affected model is rebaked before review

#### Scenario: Provider or baker contract changes
- **WHEN** the provider workflow identity or bake contract included in the fingerprint changes
- **THEN** existing baked results using the previous fingerprint are invalidated and rebuilt before use

### Requirement: Incremental reuse preserves current proof validity
Reusing unchanged derived bake output SHALL preserve the same preview validation, named-pose coverage, provider-attested capture, and visual-review requirements as a fresh bake. Cached derived output SHALL NOT satisfy missing or stale proof acceptance by itself.

#### Scenario: Reused bake has no current visual acceptance
- **WHEN** unchanged baked output can be reused but the asset's required visual review is missing or stale
- **THEN** the bake may be displayed or captured, but the asset remains blocked at the applicable proof gate

#### Scenario: Reused bake is used for current capture
- **WHEN** a matching baked result is reused in a provider-attested capture
- **THEN** the capture still records current attestation and must pass the same visual acceptance rules as capture after a fresh bake
