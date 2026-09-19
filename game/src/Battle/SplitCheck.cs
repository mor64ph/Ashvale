using System;
using System.Collections.Generic;
using Godot;
using Ashvale.Core;

namespace Ashvale.Battle;

/// <summary>
/// Verifies the physical/special split, which FormulaCheck deliberately cannot.
///
/// FormulaCheck pins <see cref="Combat.CalcDamage"/> to the legacy JS and must
/// keep doing so, so it can say nothing about the path the game now actually
/// runs. Three things need proving instead:
///
///   1. The split did not retune the physical half. For every phys and status
///      move, the split path must return exactly what legacy returns. (The
///      burn penalty also lives on that path, and FormulaCheck pins it; the
///      probes here are unburned so the two checks do not overlap.)
///   2. The split is not decorative. Special moves must really be driven by
///      SpAtk/SpDef — recomputed here from the legacy formula independently of
///      <see cref="Combat"/>, so a wrong operand cannot agree with itself — and
///      must visibly diverge from legacy across the roster. This project has
///      shipped a "battle animations" setting that read nothing; an unread
///      Move.Cat would be the same defect again.
///   3. The derived stats are sane: every species has them, none is a wild
///      outlier against its physical anchor, and the roster means still line up
///      with Atk/Def so the split redistributes damage rather than inflating it.
/// </summary>
public static class SplitCheck
{
    /// <summary>Runs the check. Returns the list of failures (empty == pass).</summary>
    public static List<string> Run()
    {
        var failures = new List<string>();
        failures.AddRange(CheckDerivedStats());
        failures.AddRange(CheckDamagePaths());
        return failures;
    }

    private static List<string> CheckDerivedStats()
    {
        var failures = new List<string>();
        double atk = 0, spAtk = 0, def = 0, spDef = 0;

        foreach (var (id, sp) in GameData.Species)
        {
            var b = sp.Base;
            if (b.SpAtk <= 0 || b.SpDef <= 0)
            {
                // Zero here would not crash: it would silently make every
                // special move deal its floor of 1 and every special hit
                // maximal. Re-run `node tools/port_data.js`.
                failures.Add($"species '{id}' has no derived special stats (spAtk {b.SpAtk}, spDef {b.SpDef})");
                continue;
            }

            var ra = b.SpAtk / (double)b.Atk;
            var rd = b.SpDef / (double)b.Def;
            if (ra is < 0.6 or > 1.4)
                failures.Add($"species '{id}' spAtk {b.SpAtk} is {ra:F2}x its atk {b.Atk}");
            if (rd is < 0.6 or > 1.4)
                failures.Add($"species '{id}' spDef {b.SpDef} is {rd:F2}x its def {b.Def}");

            atk += b.Atk; spAtk += b.SpAtk; def += b.Def; spDef += b.SpDef;
        }

        if (atk > 0 && Math.Abs(spAtk - atk) / atk > 0.1)
            failures.Add($"roster mean spAtk {spAtk / GameData.Species.Count:F1} drifted from mean atk {atk / GameData.Species.Count:F1}");
        if (def > 0 && Math.Abs(spDef - def) / def > 0.1)
            failures.Add($"roster mean spDef {spDef / GameData.Species.Count:F1} drifted from mean def {def / GameData.Species.Count:F1}");

        return failures;
    }

    /// <summary>The live path's pacing scalar, applied the same way
    /// <see cref="Combat"/> applies it — floor, with a floor of 1.</summary>
    private static int Paced(int damage) =>
        damage <= 0 ? damage : Math.Max(1, (int)Math.Floor(damage * Combat.PaceScale));

