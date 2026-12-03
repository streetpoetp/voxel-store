# Voxel Store Agent Contract

`voxel-store` is a source-authoritative library for reusable voxel visual assets. It is not a game project and it does not own a voxel runtime.

## Authority

- `Store/**`, `Collections/**`, `Styles/**`, `toolchain/**`, `Assets/**/asset.yaml`, accepted `Assets/**/Reference/**`, editable `*.voxel.yaml`, optional editable `*.vox`, and optional editable `*.animation.yaml` are authoritative.
- `Assets/**/Generated/*.vox` and `Assets/**/Generated/*.animation.yaml` are machine-owned reproducible Hero.Voxel outputs. Never edit them manually; delete/regenerate them from current Store authority instead.
- `Assets/**/Proof/**` is evidence. Visual PASS must be explicitly sealed against exact input hashes; compilation alone is not visual acceptance.
- `Catalog/*.generated.json` is derived state. Never use it as the sole authority for identity, compatibility, collection coverage, or publication.

## Domain ownership

- `Assets/**` owns reusable product content, including model-owned physical attachment frames and attachment metadata.
- `Styles/**` owns reusable visual grammar; a collection is not a style family.
- `Collections/**` owns desired reusable asset coverage; collections select assets but do not contain or own their published identity.
- `Store/**` owns global store configuration, numeric authoring policy, reusable pose-profile/pose-set policy, and retired identity history.
- `Store/pose-profiles.yaml` owns reusable visual pose-family/loop policy. Pose-family membership is explicit data, while every take has one unique descriptive model-local runtime name; Tool never derives family, side, variant, gameplay, or fallback meaning by parsing the take name. `Store/Poses/*.yaml` owns versioned reusable choreography for those families; pose approval evidence binds a reviewed revision/provider/adaptation contract. Legacy avatar/equipment manifests and pose-authored general models select one applicable `poseProfile`; a v4 general model may omit it to declare intentionally static presentation. Pose-managed `*.voxel.yaml` stays geometry-only; Tool composes the selected reusable pose set plus any explicit local override into an effective in-memory VoxelSpec whose Hero.Voxel clips preserve exact `Name` + `Family`.
## Canonical model identity

- Existing reusable avatar/equipment models remain valid at `Assets/Avatars/<ModelName>` and `Assets/Equipment/<ModelName>`. Taxonomy-neutral general models use manifest v4 at exactly one morphology grouping level: `Assets/Models/Humanoids|Creatures|Structures|Props/<ModelName>`. The group must match `classification.morphology`, is organizational only, and never enters identity. Do not add deeper collection/origin/form/trait/game taxonomy directories. Every form uses `source.base: ./Source/<ModelName>`.
- `ModelName` is UpperCamel with optional acronym and decimal runs. Tool derives one lowercase kebab `ModelKey`, for example `Wraith01 -> wraith-01`, `FoundationGuard01 -> foundation-guard-01`, `WarPick01 -> war-pick-01`, and `Rifle02 -> rifle-02`.
- Existing avatar/equipment ids remain exactly `avatar.<ModelKey>` / `equipment.<ModelKey>` with UnitRefs `voxel-store/avatar/<ModelKey>` / `voxel-store/equipment/<ModelKey>`. New general-model identity is exactly `model.<ModelKey>` with UnitRef `voxel-store/model/<ModelKey>`.
- Do not put collection/origin/game/classification namespaces such as `dungeon`, `foundation`, `humanoid`, `citizen`, or `building` into reusable identity unless that word is literally part of `ModelName`. General-model `classification` is selector metadata, not identity.
- A later non-semantic repository move does not rename published identity while kind and canonical ModelName stay unchanged. Renaming ModelName or changing kind is an explicit identity migration and the old id/UnitRef pair must be retired.

## Production authoring

