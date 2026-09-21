"""CHRONARCH — five animals for the apex of the time apparatus. Memory, 64px.

Working name only; the naming candidates are argued in the report, not here.
Nothing in this module is registered with `@creature`, so the shipped roster
stays at 100 and `python -m tools.sprite.build --check` never sees it.

RULE ZERO, AND WHY IT IS RULE ZERO
----------------------------------
The previous five designs for this slot were rejected for reading as abstract
sculpture: a beam on eleven legs that renders as a bench, a stack of plates, an
outline nested inside itself. They were chasing silhouette novelty, because
that is the thing validate.check_roster_uniqueness can measure, and novelty of
topology is easiest to get by abandoning anatomy.

So the order of operations is inverted here. Each of these five is an animal
first — a snake, a grazing beast, a stooped walker, a moth, a risen serpent —
and the uniqueness score is a bar it has to clear afterward, not the thing it
is aiming at. Every one of the five has:

    a head that is a separate mass from the body, with a jaw line drawn as a
    real elevation step so a face is findable at a glance;
    a torso you could put a ribcage in;
    limbs (or a body doing the limbs' job) that attach where limbs attach;
    a front and a back.

If it stops being obvious which end you would walk toward, it is wrong,
however good the idea.

THE ROSTER'S OWN VOCABULARY
---------------------------
game/data/species.json gives all 100 shipped creatures a `legacyShape`, and
every one of them is an animal: blob 18, bird 13, beast 11, golem 9, mouse 6,
hound 6, serpent 6, bug 6, wisp 5, bloom 5, mound 5, rock 4, moth 3, stone 2,
titan 1. Each design below commits to one and honours it:

    unshed        serpent     a snake, coiled, at rest
    driftback     beast       a standing grazer with its head down
    overshoulder  beast       a stooped walker looking behind itself
    restwing      moth        a moth at rest, wings closed over its back
    vigil         serpent     a snake risen into a column

BREAKING THE GLASS FAMILY
-------------------------
Pure Memory is not a reserved slot — echoling, mnemoth, reveriekit, orasovran,
wistnib, mnemomaw, solacecolossus and reveriewarden are already there. Four of
those eight are built from glass panels and lenses, and that is the family
resemblance worth breaking. So:

    NO design here uses the `glass` or `quartz` material, and NO design here
    uses the `instrument` eye. The five take husk, ash, bone, membrane and
    soot, and slit / occluded / void / compound / slit.

Memory still shows in the surface treatment design/00 s6 asks for — doubled
edges, an after-image offset — but it is drawn as a second overlapping wing, a
second shed body, a second outline of horn, never as a lens.

INEVITABLE, NOT POWERFUL
------------------------
Elari's family is quiet. Nothing here rears at the viewer, spreads, roars or
braces. Four of the five are in a posture they have plainly been holding for a
long time, and the fifth is walking without looking where it is going. The
"time" idea is carried by what each one has kept rather than by any apparatus:
a skin it never finished leaving, a drift that settled on it, a direction it
looks in, a wing it stopped opening, a length of itself that has set solid.

NOT THE THREE OBVIOUS ANSWERS. No clock face, no dial, no hourglass, no
waisted twin-lobe, and no long-necked armoured quadruped with wings — checked
by eye on the black-fill row of the 768px sheet, which is also where these
were ranked. The previous round ranked off 4x thumbnails and got it wrong.

MEASURED, with validate.check_roster_uniqueness's own comparison, against all
100 shipped silhouettes. The bar is 0.86; worst case per design:

    unshed       0.54 ionreign      driftback  0.69 quagmire
    overshoulder 0.58 magmalith     restwing   0.52 kindlecrag
    vigil        0.49 magmalith     worst pair among the five: 0.53

Mirror-IoU runs 0.41-0.56 against a 0.94 cap, so all five satisfy design/00
s3.2 on their own rather than on a technicality — each carries one authored
asymmetry (a snapped crest scute, a broken horn, a healed-off wrist, a
snapped antenna, a snapped fan blade) on top of an already one-sided pose.

THREE THINGS THE 768px PASS CHANGED, none of which showed at 4x: the snake's
coils were one fused lump until the strands were pulled 2-3px apart; the
moth's hindwing streamers were reading as two extra legs until they were
thinned and hung clear of the last tarsus; and driftback carried four white
accent bars across its back that came out looking like glass panels — the
exact tell these five exist to break — so they were deleted.

ELARI'S PLANTED SECRETS (design/05 s5) ARE NOT TOUCHED. `restwing` is a moth
and Elari is a moth-wisp, which is a rhyme the brief invites; it has two
antennae, four legs on the ground, one pair of closed wings and no shadow
behaviour of any kind, and it makes no sound. Nothing here counts anything.
"""
from __future__ import annotations

