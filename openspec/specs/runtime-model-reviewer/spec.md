# runtime-model-reviewer Specification

## Purpose

Provides a focused one-model runtime review surface for evaluating current Voxel Store content with automatic pose/model progression and consistent camera interaction in Editor Play Mode and on real devices.

## Requirements

### Requirement: Reviewer presents one current review subject at a time
The runtime reviewer SHALL present exactly one selected root model as the current review subject while allowing transient root-socket child assignments to compose around it from current preview-derived baked content; Store authoring/publication authority SHALL remain outside the reviewer.

#### Scenario: Reviewer opens a published avatar
- **WHEN** the reviewer selects a currently published avatar
- **THEN** it presents that avatar as the root review subject using its current baked provider assets and no other model is treated as the root portrait subject

#### Scenario: Reviewer opens a general model
- **WHEN** the reviewer selects a reviewable model with authored root sockets
- **THEN** it presents that model as the root review subject and makes its declared root-socket structure available for transient composition

#### Scenario: Reviewer state changes
- **WHEN** the reviewer changes selected model, structural target, socket content, instance pose, camera, or automatic review mode
- **THEN** those changes remain transient review state and do not alter source YAML, interface policy, proof acceptance, seal, compatibility, baking, or publication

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
Selecting a different root model SHALL automatically fit that model's current review envelope, while changing structural target, socket content, or pose on the same root model SHALL preserve the user's current camera until an explicit fit request.

#### Scenario: Active model changes
- **WHEN** previous/next model navigation selects another root subject
- **THEN** the reviewer computes that subject's review bounds and automatically fits the camera

#### Scenario: Active pose changes
- **WHEN** previous/next pose navigation or automatic review selects another pose on the currently inspected model instance
- **THEN** the existing camera focus/orbit/framing remains unchanged

#### Scenario: Socket content changes
- **WHEN** the user replaces, clears, or automatically advances content assigned to one root socket
- **THEN** the existing camera focus/orbit/framing remains unchanged

#### Scenario: User explicitly refits
- **WHEN** the user invokes Fit or double-taps the review viewport
- **THEN** the reviewer refits the camera to the current composed review envelope without changing the selected root model, socket assignments, structural target, or pose selections

### Requirement: Reviewer supports explicit model and pose navigation
The reviewer SHALL expose direct previous/next transport navigation for root Model and Pose, direct one-layer selectors for structural Socket and socket Content, and existing desktop model/pose keyboard behavior without changing the underlying review-state semantics.

#### Scenario: Model navigation is used
- **WHEN** the user invokes previous/next model or presses the corresponding ↑/↓ key
- **THEN** the reviewer moves deterministically to the previous/next reviewable root model and resets structural target plus socket assignments to that model's deterministic review baseline

#### Scenario: Pose navigation is used
- **WHEN** the user invokes previous/next pose or presses the corresponding ←/→ key while the selected structural target resolves to a model instance with authored poses
- **THEN** the reviewer moves deterministically to the previous/next planned pose for that model instance without changing root model, socket assignments, or camera framing

#### Scenario: Socket navigation is used
- **WHEN** the user opens the Socket selector and chooses Root or an authored root socket
- **THEN** the reviewer selects that structural target directly without changing assignments on other sockets

#### Scenario: Content navigation is used
- **WHEN** an authored root socket is selected and the user opens the Content selector and chooses empty or a compatible child-model/child-anchor pairing
- **THEN** the reviewer applies only that socket assignment and preserves unrelated socket assignments

#### Scenario: Root is the structural target
- **WHEN** the structural target is Root
- **THEN** Content is not applicable and Pose addresses the root model instance

#### Scenario: Assigned child is the structural target
- **WHEN** an authored socket is selected and currently has assigned content
- **THEN** Pose addresses that attached child model instance

#### Scenario: Empty socket is the structural target
- **WHEN** an authored socket is selected and its content assignment is empty
- **THEN** Pose is not applicable until a child model is assigned

#### Scenario: Weapon navigation is used
- **WHEN** a legacy compact-reviewer workflow would previously navigate a weapon
- **THEN** the reviewer exposes the same physical possibility through the generic Socket and Content selectors rather than a weapon-specific row

