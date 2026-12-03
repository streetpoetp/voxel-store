# Spec Delta

## MODIFIED Requirements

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

## ADDED Requirements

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
