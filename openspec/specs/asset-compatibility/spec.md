# asset-compatibility Specification

## Purpose

Defines reusable physical compatibility between independently authored voxel avatars and equipment so shared assets can compose predictably without baking every avatar/equipment combination into a separate asset.

## Requirements

### Requirement: Compatible avatars are single rigid Body assets
An avatar participating in reusable equipment composition SHALL expose exactly one authored rigid part named `Body`; independently animated head, arm, hand, foot, or equivalent attachment parts SHALL NOT be required for compatibility.

#### Scenario: Avatar uses the rigid-body contract
- **WHEN** an avatar is evaluated for reusable equipment composition
- **THEN** its authored geometry resolves to exactly one `Body` part whose canonical local bounds define the placement space

#### Scenario: Avatar contains articulated compatibility parts
- **WHEN** an avatar relies on additional articulated parts to satisfy reusable equipment composition
- **THEN** compatibility validation fails for the rigid-body contract instead of treating those parts as attachment authority

### Requirement: Rigid-body avatar root origin is canonical
A reusable rigid-body avatar SHALL author its `Body` pivot at the geometric center of the neutral occupied Body bounds in source X/Y and at the minimum occupied source Z plane. `assemblyOrigin` SHALL continue to select `Body`, so the resulting model origin is centered on the neutral body footprint and grounded at its lowest occupied plane.

#### Scenario: Avatar has an integer-centered neutral Body
- **WHEN** the neutral occupied Body bounds produce an integer center in source X/Y
- **THEN** the authored Body pivot uses that integer X/Y center and the minimum occupied source Z value

#### Scenario: Avatar has a half-voxel neutral center
- **WHEN** the neutral occupied Body bounds produce a half-voxel center in source X or Y
- **THEN** the authored Body pivot uses the exact fractional center supported by Hero.Voxel rather than rounding to an adjacent voxel coordinate

#### Scenario: Avatar Body pivot is laterally offset
- **WHEN** a reusable rigid-body avatar authors a Body pivot whose source X or Y differs from the geometric center of its neutral occupied Body bounds
- **THEN** compatibility validation fails instead of accepting a laterally offset assembly origin or relying on preview/runtime compensation

#### Scenario: Avatar Body pivot is above or below the occupied base
- **WHEN** a reusable rigid-body avatar authors a Body pivot whose source Z differs from the minimum occupied source Z plane
- **THEN** compatibility validation fails instead of accepting an origin with unintended ground clearance or penetration

#### Scenario: Canonical pivot normalization preserves authored socket placement
- **WHEN** an avatar Body pivot is normalized while Body geometry and Body-parented socket source coordinates remain unchanged
- **THEN** socket placement remains fixed relative to the Body geometry and compatibility continues to resolve equipment from the authored socket frames without pair-specific correction

### Requirement: Reusable models share one semantic canonical Unity model frame
All published reusable avatar and equipment models SHALL resolve through Hero.Voxel into one canonical Unity local frame: Right `+X`, Up `+Y`, Forward `-Z`. Under the provider source-to-Unity mapping, semantic Forward is authored toward source `-Y`. Forward SHALL represent semantic facing/action rather than a coordinate-conversion label or geometrically inferred axis.

#### Scenario: Avatar and equipment are composed
- **WHEN** a conforming avatar socket and conforming equipment Mount are composed
- **THEN** both models expose the same canonical local Right, Up, and Forward axes and attachment requires no pair-specific corrective rotation

#### Scenario: Equipment semantic front is audited
- **WHEN** equipment is normalized for publication
- **THEN** its semantic Forward is determined from intended game use and authoring evidence per asset, not from its longest dimension, an arbitrary mesh axis, or a blanket transform applied to the equipment catalog

#### Scenario: Projectile equipment is authored
- **WHEN** a bow, crossbow, rifle, or equivalent projectile model has a defined target/launch direction
- **THEN** that launch direction resolves to canonical Unity `-Z` even when doing so makes the canonical front view different from the model's broadest side view

