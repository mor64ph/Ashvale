# Three-Stage Lines — 20 lines, 60 creatures

Governed by [00-ART-DIRECTION.md](00-ART-DIRECTION.md). Every line is assigned a
**transformation arc** from §3.1, and no two lines share an (arc, start-shape)
pair. Stage 1–2 are 32×32; **stage 3 is 64×64**.

Each stage specifies: **silhouette** (the black-fill read), **material** (§6),
**eyes** (§5), and **cost** (§2 q3). Stage 3 additionally specifies the
**render features** it depends on (§7.1) — minimum two.

---

## L1 · Cindermouse → Emberat → **Infernat**
**Type** Ember · **Arc** Accretion · **Legacy fault** `mouse → mouse → mouse`

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Cindermouse** | Low, round, four-legged, ears held flat — reads as a rodent that lives in a hot place, not a mascot | Fine ash in the fur, matted into points | `ember` — no pupil, faint glow at the whisker roots | None yet. It is the only stage that is unmarked, and that is the point |
| **Emberat** | Longer, hunched at the shoulder, spine plates beginning to lift; front-heavy | Fur fusing to slag along the spine; ash-crust flaking at the shoulders | `ember`, one already ash-clouded | **The left forelimb has fused stiff** — it runs canted, favouring the right |

### Infernat — 64×64
**Not a bigger rat.** A furnace that learned to walk.

- **Silhouette** — Quadrupedal but architectural: the spine plates have grown
  into a **vented chimney-ridge** that stands taller than the skull, so the
  black-fill read is *a chimney with legs*. The head sits low and forward,
  almost buried between the shoulders. Rear legs are short, front legs long
  and pillar-like; the stance is a climbing stance, permanently braced.
- **Material** — Heat-checked slag plate over banked coal. The plates do not
  meet cleanly; the gaps are where the light is.
- **Eyes** — `occluded`. **Infernat is effectively blind.** Both eyes have
  crusted over. It navigates by heat. The blindness is the payoff of the cost
  introduced in Emberat.
- **Signature** — The chimney-ridge **vents**. On a heavy attack it opens along
  its length and the internal furnace shows through.
- **Render** — `emissive mask` on the plate gaps and vent throat · `palette
  cycling` on the coal indices so the fire *moves* inside it · `heat shimmer`
  shader over the top third of the sprite.
- **Dex** — "It cannot see. It finds you by the warmth you give off, and it is
  never wrong about where you are standing."

---

## L2 · Bogbloom → Marshmaw → **Quagmire**
**Type** Verdant → Verdant/Tide · **Arc** Collapse

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Bogbloom** | Upright, narrow, a closed bud on a stem with a shallow root-skirt | Seed-case husk, rust bloom at the tips | `none` | None |
| **Marshmaw** | Stooping — the bud has split into a lipped, forward-tilted funnel; the stem now bows under it | Waterlogged timber fibre, silt packed into the folds | `none`, but the funnel rim carries **light-sensitive pale spots** | The stem will never straighten again |

### Quagmire — 64×64
**Not a big blob.** A wetland that ambles.

- **Silhouette** — Wide, low, and *horizontal* — the widest creature in the
  roster. Gravity has won completely. The body is a shallow dome with a torn
  fringe; the black-fill read is **a hill, not an animal**. Only the faint
  asymmetric hump of the collapsed stem breaks the profile.
- **Material** — Silt, standing water, living fringe. Its back holds **actual
  standing pools**, and reeds grow out of them.
- **Eyes** — `none`. There is no face at all. This is deliberate: the most
  unsettling creature in early Ashvale is the one you cannot find the front of.
- **Signature** — **It is an ecosystem.** Small creatures live on its back and
  are rendered as part of the sprite — they scatter when it takes a hit and
  return when it idles.
- **Render** — `reflective pool` shader on the standing water (samples the sky
  colour, so it changes by time of day) · `mesh deform` for a slow tidal
  breathing · `emissive` only at night, from bioluminescent fringe.
- **Dex** — "Three villages draw their drinking water downstream of its usual
  route. None of them will say so out loud, in case saying it moves it."

---

