/* Ashvale — legacy data porter.
 *
 * Reads the legacy vanilla-JS data files in legacy-web/js/data/ and emits clean
 * JSON into game/data/ for the Godot C# build to consume.
 *
 * Deliberately DROPS the legacy sprite payloads (`px`, `pal`): those are the
 * 16x16 template-stamped art the overhaul replaces. See design/00-ART-DIRECTION.md.
 *
 * Deliberately ADDS machine-readable design fields derived from the bible:
 *   stage        1 | 2 | 3            position in its evolution line
 *   lineLength   1..3                 how many forms the line has
 *   isFinal      bool                 final form of a line (drives resolution)
 *   resolution   32 | 64 | 128        sprite canvas per design/00 §7
 *   evolvesFrom  id | null            reverse link the legacy data lacked
 *   base.spAtk   int                  special offence  \  derived, see
 *   base.spDef   int                  special defence  /  deriveSpecialStats
 *
 * Usage:  node tools/port_data.js
 */
'use strict';

const fs = require('fs');
const vm = require('vm');
const path = require('path');

const ROOT = path.resolve(__dirname, '..');
const SRC = path.join(ROOT, 'legacy-web', 'js', 'data');
const OUT = path.join(ROOT, 'game', 'data');

// Elites get the final-form budget even though they do not evolve.
// Corium is the documented exception to every rule (design/03).
const ELITES = { elari: 64, monolith: 64, verdania: 64 };
const CORIUM_RES = 128;

function loadLegacy() {
  const ctx = {
    A: { data: {}, Gfx: {}, util: {}, game: {}, State: {} },
    console, Math, JSON, Object, Array, String, Number, parseInt, parseFloat, isNaN,
  };
  vm.createContext(ctx);
  // Order matters: wyldkin before sprites; sprites_gen must not clobber sprites.
  const files = ['types.js', 'moves.js', 'wyldkin.js', 'wyldkin_gen.js', 'items.js', 'quests.js', 'maps.js'];
  for (const f of files) {
    const p = path.join(SRC, f);
    if (!fs.existsSync(p)) throw new Error('missing legacy data file: ' + p);
    vm.runInContext(fs.readFileSync(p, 'utf8'), ctx, { filename: f });
  }
  return ctx.A.data;
}

/* Special attack and special defence, which the legacy data has no field for.
 *
 * The legacy build carried one Atk and one Def and threw every move at them,
 * which made `move.cat` decorative. Reviving it needs two more stats for 100
 * species, and inventing 200 numbers by hand would be unreviewable and
 * unreproducible. So both are DERIVED from data that already exists, which
 * means re-running the porter reproduces them exactly:
 *
 *   typeLean(T)     2 * (spec damaging moves of type T / all damaging moves of
 *                   type T) - 1, straight out of moves.js. Ash and Stone come
 *                   out fully physical (-1), Memory fully special (+1), the
 *                   other six sit at +0.33 or -0.33.
 *   typeLean(S)     mean typeLean over the species' own types.
 *   learnLean(S)    the same measure over the distinct damaging moves in the
 *                   species' learnset — a creature that learns mostly special
 *                   moves should have the stat to use them. Falls back to
 *                   typeLean for a species whose learnset is all status.
 *   offenceLean     clamp(0.6*learnLean + 0.4*typeLean, -1, 1). Weighted toward
 *                   the learnset, because that is what the creature throws.
 *   defenceLean     typeLean alone. A learnset says how a creature attacks and
 *                   nothing at all about how it takes a hit.
 *   spread(stage)   0.22 + 0.06*(stage-1). A line specialises as it evolves,
 *                   so a third form leans further from its physical stat than
 *                   the hatchling it grew out of.
 *
 *   spAtk = round(atk * (1 + spread * offenceLean))
 *   spDef = round(def * (1 + spread * defenceLean))
 *
 * atk and def are deliberately left alone. The formula fixture pins both, and
 * the physical damage path has to stay byte-identical to legacy.
 */
/* Ash's one special move.
 *
 * Ash is the roster's plain type — it carries Tackle, Scratch and all five
 * generic status moves, and it is never super-effective against anything.
 * That much is deliberate and fine; it is the Normal slot. What is not fine is
 * that both of its damaging moves are physical, which makes Ash the only type
 * in the game with a typeLean of exactly -1, and deriveSpecialStats reads that
 * lean to price every Ash-typed species' SpAtk. So the split quietly taxed all
 * seven of them: sableguard lost 6.0% of its L25 output, the worst figure on
 * the roster, and dustcrow, sootmoth and pallreign all lost 3.5-3.7% against a
 * roster mean of +2.2%. Their real damage comes from their second type, and
 * the split priced those spec moves off a SpAtk that Ash had dragged down.
 *
 * One special move fixes all of it at once: Ash's lean moves from -1 to -1/3,
 * the seven carriers stop being taxed, the type gets a damaging option above
 * power 40, and SpAtk finally reaches a type the split could not touch.
 *
 * Power 65 rather than the 75-82 the other types top out at, because a type
 * that is never resisted into x0.5 by anything but Stone and never rewarded
 * with x2 should trade peak damage for reliability.
 */
function strengthenAsh(data) {
  const { moves, wyldkin, types } = data;

  const ashRow = types.chart.Ash || {};
  if (Object.values(ashRow).some((v) => v > 1)) {
    throw new Error('Ash has a super-effective matchup now — the premise of this fixup is stale');
  }

  const ashDamaging = Object.values(moves).filter((m) => m.type === 'Ash' && m.power > 0);
  if (ashDamaging.some((m) => m.cat === 'spec')) {
    throw new Error('Ash already has a special move — fixup is stale');
  }
  const best = Math.max(...ashDamaging.map((m) => m.power));
  if (best !== 40) throw new Error(`Ash's best damaging move is ${best}, expected 40 — fixup is stale`);
  if (moves.chokedust) throw new Error("move 'chokedust' already exists — fixup is stale");

  moves.chokedust = {
    name: 'Choke Dust',
    type: 'Ash',
    power: 65,
    acc: 95,
    pp: 15,
    cat: 'spec',
    desc: 'A drifting grey lungful that settles in the chest.',
  };

  // Given to the Ash-typed species, or it is one more table nobody reads.
  // Four levels past whatever they already learn last, so it lands as a
  // late addition rather than displacing a starting move.
  const taught = [];
  for (const [id, s] of Object.entries(wyldkin)) {
    if (!s.types.includes('Ash') || !(s.learnset || []).length) continue;
    const top = Math.max(...s.learnset.map((e) => e.lvl));
    s.learnset.push({ lvl: Math.max(16, top + 4), move: 'chokedust' });
    taught.push(id);
  }
  if (!taught.length) throw new Error('no Ash-typed species to teach Choke Dust to — fixup is stale');

  return `added Choke Dust (Ash, spec 65), taught to ${taught.length}: ${taught.join(', ')}`;
}

function deriveSpecialStats(wyldkin, moves, stageOf) {
  const perType = {};
  for (const m of Object.values(moves)) {
    if (m.power <= 0) continue;
    const t = (perType[m.type] = perType[m.type] || { phys: 0, spec: 0 });
    if (m.cat === 'spec') t.spec++; else t.phys++;
  }
  const typeLean = {};
  for (const [t, c] of Object.entries(perType)) typeLean[t] = 2 * c.spec / (c.spec + c.phys) - 1;

  const clamp = (v, lo, hi) => Math.max(lo, Math.min(hi, v));
  const out = {};
  for (const [id, s] of Object.entries(wyldkin)) {
    const tLean = s.types.reduce((a, t) => a + (typeLean[t] ?? 0), 0) / s.types.length;

    const damaging = [...new Set((s.learnset || []).map((e) => e.move))]
      .filter((m) => moves[m] && moves[m].power > 0);
    const lLean = damaging.length
      ? 2 * damaging.filter((m) => moves[m].cat === 'spec').length / damaging.length - 1
      : tLean;

    const spread = 0.22 + 0.06 * (stageOf(id) - 1);
    out[id] = {
      spAtk: Math.max(1, Math.round(s.base.atk * (1 + spread * clamp(0.6 * lLean + 0.4 * tLean, -1, 1)))),
      spDef: Math.max(1, Math.round(s.base.def * (1 + spread * tLean))),
    };
  }
  return { special: out, typeLean };
}

/* The derivation is only trustworthy if the spread it produces is boring: no
 * species wildly off its physical anchor, and roster means close enough to
 * today's that the split redistributes damage rather than inflating it. */
function reportSpecialStats(species, typeLean) {
  const vals = Object.values(species);
  const mean = (f) => vals.reduce((a, s) => a + f(s), 0) / vals.length;
  const mAtk = mean((s) => s.base.atk), mSpAtk = mean((s) => s.base.spAtk);
  const mDef = mean((s) => s.base.def), mSpDef = mean((s) => s.base.spDef);

  const ratios = vals.flatMap((s) => [s.base.spAtk / s.base.atk, s.base.spDef / s.base.def]);
  const lo = Math.min(...ratios), hi = Math.max(...ratios);

  console.log('\nspecial stats (derived — see deriveSpecialStats):');
  console.log('  typeLean: ' + Object.keys(typeLean).sort()
    .map((t) => `${t} ${typeLean[t] >= 0 ? '+' : ''}${typeLean[t].toFixed(2)}`).join(', '));
  console.log(`  mean atk ${mAtk.toFixed(1)} -> spAtk ${mSpAtk.toFixed(1)}   ` +
              `mean def ${mDef.toFixed(1)} -> spDef ${mSpDef.toFixed(1)}`);
  console.log(`  per-species ratio to its physical anchor: ${lo.toFixed(2)}..${hi.toFixed(2)}`);

  const fail = [];
  if (lo < 0.6 || hi > 1.4) fail.push(`ratio out of the 0.60..1.40 band (${lo.toFixed(2)}..${hi.toFixed(2)})`);
  if (Math.abs(mSpAtk - mAtk) / mAtk > 0.1) fail.push('mean spAtk drifted >10% from mean atk');
  if (Math.abs(mSpDef - mDef) / mDef > 0.1) fail.push('mean spDef drifted >10% from mean def');
  for (const s of vals)
    if (s.base.spAtk < 1 || s.base.spDef < 1) fail.push(`${s.id} has a non-positive special stat`);

  if (fail.length) {
    console.error('\nFAIL: derived special stats are not sane:');
    for (const f of fail) console.error('  ' + f);
    process.exit(1);
  }
}

/* Evolution lines, walked once. The legacy data only stores the forward `evo`
 * link, so stage, line length and the root have to be derived; both
 * enrichSpecies and rescaleEvolutions need the same derivation. */
