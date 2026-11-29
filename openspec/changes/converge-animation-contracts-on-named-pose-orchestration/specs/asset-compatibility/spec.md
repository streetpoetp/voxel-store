# Spec Delta

## MODIFIED Requirements

### Requirement: Socket and animation contracts remain gameplay-neutral
Attachment capabilities and model-local named poses SHALL describe reusable physical/presentation behavior only and SHALL NOT encode damage, attack result, inventory occupancy, AI, balance, progression, consuming-game combat class, or pair-specific reaction rules.

#### Scenario: Game gives a weapon gameplay meaning
- **WHEN** a consumer interprets an equipment asset as a primary weapon, secondary weapon, tool, or cosmetic
- **THEN** that meaning does not alter its store attachment capability, Mount frame, available pose names, or model-local playback contract

#### Scenario: Consumer chooses active left or right equipment
- **WHEN** a game chooses one left/right equipment instance as active and wants a body reaction to accompany that equipment action
- **THEN** the consumer supplies an explicit cross-track pose plan to the provider orchestration surface instead of relying on attachment side, weapon state, matching pose names, or actor inference

## ADDED Requirements

### Requirement: Model-local animation selection uses explicit pose names
Animation selection SHALL address one model instance through exact pose names or an explicit ordered list of pose-name candidates. Selection for one model MUST NOT imply a pose request, variant, candidate list, or playback state for the root or another attachment.

#### Scenario: Body and equipment select unrelated pose names
- **WHEN** the consumer requests body candidates `Commit.Left.V2`, `Commit.Left` and weapon candidates `Chop.V1`, `Chop`
- **THEN** each model independently resolves only its own supplied names and owns its own playback state

#### Scenario: Consumer supplies no fallback
- **WHEN** a model-local request supplies one exact pose name
- **THEN** compatibility resolves only that exact name and does not synthesize side, variant, family, or base candidates

#### Scenario: Consumer supplies explicit fallback
- **WHEN** a model-local request supplies `Commit.Left.V2`, `Commit.Left`, and `Commit` in that order
- **THEN** compatibility evaluates exactly that ordered list without interpreting the segments of those names

### Requirement: Explicit pose candidate resolution remains model-local
Each planned target SHALL resolve only the ordered pose-name candidates supplied for that model instance. Shared text, variant suffixes, or similarly named poses across models MUST NOT imply shared choreography, timing, phase, fallback, or playback.

#### Scenario: Root and attachment use different candidate lists
- **WHEN** the root receives `Commit.Right.V1`, `Commit.Right` and an attachment receives `Fire`
- **THEN** each target resolves its own list independently even if the resulting clip durations and loop policies differ

#### Scenario: Two attachments expose different pose inventories
- **WHEN** two attachments receive different explicit candidate lists and only one contains an available first-choice pose
- **THEN** each attachment resolves only within its own animation catalog and ordered list

### Requirement: Provider pose orchestration coordinates independent model tracks
Cross-model coordination SHALL use a generic provider pose-orchestration surface above the independent model tracks. The consumer SHALL supply target tracks and pose selections, while the shared actor remains semantic-blind and exposes no event-specific Attack, Death, Drop, weapon-drives-body, or equivalent commands.

#### Scenario: Consumer presents one equipment action with body reaction
- **WHEN** a consumer supplies a plan with body pose `Commit.Left`, active equipment pose `Chop.V1`, and no command for another attachment
- **THEN** orchestration applies the two requested model-local selections and leaves the omitted attachment playback unchanged

#### Scenario: Equipment action needs no body reaction
- **WHEN** a consumer supplies a plan containing only an attachment pose such as `Cast.V2`
- **THEN** orchestration changes only that attachment and preserves root playback

#### Scenario: Actor surface remains event-agnostic
- **WHEN** the shared actor animation surface is inspected
- **THEN** it exposes no required Die, PlayDeath, Attack, synchronization-group, weapon-drives-body, or equivalent event-specific operation

### Requirement: Pose orchestration resolves required selections before mutation
A pose plan SHALL distinguish required and optional selections. All required selections MUST resolve before any planned track is changed; a missing optional selection SHALL preserve that target, and an omitted target SHALL remain untouched.

#### Scenario: Required equipment pose is missing
- **WHEN** a plan requires `Chop.V2` for one attachment but that pose cannot be resolved
- **THEN** orchestration fails the plan without changing any track named by that plan

#### Scenario: Optional body reaction is missing
- **WHEN** a plan optionally requests `Commit.Left` for the root and requires `Chop` for the active attachment but the root lacks `Commit.Left`
- **THEN** orchestration preserves root playback and applies the required attachment pose

#### Scenario: Unrelated attachment is omitted
- **WHEN** a pose plan targets the root and one attachment but not a second attachment
- **THEN** the second attachment keeps its existing clip, phase, speed, loop state, and playing state

## REMOVED Requirements

### Requirement: Consumer animation requests may select a model-local variant
**Reason**: Model-local selection is no longer expressed as semantic motion plus side/variant qualifiers.

**Migration**: Supply exact pose names or an explicit ordered pose-name candidate list for the target model.

### Requirement: Variant-aware clip resolution uses deterministic ordered fallback
**Reason**: The global `M.S.V -> M.V -> M.S -> M` grammar makes side and variant privileged runtime semantics and prevents pose names from being opaque model-local addresses.

**Migration**: Callers or orchestration policy supply the exact ordered pose-name candidates they want, for example `Commit.Left.V2`, `Commit.Left`, `Commit`.

### Requirement: Variant fallback remains model-local across composed actors
**Reason**: Model-local independence remains required, but fallback is no longer synthesized from a shared semantic motion grammar.

**Migration**: Preserve per-model resolution by supplying an explicit candidate list for each root or attachment target in the pose plan.

### Requirement: Consumer coordination uses ordinary per-model animation commands
**Reason**: Requiring every consumer to reproduce cross-track coordination prevents a reusable presentation-level orchestration contract.

**Migration**: Consumers supply explicit pose plans to the provider orchestrator; Actor still owns only independent model tracks and spatial composition.
