# Design

## Context

See `proposal.md` for motivation. The current Tool already has a bounded `asset-status` path, but `BuildPreviewPlan(candidateIds)` first runs a full `Scan()`, evaluates every asset, recomputes compatibility, and only then filters in the requested candidate. Current measurements on this repository are about 4.1s for focused status versus 34.4s for one-candidate preview planning and 30.9s for the full preview plan.

Unity candidate capture compounds that cost: the candidate plan currently contains the published catalog plus the candidate, `PreviewBake.BakeAll` iterates the complete plan, and `BakeUnit` deletes and rebuilds each model's derived bake directory. Tool generation also couples reproducible generated output with standalone/part proof rendering, so routine source iteration pays proof-render cost before the pipeline has reached proof acceptance.

The change must preserve existing Store authority, provider ownership, named-pose semantics, compatibility rules, visual review, sealing, and final full verification. Derived caches and baked artifacts remain disposable.

## Goals / Non-Goals

**Goals:**

- Make the normal one-model authoring loop proportional to the requested asset and its actual preview dependencies.
- Keep candidate planning structurally bounded, not merely faster through incidental optimization.
- Reuse unchanged Unity baked output deterministically without treating it as authority.
- Separate fast generation from proof rendering so repeated geometry/pose iteration does not regenerate proof images.
- Remove duplicate provider/policy/pose/compile work within one Tool command while re-reading current authority on the next command.
- Preserve full-store scan/verify/full-grid behavior as explicit aggregate acceptance operations.
- Establish measurable local performance targets: one-candidate preview planning under 5s on the current repository baseline and no regression in focused status; use the unfinished `model.ash-cultist-01` only as a non-mutating real candidate benchmark while preserving its existing user-owned work.

**Non-Goals:**

- No changes to consumer runtime APIs, gameplay semantics, model identity, pose naming, compatibility semantics, or publication criteria.
- No persistent cross-command Tool cache or daemon.
- No long-lived Unity automation service in this change; command-line capture may still pay Editor startup cost, while batching and an already-open Editor can amortize it.
- No relaxation of graphical capture, artistic review, proof freshness, seal, compatibility, or full-wave verification.
- No APK build or Player-build workflow changes.

## Decisions

### 1. Add a request-local Tool evaluation context

Each public Tool operation that performs substantial evaluation will create one request-local evaluation context and pass it through the call graph. The context owns immutable-for-that-command inputs and memoized derived work:

- resolved Store policy and selected/target Collection inputs;
- resolved Hero.Voxel provider identity/workflow contract;
- pose-profile policy;
- reusable-pose library and current approval records when needed;
- effective compilation cache keyed by asset identity plus composition mode (for example provisional-candidate versus production-approved composition);
- any repeated content hashes needed by compatibility or proof-currentness checks.

The context exists only for one logical Tool operation. A later command creates a new context and re-reads repository authority, so cache reuse cannot hide changes made between commands.

This replaces the current pattern where base health, compatibility, candidate validation, and pose composition can each reload policy or recompile the same model independently.

**Alternative considered:** cache compiled assets on `StoreEngine` across commands. Rejected because tests and interactive tooling may reuse one engine instance after files change; instance-lifetime caching would risk stale authority.

### 2. Candidate preview planning uses a focused dependency closure, not full Scan

`preview-plan` keeps two explicit modes:

- no candidate ids: full published preview plan, preserving current all-model Grid behavior;
- one or more candidate ids: focused candidate plan.

Focused planning will:

1. discover manifest metadata so named ids and potential physical relationships can be resolved;
2. evaluate each requested candidate with canonical focused gate rules using the request-local context;
3. derive the smallest deterministic preview dependency closure required by the requested subjects;
4. evaluate only those peers;
5. build a plan containing candidates plus that bounded peer closure.

For a standalone general model with no relevant physical interface, the plan contains only that model. For attachment/composed proof, the Tool selects the same deterministic compatible holder/child relationship required by current preview semantics and includes that peer. The dependency resolver must be Tool-side so Unity does not need the entire published catalog merely to discover one compatible holder.

Focused planning never writes derived Catalog/health state and never claims whole-store health.

**Alternative considered:** keep full `Scan()` but cache its output. Rejected because it preserves O(store-size) semantic work, makes correctness depend on cache invalidation, and contradicts the existing one-asset maintenance contract.

### 3. Unity bake reuse is fingerprinted per model

Each derived baked model directory receives disposable bake metadata containing a deterministic fingerprint. The fingerprint covers every input that can change the baked result:

- generated VOX bytes;
- generated animation manifest bytes, or an explicit no-animation marker;
- semantic `UnitRef`/model identity needed by the baker;
- pinned Hero Studio/provider identity and workflow fingerprint;
- a voxel-store preview bake-schema version that is deliberately incremented when bake semantics change.

When the fingerprint matches and the expected assembly/animation assets exist, preview preparation loads and reuses them. If any input differs, an expected derived asset is missing, or the bake-schema version changes, only that model is rebuilt.

Candidate preparation does not run global stale-directory cleanup. Full-grid preparation may continue to remove directories absent from the complete published plan because only full mode has enough information to classify store-wide baked directories as stale.

