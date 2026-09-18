# The art pipeline — what it does, and what it does not

## Why it exists

The legacy build's art problem was a **pipeline** problem, not a taste problem.
Authoring a creature meant hand-typing a 16×16 grid of palette characters in a
JavaScript file:

```js
set('cindermouse', { o:'#6e2810', m:'#e8663a', ... }, [
  "................",
  "..ooo......ooo..",
  ...
]);
```

At that cost per creature, 100 creatures is not feasible by hand — so 61 of them
were procedurally stamped from ~15 shape templates with a colour swap. That is
the entire origin of "looks like a cheap copy."

## What replaced it

`tools/sprite/` composes a creature from **forms** in continuous coordinates —
ellipses, tapered capsules, polygons, arc bands, columns — each with an
elevation, and optional `accent` / `emissive` / `subtract` flags:

```python
s.add(polygon(R, [(24,40),(27,9),(35,6),(41,11),(39,42)]), elevation=0.92)
for vy in (13,19,25,31):                     # vent slots, genuinely carved
    s.add(polygon(R, [(29,vy),(37,vy-1),(37,vy+2.4),(29,vy+3.4)]), subtract=True)
```

Shading, outline, rim light, **internal occlusion contours** and the emissive
mask are then **derived** from the form field, so all 100 creatures are lit
consistently without an artist doing it 100 times.

The occlusion contours matter more than they sound. Composed forms otherwise
read as one soft blob because nothing marks where one part ends and the part
behind it begins — the biggest single cause of the "amateur" look in generated
pixel art. Detecting a step *down* in the elevation field and darkening the
lower side draws that contour automatically, so Infernat's chimney reads as
sitting on a back rather than melting into it.

Colour comes from type + material (`palette.py`), so colour is *shared* and
**form** is what distinguishes creatures — the inverse of the legacy approach,
where form was shared and colour was the only difference.

The same two fields decide how hard a creature glows. Forms flagged
`emissive` say *where*; `palette.emissive_gain()` says *how much*, from the
material (design/00 §6 — slag and banked coal show light from within, shale
and bone do not) times the type (§8 — Ember and Spark produce light, Verdant
and Stone are only lit by it) times the stage. The written map is RGBA: the
palette accent, with alpha carrying both the strength and a diffused bloom
that spills past the silhouette, so the engine draws it with one additive blit
and holds no per-species table. 43 of 100 species come out lit, peaking
between 15% and 100%.

## The part that matters most: it is checked

`tools/sprite/validate.py` turns the art direction into build failures:

| Rule | Check | Why it matters |
|---|---|---|
| Silhouette Law | `roster_uniqueness()` — pairwise IoU over the roster | 18 legacy creatures shared one template |
| Evolution breaks silhouette | `evolution_change()` — IoU between consecutive stages | 26 of 31 legacy lines never changed |
| Asymmetry above stage 1 | `check_asymmetry()` — mirror IoU | symmetry is the genre's strongest tell |
| Eye distribution | `check_eye_distribution()` — 25% cap | the genre default is two glossy eyes |

**Comparison is scale-invariant**: silhouettes are cropped to their bounding box
and resampled before comparison. This is the crucial detail — without it,
"same shape, 20% bigger" counts as different, which is exactly how legacy
Infernat passed as a final form.

### Measured on the flagship line

| Transition | Legacy | Now |
|---|---|---|
| Cindermouse → Emberat | same template | 79% overlap |
| Emberat → **Infernat** | same template, larger | **49% overlap** |

Infernat now reads in black fill as *a chimney with legs* rather than a bigger
rat, which is what design/01 L1 specifies.

---

## What this pipeline does NOT do

Being explicit, because the gap matters for planning:

**It does not produce hand-drawn-quality pixel art.** The current output is
structurally correct — right silhouette, right palette, consistent light,
working emissive masks — but aesthetically it is soft and blobby. Forms read as
composed ellipses because they are. It is clearly better than the legacy
template stamps, and clearly short of a shipping creature-collector's art.

