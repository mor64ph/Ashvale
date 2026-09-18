using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Ashvale.Core;
using Ashvale.World;

namespace Ashvale.UI;

/// <summary>
/// The basin chart: every settlement, the roads between them, where the player
/// is standing, and fast travel back to anywhere already walked to.
///
/// worldmap.json was ported with the first data pass and nothing ever read it,
/// so the rewrite lost the whole tab. Thirty-two maps and ninety-four warps
/// with no way across them made backtracking the largest time sink in the game.
/// </summary>
public sealed partial class MapScreen : MenuScreen
{
    public GameState State { get; init; } = null!;

    /// <summary>Takes the destination map id and closes the menu behind it.</summary>
    public Action<string>? OnTravel { get; init; }

    private static WorldMapData Wm => GameData.WorldMap;

    private List<string> _travel = new();
    private float _time;
    private string? _notice;

    /// <summary>
    /// Zero wherever travel is refused, so the chart shows no cursor to move
    /// and no destination to pick rather than offering one it will not honour.
    /// </summary>
    protected override int Count => Wm.CanDepart(State.MapId) ? _travel.Count : 0;

    protected override string Title => $"Ashvale Basin   ·   {Locus()}";

    protected override string Hint => Count > 0 ? "[Z] travel   [X] back" : "[X] back";

    protected override void BuildExtra() =>
        // Ordered north to south so the cursor moves the way the chart reads.
        // The map underfoot is left out: it is not somewhere to travel to.
        _travel = Wm.Nodes
            .Where(kv => Wm.IsSettlement(kv.Key) && kv.Key != State.MapId && Visited(kv.Key))
            .OrderBy(kv => kv.Value.Row).ThenBy(kv => kv.Value.Col)
            .Select(kv => kv.Key)
            .ToList();

    protected override string BuildBody() => "";

    private bool Visited(string nodeId) => State.Flag(WorldMapData.EnteredFlag(nodeId));

    private string Locus()
    {
        var name = GameData.Maps.TryGetValue(State.MapId, out var m) && m.Name.Length > 0
            ? m.Name
            : Wm.Nodes.TryGetValue(Wm.NodeFor(State.MapId) ?? "", out var n) ? n.Short : State.MapId;
        return Wm.Roads.ContainsKey(State.MapId) ? $"On the road: {name}" : $"Location: {name}";
    }

    protected override void OnCursorMoved() => _notice = null;

    protected override void OnConfirm()
    {
        if (!Wm.CanDepart(State.MapId))
        {
            _notice = "Step out into the open before setting off.";
        }
        else if (_travel.Count == 0)
        {
            _notice = "Nowhere walked to yet that is worth going back to.";
        }
        else
        {
            AudioEngine.Play("warp");
            Visible = false;
            OnTravel?.Invoke(_travel[Cursor]);
            return;
        }

        AudioEngine.Play("deny");
        Refresh();
    }

    // The "you are here" ring breathes, which is the only thing on this screen
    // that moves and so the only thing that reads as a live position.
    public override void _Process(double delta)
    {
        _time += (float)delta;
        Root?.QueueRedraw();
    }

