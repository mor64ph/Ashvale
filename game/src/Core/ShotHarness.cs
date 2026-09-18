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

        foreach (var arg in OS.GetCmdlineUserArgs())
        {
            if (arg.StartsWith("--scene=")) scenePath = arg["--scene=".Length..];
            else if (arg.StartsWith("--out=")) outName = arg["--out=".Length..];
            else if (arg.StartsWith("--menu=")) menuName = arg["--menu=".Length..];
            else if (arg.StartsWith("--map=")) mapId = arg["--map=".Length..];
            else if (arg.StartsWith("--frames=")) int.TryParse(arg["--frames=".Length..], out settleFrames);
        }

        if (menuName is not null)
        {
            if (BuildScreen(menuName) is not { } menu)
            {
                GD.PushError($"shot: unknown menu '{menuName}'");
                GetTree().Quit(1);
                return;
            }
            AddChild(menu);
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

            // Reloading after _Ready rather than setting StartMapId before it:
            // the saved state's own map wins over StartMapId, and LoadMap with
            // no coordinates uses the target map's spawn instead of carrying
            // the previous map's ones into a wall. Without this every world
            // shot is of the prologue, which is deliberately almost black.
            if (mapId is not null && instance is World.WorldScene world)
            {
                if (!GameData.Maps.ContainsKey(mapId))
                {
                    GD.PushError($"shot: unknown map '{mapId}'");
                    GetTree().Quit(1);
                    return;
                }
                world.LoadMap(mapId);
                GD.Print($"shot: moved to map {mapId}");
            }
        }

        // Several frames, not one: cameras smooth toward their target and
        // deferred _Draw calls land a frame late, so a single-frame capture
        // catches the scene mid-settle.
        for (var i = 0; i < settleFrames; i++)
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);

        var img = GetViewport().GetTexture().GetImage();
        var target = $"user://{outName}";
        var err = img.SavePng(target);
        GD.Print(err == Error.Ok
            ? $"shot: wrote {ProjectSettings.GlobalizePath(target)}"
            : $"shot: save failed {err}");

        GetTree().Quit(err == Error.Ok ? 0 : 1);
    }

    /// <summary>
    /// A menu screen over a representative save, so the panels can be reviewed
    /// as images. Deliberately mid-game state — a fresh save has one Wyldkin at
    /// full health and an empty Kinlog, which is the one case where every one of
    /// these screens looks fine no matter what is wrong with it.
    /// </summary>
    private static Node? BuildScreen(string name)
    {
        GameData.Load();
        var state = GameState.NewGame();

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

        return name switch
        {
            "menu" => new MenuScene { State = state },
            "party" => new PartyScreen { State = state },
            "bag" => new BagScreen { State = state },
            "kinlog" => new KinlogScreen { State = state },
            "reserve" => new BoxScreen { State = state },
            "quests" => new QuestScreen { State = state },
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
