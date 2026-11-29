---
name: voxel-store-create-model
description: Compatibility entrypoint for one direct new-production voxel asset request; establish the asset intent, then delegate the same job to voxel-store-pipeline.
---

# Voxel Store Create Model

Use this skill only when the caller directly requests one new production asset in `voxel-store`.

1. Read `AGENTS.md` and `WORKFLOW.md`.
2. Confirm the request owns exactly one new production asset job. Establish the requested reusable form and asset-specific motion intent, then run Tool profile resolution at **Intent** before Product Target or Source work. Prefer an explicit existing-profile reuse decision, then compatible equipment-form extension, then explicit create-profile when the choreography archetype is genuinely new. `new-family-required` is a hard design block; do not silently invent taxonomy. Reusable animation-template development/application remains the shared pipeline's existing candidate/Source flow rather than a second creation flow.
3. Keep this entrypoint limited to intent establishment. Do not maintain a second Product Target/construction/density/source/proof/compatibility/publication flow here.
4. Invoke `voxel-store-pipeline` for that same asset starting at **Intent**. The pipeline and its stage owners decide all downstream gates and any not-applicable stages.
5. If the pipeline reports a blocking authority/evidence/dependency, report that block for the same asset and stop rather than creating substitute evidence or another asset.

Examples:

- A new grounded humanoid with the existing Idle/WalkForward/Attack/Hit/Death semantics should normally reuse an existing avatar profile after an explicit semantic choice; do not create a profile because the model looks different.
- A new heavy `club` whose motion archetype matches `equipment.heavy` should resolve `extend-form` for that profile, then use the same asset as the exact candidate for any required form-scoped template review.
- A genuinely different crawling avatar whose existing semantic families remain sufficient may resolve `create-profile` (for example `avatar.crawling`), then establish/approve reusable template coverage before normal Source composition resumes.
- A request that truly needs a semantic capability absent from `Store/animation-profiles.yaml` resolves `new-family-required` and stops for explicit design work.

This skill exists for compatibility with direct prompts such as `create an axe`, `design a weapon`, or `create voxel model`; the canonical end-to-end production flow is owned by `voxel-store-pipeline`.
