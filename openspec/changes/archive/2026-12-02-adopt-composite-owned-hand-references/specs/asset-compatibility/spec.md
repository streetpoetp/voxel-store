# Spec Delta

## ADDED Requirements

### Requirement: General models may own externally referenceable visual parts
A reusable v4 general model SHALL keep one canonical `Body` root while allowing additional rigid child parts whose presentation may be externally referenced without changing root placement or attachment authority.

#### Scenario: Humanoid owns rigid hand parts
- **WHEN** a v4 general humanoid authors `Body` as its assembly origin and authors `Hand.Left` or `Hand.Right` as rigid descendants
- **THEN** compatibility accepts the multipart model when `Body` remains the single root/placement authority
- **AND** the owned hand parts remain part of the same stable model identity

#### Scenario: Legacy avatar remains single-body
- **WHEN** an existing legacy `avatar` participates in reusable equipment compatibility
- **THEN** its existing single-rigid-`Body` contract remains valid and no owned-part migration is required

### Requirement: Parent sockets may declare optional owned-part references
A parent physical socket SHALL be allowed to declare zero or more gameplay-neutral owned-part references, each using an authored anchor on a root-owned part and an exact target socket on the selected attached child.

#### Scenario: Socket has no owned-part reference
- **WHEN** a parent socket declares no owned-part references
- **THEN** it remains a valid physical socket and attachment compatibility behaves exactly as ordinary socket-to-anchor composition

#### Scenario: Socket references one owned hand
- **WHEN** a hand-capable parent socket declares an owned-part anchor and exact child target socket
- **THEN** a compatible attached child may drive that root-owned part through the provider Composite reference contract
- **AND** the owned part remains in the root model rather than becoming another attached model

#### Scenario: Socket references two owned parts
- **WHEN** one parent socket declares two valid owned-part references such as two authored hand anchors
- **THEN** both references may target distinct exact sockets on the same attached child without creating another attachment identity

### Requirement: Owned-part references refine a compatible pair without becoming compatibility capabilities
Owned-part reference frames SHALL remain exact presentation constraints on an already capability-compatible parent/child pair and SHALL NOT create a new capability match, gameplay role, or pair-specific corrective transform.

#### Scenario: Capability-compatible child satisfies reference targets
- **WHEN** parent socket and child anchor match by existing capability/side rules and the child also exposes every exact target socket required by that parent socket
- **THEN** the pair is eligible for composed owned-part-reference proof

#### Scenario: Capability-compatible child lacks a reference target
- **WHEN** parent socket and child anchor match by existing capability/side rules but the child lacks an exact target socket declared by one or more owned-part references
- **THEN** the attachment pair remains compatible through the existing socket-to-anchor contract
- **AND** only owned-part references whose exact target sockets exist on that child are eligible for presentation
- **AND** no substitute target is inferred by name or semantics

#### Scenario: Similar model names imply a grip relationship
- **WHEN** a model, form, morphology, trait, Collection, or gameplay role appears semantically related to a referenced part
- **THEN** compatibility does not infer any owned-part reference unless the exact authored frames declare it

### Requirement: Owned-part reference topology remains acyclic
An owned-part reference SHALL only target an attachment whose own parent reference is independent from the referenced root-owned subtree, so reusable composition remains deterministic and cycle-free.

#### Scenario: Equipment attaches from stable Body socket
- **WHEN** equipment attaches through a `Body`-owned socket and a root-owned hand part references a socket on that equipment
- **THEN** compatibility accepts the direction `Body -> attachment -> referenced hand presentation`

#### Scenario: Attachment parent depends on referenced hand subtree
- **WHEN** the target attachment is itself parented through the same referenced part or one of that part's descendants
- **THEN** compatibility rejects the relationship instead of publishing a feedback cycle
