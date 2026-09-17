/* Wyldkin species roster for Act 1.
 * base stats: hp/atk/def/spd. catch: higher = easier to bond (0 = uncatchable).
 * learnset: moves learned at the given level. evo: { to, lvl }. */
'use strict';

A.data.wyldkin = {
  // ---- Starter / companion --------------------------------------------
  elari: {
    dex: 0, name: 'Elari', types: ['Memory', 'Gale'], shape: 'wisp', color: '#e78fd0',
    base: { hp: 52, atk: 55, def: 50, spd: 68 }, catch: 0, xpYield: 60,
    learnset: [ {lvl:1,move:'galeslash'}, {lvl:1,move:'memoryflare'}, {lvl:5,move:'guardup'}, {lvl:8,move:'timeskip'}, {lvl:12,move:'windcutter'} ],
    dexText: 'A moth-wisp Wyldkin bound to memory and the seams of time. It remembers roads not yet walked.'
  },

  // ---- Common early-route roster --------------------------------------
  cindermouse: {
    dex: 1, name: 'Cindermouse', types: ['Ember'], shape: 'mouse', color: '#e8663a',
    base: { hp: 39, atk: 52, def: 40, spd: 61 }, catch: 190, xpYield: 48,
    learnset: [ {lvl:1,move:'scratch'}, {lvl:1,move:'emberspit'}, {lvl:6,move:'howl'}, {lvl:10,move:'cinderlash'} ],
    evo: { to: 'emberat', lvl: 16 },
    dexText: 'Nests in warm ash pits. Its whiskers glow when it is afraid.'
  },
  emberat: {
    dex: 2, name: 'Emberat', types: ['Ember'], shape: 'mouse', color: '#c94a28',
    base: { hp: 60, atk: 80, def: 58, spd: 84 }, catch: 90, xpYield: 128,
    learnset: [ {lvl:1,move:'scratch'}, {lvl:1,move:'emberspit'}, {lvl:1,move:'cinderlash'}, {lvl:16,move:'focus'} ],
    evo: { to: 'infernat', lvl: 32 },
    dexText: 'The grown Cindermouse. Territorial, and hot to the touch.'
  },
  cinderhound: {
    dex: 3, name: 'Cinderhound', types: ['Ember'], shape: 'hound', color: '#d0502a',
    base: { hp: 62, atk: 80, def: 56, spd: 78 }, catch: 80, xpYield: 120,
    learnset: [ {lvl:1,move:'tackle'}, {lvl:1,move:'emberspit'}, {lvl:8,move:'howl'}, {lvl:12,move:'cinderlash'} ],
    dexText: 'Runs the burn-lines at dusk. Loyal once it decides you are pack.'
  },
  bogbloom: {
    dex: 4, name: 'Bogbloom', types: ['Verdant'], shape: 'bloom', color: '#5fbf5f',
    base: { hp: 46, atk: 48, def: 54, spd: 36 }, catch: 190, xpYield: 50,
    learnset: [ {lvl:1,move:'tackle'}, {lvl:1,move:'vinewhip'}, {lvl:6,move:'guardup'}, {lvl:9,move:'toxin'}, {lvl:12,move:'thornburst'} ],
    evo: { to: 'marshmaw', lvl: 18 },
    dexText: 'A hardy bloom that took root in poisoned soil and thrived anyway.'
  },
  marshmaw: {
    dex: 5, name: 'Marshmaw', types: ['Verdant', 'Tide'], shape: 'blob', color: '#3f8f6f',
    base: { hp: 72, atk: 68, def: 74, spd: 44 }, catch: 70, xpYield: 132,
    learnset: [ {lvl:1,move:'vinewhip'}, {lvl:1,move:'waterjet'}, {lvl:1,move:'thornburst'}, {lvl:20,move:'tidalcrash'} ],
    evo: { to: 'quagmire', lvl: 34 },
    dexText: 'Filters foul water through its body. Villages downstream owe it their wells.'
  },
  puddlepup: {
    dex: 6, name: 'Puddlepup', types: ['Tide'], shape: 'hound', color: '#4aa3e0',
    base: { hp: 48, atk: 50, def: 46, spd: 58 }, catch: 180, xpYield: 52,
    learnset: [ {lvl:1,move:'tackle'}, {lvl:1,move:'waterjet'}, {lvl:5,move:'howl'}, {lvl:14,move:'tidalcrash'} ],
    dexText: 'Keeps a little clean rain cupped in its coat for thirsty travelers.'
  },
  gravelkin: {
    dex: 7, name: 'Gravelkin', types: ['Stone'], shape: 'rock', color: '#b08a52',
    base: { hp: 58, atk: 60, def: 80, spd: 26 }, catch: 150, xpYield: 58,
    learnset: [ {lvl:1,move:'tackle'}, {lvl:1,move:'rocktoss'}, {lvl:5,move:'guardup'}, {lvl:16,move:'boulderslam'} ],
    dexText: 'Sleeps as a heap of rubble. Steps over one at your peril.'
  },
  boltvole: {
    dex: 8, name: 'Boltvole', types: ['Spark'], shape: 'mouse', color: '#f2d04a',
    base: { hp: 42, atk: 54, def: 42, spd: 74 }, catch: 170, xpYield: 54,
    learnset: [ {lvl:1,move:'scratch'}, {lvl:1,move:'sparkbite'}, {lvl:6,move:'glare'}, {lvl:13,move:'voltarc'} ],
    dexText: 'Gnaws on downed power lines. Somehow this charges it rather than kills it.'
  },
  dustcrow: {
    dex: 9, name: 'Dustcrow', types: ['Ash', 'Gale'], shape: 'bird', color: '#7a7a85',
    base: { hp: 46, atk: 56, def: 44, spd: 72 }, catch: 160, xpYield: 56,
    learnset: [ {lvl:1,move:'scratch'}, {lvl:1,move:'galeslash'}, {lvl:4,move:'ashcloud'}, {lvl:12,move:'windcutter'} ],
    dexText: 'Circles the ash-flats reading thermals. It has never once been surprised.'
  },
  sootmoth: {
    dex: 10, name: 'Sootmoth', types: ['Ash', 'Gale'], shape: 'moth', color: '#9a9aa5',
    base: { hp: 40, atk: 44, def: 40, spd: 64 }, catch: 190, xpYield: 46,
    learnset: [ {lvl:1,move:'tackle'}, {lvl:1,move:'galeslash'}, {lvl:5,move:'ashcloud'}, {lvl:11,move:'windcutter'} ],
    dexText: 'Its dull wings hide a pattern that only shows in true darkness.'
  },
  glimmermoth: {
    dex: 11, name: 'Glimmermoth', types: ['Gale'], shape: 'moth', color: '#a9c7e8',
    base: { hp: 44, atk: 46, def: 44, spd: 68 }, catch: 170, xpYield: 55,
    learnset: [ {lvl:1,move:'tackle'}, {lvl:1,move:'galeslash'}, {lvl:6,move:'glare'}, {lvl:12,move:'windcutter'} ],
    dexText: 'Drawn to lamplight and to the hum Elari makes. Nobody knows why the latter.'
  },
  ferrospine: {
    dex: 12, name: 'Ferrospine', types: ['Stone', 'Ash'], shape: 'serpent', color: '#8a7a6a',
    base: { hp: 66, atk: 72, def: 70, spd: 40 }, catch: 85, xpYield: 122,
    learnset: [ {lvl:1,move:'tackle'}, {lvl:1,move:'rocktoss'}, {lvl:8,move:'ashcloud'}, {lvl:15,move:'boulderslam'} ],
    dexText: 'A serpent grown around scavenged rebar. It rattles a warning before it strikes.'
  },

  // ---- Elder signatures ------------------------------------------------
  monolith: {
    dex: 13, name: 'Monolith', types: ['Stone'], shape: 'stone', color: '#9a7a4a',
    base: { hp: 92, atk: 80, def: 96, spd: 30 }, catch: 30, xpYield: 210,
    learnset: [ {lvl:1,move:'tackle'}, {lvl:1,move:'rocktoss'}, {lvl:1,move:'guardup'}, {lvl:1,move:'boulderslam'} ],
    dexText: "Elder Tovak's bonded partner. It has stood at the Circle of Stone's gate for forty years."
  },
  verdania: {
    dex: 14, name: 'Verdania', types: ['Verdant', 'Tide'], shape: 'bloom', color: '#3fae7f',
    base: { hp: 90, atk: 76, def: 82, spd: 58 }, catch: 30, xpYield: 240,
    learnset: [ {lvl:1,move:'vinewhip'}, {lvl:1,move:'thornburst'}, {lvl:1,move:'guardup'}, {lvl:1,move:'tidalcrash'} ],
    dexText: "Elder Sable's partner. Where it walks, the Weft's gardens follow."
  },

  // ======================================================================
  // ---- Expanded roster (Phase 2) ---------------------------------------
  // ======================================================================

  // Final stages that extend the two original evolution lines.
  infernat: {
    dex: 15, name: 'Infernat', types: ['Ember'], shape: 'mouse', color: '#a83214',
    base: { hp: 80, atk: 104, def: 76, spd: 104 }, catch: 30, xpYield: 200,
    learnset: [ {lvl:1,move:'cinderlash'}, {lvl:1,move:'emberspit'}, {lvl:1,move:'focus'}, {lvl:32,move:'magmaburst'} ],
    dexText: "The Cindermouse line's final, furious form. It claims the whole burn-line as territory and dares the ash to argue."
  },
  quagmire: {
    dex: 16, name: 'Quagmire', types: ['Verdant', 'Tide'], shape: 'blob', color: '#2f6f57',
    base: { hp: 100, atk: 88, def: 92, spd: 52 }, catch: 30, xpYield: 200,
    learnset: [ {lvl:1,move:'tidalcrash'}, {lvl:1,move:'thornburst'}, {lvl:1,move:'vinewhip'}, {lvl:34,move:'bramblewrath'} ],
    dexText: "The Bogbloom line's culmination — an ambling wetland unto itself. Whole small ecosystems ride on its back."
  },

  // Line: Tide fry -> hunter -> apex (Tidereach / drowned coast).
  brinelet: {
    dex: 17, name: 'Brinelet', types: ['Tide'], shape: 'blob', color: '#4aa3e0',
    base: { hp: 44, atk: 40, def: 42, spd: 52 }, catch: 180, xpYield: 52,
    learnset: [ {lvl:1,move:'tackle'}, {lvl:1,move:'waterjet'}, {lvl:6,move:'howl'}, {lvl:12,move:'undertow'} ],
    evo: { to: 'sculkfin', lvl: 16 },
    dexText: 'A palm-sized tide-fry that skips through drowned streets, tasting the water for clean channels.'
  },
  sculkfin: {
    dex: 18, name: 'Sculkfin', types: ['Tide'], shape: 'blob', color: '#2f7fc0',
    base: { hp: 60, atk: 58, def: 56, spd: 68 }, catch: 80, xpYield: 122,
    learnset: [ {lvl:1,move:'waterjet'}, {lvl:1,move:'undertow'}, {lvl:1,move:'tackle'}, {lvl:18,move:'tidalcrash'} ],
    evo: { to: 'maelkin', lvl: 34 },
    dexText: 'Grown lean in the flooded blocks. It herds smaller Wyldkin into the current and simply waits.'
  },
  maelkin: {
    dex: 19, name: 'Maelkin', types: ['Tide'], shape: 'serpent', color: '#1f5f9a',
    base: { hp: 82, atk: 82, def: 74, spd: 88 }, catch: 45, xpYield: 184,
    learnset: [ {lvl:1,move:'undertow'}, {lvl:1,move:'tidalcrash'}, {lvl:1,move:'waterjet'}, {lvl:34,move:'undertow'} ],
    dexText: 'The drowned coast\'s apex hunter. Fishers swear it remembers which streets were once its hunting ground, from before the sea.'
  },

  // Line: Spark spark -> arc -> dynamo (Voltspire / rustflats).
  fizzle: {
    dex: 20, name: 'Fizzle', types: ['Spark'], shape: 'mouse', color: '#f2d04a',
    base: { hp: 40, atk: 46, def: 38, spd: 58 }, catch: 180, xpYield: 52,
    learnset: [ {lvl:1,move:'scratch'}, {lvl:1,move:'sparkbite'}, {lvl:7,move:'glare'}, {lvl:13,move:'voltarc'} ],
    evo: { to: 'arclet', lvl: 15 },
    dexText: 'A ball of static that nests in dead junction boxes. Cup it in your hands and your hair stands up for an hour.'
  },
  arclet: {
    dex: 21, name: 'Arclet', types: ['Spark'], shape: 'mouse', color: '#e8b81c',
    base: { hp: 54, atk: 64, def: 50, spd: 78 }, catch: 80, xpYield: 122,
    learnset: [ {lvl:1,move:'sparkbite'}, {lvl:1,move:'voltarc'}, {lvl:1,move:'glare'}, {lvl:20,move:'thunderclap'} ],
    evo: { to: 'galvanox', lvl: 33 },
    dexText: 'Skitters along Voltspire\'s live wires, feeding on current the town can barely spare.'
  },
  galvanox: {
    dex: 22, name: 'Galvanox', types: ['Spark'], shape: 'hound', color: '#c99a10',
    base: { hp: 74, atk: 90, def: 64, spd: 98 }, catch: 45, xpYield: 184,
    learnset: [ {lvl:1,move:'voltarc'}, {lvl:1,move:'thunderclap'}, {lvl:1,move:'sparkbite'}, {lvl:33,move:'thunderclap'} ],
    dexText: 'When the spire\'s lamps surge and gutter, it is usually Galvanox — drunk on borrowed power, running the rooftops.'
  },

  // Line: Umbra cub -> fang -> warden (Cael Hollow / the fog).
  gloamkit: {
    dex: 23, name: 'Gloamkit', types: ['Umbra'], shape: 'hound', color: '#8a6fc0',
    base: { hp: 46, atk: 52, def: 44, spd: 56 }, catch: 150, xpYield: 56,
    learnset: [ {lvl:1,move:'scratch'}, {lvl:1,move:'hex'}, {lvl:6,move:'shadowveil'}, {lvl:12,move:'umbralbite'} ],
    evo: { to: 'umbrafang', lvl: 17 },
    dexText: 'A shy shadow-cub from the Hollow. It lives at the edge of your vision and never once the centre.'
  },
  umbrafang: {
    dex: 24, name: 'Umbrafang', types: ['Umbra'], shape: 'hound', color: '#6f56a0',
    base: { hp: 62, atk: 74, def: 58, spd: 72 }, catch: 70, xpYield: 128,
    learnset: [ {lvl:1,move:'umbralbite'}, {lvl:1,move:'hex'}, {lvl:1,move:'shadowveil'}, {lvl:20,move:'nightfall'} ],
    evo: { to: 'duskwarden', lvl: 36 },
    dexText: 'Older gloamkits learn to swallow lamplight. Rooms go dim where they pass, and stay dim a while after.'
  },
  duskwarden: {
    dex: 25, name: 'Duskwarden', types: ['Umbra'], shape: 'hound', color: '#54407e',
    base: { hp: 84, atk: 94, def: 78, spd: 84 }, catch: 40, xpYield: 190,
    learnset: [ {lvl:1,move:'nightfall'}, {lvl:1,move:'umbralbite'}, {lvl:1,move:'shadowveil'}, {lvl:36,move:'nightfall'} ],
    dexText: 'The Hollow\'s unasked guardian. It keeps the sealed vault company in the dark and lets nothing living near.'
  },

  // Line: Verdant sprout -> rammer -> thicket (the Weft / Fenway).
  thornbud: {
    dex: 26, name: 'Thornbud', types: ['Verdant'], shape: 'bloom', color: '#5fbf5f',
    base: { hp: 50, atk: 48, def: 52, spd: 38 }, catch: 170, xpYield: 54,
    learnset: [ {lvl:1,move:'tackle'}, {lvl:1,move:'vinewhip'}, {lvl:6,move:'guardup'}, {lvl:12,move:'thornburst'} ],
    evo: { to: 'bramblehorn', lvl: 16 },
    dexText: 'A stubborn thorn-sprout that grips poisoned soil and flatly refuses to let the fall have it.'
  },
  bramblehorn: {
    dex: 27, name: 'Bramblehorn', types: ['Verdant'], shape: 'bloom', color: '#3f8f3f',
    base: { hp: 68, atk: 66, def: 72, spd: 46 }, catch: 75, xpYield: 126,
    learnset: [ {lvl:1,move:'vinewhip'}, {lvl:1,move:'thornburst'}, {lvl:1,move:'guardup'}, {lvl:18,move:'bramblewrath'} ],
    evo: { to: 'verdethorn', lvl: 35 },
    dexText: 'Its horns are living thornwood. It rams the Fenway\'s dead trees to clear ground for new green.'
  },
  verdethorn: {
    dex: 28, name: 'Verdethorn', types: ['Verdant'], shape: 'bloom', color: '#2f7a2f',
    base: { hp: 90, atk: 88, def: 90, spd: 52 }, catch: 40, xpYield: 188,
    learnset: [ {lvl:1,move:'bramblewrath'}, {lvl:1,move:'thornburst'}, {lvl:1,move:'guardup'}, {lvl:35,move:'bramblewrath'} ],
    dexText: 'A walking thicket. Where it beds down for a season, a grove grows — even here, even now.'
  },

  // Line: Gale down -> flyer -> storm-rider (the sky over the basin).
  driftling: {
    dex: 29, name: 'Driftling', types: ['Gale'], shape: 'bird', color: '#a9c7e8',
    base: { hp: 42, atk: 44, def: 40, spd: 60 }, catch: 180, xpYield: 52,
    learnset: [ {lvl:1,move:'tackle'}, {lvl:1,move:'galeslash'}, {lvl:5,move:'glare'}, {lvl:12,move:'windcutter'} ],
    evo: { to: 'kitehawk', lvl: 15 },
    dexText: 'A tuft of down riding thermals it cannot steer, forever surprised by wherever it comes down.'
  },
  kitehawk: {
    dex: 30, name: 'Kitehawk', types: ['Gale'], shape: 'bird', color: '#7fa3d0',
    base: { hp: 56, atk: 64, def: 52, spd: 80 }, catch: 80, xpYield: 122,
    learnset: [ {lvl:1,move:'galeslash'}, {lvl:1,move:'windcutter'}, {lvl:1,move:'glare'}, {lvl:20,move:'cyclone'} ],
    evo: { to: 'stormcrest', lvl: 34 },
    dexText: 'A true flyer now. It reads the ash-thermals as dustcrows do, but hunts higher, and colder.'
  },
  stormcrest: {
    dex: 31, name: 'Stormcrest', types: ['Gale'], shape: 'bird', color: '#5f7ea8',
    base: { hp: 76, atk: 86, def: 66, spd: 100 }, catch: 45, xpYield: 184,
    learnset: [ {lvl:1,move:'windcutter'}, {lvl:1,move:'cyclone'}, {lvl:1,move:'galeslash'}, {lvl:34,move:'cyclone'} ],
    dexText: 'Rides the front of the storms that roll off the basin rim. Its cry is the first warning the towns get.'
  },

  // Two-stage line: Memory echo -> kin-of-Elari (Cael Hollow, rare).
  echoling: {
    dex: 32, name: 'Echoling', types: ['Memory'], shape: 'wisp', color: '#e78fd0',
    base: { hp: 48, atk: 50, def: 46, spd: 60 }, catch: 60, xpYield: 70,
    learnset: [ {lvl:1,move:'tackle'}, {lvl:1,move:'mindspike'}, {lvl:8,move:'timeskip'}, {lvl:11,move:'lull'}, {lvl:14,move:'memoryflare'} ],
    evo: { to: 'mnemoth', lvl: 30 },
    dexText: 'A faint after-image of a Wyldkin that may not exist yet. It hums the exact note Elari hums.'
  },
  mnemoth: {
    dex: 33, name: 'Mnemoth', types: ['Memory'], shape: 'moth', color: '#c05a9a',
    base: { hp: 74, atk: 76, def: 68, spd: 86 }, catch: 30, xpYield: 200,
    learnset: [ {lvl:1,move:'memoryflare'}, {lvl:1,move:'mindspike'}, {lvl:1,move:'timeskip'}, {lvl:30,move:'oblivion'} ],
    dexText: 'Kin to Elari, or an echo of it. The Hollow\'s archivists will not say which, and may not truly know.'
  },

  // Two-stage line: Stone slag -> column (the Stoneshoulders / Quarry Pass).
  slaglet: {
    dex: 34, name: 'Slaglet', types: ['Stone'], shape: 'rock', color: '#b08a52',
    base: { hp: 54, atk: 52, def: 64, spd: 30 }, catch: 170, xpYield: 56,
    learnset: [ {lvl:1,move:'tackle'}, {lvl:1,move:'rocktoss'}, {lvl:6,move:'guardup'}, {lvl:14,move:'boulderslam'} ],
    evo: { to: 'basaltus', lvl: 20 },
    dexText: 'A lump of cooled slag with a short temper. Quarry crews learn to step around the grumpy ones.'
  },
  basaltus: {
    dex: 35, name: 'Basaltus', types: ['Stone'], shape: 'stone', color: '#8a7048',
    base: { hp: 80, atk: 82, def: 98, spd: 36 }, catch: 45, xpYield: 172,
    learnset: [ {lvl:1,move:'rocktoss'}, {lvl:1,move:'boulderslam'}, {lvl:1,move:'guardup'}, {lvl:22,move:'boulderslam'} ],
    dexText: 'A column of fused basalt that walks. It settles across quarry roads and will not, on principle, be hurried.'
  },

  // Two-stage line: Ember/Stone coal -> magma-shell (the Ashen Waste).
  cinderkin: {
    dex: 36, name: 'Cinderkin', types: ['Ember'], shape: 'rock', color: '#d0502a',
    base: { hp: 50, atk: 56, def: 50, spd: 44 }, catch: 160, xpYield: 56,
    learnset: [ {lvl:1,move:'scratch'}, {lvl:1,move:'emberspit'}, {lvl:6,move:'rocktoss'}, {lvl:14,move:'cinderlash'} ],
    evo: { to: 'magmalith', lvl: 22 },
    dexText: 'A knot of banked coals in a rocky hide. It burrows into ash-pits to sleep off the daylight.'
  },
  magmalith: {
    dex: 37, name: 'Magmalith', types: ['Ember', 'Stone'], shape: 'rock', color: '#b8431f',
    base: { hp: 82, atk: 88, def: 84, spd: 40 }, catch: 40, xpYield: 178,
    learnset: [ {lvl:1,move:'cinderlash'}, {lvl:1,move:'rocktoss'}, {lvl:1,move:'emberspit'}, {lvl:24,move:'magmaburst'} ],
    dexText: 'Its stone shell cracks to show the melt beneath. Even the Waste\'s native creatures give it room.'
  },

  // ---- The glimpse -----------------------------------------------------
  corium: {
    dex: 99, name: '??? — data corrupted', types: ['Ash'], shape: 'titan', color: '#ff7a3a',
    base: { hp: 300, atk: 200, def: 200, spd: 100 }, catch: 0, xpYield: 0,
    learnset: [],
    dexText: 'KINLOG ERROR // biometric read exceeds scale // controlled fission signature // [REST OF ENTRY CORRUPTED]'
  }
};