#### Scenario: Directional melee equipment is authored
- **WHEN** a dagger, sword, spear, axe, hammer, pick, scythe, or equivalent melee model has a defined primary thrust/cut/strike direction
- **THEN** that functional action direction resolves to canonical Unity `-Z` even when its neutral broad-side presentation would otherwise suggest a different front

#### Scenario: Equipment is authored with opposite forward
- **WHEN** an equipment source would bake with a semantic forward direction different from canonical Unity `-Z`
- **THEN** the equipment source geometry/pivot SHALL be corrected before publication rather than storing a preview, avatar-specific, equipment-specific, or runtime corrective rotation

#### Scenario: Provider axis conversion is applied
- **WHEN** Hero.Voxel maps source coordinates into Unity coordinates
- **THEN** the store treats that mapping only as coordinate conversion and independently requires the resulting published model to satisfy the semantic canonical Unity model frame

#### Scenario: Canonical front proof is rendered
- **WHEN** Hero.Voxel renders `front.png` for a conforming published model
- **THEN** the camera is on the Unity `-Z` side looking toward `+Z`, so the image means the observer is standing in front of the model looking back at it and therefore proves semantic Forward points toward `-Z`

### Requirement: Avatar equipment slots are model-owned physical frames
Reusable equipment attachment SHALL resolve from Hero.Voxel sockets authored on the avatar model rather than from normalized Body-bounds ratios.

#### Scenario: Capability resolves to a concrete socket
- **WHEN** equipment requires capability `Hand` and an avatar exposes one or more `Equip.Hand.<Side>.<Instance>` sockets compatible with the equipment side policy
- **THEN** compatibility can select one concrete socket instance while preserving the equipment's capability-level identity

#### Scenario: Avatar lacks the required capability
- **WHEN** no avatar socket matches the equipment's declared logical capability
- **THEN** compatibility fails with the missing capability/socket evidence

### Requirement: Equipment attachment uses its authored Mount frame
Reusable equipment SHALL use its authored bind-pose Mount frame to establish the attachment reference for the selected evaluated avatar equipment socket. Animated visual motion MAY move the evaluated Mount away from that reference without invalidating logical attachment.

#### Scenario: Static attachment is solved
- **WHEN** body and equipment are evaluated at neutral pose
- **THEN** the equipment attachment reference is solved as avatar-socket matrix multiplied by the inverse equipment bind-Mount matrix

#### Scenario: Equipment pivot differs from its grip
- **WHEN** the equipment root/pivot is not located at the authored Mount socket
- **THEN** compatibility uses the bind-Mount frame and does not require a corrective Unity offset

#### Scenario: Pair-specific correction is required
- **WHEN** acceptable composition requires an extra transform unique to one avatar/equipment pair
- **THEN** compatibility fails instead of persisting the correction

#### Scenario: Authored animation moves the evaluated Mount
- **WHEN** an equipment clip changes the evaluated Mount-bearing part transform after a valid bind reference has been established
- **THEN** logical attachment remains valid and compatibility does not require the evaluated animated Mount to coincide with the avatar socket

### Requirement: Multiple equipment instances attach independently by slot
A reusable avatar SHALL support multiple equipment instances, including repeated instances of the same equipment asset or form, by resolving each instance against a distinct compatible physical socket without making another equipment item its attachment parent.

#### Scenario: Two equipment instances are composed
- **WHEN** a consumer selects two compatible avatar socket instances
- **THEN** each equipment root is solved independently from its selected socket and own Mount frame

#### Scenario: Same equipment asset is composed multiple times
- **WHEN** one body exposes three `Back` socket instances and a consumer composes three instances of the same bow asset requiring `Back`
- **THEN** compatibility accepts all three physical compositions when each bow is bound to a distinct compatible side-aware Back socket

#### Scenario: Consumer applies occupancy rules
- **WHEN** a game decides that two items cannot simultaneously occupy particular slots
- **THEN** that decision remains outside voxel-store physical compatibility

