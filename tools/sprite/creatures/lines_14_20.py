"""L14-L20 — the remaining seven three-stage lines.

Arcs per design/01. Note Gustarch (L19): design/01 calls it the only
rotationally-symmetric creature in the roster, which collides with the
mandatory-asymmetry rule in design/00 s3.2. The bible resolves it itself —
"the seam down its middle does not match on either side" — so the vane-pairs
are built UNEQUAL. It reads as a turning cross without being a mirror of
itself.
"""
from __future__ import annotations

import math

from .. import palette as pal
from .. import plans
from ..canvas import Sprite, arc_band, capsule, ellipse, polygon
from ..creature import CreatureArt, Eye, creature


# =========================================================================
# L14 · Arcling -> Fluxcrag -> Ampcrest   (Spark -> Spark/Memory, Elongation)
# =========================================================================

@creature("arcling")
def arcling() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Small, compact, PERCHED: fist-sized body, stub wings, oversized feet.
    s.add(ellipse(R, 16, 17, 5.0, 5.6), elevation=0.5)
    s.add(ellipse(R, 13.4, 11.6, 3.0, 2.6), elevation=0.6)
    s.add(polygon(R, [(19, 14), (24, 16), (20, 20)]), elevation=0.4)
    for dx in (-2.6, 2.4):
        s.add(capsule(R, 16 + dx, 22, 16 + dx, 26, 1.2, 1.0), elevation=0.28)
        s.add(polygon(R, [(14 + dx, 26), (19 + dx, 26), (18.4 + dx, 28), (14.4 + dx, 28)]),
              elevation=0.3)   # oversized feet
    s.add(ellipse(R, 16, 25.6, 1.4, 0.9), elevation=0.7, emissive=True)  # scorch at the feet
    return CreatureArt(s, pal.build(["Spark"], "ceramic", "ember"), "ember",
                       [Eye(11.8, 11.2, 0.9)], stage=1,
                       notes="perched, stub wings, oversized feet, scorch beneath")


@creature("fluxcrag")
def fluxcrag() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # STRETCHING: neck and tail both extend, the body stays small, so it reads
    # as thin. The spine filament is exposed and arcs to whatever it brushes.
    s.add(ellipse(R, 16, 19, 4.2, 4.0), elevation=0.5)
    s.add(capsule(R, 15, 16, 10, 6, 2.0, 1.4), elevation=0.55)          # long neck
    s.add(ellipse(R, 9.4, 5.2, 2.6, 2.2), elevation=0.62)
    s.add(capsule(R, 19, 20, 29, 25, 1.8, 0.6), elevation=0.35)         # long tail
    s.add(polygon(R, [(18, 16), (23, 18), (19, 21)]), elevation=0.4)
    for dx in (-1.6, 1.8):
        s.add(capsule(R, 16 + dx, 22.6, 16 + dx, 27, 1.1, 0.9), elevation=0.26)
    # Exposed copper filament along the whole spine.
    s.add(capsule(R, 10, 7, 28, 24, 0.8, 0.5), elevation=0.8, emissive=True)
    return CreatureArt(s, pal.build(["Spark"], "copper", "ember"), "ember",
                       [Eye(8.0, 4.8, 0.9), Eye(11.6, 9.0, 0.7), Eye(13.0, 12.4, 0.6)],
                       stage=2, notes="thin and stretched, exposed spine filament")


