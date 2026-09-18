using System;
using System.Collections.Generic;
using Ashvale.Core;
using Ashvale.UI;

namespace Ashvale.Battle;

/// <summary>
/// Randomness seam. The legacy build called Math.random() inline, which made
/// the damage maths untestable and battles unreproducible. Injecting this lets
/// the formulas be unit-tested and lets a seeded run be replayed exactly.
/// </summary>
public interface IRandom
{
    /// <summary>Uniform in [0, 1).</summary>
    double NextDouble();
    /// <summary>Uniform integer in [min, max).</summary>
    int Next(int min, int max);
}

public sealed class SystemRandom : IRandom
{
    private readonly Random _r;
    public SystemRandom(int? seed = null) => _r = seed.HasValue ? new Random(seed.Value) : new Random();
    public double NextDouble() => _r.NextDouble();
    public int Next(int min, int max) => _r.Next(min, max);
}

/// <summary>Deterministic stub for tests: returns a fixed value.</summary>
public sealed class FixedRandom : IRandom
{
    private readonly double _value;
    public FixedRandom(double value) => _value = value;
    public double NextDouble() => _value;
    public int Next(int min, int max) => min;
}

public readonly record struct DamageResult(int Damage, double Multiplier, bool Crit, double Stab)
{
    public bool NoEffect => Multiplier == 0.0;
}

/// <summary>
/// Battle formulas, ported verbatim from legacy js/game/wyldkin.js.
///
/// The integer truncation order in <see cref="Resolve"/> is load-bearing: the
/// legacy formula floors three times at specific points, and collapsing them
/// into one expression changes damage by 1-2 points at low levels, which is
/// enough to change how many hits an early encounter takes.
///
/// There are two damage entry points on purpose. <see cref="CalcDamage"/> is
/// legacy exactly, and FormulaCheck pins it. <see cref="CalcDamageSplit"/> is
/// what a battle calls, and only differs for <c>spec</c> moves, which it feeds
/// SpAtk and SpDef instead. SplitCheck pins that.
/// </summary>
public static class Combat
{
    public const double CritMultiplier = 1.5;
    public const double CritChance = 1.0 / 16.0;
    public const double StabMultiplier = 1.5;

    /// <summary>
    /// The legacy damage path: every move, whatever its category, driven by
    /// Atk against Def. This is what FormulaCheck pins to the legacy JS, so it
    /// is the one function in the project that must never change behaviour.
    /// It is also still the live path for physical and status moves, which
    /// <see cref="CalcDamageSplit"/> hands straight back to it.
    /// </summary>
    public static DamageResult CalcDamage(Wyldkin attacker, Wyldkin defender, string moveId, IRandom rng)
    {
        var move = GameData.GetMove(moveId);
        if (move.Power <= 0)
            return new DamageResult(0, 1.0, false, 1.0);
        return Resolve(attacker, defender, move, attacker.EffectiveAtk, defender.EffectiveDef, rng);
    }

    /// <summary>
    /// Damage as the game actually plays it: a <c>spec</c> move is driven by
    /// SpAtk against SpDef, everything else is the legacy path unchanged, and
    /// a burned attacker's physical hits land at half strength.
    ///
    /// Kept separate from <see cref="CalcDamage"/> rather than folded into it
    /// so the legacy formula keeps its own cross-checked entry point — the
    /// fixture would otherwise have to be regenerated against the new
    /// behaviour, which deletes the guard instead of satisfying it. The burn
    /// penalty belongs here for the same reason it sits outside legacy's
    /// calcDamage: legacy applies it in the battle loop, one line after the
    /// call (js/game/battle.js), and the fixture pins both sides of that line.
    /// </summary>
    public static DamageResult CalcDamageSplit(Wyldkin attacker, Wyldkin defender, string moveId, IRandom rng)
    {
        var move = GameData.GetMove(moveId);

        if (move.Category == MoveCategory.Spec)
            return move.Power <= 0
                ? new DamageResult(0, 1.0, false, 1.0)
                : Resolve(attacker, defender, move, attacker.EffectiveSpAtk, defender.EffectiveSpDef, rng);

        var result = CalcDamage(attacker, defender, moveId, rng);
        if (attacker.Ailment != Ailment.Burn || move.Category != MoveCategory.Phys || result.Damage <= 0)
            return result;
        return result with { Damage = Math.Max(1, (int)Math.Floor(result.Damage * 0.5)) };
    }