#### Scenario: Subject has no weapon choice
- **WHEN** the current root model has no applicable authored socket/content choice
- **THEN** the reviewer omits non-applicable Content controls and does not fabricate a weapon-specific choice

#### Scenario: Static model is selected
- **WHEN** the selected model instance has no pose profile
- **THEN** Pose navigation is unavailable/inert for that instance and no synthetic pose is introduced

### Requirement: Pose autoplay and model auto-advance are independent
The reviewer SHALL expose row-owned Manual/Auto modes for applicable Model, Socket, Content, and Pose navigation and SHALL compose enabled automatic modes deterministically with Pose as the inner cycle, then Content, Socket, and Model as outer cycles.

#### Scenario: Pose row is Auto
- **WHEN** Pose is in Auto mode and the current instance pose completes its review interval
- **THEN** the reviewer advances to the next pose on that same model instance until its pose cycle wraps

#### Scenario: Content and Pose rows are Auto
- **WHEN** Content and Pose are Auto for an authored socket with assigned content and the final pose completes
- **THEN** the reviewer advances that socket to its next content choice and begins that assigned instance's pose cycle without changing other socket assignments

#### Scenario: Socket, Content, and Pose rows are Auto
- **WHEN** Socket, Content, and Pose are Auto and the selected socket's content cycle completes
- **THEN** the reviewer advances to the next structural target without enumerating a Cartesian product of unrelated socket assignments

#### Scenario: All applicable rows are Auto
- **WHEN** Model, Socket, Content, and Pose are Auto and the current root model's structural review cycle completes
- **THEN** the reviewer advances to the next root model and begins that model's deterministic structural review baseline

#### Scenario: User manually navigates an Auto row
- **WHEN** the user invokes previous/next on Model/Pose or directly selects a Socket/Content value while that row is in Auto mode
- **THEN** the requested selection takes effect immediately and that row's automatic cycle restarts from the new selection without changing the row's Auto state

#### Scenario: Looping pose autoplays
- **WHEN** Pose is in Auto mode for a looping pose
- **THEN** the reviewer plays approximately two complete cycles before the pose cycle advances

#### Scenario: Non-looping pose autoplays
- **WHEN** Pose is in Auto mode for a non-looping pose
- **THEN** the reviewer plays the pose once, holds its terminal state for approximately 0.4 seconds, then advances the pose cycle

#### Scenario: Pose sequence reaches its end
- **WHEN** Pose is in Auto mode and reaches the final pose for the currently inspected model instance
- **THEN** progression carries to the next enabled outer Auto row in Content-then-Socket-then-Model order, or wraps the current pose cycle when no outer Auto row is enabled

#### Scenario: User manipulates the camera during autoplay
- **WHEN** the user orbits, pans, zooms, fits, or changes projection while any row is in Auto mode
- **THEN** camera interaction remains available and does not change row modes unless an explicit reviewer control changes them

#### Scenario: Weapon and Pose rows are Auto
- **WHEN** a legacy compact-reviewer workflow would have enabled Weapon and Pose Auto together
- **THEN** the generic reviewer expresses that behavior as Content and Pose Auto on the selected socket, with Pose remaining the inner cycle

#### Scenario: Model, Weapon, and Pose rows are Auto
- **WHEN** a legacy compact-reviewer workflow would have enabled Model, Weapon, and Pose Auto together
- **THEN** the generic reviewer expresses that behavior through Model, Content, and Pose Auto, with Socket participating when enabled

#### Scenario: Model row is Auto without inner Auto modes
- **WHEN** Model is Auto while Socket, Content, and Pose are Manual
- **THEN** model progression remains automatic without forcing structural-target, content, or pose progression

#### Scenario: Static subject participates in auto-next
- **WHEN** a static model instance is active and Model is Auto
- **THEN** reviewer model progression can advance without running or inventing pose autoplay first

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

### Requirement: Reviewer reports stable focused-asset measurements
The runtime reviewer SHALL report the currently inspected model instance's neutral world-space width, height, and depth, baked voxels-per-unit, and baked triangle count independently from composition framing and current animation pose.

