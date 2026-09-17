# Standalones — 18 creatures

Governed by [00-ART-DIRECTION.md](00-ART-DIRECTION.md).

Creatures with no evolution either side. Because they cannot express identity
through a transformation arc, each must be **more distinctive at a single
stage** than a line member is — every one carries a feature no other creature
in the roster has.

**Resolution:** 32×32, except the four **elites** (Elari, Monolith, Verdania,
Corium) at 64×64. Corium is the exception to every rule in this document and is
specified last.

---

## Elari — the companion · 64×64
**Type** Memory/Gale · Story-granted, `catch: 0` · **The single most important design in the game**

Elari is on screen for the entire run and carries Act 2's reveal. It must read
as *warm* without being a mascot, and it must contain a visual secret that pays
off later without spoiling it now.

- **Silhouette** — A slight, upright moth-wisp with **four wings of unequal
  length** held in a lazy X, and a trailing lower body that never quite settles.
  Compact enough to sit on a shoulder. Deliberately the **softest silhouette in
  the roster** — everything else in Ashvale is hard, wrecked, or accreted, and
  Elari is the one thing that isn't.
- **Material** — Wing membrane like **held breath on cold glass**: pale pink,
  translucent, with a faint chromatic offset at every edge.
- **Eyes** — `instrument`, two, unusually gentle — ringed rather than glassy,
  with a slow blink. The gentleness is deliberate and is the exception that
  §4 permits when a creature's character earns it.
- **The secret** — **Elari casts the wrong shadow.** Its shadow has six wings,
  not four, and is always a half-beat out of sync with the body. This is
  present from the first frame of the game and is never remarked on in Act 1.
  It is the entire Act 2 reveal, hidden in plain sight, costing nothing now.
- **Render** — `chromatic offset` on wing edges · a **separately animated
  shadow sprite** with its own wing count and phase · soft `emissive` bloom at
  the thorax that pulses at resting heart rate · `wind` response so it drifts
  with the world's wind value.
- **Dex** — "It remembers roads not yet walked. Asked to lead, it will — and it
  never once checks whether you followed."

---

## Monolith — Elder Tovak's ace · 64×64
**Type** Stone · The first Elder battle's wall

- **Silhouette** — A single **unbroken standing slab**, perfectly vertical, with
  no limbs visible at all. Black-fill reads as a door. The only motion is a
  slow rotation about the vertical axis — it turns to face, and that is all.
- **Material** — Dressed stone, tool-marked. Someone **shaped** this, long ago,
  and the tool marks are still legible.
- **Eyes** — `none`. There is a carved line where a face would be, and it is
  a carving, not an eye.
- **Signature** — **It does not move to attack.** Every animation is the world
  moving around it. Attacks are expressed as impacts on the ground and dust
  falling from its face — Monolith itself is nearly static, which in a game of
  animated creatures makes it the most unnerving thing on screen.
- **Render** — `hard rim light`, no falloff · `dust-fall` on impact · `shadow`
  that is always long · genuinely minimal animation, as a design statement.
- **Dex** — "It has stood at the Circle's gate for forty years. Tovak says it
  was standing somewhere else for much longer, and will not say where."

---

## Verdania — Elder Sable's ace · 64×64
**Type** Verdant/Tide · The second Elder battle's answer

Where Monolith endures, Verdania **repairs** — the pair are a thesis about the
two ways the Circles survived.

- **Silhouette** — A broad, low, **many-armed** bloom-form whose limbs are
  root-runners that leave the frame in several directions at once and come back.
  It is the only creature that appears **anchored to off-screen space**.
- **Material** — Living root, clean standing water held in cupped leaves,
  pale new growth at every tip.
- **Eyes** — `none` on the body; the cupped water pools each hold a **reflection
  of an eye**, which is not on the creature anywhere.
- **Signature** — **It heals the battlefield.** Ground it has occupied becomes
  visibly green for the remainder of the battle, and stays green in the scene
  afterward.
- **Render** — `reflective` water pools sampling the sky · persistent ground
  `decal` that spreads · `wind` on the new growth · `emissive` at night from
  the pools only.
- **Dex** — "Where it walks, the Weft's gardens follow — not immediately.
  Sable plants where it has been, and does not explain how she knows."

---

## Cinderhound · 32×32
**Type** Ember · An early-route companion-adjacent beast

- **Silhouette** — Lean, long-legged, **head carried low and level** with the
  spine — a tracking posture, never a heroic one.
- **Material** — Short coat matted with ash; the coat parts along the ribs to
  show banked coal beneath, like a wound that does not close.
- **Eyes** — `ember`, low and steady.
- **Signature** — **It leaves warm pawprints** — a short-lived decal trail that
  glows and fades, so you can see where it has been for a few seconds after.
- **Dex** — "It decides you are pack or it does not, and it decides once. The
  wardens say the decision takes about four minutes."

---

## Puddlepup · 32×32
**Type** Tide

- **Silhouette** — Round-bodied, **short-legged, and visibly heavy for its size**
  — the weight of carried water, drawn in the sag of the belly and the splay
  of the feet.