    protected override void OnDrawPanel(CanvasItem ci, Rect2 p)
    {
        var font = ThemeDB.FallbackFont;
        var nodes = Wm.Nodes;
        if (nodes.Count == 0)
        {
            ci.DrawString(font, p.Position + new Vector2(8, 34), "No charts survived.",
                          HorizontalAlignment.Left, -1, 9, Ui.Dim);
            return;
        }

        var cols = nodes.Values.Max(n => n.Col) + 1;
        var rows = nodes.Values.Max(n => n.Row) + 1;

        // The right margin is wide because labels hang off the right of their
        // marker: centred under it they covered the north-south roads entirely,
        // which are most of the basin's spine.
        var area = new Rect2(p.Position.X + 10, p.Position.Y + 22,
                             p.Size.X - 40, p.Size.Y - 62);
        var step = new Vector2(area.Size.X / cols, area.Size.Y / rows);

        Vector2 At(WorldMapNode n) =>
            area.Position + new Vector2((n.Col + 0.5f) * step.X, (n.Row + 0.5f) * step.Y);

        // Roads first, so markers and labels sit on top of them. A road with a
        // visited settlement at each end is one you have actually walked.
        foreach (var edge in Wm.Edges)
        {
            if (edge.Count < 2) continue;
            if (!nodes.TryGetValue(edge[0], out var a) || !nodes.TryGetValue(edge[1], out var b)) continue;
            ci.DrawLine(At(a), At(b), Visited(edge[0]) && Visited(edge[1]) ? Ui.Dim : Ui.PanelEdge, 1f);
        }

        var here = Wm.NodeFor(State.MapId);
        var selected = Count > 0 ? _travel[Cursor] : null;

        foreach (var (id, n) in nodes)
        {
            var at = At(n);
            var known = Visited(id);
            ci.DrawRect(new Rect2(at - new Vector2(6, 6), new Vector2(12, 12)), Ui.Panel);
            DrawMarker(ci, at, n.Kind, known ? KindColour(n.Kind) : Ui.PanelEdge, known);

            var colour = id == here ? Ui.Ink
                       : id == selected ? Ui.Accent
                       : known ? Ui.Dim
                       : new Color(Ui.Dim, 0.45f);
            var width = font.GetStringSize(n.Short, fontSize: 8).X;
            ci.DrawRect(new Rect2(at.X + 3, at.Y + 7, width + 4, 9), Ui.Panel);
            ci.DrawString(font, new Vector2(at.X + 5, at.Y + 14), n.Short,
                          HorizontalAlignment.Left, -1, 8, colour);
        }

        if (selected is not null && nodes.TryGetValue(selected, out var sn))
            ci.DrawRect(new Rect2(At(sn) - new Vector2(7, 7), new Vector2(14, 14)),
                        Ui.Accent, filled: false, width: 1f);

        if (here is not null && nodes.TryGetValue(here, out var hn))
        {
            var at = At(hn);
            var pulse = 0.5f + 0.5f * Mathf.Sin(_time * 3f);
            ci.DrawArc(at, 6f + pulse * 2.5f, 0f, Mathf.Tau, 24,
                       new Color(Ui.Ink, 0.3f + 0.5f * pulse), 1f);
            ci.DrawCircle(at, 2f, Ui.Ink);
        }

        DrawFooter(ci, p, font, selected);
    }

    private void DrawFooter(CanvasItem ci, Rect2 p, Font font, string? selected)
    {
        var y = p.End.Y - 22;

        var (text, colour) = _notice is { } notice ? (notice, Ui.Bad)
            : !Wm.CanDepart(State.MapId) ? ("No setting off from indoors.", Ui.Dim)
            : selected is null ? ("Nowhere visited to travel back to.", Ui.Dim)
            : ($"Travel to {Wm.Nodes[selected].Short}", Ui.Accent);
        ci.DrawString(font, new Vector2(p.Position.X + 8, y), text,
                      HorizontalAlignment.Left, -1, 8, colour);

        var x = p.End.X - 108;
        foreach (var kind in new[] { "city", "town", "wild" })
        {
            DrawMarker(ci, new Vector2(x, y - 3), kind, Ui.Dim, filled: true);
            ci.DrawString(font, new Vector2(x + 7, y), kind, HorizontalAlignment.Left, -1, 7, Ui.Dim);
            x += 36;
        }
    }

    private static Color KindColour(string kind) => kind switch
    {
        "city" => Ui.Accent,
        "town" => Ui.Good,
        _ => new Color("#6ac0e8"),
    };

    private static void DrawMarker(CanvasItem ci, Vector2 at, string kind, Color c, bool filled)
    {
        switch (kind)
        {
            case "city":
                var box = new Rect2(at - new Vector2(3.5f, 3.5f), new Vector2(7, 7));
                ci.DrawRect(box, c, filled, filled ? -1f : 1f);
                break;
            case "town":
                var d = new[]
                {
                    at + new Vector2(0, -4.5f), at + new Vector2(4.5f, 0),
                    at + new Vector2(0, 4.5f), at + new Vector2(-4.5f, 0),
                };
                if (filled) ci.DrawColoredPolygon(d, c);
                else ci.DrawPolyline(new[] { d[0], d[1], d[2], d[3], d[0] }, c, 1f);
                break;
            default:
                if (filled) ci.DrawCircle(at, 3.5f, c);
                else ci.DrawArc(at, 3.5f, 0f, Mathf.Tau, 12, c, 1f);
                break;
        }
    }
}
