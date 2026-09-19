using System;
using System.Collections.Generic;
using System.Linq;
using Ashvale.Core;

namespace Ashvale.Battle;

/// <summary>What a trainer spent, and what to print for it.</summary>
public readonly record struct FoeItemUse(string ItemId, string Name, string Message);

/// <summary>
/// A trainer's own supply of restoratives, and the rule for spending it.
///
/// This is the half of a Gen 3/4 gym leader that Ashvale never had. A roadside
/// trainer and an Elder ran on identical numbers, so an Elder was a route
/// trainer with better stats and the fight was over in the same three turns.
/// What actually lengthens a boss fight in Gen 3/4 is the leader burning Hyper
/// Potions on a hurt ace: the player has to out-damage the healing rather than
/// chip, and the fight ends when the bag runs dry, not when the numbers do.
///
/// Three deliberate limits, all of them the Gen 3/4 shape:
///
///  * <b>Authored and finite.</b> The stock is whatever the beat wrote down.
///    Running it dry is how the player wins the attrition, so an infinite bag
///    would be a flat stat buff instead of a fight.
///  * <b>It costs the turn.</b> <see cref="BattleScene"/> spends the holder's
///    action on it, exactly as the player's bag spends theirs. That is what
///    makes it a trade the player can play around rather than free HP.
///  * <b>Trainers only.</b> A wild Wyldkin carries no bag; the scene refuses
///    the whole path on <see cref="BattleSetup.IsWild"/>, and a bag nobody
///    stocked answers <c>null</c> without looking at anything.
///
/// The effect of an item is NOT reimplemented here. Everything goes through
/// <see cref="ItemUse"/> — the same function the player's bag screen and the
/// player's in-battle bag call — because this project's signature defect is a
/// second copy of a rule that quietly disagrees with the first. The private
/// <see cref="GameState"/> below exists only to be the inventory that
/// <see cref="ItemUse"/> takes from: nothing else on it is ever read, and
/// holding one is what lets the trainer's stock be consumed by exactly the
/// code that consumes the player's.
/// </summary>
public sealed class FoeBag
{
    /// <summary>
    /// How hurt the active has to be before a trainer reaches for the bag.
    ///
    /// Half, which is where Gen 3/4's trainer AI sits. Lower and the ace dies
    /// holding two unspent potions; higher and it tops itself up off a scratch
    /// and hands the player free turns.
    /// </summary>
    public const double HealBelow = 0.5;

    /// <summary>
    /// Kinds the bag will carry. Restoratives only: a trainer throwing an orb
    /// or equipping a plate mid-fight is not a thing Gen 3/4 does, and every
    /// other kind would need a trigger of its own to mean anything.
    /// </summary>
    private static readonly string[] Carriable = { "heal", "cure" };

    /// <summary>The trainer's inventory, and nothing else. See the class note.</summary>
    private readonly GameState _pack = new();

    /// <summary>How many items have actually been spent out of this bag.</summary>
    public int Spent { get; private set; }

    /// <summary>How many are left across every kind.</summary>
    public int Remaining => _pack.Bag.Values.Sum();

    public bool IsEmpty => Remaining == 0;

    /// <summary>
    /// Stock, by item id. Written as an object initialiser at the call site:
    /// <c>FoeItems = new FoeBag { ["grandsalve"] = 2 }</c>.
    ///
    /// Throws rather than ignoring an id it cannot use. An authored bag that
    /// silently carries nothing is the exact failure this feature exists to
    /// avoid repeating — seventeen held items and nine TMs shipped that way.
    /// </summary>
    public int this[string itemId]
    {
        get => _pack.ItemCount(itemId);
        set
        {
            if (!GameData.Items.TryGetValue(itemId, out var def))
                throw new ArgumentException($"foe bag: no item '{itemId}'", nameof(itemId));
            if (!Carriable.Contains(def.Kind))
                throw new ArgumentException(
                    $"foe bag: '{itemId}' is a '{def.Kind}', which a trainer cannot spend in a fight " +
                    $"(carriable: {string.Join(", ", Carriable)})", nameof(itemId));
            if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));

            _pack.Bag.Remove(itemId);
            if (value > 0) _pack.Bag[itemId] = value;
        }
    }

    /// <summary>Every id currently stocked, for a report or a check.</summary>
    public IEnumerable<string> Stock => _pack.Bag.Keys;

    /// <summary>
    /// What the trainer would reach for, or null for "attack instead".
    ///
    /// Draws no randomness at all, on purpose. A bag nobody stocked returns on
    /// the first line, so every battle in the game that has no bag consumes the
    /// RNG in exactly the order it did before this existed — which is what
    /// keeps the measured turn-length distribution where it was.
    /// </summary>
    public string? Choose(Wyldkin? active)
    {
        if (IsEmpty || active is not { IsFainted: false }) return null;
        if (active.Hp > active.MaxHp * HealBelow) return null;

        // Preview is the same refusal the player's bag gets, from the same
        // function, so an item that would do nothing is never spent.
        return _pack.Bag.Keys
            .Where(id => ItemUse.Preview(_pack, id, active).Consumed)
            .OrderByDescending(id => Worth(id, active))
            .ThenBy(id => GameData.GetItem(id).Power)   // the smaller of two equal cures
            .ThenBy(id => id, StringComparer.Ordinal)   // and a stable order regardless
            .FirstOrDefault();
    }

    /// <summary>
    /// HP this item would actually put back, plus a turn's worth for shaking
    /// off a condition. Capped at the hole in the holder, so a Full Salve and a
    /// Grand Salve are indistinguishable on a 200 HP wound and the tie-break
    /// above spends the smaller one.
    /// </summary>
    private static double Worth(string itemId, Wyldkin active)
    {
        var def = GameData.GetItem(itemId);
        var healed = def.Kind == "heal" ? Math.Min(def.Power, active.MaxHp - active.Hp) : 0.0;
        var cured = ItemRules.Covers(def, active.Ailment) ? active.MaxHp * 0.25 : 0.0;
        return healed + cured;
    }

    /// <summary>
    /// Spends one item on <paramref name="active"/>, or returns null when the
    /// trainer would rather attack. The effect and the message both come from
    /// <see cref="ItemUse"/>.
    /// </summary>
    public FoeItemUse? Use(Wyldkin? active)
    {
        if (Choose(active) is not { } id) return null;
        var name = GameData.GetItem(id).Name;
        var outcome = ItemUse.UseOn(_pack, id, active!);
        if (!outcome.Consumed) return null;
        Spent++;
        return new FoeItemUse(id, name, outcome.Message);
    }
}
