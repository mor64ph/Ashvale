using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Ashvale.Core;
using Ashvale.UI;

namespace Ashvale.Battle;

/// <summary>
/// Turn-based battle against one or more foes, using the player's live party.
///
/// All numbers come from <see cref="Combat"/>, which is pinned to the legacy
/// formulas by FormulaCheck — nothing here computes damage, accuracy or bond
/// odds itself.
///
/// The flow is an explicit state machine with a message queue. The legacy
/// version nested `say(msg, () => say(msg2, () => ...))` several levels deep,
/// which made turn order hard to follow and easy to break.
/// </summary>
public partial class BattleScene : Node2D
{
    private enum Phase { Message, Menu, ChooseMove, ChooseSwitch, ChooseItem, Over }

    public GameState State { get; set; } = null!;
    public DialogueBox Dialogue { get; set; } = null!;
    public BattleSetup Setup { get; set; } = new();

    [Signal] public delegate void BattleFinishedEventHandler(string outcome);

    private readonly IRandom _rng = new SystemRandom();
    private readonly Queue<string> _messages = new();

    private Wyldkin _active = null!;
    private Wyldkin _foe = null!;
    private int _foeIndex;

    private Phase _phase = Phase.Message;
    private Phase _afterMessage = Phase.Menu;
    private int _menuIndex, _moveIndex, _listIndex;

    private Node2D _stage = null!, _glow = null!;
    private CanvasLayer _ui = null!;
    private Label _log = null!, _options = null!, _playerInfo = null!, _foeInfo = null!;

    /// <summary>Where DrawStage put each combatant this frame, so the glow
    /// pass can follow them without knowing how many there are.</summary>
    private readonly List<(string Species, Vector2 At)> _lit = new();

    // The player stands left of the foe, so it lunges right and enters from
    // the left; the foe is the mirror of that.
    private readonly BattleFx _playerFx = new(towardFoe: 1f);
    private readonly BattleFx _foeFx = new(towardFoe: -1f);

    public string Outcome { get; private set; } = "";

    private string[] MenuItems => Setup.IsWild
        ? new[] { "Fight", "Bag", "Switch", "Run" }
        : new[] { "Fight", "Bag", "Switch" };

    public override void _Ready()
    {
        GameData.Load();

        if (State.LiveParty.Count == 0)
        {
            GD.PushError("battle started with an empty party");
            End("lost");
            return;
        }

        _active = State.Lead!;
        _foe = Setup.Foes.Count > 0 ? Setup.Foes[0] : Wyldkin.Create("cindermouse", 3);
        foreach (var w in State.LiveParty) w.ResetBattleStages();
        foreach (var f in Setup.Foes) f.ResetBattleStages();

        _stage = new Node2D { Name = "Stage" };
        AddChild(_stage);
        _stage.Draw += DrawStage;

        _glow = Ui.GlowLayer("Glow", zIndex: 1);
        AddChild(_glow);
        _glow.Draw += DrawGlow;

        BuildUi();

        _playerFx.Bind(_active.Hp);
        _foeFx.Bind(_foe.Hp);
        _playerFx.Enter();
        _foeFx.Enter();

        var opener = Setup.IsWild
            ? $"A wild {_foe.DisplayName} blocks the way!"
            : $"{Setup.TrainerName} wants to battle!";
        Say(opener, Phase.Menu);
    }

    private void BuildUi()
    {
        _ui = new CanvasLayer { Name = "BattleUi", Layer = 6 };
        AddChild(_ui);
        _foeInfo = MakeLabel(new Vector2(8, 8), 9);
        _playerInfo = MakeLabel(new Vector2(214, 96), 9);
        _log = MakeLabel(new Vector2(8, 158), 9);
        _options = MakeLabel(new Vector2(8, 178), 9);
        _options.Size = new Vector2(368, 34);
        _options.AutowrapMode = TextServer.AutowrapMode.WordSmart;
    }

    private Label MakeLabel(Vector2 at, int size)
    {
        var l = new Label { Position = at };
        l.AddThemeFontSizeOverride("font_size", size);
        _ui.AddChild(l);
        return l;
    }

    public override void _Process(double delta)
    {
        // _Ready bails out before building anything if the party is empty, and
        // _Process still runs on that half-built node.
        if (_stage is null) return;

        var animate = Settings.Current.BattleAnims;
        _playerFx.Step(delta, _active.Hp, _active.MaxHp, animate);
        _foeFx.Step(delta, _foe.Hp, _foe.MaxHp, animate);

        // Only redraw while something is actually moving. A battle sits at the
        // menu most of the time, and a static screen should cost nothing.
        if (!_playerFx.Settled || !_foeFx.Settled) { _stage.QueueRedraw(); _glow.QueueRedraw(); }
    }

