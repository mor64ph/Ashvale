using System;
using System.Collections.Generic;
using Godot;
using Ashvale.Core;

namespace Ashvale.Battle;

/// <summary>
/// Turn-based battle. All numbers come from <see cref="Combat"/>, which is
/// pinned to the legacy formulas by FormulaCheck, so nothing here may compute
/// damage, accuracy or bond odds itself.
///
/// The scene is a small explicit state machine rather than nested callbacks.
/// The legacy version chained `this.say(msg, () => this.say(msg2, () => ...))`
/// several levels deep, which made turn order hard to follow and very easy to
/// break. Here each step queues messages and advances on confirm.
/// </summary>
public partial class BattleScene : Node2D
{
    private enum Phase { Intro, Menu, ChooseMove, Resolving, Message, Over }

    [Export] public string FoeSpeciesId { get; set; } = "cindermouse";
    [Export] public int FoeLevel { get; set; } = 5;
    [Export] public string PlayerSpeciesId { get; set; } = "elari";
    [Export] public int PlayerLevel { get; set; } = 7;

    private Wyldkin _player = null!;
    private Wyldkin _foe = null!;
    private readonly IRandom _rng = new SystemRandom();

    private Phase _phase = Phase.Intro;
    private readonly Queue<string> _messages = new();
    private Phase _afterMessage = Phase.Menu;

    private int _menuIndex;
    private int _moveIndex;
    private static readonly string[] MenuItems = { "Fight", "Bond Orb", "Run" };

    private Node2D _stage = null!;
    private CanvasLayer _ui = null!;
    private Label _log = null!;
    private Label _options = null!;
    private Label _playerInfo = null!;
    private Label _foeInfo = null!;

    /// <summary>Set when the battle ends: "won", "lost", "fled" or "bonded".</summary>
    public string Outcome { get; private set; } = "";

    [Signal] public delegate void BattleFinishedEventHandler(string outcome);

    public override void _Ready()
    {
        GameData.Load();

        _player = Wyldkin.Create(PlayerSpeciesId, PlayerLevel);
        _foe = Wyldkin.Create(FoeSpeciesId, FoeLevel);

        _stage = new Node2D { Name = "Stage" };
        AddChild(_stage);
        _stage.Draw += DrawStage;

        BuildUi();

        Say($"A wild {_foe.DisplayName} blocks the way!", Phase.Menu);
    }

    private void BuildUi()
    {
        _ui = new CanvasLayer { Name = "BattleUi" };
        AddChild(_ui);

        _foeInfo = MakeLabel(new Vector2(8, 8), 10);
        _playerInfo = MakeLabel(new Vector2(200, 96), 10);
        _log = MakeLabel(new Vector2(8, 168), 10);
        _options = MakeLabel(new Vector2(8, 186), 10);
    }

    private Label MakeLabel(Vector2 at, int size)
    {
        var label = new Label { Position = at };
        label.AddThemeFontSizeOverride("font_size", size);
        _ui.AddChild(label);
        return label;
    }

    // ---- message queue ---------------------------------------------------

    private void Say(string message, Phase next)
    {
        _messages.Enqueue(message);
        _afterMessage = next;
        _phase = Phase.Message;
        Refresh();
    }

    private void Say(string message) => _messages.Enqueue(message);

    private void AdvanceMessage()
    {
        if (_messages.Count > 0) _messages.Dequeue();
        if (_messages.Count == 0)
        {
            _phase = _afterMessage;
            if (_phase == Phase.Over) EmitSignal(SignalName.BattleFinished, Outcome);
        }
        Refresh();
    }

    // ---- input -----------------------------------------------------------

