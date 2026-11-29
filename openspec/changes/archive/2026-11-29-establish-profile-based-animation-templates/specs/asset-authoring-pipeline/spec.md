# Spec Delta

## ADDED Requirements

### Requirement: Source consumes approved profile motion templates
The Source stage SHALL resolve the applicable profile and physical form to versioned, visually approved reusable templates for every declared animation family. It SHALL apply templates to the current model using its dimensions, semantic frame, VPU and actual pivot or Mount rather than inventing unrelated curves per asset.

#### Scenario: New model uses an existing approved profile
- **WHEN** a model enters Source with a valid profile and an applicable approved template set
- **THEN** the model receives the required default and V1/V2/V3 takes with preserved names and loop policy and no irrelevant families

#### Scenario: A physical form needs different choreography
- **WHEN** a generic profile take is inappropriate for the model form
- **THEN** Source resolves an approved form-specific take or reports a blocked template requirement instead of applying an inappropriate motion

#### Scenario: Template is not yet approved
- **WHEN** no applicable approved template exists
- **THEN** production application is blocked while an explicitly selected representative candidate can be used for template development and review without publication

### Requirement: Template composition preserves asset authority
Application SHALL keep authoritative model *.voxel.yaml geometry-only and compose reusable motion into an in-memory effective VoxelSpec without modifying geometry, identity, palette, VPU, sockets or Mount. Model-local overrides SHALL be explicit, traceable and separately reviewed. Hero.Voxel SHALL remain the sole compiler and runtime authority.

#### Scenario: Applying a template to a different size model
- **WHEN** the same template is applied to two valid models of different dimensions or VPU
- **THEN** each receives adapted semantic motion and appropriate reference-plane alignment without copied raw voxel coordinates

#### Scenario: Reapplying an unchanged template
- **WHEN** the selected revisions, model adaptation inputs and overrides are unchanged
- **THEN** application produces equivalent effective composed motion and does not erase approved local overrides or copy template curves into model YAML

#### Scenario: Model source contains duplicated animation curves
- **WHEN** a template-managed model *.voxel.yaml contains an animations block
- **THEN** Source reports duplicate animation authority and requires migration to geometry-only source rather than merging or preferring the copied curves

#### Scenario: Existing model receives an updated template
- **WHEN** an applicable template revision changes
- **THEN** the same asset returns to its earliest affected pipeline stage and completes generation, visual proof, compatibility, seal and publication in canonical order

#### Scenario: Local adaptation is unsupported
- **WHEN** adaptation cannot preserve the intended trajectory using the existing rigid geometry and supported channels
- **THEN** application reports the specific limitation and does not synthesize a placeholder or change the model construction
