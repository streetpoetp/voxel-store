# Spec Delta

## MODIFIED Requirements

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

## ADDED Requirements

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
