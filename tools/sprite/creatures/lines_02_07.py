"""L2-L7 — the remaining lines that had hand-drawn legacy art.

Each follows its assigned arc from design/01. Stage-3 forms are 64x64 and must
break silhouette; validate.py enforces that scale-invariantly.
"""
from __future__ import annotations

from .. import palette as pal
from .. import plans
from ..canvas import Sprite, arc_band, capsule, ellipse, polygon
from ..creature import CreatureArt, Eye, creature


# =========================================================================
# L2 · Bogbloom -> Marshmaw -> Quagmire   (Verdant -> Verdant/Tide, Collapse)
# =========================================================================

@creature("bogbloom")
def bogbloom() -> CreatureArt:
    R = 32
    s = Sprite(R)
    plans.bloom(s, R, cx=16, base_y=27, stalk_h=11, bud_r=5.0, skirt_w=6.5)
    # Rust bloom at the bud tips: took root in poisoned soil and thrived.
    s.add(ellipse(R, 16, 15.0, 2.2, 1.4), elevation=0.75, accent=True)
    return CreatureArt(s, pal.build(["Verdant"], "husk", "none"), "none", [],
                       stage=1, notes="upright closed bud, narrow, root skirt")


@creature("marshmaw")
def marshmaw() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Stooping: the bud has split into a forward-tilted funnel and the stem bows.
    plans.bloom(s, R, cx=15, base_y=28, stalk_h=8, bud_r=5.6, skirt_w=7.5,
                open_amount=0.55, bow=3.2)
    # Light-sensitive pale spots on the funnel rim — not eyes, but they look.
    for dx in (-3.4, 0.2, 3.0):
        s.add(ellipse(R, 18 + dx, 19.4, 0.9, 0.7), elevation=0.8, accent=True)
    # Silt packed into the folds.
    s.add(polygon(R, [(12, 23), (20, 22), (19, 25), (13, 25.5)]), elevation=0.5)
    return CreatureArt(s, pal.build(["Verdant", "Tide"], "silt", "none"), "none", [],
                       stage=2, notes="stooped funnel, bowed stem (asymmetric)")


@creature("quagmire")
def quagmire() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # A HILL, not an animal: the widest silhouette in the roster, fully
    # horizontal. Gravity has won. No face anywhere.
    s.add(polygon(R, [(4, 52), (10, 40), (24, 33), (40, 32), (54, 38), (60, 52)]),
          elevation=0.4)
    s.add(ellipse(R, 32, 47, 27, 9), elevation=0.35)
    # The one asymmetric break in the profile: the collapsed stem's hump.
    s.add(ellipse(R, 21, 33.5, 7.0, 4.4), elevation=0.6)
    # Torn fringe along the lower edge.
    for fx in range(7, 58, 5):
        s.add(polygon(R, [(fx, 50), (fx + 2.4, 55.5), (fx + 4.4, 50)]), elevation=0.2)
    # STANDING POOLS on its back — reeds grow out of them.
    for px, py, pw in ((24, 37.5, 6.0), (41, 37.0, 5.0)):
        s.add(ellipse(R, px, py, pw, 2.2), elevation=0.52, accent=True)
        for rx in (-2.0, 0.6, 2.4):
            s.add(capsule(R, px + rx, py - 0.5, px + rx + 0.6, py - 6.5, 0.7, 0.3),
                  elevation=0.7)
    return CreatureArt(s, pal.build(["Verdant", "Tide"], "silt", "none"), "none", [],
                       stage=3, notes="wide low hill, no face, standing pools with reeds")


# =========================================================================
# L3 · Brinelet -> Sculkfin -> Maelkin   (Tide, Elongation)
# =========================================================================

