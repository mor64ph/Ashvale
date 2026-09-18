using System;
using System.Collections.Generic;
using Godot;
using Ashvale.Core;

namespace Ashvale.World;

/// <summary>
/// Structural checks on the map graph that referential validation cannot catch.
///
/// GameData.Validate() proves a warp points at a real map and lands on a
/// walkable tile. It cannot prove the player can actually *get* to that warp
/// from where they spawn — a single misplaced wall tile makes content silently
/// unreachable while every reference stays valid. That class of bug does not
/// show up until someone plays the map and gets stuck, so it is flood-filled
/// here instead.
/// </summary>
public static class WorldCheck
{
    private static readonly Vector2I[] Steps =
    {
        new(0, -1), new(0, 1), new(-1, 0), new(1, 0),
    };

    /// <summary>Cells reachable on foot from a starting cell.</summary>
    public static HashSet<Vector2I> Reachable(MapData map, Vector2I from)
    {
        var seen = new HashSet<Vector2I>();
        if (GameData.IsSolid(map, from.X, from.Y)) return seen;

        var queue = new Queue<Vector2I>();
        queue.Enqueue(from);
        seen.Add(from);

        while (queue.Count > 0)
        {
            var cell = queue.Dequeue();
            foreach (var step in Steps)
            {
                var next = cell + step;
                if (next.X < 0 || next.Y < 0 || next.X >= map.Width || next.Y >= map.Height) continue;
                if (seen.Contains(next)) continue;
                if (GameData.IsSolid(map, next.X, next.Y)) continue;
                seen.Add(next);
                queue.Enqueue(next);
            }
        }
        return seen;
    }

    /// <summary>Runs every structural check. Returns human-readable problems.</summary>
    public static List<string> Run()
    {
        var problems = new List<string>();
        var reachableFrom = new Dictionary<string, HashSet<Vector2I>>();

        foreach (var (mapId, map) in GameData.Maps)
        {
            if (map.Spawn is not { } spawn) continue;
            var start = new Vector2I(spawn.X, spawn.Y);
            var reach = Reachable(map, start);
            reachableFrom[mapId] = reach;

            if (reach.Count == 0)
            {
                problems.Add($"map '{mapId}': spawn ({spawn.X},{spawn.Y}) is walled in — nothing reachable");
                continue;
            }

            // Every warp out of the map must be standable-on from the spawn.
            foreach (var warp in map.Warps)
            {
                var at = new Vector2I(warp.X, warp.Y);
                if (!reach.Contains(at))
                    problems.Add($"map '{mapId}': warp to '{warp.To}' at ({warp.X},{warp.Y}) " +
                                 $"is unreachable from spawn ({spawn.X},{spawn.Y})");
            }

            // Encounter tiles that no player can stand on are dead content.
            if (map.Encounters is not null)
            {
                var encounterCells = 0;
                var reachableEncounterCells = 0;
                for (var y = 0; y < map.Height; y++)
                for (var x = 0; x < map.Width; x++)
                {
                    if (!GameData.TileDefFor(map.TileAt(x, y)).Encounter) continue;
                    encounterCells++;
                    if (reach.Contains(new Vector2I(x, y))) reachableEncounterCells++;
                }

                if (encounterCells == 0)
                    problems.Add($"map '{mapId}': has an encounter table but no encounter tiles");
                else if (reachableEncounterCells == 0)
                    problems.Add($"map '{mapId}': all {encounterCells} encounter tiles are unreachable from spawn");
            }

            // A fishing table is only real content if some water tile can be
            // cast at from dry land — the same failure as an unreachable
            // encounter tile, and one no reference check can see.
            if (GameData.WaterFor(mapId)?.Fish is not null)
            {
                var castable = false;
                for (var y = 0; y < map.Height && !castable; y++)
                for (var x = 0; x < map.Width && !castable; x++)
                {
                    if (!GameData.IsWater(map, x, y)) continue;
                    foreach (var step in Steps)
                        if (reach.Contains(new Vector2I(x, y) + step)) { castable = true; break; }
                }
                if (!castable)
                    problems.Add($"map '{mapId}': no water tile can be fished from spawn " +
                                 $"({spawn.X},{spawn.Y})");
            }

            // NPCs the player can never reach cannot be spoken to. Adjacency,
            // not occupancy: NPCs stand on tiles the player cannot enter.
            foreach (var npc in map.Npcs)
            {
                var adjacent = false;
                foreach (var step in Steps)
                    if (reach.Contains(new Vector2I(npc.X, npc.Y) + step)) { adjacent = true; break; }
                if (!adjacent)
                    problems.Add($"map '{mapId}': NPC '{npc.Id}' at ({npc.X},{npc.Y}) " +
                                 $"cannot be reached from spawn");
            }
        }

        return problems;
    }

