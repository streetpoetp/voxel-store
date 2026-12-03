# Spec Delta

## ADDED Requirements

### Requirement: Candidate planning remains asset-scoped
When maintenance or authoring requests a preview plan for explicit candidate assets, the Tool SHALL evaluate those candidates and only the directly required compatibility peers needed to validate the requested preview. It SHALL NOT require unrelated healthy assets to be re-evaluated merely to produce the candidate plan.

#### Scenario: One standalone candidate is planned
- **WHEN** a candidate model has no physical interface that requires a peer for preview
- **THEN** candidate planning validates that model's applicable upstream gates and produces its preview input without evaluating unrelated published models

#### Scenario: Candidate requires a compatible peer
- **WHEN** a named candidate needs a compatible parent, child, holder, or attachment peer to prove its requested presentation
- **THEN** candidate planning evaluates only the candidate plus the directly required peer set rather than the complete store

### Requirement: Focused authoring never substitutes for full-store acceptance
Asset-scoped status and candidate planning SHALL remain focused authoring operations. Passing focused evaluation SHALL NOT assert whole-store health, selected-Collection completeness, or final wave acceptance; those claims SHALL continue to require canonical full-store verification.

#### Scenario: Candidate passes focused authoring checks
- **WHEN** one candidate passes its focused status and preview-plan validation
- **THEN** the result may advance that asset's authoring workflow but does not report the store or population wave as globally healthy

#### Scenario: Population wave reaches acceptance
- **WHEN** a population wave is ready to be accepted or a Collection cutover is attempted
- **THEN** the workflow runs canonical full-store verification before making a whole-store or wave-level health claim
