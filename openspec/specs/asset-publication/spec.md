# asset-publication Specification

## Purpose

Defines how reusable voxel avatars and equipment become source-authoritative, verifiable, and publishable assets without turning generated outputs or runtime artifacts into authoring authority.

## Requirements

### Requirement: Rigid-body avatars publish from exactly one Body part
An avatar using the rigid-body composition contract SHALL publish only when its authoritative Hero.Voxel source resolves to exactly one authored part named `Body` and required standalone evidence is current for that Body geometry.

#### Scenario: Single-Body avatar passes source structure
- **WHEN** an avatar declares the rigid-body composition contract and its authoritative source contains exactly one part named `Body`
- **THEN** the avatar may proceed to later publication gates

#### Scenario: Rigid-body avatar retains articulated parts
- **WHEN** an avatar under the rigid-body composition contract contains additional authored parts such as `Head`, `Arm`, `Hand`, or `Foot`
- **THEN** publication fails at the source/compatibility boundary until those parts are converged into `Body`

### Requirement: Asset records own stable placement-neutral semantic identity
Each authored asset SHALL have one repository-owned manifest that declares a unique stable asset id, immutable semantic `UnitRef`, canonical source/reference locations, and reusable purpose/physical classification plus interfaces when applicable. Active production assets SHALL use taxonomy-neutral model identity; published identity SHALL NOT depend on domain, role, morphology, profile selection, collection membership, Body placement ratios, or consumer-selected indices.

#### Scenario: New asset declares a valid identity
- **WHEN** a model is added with canonical `model.<ModelKey>` id and `voxel-store/model/<ModelKey>` UnitRef plus applicable reusable classification/profiles/interfaces
- **THEN** the Store accepts those values as stable authoring identity and projects reusable metadata without making it an identity namespace

#### Scenario: Ratio-composed equipment keeps placement-neutral identity
- **WHEN** an attachable model is composed at one or more normalized Body-bounds ratios
- **THEN** its stable id and `UnitRef` remain independent of the ratio or consumer-selected attachment index

#### Scenario: Published semantic identity changes
- **WHEN** a previously published asset changes its stable asset id or `UnitRef` without an explicit migration
- **THEN** validation fails instead of silently treating the changed value as the same published asset

#### Scenario: Published equipment changes physical form
- **WHEN** a published model changes reusable physical-form classification while preserving identity
- **THEN** the Store treats that as classification authority change requiring current downstream profile, compatibility, coverage, style, and evidence evaluation rather than deriving a new identity

#### Scenario: General model classification changes
- **WHEN** a published model changes domain, role, morphology, style profile, interface profile, or pose profile while preserving ModelName, id, and UnitRef
- **THEN** the Store treats that as presentation/classification authority change requiring current downstream evaluation rather than deriving a new identity

### Requirement: Published identity is independent of repository collection paths
The canonical asset kind and ModelName SHALL determine identity when an asset is first created or explicitly identity-migrated. After publication, moving the same asset through non-semantic repository organization while preserving kind and ModelName SHALL NOT change its published id or UnitRef. Renaming ModelName or changing kind is an identity migration, not an ordinary path move.

#### Scenario: Foundation-owned asset path moves to reusable Assets root
- **WHEN** a published asset moves from a collection-specific legacy path to the reusable `Assets/**` structure while preserving its asset kind and canonical ModelName
- **THEN** the move is treated as repository-structure migration and its published id and UnitRef remain unchanged

#### Scenario: Published asset moves without changing kind or ModelName
- **WHEN** a published asset is reorganized while its kind and canonical ModelName remain unchanged
- **THEN** the move is treated as repository-structure migration and its published id and UnitRef remain unchanged

#### Scenario: Published model directory is renamed
- **WHEN** a published asset's canonical ModelName changes through a directory/source-model rename
- **THEN** validation requires an explicit identity migration that updates the canonical id/UnitRef and reserves the previous published identity rather than silently deriving a new identity

### Requirement: Hero.Voxel source ownership remains canonical
Spec-driven assets SHALL keep editable VoxelSpec/palette authority under model-local `Source/` and machine-owned deterministic Hero.Voxel outputs under model-local `Generated/`. Generated outputs SHALL remain reproducible and SHALL NOT become manually edited authoring authority.

#### Scenario: Spec-driven asset is generated
- **WHEN** the store compiles a valid VoxelSpec asset
- **THEN** generated geometry is written beneath that asset's `Generated/` directory
- **AND** generated animation is written there when effective animation exists
- **AND** `Source/` remains free of machine-generated geometry or animation output

#### Scenario: Generated artifact differs from reproducible output
- **WHEN** a checked generated output does not match deterministic generation from its authoritative source inputs
- **THEN** the asset is unhealthy and cannot satisfy publication until the generated artifact is refreshed or the authoritative source is intentionally changed

#### Scenario: Generated directory is deleted
- **WHEN** model-local `Generated/` output is removed while authoritative Store inputs remain current
- **THEN** ordinary generation can reconstruct equivalent generated geometry and animation without changing identity or authoring authority

### Requirement: Publication status is evidence-derived
An asset SHALL be publishable only when its manifest, identity, reference-package coverage, authoritative source, deterministic generation, required standalone visual proof, applicable rigid-body composition proof, and declared budget checks all pass. Publication status SHALL be derived from current evidence rather than a manually editable approval flag.

#### Scenario: All publication gates pass
- **WHEN** every required publication gate for an asset passes against current authoritative inputs
- **THEN** generated health and catalog outputs report the asset as published

#### Scenario: A required gate fails after publication
- **WHEN** current validation finds that any required publication gate for a previously published asset no longer passes
- **THEN** regenerated health/catalog state no longer reports that asset as healthy published content and identifies the failing gate

