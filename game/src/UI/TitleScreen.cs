using System;
using System.Collections.Generic;
using Godot;
using Ashvale.Core;

namespace Ashvale.UI;

/// <summary>
/// Title screen: Continue / New Game / Load / Quit.
///
/// Continue resolves to the most recent of the autosave and the three manual
/// slots, and is hidden entirely when nothing is saved — offering a Continue
/// that then does nothing is worse than not offering it.
/// </summary>
public partial class TitleScreen : CanvasLayer
{
    [Signal] public delegate void StartNewGameEventHandler();
    [Signal] public delegate void LoadGameEventHandler(int slot);
    [Signal] public delegate void ContinueGameEventHandler();

    private Control _root = null!;
    private Label _title = null!;
    private Label _subtitle = null!;
    private Label _menu = null!;
    private Label _hint = null!;

    private readonly List<string> _items = new();
    private int _index;

    private bool _inLoadMenu;
    private List<string?> _slots = new();
    private int _slotIndex;

    public override void _Ready()
    {
        Layer = 30;
        _root = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        AddChild(_root);
        _root.Draw += OnDraw;

        _title = MakeLabel(22);
        _subtitle = MakeLabel(10);
        _menu = MakeLabel(11);
        _hint = MakeLabel(8);

        BuildItems();
        Layout();
        GetViewport().SizeChanged += Layout;
    }

    private Label MakeLabel(int size)
    {
        var l = new Label { HorizontalAlignment = HorizontalAlignment.Center };
        l.AddThemeFontSizeOverride("font_size", size);
        _root.AddChild(l);
        return l;
    }

    private void BuildItems()
    {
        _items.Clear();
        if (SaveSystem.MostRecent() is not null) _items.Add("Continue");
        _items.Add("New Game");
        if (HasAnySlot()) _items.Add("Load Game");
        _items.Add("Quit");
        _index = 0;
    }

    private static bool HasAnySlot()
    {
        for (var i = 1; i <= SaveSystem.SlotCount; i++)
            if (SaveSystem.Exists(i)) return true;
        return false;
    }

    private void Layout()
    {
        var view = GetViewport().GetVisibleRect().Size;
        _root.Position = Vector2.Zero;
        _root.Size = view;

        _title.Position = new Vector2(0, view.Y * 0.16f);
        _title.Size = new Vector2(view.X, 30);
        _subtitle.Position = new Vector2(0, view.Y * 0.16f + 30);
        _subtitle.Size = new Vector2(view.X, 16);
        _menu.Position = new Vector2(0, view.Y * 0.48f);
        _menu.Size = new Vector2(view.X, 80);
        _hint.Position = new Vector2(0, view.Y - 16);
        _hint.Size = new Vector2(view.X, 12);

        Refresh();
    }

    private void Refresh()
    {
        _title.Text = "ASHVALE";
        _subtitle.Text = "Act 1 — Roots in Ash";

        if (_inLoadMenu)
        {
            var lines = new List<string>();
            for (var i = 0; i < _slots.Count; i++)
            {
                var marker = i == _slotIndex ? ">" : " ";
                lines.Add(_slots[i] is { } s ? $"{marker} Slot {i + 1}: {s}" : $"{marker} Slot {i + 1}: empty");
            }
            _menu.Text = string.Join("\n", lines);
            _hint.Text = "[Z] load   [X] back";
        }
        else
        {
            var lines = new List<string>();
            for (var i = 0; i < _items.Count; i++)
                lines.Add(i == _index ? $"> {_items[i]}" : $"  {_items[i]}");
            _menu.Text = string.Join("\n", lines);
            _hint.Text = "arrows / WASD to choose   [Z] select";
        }

        _root.QueueRedraw();
    }

    public override void _Input(InputEvent @event)
    {
        if (!Visible) return;

        var moved = 0;
        if (@event.IsActionPressed("move_up")) moved = -1;
        else if (@event.IsActionPressed("move_down")) moved = 1;

        if (moved != 0)
        {
            if (_inLoadMenu) _slotIndex = Wrap(_slotIndex + moved, _slots.Count);
            else _index = Wrap(_index + moved, _items.Count);
            Refresh();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event.IsActionPressed("cancel") && _inLoadMenu)
        {
            _inLoadMenu = false;
            Refresh();
            GetViewport().SetInputAsHandled();
            return;
        }

        if (!@event.IsActionPressed("confirm")) return;
        GetViewport().SetInputAsHandled();

        if (_inLoadMenu)
        {
            if (_slots[_slotIndex] is not null) EmitSignal(SignalName.LoadGame, _slotIndex + 1);
            return;
        }

        switch (_items[_index])
        {
            case "Continue": EmitSignal(SignalName.ContinueGame); break;
            case "New Game": EmitSignal(SignalName.StartNewGame); break;
            case "Load Game":
                _slots = SaveSystem.SlotSummaries();
                _slotIndex = 0;
                _inLoadMenu = true;
                Refresh();
                break;
            default: GetTree().Quit(); break;
        }
    }

    private static int Wrap(int v, int n) => n <= 0 ? 0 : ((v % n) + n) % n;

    /// <summary>Re-reads saves; call when returning to the title.</summary>
    public void RefreshSaves()
    {
        _inLoadMenu = false;
        BuildItems();
        Refresh();
    }

    private void OnDraw()
    {
        var view = _root.Size;
        _root.DrawRect(new Rect2(Vector2.Zero, view), new Color("#0e0b11"));

        // A horizon of ash and a banked ember glow, so the title screen carries
        // the setting rather than being bare text on black.
        var horizon = view.Y * 0.72f;
        _root.DrawRect(new Rect2(0, horizon, view.X, view.Y - horizon), new Color("#191320"));
        for (var i = 0; i < 5; i++)
        {
            var t = i / 5f;
            _root.DrawRect(new Rect2(0, horizon - 3 + i, view.X, 1),
                           new Color(0.82f, 0.32f, 0.16f, 0.16f * (1f - t)));
        }
        _root.DrawRect(new Rect2(0, view.Y * 0.16f + 48, view.X, 1),
                       new Color(0.82f, 0.70f, 0.29f, 0.45f));
    }
}
