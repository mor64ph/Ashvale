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

---

## Status

| Area | State |
|---|---|
| Legacy web build (Act 1, playable end to end) | **complete** — see [legacy-web/README.md](legacy-web/README.md) |
| Creature design direction, all 100 species | **complete** — [design/](design/) |
| Data port to JSON | **complete** — all 11 legacy tables, coverage-guarded |
| Godot project + C# data layer | **complete** — boots, loads, validates |
| Battle formulas in C# | **complete** — pinned to legacy by a 100-case fixture |
| Overworld: movement, collision, warps, encounters | **complete** — playable |
| Mobile on-screen controls | **complete** — d-pad + buttons, auto-hiding |
| Sprite pipeline + rule validators | **complete** — [design/04](design/04-ART-PIPELINE.md) |
| Creature art | **all 100** authored and validated; see the honesty note in design/04 |
| Battle scene + turn resolution | **complete** — playable, 1,960-battle sim in CI |
| World to battle and back | **complete** — the core loop closes |
| Saves, dialogue, story beats, title screen | **complete** — atomic 3-slot + autosave |
| Menus: party, summary, bag, Kinlog, reserve, quests, shops | **complete** — 8 screens |
| NPC interaction: 29 talk actions, TMs, healers, quest turn-ins | **complete** |
| Packaged builds | **Windows + Linux**; Web is impossible, see [Packaging](#packaging) |
| Audio, Android/iOS export | not started |

---

## Why the rewrite

The legacy build works, but three things capped it:

1. **Canvas 2D** — no shaders, so no lighting, emissive masks or post-processing.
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

Requires **Godot 4.7 Mono** and the **.NET 8 SDK**.

```bash
winget install GodotEngine.GodotEngine.Mono
winget install Microsoft.DotNet.SDK.8      # or the dot.net install script
```

Then:

```bash
tools/godot.sh                     # play the game (Game.tscn)
tools/godot.sh --headless          # smoke test: loads, validates, cross-checks, exits
tools/godot.sh --editor            # open the Godot editor
tools/godot.sh --preview-touch     # render the touch-control layout to a PNG

# Render any menu screen to a PNG for review, without a device or a human:
#   menu | party | summary | bag | kinlog | reserve | quests | shop
tools/godot.sh --shot-menu party

node tools/port_data.js            # re-port legacy data into game/data/*.json
node tools/crossvalidate.js        # regenerate the battle-formula fixture
python -m tools.sprite.build       # render creature sprites + enforce art rules
```

### What the smoke test actually checks

It is not just "does it start". In ~7s it verifies:

- all 11 data tables load and cross-reference (unknown types, unknown learnset
  moves, dangling evolution links, bad sprite resolutions, unresolvable quests)
- every map's tile characters exist, spawns are not inside walls, and warps land
  on walkable tiles
- **flood-fill reachability** — that warps, NPCs and encounter tiles can
  actually be walked to from the spawn
- the battle formulas still match the legacy JS exactly, over 100 cases
- **1,960 battles** play to completion headlessly, asserting that turns
  terminate and state stays sane (no negative HP, no orphaned sleep counters,
  no stalls). Split into even-level and mismatched cohorts, because mixing them
  makes the turn average meaningless
- all 8 input actions are registered

- **progression gates** — that every flag a warp waits on can actually be set
  by something. Per-map reachability cannot see this: each map is walkable on
  its own while the game as a whole is unfinishable
- every NPC talk action resolves to a beat, quest or shop that exists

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
tools/godot.sh --export            # both targets into dist/
tools/godot.sh --export Linux      # one target
```

Godot 4.7 Mono often does not return after an export finishes — the pack is
written, `[ DONE ] savepack` is printed, and the process then sits there. The
script bounds each export and judges it by whether the artifact appeared, so a
hung exit cannot be mistaken for a failed build (or the reverse).

Both targets pack byte-identical data — the two `Ashvale.pck` files hash the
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

The governing idea: creature design moves from `animal + element` — the genre's
default formula, and the reason rosters read as knockoffs — to
**`organism + wreckage + adaptation`**.

---

## Licence

MIT — see [LICENSE](LICENSE).
