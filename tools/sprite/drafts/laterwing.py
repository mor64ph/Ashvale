"""The second mythical — the thing casting Elari's shadow.  Memory/Umbra, 64x64.

Five candidate designs.  Nothing here is registered with `@creature`; none of
it is in `game/data/species.json`; the roster stays at exactly 100.

------------------------------------------------------------------------------
What this creature has to do
------------------------------------------------------------------------------

Elari (tools/sprite/creatures/standalones.py) is a four-winged moth-wisp, the
softest silhouette in the roster, with two gentle `instrument` eyes and a lit
thorax.  Her shadow has **six** wings and runs half a beat out of phase, from
the first frame, and nobody ever mentions it (design/03, design/05 s5).  This is
the thing that shadow belongs to.

The discipline, taken from the brief and worth restating because every design
below is measured against it:

  * **Rhyme, do not recolour.**  A design that is Elari in Umbra colours has
    made her literal and thrown the secret away.  The rhyme has to be carried by
    body plan, count and phase — never by palette.
  * **The six wings are the tell, not the answer.**  Only two of the five
    designs let you count six without working for it, and neither of those two
    is a moth.  A viewer who has seen Elari should come away wrong-footed, not
    informed.
  * **Do not explain her.**  No design states the loop.  Three of them are about
    offset, absence and return, which is as close as this should get.

------------------------------------------------------------------------------
Why Umbra at 64x64 is the hardest brief here
------------------------------------------------------------------------------

Umbra's material is soot (design/00 s6, s8): matte, light-absorbing, "edges that
fail to resolve".  palette.MATERIALS puts soot at value 0.05-0.55 with
saturation 0.45, so `light` lands within a few units of `base` and the whole
body is one flat value with a near-black outline.  There is no internal contrast
to draw with.  A solid mass therefore reads as a black blob at 64px and fails
roster uniqueness against every other dark creature in the game.

Two tools survive that, and every design below is built out of them:

  * **Negative space.**  `Part.subtract` carves genuine holes, and a hole reads
    at any value because it is background.  Drafts A, C, D and E each put a hole
    where a viewer expects mass.
  * **Emissive.**  canvas.emissive_map budgets glow across the body
    (canvas.BUDGET = 0.20): past a fifth of the silhouette lit, every lit pixel
    is dimmed to keep the total constant, so a wide glow is a *dim* glow.  The
    lit areas here are hairlines and rims — a few dozen pixels each — which is
    what buys them full strength.  validate.check_emissive_spread adds the
    roster-level rule: lighting everything is the same as lighting nothing, and
    the spread between dimmest and brightest is what makes the channel mean
    something.  So one of these five (B) carries **no emissive at all**, and the
    other four are deliberately spread across three materials rather than tuned
    to one brightness.

Materials vary by design and are argued in each docstring; the *type* palette is
identical across all five, because form is what is supposed to distinguish them
(palette.py's thesis) and five palettes on one shape would be the legacy mistake
wearing a new coat.

------------------------------------------------------------------------------
Name candidates
------------------------------------------------------------------------------

House naming is compound, weathered and plain-Germanic: Cindermouse, Marshmaw,
Duskwarden, Ferrotitan, Gravcrest.  No apostrophes, no Latin, nothing that
sounds like a spell.  None of the five collides with the 100 ids in
`game/data/species.json`, and no existing id ends in `-wing`, so that terminal
element is free and carries the count without ever stating it.

  Aftwing     `aft`, from behind.  Names where the thing is, and nothing about
              what it is.  The plainest of the five and the least likely to be
              read as a clue.
  Latterwing  `latter`, the second of two.  Concedes that there are two of
              something and that this is the one that comes after; declines to
              say two of what.
  Oddwing     `odd`, unpaired — the one left over when the others have matched
              up.  The only candidate pointing at the count, and it points at
              parity rather than at six, so it survives a player who has
              already met Elari.
  Hindwake    `hind` + `wake`: what trails behind a moving thing.  Reads as a
              Warden's field word for something only ever seen in something
              else's trail, which is how this creature would actually be named.
  Stillmoth   `still` — motionless, and still here.  Sits in the roster's moth
              family beside Sootmoth and Glimmermoth without being Elari's kin.
              CAVEAT: it brushes the PRD's undefined "Still Three"
              (design/05 s10.3, still OPEN).  Free resonance or accidental
              answer, depending on what the author decides that phrase means.
------------------------------------------------------------------------------
"""
from __future__ import annotations

