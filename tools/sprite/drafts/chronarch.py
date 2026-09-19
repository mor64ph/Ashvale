"""CHRONARCH — five body plans for the apex of the time apparatus. Memory, 64px.

Working name only; the five naming candidates are argued in the report, not
here. Nothing in this module is registered with `@creature`, so the shipped
roster stays at 100 and `python -m tools.sprite.build --check` never sees it.

THE BRIEF, restated as constraints these five are checked against:

  * Memory, pure, 64x64. Corium's 128 is the documented single exception
    (design/00 s7), so scale cannot carry any of this.
  * Not a dragon, not a clock, not an hourglass. No radial dial, no waisted
    twin-lobe, no wings above a serpent neck — those three reads are checked
    against by eye on the contact sheet's black-fill row.
  * INEVITABLE, not powerful. Elari's family is quiet: a moth-wisp that says
    "we've done this before". Nothing here rears, roars, spreads or threatens.
    Every one of the five is in a posture it has already been in for a long
    time — loaded, cut, carrying, walking, or looking backward.
  * design/00 s2 q3: a cost, visible. Each design gives up a specific thing.
  * design/00 s3.2: asymmetry. All five are asymmetric on purpose even though
    a standalone elite ships as stage 1 (elari/monolith/verdania all do) and
    would not be checked.

WHAT DISTINGUISHES THEM IS TOPOLOGY, NOT PROPORTION — validate.py normalises to
a 32x32 grid before measuring IoU, so "same shape, different size" is the same
shape. The five differ by: an interior void containing a solid (nested), a
comb of unequal teeth (gait), a stepped cantilever (strata), two masses joined
by one filament across a missing band (shear), and a closed loop with a large
enclosed hole (backwatcher).

Measured against the shipped roster with validate.check_roster_uniqueness's
own comparison, worst case per design (the bar is 0.86):

    nested      0.67 magmalet      gait         0.62 puddlepup
    strata      0.60 ashreign      shear        0.62 ampchit
    backwatcher 0.58 gravelkin     worst pair among the five: 0.47

ELARI'S TWO PLANTED SECRETS (design/05 s5) ARE NOT TOUCHED. The six-winged
half-beat shadow and the shared note with Corium stay locked. `nested` and
`gait` rhyme with phase — a thing present at more than one moment at once —
without stating a mechanism, and neither is a shadow and neither makes a sound.

ONE THING IN THE BRIEF IS NOT TRUE OF THE BUILD. Chronarch is described as the
only pure-Memory creature on the roster. game/data/species.json already carries
eight: echoling, mnemoth, reveriekit, orasovran, wistnib, mnemomaw,
solacecolossus and reveriewarden. Pure Memory is the type's normal state, not a
reserved slot, so none of these five leans on being the undiluted form; they
lean on being the only Memory creature that is not made of glass panels and
lenses. Four of the eight are (mnemoth, orasovran, solacecolossus, reveriekit),
which is the real family resemblance worth breaking from.
"""
from __future__ import annotations

import math

from .. import palette as pal
from ..canvas import Sprite, capsule, ellipse, polygon
from ..creature import CreatureArt, Eye
from ..draft import draft

R = 64


# ===========================================================================
# 1 · NESTED — the one that argues phase with negative space
# ===========================================================================
#
# One outline, drawn at three scales: solid at full size, carved OUT of itself
# at half, and solid again inside that void at a third. Black fill is a mass,
# a hole shaped like the mass, and the mass again inside the hole.
#
# Every other creature in the roster is one thing. Duskwarden comes closest —
# "the creature is the smaller part of its own silhouette" — but that is a
# mantle framing a body, two different shapes. This is one shape at three
# depths, which is the only way I found to put repetition in a static fill
# without drawing a strip of frames.

#: The signature outline in unit space, centred on (0, 0). A standing mass
#: facing left, deliberately down to EIGHT vertices: a steep front, a peaked
#: crown, one long straight back, and a deep notch between the feet. The
#: eleven-vertex version of this read fine at full size and turned to porridge
#: at 0.29, and the whole design depends on the smallest copy being legible.
_HUNCH = [(-14, 18), (-16, -2), (-8, -22), (4, -25), (9, -12),
          (16, 14), (6, 19), (-3, 14)]
