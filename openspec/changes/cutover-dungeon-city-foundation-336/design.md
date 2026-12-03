# Design

## Context

See proposal.md - Why. The bootstrap milestone established dungeon-city-foundation.v1 as an inactive target and left combat-foundation.v1 selected. The eight independent population waves supply the remaining assets. The final selection is a controlled migration, not an ordinary authoring step.

## Goals / Non-Goals

**Goals:**

- Prove exact target coverage and health before changing selection.
- Make selection change conditional and atomic from the store's perspective.
- Preserve a known rollback selection until final integration verification passes.

**Non-Goals:**

- Creating or repairing assets in this change.
- Changing Collection selectors or minimums.
- Weakening full-store verification based on focused status results.

## Decisions

1. **All wave changes are prerequisites.** Do not start cutover until all eight population-wave changes are complete and archived/reviewed.
2. **Unique inventory and selector coverage are separate proofs.** Re-scan the target Collection and verify exactly 336 unique healthy models. The disjoint unique-count basis is humanoid=99 + creature=72 + structure=80 + prop=71 + combat equipment-role item=14. Verify the sixth selector, combat rigid-holder=11, separately because it overlaps the humanoid population. Do not sum all six minima or infer coverage from task counts/generated Catalog.
3. **Selection changes only after a healthy precondition.** Keep combat-foundation.v1 selected if target coverage or health fails.
4. **Rollback is explicit.** If post-selection verification fails, restore combat-foundation.v1 and re-run full verification. Published reusable assets remain valid and are not deleted.

## Risks / Trade-offs

- **A stale derived Catalog can misstate coverage** -> regenerate derived outputs from authoritative Store data and run full Tool verification.
- **A partial selection update could leave the store unhealthy** -> use the existing guarded cutover operation and verify failure leaves the prior selection unchanged.
- **Unity preview can disagree with Tool publication** -> require both Tool and Unity runtime/editor verification before completion.

## Migration Plan

1. Confirm all prerequisite population-wave task lists are complete.
2. Re-scan and verify exactly 336 unique healthy published models from the disjoint morphology/equipment-role groups, then independently verify all six Collection requirements have zero deficit, including rigid-holder=11 as an overlapping humanoid subset.
3. Review repository/proof growth and generated-state consistency.
4. Perform the guarded Collection selection change.
5. Run final full Tool, provider, Unity, and graphical reviewer verification.
6. If any post-cutover gate fails, restore combat-foundation.v1 and verify rollback.
