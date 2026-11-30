# Spec Delta

## MODIFIED Requirements

### Requirement: Reviewer supports explicit model and pose navigation
The reviewer SHALL expose previous/next model, pose, and applicable avatar weapon controls with desktop keyboard equivalents for model/pose navigation while retaining directly accessible touch controls.

#### Scenario: Model navigation is used
- **WHEN** the user invokes previous/next model or presses the corresponding ↑/↓ key
- **THEN** the reviewer moves deterministically to the previous/next reviewable model

#### Scenario: Pose navigation is used
- **WHEN** the user invokes previous/next pose or presses the corresponding ←/→ key
- **THEN** the reviewer moves deterministically to the previous/next Tool-planned pose for the current subject

#### Scenario: Weapon navigation is used
- **WHEN** an avatar with compatible prepared equipment is focused and the user invokes previous/next weapon
- **THEN** the reviewer moves deterministically to the previous/next compatible primary-hand equipment choice without changing the selected model or pose

#### Scenario: Subject has no weapon choice
- **WHEN** the focused subject does not expose a meaningful compatible weapon choice
- **THEN** the reviewer omits the weapon navigation row instead of presenting a disabled or empty row

#### Scenario: Static model is selected
- **WHEN** the current subject has no pose profile
- **THEN** pose navigation is unavailable/inert for that subject and no synthetic pose is introduced

### Requirement: Pose autoplay and model auto-advance are independent
The reviewer SHALL expose row-owned Manual/Auto modes for each applicable Model, Pose, and Weapon navigator and SHALL compose enabled automatic modes deterministically with Pose as the inner cycle, Weapon as the next cycle, and Model as the outer cycle.

#### Scenario: Pose row is Auto
- **WHEN** Pose is in Auto mode and the current pose completes its review interval
- **THEN** the reviewer advances to the next planned pose while keeping the current weapon and model until the pose cycle wraps

#### Scenario: Weapon and Pose rows are Auto
- **WHEN** Weapon and Pose are in Auto mode and the final planned pose completes
- **THEN** the reviewer advances to the next compatible weapon and begins that weapon's pose cycle while keeping the current model until the weapon cycle wraps

#### Scenario: Model, Weapon, and Pose rows are Auto
- **WHEN** all applicable rows are in Auto mode and the current model's weapon/pose review cycle completes
- **THEN** the reviewer advances to the next model and begins that model's applicable nested review cycle

#### Scenario: Model row is Auto without inner Auto modes
- **WHEN** Model is in Auto mode while Pose and Weapon are Manual
- **THEN** model progression remains automatic without forcing pose or weapon progression

#### Scenario: User manually navigates an Auto row
- **WHEN** the user invokes previous/next on a row that is in Auto mode
- **THEN** the requested selection takes effect immediately and that row's automatic cycle restarts from the new selection without changing the row's Auto state

#### Scenario: Looping pose autoplays
- **WHEN** Pose is in Auto mode for a looping pose
- **THEN** the reviewer plays approximately two complete cycles before the pose cycle advances

#### Scenario: Non-looping pose autoplays
- **WHEN** Pose is in Auto mode for a non-looping pose
- **THEN** the reviewer plays the pose once, holds its terminal state for approximately 0.4 seconds, then advances the pose cycle

#### Scenario: Pose sequence reaches its end
- **WHEN** Pose is in Auto mode and reaches the final planned pose
- **THEN** progression carries to the next enabled outer Auto row in Weapon-then-Model order, or wraps the pose cycle on the current selection when no outer Auto row is enabled

#### Scenario: User manipulates the camera during autoplay
- **WHEN** the user orbits, pans, zooms, fits, or changes projection while any row is in Auto mode
- **THEN** camera interaction remains available and does not change the row modes unless an explicit reviewer control changes them

#### Scenario: Static subject participates in auto-next
- **WHEN** a static subject is active and Model is in Auto mode
- **THEN** reviewer model progression can advance from that subject without running or inventing pose autoplay first

### Requirement: Reviewer reports stable focused-asset measurements
The runtime reviewer SHALL report the focused asset's neutral world-space width, height, and depth, baked voxels-per-unit, and baked triangle count independently from composition framing and current animation pose.

#### Scenario: Avatar is reviewed
- **WHEN** an avatar is the active subject
- **THEN** the measurement readout reflects the avatar's neutral focused-asset bounds, VPU, and triangle count from its own baked assembly rather than mounted equipment

#### Scenario: Mounted equipment is reviewed
- **WHEN** equipment is reviewed in mounted context
- **THEN** the dimension, VPU, and triangle readout reflects the selected equipment asset rather than the holder-plus-equipment composition

#### Scenario: Equipment is reviewed in isolation
- **WHEN** equipment is reviewed in isolated context
- **THEN** the same focused equipment dimensions, baked VPU, and triangle count remain available without inventing terrain or attachment semantics

#### Scenario: Pose changes on the same focused asset
- **WHEN** manual or automatic review changes pose without changing the focused model
- **THEN** the displayed focused-model dimensions, VPU, and triangle count remain stable

#### Scenario: Mounted weapon changes on the same focused avatar
- **WHEN** manual or automatic review changes the avatar weapon without changing the focused model
- **THEN** the displayed focused-model dimensions, VPU, and triangle count remain stable

### Requirement: Reviewer concentrates actionable controls in the bottom interaction deck
The runtime reviewer SHALL keep the upper and central viewport passive while presenting all explicit actions in one flat compact bottom deck with single-line Model, Pose, and applicable Weapon rows plus one directly visible one-character tool strip; it SHALL NOT require popup menus, dialogs, or nested control surfaces.

#### Scenario: Reviewer UI is presented
- **WHEN** Focus mode is active
- **THEN** the upper HUD contains compact passive telemetry without duplicating the current model identity already shown in the Model row

