# Proposal

## Why

The runtime model reviewer renders correctly in desktop Play Mode but its UI becomes oversized and overlaps the viewport on real high-DPI portrait devices. The current UI Toolkit PanelSettings uses ConstantPhysicalSize with a 96 DPI reference, so device DPI directly scales controls; this violates the reviewer contract that the same runtime UI remain usable in Play Mode and on Android.

## What Changes

- Make reviewer UI scale from screen resolution rather than physical device DPI so equivalent phone/tablet resolutions produce equivalent logical UI size.
- Define an orientation-safe reference resolution and screen-match policy that works for both portrait and landscape autorotation.
- Keep the bottom interaction deck compact enough to preserve the central game-preview viewport; secondary controls may wrap responsively without consuming most of the screen.
- Make reviewer scene authoring enforce the canonical PanelSettings scaling configuration so regeneration cannot silently restore DPI-based sizing.
- Extend safe-area handling and layout verification so actionable controls remain inside device safe areas on portrait and landscape screens.
- Add regression coverage for PanelSettings scale mode, reference resolution, screen-match policy, and representative portrait/landscape reviewer layouts.
- Preserve current model/pose navigation, camera ownership, game-stage/reference behavior, and the rule that no APK is built unless explicitly requested.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `runtime-model-reviewer`: Strengthen the cross-platform UI and bottom interaction deck requirements so reviewer control sizing is resolution-relative, DPI-independent, orientation-safe, and safe-area constrained on real devices.

## Impact

Affected implementation is limited to the reviewer UI surface: `RuntimeModelReviewerPanelSettings.asset`, reviewer scene-authoring configuration, UI Toolkit USS/UXML as needed for responsive sizing, safe-area layout code, and reviewer Editor/runtime tests. Hero.Voxel, model/pose authority, camera behavior, Store assets, and provider APIs remain outside this change.
