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

function enrichSpecies(wyldkin) {
  const ids = Object.keys(wyldkin);

  // Reverse evolution links — the legacy data only stored forward `evo`.
  const evolvesFrom = {};
  for (const id of ids) {
    const evo = wyldkin[id].evo;
    if (evo && evo.to) evolvesFrom[evo.to] = id;
  }

  const stageOf = (id) => {
    let stage = 1, cursor = id, guard = 0;
    while (evolvesFrom[cursor] && guard++ < 10) { stage++; cursor = evolvesFrom[cursor]; }
    return stage;
  };

  const lineLengthOf = (id) => {
    let root = id, guard = 0;
    while (evolvesFrom[root] && guard++ < 10) root = evolvesFrom[root];
    let len = 1, cursor = root;
    guard = 0;
    while (wyldkin[cursor] && wyldkin[cursor].evo && guard++ < 10) { cursor = wyldkin[cursor].evo.to; len++; }
    return len;
  };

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
      base: s.base,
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

  const species = enrichSpecies(data.wyldkin);

  console.log('writing:');
  write('types.json', data.types);
  write('moves.json', data.moves);
  const n = write('species.json', species);
  write('items.json', data.items);
  const { quests, stepCount } = portQuests(data.quests);
  write('quests.json', quests);
  console.log(`  ${''.padEnd(16)}      ${stepCount} quest steps ported to declarative conditions`);
  write('maps.json', data.maps);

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
