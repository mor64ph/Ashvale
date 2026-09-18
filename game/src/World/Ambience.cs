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
        SetOutdoor(true);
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

    /// <summary>
    /// Outdoors reads as cold ash-light with ash falling through it; interiors
    /// read as warm lamplight with none. Derived from whether a map has an
    /// encounter table, the same signal the music uses — a hand-kept list of
    /// which maps are inside would be one more thing to forget to update.
    /// </summary>
    public void SetOutdoor(bool outdoor)
    {
        _material.SetShaderParameter("tint",
            outdoor ? new Vector3(0.76f, 0.75f, 0.90f) : new Vector3(1.00f, 0.86f, 0.66f));
        _material.SetShaderParameter("tint_amount", outdoor ? 0.26f : 0.22f);
        _material.SetShaderParameter("vignette", outdoor ? 0.40f : 0.32f);
        _material.SetShaderParameter("ash", outdoor ? 0.55f : 0.0f);
    }
}
