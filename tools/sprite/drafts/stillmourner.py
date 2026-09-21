"""The Still Three, second: THE ONE THAT GRIEVES.  (Memory/Tide, legendary, 64px)

REDO. The previous five candidates in this file were rejected, and the reason
was not the drawing — it was the brief they were drawn to. They were told that
distinctness comes from topology, and `validate.check_roster_uniqueness` pays
for novel topology, so they optimised for shape and lost the animal. What came
back was a hanging bell, a stack of nine settling pans, and an upright with its
chest punched out: objects, installations, a vessel. None of them was a
creature. All five are replaced here.

RULE ZERO for this pass
-----------------------
If the first read is *object*, the design has failed however distinct its
silhouette is. Uniqueness is a constraint to clear, not a score to maximise.
So every one of the five below has, without exception:

    a findable head, distinct from the body, with a face location
    a torso that reads as a torso
    four limbs that attach where limbs attach
    a bearing — a front, a back, and a thing it is doing

The roster's own vocabulary backs this up. All 100 shipped `legacyShape`s are
animals: blob 18, bird 13, beast 11, golem 9, mouse 6, hound 6, serpent 6,
bug 6, wisp 5, bloom 5, mound 5, rock 4, moth 3, stone 2, titan 1. There is no
vessel and no installation in that list. Every design here is `beast`.

The trio
--------
This creature is one of the Still Three, and a trio reads as a trio because the
three share a skeleton and differ in the details. All three are drawn to one
shared plan: a standing beast — four limbs, a raised neck, a distinct head, a
trailing element behind — roughly 1.2-1.5x as tall as wide. The variation lives
in the crest, the bearing, the trailing element and the material.

Mine is the one that stands in water, so the shared plan is run at WADER
proportions: legs longer than the body is deep, the torso carried high, the
neck lifting off the withers and then coming back down so the head hangs low.
That is where the grief is. An animal with its head down at the surface has
stopped searching and is still standing where it searched.

The five, in one line each, as animals:

    1 veilhart      a tall wading stag whose brow-plate has drooped into a
                    cracked glass hood that runs the whole neck and trails off
                    the rump into the water
    2 ninespine     the same wader carrying nine backswept blades from poll to
                    hip, the ninth snapped off, muzzle resting on the surface
    3 bearer        a wader with a small limp body slung across its loin, its
                    head and limbs hanging down between its legs into the water
    4 overshoulder  a wader standing square with its neck arced up and BACK, its
                    head above its own rump, looking behind it at nothing
    5 drownedcrown  a wader whose fused rack has grown too heavy and poured
                    downward, so the crown is in the water and the head can
                    never come up again

What is shared, so the family is visible in the file as well as in the render:
the same four-long-leg frame with a real knee break (`_leg`), the same surface
height (`WATER`), the same meniscus collars where a limb passes through it
(`_waterline`), and the same crust the water left on the flank when it stood
higher (`_old_level`).

Nothing here draws the water. The last pass put a full-width dead-flat
rectangle into four of five silhouettes — I had told it "still water is a dead
flat line" — and a level plane edge-to-edge is a shelf, which is most of why
those read as furniture. The water is inferred instead, from what it does to
the animal: a ring where a leg goes through it, and a line of crust where it
used to be.

Typing: Memory primary, Tide secondary, so `pal.build` takes the Memory core and
the Tide accent (design/00 s8) — the pale blue is only ever water, never body.

Eye types, chosen against the measured roster rather than by taste: `occluded`
is 5 of 100 and is the literal taxonomy entry for "the cost of survival";
`instrument` is 13; `none` is 31 against a 36% cap, so it is not spent here.

Name candidates, checked against all 100 ids in game/data/species.json — none
collide, none uses an apostrophe, a Latin root, or a word that sounds like a
spell (house style: Cindermouse, Kelpmane, Gravcrest, Duskwarden):

  Tarnstag     A tarn is a small still hill-lake; a stag is the animal it is.
               The only candidate with no grief word anywhere in it — the
               drawing carries that, and the name just says where and what.
  Mournmere    `mere` is the Anglo-Saxon for a standing lake (Windermere). Names
               the habitat and the act in one breath, and does not say grief
               twice the way Lamentstag or Sorrowmere would.
  Stillhart    `hart` is the old word for a full-grown stag. The only candidate
               that binds the creature to the Still Three by name, and the only
               one that survives an NPC saying it out loud.
  Glasswake    A wake is both the mourning and the disturbance in water, and
               still water is glass — so it is named for the one thing it does
               not have. Best fit if 1 wins.
  Sorrowstilt  `stilt` is the true name of both a long-legged wading bird and
               the leg itself, so it names the silhouette exactly. Riskiest: it
               is the only one that says the emotion out loud.

NOT registered with @creature. NOT in species.json. The roster is closed at 100
(design/05 s10.3) and `python -m tools.sprite.build --check` stays green at
100 of 100.

    python -m tools.sprite.draft stillmourner --sheet     # small
    python -m tools.sprite.hires stillmourner --scale 12  # 768px, judge here
"""
from __future__ import annotations