@creature("ampcrest")
def ampcrest() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # EXTREME ELONGATION: an impossibly long neck and a longer TRAILING
    # FILAMENT TAIL drawn as a loose loop that leaves the frame and re-enters.
    # Black fill reads as a LINE DRAWING rather than a mass — deliberately the
    # least solid silhouette in the roster.
    s.add(ellipse(R, 30, 40, 7.0, 6.0), elevation=0.5)
    plans.serpentine(s, R, points=[(16, 6), (20, 14), (25, 24), (28, 33)],
                     thick_start=2.0, thick_end=3.4, head_r=4.2, elev=0.55)
    # The filament tail: a loose loop out of frame and back.
    plans.serpentine(s, R,
                     points=[(35, 42), (48, 40), (60, 46), (52, 56), (38, 54),
                             (30, 58), (18, 54)],
                     thick_start=2.4, thick_end=0.7, head_r=0.8, elev=0.3)
    for dx in (-3.0, 3.0):
        s.add(capsule(R, 30 + dx, 45, 30 + dx, 52, 1.6, 1.2), elevation=0.28)
    # Ceramic vertebrae, and charge travelling the filament.
    for vy in (14, 22, 30):
        s.add(ellipse(R, 20 + (vy - 14) * 0.5, vy, 2.0, 1.4), elevation=0.7, accent=True)
    s.add(capsule(R, 35, 42, 58, 46, 0.8, 0.6), elevation=0.85, emissive=True)
    s.add(capsule(R, 50, 55, 22, 54, 0.7, 0.5), elevation=0.82, emissive=True)
    return CreatureArt(
        s, pal.build(["Spark", "Memory"], "copper", "instrument"), "instrument",
        # A descending row of five down the neck, each a different brightness.
        [Eye(14.4, 5.4, 1.5), Eye(18.0, 12.0, 1.3), Eye(21.6, 19.0, 1.1),
         Eye(24.6, 26.0, 0.9), Eye(27.0, 32.0, 0.8)],
        stage=3, notes="line-drawing silhouette, looping filament tail, five neck eyes")


# =========================================================================
# L15 · Loftpip -> Cirroclaw -> Driftmaw   (Gale -> Gale/Ember, Ascension)
# =========================================================================

@creature("loftpip")
def loftpip() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Ground-bound, round body, broad SOFT wings used as a parasol.
    s.add(ellipse(R, 16, 21, 5.4, 4.6), elevation=0.5)
    s.add(arc_band(R, 16, 18, 9.0, 3.2, 195, 345), elevation=0.4)
    s.add(ellipse(R, 13.0, 19.4, 2.6, 2.2), elevation=0.6)
    for dx in (-2.2, 2.0):
        s.add(capsule(R, 16 + dx, 24.6, 16 + dx, 27.6, 1.1, 0.9), elevation=0.26)
    return CreatureArt(s, pal.build(["Gale"], "membrane", "slit"), "slit",
                       [Eye(11.6, 19.0, 0.9)], stage=1,
                       notes="ground-bound, soft parasol wings, sleepy")


@creature("cirroclaw")
def cirroclaw() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # HALF-LIFTED: wings now hard-edged and hooked; feet are GRAPPLES that can
    # grip but no longer walk.
    plans.avian(s, R, cx=16, cy=19, body_w=4.6, body_h=4.0, span=12, sweep=5,
                wing_droop=-1.0, head_dx=-4.6, head_r=2.8, tail_len=4.0,
                asym=0.14, elev=0.45)
    for dx in (-2.4, 2.2):
        s.add(capsule(R, 16 + dx, 22.6, 16 + dx + dx * 0.3, 26, 1.1, 0.8), elevation=0.28)
        s.add(polygon(R, [(15 + dx, 26), (18.4 + dx, 26), (16.6 + dx, 29)]),
              elevation=0.3)   # blackened hooks
    return CreatureArt(s, pal.build(["Gale"], "membrane", "slit"), "slit",
                       [Eye(11.0, 17.6, 0.9)], stage=2,
                       notes="half-lifted, hooked wings, grapple feet, right wing shorter")


@creature("driftmaw")
def driftmaw() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # AIRBORNE, wings swept back and down into a delta, and the defining
    # feature is a HUGE FRONTAL MAW opening across the whole leading edge.
    # Black fill reads as an arrowhead WITH A GAP IN THE FRONT.
    s.add(polygon(R, [(30, 20), (10, 40), (22, 44), (32, 34)]), elevation=0.42)
    s.add(polygon(R, [(32, 20), (54, 38), (44, 44), (33, 34)]), elevation=0.40)
    s.add(ellipse(R, 31, 28, 9.0, 7.0), elevation=0.5)
    # The maw: carved open across the leading edge.
    s.add(polygon(R, [(22, 18), (42, 17), (40, 27), (24, 28)]), elevation=0.55)
    s.add(polygon(R, [(25, 19.5), (39, 18.8), (37.5, 25), (26.5, 25.5)]), subtract=True)
    # Furnace interior — the only warm thing at that altitude.
    s.add(polygon(R, [(26, 25), (38, 24.4), (36.5, 28), (27.5, 28.6)]),
          elevation=0.8, emissive=True)
    # ASYMMETRY: the right wing carries a heavy drooping ember-sac.
    s.add(ellipse(R, 47, 43, 6.0, 4.4), elevation=0.35)
    s.add(ellipse(R, 47, 43, 3.0, 2.0), elevation=0.7, emissive=True)
    # Frost rime on the cold exterior.
    for fx, fy in ((16, 36), (22, 41), (40, 40), (50, 36)):
        s.add(ellipse(R, fx, fy, 2.2, 1.2), elevation=0.5, accent=True)
    return CreatureArt(
        s, pal.build(["Gale", "Ember"], "membrane", "ember"), "ember",
        # Eyes INSIDE the maw: to be seen by it is to be in front of its mouth.
        [Eye(29.0, 26.0, 1.5), Eye(35.0, 25.4, 1.3)],
        stage=3, notes="delta wings, frontal maw gap, frost outside and furnace within")


