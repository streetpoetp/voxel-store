# Design

## Context

See proposal.md for motivation. The current preview project is intentionally Editor-centric: publication discovery, baking, grid construction, capture orchestration, and tests live under `Preview/Unity/Assets/Preview/Editor*`; `VoxelStore.Preview.Editor` is Editor-only. The canonical grid already realizes baked content directly through Hero.Voxel `VoxelRenderWorld`, `VoxelActorInstance`, and `VoxelModelAnimationTrack`, then delegates interactive playback to Hero Studio's runtime Inspector.

The current embedded Hero Studio package comes from `Dependencies/hero-studio` at `f4e3ef31`; the published reusable `OrbitCameraControl` is available at `dd4993e3`. The current Hero.Voxel lock and existing proof evidence are revision-stamped, so provider adoption must not silently invalidate or relabel Store evidence.

## Goals / Non-Goals

**Goals:**

- Add one focused, portrait-style reviewer that runs from the same runtime code in Editor Play Mode and Player.
- Keep runtime code free of `UnityEditor` / `AssetDatabase` dependencies.
- Use exact current Tool-planned model/clip metadata prepared by Editor code, not runtime discovery or duplicated candidate resolution.
- Use Hero Studio render/Actor/model-track APIs directly.
- Use Hero Camera `OrbitCameraControl` directly for all camera mechanics.
- Keep the existing canonical grid, provider Runtime Inspector, and registered capture proof unchanged.
- Package only derived review data/assets into the runtime reviewer.
- Make Android buildability explicit without making APK generation an ordinary workflow side effect.

**Non-Goals:**

- A reusable voxel-store game runtime API.
- Replacing Hero Studio runtime inspection or the canonical all-model grid.
- New animation semantics, clip-name inference, candidate resolution, socket rules, or model transforms.
- Store publication/proof approval from reviewer state.
- Gameplay input, combat, inventory, loadout, or simulation behavior.
- Implicit APK construction during Apply/refresh/capture unless separately requested.

## Decisions

### 1. Add a private review runtime assembly, not a reusable voxel runtime layer

Create a small `VoxelStore.Preview.Runtime` assembly under `Preview/Unity/Assets/Preview/Runtime/`. It exists only to host the focused review application.

It may own:
- current model index;
- current clip index;
- autoplay toggles/timers;
- current review context (Mounted / Isolated where applicable);
- UI bindings;
- camera composition;
- lifetime of the current review subject.

It must not expose a general model/presenter/pool/streaming API to consumers. Rendering, Actor composition, animation tracks, attachment transforms, reference influence, and bounds remain Hero Studio-owned.

**Alternative considered:** extend the existing Editor assembly. Rejected because Android Player cannot compile or execute Editor-only code.

**Alternative considered:** create a new reusable voxel-store presentation layer. Rejected because the repository already removed that duplicated ownership and the reviewer only needs application-local review state.

### 2. Editor preparation produces one derived runtime review catalog

Runtime cannot use `AssetDatabase`, Store paths, or Tool processes. Editor preparation therefore creates a derived catalog under ignored preview output, for example:

```text
Assets/__VoxelStorePreview/Reviewer/
  RuntimeModelReviewerCatalog.asset
  ... existing baked assemblies/animations remain under Baked/**
```

The catalog contains only serialized runtime-ready references and review metadata:

```text
ReviewerCatalog
  Models[]
    id
    kind
    assembly asset reference
    animation asset reference
    planned clips[] { exact name, loop flag }
    deterministic mounted equipment references/sockets (avatar only)
```

The Editor builder derives this from the same `PreviewPlanContract` + current baked assets used by ordinary preview. It does not copy source YAML or invent clip inventory.

The catalog is derived/disposable and never becomes publication authority.

### 3. One authored reviewer shell scene hosts runtime UI/camera/bootstrap only

Add a reviewer shell scene separate from `VoxelStorePreview.unity`, for example:

```text
Assets/Preview/RuntimeModelReviewer.unity
```

The scene contains only stable review infrastructure:
- Camera;
- `UIDocument`;
- `OrbitCameraControl`;
- reviewer bootstrap/controller;
- lighting/render-pipeline essentials.

No model is serialized into the scene. The runtime controller loads the prepared catalog and realizes the selected subject dynamically.

The existing canonical grid shell and Play Mode orchestration remain untouched.

### 4. Reviewer realizes subjects directly through Hero Studio

For an avatar:
- spawn root assembly/animation via `VoxelRenderWorld`;
- wrap root with `VoxelActorInstance`;
- attach deterministic mounted equipment through authored `Equip.* -> Mount`;
- retain root/attachment `VoxelModelAnimationTrack` handles;
- refresh Actor after track advancement.

For standalone equipment:
- spawn one `VoxelRenderInstance`;
- create/use its canonical `VoxelModelAnimationTrack`.

No hierarchy selection hosts, colliders, correction transforms, runtime wrappers, or mirrored animation assets are created.

### 5. Exact Tool-planned clip order drives manual and autoplay navigation

The catalog carries exact planned clips and loop flags from `PreviewPlanContract`. Runtime never derives semantic families from names.

Manual clip navigation selects the exact next/previous catalog clip.

Autoplay:
- looping clip: `Play` / `Advance` until approximately two clip durations/cycles have elapsed;
- non-looping clip: play once to terminal state, hold ~0.4 s, then advance;
- when the last clip completes:
  - `Auto Next Model = false`: remain on the current model and continue/settle according to reviewer state;
  - `Auto Next Model = true`: select the next model and reset clip sequencing.

User camera manipulation does not stop or reset autoplay.

### 6. Model change and clip change have different camera policy

