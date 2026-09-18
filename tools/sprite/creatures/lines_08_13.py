"""L8-L13 — six of the thirteen lines that were fully template-generated.

These had the worst legacy art: identical shape across all three stages AND, in
several cases, dex text duplicated verbatim between a creature and its own
evolution. Arcs per design/01.
"""
from __future__ import annotations

import math

from .. import palette as pal
from .. import plans
from ..canvas import Sprite, arc_band, capsule, column, ellipse, polygon
from ..creature import CreatureArt, Eye, creature


# =========================================================================
# L8 · Bognib -> Bogjaw -> Reefreign   (Tide, Accretion)
# =========================================================================

@creature("bognib")
def bognib() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A pebble with a mouth-line. The MOUTH IS A GAP in the outline, not a
    # drawn line: without that notch this silhouette normalises to the same
    # humped mass as the Stone mounds and the uniqueness check rejects it.
    s.add(polygon(R, [(7, 25), (9, 16), (16, 12), (23, 16), (26, 25)]), elevation=0.45)
    s.add(polygon(R, [(2, 21), (10, 20), (10, 24), (2, 25)]), elevation=0.5)  # jutting lip
    s.add(polygon(R, [(1, 22.2), (11, 21.4), (11, 23.0), (1, 23.8)]), subtract=True)
    s.add(ellipse(R, 17, 16, 3.0, 1.0), elevation=0.7, accent=True)   # single barnacle
    return CreatureArt(s, pal.build(["Tide"], "silt", "none"), "none", [],
                       stage=1, notes="humped pebble, mouth-line, one barnacle")


@creature("bogjaw")
def bogjaw() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # The hump has hardened into a CARRIED SHELL; the jaw extends past it.
    s.add(polygon(R, [(6, 25), (8, 14), (17, 10), (25, 15), (26, 25)]), elevation=0.42)
    s.add(polygon(R, [(3, 22), (12, 20), (13, 25), (4, 26)]), elevation=0.62)  # jaw forward
    # Barnacle crust thickening asymmetrically to ONE side — it lists left.
    for bx, by, br in ((9, 16, 2.0), (7, 19, 1.7), (11, 13, 1.4)):
        s.add(ellipse(R, bx, by, br, br * 0.8), elevation=0.72, accent=True)
    return CreatureArt(s, pal.build(["Tide"], "silt", "instrument"), "instrument",
                       # Eyes set into the SHELL RIM, not the head.
                       [Eye(18.0, 12.4, 1.1), Eye(22.0, 14.6, 0.9)],
                       stage=2, notes="carried shell, jaw past it, left-heavy crust")


@creature("reefreign")
def reefreign() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # A TOWERING, TOP-HEAVY crag of accreted reef on a body far too small for
    # it. Black fill reads as a listing tower; the lean is severe enough to
    # look precarious, and that instability IS the design.
    s.add(polygon(R, [(18, 50), (14, 32), (20, 14), (34, 6), (46, 12),
                      (44, 30), (40, 50)]), elevation=0.45)
    # Embedded drowned masonry — actual brick courses in the reef mass.
    for by in (18, 26, 34):
        s.add(polygon(R, [(22, by), (40, by - 2.0), (40, by + 1.0), (22, by + 3.0)]),
              elevation=0.62, accent=True)
    # Coral lumps, irregular.
    for cx, cy, cr in ((22, 12, 3.4), (38, 9, 3.0), (44, 20, 2.6), (17, 24, 2.8),
                       (42, 38, 2.4), (20, 40, 2.2)):
        s.add(ellipse(R, cx, cy, cr, cr * 0.85), elevation=0.7)
    # The body underneath, much too small.
    s.add(ellipse(R, 30, 52, 9.0, 4.6), elevation=0.35)
    for lx in (23, 28, 34, 38):
        s.add(capsule(R, lx, 54, lx + 1, 59, 1.8, 1.4), elevation=0.2)
    # THE CLEAN CHANNEL: one thread of clear water through the mass, pouring
    # from a low aperture. In a poisoned world it is the only clean thing here.
    s.add(capsule(R, 32, 12, 28, 46, 1.6, 2.2), elevation=0.8, emissive=True)
    s.add(ellipse(R, 27, 48, 2.6, 1.6), elevation=0.85, emissive=True)
    return CreatureArt(
        s, pal.build(["Tide"], "silt", "instrument"), "instrument",
        # A scattered constellation across the reef face; none where a head is.
        [Eye(24.0, 20.0, 1.4), Eye(36.0, 16.0, 1.2), Eye(41.0, 28.0, 1.3),
         Eye(19.0, 33.0, 1.1), Eye(37.0, 42.0, 1.0)],
        stage=3, notes="listing reef tower, embedded masonry, one clean channel")


