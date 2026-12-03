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
After Focus has been entered, selecting a different root model SHALL preserve the user's current camera focus, orbit orientation, and framing while Fit-lock is disabled. Changing structural target or pose SHALL preserve the current camera. Content changes SHALL preserve it while Fit-lock is disabled. Entering Focus from Grid MAY fit once without enabling Fit-lock.

#### Scenario: Active model changes
- **WHEN** Fit-lock is disabled and manual, keyboard, or automatic model navigation selects another root subject while already in Focus
- **THEN** the reviewer loads that subject without automatically refitting or recentering the camera

#### Scenario: Active pose changes
- **WHEN** previous/next pose navigation or automatic review selects another pose on the currently inspected model instance
- **THEN** the existing camera focus/orbit/framing remains unchanged

#### Scenario: Socket content changes
- **WHEN** Fit-lock is disabled and the user replaces, clears, or automatically advances content assigned to one root socket
- **THEN** the existing camera focus/orbit/framing remains unchanged

#### Scenario: User explicitly refits
- **WHEN** the user requests a one-shot fit by double-tapping the review viewport
- **THEN** the reviewer refits the camera to the current composed review envelope inside the unobstructed review viewport without enabling persistent Fit-lock or changing review selections

#### Scenario: User enters Focus
- **WHEN** Grid transitions into Focus for the selected root subject
- **THEN** the reviewer MAY fit that subject's review envelope inside the unobstructed review viewport as the initial Focus framing without enabling persistent Fit-lock

### Requirement: Reviewer supports explicit model and pose navigation
The reviewer SHALL use direct horizontal scroll-table selection for Model, root Pose, Socket, Content, and contextual child Pose without Focus arrow buttons. Root Pose SHALL remain bound to the root subject regardless of Socket selection, while child Pose SHALL address only the assigned child on the selected socket. Existing keyboard stepping, camera semantics, and authoritative review state SHALL remain deterministic.

#### Scenario: Model navigation is used
- **WHEN** the user scrolls and activates a Model cell or uses the corresponding ↑/↓ keyboard navigation
- **THEN** the reviewer selects that exact reviewable root model, keeps the selected Model cell visible, resets attachment review state to that model's deterministic baseline, and preserves the current Focus camera framing

#### Scenario: Root Pose navigation is used
- **WHEN** the root model has authored poses and the user activates a root Pose cell or uses the corresponding ←/→ keyboard navigation
- **THEN** the reviewer selects that exact root-model pose without changing Socket selection, socket assignments, child pose state, or camera framing

#### Scenario: Socket navigation is used
- **WHEN** the user activates Root or an authored root-socket cell in the Socket table or activates that socket's viewport beacon
- **THEN** the reviewer selects that structural target deterministically without changing root Pose or assignments on other sockets

#### Scenario: Content navigation is used
- **WHEN** an authored root socket is selected and the user activates Empty or a compatible visual Content cell
- **THEN** the reviewer applies only that socket assignment and preserves root Pose, unrelated socket assignments, and camera framing

#### Scenario: Child Pose navigation is used
- **WHEN** the selected socket has assigned content with authored poses and the user activates a child Pose cell
- **THEN** the reviewer selects that exact pose on the assigned child without changing root Pose, root model, Socket, other assignments, or camera framing

#### Scenario: Root is the structural target
- **WHEN** the structural target is Root
- **THEN** Content and child Pose are not applicable while the root Pose table remains available according to the root model's authored pose inventory

#### Scenario: Assigned child is the structural target
- **WHEN** an authored socket is selected and currently has assigned content
- **THEN** Content remains applicable, child Pose is shown only when that assigned child has authored poses, and root Pose remains independently available

#### Scenario: Empty socket is the structural target
- **WHEN** an authored socket is selected and its content assignment is empty
- **THEN** Content remains available, child Pose is omitted, and root Pose remains independently available

#### Scenario: Weapon navigation is used
- **WHEN** a legacy compact-reviewer workflow would previously navigate a weapon
- **THEN** the reviewer exposes the same physical possibility through generic Socket and visual Content tables rather than a weapon-specific row

#### Scenario: Subject has no weapon choice
- **WHEN** the current root model has no applicable authored socket/content choice
- **THEN** Socket remains visible with Root selected, Content and child Pose are omitted, and the reviewer does not fabricate a weapon-specific choice

#### Scenario: Static root model is selected
- **WHEN** the selected root model has no pose profile
- **THEN** the root Pose row is omitted while Model and applicable attachment review remain available and no synthetic root pose is introduced

