# Collections

Collections describe desired reusable model coverage. They never own model identity or asset filesystem placement.

## Versions

Collection v1 remains valid for the existing combat foundation and matches legacy `kind` plus optional equipment `form`.

Collection v2 adds gameplay-neutral selector/count coverage:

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

Supported selector fields are `kind`, `morphology`, `form`, and `traitsAll`. Matching is conjunctive; omitted fields are unconstrained and `traitsAll` is set-based.

A scan counts healthy published models that match each requirement and derives `matchedCount`, `minimum`, and exact `deficit`. One model may satisfy several independent requirements. Generated counts are not authority.

A large deficit does not authorize batch creative work: maintenance still selects at most one bounded asset job per invocation.

The current `combat-foundation.v1` remains selected until a separate population change intentionally introduces/selects the dungeon-city catalog.
