using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Ashvale.Core;

/// <summary>
/// Base stat block. hp/atk/def/spd are the legacy spread, verbatim.
///
/// SpAtk and SpDef do not exist in the legacy data: it had one Atk and one Def
/// and threw every move at them. Both are derived from the species' types,
/// evolution stage and learnset by tools/port_data.js — see deriveSpecialStats
/// there for the rule. Atk and Def are deliberately untouched by that
/// derivation, because the formula fixture pins them.
/// </summary>
public sealed class BaseStats
{
    [JsonPropertyName("hp")] public int Hp { get; set; }
    [JsonPropertyName("atk")] public int Atk { get; set; }
    [JsonPropertyName("def")] public int Def { get; set; }
    [JsonPropertyName("spd")] public int Spd { get; set; }
    [JsonPropertyName("spAtk")] public int SpAtk { get; set; }
    [JsonPropertyName("spDef")] public int SpDef { get; set; }

    /// <summary>The legacy four-stat total, which is what every balance note
    /// in design/ is written against.</summary>
    [JsonIgnore] public int Total => Hp + Atk + Def + Spd;
}

public sealed class LearnsetEntry
{
    [JsonPropertyName("lvl")] public int Level { get; set; }
    [JsonPropertyName("move")] public string Move { get; set; } = "";
}

/// <summary>
/// A Wyldkin species. Design fields (Stage, IsFinal, Resolution) are produced by
/// tools/port_data.js from the evolution graph — see design/00-ART-DIRECTION.md §7.
/// </summary>
public sealed class Species
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("dex")] public int Dex { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("types")] public List<string> Types { get; set; } = new();
    [JsonPropertyName("base")] public BaseStats Base { get; set; } = new();

    /// <summary>Bond difficulty; higher is easier. 0 means uncatchable.</summary>
    [JsonPropertyName("catch")] public int CatchRate { get; set; }

    [JsonPropertyName("xpYield")] public int XpYield { get; set; }
    [JsonPropertyName("learnset")] public List<LearnsetEntry> Learnset { get; set; } = new();

    [JsonPropertyName("evolvesTo")] public string? EvolvesTo { get; set; }
    [JsonPropertyName("evolvesAtLevel")] public int? EvolvesAtLevel { get; set; }
    [JsonPropertyName("evolvesFrom")] public string? EvolvesFrom { get; set; }

    /// <summary>1-based position within its evolution line.</summary>
    [JsonPropertyName("stage")] public int Stage { get; set; }
    [JsonPropertyName("lineLength")] public int LineLength { get; set; }

    /// <summary>True for the last form of a line. Drives the sprite budget.</summary>
    [JsonPropertyName("isFinal")] public bool IsFinal { get; set; }

    /// <summary>Sprite canvas edge in pixels: 32, 64, or 128 (Corium only).</summary>
    [JsonPropertyName("resolution")] public int Resolution { get; set; }

    /// <summary>The legacy shape template. Retained only for traceability; the
    /// overhaul replaces template-driven art entirely.</summary>
    [JsonPropertyName("legacyShape")] public string? LegacyShape { get; set; }

    [JsonPropertyName("dexText")] public string DexText { get; set; } = "";

    [JsonIgnore] public bool CanBeBonded => CatchRate > 0;
    [JsonIgnore] public string PrimaryType => Types.Count > 0 ? Types[0] : "Ash";
}

public enum MoveCategory { Phys, Spec, Status }