#### Scenario: Assigned child is static
- **WHEN** the selected socket contains a child model with no pose profile
- **THEN** child Pose is omitted for that attachment without affecting the root Pose row

#### Scenario: A dimension has only one choice
- **WHEN** Model, root Pose, Socket, Content, or child Pose has only one valid choice
- **THEN** its current value remains visibly selected in its table without fabricating alternatives or adding arrow transport

#### Scenario: Model is selected directly
- **WHEN** the user activates a visual Model cell in the horizontal table
- **THEN** the reviewer selects that exact catalog model using the same model-change transition as keyboard Model navigation while preserving the current Focus camera framing

#### Scenario: Pose navigation is used
- **WHEN** the user uses existing Left/Right keyboard pose navigation while the root model has authored poses
- **THEN** the reviewer steps root Pose deterministically without changing Socket, Content, child Pose, or camera framing

#### Scenario: Pose is selected directly
- **WHEN** the user activates a pose cell in either the root Pose table or applicable child Pose table
- **THEN** the reviewer selects that exact pose on the row's explicit model instance without changing unrelated review state

#### Scenario: Static model is selected
- **WHEN** the selected root model has no pose profile
- **THEN** root Pose is unavailable for that root instance, no synthetic pose is introduced, and applicable Attachment review remains available

### Requirement: Pose autoplay and model auto-advance are independent
The reviewer SHALL expose fixed A/M state controls for applicable Model, root Pose, Socket, Content, and child Pose rows. Automatic review SHALL preserve deterministic progression independent from deck geometry: root Pose completes first when enabled, child Pose progresses inside Content, Content progresses inside Socket, and Model remains the outer advance after enabled review cycles complete.

#### Scenario: Root Pose row is Auto
- **WHEN** root Pose is Auto and the current root pose completes its review interval
- **THEN** the reviewer advances to the next root pose without changing Socket, Content, child Pose, or camera state

#### Scenario: Child Pose row is Auto
- **WHEN** child Pose is Auto for the selected assigned child and its current pose completes its review interval
- **THEN** the reviewer advances that child to its next pose without changing root Pose or unrelated assignments

#### Scenario: Content and child Pose rows are Auto
- **WHEN** Content and child Pose are Auto for an authored socket with assigned content and the final child pose completes
- **THEN** the reviewer advances that socket to its next Content choice and begins that assigned child's deterministic pose baseline without changing root Pose or other socket assignments

#### Scenario: Socket, Content, and child Pose rows are Auto
- **WHEN** Socket, Content, and child Pose are Auto and the selected socket's enabled attachment cycle completes
- **THEN** the reviewer advances to the next structural target without enumerating a Cartesian product of unrelated socket assignments

#### Scenario: Subject and Attachment rows are Auto
- **WHEN** root Pose plus applicable attachment rows are Auto for the current root model
- **THEN** the reviewer completes the enabled root Pose cycle before the enabled child-Pose-then-Content-then-Socket cycle and preserves a deterministic review order

#### Scenario: All applicable rows are Auto
- **WHEN** Model, root Pose, Socket, Content, and applicable child Pose are Auto and the current root model's enabled root and attachment cycles complete
- **THEN** the reviewer advances to the next root model and begins that model's deterministic baseline

#### Scenario: User manually navigates an Auto row
- **WHEN** the user directly selects a value in a row while that row is Auto
- **THEN** the requested selection takes effect immediately, that row's relevant automatic cycle restarts from the new selection, and the row remains Auto

#### Scenario: Looping pose autoplays
- **WHEN** either root Pose or child Pose is Auto for a looping pose
- **THEN** the reviewer plays approximately two complete cycles before that pose table advances

#### Scenario: Non-looping pose autoplays
- **WHEN** either root Pose or child Pose is Auto for a non-looping pose
- **THEN** the reviewer plays the pose once, holds its terminal state for approximately 0.4 seconds, then advances that pose table

#### Scenario: Root Pose sequence reaches its end
- **WHEN** root Pose is Auto and reaches the final root pose while an enabled attachment Auto cycle exists
- **THEN** automatic review proceeds into the enabled attachment cycle without hiding or reinterpreting the root Pose row

#### Scenario: Child Pose sequence reaches its end
- **WHEN** child Pose is Auto and reaches the final pose for the selected assigned child
- **THEN** progression carries to the next enabled outer attachment row in Content-then-Socket order, or wraps the child pose cycle when no outer attachment row is enabled