#### Scenario: User navigates models
- **WHEN** the user uses the Model row
- **THEN** the row presents a one-character row key, previous action, current model value, model position, next action, and one-character Manual/Auto state in one line

#### Scenario: User navigates poses
- **WHEN** the user uses the Pose row
- **THEN** the row presents a one-character row key, previous action, current pose value, next action, and one-character Manual/Auto state in one line

#### Scenario: User navigates weapons
- **WHEN** the focused avatar exposes compatible weapon choices
- **THEN** the Weapon row presents a one-character row key, previous action, current weapon value, next action, and one-character Manual/Auto state in one line

#### Scenario: User changes reviewer options
- **WHEN** the user changes Grid, review context, projection, Reference, or Fit
- **THEN** those actions remain directly visible as compact one-character controls in the same bottom deck and do not open another UI layer

#### Scenario: User manipulates the viewport
- **WHEN** the user drags, pans, pinches, wheels, or double-taps the passive viewport
- **THEN** Hero Camera retains ownership of the corresponding camera interaction without navigation controls overlapping the primary viewing area

#### Scenario: Reviewer runs on desktop
- **WHEN** the reviewer is used with a keyboard
- **THEN** existing model/pose keyboard navigation remains available even though all visible actionable controls remain concentrated in the bottom interaction deck

#### Scenario: Mobile safe area reserves bottom space
- **WHEN** the runtime reports a bottom safe-area inset
- **THEN** the interaction deck keeps its actionable controls inside that safe area instead of placing them under system UI

#### Scenario: Gesture guidance is not persistently needed
- **WHEN** the normal reviewer HUD is shown
- **THEN** the viewport is not permanently occupied by a gesture-help sentence and the bottom interaction deck remains focused on current controls and state

### Requirement: Reviewer interaction deck remains bounded inside the usable screen
The reviewer SHALL keep its interaction deck inside the runtime safe area, preserve the primary screen area for the 3D subject, keep navigator rows single-line, and hide non-applicable rows rather than allowing text or controls to expand the deck vertically.

#### Scenario: Portrait controls wrap
- **WHEN** the available portrait width would otherwise force Focus controls to wrap
- **THEN** Model, applicable Pose/Weapon rows, and the tool strip remain single-line, non-applicable rows are omitted, and the deck does not exceed 25 percent of the usable panel height

#### Scenario: Long review identity is presented
- **WHEN** a model, pose, or weapon value is longer than its available center field
- **THEN** the value shrinks within its configured readable range before using single-line ellipsis and does not wrap or increase deck height

#### Scenario: Non-applicable row is encountered
- **WHEN** the current subject has no authored poses or no meaningful compatible weapon choices
- **THEN** the corresponding row is omitted and the deck contracts vertically without changing review state

#### Scenario: Landscape controls fit more densely
- **WHEN** the same reviewer rotates to a supported landscape screen
- **THEN** it preserves the same flat interaction model and compact row semantics without introducing a separate layout workflow

#### Scenario: Device reserves edge insets
- **WHEN** the runtime safe area reserves space on any screen edge
- **THEN** actionable reviewer controls remain within the safe area without changing model, pose, weapon, camera, or row Auto state

#### Scenario: Device orientation changes at runtime
- **WHEN** screen dimensions or safe-area geometry change while the reviewer is active
- **THEN** the reviewer recomputes responsive layout and text fitting without requiring scene recreation or resetting review state

## ADDED Requirements

### Requirement: Avatar review supports transient compatible weapon selection
The reviewer SHALL prepare compatible equipment choices from existing baked interface contracts and SHALL let avatar Focus review select one transient primary-hand weapon without changing Store authoring or publication authority.

#### Scenario: Avatar opens with weapons available
- **WHEN** a focused avatar has compatible prepared Hand equipment
- **THEN** the reviewer starts from the existing deterministic primary-hand default and exposes the compatible choices through the Weapon row

#### Scenario: Primary weapon changes
- **WHEN** the selected weapon changes manually or automatically
- **THEN** the reviewer rebuilds the avatar composition with that primary-hand weapon while retaining the avatar identity, current pose selection when compatible, and existing deterministic offhand policy

#### Scenario: Weapon changes during comparison
- **WHEN** the user changes only the primary weapon
- **THEN** the reviewer preserves the current camera framing instead of implicitly fitting the new composition

#### Scenario: Compatible equipment set is derived
- **WHEN** preview catalog data is prepared
- **THEN** weapon choices come from current authored interface compatibility rather than hard-coded weapon identifiers or reviewer-only attachment corrections

#### Scenario: Review selection changes
- **WHEN** the user selects another weapon
- **THEN** the selection remains transient reviewer state and does not modify authored assets, compatibility data, baked provider assets, or publication state

### Requirement: Compact reviewer values fit without changing dock geometry
The reviewer SHALL keep Model, Pose, and Weapon values single-line and SHALL adapt their rendered text size only when the value or available field geometry changes, preserving fixed neighboring controls and stable dock geometry.

#### Scenario: Value fits at preferred size
- **WHEN** a row value fits within its available center field at the preferred font size
- **THEN** the reviewer renders it at the preferred size without resizing adjacent row controls

#### Scenario: Value requires shrinking
- **WHEN** the current value does not fit at the preferred size
- **THEN** the reviewer reduces only that value's font size down to the configured readable minimum before applying ellipsis

#### Scenario: Available width changes
- **WHEN** orientation, safe area, or panel geometry changes
- **THEN** the reviewer recomputes the fitted value size without wrapping the text or resetting review state

#### Scenario: Normal frame updates occur
- **WHEN** neither the value nor its available field geometry changes
- **THEN** the reviewer does not continuously recompute text fitting as part of ordinary per-frame review updates
