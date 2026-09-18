"""The 18 standalones, per design/03.

With no evolution arc to express identity through, each must be MORE distinctive
at a single stage than a line member is — every one carries a feature no other
creature in the roster has.

Elari, Monolith and Verdania are elites at 64x64. Corium is 128x128 and breaks
every rule in design/00 deliberately: it is the only creature in Act 1 that is
not a survivor of the catastrophe, because it IS the catastrophe.
"""
from __future__ import annotations

import math

from .. import palette as pal
from .. import plans
from ..canvas import Sprite, arc_band, capsule, column, ellipse, polygon
from ..creature import CreatureArt, Eye, creature


# =========================== ELITES ======================================

@creature("elari")
def elari() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # The single most important design in the game: on screen for the whole run
    # and carrying Act 2's reveal. Must read WARM without being a mascot.
    #
    # Deliberately the SOFTEST silhouette in the roster — everything else in
    # Ashvale is hard, wrecked or accreted, and Elari is the one thing that is
    # not. Four wings of UNEQUAL length held in a lazy X.
    plans.wisp(s, R, cx=32, cy=28, core_w=7.0, core_h=8.4,
               wings=[(-11, -7, 11.0, 5.0, -0.55),
                      (11, -6, 9.5, 4.4, 0.50),
                      (-9, 6, 8.0, 3.6, 0.42),
                      (10, 7, 6.8, 3.2, -0.38)],
               trail=9.0, elev=0.5)
    # Thorax bloom, pulsing at resting heart rate.
    s.add(ellipse(R, 32, 26, 2.6, 3.2), elevation=0.85, emissive=True)
    # Chromatic offset at the wing edges: held breath on cold glass.
    for dx, dy, w, h, rot in ((-11, -7, 11.0, 5.0, -0.55), (11, -6, 9.5, 4.4, 0.50)):
        s.add(ellipse(R, 32 + dx * 1.08, 28 + dy * 1.08, w * 0.55, h * 0.55, rot=rot),
              elevation=0.42, accent=True)
    return CreatureArt(
        s, pal.build(["Memory", "Gale"], "membrane", "instrument"), "instrument",
        # Unusually gentle: ringed rather than glassy, with a slow blink. The
        # gentleness is the exception design/00 s4 permits when a creature's
        # character earns it.
        [Eye(28.4, 24.0, 1.8), Eye(35.6, 24.0, 1.8)],
        stage=1,
        notes=("four unequal wings, softest silhouette in the roster. "
               "THE SECRET (design/03): Elari casts a SIX-winged shadow, a "
               "half-beat out of sync. Present from frame one, never remarked "
               "on in Act 1, and the whole Act 2 reveal. Implemented as a "
               "separate shadow sprite in-engine, not in this albedo."))


@creature("monolith")
def monolith() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # Elder Tovak's ace. A single UNBROKEN STANDING SLAB, perfectly vertical,
    # with NO LIMBS VISIBLE AT ALL. Black fill reads as a door.
    s.add(polygon(R, [(20, 60), (19, 8), (24, 4), (41, 4), (45, 9), (44, 60)]),
          elevation=0.55)
    # Dressed stone: TOOL MARKS still legible. Someone shaped this, long ago.
    for my in range(10, 56, 5):
        s.add(polygon(R, [(22, my), (42, my - 0.6), (42, my + 0.5), (22, my + 1.1)]),
              elevation=0.6)
    for mx in (26, 33, 39):
        s.add(capsule(R, mx, 8, mx + 0.6, 56, 0.7, 0.5), elevation=0.58)
    # A CARVED LINE where a face would be — and it is a carving, not an eye.
    s.add(polygon(R, [(24, 22), (40, 21.4), (40, 24.2), (24, 24.8)]), elevation=0.7)
    s.add(polygon(R, [(26, 22.4), (38, 21.9), (38, 23.4), (26, 23.9)]), elevation=0.3)
    return CreatureArt(s, pal.build(["Stone"], "shale", "none"), "none", [],
                       stage=1,
                       notes=("unbroken vertical slab, no limbs, tool-marked. "
                              "It does not move to attack — every animation is "
                              "the world moving around it, which in a game of "
                              "animated creatures is the most unnerving thing "
                              "on screen."))


