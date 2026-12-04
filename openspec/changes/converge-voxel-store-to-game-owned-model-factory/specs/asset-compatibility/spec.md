# Spec Delta

## ADDED Requirements

### Requirement: Compatibility is scoped to the selected game project
Voxel-store SHALL evaluate model composition only among models and requirements inside the explicitly selected game project and only when that game's production requirements make the relationship relevant. Matching frames in another project SHALL be invisible.

#### Scenario: Two projects use the same frame names
- **WHEN** models in two different game projects both expose `Mount` and `Grip.Primary`
- **THEN** the factory does not create a cross-project compatibility relationship

### Requirement: Game requirements may choose any valid model topology
Compatibility SHALL NOT require a universal humanoid, holder, equipment, hand, limb, or root-part convention beyond generic Hero.Voxel structural validity. The selected game's explicit model requirements determine expected parts, sockets, anchors, and reference targets.

#### Scenario: Combat game uses pure hands
- **WHEN** one game explicitly requires separate hand parts and grip references
- **THEN** compatibility validates that exact structure for that game only

#### Scenario: City game uses full limbs
- **WHEN** another game uses integrated arms/legs and no weapon interfaces
- **THEN** that topology is valid without inheriting combat conventions

### Requirement: Matching uses concrete authored frames and explicit relationships
Within one selected game project, compatible placement SHALL derive from concrete authored sockets, anchors, exact reference targets, and explicit relationship requirements. Store interface-profile identity, model classification, form, traits, or naming SHALL NOT fabricate compatibility.

#### Scenario: Explicit pair has valid frames
- **WHEN** a game's declared parent/child relationship exposes the exact required frames
- **THEN** compatibility may validate the concrete pair

#### Scenario: Old profile metadata remains
- **WHEN** stale interface-profile text exists but required frames are absent
- **THEN** compatibility fails closed and does not infer a pair

### Requirement: Active attachment mounting remains exact
For a valid attachment, the child model root SHALL be resolved exactly from the current parent socket world transform and the authored child bind anchor. Generic mounting behavior SHALL remain independent from game-specific topology.

#### Scenario: Attached child follows parent socket
- **WHEN** a compatible child is attached
- **THEN** its root follows the exact current binding transform until detach/remove

### Requirement: Owned-part external references remain exact and fall back on detach
When a game model uses an owned-part reference to an attached child target, the referenced part SHALL follow the exact target while that attachment binding exists. Removing the attachment SHALL clear the external reference before membership disappears so the part immediately falls back to its authored hierarchy transform.

#### Scenario: Hand follows weapon grip
- **WHEN** a game's hand part references an attached weapon's `Grip.Primary`
- **THEN** it follows that target exactly while attached

#### Scenario: Weapon detaches
- **WHEN** the attachment is removed
- **THEN** the hand reference clears and the hand returns to authored hierarchy authority without blend/profile logic

### Requirement: Compatibility evidence remains project-local
Compatibility proof SHALL live with the relevant selected game project/model evidence and SHALL NOT make one game's model changes invalidate another game project.

#### Scenario: One game's grip topology changes
- **WHEN** Core Raid changes a grip
- **THEN** only Core Raid dependent compatibility/proof becomes stale

## REMOVED Requirements

### Requirement: General reusable model owns one canonical root with optional rigid visual children
**Reason**: A universal Store model topology conflicts with game-owned topology.

**Migration**: Keep only generic provider structural validity and let each game requirement define model topology.

### Requirement: Hand-held grip targets define pure-hand presentation
**Reason**: Pure-hand presentation is game-specific.

**Migration**: Declare it only in games/models that require it.

### Requirement: Interface profiles define reusable physical contract expectations
**Reason**: Store interface profiles are retired.

**Migration**: Validate concrete authored frames and explicit project-local relationships.

### Requirement: Socket and animation contracts remain gameplay-neutral
**Reason**: The old wording is tied to Store reusable-model orchestration.

**Migration**: Keep generic attachment mechanics in Hero.Voxel and keep gameplay business logic in the consuming game.

### Requirement: Compatibility uses independent authored motion pairs
**Reason**: Store-wide reusable compatibility coverage is removed.

**Migration**: Prove only explicit selected-project pairs using their actual model-local motion.

### Requirement: Active attachments are exact-mounted to the current binding reference
**Reason**: The mechanic remains valid but the old requirement is framed as Store reusable authority.

**Migration**: Use the new project-scoped exact-mount requirement above.

### Requirement: Root-owned part references follow exact attached child targets
**Reason**: The mechanic remains valid but the old requirement is coupled to Store reusable model authority.

**Migration**: Use the new project-scoped owned-part reference requirement above.

### Requirement: Removing an attachment restores authored root-owned part authority
**Reason**: The mechanic remains valid but the old requirement is coupled to Store reusable model authority.

**Migration**: Use the new clear-before-remove/fallback requirement above.
