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
/// Plays the game until it stops making progress, and reports what happened on
/// the way.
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
/// <para>
/// It is meant to read as "a competent player", not "the average one": it picks
/// moves by expected damage, leads with and switches to the best type matchup,
/// shops, equips what it carries, mends between fights, walks back to a bed
/// when somebody is down and the bag is empty, stands on floor triggers, and
/// grinds up to the level of whatever just beat it. A weak
/// harness is worse than no harness, because it makes the game look harder
/// than it is and invites a balance change that is really a harness fix — and
/// worse still, a harness that cannot reach the ending can never report one:
/// the walk used to path only to NPCs, signs and doors, and Act 1's finale is
/// a floor trigger on a row with none of the three.
/// </para>
///
/// <para><b>What it does NOT cover, and must not be read as covering:</b>
/// input mapping, animation, timing, and anything that only goes wrong on a
/// device. It walks by calling <see cref="WorldScene.WalkOnto"/> for each cell
/// of a path rather than holding a direction, so arrival logic is exercised and
/// the step animation is not. Three player actions are taken through the model
/// rather than through their screens, and so leave those screens unproven:
/// using a bag item outside battle goes to <see cref="ItemUse"/> rather than
/// through <c>BagScreen</c>, giving a held item goes to
/// <see cref="GameState.HoldItem"/> rather than through <c>PartyScreen</c>, and
/// reordering the party goes to <see cref="GameState.SwapParty"/> the same way.
/// Buying is not in that list: it is done by moving a cursor in the real
/// <c>ShopScreen</c> and spending real Cinders, because a harness that granted
/// itself stock would be measuring a game nobody can play.</para>
///
/// <para><b>Running it:</b>
/// <code>
/// tools/godot.sh --headless -- --play                 # from a new save
/// tools/godot.sh --headless -- --play --from=sigil1   # from a checkpoint
/// tools/godot.sh --headless -- --play --budget=40000
/// </code>
/// <c>--play=from:sigil1</c> is not accepted, because <see cref="Boot"/>
/// dispatches on an exact <c>--play</c> and Boot is outside this harness's
/// ownership.</para>
/// </summary>
public static class Playthrough
{
    /// <summary>Overworld actions before the run is called stuck.</summary>
    private const int DefaultBudget = 20000;

    /// <summary>Inputs one battle may take before it is called a hang.</summary>
    private const int BattleInputCap = 3000;

    private sealed record Milestone(string Flag, int Step, double At, int Level, int Top, int Party, int Cinders, string Map);

    /// <summary>
    /// How long the run would take a person, in seconds.
    ///
    /// The harness measures actions, and an action is not a unit of time — a
    /// tile step and a page of Vesna are both "1". So each kind is priced, two
    /// of them off the game's own constants and two off stated assumptions:
    ///
    ///   walk    WorldScene.StepSeconds, 0.14s a tile. The game's figure.
    ///   read    the real character count of the page, divided by whichever is
    ///           slower — the reveal rate the player has set (52 cps by
    ///           default) or a comfortable reading pace. Plus a keypress.
    ///   battle  a flat per-input cost. Battle text is one terse line and many
    ///           inputs are cursor moves with no text at all.
    ///   menu    a keypress; shop and bag rows carry no prose.
    ///
    /// The breakdown is printed alongside the total so the assumptions can be
    /// argued with rather than taken on faith. Nothing here affects the game.
    /// </summary>
    private sealed class Clock
    {
        /// <summary>Characters a second a person comfortably reads on screen.</summary>
        private const double ReadRate = 18.0;

        /// <summary>A button press, with no text to take in.</summary>
        private const double Press = 0.22;

        /// <summary>One battle input: a cursor move, or a confirm on a short line.</summary>
        private const double BattleInput = 0.75;

        public double Walk, Read, Battle, Menu;
        public int Steps, Pages, BattleInputs, MenuInputs;
        public long Characters;

        /// <summary>
        /// Pages seen for the first time, and what they cost.
        ///
        /// The walk re-talks to every NPC after any flag changes, so it reads
        /// the same page several times over a run — 1,444 pages against a
        /// corpus nearer 350. A person re-reads some of that and skips most of
        /// it, so the run's total is an upper bound and this is the floor.
        /// </summary>
        private readonly HashSet<string> _seen = new();
        public double FirstRead;
        public long FirstCharacters;
        public int FirstPages => _seen.Count;

        public double Total => Walk + Read + Battle + Menu;

        public void Step() { Steps++; Walk += World.WorldScene.StepSeconds; }
        public void Press1() { Steps++; Walk += Press; }
        public void Fight() { BattleInputs++; Battle += BattleInput; }
        public void Screen() { MenuInputs++; Menu += Press; }

        public void Page(int chars, string text)
        {
            Pages++;
            Characters += chars;
            var rate = Math.Min(UI.DialogueBox.RevealRate <= 0 ? ReadRate : UI.DialogueBox.RevealRate, ReadRate);
            var cost = chars / rate + Press;
            Read += cost;
            if (_seen.Add(text)) { FirstRead += cost; FirstCharacters += chars; }
        }

        public string Describe() =>
            $"walk {Span(Walk)} ({Steps:N0} tiles), read {Span(Read)} ({Pages:N0} pages, " +
            $"{Characters:N0} characters), battle {Span(Battle)} ({BattleInputs:N0} inputs), " +
            $"menus {Span(Menu)} ({MenuInputs:N0} inputs)";

        /// <summary>The same run with every page read exactly once — the floor
        /// under the estimate, where Total is the ceiling.</summary>
        public double Floor => Walk + FirstRead + Battle + Menu;

        public static string Span(double seconds) =>
            seconds >= 3600 ? $"{seconds / 3600:F1}h" : $"{seconds / 60:F0}m";
    }

    private static readonly StringBuilder Out = new();
    private static void Line(string s = "") { Out.AppendLine(s); GD.Print(s); }

    // ---- checkpoints -----------------------------------------------------

    /// <summary>
    /// A save the run may begin from instead of the prologue.
    ///
    /// The point is reconnaissance: every run so far has re-played the same
    /// twenty minutes and died on the first Elder, so the whole back half of
    /// Act 1 has never been played by anything. A checkpoint puts the party
    /// where a player who cleared that gate would be standing.
    ///
    /// <para><b>The honesty rule for a checkpoint:</b> everything granted has
    /// to be something a player arriving here would plausibly hold, and the
    /// arithmetic behind it has to be printed with the run. A checkpoint that
    /// hands out a party the game cannot actually produce turns a win into a
    /// lie. <see cref="Checkpoint.Justification"/> is printed for exactly that
    /// reason — if it cannot be justified, it does not go in.</para>
    /// </summary>
    private sealed record Checkpoint(string Name, string Where, string[] Justification, Func<GameState> Build);

    private static readonly Dictionary<string, Checkpoint> Checkpoints = new()
    {
        ["sigil1"] = new Checkpoint(
            "sigil1",
            "the Circle of Stone, with Tovak beaten and the south road open",
            new[]
            {
                "party: the starter plus three bonded on the way — levels 11-12 against an ace of 13,",
                "       which is what beating him needs. Ampchit is the Tide answer the road to him puts",
                "       in the grass (circle_stone's own encounter table), so it is not a gift.",
                "cinders 480: 120 to start + 300 from Maren + 220 from Vesna + 360 from Tovak = 1000,",
                "       less ~520 spent on salves and orbs at Stoneside Provisions on the way through.",
                "bag: what is left of Maren's 5 salves and 2 orbs, the starting 3 salves and 5 orbs,",
                "       Tovak's 2 Greater Salves and the two Greater Salve caches on this map.",
                "flags: every gate up to and including sigil1, and nothing past it.",
            },
            () => Checkpoint1()),

        ["sigil2"] = new Checkpoint(
            "sigil2",
            "the Verge, with Sable beaten and the Cinderfall ridge open",
            new[]
            {
                "party: five at 16-18 against Sable's ace of 18 — the route2/fenway grass runs 10-17,",
                "       so this is the level the road itself hands over, not a boost.",
                "cinders 900: the sigil1 purse plus Sable's 520 and Vesna's 460, less another shop run.",
                "bag: Sable's Revive Ember and 2 Greater Salves on top of the usual restock.",
                "flags: every gate up to and including sigil2, and nothing past it.",
            },
            () => Checkpoint2()),
    };

