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
/// formulas by FormulaCheck and to the physical/special split by SplitCheck —
/// nothing here computes damage, accuracy or bond odds itself.
///
/// The flow is an explicit state machine with a message queue. The legacy
/// version nested `say(msg, () => say(msg2, () => ...))` several levels deep,
/// which made turn order hard to follow and easy to break.
///
/// The field is modelled as slots rather than as "the active" and "the foe", so
/// a double battle is the same code with two slots a side. A turn is: collect
/// one command per living slot the player owns, let the foe AI answer, apply
/// switches and items, then run the moves in speed order.
/// </summary>
public partial class BattleScene : Node2D
{
    public enum Phase { Message, Menu, ChooseMove, ChooseTarget, ChooseSwitch, ChooseItem, Over }

    private enum CommandKind { Move, Switch, Item }

    /// <summary>One position on the field: who stands there, where that is, and
    /// the cosmetic state of whoever it is.</summary>
    private sealed class Slot
    {
        public Wyldkin? Mon;
        public readonly BattleFx Fx;
        public readonly Vector2 Home;
        public readonly Vector2 InfoAt;
        public readonly bool Player;
        public Label Info = null!;

        public Slot(bool player, Vector2 home, Vector2 infoAt)
        {
            Player = player;
            Home = home;
            InfoAt = infoAt;
            // The player stands left of the foe, so it lunges right and enters
            // from the left; the foe is the mirror of that.
            Fx = new BattleFx(towardFoe: player ? 1f : -1f);
        }
    }

    private sealed class Command
    {
        public CommandKind Kind;
        public Slot User = null!;
        public Slot? Target;
        public string Id = "";
        public Wyldkin? Subject;
    }

    public GameState State { get; set; } = null!;
    public DialogueBox Dialogue { get; set; } = null!;
    public BattleSetup Setup { get; set; } = new();

    [Signal] public delegate void BattleFinishedEventHandler(string outcome);

    private IRandom _rng = new SystemRandom();
    private readonly Queue<string> _messages = new();

    /// <summary>Randomness seam, so a headless run is replayable from a seed.</summary>
    public IRandom Rng { get => _rng; init => _rng = value; }

    // These four are the whole surface DoubleBattleCheck drives the scene
    // through. It plays real battles here rather than in a second copy of the
    // turn loop, because a simulation that reimplements the rules proves
    // nothing about the ones the player runs.
    public Phase CurrentPhase => _phase;
    public int AlliesOut => _allies.Count(s => s.Mon is not null);
    public int FoesOut => _foes.Count(s => s.Mon is not null);
    public IEnumerable<Wyldkin> OnFieldNow => Field().Where(s => s.Mon is not null).Select(s => s.Mon!);

    // Playthrough drives battles with a policy rather than by mashing confirm,
    // so on top of the above it needs to see whose turn it is, what it is
    // aiming at, and where each cursor currently sits. Read-only: every choice
    // is still made by moving a cursor and pressing confirm.
    internal Wyldkin? ActingMon => _acting < _allies.Count ? _allies[_acting].Mon : null;
    internal List<Wyldkin> FoesOnField => LiveFoes().Select(s => s.Mon!).ToList();
    internal IReadOnlyList<string> MenuChoices => MenuItems;
    internal IReadOnlyList<string> BagChoices => UsableItems();
    internal int MenuCursor => _menuIndex;
    internal int MoveCursor => _moveIndex;
    internal int ListCursor => _listIndex;
    internal bool Wild => Setup.IsWild;

    private readonly List<Slot> _allies = new();
    private readonly List<Slot> _foes = new();
    private readonly List<Command> _commands = new();

    /// <summary>How many of <see cref="BattleSetup.Foes"/> have taken the field.</summary>
    private int _foeSent;

    /// <summary>Which of the player's slots is being given its order.</summary>
    private int _acting;
    private string _pendingMoveId = "";

    private Phase _phase = Phase.Message;
    private Phase _afterMessage = Phase.Menu;
    private int _menuIndex, _moveIndex, _listIndex, _targetIndex;

    private Node2D _stage = null!, _glow = null!;
    private CanvasLayer _ui = null!;
    private Label _log = null!, _options = null!;

    /// <summary>Where DrawStage put each combatant this frame, so the glow
    /// pass can follow them without knowing how many there are.</summary>
    private readonly List<(string Species, Vector2 At)> _lit = new();

    public string Outcome { get; private set; } = "";

    private Slot Acting => _allies[_acting];

    private string[] MenuItems => Setup.IsWild
        ? new[] { "Fight", "Bag", "Switch", "Run" }
        : new[] { "Fight", "Bag", "Switch" };

