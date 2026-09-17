# Two-Stage Lines — 11 lines, 22 creatures

Governed by [00-ART-DIRECTION.md](00-ART-DIRECTION.md).

**Resolution refinement:** the rule is *final form = 64×64*, not *stage 3 = 64×64*.
A two-stage line's second form is the climax of that line and gets the full
budget. That makes **31 creatures at 64×64** across the roster (20 three-stage
finals + 11 two-stage finals), plus elites in [03](03-STANDALONES.md).

A two-stage line has **one** transformation, so it must be decisive. Where a
three-stage line can ease through an intermediate, these must break silhouette
in a single step. No (arc, start-shape) pair here repeats one used in
[01](01-THREE-STAGE-LINES.md).

---

## P1 · Echoling → **Mnemoth**
**Type** Memory · **Arc** Unfurling (from `wisp`)

**Echoling** — A palm-sized knot of after-image with no fixed outline; the
sprite is drawn **twice, one pixel apart**, in two slightly different hues, so
it never sits still on the eye. Material: chromatic offset. Eyes: `none` — but
the doubled image means it always looks like there is a second one just behind.
Cost: none yet.

### Mnemoth — 64×64
**Not a moth.** A recollection that grew wings to leave with.

- **Silhouette** — Broad, flat wings held in a **single plane**, like a specimen
  pinned in a case rather than an animal in flight. The body is thin to the
  point of vestigial. Black-fill reads as two large flat panels — closer to a
  book left open than a creature.
- **Material** — Wing membrane that is **transparent in the middle and opaque
  at the margins**, so the centre of the creature is a window.
- **Eyes** — `compound`, but arranged as **wing eyespots**, not on the head —
  and the eyespots are the only part that tracks you.
- **Signature** — **The wings show the room behind you.** The transparent centres
  render a delayed, slightly-wrong version of the scene — the background as it
  was a second ago.
- **Render** — `subviewport` with a delayed frame buffer for the wing centres ·
  `chromatic aberration` at the margins · `translucency`.
- **Dex** — "Archivists keep one in the reading room. They say it is for the
  quiet, and they do not explain what the quiet is for."

---

## P2 · Slaglet → **Basaltus**
**Type** Stone · **Arc** Accretion (from `rock`)

**Slaglet** — A fist of cooled furnace slag with one glassy face where it
fractured; three stubby contact points, no neck. Material: slag, with a
conchoidal fracture surface. Eyes: `none`. Cost: none.

### Basaltus — 64×64
**Not a rock golem.** A column that grew the way basalt grows.

- **Silhouette** — **Hexagonal columnar jointing** — the whole body is a bundle
  of vertical hexagonal columns of differing heights, like the Giant's Causeway
  standing up and walking. Black-fill reads as a bar chart, an outline no
  organism would have.
- **Material** — Basalt columns, matte, with the glassy fracture faces of its
  Slaglet stage still visible as **inclusions** at the base — its own childhood
  embedded in it.
- **Eyes** — `none`. Light escapes only from between the columns.
- **Signature** — **It sheds and regrows columns.** Damage knocks columns off
  permanently for the battle; they remain on the floor.
- **Render** — `hard rim light` with no falloff to sell the flat facets ·
  `emissive` in the inter-column gaps · persistent `decal` debris.
- **Dex** — "It grows a column a decade. Someone at the Circle counted forty-one
  and then stopped writing the number down."

---

## P3 · Cinderkin → **Magmalith**
**Type** Ember → Ember/Stone · **Arc** Collapse (from `rock`)

**Cinderkin** — Upright, narrow, a standing ember-cobble balanced on two short
legs, clearly unstable. Material: ash-crust over coal. Eyes: `slit`, one.
Cost: none, but the balance is precarious by design.

### Magmalith — 64×64
**Not a lava golem.** A standing stone that failed and is still failing.