### Requirement: Reference evidence follows the canonical construction contract
Agent-authored assets SHALL use visually construction-authoritative Hero.Voxel PNG sheets. Legacy reference-contract v2 packages MAY remain valid unchanged. New or intentionally redesigned assets entering the target-driven workflow SHALL use reference-contract v3 and SHALL have current target-fidelity and style acceptance before geometry authoring is accepted.

#### Scenario: Legacy v2 reference coverage remains complete
- **WHEN** an unchanged published asset still uses a valid v2 Composition/Part reference package with current style acceptance
- **THEN** its reference-package coverage gate may continue to pass without a Product Target until that asset is intentionally migrated or redesigned

#### Scenario: Reference coverage is complete
- **WHEN** a reference package satisfies all requirements of its declared contract version, including target/fidelity evidence for v3 and current style acceptance
- **THEN** the reference-package coverage gate passes and VoxelSpec geometry may qualify for later publication gates

#### Scenario: Target-driven v3 reference coverage is complete
- **WHEN** a v3 package declares a current Product Target, accepted 3:2 Composition Sheet, exactly one accepted Part Sheet for every `RequiredParts` id, current target-fidelity evidence, and current style authority
- **THEN** the reference-package coverage gate passes and VoxelSpec geometry may qualify for later publication gates

#### Scenario: Target-driven package omits Product Target or fidelity evidence
- **WHEN** a v3 package has Composition/Part Sheets but no current declared Product Target or target-fidelity evidence
- **THEN** the reference-package coverage gate fails before source authority is accepted

#### Scenario: Part coverage is incomplete or ambiguous
- **WHEN** any required part has no accepted Part Sheet, multiple accepted Part Sheets, a sheet claims a part outside `RequiredParts`, or the declared mapping is missing/ambiguous
- **THEN** the reference-package coverage gate fails and the asset cannot publish

#### Scenario: Schematic placeholder satisfies filenames but not construction authority
- **WHEN** a declared Product Target, Composition Sheet, or Part Sheet is not valid visual authority or the construction sheets materially fail the applicable Hero.Voxel/target-fidelity audit
- **THEN** visual reference acceptance fails even if the files exist and their hashes are sealed

#### Scenario: Reference package was accepted under stale style authority
- **WHEN** the active style family or any concrete style-reference input applicable to the accepted package changes after acceptance
- **THEN** the package fails until its Product Target and construction evidence are revalidated as required by its contract version

### Requirement: Equipment reference authority precedes equipment source authority
For agent-authored equipment design or creative repair, accepted visual authority SHALL exist before new or revised VoxelSpec/VOX geometry can qualify as authoritative source. New/redesigned target-driven equipment SHALL accept Product Target first, then Composition and Part Sheets with fidelity evidence, before density/source authoring. Existing model/proof output SHALL NOT become the normal upstream design authority.

#### Scenario: New equipment is authored
- **WHEN** maintenance creates a new equipment asset from visual intent and scoped style authority
- **THEN** the asset follows the applicable reference contract, using Product Target first for target-driven v3, before equipment geometry is authored or accepted for publication

#### Scenario: New target-driven equipment is authored
- **WHEN** maintenance creates new equipment from form intent and scoped style authority
- **THEN** it establishes and accepts the Product Target, then accepts Composition and Part Sheets against that target before density/source geometry is authored or accepted for publication

#### Scenario: Equipment visual design changes
- **WHEN** a published equipment asset receives an intentional visual redesign under the target-driven workflow
- **THEN** the revised Product Target and construction package are accepted first and source/proof are subsequently brought into agreement with that authority

#### Scenario: Existing model is used during explicit migration or recovery
- **WHEN** an explicit migration/recovery task uses existing VoxelSpec or proof output to reconstruct missing reference evidence
- **THEN** that output is treated as reconstruction evidence only and the reconstructed Product Target/reference package still requires independent visual acceptance under current authority

### Requirement: Equipment reference authority remains ratio-placement-neutral
Equipment Product Targets and construction sheets SHALL define visual identity, rigid-part ownership, proportions, material/color hierarchy, meaningful construction detail, and visual attachment intent only. They SHALL NOT own exact assembly origin, runtime Body-ratio offsets, consumer equipment indices, pair-specific corrective transforms, exact VPU, exact voxel dimensions, or source voxel budgets.

#### Scenario: Equipment shows an intended grip or attachment region
- **WHEN** a target/reference sheet visually indicates how an equipment item should appear relative to a character
- **THEN** the sheet may communicate that visual intent without defining exact runtime Body-ratio placement or consumer slot/index semantics

#### Scenario: Reference image attempts to freeze VPU or voxel bounds
- **WHEN** a Product Target, Composition Sheet, or Part Sheet declares exact implementation density such as VPU or fixed voxel W x H x D dimensions
- **THEN** reference acceptance fails and the density/bounds decision remains downstream of accepted visual authority

#### Scenario: Equipment is evaluated with a rigid-body avatar
- **WHEN** later compatibility verification composes equipment against canonical Body bounds using required ratio-placement evidence
- **THEN** that composition evidence remains downstream implementation proof and does not become Product Target or construction-reference authority

### Requirement: Generated catalog is a projection, not authority
The repository SHALL generate catalog and health outputs from authoritative manifests, sources, policies, and verification evidence. Generated catalog/health files SHALL be safely regenerable and SHALL NOT be accepted as the sole source for identity, compatibility, publication, or coverage decisions.

#### Scenario: Catalog is deleted
- **WHEN** generated catalog and health outputs are removed while authoritative store inputs remain intact
- **THEN** a store scan can reconstruct equivalent catalog/health state from authoritative inputs and current verification evidence

### Requirement: Asset metadata remains gameplay-neutral
Store-level asset contracts SHALL allow reusable gameplay-purpose classification and presentation profiles while remaining neutral to consuming-game mechanics. They MAY own domain, role, physical form, style profile, pose profile, physical-interface profile, visual identity, construction, compatibility, bounds, and evidence, but SHALL NOT own damage, rarity, AI, progression, economy, balance, attack results, targeting, inventory occupancy, or project-specific behavior.

