# Design

## Context

See proposal.md - Why.

The store is currently pinned to Hero Studio `c7eeb1d7521707b0c33fbe632d836d0886d7bb73`. That revision has no Composite-owned root-part reference API. Hero Studio `8ff2a9b111458497438bcbdc79a4ab7180860285` publishes `VoxelCompositeInstance.SetRootPartReference/ClearRootPartReference` and the streamed/scene equivalents, and has removed the old `VoxelActorInstance`, `VoxelActorBindingId`, and `VoxelActorResolvedClip` public names still used by voxel-store preview code.

Hero.Voxel source already supports multipart assemblies and sockets. Voxel-store's v4 general-model root validator also already allows one canonical root plus descendants. The main local single-part blocker is pose authoring: `PoseGeometry.Resolve` requires exactly one part and `AlignRestPlane` assumes `compilation.Parts.Single()`. Legacy avatar/equipment validators separately enforce their historic rigid contracts.

The current preview plan projects parent sockets and child anchors, then Unity derives concrete socket choices. It has no representation for an owned root part that should reference a socket on the selected child. The reviewer already supports a root socket with zero child choices and an explicit empty assignment; that behavior must remain unchanged.

The active `populate-dungeon-humanoid-wave` is 2/40 complete and explicitly excludes Tool-contract changes, so this foundation should land before task 4.3 resumes.

## Goals / Non-Goals

**Goals:**

- Adopt the current Hero Studio Composite vocabulary and owned-part-reference capability without introducing a voxel-store runtime abstraction.
- Keep one stable model identity for a humanoid whose hands are authored as owned child parts.
- Keep `Body` as assembly origin, placement authority, pose-profile track target, and stable attachment-parent authority.
- Express optional cross-model visual references explicitly in store authoring data; do not infer them from part/socket/model names.
- Keep ordinary sockets, empty socket assignments, and legacy avatar/equipment assets valid.
- Preserve incremental authoring: changes to one model/reference pair invalidate only the affected model/pair/preview closure.
- Prove the contract with `BoneSentinel01 + Sword02` before later humanoid population adopts it.

**Non-Goals:**

- Splitting hands into separate `VoxelModelId` assets.
- Making all humanoids multipart or migrating `Assets/Avatars/**`.
- Adding arm/head/foot articulation, skeletal animation, inverse kinematics, or a general nested attachment graph.
- Giving `Grip.Primary`, hand side, weapon type, primary/offhand, attack, loadout, or inventory semantics to Hero Studio or voxel-store runtime code.
- Making reference-target sockets participate in capability matching.
- Changing Hero.Voxel VoxelSpec/baked serialization; existing part/socket primitives are sufficient.
- Building an APK.

## Decisions

### 1. Pin the exact provider revision before store adoption

Update `Dependencies/hero-studio` to the published Hero Studio revision `8ff2a9b111458497438bcbdc79a4ab7180860285` (or an explicitly reviewed descendant if upstream advances before apply), then update `toolchain/hero-voxel.lock.yaml` to that exact revision and current workflow fingerprint.

Migrate voxel-store preview/capture code to the provider's canonical public vocabulary:

- `VoxelActorInstance` -> `VoxelCompositeInstance`
- `VoxelActorBindingId` -> `VoxelCompositeBindingId`
- Actor-local resolved-clip types -> canonical `VoxelModel*` equivalents

This migration happens before authoring the pilot so compilation failures from the provider update are isolated from content/reference failures.

The provider lock carries two revision identities after this migration:

- `heroStudioRevision`: the exact checked-out provider/runtime revision used for build, preview, Composite behavior, and provider-backed proof;
- `poseAuthorityRevision`: the revision whose pose/compiler authority was visually reviewed for reusable pose approvals. It defaults to `heroStudioRevision` when omitted.

For this pin migration, pose-critical provider files (`VoxelSpecCompiler`, `VoxelCompiledPoseEvaluator`, `GeneratedAnimationManifest`, `VoxelSpec`, and `VoxelAnimationSampler`) are byte-identical between the old nested package revision and the new flattened revision. The only inspected pose-evaluator delta adds an opt-in external-bind branch and leaves ordinary authored-hierarchy evaluation unchanged. Therefore `poseAuthorityRevision` remains `c7eeb1d7521707b0c33fbe632d836d0886d7bb73` while `heroStudioRevision` advances to `8ff2a9b111458497438bcbdc79a4ab7180860285`.

