# Tasks

## 1. Full-width four-value top bar

- [x] 1.1 Restructure the top status UXML/USS to one fixed-height full-width row containing only Model, Size, VPU, and Tris; verify Mode/Facing/Index elements are absent and the bar does not wrap.
- [x] 1.2 Update safe-area layout so the top bar fills the available content width instead of clamping to 320px; verify resolved width follows safe-area/panel changes while height remains fixed.
- [x] 1.3 Simplify controller status bindings/cache state to Model/Size/VPU/Tris and autosize each value independently only when text or slot width changes; verify ordinary ticks do not remeasure.

## 2. Verification

- [x] 2.1 Update Editor and graphics proof coverage for the four-value top bar, full-width geometry, removed redundant labels, and Model autosizing; verify affected tests/proof expectations compile and pass when Unity imports.
- [x] 2.2 Update `Preview/README.md`, run strict OpenSpec validation and scoped `git diff --check`, and verify unrelated local files plus the separate camera-policy change remain isolated; do not build an APK.

## Workflow follow-up

- Archive/publish only when explicitly requested.
