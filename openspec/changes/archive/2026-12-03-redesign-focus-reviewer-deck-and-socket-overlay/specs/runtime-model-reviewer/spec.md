# Spec Delta

## MODIFIED Requirements

### Requirement: Reviewer supports explicit model and pose navigation
The reviewer SHALL use direct horizontal scroll-table selection for Model, root Pose, Socket, Content, and contextual child Pose without Focus arrow buttons. Root Pose SHALL remain bound to the root subject regardless of Socket selection, while child Pose SHALL address only the assigned child on the selected socket. Existing keyboard stepping, camera semantics, and authoritative review state SHALL remain deterministic.

#### Scenario: Model navigation is used
- **WHEN** the user scrolls and activates a Model cell or uses the corresponding ↑/↓ keyboard navigation
- **THEN** the reviewer selects that exact reviewable root model, keeps the selected Model cell visible, and resets attachment review state to that model's deterministic baseline using existing model-load and fit behavior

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
- **THEN** the reviewer selects that exact catalog model using the same model-change transition as keyboard Model navigation, including existing model-load and fit behavior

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
The reviewer SHALL expose fixed A/M state controls for applicable Model, root Pose, Socket, Content, and child Pose rows. Automatic review SHALL coordinate a stable Subject lane and Attachment lane: root Pose is the Subject inner cycle; child Pose, Content, and Socket form the Attachment inner-to-outer cycle; Model is the outer advance after enabled review lanes complete.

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
- **THEN** the reviewer completes the enabled Subject pose cycle before the enabled Attachment cycle and preserves a deterministic review order

#### Scenario: All applicable rows are Auto
- **WHEN** Model, root Pose, Socket, Content, and applicable child Pose are Auto and the current root model's enabled Subject and Attachment cycles complete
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
- **WHEN** root Pose is Auto and reaches the final root pose while an enabled Attachment auto cycle exists
- **THEN** automatic review proceeds into the enabled Attachment cycle without hiding or reinterpreting the root Pose row

#### Scenario: Child Pose sequence reaches its end
- **WHEN** child Pose is Auto and reaches the final pose for the selected assigned child
- **THEN** progression carries to the next enabled outer Attachment row in Content-then-Socket order, or wraps the child pose cycle when no outer Attachment row is enabled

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
- **THEN** the selected root model changes using existing model-load/fit behavior and the new model begins from its deterministic Subject and Attachment baseline

#### Scenario: Pose row is Auto
- **WHEN** an applicable root Pose or child Pose row is Auto and its current pose completes the review interval
- **THEN** that explicit pose row advances according to its Subject or Attachment lane without changing unrelated pose state

#### Scenario: Content and Pose rows are Auto
- **WHEN** Content and child Pose are Auto for an authored socket with assigned content and the final child pose completes
- **THEN** the reviewer advances that socket to its next Content choice and starts the new child from its deterministic pose baseline

#### Scenario: Socket, Content, and Pose rows are Auto
- **WHEN** Socket, Content, and child Pose are Auto and the selected socket's enabled attachment cycle completes
- **THEN** the reviewer advances to the next structural target without enumerating unrelated assignment combinations

#### Scenario: Pose sequence reaches its end
- **WHEN** an Auto pose row reaches its final pose
- **THEN** root Pose carries into the enabled Attachment lane when applicable, while child Pose carries through Content then Socket, and either row wraps when no enabled outer row applies

#### Scenario: Weapon and Pose rows are Auto
- **WHEN** a legacy compact-reviewer workflow would have enabled Weapon and Pose Auto together
- **THEN** the redesigned reviewer expresses that behavior as Content and child Pose Auto on the selected socket, with child Pose as the inner Attachment cycle

#### Scenario: Model, Weapon, and Pose rows are Auto
- **WHEN** a legacy compact-reviewer workflow would have enabled Model, Weapon, and Pose Auto together
- **THEN** the redesigned reviewer expresses that behavior through Model, Content, and child Pose Auto, with Socket participating when enabled and root Pose remaining independently configurable

### Requirement: Reviewer concentrates actionable controls in the bottom interaction deck
The runtime reviewer SHALL keep Focus actions in one flat responsive bottom deck organized as a stable Subject group and contextual Attachment group. Model and Content SHALL use visual horizontal tables; root Pose, Socket, and child Pose SHALL use compact horizontal identity tables. Focus rows SHALL NOT use previous/next arrow buttons, popovers, dialogs, nested windows, or secondary reviewer screens.

#### Scenario: Reviewer UI is presented
- **WHEN** Focus mode is active
- **THEN** the upper HUD contains compact passive telemetry while Subject controls, Attachment controls, and reviewer tools remain in one bottom deck

#### Scenario: User reviews the Subject group
- **WHEN** a root model is focused
- **THEN** Model is always shown and root Pose is shown whenever that root model has authored poses, independent from the selected Socket

