# Spec Delta

## MODIFIED Requirements

### Requirement: Store source remains authoritative
The preview workspace SHALL derive selected assets and bake inputs from current authoritative Store publication state. It SHALL consume publication-validated model-local Generated artifacts in place and SHALL NOT require copied Unity-side authoring source, consumer-export packages, alternate identity records, or preview-time source regeneration.

#### Scenario: Published source is outside the Unity project
- **WHEN** a published asset has current generated Hero.Voxel geometry and optional animation under its model-local `Generated/` directory
- **THEN** preview baking reads those publication-validated generated artifacts in place and writes only derived Unity outputs inside the preview project

#### Scenario: Consumer export also exists
- **WHEN** the same published asset has been exported for a game consumer
- **THEN** preview continues to consume Store publication state directly and does not treat the consumer package as preview authority

#### Scenario: Preview outputs are deleted
- **WHEN** baked Unity preview outputs are removed while Store sources and generated publication inputs remain intact
- **THEN** the preview can reconstruct them without changing Store publication, Source authority, Generated authority, or consumer exports
