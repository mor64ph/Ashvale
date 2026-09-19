using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Ashvale.Core;

namespace Ashvale.Battle;

/// <summary>
/// Plays whole battles through the real <see cref="BattleScene"/>, headlessly.
///
/// BattleSim proves the rules terminate, but it owns its own turn loop, so it
/// cannot see the scene's state machine at all — command collection, targeting,
/// speed ordering across four combatants, replacement, XP splitting. A second
/// simulation of doubles would have the same blind spot, and this project's
/// recurring defect is exactly that: working code nobody calls.
///
/// So the check drives the scene with confirm presses and asserts what a
/// simulation cannot: that a double battle really fields two a side, that a
/// single battle still fields exactly one, that both end, and that the party
/// comes out of it in a sane state.
/// </summary>
public static class DoubleBattleCheck
{
    /// <summary>Well above any battle these parties can produce.</summary>
    private const int PressCap = 4000;

    /// <summary><paramref name="Earners"/> counts party members whose XP moved
    /// at all; <paramref name="TopEarners"/> counts only those that earned the
    /// most, which is the field share. Since XP went party-wide the first
    /// number is the whole party on any win, so it no longer says anything
    /// about how many creatures a double actually fielded — the second does.
    /// </summary>
    private readonly record struct Report(string Outcome, int Presses, int MaxAllies, int MaxFoes,
                                          int Earners, int TopEarners, int Unpaid);

    public static bool RunAndReport(Node host, int battles = 120)
    {
        var ids = GameData.Species.Values
            .Where(s => s.Dex != 99)                       // Corium's 800 BST is a story outlier
            .Select(s => s.Id).OrderBy(s => s).ToList();

        var failures = new List<string>();
        var outcomes = new Dictionary<string, int>();
        var presses = new Dictionary<bool, int>();
        var played = new Dictionary<bool, int>();
        var doublesSeen = 0;
        var shared = 0;

        for (var i = 0; i < battles && failures.Count < 6; i++)
        {
            var isDouble = i % 2 == 0;
            var level = 12 + i % 18;
            var party = Pick(ids, i * 7, 3, level);
            var team = Pick(ids, i * 13 + 5, 3, level);

            Report r;
            try
            {
                r = Play(host, party, team, isDouble, seed: i);
            }
            catch (Exception ex)
            {
                failures.Add($"seed {i}: {ex.Message}");
                continue;
            }

            presses[isDouble] = presses.GetValueOrDefault(isDouble) + r.Presses;
            played[isDouble] = played.GetValueOrDefault(isDouble) + 1;

            var kind = isDouble ? "double" : "single";
            outcomes[$"{kind} {r.Outcome}"] = outcomes.GetValueOrDefault($"{kind} {r.Outcome}") + 1;

            var want = isDouble ? 2 : 1;
            if (r.MaxAllies != want || r.MaxFoes != want)
                failures.Add($"seed {i}: {kind} battle fielded {r.MaxAllies}v{r.MaxFoes}, expected {want}v{want}");

            if (r.Outcome == "won" && r.Earners < 1)
                failures.Add($"seed {i}: {kind} win paid XP to nobody");

            // XP is party-wide: a win that leaves anyone on nothing is the bug
            // this replaced, where a single battle paid its one active creature
            // and the other five never levelled.
            if (r.Outcome == "won" && r.Unpaid > 0)
                failures.Add($"seed {i}: {kind} win left {r.Unpaid} party member(s) with no XP at all");

            if (isDouble && r.TopEarners > 1) shared++;

            if (isDouble) doublesSeen++;
        }

        if (doublesSeen == 0) failures.Add("no double battles were played");

        // A single double battle can legitimately pay the field share to one
        // creature — the other may have fallen before the first foe did. Across
        // the sweep, though, some fight must have paid two of them the top
        // share, or the second slot is not earning as a participant at all.
        if (shared == 0) failures.Add("no double battle ever paid two of the party the field share");

        failures.AddRange(ReviveKeepsStateSane(host));
        failures.AddRange(TwoASideIsFair(host, out var symmetric));

        // The trainer's own bag rides in here rather than in a check of its
        // own because Boot.RunChecks is the only caller and this is already the
        // entry point that owns a host node and plays real BattleScenes. Same
        // requirement either way: the feature has to be observed being used.
        failures.AddRange(FoeBagCheck.Run(host, out var foeBag));

        if (failures.Count > 0)
        {
            GD.PushError($"Double battle check: {failures.Count} failure(s):");
            foreach (var f in failures) GD.PushError("  " + f);
            return false;
        }

        var spread = outcomes.Select(kv => $"{kv.Key} {kv.Value}").OrderBy(s => s);
        GD.Print($"Double battles: {battles} played through BattleScene, " +
                 $"{Avg(presses, played, true):F0} inputs per 2v2 vs {Avg(presses, played, false):F0} per 1v1, " +
                 $"{shared} paid the field share to two, bench earns " +
                 $"{BattleScene.BenchXpShare:P0} of it, outcomes {string.Join(", ", spread)}");
        GD.Print($"Two a side is even: player wins {symmetric:F1}% of a fully symmetric 2v2");
        GD.Print(foeBag);
        return true;
    }

