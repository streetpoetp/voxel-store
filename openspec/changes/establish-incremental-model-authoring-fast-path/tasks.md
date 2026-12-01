# Tasks

## 1. Request-local Tool evaluation

- [x] 1.1 Introduce a request-local evaluation context for Store policy, target/selected Collection inputs, provider resolution, pose-profile policy, pose library/approvals, repeated hashes, and effective compilation keyed by asset plus composition mode; add Tool tests proving a later command re-reads changed authoritative inputs while repeated consumers inside one command share the same effective result.
- [x] 1.2 Route focused asset health, full scan base-health evaluation, and compatibility evaluation through the request-local context without changing canonical gate results; verify existing focused-status and full-scan Tool tests pass and add instrumentation tests proving an equivalent asset/composition key is compiled once per logical operation.
- [x] 1.3 Remove redundant pose-policy/library/approval loads from request-local paths and verify representative pose-authored focused status returns byte/semantic-equivalent gate and pose coverage output to the pre-change behavior.

## 2. Bounded candidate preview planning

- [x] 2.1 Add a deterministic Tool-side preview dependency resolver that derives only directly required compatible peers from current physical interfaces; verify tests cover a standalone general model, legacy avatar/equipment composition, and general parent/child interfaces, including a clear failure when a required peer cannot be resolved.
- [x] 2.2 Change candidate `preview-plan` to use focused candidate evaluation plus the bounded dependency closure instead of full `Scan()`, while preserving the no-candidate full published plan; verify candidate-plan tests assert evaluated/planned ids contain only candidates and required peers and full-plan tests remain unchanged.
- [x] 2.3 Add regression coverage proving focused candidate planning writes no Catalog/health/compatibility authority and never claims Collection or whole-store health; verify `asset-status` and candidate planning remain read-only apart from explicitly derived preview outputs.
- [x] 2.4 Update `WORKFLOW.md` and Store preview guidance to document full versus focused preview-plan semantics; benchmark `preview-plan --candidate model.grave-warden-01` on the same repository/machine baseline and record a target result below 5 seconds while confirming focused `asset-status` does not materially regress from ~4.1 seconds.

## 3. Incremental Unity preview baking

- [x] 3.1 Define disposable per-model bake metadata and a deterministic fingerprint over generated VOX, optional generated animation manifest, UnitRef/model identity, pinned provider identity/workflow fingerprint, and explicit bake-schema version; add Editor tests proving identical inputs produce the same fingerprint and each covered input change invalidates it.
- [x] 3.2 Make `PreviewBake` reuse existing assembly/animation assets only when fingerprint metadata and expected derived assets are current, otherwise rebake only that model; verify Editor tests distinguish cache hit, missing-asset fallback, geometry change, animation change, provider change, and bake-schema change.
- [x] 3.3 Separate candidate cleanup from full-plan stale cleanup so focused preparation never deletes unrelated baked model directories while full Grid preparation may still remove derived directories absent from the complete plan; verify Editor tests preserve unrelated candidate-era assets and retain current full-refresh cleanup behavior.
- [x] 3.4 Update pose/reviewer capture preparation to consume the bounded candidate plan and incremental bake path, including required peers only; verify candidate capture tests no longer require all published models to be baked and current provider-attested capture/visual-review rules still run unchanged.
- [x] 3.5 Document fingerprinted derived-bake reuse and the clean full-refresh escape hatch in preview workflow docs, and verify deleting derived bake metadata/root still causes a successful deterministic rebuild without touching Store authority.

## 4. Separate Generate from proof rendering

- [x] 4.1 Change `generate <asset-id>` to write only canonical generated VOX and optional generated animation output, add `proof <asset-id>` for standalone/parts proof rendering, and verify Tool tests prove Generate creates no proof-image side effects while Proof produces the existing proof layout.
- [x] 4.2 Make `proof <asset-id>` validate that generated siblings are current for the same effective source/pose authority and fail at generation when they are stale instead of silently repairing them; verify tests cover source edits, pose-authority edits, missing generated output, and current generated output.
- [x] 4.3 Preserve existing proof-currentness, visual acceptance, sealing, compatibility, and publication behavior after the CLI split; verify source changes leave prior proof stale until Proof/capture and acceptance are refreshed and no asset becomes publishable solely because Generate succeeded.
- [x] 4.4 Migrate every in-repository command example, script, Tool test, and workflow assumption that relied on Generate implicitly rendering proof to the explicit Generate -> Proof sequence; verify repository text search finds no stale documented implicit-proof usage and the CLI help/error paths describe the new commands.

## 5. Integration and performance acceptance

- [x] 5.1 Run the focused Tool and Unity Editor test sets for request-local caching, bounded planning, incremental bake reuse, and Generate/Proof separation; verify all new structural boundedness tests pass without wall-clock thresholds.
- [x] 5.2 Benchmark the existing `model.ash-cultist-01` as a non-mutating real candidate through focused status, candidate planning, focused bake, and capture where its current gates permit; verify its source/review files and other pre-existing user changes remain untouched and record the focused-path timings.
- [x] 5.3 Exercise Generate -> Proof -> focused status/seal validation on disposable test fixtures and run repeated focused Unity bake to demonstrate a cache hit; verify the operational path supports the <=5 minute ordinary warm-Editor model-loop target without making that human/artistic target a CI timeout.
- [x] 5.4 Run full Tool tests, Tool build, canonical `scan --write`/full `verify` against an isolated clean authoritative baseline, OpenSpec strict validation, and applicable full Unity preview/EditMode validation; verify full-store behavior is unchanged, restore/preserve the existing AshCultist/ProjectSettings/Hero Studio dirty work, and do not build an APK.
