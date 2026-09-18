using System.Collections.Generic;
using System.Linq;
using Godot;
using Ashvale.Core;

namespace Ashvale.UI;

/// <summary>
/// The Kinlog: all 100 species in dex order, with the sprite and entry text
/// revealed only once a species has been seen.
///
/// Unseen rows still occupy their slot and show the number, so the roster's
/// shape and the gaps in it are both visible — a list that hides what you have
/// not found tells you nothing about what is left.
/// </summary>
public sealed partial class KinlogScreen : MenuScreen
{
    public GameState State { get; init; } = null!;

    private List<Species> _all = new();

    protected override int Count => System.Math.Max(1, _all.Count);
    protected override string Title =>
        $"Kinlog   {State.Bonded.Count} bonded / {State.Seen.Count} seen / {_all.Count}";
    protected override string Hint => "[X] back";

    protected override void BuildExtra() =>
        _all = GameData.Species.Values.OrderBy(s => s.Dex).ToList();

    protected override string BuildBody() => "";

    protected override void OnConfirm() { }

    protected override void OnDrawPanel(CanvasItem ci, Rect2 p)
    {
        if (_all.Count == 0) return;
        var font = ThemeDB.FallbackFont;

        // Two panes: a scrolling list on the left, the selected entry on the right.
        var listW = p.Size.X * 0.42f;
        var rowH = 11f;
        var top = p.Position.Y + 20;
        var visible = Mathf.FloorToInt((p.Size.Y - 34) / rowH);
        var first = Mathf.Clamp(Cursor - visible / 2, 0, Mathf.Max(0, _all.Count - visible));

        for (var row = 0; row < visible && first + row < _all.Count; row++)
        {
            var i = first + row;
            var sp = _all[i];
            var seen = State.Seen.Contains(sp.Id);
            var bonded = State.Bonded.Contains(sp.Id);
            var y = top + row * rowH;
            var selected = i == Cursor;

            if (selected)
                ci.DrawRect(new Rect2(p.Position.X + 6, y, listW, rowH - 1),
                            new Color(1f, 1f, 1f, 0.09f));

            var label = seen ? sp.Name : "-----";
            var colour = selected ? Ui.Accent : seen ? Ui.Ink : Ui.Dim;
            ci.DrawString(font, new Vector2(p.Position.X + 9, y + 8),
                          $"{sp.Dex:000}  {label}", HorizontalAlignment.Left, -1, 8, colour);
            if (bonded)
                ci.DrawString(font, new Vector2(p.Position.X + listW - 8, y + 8), "*",
                              HorizontalAlignment.Left, -1, 8, Ui.Accent);
        }

        ci.DrawRect(new Rect2(p.Position.X + listW + 8, p.Position.Y + 18, 1, p.Size.Y - 32),
                    Ui.PanelEdge);

        DrawEntry(ci, p, font, _all[Mathf.Clamp(Cursor, 0, _all.Count - 1)],
                  new Rect2(p.Position.X + listW + 14, p.Position.Y + 20,
                            p.Size.X - listW - 22, p.Size.Y - 34));
    }

    private void DrawEntry(CanvasItem ci, Rect2 p, Font font, Species sp, Rect2 area)
    {
        var seen = State.Seen.Contains(sp.Id);

        if (!seen)
        {
            ci.DrawString(font, area.Position + new Vector2(0, 30),
                          "No record yet.", HorizontalAlignment.Left, -1, 9, Ui.Dim);
            ci.DrawString(font, area.Position + new Vector2(0, 42),
                          $"Entry {sp.Dex:000} of {_all.Count}.", HorizontalAlignment.Left, -1, 8, Ui.Dim);
            return;
        }

        var box = new Rect2(area.Position, new Vector2(68, 68));
        ci.DrawRect(box, new Color(0f, 0f, 0f, 0.35f));
        ci.DrawRect(box, Ui.PanelEdge, filled: false, width: 1f);
        if (Ui.SpriteFor(sp.Id) is { } tex)
            ci.DrawTextureRect(tex, new Rect2(box.Position + new Vector2(2, 2), new Vector2(64, 64)), false);

        var x = box.End.X + 6;
        ci.DrawString(font, new Vector2(x, area.Position.Y + 10), sp.Name,
                      HorizontalAlignment.Left, -1, 10, Ui.Ink);

        var chipX = x;
        foreach (var t in sp.Types)
        {
            var w = font.GetStringSize(t, fontSize: 8).X + 6;
            ci.DrawRect(new Rect2(chipX, area.Position.Y + 14, w, 10),
                        GameData.TypeColor(t) * new Color(1f, 1f, 1f, 0.75f));
            ci.DrawString(font, new Vector2(chipX + 3, area.Position.Y + 22), t,
                          HorizontalAlignment.Left, -1, 8, new Color("#120e16"));
            chipX += w + 3;
        }

        var stageText = sp.LineLength > 1 ? $"Stage {sp.Stage} of {sp.LineLength}" : "Standalone";
        ci.DrawString(font, new Vector2(x, area.Position.Y + 36), stageText,
                      HorizontalAlignment.Left, -1, 8, Ui.Dim);
        ci.DrawString(font, new Vector2(x, area.Position.Y + 46),
                      State.Bonded.Contains(sp.Id) ? "Bonded" : "Seen in the wild",
                      HorizontalAlignment.Left, -1, 8,
                      State.Bonded.Contains(sp.Id) ? Ui.Good : Ui.Dim);

        // Multiline, not DrawString: the latter clips to one line and silently
        // truncated every entry mid-word.
        ci.DrawMultilineString(font, new Vector2(area.Position.X, box.End.Y + 14), sp.DexText,
                               HorizontalAlignment.Left, area.Size.X, 8, 8, Ui.Ink);

        // The line this creature belongs to, so evolution is discoverable
        // without having to level one to find out.
        var line = GameData.EvolutionLine(sp.Id);
        if (line.Count > 1)
        {
            var names = line.Select(s => State.Seen.Contains(s.Id) ? s.Name : "?");
            ci.DrawString(font, new Vector2(area.Position.X, area.End.Y - 4),
                          string.Join("  >  ", names),
                          HorizontalAlignment.Left, (int)area.Size.X, 8, Ui.Dim);
        }
    }
}