# =========================================================================
# L9 · Pyrechit -> Ashfang -> Ashguard   (Ember, Collapse)
# =========================================================================

@creature("pyrechit")
def pyrechit() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Small upright biped, arms too long, on the balls of its feet.
    s.add(ellipse(R, 16, 17, 4.6, 6.0), elevation=0.5)
    s.add(ellipse(R, 16, 10.5, 3.4, 3.0), elevation=0.6)
    for sx in (-1, 1):
        s.add(capsule(R, 16 + sx * 4.2, 13, 16 + sx * 7.0, 24, 1.5, 1.1), elevation=0.35)
        s.add(capsule(R, 16 + sx * 2.4, 22, 16 + sx * 3.0, 28, 1.7, 1.3), elevation=0.25)
    # Ash-crust UNBROKEN at this stage: wardens read its glow to judge distance.
    s.add(ellipse(R, 16, 16.4, 2.0, 2.6), elevation=0.7, accent=True)
    return CreatureArt(s, pal.build(["Ember"], "ash", "slit"), "slit",
                       [Eye(14.6, 10.0, 0.9), Eye(17.4, 10.0, 0.9)],
                       stage=1, notes="upright biped, long arms, crust unbroken")


@creature("ashfang")
def ashfang() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Stooping forward, knuckle-down; the back has begun to PLATE OVER.
    s.add(ellipse(R, 16, 19, 7.0, 5.2, rot=-0.22), elevation=0.45)
    s.add(ellipse(R, 9.6, 20.6, 3.4, 2.8), elevation=0.5)
    for px, py, pw in ((13, 13.8, 3.2), (17, 13.0, 3.0), (21, 14.2, 2.6)):
        s.add(polygon(R, [(px - pw, py + 2.4), (px - pw * 0.4, py),
                          (px + pw * 0.5, py + 0.4), (px + pw, py + 2.6)]),
              elevation=0.72)
    # Knuckle-down forelimbs.
    s.add(capsule(R, 11, 22, 9.4, 27.5, 2.0, 1.7), elevation=0.3)
    s.add(capsule(R, 15, 23, 14.6, 27, 1.5, 1.2), elevation=0.22)
    for lx in (20, 23.5):
        s.add(capsule(R, lx, 23.5, lx + 0.6, 27, 1.6, 1.2), elevation=0.2)
    # White-hot cracks at the joints.
    for cx, cy in ((12, 17.6), (19, 17.0)):
        s.add(polygon(R, [(cx, cy), (cx + 3.4, cy - 0.5), (cx + 3.4, cy + 0.6), (cx, cy + 1.2)]),
              elevation=0.66, emissive=True)
    return CreatureArt(s, pal.build(["Ember"], "slag", "slit"), "slit",
                       # ONE eye crusted shut.
                       [Eye(7.6, 19.8, 1.0)], stage=2,
                       notes="permanent stoop, back plating over, one eye crusted")


@creature("ashguard")
def ashguard() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # FULLY COLLAPSED to a low broad bulwark — wider than tall, front-heavy,
    # forelimbs planted as buttresses. Black fill reads as fortification; the
    # head is not visible in profile at all.
    plans.bulwark(s, R, cx=32, base_y=54, width=52, height=26, elev=0.48,
                  buttress_r=4.4, head_sunk=2.0)
    # Overlapping heat-checked plate with rolled, thickened edges.
    for i, (py, pw) in enumerate(((34, 46), (40, 48), (46, 44))):
        s.add(polygon(R, [(32 - pw * 0.5, py), (32 + pw * 0.48, py - 1.6),
                          (32 + pw * 0.5, py + 2.6), (32 - pw * 0.5, py + 3.4)]),
              elevation=0.6 + i * 0.03)
    # THE WARM SIDE: one flank glows, the other is cold grey ash. It presents
    # the cold side outward and keeps the warm side for whatever shelters there.
    for gy in (36, 42, 48):
        s.add(polygon(R, [(40, gy), (54, gy - 1.0), (54, gy + 1.2), (40, gy + 2.2)]),
              elevation=0.72, emissive=True)
    s.add(polygon(R, [(8, 36), (20, 35), (20, 50), (8, 51)]), elevation=0.55)
    return CreatureArt(s, pal.build(["Ember"], "slag", "ember"), "ember",
                       # Visible only through a gap between plates.
                       [Eye(13.0, 43.0, 1.5)], stage=3,
                       notes="low bulwark, head hidden, one warm flank and one cold")