from .. import palette as pal
from ..canvas import Sprite, capsule, ellipse, polygon
from ..creature import CreatureArt, Eye
from ..draft import draft

#: Where the surface sits, in 64-space. Never drawn as a plane. It is only ever
#: visible as what it does to the animal.
WATER = 50.0


# ---------------------------------------------------------------------------
# the shared frame
# ---------------------------------------------------------------------------

def _leg(s: Sprite, R: int, hip, knee, foot, r0, r1, r2, elev):
    """One wading leg: long upper, longer lower, a real break at the knee.

    The break is the whole point. A single straight capsule from body to floor
    reads as a stilt — furniture again — and it is the knee angle that makes
    four sticks read as an animal standing rather than a table. The hoof is a
    wedge rather than a disc for the same reason: a round pad under a thin leg
    reads as a mushroom, which is what the first pass of this file drew.
    """
    s.add(capsule(R, *hip, *knee, r0, r1), elevation=elev)
    s.add(capsule(R, *knee, *foot, r1, r2), elevation=elev - 0.03)
    fx, fy = foot
    s.add(polygon(R, [(fx - r2 * 1.15, fy - 0.6), (fx + r2 * 1.35, fy - 0.9),
                      (fx + r2 * 1.05, fy + 1.9), (fx - r2 * 1.35, fy + 1.7)]),
          elevation=elev - 0.09)
    return s


def _waterline(s: Sprite, R: int, collars, lit=()):
    """The only way the water is drawn: a ring where a limb passes through it.

    Four of these at one height say `level surface` far more economically than a
    drawn plane does, and they say it ON the animal, so nothing in the
    silhouette belongs to the scenery. Held flat (ry well under rx) — the first
    pass made them round and they read as cuffs.
    """
    for x, w in collars:
        s.add(ellipse(R, x, WATER, w, 0.72), elevation=0.90, accent=True)
    for x, w in lit:
        s.add(ellipse(R, x, WATER + 0.1, w, 0.5), elevation=0.95, emissive=True)
    return s


def _old_level(s: Sprite, R: int, x0, n=5, y=31.0, step=2.6):
    """Crust the surface left on the flank back when it stood higher.

    Flecks, not a bar. The first pass drew this as three filled rectangles and
    at 768 they read as sticky notes pressed onto the belly — the clearest case
    in this file of a mark that survives 4x review and dies at 12x.
    """
    for i in range(n):
        s.add(ellipse(R, x0 + i * step, y + (0.45 if i % 2 else 0.0), 0.85, 0.6),
              elevation=0.66, accent=True)
    return s


def _barrel(s: Sprite, R: int, cx, cy, w, h, rot=-0.08, elev=0.44):
    """Torso: ribs, brisket and flank rather than one ellipse.

    A single smooth ellipse under a long neck reads as a balloon on sticks. The
    brisket gives the chest a front, and the flank tucks the belly, which is
    what makes the mass read as an animal in profile.
    """
    s.add(ellipse(R, cx, cy, w, h, rot=rot), elevation=elev)
    s.add(ellipse(R, cx - w * 0.52, cy + h * 0.42, w * 0.34, h * 0.70),
          elevation=elev + 0.05)                                  # brisket
    s.add(ellipse(R, cx + w * 0.22, cy + h * 0.10, w * 0.52, h * 0.82),
          elevation=elev - 0.05)                                  # flank
    return s


# ---------------------------------------------------------------------------
# 1. VEILHART — the brow-plate came down over the face and never lifted
# ---------------------------------------------------------------------------

@draft("stillmourner",
       "grief is a thing you wear that you cannot take off to look at anyone")
