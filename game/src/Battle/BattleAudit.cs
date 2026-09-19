using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Godot;
using Ashvale.Core;

namespace Ashvale.Battle;

/// <summary>
/// An opt-in, large-scale instrumented sweep of the battle system.
///
///   tools/godot.sh --headless -- --audit
///
/// This is NOT part of the smoke test: it plays hundreds of thousands of
/// battles and takes minutes, where Boot's job is to be fast enough to run on
/// every change. It exists because the smoke test's 1,960 battles can only
/// prove that battles terminate — it cannot see an ailment that procs at a
/// tenth of the rate the data implies, a move no AI ever chooses, or a
/// starter that loses 100% of its level-parity matchups.
///
/// Instrumentation problem, and the answer used here: BattleSim owns its turn
/// loop and exposes nothing but an outcome, so measuring what happens *inside*
/// a battle means either editing the harness under test or mirroring its loop.
/// <see cref="Mirror"/> mirrors it — and <see cref="VerifyMirror"/> then proves
/// the mirror is faithful by replaying thousands of seeds through both and
/// requiring identical (outcome, turns). The rules themselves are never
/// reimplemented: every number still comes from <see cref="Combat"/>.
/// Doubles are driven through the real <see cref="BattleScene"/>, as
/// DoubleBattleCheck does, because a second copy of that state machine would
/// prove nothing about the one the player runs.
/// </summary>
public static class BattleAudit
{
    private const int TurnCap = 300;

    private static readonly StringBuilder Out = new();

    private static void Line(string s = "")
    {
        Out.Append(s).Append('\n');
        GD.Print(s);
    }

    private static void Head(string s)
    {
        Line();
        Line("=== " + s + " " + new string('=', Math.Max(0, 68 - s.Length)));
    }

    /// <summary>Species the balance sweeps exclude: Corium's 800 BST is a
    /// deliberate story outlier, as BattleSim and DoubleBattleCheck agree.</summary>
    private static List<string> Roster() =>
        GameData.Species.Values.Where(s => s.Dex != 99).Select(s => s.Id).OrderBy(s => s).ToList();

    public static void Run(Node host, int scale)
    {
        Out.Clear();
        Line($"Ashvale battle audit — scale x{scale}");

        VerifyMirror(2000 * scale);
        InvariantSweep(20000 * scale);
        AilmentProbes();
        AilmentIncidence(20000 * scale);
        TurnLength(20000 * scale);
        LongTail(20000 * scale);
        SplitEffect();
        ParityWinRates(60 * scale);
        TypeChart();
        AttackTypeReach();
        ElariWall(host, 4000 * scale);
        AiQuality(4000 * scale);
        Doubles(host, 300 * scale);
        BagProbes(host);

        Line();
        Line("audit complete");

        var path = "user://battle_audit.txt";
        using var f = FileAccess.Open(path, FileAccess.ModeFlags.Write);
        f?.StoreString(Out.ToString());
        GD.Print($"audit written to {ProjectSettings.GlobalizePath(path)}");
    }

    // =====================================================================
    // 1. The instrumented mirror of BattleSim's loop, and its proof.
    // =====================================================================

    /// <summary>Everything the mirror counts. One instance per sweep.</summary>
    private sealed class Stats
    {
        public long Turns, ActAttempts, Misses, SleepSkips, ParSkips, ParActs;
        public long DamagingUses, StatusUses, StatusRedundant;
        public long TurnsStatused, TurnsAlive;
        public readonly Dictionary<string, long> Chosen = new();
        public readonly Dictionary<string, long> AilOpportunity = new();
        public readonly Dictionary<string, long> AilRollPassed = new();
        public readonly Dictionary<string, long> AilLanded = new();
        public readonly Dictionary<string, long> AilBlocked = new();
        public readonly Dictionary<Ailment, long> Inflicted = new();
        public readonly Dictionary<Ailment, long> ChipTicks = new();
        public readonly Dictionary<Ailment, long> ChipDamage = new();
        public long BattlesWithAilment, Battles;
        public long PhysHits, PhysDamage, SpecHits, SpecDamage;

        public static void Bump<T>(Dictionary<T, long> d, T k, long by = 1) where T : notnull =>
            d[k] = d.GetValueOrDefault(k) + by;
    }

    private readonly record struct MirrorResult(string Outcome, int Turns);

    /// <summary>
    /// A line-for-line mirror of <see cref="BattleSim.Play"/> with counters
    /// added. Every RNG draw happens in the same order, which is what lets
    /// <see cref="VerifyMirror"/> hold it to the real harness's exact results.
    /// </summary>
    private static MirrorResult Mirror(string playerId, int playerLevel, string foeId, int foeLevel,
                                       int seed, Stats? st)
    {
        var rng = new SystemRandom(seed);
        var player = Wyldkin.Create(playerId, playerLevel);
        var foe = Wyldkin.Create(foeId, foeLevel);
        var sawAilment = false;
        if (st is not null) st.Battles++;

        for (var turn = 1; turn <= TurnCap; turn++)
        {
            var playerMove = Combat.ChooseFoeMove(player, foe, rng);
            var foeMove = Combat.ChooseFoeMove(foe, player, rng);

            if (playerMove is null && foeMove is null)
            {
                if (st is not null) st.Turns += turn;
                return new MirrorResult("stalled", turn);
            }

            if (st is not null)
            {
                if (playerMove is not null) Stats.Bump(st.Chosen, playerMove);
                if (foeMove is not null) Stats.Bump(st.Chosen, foeMove);
                foreach (var w in new[] { player, foe })
                {
                    st.TurnsAlive++;
                    if (w.Ailment != Ailment.None) st.TurnsStatused++;
                }
            }

            var playerFirst = Combat.AttackerMovesFirst(player, foe, rng);

            if (playerFirst)
            {
                Act(player, foe, playerMove, rng, st, ref sawAilment);
                if (!foe.IsFainted) Act(foe, player, foeMove, rng, st, ref sawAilment);
            }
            else
            {
                Act(foe, player, foeMove, rng, st, ref sawAilment);
                if (!player.IsFainted) Act(player, foe, playerMove, rng, st, ref sawAilment);
            }

            Residual(player, st);
            Residual(foe, st);

            if (foe.IsFainted && player.IsFainted) return Done(st, turn, sawAilment, "double-ko");
            if (foe.IsFainted)
            {
                player.GainXp(foe.XpReward);
                return Done(st, turn, sawAilment, "won");
            }
            if (player.IsFainted) return Done(st, turn, sawAilment, "lost");
        }

        throw new InvalidOperationException($"seed {seed}: {playerId} L{playerLevel} vs {foeId} L{foeLevel} ran past {TurnCap} turns");
    }

    private static MirrorResult Done(Stats? st, int turn, bool sawAilment, string outcome)
    {
        if (st is not null)
        {
            st.Turns += turn;
            if (sawAilment) st.BattlesWithAilment++;
        }
        return new MirrorResult(outcome, turn);
    }

    private static void Act(Wyldkin user, Wyldkin target, string? moveId, IRandom rng,
                            Stats? st, ref bool sawAilment)
    {
        if (moveId is null || user.IsFainted || target.IsFainted) return;

        var slot = user.Moves.Find(m => m.MoveId == moveId);
        if (slot is null || !slot.Usable) return;
        slot.Pp--;

        var carrying = user.Ailment;
        if (st is not null) st.ActAttempts++;

        if (!Combat.CanAct(user, rng))
        {
            if (st is not null)
            {
                if (carrying == Ailment.Sleep) st.SleepSkips++;
                else if (carrying == Ailment.Paralysis) st.ParSkips++;
            }
            return;
        }
        if (st is not null && carrying == Ailment.Paralysis) st.ParActs++;

        var move = GameData.GetMove(moveId);
        if (!Combat.MoveHits(user, moveId, rng)) { if (st is not null) st.Misses++; return; }

        if (move.Category == MoveCategory.Status)
        {
            var before = target.Ailment;
            Combat.ApplyStatusEffect(user, target, move, rng);
            if (st is not null)
            {
                st.StatusUses++;
                if (move.Inflicts != Ailment.None)
                {
                    Stats.Bump(st.AilOpportunity, moveId);
                    Stats.Bump(st.AilRollPassed, moveId);
                    if (target.Ailment != before)
                    {
                        Stats.Bump(st.AilLanded, moveId);
                        Stats.Bump(st.Inflicted, move.Inflicts);
                        sawAilment = true;
                    }
                    else { Stats.Bump(st.AilBlocked, moveId); st.StatusRedundant++; }
                }
            }
            return;
        }

        var dmg = Combat.CalcDamageSplit(user, target, moveId, rng).Damage;
        if (st is not null)
        {
            st.DamagingUses++;
            if (move.Category == MoveCategory.Spec) { st.SpecHits++; st.SpecDamage += dmg; }
            else { st.PhysHits++; st.PhysDamage += dmg; }
        }
        target.Hp = Math.Max(0, target.Hp - dmg);

        if (!target.IsFainted)
        {
            if (st is not null && move.Inflicts != Ailment.None) Stats.Bump(st.AilOpportunity, moveId);
            if (rng.NextDouble() < move.AilmentChance)
            {
                if (st is not null) Stats.Bump(st.AilRollPassed, moveId);
                var before = target.Ailment;
                if (Combat.Inflict(target, move.Inflicts, rng))
                {
                    if (st is not null) { Stats.Bump(st.AilLanded, moveId); Stats.Bump(st.Inflicted, move.Inflicts); }
                    sawAilment = true;
                }
                else if (st is not null && before != Ailment.None) Stats.Bump(st.AilBlocked, moveId);
            }
        }
    }

    private static void Residual(Wyldkin w, Stats? st)
    {
        if (w.IsFainted) return;
        if (w.Ailment == Ailment.Sleep && w.SleepTurns > 0)
        {
            w.SleepTurns--;
            if (w.SleepTurns == 0) w.Ailment = Ailment.None;
        }
        var dmg = Combat.ResidualDamage(w);
        if (st is not null && dmg > 0)
        {
            Stats.Bump(st.ChipTicks, w.Ailment);
            Stats.Bump(st.ChipDamage, w.Ailment, dmg);
        }
        w.Hp = Math.Max(0, w.Hp - dmg);
    }

    /// <summary>
    /// The mirror is only worth reading if it is the same battle. Replay
    /// matched seeds through both and require identical outcome and turn count.
    /// </summary>
    private static void VerifyMirror(int cases)
    {
        Head("0. mirror fidelity (instrumented loop vs BattleSim.Play)");
        var ids = Roster();
        var mismatches = new List<string>();

        for (var i = 0; i < cases; i++)
        {
            var a = ids[(i * 7) % ids.Count];
            var b = ids[(i * 13 + 5) % ids.Count];
            var la = 5 + i * 3 % 40;
            var lb = i % 2 == 0 ? Math.Clamp(la + (i % 5 - 2), 2, 60) : 5 + (i * 5 + 11) % 40;

            var real = BattleSim.Play(a, la, b, lb, seed: i);
            var mine = Mirror(a, la, b, lb, seed: i, st: null);
            if (real.Outcome != mine.Outcome || real.Turns != mine.Turns)
                mismatches.Add($"seed {i}: {a} L{la} vs {b} L{lb} — BattleSim {real.Outcome}/{real.Turns}, mirror {mine.Outcome}/{mine.Turns}");
            if (mismatches.Count > 5) break;
        }

        Line(mismatches.Count == 0
            ? $"{cases} seeds replayed through both loops: identical outcome and turn count. Instrumentation below is trustworthy."
            : $"MIRROR DIVERGED on {mismatches.Count} of {cases} — every instrumented number below is suspect:");
        foreach (var m in mismatches) Line("  " + m);
    }

