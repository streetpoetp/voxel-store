# Tasks

## 1. Preserve Focus camera across model changes

- [x] 1.1 Change the Focus `ModelChanged` transition to load the new model without auto-fit while keeping `EnterFocus()` auto-fit unchanged; verify source and runtime behavior distinguish initial Focus entry from later model navigation.
- [x] 1.2 Remove the obsolete `NavigationResultRequestsAutoFit()` policy helper and update reviewer tests to assert model navigation preserves camera while explicit Fit remains available.
- [x] 1.3 Consume Hero Camera normalized-sub-viewport Fit and replace socket-only viewport geometry with one review viewport excluding safe area, resolved top bar, and resolved bottom deck; verify runtime geometry tests cover panel and normalized coordinates.
- [x] 1.4 Make Fit a persistent toggle that immediately fits when enabled, refits on envelope/projection/review-viewport changes, disables on manual viewport camera gestures, and leaves double-click as one-shot fit; verify button active state and camera transitions.

## 2. Verification

- [x] 2.1 Update the Focus graphics proof or equivalent regression coverage so changing models does not mutate camera focus/orbit/framing; verify the proof/test passes.
- [x] 2.2 Run affected runtime/editor reviewer tests plus `openspec validate preserve-focus-camera-across-model-selection --strict` and scoped `git diff --check`; verify no unrelated local files are modified and no APK is built.

## Workflow follow-up

- Archive/publish after review if requested.
