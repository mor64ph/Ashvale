"""THE ONE THAT REMEMBERS — five candidates for the first of the Still Three.

Brief (design/05 s4, s10.3): the Still Three are named in the PRD alongside
Elari and Chronarch and are otherwise **undetailed**, so nothing here can
contradict shipped canon — but nothing here is canon either until one is
picked.

The setting's load-bearing fact is that the ash kills *slowly* — Ceris's family
took nine years (`StoryBeats.Ceris`) — and every faction is an answer to how
long that takes. The Legion answers *end it*. Vesna answers *find out who*. The
Circle of Stone answers *endure*. This creature is the fourth answer and the
oldest one: **keep the names**. The Circle of Stone's memorial already "carries
more names than the town has doors" (`maps.json:cs_memorial`) and Vesna is four
pages into copying it without being a third of the way down the stone. This
thing is what that stone would be if it had decided to stay.

    Type      Memory / Stone. Memory anchors the trio; Stone is this one's.
    Resolution 64. Corium's 128 is the documented single exception (design/00 s7).
    Register  elite standalone — the elari / monolith / verdania slot.
    Tone      old, patient, sad. NOT a boss. No teeth, no claws, no spines.
              Every line in every one of these tends downward.

## The design problem, measured rather than asserted

`validate.normalise()` crops to the bounding box and resamples to 32x32, so
**aspect ratio is destroyed before the comparison happens.** A tall slab and a
wide slab are the same silhouette to the validator. Measured against the
shipped roster that leaves the dense end of the space genuinely full:

    monolith    normalised fill 0.95   (a solid rectangle — a door)
    fizzle      0.81   and fizzle/monolith already sit at 85% IoU,
    shaleguard  0.80   one point under the 86% failure line.

So a big solid stone mass is not available: it is monolith, and monolith is
already crowding two other species. Distinctness here has to come from
**topology** — holes, undercuts, notches, disconnection, unequal spurs — which
is what design/00 s3 says anyway. The five below are five topologies, not five
poses:

    1 wall_that_knelt   cantilever: a slab overhanging a body, with air under it
    2 opened_reliquary  radial plates around a core pierced clean through
    3 name_cairn        a disconnected series — the gaps are the design
    4 hollowed_keeper   a closed ring; the silhouette has a hole in the middle
    5 stele_grove       a comb of unequal uprights, with one fallen across them

**All five share one palette** — Memory/Stone on shale — on purpose. Five
palettes over one shape is the legacy roster's whole failure mode (design/00
s1: colour was the only thing distinguishing two creatures that shared a
shape). Holding colour fixed means the contact sheet is a silhouette test and
nothing else.

Per design/00 s7.1 each one commits to at least two renderer features; the
`notes` field on each says which.

Rendered, never shipped:

    python -m tools.sprite.draft stillkeeper --sheet

**That command currently renders nothing**, and it is not this file's fault.
`python -m pkg.mod` executes `draft.py` as `__main__` *and* imports it again as
`tools.sprite.draft` the moment a draft module does `from ..draft import
draft`. The decorator then fills `tools.sprite.draft.DRAFTS` while `main()`
reads `__main__.DRAFTS`, finds it empty, and exits 1 with "no drafts
registered". `build.py` dodges this because its `REGISTRY` lives in
`creature.py` rather than in the entry point itself. Until `draft.py` is
fixed by whoever owns it (one line: have `main()` read the registry through
`importlib.import_module("tools.sprite.draft").DRAFTS`), render with:

    python -c "import sys; sys.argv=['d','stillkeeper','--sheet']; \\
               from tools.sprite.draft import main; raise SystemExit(main())"

which reaches `main()` through the package and therefore sees one registry.
"""
from __future__ import annotations

import math

from .. import palette as pal
from ..canvas import Sprite, arc_band, capsule, column, ellipse, polygon
from ..creature import CreatureArt, Eye
from ..draft import draft

R = 64

#: Memory core, Stone accent — design/00 s8's dual-type rule (primary's core,
#: secondary's accent, never a 50/50). Shale is the quarry-pan material: flat
#: planes, sharp chips, no gloss. It also glows weakly (MATERIAL_GLOW 0.55 x
#: TYPE_GLOW["Memory"] 0.68), which is right: the names are legible, not lit.
def _pal(eye: str) -> pal.Palette:
    return pal.build(["Memory", "Stone"], "shale", eye)