    // =====================================================================
    // 2. Invariants at scale.
    // =====================================================================

    private static void InvariantSweep(int battles)
    {
        Head($"1. invariants at scale ({battles:N0} battles through BattleSim.Play)");
        var ids = Roster();
        var rng = new Random(20260919);

        var outcomes = new Dictionary<string, int>();
        var failures = new List<string>();
        var turnHist = new int[TurnCap + 2];
        var byCohort = new Dictionary<string, (int n, long turns, int won, int lost, int dko, int stall)>();

        for (var i = 0; i < battles; i++)
        {
            var a = ids[rng.Next(ids.Count)];
            var b = ids[rng.Next(ids.Count)];
            var la = 2 + rng.Next(59);
            var cohort = i % 2 == 0 ? "parity" : "mixed";
            var lb = cohort == "parity" ? la : 2 + rng.Next(59);
            var seed = rng.Next();

            try
            {
                var r = BattleSim.Play(a, la, b, lb, seed);
                outcomes[r.Outcome] = outcomes.GetValueOrDefault(r.Outcome) + 1;
                turnHist[Math.Min(r.Turns, TurnCap + 1)]++;
                var c = byCohort.GetValueOrDefault(cohort);
                byCohort[cohort] = (c.n + 1, c.turns + r.Turns,
                    c.won + (r.Outcome == "won" ? 1 : 0),
                    c.lost + (r.Outcome == "lost" ? 1 : 0),
                    c.dko + (r.Outcome == "double-ko" ? 1 : 0),
                    c.stall + (r.Outcome == "stalled" ? 1 : 0));
            }
            catch (Exception ex)
            {
                failures.Add($"{a} L{la} vs {b} L{lb} seed {seed}: {ex.Message}");
                if (failures.Count > 20) break;
            }
        }

        Line($"invariant violations / non-termination: {failures.Count}");
        foreach (var f in failures.Take(20)) Line("  " + f);
        foreach (var (k, v) in outcomes.OrderBy(k => k.Key))
            Line($"  {k,-10} {v,8:N0}  ({v * 100.0 / battles:F2}%)");
        foreach (var (k, c) in byCohort.OrderBy(k => k.Key))
            Line($"  cohort {k,-7} n={c.n,7:N0}  avg {c.turns / (double)c.n,5:F2} turns  " +
                 $"won {c.won * 100.0 / c.n,5:F1}%  lost {c.lost * 100.0 / c.n,5:F1}%  " +
                 $"double-ko {c.dko * 100.0 / c.n,4:F1}%  stalled {c.stall * 100.0 / c.n,4:F2}%");

        // Extra invariants BattleSim does not assert, checked directly.
        var extra = new List<string>();
        foreach (var id in ids)
        {
            var sp = GameData.GetSpecies(id);
            for (var lvl = 1; lvl <= 100; lvl += 9)
            {
                var w = Wyldkin.Create(id, lvl);
                if (w.MaxHp <= 0) extra.Add($"{id} L{lvl} has {w.MaxHp} max HP");
                if (w.Moves.Count == 0) extra.Add($"{id} L{lvl} knows no moves at all");
                if (w.Moves.Count > 4) extra.Add($"{id} L{lvl} has {w.Moves.Count} move slots");
                if (w.XpReward <= 0) extra.Add($"{id} L{lvl} is worth {w.XpReward} XP");
                if (w.Moves.All(m => GameData.GetMove(m.MoveId).Power <= 0))
                    extra.Add($"{id} L{lvl} knows only status moves — it can never win a battle");
                var before = w.Level;
                w.GainXp(int.MaxValue / 4);
                if (w.Level < before) extra.Add($"{id} level regressed on a huge XP grant");
                if (w.Hp > w.MaxHp) extra.Add($"{id} HP exceeded max after levelling to {w.Level}");
            }
        }
        Line($"roster-wide construction invariants: {extra.Count} problem(s)");
        foreach (var e in extra.Distinct().Take(20)) Line("  " + e);
    }

    // =====================================================================
    // 3. Ailment mechanics, measured directly off Combat.
    // =====================================================================

    private static void AilmentProbes()
    {
        Head("2a. ailment mechanics (direct probes of Combat)");

        const int n = 400000;
        var rng = new SystemRandom(4242);
        var par = Wyldkin.Create("cindermouse", 30);
        par.Ailment = Ailment.Paralysis;
        var skipped = 0;
        for (var i = 0; i < n; i++) if (!Combat.CanAct(par, rng)) skipped++;
        Line($"paralysis turn loss: {skipped * 100.0 / n:F3}% of {n:N0} act attempts (data/legacy: 25.000%)");

        var healthy = Wyldkin.Create("cindermouse", 30);
        Line($"paralysis speed: {Combat.TurnSpeed(par):F1} vs healthy {Combat.TurnSpeed(healthy):F1} " +
             $"= {Combat.TurnSpeed(par) / Combat.TurnSpeed(healthy):F3}x (legacy 0.500x)");

        var sleepLen = new Dictionary<int, int>();
        for (var i = 0; i < n / 4; i++)
        {
            var w = Wyldkin.Create("cindermouse", 10);
            Combat.Inflict(w, Ailment.Sleep, new SystemRandom(i));
            sleepLen[w.SleepTurns] = sleepLen.GetValueOrDefault(w.SleepTurns) + 1;
        }
        Line("sleep counter: " + string.Join(", ", sleepLen.OrderBy(k => k.Key)
            .Select(k => $"{k.Key} turns {k.Value * 100.0 / (n / 4):F1}%")));

        // What the counter is worth in lost turns depends on whether the
        // sleeper had already acted when it was put under.
        var lostIfAlreadyActed = new Dictionary<int, int>();
        var lostIfYetToAct = new Dictionary<int, int>();
        for (var i = 0; i < 20000; i++)
        {
            lostIfAlreadyActed[LostTurns(i, actsAfterInflict: false)] =
                lostIfAlreadyActed.GetValueOrDefault(LostTurns(i, false)) + 1;
            lostIfYetToAct[LostTurns(i, actsAfterInflict: true)] =
                lostIfYetToAct.GetValueOrDefault(LostTurns(i, true)) + 1;
        }
        Line("sleep in lost turns, victim already acted this turn: " + Hist(lostIfAlreadyActed, 20000));
        Line("sleep in lost turns, victim yet to act this turn:    " + Hist(lostIfYetToAct, 20000));

        // Chip rates across the whole roster rather than one sample creature.
        double poisonPct = 0, burnPct = 0;
        var samples = 0;
        var chipViolations = 0;
        foreach (var id in Roster())
            for (var lvl = 5; lvl <= 50; lvl += 5)
            {
                var w = Wyldkin.Create(id, lvl);
                w.Ailment = Ailment.Poison;
                var p = Combat.ResidualDamage(w);
                w.Ailment = Ailment.Burn;
                var b = Combat.ResidualDamage(w);
                if (p <= b) chipViolations++;
                poisonPct += p * 100.0 / w.MaxHp;
                burnPct += b * 100.0 / w.MaxHp;
                samples++;
            }
        Line($"chip per turn across {samples:N0} species/level pairs: poison {poisonPct / samples:F2}% of max HP " +
             $"(target 12.50%), burn {burnPct / samples:F2}% (target 6.25%); " +
             $"{chipViolations} case(s) where poison did not out-chip burn");

        // Burn's physical penalty, roster-wide.
        var physMoves = GameData.Moves.Where(m => m.Value.Category == MoveCategory.Phys && m.Value.Power > 0)
                                      .Select(m => m.Key).ToList();
        var specMoves = GameData.Moves.Where(m => m.Value.Category == MoveCategory.Spec && m.Value.Power > 0)
                                      .Select(m => m.Key).ToList();
        double ratioSum = 0;
        var ratioN = 0;
        var unhalved = 0;
        var unhalvedDetail = new List<string>();
        var ids = Roster();
        for (var i = 0; i < ids.Count; i++)
        {
            var burned = Wyldkin.Create(ids[i], 25);
            burned.Ailment = Ailment.Burn;
            var clean = Wyldkin.Create(ids[i], 25);
            var victim = Wyldkin.Create(ids[(i * 7 + 3) % ids.Count], 25);
            foreach (var mv in physMoves)
            {
                var hot = Combat.CalcDamageSplit(burned, victim, mv, new FixedRandom(0.5)).Damage;
                var cold = Combat.CalcDamageSplit(clean, victim, mv, new FixedRandom(0.5)).Damage;
                if (cold <= 0) continue;
                if (hot >= cold) { unhalved++; unhalvedDetail.Add($"{ids[i]} {mv} -> {victim.SpeciesId}: {cold} becomes {hot}"); }
                ratioSum += hot / (double)cold;
                ratioN++;
            }
        }
        Line($"burn on physical moves: mean damage ratio {ratioSum / ratioN:F3} over {ratioN:N0} cases " +
             $"(target 0.500); {unhalved} case(s) not reduced at all");
        foreach (var d in unhalvedDetail.Take(5)) Line("    " + d);

        double specRatio = 0;
        var specN = 0;
        for (var i = 0; i < ids.Count; i++)
        {
            var burned = Wyldkin.Create(ids[i], 25);
            burned.Ailment = Ailment.Burn;
            var clean = Wyldkin.Create(ids[i], 25);
            var victim = Wyldkin.Create(ids[(i * 7 + 3) % ids.Count], 25);
            foreach (var mv in specMoves)
            {
                var hot = Combat.CalcDamageSplit(burned, victim, mv, new FixedRandom(0.5)).Damage;
                var cold = Combat.CalcDamageSplit(clean, victim, mv, new FixedRandom(0.5)).Damage;
                if (cold <= 0) continue;
                specRatio += hot / (double)cold;
                specN++;
            }
        }
        Line($"burn on special moves:  mean damage ratio {specRatio / specN:F3} over {specN:N0} cases (should be 1.000)");
    }

    /// <summary>
    /// How many turns a sleep actually costs under the port's end-of-turn
    /// decrement, both when the victim has already acted this turn and when it
    /// has not. Pure bookkeeping over the real <see cref="Combat"/> rules.
    /// </summary>
    private static int LostTurns(int seed, bool actsAfterInflict)
    {
        var w = Wyldkin.Create("cindermouse", 10);
        var rng = new SystemRandom(seed);
        Combat.Inflict(w, Ailment.Sleep, rng);
        var lost = 0;

        if (actsAfterInflict && !Combat.CanAct(w, rng)) lost++;      // same turn, still to act
        Residual(w, null);                                            // end of the inflicting turn

        for (var t = 0; t < 10 && w.Ailment == Ailment.Sleep; t++)
        {
            if (!Combat.CanAct(w, rng)) lost++;
            Residual(w, null);
        }
        return lost;
    }