#### Scenario: Capability has finite physical capacity
- **WHEN** a body exposes two `Back` socket instances and a physical compatibility proof requests three simultaneously attached `Back` items
- **THEN** the third composition has no free physical slot instance and the proof reports insufficient body slot capacity without changing the equipment asset contract

#### Scenario: Left and right slots are physically distinct
- **WHEN** a body exposes `Equip.Hand.Left.0` and `Equip.Hand.Right.0`
- **THEN** compatibility preserves their distinct side semantics and never treats them as interchangeable anonymous `Hand.0`/`Hand.1` instances

### Requirement: Animated attachment uses current body socket and equipment bind Mount
Animated composition SHALL expose the current body socket combined with the equipment bind-Mount inverse as attachment reference data while body and equipment animation remain independently sampled. An attached model's authored reference influence SHALL determine how strongly that current reference controls its visual root without changing logical binding identity.

#### Scenario: Body socket moves while influence is one
- **WHEN** the Body animation moves an equipment socket and the attachment's sampled reference influence is `1`
- **THEN** the attachment visual root follows the current body-socket/bind-Mount reference while its model-local authored part animation remains independently sampled

#### Scenario: Body socket moves during animation
- **WHEN** the Body animation changes pose and therefore moves an equipment socket
- **THEN** the current attachment reference changes with that socket while the attachment visual root follows, blends toward, or remains independent from that reference according to its sampled reference influence

#### Scenario: Body socket moves while influence is zero
- **WHEN** an attachment has entered an authored interval whose sampled reference influence is `0` and the Body socket subsequently moves
- **THEN** the attachment visual root remains on its retained animation-owned reference basis while the separately queryable current attachment reference continues to move with the Body

#### Scenario: Reference influence is between zero and one
- **WHEN** an attachment's sampled reference influence is strictly between `0` and `1`
- **THEN** its visual root continuously blends between the retained animation-owned basis and the current body-socket/bind-Mount reference without changing attachment topology

#### Scenario: Clip omits reference influence
- **WHEN** an attachment clip contains no authored reference-influence channel
- **THEN** compatibility treats its reference influence as `1` and preserves legacy socket-relative presentation

#### Scenario: Single-part weapon rotates or translates during animation
- **WHEN** an equipment clip independently animates finite position or rotation on its Mount-bearing part
- **THEN** compatibility permits that model-local visual motion independently of whether the same clip follows, releases, or blends toward the attachment reference

#### Scenario: Single-part weapon rotates during animation
- **WHEN** an equipment clip independently rotates its Mount-bearing part around a pivot colocated with Mount
- **THEN** the weapon visibly rotates from its model-local animation while reference influence independently determines contribution from the current bind-Mount attachment reference

#### Scenario: Runtime tries to solve against evaluated animated Mount
- **WHEN** composition would use the evaluated animated Mount matrix as the inverse root-solving input for a one-part weapon
- **THEN** compatibility rejects that method because the attachment reference remains defined by the bind Mount rather than feedback from the animated visual pose

#### Scenario: Single-part weapon translates its Mount-bearing part
- **WHEN** an equipment animation contains a finite position track on the current one-part Mount-bearing part
- **THEN** compatibility permits the authored visual translation and does not infer reference release or compatibility failure solely because the evaluated Mount moves away from the body socket

#### Scenario: Visual motion departs from the attachment reference
- **WHEN** equipment animation and sampled reference influence produce a visual pose whose evaluated Mount differs from the current attachment reference
- **THEN** the equipment remains the same logically attached instance and no detach, reattach, or pair-specific correction is required

#### Scenario: Reference influence changes during one logical binding
- **WHEN** an authored clip transitions its reference influence from `1` toward `0` and later back toward `1`
- **THEN** the equipment remains the same logically attached instance throughout and no detach, reattach, handle replacement, or topology revision is implied