def _tablet(cx, cy, hw, hh, lean=0.0):
    """A dressed slab with its top edge pushed off true. `lean` is how far the
    top has slid — this is the only way a stack of rectangles reads as having
    been stacked by something, rather than drawn by a loop."""
    return polygon(R, [(cx - hw + lean, cy - hh), (cx + hw + lean, cy - hh - lean * 0.25),
                       (cx + hw, cy + hh), (cx - hw, cy + hh)])


def _cut_name(cx, cy, half_w, thick=0.9):
    """One name, cut. A thin emissive groove — thin is the point: a fat
    glowing bar reads as a lamp, a hairline reads as a chisel cut with light
    still in the bottom of it."""
    return polygon(R, [(cx - half_w, cy), (cx + half_w, cy - thick * 0.4),
                       (cx + half_w, cy + thick), (cx - half_w, cy + thick * 1.4)])


def _facet(s, pts, elev):
    """A face of dressed stone, dropped slightly in elevation.

    `canvas.shade` draws a contour wherever the elevation field steps down, so
    a strip set below its neighbours reads as a flat plane meeting another
    flat plane. Without one of these a `column` or a `capsule` shades round,
    and Stone in design/00 s8 is explicitly "flat planes, sharp chips, no
    gloss" — round is the wrong material before it is the wrong shape.
    """
    s.add(polygon(R, pts), elevation=elev)
    return s


def _course(s, cx, cy, half_w, n=3, thick=0.9, elev=0.9, seed=0):
    """A line of names, cut as SHORT OFFSET DASHES of unequal length.

    Not one continuous groove. `infernat` learned this the expensive way —
    a full-width lit band at this scale reads as a bright rib and flattens
    the form it is cut into, where short broken cuts read as separate words
    with dark stone between them. It is also simply what a list of names
    looks like: a row of things of different lengths.
    """
    span = half_w * 2.0
    step = span / n
    x = cx - half_w
    for i in range(n):
        w = step * (0.48 + 0.22 * ((i + seed) % 3))
        s.add(_cut_name(x + w * 0.5, cy + ((i + seed) % 2) * 0.3, w * 0.5, thick),
              elevation=elev, emissive=True)
        x += step
    return s


# ===========================================================================
# 1. THE WALL THAT KNELT
# ===========================================================================

@draft("stillkeeper",
       "Remembering is a load — so the keeper is the thing underneath it, not the thing being kept.")
