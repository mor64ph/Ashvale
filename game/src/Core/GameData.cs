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

    /// <summary>The hand-authored table the porter never overwrites.</summary>
    public static World.OverworldData Overworld { get; private set; } = new();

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
        var items = Read<Dictionary<string, ItemDef>>("res://data/items.json");
        Quests = Read<Dictionary<string, Quest>>("res://data/quests.json");
        Shops = Read<Dictionary<string, ShopDef>>("res://data/shops.json");
        var maps = Read<Dictionary<string, World.MapData>>("res://data/maps.json");
        TileDefs = Read<Dictionary<string, World.TileDef>>("res://data/tiledefs.json");
        WorldMap = Read<World.WorldMapData>("res://data/worldmap.json");

        Overworld = Read<World.OverworldData>("res://data/overworld.json");
        foreach (var (id, tool) in Overworld.Tools) items[id] = tool;
        foreach (var (mapId, objects) in Overworld.Placements)
        {
            if (!maps.TryGetValue(mapId, out var map))
            {
                GD.PushError($"overworld.json places objects on unknown map '{mapId}'");
                continue;
            }
            map.Npcs.AddRange(objects);
        }

        Items = items;
        Maps = maps;

        // Hand-authored tables fold in on top of the ported ones, so from
        // here on Items is not verbatim items.json. Any further merge must
        // read the current dictionary and add to it, never replace it.
        MergeSupply(Read<SupplyTable>("res://data/supply.json"));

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

    /// <summary>
    /// Folds the hand-authored supply table into the generated item and shop
    /// tables. tools/port_data.js rewrites items.json and shops.json from
    /// legacy-web on every run, so everything added since lives in
    /// supply.json and is merged here instead of being edited into them.
    ///
    /// A collision is a hard error rather than a silent overwrite: either copy
    /// would then be the live one depending on load order.
    /// </summary>
    private static void MergeSupply(SupplyTable supply)
    {
        var items = new Dictionary<string, ItemDef>(Items);
        foreach (var (id, def) in supply.Items)
        {
            if (items.ContainsKey(id))
                throw new InvalidOperationException(
                    $"supply.json redefines item '{id}', which items.json already ports. " +
                    "Rename it or drop it from one of the two.");
            items[id] = def;
        }
        Items = items;

        foreach (var (shopId, extra) in supply.Stock)
        {
            if (!Shops.TryGetValue(shopId, out var shop))
                throw new InvalidOperationException(
                    $"supply.json stocks unknown shop '{shopId}'; shops.json defines " +
                    string.Join(", ", Shops.Keys));
            foreach (var itemId in extra)
                if (!shop.Stock.Contains(itemId)) shop.Stock.Add(itemId);
        }

        GD.Print($"Supply merged: +{supply.Items.Count} items, " +
                 $"{supply.Stock.Values.Sum(v => v.Count)} extra shop rows.");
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

            // A species.json from before the split deserialises happily with
            // both at zero, and a zero SpDef makes every special hit maximal
            // rather than throwing. Re-run `node tools/port_data.js`.
            if (sp.Base.SpAtk <= 0 || sp.Base.SpDef <= 0)
                problems.Add($"species '{id}' is missing derived special stats " +
                             $"(spAtk {sp.Base.SpAtk}, spDef {sp.Base.SpDef})");
        }

        // A species with no moves cannot fight: as a foe it stands there taking
        // hits forever, and on the player's side it is a battle with no legal
        // command. corium is authored that way on purpose — it is a sighting on
        // the Cinderfall Overlook and a Kinlog entry, never a combatant — so
        // the rule is not "every species has moves" but "nothing that can reach
        // a battle is empty". Every audit sweep skips corium by dex, which is
        // exactly why an empty learnset could sit there unremarked.
        var fightable = new HashSet<string>();
        foreach (var map in Maps.Values)
        {
            if (map.Encounters is { } enc)
                foreach (var e in enc.Table) fightable.Add(e.SpeciesId);
            foreach (var npc in map.Npcs)
                if (npc.Team is { } team)
                    foreach (var member in team) fightable.Add(member.SpeciesId);
        }

        foreach (var id in fightable.OrderBy(s => s))
        {
            if (!Species.TryGetValue(id, out var sp)) continue;
            if (sp.Learnset.Count == 0)
                problems.Add($"species '{id}' can be met in battle and knows no moves at all");
            else if (!sp.Learnset.Any(e => Moves.TryGetValue(e.Move, out var m) && m.Power > 0))
                problems.Add($"species '{id}' can be met in battle and has no damaging move");
        }

        foreach (var (id, mv) in Moves)
        {
            if (!Types.Colors.ContainsKey(mv.Type))
                problems.Add($"move '{id}' uses unknown type '{mv.Type}'");

            // An ailment string nothing maps to is a move whose whole secondary
            // effect silently does nothing — see Move.Inflicts.
            if (!string.IsNullOrEmpty(mv.Ailment) && mv.Inflicts == Battle.Ailment.None)
                problems.Add($"move '{id}' inflicts unknown ailment '{mv.Ailment}'");
            // A status move's ailment always lands; a damaging move's is a
            // secondary chance, and a zero one means it never happens.
            if (mv.Inflicts != Battle.Ailment.None && mv.Category != MoveCategory.Status
                && mv.AilmentChance <= 0.0)
                problems.Add($"move '{id}' inflicts {mv.Inflicts} with a zero chance");
        }

        foreach (var (id, item) in Items)
        {
            if (!ItemRules.Kinds.Contains(item.Kind))
                problems.Add($"item '{id}' has unrecognised kind '{item.Kind}'");

            // Anything an item names — a move, a held passive, a field effect,
            // an ailment — must exist. A dangling reference is a dead purchase:
            // the shop sells it, the bag holds it, and using it can only fail.
            // That is exactly how the nine TMs shipped.
            switch (item.Kind)
            {
                case "tm":
                    if (string.IsNullOrEmpty(item.Move))
                        problems.Add($"TM '{id}' teaches no move");
                    else if (!Moves.ContainsKey(item.Move))
                        problems.Add($"TM '{id}' teaches unknown move '{item.Move}'");
                    break;

                case "cure":
                    if (item.Cures is not { Count: > 0 })
                        problems.Add($"cure '{id}' cures nothing");
                    break;

                case "capture":
                    if (item.Bonus <= 0.0)
                        problems.Add($"orb '{id}' has no bond bonus");
                    break;

                case "heal":
                    if (item.Power <= 0.0)
                        problems.Add($"heal '{id}' restores no HP");
                    break;

                case "revive":
                    if (item.Power is <= 0.0 or > 1.0)
                        problems.Add($"revive '{id}' restores {item.Power} of max HP, expected 0 < p <= 1");
                    break;

                case "boost":
                    if (item.Stat is null || !ItemRules.BoostStats.Contains(item.Stat))
                        problems.Add($"boost '{id}' raises unknown stat '{item.Stat}'");
                    if (item.Stages <= 0)
                        problems.Add($"boost '{id}' raises {item.Stages} stages, so it does nothing");
                    break;

                case "pp":
                    if (item.Power < 0)
                        problems.Add($"pp item '{id}' has negative power");
                    break;

                case "held":
                    if (item.Held is null || !ItemRules.HeldEffects.Contains(item.Held))
                        problems.Add($"held item '{id}' grants unknown effect '{item.Held}'");
                    else if (item.Held == "typeBoost" && (item.HeldType is null || !Types.Colors.ContainsKey(item.HeldType)))
                        problems.Add($"held item '{id}' boosts unknown type '{item.HeldType}'");
                    else if (item.Held == "ailmentWard" && item.Cures is not { Count: > 0 })
                        problems.Add($"held item '{id}' wards against nothing");
                    break;

                case "field":
                    if (item.Field is null || !ItemRules.FieldEffects.Contains(item.Field))
                        problems.Add($"field item '{id}' has unknown effect '{item.Field}'");
                    else if (item.Field is "repel" or "lure" && item.Power <= 0)
                        problems.Add($"field item '{id}' lasts {item.Power} steps");
                    break;

                // A tool that neither fishes nor surfs is a bag entry nothing
                // in the world reads.
                case "tool":
                    if (item.RodTier <= 0 && !item.Surf)
                        problems.Add($"tool '{id}' neither fishes nor surfs");
                    break;

                case "valuable":
                    if (item.Sell <= 0)
                        problems.Add($"valuable '{id}' has no sell price, so it is only dead weight");
                    break;
            }

            foreach (var name in item.Cures ?? new List<string>())
                if (!ItemRules.AilmentNames.Contains(name))
                    problems.Add($"item '{id}' names unknown condition '{name}'");

            // Sell >= buy is a Cinder printer: buy, sell, repeat.
            if (item.Sell > 0 && item.Price > 0 && item.Sell >= item.Price)
                problems.Add($"item '{id}' sells for {item.Sell} but costs {item.Price} — infinite Cinders");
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

            // onEnter and trigger.run name beats too, and were the one route
            // into StoryBeats nothing checked: a typo there is a story stall
            // that only reports itself when a player walks onto the tile.
            if (map.OnEnter is { } enter && !World.StoryBeats.KnownBeats.Contains(enter))
                problems.Add($"map '{mapId}' runs unimplemented onEnter beat '{enter}'");

            foreach (var trigger in map.Triggers)
                if (trigger.Run is { } run && !World.StoryBeats.KnownBeats.Contains(run))
                    problems.Add($"map '{mapId}' trigger at ({trigger.X},{trigger.Y}) " +
                                 $"runs unimplemented beat '{run}'");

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

            if (map.Encounters is { } enc) CheckTable($"map '{mapId}'", enc, problems);

            // Water and its tables must agree both ways: a pond with no table
            // is scenery the rod silently fails on, and a table on a dry map is
            // authored content nothing can ever roll.
            var hasWater = false;
            for (var y = 0; y < map.Height && !hasWater; y++)
            for (var x = 0; x < map.Width && !hasWater; x++)
                hasWater = IsWater(map, x, y);

            var water = Overworld.Water.GetValueOrDefault(mapId);
            if (hasWater && water?.Fish is null)
                problems.Add($"map '{mapId}' has water tiles but no fishing table in overworld.json");
            if (water is not null && !hasWater)
                problems.Add($"map '{mapId}' has water tables but no water tiles");
            if (water?.Fish is { } fish) CheckTable($"map '{mapId}' fishing", fish, problems);
            if (water?.Surf is { } surf) CheckTable($"map '{mapId}' surfing", surf, problems);
        }

        // Rods, harness and the tiers they unlock, all of which are only real if
        // something in the world hands them over.
        var topRod = 0;
        foreach (var tool in Overworld.Tools.Values) if (tool.RodTier > topRod) topRod = tool.RodTier;
        foreach (var w in Overworld.Water.Values)
        {
            if (w.Fish is not { } fishing) continue;
            foreach (var e in fishing.Table)
                if (e.Tier > topRod)
                    problems.Add($"fishing entry '{e.SpeciesId}' needs rod tier {e.Tier}, " +
                                 "and no rod reaches it");
        }

        var given = new HashSet<string>();
        foreach (var (_, map) in Maps)
        foreach (var npc in map.Npcs)
        {
            if (npc.Give is not { } give) continue;
            if (give.ValueKind == JsonValueKind.String) given.Add(give.GetString()!);
            else if (give.ValueKind == JsonValueKind.Object && give.TryGetProperty("item", out var i)
                     && i.GetString() is { } itemId) given.Add(itemId);
        }
        foreach (var id in Overworld.Tools.Keys)
            if (!given.Contains(id))
                problems.Add($"tool '{id}' is defined but nothing in the world gives it out");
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

    private static void CheckTable(string where, World.EncounterTable table, List<string> problems)
    {
        if (table.Table.Count == 0) problems.Add($"{where} has an empty encounter table");
        if (table.Rate <= 0.0 || table.Rate > 1.0)
            problems.Add($"{where} has encounter rate {table.Rate}, expected 0 < rate <= 1");
        foreach (var e in table.Table)
        {
            if (!Species.ContainsKey(e.SpeciesId))
                problems.Add($"{where} can spawn unknown species '{e.SpeciesId}'");
            if (e.MinLevel < 1 || e.MaxLevel < e.MinLevel)
                problems.Add($"{where} spawn '{e.SpeciesId}' has bad level range {e.MinLevel}..{e.MaxLevel}");
        }
    }

    // ---- convenience lookups -------------------------------------------

    public static World.MapData GetMap(string id) =>
        Maps.TryGetValue(id, out var m) ? m : throw new KeyNotFoundException($"no map '{id}'");

    public static World.TileDef TileDefFor(char tile) =>
        TileDefs.TryGetValue(tile.ToString(), out var d) ? d : new World.TileDef { Kind = "void", Solid = true };

    public static bool IsSolid(World.MapData map, int x, int y) => TileDefFor(map.TileAt(x, y)).Solid;

    /// <summary>Water is solid to a walker and open to a surfer, so it needs its own test.</summary>
    public static bool IsWater(World.MapData map, int x, int y) => TileDefFor(map.TileAt(x, y)).Kind == "water";

    public static World.WaterData? WaterFor(string mapId) => Overworld.Water.GetValueOrDefault(mapId);

    public static int TrainerSight(string npcId) => Overworld.TrainerSight.For(npcId);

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