def veilhart() -> CreatureArt:
    """A tall wading stag with a hood of cracked glass instead of antlers.

    Animal read: four long legs in water, a deep narrow chest carried high, a
    neck that lifts hard off the withers and then comes all the way back down,
    and a head hanging between the forelegs with its muzzle a hand above the
    surface. Where a stag carries a rack, this carries one fused sheet that
    starts at the brow, runs the outside of the whole neck, crosses the back,
    and keeps going off the rump until it is in the water.

    So the crest IS the trailing element — a single membrane from face to water
    — which is why it is identifiable at a glance and why it is my pick.

    The cost: the hood is torn through on the near side, and the eye behind the
    tear is crusted shut anyway.
    """
    R = 64
    s = Sprite(R)

    _barrel(s, R, 33.0, 27.2, 10.4, 6.0)
    s.add(ellipse(R, 27.2, 23.4, 5.0, 4.9), elevation=0.52)          # withers
    s.add(ellipse(R, 40.4, 26.6, 5.8, 5.4), elevation=0.40)          # haunch

    # --- neck: up off the withers, then all the way down ------------------
    for x0, y0, x1, y1, r0, r1 in (
        (27.2, 20.6, 22.6, 13.2, 3.1, 2.6),
        (22.6, 13.2, 18.4, 20.8, 2.6, 2.3),
        (18.4, 20.8, 17.2, 31.0, 2.3, 2.1),
        (17.2, 31.0, 17.6, 38.8, 2.1, 2.2),
    ):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.48)

    # --- head, hung low, long muzzle aimed at the water -------------------
    s.add(ellipse(R, 17.6, 41.6, 3.9, 3.1, rot=0.30), elevation=0.58)
    s.add(capsule(R, 16.0, 43.2, 11.8, 46.9, 2.1, 1.0), elevation=0.56)
    s.add(ellipse(R, 19.6, 43.2, 2.1, 1.7), elevation=0.50)          # jaw

    _leg(s, R, (27.4, 29.2), (25.0, 41.4), (24.4, 56.8), 2.2, 1.8, 1.5, 0.30)
    _leg(s, R, (30.8, 30.4), (30.2, 42.0), (30.4, 56.0), 1.7, 1.4, 1.15, 0.24)
    _leg(s, R, (38.4, 30.8), (40.4, 41.8), (39.6, 56.0), 1.7, 1.4, 1.15, 0.22)
    _leg(s, R, (42.2, 29.6), (44.8, 41.6), (44.0, 56.8), 2.2, 1.8, 1.5, 0.28)

    # --- the hood ----------------------------------------------------------
    # One polygon: ragged outer edge, inner edge hugging the neck. It has to be
    # a single continuous sheet — drawn as separate plates it becomes armour,
    # and armour is a different creature entirely.
    s.add(polygon(R, [
        (14.2, 45.4), (11.6, 40.2), (12.8, 34.6), (10.9, 28.4), (11.6, 22.0),
        (13.4, 17.6), (16.2, 13.4), (19.8, 10.6), (23.6, 9.6), (26.6, 10.6),
        (28.8, 12.8), (29.8, 15.6),
        (26.8, 16.6), (24.2, 14.2), (20.6, 15.6), (17.6, 20.4), (15.8, 26.4),
        (15.0, 33.0), (15.6, 39.6), (17.8, 45.2),
    ]), elevation=0.64)

    # The sheet carries on over the back as a low dorsal sail and then off the
    # rump as the trailing element. It has to genuinely CLEAR the spine: an
    # earlier pass ran it just under the back line, where it contributed
    # nothing to the silhouette and read at 768 as a flat plate pasted on the
    # shoulder. Standing 5px proud is what makes "one continuous membrane from
    # face to water" a thing you can see rather than a thing I claimed.
    s.add(polygon(R, [(28.6, 12.4), (33.0, 14.8), (38.4, 18.0), (43.6, 21.6),
                      (46.2, 25.4),
                      (44.6, 26.8), (40.4, 24.8), (35.2, 22.4), (29.6, 19.2)]),
          elevation=0.60)
    s.add(polygon(R, [(43.4, 25.4), (48.4, 30.4), (50.2, 38.6), (49.4, 46.4),
                      (47.2, 53.8), (44.4, 51.8), (45.6, 44.2), (44.8, 36.0),
                      (42.0, 29.6)]),
          elevation=0.34)

    # THE COST: the hood is torn through above the jaw, and the trailing edge
    # has gone ragged. Undercuts, not interior holes — at 64px a hole is
    # texture, a bite is silhouette.
    s.add(ellipse(R, 10.6, 31.4, 2.1, 2.6, rot=0.3), subtract=True)
    s.add(ellipse(R, 49.9, 41.6, 1.4, 2.2), subtract=True)
    s.add(ellipse(R, 47.2, 52.8, 1.2, 1.5), subtract=True)

    _old_level(s, R, 25.6, n=5, y=31.4)
    _waterline(s, R, [(24.4, 2.5), (30.4, 2.0), (39.6, 2.0), (44.0, 2.5),
                      (47.4, 2.4)],
               lit=[(24.4, 1.5), (44.0, 1.4)])

    # Hairline splits in the hood — glass shows its light through cracks
    # (design/00 s6). HAIRLINE: the first pass ran one crack the whole length
    # of the neck at 0.7 wide, and at 768 that is a 70px strip light. Three
    # short 0.35-wide ones read as a material that is failing, which is the
    # note; anything thicker reads as a lamp, which is not.
    for x0, y0, x1, y1 in ((13.5, 40.4, 14.2, 36.0), (12.8, 29.6, 13.5, 25.6),
                           (16.4, 18.0, 18.2, 15.0)):
        s.add(polygon(R, [(x0, y0), (x1, y1), (x1 + 0.35, y1 + 0.2),
                          (x0 + 0.35, y0 + 0.2)]),
              elevation=0.70, emissive=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Tide"], "glass", "occluded"),
        eye_type="occluded",
        # One eye, behind the tear in the hood, grown over. The tear is the
        # only reason you can find the face at all.
        eyes=[Eye(16.2, 40.8, 1.2)],
        stage=3,
        notes=("wading stag; brow-plate drooped into one continuous glass hood "
               "running poll to rump to water; head hung between the forelegs, "
               "muzzle above the surface; hood torn on the near side, eye "
               "crusted. Renderer: emissive hood-cracks + palette cycling over "
               "the accent range so the cracks creep (design/00 s7.1)."),
    )