#### Scenario: User navigates models
- **WHEN** the user uses the Model row
- **THEN** the row presents a horizontally scrollable visual model table and a fixed A/M state control without previous/next arrow buttons

#### Scenario: User navigates root poses
- **WHEN** the root model has authored poses
- **THEN** the Subject group presents exact root pose identities in a horizontal table with a fixed A/M control and no arrow transport

#### Scenario: User navigates structural targets
- **WHEN** the user reviews structural targets for the current root model
- **THEN** the Attachment group presents Root followed by every authored root socket in a horizontal Socket table with a fixed A/M control and no arrow transport

#### Scenario: User navigates socket content
- **WHEN** an authored root socket is selected
- **THEN** Content presents Empty plus every compatible child model/anchor choice as a horizontal visual table with a fixed A/M control

#### Scenario: User navigates child poses
- **WHEN** the selected socket contains an assigned child with authored poses
- **THEN** the Attachment group presents a child Pose row beneath Content without replacing or hiding the root Pose row

#### Scenario: User navigates weapons
- **WHEN** legacy avatar/equipment content is reviewed after migration
- **THEN** the reviewer presents the same physical attachment possibilities through Socket and Content tables and does not expose a separate Weapon row

#### Scenario: User changes reviewer options
- **WHEN** the user changes Grid, projection, Reference, or Fit
- **THEN** those actions remain directly visible in the same bottom deck and do not open another persistent UI layer

#### Scenario: User manipulates the viewport
- **WHEN** the user drags, pans, pinches, wheels, or double-taps the viewport outside an intentional socket-beacon tap
- **THEN** Hero Camera retains ownership of the corresponding camera interaction without deck or beacon controls stealing drag gestures

#### Scenario: Reviewer runs on desktop
- **WHEN** the reviewer is used with keyboard and mouse
- **THEN** existing keyboard stepping remains available while horizontal tables support click, wheel, direct cell activation, and scrolling

#### Scenario: Mobile safe area reserves bottom space
- **WHEN** the runtime reports a bottom safe-area inset
- **THEN** Subject, Attachment, and tool controls remain inside that safe area instead of being placed under system UI

#### Scenario: Gesture guidance is not persistently needed
- **WHEN** the normal reviewer HUD is shown
- **THEN** the viewport is not permanently occupied by gesture-help text and the deck remains focused on current controls and state

#### Scenario: User scrolls a choice table
- **WHEN** the user drags, swipes, wheels, or otherwise scrolls a horizontal choice table
- **THEN** the table scrolls without changing selection until the user intentionally activates a cell

#### Scenario: Selected choice changes automatically
- **WHEN** Auto progression changes a table selection
- **THEN** the corresponding table keeps the selected cell visible without opening another surface or resetting unrelated Subject or Attachment state

#### Scenario: Compact screen is used
- **WHEN** available width is constrained
- **THEN** tables remain horizontal, visual rows reduce visible neighbor count before becoming unreadable, fixed A/M controls preserve table width, and the deck preserves the 3D viewport instead of stacking a second-level interface

#### Scenario: User navigates poses
- **WHEN** the user reviews authored poses in Focus
- **THEN** root poses remain in the Subject P table and assigned-child poses appear in contextual CP, each with direct horizontal selection and fixed A/M state

#### Scenario: User scrolls a choice strip
- **WHEN** the user drags, swipes, wheels, or otherwise scrolls any Focus choice table
- **THEN** the table scrolls without changing selection until the user intentionally activates a cell

### Requirement: Reviewer interaction deck remains bounded inside the usable screen
The reviewer SHALL keep its interaction deck inside the runtime safe area, preserve the primary screen area for the 3D subject, keep all visible rows single-line, and use stable Subject/Attachment grouping plus compact fixed A/M controls before allowing text or controls to expand the deck vertically.

#### Scenario: Portrait controls would wrap
- **WHEN** the available portrait width would otherwise force Focus controls to wrap
- **THEN** visible Subject rows, applicable Attachment rows, and tools remain single-line, table cells compact appropriately, and the deck does not exceed 25 percent of the usable panel height

#### Scenario: Long review identity is presented
- **WHEN** a model, socket, content, root pose, or child pose identity exceeds its available table-cell width
- **THEN** defined label compaction and single-line ellipsis are used without increasing deck height or reducing fixed A/M control space

#### Scenario: Empty socket is selected
- **WHEN** an authored Socket is selected with Empty Content
- **THEN** child Pose is omitted while Model, root Pose, Socket, and Content remain stable and the deck does not repurpose another row

#### Scenario: Assigned child has no poses
- **WHEN** an authored Socket contains static assigned Content
- **THEN** child Pose is omitted while the rest of Subject and Attachment layout remains stable

#### Scenario: Landscape controls fit more densely
- **WHEN** the same reviewer rotates to a supported landscape screen
- **THEN** tables expose more neighboring choices while preserving the same one-layer Subject/Attachment interaction model

