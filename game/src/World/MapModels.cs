using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Ashvale.World;

public sealed class TileDef
{
    [JsonPropertyName("kind")] public string Kind { get; set; } = "void";
    [JsonPropertyName("solid")] public bool Solid { get; set; }

    /// <summary>Standing here may roll a wild encounter.</summary>
    [JsonPropertyName("encounter")] public bool Encounter { get; set; }

    /// <summary>Ground that only ever occurs under a roof. See <see cref="MapData.OpenSky"/>.</summary>
    [JsonPropertyName("indoor")] public bool Indoor { get; set; }
}

public sealed class SpawnPoint
{
    [JsonPropertyName("x")] public int X { get; set; }
    [JsonPropertyName("y")] public int Y { get; set; }
    [JsonPropertyName("facing")] public string Facing { get; set; } = "down";
}

public sealed class Warp
{
    [JsonPropertyName("x")] public int X { get; set; }
    [JsonPropertyName("y")] public int Y { get; set; }

    /// <summary>Destination map id.</summary>
    [JsonPropertyName("to")] public string To { get; set; } = "";

    [JsonPropertyName("tx")] public int Tx { get; set; }
    [JsonPropertyName("ty")] public int Ty { get; set; }
    [JsonPropertyName("facing")] public string? Facing { get; set; }

    /// <summary>Warp is barred until this story flag is set.</summary>
    [JsonPropertyName("requireFlag")] public string? RequireFlag { get; set; }

    /// <summary>Shown when the player tries a barred warp.</summary>
    [JsonPropertyName("lockedMsg")] public string? LockedMsg { get; set; }
}

/// <summary>One term of a visibility gate.</summary>
public sealed class FlagTerm
{
    [JsonPropertyName("flag")] public string Flag { get; set; } = "";
    [JsonPropertyName("negate")] public bool Negate { get; set; }
}

/// <summary>
/// A declarative visibility gate, ported from the legacy live visibleIf()
/// closures. Conjunction only — the porter fails on `||` rather than
/// mis-modelling it.
/// </summary>
public sealed class FlagGate
{
    [JsonPropertyName("allOf")] public List<FlagTerm> AllOf { get; set; } = new();
}

public sealed class NpcColors
{
    [JsonPropertyName("hair")] public string? Hair { get; set; }
    [JsonPropertyName("body")] public string? Body { get; set; }
    [JsonPropertyName("skin")] public string? Skin { get; set; }
}

/// <summary>
/// What talking to an NPC does, when the legacy data expressed it as a live
/// function rather than a list of lines. The porter classifies all 29 of them
/// into these four kinds; see portNpcTalk in tools/port_data.js.
/// </summary>
public sealed class TalkAction
{
    /// <summary>"beat" | "quest" | "shop" | "heal".</summary>
    [JsonPropertyName("kind")] public string Kind { get; set; } = "";

    /// <summary>Named story beat, for kind "beat". See StoryBeats.Run().</summary>
    [JsonPropertyName("beat")] public string? Beat { get; set; }

    /// <summary>Which of several speakers share one beat, e.g. villager2.</summary>
    [JsonPropertyName("arg")] public string? Arg { get; set; }

    [JsonPropertyName("quest")] public string? Quest { get; set; }

    [JsonPropertyName("shop")] public string? Shop { get; set; }
    [JsonPropertyName("speaker")] public string? Speaker { get; set; }
    [JsonPropertyName("line")] public string? Line { get; set; }

    /// <summary>Said by a healer when the party needs no healing.</summary>
    [JsonPropertyName("restedText")] public string? RestedText { get; set; }

    /// <summary>Said while healing.</summary>
    [JsonPropertyName("pages")] public List<string>? Pages { get; set; }
}

/// <summary>One member of a trainer's team.</summary>
public sealed class TeamEntry
{
    [JsonPropertyName("s")] public string SpeciesId { get; set; } = "";
    [JsonPropertyName("lvl")] public int Level { get; set; } = 5;