#### Scenario: Gameplay metadata is placed in an asset manifest
- **WHEN** an asset manifest attempts to declare damage, rarity, attack result, AI behavior, economy, progression, targeting, or required inventory occupancy as Store authority
- **THEN** Store validation rejects that ownership rather than publishing it as reusable voxel metadata

#### Scenario: Combat purpose is declared
- **WHEN** a model declares reusable combat domain/role and a combat presentation profile
- **THEN** the Store accepts that presentation-purpose metadata without inferring damage, attack behavior, balance, faction, or AI

#### Scenario: Equipment declares a physical form
- **WHEN** a model declares a physical form such as sword, bow, spear, or rifle solely to distinguish reusable visual, interface, style, or coverage contracts
- **THEN** the Store accepts that classification without assigning combat mechanics or handed inventory meaning

### Requirement: Published assets can be retired without identity reuse
The store SHALL allow a previously published asset to be removed from the active baseline while preserving its historical asset id and UnitRef as reserved identities that cannot be reassigned to a different asset.

#### Scenario: Published equipment is intentionally retired
- **WHEN** an approved baseline migration removes a previously published equipment asset and its active authoring/evidence files
- **THEN** subsequent scans omit that asset from active publication/catalog state without treating its absence as an in-place identity mutation

#### Scenario: Replacement equipment attempts to reuse a retired identity
- **WHEN** a new replacement asset declares an asset id or UnitRef previously published by a retired asset
- **THEN** validation fails and requires a new semantic identity

### Requirement: Publication authority is version-control independent
Store publication and identity evaluation SHALL derive from current authoritative store files, explicit retired-identity authority, policies, collections, evidence, and declared provider fingerprints. The Tool SHALL NOT invoke Git, inspect `HEAD`, or read version-control history to determine current publication, identity, preview, or provider state.

#### Scenario: Version-control tooling is unavailable
- **WHEN** Git is not installed, is absent from `PATH`, or the store is evaluated from an equivalent filesystem snapshot without version-control metadata
- **THEN** discovery, scan, verify, plan, and preview-plan derive the same result from the same authoritative store/provider files

#### Scenario: An active identity is intentionally replaced
- **WHEN** a migration replaces or removes a previously published asset identity
- **THEN** identities that must remain reserved are recorded explicitly in `Store/retired-assets.yaml`; source-control history is not consulted as an implicit identity database

### Requirement: Replacement assets pass normal publication gates
A replacement asset SHALL be treated as a new independently authored asset and SHALL pass the same reference-first, source, deterministic generation, proof, compatibility, and budget gates as any other new asset.

#### Scenario: Replacement bow is added after retiring prior equipment
- **WHEN** the new bow has a unique id/UnitRef and its current evidence satisfies every required publication gate
- **THEN** the bow may publish independently of the retired equipment history

#### Scenario: Replacement bow bypasses reference-first authority
- **WHEN** bow source or generated proof exists without an accepted canonical reference package
- **THEN** publication fails at the reference/source ordering boundary

### Requirement: High-resolution source authoring remains explicitly bounded
The store SHALL permit equipment to use high-resolution voxel source geometry when it remains within the declared source-voxel and part budgets, is deterministically generated, and satisfies all ordinary reference, proof, compatibility, and publication gates.

#### Scenario: High-resolution equipment is within the declared budget
- **WHEN** an equipment asset uses a higher authoring density but its occupied source voxels and rigid-part count remain within the active store budget
- **THEN** publication does not reject the asset solely because its source voxel density is higher than the avatar's

#### Scenario: High-resolution equipment exceeds the declared source budget
- **WHEN** an equipment asset's occupied source voxels exceed the active store budget
- **THEN** the publication budget gate fails with the measured occupied-voxel count even if runtime greedy meshing would reduce mesh complexity

### Requirement: Reference-driven equipment requires current density evidence
Equipment that explicitly opts into `density: reference-driven` SHALL pass a density gate after reference acceptance and before source authority. The density gate SHALL require current reference-density evidence, and the subsequent source gate SHALL require authored source to use the selected VPU. Equipment without the opt-in remains valid legacy content during incremental migration and is not subject to the density gate.

#### Scenario: Current density evidence matches source
- **WHEN** equipment declares `density: reference-driven`, has current accepted reference evidence, current density-selection evidence, and source authored at the selected VPU
- **THEN** the density gate passes and the source gate verifies the authored VPU before later generation/proof gates run

#### Scenario: Legacy equipment has not opted into density selection
- **WHEN** equipment does not declare `density: reference-driven`
- **THEN** publication follows the pre-density gate sequence and does not require density evidence during incremental migration

#### Scenario: Density evidence is missing
- **WHEN** equipment declares `density: reference-driven` and has accepted Part Sheets but no density-selection evidence
- **THEN** publication fails at the density gate before source authority is accepted

#### Scenario: Density evidence is stale
- **WHEN** any accepted Part Sheet or density input changes after VPU selection
- **THEN** publication fails at the density gate until density selection is recomputed

#### Scenario: Source VPU disagrees with selected VPU
- **WHEN** current density evidence selects one VPU but the authoritative equipment source declares another VPU
- **THEN** publication fails at the source gate instead of silently accepting the unselected density

### Requirement: New target-driven publication requires accepted Product Target authority
For new target-driven authoring, reference acceptance SHALL require a current accepted Product Target with valid acquisition provenance before Composition, Part, density, or source authority may advance. Publication SHALL NOT require a specific generator, provider, model, or acquisition technology.

#### Scenario: New target has current provider-neutral provenance
- **WHEN** a new target-driven asset has an accepted Product Target whose bytes, declared upstream authority, style acceptance, and provenance are current
- **THEN** the workflow may derive and audit Composition/Part construction evidence before later density/source gates

