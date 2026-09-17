/* Items. kind: 'heal' | 'revive' | 'capture'.
 * heal.power = HP restored; revive.power = fraction of max HP restored;
 * capture.bonus = multiplier applied to the bond formula. */
'use strict';

A.data.items = {
  salve:        { name: 'Salve',         kind: 'heal',    power: 30,  price: 50,  desc: 'A pressed-herb poultice. Restores 30 HP.' },
  greatersalve: { name: 'Greater Salve', kind: 'heal',    power: 90,  price: 180, desc: 'A refined salve. Restores 90 HP.' },
  reviveember:  { name: 'Revive Ember',  kind: 'revive',  power: 0.5, price: 300, desc: 'A warm cinder that coaxes a fainted Wyldkin back to half HP.' },
  bondorb:      { name: 'Bond Orb',      kind: 'capture', bonus: 1.0, price: 80,  desc: 'Woven reed orb for bonding a weakened wild Wyldkin.' },
  strongorb:    { name: 'Strong Orb',    kind: 'capture', bonus: 1.8, price: 240, desc: 'A resin-sealed orb with a far stronger bond pull.' },

  // ---- TMs (consumable move-teachers). Eligibility: the move's type must match
  // one of the target's types, or be Ash (universal). Taught from the Bag. ----
  tm_flare:    { name: 'TM · Magma Burst',   kind: 'tm', move: 'magmaburst',   price: 420, desc: 'Teaches Magma Burst (Ember) to an Ember-type Wyldkin. One use.' },
  tm_torrent:  { name: 'TM · Tidal Crash',   kind: 'tm', move: 'tidalcrash',   price: 360, desc: 'Teaches Tidal Crash (Tide) to a Tide-type Wyldkin. One use.' },
  tm_thunder:  { name: 'TM · Thunderclap',   kind: 'tm', move: 'thunderclap',  price: 420, desc: 'Teaches Thunderclap (Spark) to a Spark-type Wyldkin. One use.' },
  tm_cyclone:  { name: 'TM · Cyclone',       kind: 'tm', move: 'cyclone',      price: 380, desc: 'Teaches Cyclone (Gale) to a Gale-type Wyldkin. One use.' },
  tm_bramble:  { name: 'TM · Bramble Wrath', kind: 'tm', move: 'bramblewrath', price: 380, desc: 'Teaches Bramble Wrath (Verdant) to a Verdant-type Wyldkin. One use.' },
  tm_boulder:  { name: 'TM · Boulder Slam',  kind: 'tm', move: 'boulderslam',  price: 320, desc: 'Teaches Boulder Slam (Stone) to a Stone-type Wyldkin. One use.' },
  tm_nightfall:{ name: 'TM · Nightfall',     kind: 'tm', move: 'nightfall',    price: 380, desc: 'Teaches Nightfall (Umbra) to an Umbra-type Wyldkin. One use.' },
  tm_guard:    { name: 'TM · Guard Up',      kind: 'tm', move: 'guardup',      price: 180, desc: 'Teaches Guard Up (raise Defense) to any Wyldkin. One use.' },
  tm_oblivion: { name: 'TM · Oblivion',      kind: 'tm', move: 'oblivion',     price: 420, desc: 'Teaches Oblivion (Memory) to a Memory-type Wyldkin. One use.' }
};

// Shop stock lists, referenced by map data.
A.data.shops = {
  circle_stone: {
    name: "Stoneside Provisions",
    stock: ['salve', 'greatersalve', 'bondorb', 'strongorb', 'reviveember']
  },
  crossreed: {
    name: "Crossreed Exchange",
    stock: ['salve', 'greatersalve', 'bondorb', 'reviveember']
  },
  voltspire: {
    name: "Voltspire Salvage-Works",
    stock: ['salve', 'greatersalve', 'bondorb', 'strongorb', 'reviveember', 'tm_thunder', 'tm_boulder', 'tm_guard']
  },
  tidereach: {
    name: "Tidereach Market",
    stock: ['salve', 'greatersalve', 'bondorb', 'strongorb', 'reviveember', 'tm_torrent', 'tm_cyclone', 'tm_flare', 'tm_oblivion']
  }
};
