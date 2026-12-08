// The creature cards for the Unity app: the designer's "Shiny Collector" trading cards (tools/cards, the hand-off of
// 2026-12-04: the user had the old cards v6 / cards4 ones deleted entirely), drawn by the design's own generator
// (tools/cards/creature-cards.js) in Chromium, as pictures the app shows as they are:
//   Characters/card/<key>.png.bytes          the Characters row's card (owned)             its box 56 x 83.47 pu
//   Characters/card/<key>-locked.png.bytes   ... and not owned (as webgame/app/menu.js .sq-cc.no did: the frame and the
//                                            scene saturate(.25) brightness(.8), the creature a dark silhouette with a
//                                            pale glow, the padlock; no aura, no sparkles)
//   Characters/gs/card/<key>.png.bytes       the loading screen's dealt card ("Gathering your squad")   92 x 137.1 pu,
//                                            its drop shadow (0 4px 0 rgba(74,44,20,.45), as .sq-gs .fc .sq-cc)
//   CreatureCards/reveal/<key>.png.bytes     the chest reveal's card: the whole canvas at 1x (680 x 982: the card's 600 x
//                                            894 body at 40, 44 and its aura round it), no sparkles, no shine: Unity
//                                            pulses the sparkles and sweeps the shine (Screens/Chests/ChestSmashView.cs)
//   CreatureCards/fx/<rarity>.png.bytes      the sparkles of an epic, legendary and rainbow card (the same canvas)
// and Characters/characters.json's `cards` and `gs.cards`: where each picture sits on its box (`at`, `size`; the boxes
// are the page's, kept). Each card is the design's static card (static: true): the aura, the scene, the creature, the
// frame, the name and No., the sparkles where it has them (the row's and the deal's).
// The pictures are PNG bytes decoded when shown (as the pages' cut pictures: an imported texture per card would be
// ~0.9 MB each in the APK), in 256 colours (upng-js, as the designer's own exports: looks the same, ~4x smaller).
// The creature in each card is tools/cards/art/<key>.svg|png: since 2026-12-08 a still of the creature's own rig (the one
// the app runs: tools/unity/rig-card-art.mjs, Frybo's frybo-stills.mjs), not the designer's or the prototype's art, which
// the rigs had moved on from. The card No. is the creature's place in the web game's roster + 1 (characters.json roster `id` + 1, the
// designer's `no`). tools/unity/export-pages.mjs uses rowCard / dealCard for the Characters page's cards.
//
//   npm i --no-save playwright upng-js        (or NODE_PATH to a folder that has them; CHROME=<chrome.exe> to pick one)
//   node tools/unity/export-creature-cards.mjs [--only row,deal,reveal,fx] [--keys mittens,bao]
import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';
import { fileURLToPath, pathToFileURL } from 'node:url';

const require = createRequire(import.meta.url);
const HERE = path.dirname(fileURLToPath(import.meta.url));
const REPO = path.resolve(HERE, '../..');
const KIT = path.join(REPO, 'tools', 'cards');
const RES = path.join(REPO, 'unity', 'Assets', 'Resources');
const CC = require(path.join(KIT, 'creature-cards.js'));

// the card's canvas and its body in it (card-spec.json: canvas 680 x 982, cardBody 40, 44, 600 x 894, radius 40)
export const CANVAS = { w: 680, h: 982 }, BODY = { x: 40, y: 44, w: 600, h: 894, r: 40 };
const UREF = 1080 / 393;                          // reference px per pu (the pages' cut: 2340 x 1080, characters.json u)
const r4 = v => Math.round(v * 1e4) / 1e4;

// ---- the creatures: the app's roster (Screens/roster.json) with the web game's card No. ----------------------------
function creatures() {
  const app = JSON.parse(fs.readFileSync(path.join(RES, 'Screens', 'roster.json'), 'utf8')).creatures;
  const web = JSON.parse(fs.readFileSync(path.join(RES, 'Characters', 'characters.json'), 'utf8')).roster;
  return app.map(c => { const w = web.find(x => x.key === c.key); return { key: c.key, name: c.name, set: c.set, rar: Math.max(0, Math.min(4, c.rar | 0)), no: (w ? w.id : +c.id) + 1 }; });
}
const ARTS = new Map();
function artOf(key) {
  if (ARTS.has(key)) return ARTS.get(key);
  let url = '';
  for (const [ext, type] of [['svg', 'image/svg+xml'], ['png', 'image/png']]) {
    const f = path.join(KIT, 'art', key + '.' + ext);
    if (fs.existsSync(f)) { url = 'data:' + type + ';base64,' + fs.readFileSync(f).toString('base64'); break; }
  }
  if (!url) console.warn('  no art for ' + key + ' (tools/cards/art): its card has no creature');
  ARTS.set(key, url);
  return url;
}