    private static readonly string[] BeforeSigil1 =
    {
        "wokeEmberreach", "metElari", "accusationDone", "leaveEmberreach",
        "metVesna", "vesnaRoadDone", "circleStoneArrival", "vesnaStoneMet",
        "beatVesna1", "sigil1",
    };

    private static readonly string[] WalkedToStone =
    {
        "prologue", "emberreach", "emberreach_forge", "lakeforest", "route1",
        "circle_stone", "stone_hall",
    };

    private static GameState Checkpoint1() => Build(
        map: "circle_stone",
        cinders: 480,
        // Elari leads because the starter is what a player has been using; the
        // other three are all in the grass between Emberreach and here, and
        // Ampchit is the one carrying Water Jet, which is the Tide answer the
        // road to the Elder deliberately puts within reach.
        party: new[] { ("elari", 12), ("ampchit", 12), ("cindermouse", 11), ("quartzmite", 11) },
        bag: new[] { ("salve", 4), ("greatersalve", 3), ("bondorb", 3) },
        flags: BeforeSigil1,
        visited: WalkedToStone);

    private static GameState Checkpoint2() => Build(
        map: "circle_haven",
        cinders: 900,
        party: new[]
        {
            ("elari", 18), ("ampchit", 18), ("quartzmite", 17),
            ("cindermouse", 16), ("loftpip", 17), ("marshsprout", 16),
        },
        bag: new[]
        {
            ("salve", 6), ("greatersalve", 4), ("reviveember", 1),
            ("bondorb", 4), ("strongorb", 2),
        },
        flags: BeforeSigil1.Concat(new[]
        {
            "cerisTalkedOnce", "vesnaVergeDone", "vesnaWeftSighted", "vesnaWeftMet",
            "beatVesna2", "sigil2",
        }).ToArray(),
        visited: WalkedToStone.Concat(new[]
        {
            "quarry_pass", "route2", "crossreed", "circle_haven", "weft_green",
        }).ToArray());

    /// <summary>
    /// A save standing on a map's own spawn with the party, purse, bag and
    /// flags a player who got this far would have.
    ///
    /// Every map the walk here went through is marked entered, because those
    /// flags are what a wipe's walk home and the fast-travel chart both read —
    /// a checkpoint without them sends a fainted party back to a town it has
    /// never seen, which is a harness artefact, not a game behaviour.
    /// </summary>
    private static GameState Build(string map, int cinders, (string Species, int Level)[] party,
                                   (string Item, int Count)[] bag, string[] flags, string[] visited)
    {
        var st = GameState.NewGame();
        st.Bag.Clear();
        st.Cinders = cinders;
        foreach (var (item, count) in bag) st.GiveItem(item, count);
        foreach (var (species, level) in party) st.AddWyldkin(Wyldkin.Create(species, level));
        foreach (var flag in flags) st.SetFlag(flag);
        foreach (var id in visited) st.SetFlag(WorldMapData.EnteredFlag(id));

        var spawn = GameData.Maps.TryGetValue(map, out var m) ? m.Spawn : null;
        st.MapId = map;
        st.X = spawn?.X ?? 1;
        st.Y = spawn?.Y ?? 1;
        st.Facing = spawn?.Facing ?? "down";
        return st;
    }

    // ---- command line ----------------------------------------------------

    private static string? Arg(string name)
    {
        foreach (var arg in OS.GetCmdlineUserArgs())
            if (arg.StartsWith(name + "=")) return arg[(name.Length + 1)..];
        return null;
    }

    // ---- the run ---------------------------------------------------------

    public static async Task Run(Node host, int budget = DefaultBudget)
    {
        if (Arg("--budget") is { } b && int.TryParse(b, out var n) && n > 0) budget = n;

        Checkpoint? start = null;
        if (Arg("--from") is { } name)
        {
            if (!Checkpoints.TryGetValue(name, out var found))
            {
                Line($"playthrough: no checkpoint '{name}'. Known: " +
                     string.Join(", ", Checkpoints.Keys));
                return;
            }
            start = found;
        }

        var root = new GameRoot { Name = "PlayRoot" };
        host.AddChild(root);
        await Frame(host);

        if (start is null)
        {
            Line("playthrough: from a new save");
            root.BeginNewGame();
        }
        else
        {
            var from = start.Build();
            Line($"playthrough: from checkpoint '{start.Name}' — {start.Where}");
            Line($"  granted   : {string.Join(", ", from.LiveParty.Select(w => $"{w.DisplayName} L{w.Level}"))}");
            Line($"              {from.Cinders} cinders, {from.Bag.Values.Sum()} items, " +
                 $"{from.Flags.Count} flags, standing on {from.MapId}");
            foreach (var why in start.Justification) Line("  because   : " + why);
            root.BeginFrom(from);
        }
        await Frame(host);

        if (root.DrivenWorld is null)
        {
            Line("playthrough: the game did not produce a world at all");
            Report(null, new List<Milestone>(), 0, "no world", null, start);
            return;
        }

        var state = root.DrivenState;
        var milestones = new List<Milestone>();
        var seenFlags = new HashSet<string>(state.Flags);

        var walker = new Walker();
        var clock = new Clock();
        var fights = new List<(int Step, string Who, string Outcome, int Level, int FoeLevel)>();
        var battles = 0;
        var battleInputs = 0;
        var losses = 0;
        var step = 0;
        Tactician? brain = null;
        (string Who, string Outcome, int Level, int FoeLevel)? fighting = null;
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
                milestones.Add(new Milestone(flag, step, clock.Total, PartyLevel(state), TopLevel(state),
                                             state.LiveParty.Count, state.Cinders, w?.CurrentMapId ?? "?"));
                walker.Progressed();
            }

            if (state.Flag("act1done")) { stopped = "reached act1done"; break; }

            if (root.DrivenBattle is { } battle)
            {
                if (walker.EnterBattle()) { battles++; brain = new Tactician(battle); }

                // Read every iteration, because GameRoot frees the scene the
                // instant it emits BattleFinished — by the time the loop could
                // ask "how did that go", there is nothing left to ask.
                fighting = (battle.Setup.IsWild ? "wild" : battle.Setup.TrainerName ?? "a trainer",
                            battle.Outcome, PartyLevel(state), brain?.FoeTopLevel ?? 0);

                if (++battleInputs > BattleInputCap * battles)
                {
                    stopped = $"a battle took more than {BattleInputCap} inputs and never ended";
                    break;
                }
                brain!.Fight(battle, state);
                clock.Fight();
                await Frame(host);
                continue;
            }

            if (walker.LeaveBattle() && fighting is { } done)
            {
                fights.Add((step, done.Who, done.Outcome, done.Level, done.FoeLevel));
                walker.Switches += brain?.Switches ?? 0;

                // A loss is not the end of the road — the player heals up and
                // comes back, and every Elder's own dialogue says so. Without
                // this the run walks away from the first boss it fails and
                // calls the game finished.
                if (done.Outcome == "lost" && done.Who != "wild")
                {
                    losses++;
                    walker.Progressed();
                    walker.GrindAfterLoss(state, done.FoeLevel);
                }
                fighting = null;
                brain = null;
            }