@creature("brinelet")
def brinelet() -> CreatureArt:
    R = 32
    s = Sprite(R)
    plans.blob(s, R, cx=14, cy=18, width=6.4, height=5.4,
               lobes=[(-3.0, -0.8, 3.2, 2.8)])
    # Oversized tail fan.
    s.add(polygon(R, [(19, 17), (28, 11), (26, 18), (28, 25)]), elevation=0.3)
    # Visible gut through a translucent body.
    s.add(ellipse(R, 13.5, 19.5, 2.6, 1.6), elevation=0.55, accent=True)
    return CreatureArt(s, pal.build(["Tide"], "water", "instrument"), "instrument",
                       [Eye(11.0, 16.6, 1.4)], stage=1,
                       notes="round fry, oversized tail fan, flat ringed discs")


@creature("sculkfin")
def sculkfin() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Lengthening and flattening into a blade.
    s.add(polygon(R, [(4, 17), (14, 12.5), (24, 14), (29, 18), (23, 22), (12, 22.5)]),
          elevation=0.4)
    s.add(polygon(R, [(24, 15), (31, 10), (30, 18), (31, 25)]), elevation=0.28)
    # ONE flank barnacled solid — it turns better to the left.
    for bx, by in ((17, 20.4), (20, 20.8), (14, 20.0)):
        s.add(ellipse(R, bx, by, 1.5, 1.1), elevation=0.62, accent=True)
    return CreatureArt(s, pal.build(["Tide"], "silt", "instrument"), "instrument",
                       [Eye(8.2, 16.2, 1.3)], stage=2,
                       notes="lean blade body, one flank barnacled (asymmetric)")


@creature("maelkin")
def maelkin() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # SELF-CROSSING LOOP — nothing else in the roster crosses its own
    # silhouette. Head low at bottom-left, tail leaving frame top-right.
    plans.serpentine(
        s, R,
        points=[(13, 52), (24, 44), (38, 46), (47, 36), (40, 24), (26, 22),
                (18, 30), (26, 38), (42, 40), (56, 30), (62, 18)],
        thick_start=5.4, thick_end=1.6, head_r=6.2, crossing=True)
    # Wearing the drowned town: rope and timber fused into the dorsal ridge.
    for tx, ty, tl in ((30, 20.5, 7), (44, 27, 6), (22, 27, 5)):
        s.add(polygon(R, [(tx, ty), (tx + tl, ty - 1.6), (tx + tl, ty + 1.0), (tx, ty + 2.2)]),
              elevation=0.78, accent=True)
    # Loose rope trailing free of the body.
    for rx, ry in ((18, 48), (34, 50)):
        s.add(capsule(R, rx, ry, rx - 6, ry + 8, 1.1, 0.5), elevation=0.2)
    # A MOORING CLEAT still fused to the jaw — off the harbour gate.
    s.add(polygon(R, [(7, 53), (12, 50.5), (13, 54), (8, 56)]), elevation=0.95, accent=True)
    return CreatureArt(
        s, pal.build(["Tide"], "silt", "instrument"), "instrument",
        # Four eyes in a descending row: two functional, two clouded.
        [Eye(12.0, 49.5, 1.5), Eye(15.4, 51.6, 1.2), Eye(17.6, 54.0, 0.9), Eye(19.2, 56.0, 0.8)],
        stage=3, notes="self-crossing serpentine loop, rope/timber ridge, jaw cleat")


# =========================================================================
# L4 · Fizzle -> Arclet -> Galvanox   (Spark, Fusion)
# =========================================================================

@creature("fizzle")
def fizzle() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Barely animal: a sphere of static on four stubby contacts.
    s.add(ellipse(R, 16, 17, 7.4, 7.0), elevation=0.5)
    for dx in (-4.4, -1.4, 1.6, 4.6):
        s.add(capsule(R, 16 + dx, 23, 16 + dx * 1.15, 26.5, 1.4, 1.1), elevation=0.25)
    # Light comes from the whole body — no eyes at all.
    s.add(ellipse(R, 16, 16.4, 3.6, 3.2), elevation=0.72, emissive=True)
    for ax, ay in ((10, 12), (22, 12.5), (11, 22)):
        s.add(ellipse(R, ax, ay, 1.1, 1.1), elevation=0.8, emissive=True)
    return CreatureArt(s, pal.build(["Spark"], "copper", "none"), "none", [],
                       stage=1, notes="static sphere, four contacts, whole-body glow")


