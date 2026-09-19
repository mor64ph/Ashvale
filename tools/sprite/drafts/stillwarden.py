"""The third of the Still Three — THE ONE THAT ENDURES.  (Memory/Ember, 64px)

Five candidates. Pick one.

The brief, restated so the drafts can be judged against it rather than against
taste: Ashvale's load-bearing fact is that **the ash kills slowly** — Ceris's
family took nine years (`05-STORY-BIBLE` §1) — and every faction is an answer
to *how long it takes*. The Still Three are the three things a person needs to
last a slow dying. This one is **endurance**: it keeps going after the reason
to has gone. Not hope. Hope looks forward; this does not look at anything.
Elder Tovak's entire creed — *stand up* — is a human echo of it, and the
Circle of Stone's memorial reads `"WE ENDURED."` in the past tense, which is
the tone: a thing that is still here and has stopped expecting a reward for it.

So: **tired and still standing.** Nothing triumphant, nothing defiant. Every
draft below is allowed to look beaten. None of them is allowed to look proud.

WHY THESE FIVE SHAPES AND NOT OTHERS
------------------------------------
Ember is the most crowded type on the shipped roster (18 of 100), and its 64px
finals have already claimed the obvious burning silhouettes:

    infernat      a vented chimney with legs
    ashguard      a low solid bulwark, head hidden
    ashsovran     a radiating six-petal censer on legs
    scaldtitan    a long sagging quadruped flowing downhill
    driftmaw      delta wings with a frontal maw gap
    magmalith     a cobble caught mid-topple on a prop limb
    ashreign      a body that frays upward into its own updraft

Between them those cover *big*, *armoured*, *radiant*, *melting* and *flying*.
`design/00` §3 is explicit that distinctness comes from **topology** — spurs,
undercuts, notches, negative space — and never from proportion, because
`validate.check_roster_uniqueness` crops to the bounding box and resamples
before comparing, so "same shape, bigger" is the same shape. Each draft here
therefore leads with a hole, a notch or a spur that nothing on the roster has:

    banked_fast     an arch punched clean through the base — a closed ring
    stakebound      nine spars passing through the body, above and below
    scarbridge      five perforations, three of them bridged and two not
    lintelbearer    a horizontal beam over an enclosed window of empty space
    hollow_vigil    a standing shell slotted open, held apart from inside

EMISSIVE
--------
`validate.check_emissive_spread` and `canvas.BUDGET` are the constraint that
shaped the lighting here more than anything else. A legendary that glows all
over reads as a lamp, not a creature, and above 20% lit coverage
`canvas.emissive_map` simply dims every lit pixel to hold the total — so a
bright design and a modest one arrive at the same place, and the modest one
keeps its contrast. More to the point it would be *wrong*: this creature is
the ember that has NOT gone out in a basin that has been cold for a
generation. If it burned freely it would be a furnace, and the argument dies.
Every draft holds lit coverage in the 3–9% band and spends it on one idea.

TYPE AND PALETTE
----------------
Memory/Ember, Memory primary — Memory anchors all three of the trio, Ember is
this one's alone. `design/00` §8 gives dual types the primary's core and the
secondary's accent, so `pal.build(["Memory", "Ember"], ...)` yields a dusty
Memory rose for the body and a true Ember orange for whatever is still lit.
That pairing is the whole creature in two colours: the body is a memory of a
thing, the light in it is not.

Material varies per draft — ash, soot, slag, shale, husk — which spreads
`pal.emissive_gain` from 0.30 (hollow_vigil, husk) to 0.78 (scarbridge, slag).
That spread is deliberate: `check_emissive_spread` fails a roster whose dimmest
lit species is more than 55% as bright as its brightest, and five candidates
that all landed on `slag` would be five candidates with one lighting idea.

One thing found while doing it, and worth knowing before picking:

    **material barely moves the body colour of a Memory-primary creature.**

`pal.build` derives `base` from the type core alone; `MATERIALS` only scales
saturation about the pixel's own luma and shifts the shadow/light spread. The
Memory core `#e78fd0` has a luma of 177, so desaturating it walks it toward
light grey, not toward dark. Across ash/soot/slag/shale/husk the base moves
`#cf9ec2` -> `#c9a2bf` -> `#e78fd0` -> `#d19cc3` -> `#cca0c0`. Soot, the
darkest material in the table, produces a body two shades off the lightest.
For dark-cored types (Umbra, Ember, Stone) material genuinely changes the
read; for the light-cored ones it changes the *outline and contrast* and very
little else. So the five below differ by silhouette and by where the light
is, and hardly at all by colour, and that is the pipeline rather than the
drafts.

The knock-on: the bodies come out dusty rose, which is a legitimate Memory
read (every shipped Memory species is on `glass` at saturation 0.70, i.e.
*more* saturated than these) but is not the first colour anyone thinks of for
"tired". Swapping to `["Ember", "Memory"]` gives burnt-umber bodies that look
far more beaten — at the cost of the glow, because the accent then becomes
Memory's near-white `#fff0fb` and the embers render white instead of orange.
Memory-primary is kept here because the brief puts Memory first and because an
ember that reads white is not an ember. It is a one-line swap per draft if the
call goes the other way.

RENDERER FEATURES (`design/00` §7.1 — a final form must use at least two)
Every draft carries an **emissive mask**, and each names a second in its own
docstring. If a design would look identical as a flat sprite it is not a final
form, and none of these would.

NAME CANDIDATES
---------------
Compound, weathered, plain-Anglo-Saxon, no apostrophes, no Latin, nothing that
sounds like a spell — the register of Cindermouse, Marshmaw, Duskwarden,
Ferrotitan, Gravcrest. None collides with the 100 ids or the 100 display names
in `game/data/species.json`.

    Stillhearth   the trio's own word plus the thing it keeps. "Still" does
                  the double duty the whole design needs: not moving, and not
                  yet out.
    Emberwake     a wake is what you keep over the dead, and it is also just
                  staying awake. One word for the vigil and the duration.
    Coalkeep      a keep is what is left standing when the rest of the castle
                  is gone, and keeping a coal is a chore. Both readings land
                  on the brief.
    Longcinder    the plainest of the five: it states the creature as a
                  duration rather than a power. Nothing on the roster is
                  named for how long it has been going.
    Lastwarden    uses the `-warden` suffix Duskwarden and Rootwarden already
                  establish, with the only superlative Ashvale would allow.
                  Not strongest, not greatest. Last.

NOT SHIPPED. These register with `@draft`, not `@creature`; `tools.sprite.build`
never imports this module, and the roster stays at exactly 100.
"""
from __future__ import annotations