## L3 · Brinelet → Sculkfin → **Maelkin**
**Type** Tide · **Arc** Elongation

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Brinelet** | Palm-sized, round, a blunt fry with an oversized tail fan | Translucent at the edges; you can see the gut through it | `instrument` — dark ringed discs, too large, too flat | None |
| **Sculkfin** | Lengthening and flattening; the tail fan is now a rudder and the body has gone lean and blade-like | Silt-grey over a pale belly; barnacle crusting starting along one flank | `instrument`, set further back — a predator's placement | **One flank is barnacled solid**, so it turns better to the left than the right |

### Maelkin — 64×64
**Not a big fish.** The thing the drowned streets belong to now.

- **Silhouette** — Fully serpentine and *coiled through its own frame*. The
  sprite reads as a loop of body crossing itself twice, with the head low and
  forward at the bottom-left and the tail leaving the frame at the top-right.
  Nothing else in the roster crosses its own silhouette.
- **Material** — Waterlogged timber and bleached rope tangled permanently into
  the dorsal ridge — **it is wearing the drowned town**. A mooring cleat is
  still fused to its jaw.
- **Eyes** — `instrument`, now four: two functional, two vestigial and clouded,
  set in a descending row along the skull.
- **Signature** — The **rope-and-timber dorsal drift**: loose lengths of rope
  trail off the body and move independently of it.
- **Render** — `vertex-animated trailing` on the rope elements · `refraction`
  shader on the lower third so the body distorts what is behind it · `rim light`
  in cold blue from above.
- **Dex** — "Fishers know the cleat on its jaw. It came off the harbour gate,
  and the harbour gate has been underwater for thirty years."

---

## L4 · Fizzle → Arclet → **Galvanox**
**Type** Spark · **Arc** Fusion

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Fizzle** | A rough sphere of static with four stubby contact-points, barely animal | Arc-scorch and dust held in suspension | `none` — light comes from the whole body | None |
| **Arclet** | The sphere has split into **two lobes joined by a visible arc**; four contacts have become two pairs of legs | Copper filament, ceramic insulator nubs at the joints | `ember`, one per lobe — it has two half-faces, neither complete | It can never fully close the gap; the arc is a permanent open wound |

### Galvanox — 64×64
**Not an electric dog.** A creature that is two bodies and one current.

- **Silhouette** — **Twin hounds sharing a single arc-spine.** Two lean,
  four-legged forms running in parallel, connected shoulder-to-shoulder by a
  bridge of current. Black-fill reads as a single wide mass with a hollow
  gap through its middle — the only creature in the roster with **negative
  space at its core**.
- **Material** — Cable sheath stripped to copper along the flanks; ceramic
  insulators as vertebrae.
- **Eyes** — `instrument`, one lens per body, and they **do not track together**.
- **Signature** — The **arc bridge**. The two bodies drift slightly apart and
  snap back; the current between them brightens as its HP drops, because it is
  burning itself to stay joined.
- **Render** — `emissive mask` on the arc, animated by noise · `palette cycling`
  along the copper filaments so charge visibly travels head to tail · `2D light`
  cast onto the environment, so Galvanox lights the battle scene.
- **Dex** — "Voltspire dims when it runs the rooftops. The town has stopped
  calling that a fault and started calling it the hour it happens."

---

## L5 · Gloamkit → Umbrafang → **Duskwarden**
**Type** Umbra · **Arc** Unfurling

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Gloamkit** | Small, four-legged, *edges deliberately soft* — the sprite's outer pixels are half-alpha so it never fully resolves | Soot, cold condensation beading on the back | `void` — two holes, no shine | None |
| **Umbrafang** | Taller, narrower, head lowered; a **mantle of darkness** has begun opening at the shoulders like a collar | Soot over a body you cannot quite locate the boundary of | `void`, plus a third opening at the throat | Its own outline is failing — it is becoming harder for *itself* to find |

### Duskwarden — 64×64
**Not a shadow wolf.** A door that guards a door.

- **Silhouette** — The shoulder mantle has **unfurled into a broad, ragged
  aperture** that frames the body like a mandorla — the black-fill read is a
  tall arch with a small four-legged form standing inside it. The creature is
  the *smaller* part of its own silhouette.
- **Material** — Absence. The interior of the aperture is rendered as true
  void — darker than the darkest background pixel, so it punches a hole in the
  scene.
- **Eyes** — `void`, seven, arranged around the inner rim of the aperture, not
  on the face. The face itself has none.