Fingerprint metadata is ignored derived state. Deleting the baked root or metadata always remains a valid way to force a clean rebuild.

**Alternative considered:** compare timestamps only. Rejected because checkout/copy operations and deterministic regeneration can change timestamps without changing content, while stale bytes can survive misleading timestamps.

### 4. Split Generate from proof rendering

The repository Tool CLI changes as follows:

- `generate <asset-id>`: compile current effective source and write canonical generated VOX plus generated animation manifest only;
- `proof <asset-id>`: require current valid generated content, then render the existing standalone and parts proof set from the same effective source authority.

`proof` does not silently repair stale generated output. If source/pose authority and generated siblings disagree, it fails at generation and instructs the caller to run Generate first. This preserves the canonical stage order and makes proof rendering an intentional downstream operation.

Existing proof directories and proof validation contracts remain unchanged. Source edits invalidate proof through existing current-input/seal validation; splitting the commands does not make old proof acceptable.

All repository docs, scripts, tests, and OpenSpec workflow examples that currently rely on `generate` producing proof are migrated in the same change. No long-lived compatibility alias is retained because two Generate meanings would preserve workflow ambiguity.

**Alternative considered:** keep current `generate` behavior and add `generate-fast`. Rejected because the canonical pipeline already separates Generate from Runtime Presentation Proof; the old command semantics are the mismatch this change is correcting.

### 5. Structural boundedness is tested; wall-clock targets are benchmark acceptance

Automated tests will prove bounded behavior without depending on machine speed:

- focused candidate planning reports/evaluates only candidate ids and required peers;
- standalone candidate planning does not invoke full-store compatibility/health evaluation;
- request-local compilation happens once per equivalent asset/composition key;
- repeated Unity bake with the same fingerprint reuses assets;
- candidate bake does not delete unrelated baked directories;
- changed VOX/animation/provider/bake-schema input invalidates reuse;
- `generate` no longer writes proof images and `proof` refuses stale generated content.

Local benchmark acceptance then measures the real repository:

- retain the current baseline numbers in the change evidence;
- target `preview-plan --candidate model.grave-warden-01` below 5 seconds after implementation on the same machine/repository state;
- verify `asset-status` does not materially regress from the current ~4.1 second baseline;
- exercise the current `model.ash-cultist-01` candidate through non-mutating focused planning/bake/capture measurements, and use disposable test fixtures for mutation-sensitive generate/proof/seal semantics;
- run canonical full scan/verify and full Unity validation separately to prove aggregate behavior remains intact.

The 5-minute model target is an operational median for ordinary warm-Editor population work, not a flaky unit-test timeout. Models needing artistic rework or new shared pose authority remain expected outliers.

### 6. Keep process-start optimization secondary

After semantic O(store-size) work is removed, the Unity preview client may switch its Tool invocation to a no-build/current-built path where repository tooling can prove the binary is current. This is a secondary optimization only; correctness must not depend on a stale prebuilt executable, and it must not delay the primary bounded-plan/bake changes.

## Risks / Trade-offs

- **[Focused dependency closure omits a peer needed by current proof]** -> Centralize deterministic preview dependency resolution in Tool tests covering unified holder/attachment and general model interfaces; fail clearly if a required compatible peer cannot be resolved.
- **[Bake fingerprint misses an input that affects Unity output]** -> Include provider identity plus an explicit bake-schema version, and make missing/unknown metadata fall back to rebake rather than reuse.
- **[Caching provisional and production pose composition together changes semantics]** -> Key effective compilation by composition mode and only share entries when the complete effective-input mode is equivalent.
- **[Generate/proof CLI split breaks existing repo automation]** -> Treat it as an intentional repository CLI break, migrate every in-repo caller/document/test atomically, and reject the old implicit behavior rather than carrying ambiguous aliases.
- **[Wall-clock target varies by machine load]** -> Use structural tests as correctness gates and record benchmark measurements as local acceptance evidence, not CI pass/fail thresholds.
- **[Incremental derived state becomes difficult to debug]** -> Keep all bake caches disposable and provide clean full refresh semantics; a missing fingerprint always rebakes rather than attempting repair.

## Migration Plan

1. Add regression/measurement coverage for current candidate planning, compile counts, proof side effects, and Unity rebake behavior.
2. Introduce the request-local evaluation context and migrate focused status/preview evaluation onto it without changing outputs.
3. Replace candidate `BuildPreviewPlan` full-scan behavior with the bounded dependency-closure path; retain the existing no-candidate full-plan path.
4. Add per-model bake fingerprints and reuse, then separate candidate cleanup from full-plan stale cleanup.
5. Split `generate` and new `proof` CLI semantics; migrate all repository callers, workflow docs, and tests.
6. Run focused Tool/Unity tests and benchmark candidate planning against the recorded baseline.
7. Benchmark the existing `model.ash-cultist-01` candidate without changing its authoritative source/review state, and validate the complete generate/proof/seal sequence on disposable test fixtures.
8. Run full Tool tests, `scan --write`, `verify`, OpenSpec validation, and full Unity preview/editor validation to confirm no aggregate contract regression.

Rollback is a normal code revert. Bake fingerprint metadata and all Unity baked output are disposable; no authoritative asset migration is required.