#### Scenario: User manipulates the camera during autoplay
- **WHEN** the user orbits, pans, zooms, fits, or changes projection while any row is Auto
- **THEN** camera interaction remains available and does not change A/M row states unless an explicit reviewer control changes them

#### Scenario: Model row is Auto without inner Auto modes
- **WHEN** Model is Auto while root Pose, Socket, Content, and child Pose are Manual or non-applicable
- **THEN** model progression remains automatic without forcing pose or attachment progression

#### Scenario: Static subject participates in auto-next
- **WHEN** a static root model is active and Model is Auto
- **THEN** reviewer model progression can advance without running or inventing root-pose autoplay first

#### Scenario: Manual navigation changes one dimension
- **WHEN** the user navigates Socket, Content, root Pose, or child Pose manually
- **THEN** unrelated row selections, socket assignments, pose state on other instances, and camera framing remain unchanged

#### Scenario: Model navigation changes the root subject
- **WHEN** the user navigates Model manually
- **THEN** the selected root model changes using existing model-load/fit behavior and the new model begins from its deterministic root/attachment review baseline

#### Scenario: Pose row is Auto
- **WHEN** an applicable root Pose or child Pose row is Auto and its current pose completes the review interval
- **THEN** that explicit pose row advances according to its deterministic cycle position without changing unrelated pose state

#### Scenario: Content and Pose rows are Auto
- **WHEN** Content and child Pose are Auto for an authored socket with assigned content and the final child pose completes
- **THEN** the reviewer advances that socket to its next Content choice and starts the new child from its deterministic pose baseline

#### Scenario: Socket, Content, and Pose rows are Auto
- **WHEN** Socket, Content, and child Pose are Auto and the selected socket's enabled attachment cycle completes
- **THEN** the reviewer advances to the next structural target without enumerating unrelated assignment combinations

#### Scenario: Pose sequence reaches its end
- **WHEN** an Auto pose row reaches its final pose
- **THEN** root Pose carries into the enabled attachment cycle when applicable, while child Pose carries through Content then Socket, and either row wraps when no enabled outer row applies

#### Scenario: Weapon and Pose rows are Auto
- **WHEN** a legacy compact-reviewer workflow would have enabled Weapon and Pose Auto together
- **THEN** the redesigned reviewer expresses that behavior as Content and child Pose Auto on the selected socket, with child Pose as the inner attachment cycle

#### Scenario: Model, Weapon, and Pose rows are Auto
- **WHEN** a legacy compact-reviewer workflow would have enabled Model, Weapon, and Pose Auto together
- **THEN** the redesigned reviewer expresses that behavior through Model, Content, and child Pose Auto, with Socket participating when enabled and root Pose remaining independently configurable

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
The runtime reviewer SHALL present Focus selection as one vertical stack of uniform full-width rows using `KEY | fixed-width horizontal choice list | A/M`, followed by a structurally separate bottom tools bar. Model and Content SHALL use rendered-model visual cells; root Pose, Socket, and child Pose SHALL use compact identity cells. Focus SHALL NOT use arrow transport, separate value fields, popovers, dialogs, nested windows, or secondary reviewer screens.

#### Scenario: Reviewer UI is presented
- **WHEN** Focus mode is active
- **THEN** the upper HUD contains compact passive telemetry while selection rows and the separate tool bar remain in the bottom interaction deck

#### Scenario: User reviews the Subject group
- **WHEN** a root model is focused
- **THEN** Model is always shown and root Pose is shown whenever that root model has authored poses, independent from the selected Socket

#### Scenario: User navigates models
- **WHEN** the user uses the Model row
- **THEN** the row presents `M`, a horizontally swipeable fixed-width rendered-model choice list with the selected model highlighted inside that list, and one fixed A/M state control

#### Scenario: User navigates root poses
- **WHEN** the root model has authored poses
- **THEN** the reviewer presents `P`, exact root pose identities in a fixed-width horizontal choice list, and one fixed A/M control

#### Scenario: User navigates structural targets
- **WHEN** the user reviews structural targets for the current root model
- **THEN** the reviewer presents `S`, Root followed by every authored root socket in a fixed-width horizontal Socket choice list, and one fixed A/M control

#### Scenario: User navigates socket content
- **WHEN** an authored root socket is selected
- **THEN** the reviewer presents `C`, Empty plus every compatible child model/anchor choice in a fixed-width horizontal visual choice list, and one fixed A/M control