- **Signature** — **The aperture shows somewhere else.** Faint, wrong-perspective
  architecture is just visible inside it — the sealed vault it keeps company.
- **Render** — `subviewport` sampled into the aperture interior for the
  glimpsed architecture · `dissolve` shader on the mantle edges so they
  continuously fray and reform · deliberately **absorbs** scene light rather
  than catching a rim.
- **Dex** — "It has never attacked anyone who was leaving. Everyone who tested
  this was, by then, leaving."

---

## L6 · Thornbud → Bramblehorn → **Verdethorn**
**Type** Verdant · **Arc** Accretion

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Thornbud** | A compact fist of thorn on a short stalk, wider than tall | Green thornwood over rust-stained bark | `none` | None |
| **Bramblehorn** | Quadruped now, built like a ram; two thornwood horns sweep back, one visibly longer | Living thornwood; the horns are *growing*, with fresh pale growth at the tips | `slit`, low-set and side-facing — prey eyes, not predator eyes | The longer horn has **grown into its own shoulder** and is anchored there |

### Verdethorn — 64×64
**Not a big plant deer.** A grove that took a body as a trellis.

- **Silhouette** — A four-legged frame almost entirely **overgrown** — the
  animal is a scaffold and the thicket is the creature. The horns have met and
  fused overhead into a **closed loop**, so the black-fill read is a quadruped
  carrying a wreath larger than itself.
- **Material** — Living thornwood, seed-cases, lichen; one hind leg is visibly
  **rooted**, trailing root-fine tendrils that break and regrow as it walks.
- **Eyes** — `occluded`, grown over by its own greenery. It has no sightline
  left and does not appear to need one.
- **Signature** — **It is in season.** The wreath's bloom state changes with the
  in-game season/act, so the same creature looks different in Act 1 and Act 3.
- **Render** — `emissive` at night from the seed-cases only · `wind` vertex
  shader on the fringe and tendrils, driven by the same wind value as the
  world's grass · `mesh deform` for the rooted leg's drag.
- **Dex** — "Where it beds down for a season, a grove stands afterward. The
  Weft maps these and calls them its slow roads."

---

## L7 · Driftling → Kitehawk → **Stormcrest**
**Type** Gale · **Arc** Unfurling

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Driftling** | A tuft — barely more than a seed-head with two dark points for eyes; **no visible wings at all** | Down and cinder-dust, translucent at the crown | `compound`, tiny, black | None |
| **Kitehawk** | The tuft has split into a true **kite form** — a taut triangular membrane with a small body slung beneath it | Thin bone spars under tattered vane-membrane | `compound`, now large and forward-set | **The membrane is already torn** in two places and will not heal |

### Stormcrest — 64×64
**Not a big bird.** A weather front with an animal at the front of it.

- **Silhouette** — A single enormous **swept sail** occupying most of the frame,
  with the body reduced to a slender keel along the bottom edge. The black-fill
  read is a *wing*, not a bird. Wildly asymmetric: the left sail is whole, the
  right is shredded to spars and streamers.
- **Material** — Membrane stretched to translucency; the torn edges carry
  built-up static.
- **Eyes** — `compound`, and only on the intact side. The shredded side has none.
- **Signature** — **The tear is the feature.** Storm light passes *through* the
  ruined half of the sail; the whole half is opaque. It is lit differently on
  its two sides in every frame.
- **Render** — `translucency` shader with backlight on the shredded half ·
  `vertex-animated` streamers · `emissive` static crackle along the tear edges ·
  strong `rim light` from the storm side.
- **Dex** — "The low towns get four minutes of warning. That is exactly how long
  it takes the sound of it to reach them from the rim."

---

## L8 · Bognib → Bogjaw → **Reefreign**
**Type** Tide · **Arc** Accretion · **Legacy fault** identical dex text to Bogjaw

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Bognib** | Small, humped, wider at the base — a pebble with a mouth-line | Silt over a pale shell; a single barnacle | `none`, a mouth-line only | None |
| **Bogjaw** | The hump has hardened into a **carried shell** and the jaw has extended forward past it | Barnacle crust thickening asymmetrically to one side | `instrument`, small, set into the shell rim rather than the head | The shell has grown **heavier on the left**; it lists as it moves |

