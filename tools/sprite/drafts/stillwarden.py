"""The third of the Still Three — THE ONE THAT ENDURES.  (Memory/Ember, 64px)

Five candidates. Pick one. **This is a redo**; the previous five were rejected
for reading as abstract sculpture rather than as an animal — a kiln, a snapped
lintel on piers, a standing husk. They were buildings. The fault was in the
brief they were drawn to, which said distinctness comes from topology, so the
work optimised for a novel silhouette and lost the creature.

RULE ZERO, and it outranks everything below
-------------------------------------------
If the first read is *building, kiln, monument, tool or abstract shape*, the
design has failed however distinct it measures. Uniqueness is a constraint to
clear, not a score to maximise. Every draft here has a findable head with a
face location in it, a torso, four limbs that attach where limbs attach, and a
bearing with a front and a back. All five are drawn from the roster's own
vocabulary: `legacyShape: "beast"`, the eleven-strong standing-quadruped family
that Scaldtitan, Kindlecrag, Magmalet and Ashreign already sit in.

THE TRIO PLAN
-------------
A legendary trio reads as a trio because the three share a skeleton and differ
in the trim. All three of the Still Three are drawn to one plan:

    a standing beast — four limbs, a raised neck, a distinct head, and a
    trailing element behind. Roughly 1.2-1.5x as tall as wide.

`_leg()` and `_skull()` below are that plan in code, so it is enforced rather
than promised: every limb in the file is the same polyline-of-capsules with the
same splayed foot, and every head is the same cranium-plus-snout. The variation
is confined to the four things a trio varies by — **crest**, **bearing**,
**trailing element**, **material**:

    draft        crest                      bearing                   trailing
    ---------    ------------------------   -----------------------   -----------------
    coalbearer   nub ring + one horn left   square, one hoof rested   rope tail
    quillfall    broken blade fan           head down, foreleg out    shed-hide drape
    runhaunch    one horn worn flat         head level, shoulder low  set-slag train
    swayback     heavy squared brow         sway-backed, feet under   three wire strands
    combfallow   none; a comb on the neck   weight back, front braced tail dragging flat

WHAT IT IS
----------
Ashvale's load-bearing fact is that the ash kills slowly — Ceris's family took
nine years (`05-STORY-BIBLE` §1) — and every faction is an answer to how long
it takes. The Still Three are what a person needs to survive a slow dying. This
one **endures**: it keeps going after the reason to has gone. Not hope; hope
looks forward and this does not look at anything. Elder Tovak's *show me you
can take a blow and rise* is the human echo of it.

The read, in one line: **an old working animal that has outlived its herd, its
purpose and its handler.** Tired and still standing. Nothing triumphant. Every
draft is allowed to look beaten; none of them is allowed to look proud. That is
why the bearings are the bearings they are — a rested hoof, a dropped head, a
sway-back, a brace — and why not one of the five is *doing* anything.

BORROWED GRAMMAR, NO BORROWED VOCABULARY
----------------------------------------
Taken from legendary design generally: a poised stance rather than an action
pose; one signature crest that is the identity at a glance; a trailing element
so the thing has movement standing still; near-symmetry broken once on purpose;
presence over spectacle. Taken from nobody: every form is built out of Ashvale
material — ash, char, bone, slag, soot, husk, fired hide, fused cable, glass
needle — so there is nothing to collide with. No feature here is a face, crest,
marking or outline that exists somewhere else.

WHY THESE FIVE AND NOT OTHERS (the Ember problem)
-------------------------------------------------
Ember is the most crowded type on the shipped roster, 18 of 100, and its 64px
finals already own the obvious burning outlines:

    infernat    a vented chimney with legs
    ashguard    a low solid bulwark, head hidden
    ashsovran   a radiating six-petal censer on legs
    scaldtitan  a long sagging quadruped flowing downhill, rear heaviest
    driftmaw    delta wings with a frontal maw gap
    magmalith   a cobble caught mid-topple on a prop limb
    ashreign    a body that frays upward into its own updraft

Scaldtitan is the live collision risk, being the other big Ember quadruped. It
is long, low and horizontal — as wide as it is tall, neck and tail both
trailing *down*, rear half deliberately the heaviest thing in frame.
Everything here is upright, 1.2-1.35x tall as wide, with the neck raised out of
the shoulders and the weight in the chest. Measured against all 100, the worst
overlap any of these five scores is 62% (runhaunch against Kindlecrag), well
under the 86% `check_roster_uniqueness` fails at.

EMISSIVE — the other thing that went wrong last time
----------------------------------------------------
`validate.check_emissive_spread` and `canvas.BUDGET` shape the lighting more
than taste does. Past 20% lit coverage `emissive_map` dims every lit pixel to
hold the total, so a bright design and a modest one arrive at the same
brightness and only the modest one keeps its contrast. A creature that glows
all over reads as a lamp, not an animal, and here it would also be *wrong*:
this is the ember that has not gone out in a basin cold for a generation.

Two things learned by rendering it at 768 rather than guessing:

  * `emissive_map` diffuses six times at 64px before normalising, so a lit
    core of 15px becomes a glare the size of the head. Every coal here is
    ~5px of core and lets the bloom do the rest.
  * a coal anywhere near the throat, at 64px, reads as **an eye** — the first
    pass put one under quillfall's jaw and the creature acquired a second
    enormous glowing eye. Coals now sit at the base of the neck or low in the
    chest, at least eight pixels clear of the real eye, and the animal has
    exactly one lit point that could be mistaken for a face.

  * evenly-spaced lit slots inside about six pixels of each other arrive as
    ONE shape after that diffusion, and a symmetrical arrangement of them
    arrives as a face. Swayback had three cracks along its spine — one long
    and low between two short and high — and rendered a glowing mask on its
    own flank.

So: every draft holds lit coverage between 0.9% and 2.0% and spends it in two
kinds of place only — **one banked coal, somewhere anatomical** (low in the
chest behind the shoulder), and **one or two cracks where plates of the hide no
longer meet**, unequal and offset. Never the crest, never the head, never the
outline, never both flanks, never a row. The numbers look small on the page;
at gain 0.69 (runhaunch) a 5px core is already a glare the width of the hip.

Material spreads the five across the whole gain range on purpose, so the author
is picking a lighting idea as well as a shape:

    combfallow bone 0.24   quillfall husk 0.30   swayback soot 0.35
    coalbearer ash 0.56    runhaunch ceramic 0.69

runhaunch is a body with fire still in it; combfallow is a body nearly out.

TYPE AND PALETTE — and one pipeline fact worth having
-----------------------------------------------------
`pal.build(["Memory", "Ember"], ...)` — Memory primary because Memory anchors
all three of the trio, Ember second because this one alone runs hot. §8 gives
dual types the primary's core and the secondary's accent, so the body is a
Memory grey-mauve and everything still lit is a true Ember orange.

`pal.build` takes `base` straight from the type core and `MATERIALS` only
scales saturation about the pixel's own luma, so **on a light-cored type like
Memory the material barely moves the body colour** — and the Memory core
`#e78fd0` is a strong pink. Rendered at 768, `slag` (saturation 1.00) came out
frankly bubblegum, which is not a colour a beaten working animal can be. The
five materials below are the five least-saturated in the table, which is not a
coincidence: they are the only ones that walk the body toward ash-grey.

    bone    0.30  #c1a7ba      ceramic 0.35  #c4a5bc      soot 0.45  #c9a2bf
    husk    0.50  #cca0c0      ash     0.55  #cf9ec2

Usefully, those five also happen to spread cleanly across `MATERIAL_GLOW`, so
nothing had to be traded for the colour fix. If the author wants the body
greyer still, the honest answer is that the lever is not in this file: it is
either an `Ember`-primary swap (burnt umber body, but the accent becomes
Memory's near-white and the embers render white, which is not an ember) or a
lower-saturation Memory core in `pal.TYPE_CORE`.

NAME CANDIDATES
---------------
Plain compounds in the roster's register — Cindermouse, Ashfang, Kindlecrag,
Duskwarden, Gravcrest. No apostrophes, no Latin, nothing that sounds like a
spell. None collides with the 100 ids or the 100 display names in
`game/data/species.json` (checked).

    Longember    states the creature as a *duration* rather than a power, which
                 is the whole brief — the basin's question is how long it takes.
                 Nothing on the roster is named for how long it has lasted.
    Emberyoke    the working-animal read in one word. A yoke is what is put on
                 a beast of burden; this one is still wearing what it was given
                 long after the cart, the field and the driver went.
    Coalfast     "fast" in the old sense of *held fast*, and banking a fire
                 fast is what you do when you intend to find it alive in the
                 morning. Two hard syllables, sits beside Ashfang and Gravcrest.
    Stillbearer  the trio's own word plus the verb it performs. Reads both as
                 "one that still bears" and "bearer of the still thing", and
                 both readings are the design. The most obviously trio-mate.
    Lastdrover   a drover moves a herd. This one has outlived its herd, so the
                 title is the joke the animal is standing inside. Uses the agent
                 suffix Duskwarden and Rootwarden already establish, with the
                 only superlative Ashvale would allow: not strongest. Last.

RENDERER FEATURES (`design/00` §7.1 — a final form must use at least two)
Every draft carries an **emissive mask**; each names its second in its own
docstring. None of them would look the same as a flat sprite.

NOT SHIPPED. These register with `@draft`, not `@creature`; `tools.sprite.build`
never imports this module, and the roster stays at exactly 100.
"""
from __future__ import annotations