#### Scenario: User navigates child poses
- **WHEN** the selected socket contains an assigned child with authored poses
- **THEN** the reviewer presents `CP`, that child's exact pose identities in a fixed-width horizontal choice list, and one fixed A/M control without replacing or hiding root Pose

#### Scenario: User navigates weapons
- **WHEN** legacy avatar/equipment content is reviewed after migration
- **THEN** the reviewer presents the same physical attachment possibilities through Socket and Content rows and does not expose a separate Weapon row

#### Scenario: User changes reviewer options
- **WHEN** the user changes Grid, projection, Reference, or Fit
- **THEN** those actions remain directly visible in the separate bottom tools bar and do not open another persistent UI layer

#### Scenario: User manipulates the viewport
- **WHEN** the user drags, pans, pinches, wheels, or double-taps the viewport outside an intentional socket-beacon tap
- **THEN** Hero Camera retains ownership of the corresponding camera interaction without selection rows or beacons stealing drag gestures

#### Scenario: Reviewer runs on desktop
- **WHEN** the reviewer is used with keyboard and mouse
- **THEN** existing keyboard stepping remains available while each horizontal choice list exposes a separate themed Unity native horizontal `Scroller` below its clipped content viewport for direct desktop scrolling and click selection

#### Scenario: Mobile safe area reserves bottom space
- **WHEN** the runtime reports a bottom safe-area inset
- **THEN** selection rows and the tools bar remain inside that safe area instead of being placed under system UI

#### Scenario: Gesture guidance is not persistently needed
- **WHEN** the normal reviewer HUD is shown
- **THEN** the viewport is not permanently occupied by gesture-help text and the deck remains focused on current controls and state

#### Scenario: User scrolls a choice table
- **WHEN** the user uses the separate native horizontal `Scroller` or native viewport panning to browse a horizontal choice list
- **THEN** the list scrolls without changing selection until the user intentionally activates a cell

#### Scenario: Selected choice changes automatically
- **WHEN** Auto progression changes a row selection
- **THEN** the selected state changes without moving that list's current horizontal scroll position

#### Scenario: Selected choice changes manually
- **WHEN** keyboard navigation, direct cell selection, or synchronized viewport interaction changes a row selection
- **THEN** the corresponding list keeps the selected cell visible without opening another surface or resetting unrelated review state

#### Scenario: Compact screen is used
- **WHEN** available width is constrained
- **THEN** choice-cell widths remain fixed, fewer neighboring cells are visible, horizontal swiping remains available, and fixed row-key plus A/M reservations preserve the 3D viewport

#### Scenario: User navigates poses
- **WHEN** the user reviews authored poses in Focus
- **THEN** root poses remain in `P` and assigned-child poses appear in contextual `CP`, each with direct horizontal selection and fixed A/M state

#### Scenario: User scrolls a choice strip
- **WHEN** the user browses any Focus choice list through its separate Unity native `Scroller` or native viewport panning
- **THEN** the list scrolls without changing selection until the user intentionally activates a cell

#### Scenario: Native scrollbar is presented
- **WHEN** a Focus choice row is visible
- **THEN** its horizontal `Scroller` occupies a dedicated vertical slot below the content viewport, remains visually compact at approximately 10 logical pixels high, and does not overlap labels or rendered thumbnails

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
The reviewer SHALL keep its interaction deck positioned inside the runtime safe area, keep every applicable selection row on one horizontal line, preserve fixed choice-cell widths plus fixed row-key/A/M reservations, reserve at least 70 logical pixels of rendered-model height for both Model and Content visual cells, and SHALL NOT hide applicable rows by applying a deck max-height cap.

#### Scenario: Portrait controls would wrap
- **WHEN** the available portrait width would otherwise force Focus controls to wrap
- **THEN** applicable selection rows remain single-line, fewer fixed-width choice cells are visible, native horizontal scrolling remains available, and the deck grows to the natural height of its visible rows rather than clipping them

#### Scenario: Model choice is reviewed in Focus
- **WHEN** the Model row is visible
- **THEN** each rendered-model thumbnail has at least 70 logical pixels of vertical presentation space without changing fixed horizontal cell pitch

#### Scenario: Content choice is reviewed in Focus
- **WHEN** the Content row contains non-empty equipment or weapon choices
- **THEN** each rendered child-model thumbnail has at least 70 logical pixels of vertical presentation space so the attachment is visually recognizable before selection

