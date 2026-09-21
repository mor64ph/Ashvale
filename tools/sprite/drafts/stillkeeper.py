"""THE ONE THAT REMEMBERS — five candidates for the first of the Still Three.

## What went wrong last round, and the correction

The previous five designs in this file were a cantilevered wall, an opened
reliquary, a cairn, a stone ring on two legs and a row of standing stones.
They were rejected, correctly: every one of them read as *architecture*. The
cause was the brief they were drawn to, which said distinctness comes from
topology — spurs, undercuts, notches, negative space — and `validate.py`
rewards exactly that, so the work optimised for shape novelty and lost the
creature. Uniqueness is a constraint to satisfy here, not a score to maximise.

So the governing rule for this pass is blunt:

> **If the first read is building, monument, bench or tool, it has failed,
> however distinct its silhouette.**

Every design below has a findable head with a face in it, a torso that reads
as a torso, limbs that attach where limbs attach, and a front and a back. The
roster's own vocabulary is the check: all 100 shipped `legacyShape` values are
animals (blob 18, bird 13, **beast 11**, golem 9, mouse 6, hound 6, serpent 6,
bug 6, wisp 5, bloom 5, mound 5, rock 4, moth 3, stone 2, titan 1). There is no
`architecture` in that list. These five are all **beast**.

## The trio

This is one of the Still Three, and a legendary trio reads as a trio because
the three share a body plan and differ in details. The shared plan is a
standing beast: four limbs, raised neck, distinct head, a trailing element
behind it, roughly 1.2-1.5x as tall as wide. `_torso`, `_leg`, `_neck` and
`_skull` below ARE that plan, and they are why these five look related to each
other and would look related to siblings drawn to the same spec. What varies is
only what the brief allows to vary:

    variant           crest / headpiece        bearing              trailing       material
    1 standing        fan of name-slates       square, head level   plated tail    shale
    2 bowed           one heavy horn swept up  head down at chest   hide drape     ash
                      and back, worn flat      height, muzzle low
    3 kneeling        stand of glass blades    forelegs folded,     tail laid flat glass
                                               head the high point  on the ground
    4 broken_crest    paired horns, one        weight back on the   whip tail with bone
                      snapped; piece carried   hocks, head raised   a stone weight
    5 veiled          low crown band + spur    neck near-vertical   membrane veil  membrane

## The creature

    Type       Memory / Stone. Memory anchors the trio; Stone is this one's.
    Resolution 64 (design/00 s7 — Corium's 128 is the only documented exception)
    Register   elite standalone, the elari / monolith / verdania slot
    Tone       old, patient, sad. It waits; it does not hunt. NOT a boss —
               no teeth, no claws, no raised hackles, no action pose.

Ashvale's load-bearing fact is that the ash kills *slowly* — Ceris's family
took nine years (`StoryBeats.Ceris`) — and every faction is an answer to how
long that takes. This creature's answer is **keep the names**. The Circle of
Stone's memorial already "carries more names than the town has doors"
(`maps.json:cs_memorial`); this is what that stone would be if it had been
alive the whole time. So every one of these carries cut names, and the cuts are
the only thing on the creature that is lit.

Menace is wrong and *animal* is right: an old stag is not menacing and is
unmistakably alive. Nothing here borrows a face, crest, marking or silhouette
from any specific creature in any other game — the material set does that work
on its own, because ash, shale, glass, bone and membrane are not what the genre
is built out of.

## What this file learned about the renderer

Two facts that cost a full iteration each, recorded so the next pass does not
pay for them again:

1. `Sprite.elevation_field()` combines with `np.maximum`, so a part added at a
   LOWER elevation than what it sits on has no effect on shading at all. The
   old `_facet` helper in this file was a no-op on every one of the five
   rejected designs. The only way to draw an incision is to raise a thin ridge
   *beside* it and let the derived contour darken the stone next to it — see
   `_seam`.
2. A trailing element that overlaps the body silhouette disappears. A drape or
   a tail has to either project clear of the outline or be lifted ABOVE the
   torso's elevation so it reads as lying over the back. Variants 2 and 5 do
   the second; 1, 3 and 4 do the first.

## Process

Judge these at 768, not at 4x. Every previous designer in this file ranked off
thumbnails and every ranking was wrong once the work was seen large: a
silhouette that is "clean at 32px" can still be a bench at 768.

    python -m tools.sprite.draft stillkeeper --sheet    # small renders

Nothing here ships. Drafts register in `draft.DRAFTS`, never in
`creature.REGISTRY`, so `python -m tools.sprite.build --check` stays at 100 of
100 and nothing reaches `game/data/` or `game/assets/`.
"""
from __future__ import annotations

import math

from .. import palette as pal
from ..canvas import Sprite, capsule, ellipse, polygon
from ..creature import CreatureArt, Eye
from ..draft import draft

R = 64

# Elevation stack, back-to-front through the animal. `canvas.shade` draws a
# contour wherever the field steps DOWN, so these numbers are what make a leg
# read as being in front of a chest instead of merging into it.
E_FAR = 0.20       # off-side limbs
E_TRAIL = 0.27     # tail held clear of the body
E_BODY = 0.44
E_HAUNCH = 0.50
E_CHEST = 0.53
E_DRAPE = 0.56     # something worn OVER the back — above the torso, under the near legs
E_NEAR = 0.60      # near-side limbs
E_NECK = 0.66
E_HEAD = 0.76
E_BROW = 0.86      # brow and cheekbone ridges; the eye sits in the trough between
E_CREST = 0.92     # the signature, and therefore the brightest thing on the animal

#: Where the feet meet the ground. Shared so the five stand on one line.
GROUND = 58.4


#: Memory core, Stone accent — design/00 s8's dual-type rule (the primary's
#: core, the secondary's accent, never a 50/50 blend). The MATERIAL varies per
#: design because the brief allows it; the TYPE does not, which is what keeps
#: these reading as one animal drawn five ways rather than as five animals.
def _pal(material: str, eye: str) -> pal.Palette:
    return pal.build(["Memory", "Stone"], material, eye)


