using System;
using System.Collections.Generic;
using Godot;
using Ashvale.Core;

namespace Ashvale.Battle;

/// <summary>
/// Headless battle simulation, run as part of the smoke test.
///
/// FormulaCheck proves a single damage calculation matches legacy. It says
/// nothing about whether a whole battle *terminates*, or whether state stays
/// sane across many turns. Those are the bugs that actually strand a player:
/// a stall where neither side can reduce the other's HP, an ailment that never
/// expires, negative HP leaking into a heal, PP draining to a state with no
/// legal action.
///
/// So: play thousands of battles at speed and assert invariants. Seeded, so a
/// failure is reproducible from the reported seed.
/// </summary>
public static class BattleSim
{
    /// <summary>A turn cap well above any plausible real battle length.</summary>
    private const int TurnCap = 300;

    public readonly record struct Result(string Outcome, int Turns, int Seed);

    /// <summary>
    /// Plays one battle to completion with simple "always attack" AI on both
    /// sides. Returns the outcome, or throws on an invariant violation.
    /// </summary>
    public static Result Play(string playerId, int playerLevel, string foeId, int foeLevel, int seed)
    {
        var rng = new SystemRandom(seed);
        var player = Wyldkin.Create(playerId, playerLevel);
        var foe = Wyldkin.Create(foeId, foeLevel);

        for (var turn = 1; turn <= TurnCap; turn++)
        {
            var playerMove = Combat.ChooseFoeMove(player, foe, rng);   // same heuristic both sides
            var foeMove = Combat.ChooseFoeMove(foe, player, rng);

            // A side with no usable PP simply cannot act; if neither can, the
            // battle is a genuine stall and must be reported, not spun on.
            if (playerMove is null && foeMove is null)
                return new Result("stalled", turn, seed);

            var playerFirst = Combat.AttackerMovesFirst(player, foe, rng);

            if (playerFirst)
            {
                Act(player, foe, playerMove, rng);
                if (!foe.IsFainted) Act(foe, player, foeMove, rng);
            }
            else
            {
                Act(foe, player, foeMove, rng);
                if (!player.IsFainted) Act(player, foe, playerMove, rng);
            }

            Residual(player, rng);
            Residual(foe, rng);

            Assert(player, seed);
            Assert(foe, seed);

            if (foe.IsFainted && player.IsFainted) return new Result("double-ko", turn, seed);
            if (foe.IsFainted)
            {
                var xp = foe.XpReward;
                var before = player.Level;
                player.GainXp(xp);
                if (xp <= 0)
                    throw new InvalidOperationException($"seed {seed}: defeating {foe.SpeciesId} awarded {xp} XP");
                if (player.Level < before)
                    throw new InvalidOperationException($"seed {seed}: level went backwards after XP gain");
                return new Result("won", turn, seed);
            }
            if (player.IsFainted) return new Result("lost", turn, seed);
        }

        throw new InvalidOperationException(
            $"seed {seed}: {playerId} L{playerLevel} vs {foeId} L{foeLevel} did not " +
            $"terminate within {TurnCap} turns — neither side can finish the other");
    }

    private static void Act(Wyldkin user, Wyldkin target, string? moveId, IRandom rng)
    {
        if (moveId is null || user.IsFainted || target.IsFainted) return;

        var slot = user.Moves.Find(m => m.MoveId == moveId);
        if (slot is null || !slot.Usable) return;
        slot.Pp--;

        if (!Combat.CanAct(user, rng)) return;

        var move = GameData.GetMove(moveId);
        if (!Combat.MoveHits(user, moveId, rng)) return;

        if (move.Category == MoveCategory.Status)
        {
            Combat.ApplyStatusEffect(user, target, move.Effect);
            return;
        }

        var dmg = Combat.CalcDamage(user, target, moveId, rng).Damage;
        target.Hp = Math.Max(0, target.Hp - dmg);

        if (move.Ailment is { } ail && !target.IsFainted && target.Ailment == Ailment.None
            && rng.NextDouble() < move.AilmentChance)
        {
            target.Ailment = ail switch
            {
                "burn" => Ailment.Burn,
                "poison" => Ailment.Poison,
                "paralysis" => Ailment.Paralysis,
                "sleep" => Ailment.Sleep,
                _ => Ailment.None,
            };
            if (target.Ailment == Ailment.Sleep) target.SleepTurns = rng.Next(1, 4);
        }
    }

    private static void Residual(Wyldkin w, IRandom rng)
    {
        if (w.IsFainted) return;
        if (w.Ailment == Ailment.Sleep && w.SleepTurns > 0)
        {
            w.SleepTurns--;
            if (w.SleepTurns == 0) w.Ailment = Ailment.None;
        }
        w.Hp = Math.Max(0, w.Hp - Combat.ResidualDamage(w));
    }