The Hero.Voxel workflow hash remains semantic rather than path-sensitive. Both the old nested `Packages/hero.studio.voxel/hero.voxel` spelling and the flattened `Packages/hero.studio.voxel` spelling normalize to the same canonical path before hashing, preserving the already reviewed workflow authority for a path-only package move.

**Alternative considered:** keep the stale pin and copy/emulate owned-part following in voxel-store. Rejected because Hero Studio now owns this behavior and the preview specs explicitly forbid a duplicate runtime owner.

**Alternative considered:** mass-reseal references and mass-reapprove every reusable pose merely because the runtime provider commit changed. Rejected because the workflow change is path-only and the inspected pose-generation authority is unchanged; broad evidence churn would hide the real pilot diff and violate incremental authoring.

### 2. Store-owned part references live on a parent physical socket

Extend the store manifest interface shape conceptually as:

```yaml
interfaces:
  sockets:
    - capability: Hand
      side: Right
      frame: Equip.Hand.Right.0
      partReferences:
        - partAnchor: Hand.Right.Anchor
          targetSocket: Grip.Primary
```

`partReferences` is optional and defaults to empty. It is valid only on parent-socket interface declarations, not child-anchor declarations.

A source `partAnchor` is an existing Hero.Voxel socket parented directly to one non-root owned part. The store resolves and projects that parent part name; the manifest does not duplicate `rootPartName`. `targetSocket` is an exact socket name required on a concrete compatible child.

This gives the visual model definition all required authority while avoiding name inference.

**Alternative considered:** declare a separate hand model. Rejected because hand identity/style belongs to the humanoid model and would create extra asset identity, loading, compatibility, and authoring work.

**Alternative considered:** declare a new `Grip` compatibility capability. Rejected because the attachment pair is already selected by the existing capability/anchor contract; grip frames are presentation constraints, not another model-to-model compatibility relationship.

**Alternative considered:** attach reference metadata to each generated parent/child pair. Rejected because pair records are derived evidence; the reusable source intent belongs on the parent model's physical socket.

### 3. Attachment matching remains unchanged; part references refine concrete pairs

The existing compatibility flow remains:

```text
parent capability + side
        |
        v
child anchor capability + side
        |
        v
concrete attachment pair
```

Only after a concrete pair matches are the parent socket's owned-part references resolved as optional presentation enrichment:

```text
partAnchor -> resolve root-owned part
targetSocket -> apply only when that exact child source socket exists
```

A missing target never invalidates the attachment pair. Instead, that specific reference is omitted and the affected root-owned part remains on its authored hierarchy. The store does not search for similar names or infer a substitute target. This lets new reference-aware humanoids remain compatible with the existing equipment catalog while individual equipment adopts exact grip targets incrementally.

No separate child-manifest capability is required for `Grip.Primary`. The exact target remains a socket in authoritative child VoxelSpec source. Derived preview data projects the child's current target-frame inventory so each concrete choice carries only the satisfiable reference subset. The pair fingerprint still records missing target identities, so adding a target later invalidates only the affected pair/preview closure.

### 4. Body remains the stable parent side of the reference dependency

For this first contract, any parent interface that declares `partReferences` must be authored on the canonical `Body` root. The referenced part must be a non-root descendant with its own direct part-anchor socket.

Example:

```text
Body
+-- Equip.Hand.Right.0        (attachment parent socket)
+-- Hand.Right               (owned visual part)
    +-- Hand.Right.Anchor     (part anchor)

Body socket -> Sword.Mount
Hand.Right.Anchor -> Sword.Grip.Primary
```

The equipment attachment therefore never depends on the referenced hand subtree. This is stricter than the generic Hero Studio API but gives voxel-store a simple deterministic v1 rule and makes feedback cycles impossible by construction.

**Alternative considered:** permit reference-owning sockets anywhere outside the descendant subtree. Deferred because it requires ancestry-aware authoring policy without current catalog need.

### 5. Pose profiles continue to animate Body, while pose geometry evaluates the complete model

`model.humanoid-combat` and other current profiles remain unchanged. Generated model poses continue to emit one root track targeting `Body`; owned child parts do not gain synthetic tracks.

Relax `PoseGeometry.Resolve` from "one rigid part" to "one canonical untransformed `Body` root with valid authored descendants". Resolve `Body` by name/assembly origin rather than by `Parts[0]`.

