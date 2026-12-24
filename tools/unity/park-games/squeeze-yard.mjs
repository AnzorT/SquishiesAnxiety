// node tools/unity/park-games/squeeze-yard.mjs: draws Squeeze Through's backdrop, unity/Assets/Resources/Park/games/squeeze-yard.png
// (1704 x 786 px for the 1561 x 720 units it fills), from the yard games' own backdrop: YG.yard and its pieces YG.ST as
// webgame/patches.mjs adds them to yard-games.js (YARD_SCENERY.md), at hz 196 on the 780 x 360 stage (its fence's foot on the
// park game's lawn line, 392 units). Run it again when the outdoor look changes. Chromium (Playwright) turns the SVG into the PNG.
import fs from 'node:fs'; import path from 'node:path'; import { fileURLToPath } from 'node:url'; import { createRequire } from 'node:module';
const HERE = path.dirname(fileURLToPath(import.meta.url)), REPO = path.resolve(HERE, '../../..'), require = createRequire(import.meta.url);
const { PATCHES } = await import(path.join(REPO, 'webgame/patches.mjs'));
const kit = PATCHES.find(p => p.file === 'yard-games.js' && p.replace.includes('YG.yard = function')).replace;
const defs = PATCHES.find(p => p.file === 'yard-games.js' && p.replace.includes('id="ygSkyS"')).replace.match(/'(<[^']*)'/g).map(s => s.slice(1, -1)).join('');
// a tiny DOM: S builds elements, written out as markup
class El { constructor(t, a) { this.t = t; this.a = a || {}; this.k = []; } appendChild(e) { this.k.push(e); }
  toString() { return '<' + this.t + Object.entries(this.a).filter(([, v]) => v != null).map(([k, v]) => ' ' + k + '="' + v + '"').join('') + '>' + this.k.join('') + '</' + this.t + '>'; } }
const S = (t, a, p) => { const e = new El(t, a); if (p) p.appendChild(e); return e; };
const r2 = v => Math.round(v * 100) / 100, cl = (v, a, b) => v < a ? a : v > b ? b : v;
const W = 780, H = 360, YG = {};
new Function('S', 'r2', 'cl', 'W', 'H', 'YG', kit)(S, r2, cl, W, H, YG);
const root = S('g', {}); YG.yard(root, { hz: 196 });
const svg = '<svg xmlns="http://www.w3.org/2000/svg" width="1704" height="786" viewBox="0 0 780.5 360" preserveAspectRatio="none"><defs>' + defs + '</defs>' + root + '</svg>';
const { chromium } = require('playwright');
const b = await chromium.launch(), pg = await b.newPage({ viewport: { width: 1704, height: 786 }, deviceScaleFactor: 1 });
await pg.setContent('<html><body style="margin:0">' + svg + '</body></html>');
const out = path.join(REPO, 'unity/Assets/Resources/Park/games/squeeze-yard.png');
await pg.screenshot({ path: out, clip: { x: 0, y: 0, width: 1704, height: 786 } }); await b.close();
console.log('wrote', out);
