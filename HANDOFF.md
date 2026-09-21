# Ashvale — status and handoff

Last updated: 2026-09-19. Read this first when picking the project back up.

---

## 1. How to play it right now

The Windows build is already packaged. Nothing to install.

```
dist/windows/Ashvale.exe
```

Double-click it, or from Git Bash:

```bash
cd "C:/Users/hrisit.biswas/personal projects/ashvale"
dist/windows/Ashvale.exe
```

`dist/` is gitignored, so on a fresh clone you must build it first — see §2.

### Controls

| Action | Keys |
|---|---|
| Move | Arrow keys or **WASD** |
| Confirm / talk / advance text | **Z**, Space, Enter |
| Cancel / back | **X**, Escape |
| Open menu | **C**, Tab |
| Run (hold) | **Shift** |

On a touch device an on-screen d-pad and buttons appear automatically and hide
again when a key is pressed.

### What to do in the first five minutes

1. Title screen → **New Game**.
2. Walk through the prologue, then into **Emberreach** (the starting town).
3. Talk to **Maren** at the forge — she grants the `leaveEmberreach` flag.
   **Until you do this the town exits stay locked.** This is intentional, not a
   bug, and it is the single most common "the game seems stuck" cause.
4. Press **C** to open the menu: party, summary, bag, Kinlog, reserve, map,
   quests, options. Options has volume, text speed, battle animations,
   difficulty and full key rebinding. Map is the basin chart, and fast travel
   back to any settlement already entered — from a road or a settlement, not
   from indoors.
5. Walk into tall grass outside town to trigger a wild encounter.

### Verifying a build without playing it

```bash
dist/windows/Ashvale.exe --headless -- --self-check
```

Runs the entire check suite against the packed data and exits non-zero on any
problem. The `--` matters: Godot consumes everything before it.

---

## 2. Building from source

Requires **Godot 4.7.2 Mono** and the **.NET 9 SDK** (see the retarget note in
§4 — net8.0 will no longer work for Android).

```bash
winget install GodotEngine.GodotEngine.Mono
# .NET 9 must live at ~/.dotnet, which is where tools/godot.sh looks:
powershell -File dotnet-install.ps1 -Channel 9.0 -NoPath -InstallDir "$HOME/.dotnet"
```

Everything goes through one script. Do not call `godot` directly — see §5.

```bash
tools/godot.sh                  # play
tools/godot.sh --headless       # full check suite, ~7s, exits non-zero on failure
tools/godot.sh --headless -- --audit=8  # opt-in deep battle audit, ~3 min, measures
                                #   rather than asserts; writes user://battle_audit.txt
tools/godot.sh --editor         # open the Godot editor
tools/godot.sh --import         # reimport assets (needed after adding any asset)
tools/godot.sh --export         # Windows + Linux into dist/
tools/godot.sh --export Android # Android APK (see §4)
tools/godot.sh --shot-menu battle # render any screen to a PNG for review
tools/godot.sh --shot-menu battle --time=21 --weather=rain   # at a given hour
tools/godot.sh --preview-touch    # render the touch layout to a PNG

node tools/port_data.js         # re-port legacy JS data into game/data/*.json
node tools/crossvalidate.js     # regenerate the battle-formula fixture
python -m tools.sprite.build    # render creature sprites + enforce art rules
python -m tools.audio.build     # regenerate all procedural audio
```

---

## 3. Where things stand

### Done

