# Voxel Store Preview

The Unity workspace under `Preview/Unity` exposes two complementary review surfaces over the same published Store content.

## Preview grid

`Voxel Store/Refresh Preview Grid` remains the catalog-wide inspection surface. It bakes current published content, enters Play Mode, realizes every model through Hero.Voxel runtime instances, and delegates canonical tracks to the Hero.Voxel Runtime Inspector. The grid owns no store-side animation player or proof authority.

Use the grid to answer: **what published models do I have, and are their composition/bounds/layout healthy together?**

## Model reviewer

`Voxel Store/Open Model Reviewer` prepares the same current published content and opens `Assets/Preview/Runtime/RuntimeModelReviewer.unity` in Play Mode. The scene is a runtime shell; model references are regenerated into ignored derived data at:

```text
Assets/__VoxelStorePreview/Reviewer/Resources/RuntimeModelReviewerCatalog.asset
```

The reviewer is UI Toolkit + Hero.Voxel + Hero Camera:

```text
PreviewPlan + baked assets
        ↓
derived RuntimeModelReviewerCatalog
        ↓
VoxelStore.Preview.Runtime
        ├─ Hero.Voxel current-subject session
        ├─ exact planned clip autoplay
        ├─ UI Toolkit reviewer HUD
        └─ Hero.Camera.Control.OrbitCameraControl
```

Controls:

- Up/down or Model buttons: previous/next model.
- Left/right or Clip buttons: previous/next exact planned clip.
- `Autoplay Clips`: advance clips automatically; enabled by default.
- `Auto Next Model`: continue to the next model after the last clip; enabled by default.
- `Orthographic / Perspective`: switch projection without resetting apparent framing.
- `Fit` or viewport double-click: fit the current sampled motion envelope.
- Equipment `Mounted / Isolated`: review equipment on the deterministic avatar holder or alone.
- Drag/pinch/wheel/pan gestures are owned by Hero Camera, not voxel-store.

Changing only the clip never refits the camera. Changing the model does. The model itself remains stationary while Hero Camera orbits around it.

The reviewer is inspection tooling only. It does not mutate Store source, animation profiles/templates, compatibility state, visual-review evidence, proof acceptance, seal state, or publication state.

## Android compatibility

The runtime reviewer assembly and scene are Android-compatible. The Editor build surface is deliberately explicit:

```text
Voxel Store/Build Model Reviewer/Android APK...
```

Normal refresh, reviewer launch, Tool tests, Store verification, and capture flows never invoke an APK build. Player-script compilation may validate the Android assembly graph without producing an APK.

## Canonical proof

The existing composed-content proof command remains unchanged:

```powershell
powershell -ExecutionPolicy Bypass -File tools\capture-game-view.ps1 -Scenario avatar-motion-gallery
```

`CAPTURE_ATTESTED` and the Store's template/animation review workflow remain the publication evidence path. Interactive reviewer behavior is not proof authority.
