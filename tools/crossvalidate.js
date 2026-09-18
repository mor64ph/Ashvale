/* Ashvale — legacy/C# formula cross-validation fixture generator.
 *
 * Runs the ORIGINAL legacy JS battle formulas over a spread of cases and writes
 * the results to game/data/formula_fixture.json. The C# port then recomputes
 * the same cases and asserts every value matches exactly.
 *
 * Why bother: the legacy damage formula floors three times at specific points.
 * Collapsing them into one expression shifts damage by 1-2 points at low
 * levels, which is enough to change how many hits an early-route encounter
 * takes. A rewrite that quietly retunes the whole game's difficulty is a
 * regression that no amount of code review reliably catches, so it is pinned
 * with numbers instead.
 *
 * Determinism: Math.random is stubbed to a constant so both sides see the same
 * "rolls". With 0.5 that means crit=false (0.5 >= 1/16) and spread=0.925.
 *
 * Usage:  node tools/crossvalidate.js
 */
'use strict';

const fs = require('fs');
const vm = require('vm');
const path = require('path');

const ROOT = path.resolve(__dirname, '..');
const SRC = path.join(ROOT, 'legacy-web', 'js');
const OUT = path.join(ROOT, 'game', 'data', 'formula_fixture.json');

const FIXED_ROLL = 0.5;

function loadLegacy() {
  const ctx = {
    A: { data: {}, Gfx: {}, util: {}, game: {}, State: { flag: () => false, kinlog: { caught: {} } }, Audio: {} },
    console, JSON, Object, Array, String, Number, parseInt, parseFloat, isNaN,
    Math: Object.create(Math),
  };
  // Deterministic rolls for both sides.
  ctx.Math.random = () => FIXED_ROLL;
  vm.createContext(ctx);

  for (const f of [
    'data/types.js', 'data/moves.js', 'data/wyldkin.js', 'data/wyldkin_gen.js',
    'data/items.js', 'game/wyldkin.js',
  ]) {
    vm.runInContext(fs.readFileSync(path.join(SRC, f), 'utf8'), ctx, { filename: f });
  }
  return ctx.A;
}

function makeInstance(A, speciesId, level) {
  // Mirror legacy recalcStats/createWyldkin without depending on save state.
  const species = A.data.wyldkin[speciesId];
  const L = level;
  const inst = {
    speciesId, species, level: L,
    maxHp: Math.floor(species.base.hp * 2 * L / 100) + L + 10,
    stats: {
      atk: Math.floor(species.base.atk * 2 * L / 100) + 5,
      def: Math.floor(species.base.def * 2 * L / 100) + 5,
      spd: Math.floor(species.base.spd * 2 * L / 100) + 5,
    },
    stage: { atk: 0, def: 0, spd: 0, acc: 0 },
  };
  inst.hp = inst.maxHp;
  return inst;
}

function main() {
  const A = loadLegacy();
  const speciesIds = Object.keys(A.data.wyldkin);
  const moveIds = Object.keys(A.data.moves);

  const cases = [];

  // Deterministic spread: walk species and moves with coprime strides so the
  // sample covers types, stages and both damage categories without randomness.
  let mi = 0;
  for (let si = 0; si < speciesIds.length; si++) {
    const atkId = speciesIds[si];
    const defId = speciesIds[(si * 7 + 13) % speciesIds.length];
    const level = 5 + (si * 3) % 44;          // 5..48
    const defLevel = 5 + (si * 5 + 7) % 44;

    const attacker = makeInstance(A, atkId, level);
    const defender = makeInstance(A, defId, defLevel);

    // Exercise stat stages too, since they feed effAtk/effDef.
    attacker.stage.atk = (si % 5) - 2;        // -2..2
    defender.stage.def = ((si + 2) % 5) - 2;

    // Pick a move that actually deals damage for most cases, and a status
    // move every fifth case.
    let moveId = null;
    for (let tries = 0; tries < moveIds.length; tries++) {
      const candidate = moveIds[(mi + tries) % moveIds.length];
      const md = A.data.moves[candidate];
      const wantStatus = si % 5 === 4;
      if (wantStatus ? md.power === 0 : md.power > 0) { moveId = candidate; break; }
    }
    mi = (mi + 3) % moveIds.length;

    const dmg = A.game.calcDamage(attacker, defender, moveId);

    // Bond chance at full HP and at a quarter HP.
    const full = A.game.captureChance(defender, 1.0);
    const quarter = (() => {
      const saved = defender.hp;
      defender.hp = Math.max(1, Math.floor(defender.maxHp / 4));
      const v = A.game.captureChance(defender, 1.8);
      defender.hp = saved;
      return v;
    })();

    cases.push({
      attacker: atkId, attackerLevel: level, attackerStageAtk: attacker.stage.atk,
      defender: defId, defenderLevel: defLevel, defenderStageDef: defender.stage.def,
      move: moveId,
      expect: {
        attackerMaxHp: attacker.maxHp,
        attackerAtk: attacker.stats.atk,
        defenderDef: defender.stats.def,
        defenderMaxHp: defender.maxHp,
        damage: dmg.dmg,
        multiplier: dmg.mult,
        stab: dmg.stab,
        crit: dmg.crit,
        bondFullHp: full,
        bondQuarterHpStrongOrb: quarter,
        xpReward: A.game.xpReward(defender),
      },
    });
  }

  // Stage-multiplier table, checked independently.
  const stageMult = {};
  for (let s = -6; s <= 6; s++) stageMult[s] = A.game._stageMult(s);

  // XP curve.
  const xpForLevel = {};
  for (const l of [1, 2, 5, 10, 16, 25, 32, 50, 75, 100]) xpForLevel[l] = A.game.xpForLevel(l);

  const fixture = {
    generatedBy: 'tools/crossvalidate.js',
    fixedRoll: FIXED_ROLL,
    note: 'Legacy-computed expectations. The C# port must match these exactly.',
    stageMultiplier: stageMult,
    xpForLevel,
    cases,
  };

  fs.mkdirSync(path.dirname(OUT), { recursive: true });
  fs.writeFileSync(OUT, JSON.stringify(fixture, null, 1) + '\n', 'utf8');

  const kb = (fs.statSync(OUT).size / 1024).toFixed(1);
  console.log(`wrote ${cases.length} cases (${kb} KB) to game/data/formula_fixture.json`);
  console.log(`  fixed roll: ${FIXED_ROLL}  ->  crit=${FIXED_ROLL < 1 / 16}, spread=${0.85 + FIXED_ROLL * 0.15}`);
  const dmgs = cases.map((c) => c.expect.damage);
  console.log(`  damage range across cases: ${Math.min(...dmgs)}..${Math.max(...dmgs)}`);
  console.log(`  zero-damage cases (status moves / immunities): ${dmgs.filter((d) => d === 0).length}`);
}

main();