import numpy as np

from .. import palette as pal
from ..canvas import Sprite, arc_band, capsule, ellipse, polygon
from ..creature import CreatureArt, Eye
from ..draft import draft

#: Read by tools/sprite/draft.py to grade the emissive map the way the real
#: build would.  Memory is primary, so the body takes Memory's core and Umbra's
#: accent — never a 50/50 blend (design/00 s8).
TYPES = ["Memory", "Umbra"]

R = 64


def _union(*masks: np.ndarray) -> np.ndarray:
    """Flatten several forms into one mask, so it can be intersected."""
    return np.maximum.reduce(list(masks))


# =========================================================================
# A — the same body plan, hinged from the outside in
# =========================================================================

@draft("laterwing",
       "her exact body plan hinged backwards, so the lit centre she has is a "
       "hole here and two of the six wings hide inside the other four")
def wrongly_jointed() -> CreatureArt:
    """The nearest of the five to Elari, and the one that risks most.

    Elari's wings are ellipses centred on offsets from a solid core: they fatten
    outward from a body.  Here the taper runs the other way — the roots are
    outboard, near the frame edge, and the blades narrow *inward* to points that
    never arrive, because the thorax has been subtracted.  Same lazy X, same
    shoulder line, opposite hinge.  Where she carries a pulsing emissive thorax
    this carries a void of exactly that size, and the only light on the creature
    is the broken rim where six blade-tips stop at the edge of it.

    The six wings are placed so they read as four.  Wings 2 and 4 are short
    ghosts sitting a few degrees off wings 1 and 3 — at 64px they resolve as a
    doubled edge on the upper pair, which is Memory's material read (design/00
    s6: "chromatic offset, doubled edge") doing double duty as the secret.  A
    viewer counts four, and only a viewer who counts twice gets six.

    Material is `membrane`, Elari's own.  That is the deliberate risk: the rhyme
    is carried by surface and count, the wrongness entirely by topology.
    """
    s = Sprite(R)

    # The four Elari reads: broad wing-masses in a lazy X, unequal, but tapering
    # INWARD to points that stop at the void.  The upper pair is long and held
    # high, the lower pair short and drooping, which is her posture and is also
    # what keeps this off a radially even starburst.
    # (rx, ry, tx, ty, r_root, r_tip)
    broad = ((2.0, 20.0, 25.0, 27.5, 5.8, 1.4),
             (62.0, 17.0, 39.0, 26.5, 4.9, 1.3),
             (6.0, 49.0, 26.0, 36.5, 3.8, 1.2),
             (53.0, 51.0, 37.5, 35.0, 3.0, 1.0))
    for i, (rx, ry, tx, ty, r0, r1) in enumerate(broad):
        s.add(capsule(R, rx, ry, tx, ty, r0, r1), elevation=0.50 - i * 0.04)

    # The other two.  Narrow, laid nearly PARALLEL to the upper pair and a few
    # pixels above it, so at 64px they resolve as a doubled edge on wings you
    # have already counted rather than as two more wings.  A viewer gets four;
    # a viewer who counts twice gets six.
    ghosts = ((4.0, 11.0, 26.0, 24.5, 2.3, 0.8),
              (59.0, 7.0, 37.5, 23.5, 2.0, 0.7))
    for i, (rx, ry, tx, ty, r0, r1) in enumerate(ghosts):
        s.add(capsule(R, rx, ry, tx, ty, r0, r1), elevation=0.68 - i * 0.04)

    # Hairline notches holding each ghost off its wing.  Without these the pair
    # fuses and the doubling disappears into one fat leading edge.
    for ax, ay, bx, by in ((3.0, 15.5, 26.0, 26.0), (61.0, 12.0, 38.5, 25.0)):
        s.add(capsule(R, ax, ay, bx, by, 1.1, 0.3), subtract=True)

    # THE HOLE.  Elari's lit thorax, subtracted.  Carved after the blades, so
    # they genuinely stop at an absence rather than passing behind one.
    s.add(ellipse(R, 32.0, 30.0, 7.4, 8.0), subtract=True)

    # Trailing lower body, canted right and fraying — she has one too, and hers
    # never settles.  This one has stopped moving.
    s.add(capsule(R, 32.5, 37.5, 35.0, 54.0, 3.1, 1.3), elevation=0.30)
    for i, (fx, fy, fr) in enumerate(((35.8, 51.0, 2.2), (37.0, 57.0, 1.5),
                                      (37.6, 61.5, 1.0))):
        s.add(ellipse(R, fx, fy, fr, fr * 0.7), elevation=0.26 - i * 0.04)

    # Broken rim at the lip of the void: light around an absence, not out of a
    # core.  flag_field intersects it with the silhouette, so it survives only
    # where a blade-tip actually reaches the edge — six short arcs, uneven.
    s.add(arc_band(R, 32.0, 30.0, 8.6, 1.5, 0, 359.9), elevation=0.92, emissive=True)

    # The doubled edge itself, painted along the two ghosts only.
    for rx, ry, tx, ty, _r0, _r1 in ghosts:
        s.add(capsule(R, rx, ry, tx, ty, 1.0, 0.4), elevation=0.80, accent=True)

    return CreatureArt(
        s, pal.build(TYPES, "membrane", "none"), "none", [],
        stage=1,
        notes=("Elari's lazy X hinged root-outboard, thorax subtracted; six "
               "blades of which two are half-beat ghosts reading as a doubled "
               "edge. No eyes: the hole is where her face is."))


