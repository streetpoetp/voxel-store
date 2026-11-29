# Spec Delta

## ADDED Requirements

### Requirement: Rigid-body avatar root origin is canonical
A reusable rigid-body avatar SHALL author its `Body` pivot at the geometric center of the neutral occupied Body bounds in source X/Y and at the minimum occupied source Z plane. `assemblyOrigin` SHALL continue to select `Body`, so the resulting model origin is centered on the neutral body footprint and grounded at its lowest occupied plane.

#### Scenario: Avatar has an integer-centered neutral Body
- **WHEN** the neutral occupied Body bounds produce an integer center in source X/Y
- **THEN** the authored Body pivot uses that integer X/Y center and the minimum occupied source Z value

#### Scenario: Avatar has a half-voxel neutral center
- **WHEN** the neutral occupied Body bounds produce a half-voxel center in source X or Y
- **THEN** the authored Body pivot uses the exact fractional center supported by Hero.Voxel rather than rounding to an adjacent voxel coordinate

#### Scenario: Avatar Body pivot is laterally offset
- **WHEN** a reusable rigid-body avatar authors a Body pivot whose source X or Y differs from the geometric center of its neutral occupied Body bounds
- **THEN** compatibility validation fails instead of accepting a laterally offset assembly origin or relying on preview/runtime compensation

#### Scenario: Avatar Body pivot is above or below the occupied base
- **WHEN** a reusable rigid-body avatar authors a Body pivot whose source Z differs from the minimum occupied source Z plane
- **THEN** compatibility validation fails instead of accepting an origin with unintended ground clearance or penetration

#### Scenario: Canonical pivot normalization preserves authored socket placement
- **WHEN** an avatar Body pivot is normalized while Body geometry and Body-parented socket source coordinates remain unchanged
- **THEN** socket placement remains fixed relative to the Body geometry and compatibility continues to resolve equipment from the authored socket frames without pair-specific correction
