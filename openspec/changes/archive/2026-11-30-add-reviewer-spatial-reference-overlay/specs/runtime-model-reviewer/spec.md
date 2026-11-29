# Spec Delta

## ADDED Requirements

### Requirement: Reviewer exposes a stable world spatial reference
The runtime reviewer SHALL expose one toggleable spatial reference, enabled by default, using the canonical model frame with a fixed world `Y=0` reference plane, 1-unit major grid cadence, 0.25-unit subdivisions, a vertical unit ruler, and `+X Right`, `+Y Up`, `-Z Forward` orientation.

#### Scenario: Reviewer opens a subject
- **WHEN** a model or review context becomes the active reviewer subject
- **THEN** the spatial reference is visible by default and remains anchored to the canonical world frame rather than the subject's animated bounds

#### Scenario: Subject has authored clearance above origin
- **WHEN** the active subject's geometry is above the canonical `Y=0` model-origin plane
- **THEN** the reference plane remains at `Y=0` so the authored clearance remains visible

#### Scenario: Pose playback changes subject bounds
- **WHEN** pose playback moves, rotates, drops, or otherwise changes the active subject's visible bounds
- **THEN** the grid, ruler, and world orientation remain fixed and do not chase the animated bounds

#### Scenario: Reference display is toggled
- **WHEN** the user disables or re-enables the Reference control
- **THEN** the reviewer hides or shows the spatial-reference presentation without changing model, pose, camera, composition, or autoplay state

#### Scenario: Camera is fitted
- **WHEN** automatic or explicit Fit computes reviewer framing
- **THEN** reference-overlay geometry is excluded from the fitted bounds

### Requirement: Reviewer reports stable focused-asset measurements
The runtime reviewer SHALL report the focused asset's neutral world-space width, height, and depth together with the baked asset's voxels-per-unit value, independently from composition framing and current animation pose.

#### Scenario: Avatar is reviewed
- **WHEN** an avatar is the active subject
- **THEN** the dimension readout reflects the avatar's neutral focused-asset bounds and the VPU from its baked assembly

#### Scenario: Mounted equipment is reviewed
- **WHEN** equipment is reviewed in mounted context
- **THEN** the dimension and VPU readout reflects the selected equipment asset rather than the holder-plus-equipment composition

#### Scenario: Equipment is reviewed in isolation
- **WHEN** equipment is reviewed in isolated context
- **THEN** the same focused equipment dimensions and baked VPU remain available without inventing terrain or attachment semantics

#### Scenario: Pose changes on the same focused asset
- **WHEN** manual navigation or autoplay selects another pose without changing model or review context
- **THEN** the displayed focused-asset dimensions and VPU remain unchanged

### Requirement: Reviewer exposes camera-relative orientation without changing world orientation
The reviewer SHALL expose a screen-space orientation compass derived from the canonical world axes and current review camera so users can distinguish model facing from current camera viewing direction.

#### Scenario: Camera orbits around the subject
- **WHEN** the user changes camera orbit
- **THEN** the world-space reference axes remain fixed while the screen-space compass updates to represent their camera-relative directions

#### Scenario: Projection changes
- **WHEN** the reviewer switches between orthographic and perspective projection
- **THEN** the compass continues to represent the same `+X Right`, `+Y Up`, and `-Z Forward` world axes without changing model facing

#### Scenario: Reviewer runs in Player
- **WHEN** the same runtime reviewer executes in Editor Play Mode or an explicitly built Android Player
- **THEN** the spatial reference, measurement readout, and orientation compass expose equivalent semantics without relying on Editor-only visualization