// ---- Chromium: one page, a card's layers stacked on it, screenshot, 256 colours ---------------------------------------
let _browser = null, _page = null;
async function page() {
  if (_page) return _page;
  const { chromium } = require('playwright');
  _browser = await chromium.launch(process.env.CHROME ? { executablePath: process.env.CHROME } : {});
  _page = await _browser.newPage({ viewport: { width: CANVAS.w, height: CANVAS.h }, deviceScaleFactor: 1 });
  const font = w => 'data:font/woff2;base64,' + fs.readFileSync(path.join(KIT, 'fonts', `fredoka-latin-${w}-normal.woff2`)).toString('base64');
  await _page.setContent(`<!doctype html><html><head><style>
    @font-face{font-family:Fredoka;font-weight:700;src:url(${font(700)})}@font-face{font-family:Fredoka;font-weight:600;src:url(${font(600)})}
    html,body{margin:0;background:transparent;overflow:hidden}#s{position:absolute;left:0;top:0}#s>*{position:absolute}#s svg{width:100%;height:100%;display:block;overflow:visible}
    </style></head><body><div id="s"></div><span style="font:700 10px Fredoka;opacity:0">Aa</span><span style="font:600 10px Fredoka;opacity:0">Aa</span></body></html>`);
  await _page.evaluate(() => document.fonts.ready);
  return _page;
}
export async function closeCards() { if (_browser) await _browser.close(); _browser = _page = null; }

/** Draws `parts` ({ html, x, y, w, h, css }: px, on a w x h picture) and writes it as 256-colour PNG bytes. */
async function shoot(file, W, H, parts, art) {
  const p = await page();
  await p.setViewportSize({ width: W, height: H });
  await p.evaluate(async ({ parts, art }) => {
    if (art) { const i = new Image(); i.src = art; try { await i.decode(); } catch (e) { } }
    document.getElementById('s').innerHTML = parts.map(q => `<div style="left:${q.x}px;top:${q.y}px;width:${q.w}px;height:${q.h}px;${q.css || ''}">${q.html}</div>`).join('');
    await document.fonts.ready;
    await new Promise(r => requestAnimationFrame(() => requestAnimationFrame(r)));
  }, { parts, art });
  const shot = await p.screenshot({ omitBackground: true, clip: { x: 0, y: 0, width: W, height: H } });
  const { PNG } = require('pngjs'), UPNG = require('upng-js');
  const img = PNG.sync.read(shot);
  fs.mkdirSync(path.dirname(file), { recursive: true });
  fs.writeFileSync(file, Buffer.from(UPNG.encode([new Uint8Array(img.data).buffer], img.width, img.height, 256)));
}

// a creature's layers (the design's static card, layer by layer: the same canvas, so they stack with no offsets)
const layer = (c, art, name) => CC.svg(c.set, c.rar, { name: c.name, art, no: c.no, layer: name, static: true });
const LOCK = '<svg viewBox="0 0 16 16"><path d="M4.5 7V5a3.5 3.5 0 0 1 7 0v2" stroke="#6b4426" stroke-width="1.8" fill="none"/><rect x="2.5" y="7" width="11" height="8" rx="2" fill="#ffd54a" stroke="#6b4426" stroke-width="1.2"/></svg>';   // (menu.js LOCK)

/** The card on a box `bw` pu wide: the picture (its canvas at that scale) and where it sits from the box's corner. */
function fit(bw) {
  const s = bw * UREF / BODY.w;
  return { s, W: Math.ceil(CANVAS.w * s), H: Math.ceil(CANVAS.h * s), at: [r4(-BODY.x * s), r4(-BODY.y * s)] };
}

/** The Characters row's card of creature `c` (owned, or `locked`) for a box [x, y, w, h] pu. */
export async function rowCard(c, dir, box, locked = false) {
  const { s, W, H, at } = fit(box[2]), art = artOf(c.key), full = { x: 0, y: 0, w: CANVAS.w * s, h: CANVAS.h * s };
  const dim = 'filter:saturate(.25) brightness(.8)';
  const parts = locked
    ? [{ ...full, html: layer(c, art, 'bg'), css: dim },
      { ...full, html: layer(c, art, 'creature'), css: `filter:brightness(0) opacity(.62) drop-shadow(0 0 ${r4(3 * UREF)}px rgba(255,255,255,.35))` },
      { ...full, html: layer(c, art, 'fg'), css: dim }, { ...full, html: layer(c, art, 'text'), css: dim },
      // the padlock (.sq-cc .lk's: 24 % of the card wide, a small shadow), on the silhouette in the middle of the picture:
      // the old cards' top-right corner is the new ones' rarity ribbon, which it hid
      { x: (BODY.x + BODY.w * 0.38) * s, y: (BODY.y + BODY.h * 0.36) * s, w: BODY.w * 0.24 * s, h: BODY.w * 0.24 * s, html: LOCK, css: `filter:drop-shadow(0 ${r4(UREF)}px ${r4(UREF)}px rgba(0,0,0,.4))` }]
    : ['back', 'bg', 'creature', 'fg', 'text', 'fx'].map(n => ({ ...full, html: layer(c, art, n) }));
  const res = `card/${c.key}${locked ? '-locked' : ''}`;
  await shoot(path.join(dir, res + '.png.bytes'), W, H, parts, art);
  return { res, at, size: [W, H] };
}

