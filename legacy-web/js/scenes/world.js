/* Overworld scene: grid movement, collision, tile rendering, NPCs,
 * warps, step-on triggers, interaction, and wild encounters.
 * A single persistent scene; warps reload the current map in place. */
'use strict';

A.World = {
  map: null, mapId: null, w: 0, h: 0,
  px: 0, py: 0, tx: 0, ty: 0, facing: 'down',
  moving: false, fromX: 0, fromY: 0, toTX: 0, toTY: 0, moveT: 0, moveDur: 0.16,
  time: 0, encCooldown: 0,

  // ---- Map loading -----------------------------------------------------
  loadMap(mapId, tx, ty, facing) {
    const m = A.data.maps[mapId];
    this.map = m; this.mapId = mapId;
    this.h = m.tiles.length; this.w = m.tiles[0].length;
    this.tx = tx; this.ty = ty;
    this.px = tx * A.TILE; this.py = ty * A.TILE;
    this.facing = facing || 'down';
    this.moving = false; this.moveT = 0; this.encCooldown = 1;
    A.State.player.map = mapId; A.State.player.tx = tx; A.State.player.ty = ty; A.State.player.facing = this.facing;
    this._centerCam();
    const enteredFlag = 'entered_' + mapId;
    const first = !A.State.flag(enteredFlag);
    A.State.setFlag(enteredFlag);
    if (m.onEnter) m.onEnter(first);
    // Autosave checkpoint when arriving at a settlement on the world map.
    if (A.Save && A.State.started && A.data.worldMap && A.data.worldMap.nodes[mapId]) A.Save.autosave();
  },

  enter() {
    // Resume onto whatever map the state says (fresh load or returning from battle/menu).
    if (!this.map || this.mapId !== A.State.player.map) {
      this.loadMap(A.State.player.map, A.State.player.tx, A.State.player.ty, A.State.player.facing);
    } else {
      this.encCooldown = Math.max(this.encCooldown, 1);
    }
  },

  tileAt(x, y) {
    if (x < 0 || y < 0 || x >= this.w || y >= this.h) return ' ';
    return this.map.tiles[y][x];
  },
  defAt(x, y) { return A.data.tileDefs[this.tileAt(x, y)] || {}; },

  occupantAt(x, y) {
    const npcs = this.map.npcs || [];
    for (const n of npcs) {
      if (n.visibleIf && !n.visibleIf()) continue;
      if (n.x === x && n.y === y) return n;
    }
    return null;
  },

  isWalkable(x, y) {
    if (this.defAt(x, y).solid) return false;
    const occ = this.occupantAt(x, y);
    if (occ) return false; // people/creatures block (wild handled before move)
    return true;
  },

  _centerCam() {
    A.Camera.centerOn(this.px + A.TILE / 2, this.py + A.TILE / 2, this.w * A.TILE, this.h * A.TILE);
  },

  // ---- Update ----------------------------------------------------------
  update(dt) {
    this.time += dt;
    if (A.FX && A.FX.busy()) return;   // hold movement/input while a screen wipe plays

    if (this.moving) {
      this.moveT += dt;
      const p = Math.min(1, this.moveT / this.moveDur);
      this.px = this.fromX + (this.toTX * A.TILE - this.fromX) * p;
      this.py = this.fromY + (this.toTY * A.TILE - this.fromY) * p;
      this._centerCam();
      if (p >= 1) {
        this.moving = false;
        this.tx = this.toTX; this.ty = this.toTY;
        this.px = this.tx * A.TILE; this.py = this.ty * A.TILE;
        A.State.player.tx = this.tx; A.State.player.ty = this.ty;
        if (this.encCooldown > 0) this.encCooldown--;
        this._onArrive();
      }
      return;
    }

    if (A.Input.justPressed('menu')) { A.core.push(A.scenes.Menu()); return; }
    if (A.Input.justPressed('confirm')) { this._interact(); return; }

    const dir = A.Input.anyDir();
    if (dir) {
      this.facing = dir;
      A.State.player.facing = dir;
      const d = A.World.DIRS[dir];
      const nx = this.tx + d[0], ny = this.ty + d[1];
      // Bumping a wild Wyldkin starts a battle.
      const occ = this.occupantAt(nx, ny);
      if (occ && occ.kind === 'wild') { this._startWildNpc(occ); return; }
      if (this.isWalkable(nx, ny)) {
        this.moving = true; this.moveT = 0;
        this.moveDur = A.Input.held('run') ? 0.09 : 0.16;
        this.fromX = this.px; this.fromY = this.py;
        this.toTX = nx; this.toTY = ny;
      }
    }
  },

  _onArrive() {
    const m = this.map;
    // Step-on triggers (fire once).
    for (const trg of (m.triggers || [])) {
      if (trg.x === this.tx && trg.y === this.ty && !A.State.flag(trg.once)) {
        A.State.setFlag(trg.once);
        trg.run();
        return;
      }
    }
    // Warps.
    for (const w of (m.warps || [])) {
      if (w.x === this.tx && w.y === this.ty) {
        if (w.requireFlag && !A.State.flag(w.requireFlag)) {
          if (w.lockedMsg) A.UI.say(w.lockedMsg);
          return;
        }
        if (A.FX) A.FX.wipe(() => this.loadMap(w.to, w.tx, w.ty, w.facing));
        else this.loadMap(w.to, w.tx, w.ty, w.facing);
        return;
      }
    }
    // Wild encounter in tall grass.
    const def = this.defAt(this.tx, this.ty);
    if (def.encounter && this.encCooldown <= 0) {
      const enc = m.encounters;
      if (enc && (!enc.requireFlag || A.State.flag(enc.requireFlag))) {
        if (Math.random() < enc.rate) this._rollEncounter(enc);
      }
    }
  },

  _rollEncounter(enc) {
    let total = 0; for (const e of enc.table) total += e.w;
    let r = Math.random() * total, pick = enc.table[0];
    for (const e of enc.table) { r -= e.w; if (r <= 0) { pick = e; break; } }
    const level = A.game.rollEncounterLevel(pick, A.Settings.diffOffset());
    const foe = A.game.createWyldkin(pick.s, level);
    this.encCooldown = 3;
    A.Audio.encounter();
    this._toBattle(() => A.Battle.startWild(foe, { canFlee: true }));
  },

  // Fade into a battle (or start it immediately if transitions are unavailable).
  _toBattle(start) { if (A.FX) A.FX.wipe(start); else start(); },

  _startWildNpc(npc) {
    const foe = A.game.createWyldkin(npc.species, npc.level);
    A.Audio.encounter();
    this._toBattle(() => A.Battle.startWild(foe, {
      canFlee: true, introText: 'A wild ' + foe.species.name + ' blocks the road!',
      onEnd: function (result) {
        if (result === 'win' || result === 'caught') A.State.setFlag(npc.wildFlag);
      }
    }));
  },

  // Fellow trainers on the routes. Interact to battle; once beaten (flag set)
  // they give a post-match line instead. Levels can scale to the party so a
  // late revisit still matters.
  _startTrainerNpc(npc) {
    if (npc.trainerFlag && A.State.flag(npc.trainerFlag)) {
      A.UI.say(npc.afterText || (npc.name + ': Good match. The road ahead is yours.'),
        { defaultSpeaker: npc.name });
      return;
    }
    const avg = Math.round(A.game.partyAvgLevel());
    const dif = A.Settings.diffOffset();
    const team = npc.team.map(function (t) {
      let lvl = t.lvl;
      if (npc.scale) lvl = Math.max(t.lvl, avg + (t.boss ? 1 : -1)); // keep rematches/late visits relevant
      lvl = Math.max(2, Math.min(100, Math.round(lvl + dif)));
      return A.game.createWyldkin(t.s, lvl);
    });
    A.Audio.encounter();
    this._toBattle(() => A.Battle.startTrainer(team, {
      trainerName: npc.name || 'Trainer',
      reward: npc.reward || 0,
      introText: npc.introText,
      onWin: function () { if (npc.trainerFlag) A.State.setFlag(npc.trainerFlag); }
    }));
  },

  _interact() {
    const d = A.World.DIRS[this.facing];
    const fx = this.tx + d[0], fy = this.ty + d[1];
    // Signs / tile interactables (flavor text and searchable rewards).
    for (const s of (this.map.signs || [])) {
      if (s.x === fx && s.y === fy && (s.text || s.give)) { this._interactObj(s); return; }
    }
    // NPCs and object props.
    const occ = this.occupantAt(fx, fy);
    if (occ) {
      if (occ.kind === 'wild') { this._startWildNpc(occ); return; }
      if (occ.facing !== undefined && occ.turnToPlayer !== false && occ.kind !== 'object') {
        const opp = { up: 'down', down: 'up', left: 'right', right: 'left' };
        occ.facing = opp[this.facing];
      }
      if (occ.kind === 'trainer') { this._startTrainerNpc(occ); return; }
      if (typeof occ.talk === 'function') { occ.talk(); return; }
      if (occ.talk) { A.UI.say(occ.talk, { defaultSpeaker: occ.name }); return; }
      if (occ.text || occ.give) { this._interactObj(occ); return; }
    }
  },

  // Flavor text + optional one-time reward for a sign or object prop.
  _interactObj(o) {
    if (o.give) {
      const key = o.once || ('_got_' + this.mapId + '_' + o.x + '_' + o.y);
      if (!A.State.flag(key)) {
        A.State.setFlag(key);
        const got = this._grantText(o.give);
        A.Audio.confirm();
        const pages = []; if (o.text) pages.push(o.text);
        pages.push('Kael found ' + got + '.');
        A.UI.say(pages);
      } else {
        A.UI.say(o.emptyText || o.text || "Nothing left here.");
      }
      return;
    }
    if (o.text) A.UI.say(o.text);
  },
  _grantText(give) {
    const parts = [];
    if (give.item) { A.State.addItem(give.item, give.count || 1); parts.push((give.count || 1) + 'x ' + A.data.items[give.item].name); }
    if (give.cinders) { A.State.addCinders(give.cinders); parts.push(give.cinders + ' Cinders'); }
    return parts.join(' and ');
  },

  // ---- Render ----------------------------------------------------------
  render(ctx) {
    if (!this.map) return;
    const cam = A.Camera;
    const t0x = Math.floor(cam.x / A.TILE), t0y = Math.floor(cam.y / A.TILE);
    const t1x = t0x + A.VIEW_W + 1, t1y = t0y + A.VIEW_H + 1;
    for (let y = t0y; y <= t1y; y++) {
      for (let x = t0x; x <= t1x; x++) {
        if (x < 0 || y < 0 || x >= this.w || y >= this.h) continue;
        this._drawTile(ctx, this.map.tiles[y][x], x * A.TILE - cam.x, y * A.TILE - cam.y, x, y);
      }
    }

    // Corium overlay on the ridge (Beat 8).
    if (this.mapId === 'corium_ridge' && A.State.flag('coriumVisible') && !A.State.flag('act1done')) {
      this._drawCorium(ctx);
    }

    // Actors sorted by Y so lower ones overlap correctly.
    const actors = [];
    for (const n of (this.map.npcs || [])) {
      if (n.visibleIf && !n.visibleIf()) continue;
      actors.push({ y: n.y, draw: () => this._drawNpc(ctx, n) });
    }
    actors.push({ y: this.ty, draw: () => this._drawPlayer(ctx) });
    actors.sort((a, b) => a.y - b.y);
    for (const a of actors) a.draw();

    // Per-map ambient wash, then a vignette for depth.
    if (this.map.ambient) { ctx.fillStyle = this.map.ambient; ctx.fillRect(0, 0, A.W, A.H); }
    if (this.map.tint) { ctx.fillStyle = this.map.tint; ctx.fillRect(0, 0, A.W, A.H); }
    this._drawVignette(ctx);
    if (this.map.hud !== false) this._drawHud(ctx);
  },

  _drawVignette(ctx) {
    if (!this._vig) {
      const g = ctx.createRadialGradient(A.W / 2, A.H / 2, A.H * 0.42, A.W / 2, A.H / 2, A.H * 0.9);
      g.addColorStop(0, 'rgba(0,0,0,0)');
      g.addColorStop(0.7, 'rgba(0,0,0,0)');
      g.addColorStop(1, 'rgba(0,0,0,0.12)');
      this._vig = g;
    }
    ctx.fillStyle = this._vig; ctx.fillRect(0, 0, A.W, A.H);
  },

  _rand(x, y) {
    let n = (x * 374761393 + y * 668265263) | 0;
    n = (n ^ (n >> 13)) * 1274126177 | 0;
    return ((n ^ (n >> 16)) >>> 0) / 4294967296;
  },

  _drawTile(ctx, ch, sx, sy, tx, ty) {
    const T = A.TILE;
    const rnd = this._rand(tx, ty);
    const R = (dx, dy, w, h, c) => { ctx.fillStyle = c; ctx.fillRect(sx + dx, sy + dy, w, h); };
    const sway = Math.round(Math.sin(this.time * 1.6 + tx * 0.7 + ty * 0.3));
    switch (ch) {
      case '.': // dirt / ash path — warm sandy brown
        R(0, 0, T, T, '#b8a060'); R(0, 0, T, T, rnd > 0.5 ? '#b8a060' : '#b09858');
        R(2 + (rnd * 9 | 0), 3 + (rnd * 9 | 0), 2, 2, '#a08848');
        R(11 - (rnd * 6 | 0), 10, 1, 1, '#c8b070'); break;
      case ',': // short grass
        R(0, 0, T, T, '#70c020'); R(0, 0, T, T, rnd > 0.6 ? '#78c828' : '#68b818');
        R(2 + sway, 3, 1, 3, '#509010'); R(8, 8 + sway, 1, 3, '#509010'); R(12, 5, 1, 3, '#60a818'); break;
      case '*': // tall grass (encounter zone)
        R(0, 0, T, T, '#60b018');
        for (let i = 0; i < 5; i++) {
          const gx = 1 + ((i * 3 + (rnd * 3 | 0)) % 13);
          const sw = (i % 2 ? sway : -sway);
          ctx.fillStyle = i % 2 ? '#489010' : '#58a018';
          ctx.fillRect(sx + gx + sw, sy + 3, 2, 11);
        }
        R(0, 12, T, 4, '#488010'); break;
      case 'P': // pebble / stone path
        R(0, 0, T, T, '#c8b870'); R(0, 0, T, 1, '#d8c880'); R(0, T - 1, T, 1, '#b0a060');
        R(2, 3, 5, 4, '#c0b068'); R(9, 9, 4, 3, '#b8a860'); R(1, 10, 3, 2, '#d0c078'); break;
      case 'F': R(0, 0, T, T, '#c0a050'); R(0, 0, T, 1, '#d0b060'); R(0, 5, T, 1, '#a08840'); R(0, 11, T, 1, '#a08840'); break;
      case 'D': R(0, 0, T, T, '#702818'); R(3, 1, 10, 14, '#4a1808'); R(4, 2, 8, 12, '#5a2010'); R(4, 2, 8, 1, '#7a3820'); R(10, 7, 2, 2, '#f0d060'); break;
      case 'L': {
        R(0, 0, T, T, '#c0b870');
        const pulse = 0.5 + 0.5 * Math.sin(this.time * 3 + tx * 0.6 + ty * 0.6);
        ctx.globalAlpha = 0.3 + 0.4 * pulse; R(1, 1, T - 2, T - 2, '#fff8b0'); ctx.globalAlpha = 0.9;
        R(5, 5, 6, 6, '#fffae8'); ctx.globalAlpha = 1; break;
      }
      case 'r': // rubble / rough stone
        R(0, 0, T, T, '#989080'); R(0, 0, T, T, rnd > 0.5 ? '#989080' : '#908878');
        R(3, 3, 2, 2, '#807870'); R(9 - (rnd * 4 | 0), 10, 3, 2, '#807870'); R(11, 3, 1, 1, '#b0a898'); break;
      case 'g': // indoor grass / turf
        R(0, 0, T, T, '#68b830'); R(0, 0, T, T, rnd > 0.5 ? '#68b830' : '#60b028');
        R(2 + sway, 3, 1, 3, '#489018'); R(9, 8 + sway, 1, 3, '#489018'); R(12, 5, 1, 3, '#78c840'); break;
      case 'f': // flower grass
        R(0, 0, T, T, '#68b830');
        const fc = ['#f83060', '#f8d030', '#d858e8', '#f87830'][(rnd * 4) | 0];
        R(3, 4, 2, 2, fc); R(10, 9, 2, 2, fc); R(6, 10, 2, 2, '#f8e030'); R(3, 4, 1, 1, '#fff'); break;
      case '_': R(0, 0, T, T, '#b08840'); R(0, 2, T, 1, '#907030'); R(0, 8, T, 1, '#907030'); R(0, 14, T, 1, '#907030'); break;
      case 'T': // tree
        R(0, 0, T, T, '#70c020');
        A.Gfx.shadow(ctx, sx + 8, sy + 14, 6, 2, 0.22);
        R(7, 9, 3, 6, '#583020'); R(7, 9, 1, 6, '#6a3c28');
        R(2, 0, 12, 11, '#286828'); R(3, 1, 11, 3, '#307830'); R(4, 1, 4, 3, '#387838');
        R(9, 6, 3, 3, '#205820'); R(3, 8, 3, 2, '#205820'); break;
      case '#': // stone wall
        R(0, 0, T, T, '#a09898'); R(0, 0, T, 1, '#b8b0a8'); R(0, T - 1, T, 1, '#887870');
        R(0, 5, 7, 1, '#887870'); R(0, 10, 9, 1, '#887870'); R(7, 0, 1, 5, '#887870'); R(4, 6, 1, 4, '#887870'); break;
      case 'H': // house interior floor
        R(0, 0, T, T, '#d0b860'); R(0, 0, T, 1, '#e0c870'); R(0, 5, T, 1, '#b09040'); R(0, 10, T, 1, '#b09040');
        R(5, 2, 6, 3, '#6080b0'); R(6, 2, 4, 2, '#7898d0'); break;
      case 'B': R(0, 0, T, T, '#c03828'); R(0, 0, T, 2, '#d04838'); R(0, 7, T, 1, '#982818'); R(0, 13, T, 1, '#982818'); break;
      case 'R': // rock / boulder
        R(0, 0, T, T, '#70c020'); A.Gfx.shadow(ctx, sx + 8, sy + 14, 6, 2, 0.2);
        R(1, 3, 14, 11, '#908888'); R(3, 4, 5, 3, '#a09898'); R(9, 8, 4, 3, '#787070'); R(1, 12, 14, 2, '#686060'); break;
      case '~': { // water
        const b = 0.5 + 0.5 * Math.sin(this.time * 1.4 + tx * 0.5 + ty * 0.5);
        R(0, 0, T, T, '#4070f8'); R(0, 0, T, T, b > 0.5 ? '#4878f8' : '#3868f0');
        const sh = Math.round(Math.sin(this.time * 2 + tx) * 2);
        ctx.fillStyle = '#80b0ff'; ctx.fillRect(sx + 2, sy + 5 + sh, 5, 1); ctx.fillRect(sx + 9, sy + 10 - sh, 4, 1);
        ctx.fillStyle = 'rgba(200,220,255,0.45)'; ctx.fillRect(sx + 3, sy + 6 + sh, 3, 1); break;
      }
      case '=': R(0, 0, T, T, '#70c020'); R(2, 4, 2, 9, '#8a6030'); R(11, 4, 2, 9, '#8a6030'); R(0, 5, T, 2, '#a07838'); R(0, 5, T, 1, '#b08848'); break;
      case 'M': // milestone marker
        R(0, 0, T, T, '#70c020'); A.Gfx.shadow(ctx, sx + 8, sy + 15, 6, 2, 0.25);
        R(3, 1, 10, 15, '#b0a898'); R(3, 1, 10, 2, '#c0b8b0'); R(3, 1, 2, 15, '#989088');
        const mg = 0.5 + 0.5 * Math.sin(this.time * 2);
        ctx.globalAlpha = 0.5 + 0.4 * mg; R(6, 6, 3, 4, '#f09050'); ctx.globalAlpha = 1; break;
      case 'S': R(0, 0, T, T, '#70c020'); R(7, 7, 2, 8, '#7a5030'); R(2, 2, 12, 6, '#b08840'); R(2, 2, 12, 1, '#c8a050'); R(3, 4, 10, 1, '#907030'); break;
      case 'W': // well
        R(0, 0, T, T, '#70c020'); R(2, 3, 12, 11, '#909888'); R(4, 5, 8, 7, '#4878b0'); R(2, 2, 12, 1, '#a0a898');
        R(3, 1, 2, 14, '#787870'); R(11, 1, 2, 14, '#787870'); break;
      case 's': // sand / dunes
        R(0, 0, T, T, '#e0c870'); R(0, 0, T, T, rnd > 0.5 ? '#e0c870' : '#d8c068');
        R(2 + (rnd * 8 | 0), 4 + (rnd * 6 | 0), 2, 1, '#c8a850');
        R(10 - (rnd * 5 | 0), 11, 3, 1, '#ecd888'); break;
      case 'c': // cobblestone street
        R(0, 0, T, T, '#989080'); R(0, 0, T, T, rnd > 0.5 ? '#989080' : '#908878');
        R(0, 7, T, 1, '#787060'); R(7, 0, 1, 8, '#787060'); R(3, 8, 1, 8, '#787060'); R(12, 8, 1, 8, '#787060');
        R(1, 1, 5, 5, '#a8a090'); R(9, 2, 4, 4, '#a09888'); break;
      case 'b': // boardwalk / bridge over water
        R(0, 0, T, T, '#4070f8');
        R(0, 2, T, 12, '#b89040'); R(0, 2, T, 1, '#d0b050'); R(0, 8, T, 1, '#806020');
        R(4, 2, 1, 12, '#907030'); R(11, 2, 1, 12, '#907030'); break;
      case 'm': { // marsh / wet mud with reeds
        const mb = 0.5 + 0.5 * Math.sin(this.time * 1.3 + tx * 0.5 + ty * 0.4);
        R(0, 0, T, T, '#3b4a2e'); R(0, 0, T, T, rnd > 0.5 ? '#3b4a2e' : '#374528');
        ctx.globalAlpha = 0.4 + 0.3 * mb; R(3 + (rnd * 5 | 0), 9, 4, 2, '#4a6a5a'); ctx.globalAlpha = 1;
        R(2 + sway, 1, 1, 5, '#2c5030'); R(9, 2 + sway, 1, 6, '#2c5030'); R(12, 4, 1, 4, '#356038'); break;
      }
      case 'e': { // scorched ground (keeps dark — it's burnt land)
        R(0, 0, T, T, '#504040'); R(0, 0, T, T, rnd > 0.5 ? '#504040' : '#483838');
        const eg = 0.5 + 0.5 * Math.sin(this.time * 2.2 + tx * 0.7 + ty * 0.5);
        ctx.globalAlpha = 0.3 + 0.35 * eg; R(3, 7, 6, 1, '#f07030'); R(9, 3, 1, 5, '#e05818'); ctx.globalAlpha = 1;
        R(2, 2, 2, 1, '#382828'); R(11, 10, 2, 1, '#382828'); break;
      }
      case 'v': // metal decking (interior)
        R(0, 0, T, T, '#7880a0'); R(0, 0, T, 1, '#8890b0'); R(0, T - 1, T, 1, '#606878');
        R(0, 7, T, 1, '#606878'); R(7, 0, 1, T, '#606878');
        R(1, 1, 1, 1, '#9098b8'); R(13, 1, 1, 1, '#9098b8'); R(1, 13, 1, 1, '#9098b8'); R(13, 13, 1, 1, '#9098b8'); break;
      case 'C': // counter (solid)
        R(0, 6, T, 10, '#906830'); R(0, 6, T, 1, '#a87840');
        R(0, 0, T, 6, '#c09050'); R(0, 0, T, 1, '#d0a860'); R(0, 5, T, 1, '#785020'); break;
      case 'i': { // machinery / conduit (solid)
        R(0, 0, T, T, '#607090'); R(0, 0, T, 1, '#7080a0'); R(0, T - 1, T, 1, '#485868');
        R(2, 2, 5, 12, '#708090'); R(9, 2, 5, 12, '#708090');
        const ig = 0.5 + 0.5 * Math.sin(this.time * 3 + tx + ty);
        ctx.globalAlpha = 0.5 + 0.4 * ig; R(4, 4, 2, 2, '#50e8f8'); R(10, 9, 2, 2, '#f8e050'); ctx.globalAlpha = 1; break;
      }
      case ' ': R(0, 0, T, T, '#c8d0e0'); break;
      default: R(0, 0, T, T, '#b8a060');
    }
  },

  _drawNpc(ctx, n) {
    const sx = n.x * A.TILE - A.Camera.x, sy = n.y * A.TILE - A.Camera.y;
    if (n.kind === 'creature' || n.kind === 'wild') {
      const spec = A.data.wyldkin[n.species];
      const bob = Math.sin(this.time * 3) * 1;
      A.Gfx.creature(ctx, spec, sx + A.TILE / 2, sy + A.TILE / 2 + bob, 14);
    } else if (n.kind === 'object') {
      this._drawObject(ctx, n.sprite, sx, sy);
    } else {
      A.Gfx.actor(ctx, sx, sy, n.colors, n.facing || 'down');
    }
  },

  _drawObject(ctx, sprite, sx, sy) {
    const T = A.TILE;
    A.Gfx.shadow(ctx, sx + 8, sy + 14, 6, 2, 0.24);
    const R = (dx, dy, w, h, c) => { ctx.fillStyle = c; ctx.fillRect(sx + dx, sy + dy, w, h); };
    switch (sprite) {
      case 'crate': R(2, 4, 12, 11, '#6a4c2e'); R(2, 4, 12, 1, '#835f3c'); R(2, 9, 12, 1, '#4f3a1f'); R(7, 4, 2, 11, '#4f3a1f'); break;
      case 'barrel': R(3, 3, 10, 12, '#5a4530'); R(3, 3, 10, 2, '#6f553a'); R(3, 7, 10, 1, '#3f2f1f'); R(3, 11, 10, 1, '#3f2f1f'); break;
      case 'tablet': R(3, 2, 10, 13, '#5c5964'); R(4, 3, 8, 11, '#43414c'); R(5, 5, 6, 1, '#8a879a'); R(5, 8, 6, 1, '#8a879a'); R(5, 11, 4, 1, '#8a879a'); break;
      case 'terminal': R(2, 3, 12, 12, '#33313b'); R(3, 4, 10, 6, '#1c3a2a'); ctx.globalAlpha = 0.6 + 0.4 * Math.sin(this.time * 4); R(4, 5, 8, 4, '#4de08a'); ctx.globalAlpha = 1; R(4, 11, 8, 3, '#26242c'); break;
      case 'memorial': R(5, 1, 6, 14, '#8a827a'); R(3, 5, 10, 3, '#8a827a'); R(5, 1, 6, 1, '#9c948c'); R(7, 8, 2, 2, '#5f584f'); break;
      case 'grave': R(4, 4, 8, 11, '#77706a'); R(4, 4, 8, 3, '#877f78'); R(6, 8, 4, 1, '#5a544e'); R(6, 10, 3, 1, '#5a544e'); break;
      case 'dummy': R(6, 6, 4, 9, '#6a4c2e'); R(3, 4, 10, 6, '#b89a68'); R(3, 4, 10, 1, '#cbb082'); R(6, 6, 4, 3, '#8a6f48'); break;
      case 'sack': R(3, 5, 10, 10, '#8a7048'); R(5, 3, 6, 3, '#6f5836'); R(4, 8, 8, 1, '#6f5836'); break;
      default: R(3, 4, 10, 11, '#6a6258');
    }
  },

  _drawPlayer(ctx) {
    const sx = Math.round(this.px - A.Camera.x), sy = Math.round(this.py - A.Camera.y);
    const bob = this.moving ? Math.abs(Math.sin(this.moveT / this.moveDur * Math.PI)) * -1 : 0;
    const step = this.moving ? (Math.floor(this.moveT / this.moveDur * 4) % 2 === 0 ? 1 : 2) : 0;
    A.Gfx.actor(ctx, sx, sy + bob, { hair: '#2a2320', body: '#5a4a6a', skin: '#e0b088' }, this.facing, { step: step });
  },

  _drawCorium(ctx) {
    const pulse = 0.5 + 0.5 * Math.sin(this.time * 1.5);
    ctx.save();
    // Distant glow in the valley.
    ctx.globalAlpha = 0.25 + 0.2 * pulse;
    ctx.fillStyle = '#ff7a3a';
    ctx.fillRect(0, 8, A.W, 46);
    ctx.globalAlpha = 1;
    A.Gfx.creature(ctx, A.data.wyldkin.corium, A.W / 2, 34, 42);
    ctx.globalAlpha = 0.15 + 0.15 * pulse;
    ctx.fillStyle = '#ffd070';
    ctx.beginPath(); ctx.arc(A.W / 2, 34, 34, 0, Math.PI * 2); ctx.fill();
    ctx.restore();
  },

  _drawHud(ctx) {
    const P = A.Gfx.PAL;
    const active = A.State.activeWyldkin();
    // Location label (dark text with light outline for readability over tiles).
    A.Gfx.text(ctx, (this.map.name || '').toUpperCase(), 6, 4,
      { size: 7, color: P.ink, outline: true, outlineColor: 'rgba(240,237,224,0.8)', spacing: 1 });
    // Active-partner readout.
    if (active) {
      A.Gfx.panel(ctx, 3, 14, 106, 29);
      A.Gfx.creature(ctx, active.species, 15, 30, 16, { shadow: false });
      A.Gfx.text(ctx, active.name, 27, 17, { size: 7, color: P.ink, shadow: false });
      A.Gfx.text(ctx, 'Lv' + active.level, 90, 17, { size: 7, color: P.dim, shadow: false });
      A.Gfx.text(ctx, 'HP', 27, 27, { size: 5, color: '#208820', weight: 'bold', shadow: false });
      A.Gfx.bar(ctx, 38, 28, 64, 4, active.hp / active.maxHp, A.Gfx.hpColor(active.hp / active.maxHp));
      A.Gfx.text(ctx, Math.ceil(active.hp) + '/' + active.maxHp, 27, 35, { size: 6, color: P.dim, shadow: false });
    }
    // Cinders readout.
    A.Gfx.panel(ctx, A.W - 96, 3, 72, 13);
    A.Gfx.text(ctx, A.State.cinders + ' G', A.W - 91, 6, { size: 7, color: P.amber, shadow: false });
    A.Gfx.text(ctx, 'CINDERS', A.W - 62, 6, { size: 6, color: P.dim, shadow: false });
    // Menu button.
    A.Gfx.panel(ctx, A.W - 20, 3, 17, 13);
    A.Gfx.text(ctx, '☰', A.W - 16, 5, { size: 8, color: P.ember, shadow: false });
    A.Gfx.text(ctx, 'C / ☰', A.W - 52, A.H - 11, { size: 6, color: P.dim, outline: true, outlineColor: 'rgba(240,237,224,0.7)' });
  }
};

A.World.DIRS = { up: [0, -1], down: [0, 1], left: [-1, 0], right: [1, 0] };