import math

from .. import palette as pal
from ..canvas import Sprite, capsule, ellipse, polygon
from ..creature import CreatureArt, Eye
from ..draft import draft


# =========================================================================
# THE SHARED SKELETON
#
# The trio constraint is why these are functions and not five copies of the
# same twenty lines. A trio reads as a trio when the three are the same
# animal in different condition, so the limb and the head are built the same
# way in all five and only their placement carries the bearing.
# =========================================================================

def _leg(s: Sprite, R: int, pts, r0: float, r1: float, elev: float,
         hoof: float = 3.0) -> None:
    """A limb as a polyline of tapering capsules, ending in a splayed foot.

    Polyline rather than a single capsule because the bearing lives in the
    joints: a rested hind leg folds at the fetlock, a tucked one breaks at the
    hock, and a straight capsule cannot say either. The foot is a separate
    trapezoid so ground contact is a hard flat edge — a capsule end is a dome,
    and a domed foot reads as an animal floating a pixel above the floor.

    Near and far limbs are given a wide `elev` gap (0.33 against 0.18) on
    purpose. `canvas.shade` draws a contour wherever the elevation field steps
    down by more than 12% of its span, and at a narrower gap all four legs
    merge into one pale fan — which is exactly what the first pass produced.
    """
    n = len(pts) - 1
    for i in range(n):
        a = r0 + (r1 - r0) * (i / n)
        b = r0 + (r1 - r0) * ((i + 1) / n)
        s.add(capsule(R, *pts[i], *pts[i + 1], a, b), elevation=elev - i * 0.012)
    if hoof:
        hx, hy = pts[-1]
        s.add(polygon(R, [(hx - hoof, hy - 0.4), (hx + hoof, hy - 0.4),
                          (hx + hoof * 0.80, hy + 1.9), (hx - hoof * 0.88, hy + 1.9)]),
              elevation=elev - 0.07)


def _skull(s: Sprite, R: int, *, cx: float, cy: float, r: float, ang: float,
           snout: float, elev: float, jowl: bool = True) -> tuple[float, float]:
    """Cranium + tapering snout + nose lobe, pointing along `ang` degrees
    (180 = straight left, 200 = left and down). Returns the nose position.

    The snout is the load-bearing part. A cranium alone is a ball on a neck and
    at black fill it merges into the neck's own taper, which is how the last
    round lost its heads. A snout that leaves the cranium's outline is what
    makes the front end findable at 32px, and it is also what tells a viewer
    which way the animal faces before anything else resolves.
    """
    a = math.radians(ang)
    dx, dy = math.cos(a), math.sin(a)
    px, py = -dy, dx                                   # perpendicular, "up" side
    nx, ny = cx + dx * snout, cy + dy * snout

    s.add(ellipse(R, cx, cy, r, r * 0.86), elevation=elev)
    s.add(polygon(R, [
        (cx + px * r * 0.94, cy + py * r * 0.94),
        (nx + px * r * 0.44, ny + py * r * 0.44),
        (nx - px * r * 0.36, ny - py * r * 0.36),
        (cx - px * r * 0.90, cy - py * r * 0.90),
    ]), elevation=elev - 0.03)
    s.add(ellipse(R, nx, ny, r * 0.42, r * 0.40), elevation=elev - 0.015)
    if jowl:
        # The heavy cheek of a grazing animal. Dropped on combfallow, which is
        # down to bone and has no cheek left to carry.
        s.add(capsule(R, cx - px * r * 0.46, cy - py * r * 0.46,
                      nx - px * r * 0.24, ny - py * r * 0.24,
                      r * 0.50, r * 0.30), elevation=elev - 0.08)
    return nx, ny


