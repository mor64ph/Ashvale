/* Move data. cat: 'phys' | 'spec' | 'status'.
 * effect (status moves): atkUp/defUp/spdUp raise the user; accDown lowers the foe's accuracy. */
'use strict';

A.data.moves = {
  tackle:      { name: 'Tackle',      type: 'Ash',    power: 40, acc: 100, pp: 30, cat: 'phys',  desc: 'A plain full-body charge.' },
  scratch:     { name: 'Scratch',     type: 'Ash',    power: 40, acc: 100, pp: 30, cat: 'phys',  desc: 'Rake with claws.' },
  ashcloud:    { name: 'Ash Cloud',   type: 'Ash',    power: 0,  acc: 100, pp: 15, cat: 'status', effect: 'accDown', desc: 'Kicks up ash to blur the foe.' },
  howl:        { name: 'Howl',        type: 'Ash',    power: 0,  acc: 100, pp: 20, cat: 'status', effect: 'atkUp',   desc: 'A rallying cry that sharpens attack.' },
  glare:       { name: 'Glare',       type: 'Ash',    power: 0,  acc: 100, pp: 20, cat: 'status', effect: 'accDown', desc: 'An unnerving stare that throws off aim.' },
  guardup:     { name: 'Guard Up',    type: 'Ash',    power: 0,  acc: 100, pp: 20, cat: 'status', effect: 'defUp',   desc: 'Brace to raise defense.' },
  focus:       { name: 'Focus',       type: 'Ash',    power: 0,  acc: 100, pp: 20, cat: 'status', effect: 'atkUp',   desc: 'Center the mind to raise attack.' },

  emberspit:   { name: 'Ember Spit',  type: 'Ember',  power: 45, acc: 100, pp: 25, cat: 'spec',  ailment: 'burn', ailChance: 0.1, desc: 'A short gout of cinders.' },
  cinderlash:  { name: 'Cinder Lash', type: 'Ember',  power: 65, acc: 95,  pp: 15, cat: 'phys',  ailment: 'burn', ailChance: 0.2, desc: 'A whip of glowing embers.' },

  vinewhip:    { name: 'Vine Whip',   type: 'Verdant',power: 45, acc: 100, pp: 25, cat: 'phys',  desc: 'Strike with a hardy vine.' },
  thornburst:  { name: 'Thorn Burst', type: 'Verdant',power: 60, acc: 100, pp: 15, cat: 'spec',  ailment: 'poison', ailChance: 0.2, desc: 'A spray of hardened thorns.' },

  waterjet:    { name: 'Water Jet',   type: 'Tide',   power: 45, acc: 100, pp: 25, cat: 'spec',  desc: 'A pressured jet of clean water.' },
  tidalcrash:  { name: 'Tidal Crash', type: 'Tide',   power: 70, acc: 90,  pp: 10, cat: 'spec',  desc: 'A crashing wall of water.' },

  sparkbite:   { name: 'Spark Bite',  type: 'Spark',  power: 45, acc: 100, pp: 25, cat: 'phys',  ailment: 'paralyze', ailChance: 0.1, desc: 'A charged bite.' },
  voltarc:     { name: 'Volt Arc',    type: 'Spark',  power: 65, acc: 95,  pp: 15, cat: 'spec',  ailment: 'paralyze', ailChance: 0.2, desc: 'An arc of leaping current.' },

  rocktoss:    { name: 'Rock Toss',   type: 'Stone',  power: 50, acc: 95,  pp: 20, cat: 'phys',  desc: 'Hurl a jagged stone.' },
  boulderslam: { name: 'Boulder Slam',type: 'Stone',  power: 80, acc: 80,  pp: 10, cat: 'phys',  desc: 'A heavy, risky slam.' },

  galeslash:   { name: 'Gale Slash',  type: 'Gale',   power: 45, acc: 100, pp: 25, cat: 'phys',  desc: 'A cutting gust.' },
  windcutter:  { name: 'Wind Cutter', type: 'Gale',   power: 62, acc: 95,  pp: 15, cat: 'spec',  desc: 'Blades of compressed air.' },

  umbralbite:  { name: 'Umbral Bite', type: 'Umbra',  power: 55, acc: 100, pp: 15, cat: 'phys',  desc: 'A bite wreathed in shadow.' },

  memoryflare: { name: 'Memory Flare',type: 'Memory', power: 62, acc: 100, pp: 15, cat: 'spec',  desc: 'A pulse of remembered light.' },
  timeskip:    { name: 'Time Skip',   type: 'Memory', power: 0,  acc: 100, pp: 15, cat: 'status', effect: 'spdUp', desc: 'A half-second stolen forward; raises speed.' },
  mindspike:   { name: 'Mind Spike',  type: 'Memory', power: 55, acc: 100, pp: 15, cat: 'spec',  desc: 'A needle of remembered pain.' },
  oblivion:    { name: 'Oblivion',    type: 'Memory', power: 82, acc: 90,  pp: 10, cat: 'spec',  desc: "A wave of forgetting that erases the foe's footing." },

  // ---- Higher-tier moves for the expanded roster's final evolutions ----
  magmaburst:  { name: 'Magma Burst', type: 'Ember',  power: 82, acc: 90,  pp: 10, cat: 'spec',  ailment: 'burn', ailChance: 0.3, desc: 'A rupture of molten rock.' },
  undertow:    { name: 'Undertow',    type: 'Tide',   power: 75, acc: 95,  pp: 10, cat: 'phys',  desc: 'A dragging pull of dark water.' },
  bramblewrath:{ name: 'Bramble Wrath',type: 'Verdant',power: 80, acc: 90, pp: 10, cat: 'phys',  ailment: 'poison', ailChance: 0.25, desc: 'A thrashing of living thornwood.' },
  thunderclap: { name: 'Thunderclap', type: 'Spark',  power: 82, acc: 90,  pp: 10, cat: 'spec',  ailment: 'paralyze', ailChance: 0.3, desc: 'A discharge that splits the air.' },
  cyclone:     { name: 'Cyclone',     type: 'Gale',   power: 80, acc: 90,  pp: 10, cat: 'spec',  desc: 'A whirling column of wind.' },
  hex:         { name: 'Hex',         type: 'Umbra',  power: 45, acc: 100, pp: 20, cat: 'spec',  desc: 'A small curse of shadow.' },
  nightfall:   { name: 'Nightfall',   type: 'Umbra',  power: 75, acc: 100, pp: 10, cat: 'spec',  ailment: 'sleep', ailChance: 0.2, desc: 'Drowns the foe in sudden dark.' },
  shadowveil:  { name: 'Shadow Veil', type: 'Umbra',  power: 0,  acc: 100, pp: 15, cat: 'status', effect: 'accDown', desc: 'A shroud of shadow that throws off the foe.' },

  // ---- Dedicated status-ailment moves (Phase 1) ----
  lull:        { name: 'Lull',        type: 'Memory', power: 0,  acc: 75,  pp: 15, cat: 'status', ailment: 'sleep',  desc: 'A remembered lullaby that pulls the foe under.' },
  toxin:       { name: 'Toxin',       type: 'Verdant',power: 0,  acc: 90,  pp: 15, cat: 'status', ailment: 'poison', desc: 'A spore-cloud that seeps poison into the foe.' }
};
