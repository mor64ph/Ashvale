using System;
using System.Collections.Generic;
using Godot;

namespace Ashvale.UI;

/// <summary>
/// On-screen touch controls.
///
/// The legacy web build had no on-screen controls at all: you tapped a quadrant
/// of the canvas to move and the centre to confirm. That is unusable for a
/// grid-movement RPG on a phone — there is no tactile reference point, no way to
/// hold a direction reliably, and the play area is covered by your own thumb.
///
/// Design decisions here:
///
/// * **D-pad, not an analog stick.** Movement is tile-grid based, so an analog
///   stick would quantise back to 4 directions anyway while being harder to
///   hold accurately. A d-pad with a fixed centre gives a thumb something to
///   register against.
/// * **Sliding between directions without lifting.** The pad tracks the touch
///   that started inside it until release, so a thumb can roll from up to left
///   without a gap in input — the single most common failure of naive virtual
///   d-pads.
/// * **A dead zone at the centre.** Without it, resting a thumb mid-pad emits
///   jittering direction changes.
/// * **Actions, not direct movement.** Every control injects an
///   <see cref="InputEventAction"/> through <c>Input.ParseInputEvent</c>, so the
///   rest of the game only ever reads <c>Input.IsActionPressed("move_left")</c>
///   and is completely agnostic to input source. Keyboard, gamepad and touch
///   are then indistinguishable downstream, and none of the game logic needs a
///   touch code path.
/// * **Auto-hide.** Hidden until a touch actually occurs, so desktop players
///   never see it. Set <see cref="AlwaysShow"/> to force it on for testing.
/// </summary>
public partial class TouchControls : CanvasLayer
{
    [Export] public bool AlwaysShow { get; set; }

    /// <summary>Overall scale of the controls, for accessibility.</summary>
    [Export(PropertyHint.Range, "0.6,2.0,0.05")] public float ControlScale { get; set; } = 1.0f;

    [Export(PropertyHint.Range, "0.1,1.0,0.05")] public float Opacity { get; set; } = 0.45f;

    /// <summary>Distance from the pad centre below which no direction fires.</summary>
    [Export(PropertyHint.Range, "0.0,0.6,0.02")] public float DeadZone { get; set; } = 0.22f;

    private const float BasePadRadius = 38f;
    private const float BaseButtonRadius = 18f;
    private const float Margin = 14f;

    private Control _root = null!;
    private bool _visibleNow;

    /// <summary>Which control each active touch index is driving.</summary>
    private readonly Dictionary<int, string> _touchOwner = new();

    /// <summary>Currently-held actions, so they can be released precisely.</summary>
    private readonly HashSet<string> _held = new();

    private Vector2 _padCentre;
    private Vector2 _confirmCentre, _cancelCentre, _menuCentre, _runCentre;
    private float _padRadius, _buttonRadius;

    private string? _padDirection;

