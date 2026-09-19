"""The Still Three, second: THE ONE THAT GRIEVES.  (Memory/Tide, legendary, 64px)

Five candidates. One gets picked; the other four exist so the pick is a choice.

The brief, restated so these can be judged against it rather than liked:

  - The basin's ash kills SLOWLY. Ceris's family took nine years (design/05 s1).
    Every faction is an answer to how long that takes. The Still Three are the
    three things a person needs to last a slow dying, and this one is the one
    that does not try to fix anything. It carries the cost.
  - It haunts STILL water. That is the hard part of the design, because water
    drawn as drips and ripples becomes a blob, and the roster already has
    eighteen creatures near that shape. Still water is not soft. Still water is
    a DEAD FLAT LINE, and a dead flat horizontal edge is the rarest thing in a
    roster of organic silhouettes — so four of the five below put a real,
    perfectly level plane into the black fill and build the creature around it.
    The fifth (`vesselbell`) argues the opposite: stillness as a held weight.
  - Grief is not horror and not cuteness (design/00 s4). Nothing here has teeth,
    a claw, or a big glossy eye. Nothing here is sad at the viewer.

Typing: Memory primary, Tide secondary — so `pal.build` takes the Memory core
and the Tide accent (design/00 s8), which is the right way round: the pale blue
is only ever the water, never the body.

Legendary, not merely final. design/00 s3.1's arcs all end at one body; each of
these ends at something a final form does not get to be — a second body that
does not match, a count, a hole, a thing that hangs. `validate.check_evolution_
change` exists because "bigger" is not a design, and neither is "more legendary".

Eye types are chosen against the measured roster, not by taste: `occluded` is
5 of 100 and is the literal taxonomy entry for "the cost of survival", `none` is
31 of 100 against a 36% cap so it is spent twice at most, `instrument` is 13.

Name candidates, checked against all 100 ids in game/data/species.json — none
collide, and none of them uses an apostrophe, a Latin root, or a word that
sounds like a spell (house style: Cindermouse, Marshmaw, Duskwarden, Gravcrest):

  Mournmere    `mere` is the Anglo-Saxon word for a standing lake — Windermere.
               It names the habitat and the act in one breath, and it is the
               only candidate that does not say "grief" twice.
  Stillmere    The plainest option, and the only one that binds the creature to
               the Still Three by name. Survives being said aloud by an NPC.
  Glasswake    Still water is glass, and a wake is both the mourning and the
               disturbance — so it is named for the one thing it does not have.
  Tarnwidow    A tarn is a small still hill-lake; widow is the plainest word in
               the language for a person defined by an absence.
  Slackwater   The real tidal term for the dead minute when the current stops.
               The only candidate that is a Tide word rather than a grief word.
               Also the riskiest: it reads as a noun phrase, not a name.

NOT registered with @creature. NOT in species.json. The roster is closed at 100
(design/05 s10.3) and `python -m tools.sprite.build --check` must stay green.

    python -m tools.sprite.draft stillmourner --sheet
"""
from __future__ import annotations

from .. import palette as pal
from ..canvas import Sprite, capsule, ellipse, polygon
from ..creature import CreatureArt, Eye
from ..draft import draft


# ---------------------------------------------------------------------------
# 1. WATERLINE DOUBLE — the reflection is the one that is still whole
# ---------------------------------------------------------------------------

@draft("stillmourner",
       "grief is being outlived by an intact image of yourself")
