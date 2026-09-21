"""The second mythical — the thing casting Elari's shadow.  Memory/Umbra, 64x64.

Five candidate designs.  Nothing here is registered with `@creature`; none of it
is in `game/data/species.json`; the roster stays at exactly 100.

------------------------------------------------------------------------------
This is a redo.  What the five before these got wrong
------------------------------------------------------------------------------

The previous five were rejected for reading as abstract sculpture rather than as
monsters — a notched comb, a figure-shaped hole in a mass, one form XOR'd with a
copy of itself.  The cause was the brief they were drawn to, which pushed
distinctness-through-topology and phase-as-subject, and the silhouette validator
rewards novel topology: the work optimised for shape uniqueness and lost the
animal.  So the rule these five are drawn to is the opposite way round.

    Uniqueness and concept are constraints to satisfy, not goals to maximise.

Every one of these has a head you can find, distinct from the body and with a
face somewhere on it; a mass that reads as a torso; wings or limbs that attach
where limbs attach; and a front and a back.  Where a good idea and a legible
animal disagreed, the animal won — twice, at the cost of the idea:

  * C was first drawn hanging straight down, feet at the top of the frame and
    head at the bottom.  At 64px a viewer reads head-at-top no matter what: the
    two hooked feet became ears, the abdomen became a head, the wrapped wings
    became a skirt, and the whole creature flipped the right way up.  Running it
    corner to corner instead, with the head out on its own clear of the wings,
    is what made the hang legible.
  * B started as a hovering flier and rendered as a burrowing mammal with a
    beak.  Rather than argue with it, it became the design that has stopped
    flying.  That is a better creature and a better idea than the one it
    replaced.

------------------------------------------------------------------------------
The five, as animals
------------------------------------------------------------------------------

  A  the one that looks back    moth  a perched moth, forewings tented into a
                                      cloak, head turned back over its shoulder
  B  the one that walked        bug   six legs on the ground, wing-cases shut,
                                      what is left of the wings dragging behind
  C  the one that hangs         wisp  hung on the diagonal by two hooked feet,
                                      wings folded closed, head clear of them
  D  the one in three ranks     moth  standing in profile, three wing-pairs
                                      folded down its back like roof tiles
  E  the one that is already    moth  head-on and still, three overlapping
     there                            wing-pairs, one forewing torn

`legacyShape` is chosen per design and honoured.  All three picks sit in Elari's
own corner of the roster — she is a moth-wisp — and the roster carries only
three moths, so there is room for another.

------------------------------------------------------------------------------
Rhyming with her without recolouring her, and without explaining her
------------------------------------------------------------------------------

Elari is a four-winged moth-wisp, the softest silhouette in the roster, upright,
with two gentle `instrument` lamps in a dark face and a lit thorax.  What these
borrow from her is posture-adjacent and surface-level, never literal:

  * the chromatic offset at a wing edge (design/00 s6, Memory's material read)
    appears on A, C and E as a doubled edge just inside the rim.  It is the one
    treatment they genuinely share with her.
  * A inverts her face rather than copying it: a lit brow and a lit jaw with two
    `void` eyes between them, so where she carries two lights in a dark face
    this carries two darks in a lit one.
  * E deliberately does NOT light its thorax.  Hers pulses at resting heart
    rate, and borrowing that is the single move that would turn a rhyme into a
    recolour, so E's light sits at the wing sockets instead.

None of the five states the loop, and none of them is a doubling, an offset or
an absence — the three devices the last round reached for, and the three that
explain the secret to anybody paying attention.  The six wings are established
here rather than echoed: design/03 and design/00 describe Elari's shadow as
six-winged and half a beat out of phase, but **that was never implemented** —
every actor gets the same `TileArt.Shadow` ellipse, with no species hook, no
wing count and no phase (design/05 s5 carries the correction).  So a player has
never seen six of anything.  D and E let the six be counted, and both make you
work: D's third wing of each rank is a sliver lying behind the near one, E's is
the smallest pair tucked under the hindwings.

------------------------------------------------------------------------------
Umbra at 64x64: where the contrast has to come from
------------------------------------------------------------------------------

The brief's warning is right — a dark shape with no internal contrast reads as
nothing at 64px — but the mechanism is not the one you would expect.  Memory is
the primary type, so `palette.build` takes Memory's core for `base` and Umbra's
only for `accent`, and a material can move `out`, `light` and roughness but
never `base`.  Every material therefore renders this creature mauve-to-pink, not
black; `soot` (saturation 0.45) is as far down as it goes.  Worth the author's
attention, because it cuts both ways: the body is legible without any special
handling, and the type's own colour is Elari's colour.

What does the separating work here is elevation.  `canvas.shade` draws a contour
wherever the elevation field steps down by more than 12% of its span, so a head
set one step above a neck, or a wing rib one step above its membrane, gets an
occlusion line for free — which is why C's wings only started reading as wings
once each grew a rib.  That is the tool this creature is built on, not holes.

Emissive is spread rather than tuned.  `validate.check_emissive_spread` fails a
roster where everything glows at one brightness, and the same argument applies
inside a set of five, so materials run soot / shale / glass / soot / ash and the
peaks land between 26% and 42% — inside Memory's shipped band (32%–56%) and
above Umbra's single lit species (22%).  Every lit region is beads and hairlines
of 17–39 px against silhouettes near 1,000, well under `canvas.BUDGET` (0.20),
which is what buys them full strength instead of a dimmed grey wash.

------------------------------------------------------------------------------
Name candidates
------------------------------------------------------------------------------

House naming is compound, weathered and plain-Germanic: Cindermouse, Marshmaw,
Duskwarden, Ferrotitan, Gravcrest.  No apostrophes, no Latin, nothing that
sounds like a spell.  None of the five collides with the 100 ids or names in
`game/data/species.json`.  The name has to keep the secret too, so every one of
these names a part, a place or a habit, and none of them names a number, a
repetition or a shadow.

  Hindwing    The rear wing of a moth, used as a Warden's field word for the
              whole animal.  Names an anatomical part and stops.  The only
              whisper in it is `hind`, which says behind and nothing more.
  Aftmoth     `aft`, from astern.  Says where the thing is and declines to say
              what it is.  The plainest of the five.
  Charwake    `char`, one of the basin's materials, plus `wake` — what trails
              behind a moving thing.  Names it by the trace rather than the
              animal, which is how something only ever noticed too late would
              actually get named.
  Cloakmoth   Names A's silhouette and nothing else.  The safest candidate: it
              tells a player who has met Elari precisely nothing, which for a
              creature carrying a secret is the feature and not the flaw.
  Bidewing    `bide`, to wait.  The only one that says anything about its
              character, and patience is a long way from a loop.
"""
from __future__ import annotations