    public override void _Ready()
    {
        Layer = 10;  // above gameplay, below transitions

        _root = new Control
        {
            Name = "TouchRoot",
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        AddChild(_root);
        _root.Draw += OnDraw;
        // Size is set explicitly in Layout(): anchors only resolve against a
        // Control parent, and this one hangs off a CanvasLayer, so an
        // anchor-based full-rect leaves it at (0,0) and nothing draws.

        Layout();
        GetViewport().SizeChanged += Layout;

        _visibleNow = AlwaysShow || DisplayServer.IsTouchscreenAvailable();
        _root.Visible = _visibleNow;
    }

    /// <summary>
    /// Recomputes control positions, honouring mobile safe-area insets so
    /// controls do not sit under a notch or home bar.
    /// </summary>
    private void Layout()
    {
        var size = GetViewport().GetVisibleRect().Size;
        _root.Position = Vector2.Zero;
        _root.Size = size;

        // Safe-area insets, in viewport units.
        //
        // GetDisplaySafeArea() is only meaningful where it is a genuine subset
        // of the window — i.e. on mobile, around a notch or home bar. On
        // desktop it returns the whole MONITOR, which is typically larger than
        // the window, and subtracting that yields negative insets that push the
        // controls clean off the bottom of the screen. So: only trust it when
        // it fits inside the window, and clamp every inset at zero regardless.
        var win = DisplayServer.WindowGetSize();
        var safe = DisplayServer.GetDisplaySafeArea();
        var insetL = 0f;
        var insetR = 0f;
        var insetB = 0f;
        var safeIsSubsetOfWindow =
            win.X > 0 && win.Y > 0 &&
            safe.Size.X > 0 && safe.Size.Y > 0 &&
            safe.Size.X <= win.X && safe.Size.Y <= win.Y;

        if (safeIsSubsetOfWindow)
        {
            var sx = size.X / win.X;
            var sy = size.Y / win.Y;
            insetL = Mathf.Max(0f, safe.Position.X * sx);
            insetR = Mathf.Max(0f, (win.X - safe.Position.X - safe.Size.X) * sx);
            insetB = Mathf.Max(0f, (win.Y - safe.Position.Y - safe.Size.Y) * sy);
        }

        _padRadius = BasePadRadius * ControlScale;
        _buttonRadius = BaseButtonRadius * ControlScale;

        var m = Margin * ControlScale;
        var bottom = size.Y - m - insetB;

        _padCentre = new Vector2(m + insetL + _padRadius, bottom - _padRadius);

        // Confirm sits lower-right and closest to the thumb; cancel above-left
        // of it, matching the usual A/B stagger rather than a vertical stack.
        var rx = size.X - m - insetR;
        _confirmCentre = new Vector2(rx - _buttonRadius, bottom - _buttonRadius);
        _cancelCentre = new Vector2(rx - _buttonRadius * 3.2f, bottom - _buttonRadius * 2.1f);
        _runCentre = new Vector2(rx - _buttonRadius, bottom - _buttonRadius * 3.4f);
        _menuCentre = new Vector2(rx - _buttonRadius, m + _buttonRadius);

        _root.QueueRedraw();
    }

    public override void _Input(InputEvent @event)
    {
        switch (@event)
        {
            case InputEventScreenTouch touch:
                RevealOnFirstTouch();
                if (touch.Pressed) BeginTouch(touch.Index, touch.Position);
                else EndTouch(touch.Index);
                break;

            case InputEventScreenDrag drag:
                UpdateTouch(drag.Index, drag.Position);
                break;
        }
    }

    private void RevealOnFirstTouch()
    {
        if (_visibleNow) return;
        _visibleNow = true;
        _root.Visible = true;
    }

    private void BeginTouch(int index, Vector2 pos)
    {
        var owner = HitTest(pos);
        if (owner is null) return;

        _touchOwner[index] = owner;

        if (owner == "pad") UpdatePadDirection(pos);
        else Press(owner);

        _root.QueueRedraw();
    }

    private void UpdateTouch(int index, Vector2 pos)
    {
        if (!_touchOwner.TryGetValue(index, out var owner)) return;

        // A touch that began on the pad keeps the pad until release, so the
        // thumb can roll between directions without input dropping out.
        if (owner == "pad")
        {
            UpdatePadDirection(pos);
            _root.QueueRedraw();
        }
    }

    private void EndTouch(int index)
    {
        if (!_touchOwner.TryGetValue(index, out var owner)) return;
        _touchOwner.Remove(index);

        if (owner == "pad") ClearPadDirection();
        else Release(owner);

        _root.QueueRedraw();
    }

    private string? HitTest(Vector2 pos)
    {
        // Pad gets a generous grab radius: missing the pad is far more annoying
        // than an over-eager pad, and nothing else lives in that corner.
        if (pos.DistanceTo(_padCentre) <= _padRadius * 1.45f) return "pad";
        if (pos.DistanceTo(_confirmCentre) <= _buttonRadius * 1.3f) return "confirm";
        if (pos.DistanceTo(_cancelCentre) <= _buttonRadius * 1.3f) return "cancel";
        if (pos.DistanceTo(_runCentre) <= _buttonRadius * 1.3f) return "run";
        if (pos.DistanceTo(_menuCentre) <= _buttonRadius * 1.3f) return "menu";
        return null;
    }

    private void UpdatePadDirection(Vector2 pos)
    {
        var offset = pos - _padCentre;
        if (offset.Length() < _padRadius * DeadZone)
        {
            ClearPadDirection();
            return;
        }

        // Snap to 4 directions: movement is grid-based, so diagonals would only
        // be quantised away later.
        var dir = Math.Abs(offset.X) > Math.Abs(offset.Y)
            ? (offset.X > 0 ? "move_right" : "move_left")
            : (offset.Y > 0 ? "move_down" : "move_up");

        if (dir == _padDirection) return;

        if (_padDirection is not null) Release(_padDirection);
        _padDirection = dir;
        Press(dir);
    }

    private void ClearPadDirection()
    {
        if (_padDirection is null) return;
        Release(_padDirection);
        _padDirection = null;
    }

    private void Press(string action)
    {
        if (!InputMap.HasAction(action) || !_held.Add(action)) return;
        Input.ParseInputEvent(new InputEventAction { Action = action, Pressed = true });
    }

    private void Release(string action)
    {
        if (!_held.Remove(action)) return;
        Input.ParseInputEvent(new InputEventAction { Action = action, Pressed = false });
    }

    /// <summary>
    /// Releases everything. Call when opening a modal or changing scene so a
    /// held direction cannot survive the transition as a stuck input.
    /// </summary>
    public void ReleaseAll()
    {
        foreach (var action in new List<string>(_held))
            Input.ParseInputEvent(new InputEventAction { Action = action, Pressed = false });
        _held.Clear();
        _touchOwner.Clear();
        _padDirection = null;
        _root.QueueRedraw();
    }

    public override void _ExitTree() => ReleaseAll();

    // ---- drawing ---------------------------------------------------------

    private void OnDraw()
    {
        var idle = new Color(0.94f, 0.94f, 0.96f, Opacity);
        var active = new Color(1f, 0.70f, 0.29f, Math.Min(1f, Opacity + 0.35f));  // Ember accent
        var ring = new Color(0.05f, 0.04f, 0.06f, Opacity * 0.75f);

        // D-pad: ring plus four wedge ticks, with the held direction lit.
        _root.DrawArc(_padCentre, _padRadius, 0, Mathf.Tau, 48, ring, 3f * ControlScale);
        _root.DrawArc(_padCentre, _padRadius, 0, Mathf.Tau, 48, idle, 1.5f * ControlScale);

        var dirs = new (string action, Vector2 offset)[]
        {
            ("move_up", new Vector2(0, -1)),
            ("move_down", new Vector2(0, 1)),
            ("move_left", new Vector2(-1, 0)),
            ("move_right", new Vector2(1, 0)),
        };
        foreach (var (action, offset) in dirs)
        {
            var lit = _padDirection == action;
            var c = lit ? active : idle;
            var at = _padCentre + offset * _padRadius * 0.62f;
            _root.DrawCircle(at, _buttonRadius * (lit ? 0.62f : 0.5f), c);
        }

        DrawButton(_confirmCentre, "Z", "confirm", idle, active, ring);
        DrawButton(_cancelCentre, "X", "cancel", idle, active, ring);
        DrawButton(_runCentre, ">>", "run", idle, active, ring);
        DrawButton(_menuCentre, "=", "menu", idle, active, ring);
    }

    private void DrawButton(Vector2 centre, string label, string action,
                            Color idle, Color active, Color ring)
    {
        var lit = _held.Contains(action);
        _root.DrawCircle(centre, _buttonRadius + 1.5f * ControlScale, ring);
        _root.DrawCircle(centre, _buttonRadius, lit ? active : idle);

        var font = ThemeDB.FallbackFont;
        var fontSize = (int)(11 * ControlScale);
        var width = font.GetStringSize(label, HorizontalAlignment.Left, -1, fontSize).X;
        _root.DrawString(font, centre + new Vector2(-width / 2f, fontSize * 0.36f),
                         label, HorizontalAlignment.Left, -1, fontSize,
                         new Color(0.06f, 0.05f, 0.07f, 0.9f));
    }
}
