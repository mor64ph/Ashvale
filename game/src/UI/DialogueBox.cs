using System;
using System.Collections.Generic;
using Godot;

namespace Ashvale.UI;

/// <summary>
/// The dialogue box: a page queue with a typewriter reveal.
///
/// Confirm does one of two things depending on state, which is the detail that
/// makes text feel responsive: mid-reveal it SKIPS to the end of the page
/// rather than advancing, so an impatient player never loses a line they have
/// not read. Only a second press advances.
/// </summary>
public partial class DialogueBox : CanvasLayer
{
    /// <summary>
    /// Characters revealed per second, read from the player's setting on every
    /// page so a change in Options takes effect without reopening the box.
    /// </summary>
    private static float TextSpeed => Core.Settings.Current.TextCharactersPerSecond;

    private Control _root = null!;
    private Label _body = null!;
    private Label _speaker = null!;
    private Label _prompt = null!;

    private readonly Queue<string> _pages = new();
    private string _current = "";
    private float _revealed;
    private Action? _onDone;

    public bool IsOpen { get; private set; }

    /// <summary>True while the current page is still being typed out.</summary>
    private bool Revealing => _revealed < _current.Length;

    public override void _Ready()
    {
        Layer = 20;   // above the touch controls
        _root = new Control { MouseFilter = Control.MouseFilterEnum.Ignore, Visible = false };
        AddChild(_root);
        _root.Draw += OnDraw;

        _speaker = MakeLabel(11);
        _body = MakeLabel(10);
        _prompt = MakeLabel(9);

        Layout();
        GetViewport().SizeChanged += Layout;
    }

