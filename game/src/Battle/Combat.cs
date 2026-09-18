using System;
using System.Collections.Generic;
using Ashvale.Core;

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
/// The integer truncation order in <see cref="CalcDamage"/> is load-bearing:
/// the legacy formula floors three times at specific points, and collapsing
/// them into one expression changes damage by 1-2 points at low levels, which
/// is enough to change how many hits an early encounter takes.
/// </summary>
public static class Combat
{
    public const double CritMultiplier = 1.5;
    public const double CritChance = 1.0 / 16.0;
    public const double StabMultiplier = 1.5;

    public static DamageResult CalcDamage(Wyldkin attacker, Wyldkin defender, string moveId, IRandom rng)
    {
        var move = GameData.GetMove(moveId);
        if (move.Power <= 0)
            return new DamageResult(0, 1.0, false, 1.0);

        var level = attacker.Level;
        var atk = attacker.EffectiveAtk;
        var def = Math.Max(1.0, defender.EffectiveDef);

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

    /// <summary>Who acts first. Ties break randomly, as legacy did.</summary>
    public static bool AttackerMovesFirst(Wyldkin a, Wyldkin b, IRandom rng)
    {
        var sa = a.EffectiveSpd * (a.Ailment == Ailment.Paralysis ? 0.5 : 1.0);
        var sb = b.EffectiveSpd * (b.Ailment == Ailment.Paralysis ? 0.5 : 1.0);
        if (Math.Abs(sa - sb) < 0.0001) return rng.NextDouble() < 0.5;
        return sa > sb;
    }

    /// <summary>End-of-turn residual damage from burn or poison.</summary>
    public static int ResidualDamage(Wyldkin w) => w.Ailment switch
    {
        Ailment.Burn or Ailment.Poison => Math.Max(1, w.MaxHp / 16),
        _ => 0,
    };

    /// <summary>Whether a paralysed or sleeping Wyldkin can act this turn.</summary>
    public static bool CanAct(Wyldkin w, IRandom rng)
    {
        if (w.Ailment == Ailment.Sleep && w.SleepTurns > 0) return false;
        if (w.Ailment == Ailment.Paralysis) return rng.NextDouble() >= 0.25;
        return true;
    }

    /// <summary>Applies a status move's stat-stage effect to the user.</summary>
    public static string? ApplyStatusEffect(Wyldkin user, Wyldkin foe, string? effect)
    {
        switch (effect)
        {
            case "atkUp": user.StageAtk = Math.Min(4, user.StageAtk + 1); return $"{user.DisplayName}'s attack rose.";
            case "defUp": user.StageDef = Math.Min(4, user.StageDef + 1); return $"{user.DisplayName}'s defense rose.";
            case "spdUp": user.StageSpd = Math.Min(4, user.StageSpd + 1); return $"{user.DisplayName}'s speed rose.";
            case "accDown": foe.StageAcc = Math.Max(-4, foe.StageAcc - 1); return $"{foe.DisplayName}'s accuracy fell.";
            default: return null;
        }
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
        return CalcDamage(self, target, moveId, rng).Damage;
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
}