    private static string Hist(Dictionary<int, int> d, int total) =>
        string.Join(", ", d.OrderBy(k => k.Key).Select(k => $"{k.Key}: {k.Value * 100.0 / total:F1}%"));

    // =====================================================================
    // 4. Ailment incidence in real battles.
    // =====================================================================

    private static void AilmentIncidence(int battles)
    {
        Head($"2b. ailment incidence in {battles:N0} instrumented battles");
        var st = SweepWithStats(battles);

        Line($"turns played {st.Turns:N0}; act attempts {st.ActAttempts:N0}; misses {st.Misses:N0} " +
             $"({st.Misses * 100.0 / st.ActAttempts:F2}%)");
        Line($"combatant-turns spent carrying a condition: {st.TurnsStatused * 100.0 / st.TurnsAlive:F2}% " +
             $"of {st.TurnsAlive:N0}");
        Line($"battles in which any condition was inflicted: {st.BattlesWithAilment * 100.0 / st.Battles:F2}% " +
             $"of {st.Battles:N0}");
        var parTries = st.ParSkips + st.ParActs;
        var parRate = parTries > 0 ? st.ParSkips * 100.0 / parTries : 0;
        Line($"turns lost to sleep {st.SleepSkips:N0}, to paralysis {st.ParSkips:N0} " +
             $"(paralysed act attempts {parTries:N0}, skip rate {parRate:F2}%)");

        Line();
        Line($"{"move",-14}{"ail",-10}{"data%",8}{"seen%",8}{"chances",10}{"rolled",9}{"landed",9}{"blocked",9}");
        foreach (var (id, mv) in GameData.Moves.OrderBy(m => m.Key))
        {
            if (mv.Inflicts == Ailment.None) continue;
            var opp = st.AilOpportunity.GetValueOrDefault(id);
            var rolled = st.AilRollPassed.GetValueOrDefault(id);
            var landed = st.AilLanded.GetValueOrDefault(id);
            var blocked = st.AilBlocked.GetValueOrDefault(id);
            var want = mv.Category == MoveCategory.Status ? 1.0 : mv.AilmentChance;
            Line($"{id,-14}{mv.Inflicts,-10}{want * 100,7:F1}%" +
                 $"{(opp > 0 ? rolled * 100.0 / opp : 0),7:F1}%{opp,10:N0}{rolled,9:N0}{landed,9:N0}{blocked,9:N0}");
        }

        Line();
        foreach (var a in new[] { Ailment.Burn, Ailment.Poison, Ailment.Paralysis, Ailment.Sleep })
            Line($"{a,-10} inflicted {st.Inflicted.GetValueOrDefault(a),8:N0}   " +
                 $"chip ticks {st.ChipTicks.GetValueOrDefault(a),8:N0}   " +
                 $"total chip {st.ChipDamage.GetValueOrDefault(a),9:N0} HP");

        Line();
        Line($"status-move uses {st.StatusUses:N0}, of which {st.StatusRedundant:N0} " +
             $"({(st.StatusUses > 0 ? st.StatusRedundant * 100.0 / st.StatusUses : 0):F1}%) hit an already-afflicted target");
        Line($"mean damage per landed hit: physical {(st.PhysHits > 0 ? st.PhysDamage / (double)st.PhysHits : 0):F1} " +
             $"over {st.PhysHits:N0}, special {(st.SpecHits > 0 ? st.SpecDamage / (double)st.SpecHits : 0):F1} over {st.SpecHits:N0}");

        Line();
        Line("moves ever chosen by the AI heuristic (both sides use it):");
        var never = GameData.Moves.Keys.Where(k => !st.Chosen.ContainsKey(k)).OrderBy(k => k).ToList();
        var total = st.Chosen.Values.Sum();
        foreach (var (k, v) in st.Chosen.OrderByDescending(k => k.Value))
            Line($"  {k,-14} {v,10:N0}  {v * 100.0 / total,6:F2}%  ({GameData.GetMove(k).Category}, pow {GameData.GetMove(k).Power})");
        Line($"  NEVER CHOSEN ({never.Count}): {string.Join(", ", never)}");
    }

    private static Stats SweepWithStats(int battles)
    {
        var st = new Stats();
        var ids = Roster();
        var rng = new Random(77777);
        for (var i = 0; i < battles; i++)
        {
            var a = ids[rng.Next(ids.Count)];
            var b = ids[rng.Next(ids.Count)];
            var la = 5 + rng.Next(40);
            var lb = i % 2 == 0 ? la : 5 + rng.Next(40);
            Mirror(a, la, b, lb, rng.Next(), st);
        }
        return st;
    }

    // =====================================================================
    // 5. Turn length, including the tail.
    // =====================================================================

    private static void TurnLength(int battles)
    {
        Head($"3. turn-length distribution ({battles:N0} level-parity battles)");
        var ids = Roster();
        var rng = new Random(31337);
        var hist = new int[TurnCap + 2];
        var longest = ("", 0);
        var band = new Dictionary<string, (int n, int oneShot, long turns)>();

        for (var i = 0; i < battles; i++)
        {
            var a = ids[rng.Next(ids.Count)];
            var b = ids[rng.Next(ids.Count)];
            var lvl = 5 + rng.Next(40);
            var seed = rng.Next();
            var r = BattleSim.Play(a, lvl, b, lvl, seed);
            hist[Math.Min(r.Turns, TurnCap + 1)]++;
            if (r.Turns > longest.Item2) longest = ($"{a} vs {b} both L{lvl} seed {seed}", r.Turns);

            var key = lvl < 10 ? "L5-9" : lvl < 20 ? "L10-19" : lvl < 30 ? "L20-29" : "L30-44";
            var cur = band.GetValueOrDefault(key);
            band[key] = (cur.n + 1, cur.oneShot + (r.Turns == 1 ? 1 : 0), cur.turns + r.Turns);
        }

        var n = hist.Sum();
        Line($"mean {hist.Select((c, t) => (long)c * t).Sum() / (double)n:F2} turns");
        foreach (var p in new[] { 50, 75, 90, 95, 99, 99.9 })
            Line($"  p{p,-5} {Percentile(hist, n, p / 100.0),4} turns");
        Line($"  max    {longest.Item2} turns ({longest.Item1})");
        Line("  histogram (turns: share):");
        for (var t = 1; t <= 20; t++)
            if (hist[t] > 0) Line($"    {t,3}: {hist[t] * 100.0 / n,6:F2}%  {new string('#', (int)(hist[t] * 200.0 / n))}");
        var over20 = hist.Skip(21).Sum();
        Line($"    >20: {over20 * 100.0 / n:F3}%  ({over20:N0} battles)");
        Line($"  one-turn battles (a one-shot at level parity): {hist[1] * 100.0 / n:F2}%");
        Line($"  <=2 turns: {(hist[1] + hist[2]) * 100.0 / n:F2}%");
        foreach (var key in new[] { "L5-9", "L10-19", "L20-29", "L30-44" })
        {
            var b = band.GetValueOrDefault(key);
            if (b.n == 0) continue;
            Line($"    {key,-8} n={b.n,7:N0}  first-turn KO {b.oneShot * 100.0 / b.n,5:F2}%  avg {b.turns / (double)b.n:F2} turns");
        }
    }

    private static int Percentile(int[] hist, int n, double p)
    {
        var want = (long)(n * p);
        long acc = 0;
        for (var t = 0; t < hist.Length; t++) { acc += hist[t]; if (acc >= want) return t; }
        return hist.Length - 1;
    }

    /// <summary>What is actually happening in the battles that run long.</summary>
    private static void LongTail(int battles)
    {
        Head($"3b. what the long tail is made of ({battles:N0} level-parity battles)");
        var ids = Roster();
        var rng = new Random(80808);
        var longPairs = new List<string>();
        var longStatusShare = 0.0; var shortStatusShare = 0.0;
        var longN = 0; var shortN = 0;

        for (var i = 0; i < battles; i++)
        {
            var a = ids[rng.Next(ids.Count)];
            var b = ids[rng.Next(ids.Count)];
            var lvl = 5 + rng.Next(40);
            var seed = rng.Next();
            var r = BattleSim.Play(a, lvl, b, lvl, seed);

            var share = StatusShare(a, lvl) + StatusShare(b, lvl);
            if (r.Turns >= 10) { longStatusShare += share; longN++; if (longPairs.Count < 12) longPairs.Add($"{a} vs {b} L{lvl} seed {seed} — {r.Turns} turns, {r.Outcome}"); }
            else { shortStatusShare += share; shortN++; }
        }

        Line($"battles of 10+ turns: {longN:N0} ({longN * 100.0 / battles:F2}%)");
        Line($"  mean status-move slots per side, long battles  {longStatusShare / Math.Max(1, longN) / 2:F2} of 4");
        Line($"  mean status-move slots per side, short battles {shortStatusShare / Math.Max(1, shortN) / 2:F2} of 4");
        foreach (var p in longPairs) Line("  " + p);
    }

    private static double StatusShare(string id, int level) =>
        Wyldkin.Create(id, level).Moves.Count(m => GameData.GetMove(m.MoveId).Power <= 0);

    // =====================================================================
    // 6. What the physical/special split did.
    // =====================================================================

    private static void SplitEffect()
    {
        Head("4a. the split: who gained and who lost");

        var rows = new List<(string id, int atk, int spAtk, int def, int spDef, double offLean, double dmgChange)>();
        var ids = Roster();

        foreach (var id in ids)
        {
            var sp = GameData.GetSpecies(id);
            var me = Wyldkin.Create(id, 25);

            // Damage this species deals with its own level-25 kit, under the
            // split path versus the legacy single-Atk path, averaged over a
            // fixed slice of the roster so the comparison is like for like.
            double split = 0, legacy = 0;
            var n = 0;
            for (var k = 0; k < ids.Count; k += 7)
            {
                var foe = Wyldkin.Create(ids[k], 25);
                foreach (var slot in me.Moves)
                {
                    if (GameData.GetMove(slot.MoveId).Power <= 0) continue;
                    split += Combat.CalcDamageSplit(me, foe, slot.MoveId, new FixedRandom(0.5)).Damage;
                    legacy += Combat.CalcDamage(me, foe, slot.MoveId, new FixedRandom(0.5)).Damage;
                    n++;
                }
            }
            if (n == 0) continue;
            rows.Add((id, sp.Base.Atk, sp.Base.SpAtk, sp.Base.Def, sp.Base.SpDef,
                      (sp.Base.SpAtk - sp.Base.Atk) / (double)sp.Base.Atk,
                      legacy > 0 ? (split - legacy) / legacy : 0));
        }

        Line($"{"species",-16}{"atk",5}{"spAtk",6}{"def",5}{"spDef",6}{"spAtk lean",11}{"L25 output change",19}");
        foreach (var r in rows.OrderByDescending(r => r.dmgChange).Take(10))
            Line($"{r.id,-16}{r.atk,5}{r.spAtk,6}{r.def,5}{r.spDef,6}{r.offLean * 100,10:F1}%{r.dmgChange * 100,18:F1}%");
        Line("  ...");
        foreach (var r in rows.OrderByDescending(r => r.dmgChange).TakeLast(10))
            Line($"{r.id,-16}{r.atk,5}{r.spAtk,6}{r.def,5}{r.spDef,6}{r.offLean * 100,10:F1}%{r.dmgChange * 100,18:F1}%");
        Line($"roster mean output change {rows.Average(r => r.dmgChange) * 100:F2}%, " +
             $"{rows.Count(r => r.dmgChange > 0.02)} species up >2%, {rows.Count(r => r.dmgChange < -0.02)} down >2%, " +
             $"{rows.Count(r => Math.Abs(r.dmgChange) <= 0.02)} unchanged");

        // How much of the roster can actually use its special half at all.
        var specOnly = 0; var physOnly = 0; var mixed = 0;
        foreach (var id in ids)
        {
            var me = Wyldkin.Create(id, 30);
            var hasSpec = me.Moves.Any(m => GameData.GetMove(m.MoveId).Category == MoveCategory.Spec);
            var hasPhys = me.Moves.Any(m => GameData.GetMove(m.MoveId).Category == MoveCategory.Phys);
            if (hasSpec && hasPhys) mixed++; else if (hasSpec) specOnly++; else if (hasPhys) physOnly++;
        }
        Line($"L30 kits: {specOnly} special-only, {physOnly} physical-only, {mixed} mixed");
    }

