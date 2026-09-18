using System;
using System.Collections.Generic;
using Ashvale.Core;

namespace Ashvale.Battle;

/// <summary>A move slot on an instance, with its own PP pool.</summary>
public sealed class MoveSlot
{
    public string MoveId { get; init; } = "";
    public int Pp { get; set; }
    public int MaxPp { get; init; }

    public Move Def => GameData.GetMove(MoveId);
    public bool Usable => Pp > 0;
}

/// <summary>Status conditions. Matches the legacy ailment strings.</summary>
public enum Ailment { None, Burn, Poison, Paralysis, Sleep }

/// <summary>
/// A live Wyldkin: a species plus level, stats, moves, HP and battle state.
///
/// Stat formulas are ported verbatim from legacy js/game/wyldkin.js so that
/// levelling curves and damage numbers stay identical to the build that was
/// actually playtested. Do not "improve" these without retuning encounters.
/// </summary>
public sealed class Wyldkin
{
    public string SpeciesId { get; private set; } = "";
    public int Level { get; private set; }
    public int Hp { get; set; }
    public int MaxHp { get; private set; }
    public int Xp { get; private set; }
    public string? Nickname { get; set; }

    public int Atk { get; private set; }
    public int Def { get; private set; }
    public int Spd { get; private set; }
    public int SpAtk { get; private set; }
    public int SpDef { get; private set; }

    public List<MoveSlot> Moves { get; } = new();
    public Ailment Ailment { get; set; } = Ailment.None;

    /// <summary>The one item this Wyldkin carries, or null. Never consumed by healing.</summary>
    public string? HeldItemId { get; set; }

    /// <summary>Sleep counter in turns; 0 when awake.</summary>
    public int SleepTurns { get; set; }

    // Battle-only stat stages, cleared on switch-out / battle end.
    public int StageAtk, StageDef, StageSpd, StageAcc;

    public Species Species => GameData.GetSpecies(SpeciesId);
    public string DisplayName => Nickname ?? Species.Name;
    public bool IsFainted => Hp <= 0;

    /// <summary>The held item's definition, or null when it holds nothing.</summary>
    public ItemDef? HeldItem =>
        HeldItemId is { } id && GameData.Items.TryGetValue(id, out var def) ? def : null;

    /// <summary>The passive a held item grants, e.g. "typeBoost". Null when none.</summary>
    public string? HeldEffect => HeldItem?.Held;

    // ---- formulas (legacy-verbatim) -------------------------------------

    /// <summary>Total XP required to be at level <paramref name="level"/>.</summary>
    public static int XpForLevel(int level) => level * level * level;

    public static int StatAt(int baseStat, int level) => baseStat * 2 * level / 100 + 5;

    public static int MaxHpAt(int baseHp, int level) => baseHp * 2 * level / 100 + level + 10;

    /// <summary>Stat-stage multiplier, clamped to +/-4. Legacy _stageMult.</summary>
    public static double StageMultiplier(int stage)
    {
        stage = Math.Clamp(stage, -4, 4);
        return stage >= 0 ? (2.0 + stage) / 2.0 : 2.0 / (2.0 - stage);
    }

    public double EffectiveAtk => Atk * StageMultiplier(StageAtk);
    public double EffectiveDef => Math.Max(1.0, Def * StageMultiplier(StageDef));
    public double EffectiveSpd => Spd * StageMultiplier(StageSpd);

    // The special halves share the physical stages on purpose. The four status
    // moves in the data raise atk/def/spd and lower acc; giving the special
    // stats their own stages would leave a special attacker with nothing that
    // atkUp does for it, which is a dead move rather than a design.
    public double EffectiveSpAtk => SpAtk * StageMultiplier(StageAtk);
    public double EffectiveSpDef => Math.Max(1.0, SpDef * StageMultiplier(StageDef));

    /// <summary>XP awarded for defeating this Wyldkin. Legacy xpReward.</summary>
    public int XpReward => Math.Max(1, Species.XpYield * Level / 7);

    // ---- construction ---------------------------------------------------

    public static Wyldkin Create(string speciesId, int level, IRandom? rng = null)
    {
        var species = GameData.GetSpecies(speciesId);
        var w = new Wyldkin { SpeciesId = speciesId };
        w.Level = Math.Max(1, level);
        w.Xp = XpForLevel(w.Level);
        w.RecalcStats();
        w.Hp = w.MaxHp;
        w.LearnMovesUpTo(w.Level);
        return w;
    }

    public void RecalcStats()
    {
        var b = Species.Base;
        MaxHp = MaxHpAt(b.Hp, Level);
        Atk = StatAt(b.Atk, Level);
        Def = StatAt(b.Def, Level);
        Spd = StatAt(b.Spd, Level);
        SpAtk = StatAt(b.SpAtk, Level);
        SpDef = StatAt(b.SpDef, Level);
        if (Hp > MaxHp) Hp = MaxHp;
    }

