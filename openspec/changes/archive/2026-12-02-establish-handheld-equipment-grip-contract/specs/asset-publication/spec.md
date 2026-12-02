# Spec Delta

## ADDED Requirements

### Requirement: Hand-held equipment publishes explicit grip targets
Equipment whose attachment capability is `Hand` SHALL publish an exact `Grip.Primary` presentation-target socket in compiled content in addition to its existing `Mount` attachment anchor. `Grip.Secondary` SHALL remain optional and explicit.

#### Scenario: Hand equipment publishes primary grip
- **WHEN** equipment declares attachment capability `Hand`
- **THEN** its compiled content contains both exact frames `Mount` and `Grip.Primary`
- **AND** `Mount` remains the sole attachment anchor for the existing equipment contract
- **AND** `Grip.Primary` is available only as a presentation reference target

#### Scenario: Hand equipment omits primary grip
- **WHEN** equipment declares attachment capability `Hand` but compiled content lacks exact socket `Grip.Primary`
- **THEN** publication fails before the asset can qualify as current
- **AND** publication does not substitute `Mount` or another socket as the missing grip target

#### Scenario: Primary grip equals mount frame
- **WHEN** accepted authoring evidence shows that the physical attachment frame is also the correct primary holding point
- **THEN** `Grip.Primary` MAY use the same authored transform as `Mount`
- **AND** the two frame names retain their distinct attachment and presentation semantics

#### Scenario: Equipment has a genuine second-hand hold
- **WHEN** an equipment model intentionally exposes a second authored hand-contact point
- **THEN** it MAY publish exact socket `Grip.Secondary` as an additional presentation target
- **AND** `Grip.Secondary` does not become an attachment capability or child anchor

#### Scenario: Classification appears two-handed
- **WHEN** form, model name, traits, collection, or gameplay expectation suggests a two-handed object but no second grip is explicitly authored
- **THEN** publication does not synthesize or infer `Grip.Secondary`
