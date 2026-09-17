/* Gameplay core: Wyldkin instance creation, XP/leveling/evolution,
 * and battle math (damage, type effectiveness, capture). Pure logic — no rendering. */
'use strict';

A.game._uid = 1;

A.game.speciesOf = function (id) { return A.data.wyldkin[id]; };
A.game.xpForLevel = function (l) { return l * l * l; };

A.game.recalcStats = function (inst) {
  const b = inst.species.base, L = inst.level;
  inst.maxHp = Math.floor(b.hp * 2 * L / 100) + L + 10;
  inst.stats = {
    atk: Math.floor(b.atk * 2 * L / 100) + 5,
    def: Math.floor(b.def * 2 * L / 100) + 5,
    spd: Math.floor(b.spd * 2 * L / 100) + 5
  };
};

// Up to 4 most-recently-learnable moves for a species at a level.
A.game.movesForLevel = function (species, level) {
  const learned = species.learnset.filter(e => e.lvl <= level).map(e => e.move);
  const uniq = [];
  for (const m of learned) if (!uniq.includes(m)) uniq.push(m);
  const chosen = uniq.slice(-4);
  return chosen.length ? chosen : ['tackle'];
};

A.game.createWyldkin = function (speciesId, level, opts) {
  opts = opts || {};
  const species = A.data.wyldkin[speciesId];
  const inst = {
    uid: A.game._uid++,
    speciesId: speciesId,
    species: species,
    name: opts.name || species.name,
    level: level,
    xp: A.game.xpForLevel(level)
  };
  A.game.recalcStats(inst);
  inst.hp = inst.maxHp;
  inst.moves = A.game.movesForLevel(species, level).map(id => ({
    id: id, pp: A.data.moves[id].pp, maxpp: A.data.moves[id].pp
  }));
  A.game.resetBattleStages(inst);
  return inst;
};

// Re-link the live species object after loading a save (JSON strips it).
A.game.rehydrate = function (inst) {
  inst.species = A.data.wyldkin[inst.speciesId];
  A.game.resetBattleStages(inst);
  return inst;
};

A.game.resetBattleStages = function (inst) {
  inst.stage = { atk: 0, def: 0, spd: 0, acc: 0 };
};

A.game._stageMult = function (s) {
  s = Math.max(-4, Math.min(4, s));
  return s >= 0 ? (2 + s) / 2 : 2 / (2 - s);
};

A.game.effAtk = function (inst) { return inst.stats.atk * A.game._stageMult(inst.stage.atk); };
A.game.effDef = function (inst) { return inst.stats.def * A.game._stageMult(inst.stage.def); };
A.game.effSpd = function (inst) { return inst.stats.spd * A.game._stageMult(inst.stage.spd); };

// XP gain. Returns an event log the battle scene can narrate.
A.game.gainXp = function (inst, amount) {
  const ev = { gained: amount, levels: [], learned: [], evolved: null };
  inst.xp += amount;
  while (inst.level < 100 && inst.xp >= A.game.xpForLevel(inst.level + 1)) {
    inst.level++;
    const prevMax = inst.maxHp;
    A.game.recalcStats(inst);
    inst.hp += (inst.maxHp - prevMax);
    ev.levels.push(inst.level);
    for (const e of inst.species.learnset) {
      if (e.lvl === inst.level && !inst.moves.find(m => m.id === e.move)) {
        const md = A.data.moves[e.move];
        if (inst.moves.length < 4) inst.moves.push({ id: e.move, pp: md.pp, maxpp: md.pp });
        else { inst.moves.shift(); inst.moves.push({ id: e.move, pp: md.pp, maxpp: md.pp }); }
        ev.learned.push(e.move);
      }
    }
    if (inst.species.evo && inst.level >= inst.species.evo.lvl) {
      const fromName = inst.species.name;
      inst.speciesId = inst.species.evo.to;
      inst.species = A.data.wyldkin[inst.speciesId];
      if (inst.name === fromName) inst.name = inst.species.name;
      const pmax = inst.maxHp; A.game.recalcStats(inst); inst.hp += (inst.maxHp - pmax);
      ev.evolved = { from: fromName, to: inst.species.name };
    }
  }
  return ev;
};

A.game.xpProgress = function (inst) {
  const cur = A.game.xpForLevel(inst.level);
  const next = A.game.xpForLevel(inst.level + 1);
  return Math.max(0, Math.min(1, (inst.xp - cur) / (next - cur)));
};

// XP awarded to the victor for defeating `foe`.
A.game.xpReward = function (foe) {
  return Math.max(1, Math.floor(foe.species.xpYield * foe.level / 7));
};