#: The brow plate, jutting forward over where a face would be.
_PLATE = [(-23, -10), (-13, -16), (-10, -8), (-19, -4)]


def _hunch(cx: float, cy: float, k: float, pts=_HUNCH):
    return polygon(R, [(cx + x * k, cy + y * k) for x, y in pts])


@draft("chronarch", "it is present at three scales at once, and only the smallest one has eyes")
def nested() -> CreatureArt:
    s = Sprite(R)

    # --- the outermost, and the oldest -----------------------------------
    s.add(_hunch(30, 34, 1.00), elevation=0.45)
    s.add(_hunch(30, 34, 1.00, _PLATE), elevation=0.52)
    # Annealing dashes across the back — the glass material read, kept to two
    # short marks. At 64px a Memory accent is very nearly white: a continuous
    # line down the back splits the body in two, and a round one reads as a
    # mouth. Both were tried; this is what is left.
    for ax, ay in ((36.5, 24.0), (40.5, 32.5)):
        s.add(polygon(R, [(ax, ay), (ax + 2.4, ay + 4.6), (ax + 1.2, ay + 5.0), (ax - 1.2, ay + 0.4)]),
              elevation=0.50, accent=True)

    # THE COST: the brow plate is snapped off at the tip. The outer form has
    # been in the world longest and it is the only one carrying damage.
    s.add(polygon(R, [(5, 22), (11, 24.5), (9, 29), (4, 27)]), subtract=True)

    # --- the void, carved in the SAME outline -----------------------------
    # High in the body and slightly forward, not centred, so the outer form
    # keeps its crown, its brow plate and both feet and still reads as an
    # animal rather than a ring. The hole edge is left to the renderer: a
    # painted rim at this scale goes to flat white and eats both smaller
    # copies, which I tried and which cost the design its whole argument.
    s.add(_hunch(28, 32, 0.48), subtract=True)
    s.add(_hunch(28, 32, 0.48, _PLATE), subtract=True)

    # --- the innermost, standing in the gap it left -----------------------
    s.add(_hunch(27.8, 32, 0.31), elevation=0.72)
    s.add(_hunch(27.8, 32, 0.31, _PLATE), elevation=0.74)
    s.add(ellipse(R, 27.6, 33.8, 1.1, 1.0), elevation=0.80, emissive=True)

    return CreatureArt(
        s, pal.build(["Memory"], "glass", "instrument"), "instrument",
        # The only eyes on the whole creature are on the copy you have to lean
        # in to find. Nothing at full scale is looking at you.
        [Eye(25.3, 27.7, 0.9)],
        stage=3,
        notes=("one outline at 1.0 / 0.50 hole / 0.30 solid — mass, void shaped "
               "like the mass, mass again. Eyes on the innermost only; the "
               "outer form's forward plate is snapped off. Renderer features: "
               "emissive core + palette cycling on the rim index, so the ring "
               "drifts inward and the three copies never agree on a phase."))


# ===========================================================================
# 2 · GAIT — one step, shown all the way through, at once
# ===========================================================================
#
# A long low beam on many legs, where every leg is at a different point in the
# SAME stride. The leg row is therefore a travelling wave frozen in the fill,
# and the black silhouette is a bar over a comb of unequal teeth. Nothing else
# in the roster has a periodic edge; basaltus's columns are the nearest and
# they are seven fat prisms rising off a solid base, not thirty thin ones
# hanging off one.