function lineIndex(wyldkin) {
  const ids = Object.keys(wyldkin);

  const evolvesFrom = {};
  for (const id of ids) {
    const evo = wyldkin[id].evo;
    if (evo && evo.to) evolvesFrom[evo.to] = id;
  }

  const rootOf = (id) => {
    let root = id, guard = 0;
    while (evolvesFrom[root] && guard++ < 10) root = evolvesFrom[root];
    return root;
  };

  const stageOf = (id) => {
    let stage = 1, cursor = id, guard = 0;
    while (evolvesFrom[cursor] && guard++ < 10) { stage++; cursor = evolvesFrom[cursor]; }
    return stage;
  };

  const chainFrom = (id) => {
    const chain = [id];
    let cursor = id, guard = 0;
    while (wyldkin[cursor] && wyldkin[cursor].evo && guard++ < 10) {
      cursor = wyldkin[cursor].evo.to;
      chain.push(cursor);
    }
    return chain;
  };

  const lineLengthOf = (id) => chainFrom(rootOf(id)).length;

  // One entry per line, root first, in dex order of the root.
  const lines = [...new Set(ids.map(rootOf))]
    .sort((a, b) => wyldkin[a].dex - wyldkin[b].dex)
    .map(chainFrom);

  return { evolvesFrom, rootOf, stageOf, lineLengthOf, lines };
}

/* Evolution thresholds the world cannot reach.
 *
 * Every level this game ever offers is measured, not assumed: the wild
 * encounter tables run L3-22, the ten map trainers field L14-21, and the two
 * Act 1 Elders anchor on L13 and L18. The only content above L22 anywhere is
 * the Warden's Trial at L40-46, which sits in StoryBeats.cs and is a cliff
 * above everything the world offers rather than a place the curve leads to.
 *
 * Against that, the legacy thresholds ask for L14-30 for a second form and
 * L30-42 for a third: 24 of the 31 final forms need a level above the wild
 * ceiling, and all 20 three-stage lines need L30-42. So three quarters of the
 * roster's final forms are art and stat blocks and dex entries that no
 * playthrough can reach — the same defect the salvage caches above exist to
 * fix, one table over. (Measured: the playthrough harness's best creature
 * finished Act 1 at L24 after 20,000 actions.)
 *
 * The author's pacing is kept and only the scale is changed, because the
 * scale is what was outside the game. Each group of thresholds is rescaled
 * rank-preserving into a band the world reaches — a line that evolved latest
 * still evolves latest.
 *
 * The rescale alone would have traded one inconsistency for another. Pulling
 * every threshold down to L12-22 leaves the tables handing out forms at levels
 * they should already have grown out of: Fenway offers Thornbud at L15-18, and
 * a straight rescale had it evolving at L13. Measured, the plain rescale put
 * 16 wild entries and 9 trainer Wyldkin above their own threshold, against 5
 * and 4 in the legacy data. So a second, opposite floor is taken from the same
 * tables: an evolution never fires below the deepest level the world still
 * offers that form in the wild. With both, it is 1 wild entry and 0 trainers —
 * better than the data shipped with. The one that is left, salt_road's
 * driftling at L18-21, is forced by the source: a first-stage creature offered
 * at the very top of the world cannot also finish a three-form line under it.
 */
const EVO_BANDS = {
  // 3-stage lines get a third of the curve each; 2-stage lines get a half.
  first3: [12, 16],
  second3: [18, 22],
  only2: [14, 20],
};

function rescaleEvolutions(data) {
  const { wyldkin, maps } = data;

  const tables = Object.values(maps).filter((m) => m.encounters && m.encounters.table);
  const cap = Math.max(...tables.flatMap((m) => m.encounters.table.map((e) => e.max)));
  if (cap !== 22) {
    throw new Error(`the wild tables now top out at L${cap}, not L22 — the evolution rescale is stale`);
  }

  // The deepest level the world still offers each form in the wild.
  const wildTop = {};
  for (const m of tables) {
    for (const e of m.encounters.table) wildTop[e.s] = Math.max(wildTop[e.s] ?? 0, e.max);
  }

  const { lines } = lineIndex(wyldkin);
  const threeStage = lines.filter((l) => l.length === 3);
  const twoStage = lines.filter((l) => l.length === 2);
  if (threeStage.length !== 20 || twoStage.length !== 11) {
    throw new Error(`expected 20 three-stage and 11 two-stage lines, found ${threeStage.length} and ${twoStage.length} — the evolution rescale is stale`);
  }

  const finalForms = lines.filter((l) => l.length > 1).map((l) => l[l.length - 1]);
  const unreachable = finalForms.filter((id) => {
    const chain = lines.find((l) => l.includes(id));
    return Math.max(...chain.slice(0, -1).map((s) => wyldkin[s].evo.lvl)) > cap;
  });
  if (unreachable.length === 0) {
    throw new Error('every final form is already reachable below the wild ceiling — the evolution rescale is stale');
  }

  const squeeze = (values, [lo, hi]) => {
    const a = Math.min(...values), b = Math.max(...values);
    return (v) => (a === b ? lo : Math.round(lo + (v - a) * (hi - lo) / (b - a)));
  };

  const before = {};
  for (const line of lines) {
    for (const id of line.slice(0, -1)) before[id] = wyldkin[id].evo.lvl;
  }

  const firsts = threeStage.map((l) => before[l[0]]);
  const seconds = threeStage.map((l) => before[l[1]]);
  const onlys = twoStage.map((l) => before[l[0]]);
  const toFirst = squeeze(firsts, EVO_BANDS.first3);
  const toSecond = squeeze(seconds, EVO_BANDS.second3);
  const toOnly = squeeze(onlys, EVO_BANDS.only2);

  for (const line of lines) {
    if (line.length === 1) continue;
    const steps = [];
    for (let i = 0; i < line.length - 1; i++) {
      const to = line.length === 3 ? (i === 0 ? toFirst : toSecond) : toOnly;
      let lvl = to(before[line[i]]);
      // Floor: never fire before the world stops offering this form in the wild.
      lvl = Math.max(lvl, wildTop[line[i]] ?? 0);
      // Floor: two levels of actually being the middle form.
      if (i > 0) lvl = Math.max(lvl, steps[i - 1] + 2);
      // Ceiling: leave two levels of room for each step still to come.
      lvl = Math.min(lvl, cap - 2 * (line.length - 2 - i));
      steps.push(lvl);
      wyldkin[line[i]].evo.lvl = lvl;
    }
  }

  // The rescale is only worth having if the result is actually reachable and
  // still in order — a line that evolves twice at the same level, or after the
  // world stops levelling anyone, is the defect again in a smaller size.
  const fail = [];
  for (const line of lines) {
    if (line.length === 1) continue;
    const steps = line.slice(0, -1).map((id) => wyldkin[id].evo.lvl);
    if (Math.max(...steps) > cap) fail.push(`${line.join('>')} completes at L${Math.max(...steps)}, above the L${cap} ceiling`);
    for (let i = 1; i < steps.length; i++) {
      if (steps[i] - steps[i - 1] < 2) {
        fail.push(`${line.join('>')} evolves at L${steps.join(' then L')} — under two levels of being the middle form`);
      }
    }
    if (Math.min(...steps) < 5) fail.push(`${line.join('>')} evolves at L${Math.min(...steps)}, before the game hands out anything`);
  }
  if (fail.length) {
    console.error('\nFAIL: rescaled evolution thresholds are not sane:');
    for (const f of fail) console.error('  ' + f);
    process.exit(1);
  }

  // The opposite failure, counted both ways round: a table that hands out a
  // form at a level it should already have grown out of. Reported rather than
  // asserted at zero, because salt_road's driftling cannot be made to fit.
  const stranded = (at) => {
    const out = [];
    for (const m of tables) {
      for (const e of m.encounters.table) {
        const lvl = at[e.s];
        if (lvl !== undefined && e.max > lvl) out.push(`${e.s} L${e.min}-${e.max} evo@${lvl}`);
      }
    }
    return out;
  };
  const now = {};
  for (const id of Object.keys(before)) now[id] = wyldkin[id].evo.lvl;
  const wasStranded = stranded(before);
  const isStranded = stranded(now);

  const span = (v) => `L${Math.min(...v)}-${Math.max(...v)}`;
  const nowFirst = threeStage.map((l) => wyldkin[l[0]].evo.lvl);
  const nowSecond = threeStage.map((l) => wyldkin[l[1]].evo.lvl);
  const nowOnly = twoStage.map((l) => wyldkin[l[0]].evo.lvl);
  console.log('\nevolution thresholds (rescaled — see rescaleEvolutions):');
  console.log(`  world's own level ceiling: L${cap} (highest wild encounter anywhere)`);
  console.log(`  ${unreachable.length} of ${finalForms.length} final forms needed a level above it; now 0`);
  console.log(`  20 three-stage lines: ${span(firsts)} -> ${span(nowFirst)} then ${span(seconds)} -> ${span(nowSecond)}`);
  console.log(`  11 two-stage lines:   ${span(onlys)} -> ${span(nowOnly)}`);
  console.log(`  wild entries offered above their own threshold: ${wasStranded.length} -> ${isStranded.length}` +
              (isStranded.length ? ` (${isStranded.join('; ')})` : ''));
}

function enrichSpecies(wyldkin, moves) {
  const ids = Object.keys(wyldkin);
  const { evolvesFrom, stageOf, lineLengthOf } = lineIndex(wyldkin);

  const { special, typeLean } = deriveSpecialStats(wyldkin, moves, stageOf);

  const out = {};
  for (const id of ids) {
    const s = wyldkin[id];
    const stage = stageOf(id);
    const lineLength = lineLengthOf(id);
    const evolves = !!(s.evo && s.evo.to);
    const partOfLine = evolves || !!evolvesFrom[id];
    const isFinal = partOfLine && !evolves;

    let resolution = 32;
    if (isFinal) resolution = 64;
    if (ELITES[id]) resolution = ELITES[id];
    if (s.dex === 99) resolution = CORIUM_RES;

    out[id] = {
      id,
      dex: s.dex,
      name: s.name,
      types: s.types,
      base: { ...s.base, ...special[id] },
      catch: s.catch,
      xpYield: s.xpYield,
      learnset: s.learnset || [],
      evolvesTo: evolves ? s.evo.to : null,
      evolvesAtLevel: evolves ? s.evo.lvl : null,
      evolvesFrom: evolvesFrom[id] || null,
      stage,
      lineLength,
      isFinal,
      resolution,
      legacyShape: s.shape || null,   // kept for traceability; the overhaul replaces it
      dexText: s.dexText,
      // `px` / `pal` intentionally omitted — see header.
    };
  }
  reportSpecialStats(out, typeLean);
  return out;
}

/* Quest steps store a live `done()` closure that reads game state. Those cannot
 * be serialised, and silently dropping them would lose the quest logic, so each
 * is parsed into a declarative condition the C# side evaluates. Any pattern not
 * recognised here is a hard failure rather than a silent omission. */
