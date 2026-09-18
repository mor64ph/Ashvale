using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Godot;

namespace Ashvale.Core;

/// <summary>
/// User settings: volume, text speed, battle animations, difficulty and key
/// rebinds.
///
/// Stored at user://settings.json, deliberately outside the save slots — they
/// describe the player's setup, not their progress, so starting a new game or
/// loading someone else's save must not reset them.
/// </summary>
public sealed class Settings
{
    private const string Path = "user://settings.json";

    [JsonPropertyName("volume")] public int Volume { get; set; } = 3;
    [JsonPropertyName("textSpeed")] public string TextSpeed { get; set; } = "normal";
    [JsonPropertyName("battleAnims")] public bool BattleAnims { get; set; } = true;
    [JsonPropertyName("difficulty")] public string Difficulty { get; set; } = "normal";

    /// <summary>Action name to physical keycode, overriding project.godot.</summary>
    [JsonPropertyName("binds")] public Dictionary<string, long> Binds { get; set; } = new();

    // ---- tables ----------------------------------------------------------

    /// <summary>Master multiplier per level. Ported from legacy VOL_FACTOR.</summary>
    private static readonly double[] VolFactors = { 0.0, 0.35, 0.62, 0.85, 1.15 };
    public static readonly string[] VolLabels = { "Mute", "Low", "Med", "High", "Max" };

    public static readonly string[] SpeedOrder = { "slow", "normal", "fast", "instant" };
    private static readonly Dictionary<string, float> TextCps = new()
    {
        ["slow"] = 26f, ["normal"] = 52f, ["fast"] = 92f, ["instant"] = 9999f,
    };

    public static readonly string[] DifficultyOrder = { "easy", "normal", "hard" };

    /// <summary>Actions the options screen offers to rebind.</summary>
    public static readonly string[] BindableActions =
    {
        "move_up", "move_down", "move_left", "move_right",
        "confirm", "cancel", "menu", "run",
    };

    // ---- read helpers ----------------------------------------------------

    public double VolumeFactor => VolFactors[Math.Clamp(Volume, 0, VolFactors.Length - 1)];
    public string VolumeLabel => VolLabels[Math.Clamp(Volume, 0, VolLabels.Length - 1)];
    public float TextCharactersPerSecond => TextCps.GetValueOrDefault(TextSpeed, 52f);

    public static string Titled(string s) =>
        s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s[1..];

    /// <summary>
    /// Level offset applied to wild bands and trainer teams. Easy -2, Hard +2,
    /// matching the legacy diffOffset.
    /// </summary>
    public int DifficultyOffset => Difficulty switch { "easy" => -2, "hard" => 2, _ => 0 };

    // ---- the live instance -----------------------------------------------

    private static Settings? _current;

    public static Settings Current
    {
        get
        {
            if (_current is null) { _current = Read(); _current.ApplyBinds(); }
            return _current;
        }
    }

    private static readonly JsonSerializerOptions Opts = new() { WriteIndented = true };

    private static Settings Read()
    {
        if (!FileAccess.FileExists(Path)) return new Settings();
        try
        {
            using var file = FileAccess.Open(Path, FileAccess.ModeFlags.Read);
            if (file is null) return new Settings();
            return JsonSerializer.Deserialize<Settings>(file.GetAsText()) ?? new Settings();
        }
        catch (Exception ex)
        {
            // A corrupt settings file must not stop the game starting; losing
            // preferences is a far smaller harm than refusing to boot.
            GD.PushWarning($"settings: could not read ({ex.Message}); using defaults");
            return new Settings();
        }
    }

    public void Save()
    {
        try
        {
            using var file = FileAccess.Open(Path, FileAccess.ModeFlags.Write);
            if (file is null)
            {
                GD.PushWarning($"settings: cannot write ({FileAccess.GetOpenError()})");
                return;
            }
            file.StoreString(JsonSerializer.Serialize(this, Opts));
        }
        catch (Exception ex)
        {
            GD.PushWarning($"settings: save failed ({ex.Message})");
        }
    }

    /// <summary>
    /// Pushes rebinds into the live InputMap.
    ///
    /// Only keyboard events are replaced; the gamepad and secondary keyboard
    /// events from project.godot are kept, so rebinding one key cannot leave a
    /// controller player with no way to press confirm.
    /// </summary>
    public void ApplyBinds()
    {
        foreach (var (action, keycode) in Binds)
        {
            if (!InputMap.HasAction(action)) continue;

            foreach (var e in InputMap.ActionGetEvents(action))
                if (e is InputEventKey) InputMap.ActionEraseEvent(action, e);

            InputMap.ActionAddEvent(action, new InputEventKey { PhysicalKeycode = (Key)keycode });
        }
    }

    /// <summary>The key currently bound to an action, for display.</summary>
    public static string KeyLabel(string action)
    {
        if (!InputMap.HasAction(action)) return "—";
        foreach (var e in InputMap.ActionGetEvents(action))
            if (e is InputEventKey k)
            {
                var code = k.PhysicalKeycode != Key.None ? k.PhysicalKeycode : k.Keycode;
                if (code != Key.None) return OS.GetKeycodeString(code);
            }
        return "—";
    }

    public void Rebind(string action, Key key)
    {
        Binds[action] = (long)key;
        ApplyBinds();
        Save();
    }

    /// <summary>Clears every rebind and restores project.godot's input map.</summary>
    public void ResetBinds()
    {
        Binds.Clear();
        Save();
        // The erased defaults cannot be rebuilt in place, so reload them from
        // the project settings the InputMap was first populated from.
        InputMap.LoadFromProjectSettings();
    }
}