For motion adaptation and terminal-grounding calculations, evaluate occupied bounds across the complete authored assembly at the sampled pose, not only `Body` voxels. This preserves the visual size/grounding intent after fist voxels move from `Body` into child hand parts and avoids making pose scale depend on an arbitrary part split.

**Alternative considered:** keep using only Body occupied bounds. Rejected because moving geometry into owned child parts would subtly change generated motion scale and collapse/rest calculations despite no intended silhouette change.

### 6. Legacy avatar/equipment rules remain isolated; legacy equipment may expose extra target sockets

Do not relax `ValidateRigidBodyAvatar`; it continues to protect legacy `avatar` content.

For legacy single-part equipment, change validation from "exactly one socket" to:

- exactly one authoritative attachment anchor matching `attachment.anchor == Mount`;
- `Mount` remains on the single root part and keeps existing bind-pivot rules;
- additional unique sockets are allowed as presentation reference targets;
- additional sockets do not automatically become child anchors or compatibility capabilities.

General v4 attachable models continue using their existing interface declarations and may expose exact target sockets anywhere valid in their source hierarchy.

### 7. Reference `RequiredParts` does not mirror technical owned-part partitioning

Keep the reference contract strict for what it declares: every `RequiredParts` id must exist and map to exactly one accepted Part Sheet, and the Composition/Product Target/fidelity package remains current authority for the complete assembled model. Stop requiring `RequiredParts` to equal every compiled rigid part.

For v4 general models, extra owned rigid descendants may therefore be introduced as presentation structure without fabricating separate visual-reference assets. BoneSentinel01 keeps `RequiredParts: [Body]`; its accepted full Composition Sheet and Product Target already cover the hands as part of the humanoid visual.

Generation validation changes from exact set equality to required-subset validation. Reference-package mapping remains exact against `RequiredParts`, so undeclared Part Sheets and missing declared sheets still fail.

**Alternative considered:** create separate hand Part Sheets solely because the runtime model now splits those voxels into rigid parts. Rejected because the split is presentation mechanics, not new visual design authority, and synthetic sheets would misrepresent evidence provenance.

### 7. Derived data carries resolved references; source remains authority

Extend the Tool projection used by health/preview with a resolved reference record containing:

- resolved root-owned part name;
- part-anchor frame;
- exact target-socket frame.

Parent interface projections carry zero or more such records. Preview-plan units also expose enough current child socket-frame inventory to reject choices that cannot satisfy a parent's references.

Unity does not infer `Hand.Right` from `Hand.Right.Anchor`; that resolution is already performed by the Tool from authoritative source hierarchy.

The runtime reviewer choice can therefore carry the final resolved reference list:

```text
VoxelPreviewSocketChoice
  ChildModelId
  ChildAnchorFrame
  PartReferences[]
    RootPartName
    RootPartAnchorFrame
    TargetSocketFrame
```

A choice list may still be empty.

**Alternative considered:** have Unity reopen/parse source manifests to resolve references. Rejected because preview runtime/editor contracts should consume the Tool plan rather than create a second source parser/authority.

### 8. Reviewer applies references immediately after the normal attachment

For each selected root-socket content choice:

1. spawn/acquire the child as today;
2. attach it through the existing parent socket + child anchor;
3. establish every resolved part reference on the same `VoxelCompositeInstance`;
4. preserve independent root and child model tracks.

On empty assignment or detach, use Composite removal. Hero Studio clears references targeting that binding, so owned parts fall back to authored hierarchy without mirrored reviewer state.

No new "Hand model" row or nested socket level is added. The hand remains visible as part of the selected root model; Socket/Content continues to select the child attachment.

### 9. BoneSentinel01 + Sword02 is the compatibility pilot

`BoneSentinel01`:

- remains `model.bone-sentinel-01`, `kind: model`, `assemblyOrigin: Body`;
- moves existing left/right fist geometry out of `Body` into `Hand.Left` and `Hand.Right` child parts;
- keeps `Equip.Hand.Left.0` and `Equip.Hand.Right.0` parented to `Body`;
- adds `Hand.Left.Anchor` and `Hand.Right.Anchor` directly on the corresponding owned parts;
- each hand parent interface declares its optional reference to `Grip.Primary`.

`Sword02`:

