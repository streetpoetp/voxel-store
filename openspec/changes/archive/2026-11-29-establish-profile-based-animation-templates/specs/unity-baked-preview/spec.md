# Spec Delta

## ADDED Requirements

### Requirement: Variant review compares a complete animation family
The preview SHALL offer a side-by-side comparison of the default and V1/V2/V3 on the same model with consistent viewing conditions and synchronized start, using independent pinned provider tracks. Review SHALL support real-time playback and ordered normalized phase comparison without requiring identical clip durations.

#### Scenario: Reviewer selects a family
- **WHEN** an explicit candidate or published model and a declared family are selected
- **THEN** the comparison shows the exact four takes with readable labels, comparable camera and scale, and independent authored durations and loop policies

#### Scenario: Reviewer examines motion timing
- **WHEN** the reviewer starts playback or requests a normalized phase checkpoint
- **THEN** the provider tracks display the requested clips in real time or at corresponding normalized phases respectively without time-stretching the real-time comparison

#### Scenario: Equipment is reviewed in context
- **WHEN** an equipment family uses release or return motion
- **THEN** comparison includes appropriate composed evidence against independently moving compatible body references as well as standalone views where applicable

### Requirement: Comparative evidence supports artistic approval
Template and asset review SHALL inspect current provider-attested ordered multi-view evidence covering meaningful action phases, loop closure or terminal holds, and attachment release/return where applicable. Approval SHALL explicitly assess both individual take quality and pairwise choreographic distinction.

#### Scenario: Candidate templates are not yet approved
- **WHEN** a representative model is explicitly selected for template development and current upstream/source/generated inputs are valid
- **THEN** the candidate review can compare provisional takes without relaxing source validity or conferring template approval or publication

#### Scenario: Four similar takes have valid captures
- **WHEN** attested images are available but reviewed sequences are visually repetitive or physically inappropriate
- **THEN** the review fails and the affected template or model is corrected before acceptance

#### Scenario: Preview lifecycle ends
- **WHEN** the comparison is closed or Play Mode ends
- **THEN** comparison-owned preview state is disposed via existing provider capabilities, leaving the ordinary published-only grid and shared Inspector unchanged