from .. import palette as pal
from ..canvas import Sprite, capsule, ellipse, polygon
from ..creature import CreatureArt, Eye
from ..draft import draft

TYPES = ["Memory", "Umbra"]

R = 64


# =========================================================================
# A — the one that looks back
# =========================================================================

@draft("laterwing", "a perched moth with its head turned back over its own "
                    "shoulder, wings tented down instead of held up")
def the_one_that_looks_back() -> CreatureArt:
    """A moth, upright, looking behind itself."""
    s = Sprite(R)

    # --- the cloak --------------------------------------------------------
    # A perched moth tents its forewings over itself. That is one big quiet
    # mass with a head on top, which is an animal at rest; six wings fanned
    # off a hub is a pinwheel. So the count lives in the SIX POINTS around
    # the hem, and you have to go round the hem to find them.
    s.add(polygon(R, [(27.0, 19.0), (37.0, 19.0), (50.0, 40.0), (46.0, 49.0),
                      (38.0, 45.0), (33.0, 53.0), (27.0, 45.0), (18.0, 50.0),
                      (13.0, 40.0)]), elevation=0.34)
    # The far half of the cloak, a shade further back, so a fold-line is drawn
    # down the middle instead of the whole thing reading as one flat plate.
    s.add(polygon(R, [(33.0, 20.0), (37.0, 19.0), (50.0, 40.0), (46.0, 49.0),
                      (38.0, 45.0), (34.0, 50.0)]), elevation=0.28)

    # Hindwing points, showing past the hem on both sides.
    s.add(polygon(R, [(16.0, 44.0), (8.0, 55.0), (20.0, 52.0)]), elevation=0.24)
    s.add(polygon(R, [(47.0, 43.0), (56.0, 52.0), (44.0, 51.0)]), elevation=0.22)

    # --- body -------------------------------------------------------------
    # Thorax: furred, sitting proud of the cloak so the shoulders are findable.
    s.add(ellipse(R, 32.0, 22.0, 7.4, 6.6, rot=-0.08), elevation=0.58)
    # Abdomen tip, below the hem.
    s.add(capsule(R, 32.5, 44.0, 34.5, 58.5, 3.4, 1.4), elevation=0.40)

    # --- head, turned back over its own left shoulder ---------------------
    s.add(capsule(R, 29.5, 19.0, 24.0, 14.0, 3.4, 3.0), elevation=0.64)
    s.add(ellipse(R, 21.5, 11.5, 5.8, 5.0, rot=-0.22), elevation=0.80)
    s.add(ellipse(R, 16.8, 14.0, 2.8, 2.2, rot=0.22), elevation=0.74)

    # Antennae raked back across the shoulders — the crest. One is longer.
    s.add(capsule(R, 20.5, 7.6, 36.0, 3.0, 1.8, 0.5), elevation=0.86)
    s.add(capsule(R, 24.0, 7.4, 41.5, 8.5, 1.5, 0.4), elevation=0.84)
    for bx, by in ((25.0, 5.6), (28.5, 4.4), (32.0, 3.4)):
        s.add(ellipse(R, bx, by, 1.5, 0.9, rot=-0.30), elevation=0.82)

    # A foreleg hooked over the leading edge of the cloak and out past it, so
    # there is one limb you can actually follow from shoulder to foot.
    s.add(capsule(R, 27.5, 25.5, 14.5, 38.0, 1.9, 1.4), elevation=0.46)
    s.add(capsule(R, 14.5, 38.0, 10.0, 49.0, 1.4, 0.9), elevation=0.48)
    s.add(capsule(R, 10.0, 49.0, 14.5, 52.0, 1.0, 0.7), elevation=0.50)

    # --- light ------------------------------------------------------------
    # A lit brow and a lit jaw with the eyes between: the face is the bright
    # part and the eyes are two holes punched in it. Elari carries two lamps
    # in a dark face; this is that read inverted, and it costs eight pixels.
    s.add(ellipse(R, 21.0, 9.0, 4.2, 1.3, rot=-0.22), elevation=0.92, emissive=True)
    s.add(ellipse(R, 20.6, 14.8, 3.4, 1.1, rot=-0.18), elevation=0.92, emissive=True)
    # Collar: where the head meets the thorax, and the only light on the body.
    s.add(ellipse(R, 30.0, 18.5, 2.1, 1.0, rot=-0.35), elevation=0.90, emissive=True)
    # Chromatic offset: a doubled edge just inside the cloak's leading rim,
    # which is Elari's own surface treatment and the only thing they share.
    s.add(polygon(R, [(26.5, 20.5), (15.5, 40.0), (18.5, 42.0), (28.5, 22.5)]),
          elevation=0.36, accent=True)
    s.add(polygon(R, [(44.0, 47.0), (47.5, 41.0), (45.5, 40.0), (42.0, 46.0)]),
          elevation=0.30, accent=True)

    return CreatureArt(
        s, pal.build(TYPES, "soot", "void"), "void",
        [Eye(19.4, 11.8, 1.5), Eye(23.8, 10.8, 1.1)],
        stage=1,
        notes="moth at rest, forewings tented into a cloak, head turned back "
              "over the shoulder; six points around the hem")