# ---------------------------------------------------------------------------
# 2. NINESPINE — it kept the count on its own back
# ---------------------------------------------------------------------------

@draft("stillmourner",
       "grief is a count nobody asked it to keep, and it is keeping it anyway")
def ninespine() -> CreatureArt:
    """The same wader, carrying nine blades from poll to hip.

    Animal read: a dorsal ridge. Nine backswept spines following the mane line
    up the neck, over the crown of the arc and down the spine to the hip, and
    the ninth is snapped off at the base. Nine because Ceris's family took nine
    years (design/05 s1); the number is carried, not displayed.

    Bearing: the deepest head-drop of the five. The muzzle is in contact with
    the surface — not drinking, just resting there.

    The cost: the ninth blade, and a near foreleg that has set crooked, so it
    stands with the knee turned out and its weight on the other three.
    """
    R = 64
    s = Sprite(R)

    _barrel(s, R, 33.4, 26.8, 10.2, 5.8, rot=-0.06)
    s.add(ellipse(R, 27.6, 22.8, 4.9, 4.8), elevation=0.52)
    s.add(ellipse(R, 41.0, 26.4, 5.7, 5.4), elevation=0.40)

    for x0, y0, x1, y1, r0, r1 in (
        (27.6, 19.8, 23.6, 13.2, 3.0, 2.5),
        (23.6, 13.2, 19.2, 20.4, 2.5, 2.3),
        (19.2, 20.4, 17.6, 31.0, 2.3, 2.1),
        (17.6, 31.0, 18.0, 40.0, 2.1, 2.2),
    ):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.48)

    s.add(ellipse(R, 17.9, 43.4, 3.8, 3.0, rot=0.34), elevation=0.58)
    s.add(capsule(R, 16.4, 45.2, 12.6, 49.2, 2.0, 1.3), elevation=0.56)
    s.add(ellipse(R, 20.0, 44.8, 2.0, 1.6), elevation=0.50)

    _leg(s, R, (27.8, 28.4), (24.2, 40.4), (26.4, 56.6), 2.3, 1.9, 1.5, 0.30)
    _leg(s, R, (31.2, 29.8), (30.6, 41.8), (30.8, 55.8), 1.7, 1.4, 1.15, 0.24)
    _leg(s, R, (38.8, 30.4), (40.8, 41.6), (40.0, 55.8), 1.7, 1.4, 1.15, 0.22)
    _leg(s, R, (42.6, 29.2), (45.2, 41.4), (44.4, 56.6), 2.2, 1.8, 1.5, 0.28)

    # --- the nine ----------------------------------------------------------
    # base, tip, base half-width. Every base is ON the mane line — the first
    # pass put four of them a pixel clear of the body and at 768 they read as
    # triangles flying alongside the animal.
    blades = (
        (15.9, 41.4, 12.6, 37.6, 1.5),
        (15.7, 35.0, 11.4, 30.6, 1.7),
        (15.6, 28.2, 11.0, 23.2, 1.8),
        (16.9, 21.4, 13.0, 16.2, 1.8),
        (20.3, 15.6, 17.4, 10.0, 1.7),
        (25.2, 13.4, 24.6, 7.6, 1.6),
        (30.6, 19.2, 32.0, 13.4, 1.6),
        (35.8, 20.0, 37.9, 15.2, 1.4),
        (40.6, 20.8, 42.0, 18.6, 1.2),          # snapped off at the base
    )
    for i, (bx, by, tx, ty, w) in enumerate(blades):
        dx, dy = tx - bx, ty - by
        n = max((dx * dx + dy * dy) ** 0.5, 1e-6)
        px, py = -dy / n * w, dx / n * w        # base normal
        s.add(polygon(R, [(bx + px, by + py), (tx, ty), (bx - px, by - py)]),
              elevation=0.62 - i * 0.004)

    # --- tail: long, thin, and lying out along the surface behind ---------
    for x0, y0, x1, y1, r0, r1 in (
        (45.0, 27.6, 49.4, 33.4, 2.6, 1.8),
        (49.4, 33.4, 51.2, 41.4, 1.8, 1.2),
        (51.2, 41.4, 50.2, 48.6, 1.2, 0.9),
        (50.2, 48.6, 46.6, 52.0, 0.9, 0.7),     # floating, not hanging
    ):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.20)

    _old_level(s, R, 26.0, n=5, y=31.6)
    _waterline(s, R, [(26.4, 2.5), (30.8, 2.0), (40.0, 2.0), (44.4, 2.5),
                      (14.0, 2.0)],
               lit=[(14.0, 1.3), (44.4, 1.4)])

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Tide"], "silt", "instrument"),
        eye_type="instrument",
        # One eye, low on the skull, open. It is the most present of the five —
        # it knows exactly where you are and it does not move.
        eyes=[Eye(19.1, 42.6, 1.1)],
        stage=3,
        notes=("wading beast with a nine-blade dorsal ridge poll-to-hip, ninth "
               "snapped; muzzle resting on the surface; near foreleg set "
               "crooked; thin tail laid out floating behind. Renderer: "
               "emissive meniscus + mesh deform so the floating tail drifts "
               "while the body does not (design/00 s7.1)."),
    )