    // Single-battle placements are the ones that shipped, unchanged. A double
    // needs four of everything, so the info panels take the two corners each
    // side owns and the sprites pair up in the band left between them.
    private static readonly Vector2[] FoeHome1 = { new(272, 54) };
    private static readonly Vector2[] FoeInfo1 = { new(8, 8) };
    private static readonly Vector2[] AllyHome1 = { new(104, 122) };
    private static readonly Vector2[] AllyInfo1 = { new(214, 96) };

    private static readonly Vector2[] FoeHome2 = { new(268, 44), new(336, 44) };
    private static readonly Vector2[] FoeInfo2 = { new(8, 8), new(120, 8) };
    private static readonly Vector2[] AllyHome2 = { new(50, 112), new(118, 112) };
    private static readonly Vector2[] AllyInfo2 = { new(164, 90), new(276, 90) };

    public override void _Ready()
    {
        GameData.Load();

        if (State.LiveParty.Count == 0)
        {
            GD.PushError("battle started with an empty party");
            End("lost");
            return;
        }

        if (Setup.Foes.Count == 0) Setup.Foes.Add(Wyldkin.Create("cindermouse", 3));

        foreach (var w in State.LiveParty) w.ResetBattleStages();
        foreach (var f in Setup.Foes) f.ResetBattleStages();

        BuildSlots();

        _stage = new Node2D { Name = "Stage" };
        AddChild(_stage);
        _stage.Draw += DrawStage;

        _glow = Ui.GlowLayer("Glow", zIndex: 1);
        AddChild(_glow);
        _glow.Draw += DrawGlow;

        BuildUi();

        SendOutFoes(announce: false);
        SendOutAllies(announce: false);

        if (_allies.All(s => s.Mon is null)) { End("lost"); return; }

        Say(Opener(), Phase.Menu);
    }

    private void BuildSlots()
    {
        var usable = State.LiveParty.Count(w => !w.IsFainted);
        var allyCount = Setup.IsDouble ? Math.Clamp(usable, 1, 2) : 1;
        var foeCount = Setup.IsDouble ? Math.Min(2, Setup.Foes.Count) : 1;

        var foeHome = Setup.IsDouble ? FoeHome2 : FoeHome1;
        var foeInfo = Setup.IsDouble ? FoeInfo2 : FoeInfo1;
        var allyHome = Setup.IsDouble ? AllyHome2 : AllyHome1;
        var allyInfo = Setup.IsDouble ? AllyInfo2 : AllyInfo1;

        for (var i = 0; i < allyCount; i++) _allies.Add(new Slot(true, allyHome[i], allyInfo[i]));
        for (var i = 0; i < foeCount; i++) _foes.Add(new Slot(false, foeHome[i], foeInfo[i]));
    }

    private string Opener()
    {
        if (!Setup.IsWild) return $"{Setup.TrainerName} wants to battle!";
        var wild = _foes.Where(s => s.Mon is not null).ToList();
        return wild.Count > 1
            ? $"Wild {wild[0].Mon!.DisplayName} and {wild[1].Mon!.DisplayName} block the way!"
            : $"A wild {wild[0].Mon!.DisplayName} blocks the way!";
    }

    private void BuildUi()
    {
        _ui = new CanvasLayer { Name = "BattleUi", Layer = 6 };
        AddChild(_ui);
        foreach (var slot in Field()) slot.Info = MakeLabel(slot.InfoAt, 9);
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
        var moving = false;
        foreach (var slot in Field())
        {
            if (slot.Mon is null) continue;
            slot.Fx.Step(delta, slot.Mon.Hp, slot.Mon.MaxHp, animate);
            if (!slot.Fx.Settled) moving = true;
        }

        // Only redraw while something is actually moving. A battle sits at the
        // menu most of the time, and a static screen should cost nothing.
        if (moving) { _stage.QueueRedraw(); _glow.QueueRedraw(); }
    }

    private IEnumerable<Slot> Field() => _allies.Concat(_foes);
    private List<Slot> LiveFoes() => _foes.Where(s => s.Mon is { IsFainted: false }).ToList();
    private List<Slot> LiveAllies() => _allies.Where(s => s.Mon is { IsFainted: false }).ToList();
    private bool OnField(Wyldkin w) => Field().Any(s => ReferenceEquals(s.Mon, w));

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

    public void Move(int d)
    {
        switch (_phase)
        {
            case Phase.Menu: _menuIndex = Wrap(_menuIndex + d, MenuItems.Length); break;
            case Phase.ChooseMove: _moveIndex = Wrap(_moveIndex + d, Math.Max(1, Acting.Mon!.Moves.Count)); break;
            case Phase.ChooseTarget: _targetIndex = Wrap(_targetIndex + d, Math.Max(1, LiveFoes().Count)); break;
            case Phase.ChooseSwitch: _listIndex = Wrap(_listIndex + d, State.LiveParty.Count); break;
            case Phase.ChooseItem: _listIndex = Wrap(_listIndex + d, Math.Max(1, UsableItems().Count)); break;
            default: return;
        }
        Refresh();
    }

