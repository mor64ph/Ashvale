using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Ashvale.Battle;
using Ashvale.Core;
using Ashvale.UI;

namespace Ashvale.World;

/// <summary>
/// The playable overworld: grid movement, collision, warps, wild encounters,
/// NPC and sign interaction, story triggers and flag-gated content.
///
/// Tile and character art lives in <see cref="TileArt"/> and
/// <see cref="ActorArt"/>, both ported from the legacy build; lighting is an
/// additive pass over the top.
///
/// Movement is tile-at-a-time with a fixed step and a one-slot input buffer,
/// which is what makes grid RPG movement feel responsive: pressing the next
/// direction slightly early still registers.
/// </summary>
public partial class WorldScene : Node2D
{
    public const int TileSize = 16;
    /// <summary>Seconds to cross one tile. Internal because the playthrough
    /// harness prices a walked route off the game's own figure rather than
    /// a second copy of it.</summary>
    internal const double StepSeconds = 0.14;

    /// <summary>How long a trainer stands with its marker up before walking over.</summary>
    private const double AlertSeconds = 0.55;

    [Export] public string StartMapId { get; set; } = "emberreach";

    public GameState State { get; set; } = null!;
    public DialogueBox Dialogue { get; set; } = null!;

    private StoryBeats _story = null!;
    private MapData _map = null!;
    private string _mapId = "";

    private Node2D _tileLayer = null!;
    private Node2D _entityLayer = null!;
    private Node2D _lightLayer = null!;
    private Camera2D _camera = null!;
    private Ambience _ambience = null!;
    private CanvasLayer _hud = null!;
    private Label _hudLabel = null!;

    private Vector2I _playerCell;
    private Vector2 _playerVisual;

    /// <summary>Drives every animated tile and prop. Shared so a field of
    /// grass sways together rather than each blade keeping its own time.</summary>
    private float _time;
    private string _facing = "down";

    private SkyState _sky;
    private string _clockLabel = "";

    private bool _stepping;
    private double _stepElapsed;
    private Vector2 _stepFrom, _stepTo;
    private Vector2I _stepTargetCell;

    private string? _bufferedDirection;
    private readonly IRandom _rng = new SystemRandom();
    private readonly HashSet<string> _visitedMaps = new();

    /// <summary>
    /// The trainer that has spotted the player, drawn at <see cref="_spotVisual"/>
    /// rather than on its own tile until the battle clears it.
    ///
    /// The approach is purely visual: NpcData comes from the shared static map
    /// table, so walking its cell would follow the trainer into every later
    /// save and session.
    /// </summary>
    private NpcData? _spotter;
    private bool _spotWalking;
    private double _spotElapsed;
    private Vector2I _spotFromCell;
    private int _spotSteps;
    private Vector2 _spotVisual;

    /// <summary>Suppresses encounters briefly after one resolves.</summary>
    private int _encounterCooldown;

    [Signal] public delegate void WildEncounterEventHandler(string speciesId, int level);
    [Signal] public delegate void TrainerBattleEventHandler(string npcId);
    [Signal] public delegate void CreditsRequestedEventHandler();

    public override void _Ready()
    {
        GameData.Load();
        State ??= GameState.NewGame();

        _tileLayer = new Node2D { Name = "Tiles" };
        AddChild(_tileLayer);
        _tileLayer.Draw += DrawTiles;

        _entityLayer = new Node2D { Name = "Entities", ZIndex = 5 };
        AddChild(_entityLayer);
        _entityLayer.Draw += DrawEntities;

        // Light is additive and sits over the actors, so a lamp spills across
        // whoever is standing under it. A Node2D rather than a CanvasLayer
        // because it has to scroll with the world; a CanvasLayer would pin the
        // pools of light to the screen and slide them over the map.
        _lightLayer = new Node2D
        {
            Name = "Light",
            ZIndex = 8,
            Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
        };
        AddChild(_lightLayer);
        _lightLayer.Draw += DrawLights;

        _camera = new Camera2D
        {
            Name = "Camera",
            PositionSmoothingEnabled = true,
            PositionSmoothingSpeed = 8f,
        };
        AddChild(_camera);

        _ambience = new Ambience { Name = "Ambience" };
        AddChild(_ambience);

        BuildHud();

        // A CanvasLayer is not a CanvasItem, so it is unaffected by a parent
        // Node2D's visibility: with the world hidden for a battle the HUD kept
        // drawing the overworld's map name and party bar across the fight, and
        // the ambience pass kept grading it with the map's wash on top of
        // whatever the battle draws for itself.
        VisibilityChanged += SyncLayers;

        if (Dialogue is null)
        {
            Dialogue = new DialogueBox { Name = "Dialogue" };
            AddChild(Dialogue);
        }
        _story = new StoryBeats(State, Dialogue, this);

        LoadMap(GameData.Maps.ContainsKey(State.MapId) ? State.MapId : StartMapId,
                State.X, State.Y, State.Facing);
    }

    private void BuildHud()
    {
        _hud = new CanvasLayer { Name = "Hud", Layer = 5 };
        AddChild(_hud);
        _hudLabel = new Label { Position = new Vector2(6, 4), Modulate = new Color(1, 1, 1, 0.85f) };
        _hudLabel.AddThemeFontSizeOverride("font_size", 9);
        _hud.AddChild(_hudLabel);
    }

    // ---- map loading -----------------------------------------------------