def waterline_double() -> CreatureArt:
    """Two bodies pinched at one dead-flat plane, and the wrong one is ruined.

    Black fill: two lobes pinched at a full-width level line. Above it a bowed,
    bitten torso with one arm ending at the elbow. Below it the same figure
    exactly, unbitten, both arms, slightly LARGER and offset right — Memory's
    material read is "doubled edge, chromatic offset" (design/00 s6) taken
    literally.

    The cost: the erosion is all above the line. A reflection cannot be injured.
    """
    R = 64
    s = Sprite(R)
    WATER = 33.0

    # --- above the line: what is left ------------------------------------
    s.add(ellipse(R, 25.5, 13.2, 5.2, 4.6, rot=0.34), elevation=0.62)   # bowed head
    s.add(capsule(R, 26.6, 17.2, 27.8, 20.8, 2.3, 3.2), elevation=0.50)  # neck
    # Wide at the shoulder, NARROW at the waterline. The pinch is the whole
    # reason this reads as two bodies rather than one hourglass — meeting the
    # plane at the widest point merged the pair into a single mass in black
    # fill, which is the only test that matters (design/00 s3).
    s.add(polygon(R, [(19.0, 20.6), (35.0, 19.4), (31.4, 32.0), (22.6, 32.6)]),
          elevation=0.45)
    s.add(capsule(R, 20.6, 22.4, 15.8, 29.6, 2.2, 1.6), elevation=0.35)  # arm
    s.add(capsule(R, 33.6, 21.8, 37.6, 25.4, 2.1, 1.3), elevation=0.33)  # arm, ending early

    # Ash has eaten the edges. Bites, not holes: undercuts break a silhouette,
    # interior holes just read as damage texture at 64px.
    s.add(ellipse(R, 17.0, 26.6, 2.7, 2.2), subtract=True)
    s.add(ellipse(R, 37.2, 22.8, 2.6, 2.1), subtract=True)
    s.add(ellipse(R, 33.0, 19.0, 2.5, 1.9), subtract=True)

    # --- below the line: what it remembers being -------------------------
    # A TRUE mirror of the parts above — same taper, same bow, y' = 33 + 1.07 *
    # (33 - y), x' = x + 3. It has to be a real reflection or the pairing does
    # not read; an invented "corrected" lower body just looks like a second,
    # different creature. Everything that differs is deliberate: no bites, the
    # second arm is there, and it is 7% larger and three pixels to the right.
    #
    # Lower elevation throughout, so the derived occlusion contour draws the
    # surface for free where the two meet.
    s.add(ellipse(R, 28.5, 54.2, 5.6, 4.9, rot=-0.34), elevation=0.28)
    s.add(capsule(R, 29.6, 49.9, 30.8, 46.1, 2.5, 3.4), elevation=0.24)
    s.add(polygon(R, [(22.0, 46.3), (38.0, 47.6), (34.4, 34.1), (25.6, 33.4)]),
          elevation=0.20)
    s.add(capsule(R, 23.6, 44.3, 18.8, 36.6, 2.35, 1.7), elevation=0.16)
    # The arm the body above does not have any more.
    s.add(capsule(R, 36.4, 44.3, 41.6, 36.6, 2.35, 1.7), elevation=0.16)

    # --- the plane -------------------------------------------------------
    # Perfectly level, edge to edge. Nothing else in the roster has a straight
    # line this long; at 32px black fill it is the whole identification.
    s.add(polygon(R, [(4.0, WATER - 1.2), (60.0, WATER - 1.2),
                      (60.0, WATER + 1.6), (4.0, WATER + 1.6)]),
          elevation=0.95, accent=True)

    # Old levels stranded up the torso. The water has been dropping for years
    # and the body keeps the count.
    for ty, tw in ((23.8, 9.6), (27.0, 8.6), (30.0, 7.6)):
        s.add(polygon(R, [(27.0 - tw * 0.5, ty), (27.0 + tw * 0.5, ty - 0.2),
                          (27.0 + tw * 0.5, ty + 0.8), (27.0 - tw * 0.5, ty + 1.0)]),
              elevation=0.70, accent=True)

    # The only light: the meniscus where body enters plane. Two points.
    s.add(ellipse(R, 22.6, WATER + 0.2, 1.9, 1.0), elevation=0.97, emissive=True)
    s.add(ellipse(R, 31.4, WATER + 0.2, 1.7, 1.0), elevation=0.97, emissive=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Tide"], "glass", "instrument"),
        eye_type="instrument",
        # The only eyes in the sprite are the reflection's. The body above the
        # line has no face at all — it is not the one doing the looking.
        eyes=[Eye(26.4, 54.8, 1.3), Eye(30.4, 55.4, 1.1)],
        stage=3,
        notes=("mirrored pair pinched at a full-width level plane; upper body "
               "bitten and one-armed, reflection whole, larger and offset. "
               "Renderer: emissive meniscus + palette cycling over the accent "
               "range so the offset crawls (design/00 s7.1)."),
    )


# ---------------------------------------------------------------------------
# 2. VESSELBELL — a bell that filled, and cannot ring
# ---------------------------------------------------------------------------

@draft("stillmourner",
       "grief is an instrument kept for a sound nobody wants made again")