public sealed class Move
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("type")] public string Type { get; set; } = "Ash";
    [JsonPropertyName("power")] public int Power { get; set; }
    [JsonPropertyName("acc")] public int Accuracy { get; set; }
    [JsonPropertyName("pp")] public int Pp { get; set; }

    /// <summary>Raw legacy value: "phys" | "spec" | "status".</summary>
    [JsonPropertyName("cat")] public string Cat { get; set; } = "phys";

    /// <summary>Status-move effect: atkUp / defUp / spdUp / accDown.</summary>
    [JsonPropertyName("effect")] public string? Effect { get; set; }

    /// <summary>Raw legacy value: "burn" | "poison" | "paralyze" | "sleep".</summary>
    [JsonPropertyName("ailment")] public string? Ailment { get; set; }

    [JsonPropertyName("ailChance")] public double AilmentChance { get; set; }
    [JsonPropertyName("desc")] public string Desc { get; set; } = "";

    [JsonIgnore]
    public MoveCategory Category => Cat switch
    {
        "spec" => MoveCategory.Spec,
        "status" => MoveCategory.Status,
        _ => MoveCategory.Phys,
    };

    /// <summary>
    /// The condition this move inflicts.
    ///
    /// The legacy key is "paralyze", not "paralysis". Both battle loops used to
    /// spell it the enum's way in their own inline switch, so every Spark move
    /// mapped to None and paralysis could not be inflicted at all — which also
    /// made the 25% skip chance and the turn-order speed halving unreachable.
    /// One mapper here, checked by Boot.VerifyAilments.
    /// </summary>
    [JsonIgnore]
    public Battle.Ailment Inflicts => Ailment switch
    {
        "burn" => Battle.Ailment.Burn,
        "poison" => Battle.Ailment.Poison,
        "paralyze" => Battle.Ailment.Paralysis,
        "sleep" => Battle.Ailment.Sleep,
        _ => Battle.Ailment.None,
    };
}

public sealed class TypeTable
{
    [JsonPropertyName("colors")] public Dictionary<string, string> Colors { get; set; } = new();

    /// <summary>chart[attacker][defender] = multiplier. Absent entries mean 1.0.</summary>
    [JsonPropertyName("chart")] public Dictionary<string, Dictionary<string, double>> Chart { get; set; } = new();

    public double Effectiveness(string attacking, string defending)
    {
        if (Chart.TryGetValue(attacking, out var row) && row.TryGetValue(defending, out var mult))
            return mult;
        return 1.0;
    }

    /// <summary>Combined multiplier against a (possibly dual-typed) defender.</summary>
    public double Effectiveness(string attacking, IEnumerable<string> defendingTypes)
    {
        double total = 1.0;
        foreach (var d in defendingTypes) total *= Effectiveness(attacking, d);
        return total;
    }
}

public sealed class ItemDef
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";

    /// <summary>One of <see cref="Items.Kinds"/>.</summary>
    [JsonPropertyName("kind")] public string Kind { get; set; } = "heal";

    /// <summary>
    /// HP restored (heal), fraction of max HP (revive), PP restored with 0
    /// meaning "all" (pp), or steps of effect (field).
    /// </summary>
    [JsonPropertyName("power")] public double Power { get; set; }

    /// <summary>Multiplier applied to the bond formula (capture items).</summary>
    [JsonPropertyName("bonus")] public double Bonus { get; set; }

    /// <summary>
    /// The move a "tm" item teaches. The nine TMs were in the ported data from
    /// the start but unreachable: nothing modelled this field, so the items
    /// existed, cost Cinders and did nothing.
    /// </summary>
    [JsonPropertyName("move")] public string? Move { get; set; }

    /// <summary>
    /// The ailments this item answers for: removed by a "cure", blocked by an
    /// "ailmentWard" held item. <c>["all"]</c> covers every one.
    /// </summary>
    [JsonPropertyName("cures")] public List<string>? Cures { get; set; }

    /// <summary>Stat a "boost" item raises: atk / def / spd / acc.</summary>
    [JsonPropertyName("stat")] public string? Stat { get; set; }

    /// <summary>Stat stages a "boost" item adds.</summary>
    [JsonPropertyName("stages")] public int Stages { get; set; }

    /// <summary>"pp" items: restore every move rather than one chosen move.</summary>
    [JsonPropertyName("allMoves")] public bool AllMoves { get; set; }

    /// <summary>Passive granted while carried. One of <see cref="Items.HeldEffects"/>.</summary>
    [JsonPropertyName("held")] public string? Held { get; set; }

    /// <summary>The type a "typeBoost" held item strengthens.</summary>
    [JsonPropertyName("heldType")] public string? HeldType { get; set; }

    /// <summary>Magnitude of the held passive; read against its own effect.</summary>
    [JsonPropertyName("heldValue")] public double HeldValue { get; set; }

    /// <summary>Overworld behaviour of a "field" item: repel / lure / escape.</summary>
    [JsonPropertyName("field")] public string? Field { get; set; }

    [JsonPropertyName("price")] public int Price { get; set; }

    /// <summary>
    /// What one would fetch. 0 means it cannot be sold. Nothing buys items
    /// back today — a sell price lets the player mint Cinders out of quest
    /// rewards, and Act 1's economy is deliberately tight — so this is
    /// authored value waiting on a merchant, guarded by the sell-under-buy
    /// check in <see cref="GameData.Validate"/>.
    /// </summary>
    [JsonPropertyName("sell")] public int Sell { get; set; }

    [JsonPropertyName("desc")] public string Desc { get; set; } = "";

    /// <summary>Rod strength, for "tool" items. Higher tiers hook rarer water species.</summary>
    [JsonPropertyName("rodTier")] public int RodTier { get; set; }

    /// <summary>Lets its owner cross water tiles on foot.</summary>
    [JsonPropertyName("surf")] public bool Surf { get; set; }

    [JsonIgnore] public bool IsTm => Kind == "tm";
    [JsonIgnore] public bool IsHeld => Kind == "held";

    /// <summary>Usable from the overworld menu, as opposed to only in battle.</summary>
    [JsonIgnore]
    public bool UsableOutsideBattle => Kind is "heal" or "revive" or "tm" or "cure" or "pp" or "field";
}