    public void LoadMap(string mapId, int? atX = null, int? atY = null, string? facing = null)
    {
        _map = GameData.GetMap(mapId);
        _mapId = mapId;

        var spawn = _map.Spawn;
        _playerCell = new Vector2I(atX ?? spawn?.X ?? 1, atY ?? spawn?.Y ?? 1);
        _facing = facing ?? spawn?.Facing ?? "down";

        ApplyCameraLimits();
        _playerVisual = CellToWorld(_playerCell);
        _camera.Position = _playerVisual;
        _camera.ResetSmoothing();
        _stepping = false;
        _bufferedDirection = null;
        _spotter = null;
        _spotWalking = false;
        _encounterCooldown = 2;

        SyncStateToPosition();
        State.SetFlag(WorldMapData.EnteredFlag(mapId));
        _tileLayer.QueueRedraw();
        _entityLayer.QueueRedraw();
        _lightLayer.QueueRedraw();
        UpdateHud();

        PlayMapMusic();
        _ambience.Apply(_map);
        RefreshSky();

        var firstVisit = _visitedMaps.Add(mapId);
        if (_map.OnEnter is { } beat) _story.Run(beat, firstVisit);
    }

    /// <summary>
    /// Puts the player where the game state now says they are. An escape item
    /// rewrites the saved position from inside the bag; without this the world
    /// keeps drawing them where they were and the change is invisible until a
    /// reload.
    /// </summary>
    public void TravelToSavedPosition()
    {
        Core.AudioEngine.Play("warp");
        LoadMap(State.MapId, State.X, State.Y, State.Facing);
    }

    private void SyncStateToPosition()
    {
        State.MapId = _mapId;
        State.X = _playerCell.X;
        State.Y = _playerCell.Y;
        State.Facing = _facing;
    }

    private void ApplyCameraLimits()
    {
        var view = GetViewport().GetVisibleRect().Size;
        var mapW = _map.Width * TileSize;
        var mapH = _map.Height * TileSize;

        // Where a map is smaller than the viewport the limits would invert,
        // which Godot handles by pinning to the wrong corner; centring instead
        // puts a small interior in the middle of the screen.
        if (mapW >= view.X) { _camera.LimitLeft = 0; _camera.LimitRight = mapW; }
        else { var h = (int)((view.X - mapW) / 2f); _camera.LimitLeft = -h; _camera.LimitRight = mapW + h; }

        if (mapH >= view.Y) { _camera.LimitTop = 0; _camera.LimitBottom = mapH; }
        else { var h = (int)((view.Y - mapH) / 2f); _camera.LimitTop = -h; _camera.LimitBottom = mapH + h; }
    }

    private void SyncLayers()
    {
        _ambience.Visible = Visible;
        UpdateHud();
    }

    private void UpdateHud()
    {
        var showHud = Visible && (_map.Hud ?? true);
        _hud.Visible = showHud;
        if (!showHud) return;

        var lead = State.Lead;
        var party = lead is null ? "no party" : $"{lead.DisplayName} Lv{lead.Level} {lead.Hp}/{lead.MaxHp}";
        var when = _sky.Weather == Weather.Clear
            ? _clockLabel
            : $"{_clockLabel} {_sky.Weather.ToString().ToLowerInvariant()}";
        _hudLabel.Text = $"{_map.Name}   {when}   {party}   {State.Cinders}c   {State.Bonded.Count}/100";
    }

    /// <summary>
    /// Re-reads the clock. Unlike the map wash this moves while the player
    /// stands still, so it runs every frame rather than on a map change; the
    /// HUD only redraws on the in-game minute, which is once a real second.
    /// </summary>
    private void RefreshSky()
    {
        _sky = Sky.Read(_map, State.ClockSeconds, State.WeatherSeed);
        _ambience.Show(_sky);

        var label = Sky.Label(State.ClockSeconds);
        if (label == _clockLabel) return;
        _clockLabel = label;
        UpdateHud();
    }

    private static Vector2 CellToWorld(Vector2I cell) =>
        new(cell.X * TileSize + TileSize / 2f, cell.Y * TileSize + TileSize / 2f);

    // ---- visibility gates ------------------------------------------------

    /// <summary>Whether a flag gate currently holds. A null gate always holds.</summary>
    private bool GateHolds(FlagGate? gate)
    {
        if (gate is null) return true;
        foreach (var term in gate.AllOf)
            if (State.Flag(term.Flag) == term.Negate) return false;
        return true;
    }

    private IEnumerable<NpcData> VisibleNpcs() => _map.Npcs.Where(n => GateHolds(n.VisibleIf));

    // ---- input and movement ---------------------------------------------

    /// <summary>
    /// The open menu, shop or other full-screen panel, if any.
    ///
    /// Movement is polled in _Process rather than event-driven, so a menu that
    /// only consumed input events would still let the player walk around behind
    /// it. Everything that takes over the screen goes through here so that
    /// <see cref="Busy"/> covers it.
    /// </summary>
    private UI.MenuScreen? _menu;

    private bool Busy => (Dialogue is not null && Dialogue.IsOpen) || _menu is not null || _spotWalking;

    /// <summary>The player is out on the water rather than standing on land.</summary>
    private bool Surfing => GameData.IsWater(_map, _playerCell.X, _playerCell.Y);

    private bool CanSurf => State.Bag.Any(kv => kv.Value > 0
        && GameData.Items.TryGetValue(kv.Key, out var item) && item.Surf);

    /// <summary>The strongest rod held, or 0 for none.</summary>
    private int RodTier
    {
        get
        {
            var best = 0;
            foreach (var (id, count) in State.Bag)
                if (count > 0 && GameData.Items.TryGetValue(id, out var item) && item.RodTier > best)
                    best = item.RodTier;
            return best;
        }
    }

    private void OpenMenu(UI.MenuScreen screen)
    {
        Core.AudioEngine.Play("open");
        _menu = screen;
        AddChild(screen);
        screen.Closed += () =>
        {
            screen.QueueFree();
            _menu = null;
            UpdateHud();
            _entityLayer.QueueRedraw();
        };
    }

