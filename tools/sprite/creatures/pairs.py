"""P1-P11 — the two-stage lines, 22 creatures.

A two-stage line has ONE transformation, so it must be decisive: where a
three-stage line can ease through an intermediate, these break silhouette in a
single step. Second forms are final forms and get the full 64x64 budget
(design/02 resolution refinement).
"""
from __future__ import annotations

import math

from .. import palette as pal
from .. import plans
from ..canvas import Sprite, arc_band, capsule, column, ellipse, polygon
from ..creature import CreatureArt, Eye, creature


# ================= P1 · Echoling -> Mnemoth  (Memory, Unfurling) ==========

@creature("echoling")
def echoling() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A knot of after-image with no fixed outline, drawn TWICE one pixel apart
    # so it never sits still on the eye.
    plans.wisp(s, R, cx=15, cy=17, core_w=4.4, core_h=4.0,
               wings=[(-3.6, -1.0, 3.0, 2.0, -0.4), (3.8, 0.6, 2.8, 1.8, 0.3)],
               trail=2.4)
    s.add(ellipse(R, 17, 18, 4.2, 3.8), elevation=0.44, accent=True)   # the offset ghost
    return CreatureArt(s, pal.build(["Memory"], "glass", "none"), "none", [],
                       stage=1, notes="doubled image one pixel apart, no fixed outline")


@creature("mnemoth")
def mnemoth() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # Broad FLAT wings held in a SINGLE PLANE, like a specimen pinned in a
    # case rather than an animal in flight. Body thin to the point of
    # vestigial. Black fill reads closer to a book left open than a creature.
    s.add(polygon(R, [(30, 12), (6, 18), (4, 44), (29, 50)]), elevation=0.45)
    s.add(polygon(R, [(34, 12), (58, 17), (60, 44), (35, 50)]), elevation=0.43)
    s.add(capsule(R, 32, 14, 32, 48, 2.2, 1.4), elevation=0.6)
    # THE WINGS SHOW THE ROOM BEHIND YOU: transparent centres, opaque margins.
    s.add(ellipse(R, 17, 31, 8.0, 11.0), subtract=True)
    s.add(ellipse(R, 47, 31, 7.4, 10.4), subtract=True)
    for wx in (17, 47):
        s.add(arc_band(R, wx, 31, 9.0, 2.0, 0, 359.9), elevation=0.5, accent=True)
    return CreatureArt(
        s, pal.build(["Memory"], "glass", "compound"), "compound",
        # Eyespots on the WINGS, not the head — and only these track you.
        [Eye(17.0, 24.0, 2.0), Eye(47.0, 25.0, 1.8)],
        stage=2, notes="flat single-plane wings, transparent centres, wing eyespots")


# ================= P2 · Slaglet -> Basaltus  (Stone, Accretion) ==========

@creature("slaglet")
def slaglet() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A fist of cooled furnace slag with ONE glassy conchoidal fracture face.
    s.add(polygon(R, [(9, 25), (7, 17), (13, 11), (22, 13), (25, 21), (21, 26)]),
          elevation=0.5)
    s.add(polygon(R, [(13, 14), (21, 15), (18, 21), (12, 19)]), elevation=0.66, accent=True)
    for dx in (-4.0, 0.6, 4.4):
        s.add(capsule(R, 16 + dx, 25, 16 + dx, 28, 1.3, 1.1), elevation=0.25)
    return CreatureArt(s, pal.build(["Stone"], "slag", "none"), "none", [],
                       stage=1, notes="slag fist, one glassy fracture face, three contacts")


@creature("basaltus")
def basaltus() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # HEXAGONAL COLUMNAR JOINTING: a bundle of vertical columns of differing
    # heights — the Giant's Causeway standing up and walking. Black fill reads
    # as a BAR CHART, an outline no organism would have.
    plans.columnar(s, R, cx=32, base_y=58, columns=[
        (-20, 22, 7), (-13, 34, 7), (-6, 28, 7), (1, 41, 7),
        (8, 31, 7), (15, 37, 7), (21, 24, 7),
    ], elev=0.5)
    # Its Slaglet childhood embedded as inclusions at the base.
    for ix in (-14, 2, 14):
        s.add(polygon(R, [(32 + ix, 52), (32 + ix + 5, 53), (32 + ix + 4, 57), (32 + ix - 1, 56)]),
              elevation=0.66, accent=True)
    # Light escapes only from BETWEEN the columns.
    for gx in (-16.5, -9.5, -2.5, 4.5, 11.5, 18):
        s.add(polygon(R, [(32 + gx, 30), (32 + gx + 1.0, 30), (32 + gx + 1.0, 52), (32 + gx, 52)]),
              elevation=0.72, emissive=True)
    return CreatureArt(s, pal.build(["Stone"], "shale", "none"), "none", [],
                       stage=2, notes="bundle of hexagonal columns, bar-chart outline")


