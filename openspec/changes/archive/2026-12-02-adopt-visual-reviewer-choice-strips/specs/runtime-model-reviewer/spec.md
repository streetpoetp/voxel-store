# Spec Delta

## MODIFIED Requirements

### Requirement: Reviewer supports explicit model and pose navigation
The reviewer SHALL expose deterministic previous/next stepping and direct horizontal choice-strip selection for Model, Socket, Content, and Pose while preserving the existing review-state transitions, camera semantics, and row-owned Auto state.

#### Scenario: Model navigation is used
- **WHEN** the user invokes previous/next model or presses the corresponding ↑/↓ key
- **THEN** the reviewer moves deterministically to the previous/next reviewable root model, keeps the selected visual cell visible, and resets structural target plus socket assignments to that model's deterministic review baseline

#### Scenario: Model is selected directly
- **WHEN** the user activates a visual Model cell in the horizontal strip
- **THEN** the reviewer selects that exact catalog model using the same model-change transition as previous/next navigation, including existing model-load and fit behavior

#### Scenario: Pose navigation is used
- **WHEN** the user invokes previous/next pose or presses the corresponding ←/→ key while the selected structural target resolves to a model instance with authored poses
- **THEN** the reviewer moves deterministically to the previous/next planned pose for that model instance without changing root model, socket assignments, or camera framing

#### Scenario: Pose is selected directly
- **WHEN** the user activates a Pose cell in the horizontal strip
- **THEN** the reviewer selects that exact pose on the currently inspected model instance without changing root model, structural target, socket assignments, or camera framing

#### Scenario: Socket navigation is used
- **WHEN** the user invokes previous/next Socket or activates Root or an authored root-socket cell
- **THEN** the reviewer selects that structural target deterministically without changing assignments on other sockets

#### Scenario: Content navigation is used
- **WHEN** an authored root socket is selected and the user invokes previous/next Content or activates Empty or a compatible visual Content cell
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
- **THEN** the reviewer exposes the same physical possibility through generic Socket and visual Content strips rather than a weapon-specific row

#### Scenario: Subject has no weapon choice
- **WHEN** the current root model has no applicable authored socket/content choice
- **THEN** Socket remains visible with Root selected, Content is omitted, and the reviewer does not fabricate a weapon-specific choice

#### Scenario: Static model is selected
- **WHEN** the selected model instance has no pose profile
- **THEN** the Pose strip is omitted for that instance and no synthetic pose is introduced

#### Scenario: A dimension has only one choice
- **WHEN** the current Model, Socket, Content, or Pose dimension has only one valid choice
- **THEN** its current value remains visibly selected while previous/next actions are disabled and no fake alternatives are shown

### Requirement: Reviewer concentrates actionable controls in the bottom interaction deck
The runtime reviewer SHALL keep explicit Focus actions in one flat responsive bottom deck. Model and Content SHALL use horizontal visual choice strips whose cells show actual baked voxel models as primary content; Socket and Pose SHALL use compact horizontal identity strips. The reviewer SHALL NOT require combobox popovers, dialogs, nested windows, or secondary reviewer screens.

#### Scenario: Reviewer UI is presented
- **WHEN** Focus mode is active
- **THEN** the upper HUD contains compact passive telemetry while Model, Socket, applicable Content/Pose, and reviewer tools remain in the bottom deck

#### Scenario: User navigates models
- **WHEN** the user uses the Model row
- **THEN** the row presents previous action, a horizontally scrollable visual model strip, model position, next action, and responsive Manual/Auto state without wrapping

#### Scenario: User navigates structural targets
- **WHEN** the user reviews structural targets for the current root model
- **THEN** the Socket row remains visible and presents Root followed by every authored root socket as compact horizontal cells with stepping controls

#### Scenario: User navigates socket content
- **WHEN** an authored root socket is the selected structural target
- **THEN** the Content row presents Empty plus every compatible child model/anchor choice as a horizontal strip whose non-empty cells show the child voxel model as primary content

#### Scenario: User navigates weapons
- **WHEN** legacy avatar/equipment content is reviewed after migration
- **THEN** the reviewer presents the same physical attachment possibilities through Socket and Content strips and does not expose a separate Weapon row

