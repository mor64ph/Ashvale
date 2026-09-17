/* Pause menu: Party management, Kinlog, Bag, and Save.
 * Opened with C/Tab in the overworld; opaque overlay over the world scene. */
'use strict';

A.scenes.Menu = function () {
  const TABS = ['Party', 'Kinlog', 'Bag', 'Map', 'Quests', 'System'];
  let tab = 0, mode = 'browse', sel = 0, sub = 0, msg = null, msgT = 0, qsel = 0, mapSel = 0;
  let mvSel = 0, teachCtx = null, tmItem = null;   // move-management + TM state

  function flash(t) { msg = t; msgT = 1.6; }

  function allSpecies() {
    return Object.keys(A.data.wyldkin)
      .filter(id => id !== 'corium' ? true : A.State.kinlog.seen['corium'])
      .sort((a, b) => A.data.wyldkin[a].dex - A.data.wyldkin[b].dex);
  }

  // ---- Input per mode --------------------------------------------------
  function updateBrowseTabs() {
    if (A.Input.justPressed('left')) { tab = (tab - 1 + TABS.length) % TABS.length; sel = 0; A.Audio.cursor(); }
    if (A.Input.justPressed('right')) { tab = (tab + 1) % TABS.length; sel = 0; A.Audio.cursor(); }
  }

  const scene = {
    opaque: true,
    update(dt) {
      if (msgT > 0) { msgT -= dt; if (msgT <= 0) msg = null; }

      if (mode === 'summary' || mode === 'kindetail') {
        if (A.Input.justPressed('cancel') || A.Input.justPressed('confirm')) { mode = 'browse'; A.Audio.cancel(); }
        return;
      }
      if (mode === 'pact') { this._updPact(); return; }
      if (mode === 'reserve') { this._updReserve(); return; }
      if (mode === 'btarget') { this._updBtarget(); return; }
      if (mode === 'moves') { this._updMoveMgr(); return; }
      if (mode === 'movereplace') { this._updMoveReplace(); return; }
      if (mode === 'tmtarget') { this._updTmTarget(); return; }
      if (mode === 'saveslot' || mode === 'loadslot') { this._updSlotPick(mode === 'saveslot' ? 'save' : 'load'); return; }

      // Browse mode
      if (A.Input.justPressed('menu') || A.Input.justPressed('cancel')) { A.core.pop(); A.Audio.cancel(); return; }
      updateBrowseTabs();
      if (tab === 0) this._updParty();
      else if (tab === 1) this._updKinlog();
      else if (tab === 2) this._updBag();
      else if (tab === 3) this._updMap();
      else if (tab === 4) this._updQuests();
      else this._updSave();
    },

    // Settlements you've visited — the fast-travel candidates.
    _travelNodes() {
      const wm = A.data.worldMap, out = [];
      for (const id of Object.keys(wm.nodes)) {
        const n = wm.nodes[id];
        if ((n.kind === 'city' || n.kind === 'town') && A.State.flag('entered_' + id)) out.push(id);
      }
      return out;
    },
    _updMap() {
      const nodes = this._travelNodes();
      if (!nodes.length) return;
      if (mapSel >= nodes.length) mapSel = 0;
      if (A.Input.justPressed('up')) { mapSel = (mapSel - 1 + nodes.length) % nodes.length; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { mapSel = (mapSel + 1) % nodes.length; A.Audio.cursor(); }
      if (A.Input.justPressed('confirm')) {
        const id = nodes[mapSel];
        if (id === A.State.player.map) { A.Audio.cancel(); flash('You are already here.'); return; }
        const m = A.data.maps[id];
        A.Audio.confirm();
        A.core.pop();                                   // close the menu, back to the world
        if (A.FX) A.FX.wipe(function () { A.World.loadMap(id, m.spawn.x, m.spawn.y, m.spawn.facing); });
        else A.World.loadMap(id, m.spawn.x, m.spawn.y, m.spawn.facing);
      }
    },

    _questList() {
      const out = [];
      for (const id of A.data.questOrder) {
        const q = A.data.quests[id];
        if (A.game.questKnown(q)) out.push(q);
      }
      return out;
    },
    _updQuests() {
      const list = this._questList();
      if (!list.length) return;
      if (qsel >= list.length) qsel = list.length - 1;
      if (A.Input.justPressed('up')) { qsel = (qsel - 1 + list.length) % list.length; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { qsel = (qsel + 1) % list.length; A.Audio.cursor(); }
    },

    _updParty() {
      const p = A.State.party;
      if (p.length === 0) return;
      if (A.Input.justPressed('up')) { sel = (sel - 1 + p.length) % p.length; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { sel = (sel + 1) % p.length; A.Audio.cursor(); }
      if (A.Input.justPressed('confirm')) { mode = 'pact'; sub = 0; A.Audio.confirm(); }
    },
    _pactActs() { return ['Summary', 'Moves', 'Set Lead', 'To Reserve', 'View Reserve', 'Back']; },
    _updPact() {
      const acts = this._pactActs();
      if (A.Input.justPressed('up')) { sub = (sub - 1 + acts.length) % acts.length; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { sub = (sub + 1) % acts.length; A.Audio.cursor(); }
      if (A.Input.justPressed('cancel')) { mode = 'browse'; A.Audio.cancel(); return; }
      if (A.Input.justPressed('confirm')) {
        A.Audio.confirm();
        if (sub === 0) { mode = 'summary'; }
        else if (sub === 1) { mode = 'moves'; mvSel = 0; }
        else if (sub === 2) {
          const w = A.State.party.splice(sel, 1)[0];
          A.State.party.unshift(w); sel = 0; mode = 'browse';
          flash(w.name + ' now leads the party.');
        } else if (sub === 3) {
          if (A.State.party.length <= 1) { flash("Can't reserve your last Wyldkin."); return; }
          const w = A.State.party.splice(sel, 1)[0];
          A.State.storage.push(w);
          if (sel >= A.State.party.length) sel = A.State.party.length - 1;
          mode = 'browse'; flash(w.name + ' moved to the reserve.');
        } else if (sub === 4) { mode = 'reserve'; sub = 0; }
        else { mode = 'browse'; }
      }
    },

    // ---- Move management (forget / relearn) --------------------------
    _moveRows(w) {
      // Rows: current moves, then relearnable moves, then Back.
      const rows = [];
      w.moves.forEach((m, i) => rows.push({ t: 'cur', idx: i, move: m.id }));
      A.game.relearnMoves(w).forEach(id => rows.push({ t: 'learn', move: id }));
      rows.push({ t: 'back' });
      return rows;
    },
    _beginTeach(inst, moveId, consumeItem, ret) {
      teachCtx = { inst: inst, moveId: moveId, consume: consumeItem || null, ret: ret };
      if (inst.moves.length < 4) {
        A.game.teachMove(inst, moveId);
        if (consumeItem) A.State.removeItem(consumeItem, 1);
        A.Audio.confirm(); flash(inst.name + ' learned ' + A.data.moves[moveId].name + '!');
        mode = ret; teachCtx = null;
      } else { mode = 'movereplace'; sub = 0; }
    },
    _updMoveMgr() {
      const w = A.State.party[sel];
      if (!w) { mode = 'browse'; return; }
      const rows = this._moveRows(w);
      if (mvSel >= rows.length) mvSel = rows.length - 1;
      if (A.Input.justPressed('cancel')) { mode = 'pact'; A.Audio.cancel(); return; }
      if (A.Input.justPressed('up')) { mvSel = (mvSel - 1 + rows.length) % rows.length; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { mvSel = (mvSel + 1) % rows.length; A.Audio.cursor(); }
      if (A.Input.justPressed('confirm')) {
        const r = rows[mvSel];
        if (r.t === 'back') { A.Audio.confirm(); mode = 'pact'; }
        else if (r.t === 'cur') {
          if (A.game.forgetMove(w, r.idx)) { A.Audio.confirm(); flash('Forgot ' + A.data.moves[r.move].name + '.'); if (mvSel > 0) mvSel--; }
          else { A.Audio.cancel(); flash('It must keep at least one move.'); }
        } else { A.Audio.confirm(); this._beginTeach(w, r.move, null, 'moves'); }
      }
    },
    _updMoveReplace() {
      const w = teachCtx && teachCtx.inst;
      if (!w) { mode = 'browse'; return; }
      const n = w.moves.length;
      if (A.Input.justPressed('cancel')) { mode = teachCtx.ret; A.Audio.cancel(); flash('Kept the current moves.'); teachCtx = null; return; }
      if (A.Input.justPressed('up')) { sub = (sub - 1 + n) % n; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { sub = (sub + 1) % n; A.Audio.cursor(); }
      if (A.Input.justPressed('confirm')) {
        const forgot = w.moves[sub].id;
        const res = A.game.teachMove(w, teachCtx.moveId, sub);
        if (res.ok) {
          if (teachCtx.consume) A.State.removeItem(teachCtx.consume, 1);
          A.Audio.confirm();
          flash(w.name + ' forgot ' + A.data.moves[forgot].name + ' and learned ' + A.data.moves[teachCtx.moveId].name + '!');
        }
        mode = teachCtx.ret; teachCtx = null;
      }
    },
    _updTmTarget() {
      const it = A.data.items[tmItem]; const p = A.State.party;
      if (A.Input.justPressed('cancel')) { mode = 'browse'; A.Audio.cancel(); return; }
      if (A.Input.justPressed('up')) { sub = (sub - 1 + p.length) % p.length; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { sub = (sub + 1) % p.length; A.Audio.cursor(); }
      if (A.Input.justPressed('confirm')) {
        const w = p[sub];
        if (A.game.knownMoveIds(w).indexOf(it.move) >= 0) { A.Audio.cancel(); flash(w.name + ' already knows that move.'); return; }
        if (!A.game.tmEligible(w, it.move)) { A.Audio.cancel(); flash(w.name + " can't learn that move."); return; }
        this._beginTeach(w, it.move, tmItem, 'browse');
      }
    },
    _updReserve() {
      const st = A.State.storage;
      if (A.Input.justPressed('cancel')) { mode = 'browse'; A.Audio.cancel(); return; }
      if (!st.length) return;
      if (sub >= st.length) sub = st.length - 1;
      if (A.Input.justPressed('up')) { sub = (sub - 1 + st.length) % st.length; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { sub = (sub + 1) % st.length; A.Audio.cursor(); }
      if (A.Input.justPressed('confirm')) {
        if (A.State.party.length >= 6) { A.Audio.cancel(); flash('Party is full — send one to Reserve first.'); return; }
        const w = st.splice(sub, 1)[0];
        A.State.party.push(w);
        A.Audio.confirm(); flash(w.name + ' joined the party.');
        if (sub >= st.length) sub = Math.max(0, st.length - 1);
        if (!st.length) mode = 'browse';
      }
    },
    _updKinlog() {
      const claimed = A.game.claimKinlogMilestones();
      if (claimed.length) flash(claimed[0].title + ' milestone reached!');
      const list = allSpecies().filter(id => A.State.kinlog.seen[id]);
      if (list.length === 0) return;
      if (sel >= list.length) sel = list.length - 1;
      if (A.Input.justPressed('up')) { sel = (sel - 1 + list.length) % list.length; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { sel = (sel + 1) % list.length; A.Audio.cursor(); }
      if (A.Input.justPressed('confirm')) { mode = 'kindetail'; A.Audio.confirm(); }
    },
    _updBag() {
      const items = A.State.itemList();
      if (items.length === 0) return;
      if (sel >= items.length) sel = items.length - 1;
      if (A.Input.justPressed('up')) { sel = (sel - 1 + items.length) % items.length; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { sel = (sel + 1) % items.length; A.Audio.cursor(); }
      if (A.Input.justPressed('confirm')) {
        const it = A.data.items[items[sel]];
        A.Audio.confirm();
        if (it.kind === 'capture') { flash('Bond Orbs can only be used in battle.'); return; }
        if (it.kind === 'tm') { if (!A.State.party.length) { flash('No Wyldkin to teach.'); return; } tmItem = items[sel]; mode = 'tmtarget'; sub = 0; return; }
        if (it.kind === 'heal' || it.kind === 'revive') { mode = 'btarget'; sub = 0; }
      }
    },
    _updBtarget() {
      const p = A.State.party;
      if (A.Input.justPressed('up')) { sub = (sub - 1 + p.length) % p.length; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { sub = (sub + 1) % p.length; A.Audio.cursor(); }
      if (A.Input.justPressed('cancel')) { mode = 'browse'; A.Audio.cancel(); return; }
      if (A.Input.justPressed('confirm')) {
        const items = A.State.itemList();
        const id = items[sel]; const it = A.data.items[id]; const w = p[sub];
        if (it.kind === 'heal') {
          if (w.hp <= 0) { flash(w.name + ' has fainted — use a Revive.'); return; }
          if (w.hp >= w.maxHp) { flash(w.name + ' is already full.'); return; }
          const before = w.hp; w.hp = Math.min(w.maxHp, w.hp + it.power);
          A.State.removeItem(id); A.Audio.confirm();
          flash(w.name + ' recovered ' + (w.hp - before) + ' HP.'); mode = 'browse';
        } else if (it.kind === 'revive') {
          if (w.hp > 0) { flash(w.name + " hasn't fainted."); return; }
          w.hp = Math.max(1, Math.floor(w.maxHp * it.power));
          A.State.removeItem(id); A.Audio.confirm();
          flash(w.name + ' was revived!'); mode = 'browse';
        }
      }
    },
    _updSave() {
      const acts = ['Save Game', 'Load Game', 'Settings', 'Return to Title', 'Close Menu'];
      if (A.Input.justPressed('up')) { sel = (sel - 1 + acts.length) % acts.length; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { sel = (sel + 1) % acts.length; A.Audio.cursor(); }
      if (A.Input.justPressed('confirm')) {
        A.Audio.confirm();
        if (sel === 0) { mode = 'saveslot'; sub = 0; }
        else if (sel === 1) { if (!A.Save.anySave()) { flash('No saved games yet.'); } else { mode = 'loadslot'; sub = 0; } }
        else if (sel === 2) { A.core.push(A.scenes.Settings()); }
        else if (sel === 3) { A.core.replace(A.scenes.Title()); }
        else { A.core.pop(); }
      }
    },
    _updSlotPick(kind) {
      const list = kind === 'save' ? ['1', '2', '3'] : A.Save.SLOTS.filter(s => A.Save.has(s));
      const n = list.length + 1;   // + Back
      if (sub >= n) sub = 0;
      if (A.Input.justPressed('cancel')) { mode = 'browse'; A.Audio.cancel(); return; }
      if (A.Input.justPressed('up')) { sub = (sub - 1 + n) % n; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { sub = (sub + 1) % n; A.Audio.cursor(); }
      if (A.Input.justPressed('confirm')) {
        A.Audio.confirm();
        if (sub >= list.length) { mode = 'browse'; return; }
        const slot = list[sub];
        if (kind === 'save') {
          const ok = A.Save.saveTo(slot); if (ok) A.Save.current = slot;
          flash(ok ? ('Saved to Slot ' + slot + '.') : 'Save failed (storage blocked?).'); mode = 'browse';
        } else {
          if (A.Save.loadFrom(slot)) { A.core.pop(); const p = A.State.player; A.World.loadMap(p.map, p.tx, p.ty, p.facing); }
          else flash('Load failed.');
        }
      }
    },

    // ---- Render --------------------------------------------------------
    render(ctx) {
      ctx.fillStyle = A.Gfx.PAL.void; ctx.fillRect(0, 0, A.W, A.H);
      // Tab bar.
      const step = Math.floor((A.W - 6) / TABS.length), tw = step - 2;
      for (let i = 0; i < TABS.length; i++) {
        const tx = 4 + i * step;
        const on = i === tab;
        A.Gfx.panel(ctx, tx, 4, tw, 14, on ? { fill: A.Gfx.PAL.slate } : { fill: '#c8c4b4' });
        A.Gfx.text(ctx, TABS[i], tx + 4, 7, { size: 6, color: on ? A.Gfx.PAL.ember : A.Gfx.PAL.dim, shadow: false });
      }
      A.Gfx.panel(ctx, 4, 20, A.W - 8, A.H - 40);
      if (tab === 0) this._renderParty(ctx);
      else if (tab === 1) this._renderKinlog(ctx);
      else if (tab === 2) this._renderBag(ctx);
      else if (tab === 3) this._renderMap(ctx);
      else if (tab === 4) this._renderQuests(ctx);
      else this._renderSave(ctx);

      // Footer / message.
      if (msg) { A.Gfx.panel(ctx, 4, A.H - 16, A.W - 8, 13); A.Gfx.text(ctx, msg, 10, A.H - 13, { size: 7, color: A.Gfx.PAL.ember }); }
      else A.Gfx.text(ctx, '←/→ tabs   ↑/↓ select   Z choose   X/C close', 8, A.H - 12, { size: 7, color: A.Gfx.PAL.dim });

      if (mode === 'summary') this._renderSummary(ctx);
      if (mode === 'kindetail') this._renderKinDetail(ctx);
      if (mode === 'reserve') this._renderReserve(ctx);
      if (mode === 'moves' || mode === 'movereplace') this._renderMoveMgr(ctx);
      if (mode === 'tmtarget') this._renderTmTarget(ctx);
      if (mode === 'saveslot' || mode === 'loadslot') this._renderSlots(ctx);
    },

    _renderSlots(ctx) {
      const save = mode === 'saveslot';
      A.Gfx.panel(ctx, 20, 24, A.W - 40, A.H - 52, { fill: 'rgba(240,237,224,0.98)' });
      A.Gfx.text(ctx, save ? 'SAVE TO SLOT' : 'LOAD SLOT', 30, 30, { size: 7, color: A.Gfx.PAL.ember });
      const list = save ? ['1', '2', '3'] : A.Save.SLOTS.filter(s => A.Save.has(s));
      for (let i = 0; i < list.length; i++) {
        const slot = list[i], m = A.Save.metaOf(slot), y = 46 + i * 16, on = i === sub;
        if (on) { ctx.fillStyle = 'rgba(200,40,40,0.10)'; ctx.fillRect(24, y - 2, A.W - 48, 15); A.Gfx.text(ctx, '▶', 28, y + 2, { color: A.Gfx.PAL.ember }); }
        A.Gfx.text(ctx, (slot === 'auto' ? 'Auto' : 'Slot ' + slot), 40, y + 2, { size: 7, color: slot === A.Save.current ? A.Gfx.PAL.ember : A.Gfx.PAL.ink });
        A.Gfx.text(ctx, m ? (m.name + ' · ' + m.party + ' kin · ' + m.caught + ' bonded') : '— empty —', 94, y + 2, { size: 6, color: m ? A.Gfx.PAL.dim : '#8f8874' });
      }
      const by = 46 + list.length * 16, bon = sub >= list.length;
      if (bon) { ctx.fillStyle = 'rgba(200,40,40,0.10)'; ctx.fillRect(24, by - 2, A.W - 48, 13); A.Gfx.text(ctx, '▶', 28, by + 1, { color: A.Gfx.PAL.ember }); }
      A.Gfx.text(ctx, 'Back', 40, by + 1, { size: 7, color: A.Gfx.PAL.dim });
      A.Gfx.text(ctx, save ? 'Z save · X back' : 'Z load · X back', A.W - 96, A.H - 40, { size: 6, color: A.Gfx.PAL.dim });
    },

    _renderReserve(ctx) {
      const st = A.State.storage;
      A.Gfx.panel(ctx, 20, 24, A.W - 40, A.H - 52, { fill: 'rgba(240,237,224,0.98)' });
      A.Gfx.text(ctx, 'RESERVE — ' + st.length + ' stored   (party ' + A.State.party.length + '/6)', 30, 30, { size: 7, color: A.Gfx.PAL.ember });
      if (!st.length) A.Gfx.text(ctx, 'No Wyldkin in reserve. Bond more than six to fill it.', 30, 50, { size: 7, color: A.Gfx.PAL.dim });
      const start = Math.max(0, Math.min(sub - 3, st.length - 7));
      for (let i = start; i < Math.min(st.length, start + 7); i++) {
        const w = st[i], y = 46 + (i - start) * 15;
        if (i === sub) { ctx.fillStyle = 'rgba(200,40,40,0.10)'; ctx.fillRect(24, y - 2, A.W - 48, 14); A.Gfx.text(ctx, '▶', 28, y + 2, { color: A.Gfx.PAL.ember }); }
        A.Gfx.creature(ctx, w.species, 46, y + 7, 14);
        A.Gfx.text(ctx, w.name + '  Lv' + w.level, 58, y, { size: 7 });
        A.Gfx.text(ctx, w.species.types.join('/'), 58, y + 8, { size: 6, color: A.data.types.colors[w.species.types[0]] });
        A.Gfx.text(ctx, Math.ceil(w.hp) + '/' + w.maxHp, A.W - 66, y + 3, { size: 6, color: A.Gfx.hpColor(w.hp / w.maxHp) });
      }
      A.Gfx.text(ctx, A.State.party.length >= 6 ? 'Party full — X back' : 'Z withdraw   X back', A.W - 96, A.H - 40, { size: 6, color: A.Gfx.PAL.dim });
    },

    _renderParty(ctx) {
      const p = A.State.party;
      if (p.length === 0) { A.Gfx.text(ctx, 'No Wyldkin yet.', 14, 30); return; }
      for (let i = 0; i < p.length; i++) {
        const w = p[i], y = 26 + i * 25;
        if (i === sel) { ctx.fillStyle = 'rgba(200,40,40,0.10)'; ctx.fillRect(8, y - 2, A.W - 16, 24); A.Gfx.text(ctx, '▶', 10, y + 6, { color: A.Gfx.PAL.ember }); }
        A.Gfx.creature(ctx, w.species, 26, y + 10, 18);
        A.Gfx.text(ctx, w.name + '  Lv' + w.level, 40, y, { size: 8 });
        A.Gfx.text(ctx, w.species.types.join('/'), 40, y + 9, { size: 6, color: A.data.types.colors[w.species.types[0]] });
        A.Gfx.bar(ctx, 130, y + 3, 90, 5, w.hp / w.maxHp, A.Gfx.hpColor(w.hp / w.maxHp));
        A.Gfx.text(ctx, Math.ceil(w.hp) + '/' + w.maxHp, 130, y + 10, { size: 6 });
        if (i === 0) A.Gfx.text(ctx, 'LEAD', 200, y + 10, { size: 6, color: A.Gfx.PAL.ember });
      }
      if (mode === 'pact') {
        const acts = this._pactActs();
        A.Gfx.panel(ctx, A.W - 92, 24, 86, acts.length * 12 + 8);
        for (let i = 0; i < acts.length; i++) {
          if (i === sub) A.Gfx.text(ctx, '▶', A.W - 88, 28 + i * 12, { color: A.Gfx.PAL.ember });
          A.Gfx.text(ctx, acts[i], A.W - 79, 28 + i * 12, { size: 7 });
        }
      }
    },
    _renderMoveMgr(ctx) {
      const w = (mode === 'movereplace' && teachCtx) ? teachCtx.inst : A.State.party[sel];
      if (!w) return;
      A.Gfx.panel(ctx, 20, 24, A.W - 40, A.H - 52, { fill: 'rgba(240,237,224,0.98)' });
      A.Gfx.creature(ctx, w.species, 40, 42, 20);
      A.Gfx.text(ctx, w.name + '  Lv' + w.level, 58, 30, { size: 8 });
      A.Gfx.text(ctx, w.species.types.join('/'), 58, 40, { size: 6, color: A.data.types.colors[w.species.types[0]] });

      if (mode === 'movereplace' && teachCtx) {
        A.Gfx.text(ctx, 'Replace which move with ' + A.data.moves[teachCtx.moveId].name + '?', 30, 54, { size: 6, color: A.Gfx.PAL.ember });
        for (let i = 0; i < w.moves.length; i++) {
          const md = A.data.moves[w.moves[i].id], y = 68 + i * 14, on = i === sub;
          if (on) { ctx.fillStyle = 'rgba(224,102,47,0.18)'; ctx.fillRect(26, y - 1, A.W - 52, 13); A.Gfx.text(ctx, '▶', 30, y, { color: A.Gfx.PAL.ember }); }
          A.Gfx.text(ctx, md.name, 40, y, { size: 7, color: A.data.types.colors[md.type] });
          A.Gfx.text(ctx, md.type + ' · ' + (md.power ? 'Pow ' + md.power : 'status'), A.W - 96, y, { size: 6, color: A.Gfx.PAL.dim });
        }
        A.Gfx.text(ctx, 'Z replace · X cancel', A.W - 100, A.H - 40, { size: 6, color: A.Gfx.PAL.dim });
        return;
      }
      A.Gfx.text(ctx, 'MOVES   (+ = relearn)', 30, 50, { size: 6, color: A.Gfx.PAL.ember });
      const rows = this._moveRows(w), maxVis = 8;
      const start = Math.max(0, Math.min(mvSel - 3, rows.length - maxVis));
      let y = 60;
      for (let i = start; i < Math.min(rows.length, start + maxVis); i++) {
        const r = rows[i], on = i === mvSel;
        if (on) { ctx.fillStyle = 'rgba(224,102,47,0.18)'; ctx.fillRect(26, y - 1, A.W - 52, 12); A.Gfx.text(ctx, '▶', 30, y, { color: A.Gfx.PAL.ember }); }
        if (r.t === 'back') { A.Gfx.text(ctx, 'Back', 40, y, { size: 7, color: A.Gfx.PAL.dim }); }
        else {
          const md = A.data.moves[r.move];
          A.Gfx.text(ctx, (r.t === 'learn' ? '+ ' : '') + md.name, 40, y, { size: 7, color: A.data.types.colors[md.type] });
          const info = r.t === 'cur' ? ('PP ' + w.moves[r.idx].pp + '/' + w.moves[r.idx].maxpp) : (md.power ? 'Pow ' + md.power : 'status');
          A.Gfx.text(ctx, md.type + ' · ' + info, A.W - 96, y, { size: 6, color: A.Gfx.PAL.dim });
        }
        y += 13;
      }
      A.Gfx.text(ctx, 'Z forget/learn · X back', A.W - 112, A.H - 40, { size: 6, color: A.Gfx.PAL.dim });
    },
    _renderTmTarget(ctx) {
      const it = A.data.items[tmItem], p = A.State.party;
      A.Gfx.panel(ctx, 36, 30, A.W - 72, p.length * 13 + 26, { fill: 'rgba(240,237,224,0.98)' });
      A.Gfx.text(ctx, 'Teach ' + A.data.moves[it.move].name + ' (' + A.data.moves[it.move].type + ') to:', 46, 36, { size: 7, color: A.Gfx.PAL.ember });
      for (let i = 0; i < p.length; i++) {
        const w = p[i], y = 50 + i * 13, elig = A.game.tmEligible(w, it.move), on = i === sub;
        if (on) { ctx.fillStyle = 'rgba(200,40,40,0.10)'; ctx.fillRect(40, y - 1, A.W - 80, 12); A.Gfx.text(ctx, '▶', 44, y, { color: A.Gfx.PAL.ember }); }
        A.Gfx.text(ctx, w.name + ' Lv' + w.level, 54, y, { size: 7, color: elig ? A.Gfx.PAL.ink : '#7a7468' });
        A.Gfx.text(ctx, elig ? w.species.types.join('/') : (A.game.knownMoveIds(w).indexOf(it.move) >= 0 ? 'knows it' : 'incompatible'), A.W - 100, y, { size: 6, color: elig ? A.data.types.colors[w.species.types[0]] : '#7a7468' });
      }
      A.Gfx.text(ctx, 'Z teach · X cancel', A.W - 96, A.H - 40, { size: 6, color: A.Gfx.PAL.dim });
    },
    _renderSummary(ctx) {
      const w = A.State.party[sel];
      A.Gfx.panel(ctx, 20, 24, A.W - 40, A.H - 52, { fill: 'rgba(240,237,224,0.98)' });
      A.Gfx.creature(ctx, w.species, 48, 60, 34);
      A.Gfx.text(ctx, w.name, 78, 32, { size: 9 });
      A.Gfx.text(ctx, 'Lv ' + w.level + '   ' + w.species.types.join('/'), 78, 44, { size: 7, color: '#e6d6a6' });
      A.Gfx.text(ctx, 'HP  ' + Math.ceil(w.hp) + '/' + w.maxHp, 78, 56, { size: 7 });
      A.Gfx.text(ctx, 'ATK ' + w.stats.atk + '   DEF ' + w.stats.def + '   SPD ' + w.stats.spd, 78, 66, { size: 7 });
      A.Gfx.text(ctx, 'XP to next: ' + Math.round(A.game.xpProgress(w) * 100) + '%', 78, 76, { size: 7, color: '#6ac0e8' });
      A.Gfx.text(ctx, 'Moves', 30, 92, { size: 7, color: A.Gfx.PAL.ember });
      for (let i = 0; i < w.moves.length; i++) {
        const md = A.data.moves[w.moves[i].id];
        const y = 102 + i * 11;
        A.Gfx.text(ctx, md.name, 34, y, { size: 7, color: A.data.types.colors[md.type] });
        A.Gfx.text(ctx, md.type + '  Pow ' + (md.power || '-') + '  PP ' + w.moves[i].pp + '/' + w.moves[i].maxpp, 120, y, { size: 6, color: A.Gfx.PAL.dim });
      }
      A.Gfx.text(ctx, 'X: back', A.W - 52, A.H - 40, { size: 7, color: A.Gfx.PAL.dim });
    },

    _renderKinlog(ctx) {
      const total = Object.keys(A.data.wyldkin).length - 1; // exclude corium from denominator label
      A.Gfx.text(ctx, 'Seen ' + A.State.seenCount() + '   Bonded ' + A.State.caughtCount() + ' / ' + total, 12, 21, { size: 7, color: '#e6d6a6' });
      const nm = A.game.nextKinlogMilestone();
      A.Gfx.text(ctx, nm ? ('◇ next milestone: ' + A.State.caughtCount() + '/' + nm.n + ' bonded — ' + nm.title)
                          : '◇ all Kinlog milestones claimed!', 12, 30, { size: 6, color: nm ? '#6ac0e8' : '#5fd66b' });
      const list = allSpecies().filter(id => A.State.kinlog.seen[id]);
      if (list.length === 0) { A.Gfx.text(ctx, 'No Wyldkin recorded yet.', 14, 44); return; }
      const start = Math.max(0, Math.min(sel - 3, list.length - 7));
      for (let i = start; i < Math.min(list.length, start + 7); i++) {
        const id = list[i], sp = A.data.wyldkin[id], y = 40 + (i - start) * 17;
        if (i === sel) { ctx.fillStyle = 'rgba(200,40,40,0.10)'; ctx.fillRect(8, y - 2, A.W - 16, 16); A.Gfx.text(ctx, '▶', 10, y + 3, { color: A.Gfx.PAL.ember }); }
        A.Gfx.text(ctx, (sp.dex === 99 ? '#??' : '#' + String(sp.dex).padStart(2, '0')), 18, y + 3, { size: 7, color: A.Gfx.PAL.dim });
        A.Gfx.creature(ctx, sp, 52, y + 8, 13);
        A.Gfx.text(ctx, sp.name, 64, y, { size: 7 });
        A.Gfx.text(ctx, sp.types.join('/'), 64, y + 8, { size: 6, color: A.data.types.colors[sp.types[0]] });
        A.Gfx.text(ctx, A.State.kinlog.caught[id] ? '◆ bonded' : '○ seen', A.W - 60, y + 3, { size: 6, color: A.State.kinlog.caught[id] ? '#5fd66b' : A.Gfx.PAL.dim });
      }
    },
    _renderKinDetail(ctx) {
      const list = allSpecies().filter(id => A.State.kinlog.seen[id]);
      const sp = A.data.wyldkin[list[sel]];
      A.Gfx.panel(ctx, 20, 24, A.W - 40, A.H - 52, { fill: 'rgba(240,237,224,0.98)' });
      A.Gfx.creature(ctx, sp, 52, 58, 36);
      A.Gfx.text(ctx, sp.name, 82, 34, { size: 9 });
      A.Gfx.text(ctx, sp.types.join('/'), 82, 48, { size: 7, color: A.data.types.colors[sp.types[0]] });
      const lines = A.Gfx.wrap(sp.dexText, 46);
      for (let i = 0; i < lines.length; i++) A.Gfx.text(ctx, lines[i], 30, 82 + i * 11, { size: 7, color: A.Gfx.PAL.dim });
      A.Gfx.text(ctx, 'X: back', A.W - 52, A.H - 40, { size: 7, color: A.Gfx.PAL.dim });
    },

    _renderBag(ctx) {
      const items = A.State.itemList();
      A.Gfx.text(ctx, A.State.cinders + ' Cinders', A.W - 80, 24, { size: 7, color: A.Gfx.PAL.ember });
      if (items.length === 0) { A.Gfx.text(ctx, 'Bag is empty.', 14, 40); return; }
      for (let i = 0; i < items.length; i++) {
        const it = A.data.items[items[i]], y = 36 + i * 15;
        if (i === sel) { ctx.fillStyle = 'rgba(200,40,40,0.10)'; ctx.fillRect(8, y - 2, A.W - 16, 14); A.Gfx.text(ctx, '▶', 10, y + 2, { color: A.Gfx.PAL.ember }); }
        A.Gfx.text(ctx, it.name, 18, y, { size: 7 });
        A.Gfx.text(ctx, 'x' + A.State.itemCount(items[i]), A.W - 40, y, { size: 7, color: '#e6d6a6' });
      }
      const cur = A.data.items[items[Math.min(sel, items.length - 1)]];
      const dl = A.Gfx.wrap(cur.desc, 50);
      for (let i = 0; i < dl.length; i++) A.Gfx.text(ctx, dl[i], 14, A.H - 46 + i * 10, { size: 6, color: A.Gfx.PAL.dim });
      if (mode === 'btarget') {
        A.Gfx.panel(ctx, 60, 30, A.W - 120, A.State.party.length * 12 + 12, { fill: 'rgba(240,237,224,0.98)' });
        A.Gfx.text(ctx, 'Use on:', 66, 34, { size: 7, color: A.Gfx.PAL.ember });
        for (let i = 0; i < A.State.party.length; i++) {
          const w = A.State.party[i];
          if (i === sub) A.Gfx.text(ctx, '▶', 66, 46 + i * 12, { color: A.Gfx.PAL.ember });
          A.Gfx.text(ctx, w.name + '  ' + Math.ceil(w.hp) + '/' + w.maxHp, 76, 46 + i * 12, { size: 7, color: w.hp <= 0 ? '#e8543a' : A.Gfx.PAL.ink });
        }
      }
    },
    _renderMap(ctx) {
      const P = A.Gfx.PAL, wm = A.data.worldMap;
      const cur = A.State.player.map;
      const here = wm.nodes[cur] ? cur : (wm.locate[cur] || 'emberreach');
      const onRoad = !wm.nodes[cur] && !!wm.roads[cur];
      const px = (n) => 34 + n.col * 60;
      const py = (n) => 40 + n.row * 21;

      A.Gfx.text(ctx, 'ASHVALE BASIN — KNOWN ROUTES', A.W / 2, 24,
        { align: 'center', size: 7, color: P.amber, spacing: 1 });

      // Roads between settlements.
      ctx.strokeStyle = 'rgba(168,154,120,0.55)'; ctx.lineWidth = 1;
      for (const e of wm.edges) {
        const a = wm.nodes[e[0]], b = wm.nodes[e[1]];
        ctx.beginPath(); ctx.moveTo(px(a), py(a)); ctx.lineTo(px(b), py(b)); ctx.stroke();
      }

      // Settlement markers: city = square, town = diamond, wild = ring.
      const kc = { city: P.ember, town: P.amber, wild: '#6ac0e8' };
      for (const id in wm.nodes) {
        const n = wm.nodes[id], x = px(n), y = py(n), c = kc[n.kind] || P.dim;
        ctx.fillStyle = P.void; ctx.fillRect(x - 4, y - 4, 8, 8);
        ctx.fillStyle = c;
        if (n.kind === 'city') { ctx.fillRect(x - 3, y - 3, 6, 6); }
        else if (n.kind === 'town') { ctx.beginPath(); ctx.moveTo(x, y - 4); ctx.lineTo(x + 4, y); ctx.lineTo(x, y + 4); ctx.lineTo(x - 4, y); ctx.closePath(); ctx.fill(); }
        else { ctx.beginPath(); ctx.arc(x, y, 3, 0, Math.PI * 2); ctx.fill(); }
        A.Gfx.text(ctx, n.short, x, y + 5, { align: 'center', size: 6, color: id === here ? P.ink : P.dim, outline: true });
      }

      // Fast-travel cursor (visited settlements only), drawn under the "here" ring.
      const tnodes = this._travelNodes();
      let selId = null;
      if (tnodes.length) {
        if (mapSel >= tnodes.length) mapSel = 0;
        selId = tnodes[mapSel];
        const sn = wm.nodes[selId];
        ctx.strokeStyle = '#6ac0e8'; ctx.lineWidth = 1;
        ctx.strokeRect(px(sn) - 6.5, py(sn) - 6.5, 13, 13);
      }

      // "You are here" — pulsing ring + marker.
      const hn = wm.nodes[here], hx = px(hn), hy = py(hn);
      const pulse = 0.5 + 0.5 * Math.sin(performance.now() / 1000 * 3);
      ctx.strokeStyle = '#f2e2b0'; ctx.lineWidth = 1; ctx.globalAlpha = 0.4 + 0.6 * pulse;
      ctx.beginPath(); ctx.arc(hx, hy, 6 + pulse * 3, 0, Math.PI * 2); ctx.stroke();
      ctx.globalAlpha = 1;
      A.Gfx.text(ctx, '◆', hx, hy - 4, { align: 'center', size: 8, color: '#fff6d8', outline: true });

      // Readout + fast-travel hint.
      const m = A.data.maps[cur];
      const label = (onRoad ? 'On the road: ' : 'Location: ') + ((m && m.name) || hn.short);
      A.Gfx.text(ctx, label, A.W / 2, A.H - 32, { align: 'center', size: 7, color: P.amber, outline: true });
      if (selId && selId !== cur) A.Gfx.text(ctx, '↑/↓ pick · Z travel to ' + wm.nodes[selId].short, A.W / 2, A.H - 22, { align: 'center', size: 6, color: '#6ac0e8' });
      else A.Gfx.text(ctx, '■ city   ◆ town   ● wild', A.W / 2, A.H - 22, { align: 'center', size: 6, color: P.dim });
    },

    _renderQuests(ctx) {
      const P = A.Gfx.PAL;
      const list = this._questList();
      if (qsel >= list.length) qsel = Math.max(0, list.length - 1);
      const mains = list.filter(q => q.type === 'main');
      const sides = list.filter(q => q.type === 'side');
      let y = 24;

      const drawGroup = (label, group) => {
        A.Gfx.text(ctx, label, 10, y, { size: 6, color: P.amber, spacing: 1 }); y += 9;
        if (!group.length) { A.Gfx.text(ctx, 'none discovered yet', 16, y, { size: 6, color: P.dim }); y += 10; return; }
        for (const q of group) {
          const gi = list.indexOf(q);
          const done = A.game.questComplete(q);
          const ready = A.game.questReady(q);
          const dn = A.game.questStepsDone(q), tot = q.steps.length;
          const icon = done ? '✓' : (ready ? '!' : '○');
          const col = done ? '#77b25e' : (ready ? P.amber : P.ink);
          const seld = gi === qsel;
          if (seld) { ctx.fillStyle = 'rgba(200,40,40,0.10)'; ctx.fillRect(8, y - 1, A.W - 16, 10); }
          A.Gfx.text(ctx, icon, 13, y, { size: 7, color: col });
          A.Gfx.text(ctx, q.title, 24, y, { size: 7, color: seld ? P.ink : (done ? P.dim : col) });
          A.Gfx.text(ctx, done ? 'done' : (dn + '/' + tot), A.W - 34, y, { size: 6, color: P.dim });
          y += 10;
          if (seld) {
            for (const s of q.steps) {
              const sd = !!s.done();
              A.Gfx.text(ctx, (sd ? '✓ ' : '· ') + s.text, 26, y, { size: 6, color: sd ? '#77b25e' : P.dim });
              y += 8;
            }
            if (q.type === 'side' && !done) {
              const note = ready
                ? ('→ Return to ' + q.giver + ' — reward: ' + A.game.questRewardText(q.reward))
                : ('Giver: ' + q.giver + '  ·  reward: ' + A.game.questRewardText(q.reward));
              A.Gfx.text(ctx, note, 26, y, { size: 6, color: ready ? P.amber : P.dim }); y += 8;
            }
            y += 2;
          }
        }
      };

      drawGroup('MAIN QUESTS', mains);
      y += 3;
      drawGroup('SIDE QUESTS', sides);
    },

    _renderSave(ctx) {
      const acts = ['Save Game', 'Load Game', 'Settings', 'Return to Title', 'Close Menu'];
      A.Gfx.text(ctx, 'Saves to this browser. Autosaves after battles & at towns.', 14, 24, { size: 6, color: A.Gfx.PAL.dim });
      const cur = A.Save.metaOf(A.Save.current);
      A.Gfx.text(ctx, 'Playing on Slot ' + A.Save.current + (cur ? ('  ·  ' + cur.caught + ' bonded') : '  ·  unsaved'), 14, 34, { size: 6, color: '#e6d6a6' });
      for (let i = 0; i < acts.length; i++) {
        const y = 48 + i * 15;
        if (i === sel) A.Gfx.text(ctx, '▶', 14, y, { color: A.Gfx.PAL.ember });
        A.Gfx.text(ctx, acts[i], 26, y, { size: 8 });
      }
    }
  };
  return scene;
};
