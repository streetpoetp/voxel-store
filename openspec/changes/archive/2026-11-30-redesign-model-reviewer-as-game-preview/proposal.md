# Proposal

## Why

The runtime model reviewer currently behaves like a hybrid desktop inspection tool: actionable controls are split across the top and bottom, while the viewport lacks a persistent game-like lit ground that can receive the model's real shadow. Redesign it as a mobile-first game preview so the upper screen is dedicated to judging the model in production-like lighting and every touch action is concentrated in the bottom interaction area.

## What Changes

- Add an always-on reviewer game stage with a neutral matte ground at canonical world `Y=0`, one stable directional key light, and real Hero.Voxel shadow casting/receiving.
- Enable reviewer directional-light shadows and preserve a stable lighting setup for comparable model review rather than exposing freeform light editing.
- Keep the existing spatial-reference grid/ruler/axes as an optional inspection overlay above the game stage; disabling `Reference` SHALL NOT remove the ground, lighting, or shadow.
- Redesign the runtime UI so the upper/central screen is a passive game viewport with model identity, measurements, and orientation only.
- Move all actionable controls into a bottom interaction deck suitable for touch/thumb use.
- Replace the current four transport buttons with two semantic navigation rows: previous/current/next Model and previous/current/next Clip.
- Move context, projection, Reference, Fit, Autoplay Clips, and Auto Next Model controls into the bottom deck while preserving existing reviewer behavior and desktop keyboard/camera input.
- Remove the persistent gesture-help text from the main HUD; viewport gestures remain owned by Hero Camera.
- Preserve current camera-fit, autoplay, mounted/isolated composition, spatial-reference, Play Mode/Android, and Store-authority contracts.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `runtime-model-reviewer`: add a production-like game-stage lighting/shadow contract and require bottom-only actionable reviewer controls while preserving current review/navigation semantics.

## Impact

- Voxel Store reviewer scene authoring/runtime shell gains an always-on lit ground and shadow-enabled directional light.
- Runtime reviewer UXML/USS/controller are reorganized around a passive upper viewport and bottom interaction deck.
- Existing Hero.Voxel/Hero.Render shadow-capable shaders and render profile behavior are reused unchanged; no Hero Studio provider/API change is expected.
- Existing spatial-reference implementation remains reviewer-owned and becomes visually layered over the game ground instead of serving as the ground itself.
- Runtime/Editor/Play Mode proof must verify real shadow configuration, stage/reference independence, bottom-only actionable controls, navigation semantics, gesture ownership, and Player-compatible behavior.