@creature("arclet")
def arclet() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # The sphere has SPLIT into two lobes joined by a visible arc.
    plans.twin_fused(s, R, cx=16, cy=17, sep=11, body_w=5.2, body_h=5.0,
                     seam=False, mismatch=0.18)
    s.add(polygon(R, [(12, 15.6), (20, 15.0), (20, 17.4), (12, 18.0)]),
          elevation=0.85, emissive=True)
    for dx in (-8.0, -4.6, 4.2, 7.6):
        s.add(capsule(R, 16 + dx, 21.5, 16 + dx * 1.1, 26, 1.3, 1.0), elevation=0.22)
    # Ceramic insulator nubs at the joints.
    for dx in (-8.0, 7.6):
        s.add(ellipse(R, 16 + dx, 21.0, 1.5, 1.2), elevation=0.6, accent=True)
    return CreatureArt(s, pal.build(["Spark"], "copper", "ember"), "ember",
                       # One eye per lobe: two half-faces, neither complete.
                       [Eye(11.4, 15.4, 1.0), Eye(20.6, 16.0, 0.9)],
                       stage=2, notes="two lobes bridged by an arc, mismatched halves")


@creature("galvanox")
def galvanox() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # TWIN HOUNDS sharing one arc-spine. The black fill is a single wide mass
    # with a HOLE through its middle — the only creature with negative space
    # at its core.
    for sx, lift in ((-1, 0.0), (1, -0.05)):
        cx = 32 + sx * 14
        s.add(ellipse(R, cx, 34, 9.0, 5.6, rot=-0.08), elevation=0.45 + lift)
        s.add(ellipse(R, cx - sx * 8.5, 31, 4.6, 3.8), elevation=0.55 + lift)
        for lx, ly in ((-5.0, 39), (-1.6, 40), (2.2, 40), (5.6, 39)):
            s.add(capsule(R, cx + lx, ly, cx + lx * 1.1, ly + 13, 2.3, 1.8),
                  elevation=0.25 + lift)
        s.add(capsule(R, cx + sx * 9, 33, cx + sx * 17, 27, 2.0, 0.8), elevation=0.2)
    # THE ARC BRIDGE: shoulder to shoulder, and the gap beneath it is genuinely
    # open — carved out so the silhouette has a hole.
    s.add(polygon(R, [(20, 26), (44, 25), (44, 29.5), (20, 30.5)]),
          elevation=0.9, emissive=True)
    s.add(polygon(R, [(23, 33), (41, 33), (41, 44), (23, 44)]), subtract=True)
    # Copper stripped along the flanks; charge travels head to tail.
    for fx in (12, 20, 44, 52):
        s.add(polygon(R, [(fx, 36), (fx + 5, 35.4), (fx + 5, 36.8), (fx, 37.6)]),
              elevation=0.6, accent=True)
    return CreatureArt(
        s, pal.build(["Spark"], "copper", "instrument"), "instrument",
        # One lens per body, and they do not track together.
        [Eye(11.0, 30.0, 1.6), Eye(52.4, 31.8, 1.4)],
        stage=3, notes="twin hounds, shared arc bridge, hollow core (negative space)")


# =========================================================================
# L5 · Gloamkit -> Umbrafang -> Duskwarden   (Umbra, Unfurling)
# =========================================================================