function parseCondition(fn, questId, stepText) {
  const src = fn.toString().replace(/\s+/g, ' ');

  let m = src.match(/return A\.State\.flag\('([^']+)'\);/);
  if (m) return { kind: 'flag', flag: m[1] };

  m = src.match(/Object\.keys\(types\)\.length >= (\d+)/);
  if (m) return { kind: 'caughtTypeVariety', count: Number(m[1]) };

  m = src.match(/types\.indexOf\('(\w+)'\) >= 0/);
  if (m) return { kind: 'caughtAnyOfType', type: m[1] };

  m = src.match(/!!\(\s*c\.(\w+)\s*\|\|\s*c\.(\w+)\s*\)/);
  if (m) return { kind: 'caughtAnyOf', species: [m[1], m[2]] };

  throw new Error(
    `unrecognised quest condition in "${questId}" step "${stepText}".\n` +
    `  source: ${src}\n` +
    `  Add a pattern to parseCondition() rather than dropping it.`
  );
}

function portQuests(quests) {
  const out = {};
  let stepCount = 0;
  for (const id of Object.keys(quests)) {
    const q = quests[id];
    out[id] = {
      id: q.id,
      type: q.type,
      title: q.title,
      giver: q.giver,
      desc: q.desc,
      startFlag: q.startFlag || null,
      doneFlag: q.doneFlag || null,
      reward: q.reward || null,
      steps: (q.steps || []).map((s) => {
        stepCount++;
        return { text: s.text, condition: parseCondition(s.done, id, s.text) };
      }),
    };
  }
  return { quests: out, stepCount };
}

/* Content bugs in the legacy data, fixed on the way through.
 *
 * legacy-web/ is kept byte-identical as the reference build, so corrections
 * live here instead of being edited into it. Each fixup asserts the broken
 * state still exists before changing anything — if a fixup no longer applies it
 * fails the port rather than silently rotting into a no-op.
 */
const MAP_FIXUPS = [
  {
    map: '*',
    why:
      'Kael is a silent protagonist, so the three barred-gate messages cannot ' +
      'be lines he speaks. Rewritten as narration that says the same thing and ' +
      'still names what the player needs.',
    apply(maps) {
      const want = [
        ['emberreach', "Kael: There's nothing for me south of here. Not yet.",
          'You stop at the gate. Whatever is south of here, you are not walking to it without seeing Maren first.'],
        ['circle_stone', "Kael: I should earn the Circle's Sigil before I move on.",
          'A Circle warden stands in the south road and does not move. The Sigil of Stone opens it. Nothing a stranger can say does.'],
        ['circle_haven', "Kael: The path beyond the Weft can wait until I've earned Sable's Sigil.",
          'A grower straightens up in the gate path and shakes her head. The ridge road opens for Sable’s Sigil, and for no one who has not earned it.'],
      ];
      let n = 0;
      for (const [mapId, from, to] of want) {
        const hits = (maps[mapId].warps || []).filter((w) => w.lockedMsg === from);
        if (hits.length !== 2) {
          throw new Error(`expected 2 warps in '${mapId}' with the Kael-voiced lockedMsg, found ${hits.length} — fixup is stale`);
        }
        for (const w of hits) { w.lockedMsg = to; n++; }
      }
      return `rewrote ${n} Kael-voiced lockedMsg strings as narration`;
    },
  },
  {
    map: '*',
    why:
      'Doran is cut. He fought Kael in the same two Sigil towns the rival ' +
      'already fights him in, and his locations were a strict subset of hers. ' +
      'Everything his two scenes did — the pacing beat before an Elder, and ' +
      'what a Circle will and will not hand a stranger — is folded into Vesna. ' +
      'design/05-STORY-BIBLE.md §10.5.',
    apply(maps) {
      const want = [
        ['circle_stone', 'doran', 'doranStone'],
        ['circle_haven', 'doran2', 'doranHaven'],
      ];
      for (const [mapId, id, beat] of want) {
        const npc = maps[mapId].npcs.find((n) => n.id === id);
        if (!npc) throw new Error(`no npc '${id}' in '${mapId}' to remove — fixup is stale`);
        if (!npc.talkAction || npc.talkAction.beat !== beat) {
          throw new Error(`'${mapId}/${id}' no longer talks to the '${beat}' beat — fixup is stale`);
        }
        maps[mapId].npcs = maps[mapId].npcs.filter((n) => n !== npc);
      }
      return `removed Doran from ${want.map(([m]) => m).join(' and ')}`;
    },
  },
  {
    map: 'emberreach',
    why:
      "Maren's Forge is unreachable in the shipped legacy build. Its only " +
      'entrance warp sits at (2,3), which is an H (house wall, solid) tile; ' +
      'the door is the D tile at (3,3), directly above the player spawn at ' +
      '(3,4). Warps only fire on arrival and solid tiles block movement, so ' +
      'no player can ever enter. Found by the flood-fill reachability check ' +
      'in game/src/World/WorldCheck.cs.',
    apply(map) {
      const warp = map.warps.find((w) => w.to === 'emberreach_forge');
      if (!warp) throw new Error('no warp to emberreach_forge to fix');
      if (warp.x !== 2 || warp.y !== 3) {
        throw new Error(`expected the forge warp at (2,3), found (${warp.x},${warp.y}) — fixup is stale`);
      }
      if (map.tiles[3][2] !== 'H' || map.tiles[3][3] !== 'D') {
        throw new Error('emberreach row 3 no longer matches H at x=2 / D at x=3 — fixup is stale');
      }
      warp.x = 3;
      return 'moved the forge entrance warp from the wall at (2,3) onto the door at (3,3)';
    },
  },
  {
    map: 'route1',
    why:
      'The first Elder cannot be answered from the road he is on. Tovak ' +
      'anchors on monolith L13, and of the eighteen species catchable before ' +
      'him exactly two out-trade it — bogbloom (Verdant) and puddlepup ' +
      '(Tide), the only types super-effective against Stone. Both are ' +
      'Lake-Forest-only, and Lake-Forest is a dead end off Emberreach that no ' +
      'story beat sends the player to. Route 1 and the Circle of Stone are the ' +
      'critical path and carry no Tide and no Verdant between them, so a ' +
      'player who walks the road arrives with nothing that works: measured ' +
      'through the real battle scene, three caught on the road wins 3% where ' +
      'three caught after the detour wins 19.5%. ' +
      'Bogbloom rather than puddlepup, which was tried first and is the better ' +
      'thematic fit for a road: puddlepup does not learn Tidal Crash until ' +
      'L14, so at the level this fight happens it is carrying a 45-power jet ' +
      'and wins 0.5%, while bogbloom picks up Thornburst at exactly L12 and ' +
      'wins 57.5%. The right type is not the same thing as a usable answer. ' +
      'Weight 3 matches the commonest entries in the table, so it is findable ' +
      'rather than a lottery.',
    apply(map) {
      const table = map.encounters && map.encounters.table;
      if (!table) throw new Error('route1 has no encounter table — fixup is stale');
      const offered = table.map((e) => e.s);
      const counters = ['puddlepup', 'brinelet', 'bogbloom', 'verdethorn'];
      if (offered.some((s) => counters.includes(s))) {
        throw new Error(`route1 already carries a Stone answer (${offered.join(', ')}) — fixup is stale`);
      }
      table.push({ s: 'bogbloom', min: 5, max: 8, w: 3 });
      return 'put bogbloom on Route 1, so the road to Tovak carries an answer to Stone';
    },
  },
  {
    map: 'circle_stone',
    why:
      'The Circle of Stone carries no answer to its own Elder, and it is the ' +
      'map the fight is actually prepared on. Tovak anchors on monolith L13, ' +
      'pure Stone, which only Tide and Verdant out-trade; the Circle offers ' +
      'three Stone (one of them Stone/Ash), three Spark, one Ember and one ' +
      'Ash/Gale. Measured over 1,000 seeds of the real battle loop at L13 vs ' +
      'monolith L13, the best of those eight is ferrospine at 1.3% and five ' +
      'of them win 0.0%. ' +
      'Route 1 was given bogbloom for this reason already, but Route 1 is one ' +
      'screen the player crosses once: the Circle is where a beaten ' +
      'challenger stands. The playthrough harness spent 18,900 of its 20,000 ' +
      'actions inside circle_stone and stone_hall, lost to Tovak five times ' +
      'at party L7/L8/L8/L9/L10, and finished holding Elari, Cindermouse, ' +
      'Zephpip, Cinderhound, Dustcrow and Arcwisp — not one of them Tide or ' +
      'Verdant, because the map it was standing on had neither to offer. ' +
      'One entry of each type rather than one species, because the lesson is ' +
      'the chart and the chart offers exactly two answers; a single entry ' +
      'makes one species the password instead of making the type the point. ' +
      'Each is offered from the level its super-effective move arrives up to ' +
      "the table's own L12 ceiling, because an answer caught below that level " +
      'is not an answer — the same trap the bogbloom fixup above recorded ' +
      "about puddlepup's Tidal Crash. Against monolith L13 (46 HP), by the " +
      'same formula the audit prints: thornpup L8 carries Vine Whip for 8, ' +
      'needs six hits and dies in three; thornpup L12 carries Thornburst for ' +
      '16, kills in three and survives four. So the bands are derived from ' +
      'the learnset, not typed in. ' +
      'Weight 2 matches seven of the eight entries already there, which puts ' +
      'the pair at a fifth of the Circle’s encounters — findable without ' +
      'being handed over, and the other four fifths still build the wrong party.',
    apply(map, data) {
      const table = map.encounters && map.encounters.table;
      if (!table) throw new Error('circle_stone has no encounter table — fixup is stale');

      const answerTypes = ['Tide', 'Verdant'];
      const beats = Object.entries(data.types.chart)
        .filter(([, row]) => row.Stone > 1)
        .map(([t]) => t)
        .sort();
      if (beats.join(',') !== answerTypes.join(',')) {
        throw new Error(`Stone is now beaten by ${beats.join(', ') || 'nothing'}, not Tide and Verdant — fixup is stale`);
      }

      const already = table
        .map((e) => e.s)
        .filter((s) => data.wyldkin[s].types.some((t) => answerTypes.includes(t)));
      if (already.length) {
        throw new Error(`circle_stone already carries a Stone answer (${already.join(', ')}) — fixup is stale`);
      }

      const ceiling = Math.max(...table.map((e) => e.max));
      if (ceiling !== 12) {
        throw new Error(`circle_stone's band now tops out at L${ceiling}, not L12 — fixup is stale`);
      }

      const added = [];
      for (const [id, move] of [['thornpup', 'thornburst'], ['marshsprout', 'tidalcrash']]) {
        const species = data.wyldkin[id];
        if (!species) throw new Error(`no species '${id}' to put in the Circle — fixup is stale`);
        if (!species.types.some((t) => answerTypes.includes(t))) {
          throw new Error(`${id} is ${species.types.join('/')} and no longer answers Stone — fixup is stale`);
        }
        const entry = (species.learnset || []).find((e) => e.move === move);
        if (!entry) throw new Error(`${id} no longer learns ${move} — fixup is stale`);
        if (entry.lvl > ceiling) {
          throw new Error(`${id} learns ${move} at L${entry.lvl}, above the table's L${ceiling} ceiling — fixup is stale`);
        }
        table.push({ s: id, min: entry.lvl, max: ceiling, w: 2 });
        added.push(`${id} (${species.types.join('/')}) L${entry.lvl}-${ceiling}`);
      }
      return `put ${added.join(' and ')} in the Circle's grass, so the Elder's own town carries an answer to him`;
    },
  },
  {
    map: 'stone_hall',
    why:
      'There is nowhere to heal between Emberreach and Crossreed, and the ' +
      'first Elder sits in the gap. The whole game has four heal points — ' +
      'emberreach_forge, crossreed_inn, weft_green, tidereach_wharf — and ' +
      'crossreed is past Tovak. circle_stone has a shop and no rest; ' +
      'stone_hall, whose own warden calls it "where challengers wait for ' +
      'Elder Tovak", has neither. So the only way to face him a second time ' +
      'with a whole party is to LOSE on purpose, because the wipe path is ' +
      'what heals and respawns you. That is not a difficulty setting, it is a ' +
      'missing room: the fight is meant to teach a type matchup and instead ' +
      'teaches that defeat is a mechanic. ' +
      'Hung on the warden who is already standing in the hall rather than on ' +
      'a new NPC, because the hall needs no new furniture — it needs the one ' +
      'thing its own dialogue already offers. Both of his authored lines are ' +
      'kept and neither is invented: "Sit. Steady your breathing." is the ' +
      'rest, and the mason line is what he says when nobody needs it. ' +
      'Healing also sets the haven, so a wipe now returns the challenger to ' +
      'the hall one door from the Elder instead of to Emberreach.',
    apply(map, data) {
      const npc = (map.npcs || []).find((n) => n.id === 'sh_warden');
      if (!npc) throw new Error("no npc 'sh_warden' in stone_hall to make a healer — fixup is stale");
      if (npc.talkAction) {
        throw new Error(`stone_hall/sh_warden already runs a '${npc.talkAction.kind}' action — fixup is stale`);
      }

      const havens = Object.entries(data.maps)
        .filter(([, m]) => (m.npcs || []).some((n) => n.talkAction && n.talkAction.kind === 'heal'))
        .map(([id]) => id)
        .sort();
      for (const near of ['stone_hall', 'circle_stone']) {
        if (havens.includes(near)) {
          throw new Error(`'${near}' already has somewhere to heal — fixup is stale`);
        }
      }
      if (havens.length !== 4) {
        throw new Error(`expected 4 heal points in the world, found ${havens.length} (${havens.join(', ')}) — fixup is stale`);
      }

      const said = npc.talk;
      if (!Array.isArray(said) || said.length !== 2) {
        throw new Error(`stone_hall/sh_warden no longer says exactly 2 lines — fixup is stale, and would drop them`);
      }
      const [rest, mason] = said;
      if (!/Sit\. Steady your breathing\./.test(rest)) {
        throw new Error(`stone_hall/sh_warden's first line is no longer the invitation to rest: "${rest}" — fixup is stale`);
      }

      delete npc.talk;
      npc.talkAction = {
        kind: 'heal',
        restedText: mason,
        pages: [rest, 'Your party is fully restored.'],
      };
      return 'made the Stone Warden a healer, so the hall outside Tovak is somewhere to recover ' +
             'rather than the only room in Act 1 with nothing in it';
    },
  },
];

