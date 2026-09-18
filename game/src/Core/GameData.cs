using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;

namespace Ashvale.Core;

/// <summary>
/// Loads and owns every static data table, ported from the legacy vanilla-JS
/// build by tools/port_data.js into res://data/*.json.
///
/// Read through Godot's FileAccess rather than System.IO: in an exported build
/// the JSON lives inside the .pck and is not a real file on disk.
/// </summary>
public static class GameData
{
    public static IReadOnlyDictionary<string, Species> Species { get; private set; } = new Dictionary<string, Species>();
    public static IReadOnlyDictionary<string, Move> Moves { get; private set; } = new Dictionary<string, Move>();
    public static IReadOnlyDictionary<string, ItemDef> Items { get; private set; } = new Dictionary<string, ItemDef>();
    public static IReadOnlyDictionary<string, Quest> Quests { get; private set; } = new Dictionary<string, Quest>();
    public static IReadOnlyDictionary<string, ShopDef> Shops { get; private set; } = new Dictionary<string, ShopDef>();
    public static TypeTable Types { get; private set; } = new();

    public static IReadOnlyDictionary<string, World.MapData> Maps { get; private set; } = new Dictionary<string, World.MapData>();
    public static IReadOnlyDictionary<string, World.TileDef> TileDefs { get; private set; } = new Dictionary<string, World.TileDef>();
    public static World.WorldMapData WorldMap { get; private set; } = new();

    public static bool IsLoaded { get; private set; }

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    public static void Load()
    {
        if (IsLoaded) return;

        Types = Read<TypeTable>("res://data/types.json");
        Moves = Read<Dictionary<string, Move>>("res://data/moves.json");
        Species = Read<Dictionary<string, Species>>("res://data/species.json");
        Items = Read<Dictionary<string, ItemDef>>("res://data/items.json");
        Quests = Read<Dictionary<string, Quest>>("res://data/quests.json");
        Shops = Read<Dictionary<string, ShopDef>>("res://data/shops.json");
        Maps = Read<Dictionary<string, World.MapData>>("res://data/maps.json");
        TileDefs = Read<Dictionary<string, World.TileDef>>("res://data/tiledefs.json");
        WorldMap = Read<World.WorldMapData>("res://data/worldmap.json");

        IsLoaded = true;

        var problems = Validate();
        if (problems.Count > 0)
        {
            // Data faults are authoring bugs, not runtime conditions — surface
            // every one at once rather than failing on the first.
            GD.PushError($"GameData validation found {problems.Count} problem(s):\n  " + string.Join("\n  ", problems));
        }

        GD.Print($"GameData loaded: {Species.Count} species, {Moves.Count} moves, " +
                 $"{Items.Count} items, {Quests.Count} quests, {Shops.Count} shops, " +
                 $"{Types.Chart.Count} attacking types, {WorldMap.Nodes.Count} world-map nodes.");
    }

    private static T Read<T>(string resPath)
    {
        using var file = FileAccess.Open(resPath, FileAccess.ModeFlags.Read);
        if (file is null)
            throw new InvalidOperationException($"Could not open {resPath}: {FileAccess.GetOpenError()}");

        var json = file.GetAsText();
        var parsed = JsonSerializer.Deserialize<T>(json, JsonOpts);
        if (parsed is null)
            throw new InvalidOperationException($"{resPath} deserialised to null.");
        return parsed;
    }