#### Scenario: Target exists without valid provenance
- **WHEN** a new target-driven asset has a target PNG but its acquisition provenance, declared source/style authority, or target hash is missing or stale
- **THEN** publication remains blocked at Product Target/reference authority and downstream geometry does not qualify

#### Scenario: Target has no generator metadata
- **WHEN** a new target-driven asset has an accepted Product Target with valid acquisition provenance but no generator/provider/model metadata
- **THEN** publication eligibility is unaffected because producer identity is not Product Target authority

### Requirement: Published equipment declares logical attachment capability
Published reusable equipment SHALL use the current manifest contract to declare one shared logical attachment capability and one model-owned attachment anchor name.

#### Scenario: Equipment targets a hand slot
- **WHEN** equipment declares `attachment.capability: Hand`
- **THEN** publication treats `Hand` as a reusable physical compatibility capability and does not require a concrete avatar socket instance

#### Scenario: Equipment declares a form-specific slot
- **WHEN** equipment declares a capability such as `SwordSlot`, `BowSlot`, or another form-specific vocabulary outside the shared physical capability set
- **THEN** publication fails instead of coupling avatar models to equipment forms

#### Scenario: Equipment is side-reusable
- **WHEN** equipment declares capability `Hand` with compatible side `Any`
- **THEN** the same asset identity may bind to a conforming left or right Hand slot without creating left/right duplicate catalog assets

### Requirement: Published avatars own physical equipment slot sockets
A reusable avatar SHALL author its physical equipment slot instances as Hero.Voxel sockets on the avatar model using the canonical equipment-slot naming convention.

#### Scenario: Avatar publishes a hand attachment
- **WHEN** an avatar supports the `Hand` capability
- **THEN** its VoxelSpec contains one or more sockets named `Equip.Hand.<Side>.<Instance>` parented to an authored avatar part, where Side is `Left`, `Right`, or `Center`

#### Scenario: Avatar publishes multiple slots of one kind
- **WHEN** a body can physically carry multiple items requiring the same capability
- **THEN** its VoxelSpec authors multiple distinct `Equip.<Capability>.<Side>.<Instance>` sockets and publication preserves side plus multiplicity rather than collapsing the capability to one slot

#### Scenario: Avatar declares malformed equipment socket identity
- **WHEN** a purported equipment slot does not match `Equip.<Capability>.<Side>.<Instance>`, uses an unsupported side, or references a missing parent part
- **THEN** publication fails at source validation

### Requirement: Published equipment owns one Mount socket
Reusable equipment SHALL author exactly one Hero.Voxel socket whose name matches its manifest attachment anchor, with `Mount` as the baseline anchor name.

#### Scenario: Equipment has a model-owned grip
- **WHEN** equipment declares `attachment.anchor: Mount`
- **THEN** its VoxelSpec contains exactly one `Mount` socket that defines the asset-specific attachment frame

#### Scenario: Equipment relies on model origin as an implicit grip
- **WHEN** a reusable equipment asset lacks its declared Mount socket
- **THEN** publication fails rather than assuming the equipment root/pivot is the attachment point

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
Generated catalog/health output SHALL project domain, role, morphology, reusable physical classification, style profile, optional interface profile, physical interfaces, static/pose-authored state, resolved pose profile, and explicit pose-family-to-named-take coverage when applicable. Static models SHALL not fabricate pose or attachment fields, and catalog projection SHALL not infer semantics by parsing names.

#### Scenario: Equipment is cataloged with pose coverage
- **WHEN** a conforming handheld combat model publishes
- **THEN** generated catalog state reports its purpose classification, style/interface profiles, attachment capability/anchor, explicit pose families, and named takes without becoming their authority

#### Scenario: Avatar is cataloged with pose coverage
- **WHEN** a conforming combat holder model publishes
- **THEN** generated catalog state reports its purpose classification, style/interface profiles, hand-slot capability separately from explicit pose-family and take coverage

#### Scenario: Dotted pose family is projected
- **WHEN** a model publishes family `Sweep` with takes `Sweep.Horizontal` and `Sweep.Reverse`
- **THEN** generated catalog state reports both exact take names under explicit family `Sweep` without parsing dotted name segments

#### Scenario: Static general model is cataloged
- **WHEN** a published model has purpose/physical classification but no pose profile or physical interfaces
- **THEN** generated catalog/health state reports its classification, style profile, and static state without empty fabricated pose, slot, anchor, or mounted-context authority

### Requirement: Animation variants inherit pose-family loop policy
Every authored named take SHALL follow the loop policy of its explicitly declared pose family. Loop behavior SHALL come from profile policy rather than from hard-coded interpretation of the take name.

#### Scenario: Looping pose-family variant is valid
- **WHEN** family `Idle` has loop policy true and take `Idle.Breathing` is authored as looping
- **THEN** publication accepts that loop policy because the take explicitly belongs to `Idle`

#### Scenario: Non-looping pose-family variant has wrong loop policy
- **WHEN** a family has loop policy false and one explicitly associated named take is authored as looping
- **THEN** source validation fails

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
- **AND** canonical root-pivot validation derives horizontal center and grounded minimum from the complete assembled occupied bounds in bind pose rather than from root-part-only geometry

### Requirement: Sealed evidence is checkout-portable for repository text
Reference and proof evidence SHALL preserve content identity across Git checkout line-ending representation for repository text files while retaining byte-exact identity for binary files. Seal generation and verification SHALL use the same canonical evidence-hash rules.

#### Scenario: LF text is checked out as CRLF
- **WHEN** a sealed repository text input has identical Unicode bytes except for LF versus CRLF or lone-CR line endings
- **THEN** audit verification resolves the same evidence hash and does not mark the evidence stale solely because of line-ending representation

#### Scenario: Sealed text content changes
- **WHEN** any non-line-ending content in a sealed text input changes
- **THEN** audit verification reports stale evidence