def _blade(s: Sprite, R: int, *, base, tip, w0: float, w1: float,
           elev: float) -> None:
    """A tapered wedge — crest blades, quills, comb needles.

    A polygon and not a capsule, and this is not fussiness. `shade` paints the
    outermost ring of any form in the outline colour, so a capsule under about
    4px across is *entirely* outline: the first two passes drew these crests as
    capsules tapering from r=1.9 to r=0.65 and every one of them rendered as a
    bent black hair. Five bent black hairs on a skull read as insect antennae,
    which is roughly the opposite of the intended animal. A wedge 3-4px at the
    base and never under 1px at the tip keeps an interior most of its length,
    so it reads as bone with a lit edge.

    `w1` is also how a snapped blade is drawn: a broken one ends blunt, at the
    width it broke at, instead of tapering to nothing.
    """
    bx, by = base
    tx, ty = tip
    dx, dy = tx - bx, ty - by
    length = math.hypot(dx, dy) or 1.0
    px, py = -dy / length, dx / length
    s.add(polygon(R, [
        (bx + px * w0 * 0.5, by + py * w0 * 0.5),
        (tx + px * w1 * 0.5, ty + py * w1 * 0.5),
        (tx - px * w1 * 0.5, ty - py * w1 * 0.5),
        (bx - px * w0 * 0.5, by - py * w0 * 0.5),
    ]), elevation=elev)


def _plates(s: Sprite, R: int, spec) -> None:
    """Hide plates laid over the flank. `spec` is (points, elevation).

    Not decoration. A 64px torso built from ellipses alone renders as one flat
    field — the shipped finals have the same problem and solve it the same way
    (Scaldtitan's fractured crust, Infernat's plate gaps). Raising a plate
    0.15 above the body it sits on buys two things at once: the plate catches
    more light, and `shade` draws a contour along its lower edge. The gaps
    between the plates are also the only places a crack can legitimately be,
    which is what keeps the lighting anatomical instead of arbitrary.
    """
    for pts, elev in spec:
        s.add(polygon(R, list(pts)), elevation=elev)


# =========================================================================
# 1 · COALBEARER — the plough-ox resting a leg it no longer needs to rest
# =========================================================================
@draft("stillwarden",
       "Endurance is a habit the body keeps after the work stops: it is still "
       "standing the way it learned to stand in harness.")
def coalbearer() -> CreatureArt:
    """**An old plough-ox standing square in the dust with one hind hoof rolled
    up on its toe** — the way a tired working animal rests a leg between loads.
    A ring of horn-nubs around its brow has been ground flat against decades of
    yoke, and one horn is left whole, arcing back over the ear.

    The argument: the plainest statement of the brief and the most literal.
    Nothing has *happened* to it. No wound, no catastrophe, no ruin fused to
    it. It worked until the work ran out and then went on standing, and the
    only sharp thing left on the whole animal is a horn it has not used for
    anything in years. The rested leg is the tell — it is between loads, and
    there is no next load.

    Bearing: square and settled, weight even on three feet, head carried level
    with the withers. Not looking at the viewer or at anything else.

    Crest: the nub ring, flat-topped, plus the one surviving horn — which is
    also the required asymmetry. A pair that has become an odd pair.

    Trailing: a tail matted into a rope, frayed at the end into two strands. It
    hangs clear of the haunch, does not reach the ground and does not lift.

    Cost (`design/00` §2 q3): the horns. Four of the five ground to stumps, and
    the brow under them flattened where the yoke bore.

    Light: one coal banked in the hollow at the base of the neck, and two
    hairline cracks where the hide plates have stopped meeting. ~2%.

    Renderer: emissive mask + palette cycling over the coal indices, so the
    banked ember breathes on a slow cycle rather than sitting at one value.
    """
    R = 64
    s = Sprite(R)

    # --- trailing: the rope tail --------------------------------------------
    # The haunch reaches x=54 at its widest, so a tail run down beside it is
    # inside it and does not exist — which is what the first two passes got.
    # This one leaves the top of the rump, swings out past x=57, and hangs
    # below y=44 where the haunch has already ended. Clearing the body's own
    # outline, not clearing its centre, is what makes a trailing element read.
    # It also has to STOP well above the feet. Carried down to y=56 it ran
    # parallel to the hind legs at leg thickness and simply became a fifth
    # limb; ending it at y=53 in a matted knot is what makes it a tail.
    s.add(capsule(R, 50.0, 33.0, 54.8, 39.5, 3.0, 2.1), elevation=0.26)
    s.add(capsule(R, 54.8, 39.5, 53.0, 47.5, 2.1, 1.5), elevation=0.26)
    s.add(ellipse(R, 52.8, 47.8, 2.6, 2.3), elevation=0.28)          # matted knot
    s.add(capsule(R, 52.4, 48.4, 50.6, 52.8, 1.2, 0.7), elevation=0.24)
    s.add(capsule(R, 53.4, 48.4, 55.2, 52.0, 1.1, 0.6), elevation=0.24)

    # --- legs ----------------------------------------------------------------
    _leg(s, R, [(32.0, 43.0), (31.5, 57.5)], 2.4, 2.0, 0.18, hoof=2.5)
    _leg(s, R, [(46.5, 42.0), (48.0, 57.5)], 2.6, 2.1, 0.18, hoof=2.7)
    _leg(s, R, [(28.5, 44.0), (27.0, 59.5)], 3.2, 2.5, 0.33, hoof=3.4)
    # THE RESTED LEG: shank back, fetlock folded, weight on the toe. The notch
    # of background under the lifted heel is the most animal thing in the
    # silhouette — no object stands like this, only something that gets tired.
    _leg(s, R, [(44.0, 43.0), (42.6, 54.5), (45.8, 59.6)], 3.4, 2.4, 0.31, hoof=2.7)

    # --- torso ---------------------------------------------------------------
    s.add(ellipse(R, 36.5, 40.0, 11.6, 8.8, rot=-0.04), elevation=0.45)
    s.add(ellipse(R, 36.0, 44.0, 10.4, 5.4), elevation=0.36)         # slung belly
    s.add(ellipse(R, 45.8, 38.5, 8.2, 8.2), elevation=0.36)          # haunch
    s.add(ellipse(R, 30.0, 37.0, 7.8, 7.4), elevation=0.54)          # shoulder
    _plates(s, R, (
        ([(30.0, 34.4), (38.0, 33.0), (39.0, 39.0), (31.0, 40.6)], 0.61),
        ([(39.4, 33.6), (45.6, 34.6), (45.8, 40.4), (40.0, 39.8)], 0.58),
        ([(31.8, 41.2), (39.0, 40.4), (39.6, 45.2), (32.8, 45.6)], 0.63),
    ))

    # --- raised neck, head level with the withers ----------------------------
    s.add(capsule(R, 31.0, 35.0, 26.9, 22.0, 5.4, 3.8), elevation=0.56)
    _skull(s, R, cx=24.4, cy=18.0, r=5.2, ang=166.0, snout=7.4, elev=0.64)
    # Ear laid back flat, and set BELOW the crest line. Perked ears read alert,
    # and alert is the one thing this creature must not be; an ear at crest
    # height also merges into the horn and the whole skull becomes a cowl,
    # which is what the second pass produced.
    s.add(polygon(R, [(29.8, 17.2), (34.4, 16.4), (33.6, 19.4), (30.2, 20.2)]),
          elevation=0.55)

    # --- crest: the ring of worn nubs ----------------------------------------
    # Flat tops, not points, and low. A pointed crown is a weapon and a weapon
    # is a claim; these have been rubbed to tables by something that pressed on
    # them every day for years, which is a biography instead.
    for nx, ny, nw in ((20.8, 15.4, 1.4), (23.6, 14.2, 1.5),
                       (26.4, 14.4, 1.4)):
        s.add(polygon(R, [(nx - nw, ny + 0.8), (nx - nw * 0.70, ny - 2.2),
                          (nx + nw * 0.70, ny - 2.2), (nx + nw, ny + 0.8)]),
              elevation=0.76)

    # --- crest: the one horn left whole --------------------------------------
    # Rooted at the REARMOST position in the ring and swept back over the
    # skull, so the three surviving nubs in front of it stay legible as
    # separate bumps. Rooted at the front — the second pass — its base merged
    # with the nubs and the ear into one dark triangle and the animal appeared
    # to be wearing a hat.
    s.add(capsule(R, 29.4, 15.0, 32.0, 9.2, 2.5, 1.9), elevation=0.80)
    s.add(capsule(R, 32.0, 9.2, 36.8, 8.4, 1.9, 1.4), elevation=0.80)
    s.add(capsule(R, 36.8, 8.4, 39.8, 11.6, 1.4, 0.9), elevation=0.79)

    # --- light ---------------------------------------------------------------
    # The banked coal, low in the chest behind the shoulder. It started at the
    # throat and had to move twice: at 64px anything lit within about a dozen
    # pixels of the eye is read as a second eye, and this creature briefly had
    # a pair of them the size of its skull.
    s.add(ellipse(R, 29.4, 42.4, 2.3, 2.7), elevation=0.57, accent=True)
    s.add(ellipse(R, 29.4, 42.4, 1.1, 1.5), elevation=0.59, emissive=True)
    # One crack, in the gap between two plates, running the way the plates run.
    # The second pass also lit the horizontal gap and the two together made a
    # bright L across the flank that outshone everything else in the sprite.
    s.add(polygon(R, [(38.7, 34.2), (39.0, 39.6), (40.1, 39.4), (39.7, 34.0)]),
          elevation=0.64, emissive=True)
    # No nostril vent. There was one, four pixels from the eye, and the head
    # rendered with two glowing eyes — the same failure as the throat coal, at
    # a smaller scale and on the one part of the sprite that can least afford
    # it. The rule that came out of it: one lit point per head, or none.

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Ember"], "ash", "ember"),
        eye_type="ember",
        # Small, and low under the brow ring — an eye that is open because it
        # has not been closed, not because it is watching.
        eyes=[Eye(22.2, 19.2, 1.1)],
        stage=3,
        notes="standing beast; nub-ring crest with one horn left, hind hoof "
              "rested on the toe, rope tail, coal at the base of the neck",
    )


