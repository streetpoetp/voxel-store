# Design

## Context

See proposal.md - Why. The bootstrap change provides canonical model identity, style, root, pose-profile, focused-status, and inactive target-Collection contracts. This change is limited to the dungeon structure wave; it does not introduce a new authoring pipeline.

## Goals / Non-Goals

**Goals:**

- Complete the 31 listed dungeon structure ModelNames in this wave through the existing canonical workflow.
- Preserve reusable identity, combat/environment/structure purpose classification, shared style intent, and physical-interface authority.
- Make the wave independently reviewable and verifiable.

**Non-Goals:**

- Changing Tool, Hero.Voxel, pose-profile, style, or Collection contracts.
- Selecting dungeon-city-foundation.v1.
- Adding project-specific ownership, gameplay role, faction, AI, economy, or balance metadata. The reusable Store purpose role `combat/environment` is required classification, not game logic.
- Building an APK.

## Decisions

1. **One asset-scoped job at a time.** Each model task owns one asset from Model Intent through publication and proof. A failed gate remains with that asset; it is not skipped.
2. **Campaign defaults are reusable intent, not a roster.** `campaign.yaml` declares `combat/environment/structure`, `combat.dungeon.v1`, and static presentation; `tasks.md` alone owns ModelNames/order. Before Product Target, validate the next task ModelName with Tool `model-intent` against `dungeon-city-foundation.v1/model.structure`.
3. **Existing authority only.** Resolve style authority from the current Store profiles and Collections. Campaign defaults declare no pose profile or interface profile; add interfaces only when a model physically justifies them.
4. **Focused checks during authoring, full checks at wave completion.** Use asset-status for bounded iteration; the final wave task runs full Tool verification and Unity preview/editor verification.
5. **No early Collection cutover.** The target Collection remains inactive while any population wave is incomplete.

## Risks / Trade-offs

- **Creative/proof growth can make the repository large** -> keep the wave bounded, avoid unnecessary compatibility pairs, and review generated/proof growth at wave completion.
- **Classification may be mistaken for game semantics or attachment authority** -> keep model metadata gameplay-neutral and declare only physically supported interfaces.
- **A static asset may receive fabricated animation** -> omit poseProfile and animation evidence when presentation is intentionally static.

## Migration Plan

1. Complete the asset tasks in this wave in their listed order.
2. Run full Tool verification, target-Collection coverage/status checks, and Unity preview/editor verification.
3. Review the complete wave diff and archive this change.
4. Leave the selected Collection unchanged; final selection belongs to cutover-dungeon-city-foundation-336.