#### Scenario: Avatar is reviewed
- **WHEN** a legacy avatar is selected as the root model
- **THEN** the measurement readout reflects that avatar root instance's own neutral baked asset metrics rather than any assigned child content

#### Scenario: Mounted equipment is reviewed
- **WHEN** legacy equipment is assigned to a compatible root socket and that socket is the selected structural target
- **THEN** the measurement readout reflects the assigned equipment instance's own neutral baked asset metrics rather than the root-plus-attachments composition

#### Scenario: Equipment is reviewed in isolation
- **WHEN** legacy equipment is selected directly as the root model
- **THEN** the same equipment dimensions, baked VPU, and triangle count remain available without requiring a holder or mounted-review context

#### Scenario: Root model is inspected
- **WHEN** Root is the selected structural target
- **THEN** the measurement readout reflects the root model's own neutral baked asset metrics rather than the composed attachment bounds

#### Scenario: Attached child is inspected
- **WHEN** an authored root socket with assigned content is the selected structural target
- **THEN** the measurement readout reflects that assigned child model's own neutral baked asset metrics rather than the root-plus-attachments composition

#### Scenario: Pose changes on the same inspected instance
- **WHEN** manual or automatic review changes pose without replacing the currently inspected model instance
- **THEN** the displayed width, height, depth, VPU, and triangle count remain stable

#### Scenario: Pose changes on the same focused asset
- **WHEN** manual or automatic review changes pose without replacing the currently inspected model instance
- **THEN** the displayed width, height, depth, VPU, and triangle count remain stable

#### Scenario: Another socket assignment changes
- **WHEN** content on a different root socket changes
- **THEN** the currently inspected instance's measurement readout remains unchanged

#### Scenario: Mounted weapon changes on the same focused avatar
- **WHEN** legacy avatar content is changed through a generic root-socket Content assignment without changing the inspected root instance
- **THEN** the displayed root-model dimensions, VPU, and triangle count remain stable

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
The runtime reviewer SHALL keep the upper and central viewport passive while presenting all explicit Focus actions in one responsive bottom deck: Model and applicable Pose remain transport rows, Socket and applicable Content are direct selectors, and reviewer tools remain directly visible with labels that adapt to available width. It SHALL NOT require dialogs, nested windows, or secondary reviewer screens.

#### Scenario: Reviewer UI is presented
- **WHEN** Focus mode is active
- **THEN** the upper HUD contains compact passive telemetry without duplicating the current root-model identity already shown in the Model row

#### Scenario: User navigates models
- **WHEN** the user uses the Model row
- **THEN** the row presents its responsive row label, previous action, current root model, model position, next action, and responsive Manual/Auto state in one line

#### Scenario: User navigates structural targets
- **WHEN** the root model exposes authored root sockets
- **THEN** the Socket row presents Root plus those sockets through one direct selector whose current value remains visible without previous/next stepping

#### Scenario: User navigates socket content
- **WHEN** an authored root socket is the selected structural target
- **THEN** the Content row presents empty plus every compatible child model/anchor choice through one direct selector

#### Scenario: User navigates weapons
- **WHEN** legacy avatar/equipment content is reviewed after migration
- **THEN** the reviewer presents the same physical attachment possibilities through Socket and Content selectors and does not expose a separate Weapon row

#### Scenario: User navigates poses
- **WHEN** the selected structural target resolves to a model instance with authored poses
- **THEN** the Pose row presents responsive row identity, previous/current/next pose, and responsive Manual/Auto state in one line

#### Scenario: User changes reviewer options
- **WHEN** the user changes Grid, projection, Reference, or Fit
- **THEN** those actions remain directly visible in the same bottom deck with the longest readable labels that fit and do not open another persistent UI layer

#### Scenario: User manipulates the viewport
- **WHEN** the user drags, pans, pinches, wheels, or double-taps the passive viewport
- **THEN** Hero Camera retains ownership of the corresponding camera interaction without navigation or selector controls overlapping the primary viewing area

