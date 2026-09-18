using Godot;

namespace Ashvale.World;

/// <summary>
/// People and props, ported from the legacy build's <c>Gfx.actor</c> and
/// <c>_drawObject</c>.
///
/// Both the Godot build and the legacy one drive these from the same authored
/// per-NPC hair/body/skin colours and <c>sprite</c> names in maps.json. The
/// Godot renderer was drawing two flat rectangles instead, so all 49 villagers
/// looked alike and all 62 props were identical brown blocks.
///
/// The dark outline behind every limb is what makes a 16px figure legible
/// against a busy tile: without it the body dissolves into whatever it is
/// standing on.
/// </summary>
public static class ActorArt
{
    private static readonly Color Outline = new(10 / 255f, 8 / 255f, 12 / 255f, 0.85f);
    private static readonly Color Eye = new("#141014");

    /// <summary>Legacy <c>_shade</c>: shifts every channel by amt% of full range.</summary>
    private static Color Shade(Color c, float amt) => new(
        Mathf.Clamp(c.R + amt / 100f, 0f, 1f),
        Mathf.Clamp(c.G + amt / 100f, 0f, 1f),
        Mathf.Clamp(c.B + amt / 100f, 0f, 1f));

    /// <summary>
    /// A 16x16 character at the tile's top-left corner.
    /// <paramref name="step"/> is 0 standing, 1 or 2 mid-stride.
    /// </summary>
    public static void Actor(CanvasItem ci, Vector2 at, Color hair, Color skin, Color body,
                             string facing, int step)
    {
        var bodyDark = Shade(body, -26);

        void R(float dx, float dy, float w, float h, Color c) =>
            ci.DrawRect(new Rect2(Mathf.Round(at.X + dx), Mathf.Round(at.Y + dy), w, h), c);

        void OL(float dx, float dy, float w, float h) => R(dx, dy, w, h, Outline);

        TileArt.Shadow(ci, at + new Vector2(8, 16), 6, 2, 0.28f);

        OL(3, 12, 4, 4); OL(9, 12, 4, 4);
        R(4, 12, 3, 4, bodyDark);
        R(9, 12, 3, 4, bodyDark);
        if (step == 1) R(4, 12, 3, 3, bodyDark);
        else if (step == 2) R(9, 12, 3, 3, bodyDark);

        OL(2, 6, 12, 8);
        R(3, 7, 10, 6, body);
        R(3, 7, 10, 1, Shade(body, 20));

        OL(3, 0, 10, 9);
        R(4, 1, 8, 7, skin);

        R(3, 0, 10, 3, hair); R(3, 1, 2, 3, hair); R(11, 1, 2, 3, hair);

        switch (facing)
        {
            case "up":
                R(3, 1, 10, 4, hair);
                break;
            case "left":
                R(5, 4, 1, 2, Eye); R(3, 1, 3, 4, hair);
                break;
            case "right":
                R(10, 4, 1, 2, Eye); R(10, 1, 3, 4, hair);
                break;
            default:
                R(6, 4, 1, 2, Eye); R(9, 4, 1, 2, Eye);
                break;
        }
    }

    /// <summary>
    /// The "!" over a trainer that has just spotted the player. It springs up
    /// over the first fraction of a second and then hangs there, so the beat
    /// reads even at a glance.
    /// </summary>
    public static void Alert(CanvasItem ci, Vector2 at, double elapsed)
    {
        var rise = Mathf.Min(1f, (float)elapsed * 9f);
        var y = at.Y - 3 - Mathf.Round(rise * 5f);

        void R(float dx, float dy, float w, float h, Color c) =>
            ci.DrawRect(new Rect2(Mathf.Round(at.X + dx), Mathf.Round(y + dy), w, h), c);

        R(5, -1, 6, 10, Outline);
        R(7, 0, 2, 5, new Color("#ffe27a"));
        R(7, 6, 2, 2, new Color("#ffe27a"));
    }