import math

from .. import palette as pal
from ..canvas import Sprite, capsule, ellipse, polygon
from ..creature import CreatureArt, Eye
from ..draft import draft

R = 64


# ===========================================================================
# 1 · UNSHED — a snake still wearing the animal it used to be
# ===========================================================================
#
# A big constrictor at rest: three loops of coil on the ground, the neck
# rising out of the pile, the head held low and level above its own body. It
# is a snake. That is the whole first read.
#
# The idea is in one detail: it never finished shedding. The skin of its
# previous, smaller self is still attached at the tail and lies behind it in a
# long torn ribbon, and one section of the coil is still sleeved in that old
# skin, gone hard, so that length of body has not bent in years.

@draft("chronarch", "a coiled snake that never finished leaving its last body behind")
def unshed() -> CreatureArt:
    s = Sprite(R)

    # --- the coils ---------------------------------------------------------
    # One continuous tube you can trace: neck -> right along the top loop ->
    # U-turn at the right -> back left -> U-turn at the left -> right along
    # the ground -> tail. The strands are deliberately kept 2-3px APART so
    # background shows between them; three touching sausages merge into a
    # single lump at fill, which is exactly what the first pass did.
    s.add(capsule(R, 26.0, 36.0, 47.0, 37.0, 3.5, 3.5), elevation=0.38)
    s.add(capsule(R, 47.0, 37.0, 51.5, 41.0, 3.5, 3.5), elevation=0.40)
    s.add(capsule(R, 51.5, 41.0, 49.0, 45.6, 3.5, 3.5), elevation=0.42)
    s.add(capsule(R, 49.0, 45.6, 16.0, 46.4, 3.5, 3.5), elevation=0.44)
    s.add(capsule(R, 16.0, 46.4, 11.0, 50.0, 3.5, 3.6), elevation=0.46)
    s.add(capsule(R, 11.0, 50.0, 14.0, 55.2, 3.6, 3.8), elevation=0.48)
    s.add(capsule(R, 14.0, 55.2, 50.0, 56.0, 3.8, 3.6), elevation=0.50)

    # THE COST: a sleeve of unshed skin gripping the middle loop, gone hard.
    # Straight-sided where the body is round, torn open at the near end — the
    # one length of a snake that cannot coil any more.
    # Drawn WIDER than the body it is gripping, so it silhouettes as a collar
    # with square shoulders on a round animal.
    s.add(polygon(R, [(22.0, 41.4), (36.0, 42.0), (36.0, 50.8), (22.0, 50.2)]),
          elevation=0.43)
    for ty in (41.8, 44.8, 47.8):
        s.add(polygon(R, [(22.4, ty), (17.6, ty + 0.4), (18.4, ty + 2.2), (22.6, ty + 2.0)]),
              elevation=0.41)

    # --- neck, out of the pile --------------------------------------------
    s.add(capsule(R, 26.5, 37.0, 25.0, 28.0, 3.8, 3.6), elevation=0.56)
    s.add(capsule(R, 25.0, 28.0, 21.0, 22.0, 3.6, 3.4), elevation=0.58)

    # --- the head ----------------------------------------------------------
    # Broad at the hinge, blunt at the snout, held level over its own body.
    # 19px long on a 64px sprite: a head you cannot miss and cannot mistake
    # for another loop of the body.
    s.add(polygon(R, [(22.0, 17.4), (24.4, 22.0), (21.4, 25.6), (9.0, 26.6),
                      (3.4, 22.6), (6.6, 17.6), (14.0, 15.8)]), elevation=0.64)
    # The jaw is a separate mass at a lower elevation, so the occlusion pass
    # draws the mouth line for free. This is what makes the face findable.
    s.add(polygon(R, [(5.6, 24.0), (20.6, 25.2), (19.4, 29.0), (7.4, 27.8)]),
          elevation=0.52)

    # Signature crest: three big scutes over the skull, each taller than the
    # last, running back into two smaller ones on the neck. The middle one is
    # snapped off flat — the asymmetry, and the only damage on it.
    s.add(polygon(R, [(6.0, 18.6), (9.4, 11.6), (12.6, 17.0), (15.6, 11.0),
                      (16.4, 15.6), (19.6, 8.6), (23.6, 15.4), (24.8, 20.0),
                      (20.0, 20.6), (7.4, 20.8)]), elevation=0.72)
    s.add(polygon(R, [(15.2, 11.4), (17.0, 11.0), (16.6, 14.0), (15.0, 14.2)]),
          subtract=True)
    s.add(polygon(R, [(24.0, 16.6), (27.4, 12.0), (29.6, 17.4), (28.4, 23.4),
                      (24.2, 22.2)]), elevation=0.66)

    # --- what it is dragging ----------------------------------------------
    # The old skin, still attached at the tail: a hollow SHEET trailing back
    # along the ground, wider than the body because nothing is inside it and
    # ragged all the way round. Drawn as a tall curl it read as a raised tail
    # and as a fin; lying flat and torn, it reads as something shed.
    s.add(polygon(R, [(46.0, 48.6), (53.0, 47.2), (56.6, 43.4), (58.6, 47.0),
                      (62.6, 44.0), (61.0, 48.8), (63.8, 50.4), (59.0, 52.6),
                      (62.0, 55.4), (53.0, 56.6), (46.0, 57.2)]),
          elevation=0.28)
    # Torn through in two places — it has been lain on for years.
    s.add(polygon(R, [(52.8, 49.2), (57.6, 48.0), (58.0, 49.6), (53.2, 50.8)]),
          subtract=True)
    s.add(polygon(R, [(50.4, 53.2), (56.0, 52.6), (56.2, 54.0), (50.6, 54.6)]),
          subtract=True)

    # The seam where the new body leaves the old skin — the only light on it.
    for dx in (24.0, 31.0):
        s.add(polygon(R, [(dx, 42.6), (dx + 3.0, 42.8), (dx + 3.0, 43.6), (dx, 43.4)]),
              elevation=0.60, emissive=True)
    # A bleached patch on the husk, where the dead skin has gone pale.
    s.add(polygon(R, [(57.0, 50.0), (60.4, 49.4), (60.6, 51.0), (57.2, 51.6)]),
          elevation=0.32, accent=True)

    return CreatureArt(
        s, pal.build(["Memory"], "husk", "slit"), "slit",
        [Eye(9.8, 20.9, 1.6)],
        stage=3,
        notes=("coiled snake at rest, head held level above its own loops; the "
               "unshed skin of its previous body is still attached at the tail "
               "and torn out behind it, and one loop is sleeved in that skin "
               "gone hard. Renderer features: palette cycling along the husk "
               "index so the trailing skin never quite matches the body it came "
               "off, plus emissive in the seam."))


