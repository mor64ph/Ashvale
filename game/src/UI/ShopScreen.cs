using System.Collections.Generic;
using System.Linq;
using Godot;
using Ashvale.Core;

namespace Ashvale.UI;

/// <summary>
/// A merchant. Buying only — <see cref="ItemDef.Sell"/> exists in the data but
/// nothing buys anything back, because a sell price lets the player mint
/// Cinders out of quest rewards and Act 1's economy is deliberately tight.
///
/// Left/right adjusts the quantity before confirming, which matters most for
/// Bond Orbs; everything else is usually bought one at a time.
/// </summary>
public sealed partial class ShopScreen : MenuScreen
{
    public GameState State { get; init; } = null!;
    public ShopDef Shop { get; init; } = null!;

    private List<string> _stock = new();
    private int _quantity = 1;
    private string? _notice;

    protected override int Count => System.Math.Max(1, _stock.Count);
    protected override string Title => $"{Shop.Name}   —   {State.Cinders} cinders";
    protected override string Hint => "[<>] quantity   [Z] buy   [X] leave";
    protected override bool UsesHorizontal => true;

    protected override void BuildExtra() =>
        _stock = Shop.Stock.Where(GameData.Items.ContainsKey).ToList();

    protected override string BuildBody() => "";

    protected override void OnCursorMoved()
    {
        _quantity = 1;
        _notice = null;
    }

    protected override void OnHorizontal(int step)
    {
        if (_stock.Count == 0) return;
        var price = GameData.GetItem(_stock[Mathf.Clamp(Cursor, 0, _stock.Count - 1)]).Price;

        // Cap the quantity at what the player can actually pay for, so the
        // count on screen is never one the confirm would reject.
        var affordable = price > 0 ? Mathf.Max(1, State.Cinders / price) : 1;
        _quantity = Mathf.Clamp(_quantity + step, 1, Mathf.Min(99, affordable));
    }

    protected override void OnConfirm()
    {
        if (_stock.Count == 0) { Close(); return; }

        var id = _stock[Mathf.Clamp(Cursor, 0, _stock.Count - 1)];
        var item = GameData.GetItem(id);
        var total = item.Price * _quantity;

        if (total > State.Cinders)
        {
            AudioEngine.Play("deny");
            _notice = "Not enough cinders.";
        }
        else
        {
            State.Cinders -= total;
            State.GiveItem(id, _quantity);
            AudioEngine.Play("buy");
            _notice = $"Bought {_quantity}x {item.Name} for {total}.";
            _quantity = 1;
        }
        Refresh();
    }

    protected override void OnDrawPanel(CanvasItem ci, Rect2 p)
    {
        var font = ThemeDB.FallbackFont;

        if (_stock.Count == 0)
        {
            ci.DrawString(font, p.Position + new Vector2(8, 34), "Nothing for sale.",
                          HorizontalAlignment.Left, -1, 9, Ui.Dim);
            return;
        }

        // Windowed, not a straight run down the list: stock lists now reach
        // twenty rows and the panel holds ten.
        var rowH = 14f;
        var top = p.Position.Y + 20;
        var visible = Mathf.FloorToInt((p.Size.Y - 64) / rowH);
        var first = Mathf.Clamp(Cursor - visible / 2, 0, Mathf.Max(0, _stock.Count - visible));

        for (var row = 0; row < visible && first + row < _stock.Count; row++)
        {
            var i = first + row;
            var item = GameData.GetItem(_stock[i]);
            var y = top + row * rowH;
            var selected = i == Cursor;
            var affordable = item.Price <= State.Cinders;

            if (selected)
                ci.DrawRect(new Rect2(p.Position.X + 6, y, p.Size.X - 12, rowH - 1),
                            new Color(1f, 1f, 1f, 0.09f));

            ci.DrawString(font, new Vector2(p.Position.X + 8, y + 10),
                          (selected ? "> " : "  ") + item.Name,
                          HorizontalAlignment.Left, -1, 9,
                          selected ? Ui.Accent : affordable ? Ui.Ink : Ui.Dim);

            ci.DrawString(font, new Vector2(p.End.X - 74, y + 10), $"{item.Price}c",
                          HorizontalAlignment.Left, -1, 9, affordable ? Ui.Ink : Ui.Bad);
            ci.DrawString(font, new Vector2(p.End.X - 34, y + 10),
                          $"have {State.ItemCount(_stock[i])}", HorizontalAlignment.Left, -1, 7, Ui.Dim);
        }

        var sel = GameData.GetItem(_stock[Mathf.Clamp(Cursor, 0, _stock.Count - 1)]);
        ci.DrawRect(new Rect2(p.Position.X + 6, p.End.Y - 44, p.Size.X - 12, 1), Ui.PanelEdge);
        ci.DrawMultilineString(font, new Vector2(p.Position.X + 8, p.End.Y - 34), sel.Desc,
                               HorizontalAlignment.Left, p.Size.X - 16, 8, 2, Ui.Dim);
        ci.DrawString(font, new Vector2(p.Position.X + 8, p.End.Y - 22),
                      $"Quantity {_quantity}   Total {sel.Price * _quantity}c",
                      HorizontalAlignment.Left, -1, 9, Ui.Ink);
        if (_stock.Count > visible)
            ci.DrawString(font, new Vector2(p.End.X - 40, p.End.Y - 22),
                          $"{Cursor + 1}/{_stock.Count}", HorizontalAlignment.Left, -1, 8, Ui.Dim);
        if (_notice is { } msg)
            ci.DrawString(font, new Vector2(p.Position.X + 8, p.End.Y - 12), msg,
                          HorizontalAlignment.Left, -1, 8, Ui.Accent);
    }
}