def vesselbell() -> CreatureArt:
    """It hangs. It does not stand, and it has no ground in its silhouette.

    Black fill: a canted yoke wider than the body, two unequal hangers, a flared
    shell, and a head hanging through the open mouth where a clapper belongs.
    The shell is hollow — subtracted, not shaded — so the void is genuine, and
    the void is half full of dead-flat water.

    The cost: a bell is a thing whose entire purpose is one event. This one
    drowned before it got to have it, and now it carries the weight anyway.
    """
    R = 64
    s = Sprite(R)

    # --- yoke: the widest thing in the sprite, and it is not level --------
    s.add(polygon(R, [(11.0, 11.6), (52.0, 7.8), (52.6, 11.0), (11.6, 14.8)]),
          elevation=0.30)
    s.add(capsule(R, 25.0, 12.4, 27.6, 18.0, 1.7, 1.4), elevation=0.34)
    s.add(capsule(R, 43.0, 9.6, 36.4, 18.4, 1.5, 1.3), elevation=0.34)  # longer, so it hangs crooked

    # --- the shell -------------------------------------------------------
    # A real bell profile: rounded crown, pinched waist, then a long flare. A
    # straight-sided trapezoid reads as a stool, which is what the first two
    # passes of this design did.
    s.add(ellipse(R, 32.0, 18.8, 4.4, 3.0), elevation=0.62)
    # Concave flare, not a straight taper: a bell's profile curves outward late,
    # and a straight one is a tent.
    s.add(polygon(R, [(28.0, 17.0), (36.4, 17.0), (38.6, 26.0), (40.0, 34.0),
                      (42.4, 41.0), (45.2, 46.0), (18.8, 47.0), (22.0, 41.0),
                      (24.4, 34.0), (25.6, 26.0)]), elevation=0.55)
    # Rim: one flared lip, and the other side silted into a heavier one. The
    # bottom edge stays CONTINUOUS — carving the mouth open leaves two long
    # diagonal stubs, which read as legs and turn the bell into furniture.
    s.add(polygon(R, [(16.6, 43.6), (47.6, 42.6), (48.8, 48.4), (15.8, 49.6)]),
          elevation=0.60)
    # The negative space is instead a WINDOW: a split in the shell, fully
    # enclosed by it, through which you can see how far up the water stands.
    s.add(polygon(R, [(28.0, 30.5), (36.2, 30.5), (37.2, 43.0), (26.8, 43.0)]),
          subtract=True)

    # --- what hangs beneath -----------------------------------------------
    s.add(capsule(R, 31.6, 45.0, 30.6, 52.4, 1.4, 1.1), elevation=0.72)
    s.add(ellipse(R, 30.0, 55.6, 4.8, 4.2, rot=0.16), elevation=0.76)   # a head, inverted
    # Two silt ropes, not a fringe: three or more and the pendant stops being a
    # head and starts being a spider.
    for hx, hy, hd in ((28.4, 58.6, -1.6), (32.4, 58.4, 1.8)):
        s.add(capsule(R, hx, hy, hx + hd, hy + 4.4, 1.3, 0.5), elevation=0.44)

    # --- it is half full --------------------------------------------------
    # Added after the subtract, so it fills the lower part of the window back
    # in: a level plane INSIDE the shell, which is the argument of the design.
    s.add(polygon(R, [(27.5, 37.0), (36.7, 37.0), (37.1, 43.1), (27.0, 43.1)]),
          elevation=0.50, accent=True)
    s.add(polygon(R, [(27.5, 35.6), (36.6, 35.6), (36.6, 37.6), (27.5, 37.6)]),
          elevation=0.66, accent=True)
    # The same level continued round the OUTSIDE as a verdigris tideline, in
    # two segments so it does not fill the window back in.
    s.add(polygon(R, [(21.8, 35.2), (27.4, 34.9), (27.4, 37.4), (21.9, 37.7)]),
          elevation=0.63, accent=True)
    s.add(polygon(R, [(36.8, 34.7), (42.6, 34.4), (42.8, 37.0), (36.9, 37.3)]),
          elevation=0.63, accent=True)

    # A hairline split up the left wall — copper shows its light through cracks
    # (design/00 s6). It is why this one cannot hold a note.
    s.add(polygon(R, [(20.6, 45.0), (25.4, 23.5), (26.4, 23.5), (21.9, 45.2)]),
          elevation=0.68, emissive=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Tide"], "copper", "occluded"),
        eye_type="occluded",
        # One eye, on an upside-down head, crusted shut. It is below the water
        # line inside the bell.
        eyes=[Eye(28.8, 56.2, 1.5)],
        stage=3,
        notes=("suspended: canted yoke, unequal hangers, flared shell with a "
               "fully-enclosed subtracted window, inverted head pendant below "
               "the rim, level plane inside. Renderer: emissive crack "
               "+ mesh deform on the idle swing (it never quite stops moving, "
               "and never swings far enough to strike)."),
    )


