# Spec Delta

## MODIFIED Requirements

### Requirement: Focus status panel remains geometrically stable
The Focus top status bar SHALL fill the available safe-area width at a fixed layout height and SHALL expose only Model, Size, VPU, and Tris text. Each value SHALL auto-fit independently within its bounded single-line slot only when its value or slot geometry changes; Mode, Facing, and model Index SHALL not consume top-bar space.

#### Scenario: Focus status values change
- **WHEN** model identity, dimensions, VPU, or triangle count changes
- **THEN** the outer Focus top bar keeps the same resolved width and height for the current safe-area layout while affected labels fit within their existing slots

#### Scenario: Status value is too long
- **WHEN** a Model, Size, VPU, or Tris value does not fit its slot at the preferred font size
- **THEN** only that value shrinks to its readable minimum before single-line ellipsis and neighboring slots keep stable geometry

#### Scenario: Available width changes
- **WHEN** safe area, panel width, or orientation changes
- **THEN** the top bar recomputes its full available width and label fitting without resetting review state or changing its fixed layout height

#### Scenario: Redundant status is available elsewhere
- **WHEN** the reviewer renders the top status bar
- **THEN** Mode, Facing, and model Index are absent from that bar while mode navigation and orientation/reference affordances remain available through their existing reviewer surfaces

#### Scenario: Ordinary frame updates occur
- **WHEN** status values and resolved slot geometry are unchanged
- **THEN** the reviewer does not repeat status text measurement or alter top-bar geometry solely because another frame elapsed