| Area | Notes |
|---|---|
| Data port | all 11 legacy tables → JSON, coverage-guarded |
| Battle formulas | pinned to legacy JS by a 100-case fixture, ailments included |
| Physical/special split | SpAtk/SpDef derived in `tools/port_data.js`; `SplitCheck` pins the new path, `FormulaCheck` still pins the old one |
| Battle scene | 1,960-battle headless sim runs in CI, plus 120 real battles driven through the scene |
| Double battles | 2-vs-2 via `BattleSetup.IsDouble` — turn order, targeting, replacement, split XP. **No content sets the flag yet** |
| Overworld | movement, collision, warps, encounters, 32 maps |
| Water and sight | trainer line-of-sight with an alert and an approach walk; two rod tiers, a drift harness, and per-map water encounter tables — all in the hand-authored `game/data/overworld.json` |
| Saves | atomic 3-slot + autosave |
| Menus | 9 screens: party, summary, bag, Kinlog, reserve, map, quests, shops, options |
| World map | basin chart with roads and discovery state, plus fast travel to any settlement entered |
| NPCs | 29 talk actions, TMs, healers, quest turn-ins |
| Evolution | actually mutates the creature in place, mid-battle safe |
| Audio | 23 procedurally synthesized WAVs (17 SFX + 6 music tracks), no recorded assets |
| Battle presentation | entry slides, attack lunges, hit recoil scaled by effectiveness, faint fades, draining HP meters, framed panels |
| Battle music | wild / trainer themes, victory fanfare that hands the field theme back |
| World art | 28 animated tile kinds, 8 prop sprites, per-NPC character art, Y-sorted actors, walk cycle — all ported from legacy-web |
| Lighting | `ambience.gdshader` post-process (per-map ambient wash, day/night cycle, weather, vignette) plus an additive light pass for lamps, embers and machinery |
| Day/night + weather | 24 real minutes per in-game day, saved in `GameState.ClockSeconds`; clear/rain/ashfall on a seeded schedule. See the README's Lighting section |
| Lighting | `ambience.gdshader` post-process (per-map ambient wash, vignette, ash) plus an additive light pass for lamps, embers and machinery |
| Creature emissive | 43 of 100 species carry a generated glow map, drawn additively in battle and over overworld set-pieces |
| Settings | volume, text speed, battle anims, difficulty, key rebinds → `user://settings.json` |
| Creature art | all 100 species authored and validated |
| Review tooling | `--shot-menu <screen\|battle>` renders any screen; the shot harness takes `--map`, `--at=x,y`, `--time` and `--weather` |
| Review tooling | `--shot-menu <screen|battle>` and `--map=<id>` render any screen or map to a PNG; `--at=x,y` walks the player onto a cell first, which is the only way to photograph anything that happens on arrival |
| Packaging | Windows + Linux + **Android APK**, self-verifying via `--self-check` |
| Playthrough harness | `--play` drives the real `GameRoot` from a new save to the credits: walks, talks, shops, equips, fights with a policy, grinds after a loss. `--from=sigil1\|sigil2` starts at a checkpoint; `--budget=N` sets the action cap. **Act 1 completes.** See §7 |

### Not done

| Area | State |
|---|---|
| Web export | **impossible**, not a todo. Godot 4 refuses C#/.NET → Web. Browser play is served by `legacy-web/` at the old art level |
| iOS export | not attempted; needs a Mac |
| APK on real hardware | **the APK builds but has never been installed or run on a device** — see §4 |
| Act 2+ content | not written. The game is Act 1 only |
| Act 1 **writing** | structurally complete, narratively thin: **6,721 words measured** against a PRD target of 8–12 hours. Half the walkable map has almost no script. See [design/05-STORY-BIBLE.md](design/05-STORY-BIBLE.md) §9 |

---

## 4. Android — done building, never run on a device

`tools/godot.sh --export Android` now produces a **98 MB arm64-v8a APK** at
`dist/android/Ashvale.apk`, verified to contain `AndroidManifest.xml`,
`classes.dex`, `libgodot_android.so` and the Mono runtime libraries.

Getting there needed all of the following, all now committed:

- OpenJDK 17 installed, `java_sdk_path` set in Godot's editor settings
- Android SDK: `build-tools;34.0.0`, `platforms;android-34`, `platform-tools`
- Debug keystore at `~/.android/debug.keystore` (alias `androiddebugkey`, password `android`)
- Android preset in `game/export_presets.cfg` (arm64-v8a, `com.ashvale.act1`)
- `Android` case added to the preset table in `tools/godot.sh`
- **Retargeted `net8.0` → `net9.0`** in `game/Ashvale.csproj`. Godot 4.7's Android
  export template carries only a .NET 9 runtime and refuses an older target.
  .NET 9 must be installed to `~/.dotnet`, the root `tools/godot.sh` uses.