@draft("chronarch", "you are not watching it walk, you are watching the fact that it will have walked")
def gait() -> CreatureArt:
    s = Sprite(R)

    # --- the beam ---------------------------------------------------------
    # Shallow, tapering, and very nearly level: a body with no posture at all,
    # so the legs carry the whole reading.
    s.add(polygon(R, [(3, 20.5), (57, 18.0), (59, 25.0), (5, 28.5)]), elevation=0.50)
    s.add(ellipse(R, 18, 23.5, 11.0, 5.4, rot=-0.045), elevation=0.56)
    # A blunt prow, hanging BELOW the body line, with no face on it. It is the
    # leading end only because it is the end that is further along.
    s.add(polygon(R, [(1.5, 21), (10, 20.5), (12, 32), (4.5, 30.5)]), elevation=0.44)
    s.add(polygon(R, [(3.5, 25.5), (9.5, 25.0), (9.8, 26.6), (3.8, 27.2)]),
          elevation=0.47, accent=True)

    # --- the wave ---------------------------------------------------------
    # phase advances a fixed amount per leg, so lift and reach are one cycle
    # sampled at eleven points. Read left to right it is a stride; read as a
    # shape it is a sawtooth nothing in the roster shares.
    for i in range(11):
        lx = 9.0 + i * 3.4
        phase = i * 0.78
        lift = (1.0 + math.cos(phase)) * 0.5          # 1 == fully raised
        reach = math.sin(phase) * 5.0
        hip_y = 25.0 + (lx - 3.0) * 0.045
        foot_y = 52.0 - 15.0 * lift
        knee_x = lx - reach * 0.35
        knee_y = (hip_y + foot_y) * 0.5
        s.add(capsule(R, lx, hip_y, knee_x, knee_y, 1.6, 1.15), elevation=0.30 - i * 0.004)
        s.add(capsule(R, knee_x, knee_y, lx + reach, foot_y, 1.15, 0.8),
              elevation=0.26 - i * 0.004)
        if lift < 0.22:                                # planted: it has a foot
            s.add(polygon(R, [(lx + reach - 2.2, foot_y - 0.6), (lx + reach + 2.4, foot_y - 1.0),
                              (lx + reach + 2.0, foot_y + 1.4), (lx + reach - 1.8, foot_y + 1.4)]),
                  elevation=0.22)
        if lift > 0.72:                                # raised: the toe shows
            s.add(ellipse(R, lx + reach, foot_y, 1.6, 1.2), elevation=0.36, accent=True)

    # THE COST: the last three legs fused into one dead column years ago. It
    # is out of phase with nothing — it never left the ground — and the
    # creature has been dragging it ever since. Also the only asymmetry.
    s.add(capsule(R, 48, 25, 49.5, 52, 3.4, 4.2), elevation=0.34)
    s.add(polygon(R, [(44, 51), (55, 50.5), (56, 55), (43.5, 55.5)]), elevation=0.30)
    s.add(capsule(R, 53, 24, 55, 46, 1.5, 1.0), elevation=0.28)   # a stub of the third

    # Light in the seam the wave runs along — dashed, not a continuous rib.
    for dx in (12, 24, 36):
        s.add(polygon(R, [(dx, 25.6), (dx + 5, 25.4), (dx + 5, 26.6), (dx, 26.9)]),
              elevation=0.62, emissive=True)

    return CreatureArt(
        s, pal.build(["Memory"], "rebar", "none"), "none", [],
        stage=3,
        notes=("one stride sampled across eleven legs; the leg row is a "
               "travelling wave held still. Faceless prow, trailing three legs "
               "fused into a dead column. Renderer features: palette cycling "
               "along the leg index so the wave appears to travel without a "
               "single frame of animation, plus mesh deform on the beam."))


# ===========================================================================
# 3 · STRATA — inevitability as a load already taken
# ===========================================================================
#
# An inverted stack: widest plate on top, each one under it smaller and set
# further right, cantilevered off a narrow core and standing on two mismatched
# legs it has no business supporting. Black fill is a stepped downward wedge
# with real gaps in it — a staircase on one flank and a near-vertical cliff on
# the other, which is the least organic outline of the five and the only one
# that reads as a thing that should already have fallen.