from .. import palette as pal
from ..canvas import Sprite, capsule, ellipse, polygon
from ..creature import CreatureArt, Eye
from ..draft import draft


# =========================================================================
# 1 · BANKED FAST — the kiln that keeps its own fire
# =========================================================================
@draft("stillwarden",
       "Endurance is maintenance: it survives by tending itself, every day, "
       "for nobody.")
def banked_fast() -> CreatureArt:
    """A squat kiln with an arched firebox punched clean through its base, one
    banked coal on the hearth floor, and a long rake-limb it uses to draw its
    own ashes back over that coal before it sleeps.

    The argument: endurance is not a property, it is a chore. This thing is
    still alight because something has covered the coal every night for a
    generation, and the something is itself. Nobody sets a watch beside it.

    Silhouette: a **closed ring**. The arch through the base is a genuine hole
    in the black fill — not a painted-on shadow — which no Ember final has, and
    the three vent slots bite the left outline into steps. Two piers, a hearth
    lintel, a cowl drooping off one side and a tool trailing off the other.

    Cost (`design/00` §2 q3): the rake-limb is not a limb any more. It is worn
    to a blade and it cannot be lifted; the cowl on the far side hangs where a
    head should be held.

    Renderer: emissive mask + palette cycling over the hearth indices, so the
    banked coal breathes rather than sits.
    """
    R = 64
    s = Sprite(R)

    # --- the kiln mass ----------------------------------------------------
    # A faceted beehive profile, not an ellipse. The ellipse version shaded
    # into a soft blob with a hole in it and lost the one thing the design is
    # for: this has to read as something BUILT that happens to be alive, not
    # as an animal with a cave in it.
    s.add(polygon(R, [(14, 50), (17, 34), (23, 26), (31, 23),
                      (39, 26), (45, 34), (48, 50)]), elevation=0.45)
    s.add(polygon(R, [(8, 60), (12, 48), (50, 48), (55, 60)]), elevation=0.40)

    # --- the firebox: a pointed arch cut straight through --------------------
    # Carved rather than drawn. Everything added before this is trimmed by it,
    # which is how the silhouette ends up with a hole instead of a dark patch.
    # Narrow and tall: a wide low arch reads as a cave mouth and a cave mouth
    # belongs to a creature that shelters, not one that stokes.
    s.add(polygon(R, [(23, 62), (23, 47), (26, 39), (31, 35),
                      (36, 39), (39, 47), (39, 62)]), subtract=True)

    # --- one vent slot in the cold flank ------------------------------------
    # One, not three. Every slot cut near the edge of a curved wall leaves a
    # thin arc of crust above it, and the shader resolves anything under ~2px
    # as pure outline — so three slots produced three black streaks and a
    # hooked black horn instead of a vented flank. One slot, 4.5px deep, with
    # 7px of intact cap above it, is a notch. Three were a rendering fault.
    s.add(polygon(R, [(11, 36.6), (21, 35.2), (21, 38.0), (11, 40.2)]),
          subtract=True)
    # A second, shallower notch further round, so the flank reads as a wall
    # that has been cut rather than a wall with one accident in it.
    s.add(polygon(R, [(15, 28.8), (23, 27.6), (23, 29.9), (15, 31.2)]),
          subtract=True)

    # --- hearth floor, added back so the ring closes -------------------------
    s.add(polygon(R, [(20, 56), (42, 56), (43, 61), (19, 61)]), elevation=0.30)
    # The banked coal itself: small, low, most of the way buried.
    s.add(ellipse(R, 31, 55, 6.0, 3.0), elevation=0.35)

    # --- the rake-limb, dragging ---------------------------------------------
    # Slung off the SHOULDER of the kiln and out over open background, so the
    # black fill has a real spur with sky under it. Run down the flank instead
    # and it is a bulge — which is what the first two passes got, twice.
    s.add(capsule(R, 38, 27, 56, 36, 2.0, 1.3), elevation=0.30)
    s.add(capsule(R, 56, 36, 59, 54, 1.3, 1.0), elevation=0.26)
    s.add(polygon(R, [(54, 54), (63, 55), (62, 60), (53, 59)]), elevation=0.20)

    # --- the cowl: a head that is not held up --------------------------------
    s.add(ellipse(R, 9, 48, 7.0, 5.4), elevation=0.34)
    s.add(polygon(R, [(2, 45), (12, 43), (13, 48), (3, 50)]), elevation=0.38)

    # --- light: two slits on the coal, the hearth lip, two brick hairlines ---
    # ~3% of the body. This is the whole point of the creature and it is the
    # size of a thumbnail's thumbnail. Irregular, because three even slits read
    # as a stack of pancakes rather than as a fire raked over.
    s.add(polygon(R, [(26, 53.4), (30, 52.6), (30.5, 54.0), (26.2, 54.8)]),
          elevation=0.55, emissive=True)
    s.add(polygon(R, [(32, 53.0), (36, 52.4), (36.4, 53.6), (32.2, 54.4)]),
          elevation=0.55, emissive=True)
    # The hearth lip, catching what the coal throws. Without it the arch reads
    # as a cave mouth instead of a firebox with something alive at the back.
    s.add(polygon(R, [(25, 56.2), (37, 56.0), (37, 57.0), (25, 57.2)]),
          elevation=0.50, emissive=True)
    for hx, hy, hw in ((40, 40, 5), (18, 44, 5)):
        s.add(polygon(R, [(hx, hy), (hx + hw, hy - 0.8),
                          (hx + hw, hy + 0.4), (hx, hy + 1.3)]),
              elevation=0.60, emissive=True)
    # Ash raked into a ridge over the coal — accent, not light.
    s.add(polygon(R, [(23, 51), (31, 49.6), (39, 51), (31, 52.3)]),
          elevation=0.50, accent=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Ember"], "ash", "ember"),
        eye_type="ember",
        # One eye, deep under the cowl, the same colour as the hearth. There
        # is no second one; the rake side of the face is brick.
        eyes=[Eye(6.2, 48.4, 1.5)],
        stage=3,
        notes="closed ring: arch punched through the base, two vent notches, "
              "trailing rake-limb, drooped cowl, ~3% lit",
    )