# ================= P3 · Cinderkin -> Magmalith  (Ember->Ember/Stone, Collapse) ===

@creature("cinderkin")
def cinderkin() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # An UPRIGHT standing ember-cobble balanced on two short legs, clearly
    # unstable — the balance is precarious by design.
    s.add(polygon(R, [(12, 22), (11, 9), (17, 5), (22, 10), (21, 22)]), elevation=0.5)
    s.add(polygon(R, [(13, 11), (20, 12), (19, 17), (14, 16)]), elevation=0.7, emissive=True)
    for dx in (-2.6, 2.4):
        s.add(capsule(R, 16 + dx, 22, 16 + dx, 27, 1.5, 1.2), elevation=0.28)
    return CreatureArt(s, pal.build(["Ember"], "coal", "slit"), "slit",
                       [Eye(14.0, 8.6, 0.9)], stage=1,
                       notes="upright cobble on two legs, precarious")


@creature("magmalith")
def magmalith() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # IT HAS FALLEN AND NOT FINISHED FALLING: the body leans at a severe angle,
    # caught mid-topple, with one limb jammed against the ground as a prop.
    # The most OFF-AXIS silhouette in the roster — nothing else is out of plumb.
    s.add(polygon(R, [(14, 56), (24, 12), (38, 8), (44, 20), (30, 58)]), elevation=0.5)
    s.add(capsule(R, 30, 40, 54, 58, 4.4, 5.6), elevation=0.4)   # the prop limb
    s.add(capsule(R, 22, 46, 14, 58, 3.4, 4.0), elevation=0.35)
    # Molten seams running DOWNHILL along the lean, pooling at the low corner.
    for i, (sx, sy) in enumerate(((27, 16), (30, 26), (24, 34), (27, 44))):
        s.add(polygon(R, [(sx, sy), (sx + 8, sy + 3), (sx + 7, sy + 5), (sx - 1, sy + 2)]),
              elevation=0.7 + i * 0.01, emissive=True)
    s.add(ellipse(R, 22, 56, 7.0, 2.6), elevation=0.74, emissive=True)   # the pool
    return CreatureArt(s, pal.build(["Ember", "Stone"], "slag", "ember"), "ember",
                       # On the UNDERSIDE of the leaning head: it appears to be
                       # looking at the ground it is falling toward.
                       [Eye(31.0, 17.0, 1.6), Eye(36.0, 18.5, 1.4)],
                       stage=2, notes="caught mid-topple, prop limb, melt pooling downslope")


# ================= P4 · Reveriekit -> Orasovran  (Memory, Unfurling) =====

@creature("reveriekit")
def reveriekit() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A small, soft, CLOSED form with a seam around its circumference like a
    # locket, slightly out of register with the background.
    s.add(ellipse(R, 16, 18, 7.0, 6.6), elevation=0.5)
    s.add(polygon(R, [(9, 17.4), (23, 17.4), (23, 18.8), (9, 18.8)]), elevation=0.7)
    s.add(ellipse(R, 17.2, 19, 6.6, 6.2), elevation=0.44, accent=True)   # offset ghost
    return CreatureArt(s, pal.build(["Memory"], "glass", "none"), "none", [],
                       stage=1, notes="closed locket with a circumferential seam")