def wall_that_knelt() -> CreatureArt:
    """Cantilever topology: a name-wall carried on ONE shoulder, overhanging
    its own hips far enough that there is open air under the back half.

    The black-fill read is a **long lintel resting on a low slumped mass**,
    and the undercut is what makes it not shaleguard (a flat wall with legs,
    normalised fill 0.80). Here the wall is a separate object being carried,
    and the gap under its free end says so.

    The load is on one side on purpose. A wall carried level is furniture; a
    wall carried on the left shoulder with the right end hanging unsupported
    is something that has been taking that weight for a very long time, and
    it explains the posture underneath without a single line of dex text.

    The cost (design/00 s2 q3): the head has gone down and stayed down. It is
    not lowered to charge — it is pressed flat to the ground in front of its
    own forelegs, and it does not come up. Nothing here points forward.
    """
    s = Sprite(R)

    # --- the wall ----------------------------------------------------------
    # Nearly the full width of the frame and steeply canted: it is carried on
    # the left shoulder and the right end is out over nothing.
    s.add(polygon(R, [(2, 21), (55, 11), (58, 19), (4, 29)]), elevation=0.9)
    # The underside is a separate dressed face — added BEFORE the breaks below,
    # or it would fill them back in (subtract in canvas.py is sequential).
    _facet(s, [(3, 26.2), (56.5, 16.2), (58, 19), (4, 29)], 0.82)
    # That end is SNAPPED, not finished — it ran out of stone before it ran
    # out of names. Carved out, so the break is in the silhouette.
    s.add(polygon(R, [(50, 9), (59, 10), (59, 15), (51, 14)]), subtract=True)
    s.add(polygon(R, [(53, 17), (60, 18), (60, 22), (54, 21)]), subtract=True)

    # --- the body, slung under the overhang --------------------------------
    s.add(ellipse(R, 32, 37, 15.0, 7.2, rot=-0.05), elevation=0.5)
    # The shoulder is the only thing touching the wall. It is swollen from it.
    s.add(ellipse(R, 24, 31.5, 9.0, 7.6), elevation=0.6)
    s.add(ellipse(R, 44, 37.0, 6.8, 5.4), elevation=0.44)   # haunch, unloaded

    # --- head, pressed to the ground ---------------------------------------
    # A thin neck drops out of the front of the shoulder and the skull lies
    # flat on the ground line, longer than it is tall, jaw down.
    s.add(capsule(R, 22.0, 37.0, 16.0, 47.0, 4.6, 4.0), elevation=0.34)
    # The skull is LONGER than the neck is thick and flatter than it is long,
    # and it reaches further left than anything else on the creature. All
    # three of those are to stop it reading as a foot on the end of a limb.
    s.add(ellipse(R, 10.0, 53.0, 9.0, 4.4), elevation=0.42)
    s.add(polygon(R, [(1.5, 50.5), (19, 47.5), (20, 55), (2.5, 58)]), elevation=0.44)
    # Blunt, flat-topped, no muzzle: a head with no front to it. A snout would
    # point somewhere, and this creature is built to point nowhere.
    _facet(s, [(2, 48.5), (18.5, 45.6), (19, 49.4), (2.5, 52.2)], 0.56)

    # --- legs: sunk, no feet -----------------------------------------------
    # They end where the ground is. It has stood here long enough to be buried
    # to the knee, and the missing feet are why the silhouette never reads as
    # "about to move". The near foreleg is the thickest thing on the creature.
    for lx, lw in ((25, 7.4), (33, 5.4), (42, 5.0), (49, 5.8)):
        s.add(column(R, lx, 41, 60, lw), elevation=0.24)
        _facet(s, [(lx + lw * 0.12, 41), (lx + lw * 0.5, 41),
                   (lx + lw * 0.5, 60), (lx + lw * 0.12, 60)], 0.18)

    # --- the names ---------------------------------------------------------
    # Three courses of short cuts along the wall. They thin out toward the
    # break: whoever was cutting them got as far as they got.
    _course(s, 26, 17.0, 23.0, n=6, elev=0.94, seed=0)
    _course(s, 24, 21.4, 21.0, n=5, elev=0.94, seed=1)
    _course(s, 17, 25.6, 13.0, n=3, elev=0.94, seed=2)
    # One cut deeper than the rest, over the shoulder that carries it.
    s.add(_cut_name(10, 24.8, 5.0, 1.4), elevation=0.92, accent=True)

    return CreatureArt(
        sprite=s,
        palette=_pal("none"),
        eye_type="none",
        eyes=[],
        stage=1,
        notes=("cantilevered name-wall with open air beneath both overhangs; "
               "head pressed flat to the ground and never lifted; legs buried "
               "to the knee with no feet drawn. NO FACE — the eye taxonomy's "
               "`none` (design/00 s5), because a wall does not have one. "
               "Renderer (s7.1): emissive grooves in the courses, and palette "
               "cycling along the cuts left-to-right so the names read in "
               "order, one at a time, forever."),
    )


# ===========================================================================
# 2. THE OPENED RELIQUARY
# ===========================================================================

@draft("stillkeeper",
       "An archive is a container, so the keeper's real body is the empty space it protects.")
