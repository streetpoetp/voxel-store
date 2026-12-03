# Styles

Styles own reusable visual grammar and concrete repository-owned visual reference authority. Classification scopes do not own model identity.

## Active schema

Style v5 keeps common family authority and adds explicit reusable `style.profile` plus selector-scoped authority:

```yaml
version: 5
id: example-style.v1
commonReferences:
  - common.png
scopes:
  - id: city-building
    profile: city.simulation.v1
    selector:
      domain: city
      role: building
      morphology: structure
    references:
      - structure.png
    targetReferences:
      - structure-target.png
    traits:
      - architectural
```

Applicable authority is common references plus every scope whose `profile` equals the model's `style.profile` and whose selector matches, in declaration order with deterministic duplicate-path removal. The same selector semantics used by Collection v2 apply here: optional `kind`, `domain`, `role`, `morphology`, `form`, and all-of `traitsAll`.

Style family is the shared voxel-art grammar; style profile is the reusable game-purpose visual language beneath that family. Profiles use reusable names such as `combat.dungeon.v1` and `city.simulation.v1`, never consuming-project names. Style evidence provenance includes only references that actually apply to the model. Changing an unrelated profile/scope does not stale that model's accepted visual evidence.

Do not create empty profile/scopes as placeholder authority. Defense/shared style profiles are introduced only when concrete accepted visual authority exists.
