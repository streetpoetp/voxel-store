# Styles

Styles own reusable visual grammar and concrete repository-owned visual reference authority. Classification scopes do not own model identity.

## Versions

Style v3 remains valid and is still used by `low-resolution-voxel.v1` for current published avatar/equipment content.

Style v4 adds selector-scoped authority for general models without changing the meaning of common references:

```yaml
version: 4
id: example-style.v1
commonReferences:
  - common.png
scopes:
  - id: structure
    selector:
      morphology: structure
    references:
      - structure.png
    targetReferences:
      - structure-target.png
    traits:
      - architectural
```

Applicable authority is common references plus every matching scope in declaration order, with deterministic duplicate-path removal. The same gameplay-neutral selector semantics used by Collection v2 apply here: optional `kind`, `morphology`, `form`, and all-of `traitsAll`.

Style evidence provenance includes only references that actually apply to the model. Changing an unrelated selector scope does not stale that model's accepted visual evidence.

Do not create empty selector scopes as placeholder authority. The current `Styles/low-resolution-voxel.v1/style.yaml` intentionally stays v3 in the catalog-foundation change; real citizen/building/creature scopes belong to the later population change when their visual references exist.