# ===========================================================================
# the shared body plan
# ===========================================================================

def _torso(s, cx, cy, rx, ry, rot=0.0, chest=0.62, haunch=0.66, withers=0.34):
    """Barrel + deep chest + heavy haunch.

    Three masses rather than one ellipse, because a single ellipse with legs
    under it is a table. The haunch is the widest and the chest the tallest:
    that is the proportion of an old grazing animal, and it gives the back a
    line that dips behind the withers and rises again over the hip.
    """
    s.add(ellipse(R, cx, cy, rx, ry, rot=rot), elevation=E_BODY)
    s.add(ellipse(R, cx - rx * chest, cy - ry * 0.06, rx * 0.40, ry * 1.05,
                  rot=rot), elevation=E_CHEST)
    s.add(ellipse(R, cx + rx * haunch, cy + ry * 0.10, rx * 0.46, ry * 1.07,
                  rot=rot), elevation=E_HAUNCH)
    if withers:
        # The shoulder hump the neck comes out of. Without it the neck looks
        # stuck onto the back rather than growing out of it.
        s.add(ellipse(R, cx - rx * (chest - 0.10), cy - ry * 0.86,
                      rx * 0.30, ry * withers), elevation=E_CHEST + 0.02)
    return s


def _leg(s, hip, knee, foot, r_hip, r_knee, r_foot, elev, hoof=1.0):
    """A two-segment limb with a hoof on the end.

    The hoof is not decoration. The rejected designs ended their legs at a
    ground line with no foot, and that one omission is most of why they read as
    columns sunk into a plinth: a leg terminating in a widened, separately
    contoured form is standing on the ground; a leg that just stops is masonry.
    """
    s.add(capsule(R, *hip, *knee, r_hip, r_knee), elevation=elev)
    s.add(capsule(R, *knee, *foot, r_knee, r_foot), elevation=elev - 0.05)
    if hoof:
        fx, fy = foot
        w = (r_foot + 1.15) * hoof
        s.add(polygon(R, [(fx - w * 0.95, fy - 0.8), (fx + w, fy - 1.3),
                          (fx + w * 0.86, fy + 2.1), (fx - w * 0.92, fy + 2.1)]),
              elevation=elev - 0.13)
    return s


def _neck(s, pts, r0, r1, elev=E_NECK):
    """A tapering polyline from the withers to the throat. Thick where it
    leaves the chest, thin at the head — the strongest 'this is a quadruped'
    cue available in a 64px silhouette."""
    n = len(pts)
    for i in range(n - 1):
        t0, t1 = i / (n - 1), (i + 1) / (n - 1)
        s.add(capsule(R, *pts[i], *pts[i + 1],
                      r0 + (r1 - r0) * t0, r0 + (r1 - r0) * t1), elevation=elev)
    return s


def _frame(cx, cy, tilt, z):
    """Head-local coordinates in units of `z`: +x is FORWARD (leftward, since
    all five face left), +y is down the face. `tilt` swings the muzzle down.
    Returns a local->world mapping."""
    ct, st = math.cos(tilt), math.sin(tilt)

    def f(dx, dy):
        return (cx - dx * z * ct + dy * z * st,
                cy + dx * z * st + dy * z * ct)
    return f


def _skull(s, cx, cy, z, tilt=0.12, elev=E_HEAD, ear=1.0):
    """A left-facing head with a findable face.

    Cranium, cheek, muzzle, squared nose pad, dropped jaw, brow ridge,
    cheekbone, ear. The brow and the cheekbone are raised ABOVE the cranium and
    the eye goes in the trough between them: since the elevation field takes a
    max, that trough is the only way to get a dark socket out of this renderer,
    and a socket is the difference between a face and a lump.

    Returns the world position for the eye, so it cannot drift off the socket.
    """
    f = _frame(cx, cy, tilt, z)

    s.add(ellipse(R, *f(0, 0), z * 1.02, z * 0.90, rot=-tilt), elevation=elev)
    s.add(ellipse(R, *f(0.40, 0.40), z * 0.74, z * 0.56, rot=-tilt),
          elevation=elev - 0.04)                                     # cheek
    s.add(capsule(R, *f(0.55, 0.08), *f(1.62, 0.36), z * 0.62, z * 0.40),
          elevation=elev - 0.02)                                     # muzzle
    # Squared nose pad. A rounded muzzle tip is a mascot snout (design/00 s4).
    s.add(polygon(R, [f(1.50, -0.14), f(1.96, 0.04), f(1.92, 0.72), f(1.44, 0.58)]),
          elevation=elev - 0.08)
    # Jaw, dropped so the mouth line shows up as a derived contour.
    s.add(capsule(R, *f(0.30, 0.56), *f(1.42, 0.68), z * 0.48, z * 0.22),
          elevation=elev - 0.14)
    # Brow above the eye, cheekbone below it.
    s.add(polygon(R, [f(-0.16, -0.66), f(1.00, -0.34), f(0.94, -0.12), f(-0.20, -0.36)]),
          elevation=E_BROW)
    s.add(polygon(R, [f(0.16, 0.24), f(1.06, 0.14), f(1.02, 0.34), f(0.14, 0.44)]),
          elevation=E_BROW - 0.03)
    if ear:
        # Held back, not perked. Perked reads alert and cute; back-held reads
        # old and unbothered, which is the whole brief.
        s.add(polygon(R, [f(-0.40, -0.34), f(-1.22 * ear, -0.96 * ear),
                          f(-1.48 * ear, -0.28 * ear), f(-0.46, 0.22)]),
              elevation=elev - 0.03)
    return f(0.50, -0.02)


