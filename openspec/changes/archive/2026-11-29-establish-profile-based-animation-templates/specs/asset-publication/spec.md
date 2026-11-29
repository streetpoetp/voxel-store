# Spec Delta

## ADDED Requirements

### Requirement: Reusable animation templates are approved visual authority
The store SHALL own a versioned template library resolved by profile, physical form and exact family/take. Templates SHALL contain authored motion rather than only descriptive briefs. Production application SHALL require current visual approval of the applicable template revision.

#### Scenario: Profile template is reviewed
- **WHEN** a representative candidate plays all four takes of a family using the pinned provider
- **THEN** acceptance records the reviewed template revision, applicable form scope, representative model and current visual evidence

#### Scenario: Template revision is changed
- **WHEN** authored motion, its applicability or its effective adaptation contract changes
- **THEN** previous approval does not authorize the changed motion and affected assets report stale template provenance

#### Scenario: Profile has multiple physical forms
- **WHEN** a shared template cannot express credible motion for every declared form
- **THEN** approval is scoped to demonstrated forms and missing forms require appropriate template coverage before production application

### Requirement: Animation variants differ in choreography
Each declared family SHALL retain the default plus V1/V2/V3 with separately authored, visibly recognizable motion sequences. Duration, amplitude, mirrored direction, or rotation-angle changes alone SHALL NOT establish distinct choreography. Numerical validation remains necessary but insufficient for acceptance.

#### Scenario: Axe attacks use different action paths
- **WHEN** the four Axe03 Attack takes are compared
- **THEN** a chop, sweep, rising strike and throw-return are distinguishable by action path and phase sequence, including their intended reference influence

#### Scenario: Grounded avatar collapses
- **WHEN** a grounded Death take is played
- **THEN** motion has readable loss of balance, impact and rest appropriate to the model, with a stable terminal pose aligned to its authoring reference plane

#### Scenario: Formula variants are only numerically different
- **WHEN** takes share substantially the same choreography and differ only by scalar parameters, sign or timing
- **THEN** visual acceptance fails even if compiled trajectories pass numerical distinctness

#### Scenario: Rigid model has limited articulation
- **WHEN** a motion is authored for a single-part avatar or equipment
- **THEN** its take uses supported rigid transforms and reference influence without pretending independent limbs or weapon parts exist

### Requirement: Template application evidence remains current
Publication SHALL require traceable current template selection, effective composed animation, geometry-source/adaptation inputs, any explicit local override and reviewed per-asset visual evidence. Template approval alone SHALL NOT replace per-asset proof, compatibility or sealing.

#### Scenario: Model uses a reviewed local override
- **WHEN** an explicit override adapts or replaces a template take
- **THEN** publication requires its identity and content in provenance and current model-specific visual acceptance under the same family rules

#### Scenario: Source or template provenance is stale
- **WHEN** applicable template revision, geometry source, adaptation input, override or effective composed animation differs from the accepted evidence
- **THEN** Tool identifies the affected asset and invalidates the applicable downstream evidence until canonical repair succeeds

#### Scenario: Numerical or capture checks pass but artistic review fails
- **WHEN** a take clips, slides implausibly, loses readability, snaps to the socket, floats at grounded rest or resembles another take
- **THEN** the asset is not accepted or sealed until corrected and reviewed again
