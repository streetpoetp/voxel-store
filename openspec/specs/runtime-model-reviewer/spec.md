# runtime-model-reviewer Specification

## Purpose

Provides a focused one-model runtime review surface for evaluating current Voxel Store content with automatic pose/model progression and consistent camera interaction in Editor Play Mode and on real devices.

## Requirements

### Requirement: Reviewer presents one current review subject at a time
The runtime reviewer SHALL present exactly one selected current review subject at a time from current preview-derived baked content and SHALL keep Store authoring/publication authority outside the reviewer.

#### Scenario: Reviewer opens a published avatar
- **WHEN** the reviewer selects a currently published avatar
- **THEN** it presents that avatar as the active subject using its current baked provider assets and no other model is treated as the active portrait subject

#### Scenario: Reviewer state changes
- **WHEN** the reviewer changes selected model, pose, camera, autoplay, or review context
- **THEN** those changes remain transient review state and do not alter source YAML, profile/template policy, proof acceptance, seal, compatibility, or publication

### Requirement: Reviewer uses one cross-platform UI interaction model
The reviewer SHALL expose its controls through UI Toolkit and SHALL provide equivalent pointer camera interaction on desktop and mobile through the shared Hero Camera behavior.

#### Scenario: User drags with one pointer
- **WHEN** one primary/native pointer drags on the review viewport
- **THEN** the camera orbits around the current focus while the reviewed subject remains stationary

#### Scenario: User pans or zooms
- **WHEN** the user performs supported desktop pan/wheel input or mobile two-pointer pan/pinch input
- **THEN** the reviewer changes camera framing with equivalent focus-centered behavior rather than rotating or translating the subject

### Requirement: Orthographic and perspective are first-class review projections
The reviewer SHALL support both orthographic and perspective projection and SHALL preserve approximately equivalent apparent framing when projection changes.

#### Scenario: Projection changes
- **WHEN** the reviewer switches between perspective and orthographic
- **THEN** the current subject, focus, orbit orientation, and apparent subject scale are preserved rather than resetting to a default camera

### Requirement: Model selection controls camera fitting independently from animation
Selecting a different model SHALL automatically fit that model's current review envelope, while changing only the pose SHALL preserve the user's current camera until an explicit fit request.

#### Scenario: Active model changes
- **WHEN** previous/next model navigation selects another subject
- **THEN** the reviewer computes that subject's review bounds and automatically fits the camera

#### Scenario: Active pose changes
- **WHEN** previous/next pose navigation or autoplay selects another pose on the same subject
- **THEN** the existing camera focus/orbit/framing remains unchanged

#### Scenario: User explicitly refits
- **WHEN** the user invokes Fit or double-taps the review viewport
- **THEN** the reviewer refits the camera to the current motion envelope without changing the selected model or pose

### Requirement: Reviewer supports explicit model and pose navigation
The reviewer SHALL expose previous/next model and previous/next pose controls with desktop keyboard equivalents while retaining touch-accessible UI controls.

#### Scenario: Model navigation is used
- **WHEN** the user invokes previous/next model or presses the corresponding ↑/↓ key
- **THEN** the reviewer moves deterministically to the previous/next reviewable model

#### Scenario: Pose navigation is used
- **WHEN** the user invokes previous/next pose or presses the corresponding ←/→ key
- **THEN** the reviewer moves deterministically to the previous/next Tool-planned pose for the current subject

### Requirement: Pose autoplay and model auto-advance are independent
The reviewer SHALL expose independent `Autoplay Poses` and `Auto Next Model` controls so automatic pose progression can be used with or without automatic model progression.

#### Scenario: Looping pose autoplays
- **WHEN** Autoplay Poses is enabled for a looping pose
- **THEN** the reviewer plays approximately two complete cycles before advancing to the next pose

#### Scenario: Non-looping pose autoplays
- **WHEN** Autoplay Poses is enabled for a non-looping pose
- **THEN** the reviewer plays the pose once, holds its terminal state for approximately 0.4 seconds, then advances

#### Scenario: Pose sequence reaches its end
- **WHEN** Autoplay Poses reaches the final planned pose
- **THEN** the current model changes only when Auto Next Model is enabled; otherwise pose progression remains on the current model

#### Scenario: User manipulates the camera during autoplay
- **WHEN** the user orbits, pans, zooms, fits, or changes projection while poses or models autoplay
- **THEN** camera interaction remains available and does not pause or take ownership of the autoplay state unless an explicit reviewer control changes autoplay

### Requirement: Avatar review includes mounted equipment and equipment can be isolated
Avatar review SHALL present deterministic mounted equipment by default using current authored socket-to-Mount composition, while equipment review SHALL allow an isolated equipment context without changing composition authority.

#### Scenario: Avatar is reviewed
- **WHEN** a published avatar is selected and published equipment is available
- **THEN** the reviewer presents the avatar with deterministic mounted equipment through current provider attachment composition

#### Scenario: Equipment is isolated
- **WHEN** the reviewer selects the isolated equipment context
- **THEN** the equipment is presented as the focused review subject without inventing avatar-specific placement corrections or changing its source

