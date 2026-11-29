# Spec Delta

## MODIFIED Requirements

### Requirement: Preview delegates voxel semantics to pinned Hero.Voxel
The preview workspace SHALL consume the repository-owned Hero Studio compatibility package family from `Dependencies/hero-studio`, exposing `hero.studio` and its complete dependency closure as embedded packages, and SHALL delegate voxel bake/interpretation to that provider. Provider validation SHALL use current files plus the semantic workflow fingerprint without Git or version-control history. Package-root relocation alone SHALL NOT invalidate existing workflow evidence.

#### Scenario: Pinned provider is available
- **WHEN** preview refresh finds the repository-owned Hero Studio provider and its declared Hero.Voxel workflow fingerprint matches the current provider workflow file
- **THEN** Unity loads the complete compatibility package closure from that provider and bakes the unit's current publication-validated generated geometry and animation artifacts through its canonical Hero.Voxel APIs

#### Scenario: Repository-owned provider is available
- **WHEN** the provider files required by the lock are present under `Dependencies/hero-studio`
- **THEN** bootstrap exposes `hero.studio` and every required `hero.studio.*` transitive package as embedded package junctions
- **AND** those junctions point directly at the matching package roots in the pinned provider
- **AND** bootstrap does not copy or replace provider package source

#### Scenario: Package closure changes at the pinned provider
- **WHEN** the `hero.studio` aggregate gains or loses Hero Studio package dependencies
- **THEN** repeated bootstrap converges the embedded package junction set to the current dependency closure
- **AND** a stale generated Hero Studio junction outside that closure is removed
- **AND** a real non-link package directory is never deleted or replaced

#### Scenario: Hero.Voxel moves between Hero Studio package roots
- **WHEN** the provider only relocates Hero.Voxel from the former aggregate path to the `hero.studio.voxel` package without changing workflow behavior
- **THEN** provider workflow fingerprint validation preserves the existing semantic lock identity
- **AND** active Tool resolution uses the new physical package path

#### Scenario: Provider is missing or contract-incompatible
- **WHEN** the Hero Studio provider files are missing, the compatibility package graph is invalid, or the declared workflow fingerprint does not match the current provider workflow
- **THEN** preview refresh fails before baking or presenting new results

#### Scenario: Git is unavailable
- **WHEN** Git is not installed, is absent from `PATH`, or the working directory has no available version-control metadata
- **THEN** provider resolution, preview-plan, bootstrap verification, and preview refresh continue from repository files and declared fingerprints without invoking Git

#### Scenario: Full provider requires its declared render pipeline
- **WHEN** the resolved Hero Studio compatibility package closure declares and uses its supported render pipeline
- **THEN** the preview project configures that render pipeline rather than patching or replacing provider-owned preview shaders