/// <summary>A merchant's stock list. Prices come from the items themselves.</summary>
public sealed class ShopDef
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("stock")] public List<string> Stock { get; set; } = new();
}

/// <summary>
/// res://data/supply.json — the hand-authored half of the item tables.
///
/// items.json and shops.json are generated by tools/port_data.js and rewritten
/// on every re-port, so new items and the shop rows that sell them live here
/// and are merged in <see cref="GameData.Load"/>.
/// </summary>
public sealed class SupplyTable
{
    [JsonPropertyName("items")] public Dictionary<string, ItemDef> Items { get; set; } = new();

    /// <summary>Extra rows appended to an existing shop's stock, by shop id.</summary>
    [JsonPropertyName("stock")] public Dictionary<string, List<string>> Stock { get; set; } = new();
}

/// <summary>
/// A quest step condition, ported from the legacy live done() closures into a
/// declarative form. See tools/port_data.js parseCondition().
/// </summary>
public sealed class QuestCondition
{
    /// <summary>"flag" | "caughtAnyOf" | "caughtAnyOfType" | "caughtTypeVariety".</summary>
    [JsonPropertyName("kind")] public string Kind { get; set; } = "flag";

    [JsonPropertyName("flag")] public string? Flag { get; set; }
    [JsonPropertyName("species")] public List<string>? SpeciesIds { get; set; }
    [JsonPropertyName("type")] public string? Type { get; set; }
    [JsonPropertyName("count")] public int Count { get; set; }
}

public sealed class QuestStep
{
    [JsonPropertyName("text")] public string Text { get; set; } = "";
    [JsonPropertyName("condition")] public QuestCondition Condition { get; set; } = new();
}

public sealed class QuestReward
{
    [JsonPropertyName("item")] public string? Item { get; set; }
    [JsonPropertyName("count")] public int Count { get; set; }
    [JsonPropertyName("cinders")] public int Cinders { get; set; }
}

public sealed class Quest
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";

    /// <summary>"main" (auto-tracked) or "side" (accepted and turned in).</summary>
    [JsonPropertyName("type")] public string Type { get; set; } = "side";

    [JsonPropertyName("title")] public string Title { get; set; } = "";
    [JsonPropertyName("giver")] public string Giver { get; set; } = "";
    [JsonPropertyName("desc")] public string Desc { get; set; } = "";
    [JsonPropertyName("startFlag")] public string? StartFlag { get; set; }
    [JsonPropertyName("doneFlag")] public string? DoneFlag { get; set; }
    [JsonPropertyName("reward")] public QuestReward? Reward { get; set; }
    [JsonPropertyName("steps")] public List<QuestStep> Steps { get; set; } = new();

    [JsonIgnore] public bool IsMain => Type == "main";
}