#### Scenario: Attachment is rebound during released visual motion
- **WHEN** an attachment is rebound to another compatible socket while its sampled reference influence is below `1`
- **THEN** the logical binding targets the new socket immediately, the current attachment reference updates to that socket, and the visual root converges according to subsequent authored influence rather than snapping solely because of the rebind

### Requirement: Attachment-reference influence is model-local presentation data
Reference influence SHALL belong only to the animation clip of the model that authors it. It SHALL NOT infer or command another model's animation, attachment topology, gameplay target, damage, AI state, inventory rule, or combat event.

#### Scenario: Weapon releases from its socket reference
- **WHEN** one weapon clip samples reference influence below `1`
- **THEN** only that weapon's visual attachment basis changes and body plus other attachment playback remain unchanged

#### Scenario: Rotation-only take releases from body motion
- **WHEN** an attachment clip authors no position channel but authors reference influence `0` during part of the take
- **THEN** compatibility permits its visual root to remain independent of Body socket movement without requiring translated motion as an implicit detach signal

#### Scenario: Translated take remains socket-relative
- **WHEN** an attachment clip authors a position channel while its reference influence remains `1`
- **THEN** the translated part animation remains relative to the live attachment reference instead of being treated as detached merely because translation exists

### Requirement: Socket and animation compatibility remain density-independent
Different positive avatar/equipment authoring densities SHALL remain compatible when baked world scale, socket frames, Mount alignment, and semantic animation sampling satisfy the shared contracts.

#### Scenario: High-density equipment attaches to lower-density avatar
- **WHEN** equipment uses a different positive VPU from its avatar
- **THEN** compatibility evaluates baked world-space socket/animation frames and does not reject the pair solely for density difference

### Requirement: Socket and animation contracts remain gameplay-neutral
Attachment capabilities and model-local named poses SHALL describe reusable physical/presentation behavior only and SHALL NOT encode damage, attack result, inventory occupancy, AI, balance, progression, consuming-game combat class, or pair-specific reaction rules.

#### Scenario: Game gives a weapon gameplay meaning
- **WHEN** a consumer interprets an equipment asset as a primary weapon, secondary weapon, tool, or cosmetic
- **THEN** that meaning does not alter its store attachment capability, Mount frame, available pose names, or model-local playback contract

#### Scenario: Consumer chooses active left or right equipment
- **WHEN** a game chooses one left/right equipment instance as active and wants a body reaction to accompany that equipment action
- **THEN** the consumer supplies an explicit cross-track pose plan to the provider orchestration surface instead of relying on attachment side, weapon state, matching pose names, or actor inference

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

### Requirement: Variant selection remains presentation-only
Animation variant choice SHALL describe only which authored visual take is sampled and SHALL NOT encode damage, attack result, AI state, inventory rules, balance, progression, or other consuming-game semantics.

#### Scenario: Game maps combo state to a take
- **WHEN** a consumer maps its own combo step to `Attack` variant `V3`
- **THEN** compatibility receives only the requested semantic motion and variant context and does not acquire ownership of combo rules

#### Scenario: Game randomizes presentation externally
- **WHEN** a consumer chooses among available Idle variants using its own deterministic or nondeterministic policy
- **THEN** voxel-store compatibility resolves the explicitly supplied variant and does not perform the random selection itself

### Requirement: Each composed model instance owns independent animation playback
The body and every attached model SHALL own independent animation selection and playback state. No model SHALL inherit another model's clip, semantic motion, phase, duration, loop state, speed, or playing/stopped state.

#### Scenario: Weapon attacks while body idles
- **WHEN** the consumer plays `Idle` on the body and `Attack` on one attached weapon
- **THEN** the body continues its own Idle playback while that weapon advances its own Attack playback

#### Scenario: Two weapons use different playback state
- **WHEN** two attached weapons are commanded with different clips, phases, speeds, or loop settings
- **THEN** each weapon advances and samples only its own playback state

#### Scenario: Weapon command does not create body reaction
- **WHEN** the consumer starts, stops, samples, or changes a weapon animation
- **THEN** body playback remains unchanged unless the consumer separately commands the body

