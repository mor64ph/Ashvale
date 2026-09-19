# Ashvale

A 2D top-down creature-collector RPG set in a basin after an industrial
catastrophe. Currently mid-rewrite from the original vanilla-JS prototype to
**Godot 4 / C#**, with a full creature and graphics overhaul.

```
ashvale/
├── design/        art direction + all 100 creature redesigns
├── game/          the Godot 4 / C# build (in progress)
├── legacy-web/    the original vanilla-JS Act 1 — complete and playable
└── tools/         data porter, launcher
```

**Picking this up after a break?** Read [HANDOFF.md](HANDOFF.md) — how to play
it, where every thread stands, and the traps that fail silently.

---

## Status

| Area | State |
|---|---|
| Legacy web build (Act 1, playable end to end) | **complete** — see [legacy-web/README.md](legacy-web/README.md) |
| Creature design direction, all 100 species | **complete** — [design/](design/) |
| Data port to JSON | **complete** — all 11 legacy tables, coverage-guarded |
| Godot project + C# data layer | **complete** — boots, loads, validates |
| Battle formulas in C# | **complete** — pinned to legacy by a 100-case fixture, ailments included |
| Physical/special split | **complete** — SpAtk/SpDef derived in the porter, separately cross-checked |
| Overworld: movement, collision, warps, encounters | **complete** — playable |
| Trainer line-of-sight, fishing, surfing | **complete** — data in `game/data/overworld.json` |
| Mobile on-screen controls | **complete** — d-pad + buttons, auto-hiding |
| Sprite pipeline + rule validators | **complete** — [design/04](design/04-ART-PIPELINE.md) |
| Creature art | **all 100** authored and validated; see the honesty note in design/04 |
| Battle scene + turn resolution | **complete** — playable, 1,960-battle sim in CI |
| Double battles | **complete** — `BattleSetup.IsDouble`; no content uses it yet |
| Battle presentation | **complete** — slides, lunges, effectiveness-scaled recoil, draining meters |
| World to battle and back | **complete** — the core loop closes |
| Saves, dialogue, story beats, title screen | **complete** — atomic 3-slot + autosave |
| Menus: party, summary, bag, Kinlog, reserve, map, quests, shops | **complete** — 9 screens |
| World map + fast travel | **complete** — basin chart, travel to any settlement entered |
| NPC interaction: 29 talk actions, TMs, healers, quest turn-ins | **complete** |
| Audio | **complete** — 23 procedurally synthesized WAVs, no recorded assets |
| Battle + victory music | **complete** — wild / trainer themes, fanfare on a win |
| World tile + character art | **complete** — 28 animated tile kinds, 8 props, per-NPC character art |
| Lighting and post-processing | **complete** — per-map ambient wash, day/night cycle, weather, vignette, additive light sources |
| Emissive masks on sprites | not started — needs a per-species emissive map, an art job |
| Lighting and post-processing | **complete** — per-map ambient wash, vignette, drifting ash, additive light sources |
| Emissive masks on sprites | **complete** — 43 of 100 species glow, generated from type + material, drawn in battle and the overworld |
| Settings: volume, text speed, difficulty, key rebinds | **complete** |
| Packaged builds | **Windows + Linux + Android**; Web is impossible, see [Packaging](#packaging) |
| APK on real hardware | **not tested** — it builds, nobody has played it |
| iOS export | not attempted; needs a Mac |

---

## Why the rewrite

The legacy build works, but three things capped it:

1. **Canvas 2D** — no shaders, so no lighting, emissive masks or post-processing.
   Redeemed: post-processing, additive light sources and per-sprite emissive
   masks all exist now — see [Lighting](#lighting).
2. **Mobile controls were tap-a-quadrant** — there was no on-screen d-pad at all.
3. **The art pipeline forced templated creatures.** Authoring a sprite meant
   hand-typing a 16×16 character array in a JS file. That was slow enough that
   **61 of 100 sprites ended up procedurally stamped** from ~15 shape templates,
   and **26 of 31 evolution lines never changed silhouette** — evolution was a
   recolour and a size bump.

Point 3 is the important one: it is an art-pipeline problem, not a language
problem. See [design/00-ART-DIRECTION.md](design/00-ART-DIRECTION.md) for the
measurements and the fix.

---

## Running the new build

Requires **Godot 4.7 Mono** and the **.NET 9 SDK**. (Not .NET 8: Godot 4.7's
Android export template carries only a .NET 9 runtime and refuses an older
target, so the project targets `net9.0`.)

```bash
winget install GodotEngine.GodotEngine.Mono
# .NET 9 must land in ~/.dotnet, which is where tools/godot.sh looks for it:
powershell -File dotnet-install.ps1 -Channel 9.0 -NoPath -InstallDir "$HOME/.dotnet"
```

Then:

```bash
tools/godot.sh                     # play the game (Game.tscn)
tools/godot.sh --headless          # smoke test: loads, validates, cross-checks, exits
tools/godot.sh --headless -- --audit=8   # deep battle audit, ~3 min, see below
tools/godot.sh --editor            # open the Godot editor
tools/godot.sh --preview-touch     # render the touch-control layout to a PNG

# Render any screen to a PNG for review, without a device or a human:
#   menu | party | summary | bag | kinlog | reserve | map | quests | shop | options | battle
tools/godot.sh --shot-menu battle
tools/godot.sh --shot-menu battle --time=21 --weather=rain
#   menu | party | summary | bag | kinlog | reserve | quests | shop | options
#   battle | battle2   (battle2 is a 2-vs-2; --press=N steps its menus)
tools/godot.sh --shot-menu battle
tools/godot.sh --shot-menu battle2 --press=3

node tools/port_data.js            # re-port legacy data into game/data/*.json
                                   # (rewrites every file in game/data EXCEPT
                                   #  overworld.json — see below)
node tools/crossvalidate.js        # regenerate the battle-formula fixture
python -m tools.sprite.build       # render creature sprites + enforce art rules
python -m tools.audio.build        # render all 17 effects + 6 music tracks
```

### What the smoke test actually checks

It is not just "does it start". In ~7s it verifies:

- all 11 data tables load and cross-reference (unknown types, unknown learnset
  moves, dangling evolution links, bad sprite resolutions, unresolvable quests)
- every map's tile characters exist, spawns are not inside walls, and warps land
  on walkable tiles
- **flood-fill reachability** — that warps, NPCs and encounter tiles can
  actually be walked to from the spawn
- the battle formulas still match the legacy JS exactly, over 100 cases —
  including ailments, which for a long time no case set
- the physical/special split leaves the physical half byte-identical to legacy
  while actually re-pricing special moves, and the derived SpAtk/SpDef spread
  is sane
- every ailment string in the data maps to a condition that changes something
  observable — speed, a lost turn, chip damage or a weakened physical hit
- **1,960 battles** play to completion headlessly, asserting that turns
  terminate and state stays sane (no negative HP, no orphaned sleep counters,
  no stalls). Split into even-level and mismatched cohorts, because mixing them
  makes the turn average meaningless
- **120 more battles through `BattleScene` itself**, half of them 2-vs-2, which
  is the only thing that exercises command collection, targeting, replacement
  and XP splitting rather than a second copy of the rules — plus an in-battle
  revive, which is the one item path that can leave a Wyldkin awake with a live
  sleep counter and which the 120-battle sweep never opens the bag to reach
- all 8 input actions are registered, and all 23 audio files and the ambience
  shader are loadable
- the day/night cycle changes observable output, leaves roofed maps alone, and
  never takes the night below a playable exposure; both weathers are reachable
  and only on the half of the basin they belong to
- the creature emissive maps import **and are drawn** — a real battle and a
  real map are instantiated and their glow draws counted, because every mask
  loaded perfectly for as long as nothing rendered them
- the battle animations setting changes observable output in **both**
  directions, because it once shipped changing nothing at all

- **progression gates** — that every flag a warp waits on can actually be set
  by something. Per-map reachability cannot see this: each map is walkable on
  its own while the game as a whole is unfinishable
- **world-map nodes** — that every settlement on the basin chart can be reached
  by walking the warp graph, so `entered_<map>` can be set and fast travel to
  it is live rather than a marker that never lights up
- every NPC talk action resolves to a beat, quest or shop that exists

### The deep battle audit

The smoke test has to stay cheap, so its 1,960 battles can prove that turns
terminate and very little else. `BattleAudit` is the other end of that trade:

```bash
tools/godot.sh --headless -- --audit=8      # ~3 min, ~600k battles
```

It is **opt-in and not part of CI**. It measures rather than asserts: outcome
and turn-length distributions including the tail, ailment incidence per move
against what the data implies, what the physical/special split did to each
species' output, level-parity win rates by species and by type, the pre-Tovak
difficulty wall, which moves the AI never chooses, and every double-battle
shape including the 1-against-2 degrade. It writes
`user://battle_audit.txt` as well as printing.

Two things about how it is built are load-bearing. `BattleSim` exposes only an
outcome, so measuring what happens *inside* a battle means mirroring its turn
loop — and `VerifyMirror` then replays thousands of matched seeds through both
and requires identical outcome and turn count, so the mirror cannot quietly
drift into being a different game. Doubles are driven through the real
`BattleScene`, as `DoubleBattleCheck` does, for the same reason. No rule is
reimplemented anywhere: every number still comes out of `Combat`.

Three real bugs these found:

**Maren's Forge was unenterable** in the shipped legacy build. Its only
entrance warp sat on a solid wall tile one square left of the actual door.
Corrected in `tools/port_data.js`.

**The game could not be finished.** `npc.talk` was a live function on 29 NPCs
— Maren, all ten quest givers, all four shops, all four healers — and
`JSON.stringify` drops functions, so they ported with an id and a name and did
nothing when spoken to. Emberreach's exits need `leaveEmberreach`, the Circle
of Stone's need `sigil1`, the Corium ridge needs `sigil2`, and all three are
granted only by those closures. `portNpcTalk` now extracts them into
declarative actions and fails loudly on any shape it does not recognise.

**Evolution never happened.** The battle printed "is changing..." and left the
species alone, so none of the 31 lines could trigger and every third-form
sprite was unreachable in play.

### The failure mode this project actually has

Not broken code — **working code nobody calls, and authored work nobody
ported.** Every check here proves a thing *can* load; none of them proved
anything loads it. Six instances so far, none of which failed a single test:
anything loads it. Nine instances so far, none of which failed a single test:

| Thing | State when found |
|---|---|
| `npc.talk` on 29 NPCs | dropped silently by `JSON.stringify`; **the game could not be finished** |
| `worldmap.json` | ported, committed, never loaded — the string "worldmap" appeared nowhere in `game/src/`. A whole menu tab and **all fast travel** were missing across 32 maps and 94 warps |
| Creature emissive masks | 43 generated, committed, imported and asserted loadable — and `grep -rn emissive game/src/` matched nothing, so no creature ever glowed |
| `Move.Cat` | "phys"/"spec"/"status" on every move, and `CalcDamage` read none of it — there was only one Atk |
| `Move.Ailment` = `"paralyze"` | both battle loops matched `"paralysis"`, so no Spark move ever paralysed anything, and the 25% skip and the speed halving were unreachable |
| `Lull` and `Toxin` | status moves whose whole effect is the ailment; `ApplyStatusEffect` only read `effect`, so both spent PP and did nothing |
| `status.wav` | generated, committed, asserted loadable — and `Play("status")` appeared nowhere |
| `MapData.Ambient` | 31 of 32 maps carry a distinct authored colour, ported and never read — every map lit identically |
| `battle.wav` | generated, committed, asserted loadable on boot; `PlayMusic("battle")` appeared nowhere, so fights used the field theme |
| The whole tileset | 28 animated tile kinds, 8 prop sprites and a character renderer sat in `legacy-web/` while the Godot build drew one flat rectangle per tile, looking worse than the build it replaced |
| "Battle animations" setting | saved, displayed and toggled itself while nothing read it |
| Half the tile palette | `TileArt.Hash` clears its own top bit, so it never returns above 0.5 and every `rnd > 0.5f` variant — dirt, wall, lush grass, sand, cobble, marsh, scorch — has never been drawn. Same in the legacy build |

So: when adding an asset or a data field, grep for a **reader**, not just a
definition. When adding a setting, assert that flipping it changes observable
output — `Boot.VerifyBattleFx` is the pattern. For an asset, the stronger
pattern is `Boot.VerifyCreatureGlow`: it runs the scenes that are supposed to
draw the thing and counts what they actually drew. Deleting either call site
fails the smoke test, which is the only kind of proof this failure mode
respects.

### The one hand-authored data file

`tools/port_data.js` regenerates every file listed in its `PORT_MANIFEST` from
`legacy-web/js/data/`, so anything typed into `maps.json`, `items.json` or
`encounters.json` is gone at the next port. Content the legacy build never had
goes in **`game/data/overworld.json`**, which the porter does not know about:
trainer sight ranges, the rods and the drift harness, the map objects that hand
them over, and the per-map water encounter tables. `GameData.Load()` folds its
`tools` into the item table and its `placements` into the maps, so from there on
they are ordinary items and ordinary map objects.

### Special attack and special defence

The legacy build had one Atk and one Def, so `move.cat` — "phys", "spec" or
"status", present on every move — decided nothing. Reviving it needs two more
stats across 100 species, and 200 hand-typed numbers would be neither
reviewable nor reproducible. So both are **derived** in `tools/port_data.js`
(`deriveSpecialStats`), from data the game already carries:

| Term | From |
|---|---|
| `typeLean(T)` | the spec/phys mix of that type's damaging moves in `moves.js`. Ash and Stone come out −1, Memory +1, the other six ±0.33 |
| `typeLean(S)` | mean over the species' own types |
| `learnLean(S)` | the same measure over its learnset — a creature that learns mostly special moves should have the stat to use them |
| `offenceLean` | `clamp(0.6·learnLean + 0.4·typeLean, −1, 1)` |
| `defenceLean` | `typeLean` alone; a learnset says how a creature attacks, not how it takes a hit |
| `spread(stage)` | `0.22 + 0.06·(stage−1)` — a line specialises as it evolves |

```
spAtk = round(atk · (1 + spread · offenceLean))
spDef = round(def · (1 + spread · defenceLean))
```

`atk` and `def` are deliberately untouched: the formula fixture pins both.
Every species lands within 0.66–1.34× its physical anchor, and the roster means
barely move (atk 74.5 → spAtk 75.1, def 68.1 → spDef 69.2), so the split
redistributes damage rather than inflating it. The porter fails the port if
that stops being true.

`Combat.CalcDamage` is still legacy exactly and is still what `FormulaCheck`
pins. `Combat.CalcDamageSplit` is what a battle calls, and for anything that is
not a `spec` move it hands straight back to `CalcDamage`.

### Lighting

`game/assets/shaders/ambience.gdshader` grades the world, vignettes it, and
drifts whatever is falling through it. The wash colour is each map's own
authored `ambient` value, so the lake is cold blue, the smelter rust, the
ridge violet.

**Time of day.** `GameState.ClockSeconds` runs at 60× real time — one in-game
day per 24 real minutes — and persists in the save. `World/Sky.cs` turns it
into a phase (dawn / day / dusk / night), a colour laid *over* the map's own
wash, and an exposure multiplier. The two are separate passes on purpose: the
authored ambient is a hue the map keeps at every hour, while night is a hue
*and* a loss of light, and tinting alone cannot darken.

**Weather.** Clear, rain and ashfall, on a hash of the clock and a per-save
`WeatherSeed`, changing every five in-game hours and ramping in and out at the
edges of a spell. Rain and ash are the same mote field at different shapes,
speeds and densities — a streak instead of a speck. Which one a map can get is
read off the hue of its own authored ambient: warm maps are the smelter half
of the basin and get ash, cold ones are the lake and the coast and get rain.
Every open-air map keeps a light ash drift even when clear; the basin is an
ash basin.

**Which maps have a sky** is derived in `MapData.OpenSky`: a map is roofed when
every walkable tile on it is indoor ground (`tiledefs.json` carries an `indoor`
flag, set by the porter). 18 of 32 maps are outdoors. Note this is *not* the
encounter table, which the music still uses — by that signal Emberreach,
Cinderhearth, Voltspire and Tidereach are interiors, which is right for "can
you meet a wild Wyldkin here" and wrong for "is there a sky". A map that
authors its own `dark` tint opts out entirely: the prologue's night forest is
art direction, not an hour.

On top of that is an additive light pass: lamps, embers, machinery and
milestone markers cast a pool of light that pulses on the same phase as the
bright pixel drawing them, so a flame and its glow flicker together. Light
sits above the actors, so a lamp spills across whoever is standing under it.
Every light is scaled together by `SkyState.LightBoost`, which reaches ~1.8×
at midnight, rather than night getting its own set of values to keep in step.

Tune additive light for the **dense** case, not the lone one. Lamps are never
placed alone — the prologue lays 22 in a path, the Lake-Forest glade 24 and
Cinderhearth 270 ember tiles — and a glow strong enough to look right on a
single tile turns a row of them into white paste. All three were re-checked at
midnight with the boost applied.

Reviewing any of it needs no device and no waiting:

```bash
tools/godot.sh --shot-menu battle --time=21 --weather=rain
"$GODOT" --path game --resolution 1152x648 res://scenes/Shot.tscn -- \
  --scene=res://scenes/World.tscn --map=lakeforest --time=23 --at=9,4 --out=x.png
```

`--at` exists because a map's spawn is rarely where its lamps are, and the
lamp cluster is the case every additive value has to be judged against. The
weather is reached by searching for a seed that produces it rather than
through an override, so the image is proof of something the game can reach.

Creatures carry their own light. `tools/sprite/build.py` writes an
`<id>_emissive.png` beside each sprite: the same lit forms the artist marked,
graded into a glow whose **colour** is the species' palette accent and whose
**strength** comes from its material and type — slag and banked coal show
light from within, quarry shale and bone do not; Ember and Spark produce it,
Verdant and Stone are merely lit by it. 43 of 100 species glow, peaking from
15% (Verdant) to 100% (Ember finals on slag). The map carries its own bloom,
so drawing it is one additive blit over the sprite and the engine needs no
per-species table. Same dense-case rule: strength is budgeted against how much
of the body is lit, or a creature that is half light clips to white.

One trap worth knowing: under `canvas_items` stretch the viewport's visible
rect is the **window**, not the 384×216 design resolution. A screen-space
effect quantised to the visible rect is not quantised at all, and comes out
finer than any sprite in the game — a video filter laid over pixel art rather
than part of it. Quantise to the `display/window/size/viewport_*` settings.

### Environment traps

`tools/godot.sh` exists because three things here fail *silently*:

1. **Godot Mono needs `dotnet` on PATH.** It shells out to `dotnet --list-sdks`
   during startup; if that fails it aborts **before running any scene** and the
   only symptom is no output. A `-NoPath` .NET install triggers this, so the
   script sets `DOTNET_ROOT` and prepends `~/.dotnet`.
2. **`godot.exe` from WinGet is the GUI binary** — it detaches from the console
   and prints nothing, which hides trap 1 completely. Use `*_console.exe` for
   any scripted run.
3. **Godot cannot parse Git Bash paths.** Passing `--path /c/Users/...` produces
   no output and no error; it must be a Windows path. The script runs everything
   through `cygpath -w`.

A fourth, in our own code: `OS.HasFeature("headless")` is not a Godot 4 feature
tag, and `OS.GetCmdlineArgs()` holds only user args (those after `--`), so both
are false under `--headless`. Probe `DisplayServer.GetName()` instead — testing
the other two leaves a headless run going forever, which looks like a hang.

---

## Packaging

Export templates for Godot 4.7.2 **Mono** must be installed (they are a separate
~1.2 GB download from the editor, and the non-Mono templates will not work).

```bash
tools/godot.sh --export            # Windows + Linux into dist/
tools/godot.sh --export Linux      # one target
tools/godot.sh --export Android    # arm64-v8a APK into dist/android/
```

Godot 4.7 Mono often does not return after an export finishes — the pack is
written, `[ DONE ] savepack` is printed, and the process then sits there. The
script bounds each export and judges it by whether the artifact appeared, so a
hung exit cannot be mistaken for a failed build (or the reverse).

The two desktop targets pack byte-identical data — the two `Ashvale.pck` files hash the
same — so validating one validates the other's content.

### Verifying a shipped build

The packaged binary can run the entire check suite against its own packed data:

```bash
dist/windows/Ashvale.exe --headless -- --self-check
```

This exists because release export templates **refuse a scene-path override**
(`disable_path_overrides`), so the `Boot.tscn` harness cannot be pointed at from
outside a shipped build. Without the flag there is no way to verify the artifact
that actually ships, only the project it was built from. Note the `--` : Godot
eats everything before it, and `OS.GetCmdlineUserArgs()` only sees what follows.

### Android

The APK builds, at 98 MB arm64-v8a. Getting there needed a `net9.0` retarget,
ETC2/ASTC texture compression enabled, JDK 17, the Android SDK and a debug
keystore — all of it recorded in [HANDOFF.md](HANDOFF.md#4-android--done-building-never-run-on-a-device).

Two things mislead here. The export prints `ERROR: Project export for preset
"Android" failed.` **and writes a good APK anyway**, and it warns that C#/.NET
on Android is experimental, which reads like a blocker and is not. Judge it by
the artifact. And a clean build is not a working game: **nobody has run this on
a device yet.**

### Web is not possible with this project

Godot 4 **cannot export C#/.NET projects to Web** — the engine rejects it
outright rather than producing a broken build:

> Exporting to Web is currently not supported in Godot 4 when using C#/.NET.

This is the one real cost of choosing C#, and it is not worked around by build
settings. Browser play is served by [legacy-web/](legacy-web/) instead, at the
old art and feature level. The preset was removed rather than left in place to
fail, since a preset that can never succeed is a trap.

---

## Running the legacy build

No install, no build step — open [legacy-web/index.html](legacy-web/index.html)
in any browser. It still plays Act 1 end to end and remains the reference for
game feel and content.

---

## Design docs

| Doc | Contents |
|---|---|
| [00-ART-DIRECTION.md](design/00-ART-DIRECTION.md) | The thesis, the Silhouette Law, eye taxonomy, material palettes, resolution spec |
| [01-THREE-STAGE-LINES.md](design/01-THREE-STAGE-LINES.md) | 20 lines / 60 creatures, incl. all 20 final forms at 64×64 |
| [02-TWO-STAGE-LINES.md](design/02-TWO-STAGE-LINES.md) | 11 lines / 22 creatures |
| [03-STANDALONES.md](design/03-STANDALONES.md) | 18 creatures, incl. Elari, the two Elder aces, and Corium at 128×128 |
| [05-STORY-BIBLE.md](design/05-STORY-BIBLE.md) | World, factions, cast, Act 1 as implemented, the rival, the Act 2 nouns the PRD never defines, and the open questions |

The governing idea: creature design moves from `animal + element` — the genre's
default formula, and the reason rosters read as knockoffs — to
**`organism + wreckage + adaptation`**.

---

## Licence

MIT — see [LICENSE](LICENSE).