# =========================================================================
# 2 · STAKEBOUND — it walked off with what was driven into it
# =========================================================================
@draft("stillwarden",
       "Endurance is carrying the injury: it never got the spars out, so it "
       "learned to walk as a fence.")
def stakebound() -> CreatureArt:
    """A long, low, head-down quadruped with nine burnt spars standing through
    it — entering above the spine, emerging below the belly, five of them
    reaching the ground and doing the work its legs stopped doing.

    The argument: endurance is not recovery. Nothing here healed. It simply
    kept moving with the thing still in it until the thing became structural,
    and now the wounds are its legs. Nine spars, because nine years is what the
    ash took to finish Ceris's family and the number is the setting's unit of
    how long a slow dying is.

    Silhouette: **a burnt palisade with an animal inside it.** Reads as a row
    of uneven standing sticks over a low mass, which is a black-fill nothing on
    the roster makes — the closest is Basaltus's column bundle, and that has no
    body under it and no spar below its own base line.

    Cost: you cannot tell its legs from its injuries, and neither can it.

    Renderer: emissive mask + per-creature heat shimmer at the entry wounds,
    which are the only warm points on an otherwise cold body.
    """
    R = 64
    s = Sprite(R)

    # --- body: long, low, nose to the ground ---------------------------------
    # Heavier than the first pass. A thin body under this many spars reads as a
    # bundle of sticks with a tail, and the creature disappears out of its own
    # silhouette.
    s.add(ellipse(R, 33, 40, 19.5, 9.0, rot=-0.07), elevation=0.45)
    s.add(ellipse(R, 47, 42, 10.0, 8.0), elevation=0.38)
    s.add(ellipse(R, 21, 37, 10.0, 8.5), elevation=0.52)
    s.add(capsule(R, 18, 39, 11, 49, 4.6, 3.2), elevation=0.42)
    s.add(ellipse(R, 9, 51, 6.0, 4.6), elevation=0.44)
    s.add(polygon(R, [(2, 51), (10, 48), (11, 54), (3, 55)]), elevation=0.40)

    # --- the surviving hind legs --------------------------------------------
    # It kept its back legs. It did not keep its front ones, and that is the
    # reason the spars are load-bearing at all.
    for x0, y0, x1, y1 in ((46, 48, 45, 59), (52, 47, 54, 59)):
        s.add(capsule(R, x0, y0, x1, y1, 3.4, 2.8), elevation=0.30)
        s.add(polygon(R, [(x1 - 3.6, 57.8), (x1 + 3.6, 57.8),
                          (x1 + 3.2, 61.0), (x1 - 3.4, 61.0)]), elevation=0.24)

    # --- the six spars -------------------------------------------------------
    # (x_bottom, y_top, lean, y_bottom, grounded). Three reach the ground and
    # are doing the front legs' work. Three stop at the belly and just hang
    # there, which is the detail that stops the read being "spikes" — spikes
    # point away from a body, these point through one.
    #
    # Thin, and thinner than the first pass. At r=2.3 the spars carried as much
    # mass as the animal and the sprite became a hand of pale pillars with a
    # foot at the bottom left; the body has to win, or there is no body.
    spars = (
        (15, 15, 3.5, 60, True), (22, 25, 2.0, 49, False),
        (27, 9, -1.5, 61, True), (33, 21, 4.0, 48, False),
        (39, 13, -3.0, 60, True), (45, 27, 2.0, 50, False),
    )
    for i, (x, top, lean, bot, grounded) in enumerate(spars):
        s.add(capsule(R, x + lean, top, x, bot, 1.5, 1.9 if grounded else 1.0),
              elevation=0.68 + i * 0.01)
        if grounded:
            s.add(polygon(R, [(x - 2.6, bot - 0.8), (x + 2.6, bot - 0.8),
                              (x + 2.3, bot + 1.4), (x - 2.4, bot + 1.4)]),
                  elevation=0.20)

    # --- entry wounds: the only warm thing on it -----------------------------
    # One per spar, ~4px each, and one much bigger at the shoulder — the one
    # that went in first and never closed.
    for wx, wy, wr in ((16, 36, 1.3), (22, 31, 2.4), (27, 30, 1.3),
                       (33, 31, 1.3), (39, 31, 1.3), (45, 35, 1.2)):
        s.add(ellipse(R, wx, wy, wr, wr * 0.8), elevation=0.74, emissive=True)
    # Char rings around the two oldest, where the hide gave up entirely.
    s.add(ellipse(R, 22, 31, 4.0, 3.0), elevation=0.58, accent=True)
    s.add(ellipse(R, 45, 35, 2.6, 2.0), elevation=0.56, accent=True)

    return CreatureArt(
        sprite=s,
        # Soot, not coal: the body has to be the coldest surface of the five so
        # the seven warm points are the only thing the eye finds. It is also
        # the dimmest emissive gain in the set, which is the spread
        # `validate.check_emissive_spread` is asking for.
        palette=pal.build(["Memory", "Ember"], "soot", "occluded"),
        eye_type="occluded",
        eyes=[Eye(7.4, 51.2, 1.8)],
        stage=3,
        notes="seven spars through the body, four load-bearing, head at ground "
              "level, light only in the entry wounds",
    )