def opened_reliquary() -> CreatureArt:
    """Radial topology: flat hinged plates thrown open around a core that is
    pierced clean through, with the thing it keeps floating unsupported in the
    hole.

    The four panels are at four different angles and four different states —
    one wide open, one half, one still shut over the core, one snapped off its
    hinge and hanging. That unevenness is doing the work `plans.opened_panels`
    would not: a regular rosette of plates is a snowflake, and a snowflake is
    a genre silhouette.

    The cost: the broken panel. It cannot close any more. Whatever is in there
    is in there in public now.
    """
    s = Sprite(R)

    # --- the ark -----------------------------------------------------------
    s.add(polygon(R, [(22, 20), (43, 18), (45, 45), (21, 47)]), elevation=0.6)
    # Pierced straight through. The window is off-centre — pushed toward the
    # side the broken panel used to cover. Walls left ~4px thick, which is the
    # thinnest a 64px form can be and still have an interior to shade.
    s.add(polygon(R, [(26, 24), (39, 23), (40, 41), (25, 42)]), subtract=True)

    # --- plinth, and the ground it has not left -----------------------------
    # The plinth is kept NARROW. A wide one swallows the two right-hand
    # panels, and four panels that merge into the base are one panel.
    s.add(polygon(R, [(20, 46), (44, 45), (46, 52), (18, 53)]), elevation=0.5)
    s.add(polygon(R, [(17, 52), (47, 51), (50, 60), (15, 60)]), elevation=0.42)

    # --- four panels, four states ------------------------------------------
    # Wide open, straight out to the left — the longest reach in the sprite,
    # and flat enough to read as a plate rather than a limb.
    s.add(polygon(R, [(23, 25), (3, 20), (2, 28), (23, 32)]), elevation=0.46)
    # Half open, high and right, angled up. Broad, so it reads as a plate on a
    # hinge and not as a spike — a spike is the wrong genre entirely.
    s.add(polygon(R, [(44, 23), (60, 25), (59, 33), (44, 32)]), elevation=0.34)
    # Still shut — but shut over nothing now: the lid is hinged back across
    # the top at a shallow angle, so it reads as a slab and not a chimney.
    s.add(polygon(R, [(28, 20), (41, 6), (49, 10), (39, 22)]), elevation=0.72)
    # Off its hinge and hanging, out past the edge of the plinth so the break
    # is visible in the silhouette: the asymmetric feature, and the cost.
    s.add(polygon(R, [(45, 40), (61, 47), (56, 58), (43, 47)]), elevation=0.26)

    # --- what is inside ----------------------------------------------------
    # One tablet, held by nothing, in the middle of the hole. The only convex
    # form in the creature and the only thing on it that is lit.
    s.add(ellipse(R, 32.5, 32.5, 4.2, 5.0), elevation=0.8)
    _course(s, 32.5, 30.0, 2.6, n=2, elev=0.86, seed=1)
    _course(s, 32.5, 33.4, 2.8, n=2, elev=0.86, seed=0)

    # Hinge studs down the ark's live edge, and the torn socket where the
    # fourth one used to be.
    for hy in (25.0, 31.0, 37.0):
        s.add(ellipse(R, 44.4, hy, 1.6, 1.4), elevation=0.7, accent=True)
    s.add(polygon(R, [(43, 41.5), (46, 40.8), (46, 43.8), (43, 44.4)]), elevation=0.2)

    return CreatureArt(
        sprite=s,
        palette=_pal("instrument"),
        eye_type="instrument",
        # ONE lens, set in the lid — the panel that still works. It is turned
        # up and away from its own contents.
        eyes=[Eye(43.0, 12.6, 2.2)],
        stage=1,
        notes=("stone ark pierced clean through, four hinged panels at four "
               "different angles and four different states, one snapped off. "
               "The tablet inside is unsupported and is the only lit thing. "
               "Renderer (s7.1): emissive on the held tablet plus a per-creature "
               "shader hook — the interior of the hole refracts what is behind "
               "it, so the background bends through the gap in its chest."),
    )


# ===========================================================================
# 3. THE NAME CAIRN
# ===========================================================================

@draft("stillkeeper",
       "The keeper is a tally rather than a creature — its body is the count, and the count is still going up.")
