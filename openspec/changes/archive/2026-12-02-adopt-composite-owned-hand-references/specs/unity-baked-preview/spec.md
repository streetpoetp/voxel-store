# Spec Delta

## ADDED Requirements

### Requirement: Preview consumes provider-owned root-part references directly
Store-specific composed preview SHALL use the pinned Hero Studio Composite owned-part-reference capability directly and SHALL keep voxel-store limited to selected content identities and authored frame names.

#### Scenario: Preview composes a referenced root-owned hand
- **WHEN** a proof attaches compatible child content to a root socket whose derived plan includes an owned-part reference
- **THEN** the preview establishes the provider attachment and root-part reference from the exact planned frames
- **AND** voxel-store does not create a second hand model, reference graph, transform follower, or gameplay-semantic runtime layer

#### Scenario: Provider revision lacks the capability
- **WHEN** the pinned Hero Studio revision cannot establish the required owned-part reference
- **THEN** preview/proof fails clearly rather than locally emulating the missing provider behavior

### Requirement: Preview proof covers owned-part follow and release-return composition
Canonical composed proof SHALL demonstrate that a root-owned referenced part follows the final provider-composed attachment target, including attachment reference-influence release and return when applicable.

#### Scenario: Attached content remains reference-relative
- **WHEN** the selected child pose keeps reference influence at `1`
- **THEN** attested preview shows the referenced root-owned part following the child's exact target socket while retaining the root model's own animation ownership

#### Scenario: Attached content releases from the body socket reference
- **WHEN** a selected child pose lowers its authored reference influence and its final visual basis departs from the root attachment socket
- **THEN** attested preview shows the referenced root-owned part following the child's final target socket rather than remaining fixed to the authored Body hierarchy

#### Scenario: Attached content returns to the live reference
- **WHEN** the child pose returns its authored reference influence toward `1`
- **THEN** the referenced root-owned part returns continuously with the child without detach/reattach or pair-specific correction

### Requirement: Preview proof restores authored hierarchy when referenced content is removed
Canonical proof SHALL demonstrate that removing referenced socket content ends the external reference and restores the root-owned part to its authored hierarchy.

#### Scenario: Referenced child is detached
- **WHEN** a composed proof detaches the child currently targeted by an owned-part reference
- **THEN** the referenced part resumes authored root-model hierarchy evaluation
- **AND** root model identity, root animation track, and unrelated attachments remain current

### Requirement: Preview validation rejects unresolved owned-part reference frames
Preview preparation SHALL consume only Tool-resolved owned-part references whose root part, part anchor, attachment target, and exact target socket are valid current inputs.

#### Scenario: Derived plan contains an invalid reference
- **WHEN** a preview/capture plan would reference a missing root part, part anchor, attachment target, or target socket
- **THEN** preparation or provider composition fails with the affected model/frame identity before provider-attested proof is accepted
