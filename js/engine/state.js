/* Persistent game state: player, party, inventory, currency, story flags, Kinlog. */
'use strict';

A.State = {
  player: null,
  party: [],
  storage: [],      // overflow beyond 6 party slots
  inventory: {},
  cinders: 0,
  flags: {},
  kinlog: { seen: {}, caught: {} },
  started: false,

  newGame() {
    this.player = { name: 'Kael', map: 'prologue', tx: 8, ty: 10, facing: 'up' };
    this.party = [];
    this.storage = [];
    this.inventory = {};
    this.cinders = 0;
    this.flags = {};
    this.kinlog = { seen: {}, caught: {} };
    this.started = true;
  },

  // ---- Party -----------------------------------------------------------
  addToParty(inst) {
    if (this.party.length < 6) { this.party.push(inst); return 'party'; }
    this.storage.push(inst); return 'storage';
  },
  activeWyldkin() {
    return this.party.find(w => w.hp > 0) || this.party[0] || null;
  },
  partyAllFainted() {
    return this.party.length > 0 && this.party.every(w => w.hp <= 0);
  },
  healParty() {
    for (const w of this.party) A.game.healFull(w);
  },

  // ---- Inventory / economy --------------------------------------------
  addItem(id, n) { this.inventory[id] = (this.inventory[id] || 0) + (n || 1); },
  removeItem(id, n) {
    n = n || 1;
    if (!this.inventory[id]) return false;
    this.inventory[id] -= n;
    if (this.inventory[id] <= 0) delete this.inventory[id];
    return true;
  },
  itemCount(id) { return this.inventory[id] || 0; },
  itemList() { return Object.keys(this.inventory).filter(id => this.inventory[id] > 0); },
  addCinders(n) { this.cinders += n; },
  spend(n) { if (this.cinders >= n) { this.cinders -= n; return true; } return false; },

  // ---- Kinlog ----------------------------------------------------------
  markSeen(speciesId) { this.kinlog.seen[speciesId] = true; },
  markCaught(speciesId) { this.kinlog.seen[speciesId] = true; this.kinlog.caught[speciesId] = true; },
  seenCount() { return Object.keys(this.kinlog.seen).length; },
  caughtCount() { return Object.keys(this.kinlog.caught).length; },

  // ---- Flags -----------------------------------------------------------
  setFlag(k, v) { this.flags[k] = (v === undefined ? true : v); },
  flag(k) { return !!this.flags[k]; },

  // ---- Serialization ---------------------------------------------------
  _snapInst(w) {
    return {
      uid: w.uid, speciesId: w.speciesId, name: w.name, level: w.level,
      xp: w.xp, hp: w.hp, maxHp: w.maxHp, stats: w.stats,
      moves: w.moves.map(m => ({ id: m.id, pp: m.pp, maxpp: m.maxpp }))
    };
  },
  _loadInst(o) {
    const inst = {
      uid: o.uid, speciesId: o.speciesId, name: o.name, level: o.level,
      xp: o.xp, hp: o.hp, maxHp: o.maxHp, stats: o.stats,
      moves: o.moves
    };
    A.game.rehydrate(inst);
    if (inst.uid >= A.game._uid) A.game._uid = inst.uid + 1;
    return inst;
  },
  snapshot() {
    return {
      v: 1,
      player: this.player,
      party: this.party.map(w => this._snapInst(w)),
      storage: this.storage.map(w => this._snapInst(w)),
      inventory: this.inventory,
      cinders: this.cinders,
      flags: this.flags,
      kinlog: this.kinlog,
      started: this.started
    };
  },
  restore(o) {
    this.player = o.player;
    this.party = (o.party || []).map(w => this._loadInst(w));
    this.storage = (o.storage || []).map(w => this._loadInst(w));
    this.inventory = o.inventory || {};
    this.cinders = o.cinders || 0;
    this.flags = o.flags || {};
    this.kinlog = o.kinlog || { seen: {}, caught: {} };
    this.started = true;
  }
};