def name_cairn() -> CreatureArt:
    """Disconnected topology: five slabs with visible air between every pair,
    rising off one buried foot, each one leaning further than the last.

    Nothing holds them together. That is the sprite: the body is the *gaps*,
    which is the single most legible way a 64px shape can say "this is a
    number, not an animal". `pallreign` is the roster's other disconnected
    creature and is a diagonal chain of ellipses; this is a vertical ladder of
    flat plates, and the two do not read alike at black fill.

    Each slab is a year, and they are not the same size because the years were
    not. The top one is blank and smaller than the rest, and it is the reason
    this creature is sad rather than impressive — it has been cut in advance.
    """
    s = Sprite(R)

    # --- the foot: the only part in contact with anything --------------------
    # Small, on purpose. The stack is most of the creature and the foot is an
    # afterthought, which is what makes the whole thing look precarious.
    # Narrower than the course it carries, so the bottom slab visibly
    # overhangs it on both sides. Equal widths here and the two merge into one
    # pale mass and the creature loses its footing in the most literal way.
    s.add(polygon(R, [(20, 60), (23, 50), (39, 49), (43, 60)]), elevation=0.5)
    s.add(ellipse(R, 31, 57, 11.0, 3.6), elevation=0.44)
    # Scree banked against the low side only — it has leaned this way long
    # enough for the ground to have admitted it.
    for sx, sy, sr in ((21, 57, 3.0), (42, 58, 2.2)):
        s.add(ellipse(R, sx, sy, sr, sr * 0.7), elevation=0.3)

    # --- the stack ----------------------------------------------------------
    # (cy, half-width, half-height, lean). Widths are NOT monotone: the third
    # and fifth courses are wider than the ones under them, because those
    # years took whole families. A stack that narrows evenly is a decoration.
    # Five, not seven. A slab has to be thick enough to hold a cut with dark
    # stone above and below it — thinner than about 6px at this resolution and
    # the groove eats the whole course and the sprite goes back to gold bars.
    courses = ((46.4, 16.0, 3.2, 0.0),
               (38.0, 11.0, 3.1, 2.8),
               (29.6, 14.0, 3.2, 6.0),
               (21.2, 8.0, 2.9, 9.6),
               (13.0, 5.2, 2.4, 13.4))
    # Elevation climbs steeply up the stack rather than by a token step. The
    # shader's light comes from below-right, so the top of any 64px frame is
    # the dark side — without the lift the upper courses fall into the shadow
    # band and the last two years of the tally stop being readable.
    for i, (cy, hw, hh, lean) in enumerate(courses):
        s.add(_tablet(32, cy, hw, hh, lean), elevation=0.52 + i * 0.09)

    # --- the names ----------------------------------------------------------
    # Every course but the top one, cut as short offset dashes. Fewer per
    # course going up: fewer people were left to do the writing.
    for i, (cy, hw, hh, lean) in enumerate(courses[:-1]):
        _course(s, 32 + lean * 0.55, cy - 0.5, hw * 0.70,
                n=max(2, 6 - i), thick=1.0, elev=0.96, seed=i)
    # The top course is BLANK — cut, dressed, lifted into place and waiting.
    # Marked with a short dressing scar only, so the bare stone still shows:
    # the emptiness is the point and a gold slab would fill it in.
    s.add(_cut_name(33.5, 12.6, 2.4, 1.2), elevation=0.94, accent=True)

    return CreatureArt(
        sprite=s,
        palette=_pal("none"),
        eye_type="none",
        eyes=[],
        stage=1,
        notes=("five disconnected courses with real air between them, leaning "
               "progressively off true, on one buried foot. Widths deliberately "
               "non-monotone. The top course is blank and pre-cut. "
               "Renderer (s7.1): emissive grooves plus mesh deform — the stack "
               "settles a fraction lower every time it is looked at, and the "
               "idle animation is the gaps closing, never the creature moving."),
    )


# ===========================================================================
# 4. THE HOLLOWED KEEPER
# ===========================================================================

@draft("stillkeeper",
       "A keeper is shaped by an absence — the body closes around the exact space where what it remembers used to be.")
