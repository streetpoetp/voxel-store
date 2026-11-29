# Voxel Store Preview

The Unity workspace under `Preview/Unity` exposes two complementary review surfaces over the same published Store content.

## Preview grid

`Voxel Store/Refresh Preview Grid` remains the catalog-wide inspection surface. It bakes current published content, enters Play Mode, realizes every model through Hero.Voxel runtime instances, and delegates canonical tracks to the Hero.Voxel Runtime Inspector. The grid owns no store-side animation player or proof authority.

Use the grid to answer: **what published models do I have, and are their composition/bounds/layout healthy together?**

## Model reviewer

`Voxel Store/Open Model Reviewer` prepares the same current published content and opens the canonical production entry scene `Assets/_Game/Scenes/RuntimeModelReviewer.unity` in Play Mode. The scene is a runtime shell; model references are regenerated into ignored derived data at:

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
        ├─ always-on game-preview ground + hard-shadow key light
        ├─ optional spatial Reference overlay
        ├─ UI Toolkit passive viewport + bottom interaction deck
        └─ Hero.Camera.Control.OrbitCameraControl
```

Controls:

- The upper/central screen is passive review space: model identity, focused dimensions, VPU, facing, and the optional orientation/reference readouts only.
- All explicit touch actions live in the bottom interaction deck.
- The first bottom row is `previous | current Model | next`; Up/down remain the desktop keyboard equivalents.
- The second bottom row is `previous | current Clip | next`; Left/right remain the desktop keyboard equivalents.
- Bottom secondary controls contain equipment `Mounted / Isolated`, `Orthographic / Perspective`, `Reference`, `Fit`, `Autoplay Clips`, and `Auto Next Model`.
- `Fit` or viewport double-click fits the current sampled motion envelope. Changing only the clip never refits; changing the model does.
- The bottom deck applies the runtime `Screen.safeArea` bottom inset so touch controls remain above reserved mobile system space.
- Drag/pinch/wheel/pan gestures remain owned by Hero Camera. The normal HUD does not reserve screen space for permanent gesture-help text.

Changing only the clip never refits the camera. Changing the model does. The model itself remains stationary while Hero Camera orbits around it.

The reviewer always presents the voxel subject on a production-like game stage:

- A neutral matte ground is anchored to canonical world `Y=0` and remains visible independently of the optional Reference overlay.
- A fixed directional key light uses a stable review rotation/intensity and hard shadows so different models are judged under the same lighting baseline.
- Hero.Voxel remains responsible for the subject's real shadow casting; the reviewer ground is a normal shadow receiver outside `VoxelRenderWorld`.
- The game-stage extent is derived from the current model/context review envelope. Clip changes and animation playback do not resize or re-anchor it.
- Turning `Reference` off removes only the inspection grid/ruler/axes/readouts/compass. It never removes or restyles the game ground, light, or subject shadow.
- Camera `Fit` continues to use only the subject motion/composition envelope; neither game-stage nor Reference geometry participates in fitting.

The Reference overlay uses game/world scale rather than voxel density:

- The canonical reference plane is model-origin world `Y=0`; it does not move to `bounds.min.y`. Floating assets therefore preserve authored clearance above origin.
- Major checker/grid cadence is `1u`; minor subdivisions are `0.25u`.
- Orientation is the Store/Hero.Voxel frame: `+X Right`, `+Y Up`, `-Z Forward`.
- The HUD reports the focused asset's neutral `W × H × D` world dimensions and its baked VPU separately. Mounted equipment therefore reports the selected equipment size/VPU rather than the holder-plus-equipment composition.
- Grid/ruler/orientation remain fixed while clips animate. Model or Mounted/Isolated context changes can rebuild the reference extent.
- The screen-corner compass shows how the current camera views the fixed world axes.
- `Fit` continues to use only the subject motion/composition envelope; reference geometry never participates in camera fitting.

The reviewer is inspection tooling only. It does not mutate Store source, animation profiles/templates, compatibility state, visual-review evidence, proof acceptance, seal state, or publication state.

## Android compatibility

The runtime reviewer assembly and scene are Android-compatible. The Editor build surface is deliberately explicit:

```text
Voxel Store/Build Model Reviewer/Android APK
```

The Android menu delegates to `Hero.Build.GameBuildRunner`, which owns the canonical `build/android/VoxelStoreModelReviewer.apk` artifact path and build policy. HybridCLR remains only as a dormant Hero.DynamicLoad compile dependency and is explicitly disabled for this preview project. Normal refresh, reviewer launch, Tool tests, Store verification, and capture flows never invoke an APK build. Player-script compilation may validate the Android assembly graph without producing an APK.

## Canonical proof

The existing composed-content proof command remains unchanged:

```powershell
powershell -ExecutionPolicy Bypass -File tools\capture-game-view.ps1 -Scenario avatar-motion-gallery
```

`CAPTURE_ATTESTED` and the Store's template/animation review workflow remain the publication evidence path. Interactive reviewer behavior is not proof authority.