    /// <summary>Win rate a symmetric 2v2 may sit at before it counts as rigged.</summary>
    private const double FairBand = 15.0;

    /// <summary>
    /// Four identical creatures, one identical move each, and a player that
    /// only ever presses confirm. Nothing is left for skill or data to explain,
    /// so anything far from 50% is the turn loop taking a side.
    ///
    /// It was taking one hard. The foe AI scored its target off a live damage
    /// roll, so a crit on the healthy target outweighed any reason to finish
    /// the hurt one and the pair re-picked who to kill every turn — hitting one
    /// ally, then the other, then back — while the player put every attack into
    /// the same target. Same creatures, same damage per hit, and the player won
    /// 77.2%. Asserted rather than printed because it came back twice while
    /// being fixed: once when the fix only concentrated the pair within a single
    /// turn, and once when avoiding a partner's overkill sent the second attack
    /// away from a target the first merely might have killed.
    /// </summary>
    private static List<string> TwoASideIsFair(Node host, out double winRate)
    {
        var failures = new List<string>();
        var ids = GameData.Species.Values.Where(s => s.Dex != 99).Select(s => s.Id).OrderBy(s => s).ToList();
        var rng = new Random(616263);
        int won = 0, n = 0;
        winRate = 0;

        for (var i = 0; i < 900 && n < 300; i++)
        {
            var id = ids[rng.Next(ids.Count)];
            var level = 15 + rng.Next(20);

            // A creature already past its threshold evolves the moment it earns
            // XP, and only the player's side earns any — a real asymmetry, but
            // not the one this is measuring.
            if (Wyldkin.Create(id, level).PendingEvolution() is not null) continue;

            var party = BattleAudit.OneMoveTeam(id, level, 2);
            var team = BattleAudit.OneMoveTeam(id, level, 2);
            if (party is null || team is null) continue;

            try
            {
                if (Play(host, party, team, isDouble: true, seed: rng.Next()).Outcome == "won") won++;
                n++;
            }
            catch (Exception ex)
            {
                failures.Add($"symmetric 2v2 fairness: {id} L{level} — {ex.Message}");
                return failures;
            }
        }

        if (n > 0) winRate = won * 100.0 / n;
        if (n < 100) failures.Add($"symmetric 2v2 fairness: only {n} usable matchups, too few to judge");
        else if (Math.Abs(winRate - 50.0) > FairBand)
            failures.Add($"a fully symmetric 2v2 is not even: the player wins {winRate:F1}% of {n} " +
                         "battles in which the two sides are indistinguishable");
        return failures;
    }

    private static double Avg(Dictionary<bool, int> total, Dictionary<bool, int> count, bool key) =>
        count.GetValueOrDefault(key) > 0 ? total.GetValueOrDefault(key) / (double)count[key] : 0;

    private static List<Wyldkin> Pick(List<string> ids, int offset, int count, int level)
    {
        var picked = new List<Wyldkin>();
        for (var k = 0; k < count; k++)
            picked.Add(Wyldkin.Create(ids[(offset + k * 11) % ids.Count], Math.Max(2, level - k)));
        return picked;
    }

