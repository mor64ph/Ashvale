using System;
using Godot;
using Ashvale.Core;

namespace Ashvale.UI;

/// <summary>
/// Settings: volume, text speed, battle animations, difficulty, and key
/// rebinding.
///
/// Left/right adjusts a row rather than confirm cycling it, so no setting can
/// only be reached by wrapping all the way round. Every change is saved
/// immediately — a settings screen with an unsaved state is a settings screen
/// that loses your choices when the game crashes.
/// </summary>
public sealed partial class OptionsScreen : MenuScreen
{
    private enum Row { Volume, TextSpeed, BattleAnims, Difficulty, Keys, ResetKeys }

    private Settings S => Settings.Current;

    /// <summary>The action awaiting a keypress, or null when not rebinding.</summary>
    private string? _capturing;
    private bool _inKeys;
    private string? _notice;

    protected override int Count => _inKeys
        ? Settings.BindableActions.Length + 1     // +1 for "Back"
        : Enum.GetValues<Row>().Length;

    protected override string Title => _inKeys ? "Controls" : "Options";

    protected override string Hint => _capturing is not null
        ? "press any key   [Esc] keep current"
        : _inKeys ? "[Z] rebind   [X] back" : "[<>] change   [Z] open   [X] back";

    protected override bool UsesHorizontal => !_inKeys;

    protected override string BuildBody() => "";

    protected override void OnCursorMoved() => _notice = null;

    // While capturing, every key belongs to the rebind — so _Input is taken
    // over entirely rather than going through the base class's action handling,
    // which would treat the new key as a menu command at the same time.
    public override void _Input(InputEvent e)
    {
        if (_capturing is { } action)
        {
            if (e is not InputEventKey { Pressed: true } key) return;
            GetViewport().SetInputAsHandled();

            var code = key.PhysicalKeycode != Key.None ? key.PhysicalKeycode : key.Keycode;
            if (code is Key.Escape)
            {
                _capturing = null;
                _notice = "Kept the existing key.";
            }
            else
            {
                S.Rebind(action, code);
                _capturing = null;
                _notice = $"{Pretty(action)} is now {OS.GetKeycodeString(code)}.";
                AudioEngine.Play("confirm");
            }
            Refresh();
            return;
        }

        base._Input(e);
    }

    protected override void OnHorizontal(int step)
    {
        switch ((Row)Cursor)
        {
            case Row.Volume:
                S.Volume = Mathf.Clamp(S.Volume + step, 0, Settings.VolLabels.Length - 1);
                AudioEngine.ApplyVolume();
                AudioEngine.Play("cursor");
                break;
            case Row.TextSpeed:
                S.TextSpeed = Cycle(Settings.SpeedOrder, S.TextSpeed, step);
                break;
            case Row.BattleAnims:
                S.BattleAnims = !S.BattleAnims;
                break;
            case Row.Difficulty:
                S.Difficulty = Cycle(Settings.DifficultyOrder, S.Difficulty, step);
                break;
            default:
                return;
        }
        S.Save();
    }

    private static string Cycle(string[] options, string current, int step)
    {
        var i = Array.IndexOf(options, current);
        if (i < 0) i = 0;
        return options[Ui.Wrap(i + step, options.Length)];
    }

    protected override void OnConfirm()
    {
        if (_inKeys)
        {
            if (Cursor >= Settings.BindableActions.Length) { LeaveKeys(); return; }
            _capturing = Settings.BindableActions[Cursor];
            _notice = null;
            Refresh();
            return;
        }

        switch ((Row)Cursor)
        {
            case Row.Keys:
                _inKeys = true;
                Cursor = 0;
                AudioEngine.Play("open");
                break;
            case Row.ResetKeys:
                S.ResetBinds();
                _notice = "Controls restored to defaults.";
                AudioEngine.Play("confirm");
                break;
            default:
                // Rows that are adjusted with left/right say so rather than
                // doing nothing when confirmed.
                _notice = "Use left and right to change this.";
                break;
        }
        Refresh();
    }

