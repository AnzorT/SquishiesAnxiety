// The feeding game's food lists (foods.js), no Firebase needed:
//   cd functions && node foods.test.js

const assert = require('assert');
const F = require('./foods');

// the design's lists: every creature in the game config, 2 / 4 / 5 / 5 / 4, every food once
const cfg = require('../webgame/data/game-config.json');
assert.deepStrictEqual(Object.keys(F.DEFAULTS).sort(), cfg.creatures.map(c => c.key).sort());
for (const [k, l] of Object.entries(F.DEFAULTS)) {
  assert.deepStrictEqual(F.LEVELS.map(lv => l[lv].length), [2, 4, 5, 5, 4], k);
  assert.deepStrictEqual(F.LEVELS.flatMap(lv => l[lv]).sort(), [...F.FOODS].sort(), k);
  assert.deepStrictEqual(F.clean(l), l, k + ' is clean as it is');
}
// nobody eats its own kind
for (const [k, f] of [['dunkie', 'donut'], ['finn', 'fish'], ['berri', 'strawberry'], ['peppi', 'pizza'], ['scoop', 'icecream'], ['cuppy', 'cupcake']])
  assert.ok(F.DEFAULTS[k]['1'].includes(f), k + ' refuses ' + f);
// the rig's eat_ moves are these 20
for (const f of F.FOODS) assert.ok(cfg.creatures[1].animations.includes('eat_' + f), 'eat_' + f);

// an admin's list, mended
let c = F.clean({ 5: ['Ice Cream', ' pepper '], 4: ['fish', 'pizza', 'sock'], 1: ['pepper', 'lemon'] });
assert.deepStrictEqual(c['5'], ['icecream', 'pepper']);        // loose names, numeric keys
assert.deepStrictEqual(c['4'], ['fish', 'pizza']);             // unknown dropped
assert.deepStrictEqual(c['1'], ['lemon']);                     // listed twice: the first level
assert.strictEqual(c['3'].length, 20 - 5);                     // the rest: fine
assert.strictEqual(F.LEVELS.flatMap(lv => c[lv]).length, 20);
assert.strictEqual(F.clean(null), null);
assert.strictEqual(F.clean([]), null);
assert.strictEqual(F.clean({ 5: ['sock'] }), null);            // nothing usable: the design's

// config/foods: own lists over the design's, broken ones ignored
const out = F.compileFoods([{ key: 'mittens', foods: { 5: ['lemon', 'pepper'] } }, { key: 'nimbo', foods: 'oops' }, { key: 'newbie', foods: { 5: ['corn'] } }, null]);
assert.strictEqual(out.v, 1);
assert.deepStrictEqual(out.lists.mittens['5'], ['lemon', 'pepper']);
assert.deepStrictEqual(out.lists.nimbo, F.DEFAULTS.nimbo);
assert.deepStrictEqual(out.lists.newbie['5'], ['corn']);
assert.strictEqual(Object.keys(out.lists).length, 119);

console.log('foods: all passed');
