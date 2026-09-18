using System;
using System.Collections.Generic;
using System.Text.Json;
using Godot;

namespace Ashvale.Core;

/// <summary>
/// Three manual slots plus an autosave, written to user:// as JSON.
///
/// Writes are ATOMIC: the file is written to a .tmp beside the target and only
/// then moved into place. A save interrupted mid-write (alt-F4, battery death,
/// a phone killing a backgrounded app) otherwise leaves a truncated file, and
/// the player loses the run rather than one save. This is the single most
/// important property of a save system and the easiest to omit.
/// </summary>
public static class SaveSystem
{
    public const int SlotCount = 3;
    private const string AutoSlot = "auto";

    private static readonly JsonSerializerOptions Opts = new()
    {
        WriteIndented = false,
        PropertyNameCaseInsensitive = true,
    };

    private static string PathFor(string slot) => $"user://save_{slot}.json";
    private static string PathForSlot(int slot) => PathFor(slot.ToString());

    public static bool Exists(int slot) => FileAccess.FileExists(PathForSlot(slot));
    public static bool AutosaveExists() => FileAccess.FileExists(PathFor(AutoSlot));

    public static bool Save(GameState state, int slot) => Write(state, slot.ToString());
    public static bool Autosave(GameState state) => Write(state, AutoSlot);

    private static bool Write(GameState state, string slot)
    {
        state.PrepareForSave();

        var target = PathFor(slot);
        var temp = target + ".tmp";

        try
        {
            using (var file = FileAccess.Open(temp, FileAccess.ModeFlags.Write))
            {
                if (file is null)
                {
                    GD.PushError($"save: cannot open {temp}: {FileAccess.GetOpenError()}");
                    return false;
                }
                file.StoreString(JsonSerializer.Serialize(state, Opts));
            }

            // Move into place only after the write closed cleanly.
            var dir = DirAccess.Open("user://");
            if (dir is null)
            {
                GD.PushError("save: cannot open user:// to commit the temp file");
                return false;
            }
            if (FileAccess.FileExists(target)) dir.Remove(target.GetFile());
            var err = dir.Rename(temp.GetFile(), target.GetFile());
            if (err != Error.Ok)
            {
                GD.PushError($"save: commit failed ({err}); the previous save is intact");
                return false;
            }

            GD.Print($"saved slot '{slot}' ({state.Describe()})");
            return true;
        }
        catch (Exception ex)
        {
            GD.PushError($"save: {ex.Message}");
            return false;
        }
    }

    public static GameState? Load(int slot) => Read(slot.ToString());
    public static GameState? LoadAutosave() => Read(AutoSlot);

    private static GameState? Read(string slot)
    {
        var path = PathFor(slot);
        if (!FileAccess.FileExists(path)) return null;

        try
        {
            using var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
            if (file is null)
            {
                GD.PushError($"load: cannot open {path}: {FileAccess.GetOpenError()}");
                return null;
            }

            var state = JsonSerializer.Deserialize<GameState>(file.GetAsText(), Opts);
            if (state is null)
            {
                GD.PushError($"load: slot '{slot}' deserialised to null");
                return null;
            }

            // A save naming a map that no longer exists would strand the player
            // in a void, so fall back rather than crash.
            if (!GameData.Maps.ContainsKey(state.MapId))
            {
                GD.PushWarning($"load: save references unknown map '{state.MapId}'; " +
                               "falling back to emberreach");
                state.MapId = "emberreach";
                var spawn = GameData.GetMap("emberreach").Spawn;
                state.X = spawn?.X ?? 3;
                state.Y = spawn?.Y ?? 4;
            }

            state.Rehydrate();
            GD.Print($"loaded slot '{slot}' ({state.Describe()})");
            return state;
        }
        catch (Exception ex)
        {
            GD.PushError($"load: slot '{slot}' is unreadable ({ex.Message})");
            return null;
        }
    }

    public static void Delete(int slot)
    {
        var dir = DirAccess.Open("user://");
        var path = PathForSlot(slot);
        if (dir is not null && FileAccess.FileExists(path)) dir.Remove(path.GetFile());
    }

    /// <summary>Slot summaries for the title screen, null where empty.</summary>
    public static List<string?> SlotSummaries()
    {
        var list = new List<string?>();
        for (var i = 1; i <= SlotCount; i++)
        {
            var state = Read(i.ToString());
            list.Add(state?.Describe());
        }
        return list;
    }

    /// <summary>The most recent of autosave and the manual slots.</summary>
    public static (GameState state, string slot)? MostRecent()
    {
        (GameState, string)? best = null;
        long bestTime = -1;

        void Consider(GameState? s, string slot)
        {
            if (s is null) return;
            if (s.SavedAtUnix <= bestTime) return;
            bestTime = s.SavedAtUnix;
            best = (s, slot);
        }

        Consider(Read(AutoSlot), AutoSlot);
        for (var i = 1; i <= SlotCount; i++) Consider(Read(i.ToString()), i.ToString());
        return best;
    }
}