    /// <summary>The legacy triple-floor, written out again so this check does
    /// not simply agree with whatever Combat happens to compute.</summary>
    private static int ExpectedDamage(Wyldkin attacker, Wyldkin defender, Move move,
                                      double atk, double def, double roll)
    {
        var inner = Math.Floor(2.0 * attacker.Level / 5.0 + 2.0);
        var baseDamage = Math.Floor(Math.Floor(inner * move.Power * atk / Math.Max(1.0, def)) / 50.0) + 2.0;
        var stab = attacker.Species.Types.Contains(move.Type) ? Combat.StabMultiplier : 1.0;
        var mult = GameData.Types.Effectiveness(move.Type, defender.Species.Types);
        if (mult == 0.0) return 0;
        var crit = roll < Combat.CritChance ? Combat.CritMultiplier : 1.0;
        return (int)Math.Max(1.0, Math.Floor(baseDamage * stab * mult * crit * (0.85 + roll * 0.15)));
    }

    private static List<string> CheckDamagePaths()
    {
        var failures = new List<string>();
        var ids = new List<string>(GameData.Species.Keys);
        ids.Sort();
        var moveIds = new List<string>(GameData.Moves.Keys);
        moveIds.Sort();

        const double roll = 0.5;
        var specialCases = 0;
        var diverged = 0;

        // Same coprime-stride sweep the other checks use: covers types, levels
        // and both damage categories without needing randomness.
        for (var i = 0; i < ids.Count; i++)
        {
            var attacker = Wyldkin.Create(ids[i], 5 + i * 3 % 44);
            var defender = Wyldkin.Create(ids[(i * 7 + 13) % ids.Count], 5 + (i * 5 + 7) % 44);
            attacker.StageAtk = i % 5 - 2;
            defender.StageDef = (i + 2) % 5 - 2;

            foreach (var moveId in moveIds)
            {
                var move = GameData.GetMove(moveId);
                var legacy = Combat.CalcDamage(attacker, defender, moveId, new FixedRandom(roll));
                var split = Combat.CalcDamageSplit(attacker, defender, moveId, new FixedRandom(roll));
                var tag = $"{ids[i]} -> {defender.SpeciesId} [{moveId}]";

                if (move.Category != MoveCategory.Spec)
                {
                    // Still the legacy figure, now read through the one pacing
                    // scalar the live path applies. Weakening this to "close
                    // enough" would give up the property it exists for — that
                    // the split never quietly retuned the physical half — so it
                    // asserts the exact paced value instead.
                    var want = Paced(legacy.Damage);
                    if (split.Damage != want)
                        failures.Add($"{tag}: {move.Category} move is {split.Damage}, expected {want} " +
                                     $"(legacy {legacy.Damage} at pace {Combat.PaceScale})");
                    continue;
                }

                specialCases++;
                if (move.Power <= 0) continue;

                var expected = Paced(ExpectedDamage(attacker, defender, move,
                    attacker.EffectiveSpAtk, defender.EffectiveSpDef, roll));
                if (split.Damage != expected)
                    failures.Add($"{tag}: special damage {split.Damage}, expected {expected} from SpAtk/SpDef");

                if (split.Damage != Paced(legacy.Damage)) diverged++;
            }
        }

        if (specialCases == 0)
            failures.Add("no special moves in the data — the split cannot be exercised");
        else if (diverged * 10 < specialCases)
            failures.Add($"only {diverged}/{specialCases} special cases differ from the legacy path — " +
                         "the split is doing nothing");

        if (failures.Count == 0)
            GD.Print($"Physical/special split: phys+status match legacy at pace {Combat.PaceScale}, " +
                     $"{diverged}/{specialCases} special cases re-priced by SpAtk/SpDef");
        return failures;
    }

    /// <summary>Runs the check and prints a one-line verdict plus any failures.</summary>
    public static bool RunAndReport()
    {
        var failures = Run();
        if (failures.Count == 0) return true;

        GD.PushError($"Physical/special split check found {failures.Count} problem(s):");
        var shown = Math.Min(failures.Count, 15);
        for (var i = 0; i < shown; i++) GD.PushError("  " + failures[i]);
        if (failures.Count > shown) GD.PushError($"  ... and {failures.Count - shown} more");
        return false;
    }
}