#### Scenario: Reviewer runs on desktop
- **WHEN** the reviewer is used with a keyboard
- **THEN** existing model/pose keyboard navigation remains available while Socket/Content remain directly selectable from the bottom deck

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
The reviewer SHALL keep its interaction deck inside the runtime safe area, preserve the primary screen area for the 3D subject, keep all visible rows single-line, and adapt label density before allowing text or controls to expand the deck vertically.

#### Scenario: Portrait controls wrap
- **WHEN** the available portrait width would otherwise force Focus controls to wrap
- **THEN** visible Model, Socket, applicable Content/Pose rows, and the tool strip remain single-line, non-applicable rows are omitted, labels compact to a fitting density, and the deck does not exceed 25 percent of the usable panel height

#### Scenario: Long review identity is presented
- **WHEN** a model, socket, content, or pose value is longer than its available center field
- **THEN** structural label compaction is applied where defined, then the value shrinks within its configured readable range before using single-line ellipsis and never increases deck height

#### Scenario: Non-applicable row is encountered
- **WHEN** Content has no selected authored socket or Pose has no selected model instance with authored poses
- **THEN** the corresponding row is omitted and the deck contracts vertically without changing unrelated review state

#### Scenario: Landscape controls fit more densely
- **WHEN** the same reviewer rotates to a supported landscape screen
- **THEN** it expands toward the most readable label density that fits while preserving the same one-layer interaction model

#### Scenario: Device reserves edge insets
- **WHEN** the runtime safe area reserves space on any screen edge
- **THEN** actionable reviewer controls remain within the safe area without changing model, structural target, socket assignments, pose, camera, or row Auto state

#### Scenario: Device orientation changes at runtime
- **WHEN** screen dimensions or safe-area geometry change while the reviewer is active
- **THEN** the reviewer recomputes responsive density and text fitting without requiring scene recreation or resetting review state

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

### Requirement: Compact reviewer values fit without changing dock geometry
The reviewer SHALL keep Model, Socket, Content, and Pose values single-line and SHALL adapt their rendered text size only when the value or available field geometry changes, preserving fixed neighboring controls and stable dock geometry.

#### Scenario: Value fits at preferred size
- **WHEN** a Model, Socket, Content, or Pose row value fits within its available center field at the preferred font size
- **THEN** the reviewer renders it at the preferred size without resizing adjacent row controls

#### Scenario: Value requires shrinking
- **WHEN** the current Model, Socket, Content, or Pose value does not fit at the preferred size
- **THEN** the reviewer reduces only that value's font size down to the configured readable minimum before applying ellipsis

#### Scenario: Available width changes
- **WHEN** orientation, safe area, or panel geometry changes
- **THEN** the reviewer recomputes the fitted value size without wrapping the text or resetting structural review state

#### Scenario: Normal frame updates occur
- **WHEN** neither a fitted value nor its available field geometry changes
- **THEN** the reviewer does not continuously recompute text fitting as part of ordinary per-frame review updates

### Requirement: Reviewer derives root-socket composition from normalized model interfaces
The reviewer SHALL derive every manipulable root socket and compatible child choice from the normalized capability, side, and frame interface contracts already present in preview data; it SHALL NOT infer gameplay roles such as weapon, holder, offhand, or primary equipment.

#### Scenario: Root model exposes a parent socket
- **WHEN** preview data declares a valid parent socket on the selected root model
- **THEN** the reviewer exposes that exact frame as a structural target with its declared capability and side semantics

#### Scenario: Child model exposes a compatible anchor
- **WHEN** a reviewable child model exposes an anchor with matching capability and compatible side
- **THEN** the reviewer exposes that child-model/anchor pair as a content choice for the parent socket

#### Scenario: Child model exposes multiple compatible anchors
- **WHEN** one child model has multiple anchors compatible with the selected parent socket
- **THEN** each distinct child-model/anchor pairing is independently reachable

#### Scenario: Interface pairing is incompatible
- **WHEN** capability differs or side compatibility fails
- **THEN** that child-model/anchor pairing is not exposed as a content choice