    /// <summary>Ace: gets the level bump rather than the penalty when scaled.</summary>
    [JsonPropertyName("boss")] public bool Boss { get; set; }
}

/// <summary>
/// A map object. "NPC" is a misnomer inherited from the legacy data — the same
/// shape covers people, signs-as-objects, lootable props, wild set-pieces and
/// trainers, discriminated by <see cref="Kind"/>.
/// </summary>
public sealed class NpcData
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("x")] public int X { get; set; }
    [JsonPropertyName("y")] public int Y { get; set; }
    [JsonPropertyName("facing")] public string Facing { get; set; } = "down";
    [JsonPropertyName("kind")] public string Kind { get; set; } = "human";
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("colors")] public NpcColors? Colors { get; set; }
    [JsonPropertyName("sprite")] public string? Sprite { get; set; }

    // ---- conversation ---------------------------------------------------

    /// <summary>
    /// Repeatable dialogue, spoken every time. Always a LIST of pages in the
    /// legacy data even when there is only one — modelling it as a string
    /// throws at load time on the 22 NPCs that use it.
    /// </summary>
    [JsonPropertyName("talk")] public List<string>? Talk { get; set; }

    [JsonIgnore] public bool HasTalk => Talk is { Count: > 0 };

    /// <summary>
    /// Set instead of <see cref="Talk"/> where the legacy dialogue was a live
    /// function. Without this the 29 NPCs that used one — Maren, every quest
    /// giver, all four shops, all four healers — ported inert.
    /// </summary>
    [JsonPropertyName("talkAction")] public TalkAction? TalkAction { get; set; }

    /// <summary>One-shot text, or a prop's description.</summary>
    [JsonPropertyName("text")] public string? Text { get; set; }

    /// <summary>Flag set after a one-shot fires; also suppresses a repeat.</summary>
    [JsonPropertyName("once")] public string? Once { get; set; }

    /// <summary>Item id handed over the first time, with an optional count.</summary>
    [JsonPropertyName("give")] public JsonElement? Give { get; set; }

    /// <summary>Shown once <see cref="Once"/> has already fired.</summary>
    [JsonPropertyName("emptyText")] public string? EmptyText { get; set; }

    // ---- wild set-piece --------------------------------------------------

    [JsonPropertyName("species")] public string? SpeciesId { get; set; }
    [JsonPropertyName("level")] public int? Level { get; set; }

    /// <summary>Set once this scripted wild encounter is resolved.</summary>
    [JsonPropertyName("wildFlag")] public string? WildFlag { get; set; }

    // ---- trainer ---------------------------------------------------------

    [JsonPropertyName("team")] public List<TeamEntry>? Team { get; set; }
    [JsonPropertyName("reward")] public int Reward { get; set; }
    [JsonPropertyName("trainerFlag")] public string? TrainerFlag { get; set; }
    [JsonPropertyName("introText")] public string? IntroText { get; set; }
    [JsonPropertyName("afterText")] public string? AfterText { get; set; }

    /// <summary>
    /// Scale the team to the party's average level, so a rematch or a late
    /// first visit stays relevant instead of trivial.
    /// </summary>
    [JsonPropertyName("scale")] public bool Scale { get; set; }

    /// <summary>Only present in the world while this gate holds.</summary>
    [JsonPropertyName("visibleIf")] public FlagGate? VisibleIf { get; set; }

    [JsonIgnore] public bool IsTrainer => Team is { Count: > 0 };
    [JsonIgnore] public bool IsWildSetPiece => SpeciesId is not null;
    [JsonIgnore] public string DisplayName => Name ?? Id;
}

public sealed class SignData
{
    [JsonPropertyName("x")] public int X { get; set; }
    [JsonPropertyName("y")] public int Y { get; set; }
    [JsonPropertyName("text")] public string Text { get; set; } = "";
}

