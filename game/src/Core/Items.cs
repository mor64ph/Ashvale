using System;
using System.Collections.Generic;
using System.Linq;
using Ashvale.Battle;

namespace Ashvale.Core;

/// <summary>Bag pockets. Order is the order the tabs appear in.</summary>
public enum Pocket { Restore, Orbs, Tonics, Gear, Field, Tms, Salvage }

/// <summary>
/// The item taxonomy: which kinds exist, which effect names each kind may
/// name, and which pocket an item files under.
///
/// The name sets are the validation vocabulary. An item naming an effect that
/// is not here fails <see cref="GameData.Validate"/> rather than sitting in a
/// shop doing nothing, which is how the nine TMs shipped.
/// </summary>
public static class ItemRules
{
    /// <summary>
    /// The one whitelist of item kinds; it used to be an inline expression in
    /// GameData.Validate. A new kind goes here, in <see cref="PocketOf"/>, and
    /// in the switch in GameData.Validate if it names anything.
    /// </summary>
    public static readonly IReadOnlySet<string> Kinds = new HashSet<string>
    {
        "heal", "revive", "capture", "tm", "cure", "pp", "boost", "held", "field", "valuable",
        "tool",
    };

    /// <summary>
    /// Passives a held item may grant. Battle resolution of these lives in the
    /// battle layer; this set is the contract between the two.
    /// </summary>
    public static readonly IReadOnlySet<string> HeldEffects = new HashSet<string>
    {
        "typeBoost",    // heldValue multiplies damage of heldType moves
        "guard",        // heldValue multiplies damage taken
        "speed",        // heldValue multiplies effective speed
        "critUp",       // heldValue is added critical-hit chance
        "pinchHeal",    // restores heldValue of max HP once, when badly hurt
        "ailmentWard",  // blocks the ailments in cures
        "endure",       // survives one killing blow on 1 HP
        "xpBoost",      // heldValue multiplies XP earned
        "cinderBoost",  // heldValue multiplies Cinders won from a Warden
    };

    public static readonly IReadOnlySet<string> FieldEffects = new HashSet<string> { "repel", "lure", "escape" };

    public static readonly IReadOnlySet<string> BoostStats = new HashSet<string> { "atk", "def", "spd", "acc" };

    public static readonly IReadOnlySet<string> AilmentNames =
        new HashSet<string> { "burn", "poison", "paralysis", "sleep", "all" };

    /// <summary>
    /// Accepts both spellings of paralysis. The ported move data says
    /// "paralyze" while the enum and every C# switch say "paralysis", so a
    /// parser that knows only one of them silently drops the condition.
    /// </summary>
    public static Ailment ParseAilment(string name) => name switch
    {
        "burn" => Ailment.Burn,
        "poison" => Ailment.Poison,
        "paralysis" or "paralyze" => Ailment.Paralysis,
        "sleep" => Ailment.Sleep,
        _ => Ailment.None,
    };

    /// <summary>Whether an item's <c>cures</c> list covers a condition.</summary>
    public static bool Covers(ItemDef item, Ailment ailment)
    {
        if (ailment == Ailment.None || item.Cures is not { } list) return false;
        return list.Any(c => c == "all" || ParseAilment(c) == ailment);
    }

    public static Pocket PocketOf(ItemDef item) => item.Kind switch
    {
        "capture" => Pocket.Orbs,
        "boost" => Pocket.Tonics,
        "held" => Pocket.Gear,
        "field" => Pocket.Field,
        "tool" => Pocket.Gear,
        "tm" => Pocket.Tms,
        "valuable" => Pocket.Salvage,
        _ => Pocket.Restore,
    };

    public static string PocketName(Pocket p) => p switch
    {
        Pocket.Restore => "Restore",
        Pocket.Orbs => "Orbs",
        Pocket.Tonics => "Tonics",
        Pocket.Gear => "Gear",
        Pocket.Field => "Field",
        Pocket.Tms => "TMs",
        _ => "Salvage",
    };

    public static readonly Pocket[] AllPockets = (Pocket[])Enum.GetValues(typeof(Pocket));
}

/// <summary>What using an item did, and whether it should be consumed.</summary>
public readonly record struct ItemOutcome(bool Consumed, string Message);

/// <summary>
/// The effect of every usable item, in one place.
///
/// The bag screen and the battle screen both let the player use items, and the
/// legacy build had the two written out twice with quietly different rules —
/// a heal that could overfill in one and not the other. Everything targeted
/// goes through <see cref="UseOn"/>; the caller only supplies the target.
/// </summary>
public static class ItemUse
{
    /// <summary>
    /// Applies a targeted consumable, consuming it from the bag on success.
    /// <paramref name="moveIndex"/> selects the move for single-move PP items.
    /// </summary>
    /// <summary>
    /// Whether <see cref="UseOn"/> would do anything, without doing it.
    ///
    /// A battle has to ask before it spends the player's turn: refusing at the
    /// bag costs a keypress, refusing after the turn is committed costs the
    /// turn. Same rules, same refusal text, one source.
    /// </summary>
    public static ItemOutcome Preview(GameState state, string itemId, Wyldkin target, int moveIndex = -1) =>
        UseOn(state, itemId, target, moveIndex, dryRun: true);

