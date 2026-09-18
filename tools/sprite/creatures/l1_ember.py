"""L1 · Cindermouse -> Emberat -> Infernat  (Ember, arc: Accretion)

The flagship test case. In the legacy build this line was `mouse -> mouse ->
mouse`: Infernat, the climactic form, was the starter sprite at larger scale
with a darker palette.

Per design/01 the arc is **Accretion** — "it grew a building onto itself":

    stage 1  low rounded rodent, symmetric, unmarked
    stage 2  hunched, spine plates lifting, ONE fused foreleg (the cost)
    stage 3  architectural: a vented chimney-ridge taller than the skull, so
             the black-fill read is "a chimney with legs", not "a big rat"

validate.check_evolution_change() is what holds this honest — the silhouettes
are compared scale-invariantly, so a merely-bigger Infernat fails the build.
"""
from __future__ import annotations

from .. import palette as pal
from ..canvas import Sprite, capsule, ellipse, polygon
from ..creature import CreatureArt, Eye, creature


@creature("cindermouse")
def cindermouse() -> CreatureArt:
    R = 32
    s = Sprite(R)

    # Low, round body sitting heavy on the ground — a rodent that lives
    # somewhere hot, not a mascot. Symmetric: stage 1 may be (design/00 s3.2).
    s.add(ellipse(R, 16, 20.5, 9.0, 6.4), elevation=0.35)
    # Haunch and shoulder, giving the body a slight front-low read.
    s.add(ellipse(R, 21, 21.5, 4.6, 4.8), elevation=0.25)
    s.add(ellipse(R, 11.5, 19.0, 4.4, 4.2), elevation=0.45)
    # Head, tucked forward and low.
    s.add(ellipse(R, 9.0, 17.0, 4.2, 3.6), elevation=0.55)
    # Ears held FLAT along the skull, not perked — reads wary, not cute.
    s.add(capsule(R, 10.5, 14.4, 15.0, 13.2, 1.3, 0.8), elevation=0.5)
    s.add(capsule(R, 10.0, 15.2, 14.2, 14.6, 1.1, 0.7), elevation=0.3)
    # Four short legs.
    for lx in (12.0, 19.5):
        s.add(capsule(R, lx, 24.5, lx - 0.4, 27.0, 1.5, 1.2), elevation=0.1)
    for lx in (13.6, 21.0):
        s.add(capsule(R, lx, 24.8, lx + 0.3, 26.6, 1.2, 1.0), elevation=0.05)
    # Tail, thin and dragging.
    s.add(capsule(R, 24.6, 22.0, 29.0, 18.6, 1.2, 0.5), elevation=0.15)
    # Ash matted into points along the spine — the material read. Kept behind
    # the skull so it does not read as a highlight across the face.
    s.add(polygon(R, [(14.5, 15.8), (16.5, 14.2), (18.5, 15.4), (20.5, 14.4), (22, 16.0)]),
          elevation=0.6, accent=True)
    # Whisker roots vent heat: the only emissive on the unmarked stage.
    s.add(ellipse(R, 6.6, 18.2, 1.5, 1.0), elevation=0.7, emissive=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Ember"], "coal", "ember"),
        eye_type="ember",
        eyes=[Eye(8.4, 16.6, 1.05)],
        stage=1,
        notes="low round rodent, ears flat, symmetric, one emissive whisker vent",
    )


@creature("emberat")
def emberat() -> CreatureArt:
    R = 32
    s = Sprite(R)

    # Longer and hunched at the shoulder: front-heavy, spine rising.
    s.add(ellipse(R, 17.5, 19.6, 10.2, 5.6, rot=-0.13), elevation=0.35)
    # The shoulder hump — the accretion beginning.
    s.add(ellipse(R, 12.0, 16.4, 5.6, 4.6), elevation=0.55)
    s.add(ellipse(R, 23.0, 21.0, 5.0, 4.6), elevation=0.22)
    # Head lower than the shoulder now.
    s.add(ellipse(R, 7.6, 18.2, 4.0, 3.4), elevation=0.45)
    # Spine plates LIFTING — stepped, unevenly sized, leaning back.
    for px, py, w, h in ((12.0, 11.8, 2.1, 3.4), (15.4, 11.0, 2.4, 4.2),
                         (18.8, 11.9, 2.1, 3.6), (21.8, 13.4, 1.7, 2.8)):
        s.add(polygon(R, [(px - w, py + h), (px - w * 0.45, py),
                          (px + w * 0.5, py + 0.5), (px + w, py + h)]),
              elevation=0.78, accent=True)
    # THE COST (design/01): the left foreleg is fused stiff, so it runs canted.
    # Drawn thicker, straighter and planted further forward than its opposite.
    s.add(capsule(R, 9.8, 22.0, 9.2, 27.4, 2.1, 1.9), elevation=0.2)
    s.add(capsule(R, 14.6, 23.4, 15.2, 26.8, 1.3, 1.0), elevation=0.12)
    for lx in (20.5, 24.0):
        s.add(capsule(R, lx, 24.4, lx + 0.5, 26.9, 1.4, 1.1), elevation=0.08)
    s.add(capsule(R, 27.4, 21.4, 30.4, 16.8, 1.3, 0.5), elevation=0.15)
    # Slag fusing along the spine; cracks show light between the plates.
    s.add(polygon(R, [(11, 14.2), (16, 13.2), (21, 14.0), (16, 15.4)]),
          elevation=0.66, emissive=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Ember"], "slag", "ember"),
        eye_type="ember",
        eyes=[Eye(6.4, 17.6, 1.0)],
        stage=2,
        notes="hunched, spine plates lifting, left foreleg fused stiff (asymmetric)",
    )