/* ---------------------------------------------------------------------------
 * Road trainers: fixed levels, varied rosters, and the form the level implies.
 * ------------------------------------------------------------------------- */

/* The level a route's grass actually hands out, weighted by how often each
 * entry comes up.
 *
 * Not `max(e.max)`: that is whatever the rarest entry tops out at, and it lies
 * about the route. fenway's ceiling is L21, but that is one weight-1 marshmaw
 * against eight entries that stop at L17-18, so a trainer built on the ceiling
 * would out-level the whole map. Weighting by `w` puts fenway at L18, next to
 * hollow_path's L18, which is where the two routes actually sit. */
function wildLevelOf(map, mapId) {
  const table = map.encounters && map.encounters.table;
  if (!table || table.length === 0) {
    throw new Error(`'${mapId}' has no encounter table to tune its trainers against — fixup is stale`);
  }
  const weight = table.reduce((a, e) => a + e.w, 0);
  if (weight <= 0) throw new Error(`'${mapId}' encounter weights sum to ${weight} — fixup is stale`);
  // The MIDPOINT of each band, not its top.
  //
  // Anchoring on `max` assumed a party arrives at the ceiling of the grass it
  // walked through, and it does not — it arrives around the middle, because it
  // fights what it meets rather than grinding to cap. Measured on the Quarry
  // Pass: the ace came out at L18 and the party turned up at L14-16, so every
  // trainer on the route was two to four levels above it. A run that lost there
  // ground, retried and lost again, and two playthroughs in five spent their
  // whole 45,000-action budget in that loop without reaching the second Elder.
  return Math.round(
    table.reduce((a, e) => a + ((e.min + e.max) / 2) * e.w, 0) / weight);
}

function statTotal(species) {
  return Object.values(species.base).reduce((a, b) => a + b, 0);
}

/* Every type a team could still be wearing and be the same character.
 *
 * The legacy team's own types, plus the types of everything those species
 * evolve into — because several of these trainers are being re-authored as the
 * evolved form their level already implied, and an evolution is allowed to
 * bring a second type with it. Isla's bogbloom is pure Verdant and its
 * evolution marshmaw is Verdant/Tide; a Reed-Keeper fielding that has not
 * stopped being a Reed-Keeper. Anything outside this set has. */
function identityTypes(wyldkin, team) {
  const types = new Set();
  for (const [id] of team) {
    let cursor = id, guard = 0;
    while (cursor && wyldkin[cursor] && guard++ < 10) {
      for (const t of wyldkin[cursor].types) types.add(t);
      cursor = wyldkin[cursor].evo && wyldkin[cursor].evo.to;
    }
  }
  return types;
}

/* Every road trainer, as the legacy data authored them (`was`) and as they are
 * rewritten (`now`). `was` is the precondition: if any of the ten is retired,
 * renamed or re-teamed upstream, the port fails instead of quietly writing an
 * authored roster over a newer one. The last entry of `now` is the ace. */
const ROAD_TRAINERS = {
  // ashen_reach — midpoint-weighted grass; ace band L15-L16.
  t_bram: {
    map: 'ashen_reach',
    was: [['cinderkin', 14], ['cinderhound', 15]],
    now: [['cinderkin', 15], ['cinderhound', 16]],
  },
  t_sela: {
    map: 'ashen_reach',
    was: [['dustcrow', 14], ['cindermouse', 15]],
    now: [['dustcrow', 16]],
  },
  // quarry_pass — midpoint-weighted grass; ace band L15-L16.
  t_doss: {
    map: 'quarry_pass',
    was: [['slaglet', 15], ['gravelkin', 16]],
    now: [['gravelkin', 15], ['basaltus', 16]],
  },
  t_wick: {
    map: 'quarry_pass',
    was: [['fizzle', 15], ['boltvole', 16]],
    now: [['boltvole', 15], ['arclet', 16]],
  },
  // hollow_path — midpoint-weighted grass; ace band L17-L18.
  t_yew: {
    map: 'hollow_path',
    was: [['gloamkit', 17], ['sootmoth', 18]],
    now: [['sootmoth', 16], ['umbrafang', 17]],
  },
  t_wardash: {
    map: 'hollow_path',
    was: [['echoling', 17], ['glimmermoth', 18]],
    now: [['echoling', 17]],
  },
  // fenway — midpoint-weighted grass; ace band L17-L18.
  t_ruck: {
    map: 'fenway',
    was: [['brinelet', 17], ['puddlepup', 18]],
    now: [['brinelet', 16], ['puddlepup', 17], ['sculkfin', 18]],
  },
  t_isla: {
    map: 'fenway',
    was: [['thornbud', 17], ['bogbloom', 18]],
    now: [['bramblehorn', 17], ['marshmaw', 18]],
  },
  // salt_road — midpoint-weighted grass; ace band L20-L21.
  t_coll: {
    map: 'salt_road',
    was: [['brinelet', 19], ['sculkfin', 21]],
    now: [['puddlepup', 19], ['sculkfin', 20]],
  },
  t_perr: {
    map: 'salt_road',
    was: [['driftling', 20], ['puddlepup', 21]],
    now: [['puddlepup', 18], ['glimmermoth', 19], ['kitehawk', 20]],
  },
};

/* The species whose stat block is the ceiling for a road trainer's ace.
 *
 * Elder Tovak's ace (game/src/World/StoryBeats.cs). He is the gate on Act 1's
 * first half, so nothing standing in a road may be a bigger body than he is —
 * a route trainer that out-stats the Elder is not a speed bump, it is a second
 * Elder with no door in front of it. Named here rather than numbered, so the
 * ceiling is read from the stat table and moves when the stat table does. */
const ACE_CEILING_SPECIES = 'monolith';