#### Scenario: User navigates poses
- **WHEN** the selected structural target resolves to a model instance with authored poses
- **THEN** the Pose row presents exact pose identities as compact horizontal cells with previous/next and responsive Manual/Auto state

#### Scenario: User changes reviewer options
- **WHEN** the user changes Grid, projection, Reference, or Fit
- **THEN** those actions remain directly visible in the same bottom deck with the longest readable labels that fit and do not open another persistent UI layer

#### Scenario: User manipulates the viewport
- **WHEN** the user drags, pans, pinches, wheels, or double-taps the passive viewport outside the bottom deck
- **THEN** Hero Camera retains ownership of the corresponding camera interaction without strip controls overlapping the primary viewing area

#### Scenario: Reviewer runs on desktop
- **WHEN** the reviewer is used with keyboard and mouse
- **THEN** existing model/pose keyboard navigation remains available while horizontal strips support click, wheel, and direct cell activation in the bottom deck

#### Scenario: Mobile safe area reserves bottom space
- **WHEN** the runtime reports a bottom safe-area inset
- **THEN** the interaction deck keeps visual/text strips and actions inside that safe area instead of placing them under system UI

#### Scenario: Gesture guidance is not persistently needed
- **WHEN** the normal reviewer HUD is shown
- **THEN** the viewport is not permanently occupied by a gesture-help sentence and the bottom interaction deck remains focused on current controls and state

#### Scenario: User scrolls a choice strip
- **WHEN** the user drags, swipes, wheels, or otherwise scrolls a horizontal choice strip
- **THEN** the strip scrolls without changing selection until the user activates a cell or invokes previous/next navigation

#### Scenario: Selected choice changes automatically
- **WHEN** Auto progression changes Model, Socket, Content, or Pose
- **THEN** the corresponding strip keeps the selected cell visible without opening another surface or resetting unrelated review state

#### Scenario: Compact screen is used
- **WHEN** available width is constrained
- **THEN** strips remain horizontal, visual rows reduce visible neighbor count before becoming unreadable, and the deck preserves the 3D viewport instead of stacking a second-level selector interface

### Requirement: Socket and Content selectors preserve authoritative identity
Socket and Content choice strips SHALL expose the complete reachable choice set while allowing compact display labels. The selected authored socket frame and exact child-model/child-anchor pairing SHALL remain authoritative regardless of visual thumbnail, shortened label, or scroll position.

#### Scenario: Socket selector opens
- **WHEN** the user reviews the Socket strip
- **THEN** Root and every authored root socket are directly reachable in deterministic order using their authoritative identities

#### Scenario: Socket label needs compaction
- **WHEN** a socket identity is too long for its compact cell at the current density
- **THEN** the reviewer MAY omit known structural prefixes and compact side tokens for display while preserving the complete authored frame in review state and descriptive metadata

#### Scenario: Content selector opens
- **WHEN** the user reviews the Content strip for an authored root socket
- **THEN** Empty plus every compatible child-model/child-anchor pairing remains directly reachable and non-empty choices show the child model visually

#### Scenario: Content choice has one compatible anchor
- **WHEN** a child model appears only once in the selected socket's compatible choice set
- **THEN** its visual cell MAY emphasize the model preview and short model identity while retaining the exact anchor internally

#### Scenario: Content choice needs disambiguation
- **WHEN** one child model contributes multiple compatible anchors to the selected socket
- **THEN** each visual cell remains distinct and its secondary display includes enough anchor identity to distinguish the alternatives

#### Scenario: Selector popover is dismissed
- **WHEN** the user completes or abandons direct choice navigation
- **THEN** the reviewer remains in the same bottom deck and no transient popover, dialog, or nested reviewer surface remains open

#### Scenario: Selector contains many choices
- **WHEN** Socket or Content exposes more choices than fit horizontally in the available row width
- **THEN** the strip remains bounded to the usable deck area and provides horizontal scrolling without expanding deck height

#### Scenario: Root-only model is inspected
- **WHEN** the selected root model declares no authored root sockets
- **THEN** Socket still exposes Root as structural-monitoring evidence and Content remains non-applicable

## ADDED Requirements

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
