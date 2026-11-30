# Spec Delta

## MODIFIED Requirements

### Requirement: Reusable models publish named pose authority
A reusable model that declares `poseProfile` SHALL publish current pose authority as explicit pose-family membership plus unique descriptive take names. A reusable model that intentionally omits `poseProfile` SHALL remain static and SHALL NOT fabricate animation or pose evidence solely to publish.

#### Scenario: Pose profile coverage is complete
- **WHEN** a model publishes every required pose family and explicitly associated named take declared by its selected pose profile with valid loop policy and distinct choreography
- **THEN** publication accepts the pose-profile coverage without deriving family membership from the take name

#### Scenario: Required pose is missing
- **WHEN** a model declares a pose profile but a required family, named take, or profile applicability is missing or invalid
- **THEN** publication fails with the specific missing or invalid pose authority

#### Scenario: Equipment and body use unrelated pose families
- **WHEN** a body publishes family `Commit` take `Commit.Left` and attached equipment publishes family `Sweep` take `Sweep.Horizontal`
- **THEN** publication treats those as independent model-local pose addresses and does not require matching names or cross-model semantics

#### Scenario: Gameplay meaning resembles a pose name
- **WHEN** a consumer maps a gameplay action such as Attack to one or more Store-authored named poses
- **THEN** that gameplay mapping remains consumer-owned and does not change Store pose identity or family membership

#### Scenario: Static model omits pose profile
- **WHEN** a reusable building, prop, environment piece, or other intentionally static model declares no pose profile and its generated geometry is otherwise current
- **THEN** publication does not require animation generation, pose-family coverage, pose takes, pose comparison, or pose-review evidence for that model

### Requirement: Generated catalog projects attachment and pose coverage
Generated catalog/health output SHALL project gameplay-neutral classification, physical interfaces, static/pose-authored state, resolved pose profile when present, and explicit pose-family-to-named-take coverage. Static models SHALL not fabricate pose fields, and catalog projection SHALL not infer family membership by parsing take names.

#### Scenario: Equipment is cataloged with pose coverage
- **WHEN** a conforming equipment asset publishes
- **THEN** generated catalog state reports its attachment capability, anchor, explicit pose families, and named takes without becoming their authority

#### Scenario: Avatar is cataloged with pose coverage
- **WHEN** a conforming avatar publishes
- **THEN** generated catalog state reports equipment slot capability separately from explicit pose-family and take coverage

#### Scenario: Dotted pose family is projected
- **WHEN** a model publishes family `Sweep` with takes `Sweep.Horizontal` and `Sweep.Reverse`
- **THEN** generated catalog state reports both exact take names under explicit family `Sweep` without parsing dotted name segments

#### Scenario: Static general model is cataloged
- **WHEN** a published general model has classification but no pose profile or physical interfaces
- **THEN** generated catalog/health state reports its classification and static state without empty fabricated pose, slot, anchor, or mounted-context authority

### Requirement: Animation variants inherit pose-family loop policy
Every authored named take SHALL follow the loop policy of its explicitly declared pose family. Loop behavior SHALL come from profile policy rather than from hard-coded interpretation of the take name.

#### Scenario: Looping pose-family variant is valid
- **WHEN** family `Idle` has loop policy true and take `Idle.Breathing` is authored as looping
- **THEN** publication accepts that loop policy because the take explicitly belongs to `Idle`

#### Scenario: Non-looping pose-family variant has wrong loop policy
- **WHEN** a family has loop policy false and one explicitly associated named take is authored as looping
- **THEN** source validation fails

## ADDED Requirements

### Requirement: Named pose takes declare explicit family membership
Every authored pose take SHALL have one unique descriptive name and one explicit owning pose family. Take names SHALL be treated as opaque model-local runtime identities; family membership MUST NOT be derived from suffixes, dotted segments, ordinal numbering, or gameplay wording.

#### Scenario: Descriptive take belongs to explicit family
- **WHEN** take `Thrust.Forward` explicitly declares family `Thrust`
- **THEN** publication records that family relationship exactly and exposes `Thrust.Forward` as the baked pose name

#### Scenario: Dotted take name does not imply hierarchy
- **WHEN** take `Fall.Backward.Heavy` explicitly declares family `Fall`
- **THEN** publication preserves the complete take name and does not infer extra family, side, variant, or gameplay fields from its dotted segments

#### Scenario: Duplicate take name is declared
- **WHEN** two takes in one model attempt to publish the same exact runtime pose name
- **THEN** publication fails even if the takes declare different families

### Requirement: Named pose take identity is local to one model
A named pose take SHALL identify motion only within its owning model. Equal names on different models SHALL NOT imply shared choreography, synchronized phase, gameplay meaning, or automatic cross-model orchestration.

#### Scenario: Body and equipment share a take name
- **WHEN** a body and attached equipment both publish a take named `Recoil.Short`
- **THEN** publication treats them as independent motions owned by their respective models

#### Scenario: Models publish different take sets for one family
- **WHEN** two models both expose family `Idle` but publish different descriptive take names
- **THEN** both may publish when each satisfies its own selected pose-profile requirements

### Requirement: General model root authority is canonical
Every newly populated general model SHALL publish a stable assembly origin and root pivot derived from its authored occupied geometry and declared root part so placement does not depend on consumer corrective offsets.

#### Scenario: Standalone grounded model publishes
- **WHEN** a standalone general model uses one canonical root part and has occupied geometry
- **THEN** its root pivot is horizontally centered on occupied bounds and grounded at the minimum authored vertical extent according to the canonical voxel-axis mapping

#### Scenario: Consumer corrective root offset would be required
- **WHEN** a model can only stand or align correctly after a consumer-specific root translation
- **THEN** publication fails until the authoritative model root/pivot is corrected

#### Scenario: Legitimate multipart model is authored
- **WHEN** a reusable model requires multiple authored parts for generic composition or motion
- **THEN** publication still requires one explicit assembly origin/root authority and does not require collapsing valid multipart structure into one rigid part

## REMOVED Requirements

### Requirement: Named pose families may publish model-local animation variants
**Reason**: Ordinal `<PoseFamily>.V<n>` identities hide the actual authored motion and couple family grouping to string parsing.
**Migration**: Replace each ordinal take with a unique descriptive pose name and store its owning family explicitly before regenerating baked animation and evidence.

### Requirement: Pose family names are opaque except for canonical variant suffixes
**Reason**: The new contract no longer interprets a terminal variant suffix; both family and take names are opaque addresses and their relationship is explicit data.
**Migration**: Preserve meaningful family names, migrate existing ordinal takes to descriptive names, and remove all family inference based on terminal `.V<n>`.

### Requirement: Animation variant identity is local to one model
**Reason**: The local-identity rule remains required but now applies to descriptive named takes rather than ordinal variants.
**Migration**: Use the added `Named pose take identity is local to one model` requirement and migrate existing variant references to the corresponding descriptive take names.