    public override void _Process(double delta) { }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("confirm")) OnConfirm();
        else if (@event.IsActionPressed("cancel")) OnCancel();
        else if (@event.IsActionPressed("move_up")) Move(-1);
        else if (@event.IsActionPressed("move_down")) Move(1);
        else return;

        GetViewport().SetInputAsHandled();
    }

    private void Move(int delta)
    {
        switch (_phase)
        {
            case Phase.Menu:
                _menuIndex = Wrap(_menuIndex + delta, MenuItems.Length);
                break;
            case Phase.ChooseMove:
                if (_player.Moves.Count > 0)
                    _moveIndex = Wrap(_moveIndex + delta, _player.Moves.Count);
                break;
            default:
                return;
        }
        Refresh();
    }

    private static int Wrap(int value, int count) => count <= 0 ? 0 : ((value % count) + count) % count;

    private void OnCancel()
    {
        if (_phase == Phase.ChooseMove) { _phase = Phase.Menu; Refresh(); }
    }

    private void OnConfirm()
    {
        switch (_phase)
        {
            case Phase.Message:
                AdvanceMessage();
                break;

            case Phase.Menu:
                switch (MenuItems[_menuIndex])
                {
                    case "Fight":
                        if (_player.Moves.Count == 0) { Say($"{_player.DisplayName} has no moves left!", Phase.Menu); return; }
                        _phase = Phase.ChooseMove;
                        _moveIndex = 0;
                        Refresh();
                        break;
                    case "Bond Orb":
                        AttemptBond();
                        break;
                    default:
                        AttemptRun();
                        break;
                }
                break;

            case Phase.ChooseMove:
                TakeTurn(_player.Moves[_moveIndex].MoveId);
                break;
        }
    }

    // ---- turn resolution -------------------------------------------------

    private void TakeTurn(string playerMoveId)
    {
        _phase = Phase.Resolving;

        var foeMoveId = Combat.ChooseFoeMove(_foe, _player, _rng);
        var playerFirst = Combat.AttackerMovesFirst(_player, _foe, _rng);

        if (playerFirst)
        {
            UseMove(_player, _foe, playerMoveId);
            if (!_foe.IsFainted && foeMoveId is not null) UseMove(_foe, _player, foeMoveId);
        }
        else
        {
            if (foeMoveId is not null) UseMove(_foe, _player, foeMoveId);
            if (!_player.IsFainted) UseMove(_player, _foe, playerMoveId);
        }

        ApplyResidual(_player);
        ApplyResidual(_foe);

        FinishTurn();
    }

    private void UseMove(Wyldkin user, Wyldkin target, string moveId)
    {
        if (user.IsFainted || target.IsFainted) return;

        var slot = user.Moves.Find(m => m.MoveId == moveId);
        if (slot is null || !slot.Usable) { Say($"{user.DisplayName} has no power left for that."); return; }
        slot.Pp--;

        if (!Combat.CanAct(user, _rng))
        {
            Say(user.Ailment == Ailment.Sleep
                ? $"{user.DisplayName} is fast asleep."
                : $"{user.DisplayName} is paralysed and cannot move!");
            return;
        }

        var move = GameData.GetMove(moveId);
        Say($"{user.DisplayName} used {move.Name}!");

        if (!Combat.MoveHits(user, moveId, _rng)) { Say("It missed!"); return; }

        if (move.Category == MoveCategory.Status)
        {
            var text = Combat.ApplyStatusEffect(user, target, move.Effect);
            if (text is not null) Say(text);
            return;
        }

        var result = Combat.CalcDamage(user, target, moveId, _rng);
        target.Hp = Math.Max(0, target.Hp - result.Damage);

        if (result.Crit) Say("A critical hit!");
        var eff = Combat.EffectivenessText(result.Multiplier);
        if (eff is not null) Say(eff);

        // Ailments only land if the move did not already faint the target.
        if (move.Ailment is { } ailment && !target.IsFainted
            && target.Ailment == Ailment.None
            && _rng.NextDouble() < move.AilmentChance)
        {
            target.Ailment = ParseAilment(ailment);
            if (target.Ailment == Ailment.Sleep) target.SleepTurns = _rng.Next(1, 4);
            Say($"{target.DisplayName} is {ailment}ed!");
        }

        if (target.IsFainted) Say($"{target.DisplayName} fainted!");
    }

    private static Ailment ParseAilment(string s) => s switch
    {
        "burn" => Ailment.Burn,
        "poison" => Ailment.Poison,
        "paralysis" => Ailment.Paralysis,
        "sleep" => Ailment.Sleep,
        _ => Ailment.None,
    };

    private void ApplyResidual(Wyldkin w)
    {
        if (w.IsFainted) return;

        if (w.Ailment == Ailment.Sleep && w.SleepTurns > 0)
        {
            w.SleepTurns--;
            if (w.SleepTurns == 0) { w.Ailment = Ailment.None; Say($"{w.DisplayName} woke up."); }
        }

        var residual = Combat.ResidualDamage(w);
        if (residual <= 0) return;

        w.Hp = Math.Max(0, w.Hp - residual);
        Say($"{w.DisplayName} is hurt by its {w.Ailment.ToString().ToLowerInvariant()}.");
        if (w.IsFainted) Say($"{w.DisplayName} fainted!");
    }

    private void FinishTurn()
    {
        if (_foe.IsFainted)
        {
            var xp = _foe.XpReward;
            var levels = _player.GainXp(xp);
            Say($"{_player.DisplayName} gained {xp} XP.");
            foreach (var level in levels) Say($"{_player.DisplayName} grew to level {level}!");
            if (_player.PendingEvolution() is { } into)
                Say($"{_player.DisplayName} is changing... into {GameData.GetSpecies(into).Name}!");
            End("won");
            return;
        }

        if (_player.IsFainted) { End("lost"); return; }

        _afterMessage = Phase.Menu;
        _phase = _messages.Count > 0 ? Phase.Message : Phase.Menu;
        Refresh();
    }

    private void AttemptBond()
    {
        var orb = GameData.GetItem("bondorb");
        var chance = Combat.BondChance(_foe, orb.Bonus);

        Say($"Kael threw a {orb.Name}.");
        Say("The orb rocks... once... twice...");

        if (chance <= 0.0)
        {
            Say($"{_foe.DisplayName} will not be bonded.");
            _afterMessage = Phase.Menu;
            _phase = Phase.Message;
            Refresh();
            return;
        }

        if (_rng.NextDouble() < chance)
        {
            Say($"Gotcha! {_foe.DisplayName} joined the party.");
            End("bonded");
            return;
        }

        Say("Argh — it broke free!");

        var foeMove = Combat.ChooseFoeMove(_foe, _player, _rng);
        if (foeMove is not null) UseMove(_foe, _player, foeMove);
        ApplyResidual(_player);
        FinishTurn();
    }

    private void AttemptRun()
    {
        // Speed-weighted flee, floored so escape is never impossible.
        var odds = Math.Clamp(_player.EffectiveSpd / Math.Max(1.0, _foe.EffectiveSpd) * 0.6, 0.25, 0.95);
        if (_rng.NextDouble() < odds) { Say("Got away safely!"); End("fled"); return; }

        Say("Could not get away!");
        var foeMove = Combat.ChooseFoeMove(_foe, _player, _rng);
        if (foeMove is not null) UseMove(_foe, _player, foeMove);
        ApplyResidual(_player);
        FinishTurn();
    }

    private void End(string outcome)
    {
        Outcome = outcome;
        _afterMessage = Phase.Over;
        _phase = Phase.Message;
        if (_messages.Count == 0)
        {
            _phase = Phase.Over;
            EmitSignal(SignalName.BattleFinished, outcome);
        }
        Refresh();
    }

    // ---- presentation ----------------------------------------------------

    private void Refresh()
    {
        _foeInfo.Text = Describe(_foe, showXp: false);
        _playerInfo.Text = Describe(_player, showXp: true);

        _log.Text = _messages.Count > 0 ? _messages.Peek() : "";

        _options.Text = _phase switch
        {
            Phase.Menu => RenderChoices(MenuItems, _menuIndex),
            Phase.ChooseMove => RenderMoves(),
            Phase.Message => _messages.Count > 0 ? "[Z] continue" : "",
            Phase.Over => $"Battle over: {Outcome}.  [Z] close",
            _ => "",
        };

        _stage.QueueRedraw();
    }

    private static string Describe(Wyldkin w, bool showXp)
    {
        var ail = w.Ailment == Ailment.None ? "" : $" [{w.Ailment.ToString().ToUpperInvariant()[..3]}]";
        var bar = HpBar(w);
        var xp = showXp ? $"  xp {w.XpProgress():P0}" : "";
        return $"{w.DisplayName}  Lv{w.Level}{ail}\n{bar} {w.Hp}/{w.MaxHp}{xp}";
    }

    private static string HpBar(Wyldkin w)
    {
        const int width = 16;
        var filled = w.MaxHp <= 0 ? 0 : (int)Math.Round(width * (double)w.Hp / w.MaxHp);
        filled = Math.Clamp(filled, w.Hp > 0 ? 1 : 0, width);
        return "[" + new string('=', filled) + new string('.', width - filled) + "]";
    }

    private static string RenderChoices(IReadOnlyList<string> items, int index)
    {
        var parts = new List<string>();
        for (var i = 0; i < items.Count; i++)
            parts.Add(i == index ? $"> {items[i]}" : $"  {items[i]}");
        return string.Join("   ", parts);
    }

    private string RenderMoves()
    {
        var lines = new List<string>();
        for (var i = 0; i < _player.Moves.Count; i++)
        {
            var slot = _player.Moves[i];
            var move = slot.Def;
            var marker = i == _moveIndex ? ">" : " ";
            lines.Add($"{marker} {move.Name} ({move.Type}) {slot.Pp}/{slot.MaxPp}");
        }
        lines.Add("[X] back");
        return string.Join("    ", lines);
    }

    /// <summary>
    /// Placeholder combatant art: a type-coloured block scaled to the species'
    /// sprite budget, plus its real sprite when one has been authored. Keeps the
    /// battle readable before the creature art exists.
    /// </summary>
    private void DrawStage()
    {
        DrawCombatant(_foe, new Vector2(264, 56), 1f);
        DrawCombatant(_player, new Vector2(104, 128), -1f);
    }

    private void DrawCombatant(Wyldkin w, Vector2 centre, float faceX)
    {
        var path = $"res://assets/creatures/{w.SpeciesId}.png";
        if (ResourceLoader.Exists(path))
        {
            var tex = GD.Load<Texture2D>(path);
            var size = tex.GetSize();
            var rect = new Rect2(centre - size / 2f, size);
            _stage.DrawTextureRect(tex, rect, false);
            return;
        }

        var res = w.Species.Resolution;
        var colour = GameData.TypeColor(w.Species.PrimaryType);
        var box = new Rect2(centre - new Vector2(res, res) / 2f, new Vector2(res, res));
        _stage.DrawRect(box, colour.Darkened(0.35f));
        _stage.DrawRect(box.Grow(-2), colour);
        // Facing pip, so the two sides are distinguishable at a glance.
        _stage.DrawRect(new Rect2(centre + new Vector2(faceX * res * 0.3f, 0) - Vector2.One * 2,
                                  Vector2.One * 4), colour.Lightened(0.5f));
    }
}