    private BattleFx FxFor(Wyldkin w) => ReferenceEquals(w, _active) ? _playerFx : _foeFx;

    // ---- message queue ---------------------------------------------------

    private void Say(string msg, Phase next) { _messages.Enqueue(msg); _afterMessage = next; _phase = Phase.Message; Refresh(); }
    private void Say(string msg) => _messages.Enqueue(msg);

    private void Advance()
    {
        if (_messages.Count > 0) _messages.Dequeue();
        if (_messages.Count > 0) { Refresh(); return; }

        _phase = _afterMessage;
        if (_phase == Phase.Over) EmitSignal(SignalName.BattleFinished, Outcome);
        Refresh();
    }

    // ---- input -----------------------------------------------------------

    public override void _UnhandledInput(InputEvent @event)
    {
        if (Dialogue is not null && Dialogue.IsOpen) return;

        if (@event.IsActionPressed("confirm")) OnConfirm();
        else if (@event.IsActionPressed("cancel")) OnCancel();
        else if (@event.IsActionPressed("move_up")) Move(-1);
        else if (@event.IsActionPressed("move_down")) Move(1);
        else return;

        GetViewport().SetInputAsHandled();
    }

    private void Move(int d)
    {
        switch (_phase)
        {
            case Phase.Menu: _menuIndex = Wrap(_menuIndex + d, MenuItems.Length); break;
            case Phase.ChooseMove: _moveIndex = Wrap(_moveIndex + d, Math.Max(1, _active.Moves.Count)); break;
            case Phase.ChooseSwitch: _listIndex = Wrap(_listIndex + d, State.LiveParty.Count); break;
            case Phase.ChooseItem: _listIndex = Wrap(_listIndex + d, Math.Max(1, UsableItems().Count)); break;
            default: return;
        }
        Refresh();
    }

    private static int Wrap(int v, int n) => n <= 0 ? 0 : ((v % n) + n) % n;

    private void OnCancel()
    {
        if (_phase is Phase.ChooseMove or Phase.ChooseSwitch or Phase.ChooseItem)
        {
            _phase = Phase.Menu;
            Refresh();
        }
    }

    private void OnConfirm()
    {
        switch (_phase)
        {
            case Phase.Message: Advance(); break;

            case Phase.Menu:
                switch (MenuItems[_menuIndex])
                {
                    case "Fight":
                        if (_active.Moves.All(m => !m.Usable)) { Say("No power left for any move!", Phase.Menu); return; }
                        _phase = Phase.ChooseMove; _moveIndex = 0; Refresh(); break;
                    case "Bag":
                        if (UsableItems().Count == 0) { Say("The bag is empty.", Phase.Menu); return; }
                        _phase = Phase.ChooseItem; _listIndex = 0; Refresh(); break;
                    case "Switch":
                        _phase = Phase.ChooseSwitch; _listIndex = 0; Refresh(); break;
                    default: AttemptRun(); break;
                }
                break;

            case Phase.ChooseMove:
                if (_active.Moves.Count > 0) TakeTurn(_active.Moves[_moveIndex].MoveId);
                break;

            case Phase.ChooseSwitch: DoSwitch(); break;
            case Phase.ChooseItem: UseItem(); break;
        }
    }

    // ---- actions ---------------------------------------------------------

    private List<string> UsableItems() =>
        State.Bag.Keys.Where(GameData.Items.ContainsKey).OrderBy(k => k).ToList();

    private void DoSwitch()
    {
        var target = State.LiveParty[_listIndex];
        if (ReferenceEquals(target, _active)) { Say($"{target.DisplayName} is already out.", Phase.Menu); return; }
        if (target.IsFainted) { Say($"{target.DisplayName} cannot fight.", Phase.Menu); return; }

        _active.ResetBattleStages();
        _active = target;
        _playerFx.Bind(_active.Hp);
        _playerFx.Enter();
        Say($"Go, {_active.DisplayName}!");
        FoeTurnThenMenu();
    }