#### Scenario: Thin or elongated equipment is previewed
- **WHEN** a weapon or equipment model is rendered in a visual choice thumbnail
- **THEN** thumbnail camera framing uses the model's projected orthographic extents rather than a bounding-sphere radius so the rendered object fills the available 70px preview without being clipped

#### Scenario: Long review identity is presented
- **WHEN** a model, socket, content, root pose, or child pose identity exceeds its fixed table-cell width
- **THEN** defined label compaction and single-line ellipsis are used without changing cell width, increasing deck height, or reducing fixed A/M control space

#### Scenario: Empty socket is selected
- **WHEN** an authored Socket is selected with Empty Content
- **THEN** child Pose is omitted while Model, root Pose, Socket, and Content retain their row meaning and state and the deck does not repurpose another row

#### Scenario: Assigned child has no poses
- **WHEN** an authored Socket contains static assigned Content
- **THEN** child Pose is omitted while every other applicable selection row retains its meaning and state

#### Scenario: Landscape controls fit more densely
- **WHEN** the same reviewer rotates to a supported landscape screen
- **THEN** each horizontal choice list exposes more neighboring fixed-width cells while preserving the same selection-row interaction model

#### Scenario: Device reserves edge insets
- **WHEN** the runtime safe area reserves space on any screen edge
- **THEN** actionable reviewer controls remain inside the safe area without changing model, socket assignments, root pose, child pose, camera, or row A/M state

#### Scenario: Device orientation changes at runtime
- **WHEN** screen dimensions or safe-area geometry change while the reviewer is active
- **THEN** the reviewer recomputes choice-list windows, status fitting, and deck geometry without requiring scene recreation, changing choice-cell widths, or resetting review state

#### Scenario: Portrait controls wrap
- **WHEN** portrait width would otherwise force Focus controls to wrap
- **THEN** the stacked selection-row deck keeps applicable rows single-line, reduces visible neighbor count instead of changing cell width or adding another interface level, and does not hide an applicable row to satisfy an arbitrary deck-height budget

#### Scenario: Non-applicable row is encountered
- **WHEN** Content has no selected authored socket, root Pose has no authored root poses, or child Pose has no assigned pose-authored child
- **THEN** all five Focus rows remain visible in their fixed positions, the non-applicable row is disabled, and deck height does not change

#### Scenario: Socket applicability changes
- **WHEN** the user switches between Root and an authored socket that enables Content and child Pose
- **THEN** the Focus deck keeps the same resolved height and row order while only enabled state/content changes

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
Focus SHALL expose root Pose as persistent root-instance state and child Pose as contextual assigned-child state. Changing either pose SHALL affect only that model instance, and selecting Socket or Content SHALL never repurpose the root Pose control.

#### Scenario: Root pose changes
- **WHEN** the user changes root Pose while Root or any authored Socket is the structural target
- **THEN** only root-model playback changes and attached child playback remains unchanged

#### Scenario: Child pose changes
- **WHEN** a socket with assigned pose-authored Content is selected and the user changes child Pose
- **THEN** only that child instance playback changes and root plus other child playback remains unchanged

#### Scenario: Structural target changes
- **WHEN** the user navigates from Root to a socket or between sockets
- **THEN** root Pose remains visible and unchanged while existing playback state on every already-created model instance is preserved

#### Scenario: Assigned child is replaced
- **WHEN** one socket Content selection changes to a different child model
- **THEN** the new child receives its own deterministic initial pose state while root Pose and unrelated child playback state remain unchanged

### Requirement: Reviewer composition depth is limited to root sockets
The reviewer SHALL manipulate sockets declared on the selected root model only. Sockets declared by an attached child model SHALL NOT become recursively assignable until the shared provider supports hierarchical attachment parents.

#### Scenario: Assigned child also declares parent sockets
- **WHEN** an attached child model contains its own valid parent sockets
- **THEN** those child sockets are not added to the current review structure and the child remains a leaf attachment for this reviewer version

#### Scenario: Root model changes
- **WHEN** another root model becomes selected
- **THEN** the reviewer derives a new structural target set only from that new root model's declared parent sockets

### Requirement: Reviewer control labels adapt to measured available width
The reviewer SHALL reserve stable compact row keys `M`, `P`, `S`, `C`, and `CP` plus one-character A/M state controls independent from screen width. Tool labels MAY adapt to resolved width, but row keys, A/M controls, and fixed choice-cell widths SHALL NOT expand or contract as label density changes.

