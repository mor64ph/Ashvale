using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Ashvale.Core;

namespace Ashvale.Battle;

/// <summary>
/// Proof that a trainer's <see cref="FoeBag"/> is actually read.
///
/// This project's recurring defect is authored data and working code that
/// nothing ever calls: a battle-animations setting that read nothing, seventeen
/// held items that did nothing, nine TMs with no field behind them, four
/// salvage caches that paid nothing. Every one of those passed validation,
/// because validation asked whether the data was well-formed rather than
/// whether anything consumed it.
///
/// So this asserts consumption, not existence, and it does it through the real
/// <see cref="BattleScene"/> for the reason DoubleBattleCheck gives: a second
/// simulation of the turn loop would prove nothing about the one the player
/// runs. Five things; the first four all fail if the hook in
/// <c>BattleScene.TrainerReachesForBag</c> is removed or defanged, which is
/// how they were tested:
///
///   1. the same fight, same seeds, runs measurably longer when the trainer is
///      stocked than when it is not;
///   2. the bag empties — a boss that dies holding two unspent potions is the
///      inert-data failure wearing a different hat;
///   3. spending an item costs the foe its attack, so the player takes no
///      damage on a turn the trainer heals;
///   4. a wild encounter never spends anything, however hurt it is;
///   5. stock a bag cannot spend is refused at the point of authoring rather
///      than quietly carried.
/// </summary>
public static class FoeBagCheck
{
    /// <summary>Well above any of these fights.</summary>
    private const int PressCap = 4000;

    /// <summary>
    /// The fixture. A mirror match so nothing but the bag distinguishes the
    /// sides, with the player a few levels up so it reliably grinds the foe
    /// down past the trigger instead of the fight ending the other way.
    ///
    /// Each side keeps its <i>hardest</i> move (see <see cref="BestMoveTeam"/>)
    /// rather than its first. That is not cosmetic: on its first move Monolith
    /// swings Tackle, which is Ash into Stone at half, so the bare fight ran
    /// 26.5 turns and a single Grand Salve out-healed the player outright —
    /// the player's win rate went 100% to 3.3%. A fixture in which one potion
    /// decides the fight measures the potion's size, not the mechanism.
    /// </summary>
    private const string Fixture = "monolith";
    private const int PlayerLevel = 34;
    private const int FoeLevel = 30;

    /// <summary>
    /// "The leader has two Hyper Potions" — the Gen 3/4 quantity, and roughly
    /// the Gen 3/4 size against a creature of this level.
    /// </summary>
    private const string Restorative = "greatersalve";
    private const int Stock = 2;

    private const int Seeds = 40;

    private readonly record struct Bout(string Outcome, int Turns, int Spent, int Left, int PlayerHp);