# ===========================================================================
# 2 · DRIFTBACK — the one with a dune on it
# ===========================================================================
#
# An enormous four-legged grazer standing still with its head down. Not
# armoured, not plated, not winged — heavy shoulders, four pillar legs, a long
# low skull near the ground, one swept horn of bone.
#
# What has happened to it is that ash has been settling on its back long
# enough to become landscape: a wind-carved drift with a shallow windward slope
# running up from the haunch and a steep lee face overhanging the shoulder.
# Nothing about the creature acknowledges it.

@draft("chronarch", "a grazing beast that has been standing still long enough for the ash to become terrain")
def driftback() -> CreatureArt:
    s = Sprite(R)

    # --- the animal underneath --------------------------------------------
    s.add(ellipse(R, 35.0, 35.0, 17.5, 9.5, rot=-0.05), elevation=0.44)
    s.add(ellipse(R, 24.0, 30.5, 9.5, 8.0), elevation=0.50)      # shoulder
    s.add(ellipse(R, 47.5, 36.5, 9.0, 8.5), elevation=0.40)      # haunch
    s.add(capsule(R, 23.0, 31.5, 13.5, 40.0, 5.4, 4.0), elevation=0.46)   # neck

    # Long heavy skull, carried low, snout almost on the ground.
    s.add(polygon(R, [(3.0, 42.6), (7.2, 38.0), (14.6, 36.6), (18.2, 40.2),
                      (16.2, 46.2), (7.6, 47.6), (2.4, 45.4)]), elevation=0.54)
    s.add(polygon(R, [(4.0, 45.2), (16.6, 44.6), (15.2, 49.6), (5.6, 49.0)]),
          elevation=0.44)                                        # jaw, grazing

    # Signature horn: one long blade of bone off the brow, arcing FORWARD over
    # the lowered skull and turning down to point at the ground in front of
    # the snout. It clears the skull by two pixels, so at fill there is sky
    # between horn and head and the hook reads as a horn and not as a jaw.
    s.add(polygon(R, [(13.0, 36.8), (16.4, 34.4), (11.6, 29.8), (5.4, 29.0),
                      (1.2, 32.4), (0.2, 38.4), (2.6, 38.8), (4.0, 34.2),
                      (8.2, 32.2), (12.2, 34.6)]), elevation=0.68)
    # THE COST / the asymmetry: the other horn is a broken stub, and the
    # fracture is authored into the outline rather than carved out of it — a
    # subtracted notch here punches a square hole in the drift behind it.
    s.add(polygon(R, [(15.4, 35.6), (17.6, 33.2), (18.4, 34.6), (20.4, 32.8),
                      (21.2, 35.4), (17.0, 37.4)]), elevation=0.60)

    # --- the drift ---------------------------------------------------------
    # Long shallow windward slope from the rump, peaking over the shoulders,
    # then a lee lip that OVERHANGS forward with a scour notch carved under
    # it. Wind came from behind, for a very long time. The zig at the top left
    # is the whole point: without the undercut this is a shoulder hump.
    s.add(polygon(R, [(54.0, 33.5), (50.0, 28.0), (42.0, 22.0), (33.0, 16.5),
                      (26.0, 12.0), (21.0, 10.8), (14.2, 12.2), (17.8, 15.8),
                      (12.6, 18.6), (18.2, 24.0), (23.0, 29.0), (40.0, 32.5),
                      (52.0, 35.0)]), elevation=0.62)
    # The line where the drift stops being weather and starts being animal,
    # and it is the only bright thing on the creature. A Memory accent at
    # 64px is very nearly white: the wind ripples this carried in the previous
    # pass came out as four white bars laid across the back, which read as
    # glass panels — the exact family tell these five exist to break.
    for gx in (30.0, 42.0):
        s.add(polygon(R, [(gx, 31.8), (gx + 2.8, 32.2), (gx + 2.8, 32.9), (gx, 32.5)]),
              elevation=0.58, emissive=True)

    # --- what it stands on -------------------------------------------------
    s.add(capsule(R, 24.0, 41.0, 22.6, 56.6, 4.4, 3.8), elevation=0.30)
    s.add(capsule(R, 30.0, 41.6, 30.6, 55.4, 3.2, 2.7), elevation=0.22)
    s.add(capsule(R, 46.0, 42.0, 47.6, 56.6, 4.8, 4.0), elevation=0.28)
    s.add(capsule(R, 52.0, 41.0, 53.6, 55.0, 3.4, 2.8), elevation=0.20)
    for fx, fy, fw in ((22.6, 56.6, 4.8), (30.6, 55.4, 3.4), (47.6, 56.6, 5.2),
                       (53.6, 55.0, 3.6)):
        s.add(polygon(R, [(fx - fw, fy), (fx + fw, fy - 0.5),
                          (fx + fw * 0.9, fy + 2.6), (fx - fw * 0.9, fy + 2.8)]),
              elevation=0.18)
    # THE SECOND COST: the drift has run down the near foreleg and set, so the
    # leg is sheathed to the knee in a straight-sided casing of ash.
    s.add(polygon(R, [(18.6, 40.6), (28.4, 40.0), (27.4, 49.6), (19.8, 50.0)]),
          elevation=0.26)

    # Tail: heavy, matted, hanging clear of the haunch. It is not doing
    # anything — the trailing element, and the back of the animal.
    s.add(capsule(R, 54.0, 33.0, 60.6, 48.0, 2.6, 1.1), elevation=0.24)
    s.add(ellipse(R, 61.0, 51.0, 2.4, 3.6, rot=0.18), elevation=0.22)

    return CreatureArt(
        s, pal.build(["Memory"], "ash", "occluded"), "occluded",
        [Eye(7.6, 41.2, 1.8)],
        stage=3,
        notes=("standing four-legged grazer, head down, one long swept horn and "
               "one broken stub; an ash drift with a wind-carved overhanging lip "
               "has settled along its back and set down the near foreleg. Eyes "
               "crusted over. Renderer features: dissolve-to-ash shader hook on "
               "the drift's lee lip so it sheds constantly and never gets "
               "smaller, plus emissive along the drift line."))


