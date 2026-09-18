using System.Collections.Generic;
using System.Linq;
using Godot;
using Ashvale.Battle;
using Ashvale.Core;

namespace Ashvale.UI;

/// <summary>
/// The detail sheet for one Wyldkin: sprite, types, HP and XP meters, stats and
/// the four move slots with their own PP. Read-only — it is reached from the
/// party screen, which owns the actions.
/// </summary>
public sealed partial class SummaryScreen : MenuScreen
{
    public Wyldkin Subject { get; init; } = null!;

    protected override int Count => 0;
    protected override string Title =>
        $"{Subject.DisplayName}   Lv{Subject.Level}   {string.Join(" / ", Subject.Species.Types)}";
    protected override string Hint => "[X] back";

    protected override string BuildBody() => "";

    protected override void OnConfirm() => Close();

    protected override void OnDrawPanel(CanvasItem ci, Rect2 p)
    {
        var font = ThemeDB.FallbackFont;
        var sp = Subject.Species;

        // --- sprite, framed, top-left ------------------------------------
        var box = new Rect2(p.Position + new Vector2(6, 20), new Vector2(68, 68));
        ci.DrawRect(box, new Color(0f, 0f, 0f, 0.35f));
        ci.DrawRect(box, Ui.PanelEdge, filled: false, width: 1f);
        // One 64px target for every resolution: 32px art doubles, 64px is 1:1,
        // Corium's 128px halves. All three stay pixel-aligned.
        if (Ui.SpriteFor(Subject.SpeciesId) is { } tex)
            ci.DrawTextureRect(tex, new Rect2(box.Position + new Vector2(2, 2), new Vector2(64, 64)), false);

        // Type chips under the sprite.
        var chipY = box.End.Y + 3;
        var chipX = box.Position.X;
        foreach (var t in sp.Types)
        {
            var w = font.GetStringSize(t, fontSize: 8).X + 6;
            var chip = new Rect2(chipX, chipY, w, 10);
            ci.DrawRect(chip, GameData.TypeColor(t) * new Color(1f, 1f, 1f, 0.75f));
            ci.DrawString(font, new Vector2(chipX + 3, chipY + 8), t,
                          HorizontalAlignment.Left, -1, 8, new Color("#120e16"));
            chipX += w + 3;
        }

        // --- meters, right of the sprite ---------------------------------
        var col = p.Position.X + 84;
        var width = p.Size.X - 90;
        var y = p.Position.Y + 22;

        var hpFrac = Subject.MaxHp > 0 ? Subject.Hp / (double)Subject.MaxHp : 0.0;
        ci.DrawString(font, new Vector2(col, y + 7), "HP", HorizontalAlignment.Left, -1, 8, Ui.Dim);
        Ui.DrawBar(ci, new Rect2(col + 18, y, width - 70, 8), hpFrac, Ui.HpColour(hpFrac));
        ci.DrawString(font, new Vector2(col + width - 48, y + 7),
                      $"{Subject.Hp}/{Subject.MaxHp}", HorizontalAlignment.Left, -1, 8, Ui.Ink);

        y += 13;
        ci.DrawString(font, new Vector2(col, y + 7), "XP", HorizontalAlignment.Left, -1, 8, Ui.Dim);
        Ui.DrawBar(ci, new Rect2(col + 18, y, width - 70, 6), Subject.XpProgress(), Ui.Accent);
        ci.DrawString(font, new Vector2(col + width - 48, y + 7),
                      Subject.Level >= 100 ? "MAX" : $"{(int)(Subject.XpProgress() * 100)}%",
                      HorizontalAlignment.Left, -1, 8, Ui.Ink);

        // --- stats -------------------------------------------------------
        y += 16;
        var stats = new (string, int)[]
        {
            ("ATK", Subject.Atk), ("DEF", Subject.Def),
            ("SP.A", Subject.SpAtk), ("SP.D", Subject.SpDef),
            ("SPD", Subject.Spd),
        };
        foreach (var (name, value) in stats)
        {
            ci.DrawString(font, new Vector2(col, y + 7), name, HorizontalAlignment.Left, -1, 8, Ui.Dim);
            ci.DrawString(font, new Vector2(col + 30, y + 7), value.ToString(),
                          HorizontalAlignment.Right, 22, 8, Ui.Ink);
            // Base stat as a faint reference, so growth is legible.
            Ui.DrawBar(ci, new Rect2(col + 58, y + 1, 60, 5), value / 140.0, Ui.PanelEdge * 1.6f);
            y += 9;
        }

        if (Ui.AilmentTag(Subject.Ailment) is { Length: > 0 } tag)
            ci.DrawString(font, new Vector2(col + 128, p.Position.Y + 51), tag,
                          HorizontalAlignment.Left, -1, 8, Ui.Bad);

        ci.DrawString(font, new Vector2(col, p.Position.Y + 96), "HELD",
                      HorizontalAlignment.Left, -1, 8, Ui.Dim);
        ci.DrawString(font, new Vector2(col + 30, p.Position.Y + 96),
                      Subject.HeldItem?.Name ?? "—", HorizontalAlignment.Left, -1, 8,
                      Subject.HeldItem is null ? Ui.Dim : Ui.Accent);

        // --- moves -------------------------------------------------------
        // No "MOVES" header: it sat at the same height as the type chips
        // under the sprite and the two drew through each other. The four
        // framed, type-barred rows below need no label.
        var moveTop = p.Position.Y + 100;

        for (var i = 0; i < 4; i++)
        {
            var rowY = moveTop + 6 + i * 20;
            var row = new Rect2(p.Position.X + 6, rowY, p.Size.X - 12, 18);
            ci.DrawRect(row, new Color(0f, 0f, 0f, 0.22f));

            if (i >= Subject.Moves.Count)
            {
                ci.DrawString(font, new Vector2(row.Position.X + 5, rowY + 12), "—",
                              HorizontalAlignment.Left, -1, 8, Ui.Dim);
                continue;
            }

            var slot = Subject.Moves[i];
            var def = slot.Def;
            ci.DrawRect(new Rect2(row.Position.X, rowY, 2, 18), GameData.TypeColor(def.Type));
            ci.DrawString(font, new Vector2(row.Position.X + 6, rowY + 8), def.Name,
                          HorizontalAlignment.Left, -1, 9, Ui.Ink);
            ci.DrawString(font, new Vector2(row.Position.X + 6, rowY + 16),
                          $"{def.Type}   pow {(def.Power > 0 ? def.Power.ToString() : "—")}   acc {def.Accuracy}",
                          HorizontalAlignment.Left, -1, 7, Ui.Dim);

            var ppFrac = slot.MaxPp > 0 ? slot.Pp / (double)slot.MaxPp : 0.0;
            ci.DrawString(font, new Vector2(row.End.X - 52, rowY + 12),
                          $"PP {slot.Pp}/{slot.MaxPp}", HorizontalAlignment.Left, -1, 8,
                          slot.Pp == 0 ? Ui.Bad : Ui.Ink);
            Ui.DrawBar(ci, new Rect2(row.End.X - 52, rowY + 14, 46, 3), ppFrac,
                       slot.Pp == 0 ? Ui.Bad : Ui.Good);
        }
    }
}