- **`rendering/textures/vram_compression/import_etc2_astc=true`** in
  `project.godot`. Android export requires ETC2/ASTC. Changing this forces a
  full `tools/godot.sh --import`, which recompresses every texture and takes
  minutes.

### The misleading part

The export prints `ERROR: Project export for preset "Android" failed.` **and
writes a perfectly good APK anyway.** It also prints `Exporting to Android when
using C#/.NET is experimental.`, which reads like a blocker and is not. This is
the same Godot 4.7 behaviour that `tools/godot.sh` already guards against for
desktop: **judge an export by whether the artifact appeared, never by the exit
code or the error text.**

### Next action

Install it and see whether it actually runs:

```bash
adb install -r dist/android/Ashvale.apk
```

C# on Android is genuinely experimental in Godot 4.7, so a clean build is not
evidence of a working game. Expect to test touch controls, the on-screen d-pad,
audio, and save/load to `user://` before trusting it. If it misbehaves, the
next lever is the Gradle build (`gradle_build/use_gradle_build=true` in the
preset, which needs the Android build template installed from the editor).

---

## 5. Traps worth remembering

These all fail **silently**, which is why `tools/godot.sh` exists:

1. **Godot Mono needs `dotnet` on PATH.** It shells out to `dotnet --list-sdks`
   at startup; if that fails it aborts *before running any scene*, with no
   output at all. A `-NoPath` .NET install triggers this.
2. **`godot.exe` from WinGet is the GUI binary** — it detaches from the console
   and prints nothing, hiding trap 1 completely. Always use `*_console.exe`.
3. **Godot cannot parse Git Bash paths.** `--path /c/Users/...` produces no
   output and no error. Must go through `cygpath -w`.
4. **Godot does not rebuild C# for you.** Running a scene uses the existing
   assembly, so a source change is silently tested against the *previous* build.
   `tools/godot.sh --headless` now builds first for exactly this reason.
5. **Generated assets are invisible until imported.** A `.wav` can exist on disk
   and in git while `ResourceLoader.Exists()` returns false, so the game runs in
   silence with nothing failing. `Boot.VerifyAudio()` now catches this. Commit
   the `.import` sidecars.
6. **`OS.HasFeature("headless")` is not a Godot 4 tag**, and `OS.GetCmdlineArgs()`
   holds only user args. Probe `DisplayServer.GetName()` instead — testing the
   other two leaves a headless run going forever, which looks like a hang.
7. **Release export templates refuse scene-path overrides.** That is why
   `--self-check` exists as a flag instead of pointing at `Boot.tscn`.
8. **Godot 4.7 Mono often does not return after an export finishes.** The pack is
   written, `[ DONE ] savepack` prints, then it sits. Judge exports by whether
   the artifact appeared, never by the exit code.
9. **Under `canvas_items` stretch, the visible rect is the window, not the
   design resolution.** A screen-space shader quantised to
   `GetVisibleRect().Size` is not quantised at all, and the effect comes out
   finer than any sprite. Quantise to the `display/window/size/viewport_*`
   project settings instead. (For a Camera2D the same call *is* in world
   units, which is why camera limits work — the two are not interchangeable.)
10. **`Camera2D.Position` is the unclamped target, not where the camera is.**
   Cull with `GetScreenCenterPosition()`, which accounts for the limits and
   for smoothing. Culling from `Position` silently drops whole rows of the
   map wherever the camera is held back by a map edge.
11. **`game/data/*.json` is generated.** `tools/port_data.js` rewrites every
   file in its `PORT_MANIFEST` from `legacy-web/`, so a hand edit survives
   exactly until the next port and then vanishes with no error. New content
   goes in `game/data/overworld.json`, the one file the porter never touches.
12. **Tune additive light for the dense case.** Lights are rarely placed
   alone — the prologue lays 22 lamps in a path — and additive blending
   compounds, so a glow that looks right on one tile becomes white paste in
   a row. Every light value in `TileArt.Emissive` is set for the cluster,
   and night multiplies all of them by `SkyState.LightBoost`, so the dense
   case has to be re-checked at midnight rather than only at noon.