    /// <summary>
    /// Every flag a warp or encounter table waits on must be grantable by
    /// something, or the content behind it is unreachable no matter how the
    /// player plays.
    ///
    /// This is the check that was missing when all three Act 1 gates
    /// (leaveEmberreach, sigil1, sigil2) were granted only by npc.talk
    /// closures the porter dropped: every map was individually walkable, so
    /// the reachability pass above was perfectly happy, and the game could not
    /// be finished.
    ///
    /// The grant sources are the declarative ones in map data plus the beats'
    /// declared list — a beat that stops setting a flag it declares will not be
    /// caught here, but a gate with no grant at all will.
    /// </summary>
    public static List<string> CheckProgressionGates()
    {
        var problems = new List<string>();

        var granted = new HashSet<string>(StoryBeats.GrantableFlags);
        foreach (var (_, map) in GameData.Maps)
        {
            foreach (var npc in map.Npcs)
            {
                if (npc.Once is { } once) granted.Add(once);
                if (npc.TrainerFlag is { } tf) granted.Add(tf);
                if (npc.WildFlag is { } wf) granted.Add(wf);
            }
            foreach (var t in map.Triggers)
                if (t.Once is { } once) granted.Add(once);
            foreach (var (_, quest) in GameData.Quests)
            {
                if (quest.StartFlag is { } sf) granted.Add(sf);
                if (quest.DoneFlag is { } df) granted.Add(df);
            }
        }

        // entered_<mapId> is set by LoadMap on arrival, so it is grantable for
        // any map a warp can actually reach — and for no others. A world-map
        // node outside that set is a settlement nothing can enter, which means
        // a permanently dead fast-travel destination and a marker on the chart
        // the player can never light up.
        var enterable = MapsByWarp();
        foreach (var mapId in enterable) granted.Add(WorldMapData.EnteredFlag(mapId));

        foreach (var nodeId in GameData.WorldMap.Nodes.Keys)
            if (!enterable.Contains(nodeId))
                problems.Add($"world map node '{nodeId}' cannot be reached by any warp, so " +
                             $"'{WorldMapData.EnteredFlag(nodeId)}' can never be set and fast " +
                             "travel there is dead");

        foreach (var (mapId, map) in GameData.Maps)
        {
            foreach (var warp in map.Warps)
                if (warp.RequireFlag is { } need && !granted.Contains(need))
                    problems.Add($"map '{mapId}' warp to '{warp.To}' waits on flag '{need}' " +
                                 "which nothing can set — the content behind it is unreachable");

            if (map.Encounters?.RequireFlag is { } encNeed && !granted.Contains(encNeed))
                problems.Add($"map '{mapId}' gates encounters on flag '{encNeed}' which nothing can set");
        }

        return problems;
    }

    /// <summary>
    /// Every map the player can arrive on, walking the warp graph.
    ///
    /// Two seeds, not one: the prologue closes with a scripted LoadMap into
    /// Emberreach rather than a warp, so starting only from the prologue makes
    /// the entire basin look unreachable.
    /// </summary>
    private static HashSet<string> MapsByWarp()
    {
        var seen = new HashSet<string> { "prologue", "emberreach" };
        var queue = new Queue<string>(seen);
        while (queue.Count > 0)
        {
            if (!GameData.Maps.TryGetValue(queue.Dequeue(), out var map)) continue;
            foreach (var warp in map.Warps)
                if (seen.Add(warp.To)) queue.Enqueue(warp.To);
        }
        return seen;
    }

    /// <summary>Runs the checks and prints a summary. Returns true when clean.</summary>
    public static bool RunAndReport()
    {
        var problems = Run();
        problems.AddRange(CheckProgressionGates());
        var mapsWithSpawn = 0;
        foreach (var (_, map) in GameData.Maps) if (map.Spawn is not null) mapsWithSpawn++;

        if (problems.Count == 0)
        {
            GD.Print($"World reachability: OK across {mapsWithSpawn} maps with spawns");
            return true;
        }

        GD.PushError($"World reachability found {problems.Count} problem(s):");
        var shown = Math.Min(problems.Count, 20);
        for (var i = 0; i < shown; i++) GD.PushError("  " + problems[i]);
        if (problems.Count > shown) GD.PushError($"  ... and {problems.Count - shown} more");
        return false;
    }
}