def _blade(s, root, tip, hw_root, hw_tip=None, elev=E_CREST):
    """A flat plate standing off the skull, thick at the root and thin at the
    tip.

    Tapering matters more than it sounds. Parallel-sided blades this narrow
    come out of the shader as pure outline with no interior — the first pass at
    this design produced four black sticks — while a blade that is 4px wide at
    the root has stone in the middle of it and reads as cut slate. The taper is
    also what lets several of them share a base and still separate higher up,
    which is the only way to fit a rack onto a 10px skull.
    """
    hw_tip = hw_root * 0.34 if hw_tip is None else hw_tip
    dx, dy = tip[0] - root[0], tip[1] - root[1]
    n = math.hypot(dx, dy) or 1.0
    px, py = -dy / n, dx / n
    s.add(polygon(R, [(root[0] - px * hw_root, root[1] - py * hw_root),
                      (tip[0] - px * hw_tip, tip[1] - py * hw_tip),
                      (tip[0] + px * hw_tip, tip[1] + py * hw_tip),
                      (root[0] + px * hw_root, root[1] + py * hw_root)]),
          elevation=elev)
    return s


def _seam(s, x0, y0, x1, y1, under, r=0.6):
    """A raised hairline ridge, which is how you draw a crack in this renderer.

    `elevation_field` is a max, so a groove cut below the surface is invisible;
    a ridge a little above it makes `shade` darken the stone along one side and
    the eye reads that dark line as the crack. Used sparingly — Stone in
    design/00 s8 is flat planes and sharp chips, not a texture.
    """
    s.add(capsule(R, x0, y0, x1, y1, r, r * 0.8), elevation=under + 0.11)
    return s


# ===========================================================================
# the names
# ===========================================================================

def _cut(cx, cy, half_w, thick=0.85):
    """One name, cut. A hairline with light still in the bottom of it — a fat
    glowing bar reads as a lamp."""
    return polygon(R, [(cx - half_w, cy), (cx + half_w, cy - thick * 0.35),
                       (cx + half_w, cy + thick), (cx - half_w, cy + thick * 1.35)])


def _course(s, cx, cy, half_w, n=3, thick=0.85, under=E_BODY, seed=0):
    """A line of names as SHORT OFFSET DASHES of unequal length.

    Not one continuous groove: `infernat` learned that a full-width lit band at
    this scale reads as a bright rib and flattens the form under it, while
    broken cuts read as separate words with dark stone between them. It is also
    what a list of names looks like — a row of things of different lengths.
    """
    span = half_w * 2.0
    step = span / n
    x = cx - half_w
    for i in range(n):
        w = step * (0.46 + 0.22 * ((i + seed) % 3))
        s.add(_cut(x + w * 0.5, cy + ((i + seed) % 2) * 0.35, w * 0.5, thick),
              elevation=under + 0.03, emissive=True)
        x += step
    return s


# ===========================================================================
# 1. STANDING — the one that is still there when you come back
# ===========================================================================

@draft("stillkeeper",
       "An old shale grazer standing square with a rack of name-slates off its brow, head level, watching you.")
