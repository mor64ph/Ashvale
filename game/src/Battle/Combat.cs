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
    /// What every hit the game plays is scaled by, on top of the legacy figure.
    ///
    /// Legacy pace leaves a neutral STAB hit killing in about 2.7, which sounds
    /// fine until the multipliers land on top of it: a x2 type match alone
    /// takes it to 1.35 and a crit to 1.8, so any super-effective hit is a
    /// one-shot and there is no turn in which to answer it. 19.7% of
    /// level-parity battles ended on turn one and 62.6% inside two.
    ///
    /// Damping here rather than in <see cref="CalcDamage"/> or in the HP
    /// formula is what keeps the legacy fixture meaningful: the pinned
    /// functions still return exactly what the JS returned, and this is one
    /// named, measured divergence on the live path — the same arrangement the
    /// physical/special split already uses.
    /// </summary>
    public const double PaceScale = 0.75;

    /// <summary>Applies <see cref="PaceScale"/>. A hit that landed still lands:
    /// the floor of 1 is kept so nothing becomes a no-op, and a zero from a type
    /// immunity stays zero.</summary>
    private static DamageResult Pace(DamageResult r) =>
        r.Damage <= 0 ? r : r with { Damage = Math.Max(1, (int)Math.Floor(r.Damage * PaceScale)) };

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

        DamageResult result;
        if (move.Category == MoveCategory.Spec)
        {
            result = move.Power <= 0
                ? new DamageResult(0, 1.0, false, 1.0)
                : Resolve(attacker, defender, move, attacker.EffectiveSpAtk, defender.EffectiveSpDef, rng);
        }
        else
        {
            result = CalcDamage(attacker, defender, moveId, rng);
            if (attacker.Ailment == Ailment.Burn && move.Category == MoveCategory.Phys && result.Damage > 0)
                result = result with { Damage = Math.Max(1, (int)Math.Floor(result.Damage * 0.5)) };
        }

        return Pace(ApplyHeld(attacker, defender, move, result));
    }

    /// <summary>
    /// A held plate on the attacker and a held brace on the defender, applied
    /// to a finished damage figure.
    ///
    /// Outside <see cref="Resolve"/> because the legacy formula is pinned by a
    /// fixture that cannot express a carried item, and because both sides of
    /// the trade have to be visible at one call site to keep them from being
    /// applied twice.
    /// </summary>
    private static DamageResult ApplyHeld(Wyldkin attacker, Wyldkin defender, Move move, DamageResult r)
    {
        if (r.Damage <= 0) return r;
        var scale = Held.AttackMultiplier(attacker, move) * Held.DefenceMultiplier(defender);
        return scale == 1.0 ? r : r with { Damage = Math.Max(1, (int)Math.Floor(r.Damage * scale)) };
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
        var crit = rng.NextDouble() < Held.CritChance(attacker);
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

    /// <summary>Speed as turn order sees it: paralysis halves it, a greave
    /// lifts it.</summary>
    public static double TurnSpeed(Wyldkin w) =>
        w.EffectiveSpd * (w.Ailment == Ailment.Paralysis ? 0.5 : 1.0) * Held.SpeedMultiplier(w);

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
        if (Held.Wards(target, ailment)) return false;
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
        if (Held.Wards(foe, move.Inflicts))
            return $"{foe.DisplayName}'s {Held.NameOf(foe)} turned it aside.";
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
    /// A foe AI score for a move: damaging moves by expected damage, status
    /// moves by what they would actually achieve.
    ///
    /// The legacy heuristic scored every status move a flat 6.0, which any
    /// damaging move beats outright from about level 10 — across 583,649
    /// choices the AI picked Lull exactly zero times, and re-cast Toxin onto an
    /// already-poisoned target in 84% of the openings it had. Both halves of
    /// that are scored here instead: a condition that cannot land is worth
    /// nothing, and one that can is worth a share of the turn it buys.
    /// </summary>
    public static double ScoreMove(Wyldkin self, Wyldkin target, string moveId, IRandom rng)
    {
        var move = GameData.GetMove(moveId);
        if (move.Power > 0) return CalcDamageSplit(self, target, moveId, rng).Damage;
        return StatusWorth(self, target, move) * BestDamage(self, target);
    }

    /// <summary>
    /// What a status move is worth, as a fraction of a turn spent attacking.
    /// Scaling against the user's own best hit rather than a constant is what
    /// keeps it from going dead the moment damage outgrows a flat number.
    /// </summary>
    private static double StatusWorth(Wyldkin self, Wyldkin target, Move move)
    {
        switch (move.Effect)
        {
            case "atkUp": return self.StageAtk >= 2 ? 0.0 : 0.9;
            case "defUp": return self.StageDef >= 2 ? 0.0 : 0.7;
            case "spdUp": return self.StageSpd >= 2 ? 0.0 : 0.7;
            case "accDown": return target.StageAcc <= -2 ? 0.0 : 0.6;
        }

        if (move.Inflicts == Ailment.None) return 0.0;
        if (target.Ailment != Ailment.None || Held.Wards(target, move.Inflicts)) return 0.0;

        // Sleep and paralysis take turns away outright; the chip conditions
        // only pay off over a fight long enough to collect them.
        return move.Inflicts switch
        {
            Ailment.Sleep => 1.4,
            Ailment.Paralysis => 1.1,
            _ => 0.8,
        };
    }

    /// <summary>
    /// The best damage this Wyldkin could do to the target right now, at the
    /// average roll. Takes no <see cref="IRandom"/> on purpose: it is called
    /// from inside the scoring loop, and drawing here would change how much
    /// randomness a battle consumes per turn.
    /// </summary>
    private static double BestDamage(Wyldkin self, Wyldkin target)
    {
        var best = 0.0;
        foreach (var slot in self.Moves)
        {
            if (!slot.Usable || slot.Def.Power <= 0) continue;
            var dmg = CalcDamageSplit(self, target, slot.MoveId, new FixedRandom(0.5)).Damage;
            if (dmg > best) best = dmg;
        }
        // A Wyldkin with nothing but status moves still has to pick one.
        return best > 0 ? best : 6.0;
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
        Wyldkin foe, IReadOnlyList<Wyldkin> targets, IRandom rng,
        IReadOnlyList<int>? committed = null)
    {
        // With one target in front of it the AI scores exactly the moves
        // ChooseFoeMove would, in the same order, so every single battle in the
        // game draws identically from the RNG and plays out unchanged.
        var choosing = targets.Count > 1;

        string? best = null;
        var bestTarget = 0;
        var bestScore = double.NegativeInfinity;
        for (var t = 0; t < targets.Count; t++)
            foreach (var slot in foe.Moves)
            {
                if (!slot.Usable) continue;
                var score = choosing
                    ? Focus(Expected(foe, targets[t], slot.MoveId), targets[t],
                            committed is null ? 0 : committed[t])
                    : ScoreMove(foe, targets[t], slot.MoveId, rng);
                if (score > bestScore) { bestScore = score; best = slot.MoveId; bestTarget = t; }
            }
        return (best, bestTarget);
    }

    /// <summary>
    /// A move's worth with no roll in it at all: mid spread, no crit.
    ///
    /// <see cref="ScoreMove"/> rolls crit and spread live, so the same position
    /// scores differently every time it is asked. Against one target that only
    /// costs the AI about 2% of its damage in bad move picks. Against two it is
    /// ruinous: a 1.5x crit roll on the healthy target outweighs any honest
    /// reason to finish the hurt one, so the pair re-picked who to kill every
    /// turn — P0, P1, P0, P1 — and spread its damage over two creatures while
    /// the player put all of its into one. Forcing the choice through an
    /// expectation is what makes it hold still from one turn to the next.
    /// </summary>
    private static double Expected(Wyldkin self, Wyldkin target, string moveId)
    {
        var move = GameData.GetMove(moveId);
        return move.Power > 0
            ? CalcDamageSplit(self, target, moveId, new FixedRandom(0.5)).Damage
            : StatusWorth(self, target, move) * BestDamage(self, target);
    }

    /// <summary>Extra weight for a target a partner is already hitting this turn.</summary>
    private const double PartnerBonus = 1.3;

    /// <summary>Extra weight for a target already hurt, at its most wounded.</summary>
    private const double WoundedBonus = 0.6;

    /// <summary>Weight for a hit that finishes the target outright.</summary>
    private const double KillBonus = 2.0;

    /// <summary>
    /// What a hit on this target is worth, given what the rest of the turn is
    /// already doing to it and how much of it is left.
    ///
    /// Two foes scoring independently pick their target off a live damage roll,
    /// so in a symmetric 2v2 they concentrated inside a turn and then moved on
    /// to the other target the next one — hitting P0, P1, P0, P1 while the
    /// player hit F0 every turn. Both sides dealt the same damage per hit and
    /// the player won 77% of the time, purely because its damage all landed on
    /// one creature and the foes' was spread over two. Weighting a wounded
    /// target is what makes the choice persist across turns; the partner bonus
    /// only ever coordinated within one.
    ///
    /// Capping at the HP left is the other half: a killing blow is worth what
    /// it kills, not what it rolls, so the pair stops spending its biggest hit
    /// on overkill a partner has already covered.
    /// </summary>
    private static double Focus(double score, Wyldkin target, int pending)
    {
        // Overkill is deliberately not avoided. The turn loop already moves an
        // attack off a target that actually died, and it does that on the
        // outcome rather than on an estimate — so steering away from a target a
        // partner is merely *expected* to finish gives up a guaranteed kill
        // whenever that partner misses or rolls low, and gains nothing when it
        // does not. Measured: predicting overkill cost the pair 8 points of win
        // rate against a player that simply aimed everything at one target and
        // let the engine redirect.
        var left = Math.Max(1, target.Hp - pending);
        var worth = pending > 0 ? score * PartnerBonus : score;

        return score >= left
            ? worth * KillBonus
            : worth * (1.0 + WoundedBonus * (1.0 - left / (double)target.MaxHp));
    }
}
