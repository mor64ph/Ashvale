using Godot;

namespace Ashvale.Core;

/// <summary>
/// Reusable screenshot harness: loads a target scene, lets it render, writes a
/// PNG, and quits. Lets any scene be reviewed without a device or a human
/// watching a window.
///
/// Args come after `--` so Godot treats them as user args:
///     godot --path game res://scenes/Shot.tscn -- --scene=res://scenes/World.tscn --out=world.png
///     tools/godot.sh --shot res://scenes/World.tscn world.png
/// </summary>
public partial class ShotHarness : Node
{
    public override async void _Ready()
    {
        var scenePath = "res://scenes/World.tscn";
        var outName = "shot.png";
        var settleFrames = 6;

        foreach (var arg in OS.GetCmdlineUserArgs())
        {
            if (arg.StartsWith("--scene=")) scenePath = arg["--scene=".Length..];
            else if (arg.StartsWith("--out=")) outName = arg["--out=".Length..];
            else if (arg.StartsWith("--frames=")) int.TryParse(arg["--frames=".Length..], out settleFrames);
        }

        if (!ResourceLoader.Exists(scenePath))
        {
            GD.PushError($"shot: scene not found: {scenePath}");
            GetTree().Quit(1);
            return;
        }

        var packed = GD.Load<PackedScene>(scenePath);
        var instance = packed.Instantiate();
        AddChild(instance);
        GD.Print($"shot: instantiated {scenePath}");

        // Several frames, not one: cameras smooth toward their target and
        // deferred _Draw calls land a frame late, so a single-frame capture
        // catches the scene mid-settle.
        for (var i = 0; i < settleFrames; i++)
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);

        var img = GetViewport().GetTexture().GetImage();
        var target = $"user://{outName}";
        var err = img.SavePng(target);
        GD.Print(err == Error.Ok
            ? $"shot: wrote {ProjectSettings.GlobalizePath(target)}"
            : $"shot: save failed {err}");

        GetTree().Quit(err == Error.Ok ? 0 : 1);
    }
}