# ---------------------------------------------------------------------------
# 3. STOOPWADER — head down at the surface, and it does not come back up
# ---------------------------------------------------------------------------

@draft("stillmourner",
       "grief is the posture you are left holding after you stop searching")
def stoopwader() -> CreatureArt:
    """The sparsest silhouette of the five, and the only one with a closed loop.

    Black fill: two thin stilts, a small body carried high, and a long neck that
    leaves the chest, descends the whole height of the frame and lays its head
    flat on the water beside its own feet. Neck, leg and surface enclose a hole
    bigger than the body. At 32px you read a shape with a bite taken out of its
    middle, which is not a read anything else in the roster has.

    The cost: one wing is a folded slab and the other is a stump at the shoulder.
    """
    R = 64
    s = Sprite(R)
    SURFACE = 55.8

    # --- body, carried too high for the legs under it ---------------------
    s.add(ellipse(R, 29.6, 22.2, 9.4, 6.9, rot=-0.10), elevation=0.50)
    s.add(polygon(R, [(20.8, 18.2), (31.2, 16.4), (34.2, 28.0), (21.8, 30.2)]),
          elevation=0.62)                                               # folded wing
    s.add(polygon(R, [(35.6, 19.8), (42.4, 21.6), (38.8, 26.4)]), elevation=0.56)  # the stump
    for fx, fy, tx, ty in ((37.0, 25.0, 43.6, 32.4), (38.8, 26.6, 42.0, 34.6)):
        s.add(capsule(R, fx, fy, tx, ty, 1.7, 0.7), elevation=0.30)     # silt fringe off the rump

    # --- stilts -----------------------------------------------------------
    s.add(capsule(R, 25.2, 26.0, 23.8, 41.0, 1.7, 1.4), elevation=0.34)
    s.add(capsule(R, 23.8, 41.0, 21.4, SURFACE + 1.4, 1.4, 1.2), elevation=0.32)
    s.add(capsule(R, 33.0, 27.0, 35.6, 40.2, 1.6, 1.3), elevation=0.28)
    s.add(capsule(R, 35.6, 40.2, 37.9, SURFACE + 1.4, 1.3, 1.1), elevation=0.26)

    # --- the neck, all the way down ---------------------------------------
    for x0, y0, x1, y1, r0, r1 in (
        (21.0, 21.0, 14.2, 26.4, 2.2, 1.9),
        (14.2, 26.4, 11.2, 36.0, 1.9, 1.7),
        (11.2, 36.0, 13.0, 46.4, 1.7, 1.5),
        (13.0, 46.4, 18.2, 53.2, 1.5, 1.6),
    ):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.40)
    s.add(ellipse(R, 21.8, 55.0, 4.8, 2.7, rot=0.24), elevation=0.44)   # head, laid flat

    # --- the surface ------------------------------------------------------
    # Level, and it closes the loop: neck / body / near leg / plane. Held at
    # high elevation deliberately — the derived occlusion contour then darkens
    # everything it crosses, so the legs and the head read as going UNDER it.
    s.add(polygon(R, [(3.0, SURFACE), (61.0, SURFACE),
                      (61.0, SURFACE + 2.8), (3.0, SURFACE + 2.8)]),
          elevation=0.86, accent=True)

    # Crust along the spine — what it has been standing in long enough to wear.
    s.add(polygon(R, [(22.4, 16.6), (31.6, 14.8), (32.2, 16.2), (22.8, 18.0)]),
          elevation=0.70, accent=True)

    # The only three lit pixels in the design are where it touches the water.
    for mx in (21.4, 37.9, 25.0):
        s.add(ellipse(R, mx, SURFACE + 0.2, 1.6, 0.9), elevation=0.90, emissive=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Tide"], "silt", "none"),
        eye_type="none",
        # No face to find. The head is face-down on the surface; the taxonomy
        # entry for `none` is exactly this (design/00 s5).
        eyes=[],
        stage=3,
        notes=("stilted, top-heavy, neck descends the full frame to lay the "
               "head flat beside its own feet; neck+leg+surface enclose a void "
               "larger than the body. One folded wing, one shoulder stump. "
               "Renderer: emissive meniscus points + rim light off the level "
               "plane, which is what makes it sit IN the pool."),
    )