# ===========================================================================
# 3 · OVERSHOULDER — it is walking, and it is not looking where it is going
# ===========================================================================
#
# A heavy stooped walker, built front-first: long forelimbs planted, short
# folded hindquarters, deep chest, huge shoulders. A ground sloth's weight, a
# bear's bearing. The head sits high on a short thick neck and is turned all
# the way back over the shoulder, so the muzzle points the opposite way from
# every limb on the creature.
#
# That is the whole design and it is one pose, not a mechanism. The body says
# forward and the face says behind, and both are unhurried.

@draft("chronarch", "a heavy walker with its face turned back the way it came")
def overshoulder() -> CreatureArt:
    s = Sprite(R)

    # --- the mass ----------------------------------------------------------
    s.add(ellipse(R, 44.0, 42.0, 11.0, 9.2), elevation=0.38)             # hindquarters
    s.add(ellipse(R, 29.0, 36.0, 14.0, 11.0, rot=0.14), elevation=0.46)  # chest
    s.add(ellipse(R, 19.5, 28.0, 10.5, 8.6), elevation=0.54)             # shoulders

    # --- forelimbs, long and planted --------------------------------------
    s.add(capsule(R, 17.0, 33.0, 14.0, 54.5, 4.4, 3.6), elevation=0.34)
    s.add(polygon(R, [(8.8, 53.2), (19.6, 52.2), (20.6, 57.4), (9.2, 58.4)]),
          elevation=0.32)
    for cx in (10.4, 14.4, 18.4):                                        # claws
        s.add(polygon(R, [(cx - 1.4, 57.0), (cx + 1.4, 56.8), (cx + 0.2, 60.2)]),
              elevation=0.30)
    # THE COST: the far forelimb ends at the wrist and healed round. It hangs
    # down into the open space under the belly, stops well short of the
    # ground, and the gap beneath it is in the silhouette.
    s.add(capsule(R, 25.0, 36.0, 27.6, 49.0, 3.2, 2.9), elevation=0.24)
    s.add(ellipse(R, 27.8, 50.0, 3.1, 2.4), elevation=0.22)

    # --- hind legs, short and folded --------------------------------------
    s.add(ellipse(R, 46.0, 44.0, 8.0, 7.4), elevation=0.42)      # haunch, contoured
    s.add(capsule(R, 45.0, 46.0, 47.0, 54.2, 4.2, 3.4), elevation=0.30)
    s.add(polygon(R, [(41.0, 53.4), (52.4, 52.8), (53.2, 57.6), (41.2, 58.2)]),
          elevation=0.28)
    s.add(capsule(R, 52.5, 44.0, 55.4, 52.0, 3.0, 2.5), elevation=0.20)
    s.add(polygon(R, [(51.6, 51.2), (59.0, 50.6), (59.6, 54.6), (51.8, 55.2)]),
          elevation=0.18)
    s.add(capsule(R, 52.0, 39.0, 60.6, 41.6, 2.8, 1.4), elevation=0.26)   # short tail

    # --- neck and the turned head -----------------------------------------
    s.add(capsule(R, 19.5, 28.0, 21.5, 18.5, 5.0, 4.2), elevation=0.58)
    # The skull points RIGHT while every limb points left. Blunt muzzle, deep
    # cheek, and a jaw at its own elevation so the mouth line draws itself.
    s.add(polygon(R, [(19.2, 13.2), (24.6, 9.6), (31.8, 10.4), (39.2, 15.4),
                      (34.4, 19.2), (24.6, 20.2), (19.0, 17.4)]), elevation=0.66)
    s.add(polygon(R, [(23.6, 17.4), (37.6, 16.6), (37.8, 20.0), (25.0, 21.4)]),
          elevation=0.56)

    # Signature crest: ONE heavy horn off the brow, thick at the root and
    # recurved so the tip turns back down. Two slim ones read as ears at this
    # scale — that is what the first pass did, and it made a rabbit.
    s.add(polygon(R, [(27.0, 10.0), (26.2, 4.6), (21.0, 1.0), (13.0, 0.4),
                      (7.6, 3.2), (6.4, 7.2), (9.2, 7.6), (11.4, 4.6),
                      (16.4, 4.4), (20.6, 6.8), (22.8, 11.2), (23.6, 14.2)]),
          elevation=0.70)
    # Its broken twin, a stump on the far side of the skull.
    s.add(polygon(R, [(29.6, 9.4), (28.0, 5.4), (24.0, 3.6), (22.4, 5.4),
                      (25.6, 7.4), (27.0, 11.0)]), elevation=0.50)
    s.add(polygon(R, [(23.0, 3.8), (26.0, 5.0), (25.2, 6.6), (22.4, 5.4)]),
          subtract=True)
    s.add(polygon(R, [(7.2, 4.4), (10.4, 5.0), (10.0, 6.6), (6.8, 6.2)]),
          elevation=0.74, accent=True)                           # polished tip

    # Trailing element: a fringe of charred strands off the jaw and throat,
    # hanging down into the open air behind the turned head so it reads
    # against the background instead of disappearing into the chest.
    for tx, ty, bx, by, r0 in ((25.0, 21.6, 25.8, 36.4, 1.6),
                               (28.8, 21.0, 30.8, 33.4, 1.4),
                               (32.2, 20.2, 35.4, 29.8, 1.2),
                               (35.2, 19.2, 39.2, 26.0, 1.0)):
        s.add(capsule(R, tx, ty, bx, by, r0, 0.35), elevation=0.40)

    # The one lit thing, and it is low on the chest, well away from the face.
    # Anything lit near that jaw reads as bared teeth, which is the opposite
    # of what this creature is doing.
    s.add(polygon(R, [(21.8, 30.2), (23.8, 30.8), (23.7, 31.6), (21.7, 31.0)]),
          elevation=0.62, emissive=True)

    return CreatureArt(
        s, pal.build(["Memory"], "bone", "void"), "void",
        # Both sockets read, because the head is turned toward the viewer as
        # well as backward. It is the only face in the five that looks out.
        [Eye(30.4, 13.4, 1.8), Eye(34.8, 14.8, 1.3)],
        stage=3,
        notes=("stooped forelimb-heavy walker, head turned back over the "
               "shoulder so the muzzle opposes every limb; one swept horn, a "
               "charred throat fringe, far forelimb healed off at the wrist. "
               "Renderer features: mesh deform on the neck so the head is the "
               "only part that moves at idle, plus rim lighting to keep the "
               "turned skull off the shoulder mass behind it."))


