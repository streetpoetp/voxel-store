# Voxel Store Agent Contract

`voxel-store` is a source-authoritative library for reusable voxel visual assets. It is not a game project and it does not own a voxel runtime.

## Authority

- `Store/**`, `Collections/**`, `Styles/**`, `toolchain/**`, `Assets/**/asset.yaml`, accepted `Assets/**/Reference/**`, editable `*.voxel.yaml`, optional editable `*.vox`, and optional editable `*.animation.yaml` are authoritative.
- `*.generated.vox` and `*.animation.generated.yaml` are machine-owned reproducible Hero.Voxel siblings. Never edit them manually and never move them to a separate generated-art tree.
- `Assets/**/Proof/**` is evidence. Visual PASS must be explicitly sealed against exact input hashes; compilation alone is not visual acceptance.
- `Catalog/*.generated.json` is derived state. Never use it as the sole authority for identity, compatibility, collection coverage, or publication.

## Domain ownership

- `Assets/**` owns reusable product content, including model-owned physical attachment frames and attachment metadata.
- `Styles/**` owns reusable visual grammar; a collection is not a style family.
- `Collections/**` owns desired reusable asset coverage; collections select assets but do not contain or own their published identity.
- `Store/**` owns global store configuration, numeric authoring policy, reusable animation profile/template policy, and retired identity history.
- `Store/animation-profiles.yaml` owns reusable visual pose-family/loop policy. Pose-family names are opaque model-local animation addresses; only a terminal canonical `.V<n>` suffix identifies an authored take variant. `Store/AnimationTemplates/*.yaml` owns versioned reusable choreography for those families; template approval evidence binds a reviewed revision/provider/adaptation contract. Each asset manifest selects one applicable profile. Template-managed `*.voxel.yaml` stays geometry-only; Tool composes the selected template plus any explicit local override into an effective in-memory VoxelSpec for Hero.Voxel compilation.
## Canonical model identity

- Active reusable models live at `Assets/Avatars/<ModelName>` or `Assets/Equipment/<ModelName>` and use `source.base: ./Source/<ModelName>`.
- `ModelName` is UpperCamel with optional acronym and decimal runs. Tool derives one lowercase kebab `ModelKey`, for example `Wraith01 -> wraith-01`, `FoundationGuard01 -> foundation-guard-01`, `WarPick01 -> war-pick-01`, and `Rifle02 -> rifle-02`.
- Active ids are exactly `avatar.<ModelKey>` or `equipment.<ModelKey>`. Active UnitRefs are exactly `voxel-store/avatar/<ModelKey>` or `voxel-store/equipment/<ModelKey>`.
- Do not put collection/origin/game namespaces such as `dungeon`, `foundation`, or `humanoid` into reusable asset identity unless that word is literally part of `ModelName`.
- A later non-semantic repository move does not rename published identity while kind and canonical ModelName stay unchanged. Renaming ModelName or changing kind is an explicit identity migration and the old id/UnitRef pair must be retired.

## Production authoring

- New production models are authored from current `Collections/**`, `Styles/**`, the applicable model-owned socket/Mount attachment contract, explicit asset intent, and a newly accepted asset-specific Product Target.
- Do not use another asset or an experimental/template asset as upstream visual/model authority for a new production asset.
- Product Target precedes construction, density, VoxelSpec, proof, compatibility, and publication. Do not model first and create or simplify the target afterward to justify the model.

## Hero.Voxel boundary

- Hero Studio/Hero.Voxel is the only VoxelSpec parser/compiler, preview authority, generated VOX writer, animation-manifest writer, and downstream Unity bake/runtime technology.
- Resolve Hero Studio/Hero.Voxel from the repository-owned `Dependencies/hero-studio` Git submodule and verify it against `toolchain/hero-voxel.lock.yaml`. Initialize it with `git submodule update --init --recursive`; do not use a developer-local Hero Studio checkout as production dependency authority.
- Before agent-driven reference or source authoring, read the canonical `Dependencies/hero-studio/src/client/unity/docs/voxel-art-workflow.md` from that pinned submodule. Do not copy that document's semantic rules into store skills.
## Content boundary

- Store metadata may own visual identity, style family, palette, bounds, physical compatibility family, mount sockets, and authoring evidence.
- Do not add damage, rarity, class, inventory rules, AI, progression, economy, combat balance, or other game-specific semantics.
- Avatars and equipment are independent assemblies. Do not create precomposed avatar/equipment variants or per-pair correction records.
- Resolve animation authority at Intent before Source: Tool enumerates structurally compatible profiles, while the agent/human makes the semantic choreography choice. Reuse first; extend an existing equipment profile when only a compatible form is missing; create a profile only for a genuinely new motion archetype; treat `new-family-required` as an explicit design stop. Do not invent pose families merely for uniformity. At Source, author geometry/pivots/sockets only and consume current approved reusable templates for the resolved profile. Tool composes the default plus V1/V2/V3 as meaningfully different effective takes without copying curves into model YAML. An explicitly selected candidate may use a provisional template only for comparison proof; provisional pose animation cannot publish.
## Maintenance

- Begin from deterministic `Tool` scan/plan output.
- Repair broken published assets before filling selected-collection gaps.
- One maintenance invocation owns at most one asset-scoped creative/repair job.
- A failed gate stays with the same asset and earliest owning stage; do not silently skip to the next asset.
- A healthy/no-gap store is a valid no-op.
