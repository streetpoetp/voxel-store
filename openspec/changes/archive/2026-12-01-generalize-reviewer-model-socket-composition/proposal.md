# Proposal

## Why

The runtime reviewer still models composition as avatar/equipment/primary-weapon special cases even though the Store already normalizes physical composition through generic model sockets and anchors. Before the catalog expands to hundreds of dungeon/city models, the reviewer should manipulate the model's declared structure directly so any compatible root-socket composition can be inspected without adding new reviewer semantics for each asset type.

## What Changes

- Replace weapon-specific reviewer composition state with generic root-model socket assignments derived from each model's authored parent-socket definitions.
- Expose every authored root socket and every compatible child model/anchor pairing through reviewer navigation, including an explicit empty assignment.
- Allow the same child asset to be instantiated independently in multiple compatible sockets; reviewer composition is instance-based rather than unique-model-id based.
- Replace the specialized Weapon row with generic Socket and Content rows while retaining Model and Pose review.
- Make Pose operate on the currently inspected model instance so root and attached instances retain independent animation selection/playback.
- Keep composition transient: changing socket/content/pose selections never alters Store authoring, compatibility, baking, proof, seal, or publication state.
- Reuse the existing normalized capability/side/frame compatibility contract for legacy avatar/equipment and future general-model interfaces; do not hard-code Hand, weapon, holder, or primary/offhand concepts.
- Do not enumerate the Cartesian product of complete loadouts. Every valid socket/content choice must be reachable independently through the reviewer.
- Limit this change to root-socket composition supported by the current Hero.Voxel actor. Recursive child-of-child socket composition is explicitly out of scope until the provider supports hierarchical actor bindings.

## Capabilities

### New Capabilities

None.

### Modified Capabilities

- `runtime-model-reviewer`: generalize Focus composition and navigation from avatar/equipment/weapon semantics to model-defined root sockets, compatible child choices, instance-local pose review, and transient generic composition state.

## Impact

- Runtime reviewer catalog data will replace weapon-specific choice fields with prepared structural socket/choice data.
- Editor preview preparation will enumerate root parent sockets and compatible child anchors/models using existing normalized capability/side/frame rules.
- Focus navigation/UI will evolve from `M/P/W` to generic `M/S/C/P` rows while preserving the compact single-layer interaction model.
- Focus presentation will rebuild root-level Hero.Voxel attachments from transient per-socket assignments and keep model-instance animation tracks independent.
- Existing legacy avatars/equipment remain reviewable through the current normalization layer; no Store asset-format or compatibility-rule change is required.
- The recently completed compact reviewer change is the UI/state baseline; its primary-weapon specialization is superseded by this generic socket/content model.
- No Hero Studio hierarchical actor change and no implicit Android APK build are part of this change.