# ===========================================================================
# 4 · RESTWING — a moth that stopped opening
# ===========================================================================
#
# An enormous moth at rest, in profile: heavy furred thorax, six legs on the
# ground, abdomen tapering back, and both wings closed down over the back in
# the roof a moth actually holds them in. Antennae swept up and forward in
# feathered bone, which is what carries it at a glance.
#
# The far wing sits a few pixels out of register with the near one, so the
# creature has two leading edges. That is the Memory material read (design/00
# s6, "doubled edges") drawn as anatomy instead of as a lens.

@draft("chronarch", "an enormous moth at rest, with one wing it has not opened in a long time")
def restwing() -> CreatureArt:
    s = Sprite(R)

    # --- body --------------------------------------------------------------
    s.add(ellipse(R, 20.5, 31.5, 8.0, 8.6), elevation=0.52)              # thorax
    s.add(capsule(R, 26.0, 34.0, 42.0, 41.0, 6.5, 3.0), elevation=0.40)  # abdomen
    for sx in (31.0, 35.5, 39.0):                                        # segments
        s.add(polygon(R, [(sx, 30.0), (sx + 1.2, 30.2), (sx + 2.4, 44.0), (sx + 1.0, 43.8)]),
              elevation=0.38)

    # --- head, clearly its own mass, forward of and below the thorax ------
    s.add(ellipse(R, 11.5, 34.5, 5.4, 5.0), elevation=0.60)
    s.add(capsule(R, 10.0, 38.4, 7.2, 41.6, 1.5, 0.8), elevation=0.56)   # palps

    # --- the closed wings --------------------------------------------------
    # A moth at rest holds its wings as a ROOF: one long straight leading edge
    # sloping down toward the tail, a pointed apex behind the body, and a
    # scalloped trailing margin. The first pass drew two overlapping ovals and
    # got a beetle — the straight leading edge is what makes it a moth.
    #
    # Far wing first, offset up and back: two leading edges, a beat apart.
    s.add(polygon(R, [(13.6, 22.2), (23.0, 22.6), (35.0, 25.2), (46.0, 30.0),
                      (53.0, 39.0), (46.6, 40.0), (37.0, 36.4), (26.0, 32.0),
                      (16.4, 27.6)]), elevation=0.38)
    s.add(polygon(R, [(15.0, 24.6), (24.0, 25.0), (36.0, 28.0), (48.0, 33.0),
                      (57.0, 43.4), (48.8, 46.4), (38.0, 44.0), (28.0, 40.4),
                      (18.6, 34.0)]), elevation=0.48)
    # Veins, as elevation steps rather than paint — they contour themselves.
    for vx, vy in ((37.0, 29.6), (45.0, 34.0), (50.0, 41.0)):
        s.add(capsule(R, 19.0, 28.0, vx, vy, 1.2, 0.5), elevation=0.50)
    # Scalloped trailing margin: real notches, carved, and placed on the
    # lower-RIGHT edge where the wing is against the background. Notched over
    # the legs they cost a moth and bought nothing.
    for nx, ny in ((41.4, 45.6), (47.0, 45.4), (52.0, 43.4)):
        s.add(polygon(R, [(nx, ny + 2.4), (nx + 2.6, ny - 2.4), (nx + 4.4, ny + 2.6)]),
              subtract=True)
    s.add(polygon(R, [(27.0, 25.8), (32.0, 26.9), (31.9, 27.8), (26.9, 26.7)]),
          elevation=0.52, accent=True)                            # the doubled edge, lit

    # THE COST: the far wing is crusted to the thorax along its whole base.
    # It has not opened in long enough for ash to bridge the joint and set.
    s.add(polygon(R, [(13.0, 20.0), (21.0, 19.0), (23.0, 24.2), (15.4, 26.0)]),
          elevation=0.44)
    for cy in (21.2, 23.0):
        s.add(polygon(R, [(15.6, cy), (19.2, cy - 0.5), (19.3, cy + 0.2), (15.7, cy + 0.7)]),
              elevation=0.46)

    # --- antennae: the crest ----------------------------------------------
    # Feathered bone, swept up and forward, big enough to carry the creature
    # at a glance. Unequal, and the near one is snapped — the asymmetry.
    s.add(capsule(R, 13.6, 28.6, 4.6, 10.6, 2.0, 0.9), elevation=0.66)
    for t in (0.18, 0.36, 0.54, 0.72, 0.88):
        ax = 13.6 + (4.6 - 13.6) * t
        ay = 28.6 + (10.6 - 28.6) * t
        s.add(capsule(R, ax, ay, ax - 4.2, ay - 1.6, 0.9, 0.35), elevation=0.64)
        s.add(capsule(R, ax, ay, ax + 3.4, ay - 2.8, 0.8, 0.35), elevation=0.62)
    s.add(capsule(R, 16.4, 27.6, 11.6, 15.0, 1.8, 1.2), elevation=0.58)
    for t in (0.28, 0.56):
        ax = 16.4 + (11.6 - 16.4) * t
        ay = 27.6 + (15.0 - 27.6) * t
        s.add(capsule(R, ax, ay, ax - 3.4, ay - 1.4, 0.8, 0.35), elevation=0.56)
    s.add(ellipse(R, 11.6, 14.6, 1.7, 1.3), elevation=0.60)       # the snapped end

    # --- six legs, four of them legible at this scale ---------------------
    for x0, y0, x1, y1, r0 in ((15.5, 37.5, 12.4, 50.0, 2.2),
                               (20.0, 39.5, 19.0, 51.6, 2.0),
                               (25.5, 40.5, 26.6, 50.6, 1.8),
                               (30.5, 41.0, 32.6, 49.4, 1.6)):
        s.add(capsule(R, x0, y0, x1, y1, r0, 1.1), elevation=0.34 - (x0 - 15.5) * 0.004)
        s.add(polygon(R, [(x1 - 2.4, y1), (x1 + 2.2, y1 - 0.4), (x1 + 1.8, y1 + 1.8),
                          (x1 - 2.2, y1 + 2.0)]), elevation=0.18)

    # --- trailing: two ribbed hindwing tails, off the wing APEX ------------
    # Thin, long, and hung to the RIGHT of the wing tip rather than under the
    # body: drawn thick and vertical they came out as two more legs, which is
    # what the previous pass did and it turned the moth into a beetle.
    s.add(capsule(R, 55.0, 43.0, 61.0, 53.0, 1.3, 0.5), elevation=0.24)
    s.add(polygon(R, [(59.6, 50.0), (63.2, 51.4), (61.8, 58.4), (59.0, 56.0)]),
          elevation=0.22)
    s.add(capsule(R, 52.0, 44.6, 55.0, 51.0, 1.1, 0.45), elevation=0.20)
    s.add(polygon(R, [(53.6, 49.4), (56.4, 50.4), (55.4, 55.2), (52.8, 53.4)]),
          elevation=0.18)

    # Thorax light: one hairline at the wing root, where a moth is warmest.
    s.add(polygon(R, [(17.6, 28.8), (21.4, 29.4), (21.4, 30.3), (17.6, 29.7)]),
          elevation=0.58, emissive=True)

    return CreatureArt(
        s, pal.build(["Memory"], "membrane", "compound"), "compound",
        # Two dark domes, filling most of the head. Nothing glossy on it.
        [Eye(9.6, 33.2, 2.2), Eye(14.0, 34.4, 1.6)],
        stage=3,
        notes=("moth at rest in profile: closed roof wings with the far wing a "
               "few pixels out of register, feathered bone antennae swept "
               "forward, one snapped; the far wing is crusted to the thorax and "
               "has not opened in years. Renderer features: chromatic offset on "
               "the far wing only, so the two leading edges never agree, plus "
               "heat shimmer over the thorax."))


