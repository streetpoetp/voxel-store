# Proposal

## Why

Voxel Store currently has two preview applications with overlapping responsibilities: the all-model Play Mode grid and the focused runtime model reviewer. They use different camera/presentation paths even though both exist to evaluate the same baked voxel content, which creates duplicated visual conventions and a fragmented review workflow.

## What Changes

- **BREAKING**: Converge the separate preview grid and focused model reviewer into one `Voxel Preview` application with two explicit modes: `Grid` and `Focus`.
- Make `Grid` the default entry mode for catalog-level comparison and `Focus` the drill-down mode for one selected model and its poses.
- Use one runtime preview world for both modes: one camera system, one game stage, one spatial reference contract, one selected-model state, and one responsive UI shell.
- Preserve two specialized content presenters rather than one monolithic controller:
  - Grid presenter: all published models, deterministic layout, combined bounds.
  - Focus presenter: one selected model, composition context, pose playback, focused measurements.
- Use the real runtime Camera + Hero `OrbitCameraControl` in Grid as well as Focus so Editor Play Mode, device review, and capture share one viewing convention.
- Preserve provider-owned inspection/playback; Editor-specific provider Inspector integration remains an adapter over the unified runtime preview rather than the preview architecture itself.
- Generalize reviewer-specific environment components into preview-owned shared components (game stage, spatial reference, camera/framing defaults).
- Keep game-presentation ground/light/shadows distinct from the optional measurement/reference overlay.
- Transition Grid → Focus by selected model identity and rebuild/swap presenter content rather than physically moving a grid instance into focus.
- Preserve the existing rule that ordinary preview/proof flows do not build an APK unless explicitly requested.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `unity-baked-preview`: The canonical all-model grid becomes Grid mode of the unified runtime Voxel Preview and uses the same runtime camera/environment as focused review while retaining provider-owned inspection and transient preview authority.
- `runtime-model-reviewer`: Focused review becomes Focus mode of the unified Voxel Preview, sharing world/camera/stage/reference/state with Grid rather than remaining a separate reviewer application and scene.

## Impact

Affected areas include the preview scenes and launch commands, `PreviewGridRuntime`, runtime reviewer controller/session/presentation code, game-stage and spatial-reference components, UI Toolkit assets, camera setup, preview proofs/tests, and the corresponding OpenSpec contracts. Hero.Voxel/Hero Camera remain providers; Store model/pose authority, gameplay semantics, publication data, and production-game runtime remain unchanged.
