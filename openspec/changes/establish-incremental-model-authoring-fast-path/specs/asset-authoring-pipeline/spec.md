# Spec Delta

## ADDED Requirements

### Requirement: Generate refreshes reproducible model output independently from proof rendering
The Generate stage SHALL be able to refresh current reproducible generated geometry and animation output without also rendering downstream proof images. Repeated source iteration MAY run Generate multiple times before Runtime Presentation Proof, while later proof, seal, compatibility, and publication gates remain unchanged.

#### Scenario: Author edits model source during construction iteration
- **WHEN** current authoritative source changes and the author requests Generate
- **THEN** current generated geometry and animation output are refreshed without requiring standalone or part proof images to be rendered in the same operation

#### Scenario: Generated output is ready for review
- **WHEN** current source and generated output pass their applicable deterministic gates and the pipeline reaches Runtime Presentation Proof
- **THEN** the workflow renders or captures the proof required by the owning proof contract before seal or publication can advance

### Requirement: Proof remains bound to current generated and authority inputs
Separating Generate from proof rendering SHALL NOT allow stale proof to remain acceptable after an input that affects proof changes. Required proof SHALL be regenerated or recaptured and reaccepted whenever its owning current-input contract is invalidated.

#### Scenario: Source changes after accepted proof
- **WHEN** authoritative source changes after proof was previously accepted
- **THEN** Generate may refresh output immediately, but the affected proof remains stale until current proof is rendered or captured and accepted again

#### Scenario: Only generated refresh repeats with identical authority
- **WHEN** authoritative inputs are unchanged and Generate reproduces byte-equivalent current output
- **THEN** the pipeline does not invent a new artistic-review requirement unless an existing proof contract declares the previous evidence stale

### Requirement: One authoring operation reuses equivalent evaluation work
Within one logical asset-scoped Tool operation, equivalent provider, policy, pose-authority, approval, and compiled-model evaluation SHALL produce one consistent result for all gates that consume the same inputs. Reuse SHALL be request-local and SHALL NOT become persistent authority across changed repository inputs.

#### Scenario: Several gates need the same compiled model
- **WHEN** one focused operation evaluates generation, budget, pose, or compatibility rules against unchanged inputs for the same asset
- **THEN** those gates observe one equivalent compiled result rather than independently deriving inconsistent results

#### Scenario: Repository input changes between commands
- **WHEN** authoritative model, policy, approval, or provider input changes before a later Tool invocation
- **THEN** the later invocation derives a new evaluation from current inputs instead of trusting request-local results from the previous command