### Requirement: Attachment topology changes preserve unrelated playback
Adding, removing, rebinding, or replacing one attachment SHALL NOT reset or restart body animation or playback owned by unaffected attachments.

#### Scenario: Weapon is attached during body playback
- **WHEN** a new weapon is attached while the body animation is already playing
- **THEN** body clip, phase, elapsed time, loop state, speed, and playing state continue unchanged

#### Scenario: One weapon is removed
- **WHEN** one attachment is removed while the body and another weapon are playing
- **THEN** only the removed attachment's playback is discarded and all unaffected model tracks continue

#### Scenario: Attachment is rebound
- **WHEN** an existing attachment is rebound to another compatible body socket
- **THEN** its physical placement target changes without implicitly restarting body or unrelated attachment playback

#### Scenario: Attachment model is replaced
- **WHEN** a binding is replaced with a different model whose animation catalog may differ
- **THEN** the replacement receives model-local playback state chosen for that model while body and unrelated attachment playback remain unchanged

### Requirement: Compatibility uses independent authored motion pairs
Compatibility SHALL evaluate current compatible physical pairs and slots with independently selected exact body and equipment clips and phases. Every authored take SHALL be exercised at meaningful ordered checkpoints without requiring shared motion names or a Cartesian product of all takes.

#### Scenario: Body and equipment use different motion families
- **WHEN** the body plays WalkForward, Glide, Fly, Hit or Death and equipment lacks that family
- **THEN** compatibility uses an applicable independently selected equipment clip such as Idle or Drop, not a fabricated matching family

#### Scenario: Each authored take has compatibility coverage
- **WHEN** compatibility evaluates a physical pair and slot
- **THEN** each body take is covered with held equipment, each equipment take with a compatible body state, and explicit mixed scenarios include Death/Drop, independent phases and release/return while the body moves

#### Scenario: Proof requests an absent exact clip
- **WHEN** an explicit compatibility case names a clip absent from the selected model
- **THEN** validation fails with the exact model and clip rather than substituting a fallback

#### Scenario: Compatibility evidence is stale
- **WHEN** a profile, source, applicable effective animation, provider or compatibility convention changes
- **THEN** evidence records exact clip names, ordered independent phases, current input identity and results and obsolete shared-motion evidence cannot satisfy publication

### Requirement: Drop is terminal equipment presentation
Drop SHALL author a finite relative release trajectory using the existing reference-influence channel, ending with a plausible resting pose independent of subsequent socket movement. Logical binding, terrain contact, visibility and loot remain consumer-owned.

#### Scenario: Equipment drops as the body falls
- **WHEN** a consumer independently selects Death and Drop on their respective tracks
- **THEN** the equipment can release its reference and settle without inheriting subsequent body movement or automatically changing binding topology

#### Scenario: A released attack returns
- **WHEN** equipment performs a nonterminal Attack with reference release
- **THEN** its authored trajectory continuously rejoins the moving reference without a terminal snap

### Requirement: Physical interfaces determine general-model compatibility participation
A reusable model SHALL participate in attachment compatibility only through explicitly authored parent-socket and child-anchor interfaces that satisfy any declared interface profile. Domain, role, morphology, form, traits, style profile, pose profile, naming, or Collection membership SHALL NOT by themselves create an attachment relationship.

#### Scenario: Parent and child capabilities match
- **WHEN** one model exposes a parent socket capability compatible with another model's child anchor capability
- **THEN** the pair is eligible for concrete physical compatibility evaluation using their authored socket/anchor frames

#### Scenario: Model exposes no attachment interfaces
- **WHEN** a building, prop, environment piece, creature, or other reusable model exposes neither a relevant parent socket nor child anchor
- **THEN** that model does not enter attachment-pair compatibility proof and can publish without fabricated attachment evidence

