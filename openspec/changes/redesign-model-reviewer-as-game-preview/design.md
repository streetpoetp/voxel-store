# Design

## Context

See `proposal.md` for motivation and `specs/runtime-model-reviewer/spec.md` for observable behavior.

The current reviewer already uses the production Hero.Voxel/Hero.Render runtime path. Its opaque voxel shaders are URP-lit, sample the main-light shadow map, include `ShadowCaster` passes, and the default `VoxelRenderProfile` enables dynamic/static shadow casting and receiving. The Preview URP asset supports main-light shadows. No provider change is required.

The missing game-preview behavior is local to the reviewer shell:

- the generated directional light currently has shadows disabled,
- the existing checkerboard/reference surface is intentionally transparent/unlit and therefore is not a real shadow-receiving game ground,
- actionable UI is split between a top toolbar and bottom transport panel,
- the existing spatial-reference change is complete but not yet archived and is treated as the baseline for this design.

## Goals / Non-Goals

**Goals:**

- Make the reviewer viewport read like a simple real game scene with stable lighting, ground contact, and model shadows.
- Preserve repeatability: reviewing two models under the same camera/lighting should make visual differences attributable to the assets rather than reviewer state.
- Separate game-stage presentation from optional measurement/reference visualization.
- Make the visible reviewer controls mobile-first by concentrating every explicit action in the bottom interaction area.
- Keep existing model/clip navigation, autoplay, context, projection, Fit, camera gestures, spatial-reference, Play Mode, and Android semantics intact.

**Non-Goals:**

- Do not add a lighting editor, freeform light rotation/intensity controls, environment presets, post-processing controls, or game-specific art direction.
- Do not modify Hero Studio, Hero.Render, Hero.Voxel shaders, render profiles, or camera APIs unless implementation proves the existing contracts insufficient.
- Do not turn the reference grid into the game ground or make Reference visibility affect lighting/shadows.
- Do not add swipe model/clip navigation; existing explicit navigation remains authoritative.
- Do not change Store source/publication/proof authority or the canonical multi-model preview grid.

## Decisions

### 1. Add a reviewer-owned game stage and reuse Hero rendering unchanged

Add one reviewer runtime stage surface, conceptually `RuntimeReviewerGameStage`, owned by Voxel Store. It owns:

- a matte ground plane at canonical world `Y=0`,
- a stable reviewer directional key-light configuration,
- stage extent/material lifetime,
- no model, animation, camera, or Store authority.

Hero.Voxel continues to submit the subject through `VoxelRenderWorld`; the stage never duplicates voxel geometry or creates a parallel model renderer.

**Why:** the provider already has real URP lighting and shadow passes. The missing behavior is a reviewer environment, not a rendering-foundation capability.

**Alternative considered:** add a Hero Studio “preview lighting” module. Rejected because consumer games will have their own lighting/environment policy, while this stage exists specifically to make Voxel Store review consistent.

### 2. Use a separate opaque shadow-receiving ground beneath the reference overlay

The game ground and spatial reference are separate layers:

1. semantic game ground at `Y=0`, opaque/matte, receives the main-light shadow,
2. existing reference checker/grid/ruler/axes at the same semantic plane with a tiny render offset, unlit and optional.

Turning Reference off hides only reference geometry/readouts. It never hides the stage ground, light, or shadow.

The ground uses a reviewer-owned URP-compatible material/shader explicitly included by the scene/runtime shell so Player builds cannot lose it through shader stripping. It receives shadows but does not need to cast them.

**Why:** the current reference shader is intentionally transparent/unlit with `ZWrite Off`; changing it into a lit floor would couple measurement visibility to game presentation and make the Reference toggle change the scene itself.

**Alternative considered:** convert the checkerboard material into a lit shadow receiver. Rejected because “Reference off” would then remove either the floor or the shadow, violating the desired interaction model.

### 3. Use one fixed hard-shadow directional key light

Keep one world-fixed directional key light, generated with the reviewer shell, with:

- stable rotation across all models,
- stable color/intensity,
- `LightShadows.Hard`,
- main-light shadows enabled through the existing Preview URP asset,
- no runtime user controls.

Retain a neutral ambient contribution so unlit-facing voxel faces remain legible, but keep the directional contribution strong enough for form and ground contact to read clearly.

Do not enable soft shadows as part of this change. The current Preview URP asset has soft shadows disabled; hard shadows are deterministic, voxel-friendly, and closer to a low-cost mobile-game baseline.

**Alternative considered:** multiple fill/rim lights. Rejected for now because they make comparison less neutral and add complexity before the one-light game-preview baseline is proven.

### 4. Stage extent follows model/context load but never animation

The ground extent is presentation-only and is recomputed only when model/context review state changes. It uses the same kind of stable planar envelope policy as the spatial reference:

- large enough to contain the current review envelope plus visible shadow travel/margin,
- minimum useful stage size,
- centered on the canonical model origin,
- unchanged by clip navigation/autoplay.

The stage ground and light are excluded from all camera Fit calculations.

The stage does not depend on `ReferenceVisible` or the spatial-reference mesh existing; it may reuse shared extent math, but not reference visibility/state.

### 5. Make the top/center a passive game viewport

The upper and central screen contain only:

