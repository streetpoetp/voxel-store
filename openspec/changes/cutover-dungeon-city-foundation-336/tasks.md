# Tasks

## 12. Final coverage and cutover

- [ ] 12.1 Re-scan the inactive target Collection and verify exactly 336 healthy published assets satisfy avatar=11, equipment=14, model humanoid=88, creature=72, structure=80, and prop=71 with zero required deficit.
- [ ] 12.2 Audit repository/proof growth, compatibility pair count, generated catalog size, and focused/full-scan consistency; verify no generated state became authority and no unintended compatibility explosion occurred.
- [ ] 12.3 Atomically select `dungeon-city-foundation.v1` only after its target-health precondition passes, and verify a failed cutover test leaves the previous Collection selected.
- [ ] 12.4 Run final full Tool tests/verify, Hero.Voxel pinned-provider tests required by the changed contract, Unity runtime/editor tests, and graphical capture/reviewer proof; verify the selected dungeon-city foundation is healthy and no APK is built.
- [ ] 12.5 Regenerate derived Catalog/health outputs and review the final diff; verify all 311 new ModelNames remain taxonomy-neutral `model.*` identities and unrelated pre-existing working-tree changes are untouched.

## Workflow follow-up

- Archive this change only after the selected Collection is healthy and final Tool/Unity verification is reviewed.