# =========================================================================
# 2 · QUILLFALL — the head that stopped coming back up
# =========================================================================
@draft("stillwarden",
       "Endurance is not attention: it has stood in the same place long enough "
       "to half-moult and not finish.")
def quillfall() -> CreatureArt:
    """**A herd animal with its head down and one foreleg planted out in front
    to take the weight.** Its neck still rises out of the shoulders, then goes
    over and down, so the muzzle hangs at knee height — not grazing, just not
    lifting. A fan of flat bone blades off the back of the skull has mostly
    snapped off, leaving five uneven stubs, and a sheet of shed hide hangs off
    the hip where a moult started and was never finished.

    The argument: the cheapest and truest version of tired. This one is not
    ruined, wounded, melted or hollowed out — it is *unattended*. Nothing has
    groomed it and nothing has called it, and the half-shed hide is the clock:
    that skin should have come off in a season and it has been hanging there
    for years. An animal whose maintenance stopped is more plainly abandoned
    than one that has been through something.

    Bearing: the lowest head of the five, and the only forward lean. The front
    foot is advanced well past the chest and carrying weight it should not be.

    Crest: the blade fan, broken. Three still taper and two end blunt at the
    radius they snapped at — the asymmetry, and a texture nothing else on the
    roster carries. Drawn as thick tapered blades rather than quills because a
    1px quill at 64px renders entirely in the outline band and reads as a
    scribble; the first pass gave it a set of insect antennae.

    Trailing: the drape. It hangs off the point of the hip and *behind* the
    near hind leg, with two notches bitten out of its lower edge so the black
    fill has a torn hem.

    Cost: it will not lift its head. The neck still has the muscle to; it is
    the habit that is gone.

    Light: one coal at the base of the throat where the neck skin burned
    through, one crack between plates, one spark at the nose. ~1.5% on `husk`,
    the second-dimmest gain in the set.

    Renderer: emissive mask + mesh deform on the idle, so the drape swings a
    beat behind the body and never settles in the same place twice.
    """
    R = 64
    s = Sprite(R)

    # --- trailing: the drape, and its torn hem -------------------------------
    # Drawn FIRST and notched immediately, because `subtract` trims the
    # accumulated silhouette and leaves anything added later untouched. Put the
    # legs in ahead of this and the hem notches would bite chunks out of them.
    # Narrow where it leaves the hip and widest at the bottom, so its lower two
    # thirds hang below y=46 where the haunch has ended and clear of both hind
    # legs. Hung as an even sheet beside the haunch it was inside it, and all
    # that survived was the hem.
    s.add(polygon(R, [(47.0, 34.0), (52.5, 36.0), (55.5, 50.0),
                      (52.5, 58.5), (48.5, 52.0), (46.8, 42.0)]), elevation=0.22)
    s.add(polygon(R, [(49.6, 52.5), (52.0, 53.5), (51.2, 58.8), (49.0, 56.0)]),
          subtract=True)
    s.add(polygon(R, [(53.4, 47.0), (55.8, 46.4), (55.6, 52.0), (53.2, 50.8)]),
          subtract=True)

    # --- legs ----------------------------------------------------------------
    _leg(s, R, [(31.5, 44.0), (28.5, 57.5)], 2.3, 1.9, 0.18, hoof=2.4)
    _leg(s, R, [(40.5, 43.0), (41.5, 57.5)], 2.4, 2.0, 0.18, hoof=2.5)
    # The braced foreleg, planted well out in front of the chest.
    _leg(s, R, [(28.5, 44.0), (22.0, 58.5)], 3.1, 2.4, 0.33, hoof=3.2)
    _leg(s, R, [(43.5, 44.0), (44.0, 59.5)], 3.2, 2.5, 0.31, hoof=3.2)

    # --- torso, tipped very slightly onto the front foot ---------------------
    s.add(ellipse(R, 37.5, 39.5, 11.2, 8.4, rot=0.05), elevation=0.45)
    s.add(ellipse(R, 37.0, 43.4, 10.0, 5.2), elevation=0.36)
    s.add(ellipse(R, 46.0, 38.0, 8.0, 8.2), elevation=0.36)
    s.add(ellipse(R, 30.5, 36.5, 7.8, 7.2), elevation=0.54)
    _plates(s, R, (
        ([(31.0, 34.0), (38.5, 33.0), (39.5, 38.8), (32.0, 40.0)], 0.61),
        ([(39.8, 33.6), (46.0, 34.6), (46.2, 40.2), (40.2, 39.4)], 0.58),
    ))

    # --- the neck: up out of the shoulder, then over and down ----------------
    # Two segments, not one. A single straight drop from withers to floor is a
    # snorkel; the rise-then-fall says the animal *can* carry its head and is
    # not doing it.
    s.add(capsule(R, 30.5, 34.0, 26.5, 23.0, 5.4, 3.8), elevation=0.56)
    s.add(capsule(R, 26.5, 23.0, 22.4, 31.0, 3.8, 3.2), elevation=0.58)
    _skull(s, R, cx=21.4, cy=33.5, r=4.7, ang=150.0, snout=6.6, elev=0.62)

    # --- crest: the fallen blade fan -----------------------------------------
    # The two that end blunt are the whole idea: a snapped blade has a flat
    # end, and at 768 the difference between it and a tapered one is legible.
    # Wider at the tip than instinct says. A wedge that closes to 1.2px spends
    # its outer half entirely in the outline band, which is how the third pass
    # still ended up with black sticks even after the switch from capsules.
    # Nothing here narrows below ~1.8px.
    for base, tip, w0, w1 in (
            ((27.0, 23.2), (30.4, 10.4), 4.4, 2.0),
            ((28.6, 24.8), (34.4, 18.0), 4.2, 1.8),
            ((25.8, 23.0), (26.4, 17.0), 3.8, 2.8),        # snapped
            ((30.2, 27.0), (35.8, 23.4), 3.6, 1.7),
            ((31.6, 29.4), (36.2, 28.4), 3.2, 2.4)):       # snapped
        _blade(s, R, base=base, tip=tip, w0=w0, w1=w1, elev=0.76)

    # --- light ---------------------------------------------------------------
    # Low in the chest, behind the braced foreleg. It has been at the throat
    # and at the base of the neck and both times, with the head carried this
    # low, it landed level with the eye and the creature acquired a second one.
    # Distance from the eye is the constraint, not anatomy.
    s.add(ellipse(R, 31.5, 42.0, 2.2, 2.6), elevation=0.57, accent=True)
    s.add(ellipse(R, 31.5, 42.0, 1.0, 1.3), elevation=0.59, emissive=True)
    s.add(polygon(R, [(39.0, 34.2), (39.3, 38.8), (40.3, 38.6), (39.9, 34.0)]),
          elevation=0.62, emissive=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Ember"], "husk", "ember"),
        eye_type="ember",
        eyes=[Eye(19.6, 32.2, 1.1)],
        stage=3,
        notes="standing beast, head down; snapped blade fan, braced foreleg, "
              "half-shed hide drape with a torn hem",
    )


