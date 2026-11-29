# Spec Delta

## ADDED Requirements

### Requirement: Reviewer presents a stable game-preview stage
The runtime reviewer SHALL present the focused subject on an always-on game-preview stage with a canonical world `Y=0` ground, stable directional lighting, and visible real-time subject shadows suitable for comparing models across Play Mode and Player.

#### Scenario: Reviewer opens a subject
- **WHEN** any reviewable avatar or equipment subject becomes active
- **THEN** the subject is shown with the same reviewer ground and stable key-light environment rather than a lightless inspection-only viewport

#### Scenario: Opaque voxel subject is reviewed
- **WHEN** an opaque Hero.Voxel subject is rendered on the game-preview stage
- **THEN** the existing runtime voxel rendering path casts a directional-light shadow onto the reviewer ground and can receive supported lighting/shadow response

#### Scenario: Reference overlay is disabled
- **WHEN** the user turns Reference off
- **THEN** the game ground, lighting, and subject shadow remain visible while only the inspection reference grid, ruler, axes, measurements, and compass are hidden

#### Scenario: Reference overlay is enabled
- **WHEN** the user turns Reference on
- **THEN** the inspection reference is layered over the same game-preview stage without replacing the shadow-receiving ground or changing subject lighting

#### Scenario: Reviewer framing is fitted
- **WHEN** automatic or explicit Fit computes camera framing
- **THEN** the reviewer ground, lighting helpers, and reference overlay remain excluded from the subject fit envelope

### Requirement: Reviewer concentrates actionable controls in the bottom interaction deck
The runtime reviewer SHALL keep the upper and central viewport passive for game presentation and camera gestures while placing every explicit reviewer action in a touch-accessible bottom interaction deck.

#### Scenario: Reviewer UI is presented
- **WHEN** the reviewer is active
- **THEN** model identity, focused dimensions, VPU, and orientation may appear in the upper viewport only as non-actionable information and no explicit action control is placed there

#### Scenario: User navigates models
- **WHEN** the user uses the bottom model navigation row
- **THEN** previous/current/next model state is presented as one semantic row and model navigation preserves the existing deterministic selection and auto-fit behavior

#### Scenario: User navigates clips
- **WHEN** the user uses the bottom clip navigation row
- **THEN** previous/current/next clip state is presented as one semantic row and clip navigation preserves the existing camera without triggering a fit

#### Scenario: User changes reviewer options
- **WHEN** the user changes context, projection, Reference, Fit, Autoplay Clips, or Auto Next Model
- **THEN** those explicit controls are available from the bottom interaction deck and preserve their existing reviewer semantics

#### Scenario: User manipulates the viewport
- **WHEN** the user drags, pans, pinches, wheels, or double-taps the passive viewport
- **THEN** Hero Camera retains ownership of the corresponding camera interaction without navigation controls overlapping the primary viewing area

#### Scenario: Reviewer runs on desktop
- **WHEN** the reviewer is used with a keyboard
- **THEN** existing model/clip keyboard navigation remains available even though all visible actionable controls are concentrated in the bottom interaction deck

#### Scenario: Mobile safe area reserves bottom space
- **WHEN** the runtime reports a bottom safe-area inset
- **THEN** the interaction deck keeps its actionable controls inside that safe area instead of placing them under system UI

#### Scenario: Gesture guidance is not persistently needed
- **WHEN** the normal reviewer HUD is shown
- **THEN** the viewport is not permanently occupied by a gesture-help sentence and the bottom interaction deck remains focused on current controls and state