    private static int Wrap(int v, int n) => n <= 0 ? 0 : ((v % n) + n) % n;

    private void OnCancel()
    {
        switch (_phase)
        {
            case Phase.ChooseTarget: _phase = Phase.ChooseMove; break;
            case Phase.ChooseMove or Phase.ChooseSwitch or Phase.ChooseItem: _phase = Phase.Menu; break;

            // Backing out of the second creature's menu takes back the first
            // one's order, which is the only way to change a choice made a
            // moment ago without sitting through the turn it caused.
            case Phase.Menu when _commands.Count > 0: Retract(); break;
            default: return;
        }
        Refresh();
    }

    private void Retract()
    {
        var last = _commands[^1];
        _commands.RemoveAt(_commands.Count - 1);
        if (last.Kind == CommandKind.Item) State.GiveItem(last.Id);
        _acting = _allies.IndexOf(last.User);
        _menuIndex = 0;
    }

    public void OnConfirm()
    {
        switch (_phase)
        {
            case Phase.Message: Advance(); break;

            case Phase.Menu:
                if (Stranded()) { Say($"{Acting.Mon!.DisplayName} has nothing left to give."); End("lost"); return; }
                switch (MenuItems[_menuIndex])
                {
                    case "Fight":
                        if (Acting.Mon!.Moves.All(m => !m.Usable)) { Say("No power left for any move!", Phase.Menu); return; }
                        _phase = Phase.ChooseMove; _moveIndex = 0; Refresh(); break;
                    case "Bag":
                        if (UsableItems().Count == 0) { Say("The bag is empty.", Phase.Menu); return; }
                        _phase = Phase.ChooseItem; _listIndex = 0; Refresh(); break;
                    case "Switch":
                        _phase = Phase.ChooseSwitch; _listIndex = 0; Refresh(); break;
                    default: AttemptRun(); break;
                }
                break;

            case Phase.ChooseMove: ChooseMove(); break;
            case Phase.ChooseTarget: Commit(CommandKind.Move, _pendingMoveId, target: LiveFoes()[_targetIndex]); break;
            case Phase.ChooseSwitch: DoSwitch(); break;
            case Phase.ChooseItem: UseItem(); break;
        }
    }

    // ---- commands --------------------------------------------------------

    private void ChooseMove()
    {
        if (Acting.Mon!.Moves.Count == 0) return;
        _pendingMoveId = Acting.Mon.Moves[_moveIndex].MoveId;

        var targets = LiveFoes();
        if (targets.Count > 1) { _phase = Phase.ChooseTarget; _targetIndex = 0; Refresh(); return; }
        Commit(CommandKind.Move, _pendingMoveId, target: targets.FirstOrDefault());
    }

    private void Commit(CommandKind kind, string id, Slot? target = null, Wyldkin? subject = null)
    {
        _commands.Add(new Command { Kind = kind, User = Acting, Target = target, Id = id, Subject = subject });

        _acting++;
        while (_acting < _allies.Count && _allies[_acting].Mon is null) _acting++;
        if (_acting < _allies.Count) { _phase = Phase.Menu; _menuIndex = 0; Refresh(); return; }

        RunTurn();
    }

    /// <summary>
    /// Kinds a battle can resolve. Held gear, field items and salvage are in
    /// the bag but mean nothing here, and listing them was a silent no-op:
    /// confirming spent no turn, consumed nothing and printed nothing.
    /// </summary>
    private static readonly string[] BattleKinds = { "capture", "heal", "revive", "cure", "pp", "boost" };

    private List<string> UsableItems() =>
        State.Bag.Keys
            .Where(id => GameData.Items.TryGetValue(id, out var def) && BattleKinds.Contains(def.Kind))
            .OrderBy(k => k)
            .ToList();

    /// <summary>
    /// No move with PP, nothing in the bag that helps, nobody to switch to and
    /// no way to flee a Warden. Without this the turn loop is never entered
    /// again and the battle cannot end — a hang the player can only escape by
    /// killing the process.
    /// </summary>
    private bool Stranded()
    {
        if (Acting.Mon is not { } self || self.Moves.Any(m => m.Usable)) return false;
        if (Setup.IsWild) return false;
        if (UsableItems().Count > 0) return false;
        return !State.LiveParty.Any(w => !w.IsFainted && !OnFieldNow.Contains(w));
    }

    private void DoSwitch()
    {
        var target = State.LiveParty[_listIndex];
        if (OnField(target)) { Say($"{target.DisplayName} is already out.", Phase.Menu); return; }
        if (target.IsFainted) { Say($"{target.DisplayName} cannot fight.", Phase.Menu); return; }
        if (_commands.Any(c => ReferenceEquals(c.Subject, target)))
        { Say($"{target.DisplayName} is already on the way in.", Phase.Menu); return; }

        Commit(CommandKind.Switch, "", subject: target);
    }

