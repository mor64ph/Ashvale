/* Elemental types for Ashvale. Thematic, not Pokemon-identical.
 * chart[attacker][defender] = damage multiplier (default 1.0 when absent). */
'use strict';

A.data.types = {
  colors: {
    Ash:    '#9a9aa5',
    Ember:  '#e8663a',
    Verdant:'#5fbf5f',
    Tide:   '#4aa3e0',
    Spark:  '#f2d04a',
    Stone:  '#b08a52',
    Gale:   '#a9c7e8',
    Umbra:  '#8a6fc0',
    Memory: '#e78fd0'
  },
  chart: {
    Ember:  { Verdant: 2, Tide: 0.5, Stone: 0.5, Ember: 0.5 },
    Tide:   { Ember: 2, Stone: 2, Verdant: 0.5, Tide: 0.5, Spark: 0.5 },
    Verdant:{ Tide: 2, Stone: 2, Ember: 0.5, Verdant: 0.5, Gale: 0.5 },
    Spark:  { Tide: 2, Gale: 2, Stone: 0.5, Verdant: 0.5, Spark: 0.5 },
    Stone:  { Ember: 2, Spark: 2, Gale: 2, Verdant: 0.5, Tide: 0.5 },
    Gale:   { Verdant: 2, Umbra: 2, Spark: 0.5, Stone: 0.5 },
    Umbra:  { Gale: 2, Memory: 2, Umbra: 0.5 },
    Memory: { Umbra: 2, Memory: 0.5 },
    Ash:    { Stone: 0.5 }
  }
};