def hollowed_keeper() -> CreatureArt:
    """Annulus topology: the torso is a complete closed ring, so the
    silhouette has a hole punched through the middle of the creature.

    This is the loudest shape available at 64px and the roster does not have
    one — `duskwarden`'s aperture is a broken mandorla behind a body, not a
    body that *is* the ring. At 32px black fill it reads as a stone O standing
    on two unequal legs, which is not something the genre draws.

    The ring is not concentric: it is thick at the bottom and thin at the top
    left, where it has worn through almost to nothing. The cost is that the
    creature is one bad winter from being two pieces.

    The names are cut on the INSIDE face of the ring, turned inward, where
    only the missing thing could ever have read them.
    """
    s = Sprite(R)

    # --- the ring -----------------------------------------------------------
    # Irregular outer and inner octagons, with the inner one pushed up-left so
    # the stone is thick under the load and thin where it has worn.
    def _ring_pts(cx, cy, radii):
        return [(cx + math.cos(math.radians(a)) * r,
                 cy + math.sin(math.radians(a)) * r * 0.94)
                for a, r in zip(range(-90, 270, 45), radii)]

    s.add(polygon(R, _ring_pts(32, 24, (18.5, 20.0, 20.5, 19.5, 19.0, 17.5, 17.0, 18.0))),
          elevation=0.6)
    s.add(polygon(R, _ring_pts(30.5, 22.0, (12.4, 11.8, 11.2, 10.8, 10.2, 11.4, 13.2, 13.4))),
          subtract=True)

    # --- head: a blunt wedge on the ring's shoulder, tipped down ------------
    # No jaw, no muzzle, no socket. It is the shape of a head and nothing
    # more — the creature stopped needing one a long time ago.
    s.add(polygon(R, [(9, 14), (18, 7), (23, 13), (15, 20)]), elevation=0.72)
    s.add(polygon(R, [(5, 16), (12, 13), (13, 18), (6, 21)]), elevation=0.66)

    # --- legs: deliberately not a pair --------------------------------------
    # Left: one heavy column, sunk, no foot. Right: snapped short and propped
    # on a block of its own fallen lintel. A clear band of background between
    # them, so the black fill reads two legs and not a skirt.
    s.add(column(R, 22, 38, 60, 8.6), elevation=0.4)
    s.add(capsule(R, 43, 38, 46, 50, 4.2, 3.4), elevation=0.36)
    s.add(polygon(R, [(38, 50), (53, 49), (55, 60), (36, 60)]), elevation=0.3)

    # --- the arm that holds the hole in --------------------------------------
    # One spur off the upper right, bowing OUT past the rim so there is a slot
    # of background between arm and ring, then curving back in and stopping
    # short. It is not reaching for anything.
    s.add(capsule(R, 46, 11, 55, 28, 3.0, 2.6), elevation=0.52)
    s.add(capsule(R, 55, 28, 47, 41, 2.6, 2.0), elevation=0.5)

    # --- names, cut on the inner face ---------------------------------------
    # Short dashes on arcs just inside the rim, facing the empty middle.
    for a0, a1 in ((100, 160), (190, 245), (280, 335), (15, 55)):
        for k in range(3):
            t = a0 + (a1 - a0) * (k + 0.5) / 3.0
            w = (a1 - a0) / 3.0 * (0.45 + 0.15 * (k % 2))
            s.add(arc_band(R, 31, 23, 14.4, 1.7, t - w * 0.5, t + w * 0.5),
                  elevation=0.82, emissive=True)
    # The thin place in the ring, worn nearly through, where the cuts have
    # gone right past the back of the stone.
    s.add(polygon(R, [(14, 17), (20, 13), (22, 17), (16, 21)]), elevation=0.78, accent=True)

    return CreatureArt(
        sprite=s,
        palette=_pal("occluded"),
        eye_type="occluded",
        # One eye, on the wedge, and it is grown over. It has not needed to
        # look at anything since the middle of it left.
        eyes=[Eye(13.0, 14.4, 2.0)],
        stage=1,
        notes=("torso is a closed stone ring with a genuine hole in the "
               "silhouette; ring thickness uneven and worn nearly through at "
               "the upper left; legs are a sunk column and a snapped prop, not "
               "a pair. Names cut on the INNER face, turned inward. "
               "Renderer (s7.1): emissive on the inner-rim cuts plus rim "
               "lighting through the hole, so scene light passes through the "
               "creature and lands on the ground behind it."),
    )


# ===========================================================================
# 5. THE STELE GROVE
# ===========================================================================

@draft("stillkeeper",
       "A keeper of many is not one body — it is the crowd it keeps, standing where they stood.")