    private void UseItem()
    {
        var items = UsableItems();
        if (items.Count == 0) { _phase = Phase.Menu; Refresh(); return; }

        var id = items[_listIndex];
        var def = GameData.GetItem(id);
        var self = Acting.Mon!;

        switch (def.Kind)
        {
            case "capture":
                if (!Setup.IsWild) { Say("You cannot bond another Warden's Wyldkin!", Phase.Menu); return; }
                var wild = LiveFoes();
                if (wild.Count != 1) { Say("There is no opening with two of them out.", Phase.Menu); return; }
                if (!State.TakeItem(id)) { _phase = Phase.Menu; Refresh(); return; }
                AttemptBond(def, wild[0].Mon!);
                return;

            case "heal":
                if (self.Hp >= self.MaxHp) { Say($"{self.DisplayName} is already well.", Phase.Menu); return; }
                if (!State.TakeItem(id)) { _phase = Phase.Menu; Refresh(); return; }
                Commit(CommandKind.Item, id, subject: self);
                return;

            case "revive":
                var down = State.LiveParty.FirstOrDefault(w => w.IsFainted);
                if (down is null) { Say("Nobody needs reviving.", Phase.Menu); return; }
                if (!State.TakeItem(id)) { _phase = Phase.Menu; Refresh(); return; }
                Commit(CommandKind.Item, id, subject: down);
                return;

            // Cures, PP and tonics resolve through Items.ItemUse rather than a
            // second copy of the rules here. It is dry-run first so a refusal
            // costs the player a keypress instead of a turn, and it consumes
            // the item itself — hence no TakeItem on this path.
            case "cure":
            case "pp":
            case "boost":
                if (ItemUse.Preview(State, id, self, PpTarget(self, def)) is { Consumed: false } refusal)
                {
                    Say(refusal.Message, Phase.Menu);
                    return;
                }
                Commit(CommandKind.Item, id, subject: self);
                return;

            default:
                Say($"{def.Name} is no use in a fight.", Phase.Menu);
                return;
        }
    }

    /// <summary>
    /// Which move a single-move PP item should top up. There is no move picker
    /// mid-battle, so it takes the first one actually short of full.
    /// </summary>
    private static int PpTarget(Wyldkin self, ItemDef def)
    {
        if (def.Kind != "pp" || def.AllMoves) return -1;
        return self.Moves.FindIndex(m => m.Pp < m.MaxPp);
    }

    private void AttemptBond(ItemDef orb, Wyldkin target)
    {
        var chance = Combat.BondChance(target, orb.Bonus);
        Say($"Kael threw a {orb.Name}.");
        Say("The orb rocks... once... twice...");

        if (chance <= 0.0)
        {
            Core.AudioEngine.Play("deny");
            Say($"{target.DisplayName} will not be bonded.");
            RunTurn();
            return;
        }

        if (_rng.NextDouble() < chance)
        {
            var where = State.AddWyldkin(target);
            Core.AudioEngine.Play("capture");
            Say(where == "party"
                ? $"Gotcha! {target.DisplayName} joined the party."
                : $"Gotcha! {target.DisplayName} was sent to the reserve.");
            End("bonded");
            return;
        }

        Say("Argh — it broke free!");
        RunTurn();
    }

    private void AttemptRun()
    {
        var mine = LiveAllies().Select(s => s.Mon!.EffectiveSpd).DefaultIfEmpty(1.0).Max();
        var theirs = LiveFoes().Select(s => s.Mon!.EffectiveSpd).DefaultIfEmpty(1.0).Max();
        var odds = Math.Clamp(mine / Math.Max(1.0, theirs) * 0.6, 0.25, 0.95);
        if (_rng.NextDouble() < odds) { Say("Got away safely!"); End("fled"); return; }
        Say("Could not get away!");
        RunTurn();
    }

    // ---- turn ------------------------------------------------------------

    private void RunTurn()
    {
        TurnsTaken++;

        // Switches and items land before any move, in the order they were
        // given. The legacy build had no ordering question here because only
        // one thing on each side ever acted.
        foreach (var c in _commands.Where(c => c.Kind != CommandKind.Move)) Apply(c);

        var queue = _commands.Where(c => c.Kind == CommandKind.Move).ToList();

        // One target list for the whole planning pass, so the damage each foe
        // has already committed can be carried into the next one's choice and
        // the pair concentrates rather than splitting.
        var targets = LiveAllies();
        var mons = targets.Select(s => s.Mon!).ToList();
        var committed = new int[mons.Count];

        // One item across the trainer's side per turn, not one per creature:
        // the bag belongs to the trainer, and two aces topping each other up
        // every round is a stall rather than a fight.
        var spentThisTurn = false;

        foreach (var slot in _foes)
        {
            if (slot.Mon is null || mons.Count == 0) continue;

            if (!spentThisTurn && TrainerReachesForBag(slot)) { spentThisTurn = true; continue; }

            var (moveId, pick) = Combat.ChooseFoeAction(slot.Mon, mons, _rng, committed);
            if (moveId is null) continue;
            queue.Add(new Command { Kind = CommandKind.Move, User = slot, Target = targets[pick], Id = moveId });
            committed[pick] += Combat.CalcDamageSplit(slot.Mon, mons[pick], moveId, new FixedRandom(0.5)).Damage;
        }

        OrderBySpeed(queue);
        foreach (var c in queue) Apply(c);

        foreach (var slot in Field()) Residual(slot);
        Resolve();
    }

