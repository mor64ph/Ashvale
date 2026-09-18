using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Ashvale.Battle;
using Ashvale.Core;

namespace Ashvale.UI;

/// <summary>
/// The bag, split into pockets: Restore, Orbs, Tonics, Gear, Field, TMs and
/// Salvage. Left/right changes pocket, up/down moves within it.
///
/// One flat alphabetical list was fine for fourteen items and is not fine for
/// sixty — the orb you want is nine rows below the TM you don't.
///
/// Orbs and tonics are listed but refused outside battle rather than hidden,
/// so the player can see they own them and learns where they work.
/// </summary>
public sealed partial class BagScreen : MenuScreen
{
    public GameState State { get; init; } = null!;

    /// <summary>Set to turn this into a one-shot item picker, e.g. choosing what to hold.</summary>
    public Action<string>? OnPickItem { get; init; }

    /// <summary>Restricts the screen to a single pocket. Used by the picker.</summary>
    public Pocket? LockPocket { get; init; }

    /// <summary>Invoked when an escape item has moved the player's saved position.</summary>
    public Action? OnTravel { get; init; }

    private readonly Dictionary<Pocket, int> _cursors = new();
    private Pocket _pocket;
    private List<string> _ids = new();
    private string? _notice;

    protected override int Count => Math.Max(1, _ids.Count);
    protected override string Title => $"Bag · {ItemRules.PocketName(_pocket)}   {State.Cinders} cinders";

    protected override string Hint => OnPickItem is not null
        ? "[Z] give   [X] cancel"
        : "[<>] pocket   [Z] use   [X] back";

    protected override bool UsesHorizontal => LockPocket is null;

    protected override void BuildExtra()
    {
        _pocket = LockPocket ?? Pocket.Restore;
        Rebuild();
    }

    private void Rebuild()
    {
        _ids = State.Bag.Where(kv => kv.Value > 0)
                        .Select(kv => kv.Key)
                        .Where(GameData.Items.ContainsKey)
                        .Where(id => ItemRules.PocketOf(GameData.GetItem(id)) == _pocket)
                        .OrderBy(id => GameData.GetItem(id).Name)
                        .ToList();
    }

    protected override void OnHorizontal(int step)
    {
        _cursors[_pocket] = Cursor;
        var all = ItemRules.AllPockets;
        _pocket = all[Ui.Wrap(Array.IndexOf(all, _pocket) + step, all.Length)];
        Rebuild();
        Cursor = _cursors.GetValueOrDefault(_pocket);
        _notice = null;
        AudioEngine.Play("cursor");
    }

    protected override string BuildBody() => "";

    protected override void OnCursorMoved() => _notice = null;

    private string? Selected =>
        _ids.Count == 0 ? null : _ids[Mathf.Clamp(Cursor, 0, _ids.Count - 1)];

    protected override void OnConfirm()
    {
        if (Selected is not { } itemId) { Close(); return; }
        var item = GameData.GetItem(itemId);

        if (OnPickItem is { } pick)
        {
            Close();
            pick(itemId);
        }

        if (item.Kind is "capture" or "tool")
        {
            _notice = item.Kind == "tool"
                ? $"{item.Name} works out in the world, not from here."
                : $"{item.Name} only works on a wild Wyldkin.";
            Refresh();
            return;
        }

        switch (item.Kind)
        {
            case "capture":
                Notify($"{item.Name} only works on a wild Wyldkin.");
                return;

            // Stat stages are wiped when a fight starts, so a tonic drunk on
            // the road is a tonic thrown away. Refuse it rather than take it.
            case "boost":
                Notify($"{item.Name} only does anything mid-fight.");
                return;

            case "valuable":
                Notify($"{item.Name} is salvage — worth {item.Sell} cinders, if you find a buyer.");
                return;

            case "field":
                var outcome = ItemUse.UseField(State, itemId);
                AudioEngine.Play(outcome.Consumed ? "confirm" : "deny");
                if (outcome.Consumed && item.Field == "escape")
                {
                    Close();
                    OnTravel?.Invoke();
                    return;
                }
                Rebuild();
                Notify(outcome.Message);
                return;

            case "held":
                OpenChild(new PartyScreen
                {
                    State = State,
                    Prompt = $"Give {item.Name} to which?",
                    OnPick = index => GiveHeld(itemId, index),
                });
                return;

            default:
                // Anything left has to be usable on a party member. A new
                // kind that is not falls through to here, so say so rather
                // than opening a target picker that can only fail.
                if (!item.UsableOutsideBattle) { Notify($"{item.Name} does nothing out here."); return; }
                OpenChild(new PartyScreen
                {
                    State = State,
                    Prompt = $"Use {item.Name} on which?",
                    OnPick = index => Apply(itemId, index),
                });
                return;
        }
    }