    /// <summary>
    /// Cross-checks referential integrity across the tables. The legacy build had
    /// no such check, which is part of why templated data drifted unnoticed.
    /// </summary>
    public static List<string> Validate()
    {
        var problems = new List<string>();

        foreach (var (id, sp) in Species)
        {
            if (sp.Id != id)
                problems.Add($"species '{id}' has mismatched inner id '{sp.Id}'");

            if (sp.Types.Count == 0)
                problems.Add($"species '{id}' has no types");

            foreach (var t in sp.Types)
                if (!Types.Colors.ContainsKey(t))
                    problems.Add($"species '{id}' uses unknown type '{t}'");

            foreach (var entry in sp.Learnset)
                if (!Moves.ContainsKey(entry.Move))
                    problems.Add($"species '{id}' learns unknown move '{entry.Move}' at level {entry.Level}");

            if (sp.EvolvesTo is { } to && !Species.ContainsKey(to))
                problems.Add($"species '{id}' evolves into unknown species '{to}'");

            if (sp.EvolvesFrom is { } from && !Species.ContainsKey(from))
                problems.Add($"species '{id}' claims unknown pre-evolution '{from}'");

            if (sp.Resolution is not (32 or 64 or 128))
                problems.Add($"species '{id}' has invalid sprite resolution {sp.Resolution}");
        }

        foreach (var (id, mv) in Moves)
            if (!Types.Colors.ContainsKey(mv.Type))
                problems.Add($"move '{id}' uses unknown type '{mv.Type}'");

        foreach (var (id, item) in Items)
        {
            if (item.Kind is not ("heal" or "revive" or "capture" or "tm"))
                problems.Add($"item '{id}' has unrecognised kind '{item.Kind}'");

            // A TM whose move does not exist is a dead purchase: the shop sells
            // it, the bag holds it, and using it can only fail.
            if (item.IsTm)
            {
                if (string.IsNullOrEmpty(item.Move))
                    problems.Add($"TM '{id}' teaches no move");
                else if (!Moves.ContainsKey(item.Move))
                    problems.Add($"TM '{id}' teaches unknown move '{item.Move}'");
            }
        }

        foreach (var (id, shop) in Shops)
        {
            if (shop.Stock.Count == 0)
                problems.Add($"shop '{id}' has empty stock");
            foreach (var itemId in shop.Stock)
            {
                if (!Items.ContainsKey(itemId))
                    problems.Add($"shop '{id}' stocks unknown item '{itemId}'");
                else if (Items[itemId].Price <= 0)
                    problems.Add($"shop '{id}' stocks '{itemId}' which has no price");
            }
        }

        foreach (var (id, q) in Quests)
        {
            if (q.Reward?.Item is { } item && !Items.ContainsKey(item))
                problems.Add($"quest '{id}' rewards unknown item '{item}'");

            foreach (var step in q.Steps)
            {
                var c = step.Condition;
                switch (c.Kind)
                {
                    case "flag":
                        if (string.IsNullOrEmpty(c.Flag))
                            problems.Add($"quest '{id}' has a flag condition with no flag name");
                        break;
                    case "caughtAnyOf":
                        foreach (var s in c.SpeciesIds ?? new List<string>())
                            if (!Species.ContainsKey(s))
                                problems.Add($"quest '{id}' references unknown species '{s}'");
                        break;
                    case "caughtAnyOfType":
                        if (c.Type is null || !Types.Colors.ContainsKey(c.Type))
                            problems.Add($"quest '{id}' references unknown type '{c.Type}'");
                        break;
                    case "caughtTypeVariety":
                        if (c.Count <= 0)
                            problems.Add($"quest '{id}' has a type-variety condition with count {c.Count}");
                        break;
                    default:
                        problems.Add($"quest '{id}' has unrecognised condition kind '{c.Kind}'");
                        break;
                }
            }
        }

        // --- maps ----------------------------------------------------------
        foreach (var (mapId, map) in Maps)
        {
            if (map.Tiles.Count == 0)
            {
                problems.Add($"map '{mapId}' has no tile rows");
                continue;
            }

            // Unknown tile characters would render as holes and, worse, be
            // treated as non-solid, letting the player walk through them.
            var unknown = new SortedSet<char>();
            for (var y = 0; y < map.Tiles.Count; y++)
                foreach (var ch in map.Tiles[y])
                    if (!TileDefs.ContainsKey(ch.ToString()))
                        unknown.Add(ch);
            if (unknown.Count > 0)
                problems.Add($"map '{mapId}' uses tile chars with no tileDef: " +
                             string.Join(" ", unknown).Trim());

            if (map.Spawn is { } sp)
            {
                var ch = map.TileAt(sp.X, sp.Y).ToString();
                if (TileDefs.TryGetValue(ch, out var def) && def.Solid)
                    problems.Add($"map '{mapId}' spawns the player inside solid tile '{ch}' at ({sp.X},{sp.Y})");
            }

            foreach (var warp in map.Warps)
            {
                if (!Maps.ContainsKey(warp.To))
                {
                    problems.Add($"map '{mapId}' warps to unknown map '{warp.To}'");
                    continue;
                }
                var dest = Maps[warp.To];
                var destCh = dest.TileAt(warp.Tx, warp.Ty).ToString();
                if (TileDefs.TryGetValue(destCh, out var destDef) && destDef.Solid)
                    problems.Add($"map '{mapId}' warp to '{warp.To}' lands on solid tile " +
                                 $"'{destCh}' at ({warp.Tx},{warp.Ty})");
            }

            // Talk actions reference beats, quests and shops by name. An
            // unresolvable one is an inert NPC, which is exactly the failure
            // that left Maren — and all three Act 1 progression gates — dead.
            foreach (var npc in map.Npcs)
            {
                if (npc.TalkAction is not { } action) continue;
                var where = $"map '{mapId}' npc '{npc.Id}'";
                switch (action.Kind)
                {
                    case "beat":
                        if (action.Beat is null)
                            problems.Add($"{where} has a beat action with no beat name");
                        else if (!World.StoryBeats.KnownBeats.Contains(action.Beat))
                            problems.Add($"{where} runs unimplemented story beat '{action.Beat}'");
                        break;
                    case "quest":
                        if (action.Quest is null || !Quests.ContainsKey(action.Quest))
                            problems.Add($"{where} offers unknown quest '{action.Quest}'");
                        break;
                    case "shop":
                        if (action.Shop is null || !Shops.ContainsKey(action.Shop))
                            problems.Add($"{where} opens unknown shop '{action.Shop}'");
                        break;
                    case "heal":
                        if (action.Pages is not { Count: > 0 })
                            problems.Add($"{where} is a healer with no dialogue");
                        break;
                    default:
                        problems.Add($"{where} has unrecognised talk action kind '{action.Kind}'");
                        break;
                }
            }

            if (map.Encounters is { } enc)
            {
                if (enc.Table.Count == 0)
                    problems.Add($"map '{mapId}' has an encounter block with an empty table");
                if (enc.Rate <= 0.0 || enc.Rate > 1.0)
                    problems.Add($"map '{mapId}' has encounter rate {enc.Rate}, expected 0 < rate <= 1");
                foreach (var e in enc.Table)
                {
                    if (!Species.ContainsKey(e.SpeciesId))
                        problems.Add($"map '{mapId}' can spawn unknown species '{e.SpeciesId}'");
                    if (e.MinLevel < 1 || e.MaxLevel < e.MinLevel)
                        problems.Add($"map '{mapId}' spawn '{e.SpeciesId}' has bad level range " +
                                     $"{e.MinLevel}..{e.MaxLevel}");
                }
            }
        }

        // --- world map -----------------------------------------------------
        foreach (var (nodeId, node) in WorldMap.Nodes)
        {
            if (!Maps.ContainsKey(nodeId))
                problems.Add($"world map node '{nodeId}' is not a map");
            else if (Maps[nodeId].Spawn is null)
                problems.Add($"world map node '{nodeId}' has no spawn, so fast travel cannot land there");
            if (node.Kind is not ("city" or "town" or "wild"))
                problems.Add($"world map node '{nodeId}' has unrecognised kind '{node.Kind}'");
        }

        foreach (var edge in WorldMap.Edges)
            if (edge.Count != 2 || !WorldMap.Nodes.ContainsKey(edge[0]) || !WorldMap.Nodes.ContainsKey(edge[1]))
                problems.Add("world map road [" + string.Join(", ", edge) + "] references an unknown node");

        foreach (var (mapId, nodeId) in WorldMap.Locate)
        {
            if (!Maps.ContainsKey(mapId))
                problems.Add($"world map places unknown map '{mapId}'");
            if (!WorldMap.Nodes.ContainsKey(nodeId))
                problems.Add($"world map places '{mapId}' at unknown node '{nodeId}'");
        }

        foreach (var mapId in WorldMap.Roads.Keys)
            if (!Maps.ContainsKey(mapId))
                problems.Add($"world map calls unknown map '{mapId}' a road");

        // A map with no place on the chart cannot say where the player is
        // standing, and fast travel out of it would be a guess.
        foreach (var mapId in Maps.Keys)
            if (WorldMap.NodeFor(mapId) is null)
                problems.Add($"map '{mapId}' has no place on the world map");

        return problems;
    }