@creature("verdania")
def verdania() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # Elder Sable's ace. Where Monolith endures, Verdania REPAIRS — the pair
    # are a thesis about the two ways the Circles survived.
    #
    # Broad, low and MANY-ARMED: root-runners leave the frame in several
    # directions and come back. The only creature that appears anchored to
    # off-screen space.
    s.add(ellipse(R, 32, 40, 17.0, 11.0), elevation=0.5)
    runners = (((32, 40), (2, 30)), ((32, 40), (62, 34)), ((32, 40), (8, 58)),
               ((32, 40), (56, 60)), ((32, 40), (20, 4)), ((32, 40), (46, 6)))
    for a, b in runners:
        s.add(capsule(R, *a, *b, 3.6, 1.2), elevation=0.38)
    # Pale new growth at every tip.
    for _a, (bx, by) in runners:
        s.add(ellipse(R, bx, by, 2.6, 2.2), elevation=0.62, accent=True)
    # CUPPED LEAVES holding clean standing water — and each pool holds the
    # reflection of an eye that is not on the creature anywhere.
    for px, py in ((24, 33), (40, 35), (32, 46)):
        s.add(ellipse(R, px, py, 5.4, 2.6), elevation=0.7, accent=True)
        s.add(ellipse(R, px, py, 1.6, 1.0), elevation=0.78, emissive=True)
    return CreatureArt(s, pal.build(["Verdant", "Tide"], "root", "none"), "none", [],
                       stage=1,
                       notes=("many root-runners leaving frame, cupped water pools "
                              "holding reflected eyes. Heals the battlefield: "
                              "ground it occupies stays green afterward."))


# =========================== 32px STANDALONES ============================

@creature("cinderhound")
def cinderhound() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Lean, LONG-LEGGED, head carried low and LEVEL with the spine — a
    # tracking posture, never a heroic one.
    s.add(ellipse(R, 17, 17, 8.0, 3.6), elevation=0.5)
    s.add(ellipse(R, 8.0, 17.4, 3.4, 2.6), elevation=0.55)
    s.add(polygon(R, [(3, 16.4), (8, 15.6), (8.4, 19.4), (3.4, 19.8)]), elevation=0.5)
    for lx, ly in ((11, 20), (15, 20.6), (21, 20.6), (24, 20)):
        s.add(capsule(R, lx, ly, lx + 0.8, 28, 1.4, 1.0), elevation=0.28)
    s.add(capsule(R, 25, 17, 30, 13, 1.4, 0.5), elevation=0.3)
    # The coat parts along the ribs to show banked coal — a wound that does not
    # close.
    for cx in (14, 18, 22):
        s.add(polygon(R, [(cx, 17.4), (cx + 2.6, 17.0), (cx + 2.4, 18.6), (cx - 0.2, 19.0)]),
              elevation=0.66, emissive=True)
    return CreatureArt(s, pal.build(["Ember"], "coal", "ember"), "ember",
                       [Eye(6.2, 16.8, 0.9)], stage=1,
                       notes="lean tracker, head level with spine, warm pawprint trail")


@creature("puddlepup")
def puddlepup() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Round-bodied, SHORT-LEGGED and visibly HEAVY for its size — the weight
    # of carried water, drawn in the sag of the belly and the splay of the feet.
    s.add(ellipse(R, 16, 19, 8.2, 6.4), elevation=0.5)
    s.add(ellipse(R, 16, 22.4, 7.4, 4.0), elevation=0.45)      # the sag
    s.add(ellipse(R, 8.6, 16.6, 4.0, 3.4), elevation=0.56)
    for dx in (-5.4, -1.8, 2.0, 5.6):
        s.add(polygon(R, [(16 + dx - 2.2, 25), (16 + dx + 2.2, 25),
                          (16 + dx + 2.8, 28), (16 + dx - 2.8, 28)]), elevation=0.28)
    # ALWAYS DRIPPING — the drips are part of the sprite.
    for dx, dy in ((10, 28.5), (16, 29.5), (22, 28.5)):
        s.add(ellipse(R, dx, dy, 0.9, 1.4), elevation=0.2, accent=True)
    # Sodden fringe over the face: no visible eyes.
    s.add(polygon(R, [(4.6, 14.6), (12.6, 14.0), (12.8, 17.0), (4.8, 17.6)]), elevation=0.66)
    return CreatureArt(s, pal.build(["Tide"], "water", "none"), "none", [],
                       stage=1, notes="heavy with carried water, dripping, face under a fringe")