    public static List<string> Run(Node host, out string summary)
    {
        var failures = new List<string>();
        summary = "";

        if (!GameData.Items.ContainsKey(Restorative))
        {
            failures.Add($"foe bag: no item '{Restorative}' to stock a trainer with");
            return failures;
        }
        if (BestMoveTeam(Fixture, FoeLevel) is null)
        {
            failures.Add($"foe bag: '{Fixture}' has no damaging move at L{FoeLevel} to measure with");
            return failures;
        }

        // --- 1 and 2: does a stocked trainer last longer, and does it run dry?
        long bareTurns = 0, stockedTurns = 0;
        var emptied = 0;
        var spentTotal = 0;
        var longer = 0;

        for (var seed = 0; seed < Seeds; seed++)
        {
            var bare = Fight(host, wild: false, stock: 0, seed: seed);
            var full = Fight(host, wild: false, stock: Stock, seed: seed);

            bareTurns += bare.Turns;
            stockedTurns += full.Turns;
            spentTotal += full.Spent;
            if (full.Left == 0 && full.Spent == Stock) emptied++;
            if (full.Turns > bare.Turns) longer++;

            if (bare.Spent != 0)
                failures.Add($"foe bag seed {seed}: an unstocked trainer spent {bare.Spent} item(s)");
            if (full.Spent + full.Left != Stock)
                failures.Add($"foe bag seed {seed}: {Stock} stocked but {full.Spent} spent and {full.Left} left");
        }

        var bareMean = bareTurns / (double)Seeds;
        var stockedMean = stockedTurns / (double)Seeds;

        if (spentTotal == 0)
            failures.Add("foe bag: across every fixture battle the trainer never spent a single item — " +
                         "the bag is stocked and nothing reads it");
        if (emptied == 0)
            failures.Add($"foe bag: no battle ever ran the bag dry, so {Stock} authored items are " +
                         "not all reachable");
        if (stockedMean <= bareMean)
            failures.Add($"foe bag: a stocked trainer lasted {stockedMean:F2} turns against {bareMean:F2} " +
                         "unstocked — the bag does not lengthen the fight");
        if (longer * 2 < Seeds)
            failures.Add($"foe bag: only {longer}/{Seeds} stocked battles ran longer than the same seed " +
                         "unstocked");

        // --- 3: the item IS the turn -------------------------------------
        int freeTurns = 0, bareHits = 0;
        for (var seed = 0; seed < Seeds; seed++)
        {
            var healed = FirstTurn(host, stock: 1, seed: seed);
            var hit = FirstTurn(host, stock: 0, seed: seed);
            if (healed.Spent == 1 && healed.PlayerHp == healed.StartHp) freeTurns++;
            else if (healed.Spent == 1)
                failures.Add($"foe bag seed {seed}: the trainer healed AND took " +
                             $"{healed.StartHp - healed.PlayerHp} HP off the player in the same turn");
            if (hit.PlayerHp < hit.StartHp) bareHits++;
        }

        if (freeTurns == 0)
            failures.Add("foe bag: the trainer never healed on the probe turn, so nothing proves " +
                         "the item costs it an attack");
        if (bareHits == 0)
            failures.Add("foe bag: the unstocked control never attacked either, so the probe above " +
                         "proves nothing");

        // --- 4: only trainers --------------------------------------------
        for (var seed = 0; seed < 8; seed++)
        {
            var wild = Fight(host, wild: true, stock: Stock, seed: seed);
            if (wild.Spent != 0)
                failures.Add($"foe bag seed {seed}: a WILD encounter spent {wild.Spent} item(s)");
        }

        // --- 5: a bag that cannot be spent refuses to be stocked ----------
        // The whole point of the feature is that authored stock is read. An id
        // the bag would silently ignore is the inert-data failure again, so it
        // has to be a hard error at the point of authoring rather than a quiet
        // nothing at the point of use.
        failures.AddRange(Rejects("no-such-item-at-all", "an item that does not exist"));
        failures.AddRange(Rejects("bondorb", "a capture orb, which a trainer cannot spend on itself"));
        failures.AddRange(Rejects("emberplate", "a held item, which is not a restorative"));

        summary = $"Foe bag: a trainer stocked with {Stock} {GameData.GetItem(Restorative).Name}s lasts " +
                  $"{stockedMean:F2} turns against {bareMean:F2} bare over {Seeds} seeded mirror matches " +
                  $"({longer} of {Seeds} longer, bag emptied in {emptied}, {spentTotal} items spent); " +
                  $"healing cost the foe its attack in {freeTurns}/{Seeds} probes";
        return failures;
    }

    private static List<string> Rejects(string itemId, string what)
    {
        var failures = new List<string>();
        try
        {
            new FoeBag()[itemId] = 1;
            failures.Add($"foe bag: stocking it with {what} ('{itemId}') was accepted silently");
        }
        catch (ArgumentException) { /* the contract */ }
        return failures;
    }