    // =====================================================================
    // 7. Level-parity win rates, by species and by type.
    // =====================================================================

    private sealed class Record { public int Played, Won, Lost, Dko; }

    private static Dictionary<string, Record> _parity = new();

    private static void ParityWinRates(int perSpecies)
    {
        Head($"4b/5. level-parity win rates ({perSpecies} opponents per species, both sides AI)");
        var ids = Roster();
        var rng = new Random(9001);
        var rec = ids.ToDictionary(i => i, _ => new Record());

        foreach (var id in ids)
            for (var k = 0; k < perSpecies; k++)
            {
                var other = ids[rng.Next(ids.Count)];
                if (other == id) continue;
                var lvl = 10 + rng.Next(31);
                var r = BattleSim.Play(id, lvl, other, lvl, rng.Next());
                rec[id].Played++; rec[other].Played++;
                if (r.Outcome == "won") { rec[id].Won++; rec[other].Lost++; }
                else if (r.Outcome == "lost") { rec[id].Lost++; rec[other].Won++; }
                else { rec[id].Dko++; rec[other].Dko++; }
            }
        _parity = rec;

        var ranked = rec.Where(r => r.Value.Played > 50)
                        .Select(r => (r.Key, wr: r.Value.Won / (double)r.Value.Played, r.Value.Played))
                        .OrderByDescending(r => r.wr).ToList();

        Line("strongest 12 at parity:");
        foreach (var r in ranked.Take(12))
            Line($"  {r.Key,-16} {r.wr * 100,5:F1}%  n={r.Played,5}  BST {GameData.GetSpecies(r.Key).Base.Total,4}  " +
                 $"[{string.Join("/", GameData.GetSpecies(r.Key).Types)}]");
        Line("weakest 12 at parity:");
        foreach (var r in ranked.TakeLast(12))
            Line($"  {r.Key,-16} {r.wr * 100,5:F1}%  n={r.Played,5}  BST {GameData.GetSpecies(r.Key).Base.Total,4}  " +
                 $"[{string.Join("/", GameData.GetSpecies(r.Key).Types)}]");
        Line($"degenerate (>=90% or <=10% at parity): " +
             string.Join(", ", ranked.Where(r => r.wr >= 0.9 || r.wr <= 0.1).Select(r => $"{r.Key} {r.wr * 100:F0}%")));

        // Win rate correlated with the special lean, to see whether the split
        // actually made special attackers viable.
        var special = ranked.Where(r => GameData.GetSpecies(r.Key).Base.SpAtk > GameData.GetSpecies(r.Key).Base.Atk).ToList();
        var physical = ranked.Where(r => GameData.GetSpecies(r.Key).Base.SpAtk < GameData.GetSpecies(r.Key).Base.Atk).ToList();
        Line($"special-leaning species (spAtk>atk): n={special.Count}, mean parity win rate {special.Average(r => r.wr) * 100:F2}%, mean BST {special.Average(r => GameData.GetSpecies(r.Key).Base.Total):F0}");
        Line($"physical-leaning species (spAtk<atk): n={physical.Count}, mean parity win rate {physical.Average(r => r.wr) * 100:F2}%, mean BST {physical.Average(r => GameData.GetSpecies(r.Key).Base.Total):F0}");

        // BST is the obvious confound — the derivation widens the spread with
        // evolution stage, so the special-leaners skew toward final forms.
        // Bucket by BST before drawing any conclusion from the gap above.
        Line($"{"BST band",-12}{"special n",10}{"spec win%",11}{"phys n",8}{"phys win%",11}");
        foreach (var (lo, hi) in new[] { (0, 220), (220, 280), (280, 320), (320, 400) })
        {
            var s = ranked.Where(r => GameData.GetSpecies(r.Key).Base.Total >= lo && GameData.GetSpecies(r.Key).Base.Total < hi
                                      && GameData.GetSpecies(r.Key).Base.SpAtk > GameData.GetSpecies(r.Key).Base.Atk).ToList();
            var p = ranked.Where(r => GameData.GetSpecies(r.Key).Base.Total >= lo && GameData.GetSpecies(r.Key).Base.Total < hi
                                      && GameData.GetSpecies(r.Key).Base.SpAtk < GameData.GetSpecies(r.Key).Base.Atk).ToList();
            Line($"{$"{lo}-{hi}",-12}{s.Count,10}{(s.Count > 0 ? s.Average(r => r.wr) * 100 : 0),10:F1}%" +
                 $"{p.Count,8}{(p.Count > 0 ? p.Average(r => r.wr) * 100 : 0),10:F1}%");
        }
    }

    // =====================================================================
    // 8. Type chart.
    // =====================================================================

    private static void TypeChart()
    {
        Head("5. type chart health");
        var types = GameData.Types.Colors.Keys.OrderBy(t => t).ToList();

        Line($"{"type",-9}{"SE against",12}{"resisted by",13}{"weak to",10}{"resists",10}{"moves",7}{"parity win%",12}");
        foreach (var t in types)
        {
            var se = types.Count(d => GameData.Types.Effectiveness(t, d) > 1.0);
            var nve = types.Count(d => GameData.Types.Effectiveness(t, d) < 1.0);
            var weakTo = types.Count(a => GameData.Types.Effectiveness(a, t) > 1.0);
            var resists = types.Count(a => GameData.Types.Effectiveness(a, t) < 1.0);
            var moves = GameData.Moves.Count(m => m.Value.Type == t);

            var carriers = _parity.Where(p => GameData.GetSpecies(p.Key).Types.Contains(t) && p.Value.Played > 0).ToList();
            var wr = carriers.Count > 0
                ? carriers.Sum(c => (double)c.Value.Won) / carriers.Sum(c => c.Value.Played) * 100 : 0;
            Line($"{t,-9}{se,12}{nve,13}{weakTo,10}{resists,10}{moves,7}{wr,11:F1}%");
        }

        Line();
        // A type that is never super-effective is not automatically broken —
        // that is the plain slot every roster has, and Ash is it. What makes
        // one unplayable is being denied the compensation: no damage worth
        // having, or only one attack category so the split cannot price it.
        // Reporting the two separately is the difference between "by design"
        // and "nobody can use this", which one DEAD label ran together.
        Line("never-super-effective types — fine if they are paid for it, broken if not:");
        var ceiling = GameData.Moves.Values.Where(m => m.Power > 0).Max(m => m.Power);
        foreach (var t in types)
        {
            if (types.Any(d => GameData.Types.Effectiveness(t, d) > 1.0)) continue;

            var damaging = GameData.Moves.Values.Where(m => m.Type == t && m.Power > 0).ToList();
            var best = damaging.Count > 0 ? damaging.Max(m => m.Power) : 0;
            var cats = damaging.Select(m => m.Category).Distinct().Count();
            var carriers = Roster().Count(id => GameData.GetSpecies(id).Types.Contains(t));
            var verdict = best >= ceiling * 0.75 && cats > 1 ? "paid for" : "UNDER-PAID";

            Line($"  {t}: {verdict} — never super-effective, {types.Count(a => GameData.Types.Effectiveness(a, t) > 1.0)} " +
                 $"types weak to it, best damaging move {best} of a {ceiling} ceiling, " +
                 $"{cats} attack categor{(cats == 1 ? "y" : "ies")}, STAB for {carriers}");
        }

        Line();
        Line("attacker-primary-type vs defender-primary-type win rate at parity (from the parity sweep is not");
        Line("available per matchup; measured here directly):");
        var ids = Roster();
        var rng = new Random(5150);
        var grid = new Dictionary<(string, string), (int n, int w)>();
        for (var i = 0; i < 120000; i++)
        {
            var a = ids[rng.Next(ids.Count)];
            var b = ids[rng.Next(ids.Count)];
            var lvl = 10 + rng.Next(31);
            var r = BattleSim.Play(a, lvl, b, lvl, rng.Next());
            var key = (GameData.GetSpecies(a).PrimaryType, GameData.GetSpecies(b).PrimaryType);
            var cur = grid.GetValueOrDefault(key);
            grid[key] = (cur.n + 1, cur.w + (r.Outcome == "won" ? 1 : 0));
        }
        Line("        " + string.Join("", types.Select(t => $"{t.Substring(0, Math.Min(4, t.Length)),7}")));
        foreach (var a in types)
        {
            var row = new StringBuilder($"{a,-8}");
            foreach (var d in types)
            {
                var c = grid.GetValueOrDefault((a, d));
                row.Append(c.n > 30 ? $"{c.w * 100.0 / c.n,7:F0}" : $"{"-",7}");
            }
            Line(row.ToString());
        }
    }