@creature("gravelkin")
def gravelkin() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # INDISTINGUISHABLE FROM A RUBBLE HEAP when idle — the resting pose is
    # genuinely just a pile, with no animal read at all. Camouflage as a whole
    # personality. Limbs only resolve when it moves.
    for cx, cy, cr in ((10, 25, 3.4), (16, 23, 4.2), (22, 25, 3.0),
                       (13, 20, 3.0), (19, 19, 2.6), (16, 16, 2.2),
                       (24, 22, 2.0), (8, 22, 2.2)):
        s.add(ellipse(R, cx, cy, cr, cr * 0.8, rot=cx * 0.2), elevation=0.4 + cr * 0.03)
    return CreatureArt(s, pal.build(["Stone"], "shale", "none"), "none", [],
                       stage=1, notes="reads as a rubble pile; no animal cue in the outline")


@creature("boltvole")
def boltvole() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # SWOLLEN: the body is distended by stored charge and the limbs look far
    # too small for it.
    s.add(ellipse(R, 16, 18, 9.0, 8.0), elevation=0.5)
    s.add(ellipse(R, 8.6, 15.6, 3.2, 2.8), elevation=0.56)
    for dx in (-4.4, 4.0):
        s.add(capsule(R, 16 + dx, 25.4, 16 + dx, 27.6, 1.0, 0.8), elevation=0.25)
    # EVERY HAIR ON END, drawn individually.
    for ang in range(180, 361, 14):
        rad = math.radians(ang)
        s.add(capsule(R, 16 + math.cos(rad) * 8.4, 18 + math.sin(rad) * 7.4,
                      16 + math.cos(rad) * 11.6, 18 + math.sin(rad) * 10.4,
                      0.6, 0.3), elevation=0.3)
    # Cable insulation fragments caught in the fur.
    for fx, fy in ((12, 11), (21, 12)):
        s.add(ellipse(R, fx, fy, 1.4, 0.8), elevation=0.7, accent=True)
    return CreatureArt(s, pal.build(["Spark"], "copper", "ember"), "ember",
                       [Eye(6.8, 15.2, 0.8)], stage=1,
                       notes="distended by charge, every hair on end, tiny limbs")


@creature("dustcrow")
def dustcrow() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # HUNCHED, broad-shouldered, wings held SLIGHTLY OPEN at rest and never
    # folded — a bird that has stopped bothering to put them away.
    s.add(ellipse(R, 16, 18, 5.6, 6.4), elevation=0.5)
    s.add(polygon(R, [(13, 13), (4, 20), (9, 25), (14, 20)]), elevation=0.42)
    s.add(polygon(R, [(19, 13), (28, 21), (23, 25), (18, 20)]), elevation=0.40)
    s.add(ellipse(R, 16, 11, 3.4, 2.8), elevation=0.6)
    s.add(polygon(R, [(11, 10.6), (16, 10.0), (16, 12.4), (11.4, 12.6)]), elevation=0.62)
    # Primaries WORN TO BARE SHAFTS at the tips.
    for sx, sy in ((5, 22), (26, 23)):
        s.add(capsule(R, sx, sy, sx + (-3 if sx < 16 else 3), sy + 3, 0.7, 0.3), elevation=0.25)
    # The only creature drawn with a visible BROW RIDGE — it reads unimpressed.
    s.add(polygon(R, [(12, 9.2), (20, 8.8), (20, 10.0), (12, 10.4)]), elevation=0.75)
    return CreatureArt(s, pal.build(["Ash", "Gale"], "ash", "slit"), "slit",
                       [Eye(13.6, 11.0, 0.9)], stage=1,
                       notes="hunched, wings never folded, visible brow ridge")


@creature("sootmoth")
def sootmoth() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # THE MOST VISUALLY BORING CREATURE IN THE ROSTER in daylight, and that is
    # the setup: flat light-absorbing soot, no specular anywhere. In darkness
    # the wings show an intricate pattern (emissive mask, gated on scene
    # luminance in-engine). Players who never fight at night never see it.
    s.add(polygon(R, [(15, 12), (3, 15), (2, 24), (15, 22)]), elevation=0.45)
    s.add(polygon(R, [(17, 12), (29, 15), (30, 24), (17, 22)]), elevation=0.43)
    s.add(capsule(R, 16, 12, 16, 24, 1.8, 1.2), elevation=0.55)
    # The hidden pattern, written only into the emissive channel.
    for wx in (8, 24):
        s.add(arc_band(R, wx, 18, 4.4, 1.2, 0, 359.9), elevation=0.6, emissive=True)
        s.add(ellipse(R, wx, 18, 1.2, 1.0), elevation=0.62, emissive=True)
    return CreatureArt(s, pal.build(["Ash", "Gale"], "soot", "none"), "none", [],
                       stage=1, notes="deliberately plain by day; emissive pattern only in darkness")