def keeper_standing() -> CreatureArt:
    """**What it is, in plain words:** a tall old four-legged browsing animal
    of shale, standing square on all four feet with its neck up and its head
    level. Off its brow it carries a rack of thin upright slate blades swept
    back over the neck, like a fan of tablets grown out of the skull, and every
    blade has names cut into it. A heavy plated tail hangs clear of the
    hindquarters and reaches the ground.

    The bearing is the point: not braced, not lowered, not moving. All four
    feet planted and the head level. It has been standing here.
    """
    s = Sprite(R)

    # --- trailing element: a plated tail, hanging clear ----------------------
    # Held OUT from the rump so there is background between tail and haunch,
    # and between tail and hind leg. A trailing element that merely touches the
    # body outline is absorbed by it (see the module notes) — it needs air on
    # two sides or it is not in the silhouette at all.
    tail = [(45.0, 29.6), (51.6, 35.4), (53.8, 44.0), (52.2, 53.4)]
    for i in range(len(tail) - 1):
        s.add(capsule(R, *tail[i], *tail[i + 1], 3.0 - i * 0.5, 2.5 - i * 0.5),
              elevation=E_TRAIL)
    for i, (tx, ty, w) in enumerate(((51.0, 34.6, 2.6), (53.4, 41.0, 2.5),
                                     (53.6, 47.6, 2.3), (52.2, 53.2, 2.0))):
        s.add(polygon(R, [(tx - w, ty - 1.5), (tx + w, ty - 2.3),
                          (tx + w * 0.86, ty + 2.1), (tx - w * 0.92, ty + 2.7)]),
              elevation=E_TRAIL + 0.06 + i * 0.01)

    # --- off-side limbs ------------------------------------------------------
    _leg(s, (30.8, 37.2), (30.2, 46.6), (29.8, 55.8), 2.5, 1.8, 1.4, E_FAR)
    _leg(s, (37.2, 37.8), (38.8, 46.0), (38.4, 55.8), 2.7, 1.9, 1.5, E_FAR)

    # --- body ----------------------------------------------------------------
    _torso(s, 33.2, 35.0, 10.9, 7.5, rot=-0.03)

    # --- near-side limbs, planted square -------------------------------------
    # The deliberate stance asymmetry: the near foreleg is set a little forward
    # of its partner, which is what an animal that has stood a long time does
    # with its weight.
    _leg(s, (25.4, 36.6), (23.4, 46.8), (22.2, GROUND - 2.0), 3.4, 2.4, 1.9, E_NEAR)
    _leg(s, (42.2, 37.6), (46.0, 45.8), (45.8, GROUND - 2.0), 3.8, 2.5, 2.0, E_NEAR)

    # --- neck and head -------------------------------------------------------
    _neck(s, [(27.0, 29.2), (23.4, 22.6), (21.0, 17.8)], 5.2, 3.5)
    eye = _skull(s, 18.2, 15.2, 4.9, tilt=0.14)

    # --- the crest: a rack of name-slates ------------------------------------
    # Rooted ON the skull and swept back over the neck, not standing on top of
    # the head: a crest above the face swallows the face, which is exactly what
    # the first attempt at this design did. Four blades of four lengths and
    # four angles — a regular fan is a decoration, an irregular one is growth.
    # Root half-widths of 2.6-3.2 are not a style choice: below about 2.5 a
    # blade at 64px is all outline and no interior, and the first two passes at
    # this design came out as four black sticks that read as antlers.
    blades = (((15.6, 12.4), (14.2, 4.6), 2.60, 1.30),
              ((19.2, 11.6), (22.6, 2.2), 3.10, 1.45),   # tallest
              ((22.0, 14.8), (26.4, 12.6), 2.70, 1.60),  # BROKEN — stops early
              ((21.4, 16.6), (32.4, 13.4), 2.40, 1.10))  # longest, most swept
    for root, tip, hw, hwt in blades:
        _blade(s, root, tip, hw, hw_tip=hwt)
    # The break face, dressed flat, so the third blade reads as snapped rather
    # than as a blade that was always short. The only accent on the animal —
    # everything else gold here is a cut name.
    s.add(polygon(R, [(25.6, 11.2), (27.0, 11.6), (26.6, 13.6), (25.2, 13.2)]),
          elevation=E_CREST + 0.03, accent=True)

    # --- the names -----------------------------------------------------------
    for i, (root, tip, hw, hwt) in enumerate(blades):
        for k in range(1 if i == 2 else 3):
            t = 0.26 + 0.22 * k
            s.add(_cut(root[0] + (tip[0] - root[0]) * t,
                       root[1] + (tip[1] - root[1]) * t,
                       (hw + (hwt - hw) * t) * 0.58, 0.75),
                  elevation=E_CREST + 0.03, emissive=True)
    # A dressed plane over the ribs, raised so the shader draws its lower edge
    # as a contour. Stone in design/00 s8 is flat planes and sharp chips, and
    # without one of these the barrel comes out of the shader as a single
    # unbroken light band with no form in it at all.
    s.add(polygon(R, [(26.0, 31.0), (40.0, 29.4), (43.4, 33.0), (40.0, 38.8),
                      (28.4, 39.0)]), elevation=E_BODY + 0.13)
    # A course along that plane, and one shorter under it. The body carries
    # fewer names than the crest does: the crest is the record, the flank is
    # the habit.
    _course(s, 34.0, 34.0, 6.6, n=4, under=E_BODY + 0.13, seed=1)
    _course(s, 36.4, 41.0, 4.6, n=3, under=E_BODY, seed=2)
    _seam(s, 28.0, 32.4, 30.0, 38.6, E_BODY + 0.13, r=0.55)

    return CreatureArt(
        sprite=s,
        palette=_pal("shale", "instrument"),
        eye_type="instrument",
        eyes=[Eye(*eye, 1.6)],
        stage=1,
        notes=("standing shale beast, square stance, neck up, head level; crest "
               "is a rack of four back-swept name-slates with the third snapped "
               "short; heavy plated tail held clear of the rump and reaching the "
               "ground. Renderer (s7.1): emissive name-cuts, plus palette "
               "cycling along the crest so the names light one blade at a time, "
               "front to back, and never reach the broken one."),
    )


# ===========================================================================
# 2. BOWED — the one that is reading the ground
# ===========================================================================

@draft("stillkeeper",
       "The same animal with its head down at chest height under one great worn horn, wearing an ash-hide drape.")