#### Scenario: Classification suggests a relationship but interfaces do not
- **WHEN** domain/role/morphology or interface-profile naming suggests a holder/attachment relationship but authored frames do not form a compatible capability pair
- **THEN** compatibility does not infer a relationship from classification, profile identity, naming, game purpose, or Collection membership

#### Scenario: Model exposes both socket and anchor interfaces
- **WHEN** a reusable modular model can host one child and attach as a child to another model
- **THEN** each declared interface is evaluated independently and the model is not forced into an exclusive legacy avatar/equipment kind

### Requirement: Legacy avatar and equipment interfaces remain compatible
Physical interfaces authored by the 25 legacy avatar/equipment assets SHALL survive their explicit migration to unified `model.*` identities. Existing `Equip.*`, `Mount`, `Grip.Primary`, `Grip.Secondary`, owned-hand references, and compatible concrete pair behavior SHALL remain valid unless an explicit interface redesign changes them.

#### Scenario: Legacy avatar and equipment are evaluated
- **WHEN** a migrated former avatar exposes its existing compatible `Equip.*` socket and a migrated former equipment model exposes its existing `Mount` anchor
- **THEN** compatibility continues to evaluate that concrete pair using the same authored socket-to-Mount physical contract under their new model identities

#### Scenario: Generalization is adopted
- **WHEN** a legacy avatar/equipment pair changes only kind, id/UnitRef, purpose classification, path, and profile metadata
- **THEN** its physical interface frames are preserved and compatibility evidence is re-keyed or regenerated rather than replaced by classification-only assumptions

### Requirement: Applicable pair evidence scales by current input identity
Each applicable attachment pair SHALL retain concrete repository-tracked compatibility evidence bound to current model/interface/provider inputs. Verification MAY reuse unchanged current pair evidence and SHALL NOT recompute or rewrite unrelated pair evidence solely because other catalog models were added.

#### Scenario: Unrelated static models are added
- **WHEN** new buildings, props, citizens, or creatures that do not change one attachment pair's authoritative inputs are published
- **THEN** that pair's current compatibility evidence remains valid and does not become stale merely because total catalog size increased

#### Scenario: Pair interface or geometry changes
- **WHEN** either side's applicable source, interface frame, pose authority, provider identity, or compatibility convention changes
- **THEN** that pair's evidence becomes stale until concrete compatibility is reevaluated under current inputs

#### Scenario: Health summarizes many passing pairs
- **WHEN** one model has many current passing compatibility records
- **THEN** generated health/catalog state may report a compact compatibility summary while each detailed pair evidence record remains separately addressable and derived

### Requirement: General models may own externally referenceable visual parts
A reusable v4 general model SHALL keep one canonical `Body` root while allowing additional rigid child parts whose presentation may be externally referenced without changing root placement or attachment authority.

#### Scenario: Humanoid owns rigid hand parts
- **WHEN** a v4 general humanoid exposes weapon-driven owned-part references for its left or right hand
- **THEN** it authors `Hand.Left` and/or `Hand.Right` as rigid descendants of `Body`
- **AND** each `Hand.*` contains only that side's hand geometry and its exact `Hand.*.Anchor`
- **AND** `Body` SHALL terminate at the torso and SHALL NOT contain lateral geometry that visually reads as an arm root or arm segment
- **AND** the torso SHALL terminate with a clear visual break before either independent `Hand.*`
- **AND** compatibility accepts the multipart model when `Body` remains the single root/placement and attachment-parent authority
- **AND** the hand parts remain inside the same stable model identity

#### Scenario: Body geometry implies an arm
- **WHEN** a weapon-capable humanoid uses `Hand.Left` or `Hand.Right` but its `Body` still contains lateral mass that can be read as the root or continuation of an arm
- **THEN** compatibility rejects that model as non-conforming to the canonical pure-hand humanoid convention
- **AND** moving or renaming the geometry inside `Body` does not make the model compliant while that arm reading remains