    /// <summary>
    /// The chart isolated from stats: what each attacking type actually does
    /// against the 100 defending type combinations the roster really has, and
    /// what each species really takes. The win-rate matrix above cannot
    /// separate "this type is weak" from "the species that carry it are weak".
    /// </summary>
    private static void AttackTypeReach()
    {
        Head("5b. type reach against the real roster (chart only, stats excluded)");
        var types = GameData.Types.Colors.Keys.OrderBy(t => t).ToList();
        var roster = Roster().Select(id => GameData.GetSpecies(id)).ToList();

        Line($"{"attacking",-10}{"x2+",7}{"x1",7}{"x0.5-",8}{"mean mult",11}   best / worst target");
        foreach (var t in types)
        {
            var mults = roster.Select(sp => GameData.Types.Effectiveness(t, sp.Types)).ToList();
            var best = mults.Max();
            var worst = mults.Min();
            Line($"{t,-10}{mults.Count(m => m > 1),6:N0}{mults.Count(m => m == 1),7:N0}{mults.Count(m => m < 1),8:N0}" +
                 $"{mults.Average(),11:F3}   x{best:F2} / x{worst:F2}");
        }

        Line();
        Line($"{"defending",-10}{"hit x2+",9}{"x1",7}{"x0.5-",8}{"mean taken",12}");
        foreach (var t in types)
        {
            var carriers = roster.Where(sp => sp.Types.Contains(t)).ToList();
            if (carriers.Count == 0) continue;
            var mults = new List<double>();
            foreach (var atk in types)
            foreach (var sp in carriers) mults.Add(GameData.Types.Effectiveness(atk, sp.Types));
            Line($"{t,-10}{mults.Count(m => m > 1),8:N0}{mults.Count(m => m == 1),7:N0}{mults.Count(m => m < 1),8:N0}{mults.Average(),12:F3}" +
                 $"   ({carriers.Count} species)");
        }

        // How much of the roster's move budget is spent on a type that cannot
        // ever be super-effective.
        var deadTypes = types.Where(t => types.All(d => GameData.Types.Effectiveness(t, d) <= 1.0)).ToList();
        Line();
        foreach (var t in deadTypes)
        {
            var moves = GameData.Moves.Where(m => m.Value.Type == t).ToList();
            var learners = Roster().Count(id => GameData.GetSpecies(id).Learnset.Any(e => GameData.GetMove(e.Move).Type == t));
            var stabbers = Roster().Count(id => GameData.GetSpecies(id).Types.Contains(t));
            Line($"{t} is never super-effective: {moves.Count} moves " +
                 $"({moves.Count(m => m.Value.Power > 0)} damaging, best power {moves.Max(m => m.Value.Power)}), " +
                 $"learned by {learners} species, STAB for {stabbers}");
        }
    }

    // =====================================================================
    // 9. The Elari wall.
    // =====================================================================

    private static void ElariWall(Node host, int seeds)
    {
        Head($"6. the Elari difficulty wall ({seeds:N0} seeds per matchup)");

        // Tovak's team, from StoryBeats.TovakBattle: gravelkin L11 + monolith L13.
        Line("Tovak (first fight) fields gravelkin L11 and monolith L13.");
        foreach (var (foe, foeLevel) in new[] { ("monolith", 13), ("gravelkin", 11) })
        {
            foreach (var elariLevel in new[] { 11, 13, 15, 18 })
                Line($"  elari L{elariLevel} vs {foe} L{foeLevel}: " + Duel("elari", elariLevel, foe, foeLevel, seeds));
        }

        Line();
        Line("hits needed, at level parity 13 (mean roll, no crit):");
        Report("elari", "monolith", 13);
        Report("monolith", "elari", 13);

        Line();
        Line("pre-Tovak catch pool (lakeforest + route1 + circle_stone tables), each at L13 vs monolith L13:");
        var pool = new[] { "lakeforest", "route1", "circle_stone" }
            .SelectMany(m => GameData.GetMap(m).Encounters?.Table.Select(e => e.SpeciesId) ?? Enumerable.Empty<string>())
            .Concat(new[] { "elari" }).Distinct().OrderBy(s => s).ToList();

        var results = pool.Select(id => (id, line: Duel(id, 13, "monolith", 13, seeds / 4), wr: WinRate(id, 13, "monolith", 13, seeds / 4)))
                          .OrderByDescending(r => r.wr).ToList();
        foreach (var r in results) Line($"  {r.id,-16} {r.line}");
        Line($"  species that out-trade Monolith L13 (>50% wins): " +
             string.Join(", ", results.Where(r => r.wr > 0.5).Select(r => $"{r.id} {r.wr * 100:F0}%")));

        Line();
        Line("and vs Tovak's lead, gravelkin L11, at L13:");
        foreach (var id in pool)
            Line($"  {id,-16} {Duel(id, 13, "gravelkin", 11, seeds / 8)}");

        TovakAsPlayed(host, seeds / 20);
    }

    /// <summary>
    /// The first Elder as the player actually meets him: both his Wyldkin, in
    /// order, through the real scene, against parties someone could plausibly
    /// arrive with.
    ///
    /// Everything above this is a one-on-one duel, which is the wrong unit. The
    /// player is handed exactly one Wyldkin by the story — elari, at L5 — and
    /// five bond orbs, so what matters is not whether elari out-trades monolith
    /// (it does not, at 1%) but whether a party that has been catching things on
    /// the way in can take the fight. A solo row and a caught-a-team row answer
    /// two different questions and only the second one is the game.
    /// </summary>
    private static void TovakAsPlayed(Node host, int battles)
    {
        Line();
        Line($"the fight as played — gravelkin L11 then monolith L13, through BattleScene, {battles} runs each:");

        // Two pools, because they are two different players. Emberreach forks:
        // route1 south to the Circle and Tovak, lakeforest east to a dead end
        // that warps nowhere else and that no story beat sends anyone to. A
        // pool that mixes them measures a completionist and calls it the
        // critical path, which is how a fight with no answer on its own road
        // read as merely hard for so long.
        List<string> Catchable(params string[] maps) => maps
            .SelectMany(m => GameData.GetMap(m).Encounters?.Table.Select(e => e.SpeciesId)
                             ?? Enumerable.Empty<string>())
            .Distinct().OrderBy(s => s).ToList();

        var road = Catchable("route1", "circle_stone");
        var detour = Catchable("route1", "circle_stone", "lakeforest");

        void Party(string label, Func<Random, List<Wyldkin>> build)
        {
            var rng = new Random(90210);
            int won = 0, n = 0;
            for (var i = 0; i < battles; i++)
            {
                if (DrivOne(host, build(rng), World.StoryBeats.TovakTeam(13, rematch: false),
                            isDouble: false, rng.Next()).outcome == "won") won++;
                n++;
            }
            Line($"  {label,-52} win {won * 100.0 / Math.Max(1, n),5:F1}%");
        }

        Wyldkin Roll(Random rng, List<string> from, int level) =>
            Wyldkin.Create(from[rng.Next(from.Count)], level);

        List<Wyldkin> Team(Random rng, List<string> from, int elariLevel, int level, int caught)
        {
            var party = new List<Wyldkin> { Wyldkin.Create("elari", elariLevel) };
            for (var k = 0; k < caught; k++) party.Add(Roll(rng, from, level));
            return party;
        }

        Party("elari L13 alone (the story's only gift)", _ => new() { Wyldkin.Create("elari", 13) });
        Party("+ one caught on the road", rng => Team(rng, road, 13, 12, 1));
        Party("+ three caught on the road", rng => Team(rng, road, 13, 12, 3));
        Party("+ three caught, having detoured to Lake-Forest", rng => Team(rng, detour, 13, 12, 3));
        // Both answers by name, because the type being right is not the same
        // as the answer being usable: bogbloom has Thornburst at L12 and
        // puddlepup's Tidal Crash does not arrive until L14.
        Party("+ bogbloom L12 (Verdant answer, has Thornburst)", _ => new()
        {
            Wyldkin.Create("elari", 13), Wyldkin.Create("bogbloom", 12),
        });
        Party("+ puddlepup L12 (Tide answer, no Tidal Crash yet)", _ => new()
        {
            Wyldkin.Create("elari", 13), Wyldkin.Create("puddlepup", 12),
        });
        Party("+ three caught on the road, three levels over", rng => Team(rng, road, 16, 15, 3));

        // The driver mashes confirm and cycles moves at random; it never leads
        // with the right creature or switches on purpose. So read these against
        // each other, not as absolutes — the gap between the road row and the
        // detour row is the finding, and the by-name rows are the ceiling a
        // player who works the matchup out is playing for.
        Line("  (driver picks moves at random and never switches; compare the rows, not the absolutes)");
        Line($"  road pool: {string.Join(", ", road)}");
        Line($"  Stone answers on the road (Tide/Verdant): " +
             string.Join(", ", road.Where(id => GameData.GetSpecies(id).Types
                                                .Any(t => t is "Tide" or "Verdant")).DefaultIfEmpty("none")));
    }

    private static string Duel(string a, int la, string b, int lb, int seeds)
    {
        int won = 0, lost = 0, dko = 0;
        long turns = 0;
        for (var s = 0; s < seeds; s++)
        {
            var r = BattleSim.Play(a, la, b, lb, s);
            turns += r.Turns;
            if (r.Outcome == "won") won++; else if (r.Outcome == "lost") lost++; else dko++;
        }
        return $"win {won * 100.0 / seeds,5:F1}%  lose {lost * 100.0 / seeds,5:F1}%  dko {dko * 100.0 / seeds,4:F1}%  avg {turns / (double)seeds:F2} turns";
    }

    private static double WinRate(string a, int la, string b, int lb, int seeds)
    {
        var won = 0;
        for (var s = 0; s < seeds; s++) if (BattleSim.Play(a, la, b, lb, s).Outcome == "won") won++;
        return won / (double)seeds;
    }

    private static void Report(string attacker, string defender, int level)
    {
        var a = Wyldkin.Create(attacker, level);
        var d = Wyldkin.Create(defender, level);
        var best = 0;
        var detail = new List<string>();
        foreach (var slot in a.Moves)
        {
            var mv = GameData.GetMove(slot.MoveId);
            if (mv.Power <= 0) { detail.Add($"{slot.MoveId}(status)"); continue; }
            var dmg = Combat.CalcDamageSplit(a, d, slot.MoveId, new FixedRandom(0.5)).Damage;
            best = Math.Max(best, dmg);
            detail.Add($"{slot.MoveId} {dmg}");
        }
        var hits = best > 0 ? (int)Math.Ceiling(d.MaxHp / (double)best) : -1;

        // The same, on the pre-split path, so the split's contribution to this
        // matchup is visible rather than asserted.
        var bestLegacy = a.Moves.Where(s => GameData.GetMove(s.MoveId).Power > 0)
            .Select(s => Combat.CalcDamage(a, d, s.MoveId, new FixedRandom(0.5)).Damage)
            .DefaultIfEmpty(0).Max();
        var hitsLegacy = bestLegacy > 0 ? (int)Math.Ceiling(d.MaxHp / (double)bestLegacy) : -1;

        Line($"  {attacker} L{level} (atk {a.Atk}/spAtk {a.SpAtk}, {a.MaxHp} HP) vs {defender} " +
             $"(def {d.Def}/spDef {d.SpDef}, {d.MaxHp} HP): best hit {best} -> {hits} hits " +
             $"(pre-split: {bestLegacy} -> {hitsLegacy} hits).  [{string.Join(", ", detail)}]");
    }

    // =====================================================================
    // 10. AI quality.
    // =====================================================================