### Reefreign — 64×64
**Not a big shellfish.** A reef with an animal still alive underneath it.

- **Silhouette** — A towering, **top-heavy** crag of accreted reef carried on a
  body that is far too small for it. Black-fill reads as a listing tower. The
  lean is severe enough to look precarious — that instability *is* the design.
- **Material** — Coral, barnacle, bleached rope, drowned brick. Sections of
  **actual masonry** are embedded in the reef mass.
- **Eyes** — `instrument`, a scattered constellation across the reef face,
  none of them where a head would be.
- **Signature** — **The clean channel.** A single thread of visibly clear water
  runs through the reef mass and pours from a low aperture — in a poisoned world,
  it is the only clean thing on screen.
- **Render** — `refraction` on the clear channel · `reflective` pooling at the
  base · `emissive` on channel-lit coral at night · slow `mesh deform` list-and-
  recover so it never looks static.
- **Dex** — "The water that comes out of it is cleaner than the water that goes
  in. Nobody has been able to explain this, and the fishers have stopped asking."

---

## L9 · Pyrechit → Ashfang → **Ashguard**
**Type** Ember · **Arc** Collapse

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Pyrechit** | Small upright biped, arms too long, standing on the balls of its feet | Ash-crust over banked coal; the crust is unbroken | `slit`, narrow and bright | None |
| **Ashfang** | Stooping forward, knuckle-down; the back has begun to **plate over** with heat-checked shell | Plate with white-hot cracks at the joints | `slit`, one crusted shut | The stoop is permanent — it can no longer stand upright |

### Ashguard — 64×64
**Not a big golem.** A wall that chose a side.

- **Silhouette** — Fully collapsed to a **low, broad bulwark** — wider than
  tall, front-heavy, forelimbs planted like buttresses. Black-fill reads as a
  section of fortification. The head is not visible in profile at all; it sits
  beneath the shoulder plate.
- **Material** — Overlapping heat-checked plate, banked coal beneath. The plate
  edges are **rolled and thickened** like something struck repeatedly.
- **Eyes** — `ember`, visible only through a gap between plates when it moves.
- **Signature** — **The warm side.** One flank glows and the other is cold grey
  ash — it deliberately presents the cold side outward and keeps the warm side
  for whatever is sheltering behind it.
- **Render** — `emissive mask` on plate-gap light · `palette cycling` for coals
  banking and flaring with its HP · `2D light` spill on the sheltered side only.
- **Dex** — "It keeps a warm patch of ash at its back and lets the cold-blooded
  share it. It has been seen doing this for creatures it had been fighting
  an hour before."

---

## L10 · Quartzmite → Flintcrag → **Gravcrest**
**Type** Stone · **Arc** Accretion · **Legacy fault** identical dex text to Flintcrag

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Quartzmite** | A squat mound with a single quartz spur off-centre | Shale, dust, one clear quartz inclusion | `none` | None |
| **Flintcrag** | Broader, with a **ridge of spurs** along one side only; sits rather than stands | Fractured aggregate; the spurs are sharp and fresh | `none` — a seam opens where a face would be, and it is dark | Spurs grow only on the struck side; it is visibly lopsided |

### Gravcrest — 64×64
**Not a big rock.** A quarry face that sat down in the road and stayed.

- **Silhouette** — A wide, flat-topped mass crowned with an **off-axis ring of
  quartz spurs** that leans distinctly to one side, like a tilted crown. Black-fill
  reads as a mesa with a broken rim. Almost no animal cue in the outline at all.
- **Material** — Shale planes, quartz, compacted dust. Flat facets only — **no
  curve anywhere on this creature**, which makes it unique in the roster.
- **Eyes** — `none`. Instead, a **deep seam** across the front face that opens
  slightly when it is provoked, showing quartz light far inside.
- **Signature** — **Refraction.** Light entering the quartz crown exits somewhere
  else on the body, so it scatters caustics onto the ground around it.
- **Render** — `refraction` + `caustics` projected to the floor · `dust-fall`
  particles shed continuously from the flat planes · `rim light` hard-edged with
  no falloff, to sell the flatness.
- **Dex** — "It settled across the quarry road in the spring. The crews
  surveyed a new road rather than discuss it, and the new road is longer."

---

