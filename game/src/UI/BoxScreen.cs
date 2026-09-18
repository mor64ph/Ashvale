using Godot;
using Ashvale.Core;

namespace Ashvale.UI;

/// <summary>
/// The reserve: Wyldkin bonded while the party was full.
///
/// Before this screen existed those captures were written to the save and could
/// never be recovered — the only way back into the party is from here.
/// </summary>
public sealed partial class BoxScreen : MenuScreen
{
    public GameState State { get; init; } = null!;

    private string? _notice;

    protected override int Count => System.Math.Max(1, State.ReserveCount);
    protected override string Title => $"Reserve   ({State.ReserveCount} held)";
    protected override string Hint => "[Z] take into party   [X] back";

    protected override string BuildBody() => "";

    protected override void OnCursorMoved() => _notice = null;

    protected override void OnConfirm()
    {
        if (State.ReserveCount == 0) { Close(); return; }

        var index = Mathf.Clamp(Cursor, 0, State.ReserveCount - 1);
        var name = State.ReserveAt(index).DisplayName;

        _notice = State.Withdraw(index)
            ? $"{name} rejoined the party."
            : "Your party is full — send one to the reserve first.";
        Refresh();
    }

    protected override void OnDrawPanel(CanvasItem ci, Rect2 p)
    {
        var font = ThemeDB.FallbackFont;

        if (State.ReserveCount == 0)
        {
            ci.DrawString(font, p.Position + new Vector2(8, 34),
                          "Nothing in reserve.", HorizontalAlignment.Left, -1, 9, Ui.Dim);
            ci.DrawString(font, p.Position + new Vector2(8, 46),
                          "Wyldkin bonded while your party is full wait here.",
                          HorizontalAlignment.Left, -1, 8, Ui.Dim);
            return;
        }

        var rowH = 18f;
        var top = p.Position.Y + 20;
        var visible = Mathf.FloorToInt((p.Size.Y - 44) / rowH);
        var first = Mathf.Clamp(Cursor - visible / 2, 0, Mathf.Max(0, State.ReserveCount - visible));

        for (var row = 0; row < visible && first + row < State.ReserveCount; row++)
        {
            var i = first + row;
            var w = State.ReserveAt(i);
            var y = top + row * rowH;
            var selected = i == Cursor;

            if (selected)
                ci.DrawRect(new Rect2(p.Position.X + 6, y, p.Size.X - 12, rowH - 1),
                            new Color(1f, 1f, 1f, 0.09f));

            if (Ui.SpriteFor(w.SpeciesId) is { } tex)
                ci.DrawTextureRect(tex, new Rect2(p.Position.X + 8, y + 1, 15, 15), false);

            ci.DrawString(font, new Vector2(p.Position.X + 27, y + 12),
                          (selected ? "> " : "  ") + $"{w.DisplayName}   Lv{w.Level}",
                          HorizontalAlignment.Left, -1, 9, selected ? Ui.Accent : Ui.Ink);

            var frac = w.MaxHp > 0 ? w.Hp / (double)w.MaxHp : 0.0;
            Ui.DrawBar(ci, new Rect2(p.End.X - 76, y + 6, 50, 6), frac, Ui.HpColour(frac));
            ci.DrawString(font, new Vector2(p.End.X - 24, y + 12),
                          string.Join("/", w.Species.Types), HorizontalAlignment.Left, -1, 8, Ui.Dim);
        }

        if (_notice is { } msg)
            ci.DrawString(font, new Vector2(p.Position.X + 8, p.End.Y - 14), msg,
                          HorizontalAlignment.Left, -1, 8, Ui.Accent);
    }
}