@creature("glimmermoth")
def glimmermoth() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Delicate and NARROW-winged, with long trailing hindwing STREAMERS that
    # move a beat behind the body.
    s.add(polygon(R, [(15, 10), (6, 13), (8, 19), (15, 17)]), elevation=0.45)
    s.add(polygon(R, [(17, 10), (26, 13), (24, 19), (17, 17)]), elevation=0.43)
    s.add(capsule(R, 16, 10, 16, 20, 1.5, 1.0), elevation=0.55)
    for sx in (11, 21):
        s.add(capsule(R, sx, 18, sx + (2 if sx > 16 else -2), 29, 1.0, 0.4), elevation=0.3)
    # Faint internal shimmer, like oil on water.
    for wx in (10, 22):
        s.add(ellipse(R, wx, 15, 2.2, 1.6), elevation=0.6, accent=True)
    return CreatureArt(s, pal.build(["Gale"], "membrane", "compound"), "compound",
                       [Eye(14.4, 9.4, 1.0), Eye(17.6, 9.4, 1.0)],
                       stage=1, notes="narrow wings, long trailing streamers; drawn to Elari")


@creature("ferrospine")
def ferrospine() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A serpent whose SPINE IS SCAVENGED REBAR — the body follows the bar's
    # bends, INCLUDING one sharp kink where the bar was bent by something else,
    # long ago.
    plans.serpentine(s, R, points=[(5, 24), (11, 20), (18, 21), (21, 13), (27, 9)],
                     thick_start=3.0, thick_end=1.4, head_r=3.4, elev=0.48)
    s.add(capsule(R, 6, 23, 12, 20, 0.8, 0.7), elevation=0.7, accent=True)
    s.add(capsule(R, 12, 20, 19, 21, 0.8, 0.7), elevation=0.7, accent=True)
    s.add(capsule(R, 19, 21, 21.5, 13, 0.8, 0.6), elevation=0.72, accent=True)  # the kink
    s.add(capsule(R, 21.5, 13, 27, 9, 0.7, 0.5), elevation=0.7, accent=True)
    # Concrete crumbs still bonded along the back — this is the rattle.
    for cx, cy in ((13, 19), (17, 20), (21, 16)):
        s.add(ellipse(R, cx, cy, 1.2, 1.0), elevation=0.66)
    return CreatureArt(s, pal.build(["Stone", "Ash"], "rebar", "slit"), "slit",
                       [Eye(3.8, 23.4, 0.9)], stage=1,
                       notes="body follows a scavenged rebar spine, one old sharp kink")


@creature("rootwarden")
def rootwarden() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A heavy quadruped with a FILTER-MASS where a chest should be — a dense
    # tangle of root through which it visibly breathes.
    s.add(ellipse(R, 18, 18, 8.0, 5.4), elevation=0.5)
    for lx in (13, 17, 22, 25):
        s.add(capsule(R, lx, 22, lx + 0.6, 28, 2.0, 1.6), elevation=0.28)
    s.add(ellipse(R, 8.4, 19, 4.6, 4.2), elevation=0.44)      # the filter mass
    for ang in range(120, 250, 20):
        rad = math.radians(ang)
        s.add(capsule(R, 8.4, 19, 8.4 + math.cos(rad) * 6.4, 19 + math.sin(rad) * 5.4,
                      1.0, 0.5), elevation=0.4)
    # Intake side stained dark, exhaust side pale — and a visible clean plume.
    s.add(ellipse(R, 6.0, 21, 2.2, 1.6), elevation=0.56)
    for px in (24, 27, 30):
        s.add(ellipse(R, px, 14.4, 1.8, 1.0), elevation=0.3, accent=True)
    return CreatureArt(s, pal.build(["Verdant"], "root", "occluded"), "occluded",
                       [Eye(7.0, 16.6, 1.1)], stage=1,
                       notes="root filter-mass for a chest, pale clean exhaust plume")


