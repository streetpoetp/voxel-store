# Proposal

## Why

The canonical pipeline requires an applicable animation profile to be established at Intent, but the current Tool only validates a profile that has already been chosen. A new model with no suitable existing profile therefore becomes a manual blocker even though missing template coverage already has a candidate-development path.

The workflow should resolve animation authority as part of the same asset job: reuse an existing profile when semantics fit, extend an existing equipment profile when only a new physical form is missing, create a new profile when the motion archetype is genuinely new, and introduce a new global animation family only when the existing semantic vocabulary cannot express the required capability.

## What Changes

- Add a canonical animation-profile resolution step at Intent that produces an explainable decision for the current asset: reuse profile, extend profile form coverage, create profile, or require explicit new-family work.
- Prefer reuse over proliferation. Visual/model differences alone SHALL NOT create a new profile when an existing profile expresses the same semantic motion families.
- For equipment, allow a new physical form to extend an existing compatible profile while requiring current form-scoped template applicability and approval before production use.
- When no existing profile fits the motion archetype, allow the same asset job to establish a reusable profile, author provisional template coverage, use the asset as the explicit representative candidate, complete visual review, approve the reusable template authority, and then resume the normal asset pipeline.
- Treat creation of a new global animation family as a rarer explicit outcome, used only when existing semantic families cannot express the required capability; do not encode choreography names such as Bite or Pounce as global families when Attack can own those motions.
- Expose the profile-resolution result and rationale in deterministic Tool/workflow output so agents do not silently invent taxonomy.
- Correct stale durable workflow wording that still says model source owns animation curves; template-managed model source remains geometry-only and Tool composes effective animation in memory.
- Keep publication fail-closed: creating a profile or authoring a template does not imply approval; current candidate capture, visual acceptance, template approval, per-asset proof, compatibility, and sealing remain required.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `asset-authoring-pipeline`: Intent must resolve reusable animation authority through reuse/extend/create decisions, and a missing profile must have a bounded path into profile/template development before normal Source composition resumes.
- `store-maintenance`: creation and maintenance must share the same profile-resolution policy, preserve one-asset ownership while establishing missing reusable authority, and reflect the geometry-only model-source ownership already used by the published template-composition architecture.

## Impact

- `Store/animation-profiles.yaml` profile/form policy and reusable-template coverage.
- Voxel Store Tool profile resolution, diagnostics/status output, and candidate-template development orchestration.
- `voxel-store-create-model`, shared pipeline, and maintenance skills/workflow guidance.
- Existing animation-template approval/provenance and Unity comparative-review flows are reused rather than replaced.
- Hero Studio runtime/compiler contracts remain unchanged; no runtime profile lookup is introduced.