# =========================================================================
# L16 · Ashkit -> Smoulderhide -> Ashsovran   (Ember, Unfurling)
# =========================================================================

@creature("ashkit")
def ashkit() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # SEALED. A FACETED shell, not a sphere: a flat top and hard shoulders with
    # a raised seam ridge, so the outline is angular. A smooth ball-on-legs
    # normalises to the same silhouette as any low quadruped, and the
    # uniqueness check rejected exactly that.
    s.add(polygon(R, [(8, 25), (7, 16), (12, 11), (20, 11), (25, 16), (24, 25)]),
          elevation=0.5)
    s.add(polygon(R, [(11, 11.6), (21, 11.6), (21, 13.4), (11, 13.4)]), elevation=0.62)
    s.add(polygon(R, [(15, 10), (17, 10), (17, 25), (15, 25)]), elevation=0.66)  # seam ridge
    for dx in (-5.0, 4.6):
        s.add(capsule(R, 16 + dx, 24, 16 + dx * 1.08, 27.5, 1.5, 1.2), elevation=0.25)
    return CreatureArt(s, pal.build(["Ember"], "ash", "none"), "none", [],
                       stage=1, notes="sealed matte ash sphere, no light, no eyes")


@creature("smoulderhide")
def smoulderhide() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # The shell has cracked and ONE PLATE HAS LIFTED AWAY, hinged open off the
    # back. That lifted plate is what breaks the outline — a crack drawn inside
    # the body leaves the silhouette identical to the sealed stage.
    s.add(polygon(R, [(8, 26), (8, 18), (13, 14), (21, 14), (25, 18), (25, 26)]),
          elevation=0.48)
    s.add(polygon(R, [(18, 15), (30, 5), (31, 9), (21, 17)]), elevation=0.6)  # lifted plate
    s.add(polygon(R, [(13, 15.4), (22, 14.8), (21, 18.6), (14, 19.0)]),
          elevation=0.8, emissive=True)                                       # raw hide
    for dx in (-5.0, -1.4, 2.0, 5.4):
        s.add(capsule(R, 16 + dx, 25, 16 + dx * 1.1, 28.5, 1.5, 1.2), elevation=0.25)
    return CreatureArt(s, pal.build(["Ember"], "ash", "ember"), "ember",
                       [Eye(12.0, 15.4, 1.0)], stage=2,
                       notes="shell cracked along one seam, raw hide showing")


@creature("ashsovran")
def ashsovran() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # FULLY UNFURLED: the shell has opened into six hinged petal-plates
    # standing out like a censer's vents. Black fill reads as a RADIATING STAR
    # ON LEGS. Two plates on the right are stunted.
    plans.radiant(s, R, cx=32, cy=28, core_r=10.0, petals=6, petal_len=17,
                  petal_w=9, elev=0.5, stunt=(1, 2))
    # Mirror-bright inner surfaces reflecting its own fire.
    for i in range(6):
        ang = -90 + 60 * i
        rad = math.radians(ang)
        s.add(ellipse(R, 32 + math.cos(rad) * 12, 28 + math.sin(rad) * 12, 3.0, 2.4),
              elevation=0.78, accent=True)
    # The core fire.
    s.add(ellipse(R, 32, 28, 5.6, 5.2), elevation=0.85, emissive=True)
    # Legs beneath.
    for dx in (-7.0, -2.4, 2.4, 7.0):
        s.add(capsule(R, 32 + dx, 44, 32 + dx * 1.15, 56, 2.6, 2.0), elevation=0.3)
    return CreatureArt(
        s, pal.build(["Ember"], "slag", "ember"), "ember",
        # A ring of embers around the inner collar, all facing outward.
        [Eye(32.0, 20.0, 1.4), Eye(39.0, 24.0, 1.3), Eye(39.0, 32.0, 1.2),
         Eye(32.0, 36.0, 1.3), Eye(25.0, 32.0, 1.2), Eye(25.0, 24.0, 1.3)],
        stage=3, notes="six hinged petal-plates, two stunted, ring of ember eyes")