    protected override void OnCancel()
    {
        if (_capturing is not null) { _capturing = null; Refresh(); return; }
        if (_inKeys) { LeaveKeys(); return; }
        Close();
    }

    private void LeaveKeys()
    {
        _inKeys = false;
        Cursor = (int)Row.Keys;
        _notice = null;
        AudioEngine.Play("cancel");
        Refresh();
    }

    private static string Pretty(string action) => action switch
    {
        "move_up" => "Up",
        "move_down" => "Down",
        "move_left" => "Left",
        "move_right" => "Right",
        "confirm" => "Confirm",
        "cancel" => "Cancel",
        "menu" => "Menu",
        "run" => "Run",
        _ => action,
    };

    protected override void OnDrawPanel(CanvasItem ci, Rect2 p)
    {
        var font = ThemeDB.FallbackFont;
        var top = p.Position.Y + 22;
        var rowH = 15f;

        if (_inKeys)
        {
            for (var i = 0; i < Settings.BindableActions.Length; i++)
            {
                var action = Settings.BindableActions[i];
                var y = top + i * rowH;
                var selected = i == Cursor;
                DrawRow(ci, font, p, y, selected, Pretty(action),
                        _capturing == action ? "press a key..." : Settings.KeyLabel(action),
                        _capturing == action ? Ui.Accent : Ui.Ink);
            }

            var backY = top + Settings.BindableActions.Length * rowH + 4;
            var backSel = Cursor >= Settings.BindableActions.Length;
            ci.DrawString(font, new Vector2(p.Position.X + 12, backY + 10),
                          (backSel ? "> " : "  ") + "Back",
                          HorizontalAlignment.Left, -1, 9, backSel ? Ui.Accent : Ui.Dim);
        }
        else
        {
            var rows = new (string Label, string Value)[]
            {
                ("Volume", S.VolumeLabel),
                ("Text speed", Settings.Titled(S.TextSpeed)),
                ("Battle animations", S.BattleAnims ? "On" : "Off"),
                ("Difficulty", $"{Settings.Titled(S.Difficulty)}  ({S.DifficultyOffset:+0;-0;0} lv)"),
                ("Controls", "open"),
                ("Reset controls", ""),
            };

            for (var i = 0; i < rows.Length; i++)
                DrawRow(ci, font, p, top + i * rowH, i == Cursor, rows[i].Label, rows[i].Value, Ui.Ink);

            // Volume as a meter too: five named steps are hard to compare as words.
            var volY = top + 3;
            for (var i = 1; i < Settings.VolLabels.Length; i++)
                ci.DrawRect(new Rect2(p.End.X - 52 + i * 7, volY, 5, 7),
                            i <= S.Volume ? Ui.Accent : Ui.PanelEdge);
        }

        if (_notice is { } msg)
            ci.DrawString(font, new Vector2(p.Position.X + 8, p.End.Y - 14), msg,
                          HorizontalAlignment.Left, -1, 8, Ui.Accent);
    }

    private static void DrawRow(CanvasItem ci, Font font, Rect2 p, float y, bool selected,
                                string label, string value, Color valueColour)
    {
        if (selected)
            ci.DrawRect(new Rect2(p.Position.X + 6, y, p.Size.X - 12, RowHeight),
                        new Color(1f, 1f, 1f, 0.09f));

        ci.DrawString(font, new Vector2(p.Position.X + 12, y + 10),
                      (selected ? "> " : "  ") + label,
                      HorizontalAlignment.Left, -1, 9, selected ? Ui.Accent : Ui.Ink);

        if (value.Length > 0)
            ci.DrawString(font, new Vector2(p.Position.X + p.Size.X * 0.52f, y + 10), value,
                          HorizontalAlignment.Left, -1, 9, valueColour);
    }

    private const float RowHeight = 13f;
}