# =========================================================================
# 3 · SCARBRIDGE — mostly the repair
# =========================================================================
@draft("stillwarden",
       "Endurance is not intactness: by now the thing that is still standing "
       "is mostly scar tissue, and two of the holes never closed at all.")
def scarbridge() -> CreatureArt:
    """A heavy hunched mass shot through with five perforations. Three have
    been bridged by thin ligatures of new slag drawn across the gap and still
    glowing at the rim where they took. Two were not, and one of those bites
    an open notch out of the top-right of the outline.

    The argument: the surviving thing is not the original. It has been holed
    and patched so many times that the patches are now most of it, and the
    reason it is still standing is the bridging, not the body. This is the
    draft that says endurance out loud without saying strength — there is
    nothing strong here, only something that kept re-fusing.

    Silhouette: **a wall with windows.** Genuine negative space *inside* the
    mass, at five different scales, with hairline ligatures across three of
    them. The roster has one hollow creature (Ferrotitan, a tower with a single
    void) and one ring (Duskwarden's mandorla); nothing is porous.

    Cost: one eye. The hole where the other was is the small cold one, and it
    is not bridged.

    Renderer: emissive mask + palette cycling along the rim indices, so light
    crawls around the healed edges the way a seam does when it is still setting.
    """
    R = 64
    s = Sprite(R)

    # --- mass: hunched, weight forward, shoulder high on one side ------------
    s.add(ellipse(R, 35, 34, 18.5, 14.0), elevation=0.45)
    s.add(ellipse(R, 24, 24, 11.5, 10.0), elevation=0.56)
    s.add(ellipse(R, 49, 38, 11.0, 11.0), elevation=0.38)
    # Head on a short dropped neck, big enough to read at 32px. The first pass
    # had it as a 6px nub and the creature lost its front end.
    s.add(capsule(R, 16, 36, 10, 40, 5.0, 4.0), elevation=0.36)
    s.add(ellipse(R, 8, 41, 6.4, 5.0), elevation=0.40)
    s.add(polygon(R, [(1, 41), (9, 38), (10, 45), (2, 47)]), elevation=0.36)
    for x0, y0, x1, y1, r0, r1 in ((21, 45, 18, 59, 4.0, 3.4),
                                   (30, 47, 29, 59, 3.4, 2.8),
                                   (44, 48, 46, 59, 3.6, 3.0),
                                   (51, 46, 54, 59, 4.0, 3.4)):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.26)

    # --- the rims that took --------------------------------------------------
    # Drawn slightly LARGER than the hole that follows, so the subtract leaves
    # a sub-pixel annulus. That is the whole lighting design: the light is not
    # in the creature, it is in the join, and only where the join held.
    #
    # Two rims, not three, and +0.8 rather than +1.1. At three the rings read
    # as portholes on a machine and the lit share went to 14% — past the point
    # where `canvas.emissive_map` starts dimming everything to hold the budget,
    # which would have cost the whole design its contrast to buy nothing.
    #
    # The rims are also placed AWAY from the head end. A big bright ring on the
    # shoulder sits exactly where a face is expected and the creature turns
    # into a diving helmet; the two lit joins belong mid-body, where nothing is
    # competing to be read as an eye.
    #
    # No two holes share a height or a radius either. Two of similar size at
    # similar height on the front of a mass are read as a pair of eyes no
    # matter what else is in the sprite, and the first pass produced a very
    # convincing set of goggles.
    holes = ((25, 26, 5.2, False), (43, 20, 3.2, True), (46, 39, 6.4, False),
             (32, 41, 3.6, True), (53, 30, 3.0, False))
    for hx, hy, hr, healed in holes:
        if healed:
            s.add(ellipse(R, hx, hy, hr + 0.8, hr + 0.8), elevation=0.70,
                  emissive=True)

    # --- the holes themselves ------------------------------------------------
    for hx, hy, hr, _ in holes:
        s.add(ellipse(R, hx, hy, hr, hr), subtract=True)

    # --- ligatures, drawn back across three of the five ----------------------
    # One strand each on the two small bridges; an X on the big rump hole,
    # because that one took two goes. The last two holes get nothing.
    for x0, y0, x1, y1, r in ((21, 23, 29, 30, 1.4),
                              (39, 17, 47, 24, 1.2),
                              (41, 34, 51, 44, 1.6), (42, 44, 50, 34, 1.3),
                              (29, 38, 35, 44, 1.2)):
        s.add(capsule(R, x0, y0, x1, y1, r, r * 0.85), elevation=0.80, accent=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Ember"], "slag", "occluded"),
        eye_type="occluded",
        # One. The socket on the far side is the unbridged hole at (52, 27).
        eyes=[Eye(6.0, 40.6, 1.9)],
        stage=3,
        notes="five perforations, two rim-lit and ligature-bridged, three cold; "
              "one bites the outline; single occluded eye",
    )