// Average level of the party (living members if any). Used to scale content.
A.game.partyAvgLevel = function () {
  const party = A.State.party || [];
  const pool = party.filter(w => w.hp > 0);
  const list = pool.length ? pool : party;
  if (!list.length) return 5;
  let s = 0; for (const w of list) s += w.level;
  return s / list.length;
};

// Wild encounter level: stays in the area's designed band while you're on-level,
// but tracks your party upward once you out-level the area (revisits stay relevant).
A.game.rollEncounterLevel = function (entry, offset) {
  offset = offset || 0;
  const lo = Math.max(2, entry.min + offset), hi = Math.max(lo, entry.max + offset);
  const avg = Math.round(A.game.partyAvgLevel());
  let level;
  if (avg > hi) {
    const base = Math.max(lo, avg - 2);
    level = base + Math.floor(Math.random() * 4);      // base .. base+3
    level = Math.min(level, avg + 1);                  // never far above the party
  } else {
    level = lo + Math.floor(Math.random() * (hi - lo + 1));
  }
  return Math.max(2, Math.min(100, level));
};

A.game.healFull = function (inst) { inst.hp = inst.maxHp; for (const m of inst.moves) m.pp = m.maxpp; };
A.game.isFainted = function (inst) { return inst.hp <= 0; };

// ---- Battle math -------------------------------------------------------
A.game.typeMult = function (atkType, defTypes) {
  let m = 1;
  const chart = A.data.types.chart[atkType] || {};
  for (const d of defTypes) if (chart[d] !== undefined) m *= chart[d];
  return m;
};

A.game.calcDamage = function (attacker, defender, moveId) {
  const md = A.data.moves[moveId];
  if (!md || md.power <= 0) return { dmg: 0, mult: 1, crit: false, stab: 1 };
  const L = attacker.level;
  const atk = A.game.effAtk(attacker);
  const def = Math.max(1, A.game.effDef(defender));
  const base = Math.floor(Math.floor(Math.floor(2 * L / 5 + 2) * md.power * atk / def) / 50) + 2;
  const stab = attacker.species.types.includes(md.type) ? 1.5 : 1;
  const mult = A.game.typeMult(md.type, defender.species.types);
  const crit = Math.random() < 1 / 16 ? 1.5 : 1;
  const rand = 0.85 + Math.random() * 0.15;
  const dmg = Math.max(1, Math.floor(base * stab * mult * crit * rand));
  return { dmg: dmg, mult: mult, crit: crit > 1, stab: stab };
};

// Accuracy check accounting for the target's accuracy-down stage on the attacker.
A.game.moveHits = function (attacker, moveId) {
  const md = A.data.moves[moveId];
  if (md.acc >= 100 && attacker.stage.acc >= 0) return true;
  const accMult = A.game._stageMult(attacker.stage.acc);
  return Math.random() < (md.acc / 100) * accMult;
};

A.game.effectivenessText = function (mult) {
  if (mult === 0) return "It had no effect...";
  if (mult >= 2) return "It's devastating!";
  if (mult > 1) return "It's very effective!";
  if (mult < 1) return "It's not very effective...";
  return null;
};

// Probability (0..1) of bonding `target` with an orb.
A.game.captureChance = function (target, orbBonus) {
  const rate = target.species.catch;
  if (rate <= 0) return 0;
  const hpFactor = (3 * target.maxHp - 2 * target.hp) / (3 * target.maxHp);
  const a = (rate * orbBonus * hpFactor) / 255;
  return Math.max(0.03, Math.min(0.96, a));
};

// ---- Shops -------------------------------------------------------------
// A vendor NPC says a line, then opens the shop scene for `shopId`.
A.game.openShop = function (shopId, speaker, line) {
  A.UI.say([{ speaker: speaker, text: line }], { onDone: function () { A.core.push(A.scenes.Shop(shopId)); } });
};

// ---- Kinlog milestones -------------------------------------------------
// Rewards for bonding more distinct species — a meta-goal for the collector loop.
A.game.KINLOG_MILESTONES = [
  { n: 5,  title: 'Fledgling Warden',  reward: { cinders: 300 } },
  { n: 10, title: 'Field Naturalist',  reward: { item: 'greatersalve', count: 2 } },
  { n: 20, title: 'Seasoned Bonder',   reward: { item: 'strongorb', count: 2 } },
  { n: 30, title: 'Kinlog Devotee',    reward: { item: 'reviveember', count: 2, cinders: 500 } },
  { n: 45, title: 'Basin Cataloguer',  reward: { item: 'strongorb', count: 3, cinders: 800 } },
  { n: 60, title: 'Master Bonder',     reward: { item: 'reviveember', count: 3, cinders: 1200 } },
  { n: 80, title: 'Kinlog Laureate',   reward: { item: 'greatersalve', count: 5, cinders: 2500 } },
  { n: 95, title: 'Warden of Ashvale', reward: { item: 'reviveember', count: 5, cinders: 5000 } }
];