On model change:
1. realize/reset the new subject;
2. determine its review envelope;
3. set camera focus and `Fit`.

On clip change:
- preserve camera focus/orbit/projection/framing;
- only change provider track selection/playback.

Manual Fit/double-tap:
- compute/refit the current motion envelope.

For implementation simplicity and stability, the prepared/runtime subject may compute the motion envelope by sampling the selected clip at bounded representative phases and unioning provider world bounds. This is reviewer-only framing evidence, not animation proof authority.

### 7. Hero Camera owns pointer semantics and projection behavior

The reviewer scene uses the published Hero Camera `OrbitCameraControl` with `UIDocument`.

The reviewer does not:
- subscribe to raw UI Toolkit pointer events for camera movement;
- implement orbit/pan/pinch/wheel math;
- rotate the model to fake camera orbit.

Projection controls call Hero Camera's orthographic/perspective operation. Framing preservation and gesture topology remain provider behavior.

Reviewer UI may invoke camera-semantic commands such as Fit or projection selection.

### 8. UI Toolkit owns the complete reviewer HUD

Use one UXML/USS surface for both Editor Play Mode and Player.

Minimum controls:

```text
[Model <]  model identity  [Model >]
[Clip  <]  clip identity   [Clip  >]

[Autoplay Clips] [Auto Next Model]
[Perspective | Orthographic]
[Fit]
[Mounted | Isolated]   (when equipment context applies)
```

Desktop shortcuts:
- ↑ / ↓ = previous / next model;
- ← / → = previous / next clip.

Touch requires no keyboard and can access all required actions through UI Toolkit controls.

Double-tap on the non-UI review viewport invokes Fit. Camera gestures continue through Hero Camera's normalized input surface behind UI controls.

### 9. Provider adoption is separated from voxel-proof identity

Apply must first fetch/inspect the published Hero Studio provider and compare the lock-declared Hero.Voxel contract inputs between the current provider snapshot and the target snapshot containing `OrbitCameraControl`.

If all Hero.Voxel files/fingerprints that define current Store generation/proof semantics are unchanged:
- adopt the newer complete `Dependencies/hero-studio` package snapshot for Unity;
- preserve existing Hero.Voxel proof/approval evidence and its declared voxel contract identity;
- record the additive camera capability as reviewer integration evidence rather than rewriting Store proof provenance.

If the Hero.Voxel contract is not equivalent:
- stop treating this as a camera-only dependency adoption;
- advance the lock through the existing provider-upgrade/proof workflow and refresh affected evidence before claiming Store health.

Do not bulk rewrite proof JSON merely because the full repository commit advanced for unrelated camera code.

### 10. Editor owns preparation, launch, and optional build entry points

Editor code remains responsible for:
- current Store plan discovery;
- baking;
- catalog generation;
- opening the reviewer shell;
- entering Play Mode;
- optional Player build preparation.

Add an explicit menu/command such as:
- `Voxel Store/Open Model Reviewer`;
- optional explicit reviewer build command/tool for Android.

Ordinary `Voxel Store/Refresh Preview Grid`, Tool verification, and `capture-game-view.ps1` do not trigger a Player/APK build.

### 11. Tests split runtime behavior from Editor preparation

Runtime tests should cover:
- deterministic model/clip navigation;
- autoplay transition timing;
- independent autoplay toggles;
- camera-reset policy signals (model vs clip);
- Mounted/Isolated state;
- catalog validation;
- no Editor references.

Editor tests should cover:
- catalog generation from current plan/baked assets;
- exact clip/loop propagation;
- deterministic mounted equipment entries;
- reviewer launch preparation;
- provider dependency availability;
- existing grid/capture behavior unchanged.

Play Mode proof should exercise the real scene/controller with at least avatar + equipment, perspective/orthographic switch, manual camera interaction, model/clip navigation, and autoplay.

Android build/run proof is optional and executed only when explicitly requested; buildability can otherwise be verified by runtime assembly/platform constraints and Unity compilation.

## Risks / Trade-offs

- **Provider commit advances while Store evidence is stamped to an older revision** → compare the actual lock-owned Hero.Voxel contract before changing proof identity; never relabel evidence by assumption.
- **Runtime catalog becomes a second authority** → keep it generated under ignored preview output, reference exact baked assets/planned clips, and rebuild it from current Editor plan.
- **Autoplay timing drifts from authored durations** → use provider selected-clip duration/phase state where available and test transitions with bounded tolerances.
- **UI intercepts camera input** → retain Hero Camera's UI Toolkit input-surface layering so controls consume their events and only the remaining viewport drives camera gestures.
- **Mounted equipment can expand bounds during animation** → Fit uses a bounded sampled motion envelope of the complete current subject.
- **Reviewer runtime begins to resemble production game code** → keep assembly private to Preview, no reusable public API, no gameplay semantics, and no consumer package export.

## Migration Plan

1. Verify the target Hero Studio snapshot containing `OrbitCameraControl` and compare lock-owned Hero.Voxel contract files/fingerprints against the current provider.
2. Adopt the provider snapshot only under the equivalence rule above; otherwise use the existing provider-upgrade/proof path first.
3. Add runtime reviewer assembly/catalog/controller/UI and the reviewer shell scene.
4. Add Editor catalog preparation and Play Mode launcher while leaving the existing grid/capture orchestration unchanged.
5. Add runtime + Editor + Play Mode tests.
6. Update preview workflow/docs/specs after proof.
7. Keep Android APK build as an explicit later verification action unless the user asks for it during Apply.

Rollback removes the additive reviewer scene/runtime/editor preparation and returns the provider dependency snapshot if it was changed solely for this feature; existing grid/capture proof remains intact.
