using System.Collections.Generic;
using Godot;

namespace Ashvale.World;

/// <summary>
/// Per-tile pixel art, ported from the legacy build's <c>_drawTile</c>.
///
/// The Godot renderer shipped with one flat colour per tile kind and a comment
/// promising a real tileset later, which left it looking markedly worse than
/// the vanilla-JS build it replaced. The art already existed — 28 hand-drawn
/// tiles with per-tile variation and animation — it just never came across
/// with the data.
///
/// Three things here are what stop a tile grid reading as a grid:
///
/// 1. <see cref="Hash"/> gives every cell a stable pseudo-random value, so
///    neighbouring tiles of the same kind differ instead of tiling visibly.
///    It is position-based rather than a counter, so it survives scrolling.
/// 2. Grass, water, marsh and reeds sway on a shared clock offset by position,
///    so movement ripples across a field rather than pulsing in lockstep.
/// 3. Lamps, embers, machinery and the milestone marker pulse on their own
///    phase, which is most of what makes an interior feel occupied.
///
/// Colours are the legacy ones unchanged. They read vivid in isolation because
/// the per-map ambient wash and vignette in ambience.gdshader sit on top --
/// the legacy build composited the same way, so pre-muting them here would
/// darken everything twice.
/// </summary>
public static class TileArt
{
    public const int T = 16;

    private static readonly Dictionary<string, Color> Palette = new();

    /// <summary>Hex to Color, cached — a full screen redraws ~2,000 rects a frame.</summary>
    private static Color C(string hex)
    {
        if (Palette.TryGetValue(hex, out var cached)) return cached;
        var c = new Color(hex);
        Palette[hex] = c;
        return c;
    }

    /// <summary>
    /// A stable value in [0,1) for a cell.
    ///
    /// The final mix is deliberately unsigned, which is where this diverges
    /// from the legacy build. Legacy's `_rand` did `n ^ (n >> 16)` with an
    /// arithmetic shift, so the two sign bits always cancelled and the result
    /// could never exceed 0.5 — measured max 0.49999 over 57,600 cells. Every
    /// `rnd > 0.5` branch below was therefore dead, and the second authored
    /// colour of dirt, wall, grass, sand, cobble, marsh and scorch had never
    /// been drawn in either build. Unsigned here restores a uniform 0..1.
    /// </summary>
    public static float Hash(int x, int y)
    {
        unchecked
        {
            var n = x * 374761393 + y * 668265263;
            n = (n ^ (n >> 13)) * 1274126177;
            var h = (uint)n;
            return (h ^ (h >> 16)) / 4294967296f;
        }
    }

