using System;
using System.Linq;
using Godot;
using Ashvale.Battle;
using Ashvale.UI;

namespace Ashvale.Core;

/// <summary>
/// Reusable screenshot harness: loads a target scene, lets it render, writes a
/// PNG, and quits. Lets any scene be reviewed without a device or a human
/// watching a window.
///
/// Args come after `--` so Godot treats them as user args:
///     godot --path game res://scenes/Shot.tscn -- --scene=res://scenes/World.tscn --out=world.png
///     tools/godot.sh --shot res://scenes/World.tscn world.png
///
/// --map, --time and --weather together are how the lighting is reviewed:
/// there is otherwise no way to see dusk in Lake-Forest without walking there
/// and waiting.
/// </summary>
public partial class ShotHarness : Node
{
    public override async void _Ready()
    {
        var scenePath = "res://scenes/World.tscn";
        var outName = "shot.png";
        var settleFrames = 6;
        string? menuName = null;
        string? mapId = null;
        double? hour = null;
        string? weather = null;
        string[]? at = null;
        World.WorldScene? world = null;
        var presses = 0;

        foreach (var arg in OS.GetCmdlineUserArgs())
        {
            if (arg.StartsWith("--scene=")) scenePath = arg["--scene=".Length..];
            else if (arg.StartsWith("--out=")) outName = arg["--out=".Length..];
            else if (arg.StartsWith("--menu=")) menuName = arg["--menu=".Length..];
            else if (arg.StartsWith("--map=")) mapId = arg["--map=".Length..];
            else if (arg.StartsWith("--at=")) at = arg["--at=".Length..].Split(',');
            else if (arg.StartsWith("--weather=")) weather = arg["--weather=".Length..];
            else if (arg.StartsWith("--time=") && double.TryParse(arg["--time=".Length..], out var h)) hour = h;
            else if (arg.StartsWith("--press=")) int.TryParse(arg["--press=".Length..], out presses);
            else if (arg.StartsWith("--frames=")) int.TryParse(arg["--frames=".Length..], out settleFrames);
        }

        if (menuName is not null)
        {
            if (BuildScreen(menuName, hour, weather) is not { } menu)
            {
                GD.PushError($"shot: unknown menu '{menuName}'");
                GetTree().Quit(1);
                return;
            }
            AddChild(menu);

            // A battle opens on its intro line, so the menus that are actually
            // new — the per-creature prompt and the target list — are only
            // reachable a few confirms in.
            if (menu is BattleScene battle)
                for (var i = 0; i < presses; i++) battle.OnConfirm();

            GD.Print($"shot: built menu {menuName}");
        }
        else
        {
            if (!ResourceLoader.Exists(scenePath))
            {
                GD.PushError($"shot: scene not found: {scenePath}");
                GetTree().Quit(1);
                return;
            }

            var packed = GD.Load<PackedScene>(scenePath);
            var instance = packed.Instantiate();

            AddChild(instance);
            GD.Print($"shot: instantiated {scenePath}");
            world = instance as World.WorldScene;

            // Reloading after _Ready rather than setting StartMapId before it:
            // the saved state's own map wins over StartMapId, and LoadMap with
            // no coordinates uses the target map's spawn instead of carrying
            // the previous map's ones into a wall. Without this every world
            // shot is of the prologue, which is deliberately almost black.
            if (mapId is not null && world is not null)
            {
                if (!GameData.Maps.ContainsKey(mapId))
                {
                    GD.PushError($"shot: unknown map '{mapId}'");
                    GetTree().Quit(1);
                    return;
                }
                // --at exists for the lighting: a map's spawn is rarely where
                // its lamps are, and the lamp cluster is the case every
                // additive light value has to be judged against.
                if (at is { Length: 2 } && int.TryParse(at[0], out var ax) && int.TryParse(at[1], out var ay))
                    world.LoadMap(mapId, ax, ay);
                else
                    world.LoadMap(mapId);
                GD.Print($"shot: moved to map {mapId}");

                // Arrival, not placement: a trainer's line of sight and the
                // surf float both only ever happen because the player stepped
                // somewhere, so a shot of a spawn point can never show either.
                if (at is { Length: 2 } && int.TryParse(at[0], out var cx) && int.TryParse(at[1], out var cy))
                {
                    world.WalkOnto(cx, cy);
                    GD.Print($"shot: walked onto ({cx},{cy})");
                }
            }
        }

        // Several frames, not one: cameras smooth toward their target and
        // deferred _Draw calls land a frame late, so a single-frame capture
        // catches the scene mid-settle.
        for (var i = 0; i < settleFrames; i++)
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);