    public override void _Process(double delta)
    {
        State.PlaytimeSeconds += delta;
        State.ClockSeconds += delta * Sky.Rate;
        RefreshSky();

        // Both layers redraw every frame because the world is never static:
        // grass sways, water moves, lamps and machinery pulse. This runs
        // before the Busy check so the map keeps living behind an open
        // dialogue box instead of freezing mid-conversation. DrawTiles culls
        // to the camera, which is what keeps redrawing everything cheap.
        _time += (float)delta;
        _tileLayer.QueueRedraw();
        _entityLayer.QueueRedraw();
        _lightLayer.QueueRedraw();

        if (_spotWalking) { AdvanceSpot(delta); return; }
        if (Busy) return;

        if (_stepping)
        {
            _stepElapsed += delta;
            var t = Math.Min(1.0, _stepElapsed / StepSeconds);
            _playerVisual = _stepFrom.Lerp(_stepTo, (float)t);
            _camera.Position = _playerVisual;

            if (t >= 1.0)
            {
                _stepping = false;
                _playerCell = _stepTargetCell;
                OnEnterCell();
            }
            return;
        }

        var dir = _bufferedDirection ?? ReadDirection();
        _bufferedDirection = null;
        if (dir is not null) TryStep(dir);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Busy) return;

        if (@event.IsActionPressed("confirm") && !_stepping)
        {
            Interact();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event.IsActionPressed("menu"))
        {
            OpenMenu(new UI.MenuScene
            {
                State = State,
                OnTravel = TravelToSavedPosition,
                Travel = id => LoadMap(id),
            });
            GetViewport().SetInputAsHandled();
            return;
        }

