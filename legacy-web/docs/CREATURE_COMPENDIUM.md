# Ashvale — Creature Compendium (Act 1)

_Auto-generated from `js/data/wyldkin.js` + `js/data/moves.js`. Regenerate if the data changes._

---

## 1. Roster at a glance

- **Total species in game data:** 100
  - Catchable wild/route species: **98**
  - Starter / companion: **1** (Elari — `catch: 0`, story-granted)
  - Circle Elder signature aces: **2** (Monolith, Verdania — `catch: 30`, very rare)
  - Story-only "glimpse" (uncatchable, no battle stats used): **1** (Corium — Kinlog entry `??? — data corrupted`)
- **Species that evolve:** 51 (Cindermouse, Emberat, Bogbloom, Marshmaw, Brinelet, Sculkfin, Fizzle, Arclet, Gloamkit, Umbrafang, Thornbud, Bramblehorn, Driftling, Kitehawk, Echoling, Slaglet, Cinderkin, Reveriekit, Ampchit, Bognib, Bogjaw, Pyrechit, Ashfang, Quartzmite, Flintcrag, Vanepip, Pinionsnout, Brinib, Marshsprout, Ripplehusk, Wistnib, Mnemomaw, Blazesprout, Umbrafry, Arcling, Fluxcrag, Loftpip, Cirroclaw, Ashkit, Smoulderhide, Pallpup, Grimclaw, Thornpup, Bloomsnout, Arcwisp, Rubblemite, Zephpip, Kitejaw, Magmalet, Kindlecrag, Flintchit)
- **Species that are an evolved form:** 51 (Emberat, Marshmaw, Infernat, Quagmire, Sculkfin, Maelkin, Arclet, Galvanox, Umbrafang, Duskwarden, Bramblehorn, Verdethorn, Kitehawk, Stormcrest, Mnemoth, Basaltus, Magmalith, Orasovran, Sparkcrest, Bogjaw, Reefreign, Ashfang, Ashguard, Flintcrag, Gravcrest, Pinionsnout, Stratuscolossus, Frondtitan, Ripplehusk, Kelpmane, Mnemomaw, Solacecolossus, Ashreign, Sableguard, Fluxcrag, Ampcrest, Cirroclaw, Driftmaw, Smoulderhide, Ashsovran, Grimclaw, Duskmaw, Bloomsnout, Frondarch, Ionreign, Ferrotitan, Kitejaw, Gustarch, Kindlecrag, Scaldtitan, Screemane)
- **Distinct evolution lines:** 31 — **20 three-stage** (Cindermouse→Emberat→Infernat; Bogbloom→Marshmaw→Quagmire; Brinelet→Sculkfin→Maelkin; Fizzle→Arclet→Galvanox; Gloamkit→Umbrafang→Duskwarden; Thornbud→Bramblehorn→Verdethorn; Driftling→Kitehawk→Stormcrest; Bognib→Bogjaw→Reefreign; Pyrechit→Ashfang→Ashguard; Quartzmite→Flintcrag→Gravcrest; Vanepip→Pinionsnout→Stratuscolossus; Marshsprout→Ripplehusk→Kelpmane; Wistnib→Mnemomaw→Solacecolossus; Arcling→Fluxcrag→Ampcrest; Loftpip→Cirroclaw→Driftmaw; Ashkit→Smoulderhide→Ashsovran; Pallpup→Grimclaw→Duskmaw; Thornpup→Bloomsnout→Frondarch; Zephpip→Kitejaw→Gustarch; Magmalet→Kindlecrag→Scaldtitan); **11 two-stage** (Echoling→Mnemoth; Slaglet→Basaltus; Cinderkin→Magmalith; Reveriekit→Orasovran; Ampchit→Sparkcrest; Brinib→Frondtitan; Blazesprout→Ashreign; Umbrafry→Sableguard; Arcwisp→Ionreign; Rubblemite→Ferrotitan; Flintchit→Screemane)
- **Single-stage species (no evolution):** 17
- **Elemental types used:** 9 (Ash, Ember, Verdant, Tide, Spark, Stone, Gale, Umbra, Memory)

---

## 2. Elemental types & effectiveness

Ashvale uses **9 elemental types**. Every Wyldkin has one or two types, and every damaging move has exactly one type. A hit's damage is multiplied by how its move type matches the target's type(s).

### The types

- **Ash** — The dust of the Cinderfall itself — the wasteland's baseline. Middling against everything; resisted only by Stone.
- **Ember** — Fire and live cinders. Burns through Verdant growth; smothered by Tide, Stone, and other Embers.
- **Verdant** — Hardy life clawing back through poison. Drinks Tide and cracks Stone; scorched by Ember and shredded by Gale.
- **Tide** — Clean water, precious in the ash. Douses Ember and erodes Stone; parted by Verdant and shrugged off by Spark.
- **Spark** — Salvaged current. Leaps through Tide and Gale; grounded by Stone and earthed by Verdant.
- **Stone** — Rubble, rebar, and bedrock. Crushes Ember, Spark, and Gale; broken down by Verdant and Tide.
- **Gale** — Ash-laden wind and pressure. Shreds Verdant and scatters Umbra; grounded by Stone and out-sped by Spark.
- **Umbra** — Spectral dark, the Cinderfall's long shadow. Preys on Gale and Memory; folds in on itself.
- **Memory** — Elari's rare gift — remembrance made force. Unravels Umbra; strains against its own kind.

### How the multiplier works

- **×2 — super effective** ("It's very effective!")
- **×1 — neutral** (no message)
- **×0.5 — not very effective** ("It's not very effective...")
- **Dual-typed defenders multiply both matchups:** ×2 and ×2 → **×4** ("It's devastating!"); ×2 and ×0.5 → **×1**; ×0.5 and ×0.5 → **×0.25**.
- **STAB:** a move whose type matches the *user's* own type deals an extra **×1.5**.
- There are **no immunities (×0)** between types in Act 1.

### Full effectiveness matrix

Rows = the **attacking** move type; columns = the **defending** Wyldkin type. **`2`** = super effective · **`·`** = neutral · **`½`** = resisted.

| ATK ＼ DEF | Ash | Emb | Ver | Tid | Spa | Sto | Gal | Umb | Mem |
|---|---|---|---|---|---|---|---|---|---|
| **Ash** | · | · | · | · | · | ½ | · | · | · |
| **Ember** | · | ½ | 2 | ½ | · | ½ | · | · | · |
| **Verdant** | · | ½ | ½ | 2 | · | 2 | ½ | · | · |
| **Tide** | · | 2 | ½ | ½ | ½ | 2 | · | · | · |
| **Spark** | · | · | ½ | 2 | ½ | ½ | 2 | · | · |
| **Stone** | · | 2 | ½ | ½ | 2 | · | 2 | · | · |
| **Gale** | · | · | 2 | · | ½ | ½ | · | 2 | · |
| **Umbra** | · | · | · | · | · | · | 2 | ½ | 2 |
| **Memory** | · | · | · | · | · | · | · | 2 | ½ |

_Column key: Ash=Ash, Emb=Ember, Ver=Verdant, Tid=Tide, Spa=Spark, Sto=Stone, Gal=Gale, Umb=Umbra, Mem=Memory._

### Offensive matchups (what each type hits)

- **Ash** → super effective vs: —; not very effective vs: Stone
- **Ember** → super effective vs: Verdant; not very effective vs: Ember, Tide, Stone
- **Verdant** → super effective vs: Tide, Stone; not very effective vs: Ember, Verdant, Gale
- **Tide** → super effective vs: Ember, Stone; not very effective vs: Verdant, Tide, Spark
- **Spark** → super effective vs: Tide, Gale; not very effective vs: Verdant, Spark, Stone
- **Stone** → super effective vs: Ember, Spark, Gale; not very effective vs: Verdant, Tide
- **Gale** → super effective vs: Verdant, Umbra; not very effective vs: Spark, Stone
- **Umbra** → super effective vs: Gale, Memory; not very effective vs: Umbra
- **Memory** → super effective vs: Umbra; not very effective vs: Memory

### Defensive matchups (what hits each type)

- **Ash** takes ×2 from: —; resists (×½): —
- **Ember** takes ×2 from: Tide, Stone; resists (×½): Ember, Verdant
- **Verdant** takes ×2 from: Ember, Gale; resists (×½): Verdant, Tide, Spark, Stone
- **Tide** takes ×2 from: Verdant, Spark; resists (×½): Ember, Tide, Stone
- **Spark** takes ×2 from: Stone; resists (×½): Tide, Spark, Gale
- **Stone** takes ×2 from: Verdant, Tide; resists (×½): Ash, Ember, Spark, Gale
- **Gale** takes ×2 from: Spark, Stone, Umbra; resists (×½): Verdant
- **Umbra** takes ×2 from: Gale, Memory; resists (×½): Umbra
- **Memory** takes ×2 from: Umbra; resists (×½): Memory

---

## 3. Evolution mechanics & criteria

Act 1 uses a **single evolution mechanism: level-up**.