# ---------------------------------------------------------------------------
# 3. BEARER — it is still carrying it
# ---------------------------------------------------------------------------

@draft("stillmourner",
       "grief is the weight you do not put down because putting it down is the end")
def bearer() -> CreatureArt:
    """A wader with a small limp body slung across its back.

    Animal read: the same four-legged frame with the neck come down, and a
    second, much smaller form lying along the spine, overhanging it at both
    ends. Its head, neck and forelimbs hang off the BACK end in open air behind
    the haunch and go into the water; its own tail hangs off the front end down
    the shoulder. Soft edges, no detail, no wound: a bundle with limbs, which
    is the only way to draw this without it becoming horror.

    Two earlier passes of this design failed at 768 and the reason is worth
    keeping. Slung across the withers it collided with the neck and read as a
    two-headed thing; lowered onto the loin it sat flush with the back and read
    as a second hump. What works is hanging every part of the load in EMPTY
    SPACE — clear of the haunch, clear of the legs — so the carried body
    silhouettes against nothing and the eye can separate it from the carrier.

    The identity at a glance is the burden rather than a crest, so the skull
    carries only a low brow ridge. Of the five this is the one whose silhouette
    would still be unmistakable with the head removed.

    The cost: the near shoulder dropped under the weight and stayed dropped.
    """
    R = 64
    s = Sprite(R)

    _barrel(s, R, 32.2, 28.2, 9.8, 5.7)
    s.add(ellipse(R, 26.4, 25.6, 5.3, 5.0), elevation=0.50)          # dropped withers
    s.add(ellipse(R, 39.6, 27.2, 5.7, 5.3), elevation=0.40)

    for x0, y0, x1, y1, r0, r1 in (
        (26.4, 22.6, 22.4, 12.4, 3.2, 2.7),
        (22.4, 12.4, 18.4, 21.2, 2.7, 2.4),
        (18.4, 21.2, 17.0, 31.6, 2.4, 2.2),
        (17.0, 31.6, 17.4, 39.6, 2.2, 2.2),
    ):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.46)

    s.add(ellipse(R, 17.2, 42.4, 3.9, 3.1, rot=0.28), elevation=0.56)
    s.add(capsule(R, 15.6, 44.0, 11.6, 47.4, 2.1, 1.3), elevation=0.54)
    s.add(ellipse(R, 19.2, 44.0, 2.0, 1.6), elevation=0.50)
    # A low brow ridge instead of horns: the load is the crest here.
    s.add(polygon(R, [(18.8, 39.8), (21.6, 38.6), (22.0, 39.8), (19.4, 41.4)]),
          elevation=0.60)

    _leg(s, R, (26.6, 30.8), (24.2, 42.4), (23.6, 57.0), 2.2, 1.8, 1.5, 0.30)
    _leg(s, R, (30.0, 31.8), (29.4, 43.0), (29.6, 56.2), 1.7, 1.4, 1.15, 0.24)
    _leg(s, R, (37.2, 32.0), (39.2, 42.8), (38.4, 56.2), 1.7, 1.4, 1.15, 0.22)
    _leg(s, R, (41.0, 30.8), (43.6, 42.6), (42.8, 57.0), 2.2, 1.8, 1.5, 0.28)

    # --- what it is carrying ----------------------------------------------
    # Laid along the spine and overhanging it at both ends, riding proud of the
    # back rather than flush with it. Higher elevation than the back, so the
    # derived occlusion contour draws the seam between the two bodies without
    # either of them needing an outline of its own.
    # Laid along the spine at a tilt, rear-high, so its own head hangs clear of
    # the haunch in empty sky rather than among the hanging limbs. Three passes
    # of this design failed on exactly that point: a carried head drawn down
    # among the legs reads as one more dangling strand, and the load reads as a
    # sack. A head that silhouettes against nothing is a head.
    s.add(ellipse(R, 35.0, 19.2, 8.4, 3.2, rot=-0.22), elevation=0.74)
    s.add(ellipse(R, 28.2, 21.2, 3.2, 2.4, rot=-0.32), elevation=0.70)   # its hips
    # Its own tail, off the front end, down the near shoulder.
    for x0, y0, x1, y1, r0, r1 in (
        (27.0, 22.2, 24.6, 27.6, 1.0, 0.75),
        (24.6, 27.6, 23.8, 33.6, 0.75, 0.55),
    ):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.36)
    # Its neck and head, off the raised rear end. A dead head hangs nose-down,
    # so the muzzle points at the water rather than out.
    s.add(capsule(R, 42.4, 17.4, 47.0, 21.8, 1.8, 1.4), elevation=0.66)
    s.add(ellipse(R, 48.6, 24.4, 2.7, 2.2, rot=0.80), elevation=0.70)
    s.add(capsule(R, 49.0, 26.4, 48.6, 30.2, 1.4, 0.8), elevation=0.68)
    # Its forelimbs, hanging past everything and into the water. Given a foot
    # at the end so they read as limbs rather than as cords.
    for x0, y0, x1, y1, r0, r1 in (
        (43.6, 19.4, 45.6, 30.4, 1.3, 1.0),
        (45.6, 30.4, 46.0, 41.6, 1.0, 0.8),
        (46.0, 41.6, 45.6, 51.4, 0.8, 0.65),
    ):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.30)
    s.add(ellipse(R, 45.4, 52.4, 1.5, 0.9), elevation=0.28)
    for x0, y0, x1, y1, r0, r1 in (
        (41.4, 19.8, 43.0, 32.0, 1.1, 0.85),
        (43.0, 32.0, 43.4, 45.6, 0.85, 0.7),
    ):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.26)

    _old_level(s, R, 24.8, n=5, y=32.8)
    _waterline(s, R, [(23.6, 2.5), (29.6, 2.0), (38.4, 2.0), (42.8, 2.5),
                      (45.7, 1.3)],
               lit=[(45.7, 0.9), (42.8, 1.4)])

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Tide"], "silt", "occluded"),
        eye_type="occluded",
        eyes=[Eye(15.9, 41.6, 1.2)],
        stage=3,
        notes=("wading beast carrying a second, smaller limp body along the "
               "spine, overhanging at both ends; its head, neck and forelimbs "
               "hang in open air behind the haunch and into the water; near "
               "shoulder permanently dropped; low brow ridge, no horns. "
               "Renderer: emissive meniscus + mesh deform on the hanging limbs "
               "only, so the carried body moves in the current and the carrier "
               "never does."),
    )


