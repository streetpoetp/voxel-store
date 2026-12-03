---
name: voxel-store-create-model
description: Compatibility entrypoint for one direct new-production voxel asset request; establish the asset intent, then delegate the same job to voxel-store-pipeline.
---

# Voxel Store Create Model

Use this skill only when the caller directly requests one new production asset in `voxel-store`.

1. Read `AGENTS.md` and `WORKFLOW.md`.
2. Confirm the request owns exactly one new production asset job. Establish one complete v5 Model Intent before Product Target: ModelName, reusable domain/role/morphology, reusable classification traits, optional form, style family/profile, optional interface profile, static/pose presentation, and pose profile/families when pose-authored. Run non-mutating Tool `model-intent`; do not continue until it is Product-Target-ready. Pose-profile resolution is only a subdecision of Model Intent: prefer explicit existing-profile reuse, then compatible physical-form extension, then explicit create-profile when the choreography archetype is genuinely new. `new-family-required` is a hard design block; do not silently invent taxonomy.
3. Keep this entrypoint limited to intent establishment. Do not maintain a second Product Target/construction/density/source/proof/compatibility/publication flow here.
4. Invoke `voxel-store-pipeline` for that same asset starting at **Intent**. The pipeline and its stage owners decide all downstream gates and any not-applicable stages.
5. If the pipeline reports a blocking authority/evidence/dependency, report that block for the same asset and stop rather than creating substitute evidence or another asset.

Examples:

- A new grounded combat humanoid using `Idle/WalkForward/Commit/Recoil/Collapse` should normally reuse `model.humanoid-combat` after its purpose/style intent resolves; do not create a profile because the model looks different.
- A new heavy `club` whose pose archetype matches `equipment.heavy` should resolve `extend-form` for that profile, then use the same asset as the exact candidate for any required form-scoped pose review.
- A genuinely different crawling combat humanoid whose existing pose families remain sufficient may resolve `create-profile` (for example `model.humanoid-crawling`), then establish/approve reusable pose coverage before normal Source composition resumes.
- A request that truly needs a pose capability absent from `Store/pose-profiles.yaml` resolves `new-family-required` and stops for explicit design work.

This skill exists for compatibility with direct prompts such as `create an axe`, `design a weapon`, or `create voxel model`; the canonical end-to-end production flow is owned by `voxel-store-pipeline`.
