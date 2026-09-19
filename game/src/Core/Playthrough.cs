using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;
using Ashvale.Battle;
using Ashvale.World;

namespace Ashvale.Core;

/// <summary>
/// Plays the game from a new save until it stops making progress, and reports
/// what happened on the way.
///
/// Every other check in this project proves a part in isolation: the formulas
/// match legacy, the maps flood-fill, a battle terminates, an item does
/// something. None of them answers the question that actually matters, which is
/// whether the thing can be played from the first screen to the last — and
/// nobody has ever sat down and done it. So this drives the real
/// <see cref="GameRoot"/>, with its real world/battle handoff, reward payout
/// and wipe handling, through the same three surfaces a player has: walk onto a
/// cell, press confirm, move a cursor.
///
/// What it does NOT cover, and should not be read as covering: input mapping,
/// animation, timing, and anything that only goes wrong on a device. It walks
/// by calling <see cref="WorldScene.WalkOnto"/> for each cell of a path rather
/// than holding a direction, so arrival logic is exercised and the step
/// animation is not.
///
/// Run with: tools/godot.sh --headless -- --play
/// </summary>
public static class Playthrough
{
    /// <summary>Overworld actions before the run is called stuck.</summary>
    private const int DefaultBudget = 20000;

    /// <summary>Inputs one battle may take before it is called a hang.</summary>
    private const int BattleInputCap = 3000;

    private sealed record Milestone(string Flag, int Step, int Level, int Party, int Cinders, string Map);

    private static readonly StringBuilder Out = new();
    private static void Line(string s = "") { Out.AppendLine(s); GD.Print(s); }

    public static async Task Run(Node host, int budget = DefaultBudget)
    {
        var root = new GameRoot { Name = "PlayRoot" };
        host.AddChild(root);
        await Frame(host);

        root.BeginNewGame();
        await Frame(host);

        if (root.DrivenWorld is null)
        {
            Line("playthrough: a new game did not produce a world at all");
            Report(null, new List<Milestone>(), 0, "no world");
            return;
        }

        var state = root.DrivenState;
        var milestones = new List<Milestone>();
        var seenFlags = new HashSet<string>(state.Flags);

        var walker = new Walker();
        var fights = new List<(int Step, string Who, string Outcome, int Level)>();
        var battles = 0;
        var battleInputs = 0;
        var losses = 0;
        var step = 0;
        (string Who, string Outcome, int Level)? fighting = null;
        string stopped;

        while (true)
        {
            if (step++ >= budget) { stopped = $"ran out of budget after {budget} actions"; break; }

            // Flags are the only honest progress signal: they are what gates
            // every warp and every story beat, so a run that stops setting them
            // has stopped playing even if it is still walking around.
            foreach (var flag in state.Flags)
            {
                if (!seenFlags.Add(flag)) continue;
                var w = root.DrivenWorld;
                milestones.Add(new Milestone(flag, step, PartyLevel(state), state.LiveParty.Count,
                                             state.Cinders, w?.CurrentMapId ?? "?"));
                walker.Progressed();
            }

            if (state.Flag("act1done")) { stopped = "reached act1done"; break; }

            if (root.DrivenBattle is { } battle)
            {
                if (walker.EnterBattle()) battles++;

                // Read every iteration, because GameRoot frees the scene the
                // instant it emits BattleFinished — by the time the loop could
                // ask "how did that go", there is nothing left to ask.
                fighting = (battle.Setup.IsWild ? "wild" : battle.Setup.TrainerName,
                            battle.Outcome, PartyLevel(state));

                if (++battleInputs > BattleInputCap * battles)
                {
                    stopped = $"a battle took more than {BattleInputCap} inputs and never ended";
                    break;
                }
                Fight(battle, state);
                await Frame(host);
                continue;
            }

            if (walker.LeaveBattle() && fighting is { } done)
            {
                fights.Add((step, done.Who, done.Outcome, done.Level));

                // A loss is not the end of the road — the player heals up and
                // comes back, and every Elder's own dialogue says so. Without
                // this the run walks away from the first boss it fails and
                // calls the game finished.
                if (done.Outcome == "lost" && done.Who != "wild")
                {
                    losses++;
                    walker.Progressed();
                    walker.GrindAfterLoss(state);
                }
                fighting = null;
            }

            var dialogue = root.DrivenDialogue;
            if (dialogue.IsOpen)
            {
                // Yes to everything: a run that declines quests and refuses
                // offered battles is not a playthrough of this game.
                if (dialogue.IsAsking) dialogue.Answer(true); else dialogue.Advance();
                await Frame(host);
                continue;
            }

            if (root.DrivenWorld is not { } world) { stopped = "the world disappeared"; break; }

            if (!walker.Act(world, state))
            {
                stopped = walker.StuckReason ?? "nothing left to do and act1done never set";
                break;
            }
            await Frame(host);
        }

        Line($"playthrough: {stopped}");
        Line($"  {step:N0} actions, {battles} battles ({losses} trainer losses), " +
             $"{walker.MapsSeen.Count} maps entered, {walker.Talks} conversations, " +
             $"{walker.GrindBattles} actions spent grinding");
        Line();
        Line("=== the route it walked ===");
        Line("  " + string.Join(" -> ", walker.Route));
        Line();
        Line("=== every trainer fight, in order ===");
        foreach (var f in fights.Where(f => f.Who != "wild"))
            Line($"  {f.Step,6}  {f.Who,-22} {f.Outcome,-6} at party L{f.Level}");
        var wild = fights.Count(f => f.Who == "wild");
        Line($"  (+{wild} wild encounters)");

        Report(root.DrivenState, milestones, battles, stopped);

        host.RemoveChild(root);
        root.QueueFree();
    }

