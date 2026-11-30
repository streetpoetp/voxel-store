# Design

## Context

See proposal.md - Why. The bootstrap change provides canonical model identity, style, root, pose-profile, focused-status, and inactive target-Collection contracts. This change is limited to the dungeon structure wave; it does not introduce a new authoring pipeline.

## Goals / Non-Goals

**Goals:**

- Complete the 32 dungeon structures in this wave through the existing canonical workflow.
- Preserve reusable identity and physical-interface authority.
- Make the wave independently reviewable and verifiable.

**Non-Goals:**

- Changing Tool, Hero.Voxel, pose-profile, style, or Collection contracts.
- Selecting dungeon-city-foundation.v1.
- Adding game-specific role, faction, AI, economy, or balance metadata.
- Building an APK.

## Decisions

1. **One asset-scoped job at a time.** Each model task owns one asset from Product Target through publication and proof. A failed gate remains with that asset; it is not skipped.
2. **Existing authority only.** Resolve style and pose authority from the current Store profiles and Collections. Add interfaces only when the model physically justifies them.
3. **Focused checks during authoring, full checks at wave completion.** Use asset-status for bounded iteration; the final wave task runs full Tool verification and Unity preview/editor verification.
4. **No early Collection cutover.** The target Collection remains inactive while any population wave is incomplete.

## Risks / Trade-offs

- **Creative/proof growth can make the repository large** -> keep the wave bounded, avoid unnecessary compatibility pairs, and review generated/proof growth at wave completion.
- **Classification may be mistaken for game semantics or attachment authority** -> keep model metadata gameplay-neutral and declare only physically supported interfaces.
- **A static asset may receive fabricated animation** -> omit poseProfile and animation evidence when presentation is intentionally static.

## Migration Plan

1. Complete the asset tasks in this wave in their listed order.
2. Run full Tool verification, target-Collection coverage/status checks, and Unity preview/editor verification.
3. Review the complete wave diff and archive this change.
4. Leave the selected Collection unchanged; final selection belongs to cutover-dungeon-city-foundation-336.