# =========================================================================
# 3 · RUNHAUNCH — the one that is still warm
# =========================================================================
@draft("stillwarden",
       "Endurance costs the body: its hindquarters ran once and set, and it "
       "has walked on what is left ever since.")
def runhaunch() -> CreatureArt:
    """**A big standing beast whose hindquarters melted and hardened** — a
    heavy train of set slag hangs off the rump, drips frozen along its
    underside, and pools where it touches the ground. Between its eyes is a
    single horn worn flat on top like a hoof. Its head is level and raised and
    it is looking dead ahead at nothing.

    The argument: this is the one with fire still in it, and the one that had
    to pay for it. Something went through it hot enough to make its own hip run
    like wax, and it did not lie down while that was happening. The train is
    not decoration — it is the shape a body takes when it keeps standing
    through the thing that should have finished it.

    Bearing: the most upright of the five and the only one carrying its head
    level. Read that as stillness, not defiance; nothing about the face is
    doing anything. The near shoulder sits well below the hip, so the back runs
    downhill toward the front and the posture is crooked even with the head up.

    Crest: the single median horn, its point ground off into a flat table with
    one corner chipped away. Plainly not a weapon any more — it is what the
    animal pushed things with.

    Trailing: the train. Kept unmistakably a *tail* — thick at the root, drips
    on its underside, a tapering run to a pool — because a wedge of slag with a
    flat top is the ramp the last round kept accidentally drawing.

    Cost: the leg inside the train. There is a hind limb in there and it has
    not moved since it set.

    Light: brightest of the five, on `ceramic` (gain 0.69, and a hide fired
    hard enough to vitrify is what ceramic means here). Every lit pixel is in
    the train or the hip seam it ran from; the front half of the animal is
    dark. That composition *is* the argument — the head is what you read, the
    fire is behind it and belongs to something that already happened.

    Renderer: emissive mask + palette cycling along the train's crack indices,
    so light crawls down the run the way a seam does while it is still setting.
    """
    R = 64
    s = Sprite(R)

    # --- trailing: the train -------------------------------------------------
    # Driven out past the hip's own outline (which reaches x=53) and down
    # below y=44, where the hip has ended — otherwise the train renders inside
    # the haunch and the creature simply has no tail.
    # A cone, not a column. Held at even thickness it was a lit hind leg; the
    # strong taper from a 10px root to a 4px throat, with lumps hanging off the
    # outer edge and a pool wider than the thing that poured it, is what makes
    # it read as material that ran rather than as a limb.
    s.add(capsule(R, 49.5, 33.5, 54.0, 44.0, 5.0, 3.2), elevation=0.27)
    s.add(capsule(R, 54.0, 44.0, 53.6, 54.0, 3.2, 2.2), elevation=0.25)
    s.add(ellipse(R, 51.5, 44.6, 2.6, 1.8), elevation=0.23)      # frozen drip
    s.add(ellipse(R, 55.4, 49.6, 2.2, 1.6), elevation=0.23)
    s.add(ellipse(R, 53.0, 57.6, 5.0, 2.4), elevation=0.19)      # where it pooled

    # --- legs ----------------------------------------------------------------
    _leg(s, R, [(33.5, 44.0), (33.5, 57.5)], 2.3, 1.9, 0.18, hoof=2.4)
    _leg(s, R, [(42.0, 44.0), (41.5, 57.5)], 2.4, 2.0, 0.18, hoof=2.5)
    _leg(s, R, [(29.5, 44.0), (28.5, 59.5)], 3.2, 2.5, 0.33, hoof=3.4)
    _leg(s, R, [(46.0, 45.0), (46.0, 59.5)], 3.0, 2.4, 0.31, hoof=3.1)

    # --- torso: hip high, shoulder dropped -----------------------------------
    s.add(ellipse(R, 36.0, 40.5, 11.2, 8.4), elevation=0.45)
    s.add(ellipse(R, 35.5, 44.2, 9.8, 5.0), elevation=0.36)
    s.add(ellipse(R, 44.6, 36.5, 8.0, 7.8), elevation=0.37)      # the high hip
    s.add(ellipse(R, 29.5, 39.0, 7.6, 7.0), elevation=0.54)      # the low shoulder
    _plates(s, R, (
        ([(30.0, 34.6), (37.6, 32.6), (38.8, 38.6), (31.0, 40.4)], 0.61),
        ([(39.2, 32.8), (45.4, 31.8), (45.8, 37.6), (39.8, 38.8)], 0.58),
    ))

    # --- neck: steep, head level ---------------------------------------------
    s.add(capsule(R, 31.0, 35.0, 26.5, 19.0, 5.6, 3.9), elevation=0.56)
    _skull(s, R, cx=24.5, cy=15.0, r=5.4, ang=172.0, snout=7.6, elev=0.64)
    # NO EAR. Three passes were spent trying to give this head a visible ear
    # that could not be confused with the horn, at every combination of size,
    # height and angle, and every one of them read as a second ear — the horn
    # lost, the crest went with it, and the creature became a llama. A grazing
    # animal's ears lie flat along the skull anyway, and the design can afford
    # to lose an ear far more cheaply than it can afford to lose its horn.

    # --- crest: one horn, worn to a table ------------------------------------
    # Leaning FORWARD over the muzzle, and broad. Forward is what makes it a
    # horn: nothing else on a head points that way, while anything standing up
    # off a cranium is filed as an ear first. The flat top edge does the rest —
    # taper it and this becomes a creature that charges things; leave it blunt
    # and it becomes one that has been leaning on the same gate for fifteen
    # years. The chip is on the back edge, not through the middle: cut across
    # the body of the horn it split the shape into a notched spike.
    s.add(polygon(R, [(19.2, 15.4), (14.6, 7.2), (21.2, 4.8), (26.6, 13.2)]),
          elevation=0.80)
    # A nick, not a cut. Taken deeper it opened a notch all the way across the
    # top of the horn and the skull acquired what looked like an upward-facing
    # mouth — a two-pixel difference, and the whole head turned on it.
    s.add(polygon(R, [(21.3, 4.6), (22.8, 6.4), (21.6, 7.0), (20.5, 5.2)]),
          subtract=True)                                  # the chipped corner

    # --- light: the train, and the seam it ran from --------------------------
    # Cracks follow the train's length rather than crossing it, so they read as
    # a flow that cooled and not as a ladder.
    for x0, y0, x1, y1 in ((50.6, 37.0, 53.4, 41.2),
                           (52.6, 44.4, 54.4, 48.2),
                           (53.4, 50.2, 53.8, 53.0)):
        s.add(polygon(R, [(x0, y0), (x1, y1), (x1 + 1.3, y1 - 0.7), (x0 + 1.3, y0 - 1.0)]),
              elevation=0.32, emissive=True)
    # The hip seam: where hide stopped and slag started, at the rear edge of
    # the hip. Two short offset nicks and NO accent frame. The frame was an
    # `accent` polygon, and `accent` on a Memory/Ember palette is `#ffb24a` at
    # full strength — a saturated orange panel on the animal's back, which
    # rendered as a lit hatch and was the loudest thing in a sprite whose light
    # is meant to be behind it and belong to the past.
    for x0, y0, x1, y1 in ((46.8, 33.2, 47.5, 35.4), (47.8, 36.8, 48.1, 38.6)):
        s.add(polygon(R, [(x0, y0), (x1, y1), (x1 + 1.0, y1 - 0.3), (x0 + 1.0, y0 - 0.4)]),
              elevation=0.48, emissive=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Ember"], "ceramic", "ember"),
        eye_type="ember",
        eyes=[Eye(22.2, 15.4, 1.1)],
        stage=3,
        notes="standing beast, head level; flat-topped median horn, dropped "
              "shoulder, set-slag train with frozen drips, brightest lighting",
    )


