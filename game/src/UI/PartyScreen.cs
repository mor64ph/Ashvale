using System;
using Godot;
using Ashvale.Battle;
using Ashvale.Core;

namespace Ashvale.UI;

/// <summary>
/// The party list: six slots with HP meters, opening a summary, reordering, or
/// sending a member to the reserve.
///
/// Doubles as a target picker. When <see cref="OnPick"/> is set the screen
/// selects a member and closes instead of showing the action menu, so the bag
/// and the box can both reuse it rather than each drawing its own party list.
/// </summary>
public sealed partial class PartyScreen : MenuScreen
{
    public GameState State { get; init; } = null!;

    /// <summary>Set to turn this into a one-shot target picker.</summary>
    public Action<int>? OnPick { get; init; }

    /// <summary>Shown above the list in picker mode, e.g. "Use Salve on which?"</summary>
    public string? Prompt { get; init; }

    /// <summary>
    /// Built per member: the held-item row is "Take" or "Give" depending on
    /// whether they are already carrying something.
    /// </summary>
    private string[] Actions
    {
        get
        {
            var index = Math.Clamp(_memberCursor, 0, Math.Max(0, State.LiveParty.Count - 1));
            var holding = State.LiveParty.Count > 0 && State.LiveParty[index].HeldItemId is not null;
            return new[] { "Summary", holding ? "Take item" : "Give item", "Move", "To reserve", "Cancel" };
        }
    }

    private bool _inActions;
    private int _swapFrom = -1;

    /// <summary>
    /// The selected party row. Held separately because <see cref="MenuScreen.Cursor"/>
    /// is reused for the action list while that is open, so it cannot also
    /// remember which member the actions apply to.
    /// </summary>
    private int _memberCursor;

    /// <summary>A transient line shown under the list, cleared on the next move.</summary>
    private string? _notice;

    protected override int Count => _inActions ? Actions.Length : Math.Max(1, State.LiveParty.Count);

    protected override string Title => Prompt
        ?? (_swapFrom >= 0 ? "Move to which slot?" : $"Party  ({State.LiveParty.Count}/{GameState.PartySize})");

    protected override string Hint => _inActions
        ? "[Z] choose   [X] back"
        : OnPick is not null
            ? "[Z] choose   [X] cancel"
            : _swapFrom >= 0 ? "[Z] place here   [X] cancel" : "[Z] actions   [X] back";

    protected override string BuildBody() => "";

    protected override void OnConfirm()
    {
        if (State.LiveParty.Count == 0) { Close(); return; }

        if (_inActions)
        {
            RunAction(Actions[Cursor]);
            return;
        }

        if (OnPick is not null)
        {
            var picked = Cursor;
            Close();
            OnPick(picked);
            return;
        }

        if (_swapFrom >= 0)
        {
            State.SwapParty(_swapFrom, Cursor);
            _swapFrom = -1;
            Refresh();
            return;
        }

        _memberCursor = Cursor;
        _inActions = true;
        Cursor = 0;
        Refresh();
    }

    private void RunAction(string action)
    {
        var index = Mathf.Clamp(_memberCursor, 0, State.LiveParty.Count - 1);
        _inActions = false;
        Cursor = _memberCursor;

        switch (action)
        {
            case "Summary":
                OpenChild(new SummaryScreen { Subject = State.LiveParty[index] });
                break;
            case "Move":
                _swapFrom = index;
                break;
            case "Give item":
                OpenChild(new BagScreen
                {
                    State = State,
                    LockPocket = Pocket.Gear,
                    OnPickItem = itemId => Hold(index, itemId),
                });
                break;
            case "Take item":
                var carried = State.LiveParty[index].HeldItem?.Name;
                _notice = State.TakeHeldItem(State.LiveParty[index])
                    ? $"Took the {carried} back."
                    : "It is not holding anything.";
                break;
            case "To reserve":
                // Refused rather than silently ignored: a player who empties
                // the party cannot battle and cannot get anything back.
                if (!State.Deposit(index))
                    _notice = "Your last Wyldkin has to stay with you.";
                break;
        }
        Refresh();
    }

    private void Hold(int index, string itemId)
    {
        if (index < 0 || index >= State.LiveParty.Count) return;
        var target = State.LiveParty[index];
        var displaced = target.HeldItem?.Name;
        _notice = !State.HoldItem(target, itemId)
            ? "That cannot be held."
            : displaced is null
                ? $"{target.DisplayName} is holding {GameData.GetItem(itemId).Name}."
                : $"{target.DisplayName} swapped {displaced} for {GameData.GetItem(itemId).Name}.";
        Refresh();
    }

    protected override void OnCursorMoved()
    {
        if (_inActions) return;
        _memberCursor = Cursor;
        _notice = null;
    }