    public static void Draw(CanvasItem ci, char ch, Vector2 at, int tx, int ty, float time)
    {
        var rnd = Hash(tx, ty);
        var sway = Mathf.Round(Mathf.Sin(time * 1.6f + tx * 0.7f + ty * 0.3f));

        void R(float dx, float dy, float w, float h, string hex) =>
            ci.DrawRect(new Rect2(at.X + dx, at.Y + dy, w, h), C(hex));

        // Alpha passed explicitly rather than held as canvas state, which is
        // how the original did it with ctx.globalAlpha.
        void A(float dx, float dy, float w, float h, string hex, float alpha)
        {
            var c = C(hex);
            ci.DrawRect(new Rect2(at.X + dx, at.Y + dy, w, h),
                        new Color(c.R, c.G, c.B, alpha));
        }

        switch (ch)
        {
            case '.':   // dirt / ash path
                R(0, 0, T, T, rnd > 0.5f ? "#b8a060" : "#b09858");
                R(2 + (int)(rnd * 9), 3 + (int)(rnd * 9), 2, 2, "#a08848");
                R(11 - (int)(rnd * 6), 10, 1, 1, "#c8b070");
                break;

            case ',':   // short grass
                R(0, 0, T, T, rnd > 0.6f ? "#78c828" : "#68b818");
                R(2 + sway, 3, 1, 3, "#509010");
                R(8, 8 + sway, 1, 3, "#509010");
                R(12, 5, 1, 3, "#60a818");
                break;

            case '*':   // tall grass: an encounter zone should look like one
                R(0, 0, T, T, "#60b018");
                for (var i = 0; i < 5; i++)
                {
                    var gx = 1 + (i * 3 + (int)(rnd * 3)) % 13;
                    var blade = i % 2 == 1 ? sway : -sway;
                    R(gx + blade, 3, 2, 11, i % 2 == 1 ? "#489010" : "#58a018");
                }
                R(0, 12, T, 4, "#488010");
                break;

            case 'P':   // pebble path
                R(0, 0, T, T, "#c8b870"); R(0, 0, T, 1, "#d8c880"); R(0, T - 1, T, 1, "#b0a060");
                R(2, 3, 5, 4, "#c0b068"); R(9, 9, 4, 3, "#b8a860"); R(1, 10, 3, 2, "#d0c078");
                break;

            case 'F':   // floorboards
                R(0, 0, T, T, "#c0a050"); R(0, 0, T, 1, "#d0b060");
                R(0, 5, T, 1, "#a08840"); R(0, 11, T, 1, "#a08840");
                break;

            case 'D':   // door
                R(0, 0, T, T, "#702818"); R(3, 1, 10, 14, "#4a1808"); R(4, 2, 8, 12, "#5a2010");
                R(4, 2, 8, 1, "#7a3820"); R(10, 7, 2, 2, "#f0d060");
                break;

            case 'L':   // lamp tile
            {
                var pulse = 0.5f + 0.5f * Mathf.Sin(time * 3f + tx * 0.6f + ty * 0.6f);
                R(0, 0, T, T, "#c0b870");
                A(1, 1, T - 2, T - 2, "#fff8b0", 0.3f + 0.4f * pulse);
                A(5, 5, 6, 6, "#fffae8", 0.9f);
                break;
            }

            case 'r':   // rubble
                R(0, 0, T, T, rnd > 0.5f ? "#989080" : "#908878");
                R(3, 3, 2, 2, "#807870"); R(9 - (int)(rnd * 4), 10, 3, 2, "#807870");
                R(11, 3, 1, 1, "#b0a898");
                break;

            case 'g':   // turf
                R(0, 0, T, T, rnd > 0.5f ? "#68b830" : "#60b028");
                R(2 + sway, 3, 1, 3, "#489018");
                R(9, 8 + sway, 1, 3, "#489018");
                R(12, 5, 1, 3, "#78c840");
                break;

            case 'f':   // flowering grass
            {
                var fc = new[] { "#f83060", "#f8d030", "#d858e8", "#f87830" }[(int)(rnd * 4)];
                R(0, 0, T, T, "#68b830");
                R(3, 4, 2, 2, fc); R(10, 9, 2, 2, fc); R(6, 10, 2, 2, "#f8e030");
                R(3, 4, 1, 1, "#ffffff");
                break;
            }

            case '_':   // decking
                R(0, 0, T, T, "#b08840");
                R(0, 2, T, 1, "#907030"); R(0, 8, T, 1, "#907030"); R(0, 14, T, 1, "#907030");
                break;

            case 'T':   // tree
                R(0, 0, T, T, "#70c020");
                Shadow(ci, at + new Vector2(8, 14), 6, 2, 0.22f);
                R(7, 9, 3, 6, "#583020"); R(7, 9, 1, 6, "#6a3c28");
                R(2, 0, 12, 11, "#286828"); R(3, 1, 11, 3, "#307830"); R(4, 1, 4, 3, "#387838");
                R(9, 6, 3, 3, "#205820"); R(3, 8, 3, 2, "#205820");
                break;

            case '#':   // stone wall
                R(0, 0, T, T, "#a09898"); R(0, 0, T, 1, "#b8b0a8"); R(0, T - 1, T, 1, "#887870");
                R(0, 5, 7, 1, "#887870"); R(0, 10, 9, 1, "#887870");
                R(7, 0, 1, 5, "#887870"); R(4, 6, 1, 4, "#887870");
                break;

            case 'H':   // house interior floor
                R(0, 0, T, T, "#d0b860"); R(0, 0, T, 1, "#e0c870");
                R(0, 5, T, 1, "#b09040"); R(0, 10, T, 1, "#b09040");
                R(5, 2, 6, 3, "#6080b0"); R(6, 2, 4, 2, "#7898d0");
                break;

            case 'B':   // brick
                R(0, 0, T, T, "#c03828"); R(0, 0, T, 2, "#d04838");
                R(0, 7, T, 1, "#982818"); R(0, 13, T, 1, "#982818");
                break;

            case 'R':   // boulder
                R(0, 0, T, T, "#70c020");
                Shadow(ci, at + new Vector2(8, 14), 6, 2, 0.2f);
                R(1, 3, 14, 11, "#908888"); R(3, 4, 5, 3, "#a09898");
                R(9, 8, 4, 3, "#787070"); R(1, 12, 14, 2, "#686060");
                break;

            case '~':   // water
            {
                var b = 0.5f + 0.5f * Mathf.Sin(time * 1.4f + tx * 0.5f + ty * 0.5f);
                var sh = Mathf.Round(Mathf.Sin(time * 2f + tx) * 2f);
                R(0, 0, T, T, b > 0.5f ? "#4878f8" : "#3868f0");
                R(2, 5 + sh, 5, 1, "#80b0ff");
                R(9, 10 - sh, 4, 1, "#80b0ff");
                A(3, 6 + sh, 3, 1, "#c8dcff", 0.45f);
                break;
            }

            case '=':   // fence
                R(0, 0, T, T, "#70c020");
                R(2, 4, 2, 9, "#8a6030"); R(11, 4, 2, 9, "#8a6030");
                R(0, 5, T, 2, "#a07838"); R(0, 5, T, 1, "#b08848");
                break;

            case 'M':   // milestone marker
            {
                var mg = 0.5f + 0.5f * Mathf.Sin(time * 2f);
                R(0, 0, T, T, "#70c020");
                Shadow(ci, at + new Vector2(8, 15), 6, 2, 0.25f);
                R(3, 1, 10, 15, "#b0a898"); R(3, 1, 10, 2, "#c0b8b0"); R(3, 1, 2, 15, "#989088");
                A(6, 6, 3, 4, "#f09050", 0.5f + 0.4f * mg);
                break;
            }

            case 'S':   // signpost
                R(0, 0, T, T, "#70c020");
                R(7, 7, 2, 8, "#7a5030"); R(2, 2, 12, 6, "#b08840");
                R(2, 2, 12, 1, "#c8a050"); R(3, 4, 10, 1, "#907030");
                break;

            case 'W':   // well
                R(0, 0, T, T, "#70c020");
                R(2, 3, 12, 11, "#909888"); R(4, 5, 8, 7, "#4878b0"); R(2, 2, 12, 1, "#a0a898");
                R(3, 1, 2, 14, "#787870"); R(11, 1, 2, 14, "#787870");
                break;

            case 's':   // sand
                R(0, 0, T, T, rnd > 0.5f ? "#e0c870" : "#d8c068");
                R(2 + (int)(rnd * 8), 4 + (int)(rnd * 6), 2, 1, "#c8a850");
                R(10 - (int)(rnd * 5), 11, 3, 1, "#ecd888");
                break;

            case 'c':   // cobblestone
                R(0, 0, T, T, rnd > 0.5f ? "#989080" : "#908878");
                R(0, 7, T, 1, "#787060"); R(7, 0, 1, 8, "#787060");
                R(3, 8, 1, 8, "#787060"); R(12, 8, 1, 8, "#787060");
                R(1, 1, 5, 5, "#a8a090"); R(9, 2, 4, 4, "#a09888");
                break;

            case 'b':   // boardwalk over water
                R(0, 0, T, T, "#4070f8");
                R(0, 2, T, 12, "#b89040"); R(0, 2, T, 1, "#d0b050"); R(0, 8, T, 1, "#806020");
                R(4, 2, 1, 12, "#907030"); R(11, 2, 1, 12, "#907030");
                break;

            case 'm':   // marsh
            {
                var mb = 0.5f + 0.5f * Mathf.Sin(time * 1.3f + tx * 0.5f + ty * 0.4f);
                R(0, 0, T, T, rnd > 0.5f ? "#3b4a2e" : "#374528");
                A(3 + (int)(rnd * 5), 9, 4, 2, "#4a6a5a", 0.4f + 0.3f * mb);
                R(2 + sway, 1, 1, 5, "#2c5030"); R(9, 2 + sway, 1, 6, "#2c5030");
                R(12, 4, 1, 4, "#356038");
                break;
            }

            case 'e':   // scorched ground: stays dark, it is burnt land
            {
                // The legacy build drew both embers at fixed coordinates, and
                // Cinderhearth has 270 of these tiles, so the floor read as
                // wallpaper. Offsetting by the cell hash breaks the grid up
                // without touching the colours.
                var eg = 0.5f + 0.5f * Mathf.Sin(time * 2.2f + tx * 0.7f + ty * 0.5f);
                var ox = (int)(rnd * 5);
                var oy = (int)(Hash(ty, tx) * 5);
                R(0, 0, T, T, rnd > 0.5f ? "#504040" : "#483838");
                A(1 + ox, 5 + oy, 6, 1, "#f07030", 0.3f + 0.35f * eg);
                A(8 + (int)(rnd * 4), 2 + oy, 1, 5, "#e05818", 0.3f + 0.35f * eg);
                R(2, 2, 2, 1, "#382828"); R(11, 10, 2, 1, "#382828");
                break;
            }

            case 'v':   // metal decking
                R(0, 0, T, T, "#7880a0"); R(0, 0, T, 1, "#8890b0"); R(0, T - 1, T, 1, "#606878");
                R(0, 7, T, 1, "#606878"); R(7, 0, 1, T, "#606878");
                R(1, 1, 1, 1, "#9098b8"); R(13, 1, 1, 1, "#9098b8");
                R(1, 13, 1, 1, "#9098b8"); R(13, 13, 1, 1, "#9098b8");
                break;

            case 'C':   // counter
                R(0, 6, T, 10, "#906830"); R(0, 6, T, 1, "#a87840");
                R(0, 0, T, 6, "#c09050"); R(0, 0, T, 1, "#d0a860"); R(0, 5, T, 1, "#785020");
                break;

            case 'i':   // machinery
            {
                var ig = 0.5f + 0.5f * Mathf.Sin(time * 3f + tx + ty);
                R(0, 0, T, T, "#607090"); R(0, 0, T, 1, "#7080a0"); R(0, T - 1, T, 1, "#485868");
                R(2, 2, 5, 12, "#708090"); R(9, 2, 5, 12, "#708090");
                A(4, 4, 2, 2, "#50e8f8", 0.5f + 0.4f * ig);
                A(10, 9, 2, 2, "#f8e050", 0.5f + 0.4f * ig);
                break;
            }

            case ' ':
                R(0, 0, T, T, "#c8d0e0");
                break;

            default:
                R(0, 0, T, T, "#b8a060");
                break;
        }
    }