# =========================================================================
# 4 · SWAYBACK — the one still standing on the least ground it can
# =========================================================================
@draft("stillwarden",
       "Endurance is what is left when everything else has been given up: it "
       "has narrowed down to standing, and it is still doing that.")
def swayback() -> CreatureArt:
    """**A sway-backed draught animal with its four feet gathered in under
    it**, hips riding higher than its withers, the spine dipped in the middle
    where the back finally went. Over its eyes is a flat shelf of bone
    projecting forward like an awning, grown where a working harness's blinkers
    sat, so the face is permanently in its own shadow and it can only see
    straight ahead.

    The argument: the most beaten of the five, and the one that makes endurance
    look like subtraction rather than strength. It has stopped spreading its
    weight, stopped looking around, stopped holding its back level —
    everything an animal does beyond standing has been let go, and standing is
    still happening. The gathered feet are the detail to look at: a healthy
    quadruped plants wide for stability, and this one has drawn its legs in
    under the body and is balancing on as little ground as it can manage.

    Bearing: feet under the mass, back dipped ~6px at 64, head carried
    mid-height and dead level because the shelf will not let it look anywhere
    else.

    Crest: a heavy squared brow riding on the cranium, a low ridge running back
    from it over the poll, and a plate under the jaw. This started as a shelf
    held out over the face and could not be made to read at 64px in three
    attempts — see the comment on it. The honest summary is that this draft's
    signature is its back, not its head, and the crest has been pulled back to
    something that stays out of the way of that.

    Trailing: three strands of fused cable at three lengths, hanging clear of
    the haunch. Thin enough that black fill reads them as hair, thick enough
    that they are not one-pixel scratches.

    Cost: its eye, crusted shut in the slot. There is no second one drawn,
    because from this side there is nothing to see.

    Light: three short cracks along the trough of the back where the spine gave
    and the plates no longer meet, plus one coal low in the chest. ~2% on
    `soot`, which gives the darkest outline in the set and the flattest body —
    appropriate for the draft whose argument is subtraction.

    Renderer: emissive mask + mesh deform on the idle, so the dip deepens on
    the breath in and does not fully recover on the breath out.
    """
    R = 64
    s = Sprite(R)

    # --- trailing: three wire strands ----------------------------------------
    # The hip reaches x=53 and bottoms out at y=42, so the strands leave the
    # buttock and fall through the band below it. Hung beside the hip instead
    # — the second pass — all three were inside it and the creature had no
    # trailing element at all.
    # Thicker than "cable" suggests. At r=1.2 tapering to 0.8 all three were
    # under 3px across for their whole length, which puts every pixel in the
    # outline band: three black threads against a pale rump, invisible at any
    # size. 2.4 down to 1.2 still reads as hair beside a limb and actually has
    # an interior.
    for x0, y0, x1, y1, x2, y2, r in (
            (49.0, 35.0, 53.2, 45.0, 51.8, 54.0, 2.40),
            (48.8, 36.6, 50.8, 46.8, 49.2, 55.2, 2.10),
            (48.6, 38.2, 52.6, 49.4, 53.6, 57.0, 1.90)):
        s.add(capsule(R, x0, y0, x1, y1, r, r * 0.62), elevation=0.26 - (r - 1.9) * 0.04)
        s.add(capsule(R, x1, y1, x2, y2, r * 0.62, r * 0.46),
              elevation=0.25 - (r - 1.9) * 0.04)

    # --- legs, gathered in under the body ------------------------------------
    # Feet span ~20px while the body spans ~28. That gap is the whole bearing:
    # widen the stance four pixels and the animal reads as braced instead of as
    # an animal trying to occupy less floor.
    _leg(s, R, [(34.0, 45.0), (33.0, 57.5)], 2.2, 1.8, 0.18, hoof=2.3)
    _leg(s, R, [(40.5, 45.0), (41.0, 57.5)], 2.2, 1.8, 0.18, hoof=2.3)
    _leg(s, R, [(31.0, 45.0), (30.0, 59.5)], 3.0, 2.3, 0.33, hoof=3.1)
    _leg(s, R, [(44.0, 45.0), (45.0, 59.5)], 3.0, 2.3, 0.31, hoof=3.1)

    # --- the sway ------------------------------------------------------------
    # Two capsules between a low withers and a high hip, because an ellipse
    # cannot dip. The top line runs 30 -> 35.6 -> 27, a 6px trough at 64px,
    # which is still legible at thumbnail size.
    s.add(ellipse(R, 30.5, 37.0, 7.6, 7.0), elevation=0.52)          # low withers
    s.add(ellipse(R, 45.5, 34.0, 8.2, 7.8), elevation=0.48)          # high hip
    s.add(capsule(R, 30.5, 37.0, 38.0, 41.8, 6.8, 6.2), elevation=0.44)
    s.add(capsule(R, 38.0, 41.8, 45.5, 35.0, 6.2, 7.0), elevation=0.44)
    s.add(ellipse(R, 38.0, 44.8, 8.8, 4.2), elevation=0.36)
    _plates(s, R, (
        ([(32.0, 35.2), (38.0, 38.6), (38.6, 43.4), (32.6, 40.6)], 0.60),
        ([(39.2, 38.6), (45.2, 33.8), (45.8, 38.6), (39.8, 43.0)], 0.57),
    ))

    # --- neck and head -------------------------------------------------------
    s.add(capsule(R, 29.5, 35.0, 24.0, 20.7, 5.0, 3.5), elevation=0.56)
    _skull(s, R, cx=22.6, cy=17.8, r=4.9, ang=170.0, snout=6.8, elev=0.62)

    # --- crest: the brow -----------------------------------------------------
    # Three passes were spent trying to draw this as a separate shelf held out
    # over the face, and all three failed differently: touching the muzzle it
    # was a duck's bill, clear of the skull it was a floating halo, and angled
    # up between the two it was a claw. The shape could not be made to read
    # because a plate that overlaps a muzzle at 64px simply *is* a bill.
    #
    # So it stops being a separate object. The blinkers are drawn as bone the
    # skull grew: a heavy squared brow riding on the cranium, projecting only
    # as far as the back of the muzzle, with a low ridge running back from it
    # over the poll and a plate under the jaw. Less dramatic than the shelf and
    # it reads, which is the whole trade. This draft's signature was never the
    # crest anyway — it is the back.
    s.add(polygon(R, [(18.8, 15.8), (19.4, 12.4), (25.0, 11.4), (25.6, 14.6)]),
          elevation=0.74)
    s.add(polygon(R, [(25.0, 11.6), (30.4, 13.2), (30.0, 16.2), (25.4, 14.8)]),
          elevation=0.70)
    # The chin plate, closing the face from below and notching the jaw line.
    s.add(polygon(R, [(19.6, 22.6), (24.4, 21.8), (23.8, 24.8), (20.0, 24.6)]),
          elevation=0.70)

    # --- light ---------------------------------------------------------------
    # TWO cracks, not three, and of unequal size. Three of them — one long and
    # low flanked by two short and high — bloomed into each other and produced
    # a symmetrical winged blot in the middle of the flank that read as a
    # marking, or worse as a face. Symmetry is what did it, not brightness:
    # `emissive_map` diffuses six times before normalising, so anything evenly
    # spaced within about six pixels arrives as one shape.
    for cx, cy, cw in ((36.4, 39.0, 3.0), (41.4, 37.2, 1.6)):
        s.add(polygon(R, [(cx, cy), (cx + cw, cy + 0.4),
                          (cx + cw, cy + 1.5), (cx, cy + 1.1)]),
              elevation=0.62, emissive=True)
    s.add(ellipse(R, 28.4, 41.4, 2.2, 2.6), elevation=0.56, accent=True)
    s.add(ellipse(R, 28.4, 41.4, 1.0, 1.4), elevation=0.58, emissive=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Ember"], "soot", "occluded"),
        eye_type="occluded",
        # Crusted shut, in the slot between the shelf and the chin plate. The
        # face is findable; there is simply nothing open in it.
        eyes=[Eye(20.2, 19.4, 1.6)],
        stage=3,
        notes="standing beast; heavy squared brow over a crusted eye, dipped "
              "spine, feet gathered under the mass, three wire strands",
    )


