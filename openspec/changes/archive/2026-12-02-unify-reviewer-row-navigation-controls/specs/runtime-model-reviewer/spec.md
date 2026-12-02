## MODIFIED Requirements

### Requirement: Reviewer supports explicit model and pose navigation

The reviewer SHALL expose both sequential previous/next navigation and direct one-layer selector navigation for each applicable Model, Socket, Content, and Pose dimension, while preserving deterministic ordering and existing review-state semantics.

#### Scenario: Model navigation is used
- **WHEN** the user invokes previous/next model or presses the corresponding ↑/↓ key
- **THEN** the reviewer moves deterministically to the previous/next reviewable root model and resets structural target plus socket assignments to that model's deterministic review baseline

#### Scenario: Model is selected directly
- **WHEN** the user selects a model from the Model selector
- **THEN** the reviewer selects that exact catalog model using the same model-change transition as previous/next navigation, including the existing model-load and fit behavior

#### Scenario: Pose navigation is used
- **WHEN** the user invokes previous/next pose or presses the corresponding ←/→ key while the selected structural target resolves to a model instance with authored poses
- **THEN** the reviewer moves deterministically to the previous/next planned pose for that model instance without changing root model, socket assignments, or camera framing

#### Scenario: Pose is selected directly
- **WHEN** the user selects an authored pose from the Pose selector
- **THEN** the reviewer selects that exact pose on the currently inspected model instance without changing the root model, structural target, socket assignments, or camera framing

#### Scenario: Socket navigation is used
- **WHEN** the user invokes previous/next Socket
- **THEN** the reviewer cycles through Root followed by every authored root socket in catalog order with wraparound, without changing any socket content assignments

#### Scenario: Socket is selected directly
- **WHEN** the user opens the Socket selector and chooses Root or an authored root socket
- **THEN** the reviewer selects that structural target directly without changing assignments on other sockets

#### Scenario: Content navigation is used
- **WHEN** an authored root socket is selected and the user invokes previous/next Content
- **THEN** the reviewer cycles through Empty followed by every compatible child-model/child-anchor pairing in the catalog's deterministic order with wraparound, changing only the selected socket assignment

#### Scenario: Content is selected directly
- **WHEN** an authored root socket is selected and the user opens the Content selector and chooses empty or a compatible child-model/child-anchor pairing
- **THEN** the reviewer applies only that socket assignment and preserves unrelated socket assignments

#### Scenario: Root is the structural target
- **WHEN** Root is selected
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
- **WHEN** the current root model has no authored root sockets or compatible content choices
- **THEN** Socket remains visible as Root with its selector/arrows disabled, Content controls are omitted, and the reviewer does not fabricate a weapon-specific choice

#### Scenario: Static model is selected
- **WHEN** the selected model instance has no pose profile
- **THEN** Pose navigation and its selector are unavailable for that instance and no synthetic pose is introduced

#### Scenario: A dimension has only one choice
- **WHEN** the current Model, Socket, Content, or Pose dimension has only one valid choice
- **THEN** its current value remains visible and its previous/next buttons and selector are disabled rather than presenting fake navigation

### Requirement: Pose autoplay and model auto-advance are independent

The reviewer SHALL expose row-owned Manual/Auto modes for applicable Model, Socket, Content, and Pose navigation and SHALL compose enabled automatic modes deterministically with Pose as the inner cycle, then Content, Socket, and Model as outer cycles. Manual arrow navigation and direct selector changes SHALL restart the shared automatic review clock without disabling the row's Auto state.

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
- **WHEN** the user invokes previous/next on Model, Socket, Content, or Pose, or directly selects a value in any of those rows while that row is in Auto mode
- **THEN** the requested selection takes effect immediately, the automatic review clock restarts from the new selection, and that row's Auto state remains enabled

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

#### Scenario: Manual navigation changes one dimension
- **WHEN** the user navigates Socket, Content, or Pose manually
- **THEN** unrelated socket assignments, other row selections, and camera framing remain unchanged

#### Scenario: Model navigation changes the root subject
- **WHEN** the user navigates Model manually
- **THEN** the selected root model changes using the existing model-load/fit behavior and its structural/content/pose state resets to the deterministic model baseline

### Requirement: Reviewer concentrates actionable controls in the bottom interaction deck

The runtime reviewer SHALL keep the upper and central viewport passive while presenting all explicit Focus actions in one responsive bottom deck. Every applicable Model, Socket, Content, and Pose row SHALL use the same left-to-right control order: responsive row identity, previous action, direct selector showing the current value, next action, and row-owned Manual/Auto control. It SHALL NOT require dialogs, nested windows, or secondary reviewer screens.

#### Scenario: Reviewer UI is presented
- **WHEN** Focus mode is active
- **THEN** the upper HUD contains compact passive telemetry without duplicating the current root-model identity already shown in the Model row

#### Scenario: User navigates models
- **WHEN** the user uses the Model row
- **THEN** the row presents its responsive row label, previous action, direct model selector, model position, next action, and responsive Manual/Auto state in one line

#### Scenario: User navigates structural targets
- **WHEN** the root model exposes authored root sockets
- **THEN** the Socket row presents Root plus those sockets through a direct selector with previous/next stepping controls

#### Scenario: User navigates socket content
- **WHEN** an authored root socket is the selected structural target
- **THEN** the Content row presents Empty plus every compatible child model/anchor choice through a direct selector with previous/next stepping controls

#### Scenario: User navigates weapons
- **WHEN** legacy avatar/equipment content is reviewed after migration
- **THEN** the reviewer presents the same physical attachment possibilities through Socket and Content selectors and does not expose a separate Weapon row

#### Scenario: User navigates poses
- **WHEN** the selected structural target resolves to a model instance with authored poses
- **THEN** the Pose row presents responsive row identity, previous action, direct pose selector, next action, and responsive Manual/Auto state in one line

#### Scenario: User changes reviewer options
- **WHEN** the user changes Grid, projection, Reference, or Fit
- **THEN** those actions remain directly visible in the same bottom deck with the longest readable labels that fit and do not open another persistent UI layer

#### Scenario: User manipulates the viewport
- **WHEN** the user drags, pans, pinches, wheels, or double-taps the passive viewport
- **THEN** Hero Camera retains ownership of the corresponding camera interaction without navigation or selector controls overlapping the primary viewing area

#### Scenario: Reviewer runs on desktop
- **WHEN** the reviewer is used with a keyboard
- **THEN** existing model/pose keyboard navigation remains available while all four dimensions remain directly selectable from the bottom deck

#### Scenario: Mobile safe area reserves bottom space
- **WHEN** the runtime reports a bottom safe-area inset
- **THEN** the interaction deck keeps its actionable controls inside that safe area instead of placing them under system UI

#### Scenario: Gesture guidance is not persistently needed
- **WHEN** the normal reviewer HUD is shown
- **THEN** the viewport is not permanently occupied by a gesture-help sentence and the bottom interaction deck remains focused on current controls and state

#### Scenario: Direct selectors contain large inventories
- **WHEN** Model, Socket, Content, or Pose has many choices
- **THEN** its complete deterministic choice set remains reachable through the transient dropdown list without expanding the bottom deck

#### Scenario: Responsive layout changes
- **WHEN** available width changes
- **THEN** all four rows retain the same control order, single-line layout, responsive label density, and existing safe-area/height constraints while preserving useful selector width

#### Scenario: Camera and tools remain accessible
- **WHEN** any row is navigated or a selector is opened and dismissed
- **THEN** the passive viewport remains available for Hero Camera input and the existing Grid/Projection/Reference/Fit controls remain in the same bottom deck
