# Spec Delta

## MODIFIED Requirements

### Requirement: Reviewer exposes a stable world spatial reference
The runtime reviewer SHALL expose one toggleable spatial reference, enabled by default, using the canonical model frame with a fixed world `Y=0` reference plane, 1-unit major grid cadence, 0.25-unit subdivisions, a vertical unit ruler positioned beside the stable neutral measurement bounds, and `+X Right`, `+Y Up`, `-Z Forward` orientation.

#### Scenario: Reviewer opens a subject
- **WHEN** a model or review context becomes the active reviewer subject
- **THEN** the spatial reference is visible by default, the grid and orientation remain anchored to the canonical world frame, and the vertical ruler is placed beside the subject's neutral measurement bounds rather than at the chessboard edge

#### Scenario: Subject has authored clearance above origin
- **WHEN** the active subject's geometry is above the canonical `Y=0` model-origin plane
- **THEN** the reference plane and ruler baseline remain at `Y=0` so the authored clearance remains visible

#### Scenario: Pose playback changes subject bounds
- **WHEN** pose playback moves, rotates, drops, or otherwise changes the active subject's visible bounds
- **THEN** the grid, ruler, and world orientation remain fixed and the ruler does not chase the animated bounds

#### Scenario: Animation envelope expands beyond neutral measurement bounds
- **WHEN** the current model's motion envelope grows substantially beyond its neutral measurement bounds
- **THEN** the chessboard may expand to cover the review envelope while the ruler remains positioned beside the unchanged neutral measurement bounds

#### Scenario: Reference display is toggled
- **WHEN** the user disables or re-enables the Reference control
- **THEN** the reviewer hides or shows the spatial-reference presentation without changing model, pose, camera, composition, or autoplay state

#### Scenario: Camera is fitted
- **WHEN** automatic or explicit Fit computes reviewer framing
- **THEN** reference-overlay geometry is excluded from the fitted bounds
