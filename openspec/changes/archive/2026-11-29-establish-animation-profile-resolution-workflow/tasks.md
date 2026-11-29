# Tasks

## 1. Profile resolution query and decision contract

- [x] 1.1 Add Tool authoring-intent/profile-resolution contracts that accept kind, optional equipment form, required/optional semantic families, and optional proposed profile identity; verify unit tests cover valid avatar/equipment requests, missing intent, unknown families, and invalid proposed ids.
- [x] 1.2 Implement deterministic candidate enumeration that classifies structurally valid existing profiles as reuse or extend-form candidates and reports structural exclusion reasons without auto-selecting semantic choreography; verify tests cover ambiguous avatar profiles with identical family sets and equipment form-extension candidates.
- [x] 1.3 Add explicit resolution outcomes for reuse, extend-form, create-profile, and new-family-required, including selected/proposed profile, family inventory, and rationale fields; verify serialized output is stable and incomplete intent cannot silently produce a taxonomy-changing decision.
- [x] 1.4 Expose the resolution query through the Tool CLI for both direct intent input and existing-asset inspection, and document the command in WORKFLOW.md; verify the documented examples return parseable JSON against the current profile catalog.

## 2. Safe reusable-authority mutation

- [x] 2.1 Implement a validated equipment-profile form-extension operation that edits only the selected profile form list, validates the full resulting animation profile policy, writes atomically, and performs no write without explicit mutation intent; verify tests cover success, duplicate form, avatar misuse, unknown profile, and rollback-on-validation-failure.
- [x] 2.2 Implement a validated create-profile operation for existing global families with id/kind/forms/required/optional/brief validation and atomic policy write; verify tests cover avatar/equipment creation, duplicate id, unknown family, invalid form rules, empty brief, and unchanged existing profiles.
- [x] 2.3 Keep new global animation-family creation outside automatic profile mutation and surface new-family-required as a hard unresolved authority outcome; verify tests prove profile creation cannot smuggle unknown families into policy.
- [x] 2.4 Revalidate the current template library and all existing asset profile resolutions after any profile-policy mutation so shared authority cannot silently break published assets; verify mutation tests fail and leave policy unchanged when existing catalog/template contracts would become invalid.

## 3. Canonical workflow integration

- [x] 3.1 Update voxel-store-create-model and the shared pipeline so Intent queries profile resolution before Product Target/Source work and prefers reuse, then extend-form, then explicit create-profile; verify skill examples cover an existing profile, a new equipment form, and a genuinely new profile without creating unnecessary taxonomy.
- [x] 3.2 Route extend-form and create-profile outcomes into the existing exact-candidate template-development path instead of a new lifecycle: provisional composition, candidate capture, visual review, template approval, production composition, then normal Source/generation; verify an integration fixture cannot publish before current template approval and resumes through the ordinary path after approval.
- [x] 3.3 Update maintenance routing so a selected asset retains ownership while required shared profile/template authority is being established, and surface profile-resolution state instead of an opaque source failure where applicable; verify maintenance simulation never skips to a second asset while the selected asset has unresolved reusable animation authority.
- [x] 3.4 Correct AGENTS.md, WORKFLOW.md, animation-template guidance, and pipeline/maintenance skills to state that Store owns profiles/templates, asset manifests select profiles, model YAML remains geometry-only, and Tool composes effective animation; verify repository guidance no longer claims model source owns animation curves.
- [x] 3.5 Add workflow-level tests/simulations showing direct creation and maintenance produce equivalent profile-resolution outcomes from equivalent intent; verify reuse performs no Store-policy mutation, extend-form mutates only form scope, create-profile establishes reusable policy then requires template approval, and new-family-required stops explicitly.

## 4. Integration and regression

- [x] 4.1 Run the full Voxel Store Tool regression suite and strict OpenSpec validation; verify all tests pass and the change has no spec or diff-hygiene errors.
- [x] 4.2 Run scan/verify against the unchanged current catalog after the new workflow ships; verify all 25 existing assets remain published, required animation coverage is complete, compatibility remains current, and NextJob is null when no new asset job is introduced.
- [x] 4.3 Exercise representative end-to-end authoring simulations for reuse, equipment form extension, and new-profile creation through the current candidate-template review boundary; verify each reports the expected next action and no path modifies Hero Studio or writes animation curves into model YAML.