- **Material** — A dense coat that holds water; it is **always dripping**, and
  the drips are part of the sprite.
- **Eyes** — `none` visible under the sodden fringe of its face.
- **Signature** — **The coat is a vessel.** Its silhouette visibly deflates as
  the battle goes on and it sheds water, and refills between battles.
- **Dex** — "It carries clean rain in its coat and will let a stranger drink
  before it drinks. This is not trained behaviour and nobody knows what it is."

---

## Gravelkin · 32×32
**Type** Stone

- **Silhouette** — **Indistinguishable from a rubble heap when idle** — the
  sprite's resting pose is genuinely just a pile, with no animal read at all.
  The limbs only resolve when it moves.
- **Material** — Mixed aggregate, no two chunks the same.
- **Eyes** — `none`.
- **Signature** — **It is camouflage as a whole personality.** In the overworld
  Gravelkin is drawn identically to a scenery rubble prop until stepped near.
- **Dex** — "Steps over one at your peril. The quarry crews maintain that they
  can tell the difference, and the quarry crews are frequently wrong."

---

## Boltvole · 32×32
**Type** Spark

- **Silhouette** — Small rodent form, but **swollen** — the body is distended by
  stored charge and the limbs look too small for it.
- **Material** — Fur standing fully on end, every hair drawn; cable insulation
  fragments caught in it.
- **Eyes** — `ember`, tiny, overbright.
- **Signature** — **It discharges when startled** and momentarily deflates to a
  normal, rather sad-looking rodent before swelling again.
- **Dex** — "It gnaws live line and this charges it rather than kills it.
  Voltspire has given up on the fencing and now simply routes around them."

---

## Dustcrow · 32×32
**Type** Ash/Gale

- **Silhouette** — A hunched, broad-shouldered bird with **wings held slightly
  open at rest**, never folded — a bird that has stopped bothering to put them
  away.
- **Material** — Feathers so ash-laden they have gone matte grey-brown; the
  primaries are worn to bare shafts at the tips.
- **Eyes** — `slit`, and **knowing** — the only creature drawn with a visible
  brow ridge, which makes it read as unimpressed.
- **Signature** — **It is always already looking at you** when it enters frame.
  No surprise animation exists for Dustcrow.
- **Dex** — "It has never once been surprised. Wardens who watch the thermals
  watch Dustcrow instead, and are rarely worse off for it."

---

## Sootmoth · 32×32
**Type** Ash/Gale

- **Silhouette** — Broad dull wings, unremarkable by design — **the most
  visually boring creature in the roster in daylight**, and that is the setup.
- **Material** — Flat, light-absorbing soot. No specular anywhere.
- **Eyes** — `none` visible.
- **Signature** — **In darkness the wings show a pattern** — a bright, intricate,
  entirely unexpected design that only renders when scene light falls below a
  threshold. Players who never fight at night never see it.
- **Render** — `emissive` pattern mask gated on scene luminance.
- **Dex** — "Its wings are plain. The Weft's children insist otherwise and are
  not believed until someone puts out the lamp."

---

## Glimmermoth · 32×32
**Type** Gale

- **Silhouette** — Delicate, narrow-winged, with **long trailing hindwing
  streamers** that move a beat behind the body.
- **Material** — Membrane with a faint internal shimmer, like oil on water.
- **Eyes** — `compound`, large, catching light.
- **Signature** — **It is drawn to Elari.** In the overworld, Glimmermoth sprites
  visibly drift toward the player's party when Elari is lead. Nobody in the
  game comments on this.
- **Dex** — "Drawn to lamplight, and to the hum Elari makes. Nobody has
  explained the second one, including Elari."

---

## Ferrospine · 32×32
**Type** Stone/Ash

- **Silhouette** — A serpent whose **spine is scavenged rebar** — the body
  follows the bar's bends, including one sharp kink where the bar was bent by
  something else, long ago.
- **Material** — Rust-scaled hide over steel; concrete crumbs still bonded along
  the back.
- **Eyes** — `slit`, one clouded.
- **Signature** — **It rattles before it strikes** — a wind-up animation with an
  audible tell, and the rattle is the loose concrete on the bar.
- **Dex** — "It rattles a warning first, every time, without exception. It is
  the most courteous thing in the Fenway and the least forgiven."

---

## Rootwarden · 32×32
**Type** Verdant

- **Silhouette** — Heavy quadruped with a **filter-mass** where a chest should
  be — a dense tangle of root through which it visibly breathes.
- **Material** — Root-fibre packed with silt; the intake side is stained dark
  and the exhaust side is pale.
- **Eyes** — `occluded`, both.
- **Signature** — **Clean air.** The exhaust side emits a visible pale plume
  that is clearly cleaner than the surrounding ash haze.
- **Dex** — "It drinks foul water and breathes out something almost clean.
  The Weft has measured 'almost' and decided it is enough."

---

## Shadearch · 32×32
**Type** Umbra/Spark

- **Silhouette** — A tall, narrow, stooped form with an **arched back** that
  carries a faint crackling discharge along its curve.
- **Material** — Soot that holds a charge — the two halves of its typing
  fighting quietly.
