// node tools/unity/park-games/squeeze-yard.mjs: draws Squeeze Through's backdrop in layers that slide past at their own speeds
// (2026-12-24, the user: "the trees and fence in the background are not moving at all, neither are the clouds"; it was one
// still picture): unity/Assets/Resources/Park/games/squeeze-sky.png (the sky and the sun: still), squeeze-clouds, squeeze-far
// (the pale trees), squeeze-trees and squeeze-fence.png. From the yard games' own backdrop: YG.yard's pieces YG.ST as
// webgame/patches.mjs adds them to yard-games.js (YARD_SCENERY.md), at hz 196 on the 780 x 360 stage (the fence's foot on the
// park game's lawn line, 392 units; a stage px is 2 of the game's units, 2.183 px here). A sliding layer repeats every P stage
// px and is 2 longer, so that two of them in a row have no seam (SqueezeGame.Strip: the same numbers). Run it again when the
// outdoor look changes. Chromium (Playwright) turns the SVGs into the PNGs.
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
const HZ = 196, KT = HZ / 220, P = 810, PX = 1704 / 780.5, ST = YG.ST;   // (P: the fence's pickets, 18 apart, and its bushes, 30, both come round)
const { chromium } = require('playwright');
const b = await chromium.launch(), pg = await b.newPage({ deviceScaleFactor: 1 });
// a picture of the stage from x 0 to w, y y0 to y1
async function pic(name, w, y0, y1, draw) {
  const g = S('g', {}); draw(g);
  const pw = Math.round(w * PX), ph = Math.round((y1 - y0) * PX);
  await pg.setViewportSize({ width: pw, height: ph });
  await pg.setContent('<html><body style="margin:0;background:transparent"><svg xmlns="http://www.w3.org/2000/svg" style="display:block" width="' + pw + '" height="' + ph + '" viewBox="0 ' + y0 + ' ' + w + ' ' + (y1 - y0) + '" preserveAspectRatio="none"><defs>' + defs + '</defs>' + g + '</svg></body></html>');
  const out = path.join(REPO, 'unity/Assets/Resources/Park/games/' + name + '.png');
  await pg.screenshot({ path: out, clip: { x: 0, y: 0, width: pw, height: ph }, omitBackground: true });
  console.log('wrote', out, pw + ' x ' + ph);
}
// a sliding layer: what's near one end drawn at the other too
const strip = (name, y0, y1, draw) => pic(name, P + 2, y0, y1, g => { for (const dx of [-P, 0, P]) draw(S('g', { transform: 'translate(' + dx + ' 0)' }, g)); });
await pic('squeeze-sky', 780.5, 0, 200, g => ST.sky(g, -20, HZ + 20, W * 0.6, HZ * 0.28, KT));
await strip('squeeze-clouds', 0, 90, g => [[70, 46, 0.9], [262, 30, 0.7], [420, 78, 0.5], [566, 42, 0.85], [728, 84, 0.55]].forEach(([x, y, k]) => ST.cloud(g, x, y * HZ / 250, k * KT)));
await strip('squeeze-far', 110, 200, g => {
  // (its hill: two gentle waves that come round)
  let d = 'M0 ' + HZ; for (let x = 0; x <= P + 10; x += 10) d += 'L' + x + ' ' + r2(HZ - 20 * KT - 5 * Math.sin(x / P * 4 * Math.PI)); ST.P(g, d + 'V' + (HZ + 4) + 'H0Z', '#cfe7bf');
  [38, 142, 236, 352, 446, 560, 648, 752].forEach((x, i) => ST.tree(g, x, HZ - 12 * KT, 0.5 * KT * (0.94 + (i * 71 % 10) / 45), ST.PALE, 11 + i * 13, null)); });
await strip('squeeze-trees', 40, 200, g => [62, 224, 336, 492, 676].forEach((x, i) => ST.tree(g, x, HZ - 8, KT * (0.94 + (i * 71 % 10) / 45), ST.LIVE, 5 + i * 13, ST.DOTS[i])));
await pic('squeeze-fence', P + 2, 140, 200, g => ST.fence(g, -90, P + 90, HZ - 34, 36));
await b.close();
