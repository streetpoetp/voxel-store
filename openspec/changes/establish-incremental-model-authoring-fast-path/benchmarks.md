# Benchmark Evidence

Measured on the same Windows repository/workstation using the built Tool with no source mutation.

| Operation | Before | After |
| --- | ---: | ---: |
| `asset-status model.grave-warden-01 --collection dungeon-city-foundation.v1` | 4.116 s | 2.618 s |
| `preview-plan --candidate model.grave-warden-01` | 34.365 s | 2.191 s |
| full `preview-plan` | 30.905 s | not used as the focused-path target |

The focused candidate target of less than 5 seconds is met. The focused status path also improves rather than regresses.

These values are local acceptance evidence, not CI timeout thresholds. Structural tests remain the correctness gate for bounded evaluation.

## Real candidate: AshCultist01

The existing user-owned `model.ash-cultist-01` was exercised without Generate, Proof, Seal, or source/review mutation:

| Operation | Time | Result |
| --- | ---: | --- |
| focused `asset-status` | 2.181 s | PASS, one evaluated asset |
| candidate `preview-plan` | 2.115 s | PASS, one planned unit |
| attested `model-reviewer` capture | 39.955 s | `CAPTURE_ATTESTED`, one PNG |

A second identical focused reviewer capture completed in 35.100 s with `CAPTURE_ATTESTED`. The bake-reuse Editor test independently asserts that an identical fingerprint returns the existing imported assembly rather than rebaking it; the graphical rerun confirms that reuse path remains operational end to end while Unity startup remains the dominant capture cost.

The capture duration includes graphical Unity startup, focused bake/catalog preparation, Play Mode, and Game View capture. SHA-256 checks before/after matched for AshCultist manifest/source/generated files, its external visual-review JSON, the pre-existing ProjectSettings change, and the two pre-existing Hero Studio meta changes.

## Aggregate validation

- Tool/test build: PASS, 0 warnings / 0 errors.
- Full `VoxelStore.Tool.Tests`: PASS, including disposable Generate -> Proof -> review -> Seal -> focused-status coverage.
- Detached clean-HEAD authority root: `scan --write` and `verify` both report `Healthy: true` and `NextJob: null`; the two derived Catalog files differ from HEAD only by working-tree line endings (`git diff --ignore-space-at-eol --exit-code` passes).
- OpenSpec strict validation: PASS.
- Unity `VoxelStore.Preview.Runtime.Tests`: PASS after updating two stale Holder-era tests to the current `RootSockets` contract.
- Unity `VoxelStore.Preview.Editor.Tests`: PASS.
- A broad unfiltered Unity EditMode invocation hit its 300-second CLI timeout, so it is not counted as validation evidence; the two preview-owned suites above were then run separately and passed.
- No APK or Player build was performed.