public sealed class TriggerData
{
    [JsonPropertyName("x")] public int X { get; set; }
    [JsonPropertyName("y")] public int Y { get; set; }

    /// <summary>Flag set when this fires; also prevents it firing again.</summary>
    [JsonPropertyName("once")] public string? Once { get; set; }

    /// <summary>Named story beat to run. See StoryBeats.Run().</summary>
    [JsonPropertyName("run")] public string? Run { get; set; }
}

public sealed class EncounterEntry
{
    /// <summary>Species id.</summary>
    [JsonPropertyName("s")] public string SpeciesId { get; set; } = "";

    [JsonPropertyName("min")] public int MinLevel { get; set; } = 1;
    [JsonPropertyName("max")] public int MaxLevel { get; set; } = 1;

    /// <summary>Relative weight within the table.</summary>
    [JsonPropertyName("w")] public int Weight { get; set; } = 1;

    /// <summary>Lowest rod tier that can hook this. 0 for anything not fished.</summary>
    [JsonPropertyName("tier")] public int Tier { get; set; }
}

public sealed class EncounterTable
{
    /// <summary>Encounters are suppressed until this story flag is set.</summary>
    [JsonPropertyName("requireFlag")] public string? RequireFlag { get; set; }

    /// <summary>Per-step probability on an encounter tile.</summary>
    [JsonPropertyName("rate")] public double Rate { get; set; }

    [JsonPropertyName("table")] public List<EncounterEntry> Table { get; set; } = new();

    [JsonIgnore] public int TotalWeight
    {
        get
        {
            var total = 0;
            foreach (var e in Table) total += e.Weight > 0 ? e.Weight : 0;
            return total;
        }
    }
}

/// <summary>One place on the basin diagram. Col/row are chart cells, not tiles.</summary>
public sealed class WorldMapNode
{
    [JsonPropertyName("col")] public int Col { get; set; }
    [JsonPropertyName("row")] public int Row { get; set; }
    [JsonPropertyName("short")] public string Short { get; set; } = "";

    /// <summary>"city" | "town" | "wild". Only the first two can be travelled to.</summary>
    [JsonPropertyName("kind")] public string Kind { get; set; } = "wild";
}

/// <summary>
/// The basin as the player understands it: eleven places, the roads between
/// them, and a table putting every other map at one of them. Drives the map
/// screen and fast travel.
/// </summary>
public sealed class WorldMapData
{
    [JsonPropertyName("nodes")] public Dictionary<string, WorldMapNode> Nodes { get; set; } = new();
    [JsonPropertyName("edges")] public List<List<string>> Edges { get; set; } = new();

    /// <summary>Which node a map that is not itself a node belongs to.</summary>
    [JsonPropertyName("locate")] public Dictionary<string, string> Locate { get; set; } = new();

    /// <summary>Maps that are a route between settlements rather than a place.</summary>
    [JsonPropertyName("roads")] public Dictionary<string, int> Roads { get; set; } = new();

    /// <summary>Set by WorldScene.LoadMap on arrival; gates fast travel.</summary>
    public static string EnteredFlag(string mapId) => "entered_" + mapId;

    public string? NodeFor(string mapId) =>
        Nodes.ContainsKey(mapId) ? mapId : Locate.GetValueOrDefault(mapId);

    public bool IsSettlement(string nodeId) =>
        Nodes.TryGetValue(nodeId, out var n) && n.Kind is "city" or "town";

    /// <summary>
    /// Whether the player can set off from this map at all. Standing in a
    /// settlement or on a road, yes; inside a forge, an archive or a vault, no
    /// — an interior is somebody's room, usually mid-errand, and vanishing out
    /// of one is how a scripted scene gets stranded.
    /// </summary>
    public bool CanDepart(string mapId) => Nodes.ContainsKey(mapId) || Roads.ContainsKey(mapId);

    public IEnumerable<string> Neighbours(string nodeId)
    {
        foreach (var e in Edges)
        {
            if (e.Count < 2) continue;
            if (e[0] == nodeId) yield return e[1];
            else if (e[1] == nodeId) yield return e[0];
        }
    }