// Grant any newly-reached milestones. Returns [{n,title,text}] for narration.
A.game.claimKinlogMilestones = function () {
  const got = [], count = A.State.caughtCount();
  for (const ms of A.game.KINLOG_MILESTONES) {
    const flag = 'ms_' + ms.n;
    if (count >= ms.n && !A.State.flag(flag)) {
      A.State.setFlag(flag);
      const rtxt = A.game.questGrantReward(ms.reward);
      got.push({ n: ms.n, title: ms.title, text: 'Kinlog milestone reached — ' + ms.title + ' (' + ms.n + ' bonded)! Reward: ' + rtxt + '.' });
    }
  }
  return got;
};

// The next unclaimed milestone (for the Kinlog display), or null if all claimed.
A.game.nextKinlogMilestone = function () {
  for (const ms of A.game.KINLOG_MILESTONES) if (!A.State.flag('ms_' + ms.n)) return ms;
  return null;
};

// ---- Status conditions (battle-only) -----------------------------------
// A Wyldkin carries at most one ailment at a time. Ailments last for the battle
// and are cleared on faint and at battle end (never serialized to a save).
A.game.AILMENTS = {
  poison:   { label: 'PSN', color: '#c07fe0', chip: 1 / 8 },   // end-of-turn chip
  burn:     { label: 'BRN', color: '#e8663a', chip: 1 / 16 },  // chip + halves physical damage dealt
  paralyze: { label: 'PAR', color: '#f2d04a', chip: 0 },       // slower + can't-move chance
  sleep:    { label: 'SLP', color: '#8f9ec0', chip: 0 }        // skips turns until it wakes
};

// Try to inflict `ail` on `inst`. Returns true if newly applied.
A.game.inflict = function (inst, ail) {
  if (!inst || !A.game.AILMENTS[ail] || inst.ailment) return false;
  inst.ailment = ail;
  if (ail === 'sleep') inst.sleep = 2 + Math.floor(Math.random() * 2); // 2-3 turns
  return true;
};
A.game.clearAilment = function (inst) { if (inst) { inst.ailment = null; inst.sleep = 0; } };

// HP lost to poison/burn at the end of a turn (0 if none).
A.game.residualDamage = function (inst) {
  if (!inst || !inst.ailment) return 0;
  const c = A.game.AILMENTS[inst.ailment].chip;
  return c > 0 ? Math.max(1, Math.floor(inst.maxHp * c)) : 0;
};

// Resolve a start-of-turn status gate. Returns { act, msg }:
//   act 'ok'        -> attacker may move (msg null)
//   act 'wake'      -> woke this turn; show msg then move
//   act 'asleep'/'paralyzed' -> lose the turn; show msg
A.game.preMoveStatus = function (inst) {
  if (inst.ailment === 'sleep') {
    inst.sleep = (inst.sleep || 1) - 1;
    if (inst.sleep <= 0) { inst.ailment = null; inst.sleep = 0; return { act: 'wake', msg: ' woke up!' }; }
    return { act: 'asleep', msg: ' is fast asleep!' };
  }
  if (inst.ailment === 'paralyze' && Math.random() < 0.25) {
    return { act: 'paralyzed', msg: " is paralyzed! It can't move!" };
  }
  return { act: 'ok', msg: null };
};

A.game.ailVerb = function (ail) {
  return { poison: ' was poisoned!', burn: ' was burned!', paralyze: ' was paralyzed!', sleep: ' fell asleep!' }[ail] || '';
};

// Speed used for battle turn order / flee: paralysis halves it.
A.game.battleSpd = function (inst) {
  return A.game.effSpd(inst) * (inst.ailment === 'paralyze' ? 0.5 : 1);
};

// ---- Move management (out-of-battle curation + TMs) --------------------
A.game.knownMoveIds = function (inst) { return inst.moves.map(function (m) { return m.id; }); };

// Moves from the species learnset the Wyldkin is high enough level for but no
// longer knows — the "move reminder" pool.
A.game.relearnMoves = function (inst) {
  const known = A.game.knownMoveIds(inst), out = [];
  for (const e of inst.species.learnset) {
    if (e.lvl <= inst.level && known.indexOf(e.move) < 0 && out.indexOf(e.move) < 0) out.push(e.move);
  }
  return out;
};