    /// <summary>
    /// The player out on the water: a cork-and-kelp float carrying the rider,
    /// drawn over their legs so they sit in it rather than on top of it.
    /// </summary>
    public static void Surf(CanvasItem ci, Vector2 at, Color hair, Color skin, Color body,
                            string facing, float time)
    {
        var bob = Mathf.Round(Mathf.Sin(time * 2.2f));
        var drift = Mathf.Round(Mathf.Sin(time * 1.6f) * 2f);

        void R(float dx, float dy, float w, float h, string hex) =>
            ci.DrawRect(new Rect2(Mathf.Round(at.X + dx), Mathf.Round(at.Y + dy), w, h), new Color(hex));

        void A(float dx, float dy, float w, float h, string hex, float alpha) =>
            ci.DrawRect(new Rect2(Mathf.Round(at.X + dx), Mathf.Round(at.Y + dy), w, h),
                        new Color(hex) { A = alpha });

        A(2 + drift, 15, 6, 1, "#c8dcff", 0.55f);
        A(9 - drift, 13, 5, 1, "#c8dcff", 0.35f);

        Actor(ci, at + new Vector2(0, bob - 4), hair, skin, body, facing, step: 0);

        R(1, 9 + bob, 14, 4, "#3d6a4e");
        R(1, 9 + bob, 14, 1, "#5d8f6b");
        R(3, 8 + bob, 10, 1, "#7aa886");
        R(2, 13 + bob, 12, 1, "#24402f");
    }

    /// <summary>A prop at the tile's top-left corner.</summary>
    public static void Prop(CanvasItem ci, Vector2 at, string? sprite, float time)
    {
        void R(float dx, float dy, float w, float h, string hex) =>
            ci.DrawRect(new Rect2(at.X + dx, at.Y + dy, w, h), new Color(hex));

        TileArt.Shadow(ci, at + new Vector2(8, 14), 6, 2, 0.24f);

        switch (sprite)
        {
            case "crate":
                R(2, 4, 12, 11, "#6a4c2e"); R(2, 4, 12, 1, "#835f3c");
                R(2, 9, 12, 1, "#4f3a1f"); R(7, 4, 2, 11, "#4f3a1f");
                break;
            case "barrel":
                R(3, 3, 10, 12, "#5a4530"); R(3, 3, 10, 2, "#6f553a");
                R(3, 7, 10, 1, "#3f2f1f"); R(3, 11, 10, 1, "#3f2f1f");
                break;
            case "tablet":
                R(3, 2, 10, 13, "#5c5964"); R(4, 3, 8, 11, "#43414c");
                R(5, 5, 6, 1, "#8a879a"); R(5, 8, 6, 1, "#8a879a"); R(5, 11, 4, 1, "#8a879a");
                break;
            case "terminal":
            {
                R(2, 3, 12, 12, "#33313b"); R(3, 4, 10, 6, "#1c3a2a");
                var glow = new Color("#4de08a") { A = 0.6f + 0.4f * Mathf.Sin(time * 4f) };
                ci.DrawRect(new Rect2(at.X + 4, at.Y + 5, 8, 4), glow);
                R(4, 11, 8, 3, "#26242c");
                break;
            }
            case "memorial":
                R(5, 1, 6, 14, "#8a827a"); R(3, 5, 10, 3, "#8a827a");
                R(5, 1, 6, 1, "#9c948c"); R(7, 8, 2, 2, "#5f584f");
                break;
            case "grave":
                R(4, 4, 8, 11, "#77706a"); R(4, 4, 8, 3, "#877f78");
                R(6, 8, 4, 1, "#5a544e"); R(6, 10, 3, 1, "#5a544e");
                break;
            case "dummy":
                R(6, 6, 4, 9, "#6a4c2e"); R(3, 4, 10, 6, "#b89a68");
                R(3, 4, 10, 1, "#cbb082"); R(6, 6, 4, 3, "#8a6f48");
                break;
            case "sack":
                R(3, 5, 10, 10, "#8a7048"); R(5, 3, 6, 3, "#6f5836"); R(4, 8, 8, 1, "#6f5836");
                break;
            default:
                R(3, 4, 10, 11, "#6a6258");
                break;
        }
    }
}
