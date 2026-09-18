using System.Collections.Generic;
using System.Linq;
using Godot;
using Ashvale.Battle;
using Ashvale.Core;

namespace Ashvale.UI;

/// <summary>
/// The bag: salves, revives, bond orbs and the nine TMs.
///
/// Orbs are listed but refused outside battle rather than hidden, so the player
/// can see they own them and learns where they work.
/// </summary>
public sealed partial class BagScreen : MenuScreen
{
    public GameState State { get; init; } = null!;

    private List<string> _ids = new();
    private string? _notice;

    protected override int Count => System.Math.Max(1, _ids.Count);
    protected override string Title => $"Bag   {State.Cinders} cinders";
    protected override string Hint => "[Z] use   [X] back";

    protected override void BuildExtra() => Rebuild();

    private void Rebuild()
    {
        _ids = State.Bag.Where(kv => kv.Value > 0)
                        .Select(kv => kv.Key)
                        .Where(GameData.Items.ContainsKey)
                        .OrderBy(id => GameData.GetItem(id).Kind)
                        .ThenBy(id => GameData.GetItem(id).Name)
                        .ToList();
    }

    protected override string BuildBody() => "";

    protected override void OnCursorMoved() => _notice = null;

    protected override void OnConfirm()
    {
        if (_ids.Count == 0) { Close(); return; }
        var itemId = _ids[Mathf.Clamp(Cursor, 0, _ids.Count - 1)];
        var item = GameData.GetItem(itemId);

        if (item.Kind is "capture" or "tool")
        {
            _notice = item.Kind == "tool"
                ? $"{item.Name} works out in the world, not from here."
                : $"{item.Name} only works on a wild Wyldkin.";
            Refresh();
            return;
        }

        OpenChild(new PartyScreen
        {
            State = State,
            Prompt = $"Use {item.Name} on which?",
            OnPick = index => Apply(itemId, index),
        });
    }

    private void Apply(string itemId, int partyIndex)
    {
        if (partyIndex < 0 || partyIndex >= State.LiveParty.Count) return;
        var item = GameData.GetItem(itemId);
        var target = State.LiveParty[partyIndex];

        switch (item.Kind)
        {
            case "heal":
                if (target.IsFainted)
                {
                    _notice = $"{target.DisplayName} has fainted — use a Revive Ember.";
                    break;
                }
                if (target.Hp >= target.MaxHp)
                {
                    _notice = $"{target.DisplayName} is already at full health.";
                    break;
                }
                var healed = System.Math.Min((int)item.Power, target.MaxHp - target.Hp);
                target.Hp += healed;
                State.TakeItem(itemId);
                _notice = $"{target.DisplayName} recovered {healed} HP.";
                break;

            case "revive":
                if (!target.IsFainted)
                {
                    _notice = $"{target.DisplayName} has not fainted.";
                    break;
                }
                target.Hp = System.Math.Max(1, (int)(target.MaxHp * item.Power));
                target.Ailment = Ailment.None;
                target.SleepTurns = 0;
                State.TakeItem(itemId);
                _notice = $"{target.DisplayName} is back on its feet.";
                break;

            case "tm":
                TeachTm(itemId, item, target);
                return;   // TeachTm refreshes once its own flow settles
        }

        Rebuild();
        Refresh();
    }

    private void TeachTm(string itemId, ItemDef item, Wyldkin target)
    {
        if (item.Move is not { } moveId || !GameData.Moves.ContainsKey(moveId))
        {
            _notice = $"{item.Name} is blank.";
            Refresh();
            return;
        }

        var move = GameData.GetMove(moveId);

        if (target.Moves.Any(m => m.MoveId == moveId))
        {
            _notice = $"{target.DisplayName} already knows {move.Name}.";
            Refresh();
            return;
        }

        // A free slot needs no choice; a full set does.
        if (target.Moves.Count < 4)
        {
            target.Moves.Add(new MoveSlot { MoveId = moveId, Pp = move.Pp, MaxPp = move.Pp });
            State.TakeItem(itemId);
            _notice = $"{target.DisplayName} learned {move.Name}!";
            Rebuild();
            Refresh();
            return;
        }

        OpenChild(new MovePickScreen
        {
            Subject = target,
            IncomingMoveId = moveId,
            OnPick = slot =>
            {
                if (slot >= 0)
                {
                    var replaced = target.Moves[slot].Def.Name;
                    target.Moves[slot] = new MoveSlot { MoveId = moveId, Pp = move.Pp, MaxPp = move.Pp };
                    State.TakeItem(itemId);
                    _notice = $"{target.DisplayName} forgot {replaced} and learned {move.Name}!";
                }
                Rebuild();
                Refresh();
            },
        });
    }

