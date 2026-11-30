# Spec Delta

## MODIFIED Requirements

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

## ADDED Requirements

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