#### Scenario: Binary evidence changes by one byte
- **WHEN** any byte in a sealed binary input changes
- **THEN** audit verification reports stale evidence without applying text normalization

### Requirement: Attached-model pose may author attachment-reference influence
A pose for a model used as an attachment MAY author finite attachment-reference influence in [0,1] with supported interpolation. Omission SHALL mean influence 1. The channel SHALL describe only presentation contribution from the current attachment reference and SHALL NOT depend on the model being a weapon, equipment class, combat item, or other gameplay role.

#### Scenario: Attached model omits reference influence
- **WHEN** an attached model pose contains no reference-influence channel
- **THEN** publication accepts the pose with default influence 1

#### Scenario: Attached model releases and returns
- **WHEN** an attached model pose authors reference influence from 1 toward 0 and later back toward 1
- **THEN** publication accepts the channel when its values, timing, interpolation, and ordinary provider animation data are valid

#### Scenario: Non-weapon attachment authors reference influence
- **WHEN** an attachable model is used as a tool, prop, shield, carried object, or other non-weapon presentation and authors valid reference influence
- **THEN** publication evaluates the channel by the same attachment-presentation rules without requiring weapon semantics

#### Scenario: Reference influence attempts gameplay ownership
- **WHEN** authored content attempts to use reference influence as damage, target selection, attack result, inventory state, AI state, or another gameplay signal
- **THEN** publication rejects that ownership

### Requirement: Compatibility evidence must be current for publication
Repository-tracked compatibility evidence SHALL match the current compatibility convention and current authoritative inputs. Store verification SHALL fail when required compatibility evidence is missing, stale, or encoded under an obsolete convention even if an in-memory compatibility recomputation passes.

#### Scenario: Current evidence matches current compatibility contract
- **WHEN** tracked compatibility evidence was generated from the current avatar/equipment sources and current provider/tool contract
- **THEN** verification accepts that evidence when its recorded compatibility samples also pass

#### Scenario: Evidence uses the retired socket-lock convention
- **WHEN** tracked compatibility evidence still declares an obsolete convention after the repository has adopted attachment-reference influence
- **THEN** verification reports stale compatibility proof and the affected published assets are not healthy

#### Scenario: Authoritative animation input changes
- **WHEN** an avatar or equipment source that participates in compatibility proof changes after evidence was generated
- **THEN** verification rejects the stale evidence until compatibility proof is regenerated under the current convention

#### Scenario: In-memory compatibility passes but tracked proof is stale
- **WHEN** current compatibility evaluation passes but the repository evidence does not match the current contract or input identity
- **THEN** the store remains unhealthy rather than reporting publication success from recomputation alone

### Requirement: Active asset identity follows canonical model structure
Every active production asset SHALL use `kind: model`, one canonical `ModelName` shared by model directory and authored source base, and taxonomy-neutral `model.<ModelKey>` / `voxel-store/model/<ModelKey>` identity. Active models SHALL live under `Assets/Models/<Domain>/<Role>/<Morphology>/<ModelName>` without classification segments entering ModelKey, id, or UnitRef.

#### Scenario: General model identity matches its model structure
- **WHEN** `BoneArcher01` is authored beneath its canonical combat/actor/humanoid path with source base `./Source/BoneArcher01`
- **THEN** its identity remains `model.bone-archer-01` / `voxel-store/model/bone-archer-01`
- **AND** combat, actor, and humanoid do not participate in identity

#### Scenario: City building identity matches its model structure
- **WHEN** `BakeryShop01` is authored beneath its canonical city/building/structure path
- **THEN** its identity remains `model.bakery-shop-01` / `voxel-store/model/bakery-shop-01`

#### Scenario: Avatar identity matches its model structure
- **WHEN** former avatar `Wraith01` is explicitly migrated into the unified model tree
- **THEN** its active identity becomes `model.wraith-01` / `voxel-store/model/wraith-01` and no `avatar.*` identity remains active

#### Scenario: Equipment identity matches its model structure
- **WHEN** former equipment `Rifle02` is explicitly migrated into the unified model tree
- **THEN** its active identity becomes `model.rifle-02` / `voxel-store/model/rifle-02` and no `equipment.*` identity remains active

#### Scenario: Manifest identity drifts from the model structure
- **WHEN** an active model's directory ModelName, source-base model name, id, or UnitRef does not resolve to one canonical ModelName/ModelKey identity
- **THEN** validation fails before the asset can publish or appear in preview-plan output

#### Scenario: Identity embeds a legacy ownership namespace
- **WHEN** an active model id or UnitRef inserts domain, role, morphology, collection, project, or other grouping segments not present in canonical ModelName
- **THEN** validation rejects the identity even when the value is otherwise unique

#### Scenario: Existing published avatar or equipment remains active
- **WHEN** an active manifest still declares `kind: avatar`, `kind: equipment`, `avatar.*`, or `equipment.*` identity after the approved unified-model migration
- **THEN** validation rejects it and requires the explicit legacy-to-model identity migration

### Requirement: ModelKey derivation is deterministic
The store SHALL derive `ModelKey` from `ModelName` by tokenizing UpperCamel words, acronym runs, and decimal runs, lowercasing alphabetic tokens, preserving decimal digits including leading zeroes, and joining tokens with `-`. The same ModelName SHALL resolve to the same ModelKey everywhere store identity is evaluated.

#### Scenario: Single-word model has a numeric variant
- **WHEN** `ModelName` is `Rifle02`
- **THEN** `ModelKey` is `rifle-02`

#### Scenario: Multi-word model has a numeric variant
- **WHEN** `ModelName` is `FoundationGuard01` or `WarPick01`
- **THEN** the corresponding ModelKey is `foundation-guard-01` or `war-pick-01`

#### Scenario: Model name contains an acronym run
- **WHEN** a future valid ModelName contains an acronym run followed by another word or decimal run
- **THEN** the acronym is treated as one lowercase token rather than being split into one-character identity segments

