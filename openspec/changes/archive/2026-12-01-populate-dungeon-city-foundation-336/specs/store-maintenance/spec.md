# Spec Delta

## ADDED Requirements

### Requirement: Target collection planning is non-activating
Maintenance SHALL be able to evaluate and plan against an explicitly named Collection without changing the currently selected Collection. Target evaluation SHALL use the same authoritative selector and health semantics as selected-collection coverage.

#### Scenario: Population targets an inactive collection
- **WHEN** `combat-foundation.v1` remains selected and maintenance explicitly targets `dungeon-city-foundation.v1`
- **THEN** maintenance reports the target Collection's matched counts, deficits, and next bounded eligible asset job without changing active policy

#### Scenario: Target collection is invalid
- **WHEN** an explicitly targeted Collection cannot be resolved or its requirements are invalid
- **THEN** target planning fails closed and leaves the selected Collection unchanged

#### Scenario: Target collection has many deficits
- **WHEN** an inactive target Collection has hundreds of missing models
- **THEN** planning still returns at most one asset-scoped creative job for the current invocation

### Requirement: Collection cutover validates target health atomically
Changing the selected Collection for a population campaign SHALL require the target Collection to have no required coverage deficit and all matching published assets to satisfy current publication requirements. Failed validation SHALL leave selection unchanged.

#### Scenario: Target foundation is complete
- **WHEN** `dungeon-city-foundation.v1` resolves exactly its required healthy published coverage with no required deficit
- **THEN** the selection update may commit as one authority change and subsequent full-store verification evaluates that Collection as active

#### Scenario: Target foundation is incomplete
- **WHEN** any required target Collection minimum remains unsatisfied or a required matching asset is not publishable
- **THEN** cutover is rejected and the previously selected Collection remains authoritative

### Requirement: Asset-scoped health evaluation is bounded
Maintenance SHALL expose focused health evaluation for one named asset and compatibility relationships directly affected by that asset. Focused evaluation SHALL use canonical validation rules but SHALL NOT claim whole-store health or replace full verification.

#### Scenario: One model is checked during authoring
- **WHEN** maintenance requests focused status for one model
- **THEN** the result reports that model's current gates and directly affected compatibility state without requiring unrelated healthy assets to be re-evaluated for the focused result

#### Scenario: Focused result passes
- **WHEN** one asset passes focused evaluation
- **THEN** the result states only that asset-scoped status and does not imply that Collection coverage or the whole store is healthy

#### Scenario: Wave or final verification runs
- **WHEN** a population wave is accepted or final Collection cutover is attempted
- **THEN** maintenance runs canonical full-store verification before treating the wave or cutover as healthy

### Requirement: Population campaigns preserve one-asset creative ownership
A large Collection population campaign SHALL keep its exact creative roster outside generated health state and SHALL execute each creative model as one canonical asset-scoped job. Generated deficits SHALL remain derived coverage information rather than a second creative backlog authority.

#### Scenario: Campaign roster names a next model
- **WHEN** the approved campaign roster selects one model that satisfies an outstanding target requirement
- **THEN** maintenance executes that model through the shared pipeline as one asset-scoped job and re-derives target coverage afterward

#### Scenario: Generated deficit changes after publication
- **WHEN** a newly published model satisfies one target Collection minimum
- **THEN** generated coverage recomputes the remaining deficit without rewriting or inventing creative model identities in the campaign roster