#### Scenario: Full row labels fit
- **WHEN** a selection row has more width than required by its visible choices
- **THEN** its key remains the same compact token and the surplus width exposes additional fixed-width neighboring choice cells instead of expanding the row label

#### Scenario: Compact row labels are needed
- **WHEN** available width decreases
- **THEN** M/P/S/C/CP and A/M reservations remain stable while fewer fixed-width choice cells are visible

#### Scenario: Tool labels fit
- **WHEN** the bottom tools bar has sufficient resolved width
- **THEN** tools use the most descriptive fitting labels such as Grid, Orthographic/Perspective, Reference, and Fit

#### Scenario: Tool labels require compaction
- **WHEN** descriptive tool labels do not fit
- **THEN** the reviewer compacts only tool labels toward G, O/P, R, and F without changing row keys, A/M controls, or choice-cell widths

#### Scenario: Stateful label width is evaluated
- **WHEN** a tool can display multiple state labels such as Orthographic/Perspective
- **THEN** density selection reserves width for the widest label in that density so changing state does not unexpectedly change tool-bar density

#### Scenario: Width increases again
- **WHEN** available width grows after previously requiring compact tool labels
- **THEN** the reviewer upgrades tool labels to the most descriptive density that fits while row keys, A/M controls, cell widths, and current selections remain unchanged

#### Scenario: Ordinary frame updates occur
- **WHEN** resolved geometry, visible controls, language/font inputs, and relevant display state are unchanged
- **THEN** the reviewer does not remeasure or recompute responsive tool-label density during ordinary per-frame review updates

#### Scenario: Full labels fit
- **WHEN** descriptive tool labels fit without reducing required tap space
- **THEN** the reviewer may use the most descriptive tool labels while selection-row keys remain M/P/S/C/CP and every Auto/Manual state control remains fixed as A/M

#### Scenario: Compact labels fit but full labels do not
- **WHEN** descriptive tool labels do not fit but compact labels do
- **THEN** the reviewer compacts only the tools while preserving the same selection rows and selections

#### Scenario: Only tight labels fit
- **WHEN** only the tightest tool-label set fits the measured tools-bar width
- **THEN** the reviewer uses compact G/O-or-P/R/F tool labels while row keys, A/M controls, and selection-row geometry remain unchanged

### Requirement: Socket and Content selectors preserve authoritative identity
Socket and Content tables SHALL expose the complete reachable choice set while allowing compact display labels. Socket table labels and viewport beacons MAY shorten authored frames for readability, but table selection, beacon selection, assignment state, and exact child-model/child-anchor pairing SHALL remain keyed by authoritative identities.

#### Scenario: Socket table is reviewed
- **WHEN** the user reviews the Socket table
- **THEN** Root and every authored root socket are directly reachable in deterministic order using their authoritative identities

#### Scenario: Socket label needs compaction
- **WHEN** a socket identity such as `Equip.Hand.Right.0` is too long for a table cell or viewport beacon
- **THEN** the reviewer MAY display a compact label such as `Hand.R` while preserving the complete authored frame in review state and descriptive metadata

#### Scenario: Viewport beacon is activated
- **WHEN** the user taps or clicks a socket beacon
- **THEN** the same authoritative Socket selection used by the Socket table becomes selected and the table scrolls that socket into view

#### Scenario: Socket table cell is activated
- **WHEN** the user selects an authored Socket cell
- **THEN** the matching viewport beacon becomes selected using the same authoritative socket frame

#### Scenario: Content table is reviewed
- **WHEN** the user reviews Content for an authored root socket
- **THEN** Empty plus every compatible child-model/child-anchor pairing remains directly reachable and non-empty choices show the child model visually

#### Scenario: Content choice has one compatible anchor
- **WHEN** a child model appears only once in the selected socket's compatible choice set
- **THEN** its visual cell MAY emphasize the model preview and short model identity while retaining the exact anchor internally

#### Scenario: Content choice needs disambiguation
- **WHEN** one child model contributes multiple compatible anchors to the selected socket
- **THEN** each visual cell remains distinct and its secondary display includes enough anchor identity to distinguish the alternatives

#### Scenario: Table contains many choices
- **WHEN** Socket or Content exposes more choices than fit horizontally in the available row width
- **THEN** the table remains bounded to the usable deck area and provides horizontal scrolling without expanding deck height

#### Scenario: Root-only model is inspected
- **WHEN** the selected root model declares no authored root sockets
- **THEN** Socket still exposes Root as structural-monitoring evidence, no socket beacons are fabricated, and Content remains non-applicable