@creature("orasovran")
def orasovran() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # The seam has OPENED into two hinged hemispheres facing each other across
    # a gap, with nothing visible holding them apart. Black fill reads as a
    # pair of PARENTHESES — the only silhouette that is two disconnected masses.
    for sx in (-1, 1):
        cx = 32 + sx * 17
        s.add(arc_band(R, cx, 31, 13.0, 7.0,
                       90 if sx < 0 else 270, 270 if sx < 0 else 90), elevation=0.5)
        # Mirror-polished inner face.
        s.add(arc_band(R, cx, 31, 8.0, 3.0,
                       100 if sx < 0 else 280, 260 if sx < 0 else 80),
              elevation=0.68, accent=True)
    # THE GAP HOLDS AN IMAGE: the clearest, most fully-lit thing on screen in a
    # game where everything else is ash-dulled.
    s.add(polygon(R, [(28, 24), (36, 24), (36, 38), (28, 38)]), elevation=0.9, emissive=True)
    return CreatureArt(s, pal.build(["Memory"], "glass", "instrument"), "instrument",
                       # One lens per hemisphere, each looking into the other.
                       [Eye(21.0, 31.0, 2.0), Eye(43.0, 31.0, 2.0)],
                       stage=2, notes="two disconnected hemispheres, lit image suspended between")


# ================= P5 · Ampchit -> Sparkcrest  (Spark->Spark/Tide, Fusion) ===

@creature("ampchit")
def ampchit() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A wet translucent sac with a copper filament suspended inside, visible
    # through the skin. The filament's glow reads as the face.
    s.add(ellipse(R, 16, 19, 6.6, 7.0), elevation=0.5)
    s.add(capsule(R, 13, 24, 19, 13, 0.9, 0.6), elevation=0.7, emissive=True)
    for dx in (-3.4, 3.2):
        s.add(capsule(R, 16 + dx, 25, 16 + dx, 28, 1.2, 1.0), elevation=0.25)
    return CreatureArt(s, pal.build(["Spark"], "water", "none"), "none", [],
                       stage=1, notes="translucent sac, filament visible within")


@creature("sparkcrest")
def sparkcrest() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # TWO MASSES FUSED ALONG A VERTICAL SEAM that do not match: the left half
    # smooth, heavy and water-weighted; the right an angular arcing copper
    # lattice. One shape built from two grammars — soft on one side,
    # crystalline on the other.
    s.add(ellipse(R, 21, 34, 15.0, 15.0), elevation=0.5)
    for ang in (-70, -30, 10, 50):
        rad = math.radians(ang)
        s.add(capsule(R, 42, 34, 42 + math.cos(rad) * 17, 34 + math.sin(rad) * 17,
                      3.2, 1.4), elevation=0.46)
    s.add(polygon(R, [(42, 20), (56, 28), (52, 44), (40, 48)]), elevation=0.44)
    # Ceramic insulators along the join, visibly working to keep them apart.
    for iy in (24, 32, 40):
        s.add(ellipse(R, 36, iy, 2.6, 2.0), elevation=0.72, accent=True)
    # THE SEAM IS UNSTABLE: current crosses it and the water half steams.
    for iy in (27, 35, 43):
        s.add(polygon(R, [(31, iy), (40, iy - 1.4), (40, iy + 0.6), (31, iy + 2.0)]),
              elevation=0.85, emissive=True)
    return CreatureArt(s, pal.build(["Spark", "Tide"], "copper", "instrument"), "instrument",
                       # Instrument on the copper half; none on the water half.
                       [Eye(46.0, 30.0, 1.6)], stage=2,
                       notes="soft left half, crystalline right, unstable seam between")


# ================= P6 · Brinib -> Frondtitan  (Verdant, Collapse) ========

@creature("brinib")
def brinib() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A TAUT upright seed-pod, skin stretched visibly tight — under pressure.
    s.add(ellipse(R, 16, 17, 4.6, 9.0), elevation=0.5)
    for sy in (11, 15, 19, 23):
        s.add(polygon(R, [(12.4, sy), (19.6, sy), (19.6, sy + 0.9), (12.4, sy + 0.9)]),
              elevation=0.6)
    s.add(ellipse(R, 16, 27, 4.0, 1.8), elevation=0.35)
    return CreatureArt(s, pal.build(["Verdant"], "husk", "none"), "none", [],
                       stage=1, notes="taut upright pod, visibly under pressure")