# =========================================================================
# B — six, and nothing else in common
# =========================================================================

@draft("laterwing",
       "share nothing with her but the number six, and put the six on the "
       "ground where a shadow lives rather than on a back where wings do")
def six_cast_forward() -> CreatureArt:
    """The furthest of the five from Elari, and the only unlit one.

    Not a moth.  A small hard node held above six flat blades fanned across the
    ground — wings foreshortened to nothing because they are lying down.  The
    upper two-thirds of the frame is almost entirely empty, which is the
    silhouette's whole argument: the creature is the small thing, and the wide
    thing underneath it is what it left behind.

    Distinctness is topological rather than proportional.  Verdania also
    radiates six limbs from a hub, but hers leave the frame in all directions
    from a large central mass; these all lie in the lower hemisphere, taper to
    points inside the frame, and are separated by visible gaps that reach back
    to the hub — so the black fill is a comb, not a star.

    **No emissive anywhere.**  validate.check_emissive_spread exists because a
    roster where everything glows carries no information; the same argument
    applies inside a set of five.  A candidate that emits nothing is worth
    having on the sheet, and for a thing made of cast shadow it is also the
    literal truth.  `soot` at 0.05-0.55 means the blades are near-black outline
    plus whatever rim light catches their top edges, which is exactly design
    /00's "edges that fail to resolve" — the form is legible only by its rims.
    """
    s = Sprite(R)

    hub = (32.0, 39.0)
    # Six blades, unequal, all below the hub.  Gaps between them widen toward
    # the tips so the comb reads as six and not as a skirt.
    tips = ((3.0, 44.0), (8.0, 56.0), (23.0, 62.0),
            (41.0, 61.0), (55.0, 54.0), (61.0, 41.0))
    widths = (2.9, 2.3, 2.6, 2.1, 2.5, 1.9)
    for i, ((tx, ty), wdt) in enumerate(zip(tips, widths)):
        mx, my = (hub[0] + tx) / 2, (hub[1] + ty) / 2
        rot = float(np.arctan2(ty - hub[1], tx - hub[0]))
        length = float(np.hypot(tx - hub[0], ty - hub[1])) / 2 + 1.0
        s.add(ellipse(R, mx, my, length, wdt, rot=rot), elevation=0.3 - i * 0.02)

    # Notch the gaps open.  Without this the six overlap near the hub and the
    # fill closes into one lobe — the notches are the design.
    for ax, ay, bx, by in ((6.0, 50.0, 30.0, 40.0), (16.0, 60.0, 31.0, 41.0),
                           (32.0, 63.0, 33.0, 41.0), (48.0, 59.0, 34.0, 40.5),
                           (59.0, 47.0, 34.0, 39.5)):
        s.add(capsule(R, ax, ay, bx, by, 1.5, 0.35), subtract=True)

    # The node: small, hard, held clear of its own fan, offset right of the hub.
    s.add(ellipse(R, 35.0, 13.0, 4.6, 3.8, rot=-0.2), elevation=0.8)
    s.add(polygon(R, [(30.5, 12.0), (35.0, 8.6), (39.0, 12.0), (35.0, 15.0)]),
          elevation=0.85)
    # One thread down to the hub — thin enough to nearly vanish, which keeps the
    # node from reading as a second creature.
    s.add(capsule(R, 34.5, 16.0, 32.4, 38.0, 0.9, 1.6), elevation=0.45)

    return CreatureArt(
        s, pal.build(TYPES, "soot", "void"), "void",
        # Two voids on the node — the only two marks on the entire sprite.
        [Eye(33.2, 12.6, 1.2), Eye(36.8, 12.8, 1.0)],
        stage=1,
        notes=("small node over six flat ground-blades with notched gaps; "
               "empty upper frame; carries no emissive at all."))


