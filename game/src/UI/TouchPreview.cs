using Godot;

namespace Ashvale.UI;

/// <summary>
/// Dev harness: renders the touch controls over a mock play field, saves a
/// screenshot, and quits. Lets the control layout be reviewed without a device.
///
/// Run with:  tools/godot.sh --preview-touch
/// </summary>
public partial class TouchPreview : Node2D
{
    public override async void _Ready()
    {
        // Mock play field so the control contrast can be judged against
        // something other than a flat background.
        // Explicit size, not anchors: a Control parented to a Node2D gets no
        // size from anchors, so an anchored full-rect stays (0,0) and is
        // invisible.
        var bg = new ColorRect
        {
            Color = new Color("#241a20"),
            Size = GetViewport().GetVisibleRect().Size,
        };
        AddChild(bg);

        for (var y = 0; y < 14; y++)
        for (var x = 0; x < 24; x++)
        {
            if ((x + y) % 2 != 0) continue;
            AddChild(new ColorRect
            {
                Color = new Color("#2e2129"),
                Position = new Vector2(x * 16, y * 16),
                Size = new Vector2(16, 16),
            });
        }

        var controls = new TouchControls { AlwaysShow = true };
        AddChild(controls);

        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);

        var img = GetViewport().GetTexture().GetImage();
        var outPath = "user://touch_preview.png";
        var err = img.SavePng(outPath);
        GD.Print(err == Error.Ok
            ? $"touch preview written to {ProjectSettings.GlobalizePath(outPath)}"
            : $"screenshot failed: {err}");

        GetTree().Quit(err == Error.Ok ? 0 : 1);
    }
}