# ---------------------------------------------------------------------------
# 4. NINEBASIN — it cleans water by refusing to let it move
# ---------------------------------------------------------------------------

def _basin(s: Sprite, R: int, cx: float, cy: float, half_w: float,
           depth: float, tilt: float, elev: float) -> None:
    """One settling pan: dead-flat rim, tapered underside, listing by `tilt`."""
    s.add(polygon(R, [(cx - half_w, cy - tilt), (cx + half_w, cy + tilt),
                      (cx + half_w * 0.54, cy + depth + tilt * 0.6),
                      (cx - half_w * 0.54, cy + depth - tilt * 0.6)]),
          elevation=elev)


@draft("stillmourner",
       "grief is a count, and the count is the only thing still being kept")
def ninebasin() -> CreatureArt:
    """Nine pans on one stalk, widest at the top, standing on a single foot.

    Black fill: a ladder. Nine dead-flat rims stacked with real gaps between
    them, narrowing downward so the whole thing is top-heavy and visibly
    listing — the silhouette is unstable on purpose. No head, no limbs, no
    face anywhere.

    Nine because Ceris's family took nine years (design/05 s1). The number is
    the creature. It is a clarifier: it makes water clean by holding it still
    long enough for the ash to fall out, which is also the only description of
    mourning this design is willing to give.

    The cost: the top two rims are broken open and hold nothing. The count is
    already incomplete.
    """
    R = 64
    s = Sprite(R)

    # --- stalk ------------------------------------------------------------
    s.add(capsule(R, 29.8, 7.0, 33.4, 55.6, 2.0, 3.2), elevation=0.40)
    for kx, ky, kr in ((30.6, 22.0, 2.8), (31.8, 38.0, 3.0), (33.0, 51.0, 3.6)):
        s.add(ellipse(R, kx, ky, kr, kr * 0.82), elevation=0.36)        # gnarled, not a post
    s.add(ellipse(R, 33.8, 58.0, 5.8, 2.6), elevation=0.22)             # one small foot
    for rx, ry in ((28.6, 58.4), (38.4, 58.0)):
        s.add(capsule(R, 33.4, 56.6, rx, ry, 1.4, 0.6), elevation=0.18)

    tilts = (0.0, 0.7, -0.5, 1.0, -0.8, 0.4, 1.1, -0.5, 0.8)
    for i, tilt in enumerate(tilts):
        cy = 9.5 + i * 5.6
        cx = 29.8 + i * 0.45
        half_w = 16.5 - i * 1.5
        _basin(s, R, cx, cy, half_w, 4.3, tilt, 0.46 + i * 0.012)

    # The top two rims are broken open on one side — undercuts, so the black
    # fill genuinely loses its flat edge there and the count reads as broken.
    s.add(ellipse(R, 15.0, 10.4, 4.0, 3.0), subtract=True)
    s.add(ellipse(R, 45.0, 15.6, 3.6, 2.8), subtract=True)

    # --- standing water, pan by pan --------------------------------------
    # The broken two are skipped, so seven of nine hold.
    for i in range(2, 9):
        cy = 9.5 + i * 5.6
        cx = 29.8 + i * 0.45
        half_w = (16.5 - i * 1.5) * 0.82
        tilt = tilts[i] * 0.8
        s.add(polygon(R, [(cx - half_w, cy - tilt + 0.4), (cx + half_w, cy + tilt + 0.4),
                          (cx + half_w, cy + tilt + 2.4), (cx - half_w, cy - tilt + 2.4)]),
              elevation=0.62 + i * 0.012, accent=True)

    # The lowest pan is the only clear one. Everything above it is still working.
    s.add(polygon(R, [(29.8, 54.2), (37.2, 54.8), (37.2, 56.4), (29.8, 55.8)]),
          elevation=0.80, emissive=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Tide"], "water", "none"),
        eye_type="none",
        eyes=[],
        stage=3,
        notes=("nine stacked settling pans on one stalk, widest at top, "
               "narrowing to a single foot; listing, gapped, no face. Top two "
               "rims broken. Renderer: emissive on the one clear pan + palette "
               "cycling down the accent range so the pans clear top to bottom "
               "over the idle loop."),
    )


# ---------------------------------------------------------------------------
# 5. HOLLOWMOURN — the absence is load-bearing, and it is half full
# ---------------------------------------------------------------------------