def keeper_bowed() -> CreatureArt:
    """**What it is, in plain words:** the same beast, older, with its neck
    arched down so the head hangs at chest height and the muzzle points at the
    ground — the posture of a big animal reading something it has read a
    thousand times. A single heavy horn leaves the brow, sweeps up and back
    over the whole length of the neck, and is worn flat along the underside
    where it has been rubbed against stone for years. Over its hindquarters it
    wears a drape of ash-matted hide that falls past the hocks, torn open on
    the near hip.

    Bowed is not the same as beaten: the horn goes up. The head is the lowest
    thing on the animal and the crest is the highest, and the line between them
    is the whole design.
    """
    s = Sprite(R)

    # --- off-side limbs ------------------------------------------------------
    _leg(s, (30.4, 37.6), (29.8, 47.0), (29.6, 55.8), 2.5, 1.8, 1.4, E_FAR)
    _leg(s, (37.4, 38.2), (39.0, 46.4), (38.6, 55.8), 2.7, 1.9, 1.5, E_FAR)

    # --- body: dropped at the front so the whole line runs downhill ----------
    _torso(s, 33.4, 35.6, 10.8, 7.4, rot=-0.10, withers=0.30)

    # --- trailing element: the drape, worn OVER the back ---------------------
    # Lifted above the torso's elevation (module notes) so it reads as
    # something lying ON the animal, projecting ~6px past the rump so it exists
    # in the silhouette, and — the part that makes it legible — hemmed ABOVE
    # the hocks, so the legs come out from under it against clean background.
    # A drape that reaches the ground is just a wider body.
    # Front edge set ABOVE the back line, so the silhouette steps up behind the
    # withers: that step is what says "worn" rather than "wider here".
    s.add(polygon(R, [(29.8, 27.4), (42.0, 26.2), (50.0, 31.0), (53.0, 39.4),
                      (50.0, 45.4), (39.0, 46.4), (35.5, 40.4), (30.8, 33.0)]),
          elevation=E_DRAPE)
    # Hem teeth of five different lengths. An even hem is a hoop skirt; an
    # uneven one is a hide that has been worn through in different places, and
    # the zigzag is the only thing at this scale that says cloth.
    for fx, depth in ((39.8, 3.0), (42.6, 6.2), (45.4, 2.4), (48.0, 5.4), (50.6, 3.4)):
        s.add(polygon(R, [(fx - 1.5, 44.0), (fx + 1.5, 44.4),
                          (fx + 0.5, 45.6 + depth), (fx - 1.0, 45.0 + depth)]),
              elevation=E_DRAPE - 0.02)
    # The tear — carved, so the near hip shows through it in the black fill.
    s.add(polygon(R, [(40.5, 38.0), (45.5, 41.6), (44.5, 47.0), (40.0, 43.0)]),
          subtract=True)
    # Folds in the hide, as raised ribs rather than drawn lines.
    _seam(s, 34.0, 31.6, 40.0, 42.0, E_DRAPE, r=0.55)
    _seam(s, 44.0, 29.6, 48.6, 38.0, E_DRAPE, r=0.5)

    # --- near-side limbs, coming out from under the drape --------------------
    _leg(s, (25.0, 37.0), (23.0, 47.0), (22.0, GROUND - 2.0), 3.4, 2.4, 1.9, E_NEAR)
    _leg(s, (42.4, 38.0), (46.0, 46.2), (45.6, GROUND - 2.0), 3.8, 2.5, 2.0, E_NEAR)

    # --- neck, arched down ---------------------------------------------------
    # Up out of the withers, then over and down. The rise before the fall is
    # what makes it an arch rather than a slump.
    _neck(s, [(27.0, 30.0), (22.8, 22.8), (19.4, 23.8)], 5.2, 3.5)
    eye = _skull(s, 16.0, 27.2, 4.8, tilt=0.55)

    # --- the crest: one great horn -------------------------------------------
    # Off the brow, up and back over the whole length of the neck. Blunt at the
    # tip: a point is a weapon and this creature has none. The head is the
    # lowest thing on the animal and the horn is the highest, and the line
    # between them is the design.
    horn = [(17.0, 23.0), (15.2, 15.2), (19.8, 8.4), (26.8, 5.6), (32.6, 9.0)]
    for i in range(len(horn) - 1):
        s.add(capsule(R, *horn[i], *horn[i + 1], 3.2 - i * 0.5, 2.8 - i * 0.5),
              elevation=E_CREST - i * 0.01)
    # Worn flat along the underside — a dressed face, not a round tube.
    s.add(polygon(R, [(18.6, 11.8), (24.8, 8.2), (31.8, 10.2), (31.0, 12.0),
                      (24.8, 10.2), (20.0, 13.6)]), elevation=E_CREST + 0.02)
    # Growth rings at the root, like a tree's. This horn is the calendar.
    for rx0, ry0 in ((16.2, 20.2), (15.6, 17.4)):
        s.add(_cut(rx0, ry0, 2.4, 0.8), elevation=E_CREST + 0.04, accent=True)

    # --- the names -----------------------------------------------------------
    for i, (hx, hy, hw) in enumerate(((16.4, 13.2, 1.8), (21.6, 8.8, 2.0),
                                      (28.2, 7.6, 2.0))):
        _course(s, hx, hy, hw, n=2, thick=0.78, under=E_CREST, seed=i)
    _course(s, 29.4, 33.0, 4.6, n=3, under=E_BODY, seed=0)
    _course(s, 26.0, 37.0, 3.2, n=2, under=E_BODY, seed=2)

    return CreatureArt(
        sprite=s,
        palette=_pal("ash", "occluded"),
        eye_type="occluded",
        # Ash-crusted over. The cost (design/00 s2 q3): it has looked at the
        # same piece of ground long enough to go blind on it.
        eyes=[Eye(*eye, 1.8)],
        stage=1,
        notes=("head bowed to chest height, muzzle low; one great horn off the "
               "brow sweeping up and back the whole length of the neck, worn "
               "flat underneath, growth rings at the root; ash-hide drape over "
               "the hindquarters falling past the hocks and torn open on the "
               "near hip. Renderer (s7.1): emissive cuts along the horn, plus a "
               "per-creature shader hook — the drape sheds a thin fall of ash "
               "from its hem that dissolves before it lands."),
    )


# ===========================================================================
# 3. KNEELING — the one that went down and did not get up
# ===========================================================================

@draft("stillkeeper",
       "Knelt on its forelegs and never rose, holding its head higher than any of the other four.")