    /// <summary>
    /// Fills the move list with the last four moves learnable at or below
    /// <paramref name="level"/>, matching legacy movesForLevel.
    /// </summary>
    public void LearnMovesUpTo(int level)
    {
        Moves.Clear();
        var eligible = new List<string>();
        foreach (var entry in Species.Learnset)
            if (entry.Level <= level && !eligible.Contains(entry.Move))
                eligible.Add(entry.Move);

        var start = Math.Max(0, eligible.Count - 4);
        for (var i = start; i < eligible.Count; i++)
        {
            var pp = GameData.GetMove(eligible[i]).Pp;
            Moves.Add(new MoveSlot { MoveId = eligible[i], Pp = pp, MaxPp = pp });
        }
    }

    /// <summary>
    /// Learns whatever the learnset grants at exactly this level, pushing out
    /// the oldest slot when all four are full. Legacy gainXp.
    ///
    /// Deliberately not <see cref="LearnMovesUpTo"/>, which rebuilds the whole
    /// list from the learnset at full PP. Calling that on every level-up threw
    /// away TM-taught moves — the only build customisation the game has, at
    /// 180-420 cinders each — and refilled every PP pool, so PP attrition did
    /// not exist. <see cref="EvolveInto"/> already avoided this; level-up did not.
    /// </summary>
    public List<string> LearnMovesAt(int level)
    {
        var learned = new List<string>();
        foreach (var entry in Species.Learnset)
        {
            if (entry.Level != level || Moves.Exists(m => m.MoveId == entry.Move)) continue;
            var pp = GameData.GetMove(entry.Move).Pp;
            if (Moves.Count >= 4) Moves.RemoveAt(0);
            Moves.Add(new MoveSlot { MoveId = entry.Move, Pp = pp, MaxPp = pp });
            learned.Add(entry.Move);
        }
        return learned;
    }

    public void ResetBattleStages()
    {
        StageAtk = StageDef = StageSpd = StageAcc = 0;
    }

    public void HealFull()
    {
        Hp = MaxHp;
        Ailment = Ailment.None;
        SleepTurns = 0;
        foreach (var m in Moves) m.Pp = m.MaxPp;
    }

    /// <summary>
    /// Grants XP and returns every level gained, so the caller can sequence
    /// "grew to level N" messages and evolution checks in order.
    /// </summary>
    public List<int> GainXp(int amount)
    {
        var gained = new List<int>();
        Xp += Math.Max(0, amount);
        while (Level < 100 && Xp >= XpForLevel(Level + 1))
        {
            Level++;
            gained.Add(Level);
            var beforeMax = MaxHp;
            RecalcStats();
            Hp += MaxHp - beforeMax;   // level-ups raise current HP by the delta
            LearnMovesAt(Level);
        }
        return gained;
    }

    /// <summary>Total accumulated XP, for saving.</summary>
    public int XpSnapshot => Xp;

    /// <summary>
    /// Restores saved progress onto a freshly created instance. Kept separate
    /// from Create() so the normal construction path cannot be handed an
    /// inconsistent HP/XP pair by accident.
    /// </summary>
    public void RestoreProgress(int xp, int hp, Ailment ailment, string? nickname, string? heldItemId = null)
    {
        HeldItemId = heldItemId;
        Xp = Math.Max(xp, XpForLevel(Level));
        RecalcStats();
        Hp = Math.Clamp(hp, 0, MaxHp);
        Ailment = ailment;
        SleepTurns = ailment == Ailment.Sleep ? 2 : 0;
        Nickname = nickname;
    }

    /// <summary>Progress toward the next level, 0..1.</summary>
    public double XpProgress()
    {
        if (Level >= 100) return 1.0;
        var floorXp = XpForLevel(Level);
        var ceilXp = XpForLevel(Level + 1);
        if (ceilXp <= floorXp) return 1.0;
        return Math.Clamp((Xp - floorXp) / (double)(ceilXp - floorXp), 0.0, 1.0);
    }

    /// <summary>
    /// Becomes the next form, keeping level, XP, nickname and move slots with
    /// their current PP. Stats are recalculated on the new base stats and
    /// current HP rises by the MaxHp delta, so evolving never heals or hurts.
    ///
    /// Existing moves are deliberately kept rather than re-derived from the new
    /// learnset: re-deriving would silently restore PP and could swap out a move
    /// the player chose to keep.
    /// </summary>
    public void EvolveInto(string speciesId)
    {
        if (!GameData.Species.ContainsKey(speciesId))
            throw new KeyNotFoundException($"cannot evolve into unknown species '{speciesId}'");

        SpeciesId = speciesId;
        var beforeMax = MaxHp;
        RecalcStats();
        Hp = Math.Clamp(Hp + (MaxHp - beforeMax), 1, MaxHp);
    }

    /// <summary>The species this evolves into at the current level, if any.</summary>
    public string? PendingEvolution()
    {
        var sp = Species;
        if (sp.EvolvesTo is null || sp.EvolvesAtLevel is null) return null;
        return Level >= sp.EvolvesAtLevel.Value ? sp.EvolvesTo : null;
    }
}
