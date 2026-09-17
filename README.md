# Ashvale — Act 1: "Roots in Ash"

A playable, self-contained 2D top-down creature-collector RPG built from the
`Ashvale_Act1_PRD.md` hand-off. Zero dependencies, zero build step — pure
HTML5 Canvas + vanilla JavaScript.

---

## ▶ How to play

**Option A — just open it:**
Double-click **`index.html`**. It runs directly from `file://` in any modern
browser (Chrome, Edge, Firefox). No install, no server.

**Option B — local server** (nicer for save reliability in some browsers):
```
cd ashvale
python -m http.server 8000
```
then open <http://localhost:8000> in your browser.

### Controls
| Action | Keys |
|---|---|
| Move | Arrow keys / WASD |
| Confirm / Talk / Advance text | **Z**, Space, or Enter |
| Cancel / Back | **X** or Esc |
| Menu (Party / Kinlog / Bag / Map / Quests / System) | **C** or Tab |
| Run (hold) | **Shift** |
| Mute sound | **M** |

Confirm / Cancel / Menu / Run can be **rebound** in **Settings** (title screen or the
menu's **System** tab), alongside text speed, volume, and a battle-animation toggle.

Your progress uses **three save slots plus an autosave** (menu → **System**, or the
title screen). The game autosaves after every battle and when you reach a settlement;
pick **Continue** (most recent) or **Load Game** on the title screen to resume.

---

## What this is

A **complete, condensed Act 1** — all nine story beats from the PRD, played
end-to-end in roughly 25–45 minutes, with the full gameplay loop:

- Tile-based overworld with grid movement + collision
- Branch-light dialogue system with a typewriter effect
- Turn-based battles: 9 elemental types, STAB, criticals, accuracy, stat stages, and
  **status conditions** (poison, burn, paralysis, sleep) with hit/faint animation
- **Bonding (capture)** mechanic with Bond Orbs
- Party management, switching, items, and a **Kinlog** (seen/bonded tracker)
- Wild encounters (tall grass) + visible field spawns
- A shop / **Cinders** economy
- Save / load
- 16×16 pixel-art creature sprites — hand-authored for the core cast, **procedurally
  generated** for the expanded 100-creature roster — plus procedural tiles/characters
  (no external asset files needed)

### The nine beats (PRD §2.1)
1. **Cold open** — the lake-forest at night; walk toward the light.
2. **Emberreach** — wake as ostracized Kael; meet **Maren**, feel the village's cold.
3. **Lake-Forest** — follow the pull, meet **Elari**, learn to bond in a tutorial battle.
4. **The choice to leave** — a false accusation on your return; Maren gives supplies + the first breadcrumb about your father **Alder Voss**; the south gate opens.
5. **Circle of Stone** — rival **Doran**, a vendor, wild training grounds, **Elder Tovak** → **Sigil of Stone**.
6. **Road / first contact** — the Ashborn Legion scout **Ceris** (sympathetic, no battle).
7. **Circle of the Weft** — a community that copes *well*; Doran rematch; **Elder Sable** → **Sigil of the Weft**.
8. **The Corium sighting** — a scripted, wordless-awe overlook; logs `??? — data corrupted`.
9. **Act 1 close** — a research fragment (`CINDER-0` / the Deepvault) sets up Act 2; Kael chooses the road over home.

---

## Decisions made during the hand-off (PRD §0 / §6)

The PRD left several items open "before this goes to Claude Code." Since the
ask was to build it end-to-end, these were locked as follows:

| Open item | Decision |
|---|---|
| Engine | **Web / Canvas + vanilla JS** (PRD's offered web-build path; discards only §5's Godot scaffolding — world/story/data are engine-agnostic as the PRD notes) |
| Kael's voice | **Light-dialogue** protagonist (a few lines for warmth) |
| Art style | **Procedural pixel-art**, 16px tiles rendered from code (no asset sourcing) |
| Caretaker | **Maren**, the village smith who took Kael in |
| Rival Warden | **Doran** — cocky, decent, recurring (kept separate from the Legion, per the PRD) |
| Elder #1 (Stone) | **Tovak** — stoic, "endure"; ace **Monolith** (Stone) |
| Elder #2 (Weft) | **Sable** — nurturing, community-minded; ace **Verdania** (Verdant/Tide) |
| Legion Scout | **Ceris** — a grieving survivor, written sympathetically |

Out of scope per PRD §2.3 (Fusion Evolution, the Still Three / Chronarch /
time travel, the mother reveal, the Cinder Court) is **not** included — Elari's
memory/time nature is only *foreshadowed*.

---

## Project layout

```
ashvale/
  index.html            # loads everything in dependency order
  css/style.css
  js/
    engine/  core, input, gfx, state, save, audio
    data/    types, moves, wyldkin (+ wyldkin_gen), sprites (+ sprites_gen),
             items, maps, quests                                      <- data-driven content
    game/    wyldkin (instances/leveling/evolution), battle (turn logic + scene)
    scenes/  dialogue, world, menu, shop, story, title
    main.js
```

### Extending it (PRD §5 data-driven recommendation)
Content lives in `js/data/*`. To add a species, drop an entry in
`data/wyldkin.js` (stats, types, `learnset`, optional `evo`); add moves in
`data/moves.js`; wire maps, NPCs, warps, and encounter tables in `data/maps.js`.
The engine reads these at runtime, so new content rarely touches engine code.

### Procedural roster (Stage B — 100 creatures)
The roster was grown from a hand-authored core to **100 Wyldkin** entirely by code:

- **Species data** — `data/wyldkin_gen.js` is a *generated* file (dex 38–98): 61 new
  Wyldkin in randomized **3 / 2 / 1-stage** evolution chains, produced by a seeded
  generator (`scratchpad/gen-roster.js`) so the output is deterministic and reviewable.
  It picks type-balanced chains, stat archetypes (bruiser / tank / sweeper / …), learnsets
  drawn from each type's movepool, hue-anchored colours, evocative names (with collision
  avoidance), and dex flavour — then weaves each chain's base form into the region
  encounter tables so it's actually catchable (`A.data._genEncounters`, merged in `maps.js`).