### Requirement: Legacy active identities migrate explicitly and remain reserved
When an active published asset moves onto the unified model identity convention, migration SHALL replace id and UnitRef as one explicit authority change and SHALL reserve the complete previous identity pair in retired history. Legacy avatar/equipment pairs SHALL NOT remain active aliases.

#### Scenario: Existing published asset adopts the canonical identity
- **WHEN** a published legacy avatar or equipment asset is explicitly migrated while preserving its canonical ModelName
- **THEN** the active manifest adopts canonical `model.<ModelKey>` / `voxel-store/model/<ModelKey>` identity and the complete previous pair is recorded as retired

#### Scenario: Existing avatar adopts unified model identity
- **WHEN** published `avatar.wraith-01` / `voxel-store/avatar/wraith-01` is migrated while canonical ModelName remains `Wraith01`
- **THEN** the active manifest becomes `model.wraith-01` / `voxel-store/model/wraith-01` and the previous pair is recorded as retired

#### Scenario: Existing equipment adopts unified model identity
- **WHEN** published `equipment.rifle-02` / `voxel-store/equipment/rifle-02` is migrated while canonical ModelName remains `Rifle02`
- **THEN** the active manifest becomes `model.rifle-02` / `voxel-store/model/rifle-02` and the previous pair is recorded as retired

#### Scenario: Migrated legacy identity is reused later
- **WHEN** a future asset attempts to declare an id or UnitRef reserved by this migration
- **THEN** validation fails under the retired-identity rule

#### Scenario: Migration updates identity-bearing evidence
- **WHEN** an active id or UnitRef changes under this migration
- **THEN** compatibility evidence and derived catalog/health/preview/export projections are regenerated or renamed from current authority so no active derived record retains the legacy identity

#### Scenario: Migration does not redesign the model
- **WHEN** an asset receives only the approved identity/classification migration
- **THEN** its ModelName, effective geometry, effective animation, authored physical frames, and accepted visual authority remain unchanged unless another explicit design task changes them

### Requirement: Authored takes are visually distinct within each family
Publication SHALL reject duplicate or no-op choreography, including duration-only differences. Every authored take SHALL pass current visual acceptance for its profile, form, supported transforms and coherent trajectory.

#### Scenario: Duration changes but normalized pose trajectory does not
- **WHEN** two takes differ only in duration or redundant key encoding and have equivalent sampled normalized transforms and reference influence
- **THEN** validation rejects duplicate choreography

#### Scenario: Variant changes meaningful trajectory
- **WHEN** a take differs observably from every other take in its family, including non-base variants
- **THEN** mechanical distinctness can pass but visual review is still required

#### Scenario: Loop or terminal pose is visually invalid
- **WHEN** a loop snaps at its seam or a terminal clip has unexplained distortion, unsupported transforms or an implausible resting pose
- **THEN** visual proof fails rather than counting the clip as accepted coverage

### Requirement: Generated state reports pose-profile authority
Catalog and health outputs SHALL report resolved pose-profile identity, declared pose families, exact pose/take availability, missing or invalid takes, duplicate choreography diagnostics, and completeness from current Store authority while keeping provider animation representation derived.

#### Scenario: Required pose variant is missing
- **WHEN** a pose profile requires Attack.V3 and the effective model lacks that take
- **THEN** health identifies the exact missing pose take and fails publication

#### Scenario: Pose profile is projected
- **WHEN** a conforming model publishes
- **THEN** generated state exposes its poseProfile and pose-family coverage without exposing animationProfile as parallel Store authority

### Requirement: Pose evidence is current and reviewed before sealing
Publication SHALL require current per-asset reviewed pose evidence for authored takes, bound to effective pose authority, model adaptation inputs, provider identity, and capture identity. Sealing SHALL NOT substitute for visual acceptance.

#### Scenario: Effective pose changes
- **WHEN** authored pose data, applicable pose-profile policy, local override, adaptation input, or effective provider animation changes
- **THEN** stale pose evidence is rejected until current capture and visual acceptance are recorded

#### Scenario: All poses are captured but not reviewed
- **WHEN** capture is complete but required visual acceptance is absent or failing
- **THEN** the asset cannot publish

### Requirement: Reusable pose authority is visually approved
The Store SHALL own versioned reusable pose authority resolved by pose profile, physical applicability, pose family, and take. Production composition SHALL require current visual approval for the applicable reusable pose revision.

#### Scenario: Reusable pose family is reviewed
- **WHEN** a representative model renders every required take of one reusable pose family through the pinned provider
- **THEN** approval records the reviewed reusable pose revision, applicability scope, representative model, and current visual evidence

#### Scenario: Reusable pose revision changes
- **WHEN** authored pose motion, applicability, or effective adaptation contract changes
- **THEN** previous approval does not authorize the changed reusable pose authority

#### Scenario: One reusable pose is not credible for every physical form
- **WHEN** shared choreography cannot express acceptable presentation for one declared physical form
- **THEN** approval remains scoped to demonstrated forms and missing forms require appropriate reusable pose authority before production composition

### Requirement: Pose variants differ in choreography
Each pose family SHALL retain its required distinct takes with separately authored, visibly recognizable choreography. Duration, amplitude, mirrored direction, or rotation-angle changes alone SHALL NOT establish distinct choreography. Numerical validation remains necessary but insufficient for visual acceptance.

#### Scenario: Variants use different action paths
- **WHEN** the required takes of one pose family are compared
- **THEN** each take is recognizably distinct in action path or phase sequence and passes the family's visual review

#### Scenario: Formula variants are only numerically different
- **WHEN** takes share substantially the same choreography and differ only by scalar parameters, sign, or timing
- **THEN** visual acceptance fails even if sampled trajectories are numerically different

### Requirement: Pose composition evidence remains current
Publication SHALL require traceable current reusable-pose selection, effective provider animation output, geometry/adaptation inputs, explicit local pose overrides, and reviewed per-asset evidence. Reusable-pose approval alone SHALL NOT replace model-specific proof, compatibility, or sealing.