@creature("gloamkit")
def gloamkit() -> CreatureArt:
    R = 32
    s = Sprite(R)
    plans.quadruped(s, R, cx=16, cy=19, body_w=7.4, body_h=4.8, head_dx=-6.4,
                    head_dy=-1.6, head_r=3.6, leg_len=4.0, leg_r=1.5,
                    tail_len=5.0, tail_rise=1.5)
    # Cold condensation beading along the back.
    for bx in (12, 15, 18):
        s.add(ellipse(R, bx, 14.6, 0.8, 0.6), elevation=0.7, accent=True)
    return CreatureArt(s, pal.build(["Umbra"], "soot", "void"), "void",
                       [Eye(8.6, 17.0, 1.1), Eye(11.2, 16.6, 0.9)],
                       stage=1, notes="small soft quadruped, two void holes")


@creature("umbrafang")
def umbrafang() -> CreatureArt:
    R = 32
    s = Sprite(R)
    plans.quadruped(s, R, cx=17, cy=19, body_w=7.8, body_h=4.4, head_dx=-7.4,
                    head_dy=0.4, head_r=3.4, leg_len=5.2, leg_r=1.5,
                    tail_len=5.5, tail_rise=0.5, stoop=0.28, shoulder=2.2)
    # A MANTLE opening at the shoulders like a collar — the unfurling begins,
    # and it opens asymmetrically.
    s.add(arc_band(R, 13.5, 15.0, 6.2, 2.4, 150, 335), elevation=0.72)
    return CreatureArt(s, pal.build(["Umbra"], "soot", "void"), "void",
                       [Eye(8.0, 19.0, 1.0), Eye(11.0, 18.4, 0.8), Eye(9.6, 21.4, 0.7)],
                       stage=2, notes="stooped, shoulder mantle opening off-axis")


@creature("duskwarden")
def duskwarden() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # The mantle has UNFURLED into a broad ragged aperture framing the body.
    # Black fill reads as a tall arch with a small quadruped inside it — the
    # creature is the SMALLER part of its own silhouette.
    plans.aperture(s, R, cx=32, cy=30, outer_r=23, thickness=6.0,
                   gap_from=118, gap_to=62)
    # Frayed outer edge, uneven.
    for ang in range(0, 360, 24):
        import math
        rad = math.radians(ang)
        if 62 < ang < 118:
            continue
        ex, ey = 32 + math.cos(rad) * 26, 30 + math.sin(rad) * 26
        s.add(ellipse(R, ex, ey, 2.6, 2.0), elevation=0.5)
    # The small body standing inside the arch.
    plans.quadruped(s, R, cx=32, cy=40, body_w=7.4, body_h=4.2, head_dx=-6.6,
                    head_dy=0.6, head_r=3.4, leg_len=5.0, leg_r=1.6,
                    tail_len=4.0, tail_rise=0.0, elev=0.75)
    return CreatureArt(
        s, pal.build(["Umbra"], "soot", "void"), "void",
        # Seven voids around the INNER RIM, not on the face. The face has none.
        [Eye(15.0, 24.0, 1.5), Eye(18.5, 15.5, 1.3), Eye(27.0, 11.0, 1.4),
         Eye(38.5, 11.5, 1.3), Eye(46.5, 16.5, 1.4), Eye(49.5, 25.5, 1.3),
         Eye(46.0, 34.5, 1.2)],
        stage=3, notes="unfurled aperture frames a small body; 7 voids on the rim")


# =========================================================================
# L6 · Thornbud -> Bramblehorn -> Verdethorn   (Verdant, Accretion)
# =========================================================================

@creature("thornbud")
def thornbud() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A compact fist of thorn, WIDER than tall, on a short stalk.
    s.add(ellipse(R, 16, 20, 7.2, 5.4), elevation=0.5)
    s.add(capsule(R, 16, 25.5, 16, 28, 2.0, 2.6), elevation=0.35)
    for ang, length in ((-120, 4.2), (-95, 5.0), (-65, 4.4), (-40, 3.6), (-150, 3.4)):
        import math
        rad = math.radians(ang)
        s.add(capsule(R, 16 + math.cos(rad) * 5, 20 + math.sin(rad) * 4,
                      16 + math.cos(rad) * (5 + length), 20 + math.sin(rad) * (4 + length),
                      1.2, 0.4), elevation=0.62)
    return CreatureArt(s, pal.build(["Verdant"], "root", "none"), "none", [],
                       stage=1, notes="wide thorn fist on a short stalk")


