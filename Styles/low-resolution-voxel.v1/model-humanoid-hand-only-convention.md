# Humanoid Hand-Only Construction Convention

This document is the repository-owned construction authority for weapon-capable
general humanoids that expose owned `Hand.Left` / `Hand.Right` references.
It supplements the general low-resolution humanoid style reference without
changing ordinary humanoids that do not use owned hand references.

## Canonical part topology

```text
Body
├─ Hand.Left
│  └─ Hand.Left.Anchor
├─ Hand.Right
│  └─ Hand.Right.Anchor
├─ Equip.Hand.Left.0
└─ Equip.Hand.Right.0
```

## Canonical silhouette board

```text
                  HEAD
                   │
              ┌─────────┐
              │  BODY   │
              │  TORSO  │
              └─────────┘

        <---- clear empty space ---->

          [Hand.Left]   [Hand.Right]
```

`Body` is torso-only. It may contain ordinary torso thickness, chest armor,
cloak surface, ribs, belts, pelvis, legs, neck, head, helmet, and torso-local
decoration. It must not extend laterally into geometry whose visual role is an
arm root or arm segment.

`Hand.Left` and `Hand.Right` contain hand geometry only. Their neutral authored
positions remain visually detached from the torso, and their exact
`Hand.*.Anchor` frames may be set/cleared against equipment `Grip.*` targets.

## Required separation

```text
ALLOW                                  FORBID
-----                                  ------
torso-local armor/detail               lateral arm-root mass
head / torso / pelvis / legs           upper-arm geometry
detached Hand.Left / Hand.Right        forearm / wrist geometry
Body-owned Equip.Hand.* sockets        sleeve/bracer arm chains
exact Hand.* -> Grip.* references      any Body -> Hand visual bridge
```

Part names alone are not acceptance. A model that declares `Hand.*` but still
reads as a conventional rigid arm silhouette is non-conforming.

## Runtime/composition semantics

```text
equipment <-> Body socket
    attachment referenceInfluence

hand <-> equipment Grip
    Set/ClearRootPartReference
```

The equipment attachment remains Body-owned. Hand references remain exact and
binary. This convention does not add articulated arms, IK, hand weighting, or a
second attachment path.

## Review rule

Source/topology checks verify the owned-hand contract. Final silhouette
acceptance remains graphical: neutral and equipped review must visibly preserve
empty space between the torso-only Body and each independent hand.