#### Scenario: Weapon-capable humanoid owns rigid upper-limb parts
- **WHEN** a v4 general humanoid uses `UpperLimb.Left` and/or `UpperLimb.Right` as weapon-driven owned parts
- **THEN** that partition is treated as obsolete for the canonical humanoid convention
- **AND** it SHALL be migrated to pure `Hand.Left` / `Hand.Right` parts before it is used as the standard for new weapon-capable humanoids

#### Scenario: Legacy avatar remains single-body
- **WHEN** an existing legacy `avatar` participates in reusable equipment compatibility
- **THEN** its existing single-rigid-`Body` contract remains valid and no owned-part migration is required

### Requirement: Parent sockets may declare optional owned-part references
A parent physical socket SHALL be allowed to declare zero or more gameplay-neutral owned-part references, each using an authored anchor on a root-owned part and an exact target socket on the selected attached child.

#### Scenario: Socket has no owned-part reference
- **WHEN** a parent socket declares no owned-part references
- **THEN** it remains a valid physical socket and attachment compatibility behaves exactly as ordinary socket-to-anchor composition

#### Scenario: Socket references one owned hand
- **WHEN** a hand-capable parent socket declares an owned-part anchor and exact child target socket
- **THEN** a compatible attached child may drive that root-owned part through the provider Composite reference contract
- **AND** the owned part remains in the root model rather than becoming another attached model

#### Scenario: Socket references two owned parts
- **WHEN** one parent socket declares two valid owned-part references such as two authored hand anchors
- **THEN** both references may target distinct exact sockets on the same attached child without creating another attachment identity

### Requirement: Owned-part references refine a compatible pair without becoming compatibility capabilities
Owned-part reference frames SHALL remain exact presentation constraints on an already capability-compatible parent/child pair and SHALL NOT create a new capability match, gameplay role, or pair-specific corrective transform.

#### Scenario: Capability-compatible child satisfies reference targets
- **WHEN** parent socket and child anchor match by existing capability/side rules and the child also exposes every exact target socket required by that parent socket
- **THEN** the pair is eligible for composed owned-part-reference proof

#### Scenario: Capability-compatible child lacks a reference target
- **WHEN** parent socket and child anchor match by existing capability/side rules but the child lacks an exact target socket declared by one or more owned-part references
- **THEN** the attachment pair remains compatible through the existing socket-to-anchor contract
- **AND** only owned-part references whose exact target sockets exist on that child are eligible for presentation
- **AND** no substitute target is inferred by name or semantics

#### Scenario: Similar model names imply a grip relationship
- **WHEN** a model, form, morphology, trait, Collection, or gameplay role appears semantically related to a referenced part
- **THEN** compatibility does not infer any owned-part reference unless the exact authored frames declare it

### Requirement: Owned-part reference topology remains acyclic
An owned-part reference SHALL only target an attachment whose own parent reference is independent from the referenced root-owned subtree, so reusable composition remains deterministic and cycle-free.

#### Scenario: Equipment attaches from stable Body socket
- **WHEN** equipment attaches through a `Body`-owned socket and a root-owned hand part references a socket on that equipment
- **THEN** compatibility accepts the direction `Body -> attachment -> referenced hand presentation`

#### Scenario: Attachment parent depends on referenced hand subtree
- **WHEN** the target attachment is itself parented through the same referenced part or one of that part's descendants
- **THEN** compatibility rejects the relationship instead of publishing a feedback cycle

### Requirement: Owned hand references are exact and binary
An active humanoid owned-hand reference SHALL place the referenced hand from its authored anchor onto the exact target grip. Hand reference lifetime SHALL be set/clear state, not a scalar blend, and SHALL remain independent from attachment-level `referenceInfluence`.

#### Scenario: Active hand reference follows exact grip
- **WHEN** a compatible attachment exposes the exact target socket for an active `Hand.*` reference
- **THEN** the referenced hand follows that exact target through the owned-part reference contract
- **AND** no per-hand or per-target influence scalar changes the result

