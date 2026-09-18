using System;
using Godot;
using Ashvale.Core;

namespace Ashvale.World;

public enum SkyPhase { Dawn, Day, Dusk, Night }

public enum Weather { Clear, Rain, Ashfall }

/// <summary>What the sky over one map is doing at one moment.</summary>
public readonly struct SkyState
{
    /// <summary>Laid over the scene after the map's own wash; alpha is how much.</summary>
    public Color Tint { get; init; }

    /// <summary>Brightness multiplier applied after the tint.</summary>
    public float Exposure { get; init; }

    public SkyPhase Phase { get; init; }
    public Weather Weather { get; init; }

    /// <summary>Strength of whatever is falling; 0 when nothing is.</summary>
    public float Precip { get; init; }

    /// <summary>Multiplier on every additive light, so lamps carry the night.</summary>
    public float LightBoost { get; init; }
}

/// <summary>
/// The in-game clock, the grade it implies, and the weather over a map.
///
/// Everything here is a pure function of <see cref="GameState.ClockSeconds"/>
/// and <see cref="GameState.WeatherSeed"/>, so the time of day and the weather
/// are the same two numbers in the save, in the shot harness and in a check —
/// there is no live weather object to get out of step with what was saved.
/// </summary>
public static class Sky
{
    /// <summary>In-game seconds per real second: a full day is 24 real minutes.</summary>
    public const double Rate = 60.0;

    public const double DaySeconds = 24 * 3600;

    /// <summary>How long one spell of weather holds.</summary>
    public const double SpellSeconds = 5 * 3600;

    /// <summary>The basin always has some ash in the air; weather is what that
    /// thickens into, or what washes it out.</summary>
    private const float BaselineAsh = 0.28f;

    /// <summary>
    /// The grade at each hour, linearly interpolated between. Night is a deep
    /// blue at roughly half brightness, which is dark enough to want a lamp
    /// and light enough to still read the tiles — the additive light pass
    /// makes up the rest via <see cref="SkyState.LightBoost"/>.
    /// </summary>
    private static readonly (float Hour, Color Tint, float Exposure)[] Curve =
    {
        (0.0f,  new Color(0.07f, 0.10f, 0.26f, 0.34f), 0.55f),
        (4.5f,  new Color(0.08f, 0.11f, 0.28f, 0.33f), 0.57f),
        (6.5f,  new Color(0.88f, 0.48f, 0.34f, 0.26f), 0.80f),
        (8.5f,  new Color(1.00f, 0.94f, 0.80f, 0.10f), 1.00f),
        (16.0f, new Color(1.00f, 0.95f, 0.84f, 0.08f), 1.02f),
        (18.5f, new Color(0.96f, 0.44f, 0.22f, 0.28f), 0.84f),
        (20.5f, new Color(0.16f, 0.14f, 0.34f, 0.30f), 0.63f),
        (24.0f, new Color(0.07f, 0.10f, 0.26f, 0.34f), 0.55f),
    };

    public static double HourAt(double clockSeconds)
    {
        var day = clockSeconds % DaySeconds;
        return (day < 0 ? day + DaySeconds : day) / 3600.0;
    }

    public static SkyPhase PhaseAt(double clockSeconds) => HourAt(clockSeconds) switch
    {
        < 5.0 => SkyPhase.Night,
        < 8.5 => SkyPhase.Dawn,
        < 17.5 => SkyPhase.Day,
        < 20.5 => SkyPhase.Dusk,
        _ => SkyPhase.Night,
    };

    /// <summary>The clock as "HH:MM", for the overworld HUD.</summary>
    public static string Label(double clockSeconds)
    {
        var hour = HourAt(clockSeconds);
        return $"{(int)hour:00}:{(int)((hour - (int)hour) * 60):00}";
    }

    /// <summary>
    /// The weather over a map. Roofed maps are always clear; outdoors the
    /// spell is a hash of the clock and the save's seed, so it changes every
    /// <see cref="SpellSeconds"/> and is identical wherever it is asked.
    /// </summary>
    public static Weather WeatherAt(MapData map, double clockSeconds, int weatherSeed)
    {
        if (!map.OpenSky) return Weather.Clear;
        var spell = (int)Math.Floor(clockSeconds / SpellSeconds);
        if (Roll(spell, weatherSeed) < 0.55f) return Weather.Clear;
        return AshCountry(map) ? Weather.Ashfall : Weather.Rain;
    }

    /// <summary>
    /// A value in [0,1) for one spell of weather.
    ///
    /// Deliberately not <see cref="TileArt.Hash"/>, which is a faithful port
    /// of the legacy tile hash down to its arithmetic right shift: that clears
    /// the sign bit on every negative intermediate, so it never returns above
    /// 0.5. Harmless when picking between two tile variants, useless as a
    /// probability — it would mean the weather never changed at all.
    /// </summary>
    private static float Roll(int spell, int seed)
    {
        unchecked
        {
            var n = (uint)(spell * 374761393 + seed * 668265263);
            n = (n ^ (n >> 13)) * 1274126177u;
            return (n ^ (n >> 16)) / 4294967296f;
        }
    }