#### Scenario: Socket selector opens
- **WHEN** the user reviews the Socket table
- **THEN** Root and every authored root socket remain directly reachable in deterministic order using authoritative identities

#### Scenario: Content selector opens
- **WHEN** the user reviews Content for an authored root socket
- **THEN** Empty plus every compatible child-model/child-anchor pairing remains directly reachable and non-empty choices remain visual

#### Scenario: Selector popover is dismissed
- **WHEN** the user completes or abandons direct Socket or Content navigation
- **THEN** the reviewer remains in the same flat deck because navigation uses persistent horizontal tables and no popover, dialog, or nested surface is opened

#### Scenario: Selector contains many choices
- **WHEN** Socket or Content exposes more choices than fit in its row width
- **THEN** the table remains bounded to that row and provides horizontal scrolling without expanding deck height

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

### Requirement: Visual choice rendering remains bounded for large catalogs
The reviewer SHALL bound live visual-preview resources independently from total Model or Content choice count, so a large catalog does not require one live 3D renderer or render target per logical choice.

#### Scenario: Large Model catalog is opened
- **WHEN** the reviewer exposes hundreds of Model choices
- **THEN** only a bounded visible/overscan set of visual cells owns active preview-rendering resources while every logical model remains reachable by horizontal scrolling and stepping

#### Scenario: Large Content inventory is opened
- **WHEN** a socket has many compatible Content choices
- **THEN** visual preview resources are recycled as cells enter and leave the visible strip instead of growing with total compatible choice count

#### Scenario: Visual cell is recycled
- **WHEN** a recycled Model or Content cell is rebound to another model identity
- **THEN** its visual preview updates to that exact baked model before being treated as ready while selection remains keyed by authoritative identity rather than cell object identity

#### Scenario: Ordinary review frame occurs
- **WHEN** strip visibility, scroll window, and bound choice identities have not changed
- **THEN** the reviewer performs no repeated thumbnail rebuild, choice-list rebuild, or text measurement solely because another frame elapsed

### Requirement: Focus exposes spatial socket beacons
Focus SHALL project authored root sockets from their current animated world transforms into a non-modal viewport beacon overlay. The selected socket SHALL remain spatially identifiable without obscuring the model, and beacon interaction SHALL synchronize with Socket selection without taking ownership of camera drag gestures.

#### Scenario: Focus model has authored sockets
- **WHEN** Focus displays a root model with authored sockets
- **THEN** each authored root socket has a marker at its current projected animated socket position while Root itself has no fabricated spatial marker

#### Scenario: Socket is selected
- **WHEN** an authored Socket becomes selected from the table or viewport
- **THEN** its beacon receives stronger selected emphasis, its compact label is visible, and a one-shot locate pulse draws attention without continuous animation

#### Scenario: Few sockets are visible
- **WHEN** projected socket density is low enough for labels to remain readable
- **THEN** the reviewer MAY show compact labels for all visible socket markers

#### Scenario: Many sockets are visible
- **WHEN** projected socket labels would materially overlap or obscure the model
- **THEN** unselected sockets degrade to markers while the selected socket retains its compact label

#### Scenario: Socket labels overlap
- **WHEN** two or more visible socket labels would overlap
- **THEN** label positions MAY be displaced or connected by short leader lines while each socket marker remains at its true projected position

#### Scenario: Selected socket is outside the viewport
- **WHEN** the selected authored socket projects off-screen or outside the usable viewport
- **THEN** the reviewer shows a compact edge locator indicating the selected socket's direction instead of silently losing spatial feedback

#### Scenario: Socket moves during root animation
- **WHEN** root pose playback changes an authored socket's world transform
- **THEN** its beacon follows the current animated socket position without changing the authored socket identity

#### Scenario: User drags from near a beacon
- **WHEN** pointer movement exceeds the viewport tap tolerance near a socket marker
- **THEN** the gesture remains camera interaction and does not change Socket selection

#### Scenario: Reference display is disabled
- **WHEN** the user disables the world Reference overlay in Focus
- **THEN** socket beacons remain available because they represent model structure rather than measurement/reference geometry

### Requirement: Focus status panel remains geometrically stable
The Focus top status bar SHALL fill the available safe-area width at a fixed layout height and SHALL expose only Model, Size, VPU, and Tris text. Each value SHALL auto-fit independently within its bounded single-line slot only when its value or slot geometry changes; Mode, Facing, and model Index SHALL not consume top-bar space.

