# Design

## Context

See `proposal.md` for motivation. Focus currently binds four navigation dimensions to `VoxelPreviewFocusNavigation`; `VoxelPreviewController` maps UI actions into the same `ModelChanged`, `StructuralTargetChanged`, `ContentChanged`, and `PoseChanged` transitions. The completed `unify-reviewer-row-navigation-controls` change established consistent row semantics, but the current view still uses `DropdownField` selectors.

The preview catalog already exposes baked `VoxelAssemblyAsset` data for every model, deterministic model/socket/content/pose order, and current structural compatibility. The existing Grid presenter is not suitable as a thumbnail source because it deliberately realizes the complete catalog in the main `VoxelRenderWorld`. Runtime currently has no reusable visual-thumbnail surface; Editor proof code uses `RenderTexture` only for evidence capture.

## Goals / Non-Goals

**Goals:**
- Preserve `VoxelPreviewFocusNavigation` as the single state authority while replacing selector presentation.
- Make Model and Content primarily visual, horizontally browsable catalogs.
- Keep Socket visible as structural monitoring evidence even when Root is the only target.
- Keep Pose and Socket compact enough that the visual rows do not consume the whole viewport.
- Keep total live thumbnail resources bounded independently from catalog size.
- Preserve desktop and touch input, safe-area behavior, deterministic Auto traversal, and existing camera ownership.

**Non-Goals:**
- Do not change catalog/source schemas, socket compatibility, pose profiles, or publication authority.
- Do not animate every Model/Content thumbnail; the focused viewport remains the authoritative animation review surface.
- Do not make attached-child sockets recursively editable.
- Do not add search dialogs, nested windows, modal inspectors, or another reviewer scene.
- Do not build Android/APK as part of ordinary implementation or verification.

## Decisions

### 1. Keep navigation state independent from strip widgets

`VoxelPreviewFocusNavigation` remains authoritative for current model, structural target, content assignment, pose index, and Auto flags. Each strip is a projection of that state and emits only index/identity selection requests. Previous/next buttons, strip-cell activation, keyboard navigation, and Auto progression all continue through the existing navigation methods and `ApplyNavigationResult` path.

This avoids introducing scroll position or recycled UI-cell identity into review semantics. A strip may be rebuilt or recycled without changing the selected model/content/pose.

**Alternative considered:** move selection state into each strip component. Rejected because it would duplicate wrap/reset/carry behavior and make Auto traversal harder to reason about.

### 2. Use one horizontal choice-strip grammar with two cell presentations

All four rows use a horizontal, swipe/drag/wheel-scrollable choice strip with selected-cell emphasis and deterministic logical order.

- **Model:** visual cell; baked voxel thumbnail is primary, shortened human-readable/model identity is secondary, catalog position remains visible outside or adjacent to the strip.
- **Socket:** compact text cell; Root is always the first cell, followed by authored root sockets.
- **Content:** Empty text cell followed by visual child-model cells; if one model contributes multiple anchors, anchor identity is shown as secondary disambiguation.
- **Pose:** compact text cell using the exact pose identity.

Rows retain previous/next actions and Manual/Auto control. Strip scrolling alone never selects; click/tap/activation selects. When navigation changes selection, the strip scrolls just enough to keep the selected cell visible.

**Alternative considered:** retain comboboxes for direct jumps and add visual strips only for Model/Content. Rejected because it keeps two competing interaction grammars and preserves the form-like behavior the change is meant to remove.

### 3. Socket is always present in Focus

The Socket strip is visible for every Focus root model. Root is always a real structural-monitoring target. A model with no authored root sockets therefore shows one selected `Root` cell with previous/next disabled and no Content row.

This makes absence of sockets observable rather than indistinguishable from hidden UI. It also keeps the reviewer useful for checking model structural contracts, not only composing equipment.

### 4. Visual cells use static canonical thumbnails, not live mini-reviewers

Model and non-empty Content cells show the actual baked voxel geometry from the catalog. They use a neutral/canonical static presentation framed from the model's baked neutral bounds. They do not autoplay poses, show attachments, or inherit the main Focus camera.

A new runtime thumbnail service owns a hidden offscreen preview stage with a dedicated camera and minimal lighting consistent enough for recognition. It renders recycled visual slots into pooled `RenderTexture` targets. Each visual cell displays one pooled target while bound to a model identity.

The renderer reuses catalog `VoxelAssemblyAsset` data directly and does not call the Editor capture pipeline or create persistent thumbnail assets. Rebinding a slot disposes/reuses its transient render instance and rerenders only when the bound model changes.

**Alternative considered:** render one live actor/camera/world per cell. Rejected because resource count would scale with visible cells and complicate lifetime, while animated cells add little value to catalog recognition.