# =========================================================================
# L17 · Pallpup -> Grimclaw -> Duskmaw   (Umbra, Elongation)
# =========================================================================

@creature("pallpup")
def pallpup() -> CreatureArt:
    R = 32
    s = Sprite(R)
    plans.wisp(s, R, cx=16, cy=18, core_w=5.4, core_h=4.6,
               wings=[(-4.0, 1.0, 3.6, 2.4, -0.3), (4.2, 1.4, 3.2, 2.2, 0.35)],
               trail=3.0)
    for dx in (-3.0, 2.8):
        s.add(capsule(R, 16 + dx, 22, 16 + dx, 25.6, 1.2, 0.9), elevation=0.26)
    return CreatureArt(s, pal.build(["Umbra"], "soot", "void"), "void",
                       [Eye(14.0, 17.0, 1.0), Eye(18.0, 17.0, 1.0)],
                       stage=1, notes="small soft smudge, unresolved edges")


@creature("grimclaw")
def grimclaw() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # ELONGATING: limbs lengthen faster than the body, so it reads stretched
    # and wrong-proportioned. Always slightly crouched — its limbs are too long
    # to stand comfortably.
    s.add(ellipse(R, 16, 16, 6.0, 3.6), elevation=0.5)
    s.add(ellipse(R, 8.6, 15.0, 3.0, 2.2), elevation=0.55)
    for dx, bend in ((-4.4, -1.8), (-1.0, -1.0), (2.6, 1.0), (6.0, 1.8)):
        s.add(capsule(R, 16 + dx, 19, 16 + dx + bend, 29, 1.2, 0.8), elevation=0.28)
        s.add(polygon(R, [(15 + dx + bend, 29), (18 + dx + bend, 29),
                          (16.5 + dx + bend, 31.4)]), elevation=0.3)   # hard claws
    return CreatureArt(s, pal.build(["Umbra"], "soot", "void"), "void",
                       # Now far apart on a narrowing skull.
                       [Eye(6.6, 14.4, 0.9), Eye(11.0, 14.8, 0.8)],
                       stage=2, notes="stretched limbs, crouched, hard-edged claws")


@creature("duskmaw")
def duskmaw() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # An impossibly long low quadruped whose body EXCEEDS THE FRAME
    # horizontally — deliberately cropped at both edges so it reads as larger
    # than its own sprite. Black fill is a long horizontal bar on four thin
    # supports with a narrow head.
    s.add(capsule(R, -6, 30, 70, 32, 6.0, 5.0), elevation=0.45)
    s.add(ellipse(R, 9, 27, 7.0, 4.2), elevation=0.55)
    s.add(polygon(R, [(1, 26), (9, 24), (11, 30), (2, 31)]), elevation=0.5)
    for lx in (14, 28, 44, 58):
        s.add(capsule(R, lx, 35, lx + 2, 54, 2.0, 1.4), elevation=0.28)
    # The middle is THINNED, not removed. Subtracting the whole middle third
    # broke the creature into scattered fragments that read as debris rather
    # than as one long body — the transparency has to be a value change, which
    # is a shader job in-engine, not a hole in the silhouette.
    s.add(polygon(R, [(24, 24), (44, 24), (44, 27.5), (24, 27.5)]), subtract=True)
    s.add(polygon(R, [(24, 34.5), (44, 34.5), (44, 38), (24, 38)]), subtract=True)
    for gx in (27, 33, 39):
        s.add(ellipse(R, gx, 31, 3.4, 3.0), elevation=0.62, accent=True)
    return CreatureArt(
        s, pal.build(["Umbra"], "soot", "void"), "void",
        # Two voids, and the space between them is wider than most creatures
        # are tall.
        [Eye(4.0, 26.0, 1.6), Eye(13.0, 26.5, 1.4)],
        stage=3, notes="cropped at both frame edges, mid-body transparent")