# =========================================================================
# B — the one that walked
# =========================================================================

@draft("laterwing", "the one that stopped flying: six legs on the ground, "
                    "wings shut into cases it no longer opens")
def the_one_that_walked() -> CreatureArt:
    """A bug. Low, heavy, head down, walking."""
    s = Sprite(R)

    # --- far-side legs first, so the near three overlap them --------------
    for hx, hy, kx, ky, fx, fy in ((23.0, 38.0, 21.0, 45.0, 18.0, 50.0),
                                   (32.0, 39.0, 33.0, 46.0, 31.0, 51.0),
                                   (40.0, 39.0, 44.0, 45.0, 47.0, 50.0)):
        s.add(capsule(R, hx, hy, kx, ky, 1.5, 1.1), elevation=0.12)
        s.add(capsule(R, kx, ky, fx, fy, 1.1, 0.7), elevation=0.10)

    # --- wing-cases, shut over the back ----------------------------------
    # Two plates, not one, and at different elevations so the seam between
    # them is drawn by the occlusion pass rather than painted on.
    s.add(polygon(R, [(22.0, 27.0), (38.0, 23.0), (54.0, 29.0), (56.0, 37.0),
                      (44.0, 42.0), (26.0, 38.0)]), elevation=0.44)
    s.add(polygon(R, [(23.0, 26.0), (38.0, 22.0), (52.0, 27.5), (50.0, 33.0),
                      (34.0, 32.0), (25.0, 33.0)]), elevation=0.50)
    # What is left of the wings: two limp points trailing out of the back of
    # the cases and down onto the ground behind it. They are the only thing
    # here that is not braced for walking.
    s.add(polygon(R, [(51.0, 32.0), (62.0, 44.0), (58.0, 48.0), (52.0, 42.0),
                      (47.0, 36.0)]), elevation=0.34)
    s.add(polygon(R, [(48.0, 37.0), (55.0, 51.0), (50.0, 53.0), (46.0, 44.0),
                      (43.0, 40.0)]), elevation=0.28)

    # --- body -------------------------------------------------------------
    s.add(ellipse(R, 40.0, 35.0, 9.8, 7.4, rot=-0.08), elevation=0.40)
    s.add(ellipse(R, 26.0, 34.0, 7.6, 6.4, rot=-0.12), elevation=0.54)

    # --- head, carried low ------------------------------------------------
    # Narrow at the neck and wide at the skull: the step is what makes it a
    # head rather than the front end of the same lump.
    s.add(capsule(R, 21.0, 35.5, 17.0, 38.5, 2.8, 3.0), elevation=0.58)
    s.add(ellipse(R, 12.8, 40.0, 5.8, 4.4, rot=0.26), elevation=0.68)
    # Mandible plate, a step lower — the contour is the mouth.
    s.add(polygon(R, [(7.5, 42.0), (16.0, 43.5), (15.0, 46.5), (8.0, 45.0)]),
          elevation=0.56)
    # Eye turrets: genuine bumps, so the facets sit on something round.
    s.add(ellipse(R, 10.0, 37.4, 3.2, 2.8), elevation=0.74)
    s.add(ellipse(R, 16.4, 36.8, 2.4, 2.0), elevation=0.72)

    # --- antennae, held forward and low ----------------------------------
    # Two, and only two. Feathering them put a third and fourth spike in the
    # silhouette and the head turned into a broken fan.
    s.add(capsule(R, 11.5, 35.0, 1.5, 26.5, 1.9, 0.5), elevation=0.78)
    s.add(capsule(R, 15.0, 34.0, 9.0, 21.0, 1.6, 0.4), elevation=0.76)

    # --- near-side legs ---------------------------------------------------
    for hx, hy, kx, ky, fx, fy in ((24.0, 39.0, 18.0, 47.0, 12.0, 54.0),
                                   (31.0, 41.0, 31.0, 49.0, 28.0, 56.0),
                                   (41.0, 41.0, 47.0, 48.0, 52.0, 55.0)):
        s.add(capsule(R, hx, hy, kx, ky, 1.9, 1.3), elevation=0.34)
        s.add(capsule(R, kx, ky, fx, fy, 1.3, 0.8), elevation=0.32)

    # --- light ------------------------------------------------------------
    # Spiracles: a row of vents down the side of the abdomen, unevenly spaced
    # and fading toward the tail. Thirty-odd pixels, so they burn at full
    # strength under canvas.BUDGET instead of being dimmed to a grey wash.
    for i, (bx, by) in enumerate(((33.0, 38.5), (38.0, 39.5), (43.0, 40.0),
                                  (47.5, 39.5))):
        r = 1.4 - i * 0.15
        s.add(ellipse(R, bx, by, r, r * 0.85), elevation=0.86, emissive=True)
    # A lit brow over the eye turrets. Put on the nape instead it landed where
    # a viewer looks for an eye, and the real eye stopped being findable.
    s.add(ellipse(R, 11.5, 34.6, 3.0, 1.1, rot=-0.45), elevation=0.90, emissive=True)
    # Dust along the ridge of the upper case.
    s.add(polygon(R, [(25.0, 27.0), (38.0, 23.4), (50.0, 28.0), (48.5, 29.5),
                      (38.0, 25.2), (26.0, 28.5)]), elevation=0.52, accent=True)

    return CreatureArt(
        s, pal.build(TYPES, "shale", "compound"), "compound",
        [Eye(10.0, 37.4, 2.3), Eye(16.4, 36.8, 1.6)],
        stage=1,
        notes="bug on the ground, six legs, wing-cases shut, antennae held "
              "forward and low; lit at the spiracles")


