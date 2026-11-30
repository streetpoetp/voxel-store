# Spec Delta

## MODIFIED Requirements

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
The reviewer SHALL expose direct previous/next navigation for root Model, structural Socket target, socket Content, and Pose while retaining directly accessible touch controls and existing desktop model/pose keyboard behavior.

#### Scenario: Model navigation is used
- **WHEN** the user invokes previous/next model or presses the corresponding ↑/↓ key
- **THEN** the reviewer moves deterministically to the previous/next reviewable root model and resets structural target plus socket assignments to that model's deterministic review baseline

#### Scenario: Pose navigation is used
- **WHEN** the user invokes previous/next pose or presses the corresponding ←/→ key while the selected structural target resolves to a model instance with authored poses
- **THEN** the reviewer moves deterministically to the previous/next planned pose for that model instance without changing root model, socket assignments, or camera framing

#### Scenario: Socket navigation is used
- **WHEN** the user invokes previous/next structural target
- **THEN** the reviewer moves deterministically through Root and every authored root socket without changing assignments on other sockets

#### Scenario: Content navigation is used
- **WHEN** an authored root socket is selected and the user invokes previous/next content
- **THEN** the reviewer moves deterministically through empty plus every compatible child-model/child-anchor pairing for that socket and changes only that socket assignment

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
- **THEN** the reviewer exposes the same physical possibility through generic Socket and Content navigation rather than a weapon-specific row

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
- **WHEN** the user invokes previous/next on a row that is in Auto mode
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

### Requirement: Reviewer concentrates actionable controls in the bottom interaction deck
The runtime reviewer SHALL keep the upper and central viewport passive while presenting all explicit Focus actions in one flat compact bottom deck with single-line Model, Socket, applicable Content, and applicable Pose rows plus one directly visible one-character tool strip; it SHALL NOT require popup menus, dialogs, or nested control surfaces.

#### Scenario: Reviewer UI is presented
- **WHEN** Focus mode is active
- **THEN** the upper HUD contains compact passive telemetry without duplicating the current root-model identity already shown in the Model row

#### Scenario: User navigates models
- **WHEN** the user uses the Model row
- **THEN** the row presents one-character row identity, previous action, current root model, model position, next action, and one-character Manual/Auto state in one line

#### Scenario: User navigates structural targets
- **WHEN** the root model exposes authored root sockets
- **THEN** the Socket row presents Root plus those sockets as direct one-line previous/current/next navigation with one-character Manual/Auto state

#### Scenario: User navigates socket content
- **WHEN** an authored root socket is the selected structural target
- **THEN** the Content row directly presents empty plus compatible child model/anchor choices with one-character Manual/Auto state

#### Scenario: User navigates weapons
- **WHEN** legacy avatar/equipment content is reviewed after migration
- **THEN** the reviewer presents the same physical attachment possibilities through Socket and Content rows and does not expose a separate Weapon row

#### Scenario: User navigates poses
- **WHEN** the selected structural target resolves to a model instance with authored poses
- **THEN** the Pose row directly presents that instance's pose choices with one-character Manual/Auto state

#### Scenario: User changes reviewer options
- **WHEN** the user changes Grid, projection, Reference, or Fit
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
- **THEN** Model, Socket, applicable Content/Pose rows, and the tool strip remain single-line, non-applicable rows are omitted, and the deck does not exceed 25 percent of the usable panel height

#### Scenario: Long review identity is presented
- **WHEN** a model, socket, content, or pose value is longer than its available center field
- **THEN** the value shrinks within its configured readable range before using single-line ellipsis and does not wrap or increase deck height

#### Scenario: Non-applicable row is encountered
- **WHEN** Content has no selected authored socket or Pose has no selected model instance with authored poses
- **THEN** the corresponding row is omitted and the deck contracts vertically without changing unrelated review state

#### Scenario: Landscape controls fit more densely
- **WHEN** the same reviewer rotates to a supported landscape screen
- **THEN** it preserves the same flat interaction model and compact row semantics without introducing a separate layout workflow

#### Scenario: Device reserves edge insets
- **WHEN** the runtime safe area reserves space on any screen edge
- **THEN** actionable reviewer controls remain within the safe area without changing model, structural target, socket assignments, pose, camera, or row Auto state

#### Scenario: Device orientation changes at runtime
- **WHEN** screen dimensions or safe-area geometry change while the reviewer is active
- **THEN** the reviewer recomputes responsive layout and text fitting without requiring scene recreation or resetting review state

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

## ADDED Requirements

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

## REMOVED Requirements

### Requirement: Avatar review includes mounted equipment and equipment can be isolated
**Reason**: Avatar/equipment/holder semantics are replaced by generic root-model socket composition. Any reviewable asset can be selected as the root Model, and compatible children are assigned through normalized socket/anchor definitions rather than reviewer-specific mounted/isolated contexts.

**Migration**: Select the desired asset directly in the Model row for standalone review. To inspect it as an attachment, select a compatible root model, choose the authored Socket, assign the asset through Content, and use Pose on that selected model instance.

### Requirement: Avatar review supports transient compatible weapon selection
**Reason**: Weapon-specific primary-hand selection is replaced by generic per-root-socket Content assignments derived from the same normalized physical interface compatibility.

**Migration**: Select the authored root Socket and choose the desired compatible child model/anchor through Content; repeated and non-Hand attachments use the same mechanism.

### Requirement: Reviewer context choices derive from physical capabilities
**Reason**: Mounted/isolated review contexts are replaced by selecting any reviewable asset directly as the root Model and composing compatible children through authored root sockets.

**Migration**: Use Model for standalone inspection and Socket/Content for composition; no separate context mode is required.