    private void UseItem()
    {
        var items = UsableItems();
        if (items.Count == 0) { _phase = Phase.Menu; Refresh(); return; }

        var id = items[_listIndex];
        var def = GameData.GetItem(id);

        switch (def.Kind)
        {
            case "capture":
                if (!Setup.IsWild) { Say("You cannot bond another Warden's Wyldkin!", Phase.Menu); return; }
                if (!State.TakeItem(id)) { _phase = Phase.Menu; Refresh(); return; }
                AttemptBond(def);
                return;

            case "heal":
                if (_active.Hp >= _active.MaxHp) { Say($"{_active.DisplayName} is already well.", Phase.Menu); return; }
                if (!State.TakeItem(id)) { _phase = Phase.Menu; Refresh(); return; }
                var healed = Math.Min((int)def.Power, _active.MaxHp - _active.Hp);
                _active.Hp += healed;
                Say($"{_active.DisplayName} recovered {healed} HP.");
                FoeTurnThenMenu();
                return;

            case "revive":
                var down = State.LiveParty.FirstOrDefault(w => w.IsFainted);
                if (down is null) { Say("Nobody needs reviving.", Phase.Menu); return; }
                if (!State.TakeItem(id)) { _phase = Phase.Menu; Refresh(); return; }
                down.Hp = Math.Max(1, (int)(down.MaxHp * def.Power));
                down.Ailment = Ailment.None;
                Say($"{down.DisplayName} opened its eyes.");
                FoeTurnThenMenu();
                return;
        }
    }

    private void AttemptBond(ItemDef orb)
    {
        var chance = Combat.BondChance(_foe, orb.Bonus);
        Say($"Kael threw a {orb.Name}.");
        Say("The orb rocks... once... twice...");

        if (chance <= 0.0)
        {
            Core.AudioEngine.Play("deny");
            Say($"{_foe.DisplayName} will not be bonded.");
            FoeTurnThenMenu();
            return;
        }

        if (_rng.NextDouble() < chance)
        {
            var where = State.AddWyldkin(_foe);
            Core.AudioEngine.Play("capture");
            Say(where == "party"
                ? $"Gotcha! {_foe.DisplayName} joined the party."
                : $"Gotcha! {_foe.DisplayName} was sent to the reserve.");
            End("bonded");
            return;
        }

        Say("Argh — it broke free!");
        FoeTurnThenMenu();
    }

    private void AttemptRun()
    {
        var odds = Math.Clamp(_active.EffectiveSpd / Math.Max(1.0, _foe.EffectiveSpd) * 0.6, 0.25, 0.95);
        if (_rng.NextDouble() < odds) { Say("Got away safely!"); End("fled"); return; }
        Say("Could not get away!");
        FoeTurnThenMenu();
    }

    private void TakeTurn(string playerMoveId)
    {
        var foeMoveId = Combat.ChooseFoeMove(_foe, _active, _rng);

        if (Combat.AttackerMovesFirst(_active, _foe, _rng))
        {
            UseMove(_active, _foe, playerMoveId);
            if (!_foe.IsFainted && foeMoveId is not null) UseMove(_foe, _active, foeMoveId);
        }
        else
        {
            if (foeMoveId is not null) UseMove(_foe, _active, foeMoveId);
            if (!_active.IsFainted) UseMove(_active, _foe, playerMoveId);
        }

        Residual(_active);
        Residual(_foe);
        Resolve();
    }

    private void FoeTurnThenMenu()
    {
        var foeMoveId = Combat.ChooseFoeMove(_foe, _active, _rng);
        if (foeMoveId is not null) UseMove(_foe, _active, foeMoveId);
        Residual(_active);
        Resolve();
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

        // Pitched by effectiveness, so the player hears whether a hit landed
        // well before reading the line that says so.
        Core.AudioEngine.PlayHit(result.Multiplier);
        FxFor(user).Lunge();
        FxFor(target).Hit(result.Multiplier);
        if (target.IsFainted) { Core.AudioEngine.Play("faint"); FxFor(target).Faint(); }

        if (result.Crit) Say("A critical hit!");
        if (Combat.EffectivenessText(result.Multiplier) is { } eff) Say(eff);

        if (move.Ailment is { } ail && !target.IsFainted && target.Ailment == Ailment.None
            && _rng.NextDouble() < move.AilmentChance)
        {
            target.Ailment = ail switch
            {
                "burn" => Ailment.Burn,
                "poison" => Ailment.Poison,
                "paralysis" => Ailment.Paralysis,
                "sleep" => Ailment.Sleep,
                _ => Ailment.None,
            };
            if (target.Ailment == Ailment.Sleep) target.SleepTurns = _rng.Next(1, 4);
            Say($"{target.DisplayName} is {ail}ed!");
        }

        if (target.IsFainted) Say($"{target.DisplayName} fainted!");
    }