    /// <summary>
    /// How many turns this battle has run. Not shown to the player — it is the
    /// instrument <see cref="FoeBagCheck"/> measures a stocked fight against an
    /// unstocked one with, and counting presses instead would measure the
    /// message queue rather than the fight.
    /// </summary>
    public int TurnsTaken { get; private set; }

    /// <summary>
    /// The foe's other possible action: spend one of the trainer's own
    /// restoratives on this slot. True when it did, in which case the slot adds
    /// no attack to the queue — the item IS its turn, exactly as it is when the
    /// player opens their bag.
    ///
    /// The heal lands here rather than in the move queue because the player's
    /// items land here too (the non-move pass above), so both sides' items
    /// resolve before either side's attacks and neither gets to heal off a hit
    /// it has already taken this turn.
    ///
    /// Wild encounters are refused outright: there is no trainer to own a bag.
    /// </summary>
    private bool TrainerReachesForBag(Slot slot)
    {
        if (Setup.IsWild) return false;
        if (Setup.FoeItems.Use(slot.Mon) is not { } spent) return false;

        // No Fx call: BattleFx.Step moves the meter toward the live HP in
        // either direction, so the bar fills on its own. Binding here would
        // snap it instead, which is the one thing a heal should not do.
        Core.AudioEngine.Play("heal");
        Say($"{Setup.TrainerName ?? "The Warden"} used a {spent.Name}!");
        Say(spent.Message);
        return true;
    }

    /// <summary>
    /// Fastest first, ties uniformly random.
    ///
    /// This was an insertion sort over <see cref="Combat.AttackerMovesFirst"/>,
    /// which flips a coin on every tie. That is fair for two actors and not for
    /// four: an element only reaches the front by winning one coin flip per
    /// place it moves, so the first thing inserted starts there while the last
    /// has to win three in a row. The player's orders are always queued before
    /// the foes', so on a field of four equally fast combatants the order was
    /// biased toward the player's side purely by how the queue was built.
    ///
    /// Shuffling first and then sorting stably is uniform for any number of
    /// actors, and cannot pick up an order the caller did not intend to impose.
    /// </summary>
    private void OrderBySpeed(List<Command> queue)
    {
        for (var i = queue.Count - 1; i > 0; i--)
        {
            var j = _rng.Next(0, i + 1);
            (queue[i], queue[j]) = (queue[j], queue[i]);
        }

        var ordered = queue.OrderByDescending(c => Combat.TurnSpeed(c.User.Mon!)).ToList();
        queue.Clear();
        queue.AddRange(ordered);
    }

    private void Apply(Command c)
    {
        switch (c.Kind)
        {
            case CommandKind.Switch:
                c.User.Mon?.ResetBattleStages();
                Enter(c.User, c.Subject!);
                Say($"Go, {c.Subject!.DisplayName}!");
                return;

            case CommandKind.Item:
                ApplyItem(c);
                return;

            default:
                if (c.User.Mon is null) return;
                var target = c.Target;
                // The chosen target can be down by the time this action comes
                // round, so the hit falls on whoever is still standing rather
                // than being spent on a corpse.
                if (target?.Mon is null || target.Mon.IsFainted)
                    target = (c.User.Player ? LiveFoes() : LiveAllies()).FirstOrDefault();
                if (target is not null) UseMove(c.User, target, c.Id);
                return;
        }
    }

    private void ApplyItem(Command c)
    {
        var def = GameData.GetItem(c.Id);
        var subject = c.Subject!;

        if (def.Kind is "cure" or "pp" or "boost")
        {
            Say(ItemUse.UseOn(State, c.Id, subject, PpTarget(subject, def)).Message);
            return;
        }

        if (def.Kind == "revive")
        {
            subject.Hp = Math.Max(1, (int)(subject.MaxHp * def.Power));
            subject.Ailment = Ailment.None;
            // SleepTurns as well as the condition: a Wyldkin that fainted while
            // asleep keeps its counter otherwise, which leaves it awake with a
            // live sleep timer — exactly the state BattleSim.Assert and
            // DoubleBattleCheck.Assert call a failure. Items.ItemUse has always
            // cleared both; this path cleared only one.
            subject.SleepTurns = 0;
            Say($"{subject.DisplayName} opened its eyes.");
            return;
        }

        var healed = Math.Min((int)def.Power, subject.MaxHp - subject.Hp);
        subject.Hp += healed;
        Say($"{subject.DisplayName} recovered {healed} HP.");
    }

