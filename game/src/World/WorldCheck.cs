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

    /// <summary>Runs the checks and prints a summary. Returns true when clean.</summary>
    public static bool RunAndReport()
    {
        var problems = Run();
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