# =========================================================================
# L10 · Quartzmite -> Flintcrag -> Gravcrest   (Stone, Accretion)
# =========================================================================

@creature("quartzmite")
def quartzmite() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Small and compact, but with ONE disproportionately long quartz spur that
    # dominates the outline — that spur is what distinguishes it at thumbnail
    # size from every other Stone mass.
    plans.mound(s, R, cx=15, base_y=27, width=13, height=7, facets=2,
                spur_side=1, spurs=[])
    s.add(polygon(R, [(17.5, 21), (22.5, 4), (24.5, 21)]), elevation=0.85, accent=True)
    s.add(ellipse(R, 22.6, 8.0, 1.2, 2.0), elevation=0.9, emissive=True)
    return CreatureArt(s, pal.build(["Stone"], "shale", "none"), "none", [],
                       stage=1, notes="squat mound, one off-centre quartz spur")


@creature("flintcrag")
def flintcrag() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # SEATED: low and very wide, with a SERRATED ridge along one side only.
    # The serration is the distinguishing outline feature — a smooth mound
    # normalises to the same shape as its own pre-evolution.
    plans.mound(s, R, cx=16, base_y=28, width=25, height=8, facets=3,
                spur_side=1, spurs=[])
    for i, (sx, sh) in enumerate(((17, 5.0), (20, 7.5), (23, 6.0), (26, 3.5))):
        s.add(polygon(R, [(sx - 1.6, 22), (sx + 0.4, 22 - sh), (sx + 1.6, 22)]),
              elevation=0.8 + i * 0.01, accent=True)
    # A dark seam where a face would be.
    s.add(polygon(R, [(6, 23), (13, 22.4), (13, 23.8), (6, 24.4)]), elevation=0.75)
    return CreatureArt(s, pal.build(["Stone"], "shale", "none"), "none", [],
                       stage=2, notes="seated, spur ridge on the struck side only")


@creature("gravcrest")
def gravcrest() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # A wide FLAT-TOPPED mass crowned with an OFF-AXIS ring of quartz spurs
    # leaning to one side. Black fill reads as a mesa with a broken rim.
    # NO CURVE ANYWHERE on this creature — flat facets only, which makes it
    # unique in the roster.
    # UNDERCUT: the top is wider than the base, so the profile is an anvil /
    # mesa rather than the broad-based wedge Flintcrag is. That undercut is
    # what makes this topologically distinct from its own pre-evolution
    # instead of a scaled copy of it.
    s.add(polygon(R, [(4, 34), (14, 26), (48, 25), (60, 33), (52, 40), (12, 41)]),
          elevation=0.5)
    s.add(polygon(R, [(20, 40), (44, 39), (40, 56), (24, 57)]), elevation=0.42)
    s.add(polygon(R, [(16, 54), (48, 53), (50, 58), (14, 59)]), elevation=0.38)
    # The tilted crown, off-axis.
    for i, (sx, sh, sw) in enumerate(((18, 10, 2.4), (26, 15, 2.8), (34, 13, 2.6),
                                      (42, 9, 2.2), (50, 6, 1.9))):
        lean = 3.2 - i * 0.7
        s.add(polygon(R, [(sx - sw, 27), (sx + lean, 27 - sh), (sx + sw, 27)]),
              elevation=0.82, accent=True)
    # A DEEP SEAM across the front face, quartz light far inside.
    s.add(polygon(R, [(24, 46), (40, 45), (40, 47.4), (24, 48.6)]), elevation=0.7)
    s.add(polygon(R, [(27, 46.4), (36, 45.8), (36, 46.8), (27, 47.6)]),
          elevation=0.75, emissive=True)
    return CreatureArt(s, pal.build(["Stone"], "quartz", "none"), "none", [],
                       stage=3, notes="flat-faceted mesa, off-axis quartz crown, deep seam")


# =========================================================================
# L11 · Vanepip -> Pinionsnout -> Stratuscolossus   (Gale, Ascension)
# =========================================================================

@creature("vanepip")
def vanepip() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # GROUND-BOUND, six-legged, with folded vanes it clearly cannot yet use.
    s.add(ellipse(R, 16, 20, 6.4, 4.2), elevation=0.45)
    s.add(ellipse(R, 10.4, 19, 3.4, 2.8), elevation=0.55)
    for dx in (-4.0, 0.0, 4.0):
        for sx in (-1, 1):
            s.add(capsule(R, 16 + dx, 23, 16 + dx + sx * 3.0, 27, 1.0, 0.7), elevation=0.25)
    # Vanes folded flat along the back.
    s.add(polygon(R, [(14, 16.4), (24, 15.0), (23, 18.0), (14, 18.4)]), elevation=0.6)
    return CreatureArt(s, pal.build(["Gale"], "bone", "compound"), "compound",
                       [Eye(8.6, 18.2, 1.5)], stage=1,
                       notes="ground-bound hexapod, vanes folded and unusable")


