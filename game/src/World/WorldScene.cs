using System;
using System.Collections.Generic;
using Godot;
using Ashvale.Core;
using Ashvale.Battle;

namespace Ashvale.World;

/// <summary>
/// The playable overworld: grid movement, collision, warps and wild encounters,
/// driven entirely by the ported legacy map data.
///
/// Tiles are drawn as flat colour blocks keyed by tile kind. That is deliberate
/// placeholder art, not a design choice — the creature art pipeline
/// (tools/sprite/) is the one being built out first, and the world tileset is
/// still to come. Using kind-keyed colours means the maps are fully playable and
/// readable now, and swapping in real tiles later touches only
/// <see cref="TileColour"/> and the draw call.
///
/// Movement is tile-at-a-time with a fixed step duration and a one-slot input
/// buffer, which is what makes grid RPG movement feel responsive rather than
/// stodgy: pressing the next direction slightly early still registers.
/// </summary>
public partial class WorldScene : Node2D
{
    public const int TileSize = 16;
    private const double StepSeconds = 0.14;

    [Export] public string StartMapId { get; set; } = "emberreach";

    private MapData _map = null!;
    private string _mapId = "";

    private Node2D _tileLayer = null!;
    private Node2D _entityLayer = null!;
    private Camera2D _camera = null!;
    private CanvasLayer _hud = null!;
    private Label _hudLabel = null!;

    private Vector2I _playerCell;
    private Vector2 _playerVisual;
    private string _facing = "down";

    private bool _stepping;
    private double _stepElapsed;
    private Vector2 _stepFrom, _stepTo;
    private Vector2I _stepTargetCell;

    private string? _bufferedDirection;
    private readonly IRandom _rng = new SystemRandom();

    /// <summary>Story flags. Encounter gating reads these.</summary>
    private readonly HashSet<string> _flags = new();

    public override void _Ready()
    {
        GameData.Load();

        _tileLayer = new Node2D { Name = "Tiles" };
        AddChild(_tileLayer);
        _tileLayer.Draw += DrawTiles;

        _entityLayer = new Node2D { Name = "Entities", ZIndex = 5 };
        AddChild(_entityLayer);
        _entityLayer.Draw += DrawEntities;

        _camera = new Camera2D
        {
            Name = "Camera",
            PositionSmoothingEnabled = true,
            PositionSmoothingSpeed = 8f,
        };
        AddChild(_camera);

        BuildHud();

        // The prologue deliberately hides the HUD and runs dark; starting there
        // by default would make this harness look broken rather than atmospheric.
        LoadMap(GameData.Maps.ContainsKey(StartMapId) ? StartMapId : "emberreach");
    }

    private void BuildHud()
    {
        _hud = new CanvasLayer { Name = "Hud", Layer = 5 };
        AddChild(_hud);

        _hudLabel = new Label
        {
            Position = new Vector2(6, 4),
            Modulate = new Color(1, 1, 1, 0.85f),
        };
        _hudLabel.AddThemeFontSizeOverride("font_size", 10);
        _hud.AddChild(_hudLabel);
    }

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
        _camera.ResetSmoothing();   // else it slides in from the previous map
        _stepping = false;
        _bufferedDirection = null;

        _tileLayer.QueueRedraw();
        _entityLayer.QueueRedraw();
        UpdateHud();