    private void Notify(string message)
    {
        _notice = message;
        Refresh();
    }

    private void GiveHeld(string itemId, int partyIndex)
    {
        if (partyIndex < 0 || partyIndex >= State.LiveParty.Count) return;
        var target = State.LiveParty[partyIndex];
        var displaced = target.HeldItem?.Name;

        if (!State.HoldItem(target, itemId)) { Notify("That cannot be held."); return; }

        AudioEngine.Play("confirm");
        Rebuild();
        Notify(displaced is null
            ? $"{target.DisplayName} is holding {GameData.GetItem(itemId).Name}."
            : $"{target.DisplayName} swapped {displaced} for {GameData.GetItem(itemId).Name}.");
    }

    private void Apply(string itemId, int partyIndex)
    {
        if (partyIndex < 0 || partyIndex >= State.LiveParty.Count) return;
        var item = GameData.GetItem(itemId);
        var target = State.LiveParty[partyIndex];

        if (item.IsTm) { TeachTm(itemId, item, target); return; }

        // A single-move PP item needs to know which move before it can act.
        if (item.Kind == "pp" && !item.AllMoves)
        {
            if (target.Moves.Count == 0) { Notify($"{target.DisplayName} knows no moves."); return; }
            OpenChild(new MoveRestoreScreen
            {
                Subject = target,
                ItemName = item.Name,
                OnPick = slot =>
                {
                    if (slot >= 0) Resolve(ItemUse.UseOn(State, itemId, target, slot));
                    else Refresh();
                },
            });
            return;
        }

        Resolve(ItemUse.UseOn(State, itemId, target));
    }

    private void Resolve(ItemOutcome outcome)
    {
        AudioEngine.Play(outcome.Consumed ? "heal" : "deny");
        Rebuild();
        Notify(outcome.Message);
    }

    private void TeachTm(string itemId, ItemDef item, Wyldkin target)
    {
        if (item.Move is not { } moveId || !GameData.Moves.ContainsKey(moveId))
        {
            Notify($"{item.Name} is blank.");
            return;
        }

        var move = GameData.GetMove(moveId);

        if (target.Moves.Any(m => m.MoveId == moveId))
        {
            Notify($"{target.DisplayName} already knows {move.Name}.");
            return;
        }

        // A free slot needs no choice; a full set does.
        if (target.Moves.Count < 4)
        {
            target.Moves.Add(new MoveSlot { MoveId = moveId, Pp = move.Pp, MaxPp = move.Pp });
            State.TakeItem(itemId);
            Rebuild();
            Notify($"{target.DisplayName} learned {move.Name}!");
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

        DrawTabs(ci, p, font);

        if (_ids.Count == 0)
        {
            ci.DrawString(font, p.Position + new Vector2(8, 50), "Nothing in this pocket.",
                          HorizontalAlignment.Left, -1, 9, Ui.Dim);
            return;
        }

        var rowH = 14f;
        var top = p.Position.Y + 34;
        var visible = Mathf.FloorToInt((p.Size.Y - 72) / rowH);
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

            // Held gear the party is already wearing is still in the bag list
            // only if spare copies exist, so the count is what matters here.
            ci.DrawString(font, new Vector2(p.End.X - 30, y + 10), $"x{State.ItemCount(id)}",
                          HorizontalAlignment.Left, -1, 9, Ui.Dim);
        }

        if (_ids.Count > visible)
            ci.DrawString(font, new Vector2(p.End.X - 30, p.Position.Y + 26),
                          $"{Cursor + 1}/{_ids.Count}", HorizontalAlignment.Left, -1, 7, Ui.Dim);

        var desc = GameData.GetItem(_ids[Mathf.Clamp(Cursor, 0, _ids.Count - 1)]).Desc;
        ci.DrawRect(new Rect2(p.Position.X + 6, p.End.Y - 34, p.Size.X - 12, 1), Ui.PanelEdge);
        ci.DrawMultilineString(font, new Vector2(p.Position.X + 8, p.End.Y - 24), desc,
                               HorizontalAlignment.Left, p.Size.X - 16, 8, 2, Ui.Dim);
        if (_notice is { } msg)
            ci.DrawMultilineString(font, new Vector2(p.Position.X + 8, p.End.Y - 8), msg,
                                   HorizontalAlignment.Left, p.Size.X - 16, 8, 1, Ui.Accent);
    }