#### Scenario: Model uses a reviewed local pose override
- **WHEN** an explicit local override replaces or adapts one reusable pose take
- **THEN** publication requires its identity and content in provenance plus current model-specific visual acceptance

#### Scenario: Pose composition provenance is stale
- **WHEN** reusable pose revision, geometry/adaptation input, local override, or effective provider animation differs from accepted evidence
- **THEN** Tool identifies the affected asset and invalidates downstream evidence until canonical repair succeeds

### Requirement: Pose-domain migration preserves unchanged visual acceptance
A Store terminology or evidence-path migration SHALL NOT require new artistic acceptance when authoritative pose choreography and effective generated provider animation remain unchanged. The migration SHALL still regenerate or re-key deterministic evidence needed by the new schema.

#### Scenario: Only Store terminology changes
- **WHEN** animationProfile and template/evidence vocabulary migrate to Pose-domain equivalents while effective provider animation content and reviewed capture identity remain unchanged
- **THEN** existing artistic PASS judgments remain reusable and the migration refreshes only schema-bound deterministic evidence

#### Scenario: Effective provider animation changes during migration
- **WHEN** the migration changes any compiled pose trajectory, duration, loop behavior, reference influence, or other effective provider animation data
- **THEN** prior visual acceptance is stale and the affected pose requires current capture and review

### Requirement: General models declare gameplay-neutral classification and interfaces
A reusable model SHALL declare reusable purpose classification, physical classification, style profile, optional interface profile, and optional physical interfaces independently from published identity and consuming-game mechanics. Purpose classification may select presentation contracts but SHALL NOT create attachment relationships or gameplay behavior by itself.

#### Scenario: General model declares reusable classification
- **WHEN** a model declares domain, role, morphology, form, or traits
- **THEN** the Store uses those values for reusable presentation, organization, profile resolution, and coverage without inferring damage, economy, AI, balance, or progression

#### Scenario: General model exposes parent sockets
- **WHEN** a model can physically host another reusable model
- **THEN** its manifest/source may expose named socket interfaces consistent with its optional interface profile without changing model identity

#### Scenario: General model exposes child anchors
- **WHEN** a model can physically attach to another reusable model
- **THEN** its manifest/source may expose named anchor interfaces consistent with its optional interface profile without requiring a legacy equipment kind

#### Scenario: General model has no physical interfaces
- **WHEN** a building, prop, environment piece, creature, or other model exposes no reusable attachment interface
- **THEN** it remains valid, omits `interface.profile`, and does not fabricate sockets, anchors, or equipment metadata

### Requirement: General model manifests may declare owned-part reference intent on parent sockets
A reusable general-model parent socket SHALL be allowed to declare zero or more owned-part reference entries using an authored part anchor and an exact target socket name, while the root-owned part itself remains identified by source hierarchy.

#### Scenario: Manifest declares a referenced hand anchor
- **WHEN** a v4 model parent socket declares `partAnchor: Hand.Right.Anchor` and `targetSocket: Grip.Primary`
- **THEN** publication resolves the owned part from the authored parent of `Hand.Right.Anchor`
- **AND** it does not require duplicating a separate hand model identity or gameplay role in the manifest

#### Scenario: Manifest socket omits reference metadata
- **WHEN** a parent socket declares no owned-part references
- **THEN** publication accepts it under the existing interface contract without fabricating reference fields

#### Scenario: Part anchor is not directly owned by a part
- **WHEN** a declared part anchor is missing or is not authored directly on one unambiguous root-owned part
- **THEN** publication fails with the invalid authored frame instead of inferring a part from naming

### Requirement: Attached models may expose reference-target sockets in addition to their attachment anchor
An attachable model SHALL retain its existing attachment anchor authority while allowing additional authored sockets that can serve as exact owned-part reference targets.

#### Scenario: Equipment exposes Mount and Grip.Primary
- **WHEN** equipment authors `Mount` as its attachment anchor and also authors `Grip.Primary` as a reference-target socket
- **THEN** publication keeps `Mount` as the sole attachment anchor for that equipment contract
- **AND** `Grip.Primary` is available only as an exact presentation reference target

#### Scenario: Additional socket resembles an attachment capability
- **WHEN** an additional reference-target socket has a name that resembles a hand, grip, weapon, or other semantic concept
- **THEN** publication does not promote it to a compatibility capability or child anchor unless separately declared by the existing physical-interface contract

### Requirement: Publication validates owned-part references against concrete compatible content
Owned-part reference declarations SHALL be validated against current source hierarchy and exact target frames for each concrete compatible pair that uses them.

#### Scenario: Compatible child satisfies every target
- **WHEN** a parent/child pair matches existing physical interfaces and the child exposes all exact target sockets required by the selected parent socket
- **THEN** publication may retain that pair as valid owned-part-reference composition evidence

#### Scenario: Compatible child misses a reference target
- **WHEN** a pair matches existing attachment interfaces but the child lacks one or more exact sockets named by optional owned-part references
- **THEN** publication keeps the attachment pair valid
- **AND** derived composition data exposes only the owned-part references whose exact target sockets are present on that child
- **AND** the missing target remains represented in pair fingerprint/evidence identity so adding it later invalidates the affected pair

### Requirement: Reference RequiredParts describe visual construction authority rather than rigid runtime partitioning
For target-driven reusable models, every declared `RequiredParts` id SHALL exist in the compiled assembly and retain exactly one accepted Part Sheet, while additional owned rigid child parts MAY exist under the same model identity when accepted Composition/Product Target/fidelity evidence governs the complete assembled visual.

