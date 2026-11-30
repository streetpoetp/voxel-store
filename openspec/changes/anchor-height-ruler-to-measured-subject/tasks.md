# Tasks

## 1. Subject-relative ruler anchoring

- [x] 1.1 Add a configured ruler base point to `VoxelPreviewSpatialReference`, derive it from measurement bounds on the canonical `-X/+Z` side with fixed world-space clearance and `Y=0`, and verify a focused runtime test asserts the expected anchor independently from board extent.
- [x] 1.2 Use the configured ruler base for the vertical guide, tick marks, and projected ruler label points while leaving board extent derived from the review envelope, and verify runtime tests show guide geometry and labels share the same ruler anchor without introducing per-frame allocation or camera-dependent relocation.

## 2. Envelope-decoupling regression

- [x] 2.1 Add a regression case with unchanged neutral measurement bounds and an exaggerated review/motion envelope, and verify the board expands while the ruler base remains unchanged beside the measured subject.
- [x] 2.2 Cover the inverse case by changing measurement bounds while holding the review envelope stable, and verify ruler placement follows the measurement bounds while the canonical `Y=0` baseline, unit cadence, axes, and resource lifecycle remain unchanged.
- [x] 2.3 Run the focused runtime reviewer test suite and relevant reviewer proof/Editor tests, and verify Focus/Grid camera Fit still excludes reference geometry and no Android APK build is invoked.