#### Scenario: Legacy avatar or equipment is reviewed
- **WHEN** legacy content is normalized into parent-socket or child-anchor interface projections
- **THEN** the reviewer consumes those normalized interfaces through the same generic composition behavior as future general models

### Requirement: Reviewer keeps root-socket assignments independent
Each authored root socket SHALL own one transient assignment selected from empty plus its compatible child choices. Assignment state SHALL be per socket instance, and the same child asset MAY be instantiated independently in multiple compatible sockets.

#### Scenario: Socket is cleared
- **WHEN** the user selects the empty Content choice
- **THEN** only that socket becomes unassigned and all other socket assignments remain unchanged

#### Scenario: Content is replaced
- **WHEN** the user selects another compatible child-model/anchor choice
- **THEN** only that socket's child instance is replaced and unrelated root/attachment playback state remains unchanged

#### Scenario: Same child asset is assigned twice
- **WHEN** two distinct root sockets are compatible with the same child asset and the user selects that asset for both
- **THEN** the reviewer presents two independent child instances rather than rejecting the second assignment by model id

#### Scenario: Possibility space is exposed
- **WHEN** a root model has multiple sockets with multiple compatible choices
- **THEN** every per-socket choice is directly reachable without pre-generating or requiring traversal of the Cartesian product of complete compositions

### Requirement: Reviewer pose selection is model-instance local
Pose selection in Focus SHALL target only the model instance selected by the structural target and SHALL preserve pose/playback state owned by other model instances.

#### Scenario: Root pose changes
- **WHEN** Root is selected and the user changes Pose
- **THEN** only root-model playback changes and attached child playback remains unchanged

#### Scenario: Child pose changes
- **WHEN** a socket with assigned content is selected and the user changes Pose
- **THEN** only that child instance playback changes and root plus other child playback remains unchanged

#### Scenario: Structural target changes
- **WHEN** the user navigates from Root to a socket or between sockets
- **THEN** existing pose/playback state on every already-created model instance is preserved

#### Scenario: Assigned child is replaced
- **WHEN** one socket Content selection changes to a different child model
- **THEN** the new child receives its own deterministic initial pose state while root and unrelated child pose/playback state remain unchanged

### Requirement: Reviewer composition depth is limited to root sockets
The reviewer SHALL manipulate sockets declared on the selected root model only. Sockets declared by an attached child model SHALL NOT become recursively assignable until the shared provider supports hierarchical attachment parents.

#### Scenario: Assigned child also declares parent sockets
- **WHEN** an attached child model contains its own valid parent sockets
- **THEN** those child sockets are not added to the current review structure and the child remains a leaf attachment for this reviewer version

#### Scenario: Root model changes
- **WHEN** another root model becomes selected
- **THEN** the reviewer derives a new structural target set only from that new root model's declared parent sockets

### Requirement: Reviewer control labels adapt to measured available width
The reviewer SHALL choose label density from the actual resolved control/deck width rather than fixed screen-size breakpoints, preferring the most descriptive label set that fits without wrapping or reducing required value/tap space.

#### Scenario: Full labels fit
- **WHEN** the resolved deck and tool-strip widths can contain the full human-readable label set
- **THEN** row labels use words such as Model, Socket, Content, and Pose, Manual/Auto controls use descriptive state labels, and tools use Grid, Orthographic/Perspective, Reference, and Fit

#### Scenario: Compact labels fit but full labels do not
- **WHEN** the full label set does not fit but the compact label set does
- **THEN** the reviewer uses stable abbreviations such as M/S/C/P, Ortho/Persp, Ref, and compact Manual/Auto states while preserving the same controls and selections

#### Scenario: Only tight labels fit
- **WHEN** neither full nor compact labels fit within the measured width
- **THEN** the reviewer uses its tight single-character labels such as M/S/C/P, G, O/P, R, F, and A/- without wrapping controls

#### Scenario: Stateful label width is evaluated
- **WHEN** a control can display multiple state labels such as Orthographic/Perspective
- **THEN** density selection reserves width for the widest label in that density so changing state does not unexpectedly change layout density

#### Scenario: Width increases again
- **WHEN** available width grows after previously requiring compact or tight labels
- **THEN** the reviewer upgrades to the most descriptive density that now fits without requiring a scene reload