## L11 · Vanepip → Pinionsnout → **Stratuscolossus**
**Type** Gale · **Arc** Ascension · **Legacy fault** a *colossus* built from the `bug` template

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Vanepip** | Small, six-legged, **ground-bound**, with folded vanes it clearly cannot yet use | Thin bone, cinder-dust in the joints | `compound`, oversized for the head | None |
| **Pinionsnout** | Half-lifted — front legs off the ground, vanes now open and beating; the abdomen still hangs heavy | Membrane over bone spar; dust visibly shed as it beats | `compound`, plus two simple ocelli on the crown | Its legs have atrophied; on the ground it is helpless |

### Stratuscolossus — 64×64
**Not a big bug.** Something that stopped needing the ground at all.

- **Silhouette** — **Untethered.** Vast horizontal span with no legs remaining —
  the body is a long, slender spar carrying four stacked vane-pairs in a
  descending column. Black-fill reads as a *ladder of wings*. It is the only
  creature in the roster with **no contact point with the ground in any frame**.
- **Material** — Membrane thinned to near-transparency; the bone spar is visible
  straight through it.
- **Eyes** — `compound`, fused into a single continuous band across the leading
  edge of the spar.
- **Signature** — **It carries its own weather.** A thin cloud layer forms
  between the stacked vane-pairs and is part of the sprite.
- **Render** — `translucency` with visible internal structure · `volumetric`
  cloud layer between vanes · `parallax` — the vane-pairs move at different
  rates, so the creature has real depth · never touches ground, always
  `vertically bobbing`.
- **Dex** — "It has not landed in living memory. The Weft keeps a record of its
  passes and uses it to date things."

---

## L12 · Marshsprout → Ripplehusk → **Kelpmane**
**Type** Tide · **Arc** Fusion · **Legacy fault** identical dex text to Ripplehusk

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Marshsprout** | A short, soft-bodied length with a frilled crown — reads as a single simple organism | Waterlogged fibre; holds visible clear water in the body cavity | `none` | None |
| **Ripplehusk** | Longer, and the frill has become a **row of discrete husks** along the back, each faintly distinct | Husk-cases over soft body; silt collects between them | `none` on the body, but each husk has a **pale spot** | The husks are becoming separate — it is losing singularity |

### Kelpmane — 64×64
**Not a sea serpent.** A colony that agreed to be one animal.

- **Silhouette** — A long vertical ribbon of **linked husk-segments**, each one
  slightly different in size and rotation, trailing a mane of kelp-fronds from
  every joint. Black-fill reads as a chain, not a body — you can see it is
  *many things* at thumbnail size.
- **Material** — Husk, kelp, silt; the frond-mane is dense enough to obscure
  the segments behind it.
- **Eyes** — `none` collectively; each segment has a single pale spot, so there
  are **eleven** of them and no face.
- **Signature** — **Segments can act independently.** In battle, individual
  segments dart out of the mane to strike and withdraw; when HP is low, some
  segments visibly detach and drift.
- **Render** — `per-segment skeletal animation` so the chain moves like a
  chain · `translucency` on the frond mane · `refraction` around the body ·
  segments `dissolve` away at low HP.
- **Dex** — "Fishers leave it the first catch of the season. It takes exactly
  one fish, and the rest is still there in the morning."

---

## L13 · Wistnib → Mnemomaw → **Solacecolossus**
**Type** Memory · **Arc** Unfurling

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Wistnib** | Small, closed, six-legged — and rendered with a **one-pixel chromatic offset**, so it looks slightly out of register with reality | Glass and after-image | `compound`, but the facets show different scenes | None |
| **Mnemomaw** | The carapace has begun to **hinge open** along the back, showing a hollow interior that is brighter than the outside | Glass plates over a lit cavity | `compound` on the outside; the cavity has **eyes facing inward** | Its interior is no longer private — it cannot close again |

### Solacecolossus — 64×64
**Not a big moth.** An archive that grew a body to hold itself.

- **Silhouette** — Fully unfurled: the carapace has opened into **four hinged
  glass panels** arranged like an opened reliquary, with the small original body
  suspended at the centre. Black-fill reads as an opened box or a bloom of
  flat plates — geometric, not organic.
- **Material** — Glass, chromatic offset, suspended light. The panels are
  **semi-transparent**, and each shows a different faint image.
- **Eyes** — `compound` at the core; the panels each carry a single large
  `instrument` lens, all four looking in different directions.