    protected override void OnDrawPanel(CanvasItem ci, Rect2 p)
    {
        var font = ThemeDB.FallbackFont;

        if (_ids.Count == 0)
        {
            ci.DrawString(font, p.Position + new Vector2(8, 34), "Your bag is empty.",
                          HorizontalAlignment.Left, -1, 9, Ui.Dim);
            return;
        }

        var rowH = 14f;
        var top = p.Position.Y + 20;
        var visible = Mathf.FloorToInt((p.Size.Y - 56) / rowH);
        var first = Mathf.Clamp(Cursor - visible / 2, 0, Mathf.Max(0, _ids.Count - visible));

        for (var row = 0; row < visible && first + row < _ids.Count; row++)
        {
            var i = first + row;
            var id = _ids[i];
            var item = GameData.GetItem(id);
            var y = top + row * rowH;
            var selected = i == Cursor;

            if (selected)
                ci.DrawRect(new Rect2(p.Position.X + 6, y, p.Size.X - 12, rowH - 1),
                            new Color(1f, 1f, 1f, 0.09f));

            ci.DrawString(font, new Vector2(p.Position.X + 8, y + 10),
                          (selected ? "> " : "  ") + item.Name,
                          HorizontalAlignment.Left, -1, 9, selected ? Ui.Accent : Ui.Ink);
            ci.DrawString(font, new Vector2(p.End.X - 30, y + 10), $"x{State.ItemCount(id)}",
                          HorizontalAlignment.Left, -1, 9, Ui.Dim);
        }

        // Description of the highlighted item, plus the last action's result.
        var selId = _ids[Mathf.Clamp(Cursor, 0, _ids.Count - 1)];
        var desc = GameData.GetItem(selId).Desc;
        ci.DrawRect(new Rect2(p.Position.X + 6, p.End.Y - 34, p.Size.X - 12, 1), Ui.PanelEdge);
        ci.DrawMultilineString(font, new Vector2(p.Position.X + 8, p.End.Y - 24), desc,
                               HorizontalAlignment.Left, p.Size.X - 16, 8, 2, Ui.Dim);
        if (_notice is { } msg)
            ci.DrawMultilineString(font, new Vector2(p.Position.X + 8, p.End.Y - 8), msg,
                                   HorizontalAlignment.Left, p.Size.X - 16, 8, 1, Ui.Accent);
    }
}

/// <summary>
/// Which of four known moves to give up. Shown only when a TM cannot be
/// slotted for free, and always offers backing out — a TM is consumed on
/// confirm, so an accidental overwrite would cost the item too.
/// </summary>
public sealed partial class MovePickScreen : MenuScreen
{
    public Wyldkin Subject { get; init; } = null!;
    public string IncomingMoveId { get; init; } = "";
    public System.Action<int> OnPick { get; init; } = _ => { };

    protected override int Count => Subject.Moves.Count + 1;   // +1 for "Don't learn it"
    protected override string Title => "Forget which move?";
    protected override string Hint => "[Z] confirm   [X] cancel";

    protected override string BuildBody() => "";

    protected override void OnConfirm()
    {
        var pick = Cursor >= Subject.Moves.Count ? -1 : Cursor;
        Close();
        OnPick(pick);
    }

    protected override void OnCancel()
    {
        Close();
        OnPick(-1);
    }

    protected override void OnDrawPanel(CanvasItem ci, Rect2 p)
    {
        var font = ThemeDB.FallbackFont;
        var incoming = GameData.GetMove(IncomingMoveId);

        ci.DrawString(font, p.Position + new Vector2(8, 28),
                      $"Learning {incoming.Name}  ({incoming.Type}, pow {incoming.Power}, acc {incoming.Accuracy})",
                      HorizontalAlignment.Left, -1, 8, Ui.Accent);

        for (var i = 0; i < Subject.Moves.Count; i++)
        {
            var slot = Subject.Moves[i];
            var def = slot.Def;
            var y = p.Position.Y + 42 + i * 20;
            var selected = i == Cursor;
            var row = new Rect2(p.Position.X + 6, y, p.Size.X - 12, 18);
            ci.DrawRect(row, selected ? new Color(1f, 1f, 1f, 0.09f) : new Color(0f, 0f, 0f, 0.22f));
            ci.DrawRect(new Rect2(row.Position.X, y, 2, 18), GameData.TypeColor(def.Type));
            ci.DrawString(font, new Vector2(row.Position.X + 6, y + 8),
                          (selected ? "> " : "  ") + def.Name,
                          HorizontalAlignment.Left, -1, 9, selected ? Ui.Accent : Ui.Ink);
            ci.DrawString(font, new Vector2(row.Position.X + 6, y + 16),
                          $"{def.Type}   pow {(def.Power > 0 ? def.Power.ToString() : "—")}   PP {slot.Pp}/{slot.MaxPp}",
                          HorizontalAlignment.Left, -1, 7, Ui.Dim);
        }

        var lastY = p.Position.Y + 42 + Subject.Moves.Count * 20;
        var lastSelected = Cursor >= Subject.Moves.Count;
        ci.DrawString(font, new Vector2(p.Position.X + 12, lastY + 10),
                      (lastSelected ? "> " : "  ") + $"Don't learn {incoming.Name}",
                      HorizontalAlignment.Left, -1, 9, lastSelected ? Ui.Accent : Ui.Dim);
    }
}