- rendered model/stage/shadow,
- passive model identity/position,
- passive size/VPU/facing readout,
- passive orientation compass/reference labels when Reference is enabled.

No `Button`, `Toggle`, or other explicit action control is placed in the top/center HUD.

Viewport pointer/touch input remains owned by Hero Camera. Passive overlay elements use non-picking behavior so they do not steal orbit/pan/zoom gestures.

**Why:** the reviewer’s primary task is visual judgment. Mixing controls into the upper viewport reduces usable model space and creates a desktop-editor feel on mobile.

### 6. Replace transport controls with two semantic bottom navigation rows

The bottom deck starts with two high-priority rows:

```text
[ < ]       Current Model / N of Total       [ > ]
[ < ]             Current Clip               [ > ]
```

The center of each row is state, not a navigation action. The left/right buttons are the only row actions.

The model row calls existing previous/next model behavior and retains auto-fit. The clip row calls existing previous/next clip behavior and preserves camera framing.

Keyboard mappings remain unchanged:

- Up/Down: model,
- Left/Right: clip.

**Alternative considered:** horizontal swipe gestures. Rejected because they would compete with camera orbit gestures in the viewport and weaken explicit/deterministic navigation.

### 7. Put all secondary reviewer actions below navigation

Below the two navigation rows, use compact bottom-deck controls for:

- Mounted / Isolated,
- Orthographic / Perspective,
- Reference,
- Fit,
- Autoplay Clips,
- Auto Next Model.

The exact visual grouping may wrap responsively, but all remain inside the bottom interaction deck. The deck is the only visible actionable UI surface.

Remove the permanent gesture-help sentence from the normal reviewer HUD. Documentation can continue to explain gestures; the viewport itself should remain visually quiet.

### 8. Make the bottom deck responsive and safe-area aware

The bottom interaction deck is anchored to the bottom of the UI root and applies the runtime bottom safe-area inset derived from `Screen.safeArea`.

Design priorities:

- portrait/mobile first,
- large enough previous/next targets for touch,
- secondary chips/toggles may wrap before primary navigation rows shrink,
- the deck may grow upward when needed but never moves actions to the top viewport,
- desktop uses the same hierarchy rather than a separate desktop toolbar.

The deck should occupy only the space required by its content; it is not a fixed percentage of the screen. The remaining viewport is automatically the game interaction/viewing area.

### 9. Keep stage state independent from review state mutations

Changing lighting/stage is not a user action in this design. Model/clip/context/projection/reference/autoplay operations must not modify:

- directional-light rotation/color/intensity/shadow mode,
- ground material,
- world `Y=0` stage origin.

Changing Reference only changes inspection overlay visibility. Changing projection changes only camera projection. Changing model/context may resize the ground but not restyle/reorient the stage.

### 10. Prove shadows as a rendering contract, not just serialized settings

Validation should cover both configuration and actual visual effect:

- scene/runtime light has hard shadows enabled,
- voxel render profile/runtime manager is configured to cast/receive supported shadows,
- ground renderer receives shadows,
- a real Play Mode proof/capture demonstrates a non-empty subject shadow on the ground under the reviewer key light,
- toggling Reference does not remove or alter that shadow,
- Android Player script compilation still passes without an APK build.

Where automated pixel proof is practical, compare a bounded ground sample with light/shadows enabled versus a controlled no-shadow reference in the proof harness. Do not weaken the runtime product path merely to make the proof easy.

## Risks / Trade-offs

- **[Shadow appearance differs across GPU/platform quality settings]** → use the existing URP main-light path, hard shadows, one stable key light, and validate both Editor Play Mode and Player script compatibility; avoid relying on soft-shadow filtering.
- **[The grid can visually fight with the received shadow]** → keep the ground matte/subtle and the reference overlay low-opacity with a small render/depth offset.
- **[A very large subject or motion can run off the visible ground]** → size stage extent from the stable model/context review envelope plus margin, not from a fixed tiny plane.
- **[Bottom deck becomes too tall on narrow devices]** → prioritize model/clip navigation, allow secondary controls to wrap, apply safe-area inset, and keep passive status outside the deck.
- **[Passive top labels intercept camera gestures]** → keep passive overlays non-picking and test pointer/touch routing through the viewport.
- **[Lighting changes make historical reviewer screenshots look different]** → treat the new stable game stage as an intentional reviewer baseline change and keep its configuration fixed after adoption.

## Migration Plan

1. Introduce the reviewer game-stage component/material and make shell generation configure hard directional shadows without changing Hero Studio.
2. Verify ground shadow receiving and subject shadow casting through the current runtime render path.
3. Refactor UXML/USS into passive viewport status + bottom interaction deck while preserving controller actions and keyboard bindings.
4. Add safe-area handling and remove the permanent gesture hint.
5. Extend runtime/Editor/Play Mode proof for stage/reference independence, shadow visibility, bottom-only actions, gesture routing, and navigation semantics.
6. Re-run canonical preview-grid regression, Android Player script compile, Tool/Store health, strict OpenSpec validation, and diff hygiene.

Rollback is local to the reviewer: restore the previous shell lighting and UXML/USS/controller layout. Hero.Voxel/Hero.Render and Store content remain unchanged.