    private static void AiQuality(int battles)
    {
        Head("7. AI quality");
        var ids = Roster();

        // How noisy is "expected damage"? ScoreMove rolls a live crit and a
        // live 0.85-1.00 spread, so the same position can score differently.
        var flips = 0; var positions = 0; var suboptimal = 0;
        double evChosen = 0, evBest = 0;
        var rng = new Random(2468);
        for (var i = 0; i < 20000; i++)
        {
            var me = Wyldkin.Create(ids[rng.Next(ids.Count)], 10 + rng.Next(30));
            var foe = Wyldkin.Create(ids[rng.Next(ids.Count)], 10 + rng.Next(30));
            if (me.Moves.Count < 2) continue;
            positions++;

            // The move a noiseless expected-damage scorer would take.
            var bestId = ""; var bestEv = double.NegativeInfinity;
            foreach (var slot in me.Moves)
            {
                var mv = GameData.GetMove(slot.MoveId);
                var ev = mv.Power <= 0
                    ? 6.0
                    : Combat.CalcDamageSplit(me, foe, slot.MoveId, new FixedRandom(0.925)).Damage
                      * (mv.Accuracy / 100.0);
                if (ev > bestEv) { bestEv = ev; bestId = slot.MoveId; }
            }

            var seen = new HashSet<string>();
            double chosenEv = 0;
            for (var k = 0; k < 8; k++)
            {
                var pick = Combat.ChooseFoeMove(me, foe, new SystemRandom(i * 8 + k)) ?? "";
                seen.Add(pick);
                var pm = GameData.GetMove(pick);
                chosenEv += pm.Power <= 0
                    ? 0
                    : Combat.CalcDamageSplit(me, foe, pick, new FixedRandom(0.925)).Damage * (pm.Accuracy / 100.0);
            }
            evChosen += chosenEv / 8;
            evBest += bestEv;
            if (seen.Count > 1) flips++;
            if (!seen.Contains(bestId) || seen.Count > 1) suboptimal++;
        }
        Line($"of {positions:N0} sampled positions, {flips * 100.0 / positions:F1}% have the AI picking different moves " +
             $"across 8 rolls of the same position (ScoreMove rolls crit+spread live rather than taking an expectation)");
        Line($"{suboptimal * 100.0 / positions:F1}% do not always pick the accuracy-weighted best move");
        Line($"expected damage actually chosen {evChosen / positions:F2} vs best available {evBest / positions:F2} " +
             $"= {(1 - evChosen / evBest) * 100:F2}% of its own damage thrown away by the sampling noise");

        // In a double battle the same noise decides targeting. Two identical
        // targets should always draw the same answer; a sampled score splits
        // them, so the foes spread damage where focusing is strictly better.
        var splits = 0;
        for (var i = 0; i < 20000; i++)
        {
            var id = ids[rng.Next(ids.Count)];
            var lvl = 10 + rng.Next(30);
            var me = Wyldkin.Create(ids[rng.Next(ids.Count)], lvl);
            var targets = new List<Wyldkin> { Wyldkin.Create(id, lvl), Wyldkin.Create(id, lvl) };
            if (Combat.ChooseFoeAction(me, targets, new SystemRandom(i)).Target != 0) splits++;
        }
        Line($"with two identical targets on the field, the foe AI picks the second one " +
             $"{splits * 100.0 / 20000:F1}% of the time (target choice is scored on an expectation, " +
             "so anything above 0 means the noise is back in it)");

        // Status moves used to score a flat 6.0, which any damaging move beats
        // outright from about L10 — so the AI never picked one again, and Lull
        // went 583,649 choices without being used once. They are now scored as
        // a share of the attack the turn would otherwise have made, so the
        // question is no longer "at what level does this go dead" but "how
        // often is one actually chosen, and is it ever a wasted cast".
        Line();
        Line("status moves, scored against what the same turn could have hit for:");
        foreach (var lvl in new[] { 2, 3, 4, 5, 6, 8, 10, 15, 20, 30, 40 })
        {
            int carriers = 0, chosen = 0, wasted = 0;
            foreach (var id in ids)
            {
                var me = Wyldkin.Create(id, lvl);
                if (!me.Moves.Any(m => GameData.GetMove(m.MoveId).Power <= 0)) continue;
                carriers++;

                var healthy = Wyldkin.Create("cindermouse", lvl);
                if (Combat.ChooseFoeMove(me, healthy, new FixedRandom(0.5)) is { } pick
                    && GameData.GetMove(pick).Power <= 0) chosen++;

                // The same position with the condition already on the target:
                // picking a status move here is a turn thrown away, which is
                // how Toxin used to spend 84% of its casts.
                var afflicted = Wyldkin.Create("cindermouse", lvl);
                afflicted.Ailment = Ailment.Poison;
                if (Combat.ChooseFoeMove(me, afflicted, new FixedRandom(0.5)) is { } second
                    && GameData.GetMove(second).Power <= 0
                    && GameData.GetMove(second).Inflicts == Ailment.Poison) wasted++;
            }
            Line($"  L{lvl,-3} {carriers,3} carry one; chosen against a healthy target {chosen,3} " +
                 $"({(carriers > 0 ? chosen * 100.0 / carriers : 0),5:F1}%), re-cast onto an existing condition {wasted}");
        }

        // Head to head: the shipped AI against a policy that takes an
        // expectation instead of a sample and prefers a guaranteed kill.
        Line();
        var (shippedWins, n2) = PolicyDuel(battles, greedy: true);
        Line($"shipped AI vs a noiseless kill-preferring policy, level parity, {n2:N0} battles: " +
             $"shipped wins {shippedWins * 100.0 / n2:F1}% (50% would mean the AI is not exploitable by that idea)");
    }

    /// <summary>
    /// Plays the shipped <see cref="Combat.ChooseFoeMove"/> against an
    /// alternative policy in the same loop, so the only difference is the
    /// choice of move. Returns (wins for the shipped AI, battles played).
    /// </summary>
    private static (int, int) PolicyDuel(int battles, bool greedy)
    {
        var ids = Roster();
        var rng = new Random(13579);
        var wins = 0; var played = 0;

        for (var i = 0; i < battles; i++)
        {
            var aId = ids[rng.Next(ids.Count)];
            var bId = ids[rng.Next(ids.Count)];
            var lvl = 10 + rng.Next(31);
            var r = new SystemRandom(rng.Next());
            var a = Wyldkin.Create(aId, lvl);   // shipped AI
            var b = Wyldkin.Create(bId, lvl);   // challenger
            var settled = false;

            for (var turn = 1; turn <= TurnCap && !settled; turn++)
            {
                var aMove = Combat.ChooseFoeMove(a, b, r);
                var bMove = greedy ? Greedy(b, a) : Combat.ChooseFoeMove(b, a, r);
                if (aMove is null && bMove is null) break;

                var dummy = false;
                if (Combat.AttackerMovesFirst(a, b, r))
                {
                    Act(a, b, aMove, r, null, ref dummy);
                    if (!b.IsFainted) Act(b, a, bMove, r, null, ref dummy);
                }
                else
                {
                    Act(b, a, bMove, r, null, ref dummy);
                    if (!a.IsFainted) Act(a, b, aMove, r, null, ref dummy);
                }
                Residual(a, null);
                Residual(b, null);

                if (b.IsFainted && !a.IsFainted) { wins++; settled = true; }
                else if (a.IsFainted || b.IsFainted) settled = true;
            }
            played++;
        }
        return (wins, played);
    }

    /// <summary>Expectation instead of a sample, accuracy-weighted, and a
    /// guaranteed kill beats everything.</summary>
    private static string? Greedy(Wyldkin self, Wyldkin target)
    {
        string? best = null;
        var bestScore = double.NegativeInfinity;
        foreach (var slot in self.Moves)
        {
            if (!slot.Usable) continue;
            var mv = GameData.GetMove(slot.MoveId);
            double score;
            if (mv.Power <= 0)
            {
                score = target.Ailment == Ailment.None && mv.Inflicts != Ailment.None ? 8.0 : 0.5;
            }
            else
            {
                var low = Combat.CalcDamageSplit(self, target, slot.MoveId, new FixedRandom(0.85)).Damage;
                var mid = Combat.CalcDamageSplit(self, target, slot.MoveId, new FixedRandom(0.925)).Damage;
                score = mid * (mv.Accuracy / 100.0);
                if (low >= target.Hp) score += 10000 * (mv.Accuracy / 100.0);
            }
            if (score > bestScore) { bestScore = score; best = slot.MoveId; }
        }
        return best;
    }

    // =====================================================================
    // 11. Double battles, through the real scene.
    // =====================================================================

    private static void Doubles(Node host, int battles)
    {
        Head($"8. double battles through BattleScene ({battles * 6:N0} battles)");
        var ids = Roster();
        var rng = new Random(606060);
        var failures = new List<string>();
        var outcomes = new Dictionary<string, int>();
        var presses = new Dictionary<string, (long total, int n)>();
        var shapes = new Dictionary<string, int>();
        var xpSplit = 0; var xpAny = 0;

        // Six shapes, so the degrade paths a 3v3 sweep never reaches are
        // exercised: one usable party member against two, and two against one.
        var shapeList = new (bool dbl, int party, int team, string tag)[]
        {
            (false, 3, 3, "1v1 3-party"),
            (true,  3, 3, "2v2 3-party"),
            (true,  1, 3, "1v2 degrade"),
            (true,  3, 1, "2v1 degrade"),
            (true,  2, 2, "2v2 exact"),
            (true,  4, 4, "2v2 deep bench"),
        };

        for (var i = 0; i < battles; i++)
        foreach (var shape in shapeList)
        {
            var level = 10 + rng.Next(25);
            var party = Enumerable.Range(0, shape.party)
                .Select(k => Wyldkin.Create(ids[rng.Next(ids.Count)], Math.Max(2, level - k))).ToList();
            var team = Enumerable.Range(0, shape.team)
                .Select(k => Wyldkin.Create(ids[rng.Next(ids.Count)], Math.Max(2, level - k))).ToList();
            var seed = rng.Next();

            try
            {
                var r = DrivOne(host, party, team, shape.dbl, seed);
                outcomes[$"{shape.tag} {r.outcome}"] = outcomes.GetValueOrDefault($"{shape.tag} {r.outcome}") + 1;
                var p = presses.GetValueOrDefault(shape.tag);
                presses[shape.tag] = (p.total + r.presses, p.n + 1);
                shapes[shape.tag] = shapes.GetValueOrDefault(shape.tag) + 1;

                var wantAllies = shape.dbl ? Math.Min(2, shape.party) : 1;
                var wantFoes = shape.dbl ? Math.Min(2, shape.team) : 1;
                if (r.maxAllies != wantAllies)
                    failures.Add($"seed {seed} {shape.tag}: fielded {r.maxAllies} allies, expected {wantAllies}");
                if (r.maxFoes != wantFoes)
                    failures.Add($"seed {seed} {shape.tag}: fielded {r.maxFoes} foes, expected {wantFoes}");
                if (r.outcome == "won")
                {
                    xpAny++;
                    if (r.earners == 0) failures.Add($"seed {seed} {shape.tag}: a win paid XP to nobody");
                    if (r.topEarners > 1) xpSplit++;
                }
                if (r.negative) failures.Add($"seed {seed} {shape.tag}: HP or sleep counter went out of range");
            }
            catch (Exception ex)
            {
                failures.Add($"seed {seed} {shape.tag}: {ex.Message}");
            }
            if (failures.Count > 25) break;
        }

        Line($"failures: {failures.Count}");
        foreach (var f in failures.Take(25)) Line("  " + f);
        foreach (var (k, v) in presses.OrderBy(k => k.Key))
            Line($"  {k,-16} n={v.n,6:N0}  mean {v.total / (double)v.n,6:F1} inputs");
        foreach (var (k, v) in outcomes.OrderBy(k => k.Key))
            Line($"  {k,-26} {v,6:N0}");
        Line($"wins that paid the field share to two party members: {xpSplit:N0} of {xpAny:N0} wins " +
             $"(every win pays the whole party; the bench takes {BattleScene.BenchXpShare:P0} of the field share)");

        FocusFire(host, battles);
        RedirectCheck(host);
    }