    /// <summary>
    /// One whole fixture battle, driven the way DoubleBattleCheck drives one:
    /// a player that only ever presses confirm, so nothing about the result can
    /// be attributed to how cleverly the test played.
    /// </summary>
    private static Bout Fight(Node host, bool wild, int stock, int seed)
    {
        var (scene, state, bag) = Build(host, wild, stock, seed, foeFraction: 1.0);
        try
        {
            var pressed = 0;
            while (scene.CurrentPhase != BattleScene.Phase.Over && pressed++ < PressCap)
                scene.OnConfirm();

            if (scene.CurrentPhase != BattleScene.Phase.Over)
                throw new InvalidOperationException(
                    $"foe bag seed {seed}: battle did not finish within {PressCap} inputs");

            return new Bout(scene.Outcome, scene.TurnsTaken, bag.Spent, bag.Remaining,
                            state.LiveParty[0].Hp);
        }
        finally { Discard(host, scene); }
    }

    private readonly record struct Probe(int Spent, int PlayerHp, int StartHp);

    /// <summary>
    /// Stops after exactly one resolved turn, with the foe already hurt enough
    /// to reach for the bag on it. What is being read is the player's HP: an
    /// item that cost the foe its attack leaves that untouched.
    /// </summary>
    private static Probe FirstTurn(Node host, int stock, int seed)
    {
        var (scene, state, bag) = Build(host, wild: false, stock: stock, seed: seed, foeFraction: 0.45);
        try
        {
            var mine = state.LiveParty[0];
            var startHp = mine.Hp;
            var pressed = 0;
            while (scene.TurnsTaken < 1 && scene.CurrentPhase != BattleScene.Phase.Over
                   && pressed++ < PressCap)
                scene.OnConfirm();
            return new Probe(bag.Spent, mine.Hp, startHp);
        }
        finally { Discard(host, scene); }
    }

    /// <summary>
    /// One creature knowing only its best damaging move, with PP no fight can
    /// exhaust — running dry would measure the softlock the audit's section 9
    /// covers, not the bag.
    ///
    /// Deliberately not <c>BattleAudit.OneMoveTeam</c>: that keeps the first
    /// damaging move, which is what the symmetry sweeps want (any move, as long
    /// as both sides have the same one) and is exactly wrong here, where the
    /// fixture has to deal enough damage per turn that one potion is a setback
    /// rather than a verdict.
    /// </summary>
    internal static List<Wyldkin>? BestMoveTeam(string speciesId, int level)
    {
        var w = Wyldkin.Create(speciesId, level);
        var best = w.Moves
            .Where(m => GameData.GetMove(m.MoveId).Power > 0)
            .OrderByDescending(m => GameData.GetMove(m.MoveId).Power * GameData.GetMove(m.MoveId).Accuracy)
            .ThenBy(m => m.MoveId, StringComparer.Ordinal)
            .FirstOrDefault();
        if (best is null) return null;

        w.Moves.Clear();
        w.Moves.Add(best);
        best.Pp = 9999;          // MaxPp is init-only; only Usable is read here
        return new List<Wyldkin> { w };
    }

    private static (BattleScene Scene, GameState State, FoeBag Bag) Build(
        Node host, bool wild, int stock, int seed, double foeFraction)
    {
        var state = new GameState();
        foreach (var w in BestMoveTeam(Fixture, PlayerLevel)!) state.AddWyldkin(w);

        var team = BestMoveTeam(Fixture, FoeLevel)!;
        if (foeFraction < 1.0)
            team[0].Hp = Math.Max(1, (int)(team[0].MaxHp * foeFraction));

        var bag = new FoeBag();
        if (stock > 0) bag[Restorative] = stock;

        var scene = new BattleScene
        {
            State = state,
            Rng = new SystemRandom(seed),
            Setup = new BattleSetup
            {
                Foes = team,
                IsWild = wild,
                TrainerName = wild ? null : "Elder Testing",
                FoeItems = bag,
            },
        };
        host.AddChild(scene);
        return (scene, state, bag);
    }

    private static void Discard(Node host, Node scene)
    {
        host.RemoveChild(scene);
        scene.QueueFree();
    }
}