- **Silhouette** — It has **fallen and not finished falling**: the body leans at
  a severe angle, caught mid-topple, with one limb jammed against the ground as
  a prop. Black-fill reads as a leaning megalith. **The most off-axis silhouette
  in the roster** — nothing else is drawn out of plumb.
- **Material** — Stone crust split by molten seams that run *downhill* along the
  lean, pooling at the low corner.
- **Eyes** — `ember`, two, on the **underside** of the leaning head, so it
  appears to be looking at the ground it is falling toward.
- **Signature** — **The lean increases.** Over a long battle Magmalith tilts
  further; at low HP the prop-limb slips and it catches itself.
- **Render** — `palette cycling` with a directional bias so the melt flows
  downslope · `emissive` pooling at the low corner · `mesh deform` for the
  progressive tilt · `decal` pool beneath it that grows.
- **Dex** — "It has been falling over since before the Circle was built. The
  masons measured the angle once a year until the year the angle changed."

---

## P4 · Reveriekit → **Orasovran**
**Type** Memory · **Arc** Unfurling (from `blob`)

**Reveriekit** — A small, soft, closed form with a seam around its circumference
like a locket; **slightly out of register** with the background. Material: glass
under a soft shell. Eyes: `none` while closed. Cost: none.

### Orasovran — 64×64
**Not a psychic blob.** An opened locket the size of a person.

- **Silhouette** — The seam has opened into **two hinged hemispheres** facing
  each other across a gap, with nothing visible holding them apart. Black-fill
  reads as a pair of parentheses — **the only silhouette in the roster that is
  two disconnected masses**.
- **Material** — Outer shell matte and unremarkable; inner faces mirror-polished.
- **Eyes** — `instrument`, one per hemisphere, each looking into the other.
- **Signature** — **The gap holds an image.** Between the two halves floats a
  small, sharp, fully-lit scene — the clearest thing on the screen, in a game
  where everything else is ash-dulled.
- **Render** — `subviewport` for the suspended image · mirror `reflection` on
  the inner faces so the image doubles infinitely · `emissive` from the gap
  only · halves `float` independently.
- **Dex** — "The archive will not say whether it remembers, or is remembered.
  The distinction stopped being useful once someone recognised the image."

---

## P5 · Ampchit → **Sparkcrest**
**Type** Spark → Spark/Tide · **Arc** Fusion (from `blob`)

**Ampchit** — A wet, translucent sac with a copper filament suspended inside it,
visible through the skin. Material: cable sheath, brine. Eyes: `none`; the
filament's glow reads as the face. Cost: none.

### Sparkcrest — 64×64
**Not an electric eel.** Water and current agreeing to stop fighting.

- **Silhouette** — Two distinct masses **fused along a vertical seam**: the left
  half is a smooth, heavy, water-weighted body; the right is an angular, arcing
  copper lattice. They do not match at the seam. Black-fill reads as one shape
  built from two grammars — **soft on one side, crystalline on the other**.
- **Material** — Brine and copper, with ceramic insulators along the join doing
  visible work to keep the halves apart.
- **Eyes** — `instrument` on the copper half; `none` on the water half.
- **Signature** — **The seam is unstable.** Current crosses it in visible arcs
  and the water half steams where it lands. It is hurting itself continuously,
  quietly.
- **Render** — `refraction` on the water half · `emissive` arcs across the seam ·
  steam `particles` at contact points · `2D light` flickering at the seam rate.
- **Dex** — "It steams where its own current touches its own body. It has never
  been observed to move away from itself."

---

## P6 · Brinib → **Frondtitan**
**Type** Verdant · **Arc** Collapse (from `blob`)

**Brinib** — A taut, upright seed-pod on a short stem, skin stretched visibly
tight — something under pressure. Material: seed-case. Eyes: `none`. Cost: none.

### Frondtitan — 64×64
**Not a big plant monster.** A pod that burst and never recovered its shape.

- **Silhouette** — **Split and slumped**: the pod has ruptured lengthwise and
  the contents have spilled into a broad, low, fan-shaped mass of fronds that
  the empty husk still sits on top of, like a lid that did not come off.
  Black-fill reads as a fan under a cap.
