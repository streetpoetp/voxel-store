# Spec Delta

## MODIFIED Requirements

### Requirement: Store state is derived by scanning current authoritative inputs
The maintenance workflow SHALL recursively scan authoritative Assets, Styles, Collections, Store policy/history, model-local Source/Reference files, deterministic Generated artifacts, and verification evidence to derive current health, compatibility, publication, and selected-collection coverage. Generated Catalog outputs SHALL remain non-authoritative.

#### Scenario: Store scan runs with stale generated outputs
- **WHEN** generated catalog or health files are missing or stale but authoritative repository inputs are valid
- **THEN** the scan derives current state from authoritative inputs and can regenerate the derived outputs

#### Scenario: General models are grouped by morphology
- **WHEN** reusable models live beneath canonical morphology groups under `Assets/Models/**`
- **THEN** maintenance discovers each model recursively exactly once and evaluates it by manifest identity rather than by a flat-directory assumption

#### Scenario: Deterministic model output is missing
- **WHEN** a spec-driven asset has valid authored Source but required model-local `Generated/` output is missing or stale
- **THEN** maintenance reports generation repair for that same asset before later proof/publication work

### Requirement: Store domain roots reflect current authority
The active repository layout SHALL separate reusable Assets, Styles, Collections, Store policy/history, and derived Catalog outputs. Each spec-driven asset SHALL also separate authored Source, deterministic Generated output, Reference authority, and Proof evidence. Product discovery SHALL remain restricted to Assets, while morphology grouping remains organizational rather than identity or collection ownership.

#### Scenario: Model-owned compatibility metadata changes
- **WHEN** an avatar socket contract or equipment attachment metadata changes
- **THEN** compatibility and health derive the physical result from current model-owned inputs independently of collection policy

#### Scenario: Animation profile policy changes
- **WHEN** an applicable motion family, profile form scope, or coverage rule changes
- **THEN** Tool derives new validation and proof requirements from current policy and each asset's selected profile without treating derived catalog, copied model curves, or Unity as policy authority

#### Scenario: General model changes morphology
- **WHEN** a `model.*` asset intentionally changes authoritative morphology
- **THEN** maintenance requires its repository grouping to converge to the corresponding canonical morphology group while preserving identity when ModelName and kind are unchanged

#### Scenario: Generated artifacts are rebuilt
- **WHEN** maintenance regenerates a spec-driven asset from unchanged authoritative inputs
- **THEN** only its deterministic `Generated/` outputs and downstream stale evidence are refreshed
- **AND** authored `Source/` is not rewritten merely to preserve the former sibling layout