    /// <summary>
    /// The light a tile casts onto its surroundings, or null for most of them.
    ///
    /// The tile art already draws a bright pixel for a lamp flame or an LED;
    /// this is the glow that pixel throws onto everything near it. Alpha is
    /// the strength and pulses on the same phase as the tile's own animation,
    /// so a flame and its pool of light flicker together rather than apart.
    /// </summary>
    public static (Color Colour, float Radius)? Emissive(char ch, int tx, int ty, float time)
    {
        switch (ch)
        {
            case 'L':
            {
                // Deliberately weak for a single tile. Lamps are never placed
                // alone — the prologue lays 22 in a path and the glade has 24
                // — and additive light compounds, so a glow strong enough to
                // look right on its own turns a row of them into white paste.
                var p = 0.5f + 0.5f * Mathf.Sin(time * 3f + tx * 0.6f + ty * 0.6f);
                return (new Color(1f, 0.96f, 0.74f, 0.05f + 0.045f * p), 20f);
            }
            case 'e':
            {
                // Scaled by the cell hash as well as the pulse: 270 embers all
                // burning at one brightness average into a flat orange wash
                // rather than a floor with hot and cooling patches in it.
                var p = 0.5f + 0.5f * Mathf.Sin(time * 2.2f + tx * 0.7f + ty * 0.5f);
                var heat = 0.45f + 0.55f * Hash(tx, ty);
                return (new Color(0.94f, 0.44f, 0.19f, (0.09f + 0.09f * p) * heat), 17f);
            }
            case 'i':
            {
                var p = 0.5f + 0.5f * Mathf.Sin(time * 3f + tx + ty);
                return (new Color(0.31f, 0.91f, 0.97f, 0.11f + 0.09f * p), 15f);
            }
            case 'M':
            {
                var p = 0.5f + 0.5f * Mathf.Sin(time * 2f);
                return (new Color(0.94f, 0.56f, 0.31f, 0.10f + 0.08f * p), 14f);
            }
            default:
                return null;
        }
    }

