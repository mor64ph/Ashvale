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
    public static TypeTable Types { get; private set; } = new();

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

        IsLoaded = true;

        var problems = Validate();
        if (problems.Count > 0)
        {
            // Data faults are authoring bugs, not runtime conditions — surface
            // every one at once rather than failing on the first.
            GD.PushError($"GameData validation found {problems.Count} problem(s):\n  " + string.Join("\n  ", problems));
        }

        GD.Print($"GameData loaded: {Species.Count} species, {Moves.Count} moves, " +
                 $"{Items.Count} items, {Quests.Count} quests, {Types.Chart.Count} attacking types.");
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

        return problems;
    }

    // ---- convenience lookups -------------------------------------------

    public static Species GetSpecies(string id) =>
        Species.TryGetValue(id, out var s) ? s : throw new KeyNotFoundException($"no species '{id}'");

    public static Move GetMove(string id) =>
        Moves.TryGetValue(id, out var m) ? m : throw new KeyNotFoundException($"no move '{id}'");

    public static ItemDef GetItem(string id) =>
        Items.TryGetValue(id, out var i) ? i : throw new KeyNotFoundException($"no item '{id}'");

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