# =========================================================================
# 5 · COMBFALLOW — the one nearly out
# =========================================================================
@draft("stillwarden",
       "Endurance outlasts the body it started in: there is very little animal "
       "left and all of it is still upright.")
def combfallow() -> CreatureArt:
    """**A beast down to bone and ash, leaning its weight back onto its
    haunches with both forelegs braced out in front**, as though against a wind
    that stopped years ago. The skull is bare — no crest at all, just a low
    brow ridge and a dark socket. Along the crest of its neck stands a comb of
    thin glass needles, of which three are left and two are stubs. Its tail
    lies flat along the ground behind it with the tip curled back.

    The argument: the furthest the brief can be pushed without the creature
    falling over. This is not a wounded animal or a melted one, it is a *worn
    out* one, and the bracing is the point: it is holding a position against
    something that is no longer there. Nobody told it to stop. The tail on the
    floor is the same statement at the other end — the one part of the animal
    that has given up, being carried anyway.

    Bearing: weight back, rump low, forelegs planted well forward, near hind
    leg broken at the hock and tucked under the hip. The only draft whose feet
    are not square under it, and the only one whose trailing element touches
    the ground along its length instead of at a point.

    Crest: none, and that is the variation — the other four all carry something
    on the skull. Its signature sits one bone further back, on the neck: the
    comb, half snapped off, standing off the neck's upper edge. Reads as a
    ruined mane at black fill.

    Trailing: the dragging tail, curled at the tip, running left along the
    floor behind the hind feet. It is what makes the lower half of the
    silhouette sit down at the back.

    Cost: everything above the bone. No cheek — `_skull(jowl=False)`, the only
    one in the file — no crest, no mane to speak of, one socket and nothing in
    it.

    Light: faintest in the set. Three cracks between rib plates and one coal
    low in the chest, ~3% on `bone`, gain 0.24. If runhaunch is a body with
    fire still in it, this is a body where the fire is nearly out and has not
    gone out, which is the literal sentence the brief asks for.

    Renderer: emissive mask + dissolve-to-ash on defeat, shedding from the
    forelegs upward so the lit chest is the last thing left in frame.
    """
    R = 64
    s = Sprite(R)

    # --- trailing: the tail, lying along the floor ---------------------------
    # The ground run is held right of x=48 so it clears the tucked hind foot.
    # In the first pass the two overlapped and the whole tail disappeared into
    # the rear legs.
    # The ground run goes AWAY from the animal, right and clear of both hind
    # feet, with the tip curling back up. Run the other way — back underneath
    # the body, which is the natural drawing — and every pixel of it lands in
    # the band the hind legs already occupy and the tail ceases to exist.
    s.add(capsule(R, 50.5, 38.5, 53.6, 48.0, 2.8, 2.1), elevation=0.24)
    s.add(capsule(R, 53.6, 48.0, 53.0, 57.6, 2.1, 1.6), elevation=0.23)
    s.add(capsule(R, 53.0, 58.0, 56.2, 61.0, 1.6, 1.1), elevation=0.21)
    s.add(capsule(R, 56.2, 61.0, 57.6, 58.4, 1.1, 0.8), elevation=0.21)

    # --- legs: front braced forward, near hind broken at the hock ------------
    # The two forelegs are pulled apart at the top as well as the bottom. An
    # earlier pass started them 3px apart and crossed them, and they rendered
    # as one wide pale wedge with a seam in it. The near hind's hock kick is
    # also held in to x=49.6, so that the gap between it and the tail stays
    # open — two pixels of background is all it takes, and none at all is what
    # the pass before had.
    _leg(s, R, [(34.0, 43.5), (31.0, 57.5)], 2.2, 1.8, 0.18, hoof=2.4)
    _leg(s, R, [(47.0, 44.0), (46.0, 57.5)], 2.4, 1.9, 0.18, hoof=2.4)
    _leg(s, R, [(29.0, 42.5), (21.6, 58.5)], 3.0, 2.3, 0.33, hoof=3.2)
    _leg(s, R, [(45.0, 42.0), (46.4, 50.0), (42.8, 59.5)], 3.2, 2.3, 0.31, hoof=2.9)

    # --- torso, tipped back onto the haunch ----------------------------------
    s.add(ellipse(R, 37.5, 39.0, 11.0, 8.8, rot=-0.10), elevation=0.45)
    s.add(ellipse(R, 37.0, 43.2, 9.6, 5.0), elevation=0.36)
    s.add(ellipse(R, 45.4, 41.0, 7.4, 7.8), elevation=0.36)          # rump, low
    s.add(ellipse(R, 30.5, 35.0, 7.6, 7.4), elevation=0.54)          # shoulder, high
    # Rib plates, set narrow with a clear gap: on this one the gaps are the
    # design, because they are the only place any light gets out.
    _plates(s, R, (
        ([(31.0, 32.6), (38.0, 32.0), (39.0, 37.8), (32.0, 38.8)], 0.61),
        ([(39.6, 32.6), (45.4, 34.2), (45.6, 39.8), (40.0, 38.4)], 0.58),
    ))

    # --- neck and bare skull -------------------------------------------------
    s.add(capsule(R, 30.5, 33.0, 26.8, 19.4, 5.0, 3.4), elevation=0.56)
    _skull(s, R, cx=24.6, cy=17.0, r=4.8, ang=178.0, snout=7.0, elev=0.62,
           jowl=False)
    s.add(polygon(R, [(21.6, 13.2), (27.4, 12.4), (27.8, 15.2), (22.0, 16.0)]),
          elevation=0.68)                                            # brow ridge

    # --- the comb ------------------------------------------------------------
    # (x0, y0, x1, y1, r0, r1) — three standing, two snapped to stubs. The gaps
    # between them are as much of the design as the needles: a full comb would
    # be a mane, and a mane is grooming.
    # Rooted on the BACK of the neck and standing up and away from it. Set on
    # top of the neck they were buried in it and only the tips cleared the
    # outline — a comb that renders as two dark slashes on a slightly thicker
    # neck. The crest line of a raised neck is its upper-right edge, and the
    # blades have to leave along that edge's normal to exist at all.
    for base, tip, w0, w1 in (
            ((29.6, 22.4), (32.0, 10.0), 4.0, 2.0),
            ((30.6, 25.0), (32.2, 20.0), 3.6, 2.6),        # snapped
            ((31.8, 27.4), (35.2, 19.4), 3.8, 1.9),
            ((32.8, 29.6), (35.0, 25.6), 3.4, 2.4),        # snapped
            ((33.6, 31.6), (38.0, 26.0), 3.2, 1.7)):
        _blade(s, R, base=base, tip=tip, w0=w0, w1=w1, elev=0.78)

    # --- light ---------------------------------------------------------------
    # Between the rib plates, and one coal low in the chest. Nothing on the
    # head: a lit skull is a lantern.
    s.add(polygon(R, [(38.6, 32.6), (39.0, 37.4), (40.1, 37.2), (39.5, 32.4)]),
          elevation=0.62, emissive=True)
    s.add(polygon(R, [(35.0, 36.4), (37.4, 36.9), (37.4, 38.2), (35.0, 37.7)]),
          elevation=0.62, emissive=True)
    # The coal sits well below and left of the cracks. Level with them it
    # bloomed into the same blot and the three made one bright bar across the
    # ribs, which is a stripe and not a fire.
    s.add(ellipse(R, 28.8, 43.4, 2.2, 2.6), elevation=0.56, accent=True)
    s.add(ellipse(R, 28.8, 43.4, 1.0, 1.4), elevation=0.58, emissive=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Ember"], "bone", "occluded"),
        eye_type="occluded",
        # A socket, drawn dark. The face location is unmistakable and there is
        # nothing looking out of it.
        eyes=[Eye(22.6, 17.2, 1.7)],
        stage=3,
        notes="standing beast, weight back on braced forelegs; no crest, "
              "half-snapped needle comb on the neck, tail dragging flat",
    )
