// The kitchen feeding game's pictures and data for Unity (Games/Feed, 2026-11-30):
//   unity/Assets/Resources/Feed/kitchen.png        the eye-level kitchen made of the catalog's pieces (house/kitchen-front.mjs)
//   unity/Assets/Resources/Feed/foods/<food>.xml   each of the 20 foods as the rig draws it in a creature's paws
//                                                  (mittens-moves.js FOODS: the same drawing the eat_ moves hold), cut to
//                                                  its own box: what the player drags
//   unity/Assets/Resources/Feed/food-lists.json    the food lists the app falls back on (functions/food-lists.json: the
//                                                  design's; config/foods in Firestore is what's read)
//
//   node tools/unity/export-feed.mjs [--no-kitchen]
import fs from 'node:fs'; import zlib from 'node:zlib'; import vm from 'node:vm'; import path from 'node:path';
import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url'; import { execFileSync } from 'node:child_process';
const HERE = path.dirname(fileURLToPath(import.meta.url)), REPO = path.resolve(HERE, '../..');
const OUT = path.join(REPO, 'unity/Assets/Resources/Feed');
fs.mkdirSync(path.join(OUT, 'foods'), { recursive: true });

// ---- the foods, from the rig (Unity's own bundle, run in Node as the house tools run it) ------------------------------
const scripts = JSON.parse(zlib.gunzipSync(fs.readFileSync(REPO + '/unity/Assets/Resources/Rig/scripts.bytes')));
const files = JSON.parse(zlib.gunzipSync(fs.readFileSync(REPO + '/unity/Assets/Resources/Rig/files.bytes')));
const ctx = vm.createContext({ __realSetTimeout: setTimeout, console: { log() {}, warn() {}, error() {} }, Promise, Uint8ClampedArray, Float32Array, Float64Array, Int32Array, Uint32Array, Uint8Array, Map, Set, WeakMap, JSON, Symbol, Proxy });
const run = (code, name) => vm.runInContext(code, ctx, { filename: name });
for (const [name, code] of scripts) {
  if (name === 'house4.js') break;   // (the rig is enough: the house's drawing code comes after it)
  try { run(code, name); } catch (e) { /* (the page goes on without a script that throws) */ }
  if (name === 'live-host.js') { ctx.__rf = (p) => (p in files ? files[p] : null); run('__live.install(__rf)', 'install'); }
}
await new Promise(r => setTimeout(r, 50));   // (the move files boot on a timer once the rig is up)
const foods = JSON.parse(run(`(function () { var F = RiveRig.EATLIB.FOODS, o = {};
  for (var k in F) { var f = F[k], s = typeof f.svg === 'function' ? f.svg({ u: 0, W: {} }, 0, {}, 0, 0, f) : f.svg; o[k] = { label: f.label, svg: s, sc: f.sc || 1.15 }; }
  return JSON.stringify(o); })()`, 'foods'));
const FOODS = require_('../../functions/foods.js').FOODS;
const missing = FOODS.filter(f => !foods[f]);
if (missing.length) throw new Error('the rig has no drawing for ' + missing.join(', '));

// each food cut to its own box (Chrome's getBBox, the strokes' width added), a margin of 8 % round it
const { chromium } = require_('playwright');
const b = await chromium.launch(); const p = await b.newPage();
await p.setContent('<svg xmlns="http://www.w3.org/2000/svg" width="400" height="400" viewBox="-20 -20 40 40" id="s"></svg>');
for (const f of FOODS) {
  const box = await p.evaluate(inner => { const s = document.getElementById('s'); s.innerHTML = '<g>' + inner + '</g>'; const r = s.firstChild.getBBox(); return [r.x, r.y, r.width, r.height]; }, foods[f].svg);
  const m = Math.max(box[2], box[3]) * 0.08 + 0.6, r = v => Math.round(v * 100) / 100;
  const vb = [r(box[0] - m), r(box[1] - m), r(box[2] + 2 * m), r(box[3] + 2 * m)];
  fs.writeFileSync(path.join(OUT, 'foods', f + '.xml'), `<svg xmlns="http://www.w3.org/2000/svg" viewBox="${vb.join(' ')}" width="${vb[2]}" height="${vb[3]}">${foods[f].svg}</svg>\n`);
}
await b.close();
fs.writeFileSync(path.join(OUT, 'foods.json'), JSON.stringify(Object.fromEntries(FOODS.map(f => [f, foods[f].label]))) + '\n');
console.log('foods:', FOODS.length, '->', path.relative(REPO, path.join(OUT, 'foods')));

// ---- the lists the app falls back on ----------------------------------------------------------------------------------
fs.copyFileSync(path.join(REPO, 'functions/food-lists.json'), path.join(OUT, 'food-lists.json'));
console.log('food lists ->', path.relative(REPO, path.join(OUT, 'food-lists.json')));

// ---- the kitchen --------------------------------------------------------------------------------------------------
if (!process.argv.includes('--no-kitchen')) execFileSync('node', [path.join(HERE, 'house/kitchen-front.mjs'), path.join(OUT, 'kitchen.png')], { stdio: 'inherit' });

function require_(p) { return createRequire(import.meta.url)(p); }