#### Scenario: Focus status values change
- **WHEN** model identity, dimensions, VPU, or triangle count changes
- **THEN** the outer Focus top bar keeps the same resolved width and height for the current safe-area layout while affected labels fit within their existing slots

#### Scenario: Status value is too long
- **WHEN** a Model, Size, VPU, or Tris value does not fit its slot at the preferred font size
- **THEN** only that value shrinks to its readable minimum before single-line ellipsis and neighboring slots keep stable geometry

#### Scenario: Available width changes
- **WHEN** safe area, panel width, or orientation changes
- **THEN** the top bar recomputes its full available width and label fitting without resetting review state or changing its fixed layout height

#### Scenario: Redundant status is available elsewhere
- **WHEN** the reviewer renders the top status bar
- **THEN** Mode, Facing, and model Index are absent from that bar while mode navigation and orientation/reference affordances remain available through their existing reviewer surfaces

#### Scenario: Ordinary frame updates occur
- **WHEN** status values and resolved slot geometry are unchanged
- **THEN** the reviewer does not repeat status text measurement or alter top-bar geometry solely because another frame elapsed

### Requirement: Fixed-width selection cells prioritize recognition over metadata density
Focus SHALL keep each choice presentation at a stable logical width for its row type. Visual Model and Content cells SHALL use the existing rendered-model preview path rather than external image assets, while compact text rows SHALL prioritize the selectable identity over secondary metadata.

#### Scenario: Model choice is shown
- **WHEN** a Model cell is visible
- **THEN** it prioritizes a clearly readable rendered model preview and compact model identity without crowding the cell with pose/socket-count metadata

#### Scenario: Content choice is shown
- **WHEN** a non-empty Content cell is visible
- **THEN** it shows the rendered child-model preview, a compact child identity, and sufficient child-anchor context to understand the selectable pairing without changing the fixed cell width

#### Scenario: Pose choice is shown
- **WHEN** a root Pose or child Pose cell is visible
- **THEN** it presents the exact pose identity as a single-line compact chip without a secondary metadata line

#### Scenario: Socket choice is shown
- **WHEN** an authored Socket cell is visible
- **THEN** it presents a compact frame identity as a single-line chip while authoritative selection remains keyed by the exact frame

#### Scenario: Selected choice is shown
- **WHEN** any choice cell is selected
- **THEN** its selected state is visually stronger than neighboring cells without changing cell geometry or scroll pitch

#### Scenario: Fixed-width cell content is too long
- **WHEN** the cell's truthful textual context cannot fit its fixed geometry
- **THEN** the reviewer compacts or ellipsizes presentation text without changing authoritative identity, selection, or cell width

### Requirement: Fit toggle owns persistent unobstructed-viewport framing
The Focus Fit control SHALL be a persistent toggle owned by the reviewer. Enabled Fit-lock SHALL frame the current composed review envelope inside one unobstructed review viewport derived from current safe-area and resolved reviewer UI geometry; Hero Camera SHALL not discover reviewer UI geometry itself.

#### Scenario: User enables Fit-lock
- **WHEN** the user activates Fit while Fit-lock is disabled
- **THEN** Fit-lock becomes active, the Fit button presents active state, and the current review envelope is immediately fitted inside the unobstructed review viewport

#### Scenario: User disables Fit-lock
- **WHEN** the user activates Fit while Fit-lock is enabled
- **THEN** Fit-lock becomes inactive without changing the current camera state

#### Scenario: Fitted content or viewport changes
- **WHEN** Fit-lock is enabled and Model, Content, projection, safe area, top-bar geometry, or bottom-deck geometry changes
- **THEN** the reviewer refits the current composed review envelope inside the newly resolved unobstructed review viewport

#### Scenario: User manually manipulates the camera
- **WHEN** Fit-lock is enabled and the user begins viewport orbit, pan, pinch, or wheel zoom
- **THEN** Fit-lock becomes inactive before continued manual camera manipulation and the reviewer does not automatically snap back

#### Scenario: Reviewer computes the usable viewport
- **WHEN** Focus camera fitting or socket-beacon projection needs usable screen geometry
- **THEN** both use one review viewport that excludes safe-area/root padding plus the resolved top status bar and bottom interaction deck rather than raw screen dimensions or guessed UI heights

#### Scenario: UI geometry changes while Fit-lock is disabled
- **WHEN** safe area, top-bar geometry, or bottom-deck geometry changes while Fit-lock is disabled
- **THEN** the reviewer updates usable viewport geometry without moving the camera
