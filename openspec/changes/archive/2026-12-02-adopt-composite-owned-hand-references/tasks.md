# Tasks

## 1. Adopt the Composite-capable Hero Studio provider

- [x] 1.1 Fetch/rebaseline `Dependencies/hero-studio`, pin the reviewed Composite-capable Hero Studio revision, update `toolchain/hero-voxel.lock.yaml` with the exact revision/workflow fingerprint, and verify provider resolution plus submodule status report the same pinned commit.
- [x] 1.2 Migrate all voxel-store Preview/Capture uses of removed Actor-named public types to canonical `VoxelComposite*` / `VoxelModel*` APIs, and verify the affected Unity assemblies compile with no remaining `VoxelActorInstance`, `VoxelActorBindingId`, or removed resolved-clip references.
- [x] 1.3 Run the existing focused Preview/Reviewer/Capture Editor tests after the provider/API migration but before owned-part content changes; verify baseline socket assignment, pose playback, attachment reference influence, and empty-content behavior remain green and no APK/AAB is built.
- [x] 1.4 Split runtime provider identity from reusable pose-review authority in the provider lock, normalize both old nested and new flattened workflow package paths to one semantic workflow hash, and verify existing pose approvals remain current only when the explicit pose-authority revision is unchanged while a pose-authority revision change still stales them.

## 2. Add store-owned part-reference authoring and compatibility contracts

- [x] 2.1 Extend the asset-manifest contract with optional parent-socket `partReferences` entries containing `partAnchor` and `targetSocket`; add Tool contract/YAML tests proving omitted or empty lists remain backward-compatible and deterministic.
- [x] 2.2 Add validation/resolution for owned-part references: require declarations only on parent sockets, require the parent attachment socket on canonical `Body`, resolve each `partAnchor` to one direct non-root owned part, reject duplicate/blank/ambiguous frames, and verify focused positive/negative Tool tests.
- [x] 2.3 Extend normalized interface/health/catalog projections with resolved root-part, part-anchor, and target-socket identities while keeping source manifest/VoxelSpec authoritative; verify projection tests preserve sockets with zero references and do not invent gameplay semantics.
- [x] 2.4 Extend concrete compatibility-pair evaluation so existing capability/side matching remains authoritative and owned-part target sockets provide optional per-pair enrichment; verify tests cover one reference, multiple references, missing-target fallback without pair failure, ordinary zero-reference pairs, and no name-based fallback.
- [x] 2.5 Include owned-part declaration/target-frame inputs in compatibility evidence identity and the incremental authoring dependency closure; verify changing one referenced parent/child invalidates only its affected model/pair/preview closure rather than forcing full-store regeneration.
- [x] 2.6 Update `WORKFLOW.md` and relevant Store documentation to distinguish legacy single-`Body` avatars from v4 `Body`-root models with optional owned visual parts, document that empty sockets remain valid, and verify the documented relationship keeps attachment capability separate from owned-part reference targets.

## 3. Make pose authoring multipart-safe without changing pose semantics

- [x] 3.1 Relax `PoseGeometry.Resolve` from an exactly-one-part assumption to a canonical untransformed `Body` root with authored descendants, resolve `Body` by assembly authority rather than list position, and verify Tool tests accept a valid multipart humanoid while rejecting ambiguous/missing roots.
- [x] 3.2 Add complete-assembly occupied-bounds evaluation for pose adaptation and terminal-rest correction, update `AlignRestPlane` to use the sampled multipart assembly instead of `Parts.Single()`, and verify grounded/relative-rest tests cover child-part geometry.
- [x] 3.3 Preserve current pose-profile output as one generated track targeting `Body` with no synthetic hand tracks; verify equivalent single-part versus visually equivalent multipart fixtures keep the expected pose families/names and materially equivalent motion/grounding.
- [x] 3.4 Keep `ValidateRigidBodyAvatar` unchanged for legacy avatars, relax legacy single-part equipment validation from “exactly one socket” to “one authoritative `Mount` plus optional unique reference-target sockets,” and verify `Mount` remains the only attachment anchor while extra sockets create no compatibility capability.

## 4. Carry resolved references through preview and reviewer composition