@creature("shadearch")
def shadearch() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # TALL, NARROW and stooped, with an ARCHED BACK carrying a faint crackling
    # discharge along its curve.
    s.add(arc_band(R, 16, 20, 9.0, 4.0, 200, 340), elevation=0.5)
    s.add(ellipse(R, 7.6, 20.6, 3.4, 2.8), elevation=0.55)
    for lx in (11, 15, 20, 24):
        s.add(capsule(R, lx, 23, lx + 0.4, 29, 1.3, 1.0), elevation=0.28)
    # ITS DISCHARGE LIGHTS NOTHING — bright arcs that cast no scene light,
    # which is wrong in a way players notice before they can say why.
    for ang in range(210, 335, 20):
        rad = math.radians(ang)
        s.add(ellipse(R, 16 + math.cos(rad) * 9.4, 20 + math.sin(rad) * 9.4, 1.0, 0.8),
              elevation=0.8, emissive=True)
    return CreatureArt(s, pal.build(["Umbra", "Spark"], "soot", "void"), "void",
                       [Eye(5.8, 20.0, 1.0)], stage=1,
                       notes="arched back with discharge that illuminates nothing")


@creature("shaleguard")
def shaleguard() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A RETAINING WALL WITH LEGS: broad and flat-fronted, deliberately echoing
    # Ashguard's bulwark read but in delaminating flat shale rather than
    # heat-checked plate.
    s.add(polygon(R, [(3, 26), (4, 12), (27, 11), (29, 26)]), elevation=0.5)
    for py in (13, 16, 19, 22):
        s.add(polygon(R, [(4, py), (28, py - 0.5), (28, py + 1.0), (4, py + 1.5)]),
              elevation=0.56)
        s.add(polygon(R, [(26, py - 0.5), (30, py - 1.2), (30, py + 0.4), (26, py + 1.0)]),
              elevation=0.6)   # delaminating edges
    for lx in (8, 15, 23):
        s.add(capsule(R, lx, 26, lx, 29.5, 2.0, 1.7), elevation=0.28)
    return CreatureArt(s, pal.build(["Stone"], "shale", "none"), "none", [],
                       stage=1, notes="flat-fronted stacked shale wall, delaminating edges")


@creature("reveriewarden")
def reveriewarden() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A SEATED form with BOTH ARMS RAISED AND CROSSED over where a face would
    # be — a permanent posture of not-looking. It never lowers them, including
    # in its faint and defeat animations, so the player never learns whether it
    # has eyes at all.
    s.add(ellipse(R, 16, 22, 7.4, 6.0), elevation=0.5)
    s.add(ellipse(R, 16, 14, 4.0, 3.6), elevation=0.45)
    s.add(capsule(R, 10, 20, 21, 11, 2.2, 1.6), elevation=0.7)
    s.add(capsule(R, 22, 20, 11, 11, 2.2, 1.6), elevation=0.72)
    s.add(ellipse(R, 17.4, 23, 7.0, 5.6), elevation=0.42, accent=True)   # offset ghost
    return CreatureArt(s, pal.build(["Memory"], "glass", "none"), "none", [],
                       stage=1, notes="seated, arms permanently crossed over the face")


@creature("surfmane")
def surfmane() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A long-maned quadruped where the MANE IS STANDING WATER, held in a
    # permanent breaking-wave curve that never falls.
    s.add(ellipse(R, 18, 20, 7.4, 4.2), elevation=0.5)
    s.add(ellipse(R, 10, 19, 3.4, 2.8), elevation=0.55)
    for lx in (13, 17, 21, 24):
        s.add(capsule(R, lx, 23, lx + 0.6, 28, 1.6, 1.2), elevation=0.28)
    # The breaking wave: a curl that holds its shape in a way water should not.
    s.add(arc_band(R, 14, 13, 8.0, 3.4, 150, 330), elevation=0.6, accent=True)
    s.add(polygon(R, [(21, 8), (26, 10), (23, 14), (19, 12)]), elevation=0.66, accent=True)
    s.add(ellipse(R, 25, 11, 1.6, 1.2), elevation=0.7, emissive=True)
    return CreatureArt(s, pal.build(["Tide"], "water", "instrument"), "instrument",
                       [Eye(8.0, 18.4, 1.0)], stage=1,
                       notes="mane is a standing breaking wave that never falls")