- **Eyes** — `void`, with arc-light visible **inside** the voids.
- **Signature** — **Its discharge lights nothing.** The arcs are bright but cast
  no scene light, which is wrong in a way players notice before they can say why.
- **Dex** — "It keeps the sealed places company. The charge it carries does not
  illuminate them, and it has never been seen to need that."

---

## Shaleguard · 32×32
**Type** Stone

- **Silhouette** — Broad and flat-fronted, built like a **retaining wall with
  legs**, deliberately echoing Ashguard's bulwark read but in flat shale rather
  than heat-checked plate.
- **Material** — Stacked shale plates, visibly delaminating at the edges.
- **Eyes** — `none`.
- **Signature** — **It shields road-level.** In the overworld it positions itself
  between the player and drop-offs, silently.
- **Dex** — "It settles across a road and will not be hurried. The Circle's
  surveyors now mark where it settles and route around it in advance."

---

## Reveriewarden · 32×32
**Type** Memory

- **Silhouette** — A soft, seated form with **both arms raised and crossed**
  over where a face would be — a permanent posture of not-looking.
- **Material** — Glass-fine surface with chromatic offset at every contour.
- **Eyes** — `none` — deliberately hidden by its own arms, so the player never
  learns whether it has any.
- **Signature** — **It never lowers its arms**, including in its faint animation
  and its defeat animation.
- **Dex** — "The archive will not say whether it remembers or is remembered.
  It has not lowered its arms in the time anyone has been asking."

---

## Surfmane · 32×32
**Type** Tide

- **Silhouette** — A long-maned quadruped where the **mane is standing water** —
  held in a permanent breaking-wave curve that never falls.
- **Material** — Clear water over a pale hide; the water holds its shape in a
  way water should not.
- **Eyes** — `instrument`, calm.
- **Signature** — **The mane breaks on impact** and reforms over the next few
  seconds, so its silhouette is genuinely different for a moment after every hit.
- **Dex** — "It cups clean water in its mane for anyone thirsty enough to reach
  into a breaking wave. Most are not."

---

## Pallreign · 32×32
**Type** Umbra/Ash

- **Silhouette** — A serpent drawn as a **series of disconnected segments** with
  gaps between them — no continuous body exists.
- **Material** — Fog and ash, with each segment slightly differently opaque.
- **Eyes** — `void`, on the leading segment only.
- **Signature** — **The gaps move along its length**, so which parts of it exist
  changes continuously.
- **Dex** — "It keeps the sealed places company. Counting its segments produces
  a different number each time, and the counters no longer compare notes."

---

# Corium — `???` · 128×128
**Type** Ash · `dex: 99` · BST **800** · Uncatchable · Story-only, seen once

> Corium breaks every rule in [00-ART-DIRECTION.md](00-ART-DIRECTION.md), and
> that is the point. It is the only creature in Act 1 that is not a survivor of
> the catastrophe. **It is the catastrophe.**

The player sees it once, from an overlook, wordlessly, in beat 8. It is never
fought. The Kinlog entry corrupts on contact. Everything about the design serves
a single goal: **the player must understand, without being told, that this is
from a different category of thing.**

- **Resolution** — **128×128.** Four times the area of any final form. It does
  not share a scale with the roster because it does not share a world with it.
- **Silhouette** — Deliberately **unresolvable**. There is no stable outline:
  the form is a slowly churning mass with architectural fragments — rebar,
  girder, a section of stair — surfacing and submerging within it. No two frames
  have the same silhouette. It is the only creature with **no black-fill read
  at all**, which is precisely why it cannot be classified.
- **Material** — Corium: the fuel-and-structure melt. Metal, concrete and
  something else, fused past the point where the components are distinguishable.
  It is **self-luminous from within** and the light is wrong — too white, too
  steady, unaffected by the scene.
- **Eyes** — **None, and the absence is the horror.** The player's instinct is
  to search a creature for a face; there is nothing to find, and the design
  rewards the search with more churn.
- **Scale cue** — A recognisable human-made object at true scale is embedded in
  the mass — a doorframe, a ladder. The player computes the size themselves.
  **Do not state its size anywhere in text.** The doorframe does the work.

### Render — the game's technical showpiece
- **Volumetric churn** via layered noise, not a sprite animation — it must never
  visibly loop
- **Self-illumination** that does **not** respect scene lighting, and that
  **desaturates** everything within a radius on the overlook scene
- **Heat distortion** strong enough to visibly bend the skyline behind it
- The Kinlog UI itself **corrupts** while it is on screen — glyph substitution
  in the actual interface, not an image of a corrupted interface
- Audio drops to near-silence; the only sound is a low, steady tone that is
  the same tone Elari hums

### The Elari connection
Elari's hum and Corium's tone are **the same note.** Nothing in Act 1 draws
attention to this. It is the second seed planted for Act 2, alongside Elari's
six-winged shadow — both are present from early, both cost nothing, and both
reward a replay.

- **Dex** — `KINLOG ERROR // biometric read exceeds scale // controlled fission
  signature // [REST OF ENTRY CORRUPTED]`