12. **A CanvasLayer is not a CanvasItem, so hiding its parent does not hide
   it.** `GameRoot` hides the world for a battle with `_world.Visible =
   false`; the HUD and the ambience pass are `CanvasLayer`s under it and both
   went on drawing, so every fight had the overworld's map name and party bar
   across the top and was graded by the wash of the map it started on.
   `WorldScene` now mirrors its own visibility onto them.
13. **`TileArt.Hash` never returns above 0.5.** It is a faithful port of the
   legacy `_rand`, including `n ^ (n >> 16)` with an *arithmetic* shift, which
   clears the sign bit whenever the intermediate is negative. Harmless where
   it is used to jitter a sprite, but it means every `rnd > 0.5f` branch in
   `TileArt.Draw` is dead — the second colour variant of dirt, wall, lush
   grass, sand, cobble, marsh and scorch has never once been drawn, in this
   build or in the legacy one. Left alone here because fixing it changes every
   tile in the game and breaks the parity the port claims; `Sky.Roll` uses its
   own unsigned version rather than inheriting the bug.
   a row. Every light value in `TileArt.Emissive` is set for the cluster, and
   the creature glow budgets its strength against how much of the body is lit
   for the same reason.
12. **Blend mode is per CanvasItem, not per draw call.** Anything additive has
   to go on its own node — `Ui.GlowLayer` — and cannot simply be drawn into
   the layer that drew the sprite. That is why `BattleScene` records where it
   put each combatant instead of drawing their glow in place.
   a row. Every light value in `TileArt.Emissive` is set for the cluster.
12. **The formula fixture only pins what its cases exercise.** It ran 100
   damage calculations for months with no ailment set on either combatant,
   and two ported formulas were wrong the whole time (poison chipped at
   burn's rate; a burned attacker's physical hits were never halved). When a
   rule turns out to be missing, extend `tools/crossvalidate.js` and
   regenerate *before* touching the C# — the pre-existing expectations must
   come back byte-identical, or the guard was replaced rather than widened.
13. **`user://` is shared across git worktrees.** Every `--shot-menu` writes
   to the same `%APPDATA%/Godot/app_userdata/Ashvale/`, so two sessions
   rendering at once silently overwrite each other's PNGs. Pass `--out=` with
   a unique name when it matters.

### Assets and data that exist and are never used

The recurring defect in this project is not broken code — it is **working code
nobody calls, and authored data nobody reads.** Every check so far proves a
thing *can* load, never that anything loads it. Six instances so far:

- **The creature emissive masks.** 43 `<id>_emissive.png` files were
  generated, committed with their `.import` sidecars and perfectly loadable
  for as long as `grep -rn emissive game/src/` matched nothing at all. The
  status table in this file called them "not started", because from inside the
  game they were indistinguishable from absent. Now read by
  `Ui.DrawCreatureGlow`, and `Boot.VerifyCreatureGlow` counts real draws from
  a real battle and a real map rather than asserting the textures load.

- `npc.talk` on 29 NPCs, dropped by `JSON.stringify` (below) — the worst one.
- **`worldmap.json`**: ported with the first data pass and never loaded, so the
  Map tab and *all* fast travel were simply absent from the rewrite. Now read
  by `GameData.WorldMap`, drawn by `MapScreen`, and guarded by a check that
  every node on the chart can actually be walked to.
  **`encounters.json` and `questorder.json` are still in this state** — the
  porter writes them, nothing in `game/src/` opens them.
- **`MapData.Ambient`**: 31 of 32 maps carry a distinct authored ambient
  colour that was ported and never read, so every map was lit identically.
  `MapData.Tint` is still only read on the one dark map that sets it.
- **`battle.wav`**: generated, committed, and asserted loadable on boot since
  audio landed, while `PlayMusic("battle")` appeared nowhere — every fight ran
  under the field theme.
