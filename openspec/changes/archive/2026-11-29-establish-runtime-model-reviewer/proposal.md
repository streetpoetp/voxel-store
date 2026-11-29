# Proposal

## Why

Voxel Store can inspect all published models in the Editor grid, but it lacks a focused portrait-style reviewer that lets a human review one real composed model continuously with automatic animation/model progression and the same camera interaction on desktop and Android. Hero Studio now publishes the reusable focus-centered `OrbitCameraControl`, so Voxel Store can add this review surface without owning another camera/input implementation.

## What Changes

- Add a runtime model reviewer that shows one selected published model at a time using the existing baked Hero.Voxel render/Actor paths rather than a new voxel runtime wrapper.
- Use UI Toolkit for the complete reviewer HUD and interaction surface.
- Consume Hero Camera `OrbitCameraControl` and the existing normalized pointer adapters for orbit, view-plane pan, pinch/wheel zoom, fit, and orthographic/perspective projection.
- Keep the reviewed model stationary; the camera moves around an explicit focus point.
- Auto-fit whenever the selected model changes. Changing only the animation clip preserves the current camera. Manual Fit and double-tap refit the current motion envelope.
- Provide independent `Autoplay Clips` and `Auto Next Model` modes. Looping clips play approximately two cycles; non-looping clips play once plus an approximately 0.4 second terminal hold before advancing.
- Provide explicit previous/next model controls with ↑/↓ keyboard equivalents, and previous/next clip controls with ←/→ keyboard equivalents.
- Review avatars with deterministic mounted equipment by default. Equipment can also be reviewed in an isolated context without changing source/composition authority.
- Treat orthographic and perspective as equally supported review modes and preserve apparent framing when switching.
- Run the same reviewer runtime in Editor Play Mode and in an optional Android Player build for real-device inspection. APK generation remains explicit and never occurs during ordinary refresh/proof flows.
- Advance the repository-owned Hero Studio dependency far enough to consume the published orbit-camera capability. Before changing any Hero.Voxel provenance identity, prove the Hero.Voxel contract used by existing Store evidence remains unchanged; preserve current proof only when that equivalence is demonstrated, otherwise use the existing proof workflow to refresh affected evidence.
- Keep the existing all-model Play Mode grid and provider Runtime Inspector available; the portrait reviewer is an additional focused review surface, not a replacement for canonical grid/capture proof.

## Capabilities

### New Capabilities

- `runtime-model-reviewer`: Focused one-model runtime review UX, autoplay/navigation, camera behavior, mounted/isolated review context, and Editor/Android runtime parity.

### Modified Capabilities

- `unity-baked-preview`: Allow the non-authoritative preview project to host the optional reviewer Player/runtime surface while keeping the canonical grid, authoring authority, provider ownership, and proof/capture contracts unchanged.

## Impact

- Primary Unity workspace: `Preview/Unity`.
- New production-for-review runtime code must live outside the existing Editor-only `VoxelStore.Preview.Editor` assembly so the same reviewer can run in Play Mode and a Player.
- Existing Editor code continues to own store publication discovery, bake preparation, shell/launch orchestration, capture proof, and any build command.
- Hero Studio dependency under `Dependencies/hero-studio` must expose the published `Hero.Camera.Control.Runtime.Unity.OrbitCameraControl`; Voxel Store must not copy or fork that implementation.
- Existing Hero.Voxel `VoxelRenderWorld`, `VoxelActorInstance`, model tracks, socket-to-`Mount` composition, and baked assets remain the rendering/animation authority.
- Existing `VoxelRuntimeInspectionController` grid delegation and `tools/capture-game-view.ps1 -Scenario avatar-motion-gallery` remain canonical interactive-grid and graphical-proof paths.
- No store source YAML, animation-profile/template authority, publication semantics, gameplay runtime API, or production-game ownership is introduced by the reviewer.
- Ordinary workflows do not build APKs. An Android reviewer APK is an explicit verification artifact only.
