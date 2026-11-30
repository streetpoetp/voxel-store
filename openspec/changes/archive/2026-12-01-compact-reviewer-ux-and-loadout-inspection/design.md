# Design

## Context

See `proposal.md` for motivation and the `runtime-model-reviewer` delta for observable behavior.

The current Focus UI uses two 48+ px navigation rows, a wrapped secondary-control group, and a common-control group. Navigation values use fixed font sizes with no fitting policy. Model identity is duplicated between the passive viewport status and the bottom deck. Autoplay state currently lives as two detached booleans in `VoxelPreviewFocusNavigation`.

The prepared catalog already owns the baked assembly/animation references needed by runtime review. Avatar models currently carry a deterministic pair of mounted equipment, while authored preview-plan interface contracts provide the compatibility information needed to derive a larger primary-hand choice set. The Editor assembly already references Hero.Voxel.Editor, whose assembly metrics count triangle-topology indices without materializing index arrays.

## Goals / Non-Goals

**Goals:**
- Make Focus mode a thin single-layer transport dock that preserves most of the screen for the 3D subject.
- Give Model, Pose, and applicable Weapon a consistent one-line transport-row grammar with local Manual/Auto state.
- Make automatic review deterministic and composable without parallel independent timers.
- Keep long identities readable without vertical growth or per-frame text-fitting work.
- Surface focused baked geometry triangle count with the same focused-asset semantics as Size/VPU.
- Switch avatar primary-hand equipment using existing compatibility authority and transient reviewer state.
- Keep runtime review hot paths allocation-free under steady-state playback.

**Non-Goals:**
- No popup selectors, dialogs, nested navigation, or separate settings window.
- No Store authoring, compatibility, bake-format, publication, or seal changes.
- No changes to Hero Camera interaction semantics.
- No generalized game loadout/equipment system; this is transient reviewer composition only.
- No implicit Android build.

## Decisions

### 1. Use one fixed flat transport grammar for Focus mode

Focus UXML will use three possible navigator rows plus one compact tool strip:

```text
M  <  avatar.foundation-guard-01  2/25  >  A
P  <  Death.V1                         >  A
W  <  equipment.axe-03                 >  -

       G    M    O    R    F
```

Each row has fixed-width key, previous, optional index, next, and mode cells. Only the center value consumes flexible width. Pose is hidden for static subjects; Weapon is hidden when the focused subject is not an avatar with meaningful compatible choices.

The tool strip stays directly visible and one layer deep:
- `G`: return to Grid;
- context: `M` / `I` when mounted/isolated is applicable;
- projection: `O` / `P`;
- `R`: Reference state;
- `F`: Fit.

Stateful controls use visual selected/active treatment rather than longer labels. Controls keep usable hit regions even though their visible text is one character.

**Alternative considered:** move tools into a `...` popup. Rejected because the reviewer must remain single-layer and directly operable.

### 2. Remove duplicate identity from the passive Focus HUD

The Focus HUD will stop repeating the model id and model position. It will retain only compact passive review telemetry and the existing compass/reference presentation. The focused telemetry is expressed in one compact line where width allows:

```text
1.5x1.75x0.63u · VPU 8 · 1,248 tris
```

The transport Model row becomes the sole visible model-identity owner in Focus mode.

Grid status remains mode-appropriate and is not forced into the Focus transport structure.

### 3. Fit only the flexible value text, and only on invalidation

Create a small runtime text-fitting helper used by the Model, Pose, and Weapon value labels. It will:
- keep the label single-line;
- start at the preferred font size;
- reduce through a bounded readable range until the rendered text fits;
- use ellipsis only after the minimum size is reached;
- never resize the fixed neighboring controls.

Fitting is invalidated by:
1. value text change;
2. value-field geometry change caused by panel width, orientation, or safe-area changes.

It is not evaluated every `Update()`. The helper caches the last text/available width and performs no work when neither changed.

**Alternative considered:** rely only on USS overflow/ellipsis. Rejected because long catalog ids would lose too much identity while unused vertical space is not the problem; bounded shrink preserves more useful text without increasing dock height.

### 4. Serialize focused baked triangle count into the generated runtime catalog

Add a baked triangle-count field to `VoxelPreviewModel`. During Editor preparation, calculate it from the model's baked `VoxelAssemblyAsset` using the existing Hero.Voxel assembly metrics semantics: sum triangle-topology submesh index counts divided by three.

The runtime HUD reads the serialized value directly. It does not call Editor code, enumerate mesh indices, or allocate runtime index arrays.

Triangle telemetry follows the existing focused-asset rule:
- avatar count = avatar assembly only;
- equipment count = equipment assembly only, even when mounted on a holder;
- mounted weapon choices do not change the focused avatar's triangle count.

**Alternative considered:** count the live composed render instances. Rejected because Size/VPU already describe the focused asset rather than the composition, and composition totals would change when switching weapons.