- New production models are authored from current `Collections/**`, `Styles/**`, applicable model-owned physical interfaces, explicit asset intent, and a newly accepted asset-specific Product Target.
- Do not use another asset or an experimental/template asset as upstream visual/model authority for a new production asset.
- Product Target precedes construction, density, VoxelSpec, proof, compatibility, and publication. Do not model first and create or simplify the target afterward to justify the model.

## Hero.Voxel boundary

- Hero Studio/Hero.Voxel is the only VoxelSpec parser/compiler, preview authority, generated VOX writer, animation-manifest writer, and downstream Unity bake/runtime technology.
- Resolve Hero Studio/Hero.Voxel from the repository-owned `Dependencies/hero-studio` Git submodule and verify it against `toolchain/hero-voxel.lock.yaml`. Initialize it with `git submodule update --init --recursive`; do not use a developer-local Hero Studio checkout as production dependency authority.
- Before agent-driven reference or source authoring, read the canonical `Dependencies/hero-studio/src/client/unity/docs/voxel-art-workflow.md` from that pinned submodule. Do not copy that document's semantic rules into store skills.
## Content boundary

- Store metadata may own visual identity, style family, palette, bounds, gameplay-neutral morphology/form/traits, physical interface capability/side/frame names, and authoring evidence.
- Do not add damage, rarity, class, inventory rules, AI, progression, economy, combat balance, or other game-specific semantics.
- Avatars and equipment are independent assemblies. Do not create precomposed avatar/equipment variants or per-pair correction records.
- General v4 models may expose parent sockets, child anchors, both, or neither. Attachment participation comes only from compatible declared interfaces and exact authored Hero.Voxel frames; morphology, form, traits, Collection membership, or game meaning never invent a relationship.
- A v4 general model may keep canonical `Body` root/placement authority while owning rigid visual child parts. A parent socket may optionally declare zero or more gameplay-neutral `partReferences` from a direct owned-part anchor to an exact socket on an already compatible attached child. Empty/no-reference sockets remain valid; target sockets do not become compatibility capabilities or child anchors by naming alone. A missing exact target fails closed for that reference only: the ordinary compatible attachment remains valid, the affected root-owned part stays on its authored hierarchy, and no pair-specific correction is inferred.
- Weapon-capable v4 humanoids that expose owned `Hand.Left` / `Hand.Right` references MUST follow `Styles/low-resolution-voxel.v1/model-humanoid-hand-only-convention.md`: `Body` is visually torso-only, `Hand.*` contains hand geometry only, and graphical review must preserve visible empty separation between torso and hands. `Equip.Hand.*` remains Body-owned.
- A v4 general model with no `poseProfile` is intentionally static. Do not fabricate Idle clips, pose variants, pose review, or animation assets solely to make static buildings/props/environment satisfy the pipeline.
- Resolve pose authority at Intent before Source: Tool enumerates structurally compatible pose profiles, while the agent/human makes the choreography choice. Reuse first; extend compatible physical-form coverage when only a form is missing; create a pose profile only for a genuinely new choreography archetype; treat `new-family-required` as an explicit design stop. Do not invent pose families merely for uniformity. At Source, author geometry/pivots/sockets only and consume current approved reusable poses for the resolved profile. Tool composes the exact approved descriptive takes without copying curves into model YAML. Body and attachments keep independent model-local pose names; a consumer maps gameplay intent to ordered pose candidates at actor/loadout setup, resolves those names once to provider clip handles, and uses resolved handles on runtime hot paths without repeated string parsing/lookups or avoidable GC allocation. An explicitly selected candidate may use provisional pose authority only for comparison proof; provisional pose composition cannot publish.
## Maintenance

- Begin from deterministic `Tool` scan/plan output.
- Repair broken published assets before filling selected-collection gaps.
- Collection v2 may express reusable coverage as gameplay-neutral selector + positive minimum count. Generated matched counts/deficits are derived; the Collection remains authority and does not own matching model identity.
- One maintenance invocation owns at most one asset-scoped creative/repair job.
- A failed gate stays with the same asset and earliest owning stage; do not silently skip to the next asset.
- A healthy/no-gap store is a valid no-op.
