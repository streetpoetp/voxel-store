# Reusable pose authoring

Poses are Store-owned, authoring-only presentation data. `Store/pose-profiles.yaml` is the sole pose-family, loop-policy, and profile authority. Pose-profile resolution happens at Intent: Tool enumerates structurally compatible reuse or physical-form-extension candidates, while choreography remains an explicit agent/human choice. Reuse an existing choreography archetype first; create a new pose profile only when none fits, and treat `new-family-required` as an explicit design stop rather than auto-creating a family.

A pose set selects one `poseProfile` and optionally explicit physical forms. An exact form/family mapping takes precedence over a shared mapping; ambiguity is rejected. Family membership comes only from the enclosing explicit family key; take names are unique descriptive model-local runtime addresses and are otherwise opaque. A take such as `Sweep.Horizontal` may belong to family `Strike`; Tool does not parse dotted segments to derive family, side, variant, gameplay, hierarchy, or fallback meaning. Each currently declared family requires at least four meaningfully distinct descriptive takes. Pose-managed model `*.voxel.yaml` stays geometry-only; Tool composes reusable pose data into an effective in-memory VoxelSpec for the pinned Hero.Voxel compiler. Do not use another model as geometry or Product Target authority.

## Format

Each YAML file contains one pose set with `version: 1`, stable lowercase `id`, positive `revision`, `poseProfile`, optional `forms`, and `families`. Each take has `name`, positive duration in seconds, a short `choreography` description, and at least one transform channel. Position, rotation, and scale keys have exactly three finite numbers. Every channel has strictly increasing normalized phases from 0 to 1 and uses linear or smoothstep interpolation (default smoothstep). There are no executable expressions or implicit variant generators.

```yaml
# One take excerpt under families: Collapse, not a complete family.
- name: Fall.Backward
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

## Store Pose boundary

Voxel Store owns Pose terminology:

```text
PoseProfile
  -> PoseFamily
      -> descriptive named Pose takes
          -> reusable pose curves
              -> Hero.Voxel AnimationClipSpec
```

Hero.Voxel retains technical animation terminology below that boundary: `AnimationClipSpec`, animation assets, tracks, sampling, and Actor playback. Generated/baked clips preserve the exact take `Name` and explicit `Family`. Consumers map gameplay intent to explicit per-target PosePlans, resolve ordered pose-name candidates to provider clip handles during actor/loadout setup, and play those resolved handles on hot paths; Store never infers another model's pose from a pose name, and body/attachments do not need matching pose names.

## Semantic frame and channels

Vectors use Right, Up, Forward order. In the Store convention these are Unity +X, +Y, -Z. The pinned provider baker swaps source Y/Z and divides translation by VPU, so semantic source axes are +X, +Z, -Y. Tool maps normalized displacement to source voxel offsets using current model dimensions; a position of [0,0,0.2] means 20 percent of the applicable forward translation scale, not a raw voxel coordinate.

Rotation values are degrees about semantic axes using the provider evaluator's Euler order: Up, then Right, then Forward. Convert to source Euler [right, -forward, up]. Scale factors are positive, dimensionless, and permuted to source [right, forward, up]. No second runtime coordinate convention or transform evaluator is introduced.

A reusable pose may author clip-level `referenceInfluence` with finite scalar keys in [0,1]; omission means 1. The target model must expose the Store attachment contract for that channel to be meaningful. The authored values define how strongly the current attachment reference contributes to visual presentation. Tool does not infer release/return from pose-family names, weapon type, attack state, or translation. Reference influence never changes logical attachment or gameplay state.

Avatar translation scales are occupied width, height, and height in Right/Up/Forward order. Current attachable equipment uses its longest occupied extent for all three directions. The current applicator still requires one neutral-bind rigid part; unsupported multi-part geometry fails explicitly and is a separate future architecture change.

A take may declare `terminalIntent` when its terminal pose needs one of the supported geometry adaptations: `grounded-rest`, `spectral`, or `relative-settle`. The intent value, not the pose-family name, selects the adaptation.

## Revision and visual approval

Treat every new or changed pose set as provisional. Increase revision when choreography or applicability changes. `PoseSetSha256` fingerprints visual pose content; `PoseFingerprintSha256` also binds the adaptation contract. Candidate resolution requires an exact named asset. Production composition rejects missing or stale approval for the exact family, applicable form, provider revision, workflow identity, and adaptation contract.

Use the existing asset lifecycle; reusable poses add no second publication flow:

```powershell
dotnet run --project Tool/VoxelStore.Tool -- compose-poses <asset-id> --candidate --write
dotnet run --project Tool/VoxelStore.Tool -- generate <asset-id>
powershell -ExecutionPolicy Bypass -File tools\capture-game-view.ps1 -Scenario pose-gallery -CandidateAssetId <asset-id>
dotnet run --project Tool/VoxelStore.Tool -- approve-poses <asset-id> <game-view-capture.json> <visual-review.json>
dotnet run --project Tool/VoxelStore.Tool -- compose-poses <asset-id> --write
dotnet run --project Tool/VoxelStore.Tool -- generate <asset-id>
dotnet run --project Tool/VoxelStore.Tool -- proof <asset-id>
dotnet run --project Tool/VoxelStore.Tool -- accept-pose-review <asset-id> <game-view-capture.json> <visual-review.json>
dotnet run --project Tool/VoxelStore.Tool -- seal <asset-id>
```

`generate` refreshes only deterministic generated geometry/animation. `proof` is the explicit downstream standalone/parts render and refuses missing or stale generated output. Visual-review JSON is human/agent review evidence over actual rendered comparison. For every declared family it records a written summary, an explicit PASS/FAIL judgment for every take, and all required pairwise distinctions. Capture attestation alone never approves a pose.

Approved reusable pose evidence is stored under `Store/Poses/Approvals/` and reviewed judgments under `Store/Poses/Reviews/`. Asset-specific accepted review is stored under `Proof/Pose/`. Changing a pose-set revision, effective geometry/adaptation input, composed provider animation, accepted visual review, or captured comparison invalidates the applicable downstream pose evidence.

## Local pose overrides

An intentional model-local adjustment is authored beside the source as `<source-base>.pose-overrides.yaml`. Version 1 stores a takes list; each override identifies `poseSetId`, revision, `poseSetSha256`, rationale, and a complete provider animation clip under `pose`. The provider representation must retain the selected pose name, loop policy, and target part. Rebase stale overrides explicitly; do not add an inline `animations:` block to model YAML to bypass provenance.

Composition records `Proof/Pose/pose-composition.generated.json` with provider/adaptation identity, geometry fingerprint, `EffectiveProviderAnimationSha256`, selected pose-set revisions, override fingerprints, and provisional state. Authoritative model geometry YAML is not rewritten. The record describes composition, not artistic approval.