    private static int PartyLevel(GameState s) =>
        s.LiveParty.Count == 0 ? 0 : (int)Math.Round(s.LiveParty.Average(w => w.Level));

    private static async Task Frame(Node host) =>
        await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);

    // ---- the overworld player -------------------------------------------

    /// <summary>
    /// Walks the map, talks to everything, and takes every warp it can.
    ///
    /// It has no route: the critical path is discovered by exhausting whatever
    /// is reachable and retrying once a flag changes, which is the same thing a
    /// player does when a gate opens. Hard-coding the intended route would make
    /// the harness agree with the design document rather than with the game.
    /// </summary>
    private sealed class Walker
    {
        public readonly HashSet<string> MapsSeen = new();
        public readonly List<string> Route = new();
        public int Talks;
        public string? StuckReason;

        private readonly Queue<Vector2I> _path = new();
        private readonly HashSet<string> _done = new();

        /// <summary>Warps that were stood on and did not move us — gated, and
        /// worth retrying only once something has changed.</summary>
        private readonly HashSet<string> _blocked = new();

        /// <summary>When each doorway was last walked through, for round-robin.</summary>
        private readonly Dictionary<string, int> _lastUsed = new();
        private int _hops;

        private string _onMap = "";
        private (int x, int y)? _faceAfter;
        private string? _tryingWarp;
        private int _idle;
        private int _hopsSinceProgress;
        private bool _inBattle;

        /// <summary>
        /// Losing to a trainer sends the player into the grass, not straight
        /// back into the same fight. Until the strongest party member has
        /// gained this many levels, the walker stops talking to anyone and
        /// just hunts encounters — which is the only way to find out whether
        /// the curve can be climbed at all, rather than measuring a harness
        /// that throws itself at a boss twenty times.
        /// </summary>
        private const int GrindLevels = 2;

        private int _grindTo;
        public int GrindBattles;

        public void GrindAfterLoss(GameState state) => _grindTo = TopLevel(state) + GrindLevels;

        private static int TopLevel(GameState s) =>
            s.LiveParty.Count == 0 ? 0 : s.LiveParty.Max(w => w.Level);

        /// <summary>A flag changed, so everything refused before may now answer.</summary>
        public void Progressed()
        {
            _done.Clear();
            _blocked.Clear();
            _idle = 0;
            _hopsSinceProgress = 0;
        }

        public bool EnterBattle()
        {
            if (_inBattle) return false;
            _inBattle = true;
            _path.Clear();
            _faceAfter = null;
            _tryingWarp = null;
            return true;
        }

        /// <summary>True on the one call where a battle has just ended.</summary>
        public bool LeaveBattle()
        {
            if (!_inBattle) return false;
            _inBattle = false;
            return true;
        }

        public bool Act(WorldScene world, GameState state)
        {
            // A shopkeeper opens a screen rather than a conversation, and it
            // holds input until something cancels it. Nothing in the main loop
            // could, so the run sat in front of the Circle of Stone's shop and
            // spent 18,500 of its 20,000 actions doing nothing at all.
            if (world.MenuOpen) { world.CloseMenu(); return true; }
            if (world.IsBusy) return true;

            if (world.CurrentMapId != _onMap)
            {
                _onMap = world.CurrentMapId;
                MapsSeen.Add(_onMap);
                Route.Add(_onMap);
                _path.Clear();
                _faceAfter = null;
                _tryingWarp = null;
                _idle = 0;

                // Hopping between two exhausted maps forever is the one way
                // this can spin without the budget noticing, so progress is
                // counted in doorways as well as in flags.
                if (++_hopsSinceProgress > 60)
                {
                    StuckReason = $"walked through {_hopsSinceProgress} doorways without gaining a flag — " +
                                  $"stopped on '{_onMap}'";
                    return false;
                }
            }

            if (_path.Count > 0)
            {
                var cell = _path.Dequeue();
                world.WalkOnto(cell.X, cell.Y);
                return true;
            }

            // Stood on the warp and the map did not change: it is gated, and
            // retrying it is what a player does after something opens.
            if (_tryingWarp is { } stuck) { _blocked.Add(stuck); _tryingWarp = null; }

            if (_faceAfter is { } target)
            {
                _faceAfter = null;
                world.Face(Toward(world.PlayerCell, new Vector2I(target.x, target.y)));
                Talks++;
                world.Act();
                return true;
            }

            // Grinding: walk the grass on a map that has any, and talk to
            // nobody until the party has actually grown.
            if (_grindTo > 0)
            {
                if (TopLevel(state) >= _grindTo) { _grindTo = 0; _done.Clear(); }
                else
                {
                    GrindBattles++;
                    if (world.CurrentMap.Encounters is not null)
                    {
                        if (Wander(world.CurrentMap, world.PlayerCell,
                                   Reachable(world.CurrentMap, world.PlayerCell))) return true;
                    }
                    else if (TakeAnyDoor(world)) return true;
                }
            }

            return ChooseGoal(world, state);
        }

        /// <summary>
        /// Nearest thing on this map that has not been exhausted since the last
        /// flag change: an NPC to talk to, a sign to read, or a warp to take.
        /// </summary>
        private bool ChooseGoal(WorldScene world, GameState state)
        {
            var map = world.CurrentMap;
            var from = world.PlayerCell;
            var reach = Reachable(map, from);

            // Talk to everything first, then walk through a door to somewhere
            // new, and only back out through a door already used when this map
            // has nothing else. That ordering is what makes it explore rather
            // than bounce between the first two rooms it finds.
            var talk = new List<(int cost, Vector2I stand, int tx, int ty, string key)>();
            var fresh = new List<(int cost, Vector2I stand, string key)>();
            var back = new List<(int cost, Vector2I stand, string key)>();

            void Interactable(int x, int y, string key)
            {
                if (_done.Contains(key)) return;
                foreach (var n in Neighbours(new Vector2I(x, y)))
                    if (reach.TryGetValue(n, out var c))
                        talk.Add((c, n, x, y, key));
            }

            foreach (var npc in world.NpcsHere)
                Interactable(npc.X, npc.Y, $"{_onMap}:npc:{npc.Id}:{npc.X},{npc.Y}");
            foreach (var sign in map.Signs)
                Interactable(sign.X, sign.Y, $"{_onMap}:sign:{sign.X},{sign.Y}");

            // Warps are keyed by where they GO, not by which cell they are:
            // a doorway is authored as a pair of adjacent cells, so keying by
            // cell made one door look like two and marking one "used" left the
            // other as the only way back out of a dead end.
            foreach (var warp in map.Warps)
            {
                var key = $"{_onMap}->{warp.To}";
                if (_blocked.Contains(key)) continue;
                if (!reach.TryGetValue(new Vector2I(warp.X, warp.Y), out var c)) continue;
                (MapsSeen.Contains(warp.To) ? back : fresh).Add((c, new Vector2I(warp.X, warp.Y), key));
            }

            if (talk.Count == 0 && fresh.Count == 0 && back.Count == 0)
            {
                // Nothing new here. Wandering is not idling: an unexplored
                // corner can hold a trigger, and wild encounters are how the
                // party levels at all, so a lap of the map is a real move.
                if (_idle++ < 3 && Wander(map, from, reach)) return true;

                // Say what was on the map and why none of it counted, or the
                // report tells you it stopped without telling you what it was
                // looking at.
                var warps = map.Warps.Select(w => w.To).Distinct().Select(to =>
                {
                    var key = $"{_onMap}->{to}";
                    var cells = map.Warps.Where(w => w.To == to);
                    var why = _blocked.Contains(key) ? "GATED"
                        : !cells.Any(w => reach.ContainsKey(new Vector2I(w.X, w.Y))) ? "UNREACHABLE"
                        : "open";
                    return $"{to}({why})";
                });
                StuckReason = $"nothing left to do on '{_onMap}' and act1done never set " +
                              $"(party L{PartyLevel(state)} x{state.LiveParty.Count}, " +
                              $"{state.Cinders} cinders, {state.Flags.Count} flags)\n" +
                              $"             exits: {string.Join(", ", warps)}";
                return false;
            }

            if (talk.Count > 0)
            {
                var t = talk.OrderBy(x => x.cost).First();
                _done.Add(t.key);
                foreach (var cell in PathTo(reach, from, t.stand)) _path.Enqueue(cell);
                _faceAfter = (t.tx, t.ty);
                return true;
            }

            // A new door is worth crossing the map for; an old one is only a
            // way out, so take the one used longest ago rather than the
            // nearest. Nearest-first meant a town with two exits bounced
            // through the same one sixty times while the road it needed sat
            // four tiles further away.
            var door = fresh.Count > 0
                ? fresh.OrderBy(x => x.cost).First()
                : back.OrderBy(x => _lastUsed.GetValueOrDefault(x.key, -1)).ThenBy(x => x.cost).First();
            _lastUsed[door.key] = _hops++;
            _tryingWarp = door.key;
            foreach (var cell in PathTo(reach, from, door.stand)) _path.Enqueue(cell);
            if (_path.Count == 0) world.WalkOnto(door.stand.X, door.stand.Y);
            return true;
        }

        /// <summary>Any reachable exit, for when the grass is somewhere else.</summary>
        private bool TakeAnyDoor(WorldScene world)
        {
            var map = world.CurrentMap;
            var from = world.PlayerCell;
            var reach = Reachable(map, from);
            var doors = map.Warps
                .Where(w => !_blocked.Contains($"{_onMap}->{w.To}")
                            && reach.ContainsKey(new Vector2I(w.X, w.Y)))
                .OrderBy(w => _lastUsed.GetValueOrDefault($"{_onMap}->{w.To}", -1))
                .ToList();
            if (doors.Count == 0) return false;
            var d = doors[0];
            _lastUsed[$"{_onMap}->{d.To}"] = _hops++;
            _tryingWarp = $"{_onMap}->{d.To}";
            foreach (var cell in PathTo(reach, from, new Vector2I(d.X, d.Y))) _path.Enqueue(cell);
            if (_path.Count == 0) world.WalkOnto(d.X, d.Y);
            return true;
        }

        private bool Wander(MapData map, Vector2I from, Dictionary<Vector2I, int> reach)
        {
            // A different far corner each time: the same round trip would
            // re-walk one strip of grass and skew which species turn up.
            var far = reach.Where(kv => kv.Value > 2).OrderByDescending(kv => kv.Value).ToList();
            if (far.Count == 0) return false;
            var pick = far[_hops++ % Math.Min(far.Count, 8)];
            foreach (var cell in PathTo(reach, from, pick.Key)) _path.Enqueue(cell);
            return _path.Count > 0;
        }

        private static string Toward(Vector2I from, Vector2I to)
        {
            var d = to - from;
            if (Math.Abs(d.X) > Math.Abs(d.Y)) return d.X > 0 ? "right" : "left";
            return d.Y > 0 ? "down" : "up";
        }

        private static IEnumerable<Vector2I> Neighbours(Vector2I c)
        {
            yield return c + Vector2I.Up;
            yield return c + Vector2I.Down;
            yield return c + Vector2I.Left;
            yield return c + Vector2I.Right;
        }

        /// <summary>Cost-from-here for every walkable cell, by flood fill.</summary>
        private static Dictionary<Vector2I, int> Reachable(MapData map, Vector2I from)
        {
            var cost = new Dictionary<Vector2I, int> { [from] = 0 };
            var queue = new Queue<Vector2I>();
            queue.Enqueue(from);
            while (queue.Count > 0)
            {
                var at = queue.Dequeue();
                foreach (var n in Neighbours(at))
                {
                    if (cost.ContainsKey(n)) continue;
                    if (n.Y < 0 || n.Y >= map.Tiles.Count) continue;
                    if (n.X < 0 || n.X >= map.Tiles[n.Y].Length) continue;
                    if (GameData.IsSolid(map, n.X, n.Y)) continue;
                    cost[n] = cost[at] + 1;
                    queue.Enqueue(n);
                }
            }
            return cost;
        }

        private static List<Vector2I> PathTo(Dictionary<Vector2I, int> cost, Vector2I from, Vector2I to)
        {
            var path = new List<Vector2I>();
            if (!cost.TryGetValue(to, out var c)) return path;
            var at = to;
            while (at != from)
            {
                path.Add(at);
                var next = Neighbours(at).FirstOrDefault(n => cost.TryGetValue(n, out var nc) && nc == c - 1);
                if (!cost.ContainsKey(next)) break;
                at = next;
                c--;
            }
            path.Reverse();
            return path;
        }
    }

    // ---- the battle player ----------------------------------------------

    /// <summary>
    /// One input, from a policy rather than at random: attack with whatever
    /// hits hardest, heal when badly hurt, switch when knocked out, and throw
    /// an orb at a weakened wild target while there is still room in the party.
    ///
    /// A random presser badly understates what a battle costs — it is why the
    /// audit's Tovak rows sit so low — so the numbers this reports are meant to
    /// be read as "a competent player", not "the average one".
    /// </summary>
    private static void Fight(BattleScene battle, GameState state)
    {
        switch (battle.CurrentPhase)
        {
            case BattleScene.Phase.Message:
            case BattleScene.Phase.Over:
                battle.OnConfirm();
                return;

            case BattleScene.Phase.Menu:
                Choose(battle, battle.MenuCursor, MenuWanted(battle, state), battle.MenuChoices.Count);
                return;

            case BattleScene.Phase.ChooseMove:
                Choose(battle, battle.MoveCursor, BestMove(battle), battle.ActingMon?.Moves.Count ?? 1);
                return;

            case BattleScene.Phase.ChooseTarget:
                battle.OnConfirm();
                return;

            case BattleScene.Phase.ChooseSwitch:
                Choose(battle, battle.ListCursor, BestSwitch(battle, state), state.LiveParty.Count);
                return;

            case BattleScene.Phase.ChooseItem:
                Choose(battle, battle.ListCursor, BestItem(battle, state), battle.BagChoices.Count);
                return;
        }
    }

    /// <summary>Moves the cursor one place toward the wanted row, or confirms
    /// once it is on it. One press per call, exactly as a player would.</summary>
    private static void Choose(BattleScene battle, int cursor, int want, int count)
    {
        if (count <= 0 || cursor == want) { battle.OnConfirm(); return; }
        battle.Move(1);
    }

    private static int MenuWanted(BattleScene battle, GameState state)
    {
        var items = battle.MenuChoices;
        var self = battle.ActingMon;

        if (self is not null && !self.IsFainted)
        {
            var hurt = self.Hp * 100 / Math.Max(1, self.MaxHp) < 30;
            if (hurt && HealIndex(battle) >= 0) return IndexOf(items, "Bag");

            // Bonding is how the party is built, and a party is what the
            // Elder fights need. Only worth an orb once the target is weak.
            if (battle.Wild && state.LiveParty.Count < 6 && OrbIndex(battle) >= 0
                && battle.FoesOnField.FirstOrDefault() is { } foe
                && foe.Hp * 100 / Math.Max(1, foe.MaxHp) < 35
                && !state.Bonded.Contains(foe.SpeciesId))
                return IndexOf(items, "Bag");
        }

        return IndexOf(items, "Fight");
    }

    private static int IndexOf(IReadOnlyList<string> items, string want)
    {
        for (var i = 0; i < items.Count; i++) if (items[i] == want) return i;
        return 0;
    }

    private static int BestMove(BattleScene battle)
    {
        var self = battle.ActingMon;
        var foe = battle.FoesOnField.FirstOrDefault();
        if (self is null || foe is null || self.Moves.Count == 0) return 0;

        var best = 0;
        var bestScore = double.NegativeInfinity;
        for (var i = 0; i < self.Moves.Count; i++)
        {
            var slot = self.Moves[i];
            if (!slot.Usable) continue;
            var move = GameData.GetMove(slot.MoveId);
            var score = move.Power > 0
                ? Combat.CalcDamageSplit(self, foe, slot.MoveId, new FixedRandom(0.5)).Damage
                  * (move.Accuracy / 100.0)
                : 1.0;   // a status move only when nothing else is left
            if (score > bestScore) { bestScore = score; best = i; }
        }
        return best;
    }

    private static int BestSwitch(BattleScene battle, GameState state)
    {
        var onField = battle.OnFieldNow.ToHashSet();
        var party = state.LiveParty;
        var best = 0;
        var bestHp = -1;
        for (var i = 0; i < party.Count; i++)
        {
            if (party[i].IsFainted || onField.Contains(party[i])) continue;
            if (party[i].Hp <= bestHp) continue;
            bestHp = party[i].Hp;
            best = i;
        }
        return best;
    }

    private static int BestItem(BattleScene battle, GameState state)
    {
        var self = battle.ActingMon;
        if (self is not null && self.Hp * 100 / Math.Max(1, self.MaxHp) < 30 && HealIndex(battle) is var h and >= 0)
            return h;
        var orb = OrbIndex(battle);
        return orb >= 0 ? orb : 0;
    }

    private static int HealIndex(BattleScene battle) => FirstOfKind(battle, "heal");
    private static int OrbIndex(BattleScene battle) => FirstOfKind(battle, "capture");

    private static int FirstOfKind(BattleScene battle, string kind)
    {
        var bag = battle.BagChoices;
        for (var i = 0; i < bag.Count; i++)
            if (GameData.GetItem(bag[i]).Kind == kind) return i;
        return -1;
    }

    // ---- the report ------------------------------------------------------

    private static void Report(GameState? state, List<Milestone> milestones, int battles, string stopped)
    {
        Line();
        Line("=== milestones, in the order the game granted them ===");
        if (milestones.Count == 0) Line("  (none — the run set no flags at all)");
        foreach (var m in milestones)
            Line($"  {m.Step,6}  {m.Flag,-24} party L{m.Level,-3} x{m.Party}  {m.Cinders,6} cinders  on {m.Map}");

        if (state is not null)
        {
            Line();
            Line("=== where it finished ===");
            Line($"  party      : {string.Join(", ", state.LiveParty.Select(w => $"{w.DisplayName} L{w.Level}"))}");
            Line($"  reserve    : {state.Reserve.Count}");
            Line($"  cinders    : {state.Cinders}");
            Line($"  seen/bonded: {state.Seen.Count} / {state.Bonded.Count} of {GameData.Species.Count}");
            Line($"  flags      : {state.Flags.Count}");
            Line($"  battles    : {battles}");

            var gates = new[] { "sigil1", "sigil2", "act1done" };
            Line($"  gates      : " + string.Join("  ",
                gates.Select(g => $"{g}={(state.Flag(g) ? "yes" : "NO")}")));
        }

        var path = "user://playthrough.txt";
        using var f = FileAccess.Open(path, FileAccess.ModeFlags.Write);
        f?.StoreString(Out.ToString());
        GD.Print($"playthrough written to {ProjectSettings.GlobalizePath(path)}");
    }
}