MAP_FIXUPS.push({
  map: '*',
  why:
    'All ten road trainers carry `scale: true`, and scaling only ever goes up. ' +
    'GameRoot.OnTrainerBattle computes `lvl = max(authored, partyAverage + ' +
    '(boss ? 1 : -1))`, so a trainer is pinned to the party average plus one ' +
    'and the authored level is dead the moment the party passes it. A fight ' +
    'that is always exactly your average + 1 cannot threaten a party that has ' +
    'ever won one, and cannot reward a party that went out of its way to ' +
    'prepare. Measured over 6 baseline playthroughs: 34 road-trainer fights, ' +
    '31 won and 3 lost — a 91% win rate, and two of the three losses were the ' +
    'same fight (Doss, on the first attempt, before the party had a Stone ' +
    'answer). After this rewrite, 6 more runs: 31 fights, 26 won and 5 lost, ' +
    '84%. Still a speed bump, which is the point, but no longer free. ' +
    'Only six of the ten are reachable within the budget at all — the harness ' +
    'never entered fenway or salt_road in any of the 12 runs measured here, ' +
    'so Ruck, Isla, Coll and Perr are tuned to the same derived rule as the ' +
    'other six rather than to a number any playthrough has confirmed. ' +
    'The scaling was also visibly rewriting the authored curve: Bram and Sela ' +
    'are authored at L14/15 on a L12-17 route, and because the harness reaches ' +
    'ashen_reach late they were fought at ace L17-L20 in every baseline run — ' +
    'the route band said "early" and the fight said "late". ' +
    'So `scale` is dropped outright rather than kept as a floor: authored is ' +
    'ALREADY the floor in that expression, and the only thing keeping it is ' +
    'what erases the curve. Gen 3/4 route trainers are fixed, tuned to the ' +
    'route, and the difficulty comes from the route bands rising underneath ' +
    'them. A backtracked route being easy is the convention working, not a bug. ' +
    'Levels are derived, not typed: each route\'s ace sits one or two levels ' +
    'above what its own grass actually hands out (wildLevelOf, weighted by ' +
    'encounter rate), and the rest of the team steps down to it, so a roster ' +
    'of three leads weaker than a roster of one. Roster sizes vary 1-3 instead ' +
    'of all ten fielding exactly two, and every trainer keeps its type ' +
    'identity — the angler fields Tide, the quarryhand fields Stone. ' +
    'Five of the twenty slots were authored at or above their own evolution ' +
    'threshold and so arrived as the weaker base form, because Wyldkin.Create ' +
    'never evolves (game/src/Battle/Wyldkin.cs): Sela\'s cindermouse L15 ' +
    '(evo@15), Wick\'s fizzle L15 (evo@15), Isla\'s bogbloom L18 (evo@18), ' +
    'Coll\'s brinelet L19 (evo@19) and Perr\'s driftling L20 (evo@20). Counted ' +
    'against the thresholds rescaleEvolutions actually produces, not against ' +
    'the ones in legacy-web — gloamkit, thornbud and Ruck\'s brinelet look ' +
    'like offenders on the legacy numbers and are not on the real ones. ' +
    'Each is authored as the evolved species the level implies, and the ' +
    'evolved-phase fixup at the end of this list asserts, after the rescale ' +
    'has run, that no slot anywhere is left above its own threshold.',
  apply(maps, data) {
    // Precondition 1: the scaling roster is exactly the ten this table knows.
    const scaling = [];
    for (const [mapId, map] of Object.entries(maps)) {
      for (const npc of map.npcs || []) if (npc.scale) scaling.push(`${mapId}/${npc.id}`);
    }
    const expected = Object.entries(ROAD_TRAINERS)
      .map(([id, t]) => `${t.map}/${id}`).sort();
    if (scaling.sort().join(' ') !== expected.join(' ')) {
      throw new Error(
        `the scaling roster is now ${scaling.join(', ') || '(nobody)'}, ` +
        `not ${expected.join(', ')} — fixup is stale`);
    }

    const ceiling = data.wyldkin[ACE_CEILING_SPECIES];
    if (!ceiling) throw new Error(`no species '${ACE_CEILING_SPECIES}' to take the ace ceiling from — fixup is stale`);
    const ceilingTotal = statTotal(ceiling);

    const lines = [];
    const sizes = new Set();

    for (const [id, want] of Object.entries(ROAD_TRAINERS)) {
      const map = maps[want.map];
      const npc = (map.npcs || []).find((n) => n.id === id);
      if (!npc) throw new Error(`no trainer '${id}' in '${want.map}' — fixup is stale`);
      if (npc.kind !== 'trainer') {
        throw new Error(`'${want.map}/${id}' is a '${npc.kind}', not a trainer — fixup is stale`);
      }

      // Precondition 2: this is still the team the rewrite was written against.
      const had = (npc.team || []).map((t) => `${t.s}:${t.lvl}`).join(',');
      const wasStr = want.was.map(([s, l]) => `${s}:${l}`).join(',');
      if (had !== wasStr) {
        throw new Error(`'${want.map}/${id}' now fields ${had || '(nothing)'}, not ${wasStr} — fixup is stale`);
      }

      // The route's own band decides the ace, so the numbers move if the
      // grass does. `boss` is what OnTrainerBattle reads to pick the ace.
      const wild = wildLevelOf(map, want.map);
      const ace = want.now[want.now.length - 1][1];
      if (ace < wild + 1 || ace > wild + 2) {
        throw new Error(
          `'${id}' aces at L${ace}, outside L${wild + 1}-L${wild + 2} for '${want.map}' ` +
          `(grass hands out L${wild}) — fixup is stale`);
      }

      // The trainers read as characters — an angler fields Tide, a quarryhand
      // fields Stone — so the rewrite may re-level and re-size a team but not
      // re-cast it.
      const identity = identityTypes(data.wyldkin, want.was);

      npc.team = want.now.map(([s, lvl], i) => {
        const species = data.wyldkin[s];
        if (!species) throw new Error(`no species '${s}' for '${id}' — fixup is stale`);
        const stray = species.types.filter((t) => !identity.has(t));
        if (stray.length) {
          throw new Error(
            `'${id}' would field ${s} (${species.types.join('/')}), bringing ${stray.join('/')} ` +
            `into a trainer whose identity is ${[...identity].sort().join('/')}`);
        }
        const last = i === want.now.length - 1;
        if (last && statTotal(species) > ceilingTotal) {
          throw new Error(
            `'${id}' would ace with ${s} (${statTotal(species)} base stats), above ` +
            `${ACE_CEILING_SPECIES}'s ${ceilingTotal} — a road trainer may not out-stat the Elder`);
        }
        return last ? { s, lvl, boss: true } : { s, lvl };
      });
      delete npc.scale;

      sizes.add(want.now.length);
      lines.push(`${id} ${want.now.map(([s, l]) => `${s} L${l}`).join(' / ')}`);
    }

    // Postconditions: nothing still scales, and the rosters are not all one size.
    const left = Object.entries(maps)
      .flatMap(([mapId, m]) => (m.npcs || []).filter((n) => n.scale).map((n) => `${mapId}/${n.id}`));
    if (left.length) throw new Error(`still scaling after the rewrite: ${left.join(', ')}`);
    if (sizes.size < 2) throw new Error(`every road trainer still fields ${[...sizes][0]} — roster sizes did not vary`);
    if (Math.min(...sizes) < 1 || Math.max(...sizes) > 3) {
      throw new Error(`roster sizes are ${[...sizes].sort().join('/')}, outside the 1-3 the convention asks for`);
    }

    return `fixed ${lines.length} road trainers at authored levels (sizes ` +
           `${[...sizes].sort().join('/')}), dropped scale: ${lines.join('; ')}`;
  },
});

/* ---------------------------------------------------------------------------
 * The Ashborn Legion, in its own buildings.
 * ------------------------------------------------------------------------- */

/* Legion grunts.
 *
 * Mono-type Ember and Ash, one or two each, deliberately below the road band:
 * they are atmosphere and XP, not bosses. Coordinates keep the centre column
 * and the approach to the door clear — addNpc refuses a solid, occupied or
 * warp-sealing cell, and every grunt faces down an open lane so the spot
 * actually fires (WorldScene.TrySpotTrainer, default sight 4).
 *
 * Ids are prefixed `legion_grunt_` because the Legion admin and boss are being
 * written separately as story beats and place themselves. */
const LEGION_COLORS = { hair: '#2a2a2a', body: '#5a3a3a', skin: '#c89060' };

const LEGION_GRUNTS = [
  { map: 'cinderhearth_barracks', id: 'legion_grunt_bunk', x: 2, y: 5, facing: 'right',
    team: [['cindermouse', 13], ['ashkit', 14]], reward: 60,
    intro: 'Legion Grunt: Nobody wanders into a Legion bunkroom. Put something up or turn around.',
    after: 'Legion Grunt: ...I was off shift. That is what happened here.' },
  { map: 'cinderhearth_barracks', id: 'legion_grunt_drill', x: 9, y: 2, facing: 'left',
    team: [['pyrechit', 13], ['magmalet', 14]], reward: 60,
    intro: 'Legion Grunt: Drill partner walked out on me. You will do.',
    after: 'Legion Grunt: Log that as practice. Log it as practice.' },
  { map: 'cinderhearth_barracks', id: 'legion_grunt_watch', x: 10, y: 6, facing: 'left',
    team: [['sootmoth', 14]], reward: 50,
    intro: 'Legion Grunt: Door watch. The whole job is that you do not get past me.',
    after: 'Legion Grunt: Get past me, then.' },
  { map: 'cinderhearth_command', id: 'legion_grunt_runner', x: 2, y: 4, facing: 'right',
    team: [['dustcrow', 14]], reward: 50,
    intro: 'Legion Grunt: Dispatches do not wait. Neither do I. Quick, now.',
    after: 'Legion Grunt: Still faster than you on foot. That is the part that counts.' },
  { map: 'cinderhearth_command', id: 'legion_grunt_clerk', x: 10, y: 6, facing: 'left',
    team: [['cinderkin', 13], ['cindermouse', 14]], reward: 70,
    intro: 'Legion Grunt: This is a command post, not a road. Whoever waved you in is on report.',
    after: 'Legion Grunt: I am putting myself on report.' },
];

MAP_FIXUPS.push({
  map: '*',
  why:
    'The Ashborn Legion is the antagonist and has not one battle anywhere in ' +
    'it. It owns two maps — cinderhearth_barracks and cinderhearth_command — ' +
    'and between them they hold one off-shift soldier, one commander, a ' +
    'footlocker and a campaign table. The only Legion fight in the whole game ' +
    'is Legion Scout Bram, who is an ordinary road trainer on ashen_reach. So ' +
    'the faction the story is about is the one faction the player never has to ' +
    'beat, and its headquarters are two empty rooms. ' +
    'Grunts, to the Gen 3/4 convention: one or two Wyldkin of a thematic ' +
    'mono-type, common and weak, whose job is to make the building feel ' +
    'occupied. Ember and Ash, because that is what the Legion is, and L13-14 ' +
    'so they sit below ashen_reach\'s own road band (ace L16-17) rather than ' +
    'competing with it — the building is not a harder route, it is a place ' +
    'with people in it. Every one of them is placed through addNpc, which ' +
    'refuses a solid, occupied, sign, warp or warp-sealing cell, because the ' +
    'flood-fill in WorldCheck.cs checks tiles and not actors and would not see ' +
    'a grunt parked in the only doorway. ' +
    'Plain trainers only: a `team`, a `trainerFlag` and a `reward`, no story ' +
    'beat and no flag, because the Legion admin and boss are being authored ' +
    'separately in StoryBeats.cs and place themselves. The `legion_grunt_` ' +
    'prefix is the collision guard between the two.',
  apply(maps, data) {
    // Precondition: the Legion's own buildings really are empty of fights.
    const owned = [...new Set(LEGION_GRUNTS.map((g) => g.map))];
    for (const mapId of owned) {
      const map = maps[mapId];
      if (!map) throw new Error(`no map '${mapId}' to garrison — fixup is stale`);
      const fights = (map.npcs || []).filter((n) => n.team);
      if (fights.length) {
        throw new Error(`'${mapId}' already holds ${fights.map((n) => n.id).join(', ')} — fixup is stale`);
      }
    }
    // ...and that Bram really is the Legion's only fight in the world, which
    // is the defect being fixed. Anything else named Legion means someone got
    // here first and this fixup would be piling on rather than filling a gap.
    const legionFights = Object.values(maps)
      .flatMap((m) => (m.npcs || []).filter((n) => n.team && /Legion/.test(n.name || '')))
      .map((n) => n.id);
    if (legionFights.join(',') !== 't_bram') {
      throw new Error(`the Legion already fields ${legionFights.join(', ') || 'nobody'}, not just t_bram — fixup is stale`);
    }

    const road = Object.values(ROAD_TRAINERS)
      .flatMap((t) => t.now.map(([, lvl]) => lvl));
    const roadFloor = Math.min(...road);

    for (const g of LEGION_GRUNTS) {
      if (!/^legion_grunt_/.test(g.id)) throw new Error(`'${g.id}' is missing the legion_grunt_ prefix`);
      const team = g.team.map(([s, lvl], i) => {
        const species = data.wyldkin[s];
        if (!species) throw new Error(`no species '${s}' for '${g.id}' — fixup is stale`);
        if (!species.types.some((t) => t === 'Ember' || t === 'Ash')) {
          throw new Error(`'${g.id}' fields ${s} (${species.types.join('/')}), which is neither Ember nor Ash`);
        }
        if (lvl >= roadFloor) {
          throw new Error(
            `'${g.id}' fields ${s} at L${lvl}, at or above the road band's own floor of ` +
            `L${roadFloor} — grunts are meant to be the weak ones`);
        }
        return i === g.team.length - 1 ? { s, lvl, boss: true } : { s, lvl };
      });
      if (team.length > 2) throw new Error(`'${g.id}' fields ${team.length}; a grunt fields one or two`);

      addNpc(data, g.map, {
        id: g.id, x: g.x, y: g.y, facing: g.facing, kind: 'trainer',
        name: 'Legion Grunt', colors: LEGION_COLORS,
        team, reward: g.reward, trainerFlag: g.id,
        introText: g.intro, afterText: g.after,
      });
    }

    const per = owned.map((m) => `${m} +${LEGION_GRUNTS.filter((g) => g.map === m).length}`);
    return `garrisoned the Legion's two buildings with ${LEGION_GRUNTS.length} grunts (${per.join(', ')})`;
  },
});