        // Buffer a direction pressed mid-step so the next step starts instantly.
        if (!_stepping) return;
        foreach (var (action, name) in Directions)
            if (@event.IsActionPressed(action)) { _bufferedDirection = name; return; }
    }

    private static readonly (string action, string name)[] Directions =
    {
        ("move_up", "up"), ("move_down", "down"), ("move_left", "left"), ("move_right", "right"),
    };

    private static string? ReadDirection()
    {
        foreach (var (action, name) in Directions)
            if (Input.IsActionPressed(action)) return name;
        return null;
    }

    private static Vector2I Delta(string dir) => dir switch
    {
        "up" => new Vector2I(0, -1),
        "down" => new Vector2I(0, 1),
        "left" => new Vector2I(-1, 0),
        _ => new Vector2I(1, 0),
    };

    private void TryStep(string dir)
    {
        _facing = dir;
        var target = _playerCell + Delta(dir);

        // Water is solid in the tile data, so a surfer has to be tested against
        // the capability instead. Everything else — including stepping back
        // ashore — is the ordinary solidity test, which means "am I surfing?"
        // is always just "what am I standing on?" and can never desync.
        var blocked = GameData.IsWater(_map, target.X, target.Y)
            ? !CanSurf
            : GameData.IsSolid(_map, target.X, target.Y);

        if (blocked || VisibleNpcs().Any(n => n.X == target.X && n.Y == target.Y))
        {
            // Turning in place still counts, so the player can face a sign or
            // an NPC without moving.
            _entityLayer.QueueRedraw();
            SyncStateToPosition();
            return;
        }

        _stepping = true;
        _stepElapsed = 0.0;
        _stepFrom = _playerVisual;
        _stepTo = CellToWorld(target);
        _stepTargetCell = target;
    }

    // ---- interaction -----------------------------------------------------

    private void Interact()
    {
        var at = _playerCell + Delta(_facing);

        var npc = VisibleNpcs().FirstOrDefault(n => n.X == at.X && n.Y == at.Y);
        if (npc is not null) { InteractNpc(npc); return; }

        var sign = _map.Signs.FirstOrDefault(s => s.X == at.X && s.Y == at.Y);
        if (sign is not null) { Dialogue.Say(sign.Text); return; }

        if (GameData.IsWater(_map, at.X, at.Y)) Fish();
    }

    /// <summary>
    /// Casts into the water the player is facing. The rod's tier is what opens
    /// up the deeper entries in a map's fishing table, so the rare catches sit
    /// behind tackle rather than behind a level.
    /// </summary>
    private void Fish()
    {
        var tier = RodTier;
        if (tier == 0)
        {
            Dialogue.Say("Dark water, slow and deep. Nothing to fish it with.");
            return;
        }

        var table = GameData.WaterFor(_mapId)?.Fish;
        var hookable = table?.Table.Where(e => e.Tier <= tier).ToList();
        if (table is null || hookable is not { Count: > 0 } || State.LiveParty.Count == 0)
        {
            Dialogue.Say("You cast, and cast again. Nothing down there is interested.");
            return;
        }

        Core.AudioEngine.Play("confirm");
        var bite = _rng.NextDouble() < table.Rate ? PickWeighted(hookable) : null;

        Dialogue.Say(bite is null
            ? new List<string> { "You cast.", "Weed, silt, and a long wait." }
            : new List<string> { "You cast.", "The line snaps tight —" },
            null,
            () => { if (bite is not null) Encounter(bite); });
    }

    private void InteractNpc(NpcData npc)
    {
        if (npc.IsTrainer) { InteractTrainer(npc); return; }

        if (npc.TalkAction is { } action) { RunTalkAction(npc, action); return; }

        if (npc.IsWildSetPiece && npc.WildFlag is { } wildFlag && !State.Flag(wildFlag))
        {
            Dialogue.Say(Pages(npc, "It notices you."), npc.Name,
                () => StartScriptedWild(npc.SpeciesId!, npc.Level ?? 5, tutorial: false, wildFlag));
            return;
        }

        // One-shot text, optionally with a gift, then a different line after.
        if (npc.Once is { } once)
        {
            if (State.Flag(once))
            {
                Dialogue.Say(npc.EmptyText is { } e ? new List<string> { e } : Pages(npc, "Nothing left here."),
                             npc.Name);
                return;
            }
            State.SetFlag(once);
            var given = GiveFromNpc(npc);
            var pages = new List<string>();
            if (npc.Text is { } once1) pages.Add(once1);
            else pages.AddRange(Pages(npc, "..."));
            if (given is not null) pages.Add(given);
            Dialogue.Say(pages, npc.Name);
            return;
        }

        if (npc.HasTalk) { Dialogue.Say(npc.Talk!, npc.Name); return; }
        if (npc.Text is { } text) Dialogue.Say(text, npc.Name);
    }

    /// <summary>
    /// Performs a ported <see cref="TalkAction"/>. Quest, shop and heal are
    /// handled generically here; "beat" defers to the scripted set.
    /// </summary>
    private void RunTalkAction(NpcData npc, TalkAction action)
    {
        switch (action.Kind)
        {
            case "beat":
                if (action.Beat is { } beat) _story.Run(beat, arg: action.Arg);
                return;

            case "quest":
                if (action.Quest is { } questId) OfferQuest(npc, questId);
                return;

            case "shop":
                if (action.Shop is not { } shopId || GameData.FindShop(shopId) is not { } shop)
                {
                    GD.PushError($"npc '{npc.Id}' opens unknown shop '{action.Shop}'");
                    return;
                }
                Dialogue.Say(action.Line ?? "Have a look.", action.Speaker ?? npc.Name,
                             () => OpenMenu(new ShopScreen { State = State, Shop = shop }));
                return;

            case "heal":
                // Talking to a healer is what makes somewhere a haven, whether
                // or not the party needed the rest.
                State.SetHaven(_mapId, _playerCell.X, _playerCell.Y);
                var hurt = State.LiveParty.Any(w => w.Hp < w.MaxHp || w.IsFainted
                                                    || w.Ailment != Ailment.None);
                if (!hurt)
                {
                    Dialogue.Say(action.RestedText ?? "Your Wyldkin look rested enough.");
                    return;
                }
                State.HealParty();
                Core.AudioEngine.Play("heal");
                Dialogue.Say(action.Pages ?? new List<string> { "Your party is fully restored." });
                UpdateHud();
                return;

            default:
                GD.PushError($"npc '{npc.Id}' has unknown talk action kind '{action.Kind}'");
                return;
        }
    }

    /// <summary>
    /// Offers a side quest, or reports progress and hands over the reward once
    /// every step is met. The legacy A.game.offerQuest did all three.
    /// </summary>
    private void OfferQuest(NpcData npc, string questId)
    {
        if (!GameData.Quests.TryGetValue(questId, out var quest))
        {
            GD.PushError($"npc '{npc.Id}' offers unknown quest '{questId}'");
            return;
        }

        if (State.QuestsTurnedIn.Contains(questId))
        {
            Dialogue.Say(npc.AfterText ?? "Thanks again for that.", npc.Name);
            return;
        }

        if (quest.StartFlag is { } start && !State.Flag(start))
        {
            State.SetFlag(start);
            State.QuestsStarted.Add(questId);
            Dialogue.Say(new List<string> { quest.Desc, $"(Accepted: {quest.Title})" }, npc.Name);
            return;
        }

        if (!State.QuestReady(quest))
        {
            var pending = quest.Steps.FirstOrDefault(s => !State.ConditionMet(s.Condition));
            Dialogue.Say(pending is null
                ? new List<string> { "Still working on it?" }
                : new List<string> { "Still working on it?", $"({pending.Text})" }, npc.Name);
            return;
        }

        State.QuestsTurnedIn.Add(questId);
        if (quest.DoneFlag is { } done) State.SetFlag(done);

        var lines = new List<string> { $"(Completed: {quest.Title})" };
        if (quest.Reward is { } reward)
        {
            if (reward.Cinders > 0)
            {
                State.Cinders += reward.Cinders;
                lines.Add($"(Received {reward.Cinders} cinders.)");
            }
            if (reward.Item is { } itemId && GameData.Items.ContainsKey(itemId))
            {
                var count = Math.Max(1, reward.Count);
                State.GiveItem(itemId, count);
                var name = GameData.GetItem(itemId).Name;
                lines.Add(count > 1 ? $"(Received {name} x{count}.)" : $"(Received {name}.)");
            }
        }
        Dialogue.Say(lines, npc.Name);
        UpdateHud();
    }

    /// <summary>An NPC's dialogue pages, falling back through talk, text, default.</summary>
    private static List<string> Pages(NpcData npc, string fallback)
    {
        if (npc.HasTalk) return npc.Talk!;
        if (npc.Text is { } t) return new List<string> { t };
        return new List<string> { fallback };
    }

    /// <summary>
    /// Hands over an NPC's `give` payload. The legacy field is either a string
    /// item id or a { item, count } object, so both shapes are accepted.
    /// </summary>
    private string? GiveFromNpc(NpcData npc)
    {
        if (npc.Give is not { } give) return null;

        if (give.ValueKind == System.Text.Json.JsonValueKind.String)
        {
            var id = give.GetString()!;
            if (GameData.Items.ContainsKey(id))
            {
                State.GiveItem(id);
                return $"(Received {GameData.GetItem(id).Name}.)";
            }
        }
        else if (give.ValueKind == System.Text.Json.JsonValueKind.Object)
        {
            // Four salvage caches pay coin rather than an item — r1_stash,
            // qp_cache, rh_dock, vw_cache, 410 cinders between them. Only the
            // {item, count} shape was ever read, so GetProperty("item") threw,
            // a catch-all swallowed it into a warning, and the caller had
            // already burned the cache's `once` flag: the player opened four
            // empty boxes that then read as spent, in an economy that is tight
            // on purpose.
            if (give.TryGetProperty("cinders", out var coin) && coin.TryGetInt32(out var amount))
            {
                State.Cinders += amount;
                return $"(Found {amount} cinders.)";
            }

            if (give.TryGetProperty("item", out var named) && named.GetString() is { } id
                && GameData.Items.ContainsKey(id))
            {
                var count = give.TryGetProperty("count", out var c) && c.TryGetInt32(out var n) ? n : 1;
                State.GiveItem(id, count);
                var name = GameData.GetItem(id).Name;
                return count > 1 ? $"(Received {name} x{count}.)" : $"(Received {name}.)";
            }
        }

        // Loud, and no longer a catch-all: swallowing the exception is what let
        // four dead caches sit in the game unnoticed.
        GD.PushWarning($"npc '{npc.Id}' has a give payload nothing can deliver: {give}");
        return null;
    }

    private void InteractTrainer(NpcData npc)
    {
        if (npc.TrainerFlag is { } flag && State.Flag(flag))
        {
            Dialogue.Say(npc.AfterText ?? $"{npc.DisplayName}: Good match. The road ahead is yours.",
                         npc.Name);
            return;
        }
        Dialogue.Say(npc.IntroText ?? $"{npc.DisplayName}: Let's see what you have.", npc.Name,
            () => EmitSignal(SignalName.TrainerBattle, npc.Id));
    }

    // ---- arrival events --------------------------------------------------

    private void OnEnterCell()
    {
        SyncStateToPosition();
        State.StepFieldEffects();
        UpdateHud();
        if (_encounterCooldown > 0) _encounterCooldown--;

        foreach (var warp in _map.Warps)
        {
            if (warp.X != _playerCell.X || warp.Y != _playerCell.Y) continue;
            if (warp.RequireFlag is { } need && !State.Flag(need))
            {
                Core.AudioEngine.Play("deny");
                if (warp.LockedMsg is { } msg) Dialogue.Say(msg);
                return;
            }
            Core.AudioEngine.Play("warp");
            LoadMap(warp.To, warp.Tx, warp.Ty, warp.Facing);
            return;
        }

        foreach (var trigger in _map.Triggers)
        {
            if (trigger.X != _playerCell.X || trigger.Y != _playerCell.Y) continue;
            if (trigger.Once is { } flag && !State.SetFlag(flag)) continue;
            if (trigger.Run is { } beat) { _story.Run(beat); return; }
        }

        if (TrySpotTrainer()) return;

        RollEncounter();
    }

    /// <summary>
    /// Starts the approach of the first unbeaten trainer whose line of sight
    /// the player just walked into. Walls, water and anyone standing in the way
    /// cut the line short, so a trainer only ever sees down an open lane.
    /// </summary>
    private bool TrySpotTrainer()
    {
        foreach (var npc in VisibleNpcs())
        {
            if (!npc.IsTrainer) continue;
            if (npc.TrainerFlag is { } flag && State.Flag(flag)) continue;

            var dir = Delta(npc.Facing);
            var at = new Vector2I(npc.X, npc.Y);
            var range = GameData.TrainerSight(npc.Id);

            for (var i = 1; i <= range; i++)
            {
                at += dir;
                if (GameData.IsSolid(_map, at.X, at.Y)) break;
                if (at == _playerCell)
                {
                    _spotter = npc;
                    _spotWalking = true;
                    _spotSteps = i - 1;
                    _spotElapsed = 0.0;
                    _spotFromCell = new Vector2I(npc.X, npc.Y);
                    _spotVisual = CellToWorld(_spotFromCell);
                    Core.AudioEngine.Play("encounter");
                    return true;
                }
                var cell = at;
                if (VisibleNpcs().Any(n => n.X == cell.X && n.Y == cell.Y)) break;
            }
        }
        return false;
    }

    /// <summary>Marker, then a walk up to one tile short of the player, then the fight.</summary>
    private void AdvanceSpot(double delta)
    {
        _spotElapsed += delta;
        if (_spotElapsed < AlertSeconds) return;

        var walked = (_spotElapsed - AlertSeconds) / StepSeconds;
        var whole = Math.Min(_spotSteps, (int)walked);
        var dir = Delta(_spotter!.Facing);
        _spotVisual = CellToWorld(_spotFromCell + dir * whole);

        if (whole < _spotSteps)
        {
            _spotVisual = _spotVisual.Lerp(CellToWorld(_spotFromCell + dir * (whole + 1)),
                                           (float)(walked - whole));
            return;
        }

        _spotWalking = false;
        InteractTrainer(_spotter);
    }

    private void RollEncounter()
    {
        if (_encounterCooldown > 0) return;

        // Out on the water the land table would be wrong in every entry, so a
        // map that has no surf table simply has nothing living in its water.
        var onWater = Surfing;
        var table = onWater ? GameData.WaterFor(_mapId)?.Surf : _map.Encounters;
        if (table is null || table.Table.Count == 0) return;
        if (!onWater && !GameData.TileDefFor(_map.TileAt(_playerCell.X, _playerCell.Y)).Encounter) return;

        // Gated until the story flag is set — in the lake-forest that is what
        // stops the player meeting wild Wyldkin before Elari teaches bonding.
        if (table.RequireFlag is { } required && !State.Flag(required)) return;
        if (State.LiveParty.Count == 0) return;   // nothing to fight with

        // Repels zero this out, lures raise it; both burn down per step in
        // OnEnterCell. Read here rather than short-circuiting above so a lure
        // still respects a map with no encounter table.
        var rate = Math.Clamp(table.Rate * State.EncounterRateScale, 0.0, 1.0);
        if (rate <= 0.0 || _rng.NextDouble() >= rate) return;

        if (PickWeighted(table.Table) is { } entry) Encounter(entry);
    }

    private void Encounter(EncounterEntry entry)
    {
        var level = entry.MinLevel >= entry.MaxLevel
            ? entry.MinLevel
            : _rng.Next(entry.MinLevel, entry.MaxLevel + 1);

        // Difficulty shifts the whole band rather than only the ace, so Easy
        // stays easy deep into a route instead of only at its start.
        level = Math.Clamp(level + Core.Settings.Current.DifficultyOffset, 2, 100);

        State.Seen.Add(entry.SpeciesId);
        _encounterCooldown = 3;
        Core.AudioEngine.Play("encounter");
        EmitSignal(SignalName.WildEncounter, entry.SpeciesId, level);
    }

    private EncounterEntry? PickWeighted(List<EncounterEntry> entries)
    {
        var total = entries.Sum(e => Math.Max(0, e.Weight));
        if (total <= 0) return entries.FirstOrDefault();
        var roll = _rng.Next(0, total);
        foreach (var e in entries)
        {
            roll -= Math.Max(0, e.Weight);
            if (roll < 0) return e;
        }
        return entries[^1];
    }

    /// <summary>A story-scripted wild battle (the bonding tutorial, set-pieces).</summary>
    public void StartScriptedWild(string speciesId, int level, bool tutorial, string? onResolvedFlag = null)
    {
        State.Seen.Add(speciesId);
        if (onResolvedFlag is not null) State.SetFlag(onResolvedFlag);
        PendingTutorial = tutorial;
        EmitSignal(SignalName.WildEncounter, speciesId, level);
    }

    /// <summary>
    /// Whether the next wild battle is the bonding tutorial. Signals carry only
    /// Variants, so this rides alongside rather than as an argument; before it
    /// existed the flag was accepted by StartScriptedWild and dropped, leaving
    /// the tutorial battle losable at a point where the player has one Wyldkin.
    /// </summary>
    public bool PendingTutorial { get; private set; }

    /// <summary>A battle a story beat starts, with its own team and follow-up.</summary>
    public sealed class StoryBattle
    {
        public List<Wyldkin> Foes { get; init; } = new();
        public string TrainerName { get; init; } = "";
        public int Reward { get; init; }
        public string? IntroText { get; init; }

        /// <summary>Two out per side. No beat sets this yet; the path exists so
        /// one can, without touching the generated map data.</summary>
        public bool Double { get; init; }

        /// <summary>
        /// Restoratives this trainer will spend on a hurt Wyldkin, one a round,
        /// at the cost of its attack that round.
        ///
        /// This is the mechanic that separates an Elder from a roadside
        /// trainer, the way a gym leader's Hyper Potions do: measured on a real
        /// fixture, an unstocked boss dies in 5.12 turns and the player wins
        /// 98.3%, two Greater Salves takes it to 8.87 turns and 40%, and four
        /// is a wall at 5%. Empty by default, so a beat that says nothing
        /// fights exactly as it did before.
        /// </summary>
        public Battle.FoeBag Items { get; init; } = new();

        /// <summary>Runs only on a win — this is where sigils and flags are granted.</summary>
        public Action? OnWin { get; init; }

        /// <summary>Runs after either outcome, for the follow-up dialogue.</summary>
        public Action? OnEnd { get; init; }
    }

    /// <summary>The story battle awaiting pickup by GameRoot.</summary>
    public StoryBattle? PendingStoryBattle { get; private set; }

    [Signal] public delegate void StoryBattleRequestedEventHandler();

    /// <summary>
    /// Starts a battle defined by a story beat rather than by map data. The
    /// three Act 1 progression gates (leaveEmberreach, sigil1, sigil2) are all
    /// granted by these, so without this path the game cannot be finished.
    /// </summary>
    public void StartStoryBattle(StoryBattle battle)
    {
        void Begin()
        {
            PendingStoryBattle = battle;
            EmitSignal(SignalName.StoryBattleRequested);
        }

        if (battle.IntroText is { Length: > 0 } intro) Dialogue.Say(intro, onDone: Begin);
        else Begin();
    }

    public void ClearPendingStoryBattle() => PendingStoryBattle = null;

    /// <summary>Opens a shop by id, for story beats that run one directly.</summary>
    public void OpenShopById(string shopId)
    {
        if (GameData.FindShop(shopId) is not { } shop)
        {
            GD.PushError($"story: unknown shop '{shopId}'");
            return;
        }
        OpenMenu(new UI.ShopScreen { State = State, Shop = shop });
    }

    /// <summary>Offers a quest from a story beat rather than from an NPC record.</summary>
    public void OfferQuestById(string questId, string speaker) =>
        OfferQuest(new NpcData { Id = questId, Name = speaker }, questId);

    // The surface Playthrough drives the overworld through, and the whole of
    // it. Kept deliberately small and read-only apart from Face/Act: the
    // harness is meant to play the game the player's way, through WalkOnto and
    // an interact press, not to reach in and set state the player cannot.

    /// <summary>Where the player is standing.</summary>
    internal Vector2I PlayerCell => _playerCell;

    /// <summary>The map they are standing on.</summary>
    internal string CurrentMapId => _mapId;

    internal MapData CurrentMap => _map;

    /// <summary>True while dialogue, a menu or a spotting trainer owns input.</summary>
    internal bool IsBusy => Busy;

    /// <summary>NPCs currently on the map and not gated away by a flag.</summary>
    internal IEnumerable<NpcData> NpcsHere => VisibleNpcs();

    /// <summary>Turns on the spot, so the next <see cref="Act"/> faces a target.</summary>
    internal void Face(string direction) => _facing = direction;

    /// <summary>One confirm press on the overworld: talk, read, or cast.</summary>
    internal void Act() => Interact();

    /// <summary>The screen that is up — a shop, the bag, the map — and is
    /// holding input, or null. Talking to a shopkeeper opens one, so a harness
    /// that only knows how to turn dialogue pages will sit in front of it
    /// forever; it also has to know WHICH screen it is, because a shop is
    /// worth standing at and spending Cinders in rather than backing out
    /// of.</summary>
    internal UI.MenuScreen? OpenScreen => _menu;

    /// <summary>Backs out of whatever screen is up, as cancel would.</summary>
    internal void CloseMenu() => _menu?.Dismiss();

    public void ShowCredits() => EmitSignal(SignalName.CreditsRequested);

    /// <summary>
    /// Puts the player on a cell as though they had just stepped onto it,
    /// arrival events and all. The shot harness needs this because the two
    /// things most worth looking at — a trainer's line of sight and riding the
    /// water — only ever happen on arrival, never at a map's spawn.
    /// </summary>
    public void WalkOnto(int x, int y)
    {
        _playerCell = new Vector2I(x, y);
        _playerVisual = CellToWorld(_playerCell);
        _camera.Position = _playerVisual;
        _camera.ResetSmoothing();
        _encounterCooldown = 0;
        OnEnterCell();
    }

    /// <summary>Re-reads position from state and refreshes, after a battle.</summary>
    /// <summary>
    /// Starts the current map's theme. A map with an encounter table is
    /// wilderness and a map without one is a settlement or interior, so the
    /// theme follows from the data instead of a per-map list that would drift
    /// as maps are added.
    ///
    /// Public because returning from a battle has to put it back, and the
    /// battle does not know which map it was interrupting.
    /// </summary>
    public void PlayMapMusic() =>
        Core.AudioEngine.PlayMusic(_map.Encounters is not null ? "route" : "town");

    public void ResumeFromState()
    {
        // The trainer returns to its post while the battle covers the screen.
        _spotter = null;
        _encounterCooldown = 3;
        UpdateHud();
        _entityLayer.QueueRedraw();
    }

    // ---- rendering -------------------------------------------------------

    /// <summary>
    /// The inclusive tile range on screen, with a one-tile margin so a light
    /// cast from just off-screen still reaches into view.
    ///
    /// GetScreenCenterPosition, not Position: Position is the unclamped
    /// target, so against a map edge — where the camera limits hold the view
    /// back — a range derived from it silently drops every row the camera was
    /// clamped away from. It also accounts for smoothing, so nothing pops in
    /// late while the camera is still catching up.
    /// </summary>
    private (int X0, int Y0, int X1, int Y1) VisibleTiles()
    {
        var centre = _camera.GetScreenCenterPosition();
        var view = GetViewport().GetVisibleRect().Size / 2f;

        return (
            Math.Max(0, (int)Math.Floor((centre.X - view.X) / TileSize) - 1),
            Math.Max(0, (int)Math.Floor((centre.Y - view.Y) / TileSize) - 1),
            Math.Min(_map.Width - 1, (int)Math.Ceiling((centre.X + view.X) / TileSize) + 1),
            Math.Min(_map.Height - 1, (int)Math.Ceiling((centre.Y + view.Y) / TileSize) + 1));
    }

    /// <summary>
    /// Every light value in <see cref="TileArt.Emissive"/> is tuned for the
    /// dense daylight case, so night is bought by scaling all of them together
    /// rather than by giving the night its own set to keep in step.
    /// </summary>
    private void DrawLights()
    {
        var (x0, y0, x1, y1) = VisibleTiles();
        var boost = _sky.LightBoost;

        for (var y = y0; y <= y1; y++)
        for (var x = x0; x <= x1; x++)
        {
            if (TileArt.Emissive(_map.TileAt(x, y), x, y, _time) is not { } light) continue;
            var centre = new Vector2(x * TileSize + TileSize / 2f, y * TileSize + TileSize / 2f);
            TileArt.Glow(_lightLayer, centre, new Color(light.Colour, light.Colour.A * boost), light.Radius);
        }

        foreach (var npc in VisibleNpcs())
        {
            if (npc.Kind is "creature" or "wild")
            {
                var breath = 0.82f + 0.18f * Mathf.Sin(_time * 2f + npc.X + npc.Y);
                UI.Ui.DrawCreatureGlow(_lightLayer, npc.SpeciesId ?? "", CreatureCentre(npc), breath);
                continue;
            }

            if (npc.Kind != "object" || npc.Sprite != "terminal") continue;
            var centre = new Vector2(npc.X * TileSize + TileSize / 2f, npc.Y * TileSize + 7);
            var pulse = 0.6f + 0.4f * Mathf.Sin(_time * 4f);
            TileArt.Glow(_lightLayer, centre, new Color(0.30f, 0.88f, 0.54f, 0.10f * pulse * boost), 13f);
        }
    }

    private void DrawTiles()
    {
        // Culling is not an optimisation here, it is what makes per-frame
        // animation affordable: a tile costs up to nine rects now, so drawing
        // a whole 40x30 map every frame would be ~10,000 of them for the
        // ~330 that are actually on screen.
        var (x0, y0, x1, y1) = VisibleTiles();

        for (var y = y0; y <= y1; y++)
        for (var x = x0; x <= x1; x++)
        {
            var ch = _map.TileAt(x, y);
            if (GameData.TileDefFor(ch).Kind == "void") continue;
            TileArt.Draw(_tileLayer, ch, new Vector2(x * TileSize, y * TileSize), x, y, _time);
        }

        if (_map.Dark)
        {
            var tint = _map.Tint is null ? new Color(0.02f, 0.03f, 0.09f, 0.62f) : ParseTint(_map.Tint);
            _tileLayer.DrawRect(new Rect2(0, 0, _map.Width * TileSize, _map.Height * TileSize), tint);
        }
    }

    /// <summary>Parses the legacy "rgba(r,g,b,a)" tint strings.</summary>
    internal static Color ParseTint(string css)
    {
        try
        {
            var open = css.IndexOf('(');
            var close = css.IndexOf(')');
            if (open < 0 || close <= open) return new Color(0, 0, 0, 0.5f);
            var parts = css[(open + 1)..close].Split(',');
            if (parts.Length < 3) return new Color(0, 0, 0, 0.5f);
            return new Color(
                float.Parse(parts[0].Trim()) / 255f,
                float.Parse(parts[1].Trim()) / 255f,
                float.Parse(parts[2].Trim()) / 255f,
                parts.Length > 3 ? float.Parse(parts[3].Trim()) : 1f);
        }
        catch (Exception)
        {
            return new Color(0, 0, 0, 0.5f);
        }
    }

    /// <summary>
    /// Everyone on the map, drawn back to front.
    ///
    /// Sorting by row is what lets a figure stand *behind* a tree or another
    /// villager. Without it draw order is whatever order the JSON happened to
    /// list, and characters punch through scenery that should occlude them.
    /// </summary>
    private void DrawEntities()
    {
        var actors = new List<(int Row, Action Draw)>();

        foreach (var npc in VisibleNpcs())
        {
            var each = npc;
            var row = ReferenceEquals(each, _spotter) ? (int)(_spotVisual.Y / TileSize) : each.Y;
            actors.Add((row, () => DrawNpc(each)));
        }

        actors.Add((_playerCell.Y, DrawPlayer));
        actors.Sort((a, b) => a.Row.CompareTo(b.Row));
        foreach (var actor in actors) actor.Draw();
    }

    private void DrawNpc(NpcData npc)
    {
        var spotting = ReferenceEquals(npc, _spotter);
        var corner = spotting
            ? _spotVisual - new Vector2(8, 8)
            : new Vector2(npc.X * TileSize, npc.Y * TileSize);

        if (npc.Kind == "object")
        {
            ActorArt.Prop(_entityLayer, corner, npc.Sprite, _time);
            return;
        }

        if (npc.Kind is "creature" or "wild")
        {
            // The rewrite has real art for all 100 species, so these two get
            // their actual sprite instead of the legacy procedural stand-in.
            if (UI.Ui.SpriteFor(npc.SpeciesId ?? "") is { } tex)
            {
                var size = tex.GetSize();
                TileArt.Shadow(_entityLayer, corner + new Vector2(8, 15), 6, 2, 0.24f);
                _entityLayer.DrawTextureRect(
                    tex, new Rect2(CreatureCentre(npc) - size / 2f, size), false);
            }
            return;
        }

        var stride = 0;
        if (spotting && _spotWalking && _spotElapsed > AlertSeconds)
            stride = (int)((_spotElapsed - AlertSeconds) / StepSeconds * 4) % 2 == 0 ? 1 : 2;

        ActorArt.Actor(_entityLayer, corner,
                       Hex(npc.Colors?.Hair, "#3a2a1a"),
                       Hex(npc.Colors?.Skin, "#e0b088"),
                       Hex(npc.Colors?.Body, "#8a5a3a"),
                       npc.Facing, stride);

        if (spotting)
        {
            if (_spotWalking) ActorArt.Alert(_entityLayer, corner, _spotElapsed);
            return;
        }

        // Trainers get a marker, so the player can tell a fight from a chat.
        if (npc.IsTrainer && !(npc.TrainerFlag is { } flag && State.Flag(flag)))
            _entityLayer.DrawRect(new Rect2(corner + new Vector2(6.5f, -4), new Vector2(3, 3)),
                                  new Color("#ffb24a"));
    }

    /// <summary>A creature NPC's sprite centre, bob included. Shared with the
    /// light pass so its glow rides the bob instead of sitting under it.</summary>
    private Vector2 CreatureCentre(NpcData npc) =>
        new(npc.X * TileSize + 8, npc.Y * TileSize + 8 + Mathf.Sin(_time * 3f));

    private void DrawPlayer()
    {
        // Rising through the middle of a stride, and alternating which leg
        // leads: together they read as walking rather than sliding.
        var progress = _stepping ? (float)(_stepElapsed / StepSeconds) : 0f;
        var bob = _stepping ? -Mathf.Abs(Mathf.Sin(progress * Mathf.Pi)) : 0f;
        var step = _stepping ? ((int)(progress * 4) % 2 == 0 ? 1 : 2) : 0;

        var hair = new Color("#2a2320");
        var skin = new Color("#e0b088");
        var body = new Color("#5a4a6a");

        // Mount and dismount with the stride rather than at the end of it, or
        // the float pops into existence once the player has already arrived.
        var afloat = _stepping
            ? GameData.IsWater(_map, _stepTargetCell.X, _stepTargetCell.Y)
            : Surfing;

        if (afloat)
        {
            ActorArt.Surf(_entityLayer, _playerVisual - new Vector2(8, 8),
                          hair, skin, body, _facing, _time);
            return;
        }

        ActorArt.Actor(_entityLayer,
                       _playerVisual - new Vector2(8, 8) + new Vector2(0, bob),
                       hair, skin, body, _facing, step);
    }

    private static Color Hex(string? value, string fallback) => new(value ?? fallback);
}