def keeper_kneeling() -> CreatureArt:
    """**What it is, in plain words:** the same beast with its forelegs folded
    under it and its knees on the ground, hindquarters still up, so the back
    runs uphill from front to rear. The neck is lifted clear of the fold and
    the head is the highest thing on the animal. Out of the crown grows a
    narrow stand of thin glass blades, like a clump of reeds, one of which has
    come down and lodged across the others. The tail is laid out flat along the
    ground behind, jointed, and curls up at the very tip.

    Kneeling is the bearing that says *waiting* without saying *tired*: the
    head never went down with the knees.
    """
    s = Sprite(R)

    # --- trailing element: a tail laid flat ----------------------------------
    # Jointed segments along the ground, curling UP at the end — the curl is
    # what stops a horizontal tail reading as a kerbstone, and the tip is the
    # one part of it with background on three sides.
    # The curl is deliberately up-and-BACK rather than further right: height is
    # cheap here and width is not, and a tip with background on three sides is
    # the only part of a ground-level tail that survives the black fill.
    seg = ((45.0, 42.4, 3.0), (49.2, 47.4, 2.7), (52.4, 51.6, 2.4),
           (53.8, 47.6, 1.9), (52.2, 43.8, 1.5))
    for i in range(len(seg) - 1):
        s.add(capsule(R, seg[i][0], seg[i][1], seg[i + 1][0], seg[i + 1][1],
                      seg[i][2] * 0.70, seg[i + 1][2] * 0.70), elevation=E_TRAIL - 0.03)
    for i, (tx, ty, w) in enumerate(seg):
        s.add(ellipse(R, tx, ty, w, w * 0.74, rot=0.7), elevation=E_TRAIL + i * 0.015)

    # --- off-side limbs ------------------------------------------------------
    _leg(s, (37.4, 38.8), (40.0, 46.6), (39.4, 55.8), 2.7, 1.9, 1.5, E_FAR)
    # Far foreleg, folded. Kept thin and set well back of the near one: two
    # thick folds side by side merge into a single shapeless mass, which is
    # what the previous pass did to the whole front of this creature.
    s.add(capsule(R, 30.6, 41.6, 28.2, 51.6, 2.2, 1.8), elevation=E_FAR)
    s.add(capsule(R, 28.6, 52.6, 35.0, 54.8, 1.7, 1.4), elevation=E_FAR - 0.03)

    # --- body: front down, rear up -------------------------------------------
    _torso(s, 34.0, 37.6, 10.8, 7.4, rot=-0.20, withers=0.32)

    # --- near-side limbs: the fold -------------------------------------------
    # Two segments meeting at a hard angle is what reads as a joint; the knee
    # pad is where the weight actually is, and the folded hoof beyond it is
    # what stops the fold reading as a snapped leg.
    s.add(capsule(R, 26.8, 41.2, 23.4, 51.8, 3.2, 2.4), elevation=E_NEAR)
    s.add(ellipse(R, 23.0, 53.4, 3.0, 2.6), elevation=E_NEAR + 0.05)      # knee pad
    s.add(capsule(R, 23.6, 54.4, 31.6, 56.6, 2.1, 1.6), elevation=E_NEAR - 0.06)
    s.add(polygon(R, [(30.8, 54.6), (34.8, 55.4), (34.2, 58.0), (30.4, 57.4)]),
          elevation=E_NEAR - 0.14)                                         # folded hoof
    _leg(s, (42.6, 39.4), (46.6, 46.8), (45.6, GROUND - 2.0), 3.8, 2.5, 2.0, E_NEAR)

    # --- neck and head, lifted clear of the fold -----------------------------
    _neck(s, [(27.6, 32.0), (24.6, 25.0), (22.6, 20.4)], 5.2, 3.5)
    eye = _skull(s, 19.8, 17.6, 4.9, tilt=0.06)

    # --- the crest: a stand of glass blades ----------------------------------
    # Vertical, unequal and sharing one base, out of the CROWN rather than the
    # brow, so at black fill it is a tuft and not a fan — which is what keeps
    # it clear of variant 1 at a glance.
    blades = (((16.2, 14.8), (14.6, 6.8), 2.10),
              ((19.4, 14.0), (19.8, 3.4), 2.30),
              ((22.4, 15.0), (25.0, 7.0), 2.10))
    for root, tip, hw in blades:
        _blade(s, root, tip, hw, hw_tip=0.60)
    # The one that came down, lodged across the rest: the asymmetry, and the
    # only diagonal in an otherwise vertical crest.
    s.add(capsule(R, 12.8, 10.6, 27.0, 6.6, 1.1, 0.65), elevation=E_CREST + 0.05)

    # --- the names -----------------------------------------------------------
    # Down the blades — in glass rather than cut into stone, so this is the one
    # variant where they run vertically.
    for i, (root, tip, hw) in enumerate(blades):
        for k in range(3):
            t = 0.24 + 0.22 * k
            s.add(_cut(root[0] + (tip[0] - root[0]) * t,
                       root[1] + (tip[1] - root[1]) * t, hw * (0.62 - 0.30 * t), 0.7),
                  elevation=E_CREST + 0.03, emissive=True)
    # The dressed plane over the ribs (see variant 1) — here it follows the
    # uphill line of the back, which is what sells the kneel.
    s.add(polygon(R, [(27.4, 36.0), (40.4, 31.4), (44.0, 35.0), (41.0, 41.4),
                      (29.6, 43.4)]), elevation=E_BODY + 0.13)
    _course(s, 34.6, 36.6, 6.0, n=4, under=E_BODY + 0.13, seed=1)
    _course(s, 31.4, 41.8, 3.4, n=2, under=E_BODY + 0.13, seed=0)
    _seam(s, 38.6, 33.4, 41.0, 40.4, E_BODY + 0.13, r=0.5)

    return CreatureArt(
        sprite=s,
        palette=_pal("glass", "instrument"),
        eye_type="instrument",
        eyes=[Eye(*eye, 1.6)],
        stage=1,
        notes=("forelegs folded, knees on the ground, hindquarters up so the "
               "back runs uphill; the head is the highest point on the animal. "
               "Crest is a narrow stand of glass blades with one fallen across "
               "the others. Tail laid flat along the ground, curling at the tip. "
               "Renderer (s7.1): emissive in the blades, plus a per-creature "
               "shader hook — the glass refracts, so the crest carries a thin "
               "doubled image of whatever is standing in front of it."),
    )


# ===========================================================================
# 4. BROKEN CREST — the one carrying its own horn
# ===========================================================================

@draft("stillkeeper",
       "Both horns swept back, one snapped clean; it still carries the broken half lashed to its shoulder.")