    private Label MakeLabel(int size)
    {
        var l = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart };
        l.AddThemeFontSizeOverride("font_size", size);
        _root.AddChild(l);
        return l;
    }

    private void Layout()
    {
        var view = GetViewport().GetVisibleRect().Size;
        _root.Position = Vector2.Zero;
        _root.Size = view;

        const float h = 62f;
        var top = view.Y - h - 6;
        _speaker.Position = new Vector2(12, top - 13);
        _speaker.Size = new Vector2(view.X - 24, 14);
        _body.Position = new Vector2(12, top + 6);
        _body.Size = new Vector2(view.X - 24, h - 14);
        _prompt.Position = new Vector2(view.X - 66, view.Y - 16);
        _prompt.Size = new Vector2(60, 12);
        _root.QueueRedraw();
    }

    /// <summary>
    /// Shows one or more pages. `speaker` is drawn above the box; when a page
    /// itself starts with "Name: ", that name is lifted out as the speaker so
    /// the legacy dialogue strings work unchanged.
    /// </summary>
    public void Say(IEnumerable<string> pages, string? speaker = null, Action? onDone = null)
    {
        _pages.Clear();
        foreach (var p in pages) if (!string.IsNullOrWhiteSpace(p)) _pages.Enqueue(p);
        if (_pages.Count == 0) { onDone?.Invoke(); return; }

        _onDone = onDone;
        _speaker.Text = speaker ?? "";
        IsOpen = true;
        _root.Visible = true;
        NextPage();
    }

    public void Say(string page, string? speaker = null, Action? onDone = null)
        => Say(new[] { page }, speaker, onDone);

    /// <summary>
    /// Shows pages, then a yes/no choice on the last one.
    ///
    /// Needed by anything that commits the player to something they cannot back
    /// out of — a rematch, or the Warden's Trial, which is three consecutive
    /// battles with no healing between them.
    /// </summary>
    public void Ask(IEnumerable<string> pages, Action onYes, Action? onNo = null)
    {
        _choosing = false;
        Say(pages, null, () =>
        {
            _choosing = true;
            _yesSelected = true;
            _onYes = onYes;
            _onNo = onNo;
            IsOpen = true;
            _root.Visible = true;
            _current = "";
            _revealed = 0;
            UpdateText();
        });
    }

    public void Ask(string page, Action onYes, Action? onNo = null)
        => Ask(new[] { page }, onYes, onNo);

    private bool _choosing;
    private bool _yesSelected = true;
    private Action? _onYes;
    private Action? _onNo;

    private void NextPage()
    {
        var page = _pages.Dequeue();

        // Lift a leading "Name: " into the speaker slot.
        var colon = page.IndexOf(": ", StringComparison.Ordinal);
        if (colon is > 0 and < 28 && !page[..colon].Contains('.'))
        {
            _speaker.Text = page[..colon];
            page = page[(colon + 2)..];
        }

        _current = page;
        _revealed = TextSpeed <= 0 ? page.Length : 0;
        UpdateText();
    }

    private void UpdateText()
    {
        if (_choosing)
        {
            _body.Text = _yesSelected ? "> Yes      No" : "  Yes    > No";
            _prompt.Text = "[Z] ok";
            _speaker.Visible = !string.IsNullOrEmpty(_speaker.Text);
            return;
        }

        var n = Math.Clamp((int)_revealed, 0, _current.Length);
        _body.Text = _current[..n];
        _prompt.Text = Revealing ? "" : (_pages.Count > 0 ? "[Z] more" : "[Z] ok");
        _speaker.Visible = !string.IsNullOrEmpty(_speaker.Text);
    }

    public override void _Process(double delta)
    {
        if (!IsOpen || !Revealing) return;
        _revealed += (float)delta * TextSpeed;
        UpdateText();
    }

    public override void _Input(InputEvent @event)
    {
        if (!IsOpen) return;

        if (_choosing)
        {
            if (@event.IsActionPressed("move_left") || @event.IsActionPressed("move_right"))
            {
                _yesSelected = !_yesSelected;
                UpdateText();
                GetViewport().SetInputAsHandled();
                return;
            }
            // Cancel answers no, which is what backing out of a prompt means.
            var answeredNo = @event.IsActionPressed("cancel");
            if (!answeredNo && !@event.IsActionPressed("confirm")) return;

            GetViewport().SetInputAsHandled();
            Answer(_yesSelected && !answeredNo);
            return;
        }

        if (!@event.IsActionPressed("confirm") && !@event.IsActionPressed("cancel")) return;

        // Swallow input while open so the player cannot walk mid-conversation.
        GetViewport().SetInputAsHandled();
        Advance();
    }

    /// <summary>Whether the box is waiting on a yes/no rather than a page turn.</summary>
    public bool IsAsking => _choosing;

    /// <summary>Characters on the page showing now. The playthrough harness
    /// prices reading time off the real text rather than a page count.</summary>
    internal int PageLength => _current.Length;

    /// <summary>The page itself, so a re-read can be told from a first read.</summary>
    internal string PageText => _current;

    /// <summary>The reveal rate the player has set, in characters a second.</summary>
    internal static float RevealRate => TextSpeed;

    /// <summary>
    /// One confirm press, with no input event behind it.
    ///
    /// Extracted from <see cref="_Input"/> rather than reimplemented so the
    /// playthrough harness turns pages through the same code the player does —
    /// a second copy would drift, and a harness that agrees only with itself
    /// proves nothing.
    /// </summary>
    public void Advance()
    {
        if (!IsOpen || _choosing) return;

        if (Revealing)
        {
            _revealed = _current.Length;   // skip to the end of THIS page only
            UpdateText();
            return;
        }

        if (_pages.Count > 0) { NextPage(); return; }

        Close();
    }

    /// <summary>Answers an open <see cref="Ask"/>.</summary>
    public void Answer(bool yes)
    {
        if (!IsOpen || !_choosing) return;

        var onYes = _onYes;
        var onNo = _onNo;
        _choosing = false;
        _onYes = _onNo = null;
        IsOpen = false;
        _root.Visible = false;
        if (yes) onYes?.Invoke(); else onNo?.Invoke();
    }

    private void Close()
    {
        IsOpen = false;
        _root.Visible = false;
        var done = _onDone;
        _onDone = null;
        done?.Invoke();
    }

    private void OnDraw()
    {
        var view = _root.Size;
        const float h = 62f;
        var box = new Rect2(8, view.Y - h - 8, view.X - 16, h);
        _root.DrawRect(box, new Color(0.055f, 0.043f, 0.066f, 0.94f));
        _root.DrawRect(box, new Color(0.82f, 0.70f, 0.29f, 0.85f), false, 1.0f);

        if (!string.IsNullOrEmpty(_speaker.Text))
        {
            var w = Math.Min(view.X - 32, _speaker.Text.Length * 6.2f + 12);
            var tag = new Rect2(12, box.Position.Y - 14, w, 15);
            _root.DrawRect(tag, new Color(0.055f, 0.043f, 0.066f, 0.96f));
            _root.DrawRect(tag, new Color(0.82f, 0.70f, 0.29f, 0.85f), false, 1.0f);
        }
    }
}
