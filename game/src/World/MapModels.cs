using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Ashvale.World;

public sealed class TileDef
{
    [JsonPropertyName("kind")] public string Kind { get; set; } = "void";
    [JsonPropertyName("solid")] public bool Solid { get; set; }

    /// <summary>Standing here may roll a wild encounter.</summary>
    [JsonPropertyName("encounter")] public bool Encounter { get; set; }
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
}

public sealed class NpcColors
{
    [JsonPropertyName("hair")] public string? Hair { get; set; }
    [JsonPropertyName("body")] public string? Body { get; set; }
    [JsonPropertyName("skin")] public string? Skin { get; set; }
}

public sealed class NpcData
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("x")] public int X { get; set; }
    [JsonPropertyName("y")] public int Y { get; set; }
    [JsonPropertyName("facing")] public string Facing { get; set; } = "down";
    [JsonPropertyName("kind")] public string Kind { get; set; } = "human";
    [JsonPropertyName("name")] public string? Name { get; set; }
    [JsonPropertyName("colors")] public NpcColors? Colors { get; set; }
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
}

public sealed class EncounterEntry
{
    /// <summary>Species id.</summary>
    [JsonPropertyName("s")] public string SpeciesId { get; set; } = "";

    [JsonPropertyName("min")] public int MinLevel { get; set; } = 1;
    [JsonPropertyName("max")] public int MaxLevel { get; set; } = 1;

    /// <summary>Relative weight within the table.</summary>
    [JsonPropertyName("w")] public int Weight { get; set; } = 1;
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

    /// <summary>Whether the overworld HUD is shown. Prologue hides it.</summary>
    [JsonPropertyName("hud")] public bool? Hud { get; set; }

    [JsonIgnore] public int Height => Tiles.Count;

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