def stele_grove() -> CreatureArt:
    """Comb topology: five unequal uprights off one low buried mass, with a
    sixth stone fallen across them.

    The fallen stone is the important part. It turns a row of markers into a
    single structure, makes the silhouette asymmetric in one stroke, and roofs
    over three of the gaps between uprights — which converts them from notches
    into **enclosed holes**, negative space the black fill cannot lose. That
    is what keeps this off `basaltus`, which is also a bundle of columns but
    normalises to 0.76 fill and reads as a solid block.

    The argument this one makes and the others do not: the creature is plural.
    It is not a thing that remembers people, it is the people, still standing
    in their order, with one of them down and the rest holding it up.
    """
    s = Sprite(R)

    # --- the mass: one animal, at the bottom, mostly buried ------------------
    s.add(polygon(R, [(5, 60), (8, 50), (32, 45), (58, 49), (61, 60)]), elevation=0.44)
    s.add(ellipse(R, 32, 55, 25.0, 6.0), elevation=0.4)

    # --- the uprights --------------------------------------------------------
    # (x, top, width, lean). No two the same height, width or lean, and the
    # spacing is uneven — a row on a regular pitch is a fence.
    stones = ((10.0, 26, 6.0, -1.6), (21.0, 11, 7.0, -0.6), (32.0, 34, 5.4, 0.4),
              (43.0, 7, 7.6, 1.0), (54.0, 20, 6.4, 2.2))
    for i, (sx, top, w, lean) in enumerate(stones):
        base = 0.5 + i * 0.02
        s.add(polygon(R, [(sx - w * 0.5 + lean, top), (sx + w * 0.5 + lean, top - 0.9),
                          (sx + w * 0.5, 51), (sx - w * 0.5, 51)]),
              elevation=base)
        # The shaded side of a dressed stone. Without this a column shades
        # round and the row reads as pipes rather than as cut rock.
        _facet(s, [(sx + w * 0.10 + lean, top), (sx + w * 0.5 + lean, top - 0.9),
                   (sx + w * 0.5, 51), (sx + w * 0.10, 51)], base - 0.14)
        # Each has failed differently — one chipped corner apiece, alternating
        # sides so no two tops match.
        cx = sx + lean + (w * 0.42 if i % 2 else -w * 0.42)
        s.add(polygon(R, [(cx - 1.8, top - 1.4), (cx + 1.8, top - 2.0),
                          (cx + 1.6, top + 1.8), (cx - 1.6, top + 1.4)]), subtract=True)

    # --- the one that fell ---------------------------------------------------
    # It came down on the second stone's crown, skidded across the fourth, and
    # stopped against the fifth. The three gaps it now roofs are the only
    # enclosed holes in the sprite.
    s.add(capsule(R, 16.0, 9.5, 53.0, 21.5, 3.4, 2.8), elevation=0.86)
    s.add(polygon(R, [(51, 18), (57, 20), (56, 26), (50, 24)]), elevation=0.84)

    # --- the names -----------------------------------------------------------
    # One short cut per upright, each at a different height — different hands,
    # different years, and none of them line up with each other.
    for i, (sx, top, w, lean) in enumerate(stones):
        ny = top + 7 + (i * 5) % 14
        _course(s, sx + lean * 0.4, ny, w * 0.30, n=2, elev=0.9, seed=i)

    # The fallen stone's own name is face-down in the dirt. It gets NO cut and
    # NO light — only the raw break where it came off its footing. A lit line
    # along it would say the opposite of the thing this design is for.
    s.add(polygon(R, [(14.5, 7.5), (18, 6.5), (18.5, 11), (15, 12.5)]),
          elevation=0.88, accent=True)

    return CreatureArt(
        sprite=s,
        palette=_pal("none"),
        eye_type="none",
        eyes=[],
        stage=1,
        notes=("five uprights of five heights, five leans and uneven spacing "
               "off one buried mass, with a sixth fallen across them and "
               "roofing three gaps into enclosed holes. No face anywhere — the "
               "`none` motif design/00 s5 reserves for Stone. "
               "Renderer (s7.1): emissive name-cuts at five different heights, "
               "plus palette cycling along the row so the light moves stone to "
               "stone in the order they were raised, and never reaches the "
               "fallen one."),
    )
