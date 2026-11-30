# Design

## Context

See `proposal.md` for motivation and the `runtime-model-reviewer` delta for required behavior.

The current reviewer has already been compacted into a flat Focus transport, but its runtime model remains specialized:

- `VoxelPreviewModel` stores `MountedEquipment`, `PrimaryWeaponChoices`, and `Holder`.
- Editor preparation has separate avatar/equipment/general-model branches, including hard-coded `Hand/Right`, `Equip.Hand.Right.0`, `Equip.Hand.Left.0`, and `Mount` behavior.
- `BuildGenericAttachments()` already proves the project can match parent sockets to child anchors generically, but it chooses only one child per socket, forbids repeated model ids, and stops after two attachments.
- `VoxelActorInstance` supports multiple independent children attached to sockets on one root model, but every attachment reference resolves from the actor root. It does not support a child attachment acting as another attachment's parent.
- The Tool already normalizes legacy avatar/equipment and future v4 models into the same `capability / side / frame` parent-socket and child-anchor projections.

The design therefore generalizes the reviewer at the prepared-catalog and transient-review-state layers without changing Store authoring or Hero.Voxel attachment topology.

## Goals / Non-Goals

**Goals:**
- Make model-defined root sockets the only composition authority visible to the reviewer.
- Precompute every compatible root-socket / child-model / child-anchor pairing once during preview preparation.
- Let every root socket hold an independent transient assignment, including empty.
- Permit repeated instances of the same child asset on different compatible sockets.
- Preserve the compact, single-layer Focus interaction model with generic `M/S/C/P` rows.
- Let Pose inspect either the root model or one assigned child instance without coupling playback between tracks.
- Preserve steady-state allocation discipline: no per-frame compatibility scans, choice construction, or text-structure rebuilding.

**Non-Goals:**
- No recursive child-of-child composition.
- No gameplay loadout, occupancy, primary/offhand, weapon, holder, inventory, or equipment-role semantics.
- No Store manifest/schema changes.
- No change to the normalized capability/side/frame compatibility policy.
- No Hero Studio actor hierarchy change.
- No Cartesian-product generation of full compositions.
- No implicit Android APK build.

## Decisions

### 1. Replace reviewer attachment special cases with prepared socket definitions

The generated preview catalog will represent root composition structurally:

```text
VoxelPreviewModel
  Id
  Assembly
  Animation
  Poses
  BakedTriangleCount
  RootSockets[]
      Frame
      Capability
      Side
      Choices[]
          ChildModelId
          ChildAnchorFrame
```

`MountedEquipment`, `PrimaryWeaponChoices`, `Holder`, and mounted/isolated review context cease to be reviewer composition authority.

Each choice identifies a model already present in the same preview catalog plus the exact compatible child anchor frame. It does not duplicate mesh or animation assets into every socket choice.

**Why:** the current preview plan already contains normalized interfaces and the catalog already owns all reviewable models. Referencing another catalog model avoids redundant serialized provider references and keeps one model identity/telemetry/pose source.

**Alternative considered:** keep `MountedEquipment` and rename Weapon to Attachment. Rejected because the shape still encodes one prepared composition rather than the complete socket possibility set.

### 2. Build socket choice sets from normalized interface projections

Editor preparation will process every valid parent socket on each root candidate in deterministic frame order. For each socket, it will inspect every reviewable model and every valid child anchor, adding a choice when:

- capability matches exactly; and
- sides are compatible under the existing Any/Left/Right/Center rule.

Choice identity is the pair:

```text
(ChildModelId, ChildAnchorFrame)
```

One child model may therefore appear multiple times for one socket when it exposes multiple compatible anchors.

The root model itself is not implicitly excluded as a child by semantic kind; only invalid physical/self-composition cases explicitly rejected by the existing provider/Store contract should be filtered. For this change, a root model SHALL NOT be offered as its own child instance to avoid trivial self-recursive composition at the single supported depth.

Choices are sorted by child model id, then child anchor frame. Empty is a runtime/UI selection and is not serialized as a fake model choice.

