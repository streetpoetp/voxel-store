# Proposal

## Why

Hand-held equipment currently guarantees only a physical `Mount`, while humanoid owned-part presentation expects exact grip targets such as `Grip.Primary`. This leaves most of the equipment catalog physically attachable but unable to drive the owning upper limb, as demonstrated by BoneSentinel + Axe03.

Establish a production-style hand-held equipment contract so attachment authority and hand-presentation authority are both explicit and reusable across the store.

## What Changes

- Require every equipment asset whose attachment capability is `Hand` to author both:
  - `Mount` as the existing physical attachment anchor.
  - `Grip.Primary` as the exact presentation target for the primary holding upper limb.
- Keep `Grip.Primary` presentation-only: it does not become an attachment capability, child anchor, gameplay role, or replacement for `Mount`.
- Allow `Grip.Secondary` as an optional exact presentation target for equipment intentionally held by a second hand.
- Standardize humanoid hand-slot reference intent so the slot-owning upper limb targets `Grip.Primary`, while the opposite upper limb may target `Grip.Secondary` on the same attachment when that exact target exists.
- Preserve current optional-reference behavior for `Grip.Secondary`: one-handed equipment remains fully compatible when it omits the secondary grip.
- Reject publication of `Hand` equipment that lacks exact `Grip.Primary`; do not silently infer or substitute `Mount` as the grip target.
- Migrate the current hand-held equipment pool to explicit `Grip.Primary` targets, beginning with the existing Axe03 pilot. Each target is authored/reviewed per model; copying `Mount` is allowed only when it is already the correct primary holding point.
- Author `Grip.Secondary` only where current model intent/evidence demonstrates a genuine second-hand hold. Do not infer two-handed behavior from form/classification names.
- Refresh only affected pose/proof/compatibility/catalog evidence and add real-content coverage for one-handed and two-handed grip composition.
- Keep the character visual structure unchanged: `Body + UpperLimb.Left + UpperLimb.Right`; no extra limb split, skeleton, elbow joint, or IK chain.
- Keep the existing attachment-level `referenceInfluence` behavior for this change. Independent per-hand reference weighting is explicitly deferred.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `asset-publication`: Hand-attached equipment must publish an exact `Grip.Primary` reference-target socket in addition to `Mount`; `Grip.Secondary` remains optional and explicit. Missing primary grip is a publication failure rather than a runtime fallback.
- `asset-compatibility`: Standardize how humanoid upper-limb references use `Grip.Primary` and optional `Grip.Secondary` on one compatible attachment, while preserving capability/side matching and existing partial-target semantics.

## Impact

- Current equipment sources under `Assets/Equipment/**`: all `Hand` attachment assets receive reviewed `Grip.Primary` authoring; selected genuinely two-handed assets may receive `Grip.Secondary`.
- `Assets/Models/BoneSentinel01/asset.yaml` and durable humanoid authoring guidance: hand slots can declare local-primary plus opposite-secondary reference intent without changing model identity or part structure.
- Tool validation/publication code gains one compiled-content rule: `Hand` equipment requires exact `Grip.Primary`; no manifest/schema version change is required.
- Compatibility/proof/catalog evidence for affected equipment and humanoid pairs becomes stale and must be refreshed under the new convention.
- Existing preview/reviewer code already applies all resolved part references and should require no architectural change.
- No Hero Studio/Composite API change, no consumer API change, no equipment stable-id change, no automatic `Mount -> Grip.Primary` runtime fallback, no per-hand weighting change, and no APK/AAB build.
- The existing uncommitted Axe03 grip sample is treated as the first pilot input during apply; unrelated Hero Studio submodule, SDF, and runtime preview-catalog residue remain outside this change.