@creature("pinionsnout")
def pinionsnout() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # HALF-LIFTED: front legs off the ground, vanes open and beating, abdomen
    # still hanging heavy. Its legs have atrophied — helpless on the ground.
    s.add(ellipse(R, 17, 19, 5.4, 3.8, rot=-0.2), elevation=0.45)
    s.add(ellipse(R, 21, 23, 4.4, 3.4), elevation=0.4)     # heavy abdomen
    s.add(ellipse(R, 11, 16.6, 3.2, 2.6), elevation=0.55)
    for sx, sp in ((-1, 10.5), (1, 9.0)):
        s.add(polygon(R, [(16, 17), (16 + sx * sp, 8), (16 + sx * sp * 0.8, 15),
                          (16, 19)]), elevation=0.3)
    for dx in (-2.0, 1.0, 4.0):
        s.add(capsule(R, 16 + dx, 24, 16 + dx - 1.6, 27.5, 0.8, 0.5), elevation=0.2)
    return CreatureArt(s, pal.build(["Gale"], "membrane", "compound"), "compound",
                       [Eye(9.0, 16.0, 1.4), Eye(11.6, 14.0, 0.8)],
                       stage=2, notes="half-lifted, vanes beating, atrophied legs")


@creature("stratuscolossus")
def stratuscolossus() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # UNTETHERED. A long slender spar carrying four stacked vane-pairs in a
    # descending column — black fill reads as a LADDER OF WINGS. The only
    # creature with no ground contact in any frame, and no legs at all.
    plans.stacked_vanes(s, R, cx=32, cy=10, spar_len=20, pairs=4, span=26,
                        gap=11, elev=0.45)
    # IT CARRIES ITS OWN WEATHER: a thin cloud layer between the vane-pairs.
    for i, cy in enumerate((17, 28, 39)):
        s.add(ellipse(R, 32 + (i % 2) * 3 - 1.5, cy, 20 - i * 2.0, 2.4),
              elevation=0.2, accent=True)
    return CreatureArt(
        s, pal.build(["Gale"], "membrane", "compound"), "compound",
        # Compound eyes FUSED into a continuous band across the spar's leading edge.
        [Eye(24.0, 10.0, 1.4), Eye(28.0, 10.2, 1.4), Eye(32.0, 10.4, 1.4),
         Eye(36.0, 10.6, 1.4), Eye(40.0, 10.8, 1.4)],
        stage=3, notes="ladder of four stacked vane-pairs, no ground contact, own cloud")


# =========================================================================
# L12 · Marshsprout -> Ripplehusk -> Kelpmane   (Tide, Fusion)
# =========================================================================

@creature("marshsprout")
def marshsprout() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # A short soft-bodied length with a frilled crown — one simple organism.
    s.add(capsule(R, 16, 27, 16, 14, 4.0, 3.2), elevation=0.45)
    for ang in range(-150, -20, 26):
        rad = math.radians(ang)
        s.add(capsule(R, 16, 13.5, 16 + math.cos(rad) * 6.5, 13.5 + math.sin(rad) * 5.0,
                      1.1, 0.4), elevation=0.6)
    # Holds visible clear water in the body cavity.
    s.add(ellipse(R, 16, 21, 2.0, 3.4), elevation=0.7, emissive=True)
    return CreatureArt(s, pal.build(["Tide"], "husk", "none"), "none", [],
                       stage=1, notes="soft stalk, frilled crown, cupped clear water")


@creature("ripplehusk")
def ripplehusk() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Longer, and the frill has become a ROW OF DISCRETE HUSKS along the back,
    # each faintly distinct. It is losing singularity.
    s.add(capsule(R, 8, 24, 26, 16, 3.6, 2.4), elevation=0.45)
    for i, (hx, hy) in enumerate(((10, 20), (14, 18.6), (18, 17.2), (22, 15.8))):
        r = 2.6 - i * 0.2
        s.add(ellipse(R, hx, hy, r, r * 0.9, rot=i * 0.3), elevation=0.62 + i * 0.02)
        s.add(ellipse(R, hx + 0.4, hy - 0.4, 0.7, 0.6), elevation=0.8, accent=True)
    return CreatureArt(s, pal.build(["Tide"], "husk", "none"), "none", [],
                       stage=2, notes="lengthening, frill becoming discrete husks")


