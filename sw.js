/* Service worker — caches all game assets for offline play.
 * Bump CACHE version when files change to force a refresh. */
'use strict';

const CACHE = 'ashvale-v1';
const PRECACHE = [
  './',
  'index.html',
  'css/style.css',
  'manifest.json',
  'icons/icon.svg',
  'icons/icon-maskable.svg',
  'js/engine/core.js',
  'js/engine/input.js',
  'js/engine/gfx.js',
  'js/engine/state.js',
  'js/engine/save.js',
  'js/engine/audio.js',
  'js/engine/settings.js',
  'js/data/types.js',
  'js/data/moves.js',
  'js/data/wyldkin.js',
  'js/data/wyldkin_gen.js',
  'js/data/sprites.js',
  'js/data/sprites_gen.js',
  'js/data/items.js',
  'js/data/maps.js',
  'js/data/quests.js',
  'js/game/wyldkin.js',
  'js/game/battle.js',
  'js/scenes/dialogue.js',
  'js/scenes/world.js',
  'js/scenes/menu.js',
  'js/scenes/shop.js',
  'js/scenes/settings.js',
  'js/scenes/story.js',
  'js/scenes/title.js',
  'js/scenes/credits.js',
  'js/main.js'
];

self.addEventListener('install', (e) => {
  e.waitUntil(
    caches.open(CACHE)
      .then((c) => c.addAll(PRECACHE))
      .then(() => self.skipWaiting())
  );
});

self.addEventListener('activate', (e) => {
  e.waitUntil(
    caches.keys()
      .then((keys) => Promise.all(keys.filter((k) => k !== CACHE).map((k) => caches.delete(k))))
      .then(() => self.clients.claim())
  );
});

self.addEventListener('fetch', (e) => {
  e.respondWith(
    caches.match(e.request).then((cached) => cached || fetch(e.request))
  );
});