# =========================================================================
# C — the shadow, with nothing casting it
# =========================================================================

@draft("laterwing",
       "the shadow arrives on time and the thing casting it does not, so the "
       "creature is the part that has been taken out")
def moth_shaped_absence() -> CreatureArt:
    """The one design where the creature is the hole.

    A ragged fog-mass with a six-winged moth punched clean through it.  The
    black fill is a blob with a bite; the *creature* is the bite.  Nothing
    stands inside the opening — Duskwarden's unfurled aperture frames a small
    body, and the entire point here is that this one does not.

    It gets the roster's only outright inversion of figure and ground, and that
    is also the risk: at thumbnail size a viewer may read the envelope as the
    animal.  The outer edge is therefore broken hard and asymmetrically — frayed
    lobes upper-left, a wedge bitten out lower-right — so the envelope reads as
    weather rather than as a body, and the only shape in the sprite with
    intent is the hole.

    `ash` rather than soot: 0.30-0.85 gives the envelope enough internal value
    for the hole to sit *in* something instead of being a gap in a flat plate,
    and dust-fall is the right surface for fog that has nothing inside it.
    """
    s = Sprite(R)

    # Envelope: overlapping masses, deliberately lopsided.
    for cx, cy, rx, ry, rot in ((30.0, 30.0, 25.0, 21.0, 0.0),
                                (20.0, 22.0, 15.0, 13.0, -0.4),
                                (42.0, 24.0, 13.0, 12.0, 0.3),
                                (33.0, 44.0, 16.0, 11.0, 0.15),
                                (13.0, 38.0, 10.0, 9.0, 0.0)):
        s.add(ellipse(R, cx, cy, rx, ry, rot=rot), elevation=0.4)
    # Frayed lobes, upper-left only.
    for fx, fy, fr in ((8.0, 14.0, 4.2), (16.0, 8.0, 3.6), (25.0, 5.5, 2.8),
                       (4.0, 24.0, 3.0)):
        s.add(ellipse(R, fx, fy, fr, fr * 0.8), elevation=0.34)
    # Bitten out of the lower right, ragged rather than cut: a straight edge
    # here reads as a crop mark and makes the envelope look like a container.
    s.add(polygon(R, [(45.0, 33.0), (64.0, 28.0), (64.0, 64.0), (36.0, 60.0),
                      (41.0, 50.0), (47.0, 44.0)]), subtract=True)
    for bx, by, br in ((47.0, 38.0, 4.0), (43.0, 48.0, 3.4), (37.0, 56.0, 3.0)):
        s.add(ellipse(R, bx, by, br, br * 0.9), subtract=True)
    s.add(ellipse(R, 6.0, 52.0, 7.0, 6.0), subtract=True)

    # THE HOLE: six wings, a thorax and a fraying lower body, subtracted as one
    # figure.  Offset up and left of the envelope's centre so it is not a
    # bullseye.  Built as a mask first, because the lip light below is derived
    # from it rather than drawn by hand — a hand-drawn lip stops following the
    # hole the moment either is tweaked.
    hx, hy = 28.0, 28.0

    def _absent(scale: float) -> np.ndarray:
        parts = [ellipse(R, hx, hy, 3.6 * scale, 5.8 * scale)]
        for dx, dy, wl, ww, rot in ((-11.0, -6.0, 11.0, 4.2, -0.50),
                                    (11.0, -6.0, 9.4, 3.8, 0.48),
                                    (-12.0, 4.0, 8.6, 3.4, 0.36),
                                    (11.5, 4.5, 7.4, 3.0, -0.34),
                                    (-5.5, -12.0, 6.0, 2.8, -0.95),
                                    (6.5, -12.0, 5.2, 2.4, 0.95)):
            parts.append(ellipse(R, hx + dx * scale, hy + dy * scale,
                                 wl * scale, ww * scale, rot=rot))
        for i in range(4):
            t = (i + 1) / 4
            parts.append(ellipse(R, hx + t * 2.0, hy + (7.0 + 4.6 * i) * scale,
                                 (3.2 - 1.9 * t) * scale, 2.2 * scale))
        return _union(*parts)

    hole = _absent(1.0)
    s.add(hole, subtract=True)

    # Light on the LIP of the absence and nowhere else: the dilated hole minus
    # the hole, so it is a hairline that tracks the figure exactly rather than
    # being drawn alongside it and drifting the first time either is tweaked.
    # Masked to the upper half, because a continuous ring lights the whole
    # figure back in and turns the absence into a neon sign; broken, it reads
    # as a lip. That also keeps it near 8% of the body, where canvas.BUDGET
    # (0.20) leaves the glow at full strength.
    lip = np.clip(_absent(1.12) - hole, 0.0, 1.0)
    lip[int(hy) + 6:, :] = 0.0
    s.add(lip, elevation=0.88, emissive=True)

    # Cold condensation beading on the envelope, well away from the hole.
    for bx, by in ((10.0, 30.0), (16.0, 18.0), (44.0, 18.0), (36.0, 48.0)):
        s.add(ellipse(R, bx, by, 1.6, 1.2), elevation=0.6, accent=True)

    return CreatureArt(
        s, pal.build(TYPES, "ash", "none"), "none", [],
        stage=1,
        notes=("figure/ground inverted: a six-winged moth subtracted from a "
               "lopsided fog envelope, lit only along the lip of the absence. "
               "No eyes — the face is the part that is missing."))


