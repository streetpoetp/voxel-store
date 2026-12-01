# Spec Delta

## ADDED Requirements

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
