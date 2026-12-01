# Spec Delta

## ADDED Requirements

### Requirement: Reusable pose review authority is independent from unrelated provider runtime revisions
The authoring pipeline SHALL bind reusable pose approvals to an explicit pose-authority revision, semantic workflow authority, and adaptation contract rather than requiring every approved pose to match the full current Hero Studio runtime revision.

#### Scenario: Runtime provider advances without pose-authority change
- **WHEN** the pinned Hero Studio runtime revision advances but the lock retains the same reviewed pose-authority revision, semantic workflow authority, and adaptation contract
- **THEN** existing reusable pose approvals remain eligible for production resolution when their pose-set content and reviewed evidence are otherwise current

#### Scenario: Pose-authority revision changes
- **WHEN** the lock advances its explicit pose-authority revision
- **THEN** approvals recorded against the previous pose-authority revision become stale and production pose composition remains blocked until current review evidence exists

#### Scenario: Legacy lock omits pose-authority revision
- **WHEN** an existing provider lock has no explicit pose-authority revision
- **THEN** the pipeline treats its Hero Studio runtime revision as the pose-authority revision so prior lock semantics remain backward-compatible

### Requirement: Provider workflow authority ignores package-path-only relocation
The provider workflow fingerprint SHALL normalize supported historical and current Hero.Voxel package path spellings to one canonical semantic form before hashing, while preserving all non-path workflow content as authority.

#### Scenario: Hero.Voxel package root is flattened without workflow semantic changes
- **WHEN** workflow text changes only from the historical nested Hero.Voxel package path to the current flattened package path
- **THEN** both forms produce the same semantic workflow fingerprint and existing reviewed reference/pose evidence does not become stale solely because of that relocation

#### Scenario: Workflow semantics change
- **WHEN** normalized workflow content changes beyond supported package-path relocation
- **THEN** the workflow fingerprint changes and evidence governed by that workflow authority becomes stale normally