- **Sprites** — `data/sprites_gen.js` is a *runtime* procedural pixel-art generator. For
  every species with no hand-drawn `px`, it derives a palette from the species' colour +
  type accent and draws a 16×16 sprite from one of nine shape archetypes (blob, beast,
  bird, serpent, bug, golem, mound, bloom, wisp, fish) with automatic outlining, shading,
  eyes, type flair, and stage-based scaling. It never overwrites a hand-drawn sprite, and
  because it's pure JS it renders identically in the browser and the headless preview.

To reshuffle the generated roster, bump `SEED` in `gen-roster.js` and re-run it; the
sprites regenerate automatically at load. Regenerate the compendium after any change.

### Design docs
- [`docs/CREATURE_COMPENDIUM.md`](docs/CREATURE_COMPENDIUM.md) — auto-generated reference: species counts, evolution lines (forms, levels, criteria), full per-species movesets, roster stat table, and a move appendix.

### Content included
- **100 Wyldkin** species across **31 evolution lines** (20 three-stage, 11 two-stage)
  and 17 single-stage species, plus Elari (starter), 2 Elder aces, and the `???` Corium
  glimpse. **98 are catchable.** The core cast is hand-authored; the roster was expanded
  to 100 by a **procedural generator** (randomized 3/2/1-stage chains — see *Procedural
  roster* below). Each region has its own native creatures.
  See [`docs/CREATURE_COMPENDIUM.md`](docs/CREATURE_COMPENDIUM.md).
- **34 moves** across 9 types with a full effectiveness chart, including status-ailment
  moves (Lull → sleep, Toxin → poison) and secondary ailment chances on many attacks.