    /// <summary>
    /// Both foes in a 2v2 score every (move, target) pair and ties fall to
    /// target 0, so they concentrate. Does the player's targeting choice
    /// account for the 2v2 win rate being well below the 1v1 one? Same parties,
    /// same seeds, only the player's target selection differs.
    /// </summary>
    private static void FocusFire(Node host, int battles)
    {
        Line();
        var ids = Roster();
        foreach (var spread in new[] { true, false })
        {
            var rng = new Random(414243);
            var won = 0; var n = 0;
            for (var i = 0; i < battles; i++)
            {
                var level = 10 + rng.Next(25);
                var party = Enumerable.Range(0, 3).Select(k => Wyldkin.Create(ids[rng.Next(ids.Count)], Math.Max(2, level - k))).ToList();
                var team = Enumerable.Range(0, 3).Select(k => Wyldkin.Create(ids[rng.Next(ids.Count)], Math.Max(2, level - k))).ToList();
                var seed = rng.Next();
                var r = DrivOne(host, party, team, isDouble: true, seed, spreadTargets: spread);
                n++;
                if (r.outcome == "won") won++;
            }
            Line($"2v2, player {(spread ? "spreading" : "concentrating on slot 0")}: " +
                 $"win {won * 100.0 / n:F1}% over {n:N0} battles");
        }

        // Mirror matches: the player's party is a copy of the foe's team, so
        // the only thing left that can move the win rate off 50% is the
        // difference between the harness's random driver and the foe AI — and
        // whether the 1v1 and 2v2 numbers differ tells us whether doubles cost
        // the player anything structural on top of that.
        foreach (var dbl in new[] { false, true })
        {
            var rng = new Random(515253);
            var won = 0; var n = 0;
            for (var i = 0; i < battles; i++)
            {
                var level = 10 + rng.Next(25);
                var picks = Enumerable.Range(0, 3).Select(k => (id: ids[rng.Next(ids.Count)], lvl: Math.Max(2, level - k))).ToList();
                var party = picks.Select(p => Wyldkin.Create(p.id, p.lvl)).ToList();
                var team = picks.Select(p => Wyldkin.Create(p.id, p.lvl)).ToList();
                var r = DrivOne(host, party, team, dbl, rng.Next());
                n++;
                if (r.outcome == "won") won++;
            }
            Line($"mirror match ({(dbl ? "2v2" : "1v1")}), identical teams: player wins {won * 100.0 / n:F1}% over {n:N0} " +
                 "(50% would mean the two drivers are equally good)");
        }

        // Fully symmetric: four copies of one species, one move each, the
        // player never cycling move or target. Nothing is left that a policy
        // could differ on, so anything away from 50% is structural.
        foreach (var (dbl, size, noEvo) in new[] { (false, 1, true), (false, 2, true), (true, 2, true),
                                                   (false, 2, false), (true, 2, false) })
        {
            var rng = new Random(616263);
            var won = 0; var n = 0;
            for (var i = 0; i < battles; i++)
            {
                var id = ids[rng.Next(ids.Count)];
                var lvl = 15 + rng.Next(20);
                // A party member already past its evolution threshold changes
                // form the moment it earns any XP, mid-battle — and only the
                // player's side earns XP. Excluded here so the symmetry test
                // measures the turn loop rather than that.
                if (noEvo && Wyldkin.Create(id, lvl).PendingEvolution() is not null) continue;
                var party = OneMoveTeam(id, lvl, size);
                var team = OneMoveTeam(id, lvl, size);
                if (party is null || team is null) continue;
                var r = DrivOne(host, party, team, dbl, rng.Next(), spreadTargets: false, cycleMoves: false);
                n++;
                if (r.outcome == "won") won++;
            }
            Line($"symmetric {(dbl ? "2v2" : "1v1")}, {size} a side, " +
                 $"{(noEvo ? "no mid-battle evolution possible" : "any species          ")}: " +
                 $"player wins {won * 100.0 / n:F1}% over {n:N0}");
        }

        // How much of the roster is in that state at all, and what it is worth.
        var overLevelled = 0;
        for (var lvl = 15; lvl < 35; lvl++)
            overLevelled += ids.Count(id => Wyldkin.Create(id, lvl).PendingEvolution() is not null);
        Line($"species/level pairs in L15-34 where a freshly-created Wyldkin is already past its evolution " +
             $"threshold: {overLevelled:N0} of {ids.Count * 20:N0}");

        TieBreak();
    }

    /// <summary>
    /// A team whose members know exactly one damaging move, with PP no battle
    /// can exhaust — running dry would only measure the softlock in section 9,
    /// not the symmetry this is for. Null when the species has no damaging
    /// move at that level.
    /// </summary>
    /// <summary>
    /// A team of identical creatures cut down to one damaging move with
    /// unlimited uses. Shared with DoubleBattleCheck, which asserts on the
    /// symmetry this is the only way to set up.
    /// </summary>
    internal static List<Wyldkin>? OneMoveTeam(string id, int level, int count)
    {
        var team = new List<Wyldkin>();
        for (var k = 0; k < count; k++)
        {
            var w = Wyldkin.Create(id, level);
            var keep = w.Moves.FindIndex(m => GameData.GetMove(m.MoveId).Power > 0);
            if (keep < 0) return null;
            var only = w.Moves[keep];
            w.Moves.Clear();
            w.Moves.Add(only);
            only.Pp = 9999;
            team.Add(w);
        }
        return team;
    }

    /// <summary>
    /// BattleScene.OrderBySpeed is an insertion sort whose comparator flips a
    /// coin on a tie. That is uniform for two actors and is not for four: an
    /// element inserted from the right stops at distance k with probability
    /// 2^-(k+1), so late entries in the queue — which are always the foes —
    /// are biased toward acting last. Replayed here (the six lines are a copy
    /// of OrderBySpeed's loop) rather than asserted.
    /// </summary>
    private static void TieBreak()
    {
        Line();
        var rng = new SystemRandom(99);
        var first = new int[4];
        const int n = 200000;
        for (var t = 0; t < n; t++)
        {
            var q = new[] { 0, 1, 2, 3 };       // P0, P1, F0, F1 in queue order
            for (var i = 1; i < q.Length; i++)
                for (var j = i; j > 0; j--)
                {
                    if (rng.NextDouble() < 0.5) break;      // the all-speeds-equal case
                    (q[j], q[j - 1]) = (q[j - 1], q[j]);
                }
            first[q[0]]++;
        }
        Line("turn order when all four combatants have identical speed (OrderBySpeed's tie-break, replayed):");
        Line($"  P(acts first)  ally0 {first[0] * 100.0 / n:F2}%  ally1 {first[1] * 100.0 / n:F2}%  " +
             $"foe0 {first[2] * 100.0 / n:F2}%  foe1 {first[3] * 100.0 / n:F2}%   (uniform would be 25% each)");

        // How often the tie actually comes up: identical Spd at identical level.
        var ids = Roster();
        var ties = 0; var pairs = 0;
        for (var i = 0; i < ids.Count; i++)
        for (var j = i + 1; j < ids.Count; j++)
        for (var lvl = 10; lvl <= 40; lvl += 10)
        {
            pairs++;
            if (Wyldkin.Create(ids[i], lvl).Spd == Wyldkin.Create(ids[j], lvl).Spd) ties++;
        }
        Line($"  exact speed ties across {pairs:N0} same-level species pairs: {ties * 100.0 / pairs:F2}%");
    }

    /// <summary><c>earners</c> is anyone whose XP moved, which since XP went
    /// party-wide is the whole party on any win; <c>topEarners</c> is how many
    /// took the biggest cut, which is the field share and therefore how many
    /// the player actually had out when the foe fell.</summary>
    private readonly record struct Drive(string outcome, int presses, int maxAllies, int maxFoes,
                                         int earners, int topEarners, bool negative);

    private static Drive DrivOne(Node host, List<Wyldkin> party, List<Wyldkin> team, bool isDouble, int seed,
                                 bool spreadTargets = true, bool cycleMoves = true)
    {
        var state = GameState.NewGame();
        foreach (var w in party) state.AddWyldkin(w);
        var before = state.LiveParty.ToDictionary(w => w, w => w.XpSnapshot);

        var scene = new BattleScene
        {
            State = state,
            Rng = new SystemRandom(seed),
            Setup = new BattleSetup { Foes = team, IsWild = false, IsDouble = isDouble, TrainerName = "Auditor" },
        };
        host.AddChild(scene);
        int maxA = 0, maxF = 0, pressed = 0;
        var negative = false;
        try
        {
            while (scene.CurrentPhase != BattleScene.Phase.Over && pressed < 6000)
            {
                maxA = Math.Max(maxA, scene.AlliesOut);
                maxF = Math.Max(maxF, scene.FoesOut);
                if (cycleMoves && scene.CurrentPhase == BattleScene.Phase.ChooseMove)
                    for (var k = 0; k < (seed + pressed) % 4; k++) scene.Move(1);
                if (spreadTargets && scene.CurrentPhase == BattleScene.Phase.ChooseTarget && (seed + pressed) % 2 == 1)
                    scene.Move(1);
                foreach (var w in scene.OnFieldNow)
                    if (w.Hp < 0 || w.Hp > w.MaxHp || (w.Ailment != Ailment.Sleep && w.SleepTurns > 0)) negative = true;
                scene.OnConfirm();
                pressed++;
            }
            if (scene.CurrentPhase != BattleScene.Phase.Over)
                throw new InvalidOperationException($"did not finish within 6000 inputs (phase {scene.CurrentPhase})");
            foreach (var w in state.LiveParty.Concat(team))
                if (w.Hp < 0 || w.Hp > w.MaxHp || (w.Ailment != Ailment.Sleep && w.SleepTurns > 0)) negative = true;
            var gains = state.LiveParty.Select(w => w.XpSnapshot - before.GetValueOrDefault(w)).ToList();
            var best = gains.DefaultIfEmpty(0).Max();
            return new Drive(scene.Outcome, pressed, maxA, maxF,
                             gains.Count(g => g > 0), gains.Count(g => g > 0 && g == best), negative);
        }
        finally
        {
            host.RemoveChild(scene);
            scene.QueueFree();
        }
    }