    public static SkyState Read(MapData map, double clockSeconds, int weatherSeed)
    {
        var phase = PhaseAt(clockSeconds);
        var weather = WeatherAt(map, clockSeconds, weatherSeed);

        // A roofed map has no sky to grade. Its authored ambient is the whole
        // lighting statement and the hour of the day must not touch it.
        if (!map.OpenSky)
            return new SkyState
            {
                Tint = new Color(0f, 0f, 0f, 0f),
                Exposure = 1f,
                Phase = phase,
                Weather = Weather.Clear,
                Precip = 0f,
                LightBoost = 1f,
            };

        var (tint, exposure) = Grade(HourAt(clockSeconds));

        var (dim, cast, strength) = weather switch
        {
            Weather.Rain => (0.80f, new Color(0.40f, 0.48f, 0.62f, 0.17f), 0.60f),
            Weather.Ashfall => (0.91f, new Color(0.48f, 0.42f, 0.37f, 0.11f), 0.85f),
            _ => (1f, new Color(0f, 0f, 0f, 0f), BaselineAsh),
        };

        exposure *= dim;

        return new SkyState
        {
            Tint = Over(tint, cast),
            Exposure = exposure,
            Phase = phase,
            Weather = weather,
            Precip = Mathf.Lerp(BaselineAsh, strength, SpellFade(clockSeconds)),
            LightBoost = 1f + (1f - exposure) * 1.7f,
        };
    }

    /// <summary>
    /// The stage a battle is fought on.
    ///
    /// The battle scene draws two sprites on the window's clear colour and has
    /// no ambience pass of its own, so the map the fight started on — its
    /// authored ambient, the hour, the weather — has to be composited here or
    /// every fight in the game looks the same and looks like nowhere.
    /// </summary>
    public static void DrawBackdrop(CanvasItem ci, GameState state)
    {
        var map = GameData.Maps.TryGetValue(state.MapId, out var m) ? m : null;
        var sky = map is null
            ? new SkyState { Tint = new Color(0f, 0f, 0f, 0f), Exposure = 1f, LightBoost = 1f }
            : Read(map, state.ClockSeconds, state.WeatherSeed);

        var wash = map?.Ambient is null ? new Color(0.12f, 0.11f, 0.16f)
                                        : WorldScene.ParseTint(map.Ambient);

        var size = new Vector2(
            (int)ProjectSettings.GetSetting("display/window/size/viewport_width"),
            (int)ProjectSettings.GetSetting("display/window/size/viewport_height"));
        var horizon = Mathf.Round(size.Y * 0.45f);

        // The authored ambient is a translucent wash, so its colour on its own
        // is near-black. Scaled up it is the map's hue at a brightness a
        // backdrop can be drawn in, which keeps the smelter rust and the lake
        // cold without a second palette to hold in step with the first.
        //
        // Five stepped bands rather than a smooth ramp, for the same reason
        // the mote field has hard edges: a gradient finer than the sprites
        // reads as a photograph behind pixel art.
        const int bands = 5;
        for (var i = 0; i < bands; i++)
        {
            var k = i / (float)(bands - 1);
            var top = Mathf.Round(horizon * i / bands);
            var bottom = Mathf.Round(horizon * (i + 1) / bands);
            ci.DrawRect(new Rect2(0, top, size.X, bottom - top),
                        Graded(wash, Mathf.Lerp(2.3f, 3.4f, k), sky));
        }

        ci.DrawRect(new Rect2(0, horizon, size.X, size.Y - horizon), Graded(wash, 1.9f, sky));
        ci.DrawRect(new Rect2(0, size.Y * 0.78f, size.X, size.Y * 0.22f), Graded(wash, 1.5f, sky));
        ci.DrawRect(new Rect2(0, horizon, size.X, 1), Graded(wash, 4.0f, sky));
    }

    private static Color Graded(Color wash, float lift, SkyState sky)
    {
        var c = new Color(Mathf.Min(1f, wash.R * lift),
                          Mathf.Min(1f, wash.G * lift),
                          Mathf.Min(1f, wash.B * lift))
            .Lerp(new Color(sky.Tint.R, sky.Tint.G, sky.Tint.B), sky.Tint.A);
        return new Color(c.R * sky.Exposure, c.G * sky.Exposure, c.B * sky.Exposure);
    }

    /// <summary>
    /// Which precipitate suits a map, read off the hue of its own authored
    /// ambient: the smelter half of the basin is warm and gets ash, the lake
    /// and the coast are cold and get rain. Taken from the art direction
    /// already in the data rather than from a second list of map ids beside it.
    /// </summary>
    private static bool AshCountry(MapData map)
    {
        if (map.Ambient is null) return true;
        var c = WorldScene.ParseTint(map.Ambient);
        return c.R > c.B;
    }

    /// <summary>Ramps precipitation at each end of a spell, so weather arrives
    /// and clears rather than switching on between two frames.</summary>
    private static float SpellFade(double clockSeconds)
    {
        var t = (float)(clockSeconds / SpellSeconds % 1.0);
        if (t < 0f) t += 1f;
        return Mathf.Clamp(Mathf.Min(t, 1f - t) / 0.08f, 0f, 1f);
    }

    private static (Color Tint, float Exposure) Grade(double hour)
    {
        for (var i = 1; i < Curve.Length; i++)
        {
            if (hour > Curve[i].Hour) continue;
            var (h0, t0, e0) = Curve[i - 1];
            var (h1, t1, e1) = Curve[i];
            var k = (float)((hour - h0) / (h1 - h0));
            return (t0.Lerp(t1, k), Mathf.Lerp(e0, e1, k));
        }
        return (Curve[^1].Tint, Curve[^1].Exposure);
    }

    /// <summary>Two translucent washes folded into the single one the shader
    /// applies, so the weather's cast composites over the hour's rather than
    /// costing a third mix in the fragment shader.</summary>
    private static Color Over(Color under, Color over)
    {
        var a = 1f - (1f - under.A) * (1f - over.A);
        if (a <= 0f) return new Color(0f, 0f, 0f, 0f);
        var k = under.A * (1f - over.A);
        return new Color((under.R * k + over.R * over.A) / a,
                         (under.G * k + over.G * over.A) / a,
                         (under.B * k + over.B * over.A) / a, a);
    }
}