    private static void Enter(Slot slot, Wyldkin mon)
    {
        slot.Mon = mon;
        slot.Fx.Bind(mon.Hp);
        slot.Fx.Enter();
    }

    private void UseMove(Slot userSlot, Slot targetSlot, string moveId)
    {
        var user = userSlot.Mon!;
        var target = targetSlot.Mon!;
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
            var before = target.Ailment;
            var text = Combat.ApplyStatusEffect(user, target, move, _rng);
            if (target.Ailment != before) Core.AudioEngine.Play("status");
            if (text is not null) Say(text);
            return;
        }

        var result = Combat.CalcDamageSplit(user, target, moveId, _rng);

        // Name read before the charm is spent, or the line that reports it
        // would have nothing left to name.
        var charm = Held.NameOf(target);
        var dealt = Held.Endure(target, result.Damage, out var endured);
        target.Hp = Math.Max(0, target.Hp - dealt);

        // Pitched by effectiveness, so the player hears whether a hit landed
        // well before reading the line that says so.
        Core.AudioEngine.PlayHit(result.Multiplier);
        userSlot.Fx.Lunge();
        targetSlot.Fx.Hit(result.Multiplier);
        if (target.IsFainted) { Core.AudioEngine.Play("faint"); targetSlot.Fx.Faint(); }

        if (result.Crit) Say("A critical hit!");
        if (Combat.EffectivenessText(result.Multiplier) is { } eff) Say(eff);
        if (endured) Say($"{target.DisplayName}'s {charm} held it at one HP.");

        if (!target.IsFainted && _rng.NextDouble() < move.AilmentChance
            && Combat.Inflict(target, move.Inflicts, _rng))
        {
            Core.AudioEngine.Play("status");
            Say(target.DisplayName + Ui.AilmentVerb(target.Ailment));
        }