            var dialogue = root.DrivenDialogue;
            if (dialogue.IsOpen)
            {
                // Yes to an offer the first time, because a run that refuses
                // every optional fight is not a playthrough of this game — and
                // no to the same speaker's second offer, because that one is
                // always a rematch that grants nothing. See AcceptAsk.
                clock.Page(dialogue.PageLength, dialogue.PageText);
                if (dialogue.IsAsking) dialogue.Answer(walker.AcceptAsk());
                else dialogue.Advance();
                await Frame(host);
                continue;
            }

            if (root.DrivenWorld is not { } world) { stopped = "the world disappeared"; break; }

            if (!walker.Act(world, state, clock))
            {
                stopped = walker.StuckReason ?? "nothing left to do and act1done never set";
                break;
            }
            await Frame(host);
        }

        Line();
        Line($"playthrough: {stopped}");
        Line($"  {step:N0} actions, {battles} battles ({losses} trainer losses), " +
             $"{walker.MapsSeen.Count} maps entered, {walker.Talks} conversations, " +
             $"{walker.GrindBattles} actions spent grinding");
        Line($"  a person would spend {Clock.Span(clock.Floor)}-{Clock.Span(clock.Total)} on this");
        Line($"    {clock.Describe()}");
        Line($"    of those pages {clock.FirstPages:N0} were new ({clock.FirstCharacters:N0} characters, " +
             $"{Clock.Span(clock.FirstRead)}); the rest are the walk re-reading what it already saw");

        // Where the run's landmarks fall through that time, which is the only
        // way to answer "how far in is the first Elder" with a number rather
        // than an impression. Measured against the run that actually finished,
        // so it is a share of a real ending and not of a guess at one.
        if (clock.Total > 0 && state.Flag("act1done"))
        {
            Line();
            Line("=== where the landmarks fall ===");
            foreach (var gate in new[] { "leaveEmberreach", "sigil1", "sigil2", "act1done" })
            {
                var hit = milestones.FirstOrDefault(m => m.Flag == gate);
                if (hit is null) { Line($"  {gate,-18} never"); continue; }
                Line($"  {gate,-18} {Clock.Span(hit.At),6}  {hit.At / clock.Total * 100,5:F1}% of the run" +
                     $"   party L{hit.Level}, {hit.Party} caught, on {hit.Map}");
            }
        }
        Line($"  {walker.Spent:N0} cinders spent, {walker.Bought.Values.Sum()} items bought, " +
             $"{walker.Equipped.Count} held items equipped, {walker.Mends} items used out of battle, " +
             $"{walker.Switches} switches made in battle, {walker.RestTrips} trips back for a bed, " +
             $"{walker.Declined} repeat offers declined");
        Line($"  {walker.BusyActions:N0} actions spent waiting on the game to give input back");
        Line();
        Line("=== the route it walked ===");
        Line("  " + string.Join(" -> ", walker.Route));
        Line();
        Line("=== every trainer fight, in order ===");
        foreach (var f in fights.Where(f => f.Who != "wild"))
            Line($"  {f.Step,6}  {f.Who,-22} {f.Outcome,-6} at party L{f.Level} vs ace L{f.FoeLevel}");
        var wild = fights.Count(f => f.Who == "wild");
        Line($"  (+{wild} wild encounters)");

        Report(root.DrivenState, milestones, battles, stopped, walker, start);

        host.RemoveChild(root);
        root.QueueFree();
    }

    private static int PartyLevel(GameState s) =>
        s.LiveParty.Count == 0 ? 0 : (int)Math.Round(s.LiveParty.Average(w => w.Level));

    private static int TopLevel(GameState s) =>
        s.LiveParty.Count == 0 ? 0 : s.LiveParty.Max(w => w.Level);

    private static async Task Frame(Node host) =>
        await host.ToSignal(host.GetTree(), SceneTree.SignalName.ProcessFrame);

    // ---- the overworld player -------------------------------------------

    /// <summary>
    /// Walks the map, talks to everything, shops, mends, and takes every warp
    /// it can.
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

        /// <summary>What the run bought, what it paid, what it put on, what it
        /// spent out of battle and how often it switched — the five things that
        /// were missing before and the only way to tell whether they helped.</summary>
        public readonly Dictionary<string, int> Bought = new();
        public readonly List<string> Equipped = new();
        public int Spent;
        public int Mends;
        public int Switches;

        private readonly Queue<Vector2I> _path = new();
        private readonly HashSet<string> _done = new();

        /// <summary>Warps that were stood on and did not move us — gated, and
        /// worth retrying only once something has changed.</summary>
        private readonly HashSet<string> _blocked = new();

        /// <summary>When each doorway was last walked through, for round-robin.</summary>
        private readonly Dictionary<string, int> _lastUsed = new();

        /// <summary>
        /// Maps with nobody left to talk to since the last flag change.
        ///
        /// This is the signal for where to go back to, and counting un-done
        /// NPCs was the wrong one: Progressed() clears every done-marker, so a
        /// count is the map's whole population for every map at once, and
        /// "prefer the most unfinished" becomes "always walk to the biggest
        /// town". That cost three runs their ending and tripled the measured
        /// playtime. Swept-or-not is per-map state that actually changes.
        /// </summary>
        private readonly HashSet<string> _swept = new();
        private int _hops;

        private string _onMap = "";
        private (int x, int y)? _faceAfter;
        private string? _tryingWarp;
        private string? _tryingTrigger;

        /// <summary>Who the walk is currently crossing the map to talk to, and
        /// how many times the trip has been restarted.</summary>
        private string? _talkTarget;
        private int _talkTries;
        private int _idle;

        /// <summary>Actions spent waiting on something else to release input,
        /// in total and consecutively.</summary>
        public int BusyActions;
        private int _busyStreak;
        private const int BusyLimit = 2000;

        /// <summary>Who the last conversation was with, and everyone whose
        /// offer of a fight has already been taken up once.</summary>
        private string? _lastSpeaker;
        private readonly HashSet<string> _acceptedAt = new();
        public int Declined;
        private int _hopsSinceProgress;
        private bool _inBattle;

        /// <summary>
        /// Losing to a trainer sends the player into the grass, not straight
        /// back into the same fight. Until the party has climbed, the walker
        /// stops talking to anyone and just hunts encounters — which is the
        /// only way to find out whether the curve can be climbed at all,
        /// rather than measuring a harness that throws itself at a boss twenty
        /// times.
        ///
        /// The target is the level of the thing that just won, not a flat
        /// bump: the foe's levels are on screen the whole fight, so a player
        /// grinding to meet them is reading the game rather than guessing at
        /// it. Capped at five levels a defeat so one bad matchup cannot eat
        /// the whole budget in the grass.
        /// </summary>
        private const int GrindFloor = 2;
        private const int GrindCeiling = 5;

        private int _grindTo;

        /// <summary>
        /// Actions this grind has been allowed to spend.
        ///
        /// Grinding had no budget: it ran until the party reached _grindTo, and
        /// if the XP never arrived it never stopped. Measured on two failing
        /// runs — 45,000 actions, 11 maps of the 32, only 170 interact presses,
        /// and roughly 40,000 of those actions spent walking. A party that
        /// cannot climb in the grass it is allowed to survive in will walk
        /// forever, hopping between maps looking for better grass, and the run
        /// ends without ever going south. A grind is worth giving up on.
        /// </summary>
        private int _grindSpent;

        /// <summary>Actions one grind may spend before the walk moves on.</summary>
        private const int GrindBudget = 2000;
        public int GrindBattles;

        public void GrindAfterLoss(GameState state, int foeTopLevel)
        {
            var top = TopLevel(state);
            _grindTo = Math.Clamp(foeTopLevel, top + GrindFloor, top + GrindCeiling);
            _grindSpent = 0;
        }

        /// <summary>A flag changed, so everything refused before may now answer.</summary>
        public void Progressed()
        {
            _done.Clear();
            _blocked.Clear();
            _swept.Clear();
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
            _tryingTrigger = null;
            return true;
        }

        /// <summary>
        /// Whether to say yes to an offered fight.
        ///
        /// Quests are never asked — every <c>Ask</c> in Act 1 is an Elder
        /// rematch or the Warden's Trial, none of which grants a flag. Saying
        /// yes unconditionally is self-sustaining: a rematch loss calls
        /// <see cref="Progressed"/>, which clears the goal list and puts the
        /// same Elder straight back on it, and the run spends its whole budget
        /// losing the same fight. So: yes the first time, because an optional
        /// fight nobody has ever played is worth exactly one measurement, and
        /// no thereafter. Letting it back in whenever any flag had moved since
        /// was not enough: a run that is still exploring gains flags
        /// constantly, and the sigil2 checkpoint re-fought Tovak six times and
        /// Sable four on its way to the ending.
        ///
        /// The cost of this is honest and worth stating: the Trial is a
        /// gauntlet whose "press on?" between stages is the same kind of
        /// question, so the run takes the first challenger and then stands
        /// down. Stages two and three stay unmeasured.
        /// </summary>
        public bool AcceptAsk()
        {
            if (_lastSpeaker is not { } who) return true;
            if (!_acceptedAt.Add(who)) { Declined++; return false; }
            return true;
        }

        /// <summary>True on the one call where a battle has just ended.</summary>
        public bool LeaveBattle()
        {
            if (!_inBattle) return false;
            _inBattle = false;
            return true;
        }

        public bool Act(WorldScene world, GameState state, Clock clock)
        {
            // A shopkeeper opens a screen rather than a conversation, and it
            // holds input until something cancels it. Nothing in the main loop
            // could, so the run sat in front of the Circle of Stone's shop and
            // spent 18,500 of its 20,000 actions doing nothing at all. Closing
            // it stopped the hang and left the other half of the defect: it
            // walked out of every shop in the basin having bought nothing.
            if (world.OpenScreen is UI.ShopScreen shop) { clock.Screen(); return Shop(world, shop, state); }
            if (world.OpenScreen is not null) { world.CloseMenu(); return true; }

            // "Busy" means dialogue, a screen or a trainer walking over owns
            // input and there is nothing for a player to do but wait. A run
            // that waits forever looks exactly like a run that is playing
            // badly, so the wait is counted and named: one sigil2 checkpoint
            // spent fourteen thousand of its twenty thousand actions on the
            // salt road without a single flag, battle or doorway, and nothing
            // in the report said why.
            if (world.IsBusy)
            {
                BusyActions++;
                if (++_busyStreak > BusyLimit)
                {
                    StuckReason = $"the overworld held input for {_busyStreak:N0} actions on " +
                                  $"'{_onMap}' at {world.PlayerCell} — a dialogue, a screen or a " +
                                  "trainer's approach never finished";
                    return false;
                }
                return true;
            }
            _busyStreak = 0;

            if (world.CurrentMapId != _onMap)
            {
                _onMap = world.CurrentMapId;
                MapsSeen.Add(_onMap);
                Route.Add(_onMap);
                _path.Clear();
                _faceAfter = null;
                _tryingWarp = null;
                _tryingTrigger = null;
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
                clock.Step();
                return true;
            }

            // Stood on the warp and the map did not change: it is gated, and
            // retrying it is what a player does after something opens.
            if (_tryingWarp is { } stuck) { _blocked.Add(stuck); _tryingWarp = null; }

            // Stood on the trigger cell, so whatever it was going to do it has
            // done. Marked here rather than when it was chosen, so a trigger
            // the walk never actually reached is tried again.
            if (_tryingTrigger is { } fired) { _done.Add(fired); _tryingTrigger = null; }

            if (_faceAfter is { } target)
            {
                _faceAfter = null;
                if (_talkTarget is { } reached) { _done.Add(reached); _talkTarget = null; _talkTries = 0; }
                world.Face(Toward(world.PlayerCell, new Vector2I(target.x, target.y)));
                Talks++;
                clock.Press1();
                world.Act();
                return true;
            }

            // Between fights, not during them: put the party back together and
            // put on whatever is in the bag. The run used to walk into the
            // first Elder with its starter face-down in the party list from a
            // wild fight forty actions earlier, which is a harness defect
            // being reported as a difficulty curve.
            if (Mend(state)) return true;
            if (Kit(state)) return true;
            if (Order(state)) return true;
            if (Rest(world, state)) return true;

            // Grinding: walk grass the party can survive, and talk to nobody
            // until it has actually grown.
            if (_grindTo > 0)
            {
                // Reached the target, or spent long enough trying. Either way
                // the walk goes back to making progress.
                if (TopLevel(state) >= _grindTo || ++_grindSpent > GrindBudget)
                {
                    _grindTo = 0;
                    _done.Clear();
                }
                else
                {
                    GrindBattles++;

                    // Where matters as much as whether. Grinding wherever it
                    // happened to be standing put a level 5 pair into the
                    // Circle of Stone's level 8-10 grass, where every encounter
                    // was a wipe: the party never climbed, the free heal a wipe
                    // grants kept teleporting it back to Emberreach, and the run
                    // spent eighteen thousand actions on that treadmill without
                    // once reaching the shop it had 420 Cinders for. One map
                    // back, the Ashen Road runs level 4-6.
                    if (!WorthGrinding(world.CurrentMap.Encounters, state)
                        && NextHopTo(state, _onMap,
                                     id => WorthGrinding(GameData.GetMap(id).Encounters, state))
                            is { } better
                        && WalkToWarp(world, better)) return true;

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

        // ---- the shop ----------------------------------------------------

        /// <summary>Rows still to buy on the open counter, in order.</summary>
        private readonly Queue<(int Row, int Qty, string Item)> _buying = new();
        private bool _browsed;
        private int _pressedQty;

        /// <summary>
        /// One keypress in the shop per action, the same as everywhere else: a
        /// cursor step, a quantity step, or a confirm. Nothing is granted — the
        /// Cinders come out of <see cref="GameState.Cinders"/> through
        /// <c>ShopScreen</c>'s own confirm, so a purchase the player could not
        /// afford is refused here exactly as it would be on screen.
        /// </summary>
        private bool Shop(WorldScene world, UI.ShopScreen screen, GameState state)
        {
            if (!_browsed) { Plan(screen.Shop, state); _browsed = true; return true; }

            if (_buying.Count == 0)
            {
                _browsed = false;
                world.CloseMenu();
                return true;
            }

            var want = _buying.Peek();
            if (screen.DriveRow != want.Row)
            {
                screen.DriveMove(Step(screen.DriveRow, want.Row, screen.DriveRows));
                return true;
            }
            if (_pressedQty < want.Qty - 1)
            {
                screen.DriveHorizontal(1);
                _pressedQty++;
                return true;
            }

            var before = state.Cinders;
            screen.DriveConfirm();

            // Counted from what the purse actually lost, not from what was
            // planned: the counter caps the quantity at what is affordable, so
            // the two can differ and only one of them is the truth.
            var paid = before - state.Cinders;
            if (paid > 0)
            {
                Spent += paid;
                var price = Math.Max(1, GameData.GetItem(want.Item).Price);
                Bought[want.Item] = Bought.GetValueOrDefault(want.Item) + paid / price;
            }
            _buying.Dequeue();
            _pressedQty = 0;
            return true;
        }

        /// <summary>
        /// What a Warden walks out with: consumables first and in bulk, then
        /// one charm each for whoever is carrying nothing.
        ///
        /// The row indices are computed the same way <c>ShopScreen</c> computes
        /// them — its stock list is the shop's, filtered to items that exist —
        /// so the cursor lands on the row the player would be looking at.
        /// </summary>
        private void Plan(ShopDef def, GameState state)
        {
            _buying.Clear();
            _pressedQty = 0;

            var stock = def.Stock.Where(GameData.Items.ContainsKey).ToList();
            var purse = state.Cinders;

            // Short of the whole order is still worth having: wanting ten
            // salves and being able to pay for nine is not a reason to walk
            // out with none. `keep` is what must be left on the counter for
            // whatever is further down the list — the run's first shop trip
            // spent 500 of its 640 on salves and then could not afford the
            // Revive Ember that three fainted party members needed.
            void Buy(int row, int qty, int keep = 0)
            {
                if (row < 0 || qty <= 0) return;
                var price = GameData.GetItem(stock[row]).Price;
                if (price <= 0) return;
                qty = Math.Min(Math.Min(qty, 99), Math.Max(0, purse - keep) / price);
                if (qty <= 0) return;
                purse -= price * qty;
                _buying.Enqueue((row, qty, stock[row]));
            }

            int Cheapest(Func<ItemDef, bool> ok)
            {
                var best = -1;
                for (var i = 0; i < stock.Count; i++)
                {
                    var item = GameData.GetItem(stock[i]);
                    if (!ok(item)) continue;
                    if (best < 0 || item.Price < GameData.GetItem(stock[best]).Price) best = i;
                }
                return best;
            }

            int Held(int row) => row < 0 ? 0 : state.ItemCount(stock[row]);

            int Carrying(string kind) =>
                state.Bag.Where(kv => Kind(kv.Key) == kind).Sum(kv => kv.Value);

            // A Revive Ember first and at any price. There is no healer on this
            // half of the basin — the nearest bed to the first Elder is two
            // maps back in Emberreach — so the bag is the only way a fainted
            // party member ever stands up again, and a run that cannot afford
            // one finishes the act three members short.
            var revive = Cheapest(i => i.Kind == "revive");
            if (revive >= 0 && Carrying("revive") < 1) Buy(revive, 1);

            // Then salves, which are what the Elder fights actually cost: they
            // are attrition, and the run has been walking into them with three.
            var salve = Cheapest(i => i.Kind == "heal");
            if (salve >= 0 && Carrying("heal") < 10) Buy(salve, 10 - Carrying("heal"), keep: 100);

            var orb = Cheapest(i => i.Kind == "capture");
            if (orb >= 0 && Carrying("capture") < 6) Buy(orb, 6 - Carrying("capture"), keep: 100);

            // One cure of each shape, since an ailment that sticks for a whole
            // Elder fight is worth more than the 120 it costs to answer.
            for (var i = 0; i < stock.Count; i++)
                if (GameData.GetItem(stock[i]).Kind == "cure" && Held(i) == 0)
                    Buy(i, 1, keep: 200);

            // Charms last: seventeen of them exist, they all do something in a
            // fight, and no run had ever bought or worn one.
            foreach (var w in state.LiveParty)
            {
                if (w.HeldItemId is not null) continue;
                var best = -1;
                var bestScore = 0;
                for (var i = 0; i < stock.Count; i++)
                {
                    var item = GameData.GetItem(stock[i]);
                    if (item.Held is null || Held(i) > 0) continue;
                    var score = CharmScore(item, w);
                    if (score > bestScore) { bestScore = score; best = i; }
                }
                // Keep a float for the next restock rather than spending the
                // last Cinder on jewellery.
                if (best >= 0 && purse - GameData.GetItem(stock[best]).Price >= 200) Buy(best, 1);
            }
        }

        private static string Kind(string itemId) =>
            GameData.Items.TryGetValue(itemId, out var def) ? def.Kind : "";

        /// <summary>
        /// How much a charm is worth to this particular Wyldkin. A plate is
        /// only worth carrying when it matches a type it actually attacks with,
        /// which is the difference between equipping and hoarding.
        /// </summary>
        private static int CharmScore(ItemDef item, Wyldkin w) => item.Held switch
        {
            "typeBoost" => w.Moves.Any(m => m.Def.Power > 0 && m.Def.Type == item.HeldType) ? 4 : 0,
            "guard" or "endure" or "pinchHeal" => 3,
            "speed" or "critUp" or "ailmentWard" => 2,
            "xpBoost" or "cinderBoost" => 1,
            _ => 0,
        };

        /// <summary>Fewest presses from one row to another on a wrapping list.</summary>
        private static int Step(int from, int to, int count)
        {
            if (count <= 0) return 1;
            var forward = ((to - from) % count + count) % count;
            return forward <= count - forward ? 1 : -1;
        }

        // ---- between fights ----------------------------------------------

        /// <summary>
        /// One bag item, used on the party member that needs it most. This is
        /// the single largest thing the harness was not doing: nothing ever
        /// healed outside a battle, so the starter fainted in the second fight
        /// of the run and stayed down for nineteen thousand actions, taking no
        /// XP and leaving the party a member short at every Elder.
        /// </summary>
        private bool Mend(GameState state)
        {
            if (state.LiveParty.Count == 0) return false;

            if (state.LiveParty.FirstOrDefault(w => w.IsFainted) is { } down
                && First(state, "revive") is { } revive
                && ItemUse.UseOn(state, revive, down).Consumed)
            { Mends++; return true; }

            var hurt = state.LiveParty
                .Where(w => !w.IsFainted && w.Hp * 2 < w.MaxHp)
                .OrderBy(w => (double)w.Hp / w.MaxHp)
                .FirstOrDefault();
            if (hurt is not null
                && PickHeal(state.Bag.Keys.ToList(), hurt.MaxHp - hurt.Hp) is { } heal
                && ItemUse.UseOn(state, heal, hurt).Consumed)
            { Mends++; return true; }

            var sick = state.LiveParty.FirstOrDefault(w => !w.IsFainted && w.Ailment != Ailment.None);
            if (sick is not null)
                foreach (var id in state.Bag.Keys.ToList())
                {
                    if (Kind(id) != "cure" || !ItemRules.Covers(GameData.GetItem(id), sick.Ailment)) continue;
                    if (!ItemUse.UseOn(state, id, sick).Consumed) continue;
                    Mends++;
                    return true;
                }

            return false;
        }

        /// <summary>
        /// Maps with somewhere to sleep. There are four of them in the whole
        /// basin — the Emberreach forge, the Crossreed inn, the Tidereach wharf
        /// and the Weft gardens — and not one of them is on the Circle of
        /// Stone's side of the map, so a party that faints on the way to the
        /// first Elder has no bed nearer than two maps back the way it came.
        /// </summary>
        private static readonly Lazy<HashSet<string>> Beds = new(() => GameData.Maps
            .Where(kv => kv.Value.Npcs.Any(n => n.TalkAction?.Kind == "heal"))
            .Select(kv => kv.Key)
            .ToHashSet());

        /// <summary>Doorways crossed on the current trip home, and trips taken,
        /// so a bed that cannot be reached cannot swallow the run.</summary>
        private int _restHops;
        private const int RestHopLimit = 12;
        private const int RestTripLimit = 3;

        public int RestTrips;

        /// <summary>
        /// Walks back toward a bed when the party is down to its last body and
        /// there is nothing in the bag to stand the rest of them up with.
        ///
        /// Deliberately a last resort rather than a habit. Going home the
        /// moment any one member faints turned the run into a shuttle: at level
        /// six it could not cross the Ashen Road without losing somebody, so it
        /// walked Emberreach-forge-Emberreach twenty times, never reached the
        /// Circle of Stone's shop, and stopped four thousand actions in having
        /// spent nothing. One member down is a thing you play through; one
        /// member left is not.
        /// </summary>
        private bool Rest(WorldScene world, GameState state)
        {
            var standing = state.LiveParty.Count(w => !w.IsFainted);
            var broken = state.LiveParty.Count > 1 && standing <= 1;
            if (!broken || First(state, "revive") is not null) { _restHops = 0; return false; }
            if (Beds.Value.Contains(_onMap)) { _restHops = 0; return false; }
            if (RestTrips >= RestTripLimit || _restHops >= RestHopLimit) return false;

            if (NextHopTo(state, _onMap, Beds.Value.Contains) is not { } hop) return false;

            if (_restHops == 0) RestTrips++;
            _restHops++;

            // A trip with a destination is not the aimless bouncing the
            // doorway counter exists to catch, so it does not count against it.
            _hopsSinceProgress = Math.Max(0, _hopsSinceProgress - 1);

            return WalkToWarp(world, hop);
        }

        /// <summary>
        /// Whether this map's grass is worth a party's time: not so far above
        /// it that every encounter is a wipe, and not so far below it that the
        /// XP is a rounding error.
        ///
        /// Both halves were learned the hard way. Grinding up from level 5 in
        /// the Circle of Stone's 8-10 band was a treadmill of wipes; grinding
        /// from 12 to 15 in the same band took sixteen thousand actions with
        /// the 13-15 quarry one doorway away.
        /// </summary>
        private static bool WorthGrinding(EncounterTable? table, GameState state)
        {
            if (table is not { Table.Count: > 0 }) return false;
            var top = TopLevel(state);
            return table.Table.Min(e => e.MinLevel) <= top + 2
                   && table.Table.Max(e => e.MaxLevel) >= top - 3;
        }

        /// <summary>Heads for the doorway into <paramref name="into"/>, as any
        /// other door is taken.</summary>
        private bool WalkToWarp(WorldScene world, string into)
        {
            var map = world.CurrentMap;
            var reach = Reachable(map, world.PlayerCell);
            var door = map.Warps
                .Where(w => w.To == into && reach.ContainsKey(new Vector2I(w.X, w.Y)))
                .OrderBy(w => reach[new Vector2I(w.X, w.Y)])
                .FirstOrDefault();
            if (door is null) return false;

            _lastUsed[$"{_onMap}->{door.To}"] = _hops++;
            _tryingWarp = $"{_onMap}->{door.To}";
            foreach (var cell in PathTo(reach, world.PlayerCell, new Vector2I(door.X, door.Y)))
                _path.Enqueue(cell);
            if (_path.Count == 0) world.WalkOnto(door.X, door.Y);
            return true;
        }

        /// <summary>
        /// The next map to step into on the shortest way to one that
        /// <paramref name="want"/> accepts, over warps this save can actually
        /// open. Null when there is no such map reachable, which is itself
        /// worth knowing. The basin is thirty-two rooms, so this is cheap
        /// enough to answer per action.
        /// </summary>
        private static string? NextHopTo(GameState state, string from, Func<string, bool> want)
        {
            var came = new Dictionary<string, string>();
            var seen = new HashSet<string> { from };
            var queue = new Queue<string>();
            queue.Enqueue(from);
            string? found = null;

            while (queue.Count > 0 && found is null)
            {
                var at = queue.Dequeue();
                foreach (var warp in GameData.GetMap(at).Warps)
                {
                    if (warp.RequireFlag is { } need && !state.Flag(need)) continue;
                    if (!GameData.Maps.ContainsKey(warp.To) || !seen.Add(warp.To)) continue;
                    came[warp.To] = at;
                    if (want(warp.To)) { found = warp.To; break; }
                    queue.Enqueue(warp.To);
                }
            }

            if (found is null) return null;
            var step = found;
            while (came[step] != from) step = came[step];
            return step;
        }

        /// <summary>Puts one held item on one empty hand. Equipping goes
        /// through the same <see cref="GameState.HoldItem"/> the party screen
        /// calls, so the item leaves the bag exactly as it would.</summary>
        private bool Kit(GameState state)
        {
            foreach (var w in state.LiveParty)
            {
                if (w.HeldItemId is not null) continue;
                var best = state.Bag.Keys
                    .Where(id => GameData.Items.TryGetValue(id, out var d) && d.Held is not null)
                    .OrderByDescending(id => CharmScore(GameData.GetItem(id), w))
                    .FirstOrDefault();
                if (best is null || CharmScore(GameData.GetItem(best), w) == 0) continue;
                if (!state.HoldItem(w, best)) continue;
                Equipped.Add($"{GameData.GetItem(best).Name} on {w.DisplayName}");
                return true;
            }
            return false;
        }

        /// <summary>
        /// Leads with whoever can actually fight. The party's first standing
        /// member is what the battle sends out, so the order IS the lead
        /// choice, and the run had never made one: it led every fight of the
        /// game with a level 5 starter and handed the opening turn away.
        /// </summary>
        private bool Order(GameState state)
        {
            var party = state.LiveParty;
            if (party.Count < 2) return false;

            var best = 0;
            for (var i = 1; i < party.Count; i++)
                if (Fitness(party[i]) > Fitness(party[best])) best = i;
            if (best == 0 || Fitness(party[best]) <= Fitness(party[0])) return false;

            state.SwapParty(0, best);
            return true;
        }

        /// <summary>Who is most ready to take the first turn: standing, whole,
        /// and as strong as the party has.</summary>
        private static double Fitness(Wyldkin w) =>
            w.IsFainted ? -1 : w.Level + (double)w.Hp / Math.Max(1, w.MaxHp);

        /// <summary>
        /// Nearest thing on this map that has not been exhausted since the last
        /// flag change: an NPC to talk to, a sign to read, or a warp to take.
        /// </summary>
        private bool ChooseGoal(WorldScene world, GameState state)
        {
            var map = world.CurrentMap;
            var from = world.PlayerCell;
            var reach = Reachable(map, from);

            // Talk to everything first, then stand on anything that has not
            // fired, then walk through a door to somewhere new, and only back
            // out through a door already used when this map has nothing else.
            // That ordering is what makes it explore rather than bounce between
            // the first two rooms it finds.
            var talk = new List<(int cost, Vector2I stand, int tx, int ty, string key)>();
            var trip = new List<(int cost, Vector2I stand, string key)>();
            var fresh = new List<(int cost, Vector2I stand, string key, string to)>();
            var back = new List<(int cost, Vector2I stand, string key, string to)>();

            void Interactable(int x, int y, string key, bool always = false)
            {
                if (!always && _done.Contains(key)) return;
                foreach (var n in Neighbours(new Vector2I(x, y)))
                    if (reach.TryGetValue(n, out var c))
                        talk.Add((c, n, x, y, key));
            }

            // A healer is free and repeatable, so it is never "done" while
            // anybody is hurt — walking past an inn with a fainted party is
            // something only a harness does.
            var wounded = state.LiveParty.Any(w => w.IsFainted || w.Hp * 2 < w.MaxHp
                                                   || w.Ailment != Ailment.None);
            foreach (var npc in world.NpcsHere)
                Interactable(npc.X, npc.Y, $"{_onMap}:npc:{npc.Id}:{npc.X},{npc.Y}",
                             always: wounded && npc.TalkAction?.Kind == "heal");
            foreach (var sign in map.Signs)
                Interactable(sign.X, sign.Y, $"{_onMap}:sign:{sign.X},{sign.Y}");

            // A floor trigger is content too, and it was the one kind this
            // walker could not see: it paths to NPCs, signs and doors, and
            // nothing else. Act 1's finale sits on a two-cell strip of
            // corium_ridge's row 2, which holds none of the three — and because
            // the way back to the Verge is a working door, the "nothing left
            // here" fallback that wanders the map was never reached either. The
            // run walked one tile underneath the ending four separate times and
            // then left. A trigger whose `once` flag is already set is spent, so
            // it drops off this list the moment it fires.
            foreach (var trigger in map.Triggers)
            {
                if (trigger.Once is { } once && state.Flag(once)) continue;
                var key = $"{_onMap}:trigger:{trigger.X},{trigger.Y}";
                if (_done.Contains(key)) continue;
                if (!reach.TryGetValue(new Vector2I(trigger.X, trigger.Y), out var c)) continue;
                trip.Add((c, new Vector2I(trigger.X, trigger.Y), key));
            }

            // Warps are keyed by where they GO, not by which cell they are:
            // a doorway is authored as a pair of adjacent cells, so keying by
            // cell made one door look like two and marking one "used" left the
            // other as the only way back out of a dead end.
            foreach (var warp in map.Warps)
            {
                var key = $"{_onMap}->{warp.To}";
                if (_blocked.Contains(key)) continue;
                if (!reach.TryGetValue(new Vector2I(warp.X, warp.Y), out var c)) continue;
                (MapsSeen.Contains(warp.To) ? back : fresh)
                    .Add((c, new Vector2I(warp.X, warp.Y), key, warp.To));
            }

            if (talk.Count == 0 && trip.Count == 0 && fresh.Count == 0 && back.Count == 0)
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
                var unfired = map.Triggers
                    .Where(t => t.Once is null || !state.Flag(t.Once))
                    .Select(t => $"{t.Run}@{t.X},{t.Y}" +
                                 (reach.ContainsKey(new Vector2I(t.X, t.Y)) ? "" : "(UNREACHABLE)"))
                    .ToList();
                StuckReason = $"nothing left to do on '{_onMap}' and act1done never set " +
                              $"(party L{PartyLevel(state)} x{state.LiveParty.Count}, " +
                              $"{state.Cinders} cinders, {state.Flags.Count} flags)\n" +
                              $"             exits: {string.Join(", ", warps)}\n" +
                              $"             triggers still unfired: " +
                              (unfired.Count == 0 ? "none" : string.Join(", ", unfired));
                return false;
            }

            // Nothing left to say here, so this map is swept until something
            // changes. That is what makes the walk go back for Ash-Marshal
            // Dain, whose map becomes un-swept the moment his drillmaster falls.
            if (talk.Count == 0) _swept.Add(_onMap);

            if (talk.Count > 0)
            {
                var t = talk.OrderBy(x => x.cost).First();

                // Marked done on arrival, not on choosing. Every map that has
                // anything worth talking to here also has grass: a wild
                // encounter on the way used to count as having had the
                // conversation, and that is how the run talked to the first
                // Elder exactly once in twenty thousand actions and then walked
                // past him for the rest of the game. Abandoned after five
                // interrupted attempts, so an unreachable target cannot hold
                // the whole run.
                if (_talkTarget == t.key && ++_talkTries > 5)
                {
                    _done.Add(t.key);
                    _talkTarget = null;
                    _talkTries = 0;
                    return true;
                }
                if (_talkTarget != t.key) { _talkTarget = t.key; _talkTries = 1; }

                _lastSpeaker = t.key;
                foreach (var cell in PathTo(reach, from, t.stand)) _path.Enqueue(cell);
                _faceAfter = (t.tx, t.ty);
                return true;
            }

            _lastSpeaker = null;

            if (trip.Count > 0)
            {
                var t = trip.OrderBy(x => x.cost).First();
                _tryingTrigger = t.key;
                foreach (var cell in PathTo(reach, from, t.stand)) _path.Enqueue(cell);
                if (_path.Count == 0) world.WalkOnto(t.stand.X, t.stand.Y);
                return true;
            }

            // A new door is worth crossing the map for; an old one is only a
            // way out, so take the one used longest ago rather than the
            // nearest. Nearest-first meant a town with two exits bounced
            // through the same one sixty times while the road it needed sat
            // four tiles further away.
            // Among doors back to somewhere already seen, prefer one that
            // leads to unfinished business.
            //
            // Round-robin alone could not reach content that opens later.
            // Ash-Marshal Dain refuses to fight until his drillmaster has been
            // beaten, and the drillmaster is on another map — so the walk met
            // Dain once, got the refusal, marked him done, beat Hald elsewhere,
            // and with ~30 maps in the rotation never came back. Two runs of
            // 90,000 actions never fought the Legion's boss. A flag change
            // clears _done, so "has a goal I have not exhausted" is exactly the
            // signal for where to go next.
            var door = fresh.Count > 0
                ? fresh.OrderBy(x => x.cost).First()
                : back.OrderBy(x => _swept.Contains(x.to))
                      .ThenBy(x => _lastUsed.GetValueOrDefault(x.key, -1))
                      .ThenBy(x => x.cost).First();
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

    // ---- shared item picking --------------------------------------------

    /// <summary>The first item of a kind in a bag, or null.</summary>
    private static string? First(GameState state, string kind) =>
        state.Bag.Keys.FirstOrDefault(id => GameData.Items.TryGetValue(id, out var d) && d.Kind == kind);

    /// <summary>
    /// The heal to reach for when <paramref name="missing"/> HP are gone: the
    /// smallest one that covers it, or the biggest available when nothing does.
    /// Reaching for the Grand Salve first is how a run burns its whole bag on
    /// scratches and then meets the Elder with nothing.
    /// </summary>
    private static string? PickHeal(IReadOnlyList<string> ids, int missing)
    {
        string? under = null, over = null;
        foreach (var id in ids)
        {
            if (!GameData.Items.TryGetValue(id, out var def) || def.Kind != "heal") continue;
            if (def.Power >= missing)
            {
                if (over is null || def.Power < GameData.GetItem(over).Power) over = id;
            }
            else if (under is null || def.Power > GameData.GetItem(under).Power) under = id;
        }
        return over ?? under;
    }

    // ---- the battle player ----------------------------------------------

    /// <summary>
    /// One battle's decisions, and the little memory a policy needs to stop it
    /// switching in circles.
    ///
    /// Inputs come from a policy rather than at random: lead with the best
    /// matchup, attack with whatever hits hardest, heal when badly hurt, switch
    /// when knocked out — and, new here, switch out of a losing matchup while
    /// there is still something left to switch. A random presser badly
    /// understates what a battle costs, and a policy that ignores the type
    /// chart understates it nearly as much: against a pure-Stone Elder the
    /// difference between leading with a Spark and leading with the Tide move
    /// in the same party is several levels of effective power.
    /// </summary>
    private sealed class Tactician
    {
        /// <summary>The average roll, so a plan is made against the expected
        /// hit rather than against a lucky one.</summary>
        private static readonly FixedRandom Half = new(0.5);

        /// <summary>
        /// Voluntary switches allowed in one battle. Each one hands the foe a
        /// free turn, so a policy that switches whenever the grass looks
        /// greener loses to one that never switches at all.
        /// </summary>
        private const int SwitchBudget = 2;

        /// <summary>How much better the bench has to be before eating that free
        /// turn — in "share of the other one killed per turn", so 0.35 is a
        /// third again as fast.</summary>
        private const double SwitchMargin = 0.35;

        private bool _intendsSwitch;

        public int Switches { get; private set; }

        /// <summary>The highest level on the other side, which is what a losing
        /// run has to grind up to. Read from the setup because the field only
        /// ever shows one of them at a time.</summary>
        public int FoeTopLevel { get; }

        public Tactician(BattleScene battle) =>
            FoeTopLevel = battle.Setup.Foes.Count == 0 ? 0 : battle.Setup.Foes.Max(f => f.Level);

        public void Fight(BattleScene battle, GameState state)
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
                    var to = BestSwitch(battle, state);
                    if (battle.ListCursor == to && _intendsSwitch) { Switches++; _intendsSwitch = false; }
                    Choose(battle, battle.ListCursor, to, state.LiveParty.Count);
                    return;

                case BattleScene.Phase.ChooseItem:
                    Choose(battle, battle.ListCursor, BestItem(battle), battle.BagChoices.Count);
                    return;
            }
        }

        /// <summary>
        /// Moves the cursor one place toward the wanted row, or confirms once it
        /// is on it. One press per call, exactly as a player would — but the
        /// short way round a wrapping list, which is also what a player does and
        /// which is worth thousands of actions over a run.
        /// </summary>
        private static void Choose(BattleScene battle, int cursor, int want, int count)
        {
            if (count <= 0 || cursor == want) { battle.OnConfirm(); return; }
            var forward = ((want - cursor) % count + count) % count;
            battle.Move(forward <= count - forward ? 1 : -1);
        }

        private int MenuWanted(BattleScene battle, GameState state)
        {
            var items = battle.MenuChoices;
            var self = battle.ActingMon;

            if (self is not null && !self.IsFainted)
            {
                var hurt = self.Hp * 100 / Math.Max(1, self.MaxHp) < 30;
                if (hurt && HasKind(battle, "heal")) return IndexOf(items, "Bag");

                // Bonding is how the party is built, and a party is what the
                // Elder fights need. Only worth an orb once the target is weak.
                if (battle.Wild && state.LiveParty.Count < 6 && HasKind(battle, "capture")
                    && battle.FoesOnField.FirstOrDefault() is { } wild
                    && wild.Hp * 100 / Math.Max(1, wild.MaxHp) < 35
                    && !state.Bonded.Contains(wild.SpeciesId))
                    return IndexOf(items, "Bag");

                // Losing the exchange with something better on the bench. Only
                // against a trainer: a wild fight is over before the free turn
                // is paid back, and running is the cheaper answer there.
                if (!battle.Wild && Switches < SwitchBudget
                    && battle.FoesOnField.FirstOrDefault() is { } foe
                    && Matchup(self, foe) < 0
                    && BetterBench(battle, state, foe, out var gain) >= 0 && gain > SwitchMargin)
                {
                    _intendsSwitch = true;
                    return IndexOf(items, "Switch");
                }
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
                    ? Combat.CalcDamageSplit(self, foe, slot.MoveId, Half).Damage
                      * (move.Accuracy / 100.0)
                    : 1.0;   // a status move only when nothing else is left
                if (score > bestScore) { bestScore = score; best = i; }
            }
            return best;
        }

        /// <summary>
        /// The best answer to what is standing opposite, not the healthiest
        /// body in the party. Healthiest was how the run sent a full-health
        /// Spark into a Stone Elder that resists it while the one carrying the
        /// Tide move sat on the bench at three quarters.
        /// </summary>
        private static int BestSwitch(BattleScene battle, GameState state)
        {
            var onField = battle.OnFieldNow.ToHashSet();
            var foe = battle.FoesOnField.FirstOrDefault();
            var party = state.LiveParty;

            var best = 0;
            var bestScore = double.NegativeInfinity;
            for (var i = 0; i < party.Count; i++)
            {
                if (party[i].IsFainted || onField.Contains(party[i])) continue;
                var score = foe is null
                    ? (double)party[i].Hp
                    : Matchup(party[i], foe);
                if (score <= bestScore) continue;
                bestScore = score;
                best = i;
            }
            return best;
        }

        /// <summary>The bench slot that most improves on the one standing
        /// there, and by how much.</summary>
        private static int BetterBench(BattleScene battle, GameState state, Wyldkin foe, out double gain)
        {
            gain = 0;
            var best = -1;
            var self = battle.ActingMon;
            if (self is null) return -1;

            var mine = Matchup(self, foe);
            var onField = battle.OnFieldNow.ToHashSet();
            for (var i = 0; i < state.LiveParty.Count; i++)
            {
                var w = state.LiveParty[i];
                if (w.IsFainted || onField.Contains(w)) continue;
                var better = Matchup(w, foe) - mine;
                if (better <= gain) continue;
                gain = better;
                best = i;
            }
            return best;
        }

        /// <summary>
        /// How the exchange between two Wyldkin goes, as the share of the other
        /// one each removes per turn. Positive means winning the race.
        ///
        /// Both halves come out of <see cref="Combat.CalcDamageSplit"/> rather
        /// than out of a second reading of the type chart, so STAB, the
        /// physical/special split, held plates and braces, the pace damping and
        /// a burn are all already in the number.
        /// </summary>
        private static double Matchup(Wyldkin me, Wyldkin foe) =>
            Threat(me, foe) / Math.Max(1, foe.Hp) - Threat(foe, me) / Math.Max(1, me.Hp);

        /// <summary>Expected damage from the best move one has against the
        /// other, on an average roll.</summary>
        private static double Threat(Wyldkin attacker, Wyldkin defender)
        {
            var best = 0.0;
            foreach (var slot in attacker.Moves)
            {
                if (!slot.Usable) continue;
                var move = GameData.GetMove(slot.MoveId);
                if (move.Power <= 0) continue;
                var dmg = Combat.CalcDamageSplit(attacker, defender, slot.MoveId, Half).Damage
                          * (move.Accuracy / 100.0);
                if (dmg > best) best = dmg;
            }
            return best;
        }

        private static int BestItem(BattleScene battle)
        {
            var bag = battle.BagChoices;
            var self = battle.ActingMon;

            if (self is not null && !self.IsFainted
                && self.Hp * 100 / Math.Max(1, self.MaxHp) < 30
                && PickHeal(bag, self.MaxHp - self.Hp) is { } heal)
                for (var i = 0; i < bag.Count; i++)
                    if (bag[i] == heal) return i;

            for (var i = 0; i < bag.Count; i++)
                if (GameData.GetItem(bag[i]).Kind == "capture") return i;
            return 0;
        }

        private static bool HasKind(BattleScene battle, string kind) =>
            battle.BagChoices.Any(id => GameData.GetItem(id).Kind == kind);
    }

    // ---- the report ------------------------------------------------------

    private static void Report(GameState? state, List<Milestone> milestones, int battles,
                               string stopped, Walker? walker, Checkpoint? from)
    {
        Line();
        Line("=== milestones, in the order the game granted them ===");
        if (milestones.Count == 0) Line("  (none — the run set no flags at all)");
        foreach (var m in milestones)
            Line($"  {m.Step,6}  {m.Flag,-24} party L{m.Level}/top L{m.Top} x{m.Party}  " +
                 $"{m.Cinders,6} cinders  on {m.Map}");

        if (walker is not null)
        {
            Line();
            Line("=== what it bought and put on ===");
            if (walker.Bought.Count == 0) Line("  (bought nothing — no shop was reached, or nothing was affordable)");
            foreach (var (id, count) in walker.Bought.OrderByDescending(kv => kv.Value))
                Line($"  {count,3}x {GameData.GetItem(id).Name}");
            if (walker.Bought.Count > 0) Line($"  {walker.Spent} cinders spent in total");
            if (walker.Equipped.Count == 0) Line("  (wore nothing — no held item was ever in the bag)");
            foreach (var worn in walker.Equipped) Line("  wore " + worn);
        }

        if (state is not null)
        {
            Line();
            Line("=== where it finished ===");
            Line($"  party      : {string.Join(", ", state.LiveParty.Select(Describe))}");
            Line($"  reserve    : {state.Reserve.Count}");
            Line($"  cinders    : {state.Cinders}");
            Line($"  bag        : {state.Bag.Values.Sum()} items");
            Line($"  seen/bonded: {state.Seen.Count} / {state.Bonded.Count} of {GameData.Species.Count}");
            Line($"  flags      : {state.Flags.Count}");
            Line($"  battles    : {battles}");

            var gates = new[] { "sigil1", "sigil2", "act1done" };
            Line($"  gates      : " + string.Join("  ",
                gates.Select(g => $"{g}={(state.Flag(g) ? "yes" : "NO")}")));
        }

        var path = from is null ? "user://playthrough.txt" : $"user://playthrough_{from.Name}.txt";
        using var f = FileAccess.Open(path, FileAccess.ModeFlags.Write);
        f?.StoreString(Out.ToString());
        GD.Print($"playthrough written to {ProjectSettings.GlobalizePath(path)}");
    }

    private static string Describe(Wyldkin w)
    {
        var held = w.HeldItem is { } item ? $" [{item.Name}]" : "";
        var down = w.IsFainted ? " FAINTED" : "";
        return $"{w.DisplayName} L{w.Level}{held}{down}";
    }
}