@creature("pallreign")
def pallreign() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A serpent drawn as a series of DISCONNECTED SEGMENTS with gaps between
    # them — no continuous body exists, and which parts exist changes as the
    # gaps move along its length.
    segs = ((5, 24, 3.0), (10, 21, 2.7), (16, 20, 2.9), (21, 16, 2.4), (26, 11, 2.0))
    for i, (sx, sy, sr) in enumerate(segs):
        s.add(ellipse(R, sx, sy, sr, sr * 0.85, rot=i * 0.4), elevation=0.5 - i * 0.03)
    s.add(ellipse(R, 3.4, 25.4, 2.6, 2.0), elevation=0.6)
    return CreatureArt(s, pal.build(["Umbra", "Ash"], "soot", "void"), "void",
                       # Voids on the LEADING segment only.
                       [Eye(2.4, 25.0, 0.9)], stage=1,
                       notes="disconnected segments with moving gaps; no continuous body")


# =========================== CORIUM ======================================

@creature("corium")
def corium() -> CreatureArt:
    R = 128
    s = Sprite(R)
    # 128x128 — four times the area of any final form. It does not share a
    # scale with the roster because it does not share a world with it.
    #
    # Deliberately UNRESOLVABLE: there is no stable outline. A churning mass
    # with architectural fragments surfacing and submerging within it. The only
    # creature with no black-fill read at all, which is precisely why it cannot
    # be classified.
    #
    # In-engine this is layered volumetric noise, not a sprite animation, so it
    # never visibly loops. This albedo is the base layer.
    for i in range(26):
        ang = (i * 137.5) % 360
        rad = math.radians(ang)
        dist = 8 + (i % 7) * 6.5
        rr = 13 + (i % 5) * 4.5
        s.add(ellipse(R, 64 + math.cos(rad) * dist, 66 + math.sin(rad) * dist * 0.72,
                      rr, rr * (0.6 + (i % 4) * 0.12), rot=rad),
              elevation=0.3 + (i % 9) * 0.045)

    # Architectural fragments: girder, a section of stair, rebar — metal,
    # concrete and something else fused past distinguishing.
    for gx, gy, gl, gr in ((34, 52, 26, 3.0), (78, 44, 22, 2.6), (48, 88, 30, 3.4),
                           (86, 76, 18, 2.2)):
        s.add(capsule(R, gx, gy, gx + gl, gy - gl * 0.28, gr, gr * 0.7), elevation=0.82)
    for i in range(5):
        s.add(polygon(R, [(70 + i * 5, 96 - i * 5), (82 + i * 5, 94 - i * 5),
                          (82 + i * 5, 99 - i * 5), (70 + i * 5, 101 - i * 5)]),
              elevation=0.8)   # a section of stair

    # SCALE CUE: a recognisable human-made object at TRUE SCALE. The player
    # computes the size themselves. design/03 is explicit that the size must
    # never be stated in text — the doorframe does the work.
    s.add(polygon(R, [(20, 104), (20, 76), (23, 76), (23, 104)]), elevation=0.9)
    s.add(polygon(R, [(20, 76), (36, 76), (36, 79), (20, 79)]), elevation=0.9)
    s.add(polygon(R, [(33, 104), (33, 79), (36, 79), (36, 104)]), elevation=0.9)

    # Self-luminous from WITHIN, and the light is wrong: too white, too steady,
    # unaffected by the scene.
    for i in range(14):
        ang = (i * 97.0) % 360
        rad = math.radians(ang)
        dist = 4 + (i % 6) * 7.0
        s.add(ellipse(R, 64 + math.cos(rad) * dist, 66 + math.sin(rad) * dist * 0.7,
                      5.0 + (i % 3) * 2.4, 3.2 + (i % 4) * 1.8, rot=rad),
              elevation=0.86 + (i % 3) * 0.02, emissive=True)

    return CreatureArt(
        s, pal.build(["Ash"], "slag", "none"), "none", [],
        stage=1,
        notes=("NO EYES, and the absence is the horror — the instinct is to "
               "search a creature for a face, and there is nothing to find. "
               "Doorframe embedded at true scale as the only size cue. "
               "In-engine: volumetric churn that never loops, self-illumination "
               "that ignores scene light and desaturates a radius around it, "
               "heat distortion bending the skyline, and the Kinlog UI itself "
               "corrupting while it is on screen."))
