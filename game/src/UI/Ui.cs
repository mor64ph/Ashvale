using Godot;
using Ashvale.Battle;
using Ashvale.Core;

namespace Ashvale.UI;

/// <summary>
/// Shared menu chrome. Kept in one place so every screen reads as the same
/// interface — the legacy build drew each panel inline and they drifted apart.
/// </summary>
public static class Ui
{
    public static readonly Color Ink = new("#f2ece4");
    public static readonly Color Dim = new("#9a8f86");
    public static readonly Color Panel = new("#17121c");
    public static readonly Color PanelEdge = new("#4a3c52");
    public static readonly Color Accent = new("#d1a04a");
    public static readonly Color Backdrop = new(0f, 0f, 0f, 0.62f);

    public static readonly Color Good = new("#78b06a");
    public static readonly Color Bad = new("#c4553f");

    /// <summary>A framed box: fill, one-pixel border, and a lit top edge.</summary>
    public static void DrawPanel(CanvasItem ci, Rect2 r)
    {
        ci.DrawRect(r, Panel);
        ci.DrawRect(r, PanelEdge, filled: false, width: 1f);
        ci.DrawRect(new Rect2(r.Position + new Vector2(1, 1), new Vector2(r.Size.X - 2, 1)),
                    new Color(1f, 1f, 1f, 0.07f));
    }

    /// <summary>A labelled meter. Colour tracks the fraction, not the label.</summary>
    public static void DrawBar(CanvasItem ci, Rect2 r, double fraction, Color fill)
    {
        ci.DrawRect(r, new Color(0f, 0f, 0f, 0.5f));
        var w = (float)(r.Size.X - 2) * (float)Mathf.Clamp(fraction, 0.0, 1.0);
        if (w >= 1f)
            ci.DrawRect(new Rect2(r.Position + Vector2.One, new Vector2(w, r.Size.Y - 2)), fill);
        ci.DrawRect(r, PanelEdge, filled: false, width: 1f);
    }

    /// <summary>Green above half, amber above a quarter, red below — the genre convention.</summary>
    public static Color HpColour(double fraction) =>
        fraction > 0.5 ? Good : fraction > 0.25 ? Accent : Bad;

    public static string AilmentTag(Ailment a) => a switch
    {
        Ailment.Burn => "BRN",
        Ailment.Poison => "PSN",
        Ailment.Paralysis => "PAR",
        Ailment.Sleep => "SLP",
        _ => "",
    };

    /// <summary>
    /// Legacy ailVerb, verbatim including the leading space and the "!", so it
    /// reads straight after a name. The battle log used to interpolate the raw
    /// data key instead and print "is paralyzeed!".
    /// </summary>
    public static string AilmentVerb(Ailment a) => a switch
    {
        Ailment.Burn => " was burned!",
        Ailment.Poison => " was poisoned!",
        Ailment.Paralysis => " was paralyzed!",
        Ailment.Sleep => " fell asleep!",
        _ => "",
    };

    /// <summary>"3:07" style playtime, which is how a save slot should read.</summary>
    public static string Clock(double seconds)
    {
        var t = System.TimeSpan.FromSeconds(seconds);
        return $"{(int)t.TotalHours}:{t.Minutes:00}";
    }

    public static Label MakeLabel(Control parent, int size, Color? colour = null)
    {
        var l = new Label();
        l.AddThemeFontSizeOverride("font_size", size);
        l.AddThemeColorOverride("font_color", colour ?? Ink);
        parent.AddChild(l);
        return l;
    }

    public static int Wrap(int v, int n) => n <= 0 ? 0 : ((v % n) + n) % n;

    /// <summary>The sprite for a species, or null when the texture is absent.</summary>
    public static Texture2D? SpriteFor(string speciesId)
    {
        var path = $"res://assets/creatures/{speciesId}.png";
        return ResourceLoader.Exists(path) ? GD.Load<Texture2D>(path) : null;
    }

    /// <summary>The emissive map for a species, or null where nothing on it
    /// glows. Generated per species by tools/sprite/build.py — the colour and
    /// the falloff are baked in, so nothing here needs a per-species table.</summary>
    public static Texture2D? GlowFor(string speciesId)
    {
        var path = $"res://assets/creatures/{speciesId}_emissive.png";
        return ResourceLoader.Exists(path) ? GD.Load<Texture2D>(path) : null;
    }

    /// <summary>
    /// Lays a species' emissive map over its sprite, aligned to the same
    /// centre. The target must be an additively blended CanvasItem, or this
    /// paints flat colour instead of light — the same rule as TileArt.Glow.
    /// </summary>
    public static void DrawCreatureGlow(CanvasItem ci, string speciesId, Vector2 centre, float strength = 1f)
    {
        if (GlowFor(speciesId) is not { } tex) return;
        var size = tex.GetSize();
        ci.DrawTextureRect(tex, new Rect2(centre - size / 2f, size), false, new Color(1, 1, 1, strength));
        GlowsDrawn++;
    }

    /// <summary>How many creature glows have been drawn since launch.
    ///
    /// Read by <c>Boot.VerifyCreatureGlow</c>. An emissive map that imports
    /// cleanly and that no scene ever draws is this project's signature
    /// defect, and only counting real draws distinguishes the two.</summary>
    public static int GlowsDrawn { get; private set; }

    /// <summary>An additive layer above the actors, for glow to spill across
    /// whatever is standing under it.</summary>
    public static Node2D GlowLayer(string name, int zIndex) => new()
    {
        Name = name,
        ZIndex = zIndex,
        Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
    };
}