# ---------------------------------------------------------------------------
# 4. OVERSHOULDER — it is looking back, and there is nothing behind it
# ---------------------------------------------------------------------------

@draft("stillmourner",
       "grief is turning round one more time at a place you already searched")
def overshoulder() -> CreatureArt:
    """A wader standing square with its neck arced up and BACK over its own spine.

    Animal read: chest to the left, rump to the right, four legs planted — and
    the neck leaves the withers, climbs, and folds backward so the head ends up
    above the hindquarters, facing the way it came. The gap enclosed between the
    neck arc and the back is real negative space, and it is what makes the arc
    read as a neck rather than a hump.

    This is the only one of the five that is looking at something, which is the
    grammar borrowed from legendary design: presence, an animal that is aware of
    you. It is also the only one whose face is fully visible and the most
    upright bearing of the five.

    The cost: the throat fan is torn away on the near side, leaving three bare
    rays — the one deliberate break in an otherwise even spread.
    """
    R = 64
    s = Sprite(R)

    _barrel(s, R, 30.6, 30.4, 10.2, 5.9, rot=0.04)
    s.add(ellipse(R, 24.4, 27.6, 5.2, 5.1), elevation=0.50)          # chest / withers
    s.add(ellipse(R, 38.4, 29.8, 5.8, 5.4), elevation=0.40)          # rump

    # --- the arc ----------------------------------------------------------
    for x0, y0, x1, y1, r0, r1 in (
        (24.8, 24.6, 27.2, 15.6, 3.1, 2.6),
        (27.2, 15.6, 33.4, 10.0, 2.6, 2.4),
        (33.4, 10.0, 40.4, 11.6, 2.4, 2.3),
        (40.4, 11.6, 43.6, 17.4, 2.3, 2.2),
    ):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.48)

    # Head turned back and slightly down, muzzle aimed behind and below.
    s.add(ellipse(R, 44.6, 20.8, 3.8, 3.2, rot=-0.42), elevation=0.58)
    s.add(capsule(R, 45.8, 23.0, 50.4, 27.8, 2.0, 1.2), elevation=0.56)
    s.add(ellipse(R, 42.2, 22.6, 2.0, 1.7), elevation=0.50)          # cheek

    # --- throat fan --------------------------------------------------------
    # One small webbed sheet under the jaw with rays in it, not five loose
    # spikes. The first pass drew separate triangles and at 768 they read as
    # whiskers; the second drew the web twice this size and it read as a flag.
    s.add(polygon(R, [(42.4, 24.4), (45.8, 25.4), (48.4, 26.8), (48.8, 29.8),
                      (45.6, 30.6), (42.4, 29.6), (40.8, 27.2)]),
          elevation=0.44)
    for rx, ry, tx, ty in ((43.0, 25.2, 42.0, 29.0), (45.4, 26.0, 45.0, 30.4),
                           (47.4, 26.8, 48.2, 30.0)):
        s.add(capsule(R, rx, ry, tx, ty, 0.8, 0.45), elevation=0.52)
    # THE COST: the near side of the fan has been torn away.
    s.add(ellipse(R, 41.2, 30.2, 1.9, 1.6, rot=-0.3), subtract=True)

    _leg(s, R, (24.6, 32.8), (21.4, 44.2), (20.0, 57.2), 2.2, 1.8, 1.5, 0.30)
    _leg(s, R, (28.2, 34.0), (27.2, 44.8), (27.2, 56.4), 1.7, 1.4, 1.15, 0.24)
    _leg(s, R, (35.0, 34.2), (36.4, 44.6), (35.6, 56.4), 1.7, 1.4, 1.15, 0.22)
    _leg(s, R, (39.6, 33.0), (41.8, 44.4), (41.0, 57.2), 2.2, 1.8, 1.5, 0.28)

    # --- the train: torn membrane off the hips, dragging ------------------
    # Hung well clear of the hind pair and given a higher elevation than the
    # legs, so the automatic occlusion contour separates it. At the previous
    # width it merged with the far hind leg and the whole rear third of the
    # sprite went to one pale slab.
    s.add(polygon(R, [
        (38.0, 26.2), (44.2, 29.4), (48.4, 35.6), (50.4, 43.4), (49.8, 50.6),
        (47.4, 56.0), (45.0, 53.6), (46.6, 46.4), (45.4, 39.2), (42.0, 33.6),
        (38.6, 30.6),
    ]), elevation=0.36)
    s.add(ellipse(R, 50.8, 40.8, 1.6, 2.2, rot=0.2), subtract=True)
    s.add(ellipse(R, 48.8, 54.2, 1.3, 1.6), subtract=True)

    _old_level(s, R, 22.2, n=5, y=34.6)
    _waterline(s, R, [(20.0, 2.5), (27.2, 2.0), (35.6, 2.0), (41.0, 2.5),
                      (48.4, 2.3)],
               lit=[(20.0, 1.5), (41.0, 1.4)])

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Tide"], "membrane", "instrument"),
        eye_type="instrument",
        eyes=[Eye(43.6, 19.8, 1.15)],
        stage=3,
        notes=("wading beast standing square, neck arced up and BACK over its "
               "own spine so the head sits above the rump facing behind; open "
               "void between arc and back; throat fan torn away on the near "
               "side; membrane train dragging in the water. Renderer: emissive "
               "meniscus + a refraction hook on the part of the train below "
               "the surface (design/00 s7.1)."),
    )