### Requirement: Reviewer runtime is shared by Play Mode and Android
The same reviewer behavior SHALL run in Unity Editor Play Mode and an optional Android Player build, while ordinary preview/proof workflows SHALL NOT build an APK implicitly.

#### Scenario: Reviewer runs in Play Mode
- **WHEN** the developer launches the runtime reviewer in the preview Unity project
- **THEN** the reviewer executes through the same runtime UI, camera, model, composition, and autoplay logic intended for Player use

#### Scenario: Reviewer runs on Android
- **WHEN** an Android reviewer Player is explicitly built and launched
- **THEN** it exposes the same review model, controls, projections, autoplay behavior, and provider rendering semantics as Play Mode subject to device input differences already normalized by the camera input layer

#### Scenario: Ordinary preview flow runs
- **WHEN** the developer refreshes the canonical grid or runs existing capture/verification commands
- **THEN** no Android APK build is started as a side effect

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

### Requirement: Reviewer concentrates actionable controls in the bottom interaction deck
The runtime reviewer SHALL keep the upper and central viewport passive for game presentation and camera gestures while placing every explicit reviewer action in a touch-accessible bottom interaction deck.

#### Scenario: Reviewer UI is presented
- **WHEN** the reviewer is active
- **THEN** model identity, focused dimensions, VPU, and orientation may appear in the upper viewport only as non-actionable information and no explicit action control is placed there

#### Scenario: User navigates models
- **WHEN** the user uses the bottom model navigation row
- **THEN** previous/current/next model state is presented as one semantic row and model navigation preserves the existing deterministic selection and auto-fit behavior

#### Scenario: User navigates poses
- **WHEN** the user uses the bottom pose navigation row
- **THEN** previous/current/next pose state is presented as one semantic row and pose navigation preserves the existing camera without triggering a fit

#### Scenario: User changes reviewer options
- **WHEN** the user changes context, projection, Reference, Fit, Autoplay Poses, or Auto Next Model
- **THEN** those explicit controls are available from the bottom interaction deck and preserve their existing reviewer semantics

#### Scenario: User manipulates the viewport
- **WHEN** the user drags, pans, pinches, wheels, or double-taps the passive viewport
- **THEN** Hero Camera retains ownership of the corresponding camera interaction without navigation controls overlapping the primary viewing area

#### Scenario: Reviewer runs on desktop
- **WHEN** the reviewer is used with a keyboard
- **THEN** existing model/pose keyboard navigation remains available even though all visible actionable controls are concentrated in the bottom interaction deck

#### Scenario: Mobile safe area reserves bottom space
- **WHEN** the runtime reports a bottom safe-area inset
- **THEN** the interaction deck keeps its actionable controls inside that safe area instead of placing them under system UI

#### Scenario: Gesture guidance is not persistently needed
- **WHEN** the normal reviewer HUD is shown
- **THEN** the viewport is not permanently occupied by a gesture-help sentence and the bottom interaction deck remains focused on current controls and state

### Requirement: Reviewer UI scale is resolution-relative and DPI-independent
The runtime reviewer SHALL derive UI scale from the available screen resolution rather than physical device DPI so the same screen geometry produces comparable logical control sizes across desktop and mobile displays.

#### Scenario: High-DPI device opens the reviewer
- **WHEN** two devices expose equivalent screen resolution and safe-area geometry but report different physical DPI values
- **THEN** the reviewer presents equivalent logical control sizes and layout density on both devices

#### Scenario: Portrait device opens the reviewer
- **WHEN** the reviewer runs on a supported portrait screen
- **THEN** model, pose, and secondary controls remain readable and touch-accessible without DPI-driven enlargement or full-screen control expansion

#### Scenario: Landscape device opens the reviewer
- **WHEN** the same reviewer rotates to a supported landscape screen
- **THEN** the reviewer preserves equivalent UI density and reflows controls without switching to a separate interaction model

### Requirement: Reviewer interaction deck remains bounded inside the usable screen
The reviewer SHALL keep its interaction deck inside the runtime safe area and SHALL preserve a visible upper/central review viewport while allowing secondary controls to wrap responsively.

#### Scenario: Portrait controls wrap
- **WHEN** the available portrait width requires secondary controls to wrap
- **THEN** wrapping remains inside the safe area, the interaction deck does not exceed 40 percent of the usable panel height, and the viewport status remains unobscured

#### Scenario: Landscape controls fit more densely
- **WHEN** the reviewer has additional horizontal space in landscape
- **THEN** controls may use fewer wrapped rows while preserving the same navigation and option semantics

#### Scenario: Device reserves edge insets
- **WHEN** the runtime safe area reserves space on any screen edge
- **THEN** actionable reviewer controls remain within the safe area without changing model, pose, camera, or autoplay state

#### Scenario: Device orientation changes at runtime
- **WHEN** screen dimensions or safe-area geometry change while the reviewer is active
- **THEN** the reviewer recomputes responsive layout and safe-area insets without requiring scene recreation or resetting review state