# =========================================================================
# L18 · Thornpup -> Bloomsnout -> Frondarch   (Verdant, Accretion)
# =========================================================================

@creature("thornpup")
def thornpup() -> CreatureArt:
    R = 32
    s = Sprite(R)
    plans.quadruped(s, R, cx=16, cy=19, body_w=6.4, body_h=4.0, head_dx=-5.8,
                    head_dy=-0.8, head_r=3.0, leg_len=4.4, leg_r=1.4,
                    tail_len=4.0, tail_rise=-1.0)
    # A dry seed-case rattle for a tail.
    s.add(ellipse(R, 26.4, 21.6, 2.0, 1.6), elevation=0.6, accent=True)
    return CreatureArt(s, pal.build(["Verdant"], "husk", "slit"), "slit",
                       [Eye(9.0, 17.6, 0.9)], stage=1,
                       notes="brittle quadruped, seed-case rattle tail")


@creature("bloomsnout")
def bloomsnout() -> CreatureArt:
    R = 32
    s = Sprite(R)
    plans.quadruped(s, R, cx=17, cy=19, body_w=7.2, body_h=4.6, head_dx=-6.6,
                    head_dy=1.0, head_r=3.2, leg_len=4.6, leg_r=1.7,
                    tail_len=3.4, tail_rise=-0.5, stoop=0.2)
    # The snout has broadened into a SOIL-TESTING PAD fringed with tendrils.
    s.add(polygon(R, [(5, 20), (12, 19), (12.4, 23), (5.4, 24)]), elevation=0.6)
    for tx in (5.0, 6.6, 8.2, 9.8):
        s.add(capsule(R, tx, 23.4, tx - 0.6, 27.0, 0.6, 0.3), elevation=0.35)
    s.add(ellipse(R, 20, 15.4, 2.6, 1.6), elevation=0.7, accent=True)   # lichen
    return CreatureArt(s, pal.build(["Verdant"], "root", "slit"), "slit",
                       # One clouded with spore.
                       [Eye(8.0, 18.4, 0.9)], stage=2,
                       notes="broad testing pad, load-bearing tendrils, snout held low")


@creature("frondarch")
def frondarch() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # THE NAME IS THE DESIGN: a true arch. Forelimbs and the fused frond-mass
    # meet overhead and come back down behind, so the creature ENCLOSES A SPACE
    # YOU CAN SEE THROUGH. The only silhouette with a hole big enough to frame
    # another sprite.
    plans.arch(s, R, cx=32, base_y=58, width=44, height=44, thickness=9.0, elev=0.5)
    # Frond mass along the top of the arch.
    for fx in range(12, 54, 6):
        h = 6.0 - abs(fx - 32) * 0.08
        s.add(ellipse(R, fx, 16 + abs(fx - 32) * 0.22, 4.4, h), elevation=0.6, accent=True)
    # The small head, now a minor feature.
    s.add(ellipse(R, 13, 44, 4.6, 3.6), elevation=0.62)
    # Pale spots on the arch's inner face that track movement.
    for sx in (22, 32, 42):
        s.add(ellipse(R, sx, 27, 1.6, 1.2), elevation=0.75, accent=True)
    # Root-fine tendrils testing the ground.
    for tx in (18, 24, 42, 48):
        s.add(capsule(R, tx, 56, tx + 1.5, 62, 0.8, 0.3), elevation=0.2)
    return CreatureArt(s, pal.build(["Verdant"], "frond", "occluded"), "occluded",
                       [Eye(11.0, 44.0, 1.4)], stage=3,
                       notes="true arch enclosing visible space, frond mass overhead")


# =========================================================================
# L19 · Zephpip -> Kitejaw -> Gustarch   (Gale, Fusion)
# =========================================================================