#### Scenario: Body reference authority covers owned hand split
- **WHEN** an accepted humanoid reference package declares `RequiredParts: [Body]` and the compiled v4 model splits only hand geometry into `Hand.Left` and/or `Hand.Right`
- **THEN** publication accepts those rigid owned hand parts without requiring fabricated standalone hand Part Sheets only when the assembled model preserves the accepted true hand-only silhouette
- **AND** `Body` SHALL terminate at the torso and SHALL NOT retain lateral geometry that can visually imply an arm root or arm continuation
- **AND** the assembled silhouette SHALL show a clean torso edge and visible empty separation before each independent hand
- **AND** the Composition Sheet, Product Target, fidelity evidence, and `Body` Part Sheet remain the visual construction authority for the assembled model

#### Scenario: Body-owned arm silhouette contradicts pure-hand authority
- **WHEN** a candidate weapon-capable humanoid exposes `Hand.Left` and/or `Hand.Right` but its compiled `Body` preserves lateral geometry that visually suggests an arm
- **THEN** publication rejects the candidate as non-conforming to the canonical pure-hand convention
- **AND** the candidate SHALL remain unpublished/current-failing until source and derived visual evidence are regenerated from a torso-only silhouette with visible Body-to-hand separation

#### Scenario: Body reference authority covers owned upper-limb split
- **WHEN** a production weapon-capable humanoid keeps shoulder-through-hand geometry in `UpperLimb.Left` and/or `UpperLimb.Right`
- **THEN** publication treats that partition as obsolete relative to the canonical pure-hand convention
- **AND** the model SHALL migrate the weapon-driven owned parts to `Hand.Left` / `Hand.Right` before the convention is reused for new humanoid authoring

#### Scenario: Declared required part is missing from compilation
- **WHEN** a reference package declares a required part id that does not exist in the current compiled assembly
- **THEN** publication fails before generated output can qualify as current

#### Scenario: RequiredParts mapping is incomplete or ambiguous
- **WHEN** a declared required part lacks exactly one accepted Part Sheet or a Part Sheet claims an id outside `RequiredParts`
- **THEN** the existing strict reference-package coverage gate still fails

### Requirement: Derived publication data projects owned-part reference identity without becoming authority
Generated catalog, health, and preview-plan data SHALL project resolved owned-part reference frames needed by downstream review while keeping source manifest and VoxelSpec hierarchy authoritative.

#### Scenario: Referenced socket is projected
- **WHEN** a published or candidate model socket has valid owned-part references
- **THEN** derived data exposes the parent socket, resolved root-owned part, authored part-anchor frame, and exact child target frame needed for deterministic preview composition

#### Scenario: Empty socket is projected
- **WHEN** a valid parent socket has no reference declarations or currently has no compatible child choices
- **THEN** derived data preserves that empty state without synthesizing a visual model, reference target, or pair-specific correction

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

### Requirement: Published owned-hand references are binary
Production humanoid owned-hand presentation SHALL use exact set/clear references only. Published source and generated animation evidence SHALL NOT depend on per-target or per-hand scalar influence channels; attachment-level `referenceInfluence` remains a separate valid attached-model pose channel.

#### Scenario: Humanoid and equipment use exact hand reference
- **WHEN** a production humanoid hand reference targets an authored `Grip.Primary` or `Grip.Secondary`
- **THEN** publication accepts the reference without requiring a scalar hand/reference influence channel
- **AND** the resolved hand part is identified by the source hierarchy and exact authored anchor

#### Scenario: Pose authors per-target hand influence
- **WHEN** production source or composed pose content contains a per-target owned-part influence such as `partReferenceInfluence` or `partReferenceInfluences`
- **THEN** publication rejects that content under the pure-hand convention
- **AND** the author SHALL express hand release/re-grip through owned-reference lifetime instead of scalar weighting

#### Scenario: Attached model authors attachment reference influence
- **WHEN** an attached model pose authors valid clip-level `referenceInfluence`
- **THEN** publication continues to evaluate that channel under the existing attachment-reference-influence requirement
- **AND** that channel controls attachment-vs-parent presentation only
- **AND** it does not become a hand-to-grip weight

#### Scenario: Rifle secondary grip retains exact target without weighting
- **WHEN** Rifle02 or another two-hand attachment exposes exact `Grip.Primary` and `Grip.Secondary`
- **THEN** publication may accept both exact grip targets
- **AND** no per-target influence channel is required to keep or release either hand

### Requirement: General model grouping matches declared morphology
Each active `model.*` asset SHALL live under the canonical one-level morphology group corresponding to its authoritative `classification.morphology`.

#### Scenario: Current morphology is grouped canonically
- **WHEN** a model declares morphology `humanoid`, `creature`, `structure`, or `prop`
- **THEN** its asset root is beneath `Humanoids`, `Creatures`, `Structures`, or `Props` respectively

#### Scenario: Group and morphology disagree
- **WHEN** a model's morphology does not match its enclosing canonical morphology group
- **THEN** validation fails before publication

#### Scenario: Semantic traits change
- **WHEN** collection membership, form, traits, origin, game usage, or other metadata changes while morphology stays the same
- **THEN** the model remains in the same morphology group and does not gain deeper semantic path nesting

### Requirement: Model-local durable domains remain separated
An active Store asset SHALL keep authored source, deterministic generated output, reference authority, and proof evidence in distinct model-local domains.

#### Scenario: Model asset root is inspected
- **WHEN** a spec-driven asset uses the canonical separated layout
- **THEN** editable authoring files are under `Source/`, generated provider outputs are under `Generated/`, reference authority is under `Reference/`, and downstream evidence is under `Proof/`

#### Scenario: Legacy proof alias duplicates canonical proof
- **WHEN** a legacy proof directory such as `Proof/PartReview` no longer owns publication authority and canonical `Proof/Parts` evidence exists
- **THEN** publication does not require the legacy alias and migration may remove it without changing accepted proof semantics

#### Scenario: Transient review input exists
- **WHEN** a review-input file is used only to drive a review interaction and accepted review evidence is recorded separately
- **THEN** publication does not require that transient input to remain as durable authority
