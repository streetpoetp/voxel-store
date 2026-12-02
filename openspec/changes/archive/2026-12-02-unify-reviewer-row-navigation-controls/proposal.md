# Proposal: Unify reviewer row navigation controls

## Why

Focus mode currently uses different interaction patterns across its four review dimensions: Model and Pose have previous/next buttons with passive value labels, while Socket and Content have direct dropdown selectors only. This makes the bottom deck inconsistent and forces users to switch interaction styles depending on the row.

## What Changes

Give every applicable Model, Socket, Content, and Pose row the same interaction grammar:

```text
row label   ‹   [ current value ▾ ]   ›   Auto
```

- Model and Pose gain direct selectors while retaining their existing previous/next controls.
- Socket and Content gain previous/next controls while retaining their existing direct selectors.
- All four rows retain independent Manual/Auto modes.
- Direct selection and arrow navigation use the same underlying navigation transitions.
- Rows with one available choice keep the current value visible but disable unnecessary navigation.
- Non-applicable rows remain hidden as they are today.

## Expected Outcome

Humans can either browse sequentially with arrows or jump directly to a known model, socket, content assignment, or pose. The same row behavior is learned once and reused across the entire reviewer.

## Scope

This change is limited to the runtime Focus reviewer UI, its navigation/controller integration, responsive layout, and related runtime/editor/Focus proof coverage. It does not change the catalog schema, socket compatibility, pose definitions, autoplay ordering, camera ownership, or asset content.