@draft("stillmourner",
       "grief is a shape held open on purpose, because closing it loses them")
def hollowmourn() -> CreatureArt:
    """An upright whose torso is a punched hole, and the hole holds water.

    Black fill: a standing ring. Shoulders, two flanks, hips, two splayed feet,
    and nothing in the middle — the chest is subtracted out of the silhouette,
    so the negative space is the largest single feature of the design. A dead
    level plane crosses the void at waist height and the lower half of the hole
    is filled: the absence is standing full.

    The cost is the hole. There is no other injury on it, and it does not need
    one.
    """
    R = 64
    s = Sprite(R)

    # --- outer contour ----------------------------------------------------
    s.add(ellipse(R, 24.4, 10.6, 5.0, 4.4, rot=0.42), elevation=0.58)   # head, bowed hard left
    s.add(capsule(R, 25.8, 14.2, 28.0, 18.8, 2.4, 3.2), elevation=0.50)
    s.add(polygon(R, [(18.6, 18.6), (36.2, 15.6), (39.8, 25.4), (16.4, 28.4)]),
          elevation=0.52)                                               # shoulders, one dropped
    s.add(capsule(R, 19.4, 23.4, 17.2, 46.8, 3.6, 4.2), elevation=0.44)  # heavy flank
    s.add(capsule(R, 38.2, 22.2, 41.4, 46.0, 3.0, 3.6), elevation=0.40)  # light flank
    s.add(polygon(R, [(14.8, 43.8), (43.6, 41.8), (45.2, 51.4), (13.6, 53.4)]),
          elevation=0.46)                                               # hips
    s.add(capsule(R, 19.4, 50.2, 11.4, 59.8, 3.2, 3.8), elevation=0.34)  # foot, splayed out
    s.add(capsule(R, 39.4, 49.4, 47.0, 58.4, 2.7, 3.2), elevation=0.30)  # foot, tucked under
    s.add(polygon(R, [(7.2, 58.8), (17.6, 57.8), (18.0, 61.6), (7.0, 62.0)]), elevation=0.24)
    s.add(polygon(R, [(43.0, 56.8), (51.6, 58.0), (51.2, 61.2), (43.2, 60.2)]), elevation=0.22)

    # --- punch the chest out ---------------------------------------------
    # Taller than wide and set left of centre, so the hole is a chest and not
    # a porthole. It is the largest single feature of the silhouette.
    s.add(ellipse(R, 28.4, 35.4, 8.8, 13.0, rot=0.05), subtract=True)

    # --- and stand it full ------------------------------------------------
    # Added after the subtract, so this is the void being partly reoccupied.
    # Lower elevation than the flanks: the automatic occlusion contour then
    # draws the inside of the hole for free.
    s.add(polygon(R, [(19.8, 36.4), (37.2, 36.4), (37.2, 39.2), (19.8, 39.2)]),
          elevation=0.34, accent=True)                                  # the level plane itself
    s.add(ellipse(R, 28.4, 43.6, 7.8, 4.4), elevation=0.20, accent=True)  # and what is under it

    # Old levels, scored down the OUTSIDE of the heavy flank. Nothing floats in
    # the void: two free-standing marks inside a hole read as a pair of eyes,
    # which is the one thing this creature must not have.
    for ly, lw in ((30.0, 4.6), (33.4, 5.0), (37.0, 5.4)):
        s.add(polygon(R, [(16.0, ly), (16.0 + lw, ly - 0.2),
                          (16.0 + lw, ly + 0.9), (16.0, ly + 1.1)]),
              elevation=0.66, accent=True)

    # Two lit points, where the plane meets the inside of each flank.
    s.add(ellipse(R, 20.2, 37.2, 1.6, 0.9), elevation=0.86, emissive=True)
    s.add(ellipse(R, 36.9, 37.2, 1.5, 0.9), elevation=0.86, emissive=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Tide"], "bone", "occluded"),
        eye_type="occluded",
        # One eye, grown over. It is on the bowed head and it is the only thing
        # on the sprite that could be called a face.
        eyes=[Eye(22.4, 11.0, 1.5)],
        stage=3,
        notes=("standing ring: chest subtracted out, void larger than any solid "
               "mass, level plane across it and the lower half filled. Dropped "
               "shoulder, heavier left flank, splayed feet. Renderer: emissive "
               "meniscus + a refraction shader hook on the filled region, so "
               "what shows through the hole is bent (design/00 s7.1)."),
    )