    protected override void OnCancel()
    {
        if (_inActions) { _inActions = false; Cursor = _memberCursor; Refresh(); return; }
        if (_swapFrom >= 0) { _swapFrom = -1; Refresh(); return; }
        Close();
    }

    protected override void OnDrawPanel(CanvasItem ci, Rect2 p)
    {
        var font = ThemeDB.FallbackFont;

        if (State.LiveParty.Count == 0)
        {
            ci.DrawString(font, p.Position + new Vector2(8, 34),
                          "You have no Wyldkin with you.", HorizontalAlignment.Left, -1, 9, Ui.Dim);
            return;
        }

        var rowH = 26f;
        var top = p.Position.Y + 20;
        var listW = p.Size.X - 12;

        for (var i = 0; i < State.LiveParty.Count; i++)
        {
            var w = State.LiveParty[i];
            var y = top + i * rowH;
            var selected = !_inActions && i == Cursor;
            var row = new Rect2(p.Position.X + 6, y, listW, rowH - 2);

            ci.DrawRect(row, selected ? new Color(1f, 1f, 1f, 0.09f) : new Color(0f, 0f, 0f, 0.22f));
            if (i == _swapFrom)
                ci.DrawRect(row, Ui.Accent, filled: false, width: 1f);

            // Lead marker: the first non-fainted member is who fights first.
            if (i == 0)
                ci.DrawRect(new Rect2(row.Position.X, y, 2, rowH - 2), Ui.Accent);

            // The cursor sits right of the lead bar, not on top of it — at the
            // same x the two markers were indistinguishable on the lead row.
            var x = row.Position.X + 12;
            if (selected)
                ci.DrawString(font, new Vector2(row.Position.X + 4, y + 16), ">",
                              HorizontalAlignment.Left, -1, 9, Ui.Accent);

            if (Ui.SpriteFor(w.SpeciesId) is { } tex)
                ci.DrawTextureRect(tex, new Rect2(x, y + 2, 20, 20), false);

            ci.DrawString(font, new Vector2(x + 24, y + 11),
                          $"{w.DisplayName}", HorizontalAlignment.Left, -1, 9,
                          w.IsFainted ? Ui.Bad : Ui.Ink);
            ci.DrawString(font, new Vector2(x + 24, y + 21),
                          $"Lv{w.Level}", HorizontalAlignment.Left, -1, 8, Ui.Dim);

            if (Ui.AilmentTag(w.Ailment) is { Length: > 0 } tag)
                ci.DrawString(font, new Vector2(x + 52, y + 21), tag,
                              HorizontalAlignment.Left, -1, 8, Ui.Bad);

            if (w.HeldItem is { } held)
                ci.DrawString(font, new Vector2(x + 90, y + 21), "· " + held.Name,
                              HorizontalAlignment.Left, -1, 7, Ui.Accent);

            var frac = w.MaxHp > 0 ? w.Hp / (double)w.MaxHp : 0.0;
            var barX = row.End.X - 96;
            Ui.DrawBar(ci, new Rect2(barX, y + 8, 60, 6), frac, Ui.HpColour(frac));
            ci.DrawString(font, new Vector2(barX, y + 22), $"{w.Hp}/{w.MaxHp}",
                          HorizontalAlignment.Left, -1, 8, Ui.Dim);

            foreach (var (t, ti) in TypesOf(w))
                ci.DrawRect(new Rect2(row.End.X - 26 + ti * 9, y + 6, 7, 7), GameData.TypeColor(t));
        }

        if (_inActions) DrawActionMenu(ci, p, font);
        else if (_notice is { } msg)
            ci.DrawString(font, new Vector2(p.Position.X + 8, p.End.Y - 22), msg,
                          HorizontalAlignment.Left, -1, 8, Ui.Bad);
    }

    private static System.Collections.Generic.IEnumerable<(string, int)> TypesOf(Wyldkin w)
    {
        var types = w.Species.Types;
        for (var i = 0; i < types.Count && i < 2; i++) yield return (types[i], i);
    }

    private void DrawActionMenu(CanvasItem ci, Rect2 p, Font font)
    {
        var boxW = 78f;
        var box = new Rect2(p.End.X - boxW - 8, p.End.Y - 16 - Actions.Length * 12,
                            boxW, Actions.Length * 12 + 6);
        Ui.DrawPanel(ci, box);
        for (var i = 0; i < Actions.Length; i++)
        {
            var selected = i == Cursor;
            ci.DrawString(font, box.Position + new Vector2(6, 12 + i * 12),
                          (selected ? "> " : "  ") + Actions[i],
                          HorizontalAlignment.Left, -1, 9, selected ? Ui.Accent : Ui.Ink);
        }
    }
}