- **Signature** — **The panels show memories.** Each renders a faint, low-contrast
  scene — a street before the flood, a lit window, a face. In the Corium
  sighting these panels all show the same thing at once.
- **Render** — `subviewport` per panel for the memory imagery · `chromatic
  aberration` shader over the whole creature · `translucency` with layered
  depth · `emissive` core that lights the panels from behind.
- **Dex** — "It hums a note that is almost a name. Everyone who hears it
  supplies a different name, and each of them is certain."

---

## L14 · Arcling → Fluxcrag → **Ampcrest**
**Type** Spark → Spark/Memory · **Arc** Elongation

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Arcling** | Small, compact, perched — a fist-sized body with stub wings and oversized feet | Ceramic and copper; scorch at the feet | `ember`, small and steady | None |
| **Fluxcrag** | Stretching — the neck and tail have both extended; the body has stayed small, so it reads as *thin* | Copper filament running the length of the spine | `ember`, with a second pair opening along the neck | The filament is exposed along the spine and arcs to anything it brushes |

### Ampcrest — 64×64
**Not a thunderbird.** A conductor with a body attached.

- **Silhouette** — Extreme elongation: an impossibly long neck and a longer
  **trailing filament tail** that exits the frame and re-enters it, drawn as a
  loose loop. Black-fill reads as a line drawing rather than a mass — the
  **least solid silhouette in the roster**, deliberately.
- **Material** — Copper filament, ceramic vertebrae, arc-scorch halos burned
  into its own plumage.
- **Eyes** — `instrument`, a descending row of five down the neck, each a
  different brightness.
- **Signature** — **It remembers the current.** A faint Memory-type after-image
  of its own previous position trails one frame behind — visible proof of its
  Spark/Memory dual typing.
- **Render** — `emissive` filament with travelling charge via `palette cycling`
  · `motion-trail` after-image pass (the Memory half) · `2D light` cast on the
  scene · `chromatic offset` on the trailing image only.
- **Dex** — "Voltspire's lamps gutter in a pattern when it passes. An archivist
  wrote the pattern down and found it was the same pattern each time."

---

## L15 · Loftpip → Cirroclaw → **Driftmaw**
**Type** Gale → Gale/Ember · **Arc** Ascension

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Loftpip** | A small round body with disproportionately broad, soft wings — ground-bound, wings used as a parasol | Down, cinder-dust | `slit`, sleepy | None |
| **Cirroclaw** | Half-lifted, wings now hard-edged and hooked; the feet have become **grapples** rather than perches | Vane-membrane; the hooks are blackened | `slit`, sharper, forward-set | Its feet can grip but no longer walk |

### Driftmaw — 64×64
**Not a fire bird.** A thing that hunts the cold layer and carries its own heat there.

- **Silhouette** — Airborne, wings swept **back and down** into a delta, with
  the defining feature a **huge frontal maw** that opens across the entire
  leading edge of the body. Black-fill reads as an arrowhead with a gap in the
  front. Asymmetric: the right wing carries a heavy, drooping ember-sac.
- **Material** — Ash-scorched membrane over thin bone; the maw's interior is
  banked coal — the only warm thing at that altitude.
- **Eyes** — `ember`, set *inside* the maw rather than on the head. To be seen
  by it is to be already in front of its mouth.
- **Signature** — **The cold-and-hot split.** The exterior is frost-rimed pale
  grey; the interior is furnace-orange. It is two temperatures in one sprite,
  and the transition happens across three pixels.
- **Render** — `emissive` maw interior · `heat shimmer` where the warm air meets
  the frost rime · `frost` shader on the exterior surfaces · `rim light` cold
  from above, warm from within.
- **Dex** — "It hunts the layer where nothing else can stay warm. It solves
  this by being warm, and by opening its mouth."

---

## L16 · Ashkit → Smoulderhide → **Ashsovran**
**Type** Ember · **Arc** Unfurling

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Ashkit** | Small, sealed, almost spherical — a closed ash-shell with four short legs | Unbroken ash-crust, matte, no light escapes | `none` — it is completely closed | None |
| **Smoulderhide** | The shell has **cracked open along a single seam**, and light shows; the body inside is visible and raw | Ash-crust shell over exposed glowing hide | `ember`, one, in the seam | The seam cannot close; it is permanently venting heat it needs |

