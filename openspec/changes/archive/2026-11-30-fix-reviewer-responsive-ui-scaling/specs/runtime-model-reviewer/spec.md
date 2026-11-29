# Spec Delta

## ADDED Requirements

### Requirement: Reviewer UI scale is resolution-relative and DPI-independent
The runtime reviewer SHALL derive UI scale from the available screen resolution rather than physical device DPI so the same screen geometry produces comparable logical control sizes across desktop and mobile displays.

#### Scenario: High-DPI device opens the reviewer
- **WHEN** two devices expose equivalent screen resolution and safe-area geometry but report different physical DPI values
- **THEN** the reviewer presents equivalent logical control sizes and layout density on both devices

#### Scenario: Portrait device opens the reviewer
- **WHEN** the reviewer runs on a supported portrait screen
- **THEN** model, pose, and secondary controls remain readable and touch-accessible without DPI-driven enlargement or full-screen control expansion

#### Scenario: Landscape device opens the reviewer
- **WHEN** the same reviewer rotates to a supported landscape screen
- **THEN** the reviewer preserves equivalent UI density and reflows controls without switching to a separate interaction model

### Requirement: Reviewer interaction deck remains bounded inside the usable screen
The reviewer SHALL keep its interaction deck inside the runtime safe area and SHALL preserve a visible upper/central review viewport while allowing secondary controls to wrap responsively.

#### Scenario: Portrait controls wrap
- **WHEN** the available portrait width requires secondary controls to wrap
- **THEN** wrapping remains inside the safe area, the interaction deck does not exceed 40 percent of the usable panel height, and the viewport status remains unobscured

#### Scenario: Landscape controls fit more densely
- **WHEN** the reviewer has additional horizontal space in landscape
- **THEN** controls may use fewer wrapped rows while preserving the same navigation and option semantics

#### Scenario: Device reserves edge insets
- **WHEN** the runtime safe area reserves space on any screen edge
- **THEN** actionable reviewer controls remain within the safe area without changing model, pose, camera, or autoplay state

#### Scenario: Device orientation changes at runtime
- **WHEN** screen dimensions or safe-area geometry change while the reviewer is active
- **THEN** the reviewer recomputes responsive layout and safe-area insets without requiring scene recreation or resetting review state