- **Criteria:** reaching the species' evolution level through natural XP gain. The check runs at the moment a Wyldkin levels up in battle (`A.game.gainXp`).
- **No other triggers exist in Act 1** — there are no evolution stones, friendship, trade, time-of-day, or held-item requirements.
- **Fusion Evolution** (the setting's signature mechanic) is intentionally **out of scope for Act 1** per the PRD and is not present in the data.
- On evolving, the Wyldkin **keeps its current moves and HP ratio**, its species changes, and its stats are recomputed from the evolved form's higher base stats.
- Evolved forms have their **own learnset** and can learn moves the base form never could (see each line below).

---

## 4. Evolution lines

### Cindermouse → Emberat

- **Trigger:** Cindermouse reaches **Lv 16** (level-up).
- **Types:** Ember → Ember
- **Base-stat total:** 192 → 282
- **Cindermouse learnset:** L1 Scratch, L1 Ember Spit, L6 Howl, L10 Cinder Lash
- **Emberat learnset:** L1 Scratch, L1 Ember Spit, L1 Cinder Lash, L16 Focus
- **New moves the evolved form brings:** Focus (L16)

### Emberat → Infernat

- **Trigger:** Emberat reaches **Lv 32** (level-up).
- **Types:** Ember → Ember
- **Base-stat total:** 282 → 364
- **Emberat learnset:** L1 Scratch, L1 Ember Spit, L1 Cinder Lash, L16 Focus
- **Infernat learnset:** L1 Cinder Lash, L1 Ember Spit, L1 Focus, L32 Magma Burst
- **New moves the evolved form brings:** Magma Burst (L32)

### Bogbloom → Marshmaw

- **Trigger:** Bogbloom reaches **Lv 18** (level-up).
- **Types:** Verdant → Verdant/Tide
- **Base-stat total:** 184 → 258
- **Bogbloom learnset:** L1 Tackle, L1 Vine Whip, L6 Guard Up, L9 Toxin, L12 Thorn Burst
- **Marshmaw learnset:** L1 Vine Whip, L1 Water Jet, L1 Thorn Burst, L20 Tidal Crash
- **New moves the evolved form brings:** Water Jet (L1), Tidal Crash (L20)

### Marshmaw → Quagmire

- **Trigger:** Marshmaw reaches **Lv 34** (level-up).
- **Types:** Verdant/Tide → Verdant/Tide
- **Base-stat total:** 258 → 332
- **Marshmaw learnset:** L1 Vine Whip, L1 Water Jet, L1 Thorn Burst, L20 Tidal Crash
- **Quagmire learnset:** L1 Tidal Crash, L1 Thorn Burst, L1 Vine Whip, L34 Bramble Wrath
- **New moves the evolved form brings:** Bramble Wrath (L34)

### Brinelet → Sculkfin

- **Trigger:** Brinelet reaches **Lv 16** (level-up).
- **Types:** Tide → Tide
- **Base-stat total:** 178 → 242
- **Brinelet learnset:** L1 Tackle, L1 Water Jet, L6 Howl, L12 Undertow
- **Sculkfin learnset:** L1 Water Jet, L1 Undertow, L1 Tackle, L18 Tidal Crash
- **New moves the evolved form brings:** Tidal Crash (L18)

### Sculkfin → Maelkin

- **Trigger:** Sculkfin reaches **Lv 34** (level-up).
- **Types:** Tide → Tide
- **Base-stat total:** 242 → 326
- **Sculkfin learnset:** L1 Water Jet, L1 Undertow, L1 Tackle, L18 Tidal Crash
- **Maelkin learnset:** L1 Undertow, L1 Tidal Crash, L1 Water Jet, L34 Undertow
- **New moves the evolved form brings:** — (same pool, higher stats)

### Fizzle → Arclet

- **Trigger:** Fizzle reaches **Lv 15** (level-up).
- **Types:** Spark → Spark
- **Base-stat total:** 182 → 246
- **Fizzle learnset:** L1 Scratch, L1 Spark Bite, L7 Glare, L13 Volt Arc
- **Arclet learnset:** L1 Spark Bite, L1 Volt Arc, L1 Glare, L20 Thunderclap
- **New moves the evolved form brings:** Thunderclap (L20)

### Arclet → Galvanox

- **Trigger:** Arclet reaches **Lv 33** (level-up).
- **Types:** Spark → Spark
- **Base-stat total:** 246 → 326
- **Arclet learnset:** L1 Spark Bite, L1 Volt Arc, L1 Glare, L20 Thunderclap
- **Galvanox learnset:** L1 Volt Arc, L1 Thunderclap, L1 Spark Bite, L33 Thunderclap
- **New moves the evolved form brings:** — (same pool, higher stats)

### Gloamkit → Umbrafang

- **Trigger:** Gloamkit reaches **Lv 17** (level-up).
- **Types:** Umbra → Umbra
- **Base-stat total:** 198 → 266
- **Gloamkit learnset:** L1 Scratch, L1 Hex, L6 Shadow Veil, L12 Umbral Bite
- **Umbrafang learnset:** L1 Umbral Bite, L1 Hex, L1 Shadow Veil, L20 Nightfall
- **New moves the evolved form brings:** Nightfall (L20)

### Umbrafang → Duskwarden

- **Trigger:** Umbrafang reaches **Lv 36** (level-up).
- **Types:** Umbra → Umbra
- **Base-stat total:** 266 → 340
- **Umbrafang learnset:** L1 Umbral Bite, L1 Hex, L1 Shadow Veil, L20 Nightfall
- **Duskwarden learnset:** L1 Nightfall, L1 Umbral Bite, L1 Shadow Veil, L36 Nightfall
- **New moves the evolved form brings:** — (same pool, higher stats)

### Thornbud → Bramblehorn

- **Trigger:** Thornbud reaches **Lv 16** (level-up).
- **Types:** Verdant → Verdant
- **Base-stat total:** 188 → 252
- **Thornbud learnset:** L1 Tackle, L1 Vine Whip, L6 Guard Up, L12 Thorn Burst
- **Bramblehorn learnset:** L1 Vine Whip, L1 Thorn Burst, L1 Guard Up, L18 Bramble Wrath
- **New moves the evolved form brings:** Bramble Wrath (L18)

### Bramblehorn → Verdethorn

- **Trigger:** Bramblehorn reaches **Lv 35** (level-up).
- **Types:** Verdant → Verdant
- **Base-stat total:** 252 → 320
- **Bramblehorn learnset:** L1 Vine Whip, L1 Thorn Burst, L1 Guard Up, L18 Bramble Wrath
- **Verdethorn learnset:** L1 Bramble Wrath, L1 Thorn Burst, L1 Guard Up, L35 Bramble Wrath
- **New moves the evolved form brings:** — (same pool, higher stats)

### Driftling → Kitehawk

- **Trigger:** Driftling reaches **Lv 15** (level-up).
- **Types:** Gale → Gale
- **Base-stat total:** 186 → 252
- **Driftling learnset:** L1 Tackle, L1 Gale Slash, L5 Glare, L12 Wind Cutter
- **Kitehawk learnset:** L1 Gale Slash, L1 Wind Cutter, L1 Glare, L20 Cyclone
- **New moves the evolved form brings:** Cyclone (L20)

### Kitehawk → Stormcrest

- **Trigger:** Kitehawk reaches **Lv 34** (level-up).
- **Types:** Gale → Gale
- **Base-stat total:** 252 → 328
- **Kitehawk learnset:** L1 Gale Slash, L1 Wind Cutter, L1 Glare, L20 Cyclone
- **Stormcrest learnset:** L1 Wind Cutter, L1 Cyclone, L1 Gale Slash, L34 Cyclone
- **New moves the evolved form brings:** — (same pool, higher stats)

### Echoling → Mnemoth

- **Trigger:** Echoling reaches **Lv 30** (level-up).
- **Types:** Memory → Memory
- **Base-stat total:** 204 → 304
- **Echoling learnset:** L1 Tackle, L1 Mind Spike, L8 Time Skip, L11 Lull, L14 Memory Flare
- **Mnemoth learnset:** L1 Memory Flare, L1 Mind Spike, L1 Time Skip, L30 Oblivion
- **New moves the evolved form brings:** Oblivion (L30)

### Slaglet → Basaltus

- **Trigger:** Slaglet reaches **Lv 20** (level-up).
- **Types:** Stone → Stone
- **Base-stat total:** 200 → 296
- **Slaglet learnset:** L1 Tackle, L1 Rock Toss, L6 Guard Up, L14 Boulder Slam
- **Basaltus learnset:** L1 Rock Toss, L1 Boulder Slam, L1 Guard Up, L22 Boulder Slam
- **New moves the evolved form brings:** — (same pool, higher stats)

### Cinderkin → Magmalith

- **Trigger:** Cinderkin reaches **Lv 22** (level-up).
- **Types:** Ember → Ember/Stone
- **Base-stat total:** 200 → 294
- **Cinderkin learnset:** L1 Scratch, L1 Ember Spit, L6 Rock Toss, L14 Cinder Lash
- **Magmalith learnset:** L1 Cinder Lash, L1 Rock Toss, L1 Ember Spit, L24 Magma Burst
- **New moves the evolved form brings:** Magma Burst (L24)

### Reveriekit → Orasovran

- **Trigger:** Reveriekit reaches **Lv 16** (level-up).
- **Types:** Memory → Memory
- **Base-stat total:** 214 → 339
- **Reveriekit learnset:** L1 Tackle, L1 Mind Spike, L7 Howl, L12 Memory Flare
- **Orasovran learnset:** L1 Memory Flare, L1 Mind Spike, L1 Focus, L19 Memory Flare
- **New moves the evolved form brings:** Focus (L1)

### Ampchit → Sparkcrest

- **Trigger:** Ampchit reaches **Lv 21** (level-up).
- **Types:** Spark → Spark/Tide
- **Base-stat total:** 206 → 340
- **Ampchit learnset:** L1 Tackle, L1 Spark Bite, L5 Glare, L13 Volt Arc, L9 Water Jet
- **Sparkcrest learnset:** L1 Thunderclap, L1 Volt Arc, L1 Glare, L25 Undertow
- **New moves the evolved form brings:** Thunderclap (L1), Undertow (L25)

### Bognib → Bogjaw

- **Trigger:** Bognib reaches **Lv 28** (level-up).
- **Types:** Tide → Tide
- **Base-stat total:** 192 → 310
- **Bognib learnset:** L1 Tackle, L1 Water Jet, L6 Glare, L12 Tidal Crash
- **Bogjaw learnset:** L1 Water Jet, L1 Tidal Crash, L1 Glare, L32 Undertow
- **New moves the evolved form brings:** Undertow (L32)

### Bogjaw → Reefreign

- **Trigger:** Bogjaw reaches **Lv 42** (level-up).
- **Types:** Tide → Tide
- **Base-stat total:** 310 → 355
- **Bogjaw learnset:** L1 Water Jet, L1 Tidal Crash, L1 Glare, L32 Undertow
- **Reefreign learnset:** L1 Undertow, L1 Tidal Crash, L1 Howl, L47 Undertow
- **New moves the evolved form brings:** Howl (L1)

### Pyrechit → Ashfang

- **Trigger:** Pyrechit reaches **Lv 23** (level-up).
- **Types:** Ember → Ember
- **Base-stat total:** 204 → 308
- **Pyrechit learnset:** L1 Scratch, L1 Ember Spit, L7 Guard Up, L13 Cinder Lash
- **Ashfang learnset:** L1 Ember Spit, L1 Cinder Lash, L1 Glare, L27 Magma Burst
- **New moves the evolved form brings:** Glare (L1), Magma Burst (L27)

### Ashfang → Ashguard

- **Trigger:** Ashfang reaches **Lv 37** (level-up).
- **Types:** Ember → Ember
- **Base-stat total:** 308 → 352
- **Ashfang learnset:** L1 Ember Spit, L1 Cinder Lash, L1 Glare, L27 Magma Burst
- **Ashguard learnset:** L1 Magma Burst, L1 Cinder Lash, L1 Glare, L43 Magma Burst
- **New moves the evolved form brings:** — (same pool, higher stats)

### Quartzmite → Flintcrag

- **Trigger:** Quartzmite reaches **Lv 15** (level-up).
- **Types:** Stone → Stone
- **Base-stat total:** 206 → 299
- **Quartzmite learnset:** L1 Tackle, L1 Rock Toss, L6 Focus, L12 Boulder Slam
- **Flintcrag learnset:** L1 Rock Toss, L1 Boulder Slam, L1 Howl, L18 Boulder Slam
- **New moves the evolved form brings:** Howl (L1)

### Flintcrag → Gravcrest

- **Trigger:** Flintcrag reaches **Lv 30** (level-up).
- **Types:** Stone → Stone
- **Base-stat total:** 299 → 358
- **Flintcrag learnset:** L1 Rock Toss, L1 Boulder Slam, L1 Howl, L18 Boulder Slam
- **Gravcrest learnset:** L1 Boulder Slam, L1 Rock Toss, L1 Glare, L33 Boulder Slam
- **New moves the evolved form brings:** Glare (L1)

### Vanepip → Pinionsnout

- **Trigger:** Vanepip reaches **Lv 28** (level-up).
- **Types:** Gale → Gale
- **Base-stat total:** 198 → 299
- **Vanepip learnset:** L1 Tackle, L1 Gale Slash, L6 Guard Up, L12 Wind Cutter
- **Pinionsnout learnset:** L1 Gale Slash, L1 Wind Cutter, L1 Focus, L32 Cyclone
- **New moves the evolved form brings:** Focus (L1), Cyclone (L32)

### Pinionsnout → Stratuscolossus

- **Trigger:** Pinionsnout reaches **Lv 42** (level-up).
- **Types:** Gale → Gale
- **Base-stat total:** 299 → 349
- **Pinionsnout learnset:** L1 Gale Slash, L1 Wind Cutter, L1 Focus, L32 Cyclone
- **Stratuscolossus learnset:** L1 Cyclone, L1 Wind Cutter, L1 Glare, L45 Cyclone
- **New moves the evolved form brings:** Glare (L1)

### Brinib → Frondtitan

- **Trigger:** Brinib reaches **Lv 28** (level-up).
- **Types:** Verdant → Verdant
- **Base-stat total:** 223 → 334
- **Brinib learnset:** L1 Scratch, L1 Vine Whip, L7 Focus, L10 Thorn Burst
- **Frondtitan learnset:** L1 Bramble Wrath, L1 Thorn Burst, L1 Guard Up, L32 Bramble Wrath
- **New moves the evolved form brings:** Bramble Wrath (L1), Guard Up (L1), Bramble Wrath (L32)

### Marshsprout → Ripplehusk

- **Trigger:** Marshsprout reaches **Lv 26** (level-up).
- **Types:** Tide → Tide
- **Base-stat total:** 194 → 303
- **Marshsprout learnset:** L1 Tackle, L1 Water Jet, L6 Focus, L10 Tidal Crash
- **Ripplehusk learnset:** L1 Water Jet, L1 Tidal Crash, L1 Howl, L31 Undertow
- **New moves the evolved form brings:** Howl (L1), Undertow (L31)

### Ripplehusk → Kelpmane

- **Trigger:** Ripplehusk reaches **Lv 40** (level-up).
- **Types:** Tide → Tide
- **Base-stat total:** 303 → 355
- **Ripplehusk learnset:** L1 Water Jet, L1 Tidal Crash, L1 Howl, L31 Undertow
- **Kelpmane learnset:** L1 Undertow, L1 Tidal Crash, L1 Focus, L46 Undertow
- **New moves the evolved form brings:** Focus (L1)

### Wistnib → Mnemomaw

- **Trigger:** Wistnib reaches **Lv 14** (level-up).
- **Types:** Memory → Memory
- **Base-stat total:** 194 → 305
- **Wistnib learnset:** L1 Scratch, L1 Mind Spike, L5 Time Skip, L13 Memory Flare
- **Mnemomaw learnset:** L1 Mind Spike, L1 Memory Flare, L1 Glare, L18 Memory Flare
- **New moves the evolved form brings:** Glare (L1)

### Mnemomaw → Solacecolossus

- **Trigger:** Mnemomaw reaches **Lv 30** (level-up).
- **Types:** Memory → Memory
- **Base-stat total:** 305 → 356
- **Mnemomaw learnset:** L1 Mind Spike, L1 Memory Flare, L1 Glare, L18 Memory Flare
- **Solacecolossus learnset:** L1 Memory Flare, L1 Mind Spike, L1 Glare, L35 Memory Flare
- **New moves the evolved form brings:** — (same pool, higher stats)

### Blazesprout → Ashreign

- **Trigger:** Blazesprout reaches **Lv 17** (level-up).
- **Types:** Ember → Ember
- **Base-stat total:** 218 → 327
- **Blazesprout learnset:** L1 Scratch, L1 Ember Spit, L6 Howl, L12 Cinder Lash
- **Ashreign learnset:** L1 Magma Burst, L1 Cinder Lash, L1 Guard Up, L22 Magma Burst
- **New moves the evolved form brings:** Magma Burst (L1), Guard Up (L1), Magma Burst (L22)

### Umbrafry → Sableguard

- **Trigger:** Umbrafry reaches **Lv 23** (level-up).
- **Types:** Umbra → Umbra/Ash
- **Base-stat total:** 216 → 342
- **Umbrafry learnset:** L1 Tackle, L1 Hex, L7 Guard Up, L11 Umbral Bite, L11 Tackle
- **Sableguard learnset:** L1 Nightfall, L1 Umbral Bite, L1 Guard Up, L29 Scratch
- **New moves the evolved form brings:** Nightfall (L1), Scratch (L29)

### Arcling → Fluxcrag

- **Trigger:** Arcling reaches **Lv 24** (level-up).
- **Types:** Spark → Spark
- **Base-stat total:** 202 → 301
- **Arcling learnset:** L1 Scratch, L1 Spark Bite, L6 Glare, L10 Volt Arc, L10 Mind Spike
- **Fluxcrag learnset:** L1 Spark Bite, L1 Volt Arc, L1 Guard Up, L28 Thunderclap
- **New moves the evolved form brings:** Guard Up (L1), Thunderclap (L28)

### Fluxcrag → Ampcrest

- **Trigger:** Fluxcrag reaches **Lv 38** (level-up).
- **Types:** Spark → Spark/Memory
- **Base-stat total:** 301 → 361
- **Fluxcrag learnset:** L1 Spark Bite, L1 Volt Arc, L1 Guard Up, L28 Thunderclap
- **Ampcrest learnset:** L1 Thunderclap, L1 Volt Arc, L1 Guard Up, L43 Memory Flare
- **New moves the evolved form brings:** Memory Flare (L43)

### Loftpip → Cirroclaw

- **Trigger:** Loftpip reaches **Lv 21** (level-up).
- **Types:** Gale → Gale
- **Base-stat total:** 206 → 305
- **Loftpip learnset:** L1 Scratch, L1 Gale Slash, L5 Guard Up, L13 Wind Cutter
- **Cirroclaw learnset:** L1 Gale Slash, L1 Wind Cutter, L1 Guard Up, L27 Cyclone
- **New moves the evolved form brings:** Cyclone (L27)

### Cirroclaw → Driftmaw

- **Trigger:** Cirroclaw reaches **Lv 35** (level-up).
- **Types:** Gale → Gale/Ember
- **Base-stat total:** 305 → 358
- **Cirroclaw learnset:** L1 Gale Slash, L1 Wind Cutter, L1 Guard Up, L27 Cyclone
- **Driftmaw learnset:** L1 Cyclone, L1 Wind Cutter, L1 Glare, L39 Magma Burst
- **New moves the evolved form brings:** Glare (L1), Magma Burst (L39)

### Ashkit → Smoulderhide

- **Trigger:** Ashkit reaches **Lv 23** (level-up).
- **Types:** Ember → Ember
- **Base-stat total:** 206 → 301
- **Ashkit learnset:** L1 Scratch, L1 Ember Spit, L5 Howl, L12 Cinder Lash
- **Smoulderhide learnset:** L1 Ember Spit, L1 Cinder Lash, L1 Guard Up, L28 Magma Burst
- **New moves the evolved form brings:** Guard Up (L1), Magma Burst (L28)

### Smoulderhide → Ashsovran

- **Trigger:** Smoulderhide reaches **Lv 37** (level-up).
- **Types:** Ember → Ember
- **Base-stat total:** 301 → 356
- **Smoulderhide learnset:** L1 Ember Spit, L1 Cinder Lash, L1 Guard Up, L28 Magma Burst
- **Ashsovran learnset:** L1 Magma Burst, L1 Cinder Lash, L1 Focus, L41 Magma Burst
- **New moves the evolved form brings:** Focus (L1)

### Pallpup → Grimclaw

- **Trigger:** Pallpup reaches **Lv 26** (level-up).
- **Types:** Umbra → Umbra
- **Base-stat total:** 200 → 312
- **Pallpup learnset:** L1 Scratch, L1 Hex, L5 Focus, L12 Umbral Bite
- **Grimclaw learnset:** L1 Hex, L1 Umbral Bite, L1 Focus, L29 Nightfall
- **New moves the evolved form brings:** Nightfall (L29)

### Grimclaw → Duskmaw

- **Trigger:** Grimclaw reaches **Lv 40** (level-up).
- **Types:** Umbra → Umbra
- **Base-stat total:** 312 → 362
- **Grimclaw learnset:** L1 Hex, L1 Umbral Bite, L1 Focus, L29 Nightfall
- **Duskmaw learnset:** L1 Nightfall, L1 Umbral Bite, L1 Guard Up, L43 Nightfall
- **New moves the evolved form brings:** Guard Up (L1)

### Thornpup → Bloomsnout

- **Trigger:** Thornpup reaches **Lv 26** (level-up).
- **Types:** Verdant → Verdant
- **Base-stat total:** 204 → 311
- **Thornpup learnset:** L1 Scratch, L1 Vine Whip, L6 Guard Up, L11 Thorn Burst
- **Bloomsnout learnset:** L1 Vine Whip, L1 Thorn Burst, L1 Glare, L31 Bramble Wrath
- **New moves the evolved form brings:** Glare (L1), Bramble Wrath (L31)

### Bloomsnout → Frondarch

- **Trigger:** Bloomsnout reaches **Lv 40** (level-up).
- **Types:** Verdant → Verdant
- **Base-stat total:** 311 → 356
- **Bloomsnout learnset:** L1 Vine Whip, L1 Thorn Burst, L1 Glare, L31 Bramble Wrath
- **Frondarch learnset:** L1 Bramble Wrath, L1 Thorn Burst, L1 Howl, L44 Bramble Wrath
- **New moves the evolved form brings:** Howl (L1)

### Arcwisp → Ionreign

- **Trigger:** Arcwisp reaches **Lv 21** (level-up).
- **Types:** Spark → Spark/Ash
- **Base-stat total:** 222 → 335
- **Arcwisp learnset:** L1 Tackle, L1 Spark Bite, L6 Howl, L11 Volt Arc
- **Ionreign learnset:** L1 Thunderclap, L1 Volt Arc, L1 Guard Up, L25 Scratch
- **New moves the evolved form brings:** Thunderclap (L1), Guard Up (L1), Scratch (L25)

### Rubblemite → Ferrotitan

- **Trigger:** Rubblemite reaches **Lv 21** (level-up).
- **Types:** Stone → Stone
- **Base-stat total:** 214 → 339
- **Rubblemite learnset:** L1 Scratch, L1 Rock Toss, L5 Howl, L12 Boulder Slam
- **Ferrotitan learnset:** L1 Boulder Slam, L1 Rock Toss, L1 Focus, L23 Boulder Slam
- **New moves the evolved form brings:** Focus (L1)

### Zephpip → Kitejaw

- **Trigger:** Zephpip reaches **Lv 15** (level-up).
- **Types:** Gale → Gale
- **Base-stat total:** 192 → 313
- **Zephpip learnset:** L1 Tackle, L1 Gale Slash, L7 Howl, L12 Wind Cutter
- **Kitejaw learnset:** L1 Gale Slash, L1 Wind Cutter, L1 Focus, L20 Cyclone
- **New moves the evolved form brings:** Focus (L1), Cyclone (L20)

### Kitejaw → Gustarch

- **Trigger:** Kitejaw reaches **Lv 30** (level-up).
- **Types:** Gale → Gale
- **Base-stat total:** 313 → 356
- **Kitejaw learnset:** L1 Gale Slash, L1 Wind Cutter, L1 Focus, L20 Cyclone
- **Gustarch learnset:** L1 Cyclone, L1 Wind Cutter, L1 Glare, L33 Cyclone
- **New moves the evolved form brings:** Glare (L1)

### Magmalet → Kindlecrag

- **Trigger:** Magmalet reaches **Lv 23** (level-up).
- **Types:** Ember → Ember
- **Base-stat total:** 204 → 308
- **Magmalet learnset:** L1 Scratch, L1 Ember Spit, L6 Guard Up, L11 Cinder Lash
- **Kindlecrag learnset:** L1 Ember Spit, L1 Cinder Lash, L1 Howl, L26 Magma Burst
- **New moves the evolved form brings:** Howl (L1), Magma Burst (L26)

### Kindlecrag → Scaldtitan

- **Trigger:** Kindlecrag reaches **Lv 37** (level-up).
- **Types:** Ember → Ember
- **Base-stat total:** 308 → 356
- **Kindlecrag learnset:** L1 Ember Spit, L1 Cinder Lash, L1 Howl, L26 Magma Burst
- **Scaldtitan learnset:** L1 Magma Burst, L1 Cinder Lash, L1 Guard Up, L39 Magma Burst
- **New moves the evolved form brings:** Guard Up (L1)

### Flintchit → Screemane

- **Trigger:** Flintchit reaches **Lv 26** (level-up).
- **Types:** Stone → Stone
- **Base-stat total:** 217 → 338
- **Flintchit learnset:** L1 Scratch, L1 Rock Toss, L7 Glare, L13 Boulder Slam
- **Screemane learnset:** L1 Boulder Slam, L1 Rock Toss, L1 Guard Up, L30 Boulder Slam
- **New moves the evolved form brings:** Guard Up (L1)

All other species are **single-stage** (they do not evolve in Act 1): Elari, Cinderhound, Puddlepup, Gravelkin, Boltvole, Dustcrow, Sootmoth, Glimmermoth, Ferrospine, Monolith, Verdania, Rootwarden, Shadearch, Shaleguard, Reveriewarden, Surfmane, Pallreign, ??? — data corrupted.

---

## 5. Full roster table

| Dex | Name | Type(s) | HP | ATK | DEF | SPD | BST | Catch | Evolves |
|----:|------|---------|---:|----:|----:|----:|----:|------:|---------|
| 00 | Elari | Memory/Gale | 52 | 55 | 50 | 68 | 225 | 0 | — |
| 01 | Cindermouse | Ember | 39 | 52 | 40 | 61 | 192 | 190 | → Emberat @L16 |
| 02 | Emberat | Ember | 60 | 80 | 58 | 84 | 282 | 90 | → Infernat @L32 |
| 03 | Cinderhound | Ember | 62 | 80 | 56 | 78 | 276 | 80 | — |
| 04 | Bogbloom | Verdant | 46 | 48 | 54 | 36 | 184 | 190 | → Marshmaw @L18 |
| 05 | Marshmaw | Verdant/Tide | 72 | 68 | 74 | 44 | 258 | 70 | → Quagmire @L34 |
| 06 | Puddlepup | Tide | 48 | 50 | 46 | 58 | 202 | 180 | — |
| 07 | Gravelkin | Stone | 58 | 60 | 80 | 26 | 224 | 150 | — |
| 08 | Boltvole | Spark | 42 | 54 | 42 | 74 | 212 | 170 | — |
| 09 | Dustcrow | Ash/Gale | 46 | 56 | 44 | 72 | 218 | 160 | — |
| 10 | Sootmoth | Ash/Gale | 40 | 44 | 40 | 64 | 188 | 190 | — |
| 11 | Glimmermoth | Gale | 44 | 46 | 44 | 68 | 202 | 170 | — |
| 12 | Ferrospine | Stone/Ash | 66 | 72 | 70 | 40 | 248 | 85 | — |
| 13 | Monolith | Stone | 92 | 80 | 96 | 30 | 298 | 30 | — |
| 14 | Verdania | Verdant/Tide | 90 | 76 | 82 | 58 | 306 | 30 | — |
| 15 | Infernat | Ember | 80 | 104 | 76 | 104 | 364 | 30 | (from Emberat) |
| 16 | Quagmire | Verdant/Tide | 100 | 88 | 92 | 52 | 332 | 30 | (from Marshmaw) |
| 17 | Brinelet | Tide | 44 | 40 | 42 | 52 | 178 | 180 | → Sculkfin @L16 |
| 18 | Sculkfin | Tide | 60 | 58 | 56 | 68 | 242 | 80 | → Maelkin @L34 |
| 19 | Maelkin | Tide | 82 | 82 | 74 | 88 | 326 | 45 | (from Sculkfin) |
| 20 | Fizzle | Spark | 40 | 46 | 38 | 58 | 182 | 180 | → Arclet @L15 |
| 21 | Arclet | Spark | 54 | 64 | 50 | 78 | 246 | 80 | → Galvanox @L33 |
| 22 | Galvanox | Spark | 74 | 90 | 64 | 98 | 326 | 45 | (from Arclet) |
| 23 | Gloamkit | Umbra | 46 | 52 | 44 | 56 | 198 | 150 | → Umbrafang @L17 |
| 24 | Umbrafang | Umbra | 62 | 74 | 58 | 72 | 266 | 70 | → Duskwarden @L36 |
| 25 | Duskwarden | Umbra | 84 | 94 | 78 | 84 | 340 | 40 | (from Umbrafang) |
| 26 | Thornbud | Verdant | 50 | 48 | 52 | 38 | 188 | 170 | → Bramblehorn @L16 |
| 27 | Bramblehorn | Verdant | 68 | 66 | 72 | 46 | 252 | 75 | → Verdethorn @L35 |
| 28 | Verdethorn | Verdant | 90 | 88 | 90 | 52 | 320 | 40 | (from Bramblehorn) |
| 29 | Driftling | Gale | 42 | 44 | 40 | 60 | 186 | 180 | → Kitehawk @L15 |
| 30 | Kitehawk | Gale | 56 | 64 | 52 | 80 | 252 | 80 | → Stormcrest @L34 |
| 31 | Stormcrest | Gale | 76 | 86 | 66 | 100 | 328 | 45 | (from Kitehawk) |
| 32 | Echoling | Memory | 48 | 50 | 46 | 60 | 204 | 60 | → Mnemoth @L30 |
| 33 | Mnemoth | Memory | 74 | 76 | 68 | 86 | 304 | 30 | (from Echoling) |
| 34 | Slaglet | Stone | 54 | 52 | 64 | 30 | 200 | 170 | → Basaltus @L20 |
| 35 | Basaltus | Stone | 80 | 82 | 98 | 36 | 296 | 45 | (from Slaglet) |
| 36 | Cinderkin | Ember | 50 | 56 | 50 | 44 | 200 | 160 | → Magmalith @L22 |
| 37 | Magmalith | Ember/Stone | 82 | 88 | 84 | 40 | 294 | 40 | (from Cinderkin) |
| 38 | Reveriekit | Memory | 46 | 62 | 43 | 63 | 214 | 150 | → Orasovran @L16 |
| 39 | Orasovran | Memory | 73 | 98 | 68 | 100 | 339 | 53 | (from Reveriekit) |
| 40 | Ampchit | Spark | 63 | 43 | 70 | 30 | 206 | 185 | → Sparkcrest @L21 |
| 41 | Sparkcrest | Spark/Tide | 104 | 71 | 116 | 49 | 340 | 45 | (from Ampchit) |
| 42 | Rootwarden | Verdant | 65 | 88 | 60 | 89 | 302 | 90 | — |
| 43 | Shadearch | Umbra/Spark | 99 | 63 | 90 | 53 | 305 | 113 | — |
| 44 | Bognib | Tide | 41 | 56 | 38 | 57 | 192 | 151 | → Bogjaw @L28 |
| 45 | Bogjaw | Tide | 67 | 90 | 62 | 91 | 310 | 72 | → Reefreign @L42 |
| 46 | Reefreign | Tide | 76 | 103 | 71 | 105 | 355 | 47 | (from Bogjaw) |
| 47 | Pyrechit | Ember | 66 | 42 | 60 | 36 | 204 | 163 | → Ashfang @L23 |
| 48 | Ashfang | Ember | 100 | 63 | 91 | 54 | 308 | 80 | → Ashguard @L37 |
| 49 | Ashguard | Ember | 114 | 72 | 104 | 62 | 352 | 50 | (from Ashfang) |
| 50 | Quartzmite | Stone | 63 | 43 | 70 | 30 | 206 | 157 | → Flintcrag @L15 |
| 51 | Flintcrag | Stone | 91 | 63 | 102 | 43 | 299 | 83 | → Gravcrest @L30 |
| 52 | Gravcrest | Stone | 109 | 75 | 122 | 52 | 358 | 41 | (from Flintcrag) |
| 53 | Vanepip | Gale | 60 | 42 | 67 | 29 | 198 | 171 | → Pinionsnout @L28 |
| 54 | Pinionsnout | Gale | 91 | 63 | 102 | 43 | 299 | 77 | → Stratuscolossus @L42 |
| 55 | Stratuscolossus | Gale | 106 | 73 | 119 | 51 | 349 | 55 | (from Pinionsnout) |
| 56 | Brinib | Verdant | 45 | 70 | 40 | 68 | 223 | 178 | → Frondtitan @L28 |
| 57 | Frondtitan | Verdant | 67 | 105 | 60 | 102 | 334 | 47 | (from Brinib) |
| 58 | Marshsprout | Tide | 39 | 61 | 35 | 59 | 194 | 164 | → Ripplehusk @L26 |
| 59 | Ripplehusk | Tide | 61 | 95 | 55 | 92 | 303 | 79 | → Kelpmane @L40 |
| 60 | Kelpmane | Tide | 71 | 112 | 64 | 108 | 355 | 54 | (from Ripplehusk) |
| 61 | Shaleguard | Stone | 98 | 62 | 89 | 53 | 302 | 91 | — |
| 62 | Wistnib | Memory | 49 | 49 | 49 | 47 | 194 | 188 | → Mnemomaw @L14 |
| 63 | Mnemomaw | Memory | 78 | 78 | 76 | 73 | 305 | 90 | → Solacecolossus @L30 |
| 64 | Solacecolossus | Memory | 91 | 91 | 89 | 85 | 356 | 49 | (from Mnemomaw) |
| 65 | Blazesprout | Ember | 53 | 73 | 47 | 45 | 218 | 170 | → Ashreign @L17 |
| 66 | Ashreign | Ember | 80 | 110 | 70 | 67 | 327 | 51 | (from Blazesprout) |
| 67 | Umbrafry | Umbra | 55 | 55 | 54 | 52 | 216 | 185 | → Sableguard @L23 |
| 68 | Sableguard | Umbra/Ash | 87 | 87 | 86 | 82 | 342 | 53 | (from Umbrafry) |
| 69 | Arcling | Spark | 40 | 64 | 36 | 62 | 202 | 190 | → Fluxcrag @L24 |
| 70 | Fluxcrag | Spark | 60 | 95 | 54 | 92 | 301 | 80 | → Ampcrest @L38 |
| 71 | Ampcrest | Spark/Memory | 72 | 114 | 65 | 110 | 361 | 43 | (from Fluxcrag) |
| 72 | Loftpip | Gale | 63 | 43 | 70 | 30 | 206 | 150 | → Cirroclaw @L21 |
| 73 | Cirroclaw | Gale | 93 | 64 | 104 | 44 | 305 | 77 | → Driftmaw @L35 |
| 74 | Driftmaw | Gale/Ember | 109 | 75 | 122 | 52 | 358 | 55 | (from Cirroclaw) |
| 75 | Ashkit | Ember | 67 | 42 | 61 | 36 | 206 | 157 | → Smoulderhide @L23 |
| 76 | Smoulderhide | Ember | 98 | 61 | 89 | 53 | 301 | 86 | → Ashsovran @L37 |
| 77 | Ashsovran | Ember | 116 | 73 | 105 | 62 | 356 | 44 | (from Smoulderhide) |
| 78 | Reveriewarden | Memory | 93 | 64 | 104 | 44 | 305 | 103 | — |
| 79 | Pallpup | Umbra | 49 | 67 | 43 | 41 | 200 | 169 | → Grimclaw @L26 |
| 80 | Grimclaw | Umbra | 76 | 105 | 67 | 64 | 312 | 70 | → Duskmaw @L40 |
| 81 | Duskmaw | Umbra | 89 | 121 | 78 | 74 | 362 | 42 | (from Grimclaw) |
| 82 | Thornpup | Verdant | 50 | 68 | 44 | 42 | 204 | 187 | → Bloomsnout @L26 |
| 83 | Bloomsnout | Verdant | 76 | 104 | 67 | 64 | 311 | 74 | → Frondarch @L40 |
| 84 | Frondarch | Verdant | 87 | 119 | 77 | 73 | 356 | 47 | (from Bloomsnout) |
| 85 | Arcwisp | Spark | 44 | 70 | 40 | 68 | 222 | 163 | → Ionreign @L21 |
| 86 | Ionreign | Spark/Ash | 67 | 106 | 60 | 102 | 335 | 53 | (from Arcwisp) |
| 87 | Rubblemite | Stone | 46 | 62 | 43 | 63 | 214 | 170 | → Ferrotitan @L21 |
| 88 | Ferrotitan | Stone | 73 | 98 | 68 | 100 | 339 | 49 | (from Rubblemite) |
| 89 | Surfmane | Tide | 72 | 99 | 63 | 60 | 294 | 95 | — |
| 90 | Zephpip | Gale | 49 | 49 | 48 | 46 | 192 | 152 | → Kitejaw @L15 |
| 91 | Kitejaw | Gale | 80 | 80 | 78 | 75 | 313 | 83 | → Gustarch @L30 |
| 92 | Gustarch | Gale | 91 | 91 | 89 | 85 | 356 | 40 | (from Kitejaw) |
| 93 | Magmalet | Ember | 41 | 64 | 37 | 62 | 204 | 181 | → Kindlecrag @L23 |
| 94 | Kindlecrag | Ember | 62 | 97 | 55 | 94 | 308 | 84 | → Scaldtitan @L37 |
| 95 | Scaldtitan | Ember | 71 | 112 | 64 | 109 | 356 | 48 | (from Kindlecrag) |
| 96 | Pallreign | Umbra/Ash | 64 | 86 | 59 | 87 | 296 | 127 | — |
| 97 | Flintchit | Stone | 53 | 73 | 47 | 44 | 217 | 164 | → Screemane @L26 |
| 98 | Screemane | Stone | 83 | 113 | 73 | 69 | 338 | 42 | (from Flintchit) |
| ?? | ??? — data corrupted | Ash | 300 | 200 | 200 | 100 | 800 | 0 | — |

_Catch rate: higher = easier to bond; `0` = uncatchable._

---

## 6. Species detail & full movesets

### #00 Elari

- **Type(s):** Memory/Gale
- **Base stats:** HP 52 · ATK 55 · DEF 50 · SPD 68 (BST 225)
- **Catch rate:** 0 (uncatchable) · **XP yield:** 60
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Gale Slash (Gale, Pow 45, phys)
    - **Lv 1:** Memory Flare (Memory, Pow 62, spec)
    - **Lv 5:** Guard Up (Ash, status, status)
    - **Lv 8:** Time Skip (Memory, status, status)
    - **Lv 12:** Wind Cutter (Gale, Pow 62, spec)
- _"A moth-wisp Wyldkin bound to memory and the seams of time. It remembers roads not yet walked."_

### #01 Cindermouse

- **Type(s):** Ember
- **Base stats:** HP 39 · ATK 52 · DEF 40 · SPD 61 (BST 192)
- **Catch rate:** 190 · **XP yield:** 48
- **Evolves into:** Emberat at **Lv 16** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Ember Spit (Ember, Pow 45, spec)
    - **Lv 6:** Howl (Ash, status, status)
    - **Lv 10:** Cinder Lash (Ember, Pow 65, phys)
- _"Nests in warm ash pits. Its whiskers glow when it is afraid."_

### #02 Emberat

- **Type(s):** Ember
- **Base stats:** HP 60 · ATK 80 · DEF 58 · SPD 84 (BST 282)
- **Catch rate:** 90 · **XP yield:** 128
- **Evolves into:** Infernat at **Lv 32** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Ember Spit (Ember, Pow 45, spec)
    - **Lv 1:** Cinder Lash (Ember, Pow 65, phys)
    - **Lv 16:** Focus (Ash, status, status)
- _"The grown Cindermouse. Territorial, and hot to the touch."_

### #03 Cinderhound

- **Type(s):** Ember
- **Base stats:** HP 62 · ATK 80 · DEF 56 · SPD 78 (BST 276)
- **Catch rate:** 80 · **XP yield:** 120
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Ember Spit (Ember, Pow 45, spec)
    - **Lv 8:** Howl (Ash, status, status)
    - **Lv 12:** Cinder Lash (Ember, Pow 65, phys)
- _"Runs the burn-lines at dusk. Loyal once it decides you are pack."_

### #04 Bogbloom

- **Type(s):** Verdant
- **Base stats:** HP 46 · ATK 48 · DEF 54 · SPD 36 (BST 184)
- **Catch rate:** 190 · **XP yield:** 50
- **Evolves into:** Marshmaw at **Lv 18** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Vine Whip (Verdant, Pow 45, phys)
    - **Lv 6:** Guard Up (Ash, status, status)
    - **Lv 9:** Toxin (Verdant, status, status)
    - **Lv 12:** Thorn Burst (Verdant, Pow 60, spec)
- _"A hardy bloom that took root in poisoned soil and thrived anyway."_

### #05 Marshmaw

- **Type(s):** Verdant/Tide
- **Base stats:** HP 72 · ATK 68 · DEF 74 · SPD 44 (BST 258)
- **Catch rate:** 70 · **XP yield:** 132
- **Evolves into:** Quagmire at **Lv 34** (level-up)
- **Learnset:**
    - **Lv 1:** Vine Whip (Verdant, Pow 45, phys)
    - **Lv 1:** Water Jet (Tide, Pow 45, spec)
    - **Lv 1:** Thorn Burst (Verdant, Pow 60, spec)
    - **Lv 20:** Tidal Crash (Tide, Pow 70, spec)
- _"Filters foul water through its body. Villages downstream owe it their wells."_

### #06 Puddlepup

- **Type(s):** Tide
- **Base stats:** HP 48 · ATK 50 · DEF 46 · SPD 58 (BST 202)
- **Catch rate:** 180 · **XP yield:** 52
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Water Jet (Tide, Pow 45, spec)
    - **Lv 5:** Howl (Ash, status, status)
    - **Lv 14:** Tidal Crash (Tide, Pow 70, spec)
- _"Keeps a little clean rain cupped in its coat for thirsty travelers."_

### #07 Gravelkin

- **Type(s):** Stone
- **Base stats:** HP 58 · ATK 60 · DEF 80 · SPD 26 (BST 224)
- **Catch rate:** 150 · **XP yield:** 58
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 5:** Guard Up (Ash, status, status)
    - **Lv 16:** Boulder Slam (Stone, Pow 80, phys)
- _"Sleeps as a heap of rubble. Steps over one at your peril."_

### #08 Boltvole

- **Type(s):** Spark
- **Base stats:** HP 42 · ATK 54 · DEF 42 · SPD 74 (BST 212)
- **Catch rate:** 170 · **XP yield:** 54
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Spark Bite (Spark, Pow 45, phys)
    - **Lv 6:** Glare (Ash, status, status)
    - **Lv 13:** Volt Arc (Spark, Pow 65, spec)
- _"Gnaws on downed power lines. Somehow this charges it rather than kills it."_

### #09 Dustcrow

- **Type(s):** Ash/Gale
- **Base stats:** HP 46 · ATK 56 · DEF 44 · SPD 72 (BST 218)
- **Catch rate:** 160 · **XP yield:** 56
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Gale Slash (Gale, Pow 45, phys)
    - **Lv 4:** Ash Cloud (Ash, status, status)
    - **Lv 12:** Wind Cutter (Gale, Pow 62, spec)
- _"Circles the ash-flats reading thermals. It has never once been surprised."_

### #10 Sootmoth

- **Type(s):** Ash/Gale
- **Base stats:** HP 40 · ATK 44 · DEF 40 · SPD 64 (BST 188)
- **Catch rate:** 190 · **XP yield:** 46
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Gale Slash (Gale, Pow 45, phys)
    - **Lv 5:** Ash Cloud (Ash, status, status)
    - **Lv 11:** Wind Cutter (Gale, Pow 62, spec)
- _"Its dull wings hide a pattern that only shows in true darkness."_

### #11 Glimmermoth

- **Type(s):** Gale
- **Base stats:** HP 44 · ATK 46 · DEF 44 · SPD 68 (BST 202)
- **Catch rate:** 170 · **XP yield:** 55
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Gale Slash (Gale, Pow 45, phys)
    - **Lv 6:** Glare (Ash, status, status)
    - **Lv 12:** Wind Cutter (Gale, Pow 62, spec)
- _"Drawn to lamplight and to the hum Elari makes. Nobody knows why the latter."_

### #12 Ferrospine

- **Type(s):** Stone/Ash
- **Base stats:** HP 66 · ATK 72 · DEF 70 · SPD 40 (BST 248)
- **Catch rate:** 85 · **XP yield:** 122
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 8:** Ash Cloud (Ash, status, status)
    - **Lv 15:** Boulder Slam (Stone, Pow 80, phys)
- _"A serpent grown around scavenged rebar. It rattles a warning before it strikes."_

### #13 Monolith

- **Type(s):** Stone
- **Base stats:** HP 92 · ATK 80 · DEF 96 · SPD 30 (BST 298)
- **Catch rate:** 30 · **XP yield:** 210
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 1:** Boulder Slam (Stone, Pow 80, phys)
- _"Elder Tovak's bonded partner. It has stood at the Circle of Stone's gate for forty years."_

### #14 Verdania

- **Type(s):** Verdant/Tide
- **Base stats:** HP 90 · ATK 76 · DEF 82 · SPD 58 (BST 306)
- **Catch rate:** 30 · **XP yield:** 240
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Vine Whip (Verdant, Pow 45, phys)
    - **Lv 1:** Thorn Burst (Verdant, Pow 60, spec)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 1:** Tidal Crash (Tide, Pow 70, spec)
- _"Elder Sable's partner. Where it walks, the Weft's gardens follow."_

### #15 Infernat

- **Type(s):** Ember
- **Base stats:** HP 80 · ATK 104 · DEF 76 · SPD 104 (BST 364)
- **Catch rate:** 30 · **XP yield:** 200
- **Evolved form of:** Emberat (final stage)
- **Learnset:**
    - **Lv 1:** Cinder Lash (Ember, Pow 65, phys)
    - **Lv 1:** Ember Spit (Ember, Pow 45, spec)
    - **Lv 1:** Focus (Ash, status, status)
    - **Lv 32:** Magma Burst (Ember, Pow 82, spec)
- _"The Cindermouse line's final, furious form. It claims the whole burn-line as territory and dares the ash to argue."_

### #16 Quagmire

- **Type(s):** Verdant/Tide
- **Base stats:** HP 100 · ATK 88 · DEF 92 · SPD 52 (BST 332)
- **Catch rate:** 30 · **XP yield:** 200
- **Evolved form of:** Marshmaw (final stage)
- **Learnset:**
    - **Lv 1:** Tidal Crash (Tide, Pow 70, spec)
    - **Lv 1:** Thorn Burst (Verdant, Pow 60, spec)
    - **Lv 1:** Vine Whip (Verdant, Pow 45, phys)
    - **Lv 34:** Bramble Wrath (Verdant, Pow 80, phys)
- _"The Bogbloom line's culmination — an ambling wetland unto itself. Whole small ecosystems ride on its back."_

### #17 Brinelet

- **Type(s):** Tide
- **Base stats:** HP 44 · ATK 40 · DEF 42 · SPD 52 (BST 178)
- **Catch rate:** 180 · **XP yield:** 52
- **Evolves into:** Sculkfin at **Lv 16** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Water Jet (Tide, Pow 45, spec)
    - **Lv 6:** Howl (Ash, status, status)
    - **Lv 12:** Undertow (Tide, Pow 75, phys)
- _"A palm-sized tide-fry that skips through drowned streets, tasting the water for clean channels."_

### #18 Sculkfin

- **Type(s):** Tide
- **Base stats:** HP 60 · ATK 58 · DEF 56 · SPD 68 (BST 242)
- **Catch rate:** 80 · **XP yield:** 122
- **Evolves into:** Maelkin at **Lv 34** (level-up)
- **Learnset:**
    - **Lv 1:** Water Jet (Tide, Pow 45, spec)
    - **Lv 1:** Undertow (Tide, Pow 75, phys)
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 18:** Tidal Crash (Tide, Pow 70, spec)
- _"Grown lean in the flooded blocks. It herds smaller Wyldkin into the current and simply waits."_

### #19 Maelkin

- **Type(s):** Tide
- **Base stats:** HP 82 · ATK 82 · DEF 74 · SPD 88 (BST 326)
- **Catch rate:** 45 · **XP yield:** 184
- **Evolved form of:** Sculkfin (final stage)
- **Learnset:**
    - **Lv 1:** Undertow (Tide, Pow 75, phys)
    - **Lv 1:** Tidal Crash (Tide, Pow 70, spec)
    - **Lv 1:** Water Jet (Tide, Pow 45, spec)
    - **Lv 34:** Undertow (Tide, Pow 75, phys)
- _"The drowned coast's apex hunter. Fishers swear it remembers which streets were once its hunting ground, from before the sea."_

### #20 Fizzle

- **Type(s):** Spark
- **Base stats:** HP 40 · ATK 46 · DEF 38 · SPD 58 (BST 182)
- **Catch rate:** 180 · **XP yield:** 52
- **Evolves into:** Arclet at **Lv 15** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Spark Bite (Spark, Pow 45, phys)
    - **Lv 7:** Glare (Ash, status, status)
    - **Lv 13:** Volt Arc (Spark, Pow 65, spec)
- _"A ball of static that nests in dead junction boxes. Cup it in your hands and your hair stands up for an hour."_

### #21 Arclet

- **Type(s):** Spark
- **Base stats:** HP 54 · ATK 64 · DEF 50 · SPD 78 (BST 246)
- **Catch rate:** 80 · **XP yield:** 122
- **Evolves into:** Galvanox at **Lv 33** (level-up)
- **Learnset:**
    - **Lv 1:** Spark Bite (Spark, Pow 45, phys)
    - **Lv 1:** Volt Arc (Spark, Pow 65, spec)
    - **Lv 1:** Glare (Ash, status, status)
    - **Lv 20:** Thunderclap (Spark, Pow 82, spec)
- _"Skitters along Voltspire's live wires, feeding on current the town can barely spare."_

### #22 Galvanox

- **Type(s):** Spark
- **Base stats:** HP 74 · ATK 90 · DEF 64 · SPD 98 (BST 326)
- **Catch rate:** 45 · **XP yield:** 184
- **Evolved form of:** Arclet (final stage)
- **Learnset:**
    - **Lv 1:** Volt Arc (Spark, Pow 65, spec)
    - **Lv 1:** Thunderclap (Spark, Pow 82, spec)
    - **Lv 1:** Spark Bite (Spark, Pow 45, phys)
    - **Lv 33:** Thunderclap (Spark, Pow 82, spec)
- _"When the spire's lamps surge and gutter, it is usually Galvanox — drunk on borrowed power, running the rooftops."_

### #23 Gloamkit

- **Type(s):** Umbra
- **Base stats:** HP 46 · ATK 52 · DEF 44 · SPD 56 (BST 198)
- **Catch rate:** 150 · **XP yield:** 56
- **Evolves into:** Umbrafang at **Lv 17** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Hex (Umbra, Pow 45, spec)
    - **Lv 6:** Shadow Veil (Umbra, status, status)
    - **Lv 12:** Umbral Bite (Umbra, Pow 55, phys)
- _"A shy shadow-cub from the Hollow. It lives at the edge of your vision and never once the centre."_

### #24 Umbrafang

- **Type(s):** Umbra
- **Base stats:** HP 62 · ATK 74 · DEF 58 · SPD 72 (BST 266)
- **Catch rate:** 70 · **XP yield:** 128
- **Evolves into:** Duskwarden at **Lv 36** (level-up)
- **Learnset:**
    - **Lv 1:** Umbral Bite (Umbra, Pow 55, phys)
    - **Lv 1:** Hex (Umbra, Pow 45, spec)
    - **Lv 1:** Shadow Veil (Umbra, status, status)
    - **Lv 20:** Nightfall (Umbra, Pow 75, spec)
- _"Older gloamkits learn to swallow lamplight. Rooms go dim where they pass, and stay dim a while after."_

### #25 Duskwarden

- **Type(s):** Umbra
- **Base stats:** HP 84 · ATK 94 · DEF 78 · SPD 84 (BST 340)
- **Catch rate:** 40 · **XP yield:** 190
- **Evolved form of:** Umbrafang (final stage)
- **Learnset:**
    - **Lv 1:** Nightfall (Umbra, Pow 75, spec)
    - **Lv 1:** Umbral Bite (Umbra, Pow 55, phys)
    - **Lv 1:** Shadow Veil (Umbra, status, status)
    - **Lv 36:** Nightfall (Umbra, Pow 75, spec)
- _"The Hollow's unasked guardian. It keeps the sealed vault company in the dark and lets nothing living near."_

### #26 Thornbud

- **Type(s):** Verdant
- **Base stats:** HP 50 · ATK 48 · DEF 52 · SPD 38 (BST 188)
- **Catch rate:** 170 · **XP yield:** 54
- **Evolves into:** Bramblehorn at **Lv 16** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Vine Whip (Verdant, Pow 45, phys)
    - **Lv 6:** Guard Up (Ash, status, status)
    - **Lv 12:** Thorn Burst (Verdant, Pow 60, spec)
- _"A stubborn thorn-sprout that grips poisoned soil and flatly refuses to let the fall have it."_

### #27 Bramblehorn

- **Type(s):** Verdant
- **Base stats:** HP 68 · ATK 66 · DEF 72 · SPD 46 (BST 252)
- **Catch rate:** 75 · **XP yield:** 126
- **Evolves into:** Verdethorn at **Lv 35** (level-up)
- **Learnset:**
    - **Lv 1:** Vine Whip (Verdant, Pow 45, phys)
    - **Lv 1:** Thorn Burst (Verdant, Pow 60, spec)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 18:** Bramble Wrath (Verdant, Pow 80, phys)
- _"Its horns are living thornwood. It rams the Fenway's dead trees to clear ground for new green."_

### #28 Verdethorn

- **Type(s):** Verdant
- **Base stats:** HP 90 · ATK 88 · DEF 90 · SPD 52 (BST 320)
- **Catch rate:** 40 · **XP yield:** 188
- **Evolved form of:** Bramblehorn (final stage)
- **Learnset:**
    - **Lv 1:** Bramble Wrath (Verdant, Pow 80, phys)
    - **Lv 1:** Thorn Burst (Verdant, Pow 60, spec)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 35:** Bramble Wrath (Verdant, Pow 80, phys)
- _"A walking thicket. Where it beds down for a season, a grove grows — even here, even now."_

### #29 Driftling

- **Type(s):** Gale
- **Base stats:** HP 42 · ATK 44 · DEF 40 · SPD 60 (BST 186)
- **Catch rate:** 180 · **XP yield:** 52
- **Evolves into:** Kitehawk at **Lv 15** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Gale Slash (Gale, Pow 45, phys)
    - **Lv 5:** Glare (Ash, status, status)
    - **Lv 12:** Wind Cutter (Gale, Pow 62, spec)
- _"A tuft of down riding thermals it cannot steer, forever surprised by wherever it comes down."_

### #30 Kitehawk

- **Type(s):** Gale
- **Base stats:** HP 56 · ATK 64 · DEF 52 · SPD 80 (BST 252)
- **Catch rate:** 80 · **XP yield:** 122
- **Evolves into:** Stormcrest at **Lv 34** (level-up)
- **Learnset:**
    - **Lv 1:** Gale Slash (Gale, Pow 45, phys)
    - **Lv 1:** Wind Cutter (Gale, Pow 62, spec)
    - **Lv 1:** Glare (Ash, status, status)
    - **Lv 20:** Cyclone (Gale, Pow 80, spec)
- _"A true flyer now. It reads the ash-thermals as dustcrows do, but hunts higher, and colder."_

### #31 Stormcrest

- **Type(s):** Gale
- **Base stats:** HP 76 · ATK 86 · DEF 66 · SPD 100 (BST 328)
- **Catch rate:** 45 · **XP yield:** 184
- **Evolved form of:** Kitehawk (final stage)
- **Learnset:**
    - **Lv 1:** Wind Cutter (Gale, Pow 62, spec)
    - **Lv 1:** Cyclone (Gale, Pow 80, spec)
    - **Lv 1:** Gale Slash (Gale, Pow 45, phys)
    - **Lv 34:** Cyclone (Gale, Pow 80, spec)
- _"Rides the front of the storms that roll off the basin rim. Its cry is the first warning the towns get."_

### #32 Echoling

- **Type(s):** Memory
- **Base stats:** HP 48 · ATK 50 · DEF 46 · SPD 60 (BST 204)
- **Catch rate:** 60 · **XP yield:** 70
- **Evolves into:** Mnemoth at **Lv 30** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Mind Spike (Memory, Pow 55, spec)
    - **Lv 8:** Time Skip (Memory, status, status)
    - **Lv 11:** Lull (Memory, status, status)
    - **Lv 14:** Memory Flare (Memory, Pow 62, spec)
- _"A faint after-image of a Wyldkin that may not exist yet. It hums the exact note Elari hums."_

### #33 Mnemoth

- **Type(s):** Memory
- **Base stats:** HP 74 · ATK 76 · DEF 68 · SPD 86 (BST 304)
- **Catch rate:** 30 · **XP yield:** 200
- **Evolved form of:** Echoling (final stage)
- **Learnset:**
    - **Lv 1:** Memory Flare (Memory, Pow 62, spec)
    - **Lv 1:** Mind Spike (Memory, Pow 55, spec)
    - **Lv 1:** Time Skip (Memory, status, status)
    - **Lv 30:** Oblivion (Memory, Pow 82, spec)
- _"Kin to Elari, or an echo of it. The Hollow's archivists will not say which, and may not truly know."_

### #34 Slaglet

- **Type(s):** Stone
- **Base stats:** HP 54 · ATK 52 · DEF 64 · SPD 30 (BST 200)
- **Catch rate:** 170 · **XP yield:** 56
- **Evolves into:** Basaltus at **Lv 20** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 6:** Guard Up (Ash, status, status)
    - **Lv 14:** Boulder Slam (Stone, Pow 80, phys)
- _"A lump of cooled slag with a short temper. Quarry crews learn to step around the grumpy ones."_

### #35 Basaltus

- **Type(s):** Stone
- **Base stats:** HP 80 · ATK 82 · DEF 98 · SPD 36 (BST 296)
- **Catch rate:** 45 · **XP yield:** 172
- **Evolved form of:** Slaglet (final stage)
- **Learnset:**
    - **Lv 1:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 1:** Boulder Slam (Stone, Pow 80, phys)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 22:** Boulder Slam (Stone, Pow 80, phys)
- _"A column of fused basalt that walks. It settles across quarry roads and will not, on principle, be hurried."_

### #36 Cinderkin

- **Type(s):** Ember
- **Base stats:** HP 50 · ATK 56 · DEF 50 · SPD 44 (BST 200)
- **Catch rate:** 160 · **XP yield:** 56
- **Evolves into:** Magmalith at **Lv 22** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Ember Spit (Ember, Pow 45, spec)
    - **Lv 6:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 14:** Cinder Lash (Ember, Pow 65, phys)
- _"A knot of banked coals in a rocky hide. It burrows into ash-pits to sleep off the daylight."_

### #37 Magmalith

- **Type(s):** Ember/Stone
- **Base stats:** HP 82 · ATK 88 · DEF 84 · SPD 40 (BST 294)
- **Catch rate:** 40 · **XP yield:** 178
- **Evolved form of:** Cinderkin (final stage)
- **Learnset:**
    - **Lv 1:** Cinder Lash (Ember, Pow 65, phys)
    - **Lv 1:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 1:** Ember Spit (Ember, Pow 45, spec)
    - **Lv 24:** Magma Burst (Ember, Pow 82, spec)
- _"Its stone shell cracks to show the melt beneath. Even the Waste's native creatures give it room."_

### #38 Reveriekit

- **Type(s):** Memory
- **Base stats:** HP 46 · ATK 62 · DEF 43 · SPD 63 (BST 214)
- **Catch rate:** 150 · **XP yield:** 51
- **Evolves into:** Orasovran at **Lv 16** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Mind Spike (Memory, Pow 55, spec)
    - **Lv 7:** Howl (Ash, status, status)
    - **Lv 12:** Memory Flare (Memory, Pow 62, spec)
- _"A curious Memory-kin of the seams of memory. The archive will not say whether it remembers or is remembered."_

### #39 Orasovran

- **Type(s):** Memory
- **Base stats:** HP 73 · ATK 98 · DEF 68 · SPD 100 (BST 339)
- **Catch rate:** 53 · **XP yield:** 200
- **Evolved form of:** Reveriekit (final stage)
- **Learnset:**
    - **Lv 1:** Memory Flare (Memory, Pow 62, spec)
    - **Lv 1:** Mind Spike (Memory, Pow 55, spec)
    - **Lv 1:** Focus (Ash, status, status)
    - **Lv 19:** Memory Flare (Memory, Pow 62, spec)
- _"The crowned form of the seams of memory. It flickers a half-second ahead of the world, and lands there first."_

### #40 Ampchit

- **Type(s):** Spark
- **Base stats:** HP 63 · ATK 43 · DEF 70 · SPD 30 (BST 206)
- **Catch rate:** 185 · **XP yield:** 48
- **Evolves into:** Sparkcrest at **Lv 21** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Spark Bite (Spark, Pow 45, phys)
    - **Lv 5:** Glare (Ash, status, status)
    - **Lv 13:** Volt Arc (Spark, Pow 65, spec)
    - **Lv 9:** Water Jet (Tide, Pow 45, spec)
- _"A curious Spark-kin of the dead grid. It nests in dead junction boxes and wakes them humming."_

### #41 Sparkcrest

- **Type(s):** Spark/Tide
- **Base stats:** HP 104 · ATK 71 · DEF 116 · SPD 49 (BST 340)
- **Catch rate:** 45 · **XP yield:** 190
- **Evolved form of:** Ampchit (final stage)
- **Learnset:**
    - **Lv 1:** Thunderclap (Spark, Pow 82, spec)
    - **Lv 1:** Volt Arc (Spark, Pow 65, spec)
    - **Lv 1:** Glare (Ash, status, status)
    - **Lv 25:** Undertow (Tide, Pow 75, phys)
- _"The apex of the dead grid. When the lamps surge and gutter, it is usually the culprit."_

### #42 Rootwarden

- **Type(s):** Verdant
- **Base stats:** HP 65 · ATK 88 · DEF 60 · SPD 89 (BST 302)
- **Catch rate:** 90 · **XP yield:** 140
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Vine Whip (Verdant, Pow 45, phys)
    - **Lv 7:** Guard Up (Ash, status, status)
    - **Lv 14:** Thorn Burst (Verdant, Pow 60, spec)
    - **Lv 20:** Bramble Wrath (Verdant, Pow 80, phys)
- _"The full-grown warden of the poisoned soil. It drinks foul water and breathes something almost clean."_

### #43 Shadearch

- **Type(s):** Umbra/Spark
- **Base stats:** HP 99 · ATK 63 · DEF 90 · SPD 53 (BST 305)
- **Catch rate:** 113 · **XP yield:** 128
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Hex (Umbra, Pow 45, spec)
    - **Lv 5:** Glare (Ash, status, status)
    - **Lv 13:** Umbral Bite (Umbra, Pow 55, phys)
    - **Lv 19:** Nightfall (Umbra, Pow 75, spec)
    - **Lv 17:** Spark Bite (Spark, Pow 45, phys)
- _"The apex of the fog. It keeps the sealed places company and lets nothing living near."_

### #44 Bognib

- **Type(s):** Tide
- **Base stats:** HP 41 · ATK 56 · DEF 38 · SPD 57 (BST 192)
- **Catch rate:** 151 · **XP yield:** 55
- **Evolves into:** Bogjaw at **Lv 28** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Water Jet (Tide, Pow 45, spec)
    - **Lv 6:** Glare (Ash, status, status)
    - **Lv 12:** Tidal Crash (Tide, Pow 70, spec)
- _"A curious Tide-kin of the drowned coast. It remembers which drowned streets were shallows, and hunts them."_

### #45 Bogjaw

- **Type(s):** Tide
- **Base stats:** HP 67 · ATK 90 · DEF 62 · SPD 91 (BST 310)
- **Catch rate:** 72 · **XP yield:** 126
- **Evolves into:** Reefreign at **Lv 42** (level-up)
- **Learnset:**
    - **Lv 1:** Water Jet (Tide, Pow 45, spec)
    - **Lv 1:** Tidal Crash (Tide, Pow 70, spec)
    - **Lv 1:** Glare (Ash, status, status)
    - **Lv 32:** Undertow (Tide, Pow 75, phys)
- _"Grown bolder along the drowned coast. It remembers which drowned streets were shallows, and hunts them."_

### #46 Reefreign

- **Type(s):** Tide
- **Base stats:** HP 76 · ATK 103 · DEF 71 · SPD 105 (BST 355)
- **Catch rate:** 47 · **XP yield:** 185
- **Evolved form of:** Bogjaw (final stage)
- **Learnset:**
    - **Lv 1:** Undertow (Tide, Pow 75, phys)
    - **Lv 1:** Tidal Crash (Tide, Pow 70, spec)
    - **Lv 1:** Howl (Ash, status, status)
    - **Lv 47:** Undertow (Tide, Pow 75, phys)
- _"The elder form of the drowned coast. It tastes the current for the one channel that still runs clean."_

### #47 Pyrechit

- **Type(s):** Ember
- **Base stats:** HP 66 · ATK 42 · DEF 60 · SPD 36 (BST 204)
- **Catch rate:** 163 · **XP yield:** 57
- **Evolves into:** Ashfang at **Lv 23** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Ember Spit (Ember, Pow 45, spec)
    - **Lv 7:** Guard Up (Ash, status, status)
    - **Lv 13:** Cinder Lash (Ember, Pow 65, phys)
- _"A palm-sized Ember-kin of the burn-lines. Wardens read its glow to judge how close it will let them come."_

### #48 Ashfang

- **Type(s):** Ember
- **Base stats:** HP 100 · ATK 63 · DEF 91 · SPD 54 (BST 308)
- **Catch rate:** 80 · **XP yield:** 126
- **Evolves into:** Ashguard at **Lv 37** (level-up)
- **Learnset:**
    - **Lv 1:** Ember Spit (Ember, Pow 45, spec)
    - **Lv 1:** Cinder Lash (Ember, Pow 65, phys)
    - **Lv 1:** Glare (Ash, status, status)
    - **Lv 27:** Magma Burst (Ember, Pow 82, spec)
- _"Grown bolder along the burn-lines. Its coals bank low until it is cornered, then flare white."_

### #49 Ashguard

- **Type(s):** Ember
- **Base stats:** HP 114 · ATK 72 · DEF 104 · SPD 62 (BST 352)
- **Catch rate:** 50 · **XP yield:** 199
- **Evolved form of:** Ashfang (final stage)
- **Learnset:**
    - **Lv 1:** Magma Burst (Ember, Pow 82, spec)
    - **Lv 1:** Cinder Lash (Ember, Pow 65, phys)
    - **Lv 1:** Glare (Ash, status, status)
    - **Lv 43:** Magma Burst (Ember, Pow 82, spec)
- _"The grown terror of the burn-lines. It keeps warm patches of ash for the cold-blooded to share."_

### #50 Quartzmite

- **Type(s):** Stone
- **Base stats:** HP 63 · ATK 43 · DEF 70 · SPD 30 (BST 206)
- **Catch rate:** 157 · **XP yield:** 53
- **Evolves into:** Flintcrag at **Lv 15** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 6:** Focus (Ash, status, status)
    - **Lv 12:** Boulder Slam (Stone, Pow 80, phys)
- _"A curious Stone-kin of the quarry pans. Quarry crews learn the grumpy ones by name and give them room."_

### #51 Flintcrag

- **Type(s):** Stone
- **Base stats:** HP 91 · ATK 63 · DEF 102 · SPD 43 (BST 299)
- **Catch rate:** 83 · **XP yield:** 130
- **Evolves into:** Gravcrest at **Lv 30** (level-up)
- **Learnset:**
    - **Lv 1:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 1:** Boulder Slam (Stone, Pow 80, phys)
    - **Lv 1:** Howl (Ash, status, status)
    - **Lv 18:** Boulder Slam (Stone, Pow 80, phys)
- _"Grown bolder along the quarry pans. It settles across a road and will not, on principle, be hurried."_

### #52 Gravcrest

- **Type(s):** Stone
- **Base stats:** HP 109 · ATK 75 · DEF 122 · SPD 52 (BST 358)
- **Catch rate:** 41 · **XP yield:** 192
- **Evolved form of:** Flintcrag (final stage)
- **Learnset:**
    - **Lv 1:** Boulder Slam (Stone, Pow 80, phys)
    - **Lv 1:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 1:** Glare (Ash, status, status)
    - **Lv 33:** Boulder Slam (Stone, Pow 80, phys)
- _"The crowned form of the quarry pans. It settles across a road and will not, on principle, be hurried."_

### #53 Vanepip

- **Type(s):** Gale
- **Base stats:** HP 60 · ATK 42 · DEF 67 · SPD 29 (BST 198)
- **Catch rate:** 171 · **XP yield:** 58
- **Evolves into:** Pinionsnout at **Lv 28** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Gale Slash (Gale, Pow 45, phys)
    - **Lv 6:** Guard Up (Ash, status, status)
    - **Lv 12:** Wind Cutter (Gale, Pow 62, spec)
- _"A quick Gale-kin of the ash-thermals. It reads the ash-thermals the way old pilots read cloud."_

### #54 Pinionsnout

- **Type(s):** Gale
- **Base stats:** HP 91 · ATK 63 · DEF 102 · SPD 43 (BST 299)
- **Catch rate:** 77 · **XP yield:** 121
- **Evolves into:** Stratuscolossus at **Lv 42** (level-up)
- **Learnset:**
    - **Lv 1:** Gale Slash (Gale, Pow 45, phys)
    - **Lv 1:** Wind Cutter (Gale, Pow 62, spec)
    - **Lv 1:** Focus (Ash, status, status)
    - **Lv 32:** Cyclone (Gale, Pow 80, spec)
- _"Grown bolder along the ash-thermals. Its cry is the first warning the low towns get of a coming front."_

### #55 Stratuscolossus

- **Type(s):** Gale
- **Base stats:** HP 106 · ATK 73 · DEF 119 · SPD 51 (BST 349)
- **Catch rate:** 55 · **XP yield:** 188
- **Evolved form of:** Pinionsnout (final stage)
- **Learnset:**
    - **Lv 1:** Cyclone (Gale, Pow 80, spec)
    - **Lv 1:** Wind Cutter (Gale, Pow 62, spec)
    - **Lv 1:** Glare (Ash, status, status)
    - **Lv 45:** Cyclone (Gale, Pow 80, spec)
- _"The apex of the ash-thermals. It hunts higher and colder than anything else that still flies."_

### #56 Brinib

- **Type(s):** Verdant
- **Base stats:** HP 45 · ATK 70 · DEF 40 · SPD 68 (BST 223)
- **Catch rate:** 178 · **XP yield:** 56
- **Evolves into:** Frondtitan at **Lv 28** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Vine Whip (Verdant, Pow 45, phys)
    - **Lv 7:** Focus (Ash, status, status)
    - **Lv 10:** Thorn Burst (Verdant, Pow 60, spec)
- _"A palm-sized Verdant-kin of the poisoned soil. It drinks foul water and breathes something almost clean."_

### #57 Frondtitan

- **Type(s):** Verdant
- **Base stats:** HP 67 · ATK 105 · DEF 60 · SPD 102 (BST 334)
- **Catch rate:** 47 · **XP yield:** 196
- **Evolved form of:** Brinib (final stage)
- **Learnset:**
    - **Lv 1:** Bramble Wrath (Verdant, Pow 80, phys)
    - **Lv 1:** Thorn Burst (Verdant, Pow 60, spec)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 32:** Bramble Wrath (Verdant, Pow 80, phys)
- _"The grown terror of the poisoned soil. Where it beds down, green stubbornly returns to dead ground."_

### #58 Marshsprout

- **Type(s):** Tide
- **Base stats:** HP 39 · ATK 61 · DEF 35 · SPD 59 (BST 194)
- **Catch rate:** 164 · **XP yield:** 52
- **Evolves into:** Ripplehusk at **Lv 26** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Water Jet (Tide, Pow 45, spec)
    - **Lv 6:** Focus (Ash, status, status)
    - **Lv 10:** Tidal Crash (Tide, Pow 70, spec)
- _"A soft-bodied Tide-kin of the drowned coast. It cups a little clear water in its body for the thirsty."_

### #59 Ripplehusk

- **Type(s):** Tide
- **Base stats:** HP 61 · ATK 95 · DEF 55 · SPD 92 (BST 303)
- **Catch rate:** 79 · **XP yield:** 122
- **Evolves into:** Kelpmane at **Lv 40** (level-up)
- **Learnset:**
    - **Lv 1:** Water Jet (Tide, Pow 45, spec)
    - **Lv 1:** Tidal Crash (Tide, Pow 70, spec)
    - **Lv 1:** Howl (Ash, status, status)
    - **Lv 31:** Undertow (Tide, Pow 75, phys)
- _"Grown bolder along the drowned coast. Fishers leave it the first catch and count the tide kinder for it."_

### #60 Kelpmane

- **Type(s):** Tide
- **Base stats:** HP 71 · ATK 112 · DEF 64 · SPD 108 (BST 355)
- **Catch rate:** 54 · **XP yield:** 187
- **Evolved form of:** Ripplehusk (final stage)
- **Learnset:**
    - **Lv 1:** Undertow (Tide, Pow 75, phys)
    - **Lv 1:** Tidal Crash (Tide, Pow 70, spec)
    - **Lv 1:** Focus (Ash, status, status)
    - **Lv 46:** Undertow (Tide, Pow 75, phys)
- _"The grown terror of the drowned coast. Fishers leave it the first catch and count the tide kinder for it."_

### #61 Shaleguard

- **Type(s):** Stone
- **Base stats:** HP 98 · ATK 62 · DEF 89 · SPD 53 (BST 302)
- **Catch rate:** 91 · **XP yield:** 140
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 6:** Glare (Ash, status, status)
    - **Lv 12:** Boulder Slam (Stone, Pow 80, phys)
- _"The true shape of the quarry pans. It settles across a road and will not, on principle, be hurried."_

### #62 Wistnib

- **Type(s):** Memory
- **Base stats:** HP 49 · ATK 49 · DEF 49 · SPD 47 (BST 194)
- **Catch rate:** 188 · **XP yield:** 50
- **Evolves into:** Mnemomaw at **Lv 14** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Mind Spike (Memory, Pow 55, spec)
    - **Lv 5:** Time Skip (Memory, status, status)
    - **Lv 13:** Memory Flare (Memory, Pow 62, spec)
- _"A curious Memory-kin of the seams of memory. It is a faint after-image of a Wyldkin that may not exist yet."_

### #63 Mnemomaw

- **Type(s):** Memory
- **Base stats:** HP 78 · ATK 78 · DEF 76 · SPD 73 (BST 305)
- **Catch rate:** 90 · **XP yield:** 124
- **Evolves into:** Solacecolossus at **Lv 30** (level-up)
- **Learnset:**
    - **Lv 1:** Mind Spike (Memory, Pow 55, spec)
    - **Lv 1:** Memory Flare (Memory, Pow 62, spec)
    - **Lv 1:** Glare (Ash, status, status)
    - **Lv 18:** Memory Flare (Memory, Pow 62, spec)
- _"Grown bolder along the seams of memory. It is a faint after-image of a Wyldkin that may not exist yet."_

### #64 Solacecolossus

- **Type(s):** Memory
- **Base stats:** HP 91 · ATK 91 · DEF 89 · SPD 85 (BST 356)
- **Catch rate:** 49 · **XP yield:** 190
- **Evolved form of:** Mnemomaw (final stage)
- **Learnset:**
    - **Lv 1:** Memory Flare (Memory, Pow 62, spec)
    - **Lv 1:** Mind Spike (Memory, Pow 55, spec)
    - **Lv 1:** Glare (Ash, status, status)
    - **Lv 35:** Memory Flare (Memory, Pow 62, spec)
- _"The apex of the seams of memory. It hums a note that is almost a name you have forgotten."_

### #65 Blazesprout

- **Type(s):** Ember
- **Base stats:** HP 53 · ATK 73 · DEF 47 · SPD 45 (BST 218)
- **Catch rate:** 170 · **XP yield:** 50
- **Evolves into:** Ashreign at **Lv 17** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Ember Spit (Ember, Pow 45, spec)
    - **Lv 6:** Howl (Ash, status, status)
    - **Lv 12:** Cinder Lash (Ember, Pow 65, phys)
- _"A half-tame Ember-kin of the burn-lines. Rain hisses off its hide before it ever touches skin."_

### #66 Ashreign

- **Type(s):** Ember
- **Base stats:** HP 80 · ATK 110 · DEF 70 · SPD 67 (BST 327)
- **Catch rate:** 51 · **XP yield:** 185
- **Evolved form of:** Blazesprout (final stage)
- **Learnset:**
    - **Lv 1:** Magma Burst (Ember, Pow 82, spec)
    - **Lv 1:** Cinder Lash (Ember, Pow 65, phys)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 22:** Magma Burst (Ember, Pow 82, spec)
- _"The grown terror of the burn-lines. Rain hisses off its hide before it ever touches skin."_

### #67 Umbrafry

- **Type(s):** Umbra
- **Base stats:** HP 55 · ATK 55 · DEF 54 · SPD 52 (BST 216)
- **Catch rate:** 185 · **XP yield:** 48
- **Evolves into:** Sableguard at **Lv 23** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Hex (Umbra, Pow 45, spec)
    - **Lv 7:** Guard Up (Ash, status, status)
    - **Lv 11:** Umbral Bite (Umbra, Pow 55, phys)
    - **Lv 11:** Tackle (Ash, Pow 40, phys)
- _"A brittle Umbra-kin of the fog. It keeps the sealed places company and lets nothing living near."_

### #68 Sableguard

- **Type(s):** Umbra/Ash
- **Base stats:** HP 87 · ATK 87 · DEF 86 · SPD 82 (BST 342)
- **Catch rate:** 53 · **XP yield:** 181
- **Evolved form of:** Umbrafry (final stage)
- **Learnset:**
    - **Lv 1:** Nightfall (Umbra, Pow 75, spec)
    - **Lv 1:** Umbral Bite (Umbra, Pow 55, phys)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 29:** Scratch (Ash, Pow 40, phys)
- _"The crowned form of the fog. It lives at the edge of your vision and never once the centre."_

### #69 Arcling

- **Type(s):** Spark
- **Base stats:** HP 40 · ATK 64 · DEF 36 · SPD 62 (BST 202)
- **Catch rate:** 190 · **XP yield:** 54
- **Evolves into:** Fluxcrag at **Lv 24** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Spark Bite (Spark, Pow 45, phys)
    - **Lv 6:** Glare (Ash, status, status)
    - **Lv 10:** Volt Arc (Spark, Pow 65, spec)
    - **Lv 10:** Mind Spike (Memory, Pow 55, spec)
- _"A soft-bodied Spark-kin of the dead grid. Static lifts the hair of anyone who cups it in bare hands."_

### #70 Fluxcrag

- **Type(s):** Spark
- **Base stats:** HP 60 · ATK 95 · DEF 54 · SPD 92 (BST 301)
- **Catch rate:** 80 · **XP yield:** 120
- **Evolves into:** Ampcrest at **Lv 38** (level-up)
- **Learnset:**
    - **Lv 1:** Spark Bite (Spark, Pow 45, phys)
    - **Lv 1:** Volt Arc (Spark, Pow 65, spec)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 28:** Thunderclap (Spark, Pow 82, spec)
- _"Grown bolder along the dead grid. When the lamps surge and gutter, it is usually the culprit."_

### #71 Ampcrest

- **Type(s):** Spark/Memory
- **Base stats:** HP 72 · ATK 114 · DEF 65 · SPD 110 (BST 361)
- **Catch rate:** 43 · **XP yield:** 196
- **Evolved form of:** Fluxcrag (final stage)
- **Learnset:**
    - **Lv 1:** Thunderclap (Spark, Pow 82, spec)
    - **Lv 1:** Volt Arc (Spark, Pow 65, spec)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 43:** Memory Flare (Memory, Pow 62, spec)
- _"The elder form of the dead grid. When the lamps surge and gutter, it is usually the culprit."_

### #72 Loftpip

- **Type(s):** Gale
- **Base stats:** HP 63 · ATK 43 · DEF 70 · SPD 30 (BST 206)
- **Catch rate:** 150 · **XP yield:** 57
- **Evolves into:** Cirroclaw at **Lv 21** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Gale Slash (Gale, Pow 45, phys)
    - **Lv 5:** Guard Up (Ash, status, status)
    - **Lv 13:** Wind Cutter (Gale, Pow 62, spec)
- _"A curious Gale-kin of the ash-thermals. It reads the ash-thermals the way old pilots read cloud."_

### #73 Cirroclaw

- **Type(s):** Gale
- **Base stats:** HP 93 · ATK 64 · DEF 104 · SPD 44 (BST 305)
- **Catch rate:** 77 · **XP yield:** 124
- **Evolves into:** Driftmaw at **Lv 35** (level-up)
- **Learnset:**
    - **Lv 1:** Gale Slash (Gale, Pow 45, phys)
    - **Lv 1:** Wind Cutter (Gale, Pow 62, spec)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 27:** Cyclone (Gale, Pow 80, spec)
- _"Grown bolder along the ash-thermals. It reads the ash-thermals the way old pilots read cloud."_

### #74 Driftmaw

- **Type(s):** Gale/Ember
- **Base stats:** HP 109 · ATK 75 · DEF 122 · SPD 52 (BST 358)
- **Catch rate:** 55 · **XP yield:** 200
- **Evolved form of:** Cirroclaw (final stage)
- **Learnset:**
    - **Lv 1:** Cyclone (Gale, Pow 80, spec)
    - **Lv 1:** Wind Cutter (Gale, Pow 62, spec)
    - **Lv 1:** Glare (Ash, status, status)
    - **Lv 39:** Magma Burst (Ember, Pow 82, spec)
- _"The grown terror of the ash-thermals. It hunts higher and colder than anything else that still flies."_

### #75 Ashkit

- **Type(s):** Ember
- **Base stats:** HP 67 · ATK 42 · DEF 61 · SPD 36 (BST 206)
- **Catch rate:** 157 · **XP yield:** 57
- **Evolves into:** Smoulderhide at **Lv 23** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Ember Spit (Ember, Pow 45, spec)
    - **Lv 5:** Howl (Ash, status, status)
    - **Lv 12:** Cinder Lash (Ember, Pow 65, phys)
- _"A palm-sized Ember-kin of the burn-lines. Rain hisses off its hide before it ever touches skin."_

### #76 Smoulderhide

- **Type(s):** Ember
- **Base stats:** HP 98 · ATK 61 · DEF 89 · SPD 53 (BST 301)
- **Catch rate:** 86 · **XP yield:** 132
- **Evolves into:** Ashsovran at **Lv 37** (level-up)
- **Learnset:**
    - **Lv 1:** Ember Spit (Ember, Pow 45, spec)
    - **Lv 1:** Cinder Lash (Ember, Pow 65, phys)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 28:** Magma Burst (Ember, Pow 82, spec)
- _"Grown bolder along the burn-lines. Its coals bank low until it is cornered, then flare white."_

### #77 Ashsovran

- **Type(s):** Ember
- **Base stats:** HP 116 · ATK 73 · DEF 105 · SPD 62 (BST 356)
- **Catch rate:** 44 · **XP yield:** 190
- **Evolved form of:** Smoulderhide (final stage)
- **Learnset:**
    - **Lv 1:** Magma Burst (Ember, Pow 82, spec)
    - **Lv 1:** Cinder Lash (Ember, Pow 65, phys)
    - **Lv 1:** Focus (Ash, status, status)
    - **Lv 41:** Magma Burst (Ember, Pow 82, spec)
- _"The crowned form of the burn-lines. It keeps warm patches of ash for the cold-blooded to share."_

### #78 Reveriewarden

- **Type(s):** Memory
- **Base stats:** HP 93 · ATK 64 · DEF 104 · SPD 44 (BST 305)
- **Catch rate:** 103 · **XP yield:** 133
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Mind Spike (Memory, Pow 55, spec)
    - **Lv 6:** Focus (Ash, status, status)
    - **Lv 12:** Memory Flare (Memory, Pow 62, spec)
- _"The crowned form of the seams of memory. The archive will not say whether it remembers or is remembered."_

### #79 Pallpup

- **Type(s):** Umbra
- **Base stats:** HP 49 · ATK 67 · DEF 43 · SPD 41 (BST 200)
- **Catch rate:** 169 · **XP yield:** 51
- **Evolves into:** Grimclaw at **Lv 26** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Hex (Umbra, Pow 45, spec)
    - **Lv 5:** Focus (Ash, status, status)
    - **Lv 12:** Umbral Bite (Umbra, Pow 55, phys)
- _"A palm-sized Umbra-kin of the fog. It lives at the edge of your vision and never once the centre."_

### #80 Grimclaw

- **Type(s):** Umbra
- **Base stats:** HP 76 · ATK 105 · DEF 67 · SPD 64 (BST 312)
- **Catch rate:** 70 · **XP yield:** 122
- **Evolves into:** Duskmaw at **Lv 40** (level-up)
- **Learnset:**
    - **Lv 1:** Hex (Umbra, Pow 45, spec)
    - **Lv 1:** Umbral Bite (Umbra, Pow 55, phys)
    - **Lv 1:** Focus (Ash, status, status)
    - **Lv 29:** Nightfall (Umbra, Pow 75, spec)
- _"Grown bolder along the fog. It keeps the sealed places company and lets nothing living near."_

### #81 Duskmaw

- **Type(s):** Umbra
- **Base stats:** HP 89 · ATK 121 · DEF 78 · SPD 74 (BST 362)
- **Catch rate:** 42 · **XP yield:** 198
- **Evolved form of:** Grimclaw (final stage)
- **Learnset:**
    - **Lv 1:** Nightfall (Umbra, Pow 75, spec)
    - **Lv 1:** Umbral Bite (Umbra, Pow 55, phys)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 43:** Nightfall (Umbra, Pow 75, spec)
- _"The crowned form of the fog. It lives at the edge of your vision and never once the centre."_

### #82 Thornpup

- **Type(s):** Verdant
- **Base stats:** HP 50 · ATK 68 · DEF 44 · SPD 42 (BST 204)
- **Catch rate:** 187 · **XP yield:** 52
- **Evolves into:** Bloomsnout at **Lv 26** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Vine Whip (Verdant, Pow 45, phys)
    - **Lv 6:** Guard Up (Ash, status, status)
    - **Lv 11:** Thorn Burst (Verdant, Pow 60, spec)
- _"A brittle Verdant-kin of the poisoned soil. It refuses, on principle, to let the fall have the last word."_

### #83 Bloomsnout

- **Type(s):** Verdant
- **Base stats:** HP 76 · ATK 104 · DEF 67 · SPD 64 (BST 311)
- **Catch rate:** 74 · **XP yield:** 124
- **Evolves into:** Frondarch at **Lv 40** (level-up)
- **Learnset:**
    - **Lv 1:** Vine Whip (Verdant, Pow 45, phys)
    - **Lv 1:** Thorn Burst (Verdant, Pow 60, spec)
    - **Lv 1:** Glare (Ash, status, status)
    - **Lv 31:** Bramble Wrath (Verdant, Pow 80, phys)
- _"Grown bolder along the poisoned soil. It tests the soil with root-fine tendrils before it trusts a step."_

### #84 Frondarch

- **Type(s):** Verdant
- **Base stats:** HP 87 · ATK 119 · DEF 77 · SPD 73 (BST 356)
- **Catch rate:** 47 · **XP yield:** 194
- **Evolved form of:** Bloomsnout (final stage)
- **Learnset:**
    - **Lv 1:** Bramble Wrath (Verdant, Pow 80, phys)
    - **Lv 1:** Thorn Burst (Verdant, Pow 60, spec)
    - **Lv 1:** Howl (Ash, status, status)
    - **Lv 44:** Bramble Wrath (Verdant, Pow 80, phys)
- _"The grown terror of the poisoned soil. It tests the soil with root-fine tendrils before it trusts a step."_

### #85 Arcwisp

- **Type(s):** Spark
- **Base stats:** HP 44 · ATK 70 · DEF 40 · SPD 68 (BST 222)
- **Catch rate:** 163 · **XP yield:** 58
- **Evolves into:** Ionreign at **Lv 21** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Spark Bite (Spark, Pow 45, phys)
    - **Lv 6:** Howl (Ash, status, status)
    - **Lv 11:** Volt Arc (Spark, Pow 65, spec)
- _"A half-tame Spark-kin of the dead grid. It feeds on current the towns can barely spare, and asks for more."_

### #86 Ionreign

- **Type(s):** Spark/Ash
- **Base stats:** HP 67 · ATK 106 · DEF 60 · SPD 102 (BST 335)
- **Catch rate:** 53 · **XP yield:** 182
- **Evolved form of:** Arcwisp (final stage)
- **Learnset:**
    - **Lv 1:** Thunderclap (Spark, Pow 82, spec)
    - **Lv 1:** Volt Arc (Spark, Pow 65, spec)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 25:** Scratch (Ash, Pow 40, phys)
- _"The apex of the dead grid. It nests in dead junction boxes and wakes them humming."_

### #87 Rubblemite

- **Type(s):** Stone
- **Base stats:** HP 46 · ATK 62 · DEF 43 · SPD 63 (BST 214)
- **Catch rate:** 170 · **XP yield:** 57
- **Evolves into:** Ferrotitan at **Lv 21** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 5:** Howl (Ash, status, status)
    - **Lv 12:** Boulder Slam (Stone, Pow 80, phys)
- _"A wary Stone-kin of the quarry pans. It sleeps as a heap of rubble; step over one at your peril."_

### #88 Ferrotitan

- **Type(s):** Stone
- **Base stats:** HP 73 · ATK 98 · DEF 68 · SPD 100 (BST 339)
- **Catch rate:** 49 · **XP yield:** 193
- **Evolved form of:** Rubblemite (final stage)
- **Learnset:**
    - **Lv 1:** Boulder Slam (Stone, Pow 80, phys)
    - **Lv 1:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 1:** Focus (Ash, status, status)
    - **Lv 23:** Boulder Slam (Stone, Pow 80, phys)
- _"The apex of the quarry pans. Its hide is scavenged rebar and set stone, and it rattles a warning."_

### #89 Surfmane

- **Type(s):** Tide
- **Base stats:** HP 72 · ATK 99 · DEF 63 · SPD 60 (BST 294)
- **Catch rate:** 95 · **XP yield:** 113
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Water Jet (Tide, Pow 45, spec)
    - **Lv 7:** Glare (Ash, status, status)
    - **Lv 13:** Tidal Crash (Tide, Pow 70, spec)
    - **Lv 20:** Undertow (Tide, Pow 75, phys)
- _"The full-grown warden of the drowned coast. It cups a little clear water in its body for the thirsty."_

### #90 Zephpip

- **Type(s):** Gale
- **Base stats:** HP 49 · ATK 49 · DEF 48 · SPD 46 (BST 192)
- **Catch rate:** 152 · **XP yield:** 54
- **Evolves into:** Kitejaw at **Lv 15** (level-up)
- **Learnset:**
    - **Lv 1:** Tackle (Ash, Pow 40, phys)
    - **Lv 1:** Gale Slash (Gale, Pow 45, phys)
    - **Lv 7:** Howl (Ash, status, status)
    - **Lv 12:** Wind Cutter (Gale, Pow 62, spec)
- _"A soft-bodied Gale-kin of the ash-thermals. It reads the ash-thermals the way old pilots read cloud."_

### #91 Kitejaw

- **Type(s):** Gale
- **Base stats:** HP 80 · ATK 80 · DEF 78 · SPD 75 (BST 313)
- **Catch rate:** 83 · **XP yield:** 125
- **Evolves into:** Gustarch at **Lv 30** (level-up)
- **Learnset:**
    - **Lv 1:** Gale Slash (Gale, Pow 45, phys)
    - **Lv 1:** Wind Cutter (Gale, Pow 62, spec)
    - **Lv 1:** Focus (Ash, status, status)
    - **Lv 20:** Cyclone (Gale, Pow 80, spec)
- _"Grown bolder along the ash-thermals. Its cry is the first warning the low towns get of a coming front."_

### #92 Gustarch

- **Type(s):** Gale
- **Base stats:** HP 91 · ATK 91 · DEF 89 · SPD 85 (BST 356)
- **Catch rate:** 40 · **XP yield:** 181
- **Evolved form of:** Kitejaw (final stage)
- **Learnset:**
    - **Lv 1:** Cyclone (Gale, Pow 80, spec)
    - **Lv 1:** Wind Cutter (Gale, Pow 62, spec)
    - **Lv 1:** Glare (Ash, status, status)
    - **Lv 33:** Cyclone (Gale, Pow 80, spec)
- _"The elder form of the ash-thermals. It rides winds it cannot steer and seems forever surprised by them."_

### #93 Magmalet

- **Type(s):** Ember
- **Base stats:** HP 41 · ATK 64 · DEF 37 · SPD 62 (BST 204)
- **Catch rate:** 181 · **XP yield:** 55
- **Evolves into:** Kindlecrag at **Lv 23** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Ember Spit (Ember, Pow 45, spec)
    - **Lv 6:** Guard Up (Ash, status, status)
    - **Lv 11:** Cinder Lash (Ember, Pow 65, phys)
- _"A quick Ember-kin of the burn-lines. Wardens read its glow to judge how close it will let them come."_

### #94 Kindlecrag

- **Type(s):** Ember
- **Base stats:** HP 62 · ATK 97 · DEF 55 · SPD 94 (BST 308)
- **Catch rate:** 84 · **XP yield:** 127
- **Evolves into:** Scaldtitan at **Lv 37** (level-up)
- **Learnset:**
    - **Lv 1:** Ember Spit (Ember, Pow 45, spec)
    - **Lv 1:** Cinder Lash (Ember, Pow 65, phys)
    - **Lv 1:** Howl (Ash, status, status)
    - **Lv 26:** Magma Burst (Ember, Pow 82, spec)
- _"Grown bolder along the burn-lines. Its coals bank low until it is cornered, then flare white."_

### #95 Scaldtitan

- **Type(s):** Ember
- **Base stats:** HP 71 · ATK 112 · DEF 64 · SPD 109 (BST 356)
- **Catch rate:** 48 · **XP yield:** 196
- **Evolved form of:** Kindlecrag (final stage)
- **Learnset:**
    - **Lv 1:** Magma Burst (Ember, Pow 82, spec)
    - **Lv 1:** Cinder Lash (Ember, Pow 65, phys)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 39:** Magma Burst (Ember, Pow 82, spec)
- _"The full-grown warden of the burn-lines. Rain hisses off its hide before it ever touches skin."_

### #96 Pallreign

- **Type(s):** Umbra/Ash
- **Base stats:** HP 64 · ATK 86 · DEF 59 · SPD 87 (BST 296)
- **Catch rate:** 127 · **XP yield:** 122
- **Evolution:** does not evolve
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Hex (Umbra, Pow 45, spec)
    - **Lv 5:** Shadow Veil (Umbra, status, status)
    - **Lv 12:** Umbral Bite (Umbra, Pow 55, phys)
    - **Lv 20:** Nightfall (Umbra, Pow 75, spec)
    - **Lv 16:** Tackle (Ash, Pow 40, phys)
- _"The full-grown warden of the fog. It keeps the sealed places company and lets nothing living near."_

### #97 Flintchit

- **Type(s):** Stone
- **Base stats:** HP 53 · ATK 73 · DEF 47 · SPD 44 (BST 217)
- **Catch rate:** 164 · **XP yield:** 57
- **Evolves into:** Screemane at **Lv 26** (level-up)
- **Learnset:**
    - **Lv 1:** Scratch (Ash, Pow 40, phys)
    - **Lv 1:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 7:** Glare (Ash, status, status)
    - **Lv 13:** Boulder Slam (Stone, Pow 80, phys)
- _"A half-tame Stone-kin of the quarry pans. It sleeps as a heap of rubble; step over one at your peril."_

### #98 Screemane

- **Type(s):** Stone
- **Base stats:** HP 83 · ATK 113 · DEF 73 · SPD 69 (BST 338)
- **Catch rate:** 42 · **XP yield:** 180
- **Evolved form of:** Flintchit (final stage)
- **Learnset:**
    - **Lv 1:** Boulder Slam (Stone, Pow 80, phys)
    - **Lv 1:** Rock Toss (Stone, Pow 50, phys)
    - **Lv 1:** Guard Up (Ash, status, status)
    - **Lv 30:** Boulder Slam (Stone, Pow 80, phys)
- _"The elder form of the quarry pans. It sleeps as a heap of rubble; step over one at your peril."_

### #?? ??? — data corrupted

- **Type(s):** Ash
- **Base stats:** HP 300 · ATK 200 · DEF 200 · SPD 100 (BST 800)
- **Catch rate:** 0 (uncatchable) · **XP yield:** 0
- **Evolution:** does not evolve
- **Learnset:** — (no battle moveset; story glimpse only)
- _"KINLOG ERROR // biometric read exceeds scale // controlled fission signature // [REST OF ENTRY CORRUPTED]"_

---

## 7. Move appendix

| Move | Type | Cat | Power | Acc | PP | Effect |
|------|------|-----|------:|----:|---:|--------|
| Tackle | Ash | phys | 40 | 100 | 30 | — |
| Scratch | Ash | phys | 40 | 100 | 30 | — |
| Ash Cloud | Ash | status | — | 100 | 15 | accDown |
| Howl | Ash | status | — | 100 | 20 | atkUp |
| Glare | Ash | status | — | 100 | 20 | accDown |
| Guard Up | Ash | status | — | 100 | 20 | defUp |
| Focus | Ash | status | — | 100 | 20 | atkUp |
| Ember Spit | Ember | spec | 45 | 100 | 25 | — |
| Cinder Lash | Ember | phys | 65 | 95 | 15 | — |
| Vine Whip | Verdant | phys | 45 | 100 | 25 | — |
| Thorn Burst | Verdant | spec | 60 | 100 | 15 | — |
| Water Jet | Tide | spec | 45 | 100 | 25 | — |
| Tidal Crash | Tide | spec | 70 | 90 | 10 | — |
| Spark Bite | Spark | phys | 45 | 100 | 25 | — |
| Volt Arc | Spark | spec | 65 | 95 | 15 | — |
| Rock Toss | Stone | phys | 50 | 95 | 20 | — |
| Boulder Slam | Stone | phys | 80 | 80 | 10 | — |
| Gale Slash | Gale | phys | 45 | 100 | 25 | — |
| Wind Cutter | Gale | spec | 62 | 95 | 15 | — |
| Umbral Bite | Umbra | phys | 55 | 100 | 15 | — |
| Memory Flare | Memory | spec | 62 | 100 | 15 | — |
| Time Skip | Memory | status | — | 100 | 15 | spdUp |
| Mind Spike | Memory | spec | 55 | 100 | 15 | — |
| Oblivion | Memory | spec | 82 | 90 | 10 | — |
| Magma Burst | Ember | spec | 82 | 90 | 10 | — |
| Undertow | Tide | phys | 75 | 95 | 10 | — |
| Bramble Wrath | Verdant | phys | 80 | 90 | 10 | — |
| Thunderclap | Spark | spec | 82 | 90 | 10 | — |
| Cyclone | Gale | spec | 80 | 90 | 10 | — |
| Hex | Umbra | spec | 45 | 100 | 20 | — |
| Nightfall | Umbra | spec | 75 | 100 | 10 | — |
| Shadow Veil | Umbra | status | — | 100 | 15 | accDown |
| Lull | Memory | status | — | 75 | 15 | — |
| Toxin | Verdant | status | — | 90 | 15 | — |