@creature("bramblehorn")
def bramblehorn() -> CreatureArt:
    R = 32
    s = Sprite(R)
    plans.quadruped(s, R, cx=17, cy=19, body_w=8.0, body_h=5.0, head_dx=-7.0,
                    head_dy=-0.4, head_r=3.6, leg_len=4.6, leg_r=1.8,
                    tail_len=3.0, tail_rise=0.5, shoulder=1.6)
    # Two thornwood horns sweeping back — one visibly LONGER, and it has grown
    # into its own shoulder and anchored there (the cost).
    s.add(capsule(R, 11.0, 15.0, 20.5, 11.0, 1.5, 0.6), elevation=0.8)
    s.add(capsule(R, 11.4, 16.6, 17.0, 14.6, 1.3, 0.6), elevation=0.7)
    s.add(ellipse(R, 20.0, 11.6, 1.6, 1.2), elevation=0.85, accent=True)
    # Fresh pale growth at the tips.
    s.add(ellipse(R, 21.2, 10.6, 1.0, 0.8), elevation=0.9, accent=True)
    return CreatureArt(s, pal.build(["Verdant"], "root", "slit"), "slit",
                       [Eye(9.4, 18.2, 1.0)], stage=2,
                       notes="ram build, one horn longer and fused to the shoulder")


@creature("verdethorn")
def verdethorn() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # A quadruped almost entirely OVERGROWN — the animal is a trellis and the
    # thicket is the creature. The horns have met overhead and FUSED into a
    # closed loop, so the read is "a quadruped carrying a wreath larger than
    # itself".
    plans.quadruped(s, R, cx=32, cy=42, body_w=15.0, body_h=8.0, head_dx=-13.0,
                    head_dy=1.0, head_r=6.0, leg_len=9.0, leg_r=3.0,
                    tail_len=5.0, tail_rise=0.0, shoulder=3.0, elev=0.42)
    # THE WREATH: a closed loop overhead, wider than the body.
    s.add(arc_band(R, 30, 20, 17, 4.6, 0, 359.9), elevation=0.8)
    s.add(capsule(R, 20, 33, 16, 24, 3.0, 2.2), elevation=0.7)
    s.add(capsule(R, 42, 34, 45, 25, 2.8, 2.0), elevation=0.68)
    # Overgrowth on the body itself.
    for gx, gy, gw in ((24, 34, 6), (36, 33, 5), (30, 37, 5), (44, 39, 4)):
        s.add(ellipse(R, gx, gy, gw, gw * 0.7), elevation=0.6, accent=True)
    # Seed-cases in the wreath (emissive at night per design/01).
    for ang in range(0, 360, 45):
        import math
        rad = math.radians(ang)
        s.add(ellipse(R, 30 + math.cos(rad) * 17, 20 + math.sin(rad) * 17, 1.6, 1.4),
              elevation=0.9, emissive=True)
    # ONE HIND LEG IS ROOTED — trailing root-fine tendrils.
    for tx in (44, 47, 50):
        s.add(capsule(R, tx, 51, tx + 1.5, 58, 0.8, 0.3), elevation=0.2)
    return CreatureArt(s, pal.build(["Verdant"], "frond", "occluded"), "occluded",
                       [Eye(18.0, 42.0, 1.8)], stage=3,
                       notes="overgrown trellis body under a closed fused wreath")


# =========================================================================
# L7 · Driftling -> Kitehawk -> Stormcrest   (Gale, Unfurling)
# =========================================================================