@draft("chronarch", "it is not holding time up, it is what time has settled onto")
def strata() -> CreatureArt:
    s = Sprite(R)

    # A narrow core runs the full height and the plates cantilever off it.
    # Without a core the top slab floats away as its own object; with the
    # plates merely touching, they fuse into a single wedge and the stack
    # disappears. Core plus real 1.2px gaps is what makes the black fill read
    # as strata rather than as one lump.
    s.add(polygon(R, [(30, 12), (38.5, 12), (38, 49), (30.5, 49)]), elevation=0.38)

    # Explicit rather than a formula: two plates deliberately buck the trend,
    # because a stack that steps by a constant amount reads as masonry and
    # this is supposed to have settled rather than been built. Plates 0-3 sit
    # low against their own pitch, closing the gap above the broken one — the
    # settling is in the coordinates, not in the notes.
    plates = [
        (30.0, 15.2, 17.0, 0.50),
        (31.5, 20.8, 14.2, 0.44),
        (30.8, 26.4, 13.0, 0.52),
        (33.0, 32.0, 10.2, 0.46),
        (32.2, 36.4, 9.6, 0.54),
        (34.6, 42.0, 6.8, 0.48),
        (34.0, 47.6, 5.4, 0.56),
    ]
    chips = ((0.0, 0.8), (1.4, 0.0), (0.0, 1.6), (1.0, 0.3), (0.0, 1.2), (1.3, 0.0), (0.5, 0.7))

    # --- the stack --------------------------------------------------------
    # Elevations ALTERNATE rather than climb: shade() only draws an occlusion
    # contour where the step is worth 12% of the sprite's whole elevation
    # range, and a monotonic 0.03 per plate is under it — a climbing stack
    # comes out with no seams at all.
    for i, (cx, cy, hw, elev) in enumerate(plates):
        a, b = chips[i]
        s.add(polygon(R, [(cx - hw + a, cy + 2.2), (cx - hw, cy - 2.2),
                          (cx + hw - b, cy - 2.5), (cx + hw, cy + 1.9)]), elevation=elev)
        # The underside lip of each overhang, catching light from below.
        s.add(polygon(R, [(cx - hw + a, cy + 1.5), (cx - hw + a + 4.5, cy + 1.3),
                          (cx - hw + a + 4.0, cy + 2.1), (cx - hw + a, cy + 2.3)]),
              elevation=elev - 0.04, accent=True)

    # --- the head, hung off the flank, below its own shelf ----------------
    # Not on top. The only face is underneath, out past the edge of the thing
    # it carries, in that thing's shadow, pointed at the ground.
    s.add(capsule(R, 21.0, 26.4, 16.5, 31.5, 2.1, 1.7), elevation=0.55)
    s.add(ellipse(R, 13.0, 34.0, 5.8, 4.7, rot=0.28), elevation=0.59)
    s.add(polygon(R, [(7.8, 35.6), (14.8, 37.2), (13.8, 39.6), (8.2, 38.0)]), elevation=0.57)

    # --- what it stands on ------------------------------------------------
    # One leg does all of it; the other withered because it never had to.
    s.add(capsule(R, 33.0, 49.0, 32.0, 57.0, 3.7, 3.1), elevation=0.34)
    s.add(polygon(R, [(27.5, 56.0), (37.5, 55.5), (38.5, 60.5), (27.0, 61.0)]), elevation=0.30)
    s.add(capsule(R, 38.0, 49.0, 39.6, 53.5, 1.5, 1.0), elevation=0.28)

    # THE COST: the fifth plate failed at the overhang and most of it is gone.
    # Carved open from the left edge rather than slotted through the middle —
    # a slot leaves the plate's own outer tip floating in the gaps, attached
    # to nothing, which is a fragment and not a fracture.
    s.add(polygon(R, [(20.5, 33.6), (26.5, 33.2), (26.8, 39.4), (20.8, 39.8)]), subtract=True)
    s.add(polygon(R, [(26.9, 34.6), (28.3, 34.4), (28.5, 38.4), (27.1, 38.6)]),
          elevation=0.70, emissive=True)

    return CreatureArt(
        s, pal.build(["Memory"], "shale", "instrument"), "instrument",
        # One lens, on the hanging head, aimed down.
        [Eye(11.2, 35.2, 1.8)],
        stage=3,
        notes=("inverted stepped stack — widest plate on top, cantilevered over "
               "two mismatched legs. Face hangs off the flank below its own "
               "shelf. One plate cracked through and the stack settled into the "
               "gap. Renderer features: rim lighting to separate seven "
               "near-parallel plates, plus emissive in the single crack."))


# ===========================================================================
# 4 · SHEAR — one body at two times, and you can see the difference from here
# ===========================================================================
#
# A standing form cut once, cleanly, all the way through, at the waist. The
# upper half sits five pixels right and three pixels up of where it belongs.
# Every part crossing the cut — torso, both arms — is displaced by exactly the
# same offset, which is what makes it read as one registration error rather
# than as an injury. One drawn filament of glass still joins the halves.
#
# The cut is not damage. Nothing about the edges is ragged.

_DX, _DY, _CUT = 5.0, 3.0, 34.0