/** The loading screen's dealt card of creature `c` for a box [x, y, w, h] pu: face up, its drop shadow. */
export async function dealCard(c, dir, box) {
  const { s, W, H, at } = fit(box[2]), art = artOf(c.key), full = { x: 0, y: 0, w: CANVAS.w * s, h: CANVAS.h * s };
  const parts = [{ x: BODY.x * s, y: BODY.y * s + 4 * UREF, w: BODY.w * s, h: BODY.h * s, html: '', css: `border-radius:${r4(BODY.r * s)}px;background:rgba(74,44,20,.45)` },
    ...['back', 'bg', 'creature', 'fg', 'text', 'fx'].map(n => ({ ...full, html: layer(c, art, n) }))];
  const res = `gs/card/${c.key}`;
  await shoot(path.join(dir, res + '.png.bytes'), W, H, parts, art);
  return { key: c.key, res, at, size: [W, H] };
}

/** The chest reveal's card of creature `c` (the whole canvas at 1x, no sparkles, no shine). */
export async function revealCard(c, dir) {
  const art = artOf(c.key), full = { x: 0, y: 0, w: CANVAS.w, h: CANVAS.h };
  await shoot(path.join(dir, 'reveal', c.key + '.png.bytes'), CANVAS.w, CANVAS.h, ['back', 'bg', 'creature', 'fg', 'text'].map(n => ({ ...full, html: layer(c, art, n) })), art);
}

/** A rarity's sparkles (epic and up), on the card's canvas at 1x. */
export async function fxLayer(rar, dir) {
  const html = CC.svg('pet', rar, { name: '', art: '', no: 1, layer: 'fx', static: true });
  await shoot(path.join(dir, 'fx', CC.FR[rar] + '.png.bytes'), CANVAS.w, CANVAS.h, [{ x: 0, y: 0, w: CANVAS.w, h: CANVAS.h, html }], '');
}

// ---- the command ------------------------------------------------------------------------------------------------------
async function main() {
  const arg = (k, d) => { const i = process.argv.indexOf('--' + k); return i > 0 ? process.argv[i + 1] : d; };
  const only = arg('only', 'row,deal,reveal,fx').split(','), keys = arg('keys', null)?.split(',');
  const all = creatures().filter(c => !keys || keys.includes(c.key));
  const CH = path.join(RES, 'Characters'), CARDS = path.join(RES, 'CreatureCards');
  const jf = path.join(CH, 'characters.json'), L = JSON.parse(fs.readFileSync(jf, 'utf8'));
  const t0 = Date.now();
  if (only.includes('row') || only.includes('deal')) {
    for (const c of all) {
      if (only.includes('row')) {
        const e = L.cards.find(q => q.key === c.key);
        if (e) { e.card = { ...(await rowCard(c, CH, e.card.box)), box: e.card.box }; e.locked = { ...(await rowCard(c, CH, e.locked.box, true)), box: e.locked.box }; }
      }
      if (only.includes('deal')) {
        const i = L.gs.cards.findIndex(q => q.key === c.key);
        if (i >= 0) L.gs.cards[i] = { ...(await dealCard(c, CH, L.gs.cards[i].box)), box: L.gs.cards[i].box };
      }
    }
    fs.writeFileSync(jf, JSON.stringify(L, null, 1));
    console.log(`characters: ${all.length} creatures' row / deal cards (${((Date.now() - t0) / 1000).toFixed(0)} s)`);
  }
  if (only.includes('reveal')) { for (const c of all) await revealCard(c, CARDS); console.log(`reveal: ${all.length} cards`); }
  if (only.includes('fx')) { for (const r of [2, 3, 4]) await fxLayer(r, CARDS); console.log('fx: epic, legendary, rainbow'); }
  await closeCards();
  const size = d => fs.existsSync(d) ? fs.readdirSync(d, { recursive: true }).filter(f => /\.bytes$/.test(f)).reduce((n, f) => n + fs.statSync(path.join(d, f)).size, 0) : 0;
  console.log(`sizes: Characters/card ${(size(path.join(CH, 'card')) / 1048576).toFixed(1)} MB, Characters/gs/card ${(size(path.join(CH, 'gs', 'card')) / 1048576).toFixed(1)} MB, CreatureCards ${(size(CARDS) / 1048576).toFixed(1)} MB`);
}
if (import.meta.url === pathToFileURL(process.argv[1]).href) await main();