# =========================================================================
# D — the difference between where it is and where it was
# =========================================================================

@draft("laterwing",
       "you can only see the half-beat, so the body is the exclusive-or of two "
       "copies of itself and the solid middle is exactly what cancels out")
def half_beat_offset() -> CreatureArt:
    """Two three-winged forms, offset, with their overlap removed.

    The silhouette is A XOR B: two crescent shells facing each other across a
    lens of absence that is the largest single shape in the sprite.  Three wings
    per copy, so the count comes out at six without a six-winged animal ever
    being drawn — the number is an artefact of the doubling, not an anatomy.
    It is the closest this set gets to naming the phase offset, and it names it
    without naming her.

    Orasovran is already two masses with a gap between them; that one is two
    *different* halves facing each other and the gap holds a lit image.  This is
    one form minus itself, the gap is empty, and the two shells are congruent —
    which is why it reads as a smear rather than as a pair.

    `glass` (0.35-1.00, roughness 0.05) is the only material here with a real
    `base`-to-`light` span.  Memory owns it (design/00 s6: chromatic offset,
    doubled edge, glass), and a design about a difference needs somewhere for
    the difference to show.
    """
    s = Sprite(R)

    def _form(cx: float, cy: float) -> list[np.ndarray]:
        """A thick core plus three long thin unequal wings — one copy."""
        return [
            ellipse(R, cx, cy, 6.4, 9.5),
            ellipse(R, cx - 13.5, cy - 6.0, 12.5, 2.8, rot=-0.20),
            ellipse(R, cx + 12.5, cy - 7.5, 10.5, 2.5, rot=0.30),
            ellipse(R, cx + 11.0, cy + 9.0, 7.5, 2.3, rot=-0.28),
        ]

    # The two constants that make this work, both found by rendering rather than
    # reasoning.  The offset runs ACROSS the wings, not along them: along them,
    # the XOR eats each wing's middle and leaves disconnected end-chips that
    # read as debris.  And the offset (7.5) EXCEEDS the wing thickness (5.2-6.0)
    # while falling well short of the core's (14), so the three wings survive
    # doubling as six separate strokes in two ranks while the core cancels into
    # a lens of nothing.  Six wings, three of which are the same three.
    a = _union(*_form(28.0, 26.0))
    b = _union(*_form(33.0, 35.0))

    s.add(a, elevation=0.55)
    s.add(b, elevation=0.38)
    s.add(np.minimum(a, b), subtract=True)          # cancel the overlap

    # One spur that does NOT cancel, because it exists on one copy only: the
    # later copy has grown something the earlier one has not.  This is the
    # asymmetry, and the one place the two phases genuinely disagree.
    s.add(capsule(R, 40.0, 46.0, 54.0, 57.0, 2.3, 0.7), elevation=0.30)

    # Hairline down the leading stroke of the EARLIER rank only: the light is on
    # the copy that is no longer there.
    s.add(capsule(R, 16.0, 21.0, 26.0, 19.0, 0.8, 0.7), elevation=0.90, emissive=True)
    s.add(capsule(R, 34.0, 17.0, 47.0, 16.0, 0.7, 0.6), elevation=0.90, emissive=True)

    # Chromatic offset on the leading stroke.
    s.add(ellipse(R, 17.5, 20.5, 5.4, 1.3, rot=-0.20), elevation=0.72, accent=True)

    return CreatureArt(
        s, pal.build(TYPES, "glass", "void"), "void",
        # One face, drawn twice, half a beat apart. Four eyes, two of them
        # where the other two used to be.
        [Eye(24.8, 19.5, 1.4), Eye(31.2, 19.5, 1.2),
         Eye(29.8, 41.5, 1.4), Eye(36.2, 41.5, 1.2)],
        stage=1,
        notes=("A xor B of two congruent three-winged forms offset by (5, 9); "
               "six strokes in two ranks of the same three, a lens-shaped "
               "void where the bodies cancel, one spur on the later copy."))