@draft("chronarch", "it is not broken and it is not in two places, it is at two times")
def shear() -> CreatureArt:
    s = Sprite(R)

    # --- below the cut ----------------------------------------------------
    # Flat top edge at y = CUT, authored rather than carved, so the mating
    # face is exactly straight at both ends of the shear. Narrow hips under
    # wide shoulders: the proportions are wrong for a person on purpose.
    s.add(polygon(R, [(24, _CUT), (41, _CUT), (43.5, 43), (20, 43)]), elevation=0.48)
    s.add(capsule(R, 27, 41, 23, 56, 3.2, 2.6), elevation=0.34)
    s.add(capsule(R, 37, 41, 42, 56, 3.0, 2.4), elevation=0.30)
    for fx in (23, 42):
        s.add(polygon(R, [(fx - 3.6, 55), (fx + 3.4, 54.6), (fx + 3.0, 59), (fx - 3.4, 59.4)]),
              elevation=0.26)
    # The forelimb, below the cut. It reaches the ground; this walks on it.
    s.add(capsule(R, 19, _CUT, 16.5, 46, 2.1, 1.7), elevation=0.40)
    s.add(polygon(R, [(12.5, 45), (19.5, 44.4), (19.8, 48), (12.8, 48.6)]), elevation=0.36)

    # --- above the cut, displaced by exactly (_DX, -_DY) ------------------
    s.add(polygon(R, [(21 + _DX, _CUT - _DY), (44 + _DX, _CUT - _DY),
                      (42 + _DX, 20 - _DY), (36 + _DX, 13 - _DY),
                      (25 + _DX, 14 - _DY), (20 + _DX, 23 - _DY)]), elevation=0.50)
    # A long low head-plate jutting forward and down off the shoulder mass —
    # not a skull on a neck. Nothing about this is upright-bipedal.
    s.add(polygon(R, [(13 + _DX, 20 - _DY), (26 + _DX, 15 - _DY),
                      (28 + _DX, 22 - _DY), (16 + _DX, 26 - _DY)]), elevation=0.54)
    s.add(ellipse(R, 28 + _DX, 17 - _DY, 4.8, 4.2, rot=-0.12), elevation=0.58)
    s.add(capsule(R, 24 + _DX, 24 - _DY, 19 + _DX, _CUT - _DY, 2.4, 2.1), elevation=0.42)
    # THE COST: the other forelimb ends at the elbow and always did.
    s.add(capsule(R, 42 + _DX, 23 - _DY, 47 + _DX, 31 - _DY, 2.3, 1.9), elevation=0.38)

    # One filament of glass drawn out across the missing band. It is the only
    # thing still joining the two halves and it is a pixel and a half wide.
    s.add(capsule(R, 41, _CUT, 46, _CUT - _DY, 0.9, 0.7), elevation=0.44, accent=True)

    # The two cut faces, lit. The whole design is these two bars: the upper one
    # sits five right and three up of the lower, and they are the same edge.
    s.add(polygon(R, [(21 + _DX, _CUT - _DY - 1.2), (44 + _DX, _CUT - _DY - 1.2),
                      (44 + _DX, _CUT - _DY), (21 + _DX, _CUT - _DY)]),
          elevation=0.66, emissive=True)
    s.add(polygon(R, [(24, _CUT), (41, _CUT), (41, _CUT + 1.2), (24, _CUT + 1.2)]),
          elevation=0.64, emissive=True)

    # An empty socket where the second eye is not. Carved last, so it is a
    # genuine hole through the skull rather than a dark patch painted on it.
    s.add(ellipse(R, 34.4, 13.2, 1.8, 1.7), subtract=True)

    return CreatureArt(
        s, pal.build(["Memory"], "quartz", "occluded"), "occluded",
        # One eye, crusted shut. The other socket is a hole in the silhouette.
        [Eye(28.2, 14.6, 1.7)],
        stage=3,
        notes=("one body cut once at the waist; everything above the cut is "
               "offset by exactly (+5, -3) and the missing band is never "
               "returned. Both arms are cut by the same offset. A single glass "
               "filament joins the halves. Renderer features: chromatic-offset "
               "shader on the upper half only, plus emissive on the two cut "
               "faces — the halves must not share a colour register."))


# ===========================================================================
# 5 · BACKWATCHER — the front of it has no face and never needed one
# ===========================================================================
#
# A heavy low crouch with its neck arced all the way back over its own spine,
# so the head hangs behind the haunch looking at the ground it has crossed.
# The neck, back and head close a loop, so the black fill carries one large
# enclosed void — and that void is at the BACK of the creature, which is where
# nothing in this roster puts one.
#
# Where the head should be there is a healed socket. It is the plainest, most
# animal design of the five, and the argument it makes is the bluntest.

