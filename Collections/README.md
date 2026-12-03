# Collections

Collections describe desired reusable model coverage. They never own model identity or asset filesystem placement.

## Active schema

Active Collections use v2 selector/count coverage:

```yaml
version: 2
id: dungeon-city-foundation.v1
requirements:
  - id: city.structure
    selector:
      morphology: structure
      traitsAll:
        - static
    minimum: 36
    required: true
```

Supported selector fields are `kind`, reusable `domain`, `role`, `morphology`, `form`, and `traitsAll`. Matching is conjunctive; omitted fields are unconstrained and `traitsAll` is set-based. Active assets are all `kind: model`; domain/role express presentation purpose without making a Collection the owner of those models.

A scan counts healthy published models that match each requirement and derives `matchedCount`, `minimum`, and exact `deficit`. One model may satisfy several independent requirements. Generated counts are not authority.

A large deficit does not authorize batch creative work: maintenance still selects at most one bounded asset job per invocation.

Collections may reuse the same model across games when its geometry/style/interface/pose contracts are acceptable unchanged. They do not create project-specific model identities or filesystem paths.