- retains its stable equipment id, single root part, `Mount` attachment anchor, pose profile, and reference-influence animation;
- adds exact `Grip.Primary` on the sword root at the authored grip frame;
- does not declare `Grip.Primary` as another compatibility capability.
- uses a model-local pose override for `Slash.DiagonalDown` that preserves the approved blade motion/name/family/loop contract but adds `referenceInfluence: 1 -> 0.15 -> 1`, giving the pilot one real release-and-return attack without changing the shared `equipment.blade` library.

The pilot must prove neutral/unarmed rendering is visually equivalent enough to the prior silhouette, right/left one-hand composition works, hand follows released weapon motion, hand returns continuously, detach restores authored hand placement, an empty socket remains valid, and missing target frames fail closed.

### 10. Incremental authoring remains pair-scoped

Provider revision/fingerprint changes invalidate provider-dependent derived bake/proof state as today. Source/manifest changes to one referenced parent or child invalidate that model and its concrete compatible pair evidence/preview closure.

Do not fall back to full-catalog work merely because part-reference metadata exists. Extend existing focused compatible-peer closure/fingerprints to include the new parent reference declaration and target-frame dependency.

## Risks / Trade-offs

- **Provider pin migration breaks preview compilation before content work starts** -> migrate all removed Actor-named APIs first and run focused Unity compile/tests before changing Tool/content contracts.
- **Full provider revision is broader than pose-review authority** -> persist an explicit pose-authority revision in the provider lock, default it to the runtime revision for old locks, and retain prior approvals only after verifying pose-critical provider authority is unchanged.
- **Package-path-only workflow edits stale catalog evidence** -> normalize both old nested and new flattened Hero.Voxel package paths to one canonical semantic workflow spelling before hashing.
- **Moving fist voxels into child parts changes generated body motion scale or collapse grounding** -> compute pose adaptation/rest bounds from the complete evaluated assembly and compare pilot generated trajectories before/after.
- **A broad equipment validator relaxation accidentally turns arbitrary sockets into attachment anchors** -> keep `Mount` as the only legacy attachment anchor and treat extra sockets as exact reference targets only.
- **Parent interface references make some previously capability-compatible children invalid for one socket** -> report the exact missing target frame and retain compatibility for sockets with no reference declarations.
- **Preview plan duplicates source authority** -> carry only Tool-resolved identities and current frame inventory; never parse names or source again in Unity.
- **Pilot source edits invalidate existing proof/evidence** -> regenerate only BoneSentinel01/Sword02 affected source, pair, preview, and visual evidence through the canonical pipeline.
- **Active humanoid population continues against old structure concurrently** -> finish and publish this foundation before resuming `populate-dungeon-humanoid-wave` task 4.3.
- **Unrelated dirty Unity font asset is accidentally captured** -> preserve `Preview/Unity/Assets/Preview/Runtime/UI/Tiny5Duo-Regular SDF.asset` outside all edits/commits.

## Migration Plan

1. Rebaseline/fetch Hero Studio and pin the reviewed Composite-capable revision; update the provider lock with actual runtime revision, semantic workflow fingerprint, and explicit reusable-pose authority revision.
2. Verify path-only workflow normalization and pose-critical provider equivalence preserve existing reference/pose evidence, then migrate voxel-store Preview/Capture code from removed Actor-named types to canonical Composite/Model APIs and restore green compilation/tests.
3. Add manifest/projection contracts and validation for optional parent-socket `partReferences`; extend pair evidence and incremental dependency fingerprints.
4. Relax pose authoring to canonical Body-root multipart models and make motion/rest bounds evaluate the complete assembly; retain legacy avatar rules.
5. Allow legacy equipment `Mount` plus additional exact reference-target sockets while preserving single-root attachment authority.
6. Extend preview-plan/runtime-catalog contracts and Grid/Focus/Capture composition to forward Tool-resolved references through Hero Studio Composite.
7. Convert BoneSentinel01/Sword02 as the pilot and regenerate only their affected derived/evidence state.
8. Run focused Tool, compatibility, preview, capture, and Unity Editor verification; then run the repository's normal full non-APK verification.
9. Only after this change is published, resume the dungeon-humanoid wave from task 4.3.

Rollback is source-compatible: reverting the pilot and optional manifest fields returns models to ordinary socket-to-Mount composition. The Hero Studio pin/API vocabulary migration should remain if the provider update is otherwise accepted; it is independent from whether a particular model uses owned-part references.