// Can a TM (or any move) be taught to this Wyldkin? Type must match, or be Ash
// (universal utility), and it must not already be known.
A.game.tmEligible = function (inst, moveId) {
  const md = A.data.moves[moveId];
  if (!md || A.game.knownMoveIds(inst).indexOf(moveId) >= 0) return false;
  return md.type === 'Ash' || inst.species.types.indexOf(md.type) >= 0;
};

// Teach a move. If the set is full, replaceIdx must name the slot to overwrite.
// Returns { ok, replaced } (replaced = the forgotten move id, or null).
A.game.teachMove = function (inst, moveId, replaceIdx) {
  const md = A.data.moves[moveId];
  if (!md) return { ok: false, reason: 'nomove' };
  if (A.game.knownMoveIds(inst).indexOf(moveId) >= 0) return { ok: false, reason: 'known' };
  const entry = { id: moveId, pp: md.pp, maxpp: md.pp };
  if (inst.moves.length < 4) { inst.moves.push(entry); return { ok: true, replaced: null }; }
  if (typeof replaceIdx !== 'number' || replaceIdx < 0 || replaceIdx >= inst.moves.length) return { ok: false, reason: 'full' };
  const old = inst.moves[replaceIdx].id;
  inst.moves[replaceIdx] = entry;
  return { ok: true, replaced: old };
};

// Forget a known move (a Wyldkin must always keep at least one).
A.game.forgetMove = function (inst, idx) {
  if (inst.moves.length <= 1 || idx < 0 || idx >= inst.moves.length) return false;
  inst.moves.splice(idx, 1);
  return true;
};

// ---- Post-game gauntlet: the Warden's Trial ----------------------------
// Three challengers back-to-back and a Champion, with no healing between
// stages (the party is healed once, at the start). Unlocked after act1done.
A.game.GAUNTLET = {
  reward: { cinders: 2500 },   // granted on beating the Champion (quest turn-in adds items)
  stages: [
    { name: 'Trial-Warden Pell', team: [{ s: 'basaltus', lvl: 40 }, { s: 'stormcrest', lvl: 41 }] },
    { name: 'Trial-Warden Vex', team: [{ s: 'galvanox', lvl: 42 }, { s: 'quagmire', lvl: 42 }, { s: 'duskwarden', lvl: 43 }] },
    { name: 'Champion Aurelia', team: [{ s: 'verdethorn', lvl: 44 }, { s: 'maelkin', lvl: 44 }, { s: 'infernat', lvl: 45 }, { s: 'mnemoth', lvl: 46, boss: true }] }
  ]
};

A.game.startGauntlet = function () {
  A.State.healParty();
  A.game._gauntletStage(0);
};
A.game._gauntletStage = function (i) {
  const g = A.game.GAUNTLET, st = g.stages[i], last = i === g.stages.length - 1;
  const team = st.team.map(function (t) { return A.game.createWyldkin(t.s, t.lvl); });
  A.Battle.startTrainer(team, {
    trainerName: st.name,
    reward: 0,
    introText: (i === 0 ? "The Warden's Trial begins! " : '') + st.name + (last ? ', Champion of the Weft, steps up!' : ' steps up!'),
    onWinDone: function () {
      if (last) {
        A.State.setFlag('championBeaten');
        const rtxt = A.game.questGrantReward(g.reward);
        A.UI.say([
          { speaker: 'Champion Aurelia', text: 'A true Warden. The Weft will remember the stray who walked in and won.' },
          { speaker: 'Trial', text: "Warden's Trial cleared! Reward: " + rtxt + '. See the Trial-Master to log it.' }
        ]);
      } else {
        A.UI.confirm('The next challenger approaches — no rest. Press on?',
          function () { A.game._gauntletStage(i + 1); },
          function () { A.UI.say('You step back from the Trial. Return to the Trial-Master to try again.'); });
      }
    }
  });
};

// Trial-Master interaction: logs the quest, runs the Trial, or offers a rematch.
A.game.trialMaster = function () {
  const q = A.data.quests && A.data.quests.sq_trial;
  if (q && (!A.State.flag('sq_trial_s') || A.game.questReady(q))) { A.game.offerQuest('sq_trial'); return; }
  const beaten = A.State.flag('championBeaten');
  A.UI.confirm([
    { speaker: 'Trial-Master', text: beaten
      ? 'Champion. The Trial stands open if you would test yourself again.'
      : "The Warden's Trial: three challengers, then the Champion of the Weft, and no rest between." },
    { speaker: 'Trial-Master', text: 'Your party is healed before it begins. Take up the Trial?' }
  ], function () { A.game.startGauntlet(); },
     function () { A.UI.say('Trial-Master: The Weft keeps your name either way.'); });
};