@creature("zephpip")
def zephpip() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A small round flier with ONE oversized vane, like a sycamore seed.
    s.add(ellipse(R, 14, 21, 4.2, 3.8), elevation=0.5)
    s.add(polygon(R, [(15, 19), (29, 8), (27, 15), (17, 22)]), elevation=0.4)
    return CreatureArt(s, pal.build(["Gale"], "membrane", "compound"), "compound",
                       [Eye(11.6, 20.2, 1.3)], stage=1,
                       notes="sycamore-seed flier, single oversized vane")


@creature("kitejaw")
def kitejaw() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # TWO vanes counter-rotating around a central body, and a second smaller
    # body forming at the hub. The two compete for the same wing-stroke.
    s.add(ellipse(R, 16, 17, 4.0, 3.6), elevation=0.5)
    s.add(ellipse(R, 18.4, 20.4, 2.8, 2.4), elevation=0.46)   # the second body
    s.add(polygon(R, [(15, 15), (28, 6), (26, 13), (17, 18)]), elevation=0.38)
    s.add(polygon(R, [(17, 20), (5, 28), (7, 21), (16, 17)]), elevation=0.34)
    s.add(polygon(R, [(14, 18), (19, 17.4), (19, 20), (14, 20.6)]), elevation=0.7)  # hub
    return CreatureArt(s, pal.build(["Gale"], "membrane", "compound"), "compound",
                       [Eye(13.4, 16.0, 1.0), Eye(19.8, 20.8, 0.9)],
                       stage=2, notes="two counter-rotating vanes, second body at the hub")


@creature("gustarch")
def gustarch() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # A COUNTER-ROTATING DOUBLE-VANE form: two vane-pairs at opposing angles
    # around a fused twin hub, so the read is an X / turning cross — instantly
    # identifiable against 99 bilateral designs.
    #
    # The arms are deliberately UNEQUAL. design/01 says the fusion seam "does
    # not match on either side", and an exactly symmetric X would fail the
    # mandatory-asymmetry rule in design/00 s3.2.
    arms = ((38, 26.0, 11.0), (128, 22.0, 9.0), (218, 27.5, 11.5), (308, 19.0, 8.0))
    for i, (ang, length, width) in enumerate(arms):
        rad = math.radians(ang)
        tipx, tipy = 32 + math.cos(rad) * length, 32 + math.sin(rad) * length
        perp = math.radians(ang + 90)
        ox, oy = math.cos(perp) * width * 0.5, math.sin(perp) * width * 0.5
        s.add(polygon(R, [(32 + ox * 0.4, 32 + oy * 0.4), (tipx + ox * 0.5, tipy + oy * 0.5),
                          (tipx - ox * 0.5, tipy - oy * 0.5), (32 - ox * 0.4, 32 - oy * 0.4)]),
              elevation=0.4 - i * 0.03)
    # The fused twin hub, with a visible seam that does not line up.
    plans.twin_fused(s, R, cx=32, cy=32, sep=9, body_w=6.4, body_h=6.0,
                     elev=0.6, seam=True, mismatch=0.22)
    # Motion blur at the outer vane tips.
    for ang, length, _w in arms:
        rad = math.radians(ang)
        s.add(ellipse(R, 32 + math.cos(rad) * (length + 2), 32 + math.sin(rad) * (length + 2),
                      2.2, 1.6, rot=rad), elevation=0.2, accent=True)
    return CreatureArt(
        s, pal.build(["Gale"], "membrane", "compound"), "compound",
        # Two bands at ninety degrees: no blind side and no front.
        [Eye(28.0, 30.0, 1.3), Eye(36.0, 30.5, 1.3), Eye(30.0, 35.0, 1.1), Eye(35.0, 35.5, 1.1)],
        stage=3, notes="turning cross with unequal arms, mismatched fusion seam")


# =========================================================================
# L20 · Magmalet -> Kindlecrag -> Scaldtitan   (Ember, Elongation)
# =========================================================================

@creature("magmalet")
def magmalet() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Compact quadruped, dense and low, hide that looks POURED not grown.
    plans.quadruped(s, R, cx=16, cy=20, body_w=7.6, body_h=4.6, head_dx=-6.2,
                    head_dy=0.6, head_r=3.2, leg_len=3.6, leg_r=2.0,
                    tail_len=4.0, tail_rise=-1.5)
    # Matte black crust with orange seams.
    for sy in (17.4, 20.2):
        s.add(polygon(R, [(11, sy), (21, sy - 0.6), (21, sy + 0.5), (11, sy + 1.1)]),
              elevation=0.62, emissive=True)
    return CreatureArt(s, pal.build(["Ember"], "coal", "ember"), "ember",
                       [Eye(9.6, 19.4, 0.9)], stage=1,
                       notes="dense low quadruped, poured hide, orange seams")


