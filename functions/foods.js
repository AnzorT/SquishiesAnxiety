// The kitchen feeding game's food lists (2026-11-30): every creature ranks the rig's 20 foods (its eat_ moves) in five
// levels, and reacts to a food by its level (Unity: Games/Feed). The admin edits them in the Firebase console, one
// list per creature, next to its other switches:
//
//   gameCreatures/{key}.foods   { "5": [2 foods], "4": [...], "3": [...], "2": [...], "1": [...] }
//                               5 favourite · 4 likes it · 3 fine · 2 not excited · 1 doesn't want it
//
// rebuildGameConfig (gameConfig.js) boils them down into config/foods, the one doc the app reads at sign-in:
//   { v: 1, lists: { key: { "5": [...], ... } }, updatedAt }
// A list the admin mistyped is mended, not dropped (clean below); a creature without one gets the design's
// (food-lists.json, the lists the user approved on 2026-11-30; the app ships the same file as its fallback).
const DEFAULTS = require('./food-lists.json');

const FOODS = ['apple', 'banana', 'carrot', 'cookie', 'donut', 'pizza', 'icecream', 'burger', 'sushi', 'watermelon',
  'strawberry', 'cupcake', 'noodles', 'corn', 'lollipop', 'fish', 'pepper', 'lemon', 'juice', 'popsicle'];
const LEVELS = ['5', '4', '3', '2', '1'];
const LEVEL_NAMES = '5 favourite · 4 likes it · 3 fine · 2 not excited · 1 doesn\'t want it';
const FINE = '3';

/**
 * A list as the app can use it: every one of the 20 foods exactly once. Names are matched loosely ("Ice Cream",
 * " pepper "); an unknown name is dropped; a food listed twice keeps its first (highest) level; a food missing is
 * "fine" (3). Not a list at all: null (the design's is used).
 */
function clean(raw) {
  if (!raw || typeof raw !== 'object' || Array.isArray(raw)) return null;
  const seen = new Set(), out = {};
  for (const lv of LEVELS) {
    out[lv] = [];
    const arr = Array.isArray(raw[lv]) ? raw[lv] : Array.isArray(raw[+lv]) ? raw[+lv] : [];
    for (const v of arr) {
      if (typeof v !== 'string') continue;
      const f = v.toLowerCase().replace(/[^a-z]/g, '');
      if (FOODS.includes(f) && !seen.has(f)) { seen.add(f); out[lv].push(f); }
    }
  }
  if (seen.size === 0) return null;
  for (const f of FOODS) if (!seen.has(f)) out[FINE].push(f);
  return out;
}

/** config/foods from the gameCreatures docs: each creature's own list, else the design's. */
function compileFoods(creatures) {
  const lists = {};
  for (const [key, l] of Object.entries(DEFAULTS)) lists[key] = clean(l);
  for (const c of creatures || []) {
    if (!c || !c.key) continue;
    const own = clean(c.foods);
    if (own) lists[c.key] = own;
  }
  return { v: 1, lists };
}

module.exports = { FOODS, LEVELS, LEVEL_NAMES, DEFAULTS, clean, compileFoods };