    private static void Assert(Wyldkin w, int seed)
    {
        if (w.Hp < 0)
            throw new InvalidOperationException($"seed {seed}: {w.SpeciesId} HP went negative ({w.Hp})");
        if (w.Hp > w.MaxHp)
            throw new InvalidOperationException($"seed {seed}: {w.SpeciesId} HP {w.Hp} exceeds max {w.MaxHp}");
        if (w.SleepTurns < 0)
            throw new InvalidOperationException($"seed {seed}: {w.SpeciesId} negative sleep counter");
        if (w.Ailment != Ailment.Sleep && w.SleepTurns > 0)
            throw new InvalidOperationException($"seed {seed}: {w.SpeciesId} has sleep turns but is not asleep");
    }

    private sealed class Cohort
    {
        public string Name = "";
        public readonly Dictionary<string, int> Outcomes = new();
        public int TotalTurns;
        public int Longest;
        public string LongestTag = "";
        public int Played;

        public void Record(Result r, string tag)
        {
            Outcomes[r.Outcome] = Outcomes.GetValueOrDefault(r.Outcome) + 1;
            TotalTurns += r.Turns;
            Played++;
            if (r.Turns > Longest) { Longest = r.Turns; LongestTag = tag; }
        }

        public string Summary()
        {
            var spread = new List<string>();
            foreach (var (k, v) in Outcomes) spread.Add($"{k} {v}");
            spread.Sort();
            var avg = Played > 0 ? TotalTurns / (double)Played : 0;
            return $"{Name}: {Played} battles, avg {avg:F1} turns, " +
                   $"longest {Longest} ({LongestTag}), outcomes {string.Join(", ", spread)}";
        }
    }

    /// <summary>
    /// Sweeps the roster in two cohorts and reports each separately.
    ///
    /// The split matters. An earlier version paired levels at random across
    /// 5..44 and reported a 1.9-turn average, which looked like badly broken
    /// balance. It was not: a level-44 attacker deals ~241 damage to a level-5
    /// target with 19 max HP, so those pairs are always one-shots and they
    /// swamped the mean. At comparable levels a super-effective STAB hit takes
    /// two hits to KO, which is the legacy tuning and is verbatim-matched.
    ///
    /// So "even" is the balance signal, and "mismatched" is kept only as a
    /// robustness stress — it must terminate, but its turn count means nothing.
    /// </summary>
    public static bool RunAndReport(int battles = 2000)
    {
        var ids = new List<string>(GameData.Species.Keys);
        ids.Sort();

        var even = new Cohort { Name = "even levels" };
        var mismatched = new Cohort { Name = "mismatched  " };
        var failures = new List<string>();

        for (var i = 0; i < battles; i++)
        {
            // Coprime strides so the sweep covers pairings deterministically
            // without needing randomness to choose combatants.
            var a = ids[(i * 7) % ids.Count];
            var b = ids[(i * 13 + 5) % ids.Count];

            // Corium's 800 BST is a deliberate story outlier; excluded so it
            // does not distort the spread.
            if (GameData.GetSpecies(a).Dex == 99 || GameData.GetSpecies(b).Dex == 99) continue;

            var isEven = i % 2 == 0;
            var la = 5 + (i * 3) % 40;
            var lb = isEven
                ? Math.Clamp(la + ((i % 5) - 2), 2, 60)     // within +/-2
                : 5 + (i * 5 + 11) % 40;                     // anything

            try
            {
                var r = Play(a, la, b, lb, seed: i);
                (isEven ? even : mismatched).Record(r, $"{a} L{la} vs {b} L{lb}");
            }
            catch (Exception ex)
            {
                failures.Add(ex.Message);
                if (failures.Count >= 10) break;
            }
        }

        if (failures.Count > 0)
        {
            GD.PushError($"Battle sim: {failures.Count} failure(s):");
            foreach (var f in failures) GD.PushError("  " + f);
            return false;
        }

        GD.Print($"Battle sim: {even.Played + mismatched.Played} battles, all terminated.");
        GD.Print("  " + even.Summary());
        GD.Print("  " + mismatched.Summary());

        // A stall is legal but should be vanishingly rare; if it is common the
        // move pools or PP economy are wrong.
        var totalPlayed = even.Played + mismatched.Played;
        var stalled = even.Outcomes.GetValueOrDefault("stalled") +
                      mismatched.Outcomes.GetValueOrDefault("stalled");
        if (totalPlayed > 0 && stalled / (double)totalPlayed > 0.02)
        {
            GD.PushError($"Battle sim: {stalled}/{totalPlayed} battles stalled (>2%) — check PP and move pools");
            return false;
        }

        return true;
    }
}