What closes that gap, in rough order of value per hour:

1. **A pixel artist**, working in Aseprite against `design/01`–`03`. The design
   direction, the palettes, the resolution spec and the validator are all
   artist-ready; the validator works on any PNG, so hand-drawn art can be
   checked by exactly the same rules. This is the honest recommendation for
   "publishing worthy".
2. **A detail pass per creature** in the pipeline — explicit pixel-level
   linework and interior detail on top of the composed forms, rather than
   relying on derived shading alone. Roughly 1–3 hours per creature to do well,
   so ~150–300 hours for the roster.
3. **More form primitives** — feather/scale/fringe generators, hard-edged plate
   bevels — which would raise the floor across all 100 at once.

The pipeline is the right foundation either way: it is what makes hand-authoring
fast, and it is what keeps 100 creatures honest about the Silhouette Law. But
nobody should read the current sprites as the finished look.

---

## Usage

```bash
python -m tools.sprite.build             # render + validate
python -m tools.sprite.build --check     # validate only, write nothing
python -m tools.sprite.build --sheet     # also write a contact sheet
```

Exit code is non-zero on any rule failure, so this is CI-able. Nothing is
written while errors exist.

The contact sheet writes **albedo on top, black-fill silhouette beneath** — the
silhouette row is the point, since it is how you eyeball the Silhouette Law the
same way the validator measures it.

## Authored so far

| Line | Creatures | State |
|---|---|---|
| All 20 three-stage lines | 60 | authored, validated |
| All 11 two-stage lines | 22 | authored, validated |
| Standalones incl. 3 elites | 17 | authored, validated |
| Corium (128×128) | 1 | authored, validated |
| **Total** | **100** | **65 at 32px, 34 at 64px, 1 at 128px** |

Measured across the finished roster: **zero silhouette collisions** over 4,950
pairs, **zero** evolution stages failing the break test across 31 lines, and eye
types within their caps (`none` 31%, `ember` 18%, `instrument`/`compound` 13%,
`void`/`slit` 10%, `occluded` 5%).

The enabler was `tools/sprite/plans.py` — 16 parameterised body plans
(quadruped, serpentine, avian, columnar, arch, aperture, twin-fused, suspended,
bulwark, radiant, stacked-vanes, chain-segments, opened-panels, mound, bloom,
wisp). Authoring L1 by hand cost ~50 lines per creature; with plans a creature
is its own silhouette in a handful of parameters plus its signature feature.

### Faults found by actually looking at the output

Worth recording, because none were invisible to the validators — all were
rule-conformant — and all were obvious once rendered and zoomed:

1. **Emissive cracks were full-width bands.** Three ~3px bands spanning
   Infernat's whole body read as bright *ribs* and flattened it into stripes.
   Replaced with five short, offset cracks, which read as plates that do not
   quite meet.
2. **Cindermouse's spine accent crossed its skull**, reading as a highlight
   smeared over the face. Pulled back behind the head.
3. **Duskmaw and Ferrotitan were destroyed by their own `subtract` calls.**
   Carving out a large central region severed the remaining forms from each
   other, so both read as scattered debris rather than as one creature. The
   lesson generalises: *transparency is a value change, not a hole in the
   silhouette*. Duskmaw's mid-body is now thinned rather than removed, and
   Ferrotitan reads as hollow through the natural gaps between its bars.
4. **Scale-invariant comparison forces topology, not proportion.** Because
   `normalise()` crops and rescales, making a creature bigger or narrower
   changes nothing. The Stone mound line and Ashkit line both failed until they
   were given genuinely different *topology* — spurs breaking the outline, an
   undercut base, a lifted plate, a notched mouth.

Faults 1-3 were not caught by the validators and could not be: all three are
rule-conformant. This is the part that needs an eye, which is the argument for
an artist rather than more rules. Fault 4 is the opposite lesson — the
validator caught it precisely *because* the rule was mechanical.