    private void Residual(Wyldkin w)
    {
        if (w.IsFainted) return;
        if (w.Ailment == Ailment.Sleep && w.SleepTurns > 0)
        {
            w.SleepTurns--;
            if (w.SleepTurns == 0) { w.Ailment = Ailment.None; Say($"{w.DisplayName} woke up."); }
        }
        var dmg = Combat.ResidualDamage(w);
        if (dmg <= 0) return;
        w.Hp = Math.Max(0, w.Hp - dmg);
        FxFor(w).Hit(1.0);
        Say($"{w.DisplayName} is hurt by its {w.Ailment.ToString().ToLowerInvariant()}.");
        if (w.IsFainted) { FxFor(w).Faint(); Say($"{w.DisplayName} fainted!"); }
    }

    private void Resolve()
    {
        if (_foe.IsFainted)
        {
            var xp = _foe.XpReward;
            var levels = _active.GainXp(xp);
            foreach (var level in levels) Say($"{_active.DisplayName} grew to level {level}!");
            Say($"{_active.DisplayName} gained {xp} XP.");
            if (levels.Count > 0) Core.AudioEngine.Play("levelup");

            // Evolution can chain: a single battle may grant enough levels to
            // clear two thresholds, so keep going until none is pending. The
            // guard is belt-and-braces against a cyclic evolvesTo in the data.
            var hops = 0;
            while (_active.PendingEvolution() is { } into && hops++ < 5)
            {
                var wasNamed = _active.Nickname is not null;
                var before = _active.DisplayName;
                State.Evolve(_active, into);
                Core.AudioEngine.Play("evolve");
                Say(wasNamed
                    ? $"{before} is changing... and is now a {_active.Species.Name}!"
                    : $"{before} is changing... into {_active.Species.Name}!");
            }

            // Next foe, if the trainer has one.
            if (_foeIndex + 1 < Setup.Foes.Count)
            {
                _foeIndex++;
                _foe = Setup.Foes[_foeIndex];
                _foeFx.Bind(_foe.Hp);
                _foeFx.Enter();
                Say($"{Setup.TrainerName} sent out {_foe.DisplayName}!");
                _afterMessage = Phase.Menu;
                _phase = Phase.Message;
                Refresh();
                return;
            }

            if (!Setup.IsWild && Setup.Reward > 0) Say($"Received {Setup.Reward} cinders.");
            End("won");
            return;
        }

        if (_active.IsFainted)
        {
            var next = State.LiveParty.FirstOrDefault(w => !w.IsFainted);
            if (next is null) { End("lost"); return; }
            _active = next;
            _playerFx.Bind(_active.Hp);
            _playerFx.Enter();
            Say($"Go, {_active.DisplayName}!");
        }

        _afterMessage = Phase.Menu;
        _phase = _messages.Count > 0 ? Phase.Message : Phase.Menu;
        Refresh();
    }

    private void End(string outcome)
    {
        Outcome = outcome;
        _afterMessage = Phase.Over;
        if (_messages.Count == 0)
        {
            _phase = Phase.Over;
            EmitSignal(SignalName.BattleFinished, outcome);
            return;
        }
        _phase = Phase.Message;
        Refresh();
    }

    // ---- presentation ----------------------------------------------------

    private void Refresh()
    {
        _foeInfo.Text = Describe(_foe, false);
        _playerInfo.Text = Describe(_active, true);
        _log.Text = _messages.Count > 0 ? _messages.Peek() : "";

        _options.Text = _phase switch
        {
            Phase.Menu => RenderChoices(MenuItems, _menuIndex),
            Phase.ChooseMove => RenderMoves(),
            Phase.ChooseSwitch => RenderParty(),
            Phase.ChooseItem => RenderBag(),
            Phase.Message => _messages.Count > 0 ? "[Z] continue" : "",
            Phase.Over => $"[Z] close",
            _ => "",
        };

        _stage.QueueRedraw();
        _glow.QueueRedraw();
    }

    // The blank middle line reserves the row that DrawHpBar draws into. The bar
    // is a real meter on the stage rather than characters in the label, so it
    // can drain smoothly instead of stepping a character at a time.
    private static string Describe(Wyldkin w, bool showXp)
    {
        // Ui.AilmentTag, not the first three letters of the enum: that spells
        // Burn "BUR" here while every menu shows "BRN".
        var ail = w.Ailment == Ailment.None ? "" : $" [{Ui.AilmentTag(w.Ailment)}]";
        var xp = showXp ? $"   xp {w.XpProgress():P0}" : "";
        return $"{w.DisplayName}  Lv{w.Level}{ail}\n\n{w.Hp}/{w.MaxHp}{xp}";
    }