        if (target.IsFainted) Say($"{target.DisplayName} fainted!");
        else Pinch(targetSlot);
    }

    /// <summary>The holder's one second wind, whatever brought it low.</summary>
    private void Pinch(Slot slot)
    {
        if (slot.Mon is not { } w) return;
        var charm = Held.NameOf(w);
        var healed = Held.PinchHeal(w);
        if (healed <= 0) return;
        Say($"{w.DisplayName}'s {charm} burns out, restoring {healed} HP.");
    }

    private void Residual(Slot slot)
    {
        if (slot.Mon is not { IsFainted: false } w) return;

        if (w.Ailment == Ailment.Sleep && w.SleepTurns > 0)
        {
            w.SleepTurns--;
            if (w.SleepTurns == 0) { w.Ailment = Ailment.None; Say($"{w.DisplayName} woke up."); }
        }
        var dmg = Combat.ResidualDamage(w);
        if (dmg <= 0) return;
        w.Hp = Math.Max(0, w.Hp - dmg);
        slot.Fx.Hit(1.0);
        Say($"{w.DisplayName} is hurt by its {w.Ailment.ToString().ToLowerInvariant()}.");
        if (w.IsFainted) { slot.Fx.Faint(); Say($"{w.DisplayName} fainted!"); }
        else Pinch(slot);
    }

    // ---- resolution ------------------------------------------------------

    private void Resolve()
    {
        foreach (var slot in _foes)
        {
            if (slot.Mon is not { IsFainted: true } down) continue;
            slot.Mon = null;
            AwardXp(down);
        }
        SendOutFoes(announce: true);

        if (_foes.All(s => s.Mon is null))
        {
            Payout = CinderPayout();
            if (Payout > 0) Say($"Received {Payout} cinders.");
            End("won");
            return;
        }

        foreach (var slot in _allies) if (slot.Mon is { IsFainted: true }) slot.Mon = null;
        SendOutAllies(announce: true);

        if (_allies.All(s => s.Mon is null)) { End("lost"); return; }

        _commands.Clear();
        _acting = 0;
        while (_acting < _allies.Count && _allies[_acting].Mon is null) _acting++;

        _afterMessage = Phase.Menu;
        _phase = _messages.Count > 0 ? Phase.Message : Phase.Menu;
        Refresh();
    }

    /// <summary>
    /// Cinders this battle won, after any Toll Purse carried by a Wyldkin that
    /// was still standing at the end. Zero until the battle is won; GameRoot
    /// reads it and does the paying, so the figure said here and the figure
    /// banked cannot drift apart.
    /// </summary>
    public int Payout { get; private set; }

    private int CinderPayout()
    {
        if (Setup.IsWild || Setup.Reward <= 0) return 0;
        var scale = _allies.Where(s => s.Mon is not null)
                           .Select(s => Held.CinderMultiplier(s.Mon!))
                           .DefaultIfEmpty(1.0).Max();
        return (int)(Setup.Reward * scale);
    }

    /// <summary>
    /// What a party member that was not on the field earns, as a fraction of
    /// what one that was earns.
    ///
    /// A single battle has exactly one creature on the field, so paying only
    /// the field meant five of six party members never levelled at all. A
    /// 20,000-action playthrough finished Elari — the starter the whole plot is
    /// about — at L5 after 124 battles, because once anything else was caught
    /// it stopped being sent out, and lost to the first Elder three times.
    ///
    /// Three quarters, because that is where the measurement puts it, not
    /// because it is the tidy number. Playthroughs (tools/godot.sh --play, 20k
    /// actions each, unseeded so every run differs), by share:
    ///
    ///   share   runs  sigil1  sigil2  mean flags  mean maps  Elari  spread
    ///   none       8    5/8     0/8         30.6        9.4    5.4    14.6
    ///   0.50      16    6/16    0/16        28.2        8.8   16.8     1.9
    ///   0.75       8    7/8     4/8         64.8       18.3   23.3     0.5
    ///   1.00       9    8/9     5/9         56.2       15.9   23.6     0.3
    ///
    /// Every share fixes the thing this exists for — the party stops being one
    /// creature and five ornaments, and the level spread collapses from ~15 to
    /// ~1. But a half does not move the run: 28.2 flags against the old 30.6,
    /// inside the noise. The flag counts are bimodal, because Tovak's sigil
    /// opens the south gate and everything past it compounds; a run either gets
    /// through or circles the Circle of Stone. At 0.5 none of 16 runs got
    /// through (best 45 flags); at 0.75 five of eight did (73-114 flags), and
    /// four of eight went on to beat the second Elder, which no run at any
    /// lower share has ever done.
    ///
    /// Above 0.75 nothing further is bought — 1.0 measures the same inside the
    /// noise — and 1.0 would mean a creature earns exactly as much sitting in
    /// the party as fighting, which is one fewer reason to ever send anything
    /// out. So the bench keeps a visible discount and the threshold is cleared.
    /// </summary>
    public const double BenchXpShare = 0.75;

    /// <summary>
    /// XP for a defeated foe. Everyone the player had on the field splits the
    /// reward — including one that fainted on the same turn, which is how a
    /// single battle has always paid out — and everyone else still in the party
    /// earns <see cref="BenchXpShare"/> of that same share.
    /// </summary>
    private void AwardXp(Wyldkin defeated)
    {
        var field = _allies.Where(s => s.Mon is not null).Select(s => s.Mon!).ToList();
        if (field.Count == 0) return;

        var share = Math.Max(1, defeated.XpReward / field.Count);
        var bench = State.LiveParty.Where(w => !field.Contains(w)).ToList();
        var fanfare = false;

        foreach (var w in field)
        {
            var xp = Math.Max(1, (int)(share * Held.XpMultiplier(w)));
            if (Grow(w, xp) is { } reached) { Say($"{w.DisplayName} grew to level {reached}!"); fanfare = true; }
            Say($"{w.DisplayName} gained {xp} XP.");
            EvolveIfDue(w);
        }

        // The bench is summarised rather than itemised. One "gained N XP" line
        // each turns every foe that falls into six presses of confirm, and the
        // log shows exactly one message at a time.
        if (bench.Count > 0)
        {
            var benchShare = Math.Max(1, (int)(share * BenchXpShare));
            var total = 0;
            var grown = new List<string>();
            foreach (var w in bench)
            {
                var xp = Math.Max(1, (int)(benchShare * Held.XpMultiplier(w)));
                total += xp;
                if (Grow(w, xp) is { } reached) { grown.Add($"{w.DisplayName} L{reached}"); fanfare = true; }
                EvolveIfDue(w);
            }
            Say($"The rest of the party gained {total} XP between them.");
            if (grown.Count > 0) Say("Also grew: " + string.Join(", ", grown) + ".");
        }

        if (fanfare) Core.AudioEngine.Play("levelup");
    }

    /// <summary>
    /// Grants XP and reports the level reached, or null when none was gained.
    ///
    /// One line per creature, not one per level: a bench member that has sat
    /// out twenty battles can clear four thresholds on a single payout, and six
    /// creatures doing that at once is a log nobody can read.
    /// </summary>
    private static int? Grow(Wyldkin w, int xp)
    {
        var levels = w.GainXp(xp);
        return levels.Count > 0 ? levels[^1] : null;
    }

    /// <summary>
    /// Evolution can chain: a single battle may grant enough levels to clear
    /// two thresholds, so keep going until none is pending. The guard is
    /// belt-and-braces against a cyclic evolvesTo in the data.
    /// </summary>
    private void EvolveIfDue(Wyldkin w)
    {
        var hops = 0;
        while (w.PendingEvolution() is { } into && hops++ < 5)
        {
            var wasNamed = w.Nickname is not null;
            var before = w.DisplayName;
            State.Evolve(w, into);
            Core.AudioEngine.Play("evolve");
            Say(wasNamed
                ? $"{before} is changing... and is now a {w.Species.Name}!"
                : $"{before} is changing... into {w.Species.Name}!");
        }
    }

    private void SendOutFoes(bool announce)
    {
        foreach (var slot in _foes)
        {
            if (slot.Mon is not null || _foeSent >= Setup.Foes.Count) continue;
            var next = Setup.Foes[_foeSent++];
            Enter(slot, next);
            if (announce)
                Say(Setup.IsWild
                    ? $"Another {next.DisplayName} appears!"
                    : $"{Setup.TrainerName} sent out {next.DisplayName}!");
        }
    }

    private void SendOutAllies(bool announce)
    {
        foreach (var slot in _allies)
        {
            if (slot.Mon is not null) continue;
            var next = State.LiveParty.FirstOrDefault(w => !w.IsFainted && !OnField(w));
            if (next is null) continue;
            Enter(slot, next);
            if (announce) Say($"Go, {next.DisplayName}!");
        }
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
        foreach (var slot in Field())
            slot.Info.Text = slot.Mon is null ? "" : Describe(slot.Mon, slot.Player);

        _log.Text = _messages.Count > 0 ? _messages.Peek() : "";

        _options.Text = _phase switch
        {
            Phase.Menu => Prompt() + RenderChoices(MenuItems, _menuIndex),
            Phase.ChooseMove => Prompt() + RenderMoves(),
            Phase.ChooseTarget => RenderTargets(),
            Phase.ChooseSwitch => RenderParty(),
            Phase.ChooseItem => RenderBag(),
            Phase.Message => _messages.Count > 0 ? "[Z] continue" : "",
            Phase.Over => $"[Z] close",
            _ => "",
        };

        _stage.QueueRedraw();
        _glow.QueueRedraw();
    }

    /// <summary>Whose order is being taken. Blank in a single battle, where
    /// there is never any doubt.</summary>
    private string Prompt() =>
        _allies.Count > 1 && _acting < _allies.Count && _allies[_acting].Mon is { } w
            ? $"{w.DisplayName}:  " : "";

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
        var lines = Acting.Mon!.Moves.Select((slot, i) =>
        {
            var m = slot.Def;
            return $"{(i == _moveIndex ? ">" : " ")} {m.Name} ({m.Type}) {slot.Pp}/{slot.MaxPp}";
        }).ToList();
        lines.Add("[X] back");
        return string.Join("    ", lines);
    }

    private string RenderTargets()
    {
        var lines = LiveFoes().Select((s, i) =>
            $"{(i == _targetIndex ? ">" : " ")} {s.Mon!.DisplayName} {s.Mon.Hp}/{s.Mon.MaxHp}");
        return "Attack which?    " + string.Join("    ", lines) + "    [X] back";
    }

    private string RenderParty()
    {
        // Which party member is already out only needs saying when two are.
        var lines = State.LiveParty.Select((w, i) =>
        {
            var note = w.IsFainted ? " (down)" : _allies.Count > 1 && OnField(w) ? " (out)" : "";
            return $"{(i == _listIndex ? ">" : " ")} {w.DisplayName} Lv{w.Level} {w.Hp}/{w.MaxHp}{note}";
        });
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
        foreach (var slot in Field())
            if (slot.Mon is not null) Ui.DrawPanel(_stage, InfoPanel(slot.Info));
        Ui.DrawPanel(_stage, new Rect2(4, 152, 376, 58));

        foreach (var slot in _foes) if (slot.Mon is not null) DrawCombatant(slot, 1f);
        foreach (var slot in _allies) if (slot.Mon is not null) DrawCombatant(slot, -1f);

        foreach (var slot in Field())
            if (slot.Mon is not null) DrawHpBar(slot);
    }

    /// <summary>The frame behind an info label, derived from the label's own
    /// position so the two cannot drift apart. Tall enough for the label's
    /// three lines at 16px each — the name, the meter's row, and the numbers.</summary>
    private static Rect2 InfoPanel(Label info) =>
        new(info.Position - new Vector2(4, 4), new Vector2(BarSize.X + 8, 55));

    private void DrawHpBar(Slot slot)
    {
        var w = slot.Mon!;
        var fraction = w.MaxHp <= 0 ? 0.0 : slot.Fx.ShownHp / w.MaxHp;
        Ui.DrawBar(_stage, new Rect2(slot.Info.Position + BarInset, BarSize), fraction, Ui.HpColour(fraction));
    }

    private void DrawGlow()
    {
        foreach (var (species, at) in _lit) Ui.DrawCreatureGlow(_glow, species, at);
    }

    private void DrawCombatant(Slot slot, float faceX)
    {
        var w = slot.Mon!;
        var centre = slot.Home + slot.Fx.Offset;
        var tint = slot.Fx.Modulate;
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