@creature("frondtitan")
def frondtitan() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # SPLIT AND SLUMPED: the pod ruptured lengthwise and the contents spilled
    # into a broad low FAN of fronds, with the empty husk still sitting on top
    # like a lid that did not come off. Black fill reads as a fan under a cap.
    for ang in range(196, 345, 12):
        rad = math.radians(ang)
        s.add(capsule(R, 32, 40, 32 + math.cos(rad) * 27, 40 + math.sin(rad) * 20,
                      3.4, 1.2), elevation=0.42)
    s.add(ellipse(R, 32, 44, 24, 9.0), elevation=0.38)
    # THE HUSK IS A CORPSE IT CARRIES: hard, pale, dead, and it never falls off.
    s.add(polygon(R, [(20, 26), (30, 10), (36, 10), (45, 27), (33, 31)]), elevation=0.7)
    s.add(polygon(R, [(31, 12), (34, 12), (34, 29), (31, 29)]), subtract=True)
    return CreatureArt(s, pal.build(["Verdant"], "frond", "occluded"), "occluded",
                       # Occluded, on the HUSK — the dead part. The living part
                       # has no eyes at all.
                       [Eye(26.0, 22.0, 1.6)], stage=2,
                       notes="ruptured husk lid over a spilled frond fan")


# ================= P7 · Blazesprout -> Ashreign  (Ember, Ascension) ======

@creature("blazesprout")
def blazesprout() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A low ember-cub, belly to the ground, coals banked along the spine.
    plans.quadruped(s, R, cx=16, cy=21, body_w=8.0, body_h=4.0, head_dx=-6.6,
                    head_dy=0.4, head_r=3.2, leg_len=2.8, leg_r=1.8,
                    tail_len=4.6, tail_rise=-1.5)
    for cx in (12, 16, 20):
        s.add(ellipse(R, cx, 17.4, 1.8, 1.2), elevation=0.66, emissive=True)
    return CreatureArt(s, pal.build(["Ember"], "coal", "ember"), "ember",
                       [Eye(9.8, 20.6, 0.9)], stage=1,
                       notes="low cub, belly down, coals banked along the spine")


@creature("ashreign")
def ashreign() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # SUSPENDED: the legs have burned to short tapering stubs that DO NOT REACH
    # THE GROUND, and the body hangs in a column of its own rising heat. Black
    # fill reads as a beast with the bottom of it missing.
    plans.suspended(s, R, cx=34, cy=26, body_w=15.0, body_h=9.0, fray_depth=16.0,
                    head_dx=-13.0, head_r=6.4, elev=0.5)
    # Burned-off leg stubs, tapering into nothing.
    for dx in (-8, -2, 5, 11):
        s.add(capsule(R, 34 + dx, 34, 34 + dx + 1, 40, 2.6, 0.9), elevation=0.3)
    # THE UPDRAFT COLUMN: as much of the creature as the body is.
    for i in range(7):
        t = i / 6
        s.add(ellipse(R, 34 + t * 3, 44 + t * 16, 8.0 - t * 6.0, 2.4),
              elevation=0.2 - t * 0.1, emissive=True)
    return CreatureArt(s, pal.build(["Ember"], "ash", "ember"), "ember",
                       # Half-lidded and entirely unbothered.
                       [Eye(23.0, 22.0, 1.8)], stage=2,
                       notes="no ground contact, lower body frays into updraft")


# ================= P8 · Umbrafry -> Sableguard  (Umbra->Umbra/Ash, Accretion) ===

@creature("umbrafry")
def umbrafry() -> CreatureArt:
    R = 32
    s = Sprite(R)
    plans.quadruped(s, R, cx=16, cy=19, body_w=6.6, body_h=4.2, head_dx=-5.6,
                    head_dy=-0.6, head_r=3.0, leg_len=4.2, leg_r=1.5,
                    tail_len=4.0, tail_rise=0.5)
    # A ragged shawl of shadow at the shoulders.
    s.add(arc_band(R, 13, 16, 5.0, 2.2, 160, 340), elevation=0.66)
    return CreatureArt(s, pal.build(["Umbra"], "soot", "void"), "void",
                       [Eye(8.8, 17.4, 0.9), Eye(11.4, 17.0, 0.7)],
                       stage=1, notes="small soot quadruped, ragged shoulder shawl")


