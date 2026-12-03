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
        ├─ exact planned pose autoplay
        ├─ always-on game-preview ground + hard-shadow key light
        ├─ optional spatial Reference overlay
        ├─ UI Toolkit passive viewport + bottom interaction deck
        └─ Hero.Camera.Control.OrbitCameraControl
```

Controls:

- The top status is passive review space with no panel background and fills the safe-area width at its natural UI Toolkit layout height. Model occupies the first line; the continuous second line uses compact `key=value, key=value` formatting at 16 logical pixels, for example `size=1.88×2.13×1.25u, vpu=8, tris=224`. It is indented one visual tab (24 logical pixels) and shifted upward by 2 logical pixels to compensate for the pixel font's built-in line leading. The metrics use natural label widths instead of fixed slots. The rows are content-sized instead of hardcoded, so the font's real line metrics own vertical space. Mode, Facing, and model Index are intentionally omitted as redundant status.
- All explicit touch actions live in the bottom interaction deck. Focus presents one fixed ordered stack of `M`, `P`, `S`, `C`, and `CP` selection rows, each using `key | horizontal choices | A/M`.
- Model (`M`) and Content (`C`) both reserve at least 70 logical pixels for the rendered voxel/model preview so root models and equipment/weapons are visually recognizable. Root Pose (`P`), Socket (`S`), and child Pose (`CP`) use compact identity cells. Each cell has a fixed logical width.
- Every choice row uses a clipped Unity UI Toolkit `ScrollView` for content plus a separate themed native horizontal `Scroller` directly below it. The bar is intentionally tight (~10 logical pixels), has no arrow buttons, and never overlays labels or thumbnails. Each choice type owns one fixed item size; a normal-flow viewport host takes that item height plus 2 logical pixels of bottom clearance, the `ScrollView` fills the host absolutely, and an invisible canvas sizing proxy gives the virtualized absolute cells the exact item height. Strip, row, and deck heights therefore remain natural Yoga results without relying on `ScrollView` intrinsic-content measurement. Intrinsic thumbnail, button, and scrollbar sizes remain explicit. The scrollbar container is transparent so the 4px tracker and 8px thumb read as a separate control below the item boundary. A deliberate cell tap/click or keyboard/socket-beacon action reveals only the row it directly changes; other rows keep their current scroll position. Model-local pose/content selections are retained when revisiting a model, and child-pose selection is retained per socket content where valid. Auto progression never moves the user's current list scroll position. No custom strip-level mouse-drag/wheel scrolling layer is used.
- Thumbnail framing uses projected orthographic bounds so long/thin equipment fills the 70px visual preview instead of being reduced by bounding-sphere framing.
- Root Pose remains independent from Socket and child Pose. All five Focus rows stay visible so deck height is stable; non-applicable rows remain in place but are disabled instead of being removed. Content becomes enabled for an authored socket, and child Pose becomes enabled only when the assigned child has authored poses.
- Automatic review keeps a deterministic progression: root Pose, child Pose, Content, Socket, then Model when each corresponding row is Auto.
- Grid, `Orthographic / Perspective`, `Reference`, and `Fit` live in a separate equal-width bottom tools bar. Focus does not use dropdowns, previous/next arrows, popovers, or nested reviewer screens.
- Up/down remain the desktop Model keyboard equivalents; Left/right remain the root Pose equivalents.
- `Fit` is a persistent fit-lock toggle. Enabling it immediately frames the current sampled motion envelope inside the unobstructed review viewport (safe area minus the resolved top bar and bottom deck) and keeps that framing synchronized with Model, Content, projection, and review-viewport geometry changes. A manual viewport camera gesture disables fit-lock. Viewport double-click remains a one-shot fit and does not enable the toggle.
- The bottom deck applies the runtime `Screen.safeArea` inset so controls remain above reserved mobile system space, but it is not given a max-height that can clip an applicable selection row.
- Drag/pinch/wheel/pan gestures remain owned by Hero Camera. The normal HUD does not reserve screen space for permanent gesture-help text.

Entering Focus may fit the selected subject once without enabling fit-lock. With fit-lock off, model browsing preserves camera focus/orbit/framing. With fit-lock on, model/composition/viewport changes are reframed into the visible review area rather than behind the top bar or bottom deck. The model itself remains stationary while Hero Camera orbits around it.

The reviewer always presents the voxel subject on a production-like game stage:

- A neutral matte ground is anchored to canonical world `Y=0` and remains visible independently of the optional Reference overlay.
- A fixed directional key light uses a stable review rotation/intensity and hard shadows so different models are judged under the same lighting baseline.
- Hero.Voxel remains responsible for the subject's real shadow casting; the reviewer ground is a normal shadow receiver outside `VoxelRenderWorld`.
- The game-stage extent is derived from the current model/context review envelope. Pose changes and animation playback do not resize or re-anchor it.
- Turning `Reference` off removes only the inspection grid/ruler/axes/readouts/compass. It never removes or restyles the game ground, light, or subject shadow.
- Camera `Fit` continues to use only the subject motion/composition envelope; neither game-stage nor Reference geometry participates in fitting.

The Reference overlay uses game/world scale rather than voxel density:

- The canonical reference plane is model-origin world `Y=0`; it does not move to `bounds.min.y`. Floating assets therefore preserve authored clearance above origin.
- Major checker/grid cadence is `1u`; minor subdivisions are `0.25u`.
- Orientation is the Store/Hero.Voxel frame: `+X Right`, `+Y Up`, `-Z Forward`.
- The HUD reports the focused asset's neutral `W × H × D` world dimensions and its baked VPU separately. Mounted equipment therefore reports the selected equipment size/VPU rather than the holder-plus-equipment composition.
- Grid/ruler/orientation remain fixed while poses animate. Model or Mounted/Isolated context changes can rebuild the reference extent.
- The screen-corner compass shows how the current camera views the fixed world axes.
- `Fit` continues to use only the subject motion/composition envelope; reference geometry never participates in camera fitting.

The reviewer is inspection tooling only. It does not mutate Store source, pose profiles/reusable poses, compatibility state, visual-review evidence, proof acceptance, seal state, or publication state.

## Android compatibility

The runtime reviewer assembly and scene are Android-compatible. The Editor build surface is deliberately explicit:

```text
Voxel Store/Build Model Reviewer/Android APK
```

The Android menu delegates to `Hero.Build.GameBuildRunner`, which owns the canonical `build/android/VoxelStoreModelReviewer.apk` artifact path and build policy. HybridCLR remains only as a dormant Hero.DynamicLoad compile dependency and is explicitly disabled for this preview project. Normal refresh, reviewer launch, Tool tests, Store verification, and capture flows never invoke an APK build. Player-script compilation may validate the Android assembly graph without producing an APK.

## Canonical proof

The canonical composed-content pose proof command is:

```powershell
powershell -ExecutionPolicy Bypass -File tools\capture-game-view.ps1 -Scenario pose-gallery
```

`CAPTURE_ATTESTED` and the Store's pose review workflow remain the publication evidence path. Interactive reviewer behavior is not proof authority.