/* The two Legion officers the grunts are standing around for.
 *
 * StoryBeats.LegionAdmin and StoryBeats.LegionBoss are written — Drillmaster
 * Hald and Ash-Marshal Dain, three and four Wyldkin, both carrying a bag —
 * and neither could be reached, because a beat only runs when an NPC on a map
 * calls it and StoryBeats cannot place NPCs. Authored content nothing can
 * reach is this project's signature defect; it is how 29 NPCs lost their
 * dialogue, how nine TMs did nothing, and how four salvage caches paid out
 * nothing at all. So the last step of writing a beat is giving it a door.
 *
 * (6,4) in each room is the centre of the free band: the grunts hold the
 * walls at x=2, 9 and 10, the pre-existing soldier and commander sit on the
 * back row, and (6,7) has to stay clear because it is the only approach to
 * the exit warp. addNpc refuses a solid, occupied or warp-sealing cell, so a
 * bad coordinate fails the port rather than the playthrough.
 */
const LEGION_OFFICERS = [
  {
    map: 'cinderhearth_barracks', id: 'legion_admin', x: 6, y: 4, facing: 'down',
    name: 'Drillmaster Hald', beat: 'legionAdmin',
  },
  {
    map: 'cinderhearth_command', id: 'legion_boss', x: 6, y: 4, facing: 'down',
    name: 'Ash-Marshal Dain', beat: 'legionBoss',
  },
];

MAP_FIXUPS.push({
  map: '*',
  why:
    'Gives the Legion admin and boss beats an NPC to be reached through. ' +
    'Both are written in StoryBeats and neither had a door, so the faction ' +
    'ladder stopped at its grunts: L13-14 in the buildings, then nothing, ' +
    'while the road outside runs L16-21. Hald at L19 and Dain at L22 sit ' +
    'above the road and clear of Sable at L18.',
  apply(maps, data) {
    for (const o of LEGION_OFFICERS) {
      const map = maps[o.map];
      if (!map) throw new Error(`no map '${o.map}' for '${o.id}'`);
      if ((map.npcs || []).some((n) => n.id === o.id)) {
        throw new Error(`'${o.id}' is already on '${o.map}' — fixup is stale`);
      }
      // The grunts must already be there: an officer alone in an empty room
      // is the ladder missing its bottom rung.
      if (!(map.npcs || []).some((n) => /^legion_grunt_/.test(n.id))) {
        throw new Error(`'${o.map}' has no Legion grunts to garrison it — ordering is wrong`);
      }
      addNpc(data, o.map, {
        id: o.id, x: o.x, y: o.y, facing: o.facing, kind: 'human',
        name: o.name, colors: LEGION_COLORS,
        talkAction: { kind: 'beat', beat: o.beat },
      });
    }
    return `placed ${LEGION_OFFICERS.map((o) => `${o.name} on ${o.map}`).join(' and ')}`;
  },
});

/* Salvage caches — the world half of the item tables.
 *
 * game/data/supply.json adds a Gear pocket (held items) and a Salvage pocket
 * (valuables that exist to be sold). Shops carry most of the gear, but the
 * premium pieces and every valuable need somewhere in the world to come from,
 * or they are authored content no player can reach — the defect this project
 * keeps hitting. Placed here rather than in supply.json because map data is
 * this porter's output and nothing else may write it.
 *
 * Each cache is a plain `object` NPC on the existing one-shot `give`
 * mechanism, so no C# is needed to make it work. Coordinates were chosen so
 * that occupying the cell disconnects nothing; the tile assertion turns a
 * stale coordinate into a failed port rather than a crate inside a wall.
 */
const SALVAGE = [
  { map: 'quarry_pass', x: 16, y: 12, tile: ',', sprite: 'crate', item: 'slagnugget',
    flag: 'salvage_quarry', text: 'A split crate wedged under the crusher housing.' },
  { map: 'ashen_reach', x: 16, y: 12, tile: ',', sprite: 'sack', item: 'fusedglass',
    flag: 'salvage_waste', text: 'A sack half-buried in drift ash, still knotted shut.' },
  { map: 'fenway', x: 16, y: 11, tile: ',', sprite: 'crate', item: 'reedpearl',
    flag: 'salvage_fen', text: 'A creel left in the reeds. The line rotted through years ago.' },
  { map: 'salt_road', x: 16, y: 8, tile: 's', sprite: 'crate', item: 'legiontoken',
    flag: 'salvage_saltroad', text: 'A Legion supply crate, stencil worn to nothing.' },
  { map: 'corium_ridge', x: 18, y: 2, tile: 'r', sprite: 'sack', item: 'coriumsliver',
    flag: 'salvage_ridge', text: 'A lead-lined pouch. Whoever dropped it did not come back.' },
  { map: 'hollow_path', x: 16, y: 12, tile: ',', sprite: 'crate', item: 'kinbrand',
    flag: 'salvage_hollow', text: 'A warden’s kit, packed and never collected.' },
  { map: 'cael_vault', x: 11, y: 1, tile: 'v', sprite: 'crate', item: 'tollpurse',
    flag: 'salvage_vault', text: 'A strongbox in the annexe, its lock long since seized open.' },
];

for (const cache of SALVAGE) {
  MAP_FIXUPS.push({
    map: cache.map,
    why: `places the ${cache.item} salvage cache; without it the item exists and cannot be got`,
    apply(map) {
      const row = map.tiles[cache.y];
      if (!row || row[cache.x] !== cache.tile) {
        throw new Error(`${cache.map} (${cache.x},${cache.y}) is '${row ? row[cache.x] : 'off-map'}', ` +
                        `expected '${cache.tile}' — salvage placement is stale`);
      }
      map.npcs = map.npcs || [];
      if (map.npcs.some((n) => n.x === cache.x && n.y === cache.y)) {
        throw new Error(`${cache.map} already has an npc at (${cache.x},${cache.y})`);
      }
      map.npcs.push({
        id: cache.flag,
        x: cache.x,
        y: cache.y,
        kind: 'object',
        sprite: cache.sprite,
        once: cache.flag,
        give: { item: cache.item, count: 1 },
        text: cache.text,
        emptyText: 'Picked clean.',
      });
      return `placed a salvage cache of ${cache.item} at (${cache.x},${cache.y})`;
    },
  });
}

/* Does every trainer in the world arrive as the form its level implies?
 *
 * Runs in the 'evolved' phase — after rescaleEvolutions, because that is what
 * decides the thresholds, and it reads the encounter tables the fixups above
 * finish writing. Nothing before it can see the final numbers.
 *
 * Wyldkin.Create (game/src/Battle/Wyldkin.cs) builds a species at a level and
 * never evolves it, so a team slot authored at or above its own threshold
 * silently fields the weaker base form: Salt-Diver Coll's brinelet L19 arrives
 * with 262 base stats where sculkfin has 363, and nothing in the game says so.
 * The teams above are authored as the evolved species instead. This is the
 * guard on that: a pure assertion, so it cannot rot into a no-op — either
 * every slot is below its threshold or the port stops. */
MAP_FIXUPS.push({
  map: '*',
  phase: 'evolved',
  why:
    'Wyldkin.Create never evolves, so a trainer authored at or above its own ' +
    'evolution threshold fields the base form and the authored stat line is a ' +
    'lie. The thresholds are not fixed data — rescaleEvolutions rewrites all ' +
    'of them from the encounter tables on every port — so this has to be ' +
    'checked against the final numbers rather than the ones in legacy-web.',
  apply(maps, data) {
    const wrong = [];
    let checked = 0;
    for (const [mapId, map] of Object.entries(maps)) {
      for (const npc of map.npcs || []) {
        for (const slot of npc.team || []) {
          checked++;
          const species = data.wyldkin[slot.s];
          if (!species) throw new Error(`'${mapId}/${npc.id}' fields unknown species '${slot.s}'`);
          const evo = species.evo;
          if (evo && evo.lvl <= slot.lvl) {
            wrong.push(`${mapId}/${npc.id} ${slot.s} L${slot.lvl} evolves at L${evo.lvl} into ${evo.to}`);
          }
        }
      }
    }
    if (checked === 0) throw new Error('no trainer teams left in the world to check — fixup is stale');
    if (wrong.length) {
      throw new Error(
        `${wrong.length} trainer slots would arrive as the weaker base form:\n    ` +
        wrong.join('\n    ') +
        '\n  Author the evolved species, or drop the level below the threshold.');
    }
    return `all ${checked} trainer slots arrive as the form their level implies`;
  },
});

/* trigger.run and map.onEnter are live functions in the legacy data, so
 * JSON.stringify drops them silently — which is why they never showed up when
 * the PORTED maps.json was inspected. They all do the same thing: dispatch to a
 * named A.Story.* beat. So the NAME ports cleanly as a string and the C# side
 * dispatches on it (game/src/World/StoryBeats.cs).
 *
 * Anything that is not a plain single dispatch fails loudly rather than being
 * dropped, because these hooks are the nine Act 1 story beats. */