**Alternative considered:** derive compatibility in runtime from baked socket names. Rejected because runtime socket names do not carry the normalized capability/side semantics; the Tool plan is the existing authority.

### 3. Start each root model from an empty deterministic composition baseline

When a new root model is selected:

- structural target resets to Root;
- every root socket assignment resets to empty;
- root pose resets to its deterministic first planned pose where applicable;
- all row Auto modes remain user-owned and are not implicitly changed.

This makes the reviewer semantic-neutral and prevents a hidden policy from deciding that some compatible child is the model's default weapon/accessory/module.

**Alternative considered:** preserve today's deterministic avatar equipment pair or choose the first compatible child for every socket. Rejected because both create reviewer-owned loadout policy and can produce visually noisy fully populated models.

### 4. Represent transient review state per root socket instance

Runtime state will separate catalog topology from current composition:

```text
RootModelIndex
StructuralTarget        // Root or root-socket index
RootPoseIndex

SocketState[]
  ChoiceIndex           // 0 = empty, N = prepared choice N-1
  ChildPoseIndex
```

The same `ChildModelId` may be selected by multiple `SocketState` entries. Each assignment becomes a separate render instance and actor binding.

Replacing one socket assignment destroys/recreates only that child instance/binding where practical. If the current presenter architecture makes a whole-root rebuild simpler, the controller must restore unaffected instance pose/playback state and camera framing so the observable contract remains independent.

**Alternative considered:** store one global selected child model. Rejected because it cannot express simultaneous independent socket assignments.

### 5. Use one structural-target row instead of adding UI depth

The compact Focus deck becomes:

```text
M  <  root-model-id             2/336  >  A
S  <  Root or Socket.Frame       1/N   >  A
C  <  - or child@anchor          0/N   >  A
P  <  Pose.Name                        >  A

       G    O    R    F
```

The previous context tool (`M/I`) is removed because mounted/isolated context no longer exists.

`S` includes one reviewer-owned `Root` target followed by authored root sockets. `Root` is not serialized as a fake model socket; it is only the structural inspection target needed to switch Pose/telemetry back to the root without another window or target row.

- S = Root → C hidden; P/telemetry target root.
- S = socket + empty assignment → C visible; P hidden.
- S = socket + assigned child → C visible; P/telemetry target that child.

**Why:** this keeps root and child inspection directly reachable while preserving the user's one-level interaction preference.

### 6. Keep every compatible content pairing reachable without enumerating full loadouts

Content navigation operates on the selected root socket only. Other socket assignments remain unchanged.

This means the reviewer can manually build arbitrary root-level compositions, but automated review does not construct an explicit Cartesian-product table.

Automatic carry order is:

```text
Pose -> Content -> Socket -> Model
```

When Content wraps, Socket may advance if Auto. When Socket wraps, Model may advance if Auto. This is an iterator over review dimensions, not precomputed complete loadout combinations.

The root target naturally skips Content. Empty socket content naturally skips Pose.

### 7. Make Pose state instance-local

The presenter will expose the animation track for:

- the actor root when S = Root; or
- the binding owned by the selected root socket when it has assigned content.

Root and every assigned child keep independent pose/playback state. Navigating S does not reset tracks. Replacing one child resets only the new child's pose state to its deterministic initial state.

The current active-track assumption in `VoxelPreviewFocusPresenter` must therefore become a target lookup rather than a single fixed track selected at load time.

This aligns reviewer control with the existing Hero.Voxel rule that each model instance owns independent playback.

### 8. Always compose children through the root actor

Focus presentation will use one selected root model as `VoxelActorInstance.Root`. Every non-empty socket assignment attaches one child directly to that root using:

```text
root socket frame
x inverse child bind-anchor frame
```

No child socket is traversed or exposed for assignment.

If an assigned child declares its own parent sockets, those declarations remain visible only as metadata on that child model when it is later selected as a root model; they do not become descendants of the current composition.

**Why:** current Hero.Voxel `VoxelActorInstance.Attach()` resolves the parent socket from `_root`, so pretending the reviewer supports arbitrary trees would create a second composition engine and diverge from consumer runtime behavior.

