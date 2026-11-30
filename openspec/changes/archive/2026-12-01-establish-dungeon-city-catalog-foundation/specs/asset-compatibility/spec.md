# Spec Delta

## ADDED Requirements

### Requirement: Physical interfaces determine general-model compatibility participation
A reusable general model SHALL participate in attachment compatibility only through explicitly declared gameplay-neutral parent-socket and child-anchor interfaces. Classification such as humanoid, citizen, building, prop, creature, weapon, or tool SHALL NOT by itself create an attachment relationship.

#### Scenario: Parent and child capabilities match
- **WHEN** one model exposes a parent socket capability compatible with another model's child anchor capability
- **THEN** the pair is eligible for concrete physical compatibility evaluation using their authored socket/anchor frames

#### Scenario: Model exposes no attachment interfaces
- **WHEN** a static building, prop, environment piece, creature, or other reusable model exposes neither a relevant parent socket nor child anchor
- **THEN** that model does not enter attachment-pair compatibility proof and can publish without fabricated attachment evidence

#### Scenario: Classification suggests a relationship but interfaces do not
- **WHEN** a model is classified as humanoid and another as handheld but their current interfaces do not form a compatible capability pair
- **THEN** compatibility does not infer a relationship from classification, naming, game role, or collection membership

#### Scenario: Model exposes both socket and anchor interfaces
- **WHEN** a reusable modular model can host one child and attach as a child to another model
- **THEN** each declared interface is evaluated independently and the model is not forced into an exclusive avatar/equipment role

### Requirement: Legacy avatar and equipment interfaces remain compatible
Existing published avatar equipment-slot sockets and equipment `Mount` anchors SHALL remain valid physical interfaces under the generalized compatibility model without renaming published identities or requiring pair-specific correction.

#### Scenario: Legacy avatar and equipment are evaluated
- **WHEN** an existing avatar exposes a compatible `Equip.*` socket and existing equipment exposes its current `Mount` anchor
- **THEN** compatibility continues to evaluate that concrete pair using the same authored socket-to-Mount physical contract

#### Scenario: Generalization is adopted
- **WHEN** the Store adds generic model interfaces
- **THEN** existing avatar/equipment compatibility evidence remains governed by current concrete pair correctness rather than being replaced by classification-only or signature-only assumptions

### Requirement: Applicable pair evidence scales by current input identity
Each applicable attachment pair SHALL retain concrete repository-tracked compatibility evidence bound to current model/interface/provider inputs. Verification MAY reuse unchanged current pair evidence and SHALL NOT recompute or rewrite unrelated pair evidence solely because other catalog models were added.

#### Scenario: Unrelated static models are added
- **WHEN** new buildings, props, citizens, or creatures that do not change one attachment pair's authoritative inputs are published
- **THEN** that pair's current compatibility evidence remains valid and does not become stale merely because total catalog size increased

#### Scenario: Pair interface or geometry changes
- **WHEN** either side's applicable source, interface frame, pose authority, provider identity, or compatibility convention changes
- **THEN** that pair's evidence becomes stale until concrete compatibility is reevaluated under current inputs

#### Scenario: Health summarizes many passing pairs
- **WHEN** one model has many current passing compatibility records
- **THEN** generated health/catalog state may report a compact compatibility summary while each detailed pair evidence record remains separately addressable and derived