    /// <summary>
    /// Where a wipe puts the player: the settlement they are standing in, or
    /// the closest visited one along the roads. Fainting happens in the wild,
    /// so the walk is the ordinary case rather than the fallback.
    /// </summary>
    public string? NearestSettlement(string mapId, Func<string, bool> visited)
    {
        if (NodeFor(mapId) is not { } from) return null;

        var seen = new HashSet<string> { from };
        var queue = new Queue<string>();
        queue.Enqueue(from);
        while (queue.Count > 0)
        {
            var at = queue.Dequeue();
            if (IsSettlement(at) && visited(at)) return at;
            foreach (var next in Neighbours(at))
                if (seen.Add(next)) queue.Enqueue(next);
        }
        return null;
    }
}

public sealed class MapData
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";

    /// <summary>Row strings, one character per tile. Rows may differ in length.</summary>
    [JsonPropertyName("tiles")] public List<string> Tiles { get; set; } = new();

    [JsonPropertyName("spawn")] public SpawnPoint? Spawn { get; set; }
    [JsonPropertyName("npcs")] public List<NpcData> Npcs { get; set; } = new();
    [JsonPropertyName("warps")] public List<Warp> Warps { get; set; } = new();
    [JsonPropertyName("signs")] public List<SignData> Signs { get; set; } = new();
    [JsonPropertyName("triggers")] public List<TriggerData> Triggers { get; set; } = new();
    [JsonPropertyName("encounters")] public EncounterTable? Encounters { get; set; }

    [JsonPropertyName("ambient")] public string? Ambient { get; set; }

    /// <summary>Interior/night map: renders under a tint.</summary>
    [JsonPropertyName("dark")] public bool Dark { get; set; }

    [JsonPropertyName("tint")] public string? Tint { get; set; }

    /// <summary>Named story beat fired on entering this map.</summary>
    [JsonPropertyName("onEnter")] public string? OnEnter { get; set; }

    /// <summary>Whether the overworld HUD is shown. Prologue hides it.</summary>
    [JsonPropertyName("hud")] public bool? Hud { get; set; }

    [JsonIgnore] public int Height => Tiles.Count;

    private bool? _openSky;

    /// <summary>
    /// Whether the sky reaches this map, which is what the day/night cycle
    /// and the weather key off.
    ///
    /// Derived from the tiles, not listed: a map is roofed when every walkable
    /// tile on it is indoor ground. The encounter table — the signal the music
    /// and the old always-on ash use — answers "can a wild Wyldkin be met
    /// here", and by it Emberreach, Cinderhearth, Voltspire, Tidereach and six
    /// other open-air settlements are interiors. Right for music, wrong for a
    /// sky.
    ///
    /// A map that authors its own <c>dark</c> tint opts out: the prologue's
    /// night forest is art direction, not a time of day, and putting it on the
    /// clock would light it at noon.
    /// </summary>
    [JsonIgnore]
    public bool OpenSky => _openSky ??= !Dark && HasOpenGround();

    private bool HasOpenGround()
    {
        foreach (var row in Tiles)
            foreach (var ch in row)
            {
                var def = Core.GameData.TileDefFor(ch);
                if (!def.Solid && !def.Indoor) return true;
            }
        return false;
    }

    [JsonIgnore]
    public int Width
    {
        get
        {
            var w = 0;
            foreach (var row in Tiles) if (row.Length > w) w = row.Length;
            return w;
        }
    }

    /// <summary>
    /// Tile character at a cell. Out-of-bounds and short rows both return
    /// ' ' (void, solid), so the player can never walk off a ragged edge.
    /// </summary>
    public char TileAt(int x, int y)
    {
        if (y < 0 || y >= Tiles.Count) return ' ';
        var row = Tiles[y];
        if (x < 0 || x >= row.Length) return ' ';
        return row[x];
    }
}