# =========================================================================
# 4 · LINTELBEARER — the load it stopped being able to put down
# =========================================================================
@draft("stillwarden",
       "Endurance is a habit that outlived its purpose: it is holding up a "
       "roof for a building that is not there any more.")
def lintelbearer() -> CreatureArt:
    """Four legs splayed to the frame edges, a back bowed into a catenary, and
    a snapped stone lintel lying across its shoulders — fused to them, because
    it has been under there long enough for the two to become one material.
    The head hangs below the belly line, forward, at the end of a neck that
    does not lift.

    The argument: the purest statement of the brief. The beam is a piece of
    something that fell a generation ago; the rest of the structure is gone,
    and this is still standing under the one surviving span of it. It is not
    protecting anything. It is not waiting for anything. It has simply never
    been told it can stop, which is the difference between endurance and hope.

    Silhouette: **a doorway with no building.** A hard horizontal beam over an
    enclosed window of empty space, on splayed piers — architecture, not an
    animal, and the only *horizontal* architectural read on the roster
    (Monolith is a vertical slab, Ferrotitan a vertical cage, Rootwarden a true
    arch). Two mortise notches bite the beam's underside.

    Cost: it cannot raise its head. The neck was compressed and set that way,
    and every other draft here can at least look up.

    Renderer: emissive mask + mesh deform on the idle, so the back flexes under
    the beam and never quite recovers the height it started the cycle at.
    """
    R = 64
    s = Sprite(R)

    # --- the beam ------------------------------------------------------------
    # Canted, and snapped short at the right end. A level beam reads as a
    # designed object; a canted broken one reads as salvage that landed here.
    s.add(polygon(R, [(5, 16), (44, 11), (53, 16), (47, 21), (6, 24)]),
          elevation=0.78)
    # Mortise slots cut up into the underside, and weather-chips off the top.
    # Both notch the outline, which is where the beam's identity lives — the
    # first pass painted tool-marks on in accent instead and they read as
    # cargo straps: four bright orange bars, the loudest thing in the design,
    # on the one part that is supposed to be inert.
    for mx in (14.0, 33.0):
        s.add(polygon(R, [(mx, 20.6), (mx + 5, 20.1),
                          (mx + 5, 25.0), (mx, 25.4)]), subtract=True)
    for tx, ty in ((17, 14.6), (28, 13.2), (38, 12.0)):
        s.add(polygon(R, [(tx, ty - 2.5), (tx + 3.4, ty - 2.2),
                          (tx + 1.6, ty + 1.4)]), subtract=True)

    # --- the piers where the beam has fused into the shoulders ---------------
    s.add(capsule(R, 17, 22, 17, 34, 4.0, 5.2), elevation=0.60)
    s.add(capsule(R, 45, 20, 46, 33, 3.6, 5.0), elevation=0.58)

    # --- the bowed back ------------------------------------------------------
    for x0, y0, x1, y1, r0, r1 in ((15, 33, 22, 39, 5.0, 5.8),
                                   (22, 39, 32, 42, 5.8, 6.0),
                                   (32, 42, 42, 39, 6.0, 5.8),
                                   (42, 39, 49, 33, 5.8, 5.0)):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.44)

    # --- legs, splayed outward under the load --------------------------------
    for x0, y0, x1, y1, r0, r1 in ((17, 38, 12, 59, 3.6, 2.8),
                                   (24, 42, 21, 59, 2.8, 2.4),
                                   (42, 42, 46, 59, 3.0, 2.5),
                                   (48, 38, 56, 59, 3.6, 2.8)):
        s.add(capsule(R, x0, y0, x1, y1, r0, r1), elevation=0.28)
        s.add(polygon(R, [(x1 - 3.4, 57.8), (x1 + 3.4, 57.8),
                          (x1 + 3.0, 61.2), (x1 - 3.2, 61.2)]), elevation=0.22)

    # --- the head, hanging below the body line -------------------------------
    # Thrown further FORWARD than down. Hung straight below the shoulder it ran
    # parallel to the near foreleg and read as a fifth leg; carried out past
    # the frame's left quarter it reads as a skull on a neck that gave up.
    s.add(capsule(R, 15, 36, 7, 45, 3.4, 2.6), elevation=0.34)
    s.add(ellipse(R, 5, 49, 5.6, 4.6), elevation=0.36)
    s.add(polygon(R, [(0, 50), (7, 46), (8, 53), (1, 56)]), elevation=0.32)

    # --- light: only where stone and animal became the same thing ------------
    for fx, fy, fw in ((13, 25.5, 9), (42, 24.5, 8)):
        s.add(polygon(R, [(fx, fy), (fx + fw, fy - 0.9),
                          (fx + fw, fy + 0.5), (fx, fy + 1.5)]),
              elevation=0.66, emissive=True)
    # The sag line: the back is failing along its lowest point, and that is
    # where the light gets out.
    s.add(polygon(R, [(27, 46.8), (38, 46.0), (38, 47.2), (27, 48.0)]),
          elevation=0.52, emissive=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Ember"], "shale", "none"),
        eye_type="none",
        eyes=[],
        stage=3,
        notes="horizontal beam over enclosed negative space, splayed piers, "
              "head below the belly line, no findable face",
    )