    private static DamageResult Resolve(Wyldkin attacker, Wyldkin defender, Move move,
                                        double atk, double rawDef, IRandom rng)
    {
        var level = attacker.Level;
        var def = Math.Max(1.0, rawDef);

        // Triple-floor, exactly as legacy. Do not simplify.
        var inner = Math.Floor(2.0 * level / 5.0 + 2.0);
        var baseDamage = Math.Floor(Math.Floor(inner * move.Power * atk / def) / 50.0) + 2.0;

        var stab = attacker.Species.Types.Contains(move.Type) ? StabMultiplier : 1.0;
        var mult = GameData.Types.Effectiveness(move.Type, defender.Species.Types);
        var crit = rng.NextDouble() < CritChance;
        var critMult = crit ? CritMultiplier : 1.0;
        var spread = 0.85 + rng.NextDouble() * 0.15;

        var dmg = (int)Math.Max(1.0, Math.Floor(baseDamage * stab * mult * critMult * spread));

        // A zero type multiplier must mean zero, not the clamped minimum of 1.
        if (mult == 0.0) dmg = 0;

        return new DamageResult(dmg, mult, crit, stab);
    }

    /// <summary>Legacy moveHits: perfect-accuracy moves cannot miss unless the
    /// attacker's accuracy has been lowered.</summary>
    public static bool MoveHits(Wyldkin attacker, string moveId, IRandom rng)
    {
        var move = GameData.GetMove(moveId);
        if (move.Accuracy >= 100 && attacker.StageAcc >= 0) return true;
        var accMult = Wyldkin.StageMultiplier(attacker.StageAcc);
        return rng.NextDouble() < (move.Accuracy / 100.0) * accMult;
    }

    /// <summary>
    /// Probability of bonding a wild target with an orb, 0..1.
    /// Clamped to [0.03, 0.96] so nothing is ever certain or hopeless —
    /// except <c>catch: 0</c> species, which return exactly 0.
    /// </summary>
    public static double BondChance(Wyldkin target, double orbBonus)
    {
        var rate = target.Species.CatchRate;
        if (rate <= 0) return 0.0;
        var hpFactor = (3.0 * target.MaxHp - 2.0 * target.Hp) / (3.0 * target.MaxHp);
        var a = rate * orbBonus * hpFactor / 255.0;
        return Math.Clamp(a, 0.03, 0.96);
    }

    /// <summary>Speed as turn order sees it: paralysis halves it.</summary>
    public static double TurnSpeed(Wyldkin w) =>
        w.EffectiveSpd * (w.Ailment == Ailment.Paralysis ? 0.5 : 1.0);

    /// <summary>Who acts first. Ties break randomly, as legacy did.</summary>
    public static bool AttackerMovesFirst(Wyldkin a, Wyldkin b, IRandom rng)
    {
        var sa = TurnSpeed(a);
        var sb = TurnSpeed(b);
        if (Math.Abs(sa - sb) < 0.0001) return rng.NextDouble() < 0.5;
        return sa > sb;
    }

    /// <summary>
    /// End-of-turn chip damage. Legacy's AILMENTS table gives poison 1/8 and
    /// burn 1/16; they were ported as one shared 1/16, which halved poison.
    /// </summary>
    public static int ResidualDamage(Wyldkin w) => w.Ailment switch
    {
        Ailment.Poison => Math.Max(1, w.MaxHp / 8),
        Ailment.Burn => Math.Max(1, w.MaxHp / 16),
        _ => 0,
    };

    /// <summary>Whether a paralysed or sleeping Wyldkin can act this turn.</summary>
    public static bool CanAct(Wyldkin w, IRandom rng)
    {
        if (w.Ailment == Ailment.Sleep && w.SleepTurns > 0) return false;
        if (w.Ailment == Ailment.Paralysis) return rng.NextDouble() >= 0.25;
        return true;
    }