- **Material** — Split husk (hard, pale, dead) over frond mass (soft, dark,
  alive) — **two materials with no transition between them**.
- **Eyes** — `occluded`, on the husk, which is the dead part. The living part
  has no eyes at all.
- **Signature** — **The husk is a corpse it carries.** The lid never regrows and
  never falls off. It shields the fronds from sun and from rain.
- **Render** — `wind` shader on fronds only, with the husk rigid — the contrast
  is the whole read · `translucency` on the thin frond edges · `shadow` cast by
  the husk onto its own fronds.
- **Dex** — "The husk is not part of it any more and has not been for years.
  It has not put the husk down."

---

## P7 · Blazesprout → **Ashreign**
**Type** Ember · **Arc** Ascension (from `beast`)

**Blazesprout** — A low, four-legged ember-cub, belly to the ground, with coals
banked along the spine. Material: banked coal under fur-fine ash. Eyes: `ember`.
Cost: none.

### Ashreign — 64×64
**Not a fire lion.** A thing that burned off everything heavy enough to hold it down.

- **Silhouette** — **Suspended.** The four legs have burned away to short,
  tapering stubs that do not reach the ground; the body hangs in a column of its
  own rising heat. Black-fill reads as a beast with the bottom of it missing.
- **Material** — The lower body is not solid — it **frays into ash and updraft**
  and is drawn with progressively fewer pixels toward the base.
- **Eyes** — `ember`, half-lidded, entirely unbothered.
- **Signature** — **The updraft column.** Ash and embers stream continuously
  upward from below it; the column is as much of the creature as the body is.
- **Render** — `dissolve` gradient on the lower body · upward `particle` column ·
  `heat shimmer` beneath · `2D light` from the column · never contacts ground.
- **Dex** — "Nothing it stands over is scorched, because it does not stand over
  anything. Wardens check the ground to be sure it was really there."

---

## P8 · Umbrafry → **Sableguard**
**Type** Umbra → Umbra/Ash · **Arc** Accretion (from `beast`)

**Umbrafry** — Small, four-legged, soot-dark, with a ragged shawl of shadow at
the shoulders. Material: soot, cold condensation. Eyes: `void`. Cost: none.

### Sableguard — 64×64
**Not a shadow bear.** Something that built armour out of the dark around it.

- **Silhouette** — Massively **overbuilt shoulders and chest**, with the head
  set low and far back — the creature is mostly frontal armour, and the armour
  is made of accreted soot-plate with an ash-grey rime at every edge. Black-fill
  reads as a wedge, heaviest at the leading face.
- **Material** — Soot compacted into plate; Ash-type grey rime where the plate
  meets air — the visible seam of its dual typing.
- **Eyes** — `void`, three, all on the chest plate. None on the head.
- **Signature** — **It faces you with the wrong end.** The chest is the sensory
  organ and the head is vestigial, so it turns its body rather than its head,
  always presenting maximum armour.
- **Render** — absorbs scene light on the soot; `rim light` catches only the ash
  rime, so it reads as an outline around a hole · `dissolve` fray at the plate
  edges.
- **Dex** — "It turns its whole body to look at you. Nobody who has seen this
  has needed it explained twice."

---

## P9 · Arcwisp → **Ionreign**
**Type** Spark → Spark/Ash · **Arc** Fusion (from `beast`)

**Arcwisp** — A slight, four-legged form drawn almost entirely in **thin bright
lines** rather than filled mass; the body is implied by its own charge.
Material: arc-scorch, suspended dust. Eyes: `ember`, faint. Cost: none.

### Ionreign — 64×64
**Not a thunder beast.** A charge wearing a cloud of ash as a body.

- **Silhouette** — A bright **skeletal armature** of arcing lines suspended
  inside a diffuse, soft-edged ash cloud that is roughly beast-shaped. The two
  do not align: the armature's limbs and the cloud's limbs are **offset from
  each other**. Black-fill reads as a soft blob; the bright-pass reads as a
  skeleton. It is two silhouettes at once.