@creature("driftling")
def driftling() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A TUFT. Barely more than a seed-head; no visible wings at all.
    s.add(ellipse(R, 16, 19, 5.0, 4.6), elevation=0.5)
    for ang in range(0, 360, 30):
        import math
        rad = math.radians(ang)
        s.add(capsule(R, 16 + math.cos(rad) * 4, 19 + math.sin(rad) * 3.6,
                      16 + math.cos(rad) * 8.4, 19 + math.sin(rad) * 7.2,
                      1.0, 0.35), elevation=0.3)
    return CreatureArt(s, pal.build(["Gale"], "membrane", "compound"), "compound",
                       [Eye(14.2, 18.4, 1.0), Eye(17.8, 18.4, 1.0)],
                       stage=1, notes="seed-head tuft, no wings, translucent crown")


@creature("kitehawk")
def kitehawk() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A true KITE: a taut triangular membrane with a small body slung beneath.
    s.add(polygon(R, [(16, 5), (29, 18), (16, 15), (3, 18)]), elevation=0.45)
    s.add(ellipse(R, 16, 19.5, 3.6, 3.0), elevation=0.6)
    s.add(capsule(R, 16, 22, 16, 28, 1.2, 0.5), elevation=0.3)
    # Bone spars under the membrane.
    s.add(capsule(R, 16, 6, 4, 17.6, 0.8, 0.5), elevation=0.5)
    s.add(capsule(R, 16, 6, 28, 17.6, 0.8, 0.5), elevation=0.5)
    # THE MEMBRANE IS ALREADY TORN in two places, and will not heal.
    s.add(polygon(R, [(23, 13), (27, 17), (24, 17)]), subtract=True)
    s.add(polygon(R, [(25, 9), (27.5, 13), (25.5, 13)]), subtract=True)
    return CreatureArt(s, pal.build(["Gale"], "membrane", "compound"), "compound",
                       [Eye(14.6, 19.0, 1.1), Eye(17.6, 19.0, 1.0)],
                       stage=2, notes="taut kite membrane, two unhealed tears (asymmetric)")


@creature("stormcrest")
def stormcrest() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # A single enormous SWEPT SAIL filling the frame; the body is reduced to a
    # slender keel along the bottom. Black fill reads as a WING, not a bird.
    # Wildly asymmetric: left sail whole, right shredded to spars.
    s.add(polygon(R, [(30, 8), (8, 22), (4, 38), (22, 34), (31, 24)]), elevation=0.5)
    s.add(polygon(R, [(31, 9), (52, 20), (60, 34), (40, 31), (32, 23)]), elevation=0.42)
    # Shred the RIGHT sail to spars and streamers.
    for i, gx in enumerate((38, 44, 50, 55)):
        s.add(polygon(R, [(gx, 20 + i), (gx + 3.2, 24 + i), (gx + 1.4, 31 + i),
                          (gx - 1.4, 26 + i)]), subtract=True)
    for sx, sy in ((58, 33), (54, 36), (49, 38)):
        s.add(capsule(R, sx, sy, sx + 5, sy + 4, 0.9, 0.35), elevation=0.25)
    # Keel body along the bottom edge.
    s.add(capsule(R, 22, 44, 44, 47, 3.4, 2.0), elevation=0.65)
    s.add(ellipse(R, 19, 43, 5.0, 4.0), elevation=0.7)
    # Static built up along the tear edges.
    for ex, ey in ((40, 24), (46, 27), (52, 30)):
        s.add(ellipse(R, ex, ey, 1.4, 1.1), elevation=0.85, emissive=True)
    return CreatureArt(
        s, pal.build(["Gale"], "membrane", "compound"), "compound",
        # Compound eyes only on the INTACT side.
        [Eye(16.4, 42.0, 1.6), Eye(20.0, 40.6, 1.3)],
        stage=3, notes="one vast swept sail; left whole, right shredded to spars")