- **The entire tileset.** 28 animated tile kinds, 8 prop sprites and a
  character renderer existed in `legacy-web/js/scenes/world.js` and
  `engine/gfx.js`. The port brought the *data* that drives them — tile
  characters, per-NPC hair/body/skin, prop `sprite` names — and left the
  drawing behind, so the rewrite looked worse than the build it replaced.
  **This is the one a user noticed before I did.**
- **The "Battle animations" setting**: saved, displayed and toggled itself
  while nothing in the game read it.
- **`Move.Cat`**: every move declared "phys", "spec" or "status" and the damage
  formula read none of it, because there was only ever one Atk stat. SpAtk and
  SpDef are now derived in `tools/port_data.js` from types, stage and learnset
  (see `deriveSpecialStats`), and `Combat.CalcDamageSplit` is what a battle
  calls. `Combat.CalcDamage` stays legacy-exact so the fixture still pins it.
- **`Move.Ailment` spelling**: the data says `"paralyze"`, both battle loops
  matched `"paralysis"`, so every Spark move inflicted nothing — taking the
  25% skip chance, the turn-order speed halving and the log line with it.
  There is one mapper now, `Move.Inflicts`, and `Boot.VerifyAilments` pushes
  every key in the data through it.
- **`Lull` and `Toxin`**: status moves carrying no `effect` at all, only an
  ailment. `ApplyStatusEffect` switched on `effect` and returned null, so both
  moves spent PP and did nothing whatsoever.
- **`status.wav`**: generated, committed, asserted loadable on boot, and
  `Play("status")` appeared nowhere. Same shape as `battle.wav` before it.

When adding an asset or a data field, grep for a *reader*, not just a
definition. When adding a setting, assert that flipping it changes observable
output — `Boot.VerifyBattleFx` is the pattern.

### The bug worth not re-introducing

`npc.talk` was a **live function** on 29 NPCs — Maren, all ten quest givers, all
four shops, all four healers. `JSON.stringify` drops functions silently, so they
all ported with an id, a name, and no behaviour. Emberreach's exits need
`leaveEmberreach`, the Circle of Stone needs `sigil1`, the Corium ridge needs
`sigil2` — and all three were granted *only* by those closures. **The game was
unfinishable and every automated check passed**, because per-map flood-fill
reachability is happy when each map is individually walkable.

Two guards now exist: `portNpcTalk()` in the porter extracts closures into
declarative actions and fails loudly on any shape it does not recognise, and
`WorldCheck.CheckProgressionGates()` proves every flag-gated warp has something
that can actually set its flag. If you add a gated warp, add its flag to
`StoryBeats.GrantableFlags` or the check will (correctly) fail.

---

## 6. Future possibilities

Roughly in order of value per unit effort:

- **Promote the five endgame creatures into the roster.** The Still Three,
  Chronarch and the thing casting Elari's shadow are designed and chosen —
  `design/05-STORY-BIBLE.md` §12 names each one and its draft. They are
  deliberately NOT in the roster: `tools/sprite/build.py` asserts exactly 100,
  and the Kinlog denominator, dex numbering and sprite budget all read off it.
  Promoting them to 105 also needs placement, or it is five creatures nobody can
  reach. Read §12's four lessons first — especially that Memory-primary forces a
  pink body.
- **Run the APK on a real phone** (§4). It builds; nobody has played it. This
  is the only item here blocked purely on hardware.
- **Play the game end to end, by hand.** An automated player now finishes it
  (§7), but a human never has. What the harness cannot see is everything it
  does not use: input feel, step animation, timing, and whether any of it is
  legible on a phone.
- **More Act 1 writing, before any Act 2 writing.** 6,721 measured words across
  32 maps and 128 NPCs. Crossreed, Cinderhearth, Voltspire, Cael Hollow,
  Reedhollow and Tidereach are walkable, populated and nearly silent.
  [design/05-STORY-BIBLE.md](design/05-STORY-BIBLE.md) has the measurement, the
  cast, and thirteen open questions the story has not answered yet.