# =========================================================================
# C — the one that hangs
# =========================================================================

@draft("laterwing", "hung on the diagonal from two hooked feet, wings folded "
                    "closed, head out on its own below them")
def the_one_that_hangs() -> CreatureArt:
    """A wisp, inverted, hanging and waiting."""
    s = Sprite(R)

    # Hung on the DIAGONAL, not straight down.
    #
    # Drawn vertically — feet at the top of the frame, head at the bottom —
    # a viewer reads it the right way up regardless: the two hooked feet
    # became ears, the abdomen became a head, and the wrapped wings became a
    # skirt. Head-at-top is the default read at 64px and it cannot be argued
    # out of a viewer. Running the body corner to corner, with the head clear
    # of the wings and out on its own at the bottom left, is what makes the
    # hang legible — the animal is obviously not standing on anything.

    # --- the grip, upper right --------------------------------------------
    for fx, fy, hx, hy in ((44.0, 4.0, 49.5, 3.0), (49.0, 6.5, 54.0, 5.0)):
        s.add(capsule(R, fx, fy, hx, hy, 1.5, 0.9), elevation=0.72)
        s.add(capsule(R, fx, fy, 41.0, 15.0, 1.7, 2.4), elevation=0.60)

    # --- body, running down and to the left ------------------------------
    s.add(ellipse(R, 38.0, 22.0, 6.2, 7.6, rot=0.30), elevation=0.50)
    s.add(ellipse(R, 32.0, 33.0, 7.0, 6.4, rot=0.22), elevation=0.56)

    # --- wings, hanging closed off the far side --------------------------
    # Narrow and pointed, with a rib along each leading edge. Drawn as two
    # smooth lobes they read as a pair of hanging sacks; it is the rib —
    # one elevation step above the membrane, so the occlusion pass draws it —
    # that makes a hanging shape read as a folded wing.
    s.add(polygon(R, [(31.0, 27.0), (23.0, 40.0), (25.0, 57.0), (33.0, 52.0),
                      (36.0, 37.0)]), elevation=0.30)
    s.add(polygon(R, [(39.0, 27.0), (50.0, 37.0), (54.0, 56.0), (44.0, 53.0),
                      (39.0, 39.0)]), elevation=0.26)
    s.add(capsule(R, 30.5, 29.0, 25.5, 55.0, 1.3, 0.8), elevation=0.40)
    s.add(capsule(R, 39.5, 29.0, 52.0, 54.0, 1.2, 0.7), elevation=0.36)
    # Air between the two, so they are a pair and not a drape.
    s.add(capsule(R, 37.5, 34.0, 39.0, 54.0, 1.0, 1.6), subtract=True)
    # Scallops out of both hems.
    for nx, ny, nr in ((30.0, 54.5, 2.2), (46.5, 53.5, 2.2), (52.0, 56.5, 2.0)):
        s.add(ellipse(R, nx, ny, nr, nr * 0.8), subtract=True)

    # --- neck and head, out on their own at the bottom left --------------
    s.add(capsule(R, 28.5, 36.5, 22.0, 43.5, 3.4, 3.0), elevation=0.62)
    s.add(ellipse(R, 17.5, 47.0, 6.0, 5.0, rot=0.36), elevation=0.78)
    s.add(ellipse(R, 13.0, 51.5, 2.8, 2.1, rot=0.40), elevation=0.74)

    # --- antennae, falling away from the head ----------------------------
    s.add(capsule(R, 14.5, 50.0, 4.0, 60.0, 1.7, 0.5), elevation=0.80)
    s.add(capsule(R, 20.0, 51.5, 21.0, 63.0, 1.4, 0.4), elevation=0.78)

    # --- light ------------------------------------------------------------
    # Nothing at the feet. Two beads there read as a pair of eyes in the two
    # hooks, and the whole animal flipped the right way up in one glance.
    for bx, by in ((15.4, 50.0), (19.4, 51.6)):
        s.add(ellipse(R, bx, by, 1.4, 1.1), elevation=0.92, emissive=True)
    s.add(ellipse(R, 27.5, 38.0, 1.6, 1.3), elevation=0.88, emissive=True)
    # Chromatic offset along the outer fold of the near wing.
    s.add(polygon(R, [(29.5, 30.0), (24.0, 42.0), (26.5, 43.0), (31.5, 31.0)]),
          elevation=0.32, accent=True)

    return CreatureArt(
        s, pal.build(TYPES, "glass", "instrument"), "instrument",
        [Eye(15.0, 45.6, 1.6), Eye(19.6, 44.6, 1.1)],
        stage=1,
        notes="wisp hung on the diagonal from two hooked feet, wings falling "
              "off the far side, head clear of them at the bottom left")