# =========================================================================
# E — one continuous thing that ends where it starts
# =========================================================================

@draft("laterwing",
       "a closed strand with six points on it and no first one, so counting "
       "the wings and counting the laps are the same unfinishable job")
def the_returning_strand() -> CreatureArt:
    """No head, no body, no front: a ribbon that crosses itself and comes back.

    Two unequal loops meeting at a single crossing, enclosing two holes of
    different size, with six spurs set at deliberately uneven spacing around the
    outside.  There is no anatomical cue telling you where to start counting, so
    the six only resolves if you commit to a direction and go all the way round —
    and the sprite gives you nowhere to stop.

    Ampcrest is the roster's other line-drawing, but its filament reads as a
    tail hanging off a body with a head and legs; this has neither, and its
    strand is closed rather than trailing off-frame.  The two holes are what
    keep it from collapsing into a scribble at 32px.

    Light travels the strand as broken dashes rather than sitting in one place —
    a `palette cycling` hook in design/00 s7.1, and at rest it means the
    brightest point is somewhere different every time you look.  `soot`, so the
    ribbon itself stays near-black and the dashes are the only value in it.
    """
    s = Sprite(R)

    cross = (30.0, 33.0)
    upper = [cross, (19.0, 24.0), (22.0, 11.0), (36.0, 7.0),
             (47.0, 15.0), (43.0, 27.0), cross]
    lower = [cross, (43.0, 37.0), (50.0, 48.0), (39.0, 58.0),
             (23.0, 57.0), (13.0, 46.0), (17.0, 36.0), cross]

    # The ribbon. Thickness varies along its length: fat where it is "now",
    # thin where it is a lap behind.
    for loop, r_lo, r_hi, elev in ((upper, 2.0, 3.4, 0.5), (lower, 1.5, 3.8, 0.44)):
        n = len(loop) - 1
        for i in range(n):
            t0, t1 = i / n, (i + 1) / n
            s.add(capsule(R, *loop[i], *loop[i + 1],
                          r_lo + (r_hi - r_lo) * t0, r_lo + (r_hi - r_lo) * t1),
                  elevation=elev + 0.10 * t0)

    # Six spurs, unevenly spaced around the outside. (x, y, dx, dy, len, root_r)
    for i, (px, py, dx, dy, ln, rr) in enumerate((
            (22.0, 11.0, -0.55, -0.84, 9.0, 2.4),
            (36.0, 7.0, 0.25, -0.97, 6.5, 2.0),
            (47.0, 15.0, 0.94, -0.34, 7.5, 2.2),
            (50.0, 48.0, 0.92, 0.39, 8.5, 2.3),
            (31.0, 58.0, 0.10, 0.99, 6.0, 1.8),
            (13.0, 46.0, -0.93, 0.37, 9.5, 2.1))):
        s.add(capsule(R, px, py, px + dx * ln, py + dy * ln, rr, 0.5),
              elevation=0.56 - i * 0.015)

    # The crossing resolves: the upper loop passes in front, and a notch is cut
    # under it so the strand visibly goes behind rather than merging.
    s.add(capsule(R, 24.0, 29.0, 36.0, 38.0, 2.0, 2.0), subtract=True)
    s.add(capsule(R, 24.5, 28.5, 36.5, 37.5, 1.5, 1.5), elevation=0.74)

    # Broken dashes travelling the strand; brightest either side of the crossing.
    for ax, ay, bx, by in ((20.5, 18.0, 23.0, 12.5), (29.0, 8.0, 35.0, 7.4),
                           (45.5, 20.0, 44.0, 25.0), (46.0, 41.0, 49.0, 46.0),
                           (30.0, 58.0, 24.0, 57.0), (14.0, 43.0, 16.5, 37.5),
                           (26.0, 30.0, 34.0, 36.0)):
        s.add(capsule(R, ax, ay, bx, by, 0.8, 0.6), elevation=0.95, emissive=True)

    return CreatureArt(
        s, pal.build(TYPES, "soot", "void"), "void",
        # One void, at the crossing — the only place the strand meets itself.
        [Eye(30.0, 33.0, 1.6)],
        stage=1,
        notes=("closed self-crossing ribbon, two unequal enclosed holes, six "
               "unevenly spaced spurs, one void at the crossing; light travels "
               "the strand rather than resting."))
