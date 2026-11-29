# Spec Delta

## ADDED Requirements

### Requirement: Focused review is Focus mode of the unified Voxel Preview
Focused one-model review SHALL run as Focus mode of the same Voxel Preview application that owns Grid mode, rather than as a separate review application or scene.

#### Scenario: User enters Focus from Grid
- **WHEN** a reviewable grid model is selected and the user enters Focus
- **THEN** the preview keeps that model identity selected, replaces Grid presentation with focused presentation, and fits the same runtime camera to the focused review envelope

#### Scenario: User returns to Grid
- **WHEN** the user leaves Focus
- **THEN** the preview restores Grid presentation with the previously focused model still selected and without creating a second preview world

#### Scenario: Focus content is rebuilt
- **WHEN** the preview transitions from Grid to Focus or back
- **THEN** presenter-owned model instances may be disposed and rebuilt from current preview data while selected-model identity and shared preview state remain transient and preserved

### Requirement: Grid and Focus share one preview environment
Grid and Focus SHALL use the same runtime camera convention, game stage, lighting, spatial-reference contract, and preview-world state; mode differences SHALL be limited to content presentation and mode-appropriate controls.

#### Scenario: Mode changes
- **WHEN** the preview switches between Grid and Focus
- **THEN** canonical ground, key light, background, camera projection/orientation convention, and spatial-reference semantics remain consistent across both modes

#### Scenario: Reference display changes
- **WHEN** Reference is toggled in either mode
- **THEN** the measurement/reference overlay changes visibility without removing the always-on game ground, lighting, or subject shadows

## MODIFIED Requirements

### Requirement: Reviewer presents a stable game-preview stage
The runtime reviewer SHALL present Focus mode on the same always-on game-preview stage used by Grid mode, with a canonical world `Y=0` ground, stable directional lighting, and visible real-time subject shadows suitable for comparing models across Play Mode and Player.

#### Scenario: Reviewer opens a subject
- **WHEN** any reviewable avatar or equipment subject becomes active in Focus mode
- **THEN** the subject is shown with the shared preview ground and stable key-light environment rather than a separate reviewer-only stage

#### Scenario: Opaque voxel subject is reviewed
- **WHEN** an opaque Hero.Voxel subject is rendered on the game-preview stage
- **THEN** the existing runtime voxel rendering path casts a directional-light shadow onto the preview ground and can receive supported lighting/shadow response

#### Scenario: Reference overlay is disabled
- **WHEN** the user turns Reference off
- **THEN** the game ground, lighting, and subject shadow remain visible while only the inspection reference grid, ruler, axes, measurements, and compass are hidden

#### Scenario: Reference overlay is enabled
- **WHEN** the user turns Reference on
- **THEN** the inspection reference is layered over the same game-preview stage without replacing the shadow-receiving ground or changing subject lighting

#### Scenario: Reviewer framing is fitted
- **WHEN** automatic or explicit Fit computes Focus-mode camera framing
- **THEN** the preview ground, lighting helpers, and reference overlay remain excluded from the focused subject fit envelope