# =========================================================================
# D — the one in three ranks
# =========================================================================

@draft("laterwing", "standing in profile with three pairs of wings folded "
                    "down its back like roof tiles, so the six can be counted")
def the_one_in_three_ranks() -> CreatureArt:
    """A moth, standing, seen from the side."""
    s = Sprite(R)

    # --- far-side wings: a sliver of each above its near-side partner ----
    # Six wings, and you only get to six by noticing that each rank has a
    # thinner one lying just behind it.
    # Even-width slivers rather than tapering triangles: a triangle runs out
    # to a hairline and the back end turns into a comb of stray pixels.
    for pts in ([(32.0, 17.0), (56.0, 20.0), (55.0, 23.5), (33.0, 20.5)],
                [(33.0, 24.0), (58.0, 30.0), (56.5, 33.5), (34.0, 27.5)],
                [(34.0, 30.0), (53.0, 42.0), (50.5, 44.5), (35.0, 33.5)]):
        s.add(polygon(R, pts), elevation=0.16)

    # --- near-side wings, a descending fan, each over the one below ------
    # Drawn as horizontal slabs they stacked into a venetian blind; raked
    # down, the same three read as folded wings.
    for i, pts in enumerate((
            [(33.0, 20.5), (58.0, 24.0), (54.0, 31.0), (34.0, 26.5)],
            [(34.0, 27.5), (60.0, 36.0), (53.0, 42.5), (35.0, 33.5)],
            [(35.0, 33.5), (55.0, 48.0), (46.0, 51.5), (35.5, 39.5)])):
        s.add(polygon(R, pts), elevation=0.30 - i * 0.05)

    # --- legs: planted, one forward of the other -------------------------
    s.add(capsule(R, 30.0, 40.0, 25.0, 52.0, 2.8, 1.9), elevation=0.34)
    s.add(capsule(R, 25.5, 52.0, 18.0, 57.0, 2.0, 1.2), elevation=0.36)
    s.add(capsule(R, 34.0, 41.0, 35.0, 54.0, 2.5, 1.7), elevation=0.30)
    s.add(capsule(R, 35.0, 54.5, 42.5, 58.0, 1.8, 1.1), elevation=0.32)

    # --- torso, upright ---------------------------------------------------
    s.add(ellipse(R, 31.0, 31.0, 7.0, 11.0, rot=0.10), elevation=0.46)
    s.add(ellipse(R, 30.0, 22.0, 5.6, 5.0, rot=0.12), elevation=0.52)

    # --- neck and head, raised and forward -------------------------------
    s.add(capsule(R, 29.0, 20.0, 25.0, 14.0, 3.2, 2.8), elevation=0.56)
    s.add(ellipse(R, 22.5, 11.5, 5.4, 4.6, rot=-0.24), elevation=0.72)
    s.add(ellipse(R, 18.0, 13.5, 2.6, 2.0, rot=0.20), elevation=0.68)
    # Crest: a short fan of three spines off the back of the skull, uneven.
    for tx, ty, rr in ((33.0, 4.0, 1.6), (36.5, 8.0, 1.3), (34.0, 12.5, 1.1)):
        s.add(capsule(R, 25.5, 8.5, tx, ty, rr, 0.4), elevation=0.74)

    # --- tail -------------------------------------------------------------
    s.add(capsule(R, 34.0, 41.0, 41.0, 60.0, 2.6, 1.0), elevation=0.28)
    for fx, fy, fr in ((42.5, 62.0, 1.4), (39.0, 55.0, 1.2)):
        s.add(ellipse(R, fx, fy, fr, fr * 0.8), elevation=0.24)

    # --- light ------------------------------------------------------------
    # Throat, and a hairline down the leading edge of the top rank only. A
    # bead at every wing root put three lights in a vertical line down the
    # chest and the creature grew a row of buttons.
    s.add(ellipse(R, 23.0, 14.8, 3.0, 1.1, rot=-0.20), elevation=0.92, emissive=True)
    for ax, ay, bx, by in ((36.5, 21.9, 41.5, 22.6), (46.0, 23.2, 50.0, 23.8)):
        s.add(capsule(R, ax, ay, bx, by, 0.9, 0.8), elevation=0.86, emissive=True)
    # Dust along the second rank.
    s.add(polygon(R, [(36.5, 29.0), (55.0, 35.0), (54.5, 36.8), (36.5, 30.8)]),
          elevation=0.27, accent=True)

    return CreatureArt(
        s, pal.build(TYPES, "soot", "none"), "none", [],
        stage=1,
        notes="moth standing in profile, three wing-ranks down the back with a "
              "sliver of the far pair above each; no visible eyes")