    private static string RenderChoices(IReadOnlyList<string> items, int index) =>
        string.Join("   ", items.Select((s, i) => i == index ? $"> {s}" : $"  {s}"));

    private string RenderMoves()
    {
        var lines = _active.Moves.Select((slot, i) =>
        {
            var m = slot.Def;
            return $"{(i == _moveIndex ? ">" : " ")} {m.Name} ({m.Type}) {slot.Pp}/{slot.MaxPp}";
        }).ToList();
        lines.Add("[X] back");
        return string.Join("    ", lines);
    }

    private string RenderParty()
    {
        var lines = State.LiveParty.Select((w, i) =>
            $"{(i == _listIndex ? ">" : " ")} {w.DisplayName} Lv{w.Level} {w.Hp}/{w.MaxHp}{(w.IsFainted ? " (down)" : "")}");
        return string.Join("    ", lines) + "    [X] back";
    }

    private string RenderBag()
    {
        var items = UsableItems();
        if (items.Count == 0) return "empty    [X] back";
        var lines = items.Select((id, i) =>
            $"{(i == _listIndex ? ">" : " ")} {GameData.GetItem(id).Name} x{State.ItemCount(id)}");
        return string.Join("    ", lines) + "    [X] back";
    }

    /// <summary>Where the HP meter sits under the first line of an info label.</summary>
    private static readonly Vector2 BarInset = new(0, 13);
    private static readonly Vector2 BarSize = new(96, 6);

    /// <summary>Draws each combatant's sprite, falling back to a type-coloured
    /// block for any creature whose art has not been rendered.</summary>
    private void DrawStage()
    {
        World.Sky.DrawBackdrop(_stage, State);
        _lit.Clear();

        // Panels first, so a sprite that strays over one is drawn on top of it
        // rather than being clipped behind it.
        Ui.DrawPanel(_stage, InfoPanel(_foeInfo));
        Ui.DrawPanel(_stage, InfoPanel(_playerInfo));
        Ui.DrawPanel(_stage, new Rect2(4, 152, 376, 58));

        DrawCombatant(_foe, new Vector2(272, 54), 1f, _foeFx);
        DrawCombatant(_active, new Vector2(104, 122), -1f, _playerFx);

        DrawHpBar(_foeInfo.Position + BarInset, _foe, _foeFx);
        DrawHpBar(_playerInfo.Position + BarInset, _active, _playerFx);
    }

    /// <summary>The frame behind an info label, derived from the label's own
    /// position so the two cannot drift apart. Tall enough for the label's
    /// three lines at 16px each — the name, the meter's row, and the numbers.</summary>
    private static Rect2 InfoPanel(Label info) =>
        new(info.Position - new Vector2(4, 4), new Vector2(BarSize.X + 8, 55));

    private void DrawHpBar(Vector2 at, Wyldkin w, BattleFx fx)
    {
        var fraction = w.MaxHp <= 0 ? 0.0 : fx.ShownHp / w.MaxHp;
        Ui.DrawBar(_stage, new Rect2(at, BarSize), fraction, Ui.HpColour(fraction));
    }

    private void DrawGlow()
    {
        foreach (var (species, at) in _lit) Ui.DrawCreatureGlow(_glow, species, at);
    }

    private void DrawCombatant(Wyldkin w, Vector2 centre, float faceX, BattleFx fx)
    {
        centre += fx.Offset;
        var tint = fx.Modulate;
        _lit.Add((w.SpeciesId, centre));

        var path = $"res://assets/creatures/{w.SpeciesId}.png";
        if (ResourceLoader.Exists(path))
        {
            var tex = GD.Load<Texture2D>(path);
            var size = tex.GetSize();
            _stage.DrawTextureRect(tex, new Rect2(centre - size / 2f, size), false, tint);
            return;
        }

        var res = w.Species.Resolution;
        var colour = GameData.TypeColor(w.Species.PrimaryType) * tint;
        var box = new Rect2(centre - new Vector2(res, res) / 2f, new Vector2(res, res));
        _stage.DrawRect(box, colour.Darkened(0.35f));
        _stage.DrawRect(box.Grow(-2), colour);
        _stage.DrawRect(new Rect2(centre + new Vector2(faceX * res * 0.3f, 0) - Vector2.One * 2,
                                  Vector2.One * 4), colour.Lightened(0.5f));
    }
}
