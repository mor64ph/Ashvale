/* Turn-based battle scene. Handles wild and trainer battles, moves, items,
 * capture, switching, and faints. One battle runs at a time on A.Battle. */
'use strict';

A.Battle = {
  active: false, ended: false,
  time: 0,
  player: null, foe: null, pIdx: 0,
  wild: false, canFlee: true, tutorial: false,
  trainerName: null, team: null, teamIdx: 0, reward: 0,
  opts: null,
  q: [], _msg: null, menuMode: null, sel: 0,
  forcedSwitch: false,
  disp: { p: 0, f: 0 },
  fx: { target: null, t: 0 },
  faintFx: null,

  // ---- Entry points ----------------------------------------------------
  startWild(foe, opts) {
    opts = opts || {};
    this.wild = true; this.canFlee = opts.canFlee !== false; this.tutorial = !!opts.tutorial;
    this.trainerName = null; this.team = null; this.reward = 0;
    this.foe = foe; this.opts = opts;
    this._begin(opts.introText || ('A wild ' + foe.species.name + ' appeared!'));
  },
  startTrainer(team, opts) {
    opts = opts || {};
    this.wild = false; this.canFlee = false; this.tutorial = false;
    this.trainerName = opts.trainerName || 'Warden';
    this.team = team; this.teamIdx = 0; this.reward = opts.reward || 0;
    this.foe = team[0]; this.opts = opts;
    this._begin((opts.introText || (this.trainerName + ' wants to battle!')));
  },

  _begin(introMsg) {
    this.active = true; this.ended = false; this.time = 0;
    this.q = []; this._msg = null; this.menuMode = null; this.sel = 0; this.forcedSwitch = false;
    this.fx = { target: null, t: 0 };
    // Choose the lead battler.
    this.pIdx = A.State.party.findIndex(w => w.hp > 0);
    if (this.pIdx < 0) this.pIdx = 0;
    this.player = A.State.party[this.pIdx];
    A.game.resetBattleStages(this.player);
    A.game.resetBattleStages(this.foe);
    A.State.markSeen(this.foe.speciesId);
    this.disp.p = this.player.hp; this.disp.f = this.foe.hp;
    A.core.push(this);

    // Intro message chain.
    const steps = [];
    steps.push(() => this.say(introMsg));
    if (!this.wild) steps.push(() => this.say(this.trainerName + ' sent out ' + this.foe.name + '!'));
    steps.push(() => this.say('Go, ' + this.player.name + '!'));
    if (this.tutorial) {
      steps.push(() => this.say('Elari: Weaken it first — you want it tired, not beaten.'));
      steps.push(() => this.say('Then open the BAG and throw a Bond Orb.'));
    }
    steps.push(() => this.toMenu());
    this.q = steps;
    this.next();
  },

  // ---- Step / message plumbing ----------------------------------------
  next() {
    if (this.ended) return;
    const s = this.q.shift();
    if (!s) { this.toMenu(); return; }
    s();
  },
  say(text, cb) { this._msg = { text: text, shown: 0, full: false, cb: cb || (() => this.next()) }; },

  toMenu() {
    if (this.ended) return;
    if (this.player.hp <= 0) { this._handlePlayerFaint(); return; }
    this.menuMode = 'main'; this.sel = 0;
  },

  labelOf(w) {
    if (w === this.foe) {
      if (this.wild) return 'the wild ' + w.species.name;
      return this.trainerName + "'s " + w.name;
    }
    return w.name;
  },
  capFirst(s) { return s.charAt(0).toUpperCase() + s.slice(1); },

  // ---- Turn construction ----------------------------------------------
  chooseAction_move(moveObj) {
    this.menuMode = null;
    const foeMove = this.foeChooseMove();
    const pFast = A.game.battleSpd(this.player) >= A.game.battleSpd(this.foe);
    const first = pFast
      ? [this.attackStep(this.player, this.foe, moveObj, true), this.attackStep(this.foe, this.player, foeMove, false)]
      : [this.attackStep(this.foe, this.player, foeMove, false), this.attackStep(this.player, this.foe, moveObj, true)];
    this.q = first.concat([() => this._endOfTurn()]);
    this.next();
  },

  attackStep(attacker, defender, moveObj, isPlayer) {
    return () => {
      if (this.ended || attacker.hp <= 0) { this.next(); return; }
      // Start-of-turn status gate: sleep / paralysis may cost the turn.
      const gate = A.game.preMoveStatus(attacker);
      if (gate.msg) {
        this.say(this.capFirst(this.labelOf(attacker)) + gate.msg, () => {
          if (gate.act === 'ok' || gate.act === 'wake') this._performMove(attacker, defender, moveObj);
          else this.next();
        });
        return;
      }
      this._performMove(attacker, defender, moveObj);
    };
  },

  _performMove(attacker, defender, moveObj) {
    const md = A.data.moves[moveObj.id];
    moveObj.pp = Math.max(0, moveObj.pp - 1);
    const who = this.capFirst(this.labelOf(attacker));
    this.say(who + ' used ' + md.name + '!', () => {
      if (!A.game.moveHits(attacker, moveObj.id)) {
        this.say('But it missed!', () => this.next());
        return;
      }
      if (md.cat === 'status') {
        const txt = this.applyStatus(attacker, defender, md);
        this.say(txt || 'But nothing happened.', () => this.next());
        return;
      }
      const res = A.game.calcDamage(attacker, defender, moveObj.id);
      if (res.mult === 0) {
        this.say("It doesn't affect " + this.labelOf(defender) + '...', () => this.next());
        return;
      }
      let dmg = res.dmg;
      // A burned attacker's physical hits land at half strength.
      if (attacker.ailment === 'burn' && md.cat === 'phys') dmg = Math.max(1, Math.floor(dmg * 0.5));
      defender.hp = Math.max(0, defender.hp - dmg);
      A.Audio.hit(res.mult);
      this.fx = { target: (defender === this.foe ? 'foe' : 'player'), t: 0.32 };
      const eff = A.game.effectivenessText(res.mult);
      const tail = res.crit ? ' A critical hit!' : '';
      const afterHit = () => {
        // Secondary ailment chance carried by the damaging move.
        if (defender.hp > 0 && md.ailment && Math.random() < (md.ailChance || 0) && A.game.inflict(defender, md.ailment)) {
          A.Audio.status();
          this.say(this.capFirst(this.labelOf(defender)) + A.game.ailVerb(md.ailment), () => this._postHit(defender));
          return;
        }
        this._postHit(defender);
      };
      if (eff) this.say(eff + tail, afterHit);
      else if (res.crit) this.say('A critical hit!', afterHit);
      else afterHit();
    });
  },
  _postHit(defender) { if (defender.hp <= 0) this.faintSequence(defender); else this.next(); },

  applyStatus(user, target, md) {
    const e = md.effect;
    if (e === 'atkUp') { user.stage.atk = Math.min(4, user.stage.atk + 1); return this.capFirst(this.labelOf(user)) + "'s attack rose!"; }
    if (e === 'defUp') { user.stage.def = Math.min(4, user.stage.def + 1); return this.capFirst(this.labelOf(user)) + "'s defense rose!"; }
    if (e === 'spdUp') { user.stage.spd = Math.min(4, user.stage.spd + 1); return this.capFirst(this.labelOf(user)) + "'s speed rose!"; }
    if (e === 'accDown') { target.stage.acc = Math.max(-4, target.stage.acc - 1); return this.capFirst(this.labelOf(target)) + "'s accuracy fell!"; }
    // Status moves that inflict an ailment (Lull, Toxin, ...).
    if (md.ailment) {
      if (target.ailment) return this.capFirst(this.labelOf(target)) + ' is already afflicted.';
      if (A.game.inflict(target, md.ailment)) { A.Audio.status(); return this.capFirst(this.labelOf(target)) + A.game.ailVerb(md.ailment); }
      return '';
    }
    return '';
  },

  // End-of-turn residual damage from poison/burn, applied to each battler.
  _endOfTurn() {
    if (this.ended) return;
    const steps = [];
    for (const w of [this.player, this.foe]) steps.push(() => this._residualFor(w));
    steps.push(() => this.toMenu());
    this.q = steps; this.next();
  },
  _residualFor(w) {
    if (this.ended || !w || w.hp <= 0 || !w.ailment) { this.next(); return; }
    const dmg = A.game.residualDamage(w);
    if (dmg <= 0) { this.next(); return; }
    w.hp = Math.max(0, w.hp - dmg);
    A.Audio.status();
    this.fx = { target: (w === this.foe ? 'foe' : 'player'), t: 0.32 };
    const src = w.ailment === 'burn' ? 'its burn' : 'poison';
    this.say(this.capFirst(this.labelOf(w)) + ' is hurt by ' + src + '!', () => {
      if (w.hp <= 0) this.faintSequence(w); else this.next();
    });
  },

  foeChooseMove() {
    const foe = this.foe, tgt = this.player;
    let best = null, bestScore = -1;
    for (const m of foe.moves) {
      if (m.pp <= 0) continue;
      const md = A.data.moves[m.id];
      let score = md.power > 0 ? A.game.calcDamage(foe, tgt, m.id).dmg : 6;
      if (Math.random() < 0.18) score *= Math.random();
      if (score > bestScore) { bestScore = score; best = m; }
    }
    return best || foe.moves[0];
  },

  // ---- Faints ----------------------------------------------------------
  faintSequence(fainted) {
    this.q = []; // this faint ends the current turn
    A.game.clearAilment(fainted);
    if (!A.Settings || A.Settings.animsOn()) this.faintFx = { who: (fainted === this.foe ? 'foe' : 'player'), t: 0.45 };
    if (fainted === this.foe) {
      A.Audio.faint();
      this.say(this.capFirst(this.labelOf(this.foe)) + ' fainted!', () => this._afterFoeFaint());
    } else {
      A.Audio.faint();
      this.say(this.player.name + ' fainted!', () => this._handlePlayerFaint());
    }
  },

  _afterFoeFaint() {
    // Award XP to the current battler.
    const gained = A.game.xpReward(this.foe);
    const ev = A.game.gainXp(this.player, gained);
    const msgs = [() => this.say(this.player.name + ' gained ' + gained + ' XP!')];
    for (const lv of ev.levels) msgs.push(() => this.say(this.player.name + ' grew to Lv ' + lv + '!', () => { A.Audio.levelup(); this.next(); }));
    for (const mv of ev.learned) msgs.push(() => this.say(this.player.name + ' learned ' + A.data.moves[mv].name + '!'));
    if (ev.evolved) {
      msgs.push(() => this.say('What? ' + ev.evolved.from + ' is changing!'));
      msgs.push(() => this.say(ev.evolved.from + ' evolved into ' + ev.evolved.to + '!', () => { A.Audio.levelup(); this.next(); }));
    }
    // Next foe or win.
    if (!this.wild && this.team && this.teamIdx < this.team.length - 1) {
      msgs.push(() => {
        this.teamIdx++;
        this.foe = this.team[this.teamIdx];
        A.game.resetBattleStages(this.foe);
        A.game.clearAilment(this.foe);
        this.faintFx = null;
        A.State.markSeen(this.foe.speciesId);
        this.disp.f = this.foe.hp;
        this.say(this.trainerName + ' sent out ' + this.foe.name + '!', () => this.toMenu());
      });
    } else {
      msgs.push(() => this._winSequence());
    }
    this.q = msgs;
    this.next();
  },

  _handlePlayerFaint() {
    const alive = A.State.party.filter(w => w.hp > 0);
    if (alive.length > 0) {
      this.forcedSwitch = true;
      this.menuMode = 'party'; this.sel = 0;
      this._msg = null;
      this.say('Choose your next Wyldkin.', () => { this.menuMode = 'party'; this.sel = A.State.party.findIndex(w => w.hp > 0); });
    } else {
      this._loseSequence();
    }
  },

  _winSequence() {
    this.q = [];
    if (this.wild) { this.endBattle('win'); return; }
    const msgs = [() => this.say('Kael defeated ' + this.trainerName + '!')];
    if (this.reward > 0) msgs.push(() => { A.State.addCinders(this.reward); this.say('Kael received ' + this.reward + ' Cinders!'); });
    if (this.opts && this.opts.onWin) msgs.push(() => { this.opts.onWin(); this.next(); });
    msgs.push(() => this.endBattle('win'));
    this.q = msgs; this.next();
  },

  _loseSequence() {
    this.q = [
      () => this.say('Kael is out of Wyldkin who can fight.'),
      () => this.say('Kael pulled back to regroup.', () => { this.endBattle('lose'); })
    ];
    this.next();
  },

  endBattle(result) {
    if (this.ended) return;
    this.ended = true; this.active = false; this.menuMode = null; this._msg = null;
    this.faintFx = null;
    for (const w of A.State.party) A.game.clearAilment(w);   // status never leaves the battle
    if (this.foe) A.game.clearAilment(this.foe);
    A.core.pop(); // back to world
    if (A.Save && A.Save.autosave) A.Save.autosave();        // checkpoint after every battle
    if (result === 'lose') {
      A.State.healParty();
      const m = A.data.maps[A.State.player.map];
      if (m && m.spawn) A.World.loadMap(A.State.player.map, m.spawn.x, m.spawn.y, m.spawn.facing);
    }
    if (this.opts && this.opts.onEnd) this.opts.onEnd(result);
    if (result === 'win' && this.opts && this.opts.onWinDone) this.opts.onWinDone();
  },

  // ---- Item / Bag ------------------------------------------------------
  usableItems() {
    return A.State.itemList().filter(id => {
      const it = A.data.items[id];
      return it && (it.kind === 'heal' || it.kind === 'revive' || it.kind === 'capture');
    });
  },
  useItem(id) {
    const it = A.data.items[id];
    this.menuMode = null;
    if (it.kind === 'capture') {
      if (!this.wild) { this.say("You can't bond another Warden's partner!", () => this.toMenu()); return; }
      A.State.removeItem(id);
      this._captureSequence(it);
      return;
    }
    if (it.kind === 'heal') {
      if (this.player.hp >= this.player.maxHp) { this.say(this.player.name + ' is already at full health.', () => { this.menuMode = 'bag'; }); return; }
      A.State.removeItem(id);
      const before = this.player.hp;
      this.player.hp = Math.min(this.player.maxHp, this.player.hp + it.power);
      this.say('Kael used ' + it.name + '. ' + this.player.name + ' recovered ' + (this.player.hp - before) + ' HP.', () => this._foeTurnThenMenu());
      return;
    }
    if (it.kind === 'revive') {
      const target = A.State.party.find(w => w.hp <= 0);
      if (!target) { this.say('No fainted Wyldkin to revive.', () => { this.menuMode = 'bag'; }); return; }
      A.State.removeItem(id);
      target.hp = Math.max(1, Math.floor(target.maxHp * it.power));
      this.say('Kael used ' + it.name + '. ' + target.name + ' was revived!', () => this._foeTurnThenMenu());
      return;
    }
  },
  _foeTurnThenMenu() {
    // An item/switch consumes the turn; the foe strikes back if still able.
    if (this.foe.hp > 0 && this.player.hp > 0) {
      this.q = [this.attackStep(this.foe, this.player, this.foeChooseMove(), false), () => this._endOfTurn()];
      this.next();
    } else { this.toMenu(); }
  },
  _captureSequence(it) {
    const chance = A.game.captureChance(this.foe, it.bonus);
    A.Audio.capture();
    this.say('Kael threw a ' + it.name + '.', () => {
      this.say('The orb rocks... once... twice...', () => {
        if (Math.random() < chance) {
          A.State.markCaught(this.foe.speciesId);
          const where = A.State.addToParty(this.foe);
          let m = 'Gotcha! ' + this.foe.species.name + ' joined the party.';
          if (where === 'storage') m = 'Gotcha! ' + this.foe.species.name + ' was sent to the reserve (party full).';
          const claimed = A.game.claimKinlogMilestones();
          if (claimed.length) {
            this.say(m, () => { A.Audio.levelup(); this.say(claimed.map(c => c.text).join(' '), () => this.endBattle('caught')); });
          } else {
            this.say(m, () => this.endBattle('caught'));
          }
        } else {
          this.say('Argh — it broke free!', () => this._foeTurnThenMenu());
        }
      });
    });
  },

  // ---- Switching -------------------------------------------------------
  doSwitch(idx) {
    if (idx === this.pIdx) { this.say(this.player.name + ' is already in the fight!', () => { this.menuMode = 'party'; }); return; }
    const target = A.State.party[idx];
    if (target.hp <= 0) { this.say(target.name + ' has fainted and cannot fight.', () => { this.menuMode = 'party'; }); return; }
    const wasForced = this.forcedSwitch;
    this.menuMode = null;
    const oldName = this.player.name;
    this.pIdx = idx; this.player = target;
    A.game.resetBattleStages(this.player);
    this.faintFx = null;
    this.disp.p = this.player.hp;
    if (wasForced) {
      this.forcedSwitch = false;
      this.say('Go, ' + this.player.name + '!', () => this.toMenu());
    } else {
      this.say('Come back, ' + oldName + '! Go, ' + this.player.name + '!', () => this._foeTurnThenMenu());
    }
  },

  // ---- Input handling --------------------------------------------------
  update(dt) {
    this.time += dt;
    if (this.fx.t > 0) this.fx.t -= dt;
    if (this.faintFx) { this.faintFx.t -= dt; if (this.faintFx.t <= -0.15) this.faintFx = null; }
    // Ease displayed HP toward actual.
    this.disp.p = this._ease(this.disp.p, this.player ? this.player.hp : 0, dt);
    this.disp.f = this._ease(this.disp.f, this.foe ? this.foe.hp : 0, dt);

    if (this._msg) { this._updateMsg(dt); return; }
    if (this.menuMode === 'main') this._updMain();
    else if (this.menuMode === 'moves') this._updMoves();
    else if (this.menuMode === 'bag') this._updBag();
    else if (this.menuMode === 'party') this._updParty();
  },
  _ease(cur, target, dt) {
    if (cur === target) return target;
    const rate = Math.max(24, Math.abs(target - cur) * 6) * dt;
    if (cur < target) return Math.min(target, cur + rate);
    return Math.max(target, cur - rate);
  },
  _updateMsg(dt) {
    const m = this._msg;
    if (!m.full) {
      m.shown += dt * (A.Settings ? A.Settings.textCps() : 60);
      if (m.shown >= m.text.length) { m.shown = m.text.length; m.full = true; }
      if (A.Input.justPressed('confirm')) { m.shown = m.text.length; m.full = true; }
    } else if (A.Input.justPressed('confirm')) {
      const cb = m.cb; this._msg = null; A.Audio.cursor(); cb();
    }
  },
  _updMain() {
    // 2x2 grid: Fight Bag / Party Run
    if (A.Input.justPressed('left') || A.Input.justPressed('right')) { this.sel ^= 1; A.Audio.cursor(); }
    if (A.Input.justPressed('up') || A.Input.justPressed('down')) { this.sel ^= 2; A.Audio.cursor(); }
    if (A.Input.justPressed('confirm')) {
      A.Audio.confirm();
      if (this.sel === 0) { this.menuMode = 'moves'; this.sel = 0; }
      else if (this.sel === 1) { this.menuMode = 'bag'; this.sel = 0; }
      else if (this.sel === 2) { this.menuMode = 'party'; this.sel = 0; }
      else { this._resolveRun(); }
    }
  },
  _updMoves() {
    const moves = this.player.moves;
    if (A.Input.justPressed('up')) { this.sel = (this.sel - 1 + moves.length) % moves.length; A.Audio.cursor(); }
    if (A.Input.justPressed('down')) { this.sel = (this.sel + 1) % moves.length; A.Audio.cursor(); }
    if (A.Input.justPressed('cancel')) { this.menuMode = 'main'; this.sel = 0; A.Audio.cancel(); return; }
    if (A.Input.justPressed('confirm')) {
      const mv = moves[this.sel];
      if (mv.pp <= 0) { this.say('No PP left for that move!', () => { this.menuMode = 'moves'; }); return; }
      A.Audio.confirm();
      this.chooseAction_move(mv);
    }
  },
  _updBag() {
    const items = this.usableItems();
    if (A.Input.justPressed('cancel')) { this.menuMode = 'main'; this.sel = 0; A.Audio.cancel(); return; }
    if (items.length === 0) return;
    if (this.sel >= items.length) this.sel = items.length - 1;
    if (A.Input.justPressed('up')) { this.sel = (this.sel - 1 + items.length) % items.length; A.Audio.cursor(); }
    if (A.Input.justPressed('down')) { this.sel = (this.sel + 1) % items.length; A.Audio.cursor(); }
    if (A.Input.justPressed('confirm')) { A.Audio.confirm(); this.useItem(items[this.sel]); }
  },
  _updParty() {
    const party = A.State.party;
    if (A.Input.justPressed('up')) { this.sel = (this.sel - 1 + party.length) % party.length; A.Audio.cursor(); }
    if (A.Input.justPressed('down')) { this.sel = (this.sel + 1) % party.length; A.Audio.cursor(); }
    if (A.Input.justPressed('cancel') && !this.forcedSwitch) { this.menuMode = 'main'; this.sel = 0; A.Audio.cancel(); return; }
    if (A.Input.justPressed('confirm')) { A.Audio.confirm(); this.doSwitch(this.sel); }
  },
  _resolveRun() {
    this.menuMode = null;
    if (!this.canFlee) { this.say("You can't flee this battle!", () => this.toMenu()); return; }
    const faster = A.game.battleSpd(this.player) >= A.game.battleSpd(this.foe);
    const chance = faster ? 0.85 : 0.55;
    if (Math.random() < chance) { this.say('Got away safely!', () => this.endBattle('flee')); }
    else { this.say("Couldn't get away!", () => this._foeTurnThenMenu()); }
  },

  // ---- Render ----------------------------------------------------------
  render(ctx) {
    // Bright GBA-style sky.
    const sky = ctx.createLinearGradient(0, 0, 0, A.H * 0.65);
    sky.addColorStop(0, '#6090d8'); sky.addColorStop(0.5, '#90bef0'); sky.addColorStop(1, '#b8d8f8');
    ctx.fillStyle = sky; ctx.fillRect(0, 0, A.W, A.H);
    // Distant green hills.
    ctx.fillStyle = '#78a848';
    ctx.beginPath(); ctx.moveTo(0, 96);
    ctx.lineTo(40, 80); ctx.lineTo(90, 92); ctx.lineTo(150, 74); ctx.lineTo(210, 90); ctx.lineTo(256, 82);
    ctx.lineTo(256, 108); ctx.lineTo(0, 108); ctx.closePath(); ctx.fill();
    ctx.fillStyle = '#60903a';
    ctx.beginPath(); ctx.moveTo(0, 100);
    ctx.lineTo(35, 88); ctx.lineTo(85, 98); ctx.lineTo(145, 82); ctx.lineTo(205, 96); ctx.lineTo(256, 90);
    ctx.lineTo(256, 108); ctx.lineTo(0, 108); ctx.closePath(); ctx.fill();
    // Bright ground (grass).
    const grd = ctx.createLinearGradient(0, A.H * 0.52, 0, A.H);
    grd.addColorStop(0, '#78c840'); grd.addColorStop(1, '#58a028');
    ctx.fillStyle = grd; ctx.fillRect(0, Math.round(A.H * 0.55), A.W, A.H);
    // Grass edge line.
    ctx.fillStyle = '#60aa30'; ctx.fillRect(0, Math.round(A.H * 0.55), A.W, 3);
    // Grass platforms (GBA style bright mounds).
    // Enemy platform.
    ctx.fillStyle = '#4a8820'; this._ellipse(ctx, A.W - 62, 78, 48, 13);
    ctx.fillStyle = '#78c840'; this._ellipse(ctx, A.W - 62, 75, 46, 11);
    ctx.fillStyle = '#98e058'; this._ellipse(ctx, A.W - 62, 73, 34, 7);
    // Player platform.
    ctx.fillStyle = '#4a8820'; this._ellipse(ctx, 60, 141, 54, 15);
    ctx.fillStyle = '#78c840'; this._ellipse(ctx, 60, 138, 52, 13);
    ctx.fillStyle = '#98e058'; this._ellipse(ctx, 60, 136, 40, 8);

    const anims = !A.Settings || A.Settings.animsOn();
    // Foe.
    if (this.foe) this._drawBattler(ctx, this.foe, 'foe', A.W - 62, 60, 30, { flip: true }, anims);
    // Player battler.
    if (this.player && this.player.hp > 0) this._drawBattler(ctx, this.player, 'player', 60, 124, 34, {}, anims);

    // Info panels.
    if (this.foe) this._statPanel(ctx, 6, 10, this.foe, this.disp.f, false);
    if (this.player) this._statPanel(ctx, A.W - 116, 84, this.player, this.disp.p, true);

    // Message / command area.
    this._drawBottom(ctx);
  },
  _ellipse(ctx, cx, cy, rx, ry) { ctx.beginPath(); ctx.ellipse(cx, cy, rx, ry, 0, 0, Math.PI * 2); ctx.fill(); },

  // Draw a battler with hit-shake, hit-flicker, and a faint slide/fade (all
  // gated by the battle-animations setting).
  _drawBattler(ctx, w, side, x, y, s, opts, anims) {
    const ff = this.faintFx && this.faintFx.who === side ? this.faintFx : null;
    if (!anims) { if (!ff) A.Gfx.creature(ctx, w.species, x, y, s, opts); return; }
    // Hit flicker: blink off on alternate frames briefly after a hit.
    if (!ff && this.fx.target === side && this.fx.t > 0 && Math.floor(this.time * 24) % 2 === 0) return;
    let dx = 0, oy = 0, alpha = 1;
    if (this.fx.target === side && this.fx.t > 0) dx = Math.sin(this.time * 70) * this.fx.t * 10;
    if (ff) { const p = Math.max(0, Math.min(1, 1 - ff.t / 0.45)); oy = p * 24; alpha = Math.max(0, 1 - p); }
    ctx.save();
    ctx.globalAlpha = alpha;
    A.Gfx.creature(ctx, w.species, x + dx, y + oy, s, opts);
    ctx.restore();
  },

  _statPanel(ctx, x, y, w, dispHp, showNums) {
    const P = A.Gfx.PAL;
    A.Gfx.panel(ctx, x, y, 110, showNums ? 40 : 30);
    A.Gfx.text(ctx, w.name, x + 6, y + 5, { size: 7, color: P.ink, shadow: false });
    A.Gfx.text(ctx, 'Lv' + w.level, x + 88, y + 5, { size: 7, color: P.ink, shadow: false });
    if (w.ailment && A.game.AILMENTS[w.ailment]) {
      const ail = A.game.AILMENTS[w.ailment];
      A.Gfx.text(ctx, ail.label, x + 58, y + 5, { size: 6, color: ail.color, shadow: false });
    }
    // HP label + bar (Fire Red style).
    A.Gfx.text(ctx, 'HP', x + 6, y + 17, { size: 6, color: '#208820', weight: 'bold', shadow: false });
    A.Gfx.bar(ctx, x + 20, y + 17, 84, 5, dispHp / w.maxHp, A.Gfx.hpColor(dispHp / w.maxHp));
    if (showNums) {
      A.Gfx.text(ctx, Math.ceil(dispHp) + '/' + w.maxHp, x + 104, y + 25, { size: 7, color: P.ink, align: 'right', shadow: false });
      A.Gfx.text(ctx, 'EXP', x + 6, y + 33, { size: 5, color: P.amber, shadow: false });
      A.Gfx.bar(ctx, x + 20, y + 33, 84, 3, A.game.xpProgress(w), P.amber);
    }
  },

  _drawBottom(ctx) {
    const by = A.H - 42, bh = 38;
    if (this._msg) {
      A.Gfx.panel(ctx, 4, by, A.W - 8, bh);
      const lines = A.Gfx.wrap(this._msg.text, 46);
      let rem = Math.floor(this._msg.shown), ly = by + 8;
      for (const line of lines) {
        const take = Math.max(0, Math.min(line.length, rem));
        A.Gfx.text(ctx, line.slice(0, take), 12, ly);
        rem -= line.length + 1; ly += 11;
        if (rem <= 0 && take < line.length) break;
      }
      if (this._msg.full) A.Gfx.text(ctx, '▼', A.W - 16, by + bh - 12, { color: A.Gfx.PAL.ink, shadow: false });
      return;
    }
    if (this.menuMode === 'main') {
      A.Gfx.panel(ctx, 4, by, A.W - 100, bh);
      A.Gfx.text(ctx, 'What will', 12, by + 8, { size: 7, color: A.Gfx.PAL.ink, shadow: false });
      A.Gfx.text(ctx, this.player.name + ' do?', 12, by + 19, { size: 7, color: A.Gfx.PAL.ink, shadow: false });
      const opts = ['Fight', 'Bag', 'Party', 'Run'];
      const gx = A.W - 92, gy = by;
      A.Gfx.panel(ctx, gx, gy, 88, bh);
      for (let i = 0; i < 4; i++) {
        const ox = gx + 8 + (i % 2) * 42, oy = gy + 8 + Math.floor(i / 2) * 15;
        if (i === this.sel) A.Gfx.text(ctx, '▶', ox - 7, oy, { color: A.Gfx.PAL.ember, shadow: false });
        A.Gfx.text(ctx, opts[i], ox, oy, { size: 8, color: A.Gfx.PAL.ink, shadow: false });
      }
      return;
    }
    if (this.menuMode === 'moves') {
      A.Gfx.panel(ctx, 4, by, A.W - 8, bh);
      const moves = this.player.moves;
      for (let i = 0; i < moves.length; i++) {
        const md = A.data.moves[moves[i].id];
        const ox = 12 + (i % 2) * 122, oy = by + 6 + Math.floor(i / 2) * 15;
        if (i === this.sel) A.Gfx.text(ctx, '▶', ox - 7, oy, { color: A.Gfx.PAL.ember, shadow: false });
        A.Gfx.text(ctx, md.name, ox, oy, { size: 7, color: A.data.types.colors[md.type], shadow: false });
        A.Gfx.text(ctx, 'PP ' + moves[i].pp + '/' + moves[i].maxpp, ox, oy + 7, { size: 6, color: A.Gfx.PAL.dim, shadow: false });
      }
      const sm = A.data.moves[moves[this.sel].id];
      A.Gfx.text(ctx, sm.type + '  Pow ' + (sm.power || '-') + '  Acc ' + sm.acc, A.W - 122, by + bh - 9, { size: 6, color: A.Gfx.PAL.dim, shadow: false });
      return;
    }
    if (this.menuMode === 'bag') {
      A.Gfx.panel(ctx, 4, by, A.W - 8, bh);
      const items = this.usableItems();
      if (items.length === 0) { A.Gfx.text(ctx, 'Bag is empty. (X to go back)', 12, by + 12); return; }
      const start = Math.max(0, Math.min(this.sel - 1, items.length - 3));
      for (let i = start; i < Math.min(items.length, start + 3); i++) {
        const it = A.data.items[items[i]];
        const oy = by + 6 + (i - start) * 10;
        if (i === this.sel) A.Gfx.text(ctx, '▶', 8, oy, { color: '#e6b24a' });
        A.Gfx.text(ctx, it.name + ' x' + A.State.itemCount(items[i]), 16, oy, { size: 7 });
      }
      A.Gfx.text(ctx, 'X: back', A.W - 44, by + bh - 10, { size: 6, color: A.Gfx.PAL.dim, shadow: false });
      return;
    }
    if (this.menuMode === 'party') {
      A.Gfx.panel(ctx, 4, by, A.W - 8, bh);
      const party = A.State.party;
      const start = Math.max(0, Math.min(this.sel - 1, party.length - 3));
      for (let i = start; i < Math.min(party.length, start + 3); i++) {
        const w = party[i];
        const oy = by + 6 + (i - start) * 10;
        if (i === this.sel) A.Gfx.text(ctx, '▶', 8, oy, { color: '#e6b24a' });
        const col = w.hp <= 0 ? '#e83030' : (i === this.pIdx ? A.Gfx.PAL.ember : A.Gfx.PAL.ink);
        A.Gfx.text(ctx, w.name + ' Lv' + w.level + '  ' + Math.ceil(w.hp) + '/' + w.maxHp + (i === this.pIdx ? ' (active)' : ''), 16, oy, { size: 7, color: col });
      }
      if (!this.forcedSwitch) A.Gfx.text(ctx, 'X: back', A.W - 44, by + bh - 10, { size: 6, color: A.Gfx.PAL.dim, shadow: false });
      return;
    }
  }
};