#### Scenario: Ordinary frame updates occur
- **WHEN** resolved geometry, visible controls, language/font inputs, and relevant display state are unchanged
- **THEN** the reviewer does not remeasure or recompute responsive label density during ordinary per-frame review updates

### Requirement: Socket and Content selectors preserve authoritative identity
Socket and Content selectors SHALL expose the complete reachable choice set while allowing their closed-state display text to become more compact without changing the selected authored identity.

#### Scenario: Socket selector opens
- **WHEN** the user opens the Socket selector
- **THEN** Root and every authored root socket are available directly using their authoritative identities

#### Scenario: Socket label needs compaction
- **WHEN** the selected socket frame is too long for the closed selector at the current density
- **THEN** the reviewer MAY omit known structural prefixes and compact side tokens for display while preserving the complete authored frame in selector choices and descriptive metadata

#### Scenario: Content selector opens
- **WHEN** the user opens the Content selector for an authored root socket
- **THEN** empty plus every compatible child-model/child-anchor pairing remains directly reachable

#### Scenario: Content choice has one compatible anchor
- **WHEN** a child model appears only once in the selected socket's compatible choice set
- **THEN** the closed/display choice MAY show only the child model identity while retaining the exact anchor internally

#### Scenario: Content choice needs disambiguation
- **WHEN** one child model contributes multiple compatible anchors to the selected socket
- **THEN** each choice remains distinct and its display includes enough anchor identity to distinguish the alternatives

#### Scenario: Selector popover is dismissed
- **WHEN** the user selects a value or dismisses a selector
- **THEN** the transient selector closes back into the same bottom deck and does not create a persistent nested reviewer surface

#### Scenario: Selector contains many choices
- **WHEN** the available Socket or Content choice list is taller than the usable selector area
- **THEN** the transient selector remains bounded to the usable panel area and provides scrolling without expanding the bottom deck

### Requirement: Reviewer applies resolved owned-part references for selected socket content
When a root-socket content assignment includes validated owned-part references, the reviewer SHALL apply those references through the same provider Composite that owns the attachment and SHALL not create separate visual-model identities for the referenced parts.

#### Scenario: One-handed content is selected
- **WHEN** a root hand socket selects compatible content whose resolved choice references `Hand.Right` to an exact child target frame
- **THEN** Focus presents the root-owned right hand following that selected child target
- **AND** the hand remains part of the selected root model for model and pose navigation

#### Scenario: Content has multiple owned-part references
- **WHEN** one selected child choice carries two valid owned-part references
- **THEN** the reviewer applies both references to the same attachment instance without creating nested socket assignments or extra content rows

### Requirement: Empty or removed socket content restores authored root hierarchy
A root socket with no selected child SHALL remain a valid reviewer state, and removing content SHALL leave every previously referenced root-owned part evaluating from its authored hierarchy.

#### Scenario: Socket is explicitly empty
- **WHEN** the user selects empty content for a root socket
- **THEN** no child model is attached
- **AND** no owned-part external reference is active for that socket

#### Scenario: Referenced content is removed
- **WHEN** the user clears a socket assignment whose child currently drives one or more root-owned parts
- **THEN** the child is removed and those parts return to their authored root hierarchy without requiring a model reload

### Requirement: Reviewer content changes do not retain stale part references
Changing one socket's selected child SHALL publish the new attachment/reference state atomically from the reviewer's perspective and SHALL not retain references to a child that is no longer current.

#### Scenario: Compatible content is replaced by another compatible choice
- **WHEN** a socket changes from one valid child choice to another that satisfies the declared reference targets
- **THEN** the root-owned parts follow the new child after the replacement
- **AND** other socket assignments and model-local playback remain unchanged

#### Scenario: Candidate content supports only a subset of optional references
- **WHEN** a capability-compatible choice lacks one or more exact target frames named by the root socket's owned-part references
- **THEN** the choice remains available through ordinary attachment compatibility
- **AND** the reviewer applies only the resolved references whose target frames exist on that child
- **AND** unmatched root-owned parts remain on their authored hierarchy