    // ---- convenience lookups -------------------------------------------

    public static World.MapData GetMap(string id) =>
        Maps.TryGetValue(id, out var m) ? m : throw new KeyNotFoundException($"no map '{id}'");

    public static World.TileDef TileDefFor(char tile) =>
        TileDefs.TryGetValue(tile.ToString(), out var d) ? d : new World.TileDef { Kind = "void", Solid = true };

    public static bool IsSolid(World.MapData map, int x, int y) => TileDefFor(map.TileAt(x, y)).Solid;

    public static Species GetSpecies(string id) =>
        Species.TryGetValue(id, out var s) ? s : throw new KeyNotFoundException($"no species '{id}'");

    public static Move GetMove(string id) =>
        Moves.TryGetValue(id, out var m) ? m : throw new KeyNotFoundException($"no move '{id}'");

    public static ItemDef GetItem(string id) =>
        Items.TryGetValue(id, out var i) ? i : throw new KeyNotFoundException($"no item '{id}'");

    public static ShopDef? FindShop(string id) => Shops.TryGetValue(id, out var s) ? s : null;

    public static Color TypeColor(string type) =>
        Types.Colors.TryGetValue(type, out var hex) ? new Color(hex) : Colors.White;

    /// <summary>Every form in a species' evolution line, first stage first.</summary>
    public static List<Species> EvolutionLine(string id)
    {
        var start = GetSpecies(id);

        var root = start;
        var guard = 0;
        while (root.EvolvesFrom is { } prev && guard++ < 10)
            root = GetSpecies(prev);

        var line = new List<Species> { root };
        var cursor = root;
        guard = 0;
        while (cursor.EvolvesTo is { } next && guard++ < 10)
        {
            cursor = GetSpecies(next);
            line.Add(cursor);
        }
        return line;
    }

    /// <summary>The 31 final forms — the creatures that carry the 64x64 budget.</summary>
    public static IEnumerable<Species> FinalForms() => Species.Values.Where(s => s.IsFinal);
}
