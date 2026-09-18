using Godot;

namespace Ashvale.World;

/// <summary>
/// A full-screen post-process over the world: colour grade, vignette, and
/// drifting ash outdoors.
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
    /// Ash is the one part not in the data: it follows the encounter table,
    /// the same signal the music uses, so wilderness gets falling ash and
    /// settlements and interiors do not.
    /// </summary>
    public void Apply(MapData map)
    {
        var wash = map.Ambient is null ? DefaultWash : WorldScene.ParseTint(map.Ambient);
        _material.SetShaderParameter("wash", new Vector3(wash.R, wash.G, wash.B));
        _material.SetShaderParameter("wash_amount", wash.A);

        var outdoor = map.Encounters is not null;
        _material.SetShaderParameter("ash", outdoor ? 0.55f : 0.0f);
        _material.SetShaderParameter("vignette", outdoor ? 0.40f : 0.32f);
    }
}