- **Act 2 content.** The engine, menus, shops, quests and battle system all
  work; what is missing is written content. Maps and NPCs are plain JSON in
  `game/data/`, so this is authoring, not engineering. Note the PRD puts Act 2
  deliberately out of scope — check before starting.
  work; what is missing is written content. Note the PRD puts Act 2
  deliberately out of scope — check before starting. **Do not hand-edit
  `game/data/*.json`**: it is regenerated by `tools/port_data.js`, which is
  where new authored map content has to go (see `addRival()` for the pattern).
- **Emissive masks on creatures.** The post-process pass exists now, but the
  *per-sprite* half of the lighting argument does not: a fire creature has no
  glowing region. This needs an emissive map per species, so it is an art
  pipeline job, not a shader job.
- **More music.** Six tracks now, but map themes are still just
  wilderness-vs-settlement. `MapData.OpenSky` is now the interior flag that
  was missing — derived from the tiles rather than a hand-kept list of map
  ids — so a third category finally has something to key off.
- **The dead tile variants** (trap 13). Half the tile palette has never been
  drawn, in this build or the legacy one. The fix is one shift operator and
  changes the look of all 32 maps, so it wants its own pass and its own
  screenshots rather than riding along with something else.
- **Grade the battle sprites, not just the backdrop.** The battle stage is now
  lit by the map and the hour; the two creatures standing on it are still
  drawn at full brightness against a night sky.
- **iOS**, if a Mac ever appears.

---

## 7. The playthrough harness

```bash
tools/godot.sh --headless -- --play                 # new save -> credits
tools/godot.sh --headless -- --play --from=sigil2   # start past Elder Sable
tools/godot.sh --headless -- --play --budget=60000  # raise the action cap
```

`game/src/Core/Playthrough.cs` drives the real `GameRoot` — its world/battle
handoff, reward payout and wipe handling — through the three surfaces a player
has: walk onto a cell, press confirm, move a cursor. It flood-fills each map,
talks to everything, takes every door and floor trigger, shops and equips held
items with real Cinders, fights with a policy rather than by mashing confirm,
and grinds in a level-appropriate band after losing to a trainer.

**Act 1 completes from a new save** — the first thing that has ever finished
this game. Measured over 14 runs: **12 reached `act1done`**, in 9,070–19,595
actions and 39–106 battles, ending around L18–21 with Elari in the party every
time.

The other 2 were not slow, they were **stuck** — 8 and 10 maps, the whole
budget spent, the first sigil never cleared, and a bigger budget does not
rescue them. Progress is bimodal: clearing that sigil opens the south gate and
everything past it compounds, so a run either breaks through and snowballs to
~25 maps or circles the same few. **That stall is the remaining known defect.**

The fight log is the thing to read when tuning. A healthy run loses to Vesna at
party L5–6, loses Tovak once or twice around L9–L14, then takes him at L12–L17
and clears Sable at L17–L20. Two runs lost Tovak at party **L14 against his ace
of 13** — over-levelled and still beaten, which is the type matchup biting, not
the curve.

Read it as a competent player, not an average one, and know what it does not
cover: input mapping, step animation, timing, and anything that only goes
wrong on a device. It steps by arrival rather than by walking, so the movement
code itself is exercised only at its endpoints. Three player actions go
through the model rather than their screens — bag items outside battle,
giving a held item, reordering the party — so those screens stay unproven.
Buying is deliberately not among them: it moves a cursor in the real
`ShopScreen` and spends real Cinders, because a harness that granted itself
stock would be measuring a game nobody can play.

Runs are **not deterministic** — the live path seeds `SystemRandom` from the
clock. A single run proves nothing; compare batches.

---

## 8. Layout

```
ashvale/
├── design/        art direction + all 100 creature redesigns
├── game/          the Godot 4 / C# build
│   ├── data/      ported JSON tables — species, moves, maps, quests, shops
│   ├── src/       C#: Core, Battle, World, UI
│   └── assets/    sprites + generated audio
├── legacy-web/    the original vanilla-JS Act 1 — complete and playable in a browser
└── tools/         godot.sh launcher, data porter, sprite + audio builders
```
