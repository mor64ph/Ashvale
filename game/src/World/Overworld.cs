using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Ashvale.World;

/// <summary>How far an unbeaten trainer notices the player along its facing.</summary>
public sealed class TrainerSightData
{
    [JsonPropertyName("default")] public int Default { get; set; } = 4;
    [JsonPropertyName("byTrainer")] public Dictionary<string, int> ByTrainer { get; set; } = new();

    public int For(string npcId) => ByTrainer.TryGetValue(npcId, out var n) ? n : Default;
}

/// <summary>The two ways a map's water is fished or crossed. Either may be absent.</summary>
public sealed class WaterData
{
    [JsonPropertyName("fish")] public EncounterTable? Fish { get; set; }
    [JsonPropertyName("surf")] public EncounterTable? Surf { get; set; }
}

/// <summary>
/// Everything the overworld needs that the legacy build never had.
///
/// tools/port_data.js rewrites every other file in game/data from
/// legacy-web on each run, so none of this could live in them. It is loaded
/// from res://data/overworld.json, which the porter does not know about, and
/// <see cref="Core.GameData.Load"/> folds <see cref="Tools"/> into the item
/// table and <see cref="Placements"/> into the maps — from there on they are
/// ordinary items and ordinary map objects to the rest of the game.
/// </summary>
public sealed class OverworldData
{
    [JsonPropertyName("trainerSight")] public TrainerSightData TrainerSight { get; set; } = new();

    /// <summary>Rods and the drift harness, merged into the item table.</summary>
    [JsonPropertyName("tools")] public Dictionary<string, Core.ItemDef> Tools { get; set; } = new();

    /// <summary>Map objects appended to each named map, keyed by map id.</summary>
    [JsonPropertyName("placements")] public Dictionary<string, List<NpcData>> Placements { get; set; } = new();

    /// <summary>Water encounter tables, keyed by map id. Never the land tables.</summary>
    [JsonPropertyName("water")] public Dictionary<string, WaterData> Water { get; set; } = new();
}
