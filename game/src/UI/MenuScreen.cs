using Godot;

namespace Ashvale.UI;

/// <summary>
/// Base class for every full-screen menu: a backdrop, a framed panel, a title,
/// a footer hint, and cursor navigation over <see cref="Count"/> rows.
///
/// Screens are stacked rather than swapped — Party opens Summary on top of
/// itself — so each one keeps its own cursor position while a child is open and
/// input only reaches the topmost. <see cref="Closed"/> is how a child hands
/// control back.
/// </summary>
public abstract partial class MenuScreen : CanvasLayer
{
    [Signal] public delegate void ClosedEventHandler();

    protected Control Root = null!;
    protected Label TitleLabel = null!;
    protected Label HintLabel = null!;

    private Label _body = null!;
    private int _cursor;

    /// <summary>Rows the cursor moves over. Zero disables navigation.</summary>
    protected abstract int Count { get; }

    protected virtual string Title => "";
    protected virtual string Hint => "[Z] select   [X] back";

    /// <summary>Left/right is meaningful on some screens (Kinlog pages, shop counts).</summary>
    protected virtual bool UsesHorizontal => false;

    protected int Cursor
    {
        get => _cursor;
        set => _cursor = Ui.Wrap(value, Count);
    }

    public override void _Ready()
    {
        Layer = 40;
        Root = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        AddChild(Root);
        Root.Draw += OnDraw;

        TitleLabel = Ui.MakeLabel(Root, 10, Ui.Accent);
        _body = Ui.MakeLabel(Root, 9);
        HintLabel = Ui.MakeLabel(Root, 8, Ui.Dim);

        BuildExtra();
        Layout();
        GetViewport().SizeChanged += Layout;
        Refresh();
    }

    /// <summary>Hook for screens needing nodes beyond the three standard labels.</summary>
    protected virtual void BuildExtra() { }

    /// <summary>The panel the screen draws inside, inset from the viewport.</summary>
    protected Rect2 PanelRect()
    {
        var view = GetViewport().GetVisibleRect().Size;
        return new Rect2(6, 6, view.X - 12, view.Y - 12);
    }

    private void Layout()
    {
        var view = GetViewport().GetVisibleRect().Size;
        Root.Position = Vector2.Zero;
        Root.Size = view;

        var p = PanelRect();
        TitleLabel.Position = p.Position + new Vector2(5, 2);
        TitleLabel.Size = new Vector2(p.Size.X - 10, 12);
        _body.Position = p.Position + new Vector2(5, 16);
        _body.Size = new Vector2(p.Size.X - 10, p.Size.Y - 30);
        HintLabel.Position = new Vector2(p.Position.X + 5, p.End.Y - 12);
        HintLabel.Size = new Vector2(p.Size.X - 10, 10);

        OnLayout(p);
        Refresh();
    }

    protected virtual void OnLayout(Rect2 panel) { }

    /// <summary>Rebuilds the visible text. Call after any state change.</summary>
    public void Refresh()
    {
        if (Root is null) return;
        _cursor = Ui.Wrap(_cursor, Count);
        TitleLabel.Text = Title;
        HintLabel.Text = Hint;
        _body.Text = BuildBody();
        Root.QueueRedraw();
    }

    /// <summary>
    /// The screen's text content. Screens that draw themselves entirely (sprites,
    /// bars) return an empty string and override <see cref="OnDrawPanel"/>.
    /// </summary>
    protected abstract string BuildBody();

    protected static string Marker(bool selected) => selected ? ">" : " ";

    public override void _Input(InputEvent e)
    {
        if (!Visible) return;

        if (Count > 0)
        {
            var step = 0;
            if (e.IsActionPressed("move_up")) step = -1;
            else if (e.IsActionPressed("move_down")) step = 1;
            if (step != 0)
            {
                Cursor += step;
                Core.AudioEngine.Play("cursor");
                OnCursorMoved();
                Refresh();
                GetViewport().SetInputAsHandled();
                return;
            }
        }

        if (UsesHorizontal)
        {
            var step = 0;
            if (e.IsActionPressed("move_left")) step = -1;
            else if (e.IsActionPressed("move_right")) step = 1;
            if (step != 0)
            {
                OnHorizontal(step);
                Refresh();
                GetViewport().SetInputAsHandled();
                return;
            }
        }

        if (e.IsActionPressed("confirm"))
        {
            GetViewport().SetInputAsHandled();
            OnConfirm();
            return;
        }

        // "menu" closes as well as "cancel" so the key that opened a screen also
        // backs out of it, rather than reopening a menu on top of itself.
        if (e.IsActionPressed("cancel") || e.IsActionPressed("menu"))
        {
            GetViewport().SetInputAsHandled();
            OnCancel();
        }
    }

    protected virtual void OnCursorMoved() { }
    protected virtual void OnHorizontal(int step) { }
    protected abstract void OnConfirm();

    protected virtual void OnCancel() => Close();

    // The surface the playthrough harness drives a screen through. Each of
    // these is exactly one press of the matching action in _Input above, so a
    // shop run made through them costs the same keystrokes, and is refused in
    // the same places, as one made by hand. Kept here rather than on
    // ShopScreen so no individual screen has to know the harness exists.

    /// <summary>Closes from outside, as a cancel press would. The harness has
    /// to be able to leave a shop.</summary>
    internal void Dismiss() => OnCancel();

    /// <summary>Rows the cursor can be on, and which one it is on.</summary>
    internal int DriveRows => Count;
    internal int DriveRow => Cursor;

    /// <summary>One up/down press.</summary>
    internal void DriveMove(int step)
    {
        if (Count <= 0) return;
        Cursor += step;
        OnCursorMoved();
        Refresh();
    }

    /// <summary>One left/right press, where the screen reads them.</summary>
    internal void DriveHorizontal(int step)
    {
        if (!UsesHorizontal) return;
        OnHorizontal(step);
        Refresh();
    }

    /// <summary>One confirm press.</summary>
    internal void DriveConfirm() => OnConfirm();

    protected void Close()
    {
        Visible = false;
        Core.AudioEngine.Play("cancel");
        EmitSignal(SignalName.Closed);
    }

    /// <summary>
    /// Suspends this screen while a child is open, and restores it when the
    /// child closes. Without this both screens would read input at once.
    /// </summary>
    protected void OpenChild(MenuScreen child)
    {
        AddChild(child);
        SetProcessInput(false);
        child.Closed += () =>
        {
            child.QueueFree();
            SetProcessInput(true);
            Refresh();
        };
    }

    private void OnDraw()
    {
        Root.DrawRect(new Rect2(Vector2.Zero, Root.Size), Ui.Backdrop);
        var p = PanelRect();
        Ui.DrawPanel(Root, p);
        Root.DrawRect(new Rect2(p.Position.X + 4, p.Position.Y + 14, p.Size.X - 8, 1),
                      Ui.PanelEdge);
        OnDrawPanel(Root, p);
    }

    protected virtual void OnDrawPanel(CanvasItem ci, Rect2 panel) { }
}