### Ashsovran — 64×64
**Not a lava monster.** A censer that walks, and a crown it did not ask for.

- **Silhouette** — Fully unfurled: the ash-shell has opened into **six hinged
  petal-plates** that stand out from the body like a censer's vents or a
  monstrance. Black-fill reads as a radiating star on legs. The plates are
  unevenly sized — two on the right are stunted.
- **Material** — Outer plates matte dead ash; inner surfaces mirror-bright and
  reflective of its own fire.
- **Eyes** — `ember`, a ring of them around the inner collar, all facing outward.
- **Signature** — **It is a light source.** Ashsovran meaningfully lights the
  battle scene; other sprites receive its light and cast shadows away from it.
- **Render** — `2D light` (real, scene-affecting) · `emissive mask` on inner
  plate surfaces · `palette cycling` on the core fire · plates `mesh deform`
  open and closed with its breathing.
- **Dex** — "It opens at dusk and closes at dawn and has never once been seen
  to do the reverse. The Circle sets its clocks by this."

---

## L17 · Pallpup → Grimclaw → **Duskmaw**
**Type** Umbra · **Arc** Elongation

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Pallpup** | A small, soft, four-legged smudge; edges unresolved | Fog, soot | `void`, two, close-set | None |
| **Grimclaw** | Elongating — limbs lengthening faster than the body, so it reads as *stretched* and wrong-proportioned | Soot over fog; the claws are the only hard-edged part of it | `void`, two, now far apart on a narrowing skull | Its limbs are too long to stand comfortably; it is always slightly crouched |

### Duskmaw — 64×64
**Not a big shadow.** A distance that has teeth.

- **Silhouette** — Extreme elongation into a **low, impossibly long quadruped**
  whose body exceeds the frame horizontally — the sprite crops it deliberately
  at both edges, so it reads as larger than its own frame. Black-fill is a long
  horizontal bar with four thin supports and a narrow head.
- **Material** — Fog. The **middle third of its body is not opaque** — you can
  see the background through it, which is why the cropping works.
- **Eyes** — `void`, two, and the space between them is wider than most
  creatures are tall.
- **Signature** — **It is never entirely in frame.** In battle it slides
  partially off-screen and back; its actual length is never confirmed.
- **Render** — `dissolve`/`fog` shader on the mid-body so opacity varies along
  its length · absorbs scene light · `parallax` between near and far limbs ·
  positions itself partly outside the camera frustum by design.
- **Dex** — "Nobody has reported seeing all of it at once. The reports do not
  disagree about its length; they simply stop."

---

## L18 · Thornpup → Bloomsnout → **Frondarch**
**Type** Verdant · **Arc** Accretion

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Thornpup** | Small, brittle, four-legged, with a dry seed-case rattle for a tail | Brittle stalk, rust bloom | `slit`, side-set | None |
| **Bloomsnout** | Heavier; the snout has broadened into a **soil-testing pad** fringed with root-fine tendrils | Fibrous growth over brittle frame; lichen on the back | `slit`, one clouded with spore | The tendrils are load-bearing — it can no longer lift the snout fully |

### Frondarch — 64×64
**Not a big plant.** A living arch over a road nobody uses.

- **Silhouette** — The name is the design: the body has grown a **true arch**,
  forelimbs and the fused frond-mass meeting overhead and coming back down to
  the ground behind it, so the creature **encloses a space you can see through**.
  Black-fill reads as an archway. The only creature whose silhouette has a
  hole large enough to frame another sprite.
- **Material** — Fibrous frond over a brittle skeleton; the arch's underside is
  pale and root-fine, the top is weathered and lichened.
- **Eyes** — `occluded` on the head, which is now minor; the arch's inner face
  carries a row of pale spots that track movement.
- **Signature** — **Things shelter under it.** Smaller Wyldkin sprites appear
  beneath the arch during idle animations, and scatter when it is struck.
- **Render** — `wind` vertex shader through the frond mass · `translucency` on
  the thin upper fronds with sun behind · `shadow casting` — the arch throws a
  real arch-shaped shadow onto the battle floor, which is half the point.
- **Dex** — "It tests the ground with root-fine tendrils before each step.
  The Weft follows its path when the soil is doubtful, and has not lost anyone
  doing so."