    /// <summary>
    /// When the chosen target dies before an ally's turn comes round, the hit
    /// must fall on the survivor rather than being spent on a corpse. Set up a
    /// 2v2 the allies one-shot and prove the second foe took damage on the same
    /// turn the first one fell.
    /// </summary>
    private static void RedirectCheck(Node host)
    {
        Line();
        var redirected = 0; var trials = 0; var bothDown = 0;
        for (var seed = 0; seed < 400; seed++)
        {
            var state = GameState.NewGame();
            state.AddWyldkin(Wyldkin.Create("infernat", 40));
            state.AddWyldkin(Wyldkin.Create("monolith", 40));
            var foes = new List<Wyldkin> { Wyldkin.Create("cindermouse", 3), Wyldkin.Create("cindermouse", 3) };

            var scene = new BattleScene
            {
                State = state,
                Rng = new SystemRandom(seed),
                Setup = new BattleSetup { Foes = foes, IsWild = false, IsDouble = true, TrainerName = "Auditor" },
            };
            host.AddChild(scene);
            try
            {
                // Always aim at slot 0, so the second attacker's target is the
                // one the first attacker just killed.
                var pressed = 0;
                while (scene.CurrentPhase != BattleScene.Phase.Over && pressed < 400) { scene.OnConfirm(); pressed++; }
                trials++;
                if (foes[0].IsFainted && foes[1].IsFainted) bothDown++;
                if (foes[1].Hp < foes[1].MaxHp) redirected++;
            }
            finally { host.RemoveChild(scene); scene.QueueFree(); }
        }
        Line($"redirect: over {trials} 2v2s where both allies aim at foe slot 0 and one-shot it, " +
             $"the second foe took damage in {redirected} ({redirected * 100.0 / trials:F0}%), " +
             $"both foes down in {bothDown} ({bothDown * 100.0 / trials:F0}%)");
    }

    // =====================================================================
    // 12. Reachable states the smoke test never enters.
    // =====================================================================

    private static void BagProbes(Node host)
    {
        Head("9. bag and dead-end probes inside a real BattleScene");

        // --- every item kind, selected from the battle bag ----------------
        Line("selecting one of each item kind from the in-battle bag:");
        foreach (var id in new[] { "salve", "mendingkit", "purgevial", "scaldwrap", "weftbrew",
                                   "forgetonic", "revivebrand", "bondorb", "emberplate", "ashveil" })
        {
            if (!GameData.Items.ContainsKey(id)) { Line($"  {id,-14} (no such item)"); continue; }
            Line("  " + ItemProbe(host, id));
        }

        // --- an in-battle revive on a sleeping party member ---------------
        Line();
        Line(ReviveProbe(host));

        // --- no usable PP, trainer battle, nothing in the bag -------------
        Line();
        Line(NoPpProbe(host));

        // --- what a trainer's own bag is worth in turns --------------------
        Line();
        TrainerBagProbe(host);
    }

    /// <summary>
    /// What stocking a trainer with restoratives actually buys, in turns.
    ///
    /// Section 3's level-parity band is the wild-encounter number and must not
    /// move; this is the other end — a boss fight — and it is the only figure
    /// in the audit that is supposed to move when <see cref="FoeBag"/> is
    /// stocked. Driven through a real <see cref="BattleScene"/>, at level
    /// parity and in a mirror match, so the stock is the only difference
    /// between the rows.
    /// </summary>
    private static void TrainerBagProbe(Node host)
    {
        const string fixture = "monolith";
        const int seeds = 60;

        Line($"a trainer's own bag, {fixture} L34 vs {fixture} L30 (FoeBagCheck's fixture), " +
             $"{seeds} seeds each. Section 3's numbers are wild encounters and must not move; " +
             "these are the boss end, and are the only figures here meant to:");

        if (FoeBagCheck.BestMoveTeam(fixture, 30) is null)
        {
            Line($"  no fixture available ({fixture})");
            return;
        }

        foreach (var (restorative, stock) in new[]
                 {
                     ("greatersalve", 0), ("greatersalve", 1), ("greatersalve", 2),
                     ("greatersalve", 4), ("grandsalve", 2), ("fullsalve", 2),
                 })
        {
            if (!GameData.Items.ContainsKey(restorative)) { Line($"  no item '{restorative}'"); continue; }

            long turns = 0;
            var spent = 0;
            var emptied = 0;
            var wins = 0;

            for (var seed = 0; seed < seeds; seed++)
            {
                var state = new GameState();
                foreach (var w in FoeBagCheck.BestMoveTeam(fixture, 34)!) state.AddWyldkin(w);
                var bag = new FoeBag();
                if (stock > 0) bag[restorative] = stock;

                var scene = new BattleScene
                {
                    State = state,
                    Rng = new SystemRandom(seed),
                    Setup = new BattleSetup
                    {
                        Foes = FoeBagCheck.BestMoveTeam(fixture, 30)!,
                        IsWild = false, TrainerName = "Auditor", FoeItems = bag,
                    },
                };
                host.AddChild(scene);
                try
                {
                    var pressed = 0;
                    while (scene.CurrentPhase != BattleScene.Phase.Over && pressed++ < 4000)
                        scene.OnConfirm();
                    turns += scene.TurnsTaken;
                    if (scene.Outcome == "won") wins++;
                }
                finally { host.RemoveChild(scene); scene.QueueFree(); }

                spent += bag.Spent;
                if (stock > 0 && bag.IsEmpty) emptied++;
            }

            Line($"  {stock} x {GameData.GetItem(restorative).Name,-12} " +
                 $"mean {turns / (double)seeds,5:F2} turns   " +
                 $"items spent {spent,3}/{stock * seeds,3}   ran dry in {emptied,2}/{seeds}   " +
                 $"player wins {wins * 100.0 / seeds,5:F1}%");
        }
    }

    /// <summary>
    /// Puts exactly one item in the bag, opens the bag in a real battle and
    /// confirms on it, then reports what changed. Everything the switch in
    /// <see cref="BattleScene"/> does not have a case for should show up here
    /// as "nothing happened".
    /// </summary>
    private static string ItemProbe(Node host, string itemId)
    {
        var state = GameState.NewGame();
        foreach (var k in state.Bag.Keys.ToList()) state.Bag.Remove(k);
        state.GiveItem(itemId);

        var mine = Wyldkin.Create("cindermouse", 30);
        mine.Hp = 1;
        mine.Ailment = Ailment.Burn;
        mine.Moves[0].Pp = 0;
        state.AddWyldkin(mine);

        var scene = new BattleScene
        {
            State = state,
            Rng = new SystemRandom(7),
            Setup = new BattleSetup { Foes = { Wyldkin.Create("cindermouse", 2) }, IsWild = false, TrainerName = "Auditor" },
        };
        host.AddChild(scene);
        try
        {
            // Opener message -> menu.
            while (scene.CurrentPhase == BattleScene.Phase.Message) scene.OnConfirm();
            scene.Move(1);              // Fight -> Bag
            scene.OnConfirm();          // open the bag
            var opened = scene.CurrentPhase;
            var hpBefore = mine.Hp;
            var ailBefore = mine.Ailment;
            var ppBefore = mine.Moves[0].Pp;
            var countBefore = state.ItemCount(itemId);
            scene.OnConfirm();          // confirm on the single item

            var effects = new List<string>();
            if (state.ItemCount(itemId) != countBefore) effects.Add("consumed");
            if (mine.Hp != hpBefore) effects.Add($"HP {hpBefore}->{mine.Hp}");
            if (mine.Ailment != ailBefore) effects.Add($"ailment {ailBefore}->{mine.Ailment}");
            if (mine.Moves[0].Pp != ppBefore) effects.Add($"PP {ppBefore}->{mine.Moves[0].Pp}");
            if (scene.CurrentPhase != opened) effects.Add($"phase {opened}->{scene.CurrentPhase}");

            return $"{itemId,-14} kind={GameData.GetItem(itemId).Kind,-8} " +
                   (effects.Count == 0 ? "NOTHING HAPPENED — silent no-op" : string.Join(", ", effects));
        }
        finally { host.RemoveChild(scene); scene.QueueFree(); }
    }

    private static string ReviveProbe(Node host)
    {
        var state = GameState.NewGame();
        foreach (var k in state.Bag.Keys.ToList()) state.Bag.Remove(k);
        state.GiveItem("revivebrand");

        var lead = Wyldkin.Create("monolith", 40);
        var sleeper = Wyldkin.Create("cindermouse", 20);
        sleeper.Ailment = Ailment.Sleep;
        sleeper.SleepTurns = 3;
        sleeper.Hp = 0;                  // asleep when it fainted
        state.AddWyldkin(lead);
        state.AddWyldkin(sleeper);

        var scene = new BattleScene
        {
            State = state,
            Rng = new SystemRandom(11),
            Setup = new BattleSetup { Foes = { Wyldkin.Create("cindermouse", 2) }, IsWild = false, TrainerName = "Auditor" },
        };
        host.AddChild(scene);
        try
        {
            while (scene.CurrentPhase == BattleScene.Phase.Message) scene.OnConfirm();
            scene.Move(1);
            scene.OnConfirm();
            scene.OnConfirm();
            var pressed = 0;
            while (scene.CurrentPhase != BattleScene.Phase.Over && pressed++ < 200) scene.OnConfirm();

            var orphaned = sleeper.Ailment != Ailment.Sleep && sleeper.SleepTurns > 0;
            return $"in-battle revive on a sleeping party member: HP {sleeper.Hp}/{sleeper.MaxHp}, " +
                   $"ailment {sleeper.Ailment}, sleep counter {sleeper.SleepTurns} — " +
                   (orphaned
                       ? "ORPHANED SLEEP COUNTER (BattleSim.Assert and DoubleBattleCheck.Assert both call this a failure)"
                       : "clean");
        }
        finally { host.RemoveChild(scene); scene.QueueFree(); }
    }

    private static string NoPpProbe(Node host)
    {
        var state = GameState.NewGame();
        foreach (var k in state.Bag.Keys.ToList()) state.Bag.Remove(k);

        var mine = Wyldkin.Create("cindermouse", 20);
        foreach (var m in mine.Moves) m.Pp = 0;
        state.AddWyldkin(mine);

        var scene = new BattleScene
        {
            State = state,
            Rng = new SystemRandom(13),
            Setup = new BattleSetup { Foes = { Wyldkin.Create("monolith", 20) }, IsWild = false, TrainerName = "Auditor" },
        };
        host.AddChild(scene);
        try
        {
            var pressed = 0;
            var menuSeen = new HashSet<BattleScene.Phase>();
            while (scene.CurrentPhase != BattleScene.Phase.Over && pressed < 3000)
            {
                menuSeen.Add(scene.CurrentPhase);
                // Try every menu entry in turn, which is everything a player can do.
                if (scene.CurrentPhase == BattleScene.Phase.Menu) scene.Move(1);
                scene.OnConfirm();
                pressed++;
            }
            return $"last party member with 0 PP on all moves, trainer battle, empty bag: " +
                   (scene.CurrentPhase == BattleScene.Phase.Over
                       ? $"battle ended '{scene.Outcome}' after {pressed} inputs"
                       : $"SOFTLOCK — {pressed} inputs and the battle never ends (phases reachable: " +
                         $"{string.Join(", ", menuSeen)}); HP still {mine.Hp}/{mine.MaxHp}");
        }
        finally { host.RemoveChild(scene); scene.QueueFree(); }
    }
}