### 5. Prepare compatible primary-hand weapon choices in Editor, not runtime

Extend avatar preview-model data with an ordered array of compatible primary-hand equipment bindings. Reuse the existing mounted-equipment binding shape (id, parent socket, child anchor, assembly, animation) rather than inventing reviewer-only weapon metadata.

Preparation derives choices from the avatar's authored Right Hand parent interface and each equipment unit's authored child anchors using the existing interface-matching rules. Choices are ordered deterministically by existing catalog/model identity rules. No weapon ids are hard-coded.

The existing deterministic right-hand mounted equipment remains the default selected choice. Existing deterministic left/offhand composition remains the default offhand policy.

**Alternative considered:** scan all equipment in runtime and infer compatibility from baked sockets. Rejected because the preview plan already carries the authoritative capability/side/frame contract, and runtime catalog data should be ready to consume without reconstructing authoring policy.

### 6. Make weapon selection transient controller/navigation state

Extend Focus navigation state with:
- current weapon index for the current model;
- Model, Pose, and Weapon Manual/Auto modes;
- per-model pose/weapon counts needed for deterministic wrapping.

Add `WeaponChanged` to the navigation result so the controller can rebuild only the Focus composition path required by a weapon change while preserving camera framing. Model changes keep current behavior and auto-fit; pose changes keep current behavior and preserve framing.

When a model changes, navigation resets to that model's first pose and deterministic default primary weapon. This matches the current model-change reset behavior and gives each model a reproducible review start.

### 7. Use one carry-based auto-review clock instead of three independent timers

Automatic review behaves like an odometer over only the rows that are in Auto mode:

```text
Pose (inner) -> Weapon -> Model (outer)
```

The innermost enabled Auto row owns the active dwell/completion clock.

- If Pose is Auto, its existing loop/non-loop timing decides when to advance.
- If Pose is Manual and Weapon is Auto, a stable review hold interval advances Weapon.
- If Pose/Weapon are Manual and Model is Auto, the same stable review hold interval advances Model.
- When an Auto row wraps, progression carries to the next enabled outer Auto row.
- Manual rows hold their selection while an inner Auto row cycles.
- Manual previous/next on an Auto row applies immediately, resets the active cycle clock, and leaves the row in Auto.

This avoids races such as Model and Weapon timers firing in the same frame and makes the sequence deterministic for proof/capture.

### 8. Rebuild avatar composition for weapon changes without implicit Fit

The Focus presenter will accept the selected primary-hand binding when loading an avatar. It continues to instantiate the avatar through the existing actor path and uses authored socket/anchor composition.

A weapon-only selection change rebuilds the subject composition and spatial-reference envelope as needed but does not call camera Fit. This keeps A/B weapon comparison visually stable. Explicit Fit remains available from `F`.

The current pose name is reselected after the rebuild when the avatar still exposes that pose, which is expected because weapon switching does not change the avatar's planned pose list.

### 9. Keep the compact layout safe-area aware without making height text-dependent

Use compact fixed row heights and compact padding rather than allowing wrapping. The runtime safe-area updater still owns root insets, but the deck's height ceiling drops from the current 40% contract to 25% and should normally be substantially below that ceiling.

The expected portrait density is approximately:
- navigator row: 30-32 logical px;
- tool strip: 26-28 logical px;
- compact outer padding: 4-6 logical px.

This is a target, not a second resolution-specific interaction model.

## Risks / Trade-offs

- **[Single-character tools are less self-describing]** → Keep stable positions, clear active-state styling, accessibility/tooltip text where UI Toolkit supports it, and preserve the full semantic names in code/tests.
- **[Very long ids can still reach ellipsis on narrow devices]** → Shrink through a readable range first and reserve fixed control widths so transport actions never jump.
- **[Primary weapon can materially change composition bounds]** → Preserve camera framing for comparison and leave explicit Fit one tap away.
- **[Prepared weapon-choice arrays enlarge the generated catalog]** → Store only compatible binding references already needed for preview; no duplicated mesh/animation data is created.
- **[Auto traversal becomes more stateful]** → Keep one clock and one deterministic carry algorithm; cover mixed Manual/Auto combinations with pure navigation tests.
- **[Dynamic Tiny5 text may trigger layout churn if fitting is naive]** → Refit only on text/geometry invalidation, avoid per-frame callbacks, and cache the last fitted inputs.

## Migration Plan

No authored content migration is required.

1. Extend generated preview catalog data and preparation, then rebuild the derived catalog.
2. Extend navigation/presenter behavior while retaining deterministic defaults.
3. Replace Focus UXML/USS and UI binding with the compact transport deck.
4. Update runtime/editor/proof tests and validate portrait/landscape safe-area behavior.

Rollback is code/catalog regeneration only; Store YAML, baked source assets, and publication state are unchanged.