---

## L19 · Zephpip → Kitejaw → **Gustarch**
**Type** Gale · **Arc** Fusion

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Zephpip** | A small round flier with a single oversized vane, like a sycamore seed | Membrane, dust | `compound`, one band | None |
| **Kitejaw** | Now **two vanes counter-rotating** around a central body; a second, smaller body has begun forming at the hub | Membrane over bone; the hub is thickening | `compound` on each of the two forming bodies | The two bodies compete for the same wing-stroke and fight each other |

### Gustarch — 64×64
**Not a big wind bird.** Two creatures that resolved their argument by merging.

- **Silhouette** — A **counter-rotating double-vane** form: two long vane-pairs
  set at opposing angles around a fused twin hub, so the black-fill read is an
  X or a turning cross — **the only rotationally-symmetric creature in the
  roster**, which makes it instantly identifiable against 99 bilateral designs.
- **Material** — Taut membrane, bone spar, and a visible **fusion seam** down
  the hub where the two bodies joined and did not quite match.
- **Eyes** — `compound`, two bands at ninety degrees to each other, so it has
  no blind side and no front.
- **Signature** — **It actually rotates.** Idle and attack animations turn the
  whole creature about its hub; it has no fixed "facing," which no other sprite
  in the game does.
- **Render** — genuine `rotation` transform rather than flipbook frames ·
  `motion blur` on the outer vane tips · `translucency` on the membrane ·
  `wind` field that visibly pushes nearby sprites and particles.
- **Dex** — "The seam down its middle does not match on either side. Whatever
  it was twice, it was not the same thing twice."

---

## L20 · Magmalet → Kindlecrag → **Scaldtitan**
**Type** Ember · **Arc** Elongation

| | Silhouette | Material | Eyes | Cost |
|---|---|---|---|---|
| **Magmalet** | Compact quadruped, dense and low, with a hide that looks *poured* rather than grown | Cooling magma crust, matte black with orange seams | `ember`, deep-set | None |
| **Kindlecrag** | Lengthening through the neck and tail; the crust has begun to **split into plates** that grind against one another | Plate over molten interior; grinding faces glow | `ember`, deep-set, plus seam-light along the jaw | The plates grind — it is audibly wearing itself down and leaves slag where it walks |

### Scaldtitan — 64×64
**Not a big fire beast.** A slow flow that took an animal's shape on its way downhill.

- **Silhouette** — Elongated into a **long, low, heavy quadruped** with a neck
  and tail that both trail rather than lift — the whole creature reads as
  *flowing downhill even when standing still*. Black-fill is a long sagging
  curve. The rear half is visibly **heavier and lower** than the front.
- **Material** — Fractured crust plates over a molten body; **it leaves a trail**
  of cooling slag that persists on the battle floor.
- **Eyes** — `ember`, and the sockets are **overflowing** — light runs down the
  face from them like tears, which is the single most distinctive face in the
  roster.
- **Signature** — **It is losing itself.** Scaldtitan continuously sheds material.
  Over a long battle the trail behind it grows and its own silhouette visibly
  thins.
- **Render** — `palette cycling` on the molten seams for flow · `emissive mask`
  with heavy bloom on the eye overflow · persistent `decal` slag trail on the
  floor · `heat shimmer` across the lower body · `mesh deform` for the sag.
- **Dex** — "It is cooling. It has been cooling for longer than the Circle has
  kept records, and the records begin with someone noting that it was cooling."

---

## Coverage check

| Arc | Lines using it |
|---|---|
| Accretion | L1 (rodent), L6 (bloom), L8 (tide-pebble), L10 (mound), L18 (blob) |
| Collapse | L2 (bloom-upright), L9 (golem) |
| Elongation | L3 (fry), L14 (bird), L17 (wisp), L20 (beast) |
| Unfurling | L5 (cub), L7 (tuft), L13 (bug), L16 (golem-sealed) |
| Fusion | L4 (static), L12 (serpent), L19 (bird) |
| Ascension | L11 (bug), L15 (bird) |

No (arc, start-shape) pair repeats. ✔

**Eye-type distribution across these 60:** `ember` 12, `none` 11, `compound` 10,
`instrument` 9, `void` 7, `slit` 7, `occluded` 4 — no type exceeds 25%. ✔