# ---------------------------------------------------------------------------
# 5. DROWNEDCROWN — the crown got too heavy and went into the water
# ---------------------------------------------------------------------------

@draft("stillmourner",
       "grief is the part of you that keeps growing after the reason stopped")
def drownedcrown() -> CreatureArt:
    """A wader whose fused rack has poured downward until it is in the water.

    Animal read: the same frame, braced — forelegs set forward, hind legs set
    back, the way a real animal stands when it is holding a weight it cannot
    shift. The neck is taut rather than slack. Off the brow hang two beams of
    ash-caked bone, tines and all, straight down on either side of the face and
    under the surface — a rack that kept its structure and stopped being above
    anything. The head sits between them and stays findable.

    So the crest is the trailing element and it trails DOWNWARD. That is what
    separates this from 1: the hood flows backward and reads as motion, this
    hangs and reads as load.

    The cost: it cannot lift its head. There is no other injury on it and it
    does not need one.
    """
    R = 64
    s = Sprite(R)

    _barrel(s, R, 35.4, 27.2, 10.0, 5.8)
    s.add(ellipse(R, 29.8, 23.6, 5.0, 4.9), elevation=0.52)
    s.add(ellipse(R, 42.6, 26.8, 5.6, 5.3), elevation=0.40)

    for x0, y0, x1, y1, r0, r1 in (
        (29.8, 20.8, 26.0, 12.4, 3.0, 2.6),
        (26.0, 12.4, 22.2, 20.0, 2.6, 2.4),
        (22.2, 20.0, 21.0, 29.6, 2.4, 2.2),
        (21.0, 29.6, 21.4, 36.4, 2.2, 2.2),
    ):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.48)

    # Head set forward of the beams with a long HORIZONTAL muzzle. A muzzle
    # angled down becomes one more vertical prong in a crown full of them; laid
    # across them it is the one line in the region that is not falling, which is
    # what makes the face separate from the rack at a glance.
    s.add(ellipse(R, 22.0, 38.6, 4.2, 3.4, rot=0.18), elevation=0.58)
    s.add(capsule(R, 20.2, 40.0, 14.6, 42.6, 2.2, 1.1), elevation=0.60)
    s.add(ellipse(R, 24.0, 40.4, 2.1, 1.7), elevation=0.50)

    # --- the far beam ------------------------------------------------------
    # Drawn first and LOW, so the head, the muzzle and the near beam all occlude
    # it and it reads as the other side of one rack rather than a second growth.
    # An earlier pass had it hook round the FRONT of the face and at 768 the
    # whole crown read as a grasping hand.
    for x0, y0, x1, y1, r0, r1 in (
        (24.2, 35.6, 21.4, 33.6, 1.6, 1.3),
        (21.4, 33.6, 20.4, 39.4, 1.3, 1.1),
        (20.4, 39.4, 21.0, 51.0, 1.1, 0.8),
    ):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.42)
    s.add(capsule(R, 20.6, 41.4, 23.4, 46.4, 0.8, 0.55), elevation=0.40)

    # --- the near beam, the dominant one -----------------------------------
    # One thick main beam with SHORT tines branching off it, rather than five
    # prongs of the same length: five equal prongs is a hand, a heavy beam with
    # short branches is an antler. An antler is also thinner than the skull it
    # grows from, which is what keeps the head findable under the weight.
    for x0, y0, x1, y1, r0, r1 in (
        (22.6, 35.2, 18.6, 33.2, 2.2, 1.9),
        (18.6, 33.2, 16.6, 39.6, 1.9, 1.6),
        (16.6, 39.6, 16.2, 47.4, 1.6, 1.3),
        (16.2, 47.4, 17.0, 54.2, 1.3, 1.0),
    ):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.68)
    s.add(capsule(R, 17.2, 37.2, 13.4, 40.8, 1.1, 0.6), elevation=0.64)
    s.add(capsule(R, 16.4, 44.0, 13.6, 52.4, 1.0, 0.6), elevation=0.62)
    # One tine snapped short — the asymmetry, spent right beside the eye.
    s.add(capsule(R, 19.0, 35.4, 17.8, 31.8, 0.9, 0.55), elevation=0.66)

    # --- braced: forelegs set forward, hind legs set back ------------------
    _leg(s, R, (30.2, 29.4), (27.6, 41.2), (25.6, 56.8), 2.2, 1.8, 1.5, 0.30)
    _leg(s, R, (33.4, 30.6), (32.0, 42.0), (30.8, 56.0), 1.7, 1.4, 1.15, 0.24)
    _leg(s, R, (40.6, 31.0), (42.8, 41.8), (44.0, 56.0), 1.7, 1.4, 1.15, 0.22)
    _leg(s, R, (44.4, 29.8), (47.0, 41.4), (48.0, 56.8), 2.2, 1.8, 1.5, 0.28)

    # --- tail: thin, with a sodden brush that has sunk --------------------
    for x0, y0, x1, y1, r0, r1 in (
        (46.8, 28.0, 49.4, 35.0, 1.9, 1.3),
        (49.4, 35.0, 50.0, 44.0, 1.3, 1.0),
        (50.0, 44.0, 49.2, 50.6, 1.0, 0.9),
    ):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.20)
    s.add(ellipse(R, 48.8, 53.2, 2.6, 2.0, rot=0.3), elevation=0.18)

    _old_level(s, R, 28.0, n=5, y=31.8)
    _waterline(s, R, [(25.8, 2.5), (30.6, 2.0), (43.8, 2.0), (47.8, 2.5),
                      (16.5, 1.7), (14.4, 1.1), (20.9, 1.2), (49.4, 1.5)],
               lit=[(16.5, 1.2), (20.9, 0.8)])

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Tide"], "bone", "occluded"),
        eye_type="occluded",
        # One eye, between the neck and the near palm, crusted over. It is a
        # hard face to find, and finding it is the whole point of the drawing.
        eyes=[Eye(21.0, 37.2, 1.2)],
        stage=3,
        notes=("wading beast braced under a fused rack that has drooped until "
               "the palm and its tines are under the surface; head cannot "
               "lift; forelegs set forward and hind legs back; sunken tail "
               "brush. Renderer: emissive meniscus at the drowned tines + rim "
               "light off the surface, which is what puts it IN the pool."),
    )