        // After the settle, not before: the clock runs in WorldScene._Process,
        // so a time set up front is carried one in-game minute per settle frame
        // and a 40-frame shot lands well past the hour that was asked for.
        if (world is not null && (hour is not null || weather is not null))
        {
            SetSky(world.State, hour, weather);
            for (var i = 0; i < 2; i++)
                await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        }

        var img = GetViewport().GetTexture().GetImage();
        var target = $"user://{outName}";
        var err = img.SavePng(target);
        GD.Print(err == Error.Ok
            ? $"shot: wrote {ProjectSettings.GlobalizePath(target)}"
            : $"shot: save failed {err}");

        GetTree().Quit(err == Error.Ok ? 0 : 1);
    }

    /// <summary>
    /// Puts the world at a requested hour and weather.
    ///
    /// The weather is asked for by searching for a seed that produces it
    /// rather than through an override on <see cref="World.Sky"/>: a back door
    /// used only by the harness would mean the reviewed image is not proof of
    /// anything the game can reach on its own.
    /// </summary>
    private static void SetSky(GameState state, double? hour, string? weather)
    {
        var map = GameData.GetMap(state.MapId);

        if (hour is { } h)
            state.ClockSeconds = Mathf.Floor(state.ClockSeconds / World.Sky.DaySeconds)
                                 * World.Sky.DaySeconds + h * 3600.0;

        if (weather is not null)
        {
            if (!Enum.TryParse<World.Weather>(weather, true, out var want))
            {
                GD.PushError($"shot: unknown weather '{weather}'");
                return;
            }
            var found = false;
            for (var seed = 0; seed < 8192 && !found; seed++)
                if (World.Sky.WeatherAt(map, state.ClockSeconds, seed) == want)
                {
                    state.WeatherSeed = seed;
                    found = true;
                }
            if (!found) GD.PushError($"shot: {state.MapId} never has {want}");
        }

        var sky = World.Sky.Read(map, state.ClockSeconds, state.WeatherSeed);
        GD.Print($"shot: {World.Sky.Label(state.ClockSeconds)} {sky.Phase}, {sky.Weather} " +
                 $"(exposure {sky.Exposure:F2}, light x{sky.LightBoost:F2})");
    }

    /// <summary>
    /// A menu screen over a representative save, so the panels can be reviewed
    /// as images. Deliberately mid-game state — a fresh save has one Wyldkin at
    /// full health and an empty Kinlog, which is the one case where every one of
    /// these screens looks fine no matter what is wrong with it.
    /// </summary>
    private static Node? BuildScreen(string name, double? hour, string? weather)
    {
        GameData.Load();
        var state = GameState.NewGame();

        // Not the prologue NewGame leaves behind: it authors no ambient colour,
        // so the battle backdrop would be reviewed against the one fallback
        // wash in the game rather than against a map's own.
        state.MapId = "lakeforest";

        foreach (var (speciesId, level) in new[]
                 { ("elari", 12), ("cinderhound", 14), ("verdethorn", 11), ("basaltus", 9) })
            state.AddWyldkin(Wyldkin.Create(speciesId, level));

        // Varied condition: a scratch, a near-death, a fainted, an ailment.
        var party = state.LiveParty;
        if (party.Count > 1) party[1].Hp = party[1].MaxHp / 2;
        if (party.Count > 2) { party[2].Hp = 1; party[2].Ailment = Ailment.Poison; }
        if (party.Count > 3) party[3].Hp = 0;
        if (party.Count > 0) party[0].Moves.ForEach(m => m.Pp = m.MaxPp / 2);

        // Something in every pocket, or the bag screenshot only ever proves
        // the one tab that happens to be open.
        foreach (var (itemId, count) in new[]
                 {
                     ("greatersalve", 2), ("reviveember", 1), ("purgevial", 3), ("recallvial", 2),
                     ("mendingkit", 1), ("fullsalve", 1), ("grandsalve", 4), ("revivebrand", 1),
                     ("siltdraught", 2), ("gridsalts", 1), ("wakingash", 2), ("weftbrew", 1),
                     ("fullrecall", 1), ("scaldwrap", 3),
                     ("strongorb", 7), ("wardenorb", 2), ("forgetonic", 2),
                     ("keentonic", 1), ("emberplate", 1), ("swiftgreave", 1), ("ashveil", 3),
                     ("wayrope", 1), ("tm_thunder", 1), ("slagnugget", 2), ("coriumsliver", 1),
                 })
            state.GiveItem(itemId, count);

        state.GiveItem("rebarbrace");
        state.HoldItem(state.LiveParty[0], "rebarbrace");
        state.Cinders = 1450;
        state.PlaytimeSeconds = 4 * 3600 + 22 * 60;
        SetSky(state, hour, weather);

        // A partly filled Kinlog, and something in reserve.
        foreach (var sp in GameData.Species.Values.OrderBy(s => s.Dex).Take(22))
            state.Seen.Add(sp.Id);
        foreach (var sp in GameData.Species.Values.OrderBy(s => s.Dex).Take(9))
            state.Bonded.Add(sp.Id);
        state.Reserve.Add(new WyldkinSave
        {
            SpeciesId = "puddlepup", Level = 8, Hp = 20,
            Xp = Wyldkin.XpForLevel(8),
        });

        foreach (var quest in GameData.Quests.Values.Where(q => q.StartFlag is not null).Take(3))
            state.SetFlag(quest.StartFlag!);

        // Part-way across the basin and standing on a road, which is the case
        // the map screen has to get right: some settlements walked to and some
        // not, and a location that is not itself a place on the chart.
        state.MapId = "route2";
        foreach (var mapId in new[] { "prologue", "lakeforest", "emberreach", "route1",
                                      "circle_stone", "route2", "crossreed", "cinderhearth" })
            state.SetFlag(World.WorldMapData.EnteredFlag(mapId));

        return name switch
        {
            "menu" => new MenuScene { State = state },
            "party" => new PartyScreen { State = state },
            "bag" => new BagScreen { State = state },
            "kinlog" => new KinlogScreen { State = state },
            "reserve" => new BoxScreen { State = state },
            "quests" => new QuestScreen { State = state },
            "map" => new MapScreen { State = state, OnTravel = _ => { } },
            "summary" => new SummaryScreen { Subject = state.LiveParty[0] },
            "options" => new OptionsScreen(),

            // A foe part-way through a fight, so the HP meters are drawn at a
            // fraction rather than full — a full bar hides both a misplaced
            // meter and a wrong colour ramp.
            "battle" => new BattleScene
            {
                State = state,
                Setup = new BattleSetup { Foes = { HurtFoe() }, IsWild = true },
            },

            // Four combatants at once is the layout that can actually collide:
            // two more info panels and two more sprites on a 384x216 stage.
            "battle2" => new BattleScene
            {
                State = state,
                Setup = new BattleSetup
                {
                    Foes = { HurtFoe(), Wyldkin.Create("basaltus", 15) },
                    IsWild = false, IsDouble = true, TrainerName = "Warden Tovak", Reward = 300,
                },
            },
            "shop" => GameData.FindShop("voltspire") is { } shop
                ? new ShopScreen { State = state, Shop = shop }
                : null,
            _ => null,
        };
    }

    private static Wyldkin HurtFoe()
    {
        var foe = Wyldkin.Create("bogbloom", 13);
        foe.Hp = (int)(foe.MaxHp * 0.35);
        foe.Ailment = Ailment.Burn;
        return foe;
    }
}