### 9. Fit and telemetry distinguish composition from inspected instance

Camera Fit uses the current full root composition envelope.

Passive Size/VPU/Tris telemetry uses only the currently inspected model instance selected by S. Changing S changes telemetry target without fitting the camera. Changing C or P also preserves camera framing; only changing M auto-fits.

Spatial reference remains the shared canonical world reference. Its measurement/ruler source may follow the inspected instance where the existing reference contract requires focused metrics, but the grid/world axes never become child-local.

### 10. Remove semantic kind branching from Focus composition

`VoxelPreviewModelKind` may remain as catalog classification while legacy content still exists, but Focus composition must not branch on Avatar vs Equipment vs Model to decide how to attach or inspect content.

Editor preparation paths to remove or replace include:

- `BuildAvatarEquipment()`
- `BuildPrimaryWeaponChoices()`
- `BuildGenericAttachments()` as a sample picker
- `BuildGenericHolder()`
- hard-coded right/left hand and Mount construction

Presenter paths to converge include mounted-avatar, mounted-equipment, and isolated-equipment loading. All reviewable assets become valid root models; composition exists only when the selected root has assigned sockets.

### 11. Treat the compact-reviewer change as an implementation prerequisite and an archive-order dependency

`compact-reviewer-ux-and-loadout-inspection` is complete in code but still exists as an unarchived OpenSpec overlay. It introduced a weapon-specific added requirement that this change supersedes, but that requirement is not yet present in the base spec and therefore cannot be removed by this delta today.

Implementation may proceed against the current codebase. Before archival:

1. archive/sync `compact-reviewer-ux-and-loadout-inspection` first;
2. update this change's delta, if necessary, to explicitly remove the now-base weapon-specific requirement and rename any compact Weapon-only text-fitting requirement to Model/Socket/Content/Pose semantics;
3. re-run strict validation;
4. archive this generic change second.

This is specification reconciliation only; it must not restore weapon-specific runtime behavior.

## Risks / Trade-offs

- **[Large catalogs can create many prepared socket choices]** → Serialize only model-id/anchor identity per pairing, sort deterministically, and perform compatibility resolution once during preparation rather than runtime.
- **[One model can expose many compatible anchors and appear repeatedly in C]** → Display model id plus anchor when needed to disambiguate; preserve each pair as a distinct real possibility.
- **[Four transport rows can pressure portrait height]** → Keep C/P conditional, preserve single-line auto-fit behavior, and retain the 25% deck budget from the compact reviewer baseline.
- **[Replacing one child may tempt full actor rebuilds]** → Observable state contract requires unaffected pose/playback and camera state preservation; tests must catch accidental resets even if implementation rebuilds internally.
- **[Automatic review could accidentally become combinatorial]** → Navigation stores one state vector and advances one selected dimension with carry; it never materializes a list of complete compositions.
- **[Recursive model sockets are visible in source but unsupported in current actor topology]** → Explicitly treat attached children as leaves and prove no child socket appears in S.
- **[In-flight OpenSpec overlays can conflict at archive time]** → Enforce compact-first, generic-second archive reconciliation as a completion task.

## Migration Plan

1. Introduce generic prepared socket/choice data alongside current fields long enough to prove catalog equivalence for legacy Hand/Mount content.
2. Move navigation/state to root structural targets and per-socket assignments.
3. Converge Focus presentation on root + generic root attachments and migrate Pose targeting to model-instance tracks.
4. Replace W/context UI semantics with S/C while preserving the compact flat dock and text-fitting behavior.
5. Remove weapon/holder/mounted-context catalog and runtime branches after generic tests/proof cover legacy avatars/equipment and synthetic general models.
6. Rebuild the generated preview catalog through the normal preparation path.
7. Run runtime, Editor, real Focus Play Mode proof, strict OpenSpec validation, allocation checks, and no-APK verification.
8. Reconcile the completed compact OpenSpec overlay before archiving this change as described above.

Rollback can restore the previous preview catalog schema and compact weapon-specific reviewer code; Store authoring, baked provider assets, and publication state are unchanged by this migration.