@creature("infernat")
def infernat() -> CreatureArt:
    R = 64

    s = Sprite(R)

    # --- the architectural read -------------------------------------------
    # A VENTED CHIMNEY-RIDGE standing taller than the skull. This is the whole
    # design: in black fill the sprite must read as "a chimney with legs".
    s.add(polygon(R, [(24, 40), (27, 9), (35, 6), (41, 11), (39, 42)]), elevation=0.92)
    # Vent slots up the chimney, carved out so the silhouette is genuinely
    # broken rather than painted on.
    for vy in (13, 19, 25, 31):
        s.add(polygon(R, [(29, vy), (37, vy - 1), (37, vy + 2.4), (29, vy + 3.4)]),
              subtract=True)
    # Vent throat: the furnace showing through.
    s.add(polygon(R, [(28.5, 10.5), (36, 8), (37.5, 12), (30, 14)]),
          elevation=0.96, emissive=True)

    # --- body, slung low and forward beneath the ridge ---------------------
    s.add(ellipse(R, 33, 43.5, 17.5, 9.0, rot=-0.06), elevation=0.45)
    # Head buried BETWEEN the shoulders, barely clearing the body line.
    s.add(ellipse(R, 15.5, 42.0, 7.4, 5.8), elevation=0.5)
    s.add(polygon(R, [(9, 41), (15, 38.5), (18, 43), (11, 45.5)]), elevation=0.55)
    # Shoulders: heavier on the left, continuing Emberat's fused-limb cost.
    s.add(ellipse(R, 23, 38.5, 9.0, 7.4), elevation=0.7)
    s.add(ellipse(R, 43, 42.0, 7.6, 6.4), elevation=0.5)

    # --- climbing stance: long pillar forelegs, short rear -----------------
    s.add(capsule(R, 20.0, 47.0, 17.8, 60.0, 3.9, 3.2), elevation=0.3)   # fused, thickest
    s.add(capsule(R, 28.5, 49.0, 28.0, 58.5, 2.6, 2.1), elevation=0.22)
    s.add(capsule(R, 42.0, 50.0, 43.5, 57.5, 2.9, 2.4), elevation=0.18)
    s.add(capsule(R, 48.5, 49.5, 50.5, 56.5, 2.4, 2.0), elevation=0.14)
    # Braced claws.
    for cx, cy in ((16.0, 60.5), (27.4, 59.0), (44.2, 58.0), (51.2, 57.0)):
        s.add(polygon(R, [(cx - 3, cy), (cx + 3, cy), (cx + 2, cy + 2.6), (cx - 2.4, cy + 2.6)]),
              elevation=0.26)
    # Tail: short, thick, dragging — it does not lift.
    s.add(capsule(R, 50, 45.5, 60, 49.5, 3.0, 1.2), elevation=0.2)

    # --- plate gaps: where the light is ------------------------------------
    # Thin and BROKEN, not continuous bands. Full-width bands at this scale
    # read as bright ribs and flatten the body into stripes; short offset
    # cracks read as plates that do not quite meet.
    for gx, gy, gw in ((27, 38.0, 7), (38, 36.8, 6), (29, 44.5, 6), (41, 45.5, 5),
                       (33, 49.5, 6)):
        s.add(polygon(R, [(gx, gy), (gx + gw, gy - 0.7),
                          (gx + gw, gy + 0.5), (gx, gy + 1.2)]),
              elevation=0.62, emissive=True)
    s.add(polygon(R, [(24, 33.5), (30, 31.5), (35, 33.0), (30, 34.6)]),
          elevation=0.75, accent=True)

    return CreatureArt(
        sprite=s,
        palette=pal.build(["Ember"], "slag", "occluded"),
        eye_type="occluded",
        # Both eyes crusted over — Infernat is blind and hunts by heat.
        eyes=[Eye(12.6, 41.2, 1.5)],
        stage=3,
        notes="chimney-ridge silhouette, blind, vented throat, asymmetric fused foreleg",
    )