- **Material** — Ionised ash held in suspension; arc-scorch.
- **Eyes** — `instrument` on the armature — sharp and precise inside something
  with no edges at all.
- **Signature** — **The body lags the skeleton.** When it moves, the armature
  goes first and the ash cloud catches up a beat later.
- **Render** — two-pass render: `emissive` armature + `volumetric` ash body,
  animated with a frame offset · `2D light` from the armature lighting its own
  cloud from inside · `particle` shedding at the extremities.
- **Dex** — "The ash around it is not attached to it. It has simply been
  following it long enough to have learned the shape."

---

## P10 · Rubblemite → **Ferrotitan**
**Type** Stone · **Arc** Elongation (from `golem`)

**Rubblemite** — A compact, huddled mass of aggregate with a single length of
rebar protruding awkwardly from its back. Material: concrete rubble, rebar.
Eyes: `none`. Cost: none — but the rebar is clearly foreign to it.

### Ferrotitan — 64×64
**Not a metal golem.** Reinforcement that outlived the concrete.

- **Silhouette** — **Elongated into a tower**: the single rebar of its first
  stage has multiplied into a tall vertical **cage of bent reinforcement** with
  concrete clinging in irregular clumps — mostly gone, some intact. Black-fill
  reads as scaffolding, largely hollow. Tallest creature in the roster relative
  to its width.
- **Material** — Rust-scaled rebar, spalled concrete, exposed aggregate.
- **Eyes** — `none`. The cage interior is empty and visibly so, which is the
  unsettling part — there is nothing inside driving it.
- **Signature** — **You can see straight through it.** The negative space
  between rebar is genuinely open; background and other sprites show through
  the middle of the creature.
- **Render** — true alpha gaps in the cage with background visible · `rust`
  detail shader · concrete `decal` shedding as it takes damage, exposing more
  cage · `shadow` casting a barred pattern onto the floor.
- **Dex** — "The building it came out of is still on the survey maps. The maps
  have not been corrected, because there is no agreed way to write down what
  happened to it."

---

## P11 · Flintchit → **Screemane**
**Type** Stone · **Arc** Unfurling (from `mound`)

**Flintchit** — A low, closed mound of packed scree, sealed and featureless, with
a faint fracture line across the top. Material: scree, dust. Eyes: `none`.
Cost: none.

### Screemane — 64×64
**Not a rock beast.** A slope that came apart along its fracture line.

- **Silhouette** — The fracture has **opened into a radiating mane of loose
  scree plates**, each hanging at a slightly different angle, held off the body
  in a rough halo. Black-fill reads as a shattered disc — jagged, irregular, no
  two spurs alike.
- **Material** — Loose scree held in suspension around a dense core; dust falls
  continuously from between the plates.
- **Eyes** — `none` on the body; the **core is visible through the gaps** when
  the plates shift, and the core is smooth, dark, and clearly older.
- **Signature** — **The mane is not attached.** The plates orbit the body
  slowly, held by nothing visible, and rearrange when it is struck.
- **Render** — independently transformed plate sprites orbiting the core ·
  continuous `dust-fall` particles · `emissive` core glimpsed through gaps ·
  `shadow` from each plate onto the body.
- **Dex** — "It sheds a handful of scree with every step and is not measurably
  smaller for it. The quarry crews have weighed the scree."

---

## Coverage check

| Arc | Start shape | Collides with 01? |
|---|---|---|
| Unfurling | `wisp` (P1), `blob` (P4), `mound` (P11) | no |
| Accretion | `rock` (P2), `beast` (P8) | no |
| Collapse | `rock` (P3), `blob` (P6) | no |
| Fusion | `blob` (P5), `beast` (P9) | no |
| Ascension | `beast` (P7) | no |
| Elongation | `golem` (P10) | no |

All 11 pairs unique against the 20 in [01](01-THREE-STAGE-LINES.md). ✔