@creature("kindlecrag")
def kindlecrag() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # LENGTHENING through neck and tail; the crust has split into plates that
    # GRIND against one another and leave slag where it walks.
    s.add(ellipse(R, 17, 19, 8.4, 4.2, rot=-0.06), elevation=0.45)
    s.add(capsule(R, 10, 18, 5, 14, 2.4, 1.8), elevation=0.5)
    s.add(ellipse(R, 4.6, 13.4, 2.8, 2.2), elevation=0.55)
    s.add(capsule(R, 25, 20, 31, 24, 2.2, 0.8), elevation=0.35)
    for lx in (11, 15, 20, 24):
        s.add(capsule(R, lx, 22.6, lx + 0.5, 27, 1.6, 1.3), elevation=0.25)
    # Grinding plate faces, glowing where they rub.
    for px in (11, 16, 21):
        s.add(polygon(R, [(px, 15.6), (px + 4.4, 15.0), (px + 4.0, 17.4), (px - 0.4, 18.0)]),
              elevation=0.7)
        s.add(polygon(R, [(px + 4.0, 15.2), (px + 4.6, 15.1), (px + 4.2, 17.6), (px + 3.6, 17.7)]),
              elevation=0.8, emissive=True)
    return CreatureArt(s, pal.build(["Ember"], "slag", "ember"), "ember",
                       [Eye(3.2, 13.0, 0.9)], stage=2,
                       notes="lengthening, plates grinding, seam-light along the jaw")


@creature("scaldtitan")
def scaldtitan() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # ELONGATED into a long, low, HEAVY quadruped whose neck and tail both
    # TRAIL rather than lift — the whole creature reads as flowing downhill
    # even standing still. Black fill is a long sagging curve, and the rear
    # half sits visibly lower and heavier than the front.
    s.add(ellipse(R, 26, 34, 15.0, 7.0, rot=-0.10), elevation=0.45)
    s.add(ellipse(R, 44, 40, 13.0, 8.4, rot=0.10), elevation=0.42)   # heavier rear
    plans.serpentine(s, R, points=[(8, 40), (14, 34), (20, 31)],
                     thick_start=3.0, thick_end=5.0, head_r=6.0, elev=0.5)
    plans.serpentine(s, R, points=[(56, 44), (62, 50), (58, 58)],
                     thick_start=4.0, thick_end=1.2, head_r=1.0, elev=0.3)
    for lx, ly in ((18, 41), (28, 42), (42, 48), (52, 48)):
        s.add(capsule(R, lx, ly, lx + 1, ly + 11, 3.2, 2.6), elevation=0.28)
    # Fractured crust plates over a molten body.
    for px, py in ((16, 30), (26, 28), (36, 31), (46, 35)):
        s.add(polygon(R, [(px, py), (px + 9, py - 1.4), (px + 8, py + 4), (px - 1, py + 5)]),
              elevation=0.6)
        s.add(polygon(R, [(px + 8.2, py - 1.2), (px + 9.2, py - 1.3),
                          (px + 8.2, py + 4.2), (px + 7.4, py + 4.3)]),
              elevation=0.75, emissive=True)
    # THE MOST DISTINCTIVE FACE IN THE ROSTER: the eye sockets OVERFLOW, and
    # light runs down the face from them.
    s.add(polygon(R, [(9, 40), (12, 39.4), (11, 50), (8.6, 50)]),
          elevation=0.85, emissive=True)
    # It is losing itself: shed material trailing behind.
    for tx in (58, 62):
        s.add(ellipse(R, tx, 60, 2.6, 1.2), elevation=0.15, emissive=True)
    return CreatureArt(s, pal.build(["Ember"], "slag", "ember"), "ember",
                       [Eye(9.4, 38.6, 1.8)], stage=3,
                       notes="long sagging flow, rear heavier, eye sockets overflowing")
