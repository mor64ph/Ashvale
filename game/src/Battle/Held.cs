using System;
using Ashvale.Core;

namespace Ashvale.Battle;

/// <summary>
/// What a carried item actually does in a fight.
///
/// The seventeen held items shipped buyable, equippable and inert: the data,
/// the give/take UI and <see cref="Wyldkin.HeldEffect"/> all existed, and
/// nothing in the battle layer ever read any of it. Every effect named in
/// <see cref="ItemRules.HeldEffects"/> is resolved here and nowhere else, so
/// a new one fails loudly at <c>Boot.VerifyHeld</c> instead of quietly doing
/// nothing.
///
/// The two one-shot effects — <c>endure</c> and <c>pinchHeal</c> — spend the
/// item. They read as single-use in their own descriptions, and a free
/// permanent save-from-death would be worth more than every other item in the
/// shop put together.
/// </summary>
public static class Held
{
    /// <summary>The item's own number, or 0 when it grants something else.</summary>
    private static double Value(Wyldkin w, string effect) =>
        w.HeldEffect == effect ? w.HeldItem!.HeldValue : 0.0;

    public static bool Has(Wyldkin w, string effect) => w.HeldEffect == effect;

    /// <summary>Damage dealt, scaled by a plate matching the move's type.</summary>
    public static double AttackMultiplier(Wyldkin attacker, Move move) =>
        Has(attacker, "typeBoost") && attacker.HeldItem!.HeldType == move.Type
            ? attacker.HeldItem.HeldValue
            : 1.0;

    /// <summary>Damage taken, scaled by the defender's brace.</summary>
    public static double DefenceMultiplier(Wyldkin defender) =>
        Has(defender, "guard") ? defender.HeldItem!.HeldValue : 1.0;

    /// <summary>Crit chance including the holder's edge. Added, not multiplied:
    /// 12% of a 6.25% base would be invisible.</summary>
    public static double CritChance(Wyldkin attacker) =>
        Combat.CritChance + Value(attacker, "critUp");

    public static double SpeedMultiplier(Wyldkin w) =>
        Has(w, "speed") ? w.HeldItem!.HeldValue : 1.0;

    public static double XpMultiplier(Wyldkin w) =>
        Has(w, "xpBoost") ? w.HeldItem!.HeldValue : 1.0;

    public static double CinderMultiplier(Wyldkin w) =>
        Has(w, "cinderBoost") ? w.HeldItem!.HeldValue : 1.0;

    /// <summary>Whether a charm turns this condition aside before it lands.</summary>
    public static bool Wards(Wyldkin w, Ailment ailment) =>
        Has(w, "ailmentWard") && ItemRules.Covers(w.HeldItem!, ailment);

    /// <summary>
    /// Damage after the holder's charm clings on at 1 HP. Returns the amount to
    /// actually subtract; <paramref name="held"/> is true when the item saved
    /// them and has been spent.
    ///
    /// Requires more than 1 HP: at exactly 1 the item would absorb every hit
    /// forever rather than one killing blow.
    /// </summary>
    public static int Endure(Wyldkin target, int damage, out bool held)
    {
        held = false;
        if (damage < target.Hp || target.Hp <= 1 || !Has(target, "endure")) return damage;
        held = true;
        Consume(target);
        return target.Hp - 1;
    }

    /// <summary>
    /// The holder's second wind, once, when a quarter or less is left. Returns
    /// the HP restored, or 0 when nothing happened.
    /// </summary>
    public static int PinchHeal(Wyldkin w)
    {
        if (w.IsFainted || !Has(w, "pinchHeal") || w.Hp > w.MaxHp / 4) return 0;
        var healed = Math.Min(w.MaxHp - w.Hp, Math.Max(1, (int)(w.MaxHp * w.HeldItem!.HeldValue)));
        if (healed <= 0) return 0;
        w.Hp += healed;
        Consume(w);
        return healed;
    }

    /// <summary>The item's name, read before <see cref="Consume"/> clears it.</summary>
    public static string NameOf(Wyldkin w) => w.HeldItem?.Name ?? "charm";

    private static void Consume(Wyldkin w) => w.HeldItemId = null;
}