    /// <summary>
    /// A pool of light, drawn as stacked discs that fall off toward the edge.
    /// Meant for an additively blended layer — on a normal one it paints flat
    /// circles instead of brightening what is underneath.
    /// </summary>
    public static void Glow(CanvasItem ci, Vector2 centre, Color colour, float radius)
    {
        // Steps scale with radius. A small ember does not need six stacked
        // discs to look smooth, and Cinderhearth puts a few hundred of these
        // on screen at once.
        var steps = Mathf.Clamp((int)(radius / 5f), 3, 6);
        for (var i = steps; i >= 1; i--)
        {
            var r = radius * i / steps;
            var falloff = 1f - (float)i / steps;
            var a = colour.A * falloff * falloff;
            if (a < 0.004f) continue;
            ci.DrawCircle(centre, r, new Color(colour.R, colour.G, colour.B, a));
        }
    }

    /// <summary>A soft contact shadow. What stops props looking pasted on.</summary>
    public static void Shadow(CanvasItem ci, Vector2 centre, float rx, float ry, float alpha)
    {
        // Godot has no filled-ellipse call, and DrawCircle would need a scale
        // transform for the squash. Stacked rows are cheaper and land on whole
        // pixels, which a scaled circle does not.
        var shade = new Color(0f, 0f, 0f, alpha);
        for (var i = 0; i < ry * 2; i++)
        {
            var t = (i + 0.5f) / (ry * 2f) * 2f - 1f;
            var w = rx * Mathf.Sqrt(Mathf.Max(0f, 1f - t * t));
            if (w < 0.5f) continue;
            ci.DrawRect(new Rect2(centre.X - w, centre.Y - ry + i, w * 2f, 1f), shade);
        }
    }
}
