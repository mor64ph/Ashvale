using System.Collections.Generic;
using System.Linq;
using Godot;
using Ashvale.Core;

namespace Ashvale.UI;

/// <summary>
/// The pause menu, opened with the "menu" action from the overworld.
///
/// This is the hub the build previously had no route to: party, bag, Kinlog,
/// reserve, quests and saving were all implemented or stored but unreachable
/// without it.
/// </summary>
public sealed partial class MenuScene : MenuScreen
{
    public GameState State { get; init; } = null!;

    /// <summary>Raised when an escape item has moved the player. Closes the menu.</summary>
    public System.Action? OnTravel { get; init; }
    /// <summary>Fast travel, supplied by the world. Null where there is no world.</summary>
    public System.Action<string>? Travel { get; init; }

    private static readonly string[] Entries =
    {
        "Party", "Bag", "Kinlog", "Reserve", "Map", "Quests", "Options", "Save", "Close",
    };

    private string? _notice;

    protected override int Count => Entries.Length;
    protected override string Title => "Menu";
    protected override string Hint => "[Z] select   [X] close";

    protected override string BuildBody() => "";

    protected override void OnCursorMoved() => _notice = null;

    protected override void OnConfirm()
    {
        switch (Entries[Cursor])
        {
            case "Party": OpenChild(new PartyScreen { State = State }); break;
            case "Bag":
                OpenChild(new BagScreen
                {
                    State = State,
                    OnTravel = () => { Close(); OnTravel?.Invoke(); },
                });
                break;
            case "Kinlog": OpenChild(new KinlogScreen { State = State }); break;
            case "Reserve": OpenChild(new BoxScreen { State = State }); break;

            // Closing before travelling, so the world is loading behind a menu
            // that is already on its way out rather than under a live one.
            case "Map":
                OpenChild(new MapScreen
                {
                    State = State,
                    OnTravel = Travel is null ? null : id => { Close(); Travel(id); },
                });
                break;
            case "Quests": OpenChild(new QuestScreen { State = State }); break;
            case "Options": OpenChild(new OptionsScreen()); break;
            case "Save":
                var saved = SaveSystem.Save(State, 1);
                AudioEngine.Play(saved ? "confirm" : "deny");
                _notice = saved ? "Saved to slot 1." : "Could not write the save.";
                Refresh();
                break;
            default: Close(); break;
        }
    }

    protected override void OnDrawPanel(CanvasItem ci, Rect2 p)
    {
        var font = ThemeDB.FallbackFont;

        // Left: the entries. Right: a standing summary of the run, so the menu
        // answers "where am I and how am I doing" without a further click.
        var rowH = 16f;
        var top = p.Position.Y + 22;
        for (var i = 0; i < Entries.Length; i++)
        {
            var y = top + i * rowH;
            var selected = i == Cursor;
            if (selected)
                ci.DrawRect(new Rect2(p.Position.X + 6, y - 2, p.Size.X * 0.34f, rowH - 2),
                            new Color(1f, 1f, 1f, 0.09f));
            ci.DrawString(font, new Vector2(p.Position.X + 10, y + 9),
                          (selected ? "> " : "  ") + Entries[i],
                          HorizontalAlignment.Left, -1, 10, selected ? Ui.Accent : Ui.Ink);
        }

        var x = p.Position.X + p.Size.X * 0.40f;
        ci.DrawRect(new Rect2(x - 8, p.Position.Y + 18, 1, p.Size.Y - 32), Ui.PanelEdge);

        var mapName = GameData.Maps.TryGetValue(State.MapId, out var m) ? m.Name : State.MapId;
        var lines = new List<(string, Color)>
        {
            (mapName, Ui.Ink),
            ($"{State.Cinders} cinders", Ui.Dim),
            ($"Played {Ui.Clock(State.PlaytimeSeconds)}", Ui.Dim),
            ("", Ui.Dim),
            ($"Bonded {State.Bonded.Count} / {GameData.Species.Count}", Ui.Ink),
            ($"Seen {State.Seen.Count}", Ui.Dim),
            ($"Reserve {State.ReserveCount}", Ui.Dim),
        };

        // The prologue map has a deliberately empty name (its HUD is hidden),
        // so a blank first row is real data rather than a lookup failure.
        for (var i = 0; i < lines.Count; i++)
        {
            if (i == 0 && lines[i].Item1.Length == 0) continue;
            ci.DrawString(font, new Vector2(x, p.Position.Y + 31 + i * 11), lines[i].Item1,
                          HorizontalAlignment.Left, -1, 8, lines[i].Item2);
        }

        // The lead's condition, which is what the player checks most often.
        if (State.Lead is { } lead)
        {
            var y = p.Position.Y + 31 + lines.Count * 11 + 6;
            ci.DrawString(font, new Vector2(x, y), $"{lead.DisplayName}  Lv{lead.Level}",
                          HorizontalAlignment.Left, -1, 9, Ui.Ink);
            var frac = lead.MaxHp > 0 ? lead.Hp / (double)lead.MaxHp : 0.0;
            Ui.DrawBar(ci, new Rect2(x, y + 4, 70, 6), frac, Ui.HpColour(frac));
            ci.DrawString(font, new Vector2(x + 74, y + 10), $"{lead.Hp}/{lead.MaxHp}",
                          HorizontalAlignment.Left, -1, 8, Ui.Dim);
        }

        if (_notice is { } msg)
            ci.DrawString(font, new Vector2(p.Position.X + 8, p.End.Y - 14), msg,
                          HorizontalAlignment.Left, -1, 8, Ui.Accent);
    }
}

