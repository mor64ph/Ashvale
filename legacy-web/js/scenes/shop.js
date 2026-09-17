/* Shop scene: buy from a stock list, sell bag items at half price. */
'use strict';

A.scenes.Shop = function (shopId) {
  const shop = A.data.shops[shopId];
  let mode = 'buy', sel = 0, msg = null, msgT = 0;
  function flash(t) { msg = t; msgT = 1.8; }
  function sellables() {
    return A.State.itemList().filter(id => A.data.items[id]);
  }
  function sellPrice(id) { return Math.floor((A.data.items[id].price || 20) / 2); }

  return {
    opaque: true,
    update(dt) {
      if (msgT > 0) { msgT -= dt; if (msgT <= 0) msg = null; }
      if (A.Input.justPressed('cancel')) { A.core.pop(); A.Audio.cancel(); return; }
      if (A.Input.justPressed('left') || A.Input.justPressed('right')) { mode = (mode === 'buy') ? 'sell' : 'buy'; sel = 0; A.Audio.cursor(); }

      const list = (mode === 'buy') ? shop.stock : sellables();
      if (list.length === 0) { if (A.Input.justPressed('confirm')) A.Audio.cancel(); return; }
      if (sel >= list.length) sel = list.length - 1;
      if (A.Input.justPressed('up')) { sel = (sel - 1 + list.length) % list.length; A.Audio.cursor(); }
      if (A.Input.justPressed('down')) { sel = (sel + 1) % list.length; A.Audio.cursor(); }

      if (A.Input.justPressed('confirm')) {
        const id = list[sel];
        if (mode === 'buy') {
          const price = A.data.items[id].price;
          if (A.State.spend(price)) { A.State.addItem(id, 1); A.Audio.confirm(); flash('Bought ' + A.data.items[id].name + '.'); }
          else { A.Audio.cancel(); flash('Not enough Cinders.'); }
        } else {
          const gain = sellPrice(id);
          A.State.removeItem(id, 1); A.State.addCinders(gain); A.Audio.confirm();
          flash('Sold for ' + gain + ' Cinders.');
        }
      }
    },
    render(ctx) {
      ctx.fillStyle = '#12100b'; ctx.fillRect(0, 0, A.W, A.H);
      A.Gfx.text(ctx, shop.name, 8, 6, { size: 8, color: '#e6d6a6' });
      A.Gfx.text(ctx, A.State.cinders + ' Cinders', A.W - 82, 6, { size: 8, color: '#e6b24a' });
      // Mode tabs.
      A.Gfx.text(ctx, 'BUY', 10, 20, { size: 8, color: mode === 'buy' ? '#e6b24a' : '#7a7468' });
      A.Gfx.text(ctx, 'SELL', 42, 20, { size: 8, color: mode === 'sell' ? '#e6b24a' : '#7a7468' });

      A.Gfx.panel(ctx, 4, 30, A.W - 8, A.H - 62);
      const list = (mode === 'buy') ? shop.stock : sellables();
      if (list.length === 0) { A.Gfx.text(ctx, mode === 'buy' ? 'Nothing in stock.' : 'Nothing to sell.', 14, 42); }
      const start = Math.max(0, Math.min(sel - 3, list.length - 7));
      for (let i = start; i < Math.min(list.length, start + 7); i++) {
        const id = list[i], it = A.data.items[id], y = 36 + (i - start) * 16;
        if (i === sel) { ctx.fillStyle = 'rgba(242,208,74,0.14)'; ctx.fillRect(8, y - 2, A.W - 16, 15); A.Gfx.text(ctx, '▶', 10, y + 2, { color: '#e6b24a' }); }
        A.Gfx.text(ctx, it.name, 18, y, { size: 7 });
        if (mode === 'buy') A.Gfx.text(ctx, it.price + ' C', A.W - 46, y, { size: 7, color: '#e6b24a' });
        else A.Gfx.text(ctx, sellPrice(id) + ' C  (x' + A.State.itemCount(id) + ')', A.W - 78, y, { size: 7, color: '#e6b24a' });
      }
      // Description.
      if (list.length) {
        const dl = A.Gfx.wrap(A.data.items[list[Math.min(sel, list.length - 1)]].desc, 52);
        for (let i = 0; i < dl.length; i++) A.Gfx.text(ctx, dl[i], 10, A.H - 28 + i * 9, { size: 6, color: '#c9c2b0' });
      }
      if (msg) A.Gfx.text(ctx, msg, 10, A.H - 10, { size: 7, color: '#5fd66b' });
      else A.Gfx.text(ctx, '←/→ Buy/Sell   Z confirm   X leave', 10, A.H - 10, { size: 6, color: 'rgba(230,220,180,0.6)' });
    }
  };
};