# =========================================================================
# E — the one that is already there
# =========================================================================

@draft("laterwing", "head-on and still, six wings in three overlapping pairs "
                    "off one furred thorax, one of them torn")
def the_one_that_is_already_there() -> CreatureArt:
    """A moth, facing you, at rest."""
    s = Sprite(R)

    # --- wings, largest pair first and each pair in front of the last ----
    # Overlapping, not radiating: a moth's hindwing hides behind its forewing,
    # and it is that stagger — not the count — that stops six wings off one
    # hub reading as a pinwheel.
    s.add(polygon(R, [(28.0, 19.0), (14.0, 11.0), (2.0, 16.0), (7.0, 27.0),
                      (27.0, 30.0)]), elevation=0.20)
    s.add(polygon(R, [(36.0, 19.0), (50.0, 12.0), (62.0, 18.0), (56.0, 29.0),
                      (37.0, 31.0)]), elevation=0.18)
    s.add(polygon(R, [(29.0, 29.0), (14.0, 31.0), (8.0, 38.0), (18.0, 44.0),
                      (29.0, 38.0)]), elevation=0.26)
    s.add(polygon(R, [(35.0, 29.0), (49.0, 31.0), (55.0, 37.0), (45.0, 43.0),
                      (35.0, 38.0)]), elevation=0.24)
    s.add(polygon(R, [(30.0, 37.0), (21.0, 44.0), (26.0, 50.0), (31.0, 43.0)]),
          elevation=0.32)
    s.add(polygon(R, [(34.0, 37.0), (43.0, 43.0), (38.0, 49.0), (33.0, 43.0)]),
          elevation=0.30)
    # Scalloped hems on the hindwings, so the membrane has a torn fringe
    # rather than a ruled edge.
    for nx, ny, nr in ((11.0, 40.5, 2.6), (19.5, 45.0, 2.2),
                       (50.0, 41.0, 2.4), (43.0, 44.5, 2.0)):
        s.add(ellipse(R, nx, ny, nr, nr * 0.8), subtract=True)
    # The tear: a bite out of the left forewing, and the only thing on the
    # sprite that is not mirrored.
    s.add(polygon(R, [(2.0, 15.0), (15.0, 19.0), (13.0, 24.0), (3.0, 23.0)]),
          subtract=True)

    # --- body -------------------------------------------------------------
    s.add(ellipse(R, 32.0, 26.0, 5.8, 8.4), elevation=0.54)
    s.add(capsule(R, 32.0, 33.0, 33.0, 52.0, 4.0, 1.6), elevation=0.44)
    for i, ay in enumerate((38.0, 43.0, 47.5)):
        s.add(ellipse(R, 32.2 + i * 0.3, ay, 3.6 - i * 0.7, 1.7), elevation=0.48 + i * 0.02)

    # --- head and antennae ------------------------------------------------
    s.add(ellipse(R, 32.0, 16.0, 5.2, 4.4), elevation=0.66)
    # Antennae: two segments each, so they bend outward instead of standing up
    # as a hard V. Straight and thick they read as horns, not as a moth.
    s.add(capsule(R, 29.5, 13.0, 22.0, 6.5, 1.4, 0.9), elevation=0.72)
    s.add(capsule(R, 22.0, 6.5, 10.0, 4.0, 0.9, 0.4), elevation=0.71)
    s.add(capsule(R, 34.5, 13.0, 41.5, 7.0, 1.3, 0.8), elevation=0.70)
    s.add(capsule(R, 41.5, 7.0, 52.0, 5.5, 0.8, 0.4), elevation=0.69)

    # --- forelegs, tucked under the thorax -------------------------------
    for sx in (-1, 1):
        s.add(capsule(R, 32 + sx * 3.4, 31.0, 32 + sx * 7.0, 38.0, 1.5, 1.0),
              elevation=0.40)

    # --- light ------------------------------------------------------------
    # A lit collar under the head and two lit tips on the smallest pair. The
    # thorax itself stays dark: a lit thorax is Elari's, and borrowing it is
    # the one move that would turn a rhyme into a recolour.
    # Wing sockets, low and angled. Beads on the collar and shoulders put four
    # bright dots in a row under the head and the creature read as four-eyed.
    s.add(capsule(R, 28.4, 26.5, 24.5, 29.5, 1.0, 0.8), elevation=0.86, emissive=True)
    s.add(capsule(R, 35.6, 26.5, 39.5, 29.5, 1.0, 0.8), elevation=0.86, emissive=True)
    s.add(ellipse(R, 32.0, 20.8, 1.5, 1.1), elevation=0.90, emissive=True)
    # Chromatic offset inside the forewing edges — Elari's own treatment.
    s.add(polygon(R, [(7.0, 15.0), (26.0, 20.5), (25.5, 22.5), (6.5, 17.5)]),
          elevation=0.22, accent=True)
    s.add(polygon(R, [(56.0, 17.0), (38.0, 21.0), (38.5, 23.0), (56.5, 19.5)]),
          elevation=0.20, accent=True)

    return CreatureArt(
        s, pal.build(TYPES, "ash", "occluded"), "occluded",
        # Two dull crusted plates where eyes were. design/00 s5 calls this the
        # cost of survival, and it is the right face for a thing that does not
        # need to look at you to know where you are.
        [Eye(29.4, 16.6, 2.1), Eye(34.6, 16.6, 1.8)],
        stage=1,
        notes="moth head-on, three overlapping wing-pairs, one forewing torn; "
              "lit at the collar and at the smallest pair, never the thorax")
