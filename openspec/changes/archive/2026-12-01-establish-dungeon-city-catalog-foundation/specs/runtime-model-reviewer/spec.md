# Spec Delta

## ADDED Requirements

### Requirement: Reviewer treats static general models as first-class subjects
A published general model with no pose profile SHALL remain fully selectable and inspectable in Focus mode using its baked assembly, measurements, camera, stage, lighting, shadow, and spatial reference. The reviewer SHALL not require or invent animation state for that subject.

#### Scenario: Static building is focused
- **WHEN** the selected review subject is a published static building model
- **THEN** Focus presents the building normally with model navigation, fit, camera controls, measurements, projection, lighting, and reference display available

#### Scenario: Static subject has no pose inventory
- **WHEN** the focused subject declares no pose profile
- **THEN** the reviewer exposes no fabricated current pose, previous/next pose, autoplay-pose progression, or animation requirement for that subject

#### Scenario: Static subject advances to another model
- **WHEN** model navigation or Auto Next Model advances away from a static subject
- **THEN** the next reviewable model is selected deterministically and its own static/pose-authored capabilities determine the available controls

### Requirement: Reviewer context choices derive from physical capabilities
The reviewer SHALL expose composed or isolated contexts only when current model interfaces and preview data support them. A general model SHALL not receive avatar/equipment context semantics solely from classification, naming, or collection membership.

#### Scenario: Legacy avatar is focused
- **WHEN** an existing avatar has deterministic compatible mounted equipment
- **THEN** its current mounted review behavior remains available through authored socket-to-Mount composition

#### Scenario: General model has no composition context
- **WHEN** a general model has no previewable compatible attachment interface
- **THEN** the reviewer presents it as the focused model without mounted/holder context controls

## MODIFIED Requirements

### Requirement: Reviewer supports explicit model and pose navigation
The reviewer SHALL expose previous/next model controls for every reviewable model and previous/next pose controls only when the current subject is pose-authored, with desktop keyboard equivalents while retaining touch-accessible UI controls.

#### Scenario: Model navigation is used
- **WHEN** the user invokes previous/next model or presses the corresponding ↑/↓ key
- **THEN** the reviewer moves deterministically to the previous/next reviewable model regardless of whether that model is static or pose-authored

#### Scenario: Pose navigation is used
- **WHEN** the current subject is pose-authored and the user invokes previous/next pose or presses the corresponding ←/→ key
- **THEN** the reviewer moves deterministically to the previous/next Tool-planned pose for the current subject

#### Scenario: Static model is selected
- **WHEN** the current subject has no pose profile
- **THEN** pose navigation is unavailable/inert for that subject and no synthetic pose is introduced

### Requirement: Pose autoplay and model auto-advance are independent
The reviewer SHALL expose `Autoplay Poses` only for pose-authored subjects and SHALL keep `Auto Next Model` independently usable for all reviewable models. Static subjects SHALL not fabricate a pose cycle merely to participate in model auto-advance.

#### Scenario: Looping pose autoplays
- **WHEN** Autoplay Poses is enabled for a looping pose on a pose-authored subject
- **THEN** the reviewer plays approximately two complete cycles before advancing to the next pose

#### Scenario: Non-looping pose autoplays
- **WHEN** Autoplay Poses is enabled for a non-looping pose on a pose-authored subject
- **THEN** the reviewer plays the pose once, holds its terminal state for approximately 0.4 seconds, then advances

#### Scenario: Pose sequence reaches its end
- **WHEN** Autoplay Poses reaches the final planned pose
- **THEN** the current model changes only when Auto Next Model is enabled; otherwise pose progression remains on the current model

#### Scenario: User manipulates the camera during autoplay
- **WHEN** the user orbits, pans, zooms, fits, or changes projection while poses or models autoplay
- **THEN** camera interaction remains available and does not pause or take ownership of the autoplay state unless an explicit reviewer control changes autoplay

#### Scenario: Static subject participates in auto-next
- **WHEN** a static subject is active and Auto Next Model is enabled
- **THEN** reviewer model progression can advance from that subject without running or inventing pose autoplay first