@creature("kelpmane")
def kelpmane() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # A long VERTICAL RIBBON of linked husk-segments, each slightly different
    # in size and rotation, trailing a kelp mane from every joint. Black fill
    # reads as a CHAIN, not a body — you can see it is many things at
    # thumbnail size.
    plans.chain_segments(s, R,
                         path=[(32, 6), (28, 18), (36, 30), (30, 42), (34, 56)],
                         seg_r=6.0, count=11, mane=9.0, elev=0.45)
    return CreatureArt(
        s, pal.build(["Tide"], "husk", "none"), "none",
        # No collective face; each segment has a single pale spot — eleven of
        # them. Drawn as eyes so they read, but scattered along the chain.
        [], stage=3,
        notes="chain of 11 linked husk-segments, dense frond mane, no face")


# =========================================================================
# L13 · Wistnib -> Mnemomaw -> Solacecolossus   (Memory, Unfurling)
# =========================================================================

@creature("wistnib")
def wistnib() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # Small, CLOSED, six-legged.
    s.add(ellipse(R, 16, 18, 5.6, 5.0), elevation=0.5)
    s.add(polygon(R, [(11, 15), (21, 14.2), (20, 21), (12, 21.6)]), elevation=0.6)
    for dx in (-3.6, 0.0, 3.6):
        for sx in (-1, 1):
            s.add(capsule(R, 16 + dx, 22, 16 + dx + sx * 2.8, 26, 0.9, 0.6), elevation=0.25)
    return CreatureArt(s, pal.build(["Memory"], "glass", "compound"), "compound",
                       [Eye(13.4, 16.4, 1.2), Eye(18.6, 16.0, 1.2)],
                       stage=1, notes="closed glass carapace, out of register by a pixel")


@creature("mnemomaw")
def mnemomaw() -> CreatureArt:
    R = 32
    s = Sprite(R)
    # The carapace has begun to HINGE OPEN along the back, showing a hollow
    # interior brighter than the outside. It cannot close again.
    s.add(ellipse(R, 16, 20, 5.8, 4.6), elevation=0.45)
    s.add(polygon(R, [(10, 18), (16, 9), (17, 17)]), elevation=0.6)      # left panel up
    s.add(polygon(R, [(22, 17.4), (17, 8.4), (16.4, 17)]), elevation=0.58)
    s.add(polygon(R, [(13, 16), (19, 15.4), (18.4, 19), (13.6, 19.4)]),
          elevation=0.72, emissive=True)                                  # lit cavity
    for dx in (-3.2, 0.4, 3.6):
        s.add(capsule(R, 16 + dx, 24, 16 + dx - 1.2, 27.5, 0.9, 0.6), elevation=0.22)
    return CreatureArt(s, pal.build(["Memory"], "glass", "compound"), "compound",
                       [Eye(11.6, 19.4, 1.0), Eye(20.4, 19.0, 0.9)],
                       stage=2, notes="carapace hinged open, interior lit and exposed")


@creature("solacecolossus")
def solacecolossus() -> CreatureArt:
    R = 64
    s = Sprite(R)
    # FULLY UNFURLED into four hinged glass panels arranged like an opened
    # reliquary, the small original body suspended at the centre. Black fill
    # reads as an opened box / bloom of flat plates — GEOMETRIC, not organic.
    plans.opened_panels(s, R, cx=32, cy=31, core_r=6.0, panels=4,
                        panel_w=19, panel_h=23, spread=17, elev=0.48)
    # Each panel carries one large instrument lens, looking a different way.
    for px, py in ((16, 18), (48, 20), (49, 44), (15, 43)):
        s.add(ellipse(R, px, py, 3.4, 3.0), elevation=0.85, accent=True)
    # Emissive core lighting the panels from behind.
    s.add(ellipse(R, 32, 31, 4.0, 4.0), elevation=0.9, emissive=True)
    # Vestigial legs, tucked.
    for dx in (-4.0, 0.0, 4.0):
        s.add(capsule(R, 32 + dx, 36, 32 + dx - 1.4, 40, 1.1, 0.7), elevation=0.3)
    return CreatureArt(
        s, pal.build(["Memory"], "glass", "instrument"), "instrument",
        [Eye(16.0, 18.0, 1.8), Eye(48.0, 20.0, 1.6), Eye(49.0, 44.0, 1.6),
         Eye(15.0, 43.0, 1.5)],
        stage=3, notes="four opened glass panels around a lit core, geometric silhouette")