@creature("sableguard")
def sableguard() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # MASSIVELY OVERBUILT shoulders and chest with the head set low and far
    # back — the creature is mostly frontal armour. Black fill reads as a
    # WEDGE, heaviest at the leading face.
    s.add(polygon(R, [(8, 30), (18, 14), (40, 12), (52, 26), (50, 50), (14, 52)]),
          elevation=0.5)
    s.add(polygon(R, [(6, 26), (20, 16), (24, 44), (10, 48)]), elevation=0.6)  # chest plate
    s.add(ellipse(R, 44, 34, 7.0, 5.4), elevation=0.4)     # vestigial head, far back
    for lx in (18, 28, 40, 48):
        s.add(capsule(R, lx, 50, lx + 1, 60, 3.0, 2.4), elevation=0.3)
    # Ash-grey rime where soot-plate meets air — the visible dual-typing seam.
    for ry in (18, 26, 34, 42):
        s.add(polygon(R, [(5, ry), (13, ry - 1.2), (13, ry + 0.6), (5, ry + 1.8)]),
              elevation=0.75, accent=True)
    return CreatureArt(s, pal.build(["Umbra", "Ash"], "soot", "void"), "void",
                       # Three voids on the CHEST PLATE. None on the head.
                       [Eye(11.0, 24.0, 1.8), Eye(13.0, 33.0, 1.6), Eye(11.5, 42.0, 1.5)],
                       stage=2, notes="frontal-armour wedge, three chest voids, head far back")


# ================= P9 · Arcwisp -> Ionreign  (Spark->Spark/Ash, Fusion) ==

@creature("arcwisp")
def arcwisp() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Drawn almost entirely in THIN BRIGHT LINES rather than filled mass — the
    # body is implied by its own charge.
    for a, b in (((8, 22), (14, 14)), ((14, 14), (20, 16)), ((20, 16), (24, 22)),
                 ((14, 14), (13, 8)), ((11, 24), (14, 14)), ((21, 25), (20, 16))):
        s.add(capsule(R, *a, *b, 0.9, 0.7), elevation=0.6, emissive=True)
    s.add(ellipse(R, 16, 17, 6.4, 6.0), elevation=0.25)   # faint suspended dust
    return CreatureArt(s, pal.build(["Spark"], "ceramic", "ember"), "ember",
                       [Eye(12.8, 8.0, 0.8)], stage=1,
                       notes="bright-line armature, body implied by charge")


@creature("ionreign")
def ionreign() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # A bright SKELETAL ARMATURE suspended inside a diffuse beast-shaped ash
    # cloud — and the two DO NOT ALIGN. Black fill reads as a soft blob; the
    # bright pass reads as a skeleton. Two silhouettes at once.
    for cx, cy, w, h in ((26, 30, 16, 11), (40, 34, 13, 10), (16, 26, 8, 7),
                         (48, 42, 9, 7), (30, 44, 14, 8)):
        s.add(ellipse(R, cx, cy, w, h), elevation=0.35)
    # The armature, OFFSET from the cloud's limbs.
    bones = (((14, 24), (26, 22)), ((26, 22), (40, 26)), ((40, 26), (50, 34)),
             ((26, 22), (22, 38)), ((22, 38), (20, 50)), ((40, 26), (42, 40)),
             ((42, 40), (46, 52)), ((26, 22), (18, 16)))
    for a, b in bones:
        s.add(capsule(R, *a, *b, 1.4, 1.0), elevation=0.8, emissive=True)
    for jx, jy in ((26, 22), (40, 26), (22, 38), (42, 40)):
        s.add(ellipse(R, jx, jy, 2.0, 1.8), elevation=0.85, emissive=True)
    return CreatureArt(s, pal.build(["Spark", "Ash"], "ash", "instrument"), "instrument",
                       # Sharp and precise, inside something with no edges.
                       [Eye(17.0, 15.0, 1.5)], stage=2,
                       notes="bright armature offset inside a soft ash cloud")


# ================= P10 · Rubblemite -> Ferrotitan  (Stone, Elongation) ===

@creature("rubblemite")
def rubblemite() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A compact HUDDLED mass of aggregate with a single length of rebar
    # protruding awkwardly from its back — clearly foreign to it.
    s.add(polygon(R, [(9, 26), (8, 19), (14, 15), (23, 17), (25, 25)]), elevation=0.5)
    for cx, cy, cr in ((12, 22, 2.2), (18, 21, 2.6), (21, 24, 1.8), (15, 25, 2.0)):
        s.add(ellipse(R, cx, cy, cr, cr * 0.85), elevation=0.56)
    s.add(capsule(R, 18, 17, 27, 4, 1.1, 0.8), elevation=0.8, accent=True)
    return CreatureArt(s, pal.build(["Stone"], "rebar", "none"), "none", [],
                       stage=1, notes="huddled aggregate, one foreign rebar length")