#### Scenario: Hand reference is absent or cleared
- **WHEN** no satisfiable owned-hand reference is active for a hand
- **THEN** that `Hand.*` remains on its authored `Body` hierarchy
- **AND** no grip target is inferred from attachment type, model name, or nearby socket names

#### Scenario: Attachment temporarily releases from Body socket
- **WHEN** attached-model `referenceInfluence` reduces the attachment's contribution from its Body-owned attachment socket while a hand should remain with the humanoid
- **THEN** the hand-to-grip reference is cleared independently
- **AND** the hand remains on its authored Body hierarchy while the attachment follows its release basis or authored motion

#### Scenario: Attachment is re-gripped
- **WHEN** the attachment returns to a hold state and the exact authored grip target is available
- **THEN** the applicable hand-to-grip reference may be established again
- **AND** no per-hand blend channel is required for the transition

### Requirement: Hand-held grip targets define pure-hand presentation
A humanoid hand-slot convention SHALL map the slot-owning `Hand.*` part to exact target `Grip.Primary` on the selected hand-compatible attached model and MAY map the opposite `Hand.*` part to exact target `Grip.Secondary` on that same attachment.

#### Scenario: Right-hand slot holds one-handed equipment
- **WHEN** a compatible handheld model is attached through a right-hand parent socket and exposes `Grip.Primary` but no `Grip.Secondary`
- **THEN** `Hand.Right` is eligible to reference `Grip.Primary`
- **AND** `Hand.Left` remains in its authored root hierarchy
- **AND** the physical attachment still uses the existing parent socket to `Mount` contract

#### Scenario: Left-hand slot holds one-handed equipment
- **WHEN** a compatible handheld model is attached through a left-hand parent socket and exposes `Grip.Primary` but no `Grip.Secondary`
- **THEN** `Hand.Left` is eligible to reference `Grip.Primary`
- **AND** `Hand.Right` remains in its authored root hierarchy
- **AND** the physical attachment still uses the existing parent socket to `Mount` contract

#### Scenario: Attached equipment exposes secondary grip
- **WHEN** a hand parent socket declares local-primary and opposite-secondary owned-part references and the selected attachment exposes both `Grip.Primary` and `Grip.Secondary`
- **THEN** the slot-owning hand may reference `Grip.Primary`
- **AND** the opposite hand may reference `Grip.Secondary`
- **AND** both presentation references target the same physical attachment identity

#### Scenario: Attached equipment omits secondary grip
- **WHEN** a hand parent socket declares an opposite-hand reference to `Grip.Secondary` but the selected compatible attachment omits that exact target
- **THEN** the slot-owning `Grip.Primary` reference remains eligible for presentation
- **AND** the missing secondary reference is omitted under existing partial-target semantics
- **AND** attachment compatibility remains governed by the existing capability and side contract

#### Scenario: Equipment semantics suggest another hand target
- **WHEN** form, domain, role, classification, model name, interface profile, or nearby socket names appear to imply a primary or secondary grip
- **THEN** compatibility uses only exact authored `Grip.Primary` and `Grip.Secondary` targets declared by the holder reference contract
- **AND** no alternative grip target is inferred

### Requirement: Interface profiles define reusable physical contract expectations
An `interface.profile` SHALL identify a reusable physical-interface contract for models that adopt one. The profile MAY require named capabilities/frames, but concrete compatibility SHALL still be established only from the model's authored sockets, anchors, owned-part references, and exact target frames.

#### Scenario: Combat holder adopts handheld-holder profile
- **WHEN** a combat actor declares a handheld-holder interface profile
- **THEN** validation checks the authored holder frames required by that profile before the model can publish

#### Scenario: Profile names are compatible but frames are absent
- **WHEN** two models declare semantically related interface profiles but their authored socket/anchor frames do not form a compatible pair
- **THEN** compatibility does not infer or fabricate an attachment relationship

#### Scenario: Model has no interface profile
- **WHEN** a model has no reusable physical-interface contract
- **THEN** it may omit `interface.profile` and remains outside profile-driven attachment validation