def keeper_broken_crest() -> CreatureArt:
    """**What it is, in plain words:** the same beast standing with its weight
    settled back onto the hocks and its head raised and tipped back a little —
    the way a browsing animal lifts when it hears you but has not decided you
    matter. It has a pair of horns swept back over the shoulders. The near one
    is whole. The off one ends in a clean break a third of the way along, and
    the missing length is still on the creature, lashed along the shoulder with
    two turns of cable and carried there. The tail is a thin whip with a stone
    weight on the end that hangs and does not swing.

    The animal that kept the broken piece is the entire pitch for this one.
    """
    s = Sprite(R)

    # --- trailing element: the weighted whip tail ----------------------------
    whip = [(44.8, 29.6), (51.0, 33.2), (54.2, 40.4), (53.6, 47.0)]
    for i in range(len(whip) - 1):
        s.add(capsule(R, *whip[i], *whip[i + 1], 2.4 - i * 0.45, 2.0 - i * 0.45),
              elevation=E_TRAIL)
    s.add(ellipse(R, 53.2, 51.4, 3.2, 4.2), elevation=E_TRAIL + 0.05)   # the weight
    s.add(polygon(R, [(51.6, 50.4), (54.6, 50.6), (54.4, 51.8), (51.4, 51.6)]),
          elevation=E_TRAIL + 0.09, accent=True)

    # --- off-side limbs ------------------------------------------------------
    _leg(s, (30.8, 36.4), (30.2, 46.2), (29.8, 55.8), 2.5, 1.8, 1.4, E_FAR)
    _leg(s, (37.4, 37.0), (39.6, 45.4), (38.4, 55.8), 2.7, 1.9, 1.5, E_FAR)

    # --- body, sat back over the hocks ---------------------------------------
    _torso(s, 33.8, 34.4, 10.8, 7.5, rot=0.05, withers=0.36)

    # --- near-side limbs: weight back ----------------------------------------
    # Forelegs raked forward and unloaded, hind legs drawn under and bent hard
    # at the hock. That stance reads "settled" rather than "about to move".
    _leg(s, (25.6, 36.0), (23.0, 46.2), (22.2, GROUND - 2.0), 3.4, 2.4, 1.9, E_NEAR)
    _leg(s, (42.6, 37.0), (47.4, 44.6), (45.8, GROUND - 2.0), 3.9, 2.6, 2.0, E_NEAR)

    # --- neck and head, raised and tipped back -------------------------------
    _neck(s, [(27.2, 28.2), (23.4, 20.6), (21.2, 15.6)], 5.0, 3.4)
    eye = _skull(s, 18.6, 13.2, 4.9, tilt=-0.12)

    # --- the crest: two horns, one broken ------------------------------------
    near = [(17.2, 9.6), (14.6, 5.0), (19.8, 2.6), (27.0, 4.2), (31.4, 9.2)]
    for i in range(len(near) - 1):
        s.add(capsule(R, *near[i], *near[i + 1], 2.7 - i * 0.38, 2.3 - i * 0.38),
              elevation=E_CREST)
    # Off horn: same root, same curve, stops dead.
    far = [(20.4, 11.0), (18.6, 6.8), (23.0, 5.0)]
    for i in range(len(far) - 1):
        s.add(capsule(R, *far[i], *far[i + 1], 2.2 - i * 0.35, 1.9 - i * 0.35),
              elevation=E_CREST - 0.06)
    # The break face — flat, and the only accent on the crest.
    s.add(polygon(R, [(22.4, 4.2), (24.0, 4.6), (23.7, 5.9), (22.1, 5.5)]),
          elevation=E_CREST + 0.03, accent=True)

    # --- the piece it kept ----------------------------------------------------
    # Laid across the base of the neck with two turns of cable, break-end
    # forward, so BOTH ends project past the body outline. A carried object
    # drawn inside the silhouette is just a marking on the shoulder.
    s.add(capsule(R, 20.8, 33.0, 27.0, 28.6, 2.6, 2.1), elevation=E_NECK + 0.04)
    s.add(capsule(R, 27.0, 28.6, 32.6, 24.8, 2.1, 1.3), elevation=E_NECK + 0.04)
    s.add(capsule(R, 26.0, 32.0, 27.6, 28.0, 0.6, 0.6),
          elevation=E_NECK + 0.09, accent=True)     # the one turn of cable

    # --- the names -----------------------------------------------------------
    # The whole horn only. The broken one is blank past the break — the record
    # stops where the horn does, which is the sad part.
    for i, (hx, hy, hw) in enumerate(((15.8, 6.8, 1.6), (21.8, 4.0, 1.8),
                                      (28.4, 5.8, 1.7))):
        _course(s, hx, hy, hw, n=2, thick=0.72, under=E_CREST, seed=i)
    _course(s, 23.4, 31.2, 1.8, n=2, thick=0.7, under=E_NECK + 0.04, seed=1)
    # The dressed plane over the ribs (see variant 1).
    s.add(polygon(R, [(27.0, 30.6), (40.6, 29.4), (44.0, 32.8), (40.8, 38.4),
                      (29.4, 38.6)]), elevation=E_BODY + 0.13)
    _course(s, 34.6, 33.6, 6.2, n=4, under=E_BODY + 0.13, seed=2)
    _seam(s, 38.8, 31.4, 40.8, 37.6, E_BODY + 0.13, r=0.5)

    return CreatureArt(
        sprite=s,
        palette=_pal("bone", "slit"),
        eye_type="slit",
        # Kept small. `slit`'s colour is the same gold as the cut names, and at
        # 1.5px radius it comes out as a square blob that reads as one more
        # marking rather than as an eye.
        eyes=[Eye(*eye, 1.1)],
        stage=1,
        notes=("weight settled back over the hocks, head raised and tipped "
               "back; paired back-swept horns with the off-side one snapped a "
               "third of the way along, and the broken length lashed along the "
               "shoulder with two turns of cable; whip tail with a stone weight. "
               "Renderer (s7.1): emissive cuts that stop at the break, plus mesh "
               "deform — the idle is the tail weight settling and the cable "
               "creaking, and nothing else on the animal moving at all."),
    )


# ===========================================================================
# 5. VEILED — the one under the ash-veil
# ===========================================================================

@draft("stillkeeper",
       "Neck near-vertical under a plain stone crown, with a membrane veil falling from skull to ground.")