- [x] 4.1 Extend Tool preview-plan and Unity preview-plan contracts with resolved owned-part references plus the child target-frame inventory needed to validate choices; verify JSON parsing, null/empty backward compatibility, and plan fingerprint changes when reference inputs change.
- [x] 4.2 Extend root-socket choice construction so every capability-compatible child remains available and each `VoxelPreviewSocketChoice` carries only the owned-part references whose exact target sockets exist on that child; verify empty sockets, full-reference choices, partial-reference fallback, and zero-reference legacy choices.
- [x] 4.3 Extend `VoxelPreviewCatalog` validation for resolved part-reference entries and malformed/stale identities while preserving existing models whose choices carry no references; verify Runtime tests reject blank/partial records and accept zero-reference content.
- [x] 4.4 Update the Focus presenter/socket-assignment path to establish every resolved root-part reference immediately after the normal Composite attachment and rely on Composite removal/replacement for cleanup; verify one-reference, two-reference, empty-assignment, detach, and compatible-content replacement tests with no mirrored hand/reference state.
- [x] 4.5 Update Grid/capture/comparison composition paths to use canonical Composite owned-part references where the Tool plan declares them; verify provider-backed tests show referenced parts follow final child sockets through reference-influence motion while unrelated root/attachment tracks remain independent.
- [x] 4.6 Update reviewer/preview documentation to state that referenced hands remain root-model parts, Socket/Content still controls only child assignments, and Hero Studio owns reference lifecycle; verify no new reusable voxel-store runtime API or nested reviewer hierarchy is documented or exposed.

## 5. Convert BoneSentinel01 and Sword02 as the pilot

- [x] 5.1 Refactor `BoneSentinel01` authoritative VoxelSpec so existing fist geometry becomes `Hand.Left` / `Hand.Right` child parts, add direct hand-anchor sockets, keep `Equip.Hand.Left.0` / `Equip.Hand.Right.0` parented to `Body`, declare optional hand part references in its manifest, and verify focused source/general-root/pose/compatibility validation passes.
- [x] 5.2 Add exact `Grip.Primary` to `Sword02` while preserving its stable id, single root, authoritative `Mount`, pose profile, and reference-influence animation; verify equipment validation and existing named-pose coverage remain green and `Grip.Primary` is not projected as another attachment capability.
- [x] 5.3 Regenerate only the pilot's affected generated geometry/animation, compatibility evidence, bake metadata, and preview closure; verify the diff contains no unrelated catalog-wide regeneration and the neutral unarmed BoneSentinel silhouette/placement remains acceptable after the part split.
- [x] 5.4 Run provider-attested pilot proof for unarmed fallback, right- and left-hand one-item composition, authored reference-release/return, detach restoration, and an explicitly empty hand socket; verify captured behavior uses the same root model identity and no pair-specific corrective transform.
- [x] 5.5 Run fallback pilot/fixture proof for a legacy Hand-compatible child without `Grip.Primary` and verify attachment remains valid with no owned-part reference applied while Sword02 still receives the exact hand reference; then refresh pilot compatibility/review/seal/publication evidence and verify focused asset status is current.

## 6. Cross-module verification

- [x] 6.1 Run the complete Tool test suite plus strict OpenSpec validation for `adopt-composite-owned-hand-references`; verify all selected tests are non-zero/passing and the four delta specs validate without warnings.
- [x] 6.2 Run the relevant Unity Editor suites covering preview-plan parsing, catalog validation, Focus socket/content composition, capture/comparison composition, baked multipart pose behavior, and provider Composite integration; verify all selected tests pass and no APK/AAB build step runs.
- [x] 6.3 Run final repository hygiene/diff review: verify Hero Studio gitlink and lock agree, no VoxelSpec/baked provider serialization or stable model-id migration was introduced, incremental outputs are scoped to the pilot, and the pre-existing `Preview/Unity/Assets/Preview/Runtime/UI/Tiny5Duo-Regular SDF.asset` modification remains untouched/uncommitted.

## Workflow follow-up

- Archive the change after implementation, visual review, and repository verification are complete.
- Publish the completed foundation before resuming `populate-dungeon-humanoid-wave` from task 4.3.
