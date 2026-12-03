# Tasks

## 12. Final coverage and cutover

- [ ] 12.1 Re-scan the inactive target Collection and verify exactly 336 unique healthy published models from disjoint coverage groups: model humanoid=99, creature=72, structure=80, prop=71, and combat equipment-role item=14; independently verify combat rigid-holder=11 as an overlapping humanoid subset and confirm all six requirements have zero required deficit.
- [ ] 12.2 Audit repository/proof growth, compatibility pair count, generated catalog size, and focused/full-scan consistency; verify no generated state became authority and no unintended compatibility explosion occurred.
- [ ] 12.3 Atomically select `dungeon-city-foundation.v1` only after its target-health precondition passes, and verify a failed cutover test leaves the previous Collection selected.
- [ ] 12.4 Run final full Tool tests/verify, Hero.Voxel pinned-provider tests required by the changed contract, Unity runtime/editor tests, and graphical capture/reviewer proof; verify the selected dungeon-city foundation is healthy and no APK is built.
- [ ] 12.5 Regenerate derived Catalog/health outputs and review the final diff; verify all 336 unique target models retain canonical taxonomy-neutral `model.*` identities, requirement minima are not summed across overlapping selectors, and unrelated pre-existing working-tree changes are untouched.

## Workflow follow-up

- After the selected Collection is healthy and final Tool/Unity verification passes, the apply workflow automatically validates, syncs/archives, commits scoped work, fetches/reconciles upstream, pushes, and verifies publication.