- **9 TMs** (consumable move-teachers) sold at the salvage/market shops and given as rewards.
- **32 maps** — the 9-beat story spine plus an expanded, freely-explorable world.
- **10 fellow trainers** on the connective routes — talk to them for a battle
  (they scale to your party so late detours still matter, and won't re-fight once beaten).
- **Quest journal** (menu → **Quests** tab), segmented into **Main** and **Side**:
  - **3 main quests** auto-track the Act 1 story spine (they progress as you play — no busywork).
  - **10 side quests** — spread across every major location, accepted and turned in with
    a local NPC. Objectives use real gameplay: bond a certain type/species, beat specific route
    trainers, or cover the basin's diversity. Givers: Reed-Trader, Old Angler, Salvage-Tinker,
    Harbourmaster, Chief Archivist, Legion Commander, Forge-Hand (Emberreach, unlocks after
    leaving), Wandering Naturalist (Crossreed), Supply Clerk (Cinderhearth), Trial-Master.
  - The selected quest expands to show its objectives (✓ / ○), giver, and reward;
    a `!` marks a quest that's ready to hand in.
- **Shops** in four settlements (Circle of Stone, Crossreed, Voltspire, Tidereach) —
  buy healing/revive/bond items and sell surplus at half price. Gives the Cinders
  economy something to feed.
- **Fast-travel** — from the **Map** tab, press ↑/↓ to pick any settlement you've
  already visited and **Z** to travel there instantly.
- **Reserve (box) management** — in the **Party** tab, *To Reserve* / *View Reserve*
  move Wyldkin between your party and storage, so bonds past six aren't stranded.
- **Kinlog milestones** — bonding 5 / 10 / 20 / 30 / 45 / 60 / 80 / 95 distinct species
  grants escalating item + Cinders rewards, all the way up to *Warden of Ashvale*;
  progress shows on the Kinlog tab.
- **25+ interactable props** (signs, memorials, dosimeters, notice boards, crates) — several hide one-time supplies you find by pressing Z while facing them.

### Game feel (Phase 1)
The "does it feel like a game" polish pass:
- **Status conditions** — **poison** and **burn** chip HP at the end of each turn (burn also
  halves physical damage); **paralysis** slows a Wyldkin and can cost it a turn; **sleep**
  skips turns until it wakes. A colored badge (PSN/BRN/PAR/SLP) shows on the battle HUD.
  Many attacks carry a secondary chance to inflict them, and **Lull**/**Toxin** apply them
  directly. Status is battle-only (cleared when the battle ends or the bearer faints).
- **Battle animations** — hit flinch + shake, and a faint slide/fade. Toggleable in Settings.
- **Settings** (title screen or menu → **System**) — text speed (Slow/Normal/Fast/Instant),
  volume (Mute…Max, wired into the SFX), battle-animation toggle, and **key rebinding** for
  Confirm/Cancel/Menu/Run. Persisted to the browser.
- **Save slots + autosave** — three manual slots plus a dedicated autosave that fires after
  every battle and on reaching a settlement; the title screen offers Continue (most recent)
  and a Load-Game slot picker. Legacy single-slot saves migrate into slot 1 automatically.
- **Screen transitions** — a quick fade-to-black wipe covers map warps, fast-travel, and the
  cut into a battle.
- **Onboarding** — a one-time controls card on a new game.

### Depth & endgame (Phase 2)
- **Move management** — in the menu **Party → Moves**, forget a move or **relearn** any move
  from a Wyldkin's learnset it's high enough level for (a free "move reminder"). A Wyldkin
  always keeps at least one move.
- **TMs** — consumable move-teachers (Bag → use → pick a compatible party member). A move
  can be taught if its type matches the target (Ash-type TMs are universal); if the moveset
  is full you choose which move to replace. Nine TMs cover the top-tier moves of each type
  (Magma Burst, Tidal Crash, Thunderclap, Cyclone, Bramble Wrath, Boulder Slam, Nightfall,
  Oblivion, and the universal Guard Up) — sold at the Voltspire/Tidereach shops.
- **The Warden's Trial** — a **post-game gauntlet** at the Weft (unlocks after Act 1's close):
  three challengers back-to-back and **Champion Aurelia**, with no healing between stages
  (your party is healed once, at the start). Clearing it logs the *Warden's Trial* side quest
  and pays out; the Trial-Master offers rematches after.
- **Difficulty** — Settings (title screen or menu → **System**) includes an **Easy / Normal /
  Hard** toggle. Easy shifts trainer and wild encounter levels down by 2; Hard shifts them up
  by 2. Change it any time without penalty.

_A headless **balance probe** (`scratchpad/balance-probe.js`) reports raw-power distribution,
a finals round-robin, and starter viability to surface outliers ahead of a human playtest._

### The expanded world (Phase 1)
The Act 1 spine (Emberreach → Circle of Stone → Circle of the Weft → Corium) is
now the critical path through a wider **Ashvale Basin** you can branch off and
explore. The nearer the dead centre (the Corium), the stranger and more
irradiated the land — Kael's road spirals inward.

- **6 major cities:** Circle of Stone (Stone), Circle of the Weft (Verdant),
  **Cinderhearth** (Ashborn Legion fortress; Ember/Ash), **Voltspire** (salvaged
  Spark grid-city), **Tidereach** (drowned-coast harbour; Tide), and
  **Cael Hollow** (Umbra/Memory vault-town over the Deepvault — tied to Elari).
- **3 towns:** Emberreach (origin), **Crossreed** (a crossroads trade town), and
  **Reedhollow** (a marsh stilt-hamlet).
- **Connective routes** with distinct terrain — ash waste, quarry pass, fog
  hollow, marsh fenway, and a drowned salt road — hung off the spine's hubs
  (Stone → Voltspire, Long Verge → Crossreed, the Weft → Reedhollow/Tidereach).
- **Enterable buildings:** doors warp into interiors — Legion command post &
  barracks, the Voltspire workshop & reactor core, the Hollow Archive & sealed
  Deepvault annexe, a fish market & wharf-house, an inn, an angler's hut, and
  Maren's forge back home. **Inns and the forge cot rest your party to full.**
- **World map:** open the menu and select the **Map** tab to see the Ashvale
  Basin as a route graph with a pulsing "you are here" marker (cities ■, towns ◆,
  wild sites ●) that tracks you across routes and interiors.
- New terrain tiles (sand, cobblestone, boardwalk/bridge, marsh, scorched
  ground, salvaged metal decking) give each region its own look.

---

## Notes & known scope

- Playtime is a **condensed vertical slice** (~30 min), not the PRD's aspirational
  8–12h — maps and grind are scaled down while every system and beat is present.
- Difficulty is tuned so type advantages + a little grass grinding carry you;
  lose a battle and you're healed and returned to the map's safe entrance.
- All logic is covered by headless test harnesses (map integrity, leveling/
  evolution, damage/capture, the battle state machine, and the full 9-beat
  story flow). Rendering/input were verified by design; open it in a browser to play.