#### Scenario: Device reserves edge insets
- **WHEN** the runtime safe area reserves space on any screen edge
- **THEN** actionable reviewer controls remain inside the safe area without changing model, socket assignments, root pose, child pose, camera, or row A/M state

#### Scenario: Device orientation changes at runtime
- **WHEN** screen dimensions or safe-area geometry change while the reviewer is active
- **THEN** the reviewer recomputes table windows, status fitting, and deck geometry without requiring scene recreation or resetting review state

#### Scenario: Portrait controls wrap
- **WHEN** portrait width would otherwise force Focus controls to wrap
- **THEN** the two-lane Subject/Attachment deck keeps applicable rows single-line, compacts table visibility rather than stacking another level, and remains within the existing usable-height budget

#### Scenario: Non-applicable row is encountered
- **WHEN** Content has no selected authored socket, root Pose has no authored root poses, or child Pose has no assigned pose-authored child
- **THEN** only the non-applicable row is omitted while all unrelated Subject and Attachment rows retain their meaning and state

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

### Requirement: Reviewer control labels adapt to measured available width
The reviewer SHALL choose table-label density from actual resolved width while reserving fixed space for row keys and one-character A/M state controls. Model, Socket, Content, root Pose, and child Pose labels MAY compact, but Auto/Manual SHALL always render as `A`/`M`; tools SHALL use the most descriptive labels that fit without wrapping or reducing required table/tap space.

#### Scenario: Full row labels fit
- **WHEN** the resolved deck can contain descriptive row keys without reducing useful table space
- **THEN** row keys MAY use words such as Model, Socket, Content, and Pose while A/M controls remain single-character

#### Scenario: Compact row labels are needed
- **WHEN** descriptive row keys reduce useful table width
- **THEN** the reviewer uses stable abbreviations such as M, P, S, C, and CP while preserving the same controls and selections

#### Scenario: Tool labels fit
- **WHEN** the tool strip has sufficient resolved width
- **THEN** tools use the most descriptive fitting labels such as Grid, Orthographic/Perspective, Reference, and Fit

#### Scenario: Tool labels require compaction
- **WHEN** descriptive tool labels do not fit
- **THEN** the reviewer compacts only tool labels toward G, O/P, R, and F without changing A/M controls or shrinking choice tables unnecessarily

#### Scenario: Stateful label width is evaluated
- **WHEN** a tool can display multiple state labels such as Orthographic/Perspective
- **THEN** density selection reserves width for the widest label in that density so changing state does not unexpectedly change layout density

#### Scenario: Width increases again
- **WHEN** available width grows after previously requiring compact labels
- **THEN** the reviewer upgrades row/tool labels to the most descriptive density that fits while retaining A/M controls and current selections

#### Scenario: Ordinary frame updates occur
- **WHEN** resolved geometry, visible controls, language/font inputs, and relevant display state are unchanged
- **THEN** the reviewer does not remeasure or recompute responsive label density during ordinary per-frame review updates

#### Scenario: Full labels fit
- **WHEN** descriptive row/tool labels fit without reducing required table or tap space
- **THEN** the reviewer may use the most descriptive row and tool labels while every Auto/Manual state control remains fixed as A/M

#### Scenario: Compact labels fit but full labels do not
- **WHEN** descriptive labels do not fit but compact labels do
- **THEN** the reviewer compacts row keys and tools while keeping A/M fixed and preserving the same tables and selections

#### Scenario: Only tight labels fit
- **WHEN** only the tightest label set fits the measured deck width
- **THEN** the reviewer uses M/P/S/C/CP and compact G/O-or-P/R/F tool labels while A/M remains unchanged and controls do not wrap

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
- **WHEN** Socket or Content exposes more choices than fit in its lane width
- **THEN** the table remains bounded to that lane and provides horizontal scrolling without expanding deck height

## ADDED Requirements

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
The Focus status panel SHALL use a layout-determined width that is independent from current label text. Status values SHALL auto-fit within bounded single-line slots only when value or slot geometry changes, so model/socket/metric changes do not resize the panel or trigger per-frame text measurement.

#### Scenario: Focus status values change
- **WHEN** model, inspected instance, dimensions, VPU, triangle count, or facing text changes
- **THEN** the outer Focus status panel keeps the same resolved width for the current layout while affected labels fit within their existing slots

#### Scenario: Status value is too long
- **WHEN** a status value does not fit its slot at the preferred font size
- **THEN** only that value shrinks to its readable minimum before single-line ellipsis and neighboring slots keep stable geometry

#### Scenario: Available width changes
- **WHEN** safe area, panel width, or orientation changes
- **THEN** the status panel recomputes its bounded layout width and label fitting without resetting review state

#### Scenario: Ordinary frame updates occur
- **WHEN** status values and resolved slot geometry are unchanged
- **THEN** the reviewer does not repeat status text measurement or alter status-panel width solely because another frame elapsed