    /// <summary>
    /// Applies a condition to a target that has none. Legacy inflict, including
    /// its 2-3 turn sleep.
    /// </summary>
    public static bool Inflict(Wyldkin target, Ailment ailment, IRandom rng)
    {
        if (ailment == Ailment.None || target.Ailment != Ailment.None) return false;
        target.Ailment = ailment;
        if (ailment == Ailment.Sleep) target.SleepTurns = 2 + rng.Next(0, 2);
        return true;
    }

    /// <summary>
    /// Resolves a status move: a stat stage, or a condition on the foe.
    ///
    /// Lull and Toxin carry no <c>effect</c> at all — the ailment is the whole
    /// move. This only read <c>effect</c>, so both were entirely inert: they
    /// spent PP, printed nothing, and left the foe untouched.
    /// </summary>
    public static string? ApplyStatusEffect(Wyldkin user, Wyldkin foe, Move move, IRandom rng)
    {
        switch (move.Effect)
        {
            case "atkUp": user.StageAtk = Math.Min(4, user.StageAtk + 1); return $"{user.DisplayName}'s attack rose.";
            case "defUp": user.StageDef = Math.Min(4, user.StageDef + 1); return $"{user.DisplayName}'s defense rose.";
            case "spdUp": user.StageSpd = Math.Min(4, user.StageSpd + 1); return $"{user.DisplayName}'s speed rose.";
            case "accDown": foe.StageAcc = Math.Max(-4, foe.StageAcc - 1); return $"{foe.DisplayName}'s accuracy fell.";
        }

        if (move.Inflicts == Ailment.None) return null;
        if (foe.Ailment != Ailment.None) return $"{foe.DisplayName} is already afflicted.";
        return Inflict(foe, move.Inflicts, rng) ? foe.DisplayName + Ui.AilmentVerb(move.Inflicts) : null;
    }

    public static string? EffectivenessText(double mult) => mult switch
    {
        0.0 => "It had no effect...",
        >= 2.0 => "It's devastating!",
        > 1.0 => "It's very effective!",
        < 1.0 => "It's not very effective...",
        _ => null,
    };

    /// <summary>
    /// A simple foe AI score for a move, mirroring the legacy heuristic:
    /// damaging moves are scored by expected damage, status moves flat.
    /// </summary>
    public static double ScoreMove(Wyldkin self, Wyldkin target, string moveId, IRandom rng)
    {
        var move = GameData.GetMove(moveId);
        if (move.Power <= 0) return 6.0;
        return CalcDamageSplit(self, target, moveId, rng).Damage;
    }

    public static string? ChooseFoeMove(Wyldkin foe, Wyldkin target, IRandom rng)
    {
        string? best = null;
        var bestScore = double.NegativeInfinity;
        foreach (var slot in foe.Moves)
        {
            if (!slot.Usable) continue;
            var score = ScoreMove(foe, target, slot.MoveId, rng);
            if (score > bestScore) { bestScore = score; best = slot.MoveId; }
        }
        return best;
    }

    /// <summary>
    /// The same heuristic over several possible targets, for a double battle:
    /// the best (move, target) pair by expected damage. With one target it
    /// scores exactly the moves <see cref="ChooseFoeMove"/> would, in the same
    /// order, so a single battle draws identically from the RNG.
    /// </summary>
    public static (string? MoveId, int Target) ChooseFoeAction(
        Wyldkin foe, IReadOnlyList<Wyldkin> targets, IRandom rng)
    {
        string? best = null;
        var bestTarget = 0;
        var bestScore = double.NegativeInfinity;
        for (var t = 0; t < targets.Count; t++)
            foreach (var slot in foe.Moves)
            {
                if (!slot.Usable) continue;
                var score = ScoreMove(foe, targets[t], slot.MoveId, rng);
                if (score > bestScore) { bestScore = score; best = slot.MoveId; bestTarget = t; }
            }
        return (best, bestTarget);
    }
}