**Alternative considered:** pre-bake hundreds of PNG thumbnails. Rejected because it introduces another derived-asset pipeline and stale-cache authority problem for a runtime reviewer that already has current baked voxel geometry.

### 5. Virtualize visual rendering, not authoritative choice inventory

The logical Model/Content inventory remains complete and deterministic. UI layout represents the full horizontal extent, but only a fixed visible window plus small overscan owns visual preview slots. Lightweight logical/text metadata may exist for the whole inventory; expensive render instances and `RenderTexture` targets do not.

The strip computes visible logical indices from scroll offset and fixed/known cell width, rebinds pooled cells when the window changes, and preserves selection by authoritative index/identity. A small overscan on both sides prevents blank cells during ordinary swipes.

Thumbnail work is event-driven by initial bind, scroll-window changes, model/content inventory changes, or size changes. It does not rerender on ordinary frames.

**Alternative considered:** instantiate all 336 visual cells and only hide offscreen ones. Rejected because it leaves total visual-resource pressure tied to catalog size and makes the intended bound harder to prove.

### 6. Separate scroll gesture from selection and viewport camera gestures

Pointer events inside a choice strip belong to that strip. Horizontal drag/swipe scrolls the strip and must not orbit/pan the 3D camera. A tap/click within drag tolerance activates a cell. Mouse wheel over a strip scrolls horizontally (including shift-wheel/platform-normalized behavior as appropriate); wheel outside the deck remains camera zoom behavior.

The existing root pointer filter already excludes the bottom deck from viewport selection. The new strip components remain inside that deck and consume their own scroll gestures.

### 7. Preserve compact deck height with adaptive visual-cell sizing

The bottom deck remains safe-area aware and bounded to the existing usable-height budget. Model/Content visual cells use a compact fixed aspect ratio and may reduce visible neighbor count as width narrows; they do not wrap into multiple rows. Socket/Pose strips remain one-line text cells.

On narrow devices the visual strip may show roughly one selected cell plus partial/adjacent neighbors rather than shrinking thumbnails until unreadable. Text labels may compact/ellipsis using existing responsive identity rules, but the model image remains the primary signal.

### 8. Selected visual identity is explicit

Every strip has a persistent selected state independent of hover. Model/Content use a selected frame/background treatment around the visual cell; Socket/Pose use the same selected treatment around text cells. Selection remains visible on touch devices where hover is unavailable.

The main Grid-mode selection-highlight improvement discussed during UX audit is not part of this Focus-strip change; it can be handled separately so this change stays bounded.

## Risks / Trade-offs

- **[Offscreen rendering cost during fast scrolling]** → Keep a small fixed slot pool, overscan slightly, schedule/rate-limit dirty thumbnail renders, and reuse render targets rather than allocating during scroll.
- **[URP/offscreen camera behavior differs across Editor and Player]** → Keep the thumbnail renderer runtime-only and add Play Mode proof for actual visual pixels/slot rebinding; avoid Editor-only capture APIs.
- **[Visual cells increase deck height]** → Use one compact visual row at a time per Model/Content dimension, fixed aspect ratio, no row wrapping, and preserve the existing deck max-height constraint.
- **[Long IDs/anchor names become unreadable]** → Make images primary for visual rows, keep authoritative identity in state/tooltip/secondary text, and show anchor text only when needed for disambiguation.
- **[Recycled cell shows stale model briefly]** → Clear or mark the slot pending before rebinding; do not mark a cell ready/selected visually with the previous model image.
- **[Auto progression scrolls the strip unexpectedly during manual browsing]** → Auto selection only scrolls enough to reveal the new selected cell; it does not reset other rows or camera state.
- **[Completed combobox change is still unarchived]** → Treat this as a follow-on implementation against the current code. Before archival, order the changes so the completed row-navigation contract is synced/archived before this delta, or otherwise reconcile overlapping requirement blocks explicitly.

## Migration Plan

1. Introduce strip view/state primitives and tests without changing `VoxelPreviewFocusNavigation`.
2. Replace Model/Socket/Content/Pose `DropdownField` bindings in the Focus deck with strips while retaining previous/next and Auto actions.
3. Add bounded thumbnail rendering and connect Model/Content visual cells.
4. Update responsive/safe-area layout and pointer ownership for horizontal scrolling.
5. Extend runtime/Editor tests and Focus proof to cover Root-only Socket monitoring, direct strip selection, visual-cell identity, virtualization bounds, scrolling, Auto visibility, and camera preservation.
6. Remove obsolete dropdown-specific formatting/text-fit code only after the strips prove equivalent navigation coverage.
7. Validate OpenSpec strictly and preserve unrelated generated Unity/submodule/user dirty work.

Rollback is localized: restore the previous Focus UXML/controller selector binding while leaving `VoxelPreviewFocusNavigation` untouched.