    private static Report Play(Node host, List<Wyldkin> party, List<Wyldkin> team, bool isDouble, int seed)
    {
        var state = GameState.NewGame();
        foreach (var w in party) state.AddWyldkin(w);

        var scene = new BattleScene
        {
            State = state,
            Rng = new SystemRandom(seed),
            Setup = new BattleSetup
            {
                Foes = team, IsWild = false, IsDouble = isDouble,
                TrainerName = "Testing Warden",
            },
        };
        var xpBefore = state.LiveParty.ToDictionary(w => w, w => w.XpSnapshot);
        host.AddChild(scene);

        var maxAllies = 0;
        var maxFoes = 0;
        var pressed = 0;
        try
        {
            while (scene.CurrentPhase != BattleScene.Phase.Over && pressed < PressCap)
            {
                maxAllies = Math.Max(maxAllies, scene.AlliesOut);
                maxFoes = Math.Max(maxFoes, scene.FoesOut);

                // Vary which move gets picked, so the sweep is not 120 runs of
                // "always the first slot" — that would never exercise a status
                // move, a miss, or a move running dry.
                if (scene.CurrentPhase == BattleScene.Phase.ChooseMove)
                    for (var k = 0; k < (seed + pressed) % 4; k++) scene.Move(1);

                foreach (var w in scene.OnFieldNow) Assert(w, seed);
                scene.OnConfirm();
                pressed++;
            }

            if (scene.CurrentPhase != BattleScene.Phase.Over)
                throw new InvalidOperationException(
                    $"battle did not finish within {PressCap} inputs (phase {scene.CurrentPhase})");
            if (scene.Outcome is not ("won" or "lost"))
                throw new InvalidOperationException($"trainer battle ended '{scene.Outcome}'");

            foreach (var w in state.LiveParty) Assert(w, seed);
            foreach (var w in team) Assert(w, seed);

            var gains = state.LiveParty
                .Select(w => w.XpSnapshot - xpBefore.GetValueOrDefault(w)).ToList();
            var best = gains.DefaultIfEmpty(0).Max();
            return new Report(scene.Outcome, pressed, maxAllies, maxFoes,
                              gains.Count(g => g > 0), gains.Count(g => g > 0 && g == best),
                              gains.Count(g => g <= 0));
        }
        finally
        {
            host.RemoveChild(scene);
            scene.QueueFree();
        }
    }

    /// <summary>
    /// Reviving in battle has to leave the same state the menu's ItemUse does.
    ///
    /// The sweep above never opens the bag, so the in-battle item paths were
    /// unexercised: a Wyldkin that fainted while asleep came back awake with a
    /// live sleep counter, which is precisely what <see cref="Assert"/> is
    /// written to reject and which nothing was ever in a position to see.
    /// </summary>
    private static List<string> ReviveKeepsStateSane(Node host)
    {
        var failures = new List<string>();

        var state = GameState.NewGame();
        foreach (var id in state.Bag.Keys.ToList()) state.Bag.Remove(id);
        state.GiveItem("revivebrand");

        var lead = Wyldkin.Create("monolith", 40);
        var sleeper = Wyldkin.Create("cindermouse", 20);
        sleeper.Ailment = Ailment.Sleep;
        sleeper.SleepTurns = 3;
        sleeper.Hp = 0;
        state.AddWyldkin(lead);
        state.AddWyldkin(sleeper);

        var scene = new BattleScene
        {
            State = state,
            Rng = new SystemRandom(11),
            Setup = new BattleSetup { Foes = { Wyldkin.Create("cindermouse", 2) }, IsWild = false, TrainerName = "Field Medic" },
        };
        host.AddChild(scene);
        try
        {
            while (scene.CurrentPhase == BattleScene.Phase.Message) scene.OnConfirm();
            scene.Move(1);                  // Fight -> Bag
            scene.OnConfirm();              // open it
            scene.OnConfirm();              // use the only item in it
            var pressed = 0;
            while (scene.CurrentPhase != BattleScene.Phase.Over && pressed++ < 400) scene.OnConfirm();

            if (sleeper.IsFainted)
                failures.Add("in-battle revive did not bring the fainted party member back");
            try { Assert(sleeper, seed: -1); }
            catch (Exception ex) { failures.Add("after an in-battle revive: " + ex.Message); }
        }
        finally
        {
            host.RemoveChild(scene);
            scene.QueueFree();
        }
        return failures;
    }

    private static void Assert(Wyldkin w, int seed)
    {
        if (w.Hp < 0 || w.Hp > w.MaxHp)
            throw new InvalidOperationException($"seed {seed}: {w.SpeciesId} HP {w.Hp}/{w.MaxHp}");
        if (w.Ailment != Ailment.Sleep && w.SleepTurns > 0)
            throw new InvalidOperationException($"seed {seed}: {w.SpeciesId} has sleep turns but is not asleep");
    }
}