    /// <summary>
    /// The pocket strip. Every pocket is drawn even when empty, so the tabs do
    /// not reshuffle under the cursor as the bag fills and empties.
    /// </summary>
    private void DrawTabs(CanvasItem ci, Rect2 p, Font font)
    {
        // Below the panel's title rule at +14, not through it.
        var x = p.Position.X + 8;
        var y = p.Position.Y + 26;

        foreach (var pocket in ItemRules.AllPockets)
        {
            if (LockPocket is { } only && pocket != only) continue;

            var label = ItemRules.PocketName(pocket);
            var w = font.GetStringSize(label, fontSize: 8).X;
            var current = pocket == _pocket;
            if (current)
                ci.DrawRect(new Rect2(x - 2, y - 7, w + 4, 10), new Color(1f, 1f, 1f, 0.11f));
            ci.DrawString(font, new Vector2(x, y), label, HorizontalAlignment.Left, -1, 8,
                          current ? Ui.Accent : Ui.Dim);
            x += w + 9;
        }
    }
}

/// <summary>Which move a PP item should top up. Always offers backing out.</summary>
public sealed partial class MoveRestoreScreen : MenuScreen
{
    public Wyldkin Subject { get; init; } = null!;
    public string ItemName { get; init; } = "";
    public Action<int> OnPick { get; init; } = _ => { };

    protected override int Count => Subject.Moves.Count + 1;
    protected override string Title => $"{ItemName} — restore which move?";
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

        for (var i = 0; i < Subject.Moves.Count; i++)
        {
            var slot = Subject.Moves[i];
            var def = slot.Def;
            var y = p.Position.Y + 24 + i * 20;
            var selected = i == Cursor;
            var row = new Rect2(p.Position.X + 6, y, p.Size.X - 12, 18);
            ci.DrawRect(row, selected ? new Color(1f, 1f, 1f, 0.09f) : new Color(0f, 0f, 0f, 0.22f));
            ci.DrawRect(new Rect2(row.Position.X, y, 2, 18), GameData.TypeColor(def.Type));
            ci.DrawString(font, new Vector2(row.Position.X + 6, y + 12),
                          (selected ? "> " : "  ") + def.Name,
                          HorizontalAlignment.Left, -1, 9, selected ? Ui.Accent : Ui.Ink);
            ci.DrawString(font, new Vector2(row.End.X - 52, y + 12),
                          $"PP {slot.Pp}/{slot.MaxPp}", HorizontalAlignment.Left, -1, 8,
                          slot.Pp < slot.MaxPp ? Ui.Accent : Ui.Dim);
        }

        var lastY = p.Position.Y + 24 + Subject.Moves.Count * 20;
        var lastSelected = Cursor >= Subject.Moves.Count;
        ci.DrawString(font, new Vector2(p.Position.X + 12, lastY + 12),
                      (lastSelected ? "> " : "  ") + "Don't use it",
                      HorizontalAlignment.Left, -1, 9, lastSelected ? Ui.Accent : Ui.Dim);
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
    public Action<int> OnPick { get; init; } = _ => { };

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