        GD.Print($"[world] {mapId} \"{_map.Name}\" {_map.Width}x{_map.Height} " +
                 $"spawn=({_playerCell.X},{_playerCell.Y}) " +
                 $"encounters={(_map.Encounters is null ? "none" : $"rate {_map.Encounters.Rate:P0}")}");
    }

    /// <summary>
    /// Clamps the camera to the map so the player never sees past its edge.
    ///
    /// Where a map is smaller than the viewport the limits would invert, which
    /// Godot handles badly (it pins to the wrong corner). In that case the
    /// limits are centred on the map instead, so a small interior sits in the
    /// middle of the screen rather than jammed against a corner.
    /// </summary>
    private void ApplyCameraLimits()
    {
        var view = GetViewport().GetVisibleRect().Size;
        var mapW = _map.Width * TileSize;
        var mapH = _map.Height * TileSize;

        if (mapW >= view.X)
        {
            _camera.LimitLeft = 0;
            _camera.LimitRight = mapW;
        }
        else
        {
            var half = (int)((view.X - mapW) / 2f);
            _camera.LimitLeft = -half;
            _camera.LimitRight = mapW + half;
        }

        if (mapH >= view.Y)
        {
            _camera.LimitTop = 0;
            _camera.LimitBottom = mapH;
        }
        else
        {
            var half = (int)((view.Y - mapH) / 2f);
            _camera.LimitTop = -half;
            _camera.LimitBottom = mapH + half;
        }
    }

    private void UpdateHud()
    {
        var showHud = _map.Hud ?? true;
        _hud.Visible = showHud;
        if (!showHud) return;

        var tile = GameData.TileDefFor(_map.TileAt(_playerCell.X, _playerCell.Y));
        _hudLabel.Text = $"{_map.Name}   ({_playerCell.X},{_playerCell.Y}) {tile.Kind}";
    }

    private static Vector2 CellToWorld(Vector2I cell) =>
        new(cell.X * TileSize + TileSize / 2f, cell.Y * TileSize + TileSize / 2f);

    // ---- input and movement ---------------------------------------------

    public override void _Process(double delta)
    {
        if (_stepping)
        {
            _stepElapsed += delta;
            var t = Math.Min(1.0, _stepElapsed / StepSeconds);
            _playerVisual = _stepFrom.Lerp(_stepTo, (float)t);
            _camera.Position = _playerVisual;
            _entityLayer.QueueRedraw();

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

        if (GameData.IsSolid(_map, target.X, target.Y))
        {
            // Turning in place still counts as input, so the player can face a
            // sign or NPC without moving.
            _entityLayer.QueueRedraw();
            UpdateHud();
            return;
        }

        _stepping = true;
        _stepElapsed = 0.0;
        _stepFrom = _playerVisual;
        _stepTo = CellToWorld(target);
        _stepTargetCell = target;
    }

    /// <summary>Warps and encounters resolve on arrival, not on departure.</summary>
    private void OnEnterCell()
    {
        UpdateHud();

        foreach (var warp in _map.Warps)
        {
            if (warp.X != _playerCell.X || warp.Y != _playerCell.Y) continue;
            LoadMap(warp.To, warp.Tx, warp.Ty, warp.Facing);
            return;
        }

        foreach (var trigger in _map.Triggers)
        {
            if (trigger.X != _playerCell.X || trigger.Y != _playerCell.Y) continue;
            if (trigger.Once is { } flag)
            {
                if (_flags.Contains(flag)) continue;
                _flags.Add(flag);
                GD.Print($"[world] trigger fired: {flag}");
            }
        }

        RollEncounter();
    }

    private void RollEncounter()
    {
        var table = _map.Encounters;
        if (table is null || table.Table.Count == 0) return;

        if (!GameData.TileDefFor(_map.TileAt(_playerCell.X, _playerCell.Y)).Encounter) return;

        // Gated until the story flag is set — in the lake-forest that is what
        // stops the player meeting wild Wyldkin before Elari teaches bonding.
        if (table.RequireFlag is { } required && !_flags.Contains(required)) return;

        if (_rng.NextDouble() >= table.Rate) return;

        var entry = PickWeighted(table.Table);
        if (entry is null) return;

        var level = entry.MinLevel >= entry.MaxLevel
            ? entry.MinLevel
            : _rng.Next(entry.MinLevel, entry.MaxLevel + 1);

        var foe = Wyldkin.Create(entry.SpeciesId, level);
        GD.Print($"[world] wild encounter: {foe.DisplayName} Lv{foe.Level} " +
                 $"({string.Join("/", foe.Species.Types)}) hp={foe.MaxHp}");

        EmitSignal(SignalName.WildEncounter, entry.SpeciesId, level);
    }

    [Signal] public delegate void WildEncounterEventHandler(string speciesId, int level);

    private EncounterEntry? PickWeighted(List<EncounterEntry> entries)
    {
        var total = 0;
        foreach (var e in entries) total += Math.Max(0, e.Weight);
        if (total <= 0) return entries.Count > 0 ? entries[0] : null;

        var roll = _rng.Next(0, total);
        foreach (var e in entries)
        {
            roll -= Math.Max(0, e.Weight);
            if (roll < 0) return e;
        }
        return entries[^1];
    }

    // ---- rendering -------------------------------------------------------

    /// <summary>
    /// Placeholder tile colours keyed by kind. Replaced wholesale when the real
    /// tileset lands; kept in one place so that swap is a single edit.
    /// </summary>
    private static Color TileColour(string kind) => kind switch
    {
        "dirt" => new Color("#4a3a30"),
        "grass" => new Color("#3d5636"),
        "tallgrass" => new Color("#2f6b34"),
        "lush" => new Color("#356b3c"),
        "flowers" => new Color("#4a6b3a"),
        "path" => new Color("#6b5a46"),
        "cobble" => new Color("#5e5a56"),
        "sand" => new Color("#8a7a58"),
        "ash" => new Color("#57525a"),
        "scorch" => new Color("#3a2c2a"),
        "marsh" => new Color("#35503f"),
        "water" => new Color("#2d5a7a"),
        "bridge" => new Color("#6b543a"),
        "plank" => new Color("#6e5638"),
        "floor" => new Color("#4f4547"),
        "metalfloor" => new Color("#4a4e54"),
        "glow" => new Color("#7a6a4a"),
        "tree" => new Color("#25381f"),
        "wall" => new Color("#3a3438"),
        "house" => new Color("#5a4038"),
        "roof" => new Color("#7a3f34"),
        "rock" => new Color("#55504a"),
        "fence" => new Color("#4a3c2e"),
        "statue" => new Color("#6a6560"),
        "sign" => new Color("#7a6242"),
        "well" => new Color("#4a4a52"),
        "door" => new Color("#8a6a3a"),
        "counter" => new Color("#6a4e34"),
        "machine" => new Color("#44484e"),
        _ => new Color("#14101a"),
    };

    private void DrawTiles()
    {
        for (var y = 0; y < _map.Height; y++)
        for (var x = 0; x < _map.Width; x++)
        {
            var ch = _map.TileAt(x, y);
            var def = GameData.TileDefFor(ch);
            if (def.Kind == "void") continue;

            var rect = new Rect2(x * TileSize, y * TileSize, TileSize, TileSize);
            _tileLayer.DrawRect(rect, TileColour(def.Kind));

            // Encounter tiles get a visible texture hint so tall grass reads as
            // risky at a glance, the way the legacy build shaded it.
            if (def.Encounter)
            {
                var inner = new Rect2(rect.Position + new Vector2(3, 5), new Vector2(TileSize - 6, 2));
                _tileLayer.DrawRect(inner, TileColour(def.Kind).Lightened(0.22f));
            }
        }

        if (_map.Dark)
        {
            var tint = _map.Tint is null ? new Color(0.02f, 0.03f, 0.09f, 0.62f) : ParseTint(_map.Tint);
            _tileLayer.DrawRect(new Rect2(0, 0, _map.Width * TileSize, _map.Height * TileSize), tint);
        }
    }

    /// <summary>Parses the legacy "rgba(r,g,b,a)" tint strings.</summary>
    private static Color ParseTint(string css)
    {
        try
        {
            var open = css.IndexOf('(');
            var close = css.IndexOf(')');
            if (open < 0 || close <= open) return new Color(0, 0, 0, 0.5f);
            var parts = css[(open + 1)..close].Split(',');
            if (parts.Length < 3) return new Color(0, 0, 0, 0.5f);
            var r = float.Parse(parts[0].Trim()) / 255f;
            var g = float.Parse(parts[1].Trim()) / 255f;
            var b = float.Parse(parts[2].Trim()) / 255f;
            var a = parts.Length > 3 ? float.Parse(parts[3].Trim()) : 1f;
            return new Color(r, g, b, a);
        }
        catch (Exception)
        {
            return new Color(0, 0, 0, 0.5f);
        }
    }

    private void DrawEntities()
    {
        foreach (var npc in _map.Npcs)
        {
            var body = npc.Colors?.Body is { } hex ? new Color(hex) : new Color("#7a4a2a");
            var at = CellToWorld(new Vector2I(npc.X, npc.Y));
            _entityLayer.DrawRect(new Rect2(at - new Vector2(4, 6), new Vector2(8, 12)), body);
            if (npc.Colors?.Skin is { } skin)
                _entityLayer.DrawRect(new Rect2(at - new Vector2(3, 7), new Vector2(6, 4)), new Color(skin));
        }

        // Player, with a facing pip so direction is readable.
        _entityLayer.DrawRect(new Rect2(_playerVisual - new Vector2(4, 7), new Vector2(8, 13)), new Color("#d0502a"));
        _entityLayer.DrawRect(new Rect2(_playerVisual - new Vector2(3, 8), new Vector2(6, 4)), new Color("#d8a878"));

        var pip = _facing switch
        {
            "up" => new Vector2(0, -9),
            "down" => new Vector2(0, 6),
            "left" => new Vector2(-5, -1),
            _ => new Vector2(5, -1),
        };
        _entityLayer.DrawRect(new Rect2(_playerVisual + pip - new Vector2(1.5f, 1.5f), new Vector2(3, 3)),
                              new Color("#ffb24a"));
    }
}
