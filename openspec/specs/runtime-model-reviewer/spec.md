# runtime-model-reviewer Specification

## Purpose

Provides a focused one-model runtime review surface for evaluating current Voxel Store content with automatic animation/model progression and consistent camera interaction in Editor Play Mode and on real devices.

## Requirements

### Requirement: Reviewer presents one current review subject at a time
The runtime reviewer SHALL present exactly one selected current review subject at a time from current preview-derived baked content and SHALL keep Store authoring/publication authority outside the reviewer.

#### Scenario: Reviewer opens a published avatar
- **WHEN** the reviewer selects a currently published avatar
- **THEN** it presents that avatar as the active subject using its current baked provider assets and no other model is treated as the active portrait subject

#### Scenario: Reviewer state changes
- **WHEN** the reviewer changes selected model, clip, camera, autoplay, or review context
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
Selecting a different model SHALL automatically fit that model's current review envelope, while changing only the animation SHALL preserve the user's current camera until an explicit fit request.

#### Scenario: Active model changes
- **WHEN** previous/next model navigation selects another subject
- **THEN** the reviewer computes that subject's review bounds and automatically fits the camera

#### Scenario: Active clip changes
- **WHEN** previous/next clip navigation or autoplay selects another clip on the same subject
- **THEN** the existing camera focus/orbit/framing remains unchanged

#### Scenario: User explicitly refits
- **WHEN** the user invokes Fit or double-taps the review viewport
- **THEN** the reviewer refits the camera to the current motion envelope without changing the selected model or clip

### Requirement: Reviewer supports explicit model and clip navigation
The reviewer SHALL expose previous/next model and previous/next clip controls with desktop keyboard equivalents while retaining touch-accessible UI controls.

#### Scenario: Model navigation is used
- **WHEN** the user invokes previous/next model or presses the corresponding ↑/↓ key
- **THEN** the reviewer moves deterministically to the previous/next reviewable model

#### Scenario: Clip navigation is used
- **WHEN** the user invokes previous/next clip or presses the corresponding ←/→ key
- **THEN** the reviewer moves deterministically to the previous/next Tool-planned clip for the current subject

### Requirement: Clip autoplay and model auto-advance are independent
The reviewer SHALL expose independent `Autoplay Clips` and `Auto Next Model` controls so automatic animation progression can be used with or without automatic model progression.

#### Scenario: Looping clip autoplays
- **WHEN** Autoplay Clips is enabled for a looping clip
- **THEN** the reviewer plays approximately two complete cycles before advancing to the next clip

#### Scenario: Non-looping clip autoplays
- **WHEN** Autoplay Clips is enabled for a non-looping clip
- **THEN** the reviewer plays the clip once, holds its terminal state for approximately 0.4 seconds, then advances

#### Scenario: Clip sequence reaches its end
- **WHEN** Autoplay Clips reaches the final planned clip
- **THEN** the current model changes only when Auto Next Model is enabled; otherwise clip progression remains on the current model

#### Scenario: User manipulates the camera during autoplay
- **WHEN** the user orbits, pans, zooms, fits, or changes projection while clips or models autoplay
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