# =========================================================================
# 5 · HOLLOW VIGIL — it outlived the body it was enduring in
# =========================================================================
@draft("stillwarden",
       "Endurance outlasts its own body: the shell died years ago and the "
       "thing inside is still holding it open from within.")
def hollow_vigil() -> CreatureArt:
    """A standing ash-husk, crown broken into teeth, slotted open down the
    front. Two long thin arms come out of the slot and grip the rim from the
    inside, holding it apart. The living thing is the small lit body in the
    gap. The legs are locked straight and have not moved in a long time.

    The argument: the one that endures is not the one that survived — the body
    that started this is a standing corpse, and something small inside it never
    agreed to stop. That is the least triumphant reading of endurance available
    and, of the five, the one that most refuses to be read as strength.
    Memory-primary earns its place here literally: the husk is the after-image,
    and the ember is what is actually present.

    Silhouette: **a standing case being opened from inside.** A tall closed
    ring with a long vertical slot, a toothed crown, and two thin spurred arms
    reaching clear of the outline into the upper corners. The arms are the
    topological signature — they are the only part of the black fill that is
    thinner than two pixels, and they put mass where nothing else on the roster
    puts it.

    Cost: everything. The husk still has the shape of what it was.

    Renderer: emissive mask + dissolve-to-ash, so the husk sheds from the crown
    inward on defeat and the lit body is what is left in frame last.
    """
    R = 64
    s = Sprite(R)

    # --- the husk ------------------------------------------------------------
    # Taller and narrower than the first pass, and faceted rather than round:
    # at 25x46 it reads as a standing case. At the width it had before, the
    # soft edges collected into a potato and the whole idea went with them.
    s.add(polygon(R, [(24, 8), (35, 6), (42, 13), (44, 30),
                      (42, 44), (37, 52), (27, 52), (21, 44),
                      (19, 29), (21, 14)]), elevation=0.50)

    # --- the crown, broken into teeth ---------------------------------------
    for pts in (((22, 4), (27, 13), (22, 16), (18, 7)),
                ((31, 2), (36, 12), (31, 15), (27, 5)),
                ((40, 6), (46, 14), (40, 18), (36, 9))):
        s.add(polygon(R, list(pts)), subtract=True)

    # --- the slot ------------------------------------------------------------
    # Long enough that the husk becomes a ring rather than a mass with a line
    # down it: joined only above the slot and below it.
    s.add(polygon(R, [(29, 14), (36, 17), (35, 49), (28, 47)]), subtract=True)

    # --- what is still alive, standing low in the gap -----------------------
    # Deliberately at the BOTTOM of the slot, so the upper two thirds of the
    # opening stays genuinely empty and the background shows through the chest.
    # Filling the slot with the body was what killed the read last pass: there
    # is no vigil if the shell looks occupied.
    s.add(ellipse(R, 32, 40, 4.4, 5.6), elevation=0.62)
    s.add(ellipse(R, 32, 40, 2.4, 3.8), elevation=0.68, emissive=True)

    # --- the arms, holding the shell open ------------------------------------
    # Two segments each, elbowing OUT of the slot low and only then rising. A
    # single straight arm from the body to the upper corner runs the whole
    # length of the opening and plugs it, which is the one thing this design
    # cannot afford: if the shell looks occupied there is no vigil.
    #
    # Left short and low, right long and high — the asymmetry `design/00` §3.2
    # requires, and also the reason it looks like effort rather than a pose.
    s.add(capsule(R, 30, 37, 21, 30, 1.7, 1.3), elevation=0.86)
    s.add(capsule(R, 21, 30, 12, 14, 1.3, 1.0), elevation=0.86)
    for fx, fy in ((8, 10), (9, 18), (15, 8)):
        s.add(capsule(R, 12, 14, fx, fy, 0.9, 0.6), elevation=0.88)
    s.add(capsule(R, 34, 37, 44, 29, 1.7, 1.3), elevation=0.86)
    s.add(capsule(R, 44, 29, 54, 13, 1.3, 1.0), elevation=0.86)
    for fx, fy in ((59, 9), (58, 17), (49, 6)):
        s.add(capsule(R, 54, 13, fx, fy, 0.9, 0.6), elevation=0.88)

    # --- legs: locked, straight, unmoved ------------------------------------
    s.add(capsule(R, 26, 49, 24, 61, 3.4, 2.8), elevation=0.30)
    s.add(capsule(R, 38, 49, 41, 61, 3.2, 2.6), elevation=0.28)
    s.add(polygon(R, [(19, 59), (30, 59), (30, 62.4), (18, 62.4)]), elevation=0.24)
    s.add(polygon(R, [(36, 59), (47, 59), (48, 62.4), (35, 62.4)]), elevation=0.22)

    # --- light: the lower inner edges of the slot, and nothing else ---------
    # Only where the body's own light reaches. Above it the shell is dark, and
    # that darkness is most of the creature.
    for ex, ey in ((29.6, 38), (30.0, 44), (35.2, 38), (34.8, 44)):
        s.add(ellipse(R, ex, ey, 0.9, 2.6), elevation=0.58, emissive=True)
    # Ash-bloom on the dead shoulders — accent, deliberately not emissive.
    s.add(polygon(R, [(21, 23), (27, 20), (28, 25), (22, 28)]),
          elevation=0.56, accent=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Memory", "Ember"], "husk", "ember"),
        eye_type="ember",
        # One eye, 1px, on the small body inside a corpse. It is the only face
        # in the design and you have to look into the slot to find it.
        eyes=[Eye(32.0, 38.4, 1.2)],
        stage=3,
        notes="standing husk slotted open, toothed crown, two thin arms gripping "
              "the rim from inside, small lit body low in the gap",
    )
