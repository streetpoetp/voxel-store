# Design

## Context

Focus model navigation previously routed `ModelChanged` through `LoadCurrentModel(autoFit: true)`. `FitCurrent()` delegates to Hero Camera. The provider now exposes additive normalized-sub-viewport fitting, allowing the reviewer to exclude its own persistent UI without duplicating projection math.

## Goals / Non-Goals

**Goals:**
- Make the user's Focus camera authoritative after entering Focus.
- Preserve camera focus/orbit/framing across manual, keyboard, and Auto model changes.
- Fit to the actual unobstructed review viewport rather than whole-screen geometry.
- Make the Fit tool a persistent fit-lock toggle while keeping double-click as one-shot fit.

**Non-Goals:**
- No change to Grid selection behavior.
- No change to model loading, attachment reset, pose reset, or Auto progression order.

## Decisions

### 1. Stop auto-fitting only in the Focus `ModelChanged` transition

`ApplyNavigationResult(ModelChanged)` loads without fit while Fit-lock is off and refits while Fit-lock is on. `EnterFocus()` still performs one initial fit without enabling Fit-lock, so browsing starts framed but remains user-controlled.

Alternative rejected: change `LoadCurrentModel()` to never fit. That would also remove the useful initial Focus fit and broaden the change unnecessarily.

### 2. Remove the obsolete model-change auto-fit policy helper

`NavigationResultRequestsAutoFit()` exists only to encode the old test expectation and is not used by runtime logic. Remove it rather than preserving a stale public/static policy surface.

### 3. One authoritative ReviewViewport owns UI exclusion

The reviewer derives a panel-space `ReviewViewport` from resolved safe-area insets, top-bar height, bottom-deck height, and root padding. Socket beacons and camera Fit consume this same geometry. Camera Fit converts it to bottom-left normalized camera coordinates before calling Hero Camera; no fixed deck/top-bar constants participate in fit math.

### 4. Fit button owns persistent fit-lock policy

The Fit button toggles reviewer-owned fit-lock state. Turning it on immediately fits and marks the button active. While active, changes that alter the subject envelope or usable viewport (Model, Content, projection, safe-area/top-bar/deck geometry) refit. Pose/Socket selection alone does not refit when the envelope is unchanged. Any viewport orbit/pan/zoom gesture disables Fit-lock before user camera motion proceeds. Turning Fit-lock off never changes the camera.

Double-click remains a one-shot `FitCurrent()` operation and does not enable Fit-lock.

### 5. Hero Camera owns generic sub-viewport projection math

The provider overload `Fit(Bounds, Rect normalizedViewport, margin)` frames bounds into a caller-supplied normalized camera region in perspective and orthographic projection. The reviewer owns UI geometry and persistent lock policy; Hero Camera owns no deck/safe-area concepts.

### 6. Verify camera preservation at the reviewer boundary

Runtime tests cover ReviewViewport geometry and normalized conversion. Graphics proof validates camera preservation with Fit-lock off, refitting with Fit-lock on, active-button state, and bounds containment inside the deck/top-bar-excluded viewport.

## Risks / Trade-offs

- [A newly selected model may be partly outside the current view while Fit-lock is off] → This is intentional; enable Fit-lock or double-click for one-shot recovery.
- [Fit-lock could fight manual camera control] → any manual viewport orbit/pan/zoom exits Fit-lock before applying the gesture.
- [UI geometry callbacks can fire repeatedly] → refit only while Fit-lock is enabled; camera changes do not mutate UI geometry.