function extractStoryHook(fn, where) {
  const src = fn.toString().replace(/\s+/g, ' ');
  const m = src.match(/A\.Story\.(\w+)\s*\(/);
  if (!m) {
    throw new Error(
      `unrecognised story hook at ${where}: ${src}
` +
      '  Expected a single A.Story.<name>(...) dispatch.');
  }
  return m[1];
}

/* npc.visibleIf gates an NPC on story progress and is also a live function.
 * All are conjunctions of (possibly negated) flag checks, so they port to a
 * declarative { allOf: [{flag, negate}] } the C# side evaluates. */
function extractVisibleIf(fn, where) {
  const src = fn.toString().replace(/\s+/g, ' ');
  const terms = [...src.matchAll(/(!?)\s*A\.State\.flag\('([^']+)'\)/g)]
    .map((m) => ({ flag: m[2], negate: m[1] === '!' }));
  if (terms.length === 0) {
    throw new Error(
      `unrecognised visibleIf at ${where}: ${src}
` +
      '  Expected conjunctions of A.State.flag(...) checks.');
  }
  if (/\|\|/.test(src)) {
    throw new Error(`visibleIf at ${where} uses || which portVisibility does not model: ${src}`);
  }
  return { allOf: terms };
}

/* npc.talk is a live function on 29 NPCs — Maren, every quest giver, all four
 * shops and all four healers. JSON.stringify dropped every one of them, so
 * those NPCs ported with nothing but an id and a name and did nothing at all
 * when spoken to. The legacy bodies fall into five shapes, all of which port to
 * a declarative action the C# side dispatches on.
 *
 * NPCs whose talk is already a literal array of strings are left alone. */
function extractTalkAction(fn, where) {
  const src = fn.toString().replace(/\s+/g, ' ');

  // Healers share one exact body: check for damage, else heal and say two
  // lines. Recognised by healParty() rather than by NPC id.
  if (/A\.State\.healParty\(\)/.test(src)) {
    const said = [...src.matchAll(/"((?:[^"\\]|\\.)*)"/g)].map((m) => m[1]);
    if (said.length < 3) {
      throw new Error(`heal talk at ${where} has ${said.length} strings, expected 3: ${src}`);
    }
    return { kind: 'heal', restedText: said[0], pages: said.slice(1) };
  }

  let m = src.match(/A\.game\.openShop\(\s*'([^']+)'\s*,\s*'([^']*)'\s*,\s*"((?:[^"\\]|\\.)*)"\s*\)/);
  if (m) return { kind: 'shop', shop: m[1], speaker: m[2], line: m[3] };

  m = src.match(/A\.game\.offerQuest\(\s*'([^']+)'\s*\)/);
  if (m) return { kind: 'quest', quest: m[1] };

  // A.Story.villager('villager2') passes which villager speaks.
  m = src.match(/A\.Story\.(\w+)\(\s*(?:'([^']*)')?\s*\)/);
  if (m) return m[2] ? { kind: 'beat', beat: m[1], arg: m[2] } : { kind: 'beat', beat: m[1] };

  // A.game.trialMaster() is a beat that happens to hang off game, not Story.
  m = src.match(/A\.game\.(\w+)\(\s*\)/);
  if (m) return { kind: 'beat', beat: m[1] };

  throw new Error(
    `unrecognised npc.talk at ${where}: ${src}\n` +
    '  Expected A.Story.<beat>(), A.game.offerQuest(), A.game.openShop(), ' +
    'a healParty() body, or a literal array of strings.');
}

function portNpcTalk(maps) {
  const counts = {};
  const beats = new Set();
  for (const [mapId, map] of Object.entries(maps)) {
    for (const npc of map.npcs || []) {
      if (typeof npc.talk !== 'function') continue;
      const action = extractTalkAction(npc.talk, `${mapId}/${npc.id}`);
      delete npc.talk;
      npc.talkAction = action;
      counts[action.kind] = (counts[action.kind] || 0) + 1;
      if (action.kind === 'beat') beats.add(action.beat);
    }
  }
  const summary = Object.entries(counts).map(([k, v]) => `${v} ${k}`).join(', ');
  console.log(`  npc.talk actions: ${summary || 'none'}`);
  if (beats.size > 0) {
    console.log(`    talk beats -> ${[...beats].sort().join(', ')}`);
  }
}

function portVisibility(maps) {
  let n = 0;
  for (const [mapId, map] of Object.entries(maps)) {
    for (const npc of map.npcs || []) {
      if (typeof npc.visibleIf === 'function') {
        npc.visibleIf = extractVisibleIf(npc.visibleIf, `${mapId}/${npc.id}`);
        n++;
      }
    }
  }
  console.log(`  visibility gates: ${n} npc.visibleIf ported to declarative flag terms`);
}

function portStoryHooks(maps) {
  let triggers = 0, enters = 0;
  const names = new Set();
  for (const [mapId, map] of Object.entries(maps)) {
    if (typeof map.onEnter === 'function') {
      map.onEnter = extractStoryHook(map.onEnter, `${mapId}.onEnter`);
      names.add(map.onEnter);
      enters++;
    }
    for (const t of map.triggers || []) {
      if (typeof t.run === 'function') {
        t.run = extractStoryHook(t.run, `${mapId} trigger (${t.x},${t.y})`);
        names.add(t.run);
        triggers++;
      }
    }
  }
  console.log(`  story hooks: ${triggers} trigger.run + ${enters} map.onEnter ` +
              `-> ${names.size} named beats (${[...names].sort().join(', ')})`);
}

/* `data` is handed to every fixup alongside its map so a precondition can be
 * asserted against the real tables rather than against a hard-coded copy of
 * them — a fixup that spells out "the species that beat Stone" in a literal
 * list stops being true the moment the type chart or a learnset moves, and
 * would not fail when it does. */
/* Fixups run in two passes, because one of them cannot be true yet on the
 * first. 'maps' is everything that repairs the map data itself. 'evolved' runs
 * after rescaleEvolutions, which rewrites every evolution threshold in the game
 * from the encounter tables the 'maps' pass finishes writing — so a check about
 * what level a creature evolves at is meaningless before it.
 *
 * An unknown phase, or a phase with nothing registered against it, is a typo
 * that would silently skip a check, so both stop the port. */
const FIXUP_PHASES = ['maps', 'evolved'];

function applyFixups(data, phase) {
  const maps = data.maps;
  if (!FIXUP_PHASES.includes(phase)) throw new Error(`unknown fixup phase '${phase}'`);
  for (const fix of MAP_FIXUPS) {
    const at = fix.phase || 'maps';
    if (!FIXUP_PHASES.includes(at)) {
      throw new Error(`fixup on '${fix.map}' names unknown phase '${at}'`);
    }
  }

  const due = MAP_FIXUPS.filter((fix) => (fix.phase || 'maps') === phase);
  console.log(`\ncontent fixups (${phase}):`);
  if (due.length === 0) {
    throw new Error(`no fixups registered for phase '${phase}' — it would run as a silent no-op`);
  }
  for (const fix of due) {
    // '*' is a fixup that spans maps rather than repairing one.
    const target = fix.map === '*' ? maps : maps[fix.map];
    if (!target) throw new Error(`fixup targets unknown map '${fix.map}'`);
    const what = fix.apply(target, data);
    console.log(`  ${fix.map}: ${what}`);
  }
}

/* Ground that only ever occurs under a roof.
 *
 * The legacy build had no lighting, so nothing there needed to know which maps
 * are indoors. MapData.OpenSky derives it from the tiles — a map is roofed
 * when every walkable tile on it is one of these — which is what the day/night
 * cycle and the weather key off. Doors count as indoor ground: an interior's
 * only non-floor tile is its exit, and an outdoor town has grass regardless. */
const INDOOR_KINDS = ['floor', 'metalfloor', 'door'];

function markIndoorTiles(tileDefs) {
  const marked = [];
  for (const [ch, def] of Object.entries(tileDefs)) {
    if (!INDOOR_KINDS.includes(def.kind)) continue;
    def.indoor = true;
    marked.push(def.kind);
  }
  const missing = INDOOR_KINDS.filter((k) => !marked.includes(k));
  if (missing.length) {
    console.error(`\nFAIL: no tile kind named ${missing.join(', ')} to mark indoor`);
    process.exit(1);
  }
  console.log(`\nindoor ground: ${marked.join(', ')}`);
}

/* Synthesised Act 1 content — Vesna, the rival.
 *
 * legacy-web/ is frozen and game/data/*.json is regenerated from it, so new
 * authored content can live in neither. Placement enters here, the way derived
 * species fields already do; everything she SAYS and every team she fields
 * lives in game/src/World/StoryBeats.cs beside the rest of the Act 1 script.
 * That split is the one the data already draws — maps say where, beats say what.
 *
 * addNpc refuses a cell that is solid, occupied, or the only way to reach a
 * warp. The last of those matters because WorldCheck.Reachable() flood-fills
 * TILES and not actors: a person parked in a doorway blocks the player and no
 * check in this project would see it. That is Maren's Forge again, with a
 * villager instead of a wall.
 */
const VESNA_COLORS = { hair: '#2a2430', body: '#3f4a48', skin: '#d0a882' };

const NEIGHBOURS = [[0, -1], [0, 1], [-1, 0], [1, 0]];

function cellSolid(tileDefs, map, x, y) {
  const row = map.tiles[y];
  const ch = row === undefined || x < 0 || x >= row.length ? ' ' : row[x];
  const def = tileDefs[ch];
  return def === undefined ? true : !!def.solid;
}

function openAround(tileDefs, map, x, y) {
  return NEIGHBOURS
    .map(([dx, dy]) => [x + dx, y + dy])
    .filter(([nx, ny]) => !cellSolid(tileDefs, map, nx, ny));
}

function addNpc(data, mapId, npc) {
  const map = data.maps[mapId];
  if (!map) throw new Error(`addition targets unknown map '${mapId}'`);
  const { x, y } = npc;
  const at = `${mapId} (${x},${y})`;

  if (cellSolid(data.tileDefs, map, x, y))
    throw new Error(`'${npc.id}' would stand on a solid tile at ${at}`);
  if ((map.npcs || []).some((n) => n.x === x && n.y === y))
    throw new Error(`'${npc.id}' would overlap npc '${map.npcs.find((n) => n.x === x && n.y === y).id}' at ${at}`);
  if ((map.signs || []).some((s) => s.x === x && s.y === y))
    throw new Error(`'${npc.id}' would stand on a sign at ${at}`);
  if ((map.warps || []).some((w) => w.x === x && w.y === y))
    throw new Error(`'${npc.id}' would stand on a warp at ${at}`);
  if (openAround(data.tileDefs, map, x, y).length === 0)
    throw new Error(`'${npc.id}' is walled in at ${at} and could never be spoken to`);

  for (const w of map.warps || []) {
    const ways = openAround(data.tileDefs, map, w.x, w.y);
    if (ways.length === 1 && ways[0][0] === x && ways[0][1] === y) {
      throw new Error(
        `'${npc.id}' at ${at} is the only approach to the warp to '${w.to}' ` +
        `at (${w.x},${w.y}) — placing them there seals it`);
    }
  }

  map.npcs.push(npc);
}

function addTrigger(data, mapId, trigger) {
  const map = data.maps[mapId];
  if (!map) throw new Error(`addition targets unknown map '${mapId}'`);
  const { x, y } = trigger;
  if (cellSolid(data.tileDefs, map, x, y))
    throw new Error(`trigger '${trigger.run}' sits on a solid tile at ${mapId} (${x},${y}) and can never fire`);
  if ((map.triggers || []).some((t) => t.x === x && t.y === y))
    throw new Error(`${mapId} (${x},${y}) already has a trigger`);
  if ((map.warps || []).some((w) => w.x === x && w.y === y))
    throw new Error(`trigger '${trigger.run}' sits on the warp at ${mapId} (${x},${y}); the warp fires first`);
  map.triggers.push(trigger);
}

function rival(beat) {
  return { kind: 'human', name: 'Vesna', colors: VESNA_COLORS, talkAction: { kind: 'beat', beat } };
}

/* Everywhere she is only in the world once Kael has met her. route1's onEnter
 * is what sets metVesna, and route1 is the only road out of Emberreach, so by
 * the time any of these maps is reachable the gate has already opened. */
const AFTER_MEETING = { allOf: [{ flag: 'metVesna', negate: false }] };

function addRival(data) {
  console.log('\nsynthesised content:');

  // The first sighting rides on route1's map entry rather than a trigger, so
  // it cannot be walked around — the same trick circleStoneEnter uses to put
  // her in front of the player before Tovak.
  if (data.maps.route1.onEnter !== undefined) {
    throw new Error(`route1 already runs onEnter '${data.maps.route1.onEnter}'; the rival's first sighting would overwrite it`);
  }
  data.maps.route1.onEnter = 'route1Enter';

  addNpc(data, 'route1', { id: 'vesna_road', x: 11, y: 7, facing: 'right', ...rival('vesnaRoad') });
  addNpc(data, 'circle_stone', { id: 'vesna_stone', x: 3, y: 5, facing: 'up', visibleIf: AFTER_MEETING, ...rival('vesnaStone') });
  addNpc(data, 'route2', { id: 'vesna_verge', x: 11, y: 9, facing: 'left', visibleIf: AFTER_MEETING, ...rival('vesnaVerge') });
  addNpc(data, 'cael_hollow', { id: 'vesna_hollow', x: 8, y: 7, facing: 'up', visibleIf: AFTER_MEETING, ...rival('vesnaHollow') });
  addNpc(data, 'circle_haven', { id: 'vesna_weft', x: 14, y: 6, facing: 'right', visibleIf: AFTER_MEETING, ...rival('vesnaWeft') });

  // Paired across both walkable columns, the way the Ceris trigger two rows
  // north of it is, so the scene lands whichever side of the road is taken.
  addTrigger(data, 'route2', { x: 9, y: 9, once: 'metVesnaVerge', run: 'vesnaVerge' });
  addTrigger(data, 'route2', { x: 10, y: 9, once: 'metVesnaVerge', run: 'vesnaVerge' });

  console.log('  Vesna: 5 npcs (route1, circle_stone, route2, cael_hollow, circle_haven), ' +
              '1 map onEnter, 2 triggers');
}

/* Every table the legacy data files define, and the file each is ported into.
 * If the legacy code grows a new table, this porter must fail rather than
 * silently leave it behind — which is exactly what happened with tileDefs,
 * shops, worldMap, questOrder and _genEncounters on the first pass. Collision
 * data was missing and nothing complained, because nothing was checking. */
const PORT_MANIFEST = {
  types: 'types.json',
  moves: 'moves.json',
  wyldkin: 'species.json',
  items: 'items.json',
  quests: 'quests.json',
  maps: 'maps.json',
  tileDefs: 'tiledefs.json',
  shops: 'shops.json',
  _genEncounters: 'encounters.json',
  worldMap: 'worldmap.json',
  questOrder: 'questorder.json',
};

/* Field-level coverage for the nested map objects.
 *
 * PORT_MANIFEST catches a whole table going missing. It does not catch a table
 * arriving with fields nobody modelled — which is how the C# NpcData silently
 * dropped `talk`, `text`, `give`, `team`, `trainerFlag`, `introText` and nine
 * others, i.e. every piece of NPC interaction content in the game, while the
 * port still "succeeded".
 *
 * Any field here must also exist on the matching class in
 * game/src/World/MapModels.cs. Adding a field to the data without adding it in
 * both places now fails the port.
 */
const OBJECT_FIELDS = {
  npc: ['id', 'x', 'y', 'facing', 'kind', 'colors', 'name', 'sprite', 'text',
        'once', 'give', 'emptyText', 'species', 'level', 'wildFlag', 'talk',
        'scale', 'team', 'reward', 'trainerFlag', 'introText', 'afterText',
        'visibleIf', 'talkAction'],
  sign: ['x', 'y', 'text'],
  warp: ['x', 'y', 'to', 'tx', 'ty', 'facing', 'requireFlag', 'lockedMsg'],
  trigger: ['x', 'y', 'once', 'run'],
  map: ['name', 'tiles', 'spawn', 'npcs', 'warps', 'signs', 'triggers',
        'encounters', 'ambient', 'dark', 'tint', 'hud', 'onEnter'],
};

function assertObjectFields(maps) {
  const unknown = {};
  const note = (kind, field, mapId) => {
    const key = `${kind}.${field}`;
    (unknown[key] = unknown[key] || new Set()).add(mapId);
  };

  for (const [mapId, map] of Object.entries(maps)) {
    for (const f of Object.keys(map)) {
      if (!OBJECT_FIELDS.map.includes(f)) note('map', f, mapId);
    }
    for (const [kind, list] of [['npc', map.npcs], ['sign', map.signs],
                                ['warp', map.warps], ['trigger', map.triggers]]) {
      for (const obj of list || []) {
        for (const f of Object.keys(obj)) {
          if (!OBJECT_FIELDS[kind].includes(f)) note(kind, f, mapId);
        }
      }
    }
  }

  const keys = Object.keys(unknown);
  if (keys.length) {
    console.error('\nFAIL: map data has fields nothing models:');
    for (const k of keys) {
      const maps = [...unknown[k]].slice(0, 4).join(', ');
      console.error(`  ${k}  (in ${maps}${unknown[k].size > 4 ? ', …' : ''})`);
    }
    console.error('  Add each to OBJECT_FIELDS here AND to game/src/World/MapModels.cs.');
    process.exit(1);
  }

  const counts = Object.values(maps).reduce((a, m) => {
    a.npcs += (m.npcs || []).length;
    a.signs += (m.signs || []).length;
    a.warps += (m.warps || []).length;
    a.triggers += (m.triggers || []).length;
    return a;
  }, { npcs: 0, signs: 0, warps: 0, triggers: 0 });
  console.log(`  map objects: ${counts.npcs} npcs, ${counts.signs} signs, ` +
              `${counts.warps} warps, ${counts.triggers} triggers — all fields modelled`);
}

function assertFullCoverage(data) {
  const present = Object.keys(data);
  const unported = present.filter((k) => !(k in PORT_MANIFEST));
  const missing = Object.keys(PORT_MANIFEST).filter((k) => !present.includes(k));

  if (unported.length) {
    console.error(`\nFAIL: legacy tables with nowhere to go: ${unported.join(', ')}`);
    console.error('  Add each to PORT_MANIFEST and write it, or the Godot build will not see it.');
    process.exit(1);
  }
  if (missing.length) {
    console.error(`\nFAIL: PORT_MANIFEST expects tables the legacy data no longer defines: ${missing.join(', ')}`);
    process.exit(1);
  }
  console.log(`\ncoverage: all ${present.length} legacy data tables ported`);
}

function write(name, obj) {
  fs.mkdirSync(OUT, { recursive: true });
  const p = path.join(OUT, name);
  fs.writeFileSync(p, JSON.stringify(obj, null, 2) + '\n', 'utf8');
  const kb = (fs.statSync(p).size / 1024).toFixed(1);
  const count = Array.isArray(obj) ? obj.length : Object.keys(obj).length;
  console.log(`  ${name.padEnd(16)} ${String(count).padStart(4)} entries  ${kb.padStart(7)} KB`);
  return count;
}

function main() {
  console.log('Ashvale data port — legacy-web/js/data -> game/data\n');
  const data = loadLegacy();

  console.log(`  ${'ash'.padEnd(16)} ${strengthenAsh(data)}`);

  portStoryHooks(data.maps);
  portNpcTalk(data.maps);
  portVisibility(data.maps);
  applyFixups(data, 'maps');
  markIndoorTiles(data.tileDefs);
  addRival(data);

  // Both of these read tables the steps above finish writing: the evolution
  // thresholds are anchored to the encounter tables, and the special stats to
  // the learnsets Choke Dust was added to.
  rescaleEvolutions(data);

  // Only now is it true that every threshold in the game is final, which is
  // the one thing the trainer rosters have to be checked against.
  applyFixups(data, 'evolved');
  const species = enrichSpecies(data.wyldkin, data.moves);

  console.log('\nwriting:');
  write('types.json', data.types);
  write('moves.json', data.moves);
  const n = write('species.json', species);
  write('items.json', data.items);
  const { quests, stepCount } = portQuests(data.quests);
  write('quests.json', quests);
  console.log(`  ${''.padEnd(16)}      ${stepCount} quest steps ported to declarative conditions`);
  write('maps.json', data.maps);
  write('tiledefs.json', data.tileDefs);
  write('shops.json', data.shops);
  write('encounters.json', data._genEncounters);
  write('worldmap.json', data.worldMap);
  write('questorder.json', data.questOrder);

  assertObjectFields(data.maps);
  assertFullCoverage(data);

  // Report the design-relevant breakdown.
  const vals = Object.values(species);
  const byRes = vals.reduce((a, s) => { a[s.resolution] = (a[s.resolution] || 0) + 1; return a; }, {});
  console.log('\nsprite budget (design/00 §7):');
  Object.keys(byRes).sort((a, b) => a - b).forEach(r => {
    console.log(`  ${r}x${r}`.padEnd(12) + `${byRes[r]} creatures`);
  });
  console.log(`\n  final forms: ${vals.filter(s => s.isFinal).length}`);
  console.log(`  total:       ${n}`);

  if (n !== 100) { console.error(`\nFAIL: expected 100 species, got ${n}`); process.exit(1); }
  console.log('\nOK');
}

main();