/// <summary>
/// The quest log. Side quests show their progress per step; the main-line
/// quest is listed without step detail, matching how the data marks it.
/// </summary>
public sealed partial class QuestScreen : MenuScreen
{
    public GameState State { get; init; } = null!;

    private List<Quest> _active = new();

    protected override int Count => System.Math.Max(1, _active.Count);
    protected override string Title => "Quests";
    protected override string Hint => "[X] back";

    protected override void BuildExtra() =>
        // Only quests the player has actually picked up: listing every quest in
        // the data would spoil the act and imply they are all available now.
        _active = GameData.Quests.Values
            .Where(q => q.StartFlag is null || State.Flag(q.StartFlag))
            .OrderBy(q => State.QuestsTurnedIn.Contains(q.Id) ? 1 : 0)
            .ToList();

    protected override string BuildBody() => "";

    protected override void OnConfirm() { }

    protected override void OnDrawPanel(CanvasItem ci, Rect2 p)
    {
        var font = ThemeDB.FallbackFont;

        if (_active.Count == 0)
        {
            ci.DrawString(font, p.Position + new Vector2(8, 34),
                          "Nothing on your mind yet.", HorizontalAlignment.Left, -1, 9, Ui.Dim);
            return;
        }

        var y = p.Position.Y + 22;
        for (var i = 0; i < _active.Count && y < p.End.Y - 20; i++)
        {
            var q = _active[i];
            var done = State.QuestsTurnedIn.Contains(q.Id);
            var ready = State.QuestReady(q);
            var selected = i == Cursor;

            if (selected)
                ci.DrawRect(new Rect2(p.Position.X + 6, y - 2, p.Size.X - 12, 11),
                            new Color(1f, 1f, 1f, 0.09f));

            var status = done ? "[done]" : ready ? "[ready]" : "";
            ci.DrawString(font, new Vector2(p.Position.X + 9, y + 7),
                          $"{(selected ? ">" : " ")} {q.Title} {status}",
                          HorizontalAlignment.Left, -1, 9,
                          done ? Ui.Dim : ready ? Ui.Good : Ui.Ink);
            y += 12;

            if (!selected || done) continue;

            foreach (var step in q.Steps)
            {
                var met = State.ConditionMet(step.Condition);
                ci.DrawString(font, new Vector2(p.Position.X + 20, y + 7),
                              $"{(met ? "x" : "-")} {step.Text}",
                              HorizontalAlignment.Left, (int)p.Size.X - 30, 8,
                              met ? Ui.Good : Ui.Dim);
                y += 10;
            }
            y += 2;
        }
    }
}