# ===========================================================================
# 5 · VIGIL — a snake standing up, and stopping
# ===========================================================================
#
# The same animal as `unshed` in family and nothing else in shape: an enormous
# serpent that lifted the front of itself off the ground into a slow S and has
# stayed there. The coil base is a real pile of body; the column tapers; the
# head is bowed at the top with the snout angled down, not reared at you.
#
# A serpent doing both jobs, which is the third thing the brief allows instead
# of legs. Its crest is a fan of bare bone rays behind the skull — separate
# rays, no webbing, so the silhouette has actual notches in it and there is no
# chance of it reading as a hood.

@draft("chronarch", "a serpent that stood up a long time ago and has not come down")
def vigil() -> CreatureArt:
    s = Sprite(R)

    # --- the pile it rose out of ------------------------------------------
    # Two loops with real background between them, turning at the left, and
    # the tail laid out flat to the right. One fused mound of coil reads as a
    # rock with a snake on it; the gap is what makes it a snake all the way
    # down.
    s.add(capsule(R, 14.0, 55.0, 46.0, 55.6, 4.0, 4.0), elevation=0.44)
    s.add(capsule(R, 11.0, 50.0, 14.0, 55.0, 4.0, 4.0), elevation=0.42)
    s.add(capsule(R, 16.0, 44.2, 11.0, 50.0, 4.0, 4.0), elevation=0.40)
    s.add(capsule(R, 16.0, 44.2, 41.0, 44.8, 4.0, 4.4), elevation=0.38)
    s.add(capsule(R, 46.0, 55.6, 60.0, 57.4, 4.0, 1.6), elevation=0.46)

    # --- the column --------------------------------------------------------
    s.add(capsule(R, 40.0, 44.6, 34.0, 36.0, 4.6, 4.0), elevation=0.50)
    s.add(capsule(R, 34.0, 36.0, 30.0, 26.0, 4.0, 3.6), elevation=0.52)
    s.add(capsule(R, 30.0, 26.0, 33.0, 17.0, 3.6, 3.3), elevation=0.54)
    s.add(capsule(R, 33.0, 17.0, 30.5, 11.5, 3.3, 3.1), elevation=0.56)

    # THE COST: the lowest length of the column has set solid — a straight
    # casing of fused crust over a body that should be curving. Below this
    # line it does not bend any more, so it cannot lie back down.
    s.add(polygon(R, [(36.2, 46.2), (44.0, 44.4), (38.4, 34.8), (31.6, 36.6)]),
          elevation=0.46)
    for cy in (39.0, 43.2):
        s.add(polygon(R, [(33.6, cy), (38.6, cy - 1.8), (39.0, cy - 1.0), (34.0, cy + 0.8)]),
              elevation=0.60, emissive=True)                      # the crack in it

    # --- the bowed head ----------------------------------------------------
    s.add(polygon(R, [(31.5, 6.6), (35.2, 9.6), (33.6, 15.4), (27.2, 19.4),
                      (21.2, 20.4), (18.6, 16.4), (23.0, 10.0), (27.0, 7.0)]),
          elevation=0.66)
    s.add(polygon(R, [(20.2, 16.8), (30.2, 15.4), (30.6, 19.4), (22.6, 21.6)]),
          elevation=0.56)                                         # jaw, mouth line

    # --- the fan: four bare rays, separately rooted, one snapped ----------
    # No webbing between them. A webbed fan behind a raised serpent's skull is
    # a hood, and a hood is somebody else's creature.
    # They are BLADES, not spines: 3px at the root tapering to a point. Drawn
    # thin they read as antennae, and a raised serpent with antennae is an
    # insect with the wrong number of everything.
    fan = ((31.6, 8.4, 44.4, 2.4, 3.2), (33.6, 11.0, 47.4, 9.2, 3.0),
           (34.2, 14.4, 45.0, 19.0, 2.8), (33.8, 17.6, 40.0, 22.6, 2.4))
    for i, (rx, ry, tx, ty, r0) in enumerate(fan):
        s.add(capsule(R, rx, ry, tx, ty, r0, 1.1), elevation=0.44 - i * 0.02)
    s.add(ellipse(R, 40.2, 22.8, 2.4, 2.0), elevation=0.38)       # the snapped stump
    s.add(polygon(R, [(41.0, 3.8), (44.2, 2.4), (44.8, 3.8), (41.6, 5.2)]),
          elevation=0.46, accent=True)

    # --- trailing: a tattered fringe down the back of the column ----------
    # Kept below the lowest fan blade so the two do not tangle into one
    # thicket at the shoulder.
    for pts in (((34.2, 28.0), (40.0, 31.2), (37.0, 37.6), (32.6, 33.6)),
                ((35.6, 36.0), (41.8, 39.6), (38.6, 45.4), (34.2, 41.2)),
                ((38.6, 43.6), (44.0, 46.6), (41.0, 51.0), (37.2, 47.4))):
        s.add(polygon(R, list(pts)), elevation=0.34)

    return CreatureArt(
        s, pal.build(["Memory"], "soot", "slit"), "slit",
        [Eye(22.6, 13.6, 1.6)],
        stage=3,
        notes=("serpent risen from its own coils into a tapering S, head bowed "
               "at the top with the snout angled at the ground; a fan of five "
               "bare bone rays behind the skull, one snapped, and a tattered "
               "fringe down the back. The lowest length of the column has set "
               "solid and cannot uncoil. Renderer features: palette cycling "
               "down the column index so the set section reads colder than the "
               "living one, plus emissive in its crack."))