def keeper_veiled() -> CreatureArt:
    """**What it is, in plain words:** the same beast standing tall with its
    neck nearly vertical — the tallest and narrowest of the five. Instead of
    horns it wears a low plain band of stone around the skull, with one spur
    off the back of it, and from that spur a veil of ash-stiffened membrane
    falls the whole length of the animal: down the back of the neck, over the
    spine, and off the rump to the ground behind. The veil is the trailing
    element, and no tail shows under it.

    The veil is torn away on the near side from the hip down, so one flank and
    one hind leg stand out of it uncovered. It reads as an animal wearing
    something it has been wearing for a very long time.
    """
    s = Sprite(R)

    # --- off-side limbs ------------------------------------------------------
    _leg(s, (31.4, 38.4), (30.8, 47.2), (30.6, 55.8), 2.4, 1.7, 1.4, E_FAR)
    _leg(s, (37.6, 38.8), (39.2, 47.0), (38.8, 55.8), 2.6, 1.8, 1.4, E_FAR)

    # --- body: narrower than the others, which is what buys the height -------
    _torso(s, 33.8, 36.0, 9.9, 7.3, rot=-0.02, chest=0.60, haunch=0.64,
           withers=0.36)

    # --- trailing element: the veil, lying OVER the back ---------------------
    # One long panel from the crown spur to the ground behind the rump: outer
    # edge down the right, inner edge back up the left, and a trailing tip that
    # runs out along the ground past everything else. That tip is the part with
    # background on three sides, and therefore the part that survives the black
    # fill — the rest of the veil is only legible because of it.
    # The panel is held 2-3px OFF the back of the neck rather than laid against
    # it. That gap is the whole reason the veil exists in the black fill at
    # all: on the previous pass the panel followed the neck line exactly, and
    # the silhouette swallowed it whole.
    s.add(polygon(R, [(27.8, 9.0), (34.0, 19.0), (41.0, 26.5), (48.0, 33.0),
                      (53.0, 44.0), (55.0, 56.0), (55.6, 58.4), (48.4, 58.4),
                      (48.0, 47.0), (45.6, 37.0), (39.0, 29.5), (32.6, 22.0),
                      (26.4, 12.0), (24.0, 10.0)]),
          elevation=E_DRAPE)
    for hx in (50.4, 53.6):
        s.add(polygon(R, [(hx - 1.4, 54.4), (hx + 1.4, 54.8),
                          (hx + 0.5, 58.6), (hx - 0.9, 58.2)]), elevation=E_DRAPE - 0.02)
    # Folds — raised ribs, since a groove would be invisible (module notes).
    # Added BEFORE the carving below: a seam laid across a slot fills it back
    # in, which is how the first attempt at that slot came to do nothing.
    _seam(s, 29.6, 13.0, 36.0, 23.0, E_DRAPE, r=0.55)
    _seam(s, 40.0, 27.6, 46.4, 35.0, E_DRAPE, r=0.5)
    _seam(s, 51.0, 41.0, 53.0, 53.0, E_DRAPE, r=0.5)
    # The tear up the near side, from hem to hip. Carved before the near legs
    # are added, so the leg is drawn back in over it.
    s.add(polygon(R, [(48.6, 40.0), (52.4, 46.0), (51.4, 53.0), (48.2, 47.0)]),
          subtract=True)
    # A slot of daylight between the hind leg and the falling veil.
    #
    # Without it the two touch and the whole rear quarter comes out of the
    # black fill as one pale mass — which is what happened to both the drape
    # and the veil on the earlier passes. `infernat` carves its vent slots for
    # the same reason: at 64px a contour is not a separation, background is.
    s.add(polygon(R, [(46.4, 44.0), (48.4, 45.0), (48.8, 58.4), (46.6, 58.4)]),
          subtract=True)

    # --- near-side limbs, out in front of the veil ---------------------------
    _leg(s, (27.2, 38.0), (25.6, 47.6), (24.8, GROUND - 2.0), 3.2, 2.3, 1.9, E_NEAR)
    _leg(s, (41.6, 39.0), (44.6, 47.2), (44.0, GROUND - 2.0), 3.6, 2.4, 1.9, E_NEAR)

    # --- neck: near vertical --------------------------------------------------
    _neck(s, [(28.4, 30.6), (25.4, 21.4), (23.8, 15.4)], 4.9, 3.3)
    eye = _skull(s, 21.4, 12.8, 4.6, tilt=0.22, ear=0.8)

    # --- the crest: a plain crown band ---------------------------------------
    # Deliberately the quietest headpiece of the five. Its identity at a glance
    # is the veil, and a loud crown would fight the veil for the eye.
    s.add(polygon(R, [(17.2, 11.0), (26.0, 8.0), (26.6, 10.8), (17.8, 13.6)]),
          elevation=E_CREST)
    for px, py in ((19.8, 8.4), (23.6, 7.0)):
        s.add(polygon(R, [(px - 1.4, py + 1.6), (px, py - 3.6), (px + 1.4, py + 1.2)]),
              elevation=E_CREST + 0.02)
    # The spur the veil hangs from, out the back of the crown.
    s.add(capsule(R, 25.4, 9.6, 28.6, 12.0, 1.9, 1.3), elevation=E_CREST - 0.02)

    # --- the names -----------------------------------------------------------
    # Around the crown band, then down the veil itself — the only variant where
    # the names are written on something soft.
    _course(s, 21.4, 11.2, 4.0, n=3, thick=0.78, under=E_CREST, seed=0)
    for i, (vx, vy, hw) in enumerate(((31.6, 18.4, 1.5), (39.4, 27.0, 1.9),
                                      (47.6, 36.4, 2.0), (51.4, 48.0, 2.0))):
        _course(s, vx, vy, hw, n=2, thick=0.8, under=E_DRAPE, seed=i)

    return CreatureArt(
        sprite=s,
        palette=_pal("membrane", "occluded"),
        eye_type="occluded",
        eyes=[Eye(*eye, 1.7)],
        stage=1,
        notes=("tallest and narrowest of the five; neck near-vertical under a "
               "low plain stone crown with a single back-spur; a membrane veil "
               "runs from that spur down the neck, over the spine and off the "
               "rump to the ground, torn open on the near hip. No tail shows. "
               "Renderer (s7.1): emissive names on the veil, plus rim lighting "
               "through it — the membrane is thin enough that scene light comes "
               "through from behind and the names read backwards from the far "
               "side."),
    )