    public static ItemOutcome UseOn(GameState state, string itemId, Wyldkin target, int moveIndex = -1,
                                    bool dryRun = false)
    {
        var item = GameData.GetItem(itemId);
        var who = target.DisplayName;

        switch (item.Kind)
        {
            case "heal":
            {
                if (target.IsFainted) return new(false, $"{who} has fainted — it needs reviving first.");
                var cured = ItemRules.Covers(item, target.Ailment);
                if (target.Hp >= target.MaxHp && !cured)
                    return new(false, $"{who} is already at full health.");

                if (dryRun) return new(true, "");
                var healed = Math.Min((int)item.Power, target.MaxHp - target.Hp);
                target.Hp += healed;
                if (cured) { target.Ailment = Ailment.None; target.SleepTurns = 0; }
                state.TakeItem(itemId);
                return new(true, cured
                    ? $"{who} recovered {healed} HP and shook off its condition."
                    : $"{who} recovered {healed} HP.");
            }

            case "cure":
            {
                if (target.Ailment == Ailment.None) return new(false, $"{who} has nothing to shake off.");
                if (!ItemRules.Covers(item, target.Ailment))
                    return new(false, $"{item.Name} does nothing for that.");
                if (dryRun) return new(true, "");
                target.Ailment = Ailment.None;
                target.SleepTurns = 0;
                state.TakeItem(itemId);
                return new(true, $"{who} shook off its condition.");
            }

            case "revive":
            {
                if (!target.IsFainted) return new(false, $"{who} has not fainted.");
                if (dryRun) return new(true, "");
                target.Hp = Math.Clamp((int)(target.MaxHp * item.Power), 1, target.MaxHp);
                target.Ailment = Ailment.None;
                target.SleepTurns = 0;
                state.TakeItem(itemId);
                return new(true, $"{who} is back on its feet.");
            }

            case "pp":
            {
                var slots = item.AllMoves
                    ? target.Moves
                    : moveIndex >= 0 && moveIndex < target.Moves.Count
                        ? new List<MoveSlot> { target.Moves[moveIndex] }
                        : new List<MoveSlot>();

                if (slots.Count == 0) return new(false, $"{who} has no move to restore.");
                if (slots.All(s => s.Pp >= s.MaxPp))
                    return new(false, item.AllMoves
                        ? $"{who} has every move at full."
                        : $"{slots[0].Def.Name} is already at full.");

                if (dryRun) return new(true, "");
                foreach (var slot in slots)
                    slot.Pp = item.Power <= 0
                        ? slot.MaxPp
                        : Math.Min(slot.MaxPp, slot.Pp + (int)item.Power);

                state.TakeItem(itemId);
                return new(true, item.AllMoves
                    ? $"{who} recovered its moves."
                    : $"{slots[0].Def.Name} recovered its uses.");
            }

            case "boost":
            {
                if (target.IsFainted) return new(false, $"{who} cannot take it.");
                var before = StageOf(target, item.Stat);
                if (before >= 4) return new(false, $"{who} cannot go any higher.");
                if (dryRun) return new(true, "");
                AddStage(target, item.Stat, item.Stages);
                state.TakeItem(itemId);
                return new(true, $"{who}'s {StatLabel(item.Stat)} rose.");
            }
        }

        return new(false, $"{item.Name} cannot be used that way.");
    }

    /// <summary>
    /// Applies an overworld-only item. Escape moves the player's saved
    /// position; the caller is responsible for showing them standing there.
    /// </summary>
    public static ItemOutcome UseField(GameState state, string itemId)
    {
        var item = GameData.GetItem(itemId);
        switch (item.Field)
        {
            case "repel":
                state.LureSteps = 0;
                state.RepelSteps = Math.Max(state.RepelSteps, (int)item.Power);
                state.TakeItem(itemId);
                return new(true, $"Sour ash settles. Wild Wyldkin keep off for {(int)item.Power} steps.");

            case "lure":
                state.RepelSteps = 0;
                state.LureSteps = Math.Max(state.LureSteps, (int)item.Power);
                state.TakeItem(itemId);
                return new(true, $"The stink carries. Something will come, for {(int)item.Power} steps.");

            case "escape":
                if (!state.TravelToHaven()) return new(false, "You have nowhere to go back to yet.");
                state.TakeItem(itemId);
                return new(true, "The line pulls taut, and the basin slides past.");
        }
        return new(false, $"{item.Name} does nothing here.");
    }

    private static int StageOf(Wyldkin w, string? stat) => stat switch
    {
        "atk" => w.StageAtk,
        "def" => w.StageDef,
        "spd" => w.StageSpd,
        _ => w.StageAcc,
    };

    private static void AddStage(Wyldkin w, string? stat, int by)
    {
        by = Math.Max(1, by);
        switch (stat)
        {
            case "atk": w.StageAtk = Math.Min(4, w.StageAtk + by); break;
            case "def": w.StageDef = Math.Min(4, w.StageDef + by); break;
            case "spd": w.StageSpd = Math.Min(4, w.StageSpd + by); break;
            default: w.StageAcc = Math.Min(4, w.StageAcc + by); break;
        }
    }

    private static string StatLabel(string? stat) => stat switch
    {
        "atk" => "Attack",
        "def" => "Defense",
        "spd" => "Speed",
        _ => "aim",
    };
}