@draft("chronarch", "it faces backward because that is the only direction with anything in it")
def backwatcher() -> CreatureArt:
    s = Sprite(R)

    # --- the crouch -------------------------------------------------------
    # A FLAT-BACKED slab of a body, not a barrel: the top edge is a straight
    # line, which is what stops the four-legged read sliding into "dog".
    s.add(polygon(R, [(10, 33), (41, 30.5), (45, 40), (40, 46), (13, 45)]), elevation=0.46)
    s.add(ellipse(R, 38, 40, 7.8, 7.2), elevation=0.44)                 # the haunch
    s.add(polygon(R, [(8, 32.5), (15, 31), (17, 41.5), (9.5, 43)]), elevation=0.42)

    # Folded limbs, tucked under. Nothing is braced; it is resting, and it has
    # been resting for a while.
    s.add(capsule(R, 15, 44, 13.5, 51, 2.6, 2.2), elevation=0.28)
    s.add(capsule(R, 22, 45, 20.5, 52, 2.4, 2.0), elevation=0.24)
    s.add(capsule(R, 29, 45, 30, 52, 2.4, 2.0), elevation=0.22)
    # THE COST, part one: the near hind leg fused straight where the other
    # three are folded. It has not bent in a long time.
    s.add(capsule(R, 38, 45, 41, 54, 3.2, 2.8), elevation=0.32)
    for fx, fy in ((13.5, 51), (20.5, 52), (30, 52), (41, 54)):
        s.add(ellipse(R, fx, fy + 1.4, 3.0, 1.7), elevation=0.20)

    # --- the neck, arced back over the spine ------------------------------
    # Deliberately NOT circular. A circular arc reads as a handle; this rises
    # steeply, runs nearly flat across the top, then drops down past the haunch
    # so the head hangs BELOW the body line at the back.
    s.add(capsule(R, 32, 31, 37, 18, 3.8, 2.6), elevation=0.52)
    s.add(capsule(R, 37, 18, 51, 14, 2.6, 2.2), elevation=0.54)
    s.add(capsule(R, 51, 14, 57, 25, 2.2, 2.4), elevation=0.52)
    s.add(capsule(R, 57, 25, 51, 39, 2.4, 3.0), elevation=0.50)
    s.add(ellipse(R, 48, 46, 6.2, 4.6, rot=-0.34), elevation=0.60)
    s.add(polygon(R, [(42.5, 45.5), (51, 48), (49, 52.5), (42, 50)]), elevation=0.56)  # jaw

    # Chromatic doubling along the outside of the arc — the Memory material
    # read (design/00 s6), kept on the neck so it does not fill the void.
    for ax, ay in ((35.2, 22.0), (43.0, 16.2), (53.0, 16.5), (56.4, 28.0)):
        s.add(ellipse(R, ax, ay, 1.5, 1.1), elevation=0.64, accent=True)

    # The throat, lit: the one warm thing on it, and it points backward too.
    s.add(polygon(R, [(49.5, 40.5), (53.5, 39.5), (54, 42.5), (50, 43.6)]),
          elevation=0.70, emissive=True)

    # THE COST, part two: a cauterised socket at the prow where a forward head
    # used to attach. Ringed, then holed, so the silhouette shows the absence.
    s.add(ellipse(R, 10.5, 36.5, 2.8, 2.5), elevation=0.50, accent=True)
    s.add(ellipse(R, 10.2, 36.5, 1.3, 1.2), subtract=True)

    return CreatureArt(
        s, pal.build(["Memory"], "membrane", "instrument"), "instrument",
        # Two lenses, both on the reversed head, both aimed the way it came.
        [Eye(46.6, 45.2, 1.7), Eye(50.4, 46.6, 1.5)],
        stage=3,
        notes=("crouched, neck arced back over the spine, head hanging behind "
               "the haunch; the loop encloses a large void at the REAR of the "
               "silhouette. No face at the front at all — a healed socket where "
               "one attached. One hind leg fused straight. Renderer features: "
               "heat-shimmer/refraction hook on the enclosed void so the "
               "background inside it lags, plus emissive throat."))
