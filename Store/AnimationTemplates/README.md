# Reusable animation template authoring

Templates are Store-owned, authoring-only named-pose data. `Store/animation-profiles.yaml` remains the sole pose-family/loop/profile policy. Profile resolution happens at Intent: Tool enumerates structurally compatible reuse or equipment-form-extension candidates, but choreography semantics remain an explicit agent/human decision. Reuse an existing motion archetype first; create a new profile only when none fits, and treat `new-family-required` as an explicit design stop rather than auto-creating a family. A template set selects a profile and optionally explicit equipment forms. An exact form/family mapping takes precedence over a shared mapping; ambiguity is rejected. A pose-family name is opaque to runtime and Tool except for a terminal canonical `.V<n>` take suffix; dotted families such as `Commit.Left` are valid when explicitly declared. Each declared family needs its default, V1, V2 and V3. Template-managed model `*.voxel.yaml` stays geometry-only; Tool composes these takes into an effective in-memory VoxelSpec for the pinned Hero.Voxel compiler. Do not use another model as geometry or Product Target authority.
## Format

See the provisional `avatar.grounded.yaml` example. Each YAML file contains one set with `version: 1`, stable lower-case `id`, positive `revision`, `profile`, optional `forms`, and `families`. Each take has `name`, positive duration in seconds, a short `choreography` description, and at least one transform channel. Position, rotation and scale keys have exactly three finite numbers. Every channel has strictly increasing normalized phases from 0 to 1 and uses linear or smoothstep interpolation (default smoothstep). No executable expressions or implicit variant generator.

```yaml
# One take excerpt, not a complete family.
- name: Death
  duration: 0.85
  choreography: Recoil backward, lose support, fall and settle.
  terminalIntent: grounded-rest
  position:
    keys:
      - { time: 0, value: [0, 0, 0] }
      - { time: 0.45, value: [0, 0.08, -0.16] }
      - { time: 1, value: [0, 0, -0.30] }
  rotation:
    keys:
      - { time: 0, value: [0, 0, 0] }
      - { time: 1, value: [-90, 0, 0] }
```

## Semantic frame and channels

Vectors use Right, Up, Forward order. In the Store convention these are Unity +X, +Y, -Z, respectively. The pinned provider's baker swaps source Y/Z and divides translation by VPU. Consequently semantic axes in source are +X, +Z, -Y. The Tool authoring adapter maps normalized displacement to source voxel offsets using the target dimensions; a position of [0,0,0.2] means 20 percent of the applicable forward translation scale, not a raw voxel coordinate.

Rotation values are degrees about semantic axes, with the source evaluator's Euler order: Up, then Right, then Forward. Convert to source Euler [right, -forward, up] (not Unity Euler angles). Scale factors are positive, dimensionless and permuted to source [right, forward, up]. No new runtime coordinate convention or transform evaluator is introduced. See pinned Hero Studio VoxelAnimationBaker and VoxelCompiledPoseEvaluator; the Tool tests evaluate actual provider poses.

Equipment alone may use clip-level `referenceInfluence`, with finite scalar keys in [0,1]; omission means 1. The authored values themselves define whether a pose follows, releases, or returns to its attachment reference. Tool does not infer reference behavior from pose-family names. Animation owns visual influence, not logical attachment or gameplay. Loops close in pose; non-looping terminal holds must be intentional.

Avatar translation scales are occupied width, height and height in Right/Up/Forward order. Equipment uses the longest occupied extent for all three directions. These are source voxel extents, so the pinned baker's division by VPU produces the correct model-space displacement. Current catalog templates require a single neutral-bind rigid part; unsupported geometry fails explicitly rather than receiving an approximate rig.

A take may declare `terminalIntent` when its authored terminal pose needs one of the supported geometry adaptations: `grounded-rest`, `spectral`, or `relative-settle`. The intent value, not the pose-family name, selects the adaptation. In `grounded-rest`, authored Up is clearance above the original occupied support plane and must end at zero; the applicator evaluates actual rotated geometry to align the pose without changing scale. `spectral` retains its positive authored scale and vertical trajectory. `relative-settle` uses the starting equipment support plane plus authored terminal Up displacement and blends the geometry correction as the reference releases. This is relative to Mount, never a claim about world terrain or collision.

## Revision and visual approval

Treat every new/changed set as provisional. Increase revision when motion or applicability changes; the family fingerprint also detects edits without a revision bump. Candidate resolution requires an exact named asset. Production resolution rejects missing or stale approval for the exact family, applicable form, current provider and adaptation contract. Approval is evidence of actual review, not inferred from compilation or a hash. A template review does not replace the target asset's visual review or seal.

Use the existing asset lifecycle; templates add no second publication flow:

```powershell
dotnet run --project Tool/VoxelStore.Tool -- apply-templates <asset-id> --candidate --write
dotnet run --project Tool/VoxelStore.Tool -- generate <asset-id>
powershell -ExecutionPolicy Bypass -File tools\\capture-game-view.ps1 -Scenario avatar-motion-gallery -CandidateAssetId <asset-id>
dotnet run --project Tool/VoxelStore.Tool -- approve-templates <asset-id> <game-view-capture.json> <visual-review.json>
dotnet run --project Tool/VoxelStore.Tool -- apply-templates <asset-id> --write
dotnet run --project Tool/VoxelStore.Tool -- generate <asset-id>
dotnet run --project Tool/VoxelStore.Tool -- accept-animation-review <asset-id> <game-view-capture.json> <visual-review.json>
dotnet run --project Tool/VoxelStore.Tool -- seal <asset-id>
```

The visual-review JSON is human/agent review evidence over the actual rendered comparison. For every declared family it records a written summary, an explicit PASS/FAIL judgment for each of the four takes, and all six pairwise judgments with a concrete distinction note. The Tool requires the corresponding provider-attested comparative checkpoints, including the synchronized real-time start, normalized phase views, loop seams/terminal poses, and composition views. Do not create PASS evidence from compilation, authored curves, or hashes alone. Rejected motion is repaired at Source and recaptured.

Approved template evidence is stored under `Store/AnimationTemplates/Approvals/` and its reviewed judgment under `Store/AnimationTemplates/Reviews/`. Asset-specific accepted review remains under that asset's `Proof/Animation/`; changing a template revision, effective geometry/adaptation input, composed animation, accepted visual review, or captured comparison invalidates the downstream motion proof. Geometry-source byte changes still refresh the normal proof seal when applicable.

## Local take overrides

An intentional model-local adjustment is authored beside the source as `<source-base>.template-overrides.yaml`. Use version 1, a takes list, and for each replacement specify templateId, revision, templateSha256, rationale and clip (a complete provider VoxelSpec animation clip in source coordinates). The clip must retain the selected name, loop policy and single target part. The provider compiler validates its channels. Rebase stale overrides explicitly; do not add an inline `animations:` block to the model YAML to bypass provenance.

Application records `Proof/Animation/template-application.generated.json` with the provider and adaptation identity, geometry and effective-animation fingerprints, selected template revisions, override fingerprints and provisional state. The authoritative model YAML is not rewritten. Preview/proof may serialize the effective spec only to an ephemeral derived file for existing provider APIs that require a path. The record describes composition, not visual approval.

