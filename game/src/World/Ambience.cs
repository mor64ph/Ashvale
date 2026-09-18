using Godot;

namespace Ashvale.World;

/// <summary>
/// A full-screen post-process over the world: colour grade, time of day,
/// vignette, and whatever is falling.
///
/// Sits above the world and below the HUD on purpose. Grading the HUD too
/// would dim and tint the text that has to stay readable, and vignetting it
/// would darken exactly the corners the HUD lives in.
/// </summary>
public partial class Ambience : CanvasLayer
{
    public const string ShaderPath = "res://assets/shaders/ambience.gdshader";

    private ColorRect _rect = null!;
    private ShaderMaterial _material = null!;

    public override void _Ready()
    {
        Layer = 4;

        _material = new ShaderMaterial { Shader = GD.Load<Shader>(ShaderPath) };
        _rect = new ColorRect
        {
            Material = _material,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        AddChild(_rect);

        Resize();
        GetViewport().SizeChanged += Resize;
    }

    private void Resize()
    {
        // A Control under a CanvasLayer gets no size from anchors, so this is
        // set explicitly or the rect is zero-sized and nothing is drawn.
        _rect.Position = Vector2.Zero;
        _rect.Size = GetViewport().GetVisibleRect().Size;

        // The design resolution, not the visible rect: under canvas_items
        // stretch the visible rect is the window, so quantising to it is the
        // same as not quantising at all and the ash comes out as window-pixel
        // dust finer than any sprite in the game.
        _material.SetShaderParameter("grid", new Vector2(
            (int)ProjectSettings.GetSetting("display/window/size/viewport_width"),
            (int)ProjectSettings.GetSetting("display/window/size/viewport_height")));
    }

    /// <summary>Used only by the one map that authored no ambient colour.</summary>
    private static readonly Color DefaultWash = new(0.12f, 0.11f, 0.16f, 0.10f);

    /// <summary>
    /// Takes the wash straight from the map's own <c>ambient</c> colour.
    ///
    /// 31 of the 32 maps carry a distinct authored one — cold blues for the
    /// lake, rust for the smelter, violet for the ridge. The porter brought
    /// them across and nothing ever read them, so every map was being lit
    /// identically despite the art direction for each already existing in the
    /// data. Inventing a fresh palette here would have thrown that away twice.
    ///
    /// This is the half of the grade that only changes when the map does. The
    /// hour and the weather move while the player stands still, so they are
    /// pushed separately by <see cref="Show"/>.
    /// </summary>
    public void Apply(MapData map)
    {
        var wash = map.Ambient is null ? DefaultWash : WorldScene.ParseTint(map.Ambient);
        _material.SetShaderParameter("wash", new Vector3(wash.R, wash.G, wash.B));
        _material.SetShaderParameter("wash_amount", wash.A);
        _material.SetShaderParameter("vignette", map.OpenSky ? 0.40f : 0.32f);
    }

    /// <summary>The time of day and the weather, pushed every frame.</summary>
    public void Show(SkyState sky)
    {
        _material.SetShaderParameter("sky", new Vector3(sky.Tint.R, sky.Tint.G, sky.Tint.B));
        _material.SetShaderParameter("sky_amount", sky.Tint.A);
        _material.SetShaderParameter("exposure", sky.Exposure);

        var (colour, speed, cells, density, shape, sway) = Look(sky.Weather);
        _material.SetShaderParameter("precip", sky.Precip);
        _material.SetShaderParameter("precip_colour", colour);
        _material.SetShaderParameter("precip_speed", speed);
        _material.SetShaderParameter("precip_cells", cells);
        _material.SetShaderParameter("precip_density", density);
        _material.SetShaderParameter("precip_shape", shape);
        _material.SetShaderParameter("precip_sway", sway);
    }

    /// <summary>
    /// How each weather draws. Rain is the ash field at a tenth the cell size
    /// on the short axis, four times the density and twenty times the speed —
    /// a streak rather than a speck — and barely sways, because rain falls.
    /// </summary>
    private static (Vector3 Colour, float Speed, float Cells, float Density, Vector2 Shape, float Sway)
        Look(Weather weather) => weather == Weather.Rain
            ? (new Vector3(0.58f, 0.68f, 0.88f), 0.95f, 34f, 0.15f, new Vector2(0.05f, 0.30f), 0.03f)
            : (new Vector3(0.86f, 0.82f, 0.78f), 0.05f, 26f, 0.045f, new Vector2(0.085f, 0.085f), 0.22f);
}