@creature("ferrotitan")
def ferrotitan() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # ELONGATED INTO A TOWER: the single rebar has multiplied into a tall
    # vertical CAGE of bent reinforcement with concrete clinging in irregular
    # clumps. Black fill reads as scaffolding, largely hollow. Tallest creature
    # in the roster relative to its width — and you can see straight through it.
    for dx in (-9, -3, 3, 9):
        bend = dx * 0.25
        s.add(capsule(R, 32 + dx, 60, 32 + dx + bend, 6, 1.7, 1.3), elevation=0.5)
    for ry in (12, 22, 32, 42, 52):
        s.add(capsule(R, 21, ry, 43, ry - 1.5, 1.4, 1.2), elevation=0.46)
    # Spalled concrete clumps, mostly gone.
    for cx, cy, cr in ((25, 18, 4.4), (38, 28, 5.0), (27, 40, 4.0), (40, 50, 4.6),
                       (33, 10, 3.4)):
        s.add(ellipse(R, cx, cy, cr, cr * 0.9), elevation=0.6)
    # The cage interior reads as empty through the NATURAL gaps between bars —
    # carving a big central hole instead severed the bars from the rings and
    # left a pile of loose rectangles with no tower in it.
    for cx, cy, cr in ((25, 18, 4.4), (38, 28, 5.0), (27, 40, 4.0)):
        s.add(ellipse(R, cx, cy, cr * 0.7, cr * 0.6), elevation=0.64, accent=True)
    # Rust scaling on the exposed reinforcement.
    for dx in (-9, -3, 3, 9):
        for ry in (16, 27, 38, 49):
            s.add(ellipse(R, 32 + dx + dx * 0.25 * (ry / 60), ry, 1.2, 0.8),
                  elevation=0.58, accent=True)
    return CreatureArt(s, pal.build(["Stone"], "rebar", "none"), "none", [],
                       stage=2, notes="hollow rebar tower, background visible through it")


# ================= P11 · Flintchit -> Screemane  (Stone, Unfurling) =====

@creature("flintchit")
def flintchit() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A low CLOSED mound of packed scree, sealed and featureless, with one
    # faint fracture line across the top.
    s.add(polygon(R, [(5, 26), (7, 20), (16, 16), (25, 20), (27, 26)]), elevation=0.5)
    s.add(polygon(R, [(8, 20.6), (24, 20.0), (24, 21.0), (8, 21.6)]), elevation=0.62)
    return CreatureArt(s, pal.build(["Stone"], "shale", "none"), "none", [],
                       stage=1, notes="sealed featureless scree mound, one fracture line")


@creature("screemane")
def screemane() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # The fracture has OPENED into a radiating mane of loose scree plates, each
    # hanging at a slightly different angle, held off the body in a rough halo.
    # Black fill reads as a SHATTERED DISC — jagged, no two spurs alike.
    s.add(ellipse(R, 32, 34, 9.0, 8.4), elevation=0.6)   # the dense, older core
    for i in range(11):
        ang = -90 + (360.0 / 11) * i + (i % 3) * 7
        rad = math.radians(ang)
        dist = 15 + (i % 4) * 4
        length = 8 + (i % 5) * 2.6
        px, py = 32 + math.cos(rad) * dist, 34 + math.sin(rad) * dist
        perp = math.radians(ang + 90 + (i % 3) * 12)
        ox, oy = math.cos(perp) * 3.4, math.sin(perp) * 3.4
        s.add(polygon(R, [(px + ox, py + oy),
                          (px + math.cos(rad) * length, py + math.sin(rad) * length),
                          (px - ox, py - oy)]), elevation=0.4 - i * 0.01)
    # Dust falling continuously from between the plates.
    for dx, dy in ((22, 48), (32, 52), (42, 49)):
        s.add(ellipse(R, dx, dy, 1.6, 0.9), elevation=0.15)
    return CreatureArt(s, pal.build(["Stone"], "shale", "none"), "none", [],
                       stage=2, notes="orbiting scree plates, shattered-disc outline, older core")
