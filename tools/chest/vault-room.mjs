// The vault room (REDESIGN_V9, 2026-11-16, the user: "where is the vault room?" -> the place every chest is opened):
// the chest smash page (tools/chest/host.html) stands in the squad's treasure vault, where "To the treasure vault"
// (src/components/VaultLoader.js) flies in. Redrawn the same day after the user: "the vault is not looking great, it
// should be in the same warm and cozy Squish Squad app": the cold grey dungeon became a warm wooden treasure room in
// the app's colours (the Shop's honey planks, cream, gold, brown outlines; the loader's candle-lit table):
//   - honey wood planks on the wall over a darker panelled wainscot, a beam along the top with warm string lights;
//   - a round brass vault door standing open behind the chest, its opening glowing with gold;
//   - a berry-red rug with a gold border where the chest stands, on warm floorboards;
//   - old chests, a coin sack, a gem jar and coin piles in the corners (two wall lanterns and the page's two banners
//     were taken out 2026-11-21).
// The page puts the chest on the rug.
//
// The treasure is the app's own art (the user, 2026-11-16: "change the chests in the vault into our chests, from the
// selected squad only; replace the coins and gems with the ones in the app; more coins, chests and gems"): the
// currency coins and gems (assets/squad/currency) in heaps, stacks and scattered, and the group's own five chests
// (Common, Rare, Epic, Legendary, Rainbow) in the corners. So it's drawn once per group, at the A15's landscape
// pixels, as tools/chest/vault/<group>.webp; host.html shows the opened chest's.
// Round 2 (the user: "add much more", "the chests look out of context, they don't merge with the coins and gems", "why
// is the chest texture blurred"): the chests are drawn here by the chest engine itself (tools/design-v6, as the Shop's
// pictures are: tools/shop-art/groupchests.mjs) at twice their size on the screen, so they're as sharp as the coins
// (the Shop's 480 px pictures drawn at ~410 px came out soft); without the Shop's glow; in the room's warm light; and
// sunk into the heaps, coins piled against them, some tumbled at a tilt. Taller heaps up the corner walls, ten
// chests, gem clusters, heaps beside the vault door.
//
//   NODE_PATH=<a folder with playwright> node tools/chest/vault-room.mjs [group]   -> tools/chest/vault/<group>.webp
//   node tools/chest/build.mjs                                                    (copies them next to host.html)
//
// The crystal cave (`jar`, 2026-12-26, the user: the gem vault "changed to a layer of gems"; it was the same room recoloured,
// 2026-12-08): where the Shop's gem jar is broken. Layers of rock and crystals round a glowing opening, the Unity Shop's
// crystal gems (Resources/Shop/img/gem-<i>, the jar's own) heaped in front, the middle left clear for the jar:
//   NODE_PATH=<a folder with playwright> node tools/chest/vault-room.mjs jar  -> tools/chest/vault/jar.webp and
//                                                   jar-spots.json (its twinkles; spots.js is left as it is)
// The royal treasury (`coins`, 2026-12-27): the same for the coin packs -> coins.webp, coins-spots.json (Unity: Resources/Chests/
// vault/coins.jpg, the webp as a JPEG at quality 86, and coins-spots.json).
// `coins-vault`: the same room for the Gold Vault pack, whose vault in the wall is the one opened (the user, 2026-12-27: "I want the
// already vault inside the gold room to be the one to open"): lower, clear of the HP bar, its hole lit and empty; its ring, door and
// gold are the engine's, in the same place (chest-coins.js vault(): VAULT below).
import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';

const require = createRequire(import.meta.url);
const { chromium } = require('playwright');
const HERE = path.dirname(fileURLToPath(import.meta.url));
const OUT = path.join(HERE, 'vault');
const ART = path.join(HERE, '..', '..', 'assets', 'squad');
// the chest page's groups (host.html GROUPS); one group as the argument draws only that one
const GROUP_KEYS = ['snack', 'fruit', 'ocean', 'pet', 'forest', 'sky', 'dream', 'bakery', 'heroes', 'elemental', 'spooky'];
const ONLY = process.argv[2] || null;
const dataUri = (f) => `data:image/${f.endsWith('.png') ? 'png' : 'webp'};base64,${fs.readFileSync(f).toString('base64')}`;
// the app's currency (src/squad/currencyArt.js): 160 x 160 each
const COINS = ['mittens', 'pip', 'bao', 'dunkie', 'boo', 'jelli'].map((k) => dataUri(path.join(ART, 'currency', `coin-${k}.png`)));
const GEMS = ['mittens', 'jelli', 'twinkle', 'pip', 'boo', 'jinni'].map((k) => dataUri(path.join(ART, 'currency', `gem-${k}.png`)));

// The viewBox (sliced to the screen from the bottom middle, so it fills any landscape phone). Where the page puts
// things, in these units (1 unit is about 0.84 dp on the A15): the chest stands at x 500 on the rug's middle (y 402);
// the HUD covers the top middle down to ~y 120; the hint sits at the bottom middle.
const W = 1000, H = 460;
const BEAM = 20; // the ceiling beam's underside
const WAIN = 262; // the wainscot's top
const FLOOR = 334; // where the wall meets the floor
const DX = 500, DY = 212, DR = 128; // the vault door's middle and outer radius
const RUG = { x: 500, y: 404, rx: 292, ry: 46 };
const OL = '#5b3418'; // the app's brown outline

let seed = 11;
const rnd = () => ((seed = (seed * 9301 + 49297) % 233280) / 233280);
const r1 = (x) => Math.round(x * 10) / 10;
const pick = (a) => a[Math.floor(rnd() * a.length)];

// ---- the wall: honey planks ----
let wall = `<rect x="-200" y="0" width="${W + 400}" height="${FLOOR}" fill="#d49a5c"/>`;
const PLANK = 46;
for (let x = -46; x < W + 46; x += PLANK) {
  const c = pick(['#d99c5c', '#cf9050', '#dfa766', '#c98a4c', '#d6995a']);
  wall += `<rect x="${x}" y="${BEAM}" width="${PLANK}" height="${WAIN - BEAM}" fill="${c}"/>`;
  // grain: two soft wavy lines
  for (let g = 0; g < 2; g++) {
    const gx = x + 10 + rnd() * (PLANK - 20), w1 = (rnd() - 0.5) * 8;
    wall += `<path d="M${r1(gx)} ${BEAM} C${r1(gx + w1)} ${BEAM + 70} ${r1(gx - w1)} ${BEAM + 150} ${r1(gx + w1 * 0.5)} ${WAIN}" stroke="#a8692e" stroke-width="1.6" fill="none" opacity=".22"/>`;
  }
  // a knot now and then
  if (rnd() < 0.3) {
    const kx = x + 12 + rnd() * (PLANK - 24), ky = BEAM + 30 + rnd() * (WAIN - BEAM - 60);
    wall += `<ellipse cx="${r1(kx)}" cy="${r1(ky)}" rx="5" ry="8" fill="none" stroke="#a8692e" stroke-width="1.6" opacity=".35"/><ellipse cx="${r1(kx)}" cy="${r1(ky)}" rx="1.8" ry="3.2" fill="#a8692e" opacity=".35"/>`;
  }
  // a butt joint with its nails
  const jy = BEAM + 40 + rnd() * (WAIN - BEAM - 80);
  wall += `<path d="M${x + 1} ${r1(jy)} H${x + PLANK - 1}" stroke="${OL}" stroke-width="2" opacity=".55"/>`
    + `<circle cx="${x + 9}" cy="${r1(jy - 6)}" r="1.8" fill="${OL}" opacity=".7"/><circle cx="${x + PLANK - 9}" cy="${r1(jy + 6)}" r="1.8" fill="${OL}" opacity=".7"/>`;
  // the seam and a highlight on the plank's left edge
  wall += `<path d="M${x} ${BEAM} V${WAIN}" stroke="${OL}" stroke-width="2.2" opacity=".7"/><path d="M${x + 2.5} ${BEAM} V${WAIN}" stroke="#ffe3b0" stroke-width="1.4" opacity=".35"/>`;
}
// the wainscot: darker panels under a rail
wall += `<rect x="-200" y="${WAIN}" width="${W + 400}" height="${FLOOR - WAIN}" fill="#a96a36"/>`;
for (let x = -40; x < W + 40; x += 120) {
  wall += `<rect x="${x + 10}" y="${WAIN + 16}" width="100" height="${FLOOR - WAIN - 30}" rx="6" fill="#b97a42" stroke="${OL}" stroke-width="2" opacity=".95"/>`
    + `<rect x="${x + 16}" y="${WAIN + 21}" width="88" height="4" rx="2" fill="#ffe3b0" opacity=".28"/>`;
}
wall += `<rect x="-200" y="${WAIN - 9}" width="${W + 400}" height="16" fill="#8a5328" stroke="${OL}" stroke-width="2.4"/>`
  + `<rect x="-200" y="${WAIN - 7}" width="${W + 400}" height="4" fill="#d9a066" opacity=".75"/>`;
// the skirting board where the wall meets the floor
wall += `<rect x="-200" y="${FLOOR - 12}" width="${W + 400}" height="14" fill="#7a4520" stroke="${OL}" stroke-width="2.4"/>`;

// ---- the ceiling beam and the string lights ----
let beam = `<rect x="-200" y="-10" width="${W + 400}" height="${BEAM + 10}" fill="#8a5328" stroke="${OL}" stroke-width="3"/>`
  + `<rect x="-200" y="${BEAM - 7}" width="${W + 400}" height="3" fill="#c98a4c" opacity=".7"/>`;
for (let x = 30; x < W; x += 140) beam += `<circle cx="${x}" cy="${BEAM - 10}" r="3.2" fill="#e6b47c" stroke="${OL}" stroke-width="1.6"/>`;
let lights = '';
const BULBS = ['#fff1a8', '#ffd36a', '#ffb870', '#ffe08a'];
for (let x0 = -40; x0 < W + 40; x0 += 150) {
  const x1 = x0 + 150, sag = 30, y0 = BEAM + 2;
  lights += `<path d="M${x0} ${y0} Q${x0 + 75} ${y0 + sag * 2} ${x1} ${y0}" stroke="#4a2a14" stroke-width="2" fill="none"/>`;
  for (let i = 1; i < 6; i++) {
    const t = i / 6, bx = (1 - t) * (1 - t) * x0 + 2 * t * (1 - t) * (x0 + 75) + t * t * x1, by = (1 - t) * (1 - t) * y0 + 2 * t * (1 - t) * (y0 + sag * 2) + t * t * y0;
    const c = BULBS[(i + Math.round(x0 / 150)) % BULBS.length];
    lights += `<circle cx="${r1(bx)}" cy="${r1(by + 9)}" r="16" fill="url(#bulbGlow)"/>`
      + `<rect x="${r1(bx - 3)}" y="${r1(by)}" width="6" height="5" rx="1.5" fill="#6a4a2a"/>`
      + `<ellipse cx="${r1(bx)}" cy="${r1(by + 10)}" rx="5" ry="6.5" fill="${c}" stroke="#a8692e" stroke-width="1.2"/>`
      + `<ellipse cx="${r1(bx - 1.6)}" cy="${r1(by + 8)}" rx="1.6" ry="2.4" fill="#ffffff" opacity=".8"/>`;
  }
}

// ---- the vault door, standing open ----
const deg = (a) => (a * Math.PI) / 180;
const onR = (r, a) => [r1(DX + Math.cos(deg(a)) * r), r1(DY + Math.sin(deg(a)) * r)];
let door = '';
// a warm glow on the wall around it
door += `<circle cx="${DX}" cy="${DY}" r="${DR + 110}" fill="url(#doorHalo)"/>`;
// the frame: a thick brass ring set in the wall, with rivets
door += `<circle cx="${DX}" cy="${DY + 5}" r="${DR + 4}" fill="#3a1e0a" opacity=".35"/>`
  + `<circle cx="${DX}" cy="${DY}" r="${DR}" fill="url(#brass)" stroke="${OL}" stroke-width="3.2"/>`
  + `<circle cx="${DX}" cy="${DY}" r="${DR - 6}" fill="none" stroke="#fff3c4" stroke-width="2" opacity=".55"/>`;
for (let i = 0; i < 20; i++) {
  const [x, y] = onR(DR - 13, i * 18);
  door += `<circle cx="${x}" cy="${y}" r="4.6" fill="url(#rivet)" stroke="${OL}" stroke-width="1.4"/>`;
}
// the opening: deep and glowing, with the treasure inside
const IR = DR - 26;
door += `<circle cx="${DX}" cy="${DY}" r="${IR + 3}" fill="#7a4520" stroke="${OL}" stroke-width="3"/>`
  + `<circle cx="${DX}" cy="${DY}" r="${IR}" fill="url(#opening)"/>`;
// (the treasure inside is drawn with the corners' heaps, below: the app's coins)
door += `<g clip-path="url(#openClip)">@@INSIDE@@<rect x="${DX - IR}" y="${DY - IR}" width="${IR * 2}" height="34" fill="url(#openTop)"/></g>`;
// the door itself, swung open on its hinges to the right: a thick brass disc seen almost edge-on
const HX = DX + DR - 6;
door += `<rect x="${HX - 8}" y="${DY - 74}" width="22" height="26" rx="5" fill="url(#brass)" stroke="${OL}" stroke-width="2.4"/>`
  + `<rect x="${HX - 8}" y="${DY + 48}" width="22" height="26" rx="5" fill="url(#brass)" stroke="${OL}" stroke-width="2.4"/>`;
door += `<ellipse cx="${HX + 38}" cy="${DY + 2}" rx="34" ry="${DR - 4}" fill="#9a5e14" stroke="${OL}" stroke-width="3"/>`
  + `<ellipse cx="${HX + 30}" cy="${DY}" rx="34" ry="${DR - 4}" fill="url(#brassSide)" stroke="${OL}" stroke-width="3"/>`
  + `<ellipse cx="${HX + 30}" cy="${DY}" rx="25" ry="${DR - 22}" fill="none" stroke="#fff3c4" stroke-width="1.6" opacity=".5"/>`;
// its wheel, foreshortened
door += `<ellipse cx="${HX + 32}" cy="${DY}" rx="13" ry="40" fill="none" stroke="${OL}" stroke-width="7"/><ellipse cx="${HX + 32}" cy="${DY}" rx="13" ry="40" fill="none" stroke="#ffd34a" stroke-width="4"/>`;
for (const a of [0, 60, 120]) {
  const s = Math.sin(deg(a)), c = Math.cos(deg(a));
  door += `<path d="M${r1(HX + 32 - c * 12)} ${r1(DY - s * 39)} L${r1(HX + 32 + c * 12)} ${r1(DY + s * 39)}" stroke="${OL}" stroke-width="5.5" stroke-linecap="round"/><path d="M${r1(HX + 32 - c * 12)} ${r1(DY - s * 39)} L${r1(HX + 32 + c * 12)} ${r1(DY + s * 39)}" stroke="#ffd34a" stroke-width="2.6" stroke-linecap="round"/>`;
}
door += `<ellipse cx="${HX + 32}" cy="${DY}" rx="6" ry="11" fill="url(#rivet)" stroke="${OL}" stroke-width="2"/>`;

// ---- the floor: warm boards in perspective, and the rug ----
const VY = 120; // the boards' vanishing point
let floor = `<rect x="-200" y="${FLOOR}" width="${W + 400}" height="${H - FLOOR + 10}" fill="url(#floorG)"/>`;
for (let i = -18; i <= 18; i++) {
  const xt = DX + i * 46, xb = DX + i * 46 * ((H - VY) / (FLOOR - VY));
  floor += `<path d="M${xt} ${FLOOR} L${r1(xb)} ${H}" stroke="${OL}" stroke-width="2" opacity=".45"/>`;
}
for (let j = 0; j < 26; j++) {
  // a board's end joint: a short line across one board
  const i = Math.floor(rnd() * 36) - 18, t = 0.15 + rnd() * 0.8, y = FLOOR + t * (H - FLOOR), f = (y - VY) / (FLOOR - VY);
  floor += `<path d="M${r1(DX + i * 46 * f)} ${r1(y)} L${r1(DX + (i + 1) * 46 * f)} ${r1(y)}" stroke="${OL}" stroke-width="1.8" opacity=".4"/>`;
}
floor += `<rect x="-200" y="${FLOOR}" width="${W + 400}" height="18" fill="#3a1e0a" opacity=".18"/>`;
// the rug: a fringe, a gold border, berry-red velvet, a gold line inside
let rug = `<ellipse cx="${RUG.x}" cy="${RUG.y + 6}" rx="${RUG.rx + 4}" ry="${RUG.ry + 4}" fill="#3a1e0a" opacity=".28"/>`;
for (let i = 0; i < 72; i++) {
  const a = (i / 72) * Math.PI * 2, x = RUG.x + Math.cos(a) * (RUG.rx + 7), y = RUG.y + Math.sin(a) * (RUG.ry + 5);
  const x2 = RUG.x + Math.cos(a) * (RUG.rx + 15), y2 = RUG.y + Math.sin(a) * (RUG.ry + 9);
  rug += `<path d="M${r1(x)} ${r1(y)} L${r1(x2)} ${r1(y2)}" stroke="#fff1cf" stroke-width="2.6" stroke-linecap="round"/>`;
}
rug += `<ellipse cx="${RUG.x}" cy="${RUG.y}" rx="${RUG.rx + 6}" ry="${RUG.ry + 5}" fill="#f2c24a" stroke="${OL}" stroke-width="2.8"/>`
  + `<ellipse cx="${RUG.x}" cy="${RUG.y}" rx="${RUG.rx - 6}" ry="${RUG.ry - 4}" fill="url(#rugG)" stroke="#8a2034" stroke-width="2"/>`
  + `<ellipse cx="${RUG.x}" cy="${RUG.y}" rx="${RUG.rx - 26}" ry="${RUG.ry - 12}" fill="none" stroke="#ffd36a" stroke-width="2.2" stroke-dasharray="10 7" opacity=".85"/>`
  + `<ellipse cx="${RUG.x}" cy="${RUG.y - 2}" rx="${RUG.rx * 0.55}" ry="${RUG.ry * 0.42}" fill="#ffe2a0" opacity=".16"/>`;

// (The two brass wall lanterns at x 258 / 742 were taken out 2026-11-21, the user: "take out the 2 lamps and the two
// flags"; the page's banners went with them.)

// ---- the treasure: the app's coins and gems, and the group's chests ----
// Where the page's twinkles can pop (the user: "add the shiny flicker that pops on gold and gems, and on the legendary
// and rainbow chests"): coins near a heap's surface, every gem, and per group its Legendary and Rainbow chests' boxes,
// in the picture's units -> vault/spots.js (host.html). `REC` is on while the first treasure is drawn.
const SPOTS = { gold: [], gems: [], chests: {} };
let REC = false, GK = null;
const inOpening = (x, y) => (x - DX) ** 2 + (y - DY) ** 2 < (IR - 12) ** 2;
// A coin: the app's coin picture, standing (turned a little) or lying (squashed, with its gold edge under it).
function coin(x, y, size, rot, flat) {
  const k = size / 160, i = Math.floor(rnd() * COINS.length);
  if (!flat) return `<use href="#c${i}" transform="translate(${r1(x)} ${r1(y)}) rotate(${r1(rot)}) scale(${r1(k * 1000) / 1000}) translate(-80 -80)"/>`;
  const ky = k * 0.46;
  return `<ellipse cx="${r1(x)}" cy="${r1(y + size * 0.07)}" rx="${r1(size * 0.47)}" ry="${r1(size * 0.22)}" fill="#a8681a" stroke="${OL}" stroke-width="1.2"/>`
    + `<use href="#c${i}" transform="translate(${r1(x)} ${r1(y)}) rotate(${r1(rot * 0.15)}) scale(${r1(k * 1000) / 1000} ${r1(ky * 1000) / 1000}) translate(-80 -80)"/>`;
}
// A gem: one of the app's crystal gems, in a soft glow (they're pale on the gold without it), with a soft shadow
const gem = (x, y, size, rot = 0, i = Math.floor(rnd() * GEMS.length)) =>
  (REC && SPOTS.gems.push([r1(x), r1(y), r1(size)]), '')
  + `<circle cx="${r1(x)}" cy="${r1(y)}" r="${r1(size * 0.62)}" fill="url(#gemGlow)"/>`
  + `<ellipse cx="${r1(x)}" cy="${r1(y + size * 0.4)}" rx="${r1(size * 0.34)}" ry="${r1(size * 0.08)}" fill="#3a1e0a" opacity=".28"/>`
  + `<use href="#g${i}" transform="translate(${r1(x)} ${r1(y)}) rotate(${r1(rot)}) scale(${r1((size / 160) * 1000) / 1000}) translate(-80 -80)"/>`;
// A heap of coins: a gold hill (so no floor shows between the coins) covered in coins, back to front, a few gems on it
function heap(cx, y0, w, h, { n = Math.round((w * h) / 210), size = 34, gems = 0 } = {}) {
  const hw = w / 2, top = (u) => y0 - h * Math.pow(Math.max(0, 1 - u * u), 0.85);
  let g = `<path d="M${r1(cx - hw)} ${y0} C${r1(cx - hw * 0.62)} ${r1(y0 - h * 1.36)} ${r1(cx + hw * 0.62)} ${r1(y0 - h * 1.36)} ${r1(cx + hw)} ${y0} Z" fill="url(#heap)" stroke="${OL}" stroke-width="2.4"/>`;
  const items = [];
  for (let i = 0; i < n; i++) {
    const u = rnd() * 2 - 1, t = top(u * 0.97), y = t + 4 + Math.pow(rnd(), 1.4) * Math.max(0, y0 - t - 6);
    items.push({ x: cx + u * hw * 0.94, y, gem: false });
  }
  for (let i = 0; i < gems; i++) {
    const u = (rnd() * 2 - 1) * 0.75, t = top(u);
    items.push({ x: cx + u * hw, y: t + 6 + rnd() * h * 0.35, gem: true });
  }
  items.sort((a, b) => a.y - b.y);
  for (const it of items) {
    const d = Math.min(1, Math.max(0, (it.y - (y0 - h)) / h)), s = size * (0.82 + 0.3 * d);
    if (REC && !it.gem && it.y - top((it.x - cx) / hw) < (y0 - top((it.x - cx) / hw)) * 0.35 && (!heap.inside || inOpening(it.x, it.y))) SPOTS.gold.push([r1(it.x), r1(it.y), r1(s)]);
    g += it.gem ? gem(it.x, it.y - s * 0.3, s * 1.45, (rnd() - 0.5) * 34) : coin(it.x, it.y, s, (rnd() - 0.5) * 56, rnd() < 0.6);
  }
  return g;
}
// A stack of lying coins
function stack(x, y, n, size = 30) {
  let g = `<ellipse cx="${x}" cy="${y + size * 0.16}" rx="${r1(size * 0.6)}" ry="${r1(size * 0.16)}" fill="#3a1e0a" opacity=".3"/>`;
  for (let i = 0; i < n; i++) g += coin(x + (rnd() - 0.5) * 3.5, y - i * size * 0.17, size, 0, true);
  if (REC) SPOTS.gold.push([r1(x), r1(y - (n - 1) * size * 0.17), r1(size)]);
  return g;
}
// Scattered coins and gems on the floor
function scatter(x0, x1, y0, y1, n, size = 28) {
  const it = [];
  for (let i = 0; i < n; i++) it.push([x0 + rnd() * (x1 - x0), y0 + rnd() * (y1 - y0), rnd() < 0.22]);
  it.sort((a, b) => a[1] - b[1]);
  return it.map(([x, y, isGem]) => (isGem ? gem(x, y - 8, size * 1.2, (rnd() - 0.5) * 40) : coin(x, y, size * (0.85 + rnd() * 0.3), (rnd() - 0.5) * 60, rnd() < 0.7))).join('');
}
// One of the group's chests, drawn by the chest engine (CH: its picture per tier, see drawChests below): its foot's
// middle at (x, y), `w` wide (units), tilted `rot` degrees; a soft contact shadow under it, the room's warm light on it
let CH = null;
const TIERS = ['common', 'rare', 'epic', 'legendary', 'set'];
function chest(t, x, y, w, rot = 0) {
  const C = CH[t], k = w / C.cw;
  // (its box for the twinkles: the drawing is CHEST_PX wide with 16% room round it, its foot at fy)
  if (t === 'legendary' || t === 'set') (SPOTS.chests[GK] = SPOTS.chests[GK] || []).push([r1(x - w * 0.46), r1(y - (C.fy - Math.round(C.cw * 0.16)) * k * 0.94), r1(x + w * 0.46), r1(y - w * 0.06), t === 'set' ? 'rb' : 'lg']);
  return `<ellipse cx="${r1(x)}" cy="${r1(y - 2)}" rx="${r1(w * 0.58)}" ry="${r1(w * 0.1)}" fill="url(#contact)"/>`
    + `<use href="#k${t}" filter="url(#warmChest)" transform="translate(${r1(x)} ${r1(y)}) rotate(${rot}) scale(${Math.round(k * 100000) / 100000}) translate(${-C.fx} ${-C.fy})"/>`;
}
// a few gems together
function gems(x, y, n, size = 44) {
  let g = '';
  for (let i = 0; i < n; i++) g += gem(x + (i - (n - 1) / 2) * size * 0.55 + (rnd() - 0.5) * 6, y - (i % 2) * size * 0.3 + (rnd() - 0.5) * 4, size * (0.85 + rnd() * 0.3), (rnd() - 0.5) * 40);
  return g;
}
// a glass jar full of the app's gems
function jar(x, y) {
  let g = `<g transform="translate(${x} ${y})"><path d="M-26 -48 H26 V-36 Q36 -31 36 -17 V17 Q36 29 24 29 H-24 Q-36 29 -36 17 V-17 Q-36 -31 -26 -36Z" fill="#e8f6ff" opacity=".5" stroke="${OL}" stroke-width="2.8"/></g>`;
  for (let i = 0; i < 9; i++) g += `<use href="#g${i % GEMS.length}" transform="translate(${r1(x - 20 + (i % 3) * 20 + (rnd() - 0.5) * 4)} ${r1(y + 16 - Math.floor(i / 3) * 16)}) rotate(${r1((rnd() - 0.5) * 40)}) scale(0.15) translate(-80 -80)"/>`;
  g += `<g transform="translate(${x} ${y})"><rect x="-28" y="-57" width="56" height="12" rx="4" fill="#c98a4c" stroke="${OL}" stroke-width="2.4"/>`
    + `<path d="M-27 -16 V12" stroke="#ffffff" stroke-width="3.4" stroke-linecap="round" opacity=".6"/></g>`;
  return g;
}

// One corner's treasure, the left one as drawn (the right one is the same mirrored, with other chests): back to front
// so each chest stands in its heap and the next heap buries its foot. (The HUD covers the top middle, the hint the
// bottom middle from x ~296 to ~688.)
function corner(m, t) {
  const X = (x) => (m ? W - x : x), R = (r) => (m ? -r : r);
  const H_ = (cx, y0, w, h, o) => heap(X(cx), y0, w, h, o);
  let g = '';
  g += H_(64, 352, 380, 156, { gems: 10, size: 33 }); // the big heap up the corner wall
  g += chest(t[0], X(84), 304, 140, R(-4)); // half sunk in it
  g += H_(158, 330, 170, 52, { gems: 2, size: 31 }); // coins against its side
  g += chest(t[1], X(204), 334, 94, R(7)); // on the heap's shoulder
  g += H_(36, 396, 340, 96, { gems: 7 }); // the big chest's foot buried
  g += H_(196, 362, 110, 30, { size: 28, gems: 1 });
  g += chest(t[2], X(244), 404, 118, R(-3));
  g += H_(266, 414, 120, 32, { size: 28, gems: 1 }) + H_(196, 420, 110, 30, { size: 28 }); // against its foot
  g += H_(22, 490, 420, 124, { gems: 9 }); // the front heap
  g += chest(t[3], X(150), 462, 98, R(9)); // tumbled into it
  g += H_(100, 494, 190, 48, { gems: 3, size: 32 }) + H_(214, 486, 100, 28, { size: 28 }); // coins over its foot
  g += gems(X(262), 448, 3, 40) + stack(X(290), 452, 5, 27) + stack(X(232), 460, 8, 28);
  g += scatter(X(m ? 330 : 176), X(m ? 176 : 330), 424, 452, 10, 26);
  return g;
}

// The whole treasure for a group (the same heaps for every group: the random draw starts over each time)
function treasure() {
  seed = 4242;
  REC = SPOTS.gold.length === 0;
  SPOTS.chests[GK] = [];
  // the vault's opening: a bank of coins inside, gems on it (a mountain nearly to the top was tried and turned down:
  // the user, 2026-11-16, "not looking good, revert it")
  heap.inside = true;
  const inside = heap(DX, DY + IR + 6, IR * 2.3, 80, { n: 160, size: 27, gems: 5 });
  heap.inside = false;
  // heaps at the wainscot's foot beside the vault door, then the two corners
  let g = heap(322, 348, 150, 40, { size: 27, gems: 2 }) + heap(678, 348, 150, 40, { size: 27, gems: 2 });
  g += scatter(300, 360, 352, 372, 5, 24) + scatter(640, 700, 352, 372, 5, 24);
  g += corner(false, ['legendary', 'rare', 'epic', 'common']) + corner(true, ['set', 'epic', 'legendary', 'rare']);
  g += jar(724, 452);
  REC = false;
  return { inside, corners: g };
}

const svgOf = () => {
const { inside, corners } = treasure();
const chestPics = TIERS.map((t) => `<image id="k${t}" width="${CH[t].w}" height="${CH[t].h}" href="${CH[t].url}"/>`).join('');
return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${W} ${H}" preserveAspectRatio="xMidYMax slice" width="100%" height="100%">
<defs>
  ${COINS.map((u, i) => `<image id="c${i}" width="160" height="160" href="${u}"/>`).join('')}
  ${GEMS.map((u, i) => `<image id="g${i}" width="160" height="160" href="${u}"/>`).join('')}
  ${chestPics}
  <radialGradient id="contact"><stop offset="0" stop-color="#2a1204" stop-opacity=".5"/><stop offset=".6" stop-color="#2a1204" stop-opacity=".22"/><stop offset="1" stop-color="#2a1204" stop-opacity="0"/></radialGradient>
  <filter id="warmChest" color-interpolation-filters="sRGB"><feColorMatrix type="matrix" values="0.95 0.07 0 0 0.02  0.03 0.9 0.03 0 0.01  0.02 0.06 0.76 0 0  0 0 0 1 0"/></filter>
  <radialGradient id="gemGlow"><stop offset="0" stop-color="#fffbe8" stop-opacity=".85"/><stop offset=".55" stop-color="#fff2c0" stop-opacity=".45"/><stop offset="1" stop-color="#fff2c0" stop-opacity="0"/></radialGradient>
  <linearGradient id="heap" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffe07a"/><stop offset=".45" stop-color="#f2b830"/><stop offset="1" stop-color="#c98a1c"/></linearGradient>
  <linearGradient id="brass" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fff1b0"/><stop offset=".35" stop-color="#f6c64e"/><stop offset=".75" stop-color="#d99a28"/><stop offset="1" stop-color="#a8681a"/></linearGradient>
  <linearGradient id="brassSide" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#b8781e"/><stop offset=".45" stop-color="#f6c64e"/><stop offset=".7" stop-color="#ffe08a"/><stop offset="1" stop-color="#c98a24"/></linearGradient>
  <radialGradient id="rivet" cx=".35" cy=".3" r=".8"><stop offset="0" stop-color="#fff8d8"/><stop offset=".5" stop-color="#f2c24a"/><stop offset="1" stop-color="#a8681a"/></radialGradient>
  <radialGradient id="opening" cx=".5" cy=".8" r=".85"><stop offset="0" stop-color="#fff4cf"/><stop offset=".3" stop-color="#ffd27a"/><stop offset=".65" stop-color="#e09a3c"/><stop offset="1" stop-color="#9a5420"/></radialGradient>
  <linearGradient id="openTop" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#5a2a0c" stop-opacity=".45"/><stop offset="1" stop-color="#5a2a0c" stop-opacity="0"/></linearGradient>
  <clipPath id="openClip"><circle cx="${DX}" cy="${DY}" r="${IR}"/></clipPath>
  <radialGradient id="doorHalo"><stop offset=".45" stop-color="#ffe2a0" stop-opacity=".42"/><stop offset="1" stop-color="#ffe2a0" stop-opacity="0"/></radialGradient>
  <radialGradient id="bulbGlow"><stop offset="0" stop-color="#fff1b0" stop-opacity=".7"/><stop offset="1" stop-color="#ffcf6a" stop-opacity="0"/></radialGradient>
  <linearGradient id="floorG" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#c88a50"/><stop offset=".5" stop-color="#d9a066"/><stop offset="1" stop-color="#c58750"/></linearGradient>
  <radialGradient id="rugG" cx=".5" cy=".4" r=".7"><stop offset="0" stop-color="#e2566a"/><stop offset=".7" stop-color="#c23a50"/><stop offset="1" stop-color="#9e2840"/></radialGradient>
  <radialGradient id="warm" cx=".5" cy=".55" r=".6"><stop offset="0" stop-color="#fff0c8" stop-opacity=".16"/><stop offset="1" stop-color="#fff0c8" stop-opacity="0"/></radialGradient>
  <radialGradient id="vig" cx=".5" cy=".5" r=".72"><stop offset=".6" stop-color="#3a1a06" stop-opacity="0"/><stop offset="1" stop-color="#3a1a06" stop-opacity=".5"/></radialGradient>
</defs>
<rect x="-200" y="-100" width="${W + 400}" height="${H + 200}" fill="#c88a50"/>
${wall}${door.replace('@@INSIDE@@', inside)}${floor}${rug}${beam}${lights}${corners}
<rect x="-200" y="-100" width="${W + 400}" height="${H + 200}" fill="url(#warm)"/>
<rect x="-200" y="-100" width="${W + 400}" height="${H + 200}" fill="url(#vig)"/>
</svg>`;
};

// The chest engine (the design's chest-models.js + chest-<group>.js), in a page of its own: each tier drawn at rest,
// CHEST_PX wide, with no glow or shadow, its foot's middle at (fx, fy) in the picture
// (2026-12-28: the engine as the app has it; tools/design-v6 is no longer in the repo)
const DESIGN = path.join(HERE, '..', '..', 'android', 'app', 'src', 'main', 'assets', 'chest');
const CHEST_PX = 660; // (the biggest chest is ~140 units = ~330 px on the A15: drawn at twice that)
const ENGINE = ['chest-models.js', 'chest-fruit.js', 'chest-ocean.js', 'chest-pet.js', 'chest-kit.js', 'chest-forest.js', 'chest-sky.js', 'chest-dream.js', 'chest-bakery.js', 'chest-heroes.js', 'chest-elemental.js', 'chest-spooky.js'];
async function drawChests(pg, gk) {
  return pg.evaluate(({ gk, px, tiers }) => {
    const CM = window.ChestModels, IDW = (x, y, o) => { o[0] = x; o[1] = y; }, out = {};
    tiers.forEach((t, ti) => {
      const m = CM.model(gk, ti), bb = m.bb, s = px / (bb.x1 - bb.x0), pad = Math.round(px * 0.16);
      const cv = document.createElement('canvas');
      cv.width = Math.ceil(px + pad * 2); cv.height = Math.ceil((6 - bb.y0) * s + pad * 2);
      const c = cv.getContext('2d');
      c.translate(pad - bb.x0 * s, pad - bb.y0 * s); c.scale(s, s);
      for (const p of m.parts) CM._drawPart(c, p, IDW, 0, 0);
      out[t] = { url: cv.toDataURL('image/png'), w: cv.width, h: cv.height, cw: px, fx: Math.round(pad + px / 2), fy: Math.round(pad + (4 - bb.y0) * s) };
    });
    return out;
  }, { gk, px: CHEST_PX, tiers: TIERS });
}

// ---- the crystal cave (`jar`) ----
const SHOP_GEM = Array.from({ length: 8 }, (_, i) => dataUri(path.join(HERE, '..', '..', 'unity', 'Assets', 'Resources', 'Shop', 'img', `gem-${i}.png`)));
const GOL = '#45189a'; // the Shop jar's purple outline
// A crystal gem: one of the Shop's, in a soft white glow, a soft shadow under it
const jgem = (x, y, size, rot = 0, i = Math.floor(rnd() * SHOP_GEM.length)) =>
  (REC && SPOTS.gems.push([r1(x), r1(y), r1(size)]), '')
  + `<circle cx="${r1(x)}" cy="${r1(y)}" r="${r1(size * 0.58)}" fill="url(#jgGlow)"/>`
  + `<ellipse cx="${r1(x)}" cy="${r1(y + size * 0.42)}" rx="${r1(size * 0.3)}" ry="${r1(size * 0.07)}" fill="#2a0e4a" opacity=".25"/>`
  + `<use href="#j${i}" transform="translate(${r1(x)} ${r1(y)}) rotate(${r1(rot)}) scale(${r1((size / 160) * 1000) / 1000}) translate(-80 -80)"/>`;
// A crystal chip between the gems: a small lilac diamond with a light facet
const chip = (x, y, s, rot) => `<g transform="translate(${r1(x)} ${r1(y)}) rotate(${r1(rot)})"><path d="M0 ${r1(-s)} L${r1(s * 0.6)} 0 L0 ${r1(s * 0.7)} L${r1(-s * 0.6)} 0Z" fill="${pick(['#d9c2ff', '#bfa0ff', '#e6f3ff', '#f3c8ff'])}" stroke="${GOL}" stroke-width="1.2"/><path d="M0 ${r1(-s)} L${r1(s * 0.6)} 0 L0 0Z" fill="#ffffff" opacity=".55"/></g>`;
// A heap of gems: a lilac crystal hill covered in chips, then gems, back to front (`inside`: the vault's opening,
// twinkles only for those in it)
function gemHeap(cx, y0, w, h, { n = Math.round((w * h) / 640), size = 42, inside = false } = {}) {
  const hw = w / 2, top = (u) => y0 - h * Math.pow(Math.max(0, 1 - u * u), 0.85);
  let g = `<path d="M${r1(cx - hw)} ${y0} C${r1(cx - hw * 0.62)} ${r1(y0 - h * 1.36)} ${r1(cx + hw * 0.62)} ${r1(y0 - h * 1.36)} ${r1(cx + hw)} ${y0} Z" fill="url(#gheap)" stroke="${GOL}" stroke-width="2.4"/>`;
  const at = () => { const u = rnd() * 2 - 1, t = top(u * 0.95); return [cx + u * hw * 0.92, t + 5 + Math.pow(rnd(), 1.4) * Math.max(0, y0 - t - 8)]; };
  for (let i = 0; i < n * 1.3; i++) { const [x, y] = at(); g += chip(x, y, 4 + rnd() * 5, (rnd() - 0.5) * 60); }
  const items = [];
  for (let i = 0; i < n; i++) items.push(at());
  items.sort((a, b) => a[1] - b[1]);
  for (const [x, y] of items) {
    const d = Math.min(1, Math.max(0, (y - (y0 - h)) / h)), s = size * (0.8 + 0.32 * d), rec = REC;
    if (inside && !inOpening(x, y)) REC = false;
    g += jgem(x, y - s * 0.22, s, (rnd() - 0.5) * 40);
    REC = rec;
  }
  return g;
}
// Gems scattered on the floor
function gemScatter(x0, x1, y0, y1, n, size = 34) {
  const it = [];
  for (let i = 0; i < n; i++) it.push([x0 + rnd() * (x1 - x0), y0 + rnd() * (y1 - y0)]);
  it.sort((a, b) => a[1] - b[1]);
  return it.map(([x, y]) => jgem(x, y - 8, size * (0.85 + rnd() * 0.3), (rnd() - 0.5) * 40)).join('');
}
// ---- the crystal cave: layers of rock and crystals round a glowing opening, gems heaped in the front
let gid = 0, DEFS = '';
const lin = (st, v = 1) => { const id = 'q' + gid++; DEFS += `<linearGradient id="${id}" x1="0" y1="0" x2="${v ? 0 : 1}" y2="${v ? 1 : 0}">${st.map(([o, c, a]) => `<stop offset="${o}" stop-color="${c}"${a == null ? '' : ` stop-opacity="${a}"`}/>`).join('')}</linearGradient>`; return `url(#${id})`; };
const rad = (x, y, q, c, a) => { const id = 'q' + gid++; DEFS += `<radialGradient id="${id}"><stop stop-color="${c}" stop-opacity="${a}"/><stop offset=".5" stop-color="${c}" stop-opacity="${a * 0.45}"/><stop offset="1" stop-color="${c}" stop-opacity="0"/></radialGradient>`; return `<circle cx="${x}" cy="${y}" r="${q}" fill="url(#${id})"/>`; };
const rr = (a, b) => a + rnd() * (b - a);
const CC = [500, 218];
// one crystal: its base's middle at (x, y), `rot` 0 = up; four faces, a lit edge, a glint
const GR = {};
const face = (pal) => { const k = pal.join(); return GR[k] ??= { l: lin([[0, '#ffffff'], [0.35, pal[0]], [1, pal[1]]]), m: lin([[0, pal[0]], [0.45, pal[1]], [1, pal[2]]]), d: lin([[0, pal[1]], [0.55, pal[2]], [1, pal[3]]]) }; };
function xtal(x, y, w, h, rot, pal, ol, lw, spot = 0) {
  const t = w / 2, T = -h, sh = Math.min(h * 0.3, w * 1.15), S = T + sh, f = face(pal), n = (v) => r1(v);
  if (spot) { const a = deg(rot), L = h * 0.78; SPOTS[spot === 2 ? 'gold' : 'gems'].push([r1(x + Math.sin(a) * L), r1(y - Math.cos(a) * L), r1(Math.min(44, w * 1.5))]); }
  return `<g transform="translate(${n(x)} ${n(y)}) rotate(${n(rot)})"><path d="M${n(-t)} 0V${n(S)}L${n(-w * 0.08)} ${n(T)}L${n(t)} ${n(S + h * 0.05)}V0Z" fill="${f.m}" stroke="${ol}" stroke-width="${lw * 2}" stroke-linejoin="round"/>`
    + `<path d="M${n(-t)} 0V${n(S)}L${n(-w * 0.08)} ${n(T)}L${n(-w * 0.2)} ${n(S + h * 0.06)}V0Z" fill="${f.l}"/><path d="M${n(w * 0.24)} ${n(S + h * 0.08)}L${n(-w * 0.08)} ${n(T)}L${n(t)} ${n(S + h * 0.05)}V0H${n(w * 0.24)}Z" fill="${f.d}"/>`
    + `<path d="M${n(-w * 0.2)} 0V${n(S + h * 0.06)}L${n(-w * 0.08)} ${n(T)}M${n(-w * 0.2)} ${n(S + h * 0.06)}L${n(w * 0.24)} ${n(S + h * 0.08)}L${n(t)} ${n(S + h * 0.05)}" fill="none" stroke="#fff" stroke-width="${n(lw * 0.7)}" opacity=".75"/>`
    + `<path d="M${n(-w * 0.35)} ${n(S + h * 0.14)}V${n(S + h * 0.42)}" stroke="#fff" stroke-width="${n(Math.max(1, w * 0.1))}" stroke-linecap="round" opacity=".95"/></g>`;
}
const FAR = [['#fff4ff', '#f2c4ff', '#cf96fa', '#b070ee'], ['#f2fcff', '#bfe9ff', '#96bcfa', '#8a8cf0'], ['#fff2fb', '#ffc4ea', '#e898f2', '#b87af0']];
const MID = [['#f8e2ff', '#cf8aff', '#8a3ae8', '#5418b0'], ['#ffe2f6', '#ff86da', '#c838ba', '#6a1690'], ['#e2fbff', '#70dcff', '#3a8ce8', '#2c3cb8']];
const NEAR = [['#f0d6ff', '#b05cff', '#5e18cc', '#2a0a78'], ['#ffd6f0', '#ff54c4', '#aa1698', '#4a0a6a'], ['#d2f8ff', '#38ccff', '#1668d0', '#141a7a']];
const AMB = ['#fff6cc', '#ffce50', '#e87c1a', '#8a3a10'];
// a layer: a wall of faceted rock with a hole in it, crystals in clumps growing out of the hole's rim to the light
function layer(rx, ry, clumps, w, h, rock, edge, pals, ol, lw, o = {}) {
  const N = 26, ph = rnd() * 6, at = (k, q0) => { const a = (k / N) * Math.PI * 2, q = q0 * (1 + 0.06 * Math.sin(a * 5 + ph) + 0.05 * Math.sin(a * 9 + ph * 2) + (k % 2 ? 0.05 : -0.03)); return [CC[0] + rx * q * Math.cos(a), CC[1] + ry * q * Math.sin(a)]; };
  const ring = (q) => Array.from({ length: N }, (_, k) => at(k, q)), A = ring(1), B = ring(1.22), C = ring(1.6), D = ring(3.2), pt = (a) => a.map(r1).join(' '), p = 'M' + A.map(pt).join('L') + 'Z';
  const list = [];
  for (let k = 0; k < clumps; k++) {
    const a0 = ((k + 0.5 + rr(-0.22, 0.22)) / clumps) * Math.PI * 2 - Math.PI / 2;
    if (Math.sin(a0) > (o.open ?? 0.75)) continue;
    const top = -Math.sin(a0), pal = o.amber && k % o.amber === 1 ? AMB : pals[k % pals.length];
    for (const [da, q] of [[-0.2, 0.55], [0.2, 0.62], [-0.1, 0.85], [0.11, 0.78], [0, 1.15]]) {
      const a = a0 + (da * 14) / clumps * (o.spread || 1), x = CC[0] + rx * 1.14 * Math.cos(a), y = CC[1] + ry * 1.14 * Math.sin(a);
      const k2 = top > 0.8 ? (o.top ?? 0.75) : 1;
      list.push([x, y, w * (0.6 + q * 0.42), h * q * rr(0.88, 1.16) * k2 + Math.hypot(rx * Math.cos(a), ry * Math.sin(a)) * 0.14, Math.atan2(CC[0] - x, -(CC[1] - y)) * 180 / Math.PI + da * 100 + rr(-5, 5), pal]);
    }
  }
  const c = list.map(([x, y, ww, l, rot, pal]) => xtal(x, y, ww, l, rot, pal, ol, lw, o.spot && l > h * 0.8 ? (pal === AMB ? 2 : 1) : 0)).join('');
  let f = ''; const tri = (a, b, e, v) => { f += `<path d="M${pt(a)}L${pt(b)}L${pt(e)}Z" fill="${v > 0 ? edge : '#12033f'}" opacity="${r1(Math.abs(v) * 10) / 10}"/>`; };
  for (let k = 0; k < N; k++) { const m = (k + 1) % N; tri(A[k], A[m], B[k], rr(0.2, 0.42)); tri(A[m], B[m], B[k], -rr(0.05, 0.25)); tri(B[k], B[m], C[m], k % 2 ? rr(0.06, 0.2) : -rr(0.1, 0.25)); tri(B[k], C[m], C[k], -rr(0.1, 0.35)); tri(C[k], C[m], D[k], k % 2 ? rr(0.03, 0.12) : -rr(0.15, 0.35)); }
  return c + `<path fill-rule="evenodd" d="M-260 -160H1260V620H-260Z${p}" fill="${lin([[0, rock[0]], [1, rock[1]]])}"/>${f}<path d="${p}" fill="none" stroke="${edge}" stroke-width="${lw * 1.6}" stroke-linejoin="round" opacity=".9"/>`;
}
// a clump standing on the floor
function stand(x, y, k, pal, ol = '#1c0450', m = 1) {
  let g = `<ellipse cx="${x}" cy="${y}" rx="${60 * k}" ry="${11 * k}" fill="#12033f" opacity=".5"/>` + rad(x, y - 50 * k, 100 * k, pal[1], 0.4);
  for (const [dx, rot, h, w] of [[-34, -36, 62, 20], [34, 33, 72, 22], [-17, -16, 122, 30], [17, 15, 98, 26], [0, 1, 150, 34], [-28, -24, 44, 18], [36, 44, 36, 16], [8, 7, 60, 24]]) g += xtal(x + dx * k * m, y, w * k, h * k, rot * m, pal, ol, 1.5, h > 90 ? 1 : 0);
  return g;
}
const gemSvg = () => {
  seed = 90210; REC = false; let o = '';
  o += `<rect x="-260" y="-160" width="1520" height="800" fill="${lin([[0, '#a23cf0'], [1, '#6a1cd0']])}"/>` + rad(500, 218, 330, '#ff9af0', 1) + rad(500, 218, 210, '#fff2ff', 1) + rad(500, 218, 120, '#ffffff', 1);
  for (let k = 0; k < 22; k++) { const a = (k / 22) * Math.PI * 2 + 0.07, w = 0.05 + (k % 3) * 0.02; o += `<path d="M500 218L${r1(500 + 700 * Math.cos(a - w))} ${r1(218 + 700 * Math.sin(a - w))}L${r1(500 + 700 * Math.cos(a + w))} ${r1(218 + 700 * Math.sin(a + w))}Z" fill="#fff" opacity=".22"/>`; }
  o += layer(150, 104, 13, 13, 44, ['#b66af6', '#9246ec'], '#ffe6ff', FAR, '#8a48e0', 0.9, { open: 0.95 });
  o += rad(500, 218, 200, '#fff0ff', 0.5);
  o += layer(240, 152, 12, 20, 66, ['#9444ee', '#7a2ae0'], '#ffb0ff', MID, '#4a10a0', 1.1, { open: 0.8, spot: 1 });
  o += rad(500, 226, 300, '#ff7af0', 0.22);
  SPOTS.gems = []; SPOTS.gold = [];
  o += layer(352, 216, 11, 30, 92, ['#5a1cc0', '#3e0e9c'], '#d884ff', NEAR, '#1c0450', 1.5, { open: 0.45, spot: 1, amber: 5, top: 0.62 });
  // the floor: cave rock in facets lit from the opening, then the beds of gems
  const fy = 336;
  o += `<path d="M-260 ${fy + 18}L120 ${fy + 4}L300 ${fy - 6}H700L880 ${fy + 4}L1260 ${fy + 18}V640H-260Z" fill="${lin([[0, '#a45cf4'], [0.35, '#6a28d0'], [1, '#28086e']])}" stroke="#e6a8ff" stroke-width="2.4"/>`;
  for (let i = 0; i < 46; i++) { const x = rr(-40, 1040), y = fy + 14 + rnd() * 120, w = rr(26, 70) * (0.5 + (y - fy) / 130), h = w * 0.2; o += `<path d="M${r1(x - w)} ${r1(y)}L${r1(x - w * 0.2)} ${r1(y - h)}L${r1(x + w)} ${r1(y - h * 0.2)}L${r1(x + w * 0.3)} ${r1(y + h)}Z" fill="${i % 2 ? '#e2a6ff' : '#1c0450'}" opacity="${i % 2 ? 0.2 : 0.24}"/>`; }
  o += rad(500, 360, 260, '#ffd8ff', 0.6);
  REC = true;
  o += gemHeap(300, 356, 230, 40, { size: 28, n: 40 }) + gemHeap(700, 356, 230, 40, { size: 28, n: 40 });
  o += stand(238, 356, 0.72, MID[1], '#3c0c80') + stand(762, 356, 0.72, MID[2], '#3c0c80', -1);
  // the jar's place: a cut slab of amethyst
  REC = false;
  const P = (rx, ry, y) => Array.from({ length: 14 }, (_, i) => { const a = ((i + 0.5) / 14) * Math.PI * 2; return [500 + rx * Math.cos(a), y + ry * Math.sin(a)]; }), pth = (p) => 'M' + p.map((q) => q.map(r1).join(' ')).join('L') + 'Z';
  const U = P(262, 38, 398), V = P(268, 40, 416), I = P(222, 29, 397);
  o += `<ellipse cx="500" cy="424" rx="310" ry="42" fill="#12033f" opacity=".5"/>`;
  for (let i = 0; i < 14; i++) { const j = (i + 1) % 14; if (U[i][1] < 396 && U[j][1] < 396) continue; o += `<path d="M${U[i].map(r1).join(' ')}L${U[j].map(r1).join(' ')}L${V[j].map(r1).join(' ')}L${V[i].map(r1).join(' ')}Z" fill="${['#8a3af0', '#5a18c0', '#a65cff', '#6a22d6'][i % 4]}" stroke="#1c0450" stroke-width="2.4" stroke-linejoin="round"/>`; }
  o += `<path d="${pth(U)}" fill="${lin([[0, '#f6d8ff'], [0.5, '#c88aff'], [1, '#9a4af6']])}" stroke="#1c0450" stroke-width="2.8" stroke-linejoin="round"/>`;
  for (let i = 0; i < 14; i++) { const j = (i + 1) % 14; o += `<path d="M${U[i].map(r1).join(' ')}L${U[j].map(r1).join(' ')}L${I[j].map(r1).join(' ')}L${I[i].map(r1).join(' ')}Z" fill="${i % 2 ? '#ffffff' : '#7a2ae0'}" opacity="${i % 2 ? 0.45 : 0.3}"/>`; }
  o += `<path d="${pth(I)}" fill="none" stroke="#fff" stroke-width="2" opacity=".85"/>` + `<ellipse cx="500" cy="392" rx="170" ry="15" fill="#fff" opacity=".35"/><path d="M330 404L372 378M348 410L398 377M640 414L690 384" stroke="#fff" stroke-width="5" stroke-linecap="round" opacity=".5"/>`;
  // the corners: ledges of gems with great crystals between them, one before another
  REC = true;
  const corner = (m, A, B, C) => { const X = (x) => (m ? 1000 - x : x), q = m ? -1 : 1; return stand(X(66), 330, 1.5, A, '#1c0450', q) + gemHeap(X(80), 366, 380, 84, { size: 38, n: 84 }) + stand(X(196), 382, 0.86, B, '#1c0450', q) + gemHeap(X(40), 420, 400, 78, { size: 42, n: 74 }) + gemHeap(X(196), 424, 190, 38, { size: 36, n: 24 }) + stand(X(20), 440, 1.0, C, '#1c0450', q) + gemHeap(X(40), 492, 480, 92, { size: 46, n: 92 }) + gemHeap(X(250), 486, 170, 40, { size: 38, n: 22 }) + gemScatter(X(m ? 372 : 270), X(m ? 270 : 372), 436, 456, 5, 32); };
  o += corner(false, NEAR[0], AMB, NEAR[2]) + corner(true, NEAR[1], NEAR[2], NEAR[0]);
  REC = false;
  // nearest of all: dark crystals hanging in from the top corners, out of the light
  for (const [x, y, w, h, rot, p] of [[60, -14, 44, 150, 170, 0], [116, -14, 34, 108, 184, 2], [10, -14, 40, 118, 156, 1], [164, -14, 24, 66, 192, 0], [940, -14, 44, 150, 190, 1], [884, -14, 34, 104, 176, 0], [990, -14, 40, 122, 204, 2], [836, -14, 24, 64, 168, 1]]) o += xtal(x, y, w, h, rot, NEAR[p], '#1c0450', 1.8, 1);
  for (let i = 0; i < 60; i++) o += `<circle cx="${r1(rr(60, 940))}" cy="${r1(rr(60, 390))}" r="${r1(rr(0.8, 2.6))}" fill="#fff" opacity="${r1(rr(0.4, 0.95) * 10) / 10}"/>`;
  // (nothing twinkles off the picture)
  for (const k of ['gems', 'gold']) SPOTS[k] = SPOTS[k].filter(([x, y]) => x > 20 && x < 980 && y > 10 && y < 446);
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${W} ${H}" preserveAspectRatio="xMidYMax slice" width="100%" height="100%"><defs>${SHOP_GEM.map((u, i) => `<image id="j${i}" width="160" height="160" href="${u}"/>`).join('')}
  <radialGradient id="jgGlow"><stop offset="0" stop-color="#ffffff" stop-opacity=".45"/><stop offset=".55" stop-color="#f1e6ff" stop-opacity=".18"/><stop offset="1" stop-color="#f1e6ff" stop-opacity="0"/></radialGradient>
  <linearGradient id="gheap" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#b48af4"/><stop offset=".45" stop-color="#7d4ad8"/><stop offset="1" stop-color="#4f22a6"/></linearGradient>
  <radialGradient id="vig" cx=".5" cy=".5" r=".72"><stop offset=".6" stop-color="#1c0450" stop-opacity="0"/><stop offset="1" stop-color="#1c0450" stop-opacity=".5"/></radialGradient>${DEFS}</defs>${o}
  <rect x="-260" y="-160" width="1520" height="800" fill="url(#vig)"/></svg>`;
};
// ---- the royal treasury (`coins`, 2026-12-27, the user: "they also need gold vault or something"): inside a great gold vault, for the
// coin packs. Its door shut behind, walls of gold safe boxes at the sides, coins heaped to both, a red carpet to the dais in
// the middle (the thing to smash stands there: wine red behind it, so gold shows)
const SHOP_COIN = Array.from({ length: 6 }, (_, i) => dataUri(path.join(HERE, '..', '..', 'unity', 'Assets', 'Resources', 'Shop', 'img', `coin-${i}.png`)));
const COL = '#4a1f02';
const gcoin = (x, y, size, rot = 0, sq = 1) => (REC && SPOTS.gold.push([r1(x), r1(y), r1(size)]), '')
  + `<ellipse cx="${r1(x)}" cy="${r1(y + size * 0.4)}" rx="${r1(size * 0.42)}" ry="${r1(size * 0.12)}" fill="#4a1204" opacity=".5"/><use href="#c${Math.floor(rnd() * 6)}" transform="translate(${r1(x)} ${r1(y)}) scale(1 ${sq}) rotate(${r1(rot)}) scale(${r1((size / 160) * 1000) / 1000}) translate(-80 -80)"/>`;
function coinHill(cx, y0, w, h, size) {
  const hw = w / 2, top = (u) => y0 - h * Math.pow(Math.max(0, 1 - u * u), 0.85); let g = `<path d="M${r1(cx - hw)} ${y0} C${r1(cx - hw * 0.62)} ${r1(y0 - h * 1.3)} ${r1(cx + hw * 0.62)} ${r1(y0 - h * 1.3)} ${r1(cx + hw)} ${y0} Z" fill="#a85c04" stroke="${COL}" stroke-width="2.4"/>`;
  // in rows from the back, each half behind the next
  for (let y = y0 - h; y < y0 + size * 0.2; y += size * 0.4) for (let x = cx - hw + rnd() * size * 0.5; x < cx + hw; x += size * 0.66) {
    const u = (x - cx) / hw, X = x + rr(-3, 3), Y = y + rr(-3, 3); if (Math.abs(u) > 0.98 || Y < top(u) - 2) continue;
    const rec = REC; REC = rec && rnd() < 0.4; g += gcoin(X, Y, size * rr(0.92, 1.08), rr(-22, 22), 0.94); REC = rec;
  }
  return g;
}
// a tower of coins lying flat, n high
const tower = (x, y, r, n) => { let g = `<ellipse cx="${x}" cy="${y + 3}" rx="${r * 1.25}" ry="${r * 0.42}" fill="#3a0a04" opacity=".5"/>`; for (let i = 0; i < n; i++) { const X = r1(x + Math.sin(i * 1.7) * r * 0.07), Y = r1(y - i * r * 0.34); g += `<path d="M${X - r} ${Y}V${r1(Y - r * 0.3)}H${X + r}V${Y}A${r} ${r1(r * 0.34)} 0 0 1 ${X - r} ${Y}Z" fill="url(#cEdge)" stroke="${COL}" stroke-width="1.5"/><ellipse cx="${X}" cy="${r1(Y - r * 0.3)}" rx="${r}" ry="${r1(r * 0.34)}" fill="url(#cTop)" stroke="${COL}" stroke-width="1.5"/>`; } const T = y - (n - 1) * r * 0.34 - r * 0.3; if (REC) SPOTS.gold.push([r1(x), r1(T), r1(r * 1.3)]); return g + `<ellipse cx="${x}" cy="${r1(T)}" rx="${r1(r * 0.68)}" ry="${r1(r * 0.21)}" fill="none" stroke="#b06a08" stroke-width="1.4"/><path d="M${r1(x - r * 0.7)} ${r1(T - r * 0.06)}Q${r1(x - r * 0.4)} ${r1(T - r * 0.26)} ${x} ${r1(T - r * 0.26)}" stroke="#fff" stroke-width="2" fill="none" stroke-linecap="round" opacity=".9"/>`; };
// a pile of gold bars: rows of n, n - 1 …
const bars = (x, y, w, n) => { const h = w * 0.36, d = w * 0.16; let g = ''; for (let r = 0; r < n; r++) for (let i = 0; i < n - r; i++) { const X = x + (i - (n - r - 1) / 2) * w * 1.04, Y = y - r * h * 1.02, P = (...a) => a.map(([p, q]) => r1(X + p) + ' ' + r1(Y + q)).join('L'); g += `<path d="M${P([-w / 2, 0], [w / 2, 0], [w * 0.4, -h], [-w * 0.4, -h])}Z" fill="url(#cBar)" stroke="${COL}" stroke-width="2" stroke-linejoin="round"/><path d="M${P([-w * 0.4, -h], [w * 0.4, -h], [w * 0.34, -h - d], [-w * 0.34, -h - d])}Z" fill="#fff3a8" stroke="${COL}" stroke-width="2" stroke-linejoin="round"/><path d="M${P([-w * 0.24, -h * 0.28], [w * 0.24, -h * 0.28], [w * 0.2, -h * 0.72], [-w * 0.2, -h * 0.72])}Z" fill="none" stroke="#b06a08" stroke-width="1.6" stroke-linejoin="round"/>`; if (REC && r === n - 1 - Math.min(i, 1)) SPOTS.gold.push([r1(X - w * 0.3), r1(Y - h), r1(w * 0.5)]); } return g; };
const VAULT = { y: 214, k: 0.861, fy: 344, dais: 5 }; // (chest-coins.js vault() and ChestDoor.cs ROOM_*: the same numbers)
const coinSvg = (open = false) => {
  seed = 61225; REC = false; SPOTS.gems = []; SPOTS.gold = []; let o = '';
  const CX = 500, CY = open ? VAULT.y : 176, dy = open ? VAULT.dais : 0, G = lin([[0, '#fff3a8'], [0.4, '#ffcb2e'], [0.75, '#d8860a'], [1, '#8a4a04']]), Gx = lin([[0, '#a85c04'], [0.25, '#ffe27a'], [0.5, '#ffc42a'], [1, '#8a4a04']], 0), fy = open ? VAULT.fy : 322;
  o += `<rect x="-260" y="-160" width="1520" height="800" fill="${lin([[0, '#5a0420'], [0.5, '#a01232'], [1, '#6a0624']])}"/>`;
  // the back wall: wine red damask, paws in rows, lit from the middle
  for (let r = 0; r < 9; r++) for (let c = 0; c < 17; c++) { const x = 180 + c * 40 + (r % 2) * 20, y = -10 + r * 40; o += `<g transform="translate(${x} ${y}) scale(.95)" fill="#ff7a6a" opacity=".2"><ellipse cy="3" rx="5" ry="4"/><circle cx="-5.4" cy="-2.400" r="2"/><circle cx="-2" cy="-5" r="2.200"/><circle cx="2" cy="-5" r="2.200"/><circle cx="5.400" cy="-2.400" r="2"/></g>`; }
  o += rad(CX, CY, 330, '#ffb04a', 0.75);
  // the vault's door, shut: a gold ring with its bolts home, a deep red face, the gears of its lock
  const ring = (q, f, w) => `<circle cx="${CX}" cy="${CY}" r="${q}" fill="${f}" stroke="${COL}" stroke-width="${w}"/>`, P = (a, q) => `${r1(CX + q * Math.cos(a))} ${r1(CY + q * Math.sin(a))}`;
  if (open) o += `<g transform="translate(${CX} ${CY}) scale(${VAULT.k}) translate(${-CX} ${-CY})">`;
  for (let i = 0; i < 12; i++) { const a = (i / 12) * 360; o += `<g transform="rotate(${a} ${CX} ${CY})"><rect x="${CX - 13}" y="${CY - 204}" width="26" height="42" rx="5" fill="${Gx}" stroke="${COL}" stroke-width="2.4"/><path d="M${CX - 6} ${CY - 197}V${CY - 180}" stroke="#fff" stroke-width="3" stroke-linecap="round" opacity=".8"/></g>`; }
  if (open) {
    // (the light left in it once the gold is out)
    o += ring(152, '#ffc62a', 3) + rad(CX, CY, 152, '#fffbe0', 1) + rad(CX, CY, 110, '#ffffff', 0.9);
    for (let i = 0; i < 16; i++) { const a = (i / 16) * 6.2832; o += `<path d="M${CX} ${CY}L${P(a - 0.09, 150)}L${P(a + 0.09, 150)}Z" fill="#fffbe0" opacity=".55"/>`; }
    o += '</g>';
  } else {
  o += ring(180, G, 3.4) + `<path d="M${P(3.3, 172)}A172 172 0 0 1 ${P(4.6, 172)}" fill="none" stroke="#fff" stroke-width="4" stroke-linecap="round" opacity=".85"/>` + ring(156, lin([[0, '#8a4a04'], [1, '#ffd23a']]), 2.6) + ring(149, lin([[0, '#c81c3c'], [1, '#6a0422']]), 2.6);
  for (let i = 0; i < 24; i++) { const a = (i / 24) * 6.2832 + 0.13; o += `<circle cx="${r1(CX + 168 * Math.cos(a))}" cy="${r1(CY + 168 * Math.sin(a))}" r="4.600" fill="#fffbe0" stroke="${COL}" stroke-width="1.8"/>`; }
  for (let i = 0; i < 6; i++) { const a = (i / 6) * 6.2832 + 0.5236; o += `<path d="M${P(a, 40)}L${P(a, 146)}" stroke="${COL}" stroke-width="19"/><path d="M${P(a, 40)}L${P(a, 146)}" stroke="#e0a02a" stroke-width="13"/><path d="M${P(a - 0.03, 60)}L${P(a - 0.03, 144)}" stroke="#ffe89a" stroke-width="3"/>`; }
  o += ring(66, G, 3) + ring(50, lin([[0, '#c81c3c'], [1, '#6a0422']]), 2.4) + rad(CX, CY + 20, 190, '#ffcf6a', 0.55);
  }
  // the cornice, a lamp's light down from it
  o += `<rect x="-260" y="-160" width="1520" height="176" fill="${G}" stroke="${COL}" stroke-width="3"/><path d="M-260 6H1260" stroke="#fff6c0" stroke-width="3" opacity=".7"/>`;
  // the side walls: safe boxes in gold, running back to the door (perspective: each column nearer is bigger)
  const wall = (m) => { const X = (x) => (m ? 1000 - x : x); let g = `<path d="M${X(-260)} -160H${X(236)}V${fy}L${X(-260)} 560Z" fill="#6a2a04"/>`;
    const xs = [236, 190, 136, 72, -4, -96, -210], yT = (x) => 26 - (236 - x) * 0.16, yB = (x) => fy - 4 + (236 - x) * 0.44;
    for (let c = 0; c < 6; c++) for (let r = 0; r < 5; r++) {
      const a = xs[c] - 2, b = xs[c + 1] + 2, y = (x, k) => yT(x) + (yB(x) - yT(x)) * (k / 5), q = 2.2, pts = [[a, y(a, r) + q], [b, y(b, r) + q], [b, y(b, r + 1) - q], [a, y(a, r + 1) - q]];
      const mx = (a + b) / 2, my = (pts[0][1] + pts[1][1] + pts[2][1] + pts[3][1]) / 4, s = (a - b) / 62, red = (c * 3 + r * 2) % 7 === 0;
      g += `<path d="M${pts.map(([x, v]) => r1(X(x)) + ' ' + r1(v)).join('L')}Z" fill="${red ? 'url(#cRed)' : 'url(#cBox' + ((c + r) % 3) + ')'}" stroke="${COL}" stroke-width="2.400" stroke-linejoin="round"/><path d="M${r1(X(b + 6))} ${r1(y(b, r + 1) - 10)}L${r1(X(b + 6))} ${r1(y(b, r) + 8)}L${r1(X(a - 6))} ${r1(y(a, r) + 8)}" fill="none" stroke="#fff6c0" stroke-width="2.400" stroke-linejoin="round" stroke-linecap="round" opacity=".85"/>`;
      g += `<ellipse cx="${r1(X(mx))}" cy="${r1(my)}" rx="${r1(10 * s)}" ry="${r1(13 * s)}" fill="${red ? '#ffd23a' : '#c81c3c'}" stroke="${COL}" stroke-width="2"/><path d="M${r1(X(mx))} ${r1(my - 5 * s)}V${r1(my + 6 * s)}" stroke="${red ? COL : '#ffe89a'}" stroke-width="${r1(3.4 * s)}" stroke-linecap="round"/>`;
    }
    // the pillar where it meets the back
    return g + `<rect x="${m ? 1000 - 262 : 232}" y="16" width="30" height="${fy - 12}" fill="${Gx}" stroke="${COL}" stroke-width="2.600"/><rect x="${m ? 1000 - 268 : 226}" y="14" width="42" height="17" rx="4" fill="${G}" stroke="${COL}" stroke-width="2.400"/><rect x="${m ? 1000 - 268 : 226}" y="${fy - 14}" width="42" height="18" rx="4" fill="${G}" stroke="${COL}" stroke-width="2.400"/>`; };
  o += wall(false) + wall(true);
  // the floor: polished, the carpet up to the dais
  o += `<path d="M-260 560L230 ${fy}H770L1260 560V640H-260Z" fill="${lin([[0, '#c8782a'], [0.4, '#7a3210'], [1, '#3a0e06']])}" stroke="${COL}" stroke-width="2.600"/>`;
  for (const k of [-5, -4, -3, -2, 2, 3, 4, 5]) o += `<path d="M${500 + k * 50} ${fy}L${500 + k * 150} 560" stroke="#ffc86a" stroke-width="1.600" opacity=".3"/>`;
  for (const y of [340, 366, 402, 446]) o += `<path d="M-260 ${y}H1260" stroke="#ffc86a" stroke-width="1.600" opacity=".22"/>`;
  o += rad(500, 356, 270, '#ffe09a', 0.55);
  if (open) {
    // (the gold that stays in the vault, more than half full: the user, 2026-12-27, "I also want there to be coins remaining in the
    // vault". The rest slides out over it, ChestDoor.cs. The random draw put back after: the room's treasure is `coins`' own)
    const sd = seed; seed = 777;
    o += `<g clip-path="url(#holeClip)">${coinHill(CX - 58, CY + 150, 330, 196, 30)}${coinHill(CX + 84, CY + 150, 300, 172, 32)}${coinHill(CX - 6, CY + 160, 420, 158, 35)}</g>`;
    seed = sd;
  }
  o += `<path d="M430 ${fy}H570L690 480H310Z" fill="${lin([[0, '#ff4a50'], [1, '#a00a2c']])}" stroke="${COL}" stroke-width="2.400"/><path d="M440 ${fy}L330 480M560 ${fy}L670 480" stroke="#ffd23a" stroke-width="5"/>`;
  // the dais: two round steps of gold, a red cushion of carpet on top
  o += `<g transform="translate(0 ${dy})">`;
  const step = (y, rx, ry, h, f) => `<path d="M${500 - rx} ${y}V${y + h}A${rx} ${ry} 0 0 0 ${500 + rx} ${y + h}V${y}Z" fill="${Gx}" stroke="${COL}" stroke-width="2.800"/><ellipse cx="500" cy="${y}" rx="${rx}" ry="${ry}" fill="${f}" stroke="${COL}" stroke-width="2.800"/>`;
  o += `<ellipse cx="500" cy="432" rx="316" ry="40" fill="#2a0604" opacity=".55"/>` + step(410, 288, 36, 13, G) + step(394, 256, 32, 13, G) + `<ellipse cx="500" cy="393" rx="236" ry="27" fill="${lin([[0, '#ff6a5a'], [1, '#b80c30']])}" stroke="${COL}" stroke-width="2.200"/><ellipse cx="500" cy="393" rx="222" ry="23.500" fill="none" stroke="#ffd23a" stroke-width="2.600"/><ellipse cx="500" cy="390" rx="160" ry="14" fill="#fff0c0" opacity=".3"/></g>`;
  if (open) o += `<ellipse cx="500" cy="${VAULT.y + 180 * VAULT.k + 2}" rx="104" ry="9" fill="#4a0410" opacity=".5"/>`; // (the ring's shadow on it)
  // the treasure, back to front, both sides
  REC = true;
  for (const m of [0, 1]) { const X = (x) => (m ? 1000 - x : x);
    o += coinHill(X(228), 352, 190, 46, 25) + tower(X(306), 356, 15, m ? 7 : 10) + tower(X(338), 362, 15, m ? 4 : 5);
    o += coinHill(X(60), 384, 380, 128, 34) + bars(X(222), 392, 50, 3) + coinHill(X(120), 432, 330, 74, 38) + tower(X(252), 424, 21, m ? 9 : 6) + coinHill(X(24), 486, 460, 116, 44) + coinHill(X(236), 482, 180, 34, 38); }
  for (const [x, y] of [[300, 440], [336, 452], [690, 446], [716, 434], [660, 456], [366, 440]]) o += gcoin(x, y, 32, rr(-20, 20), 0.6);
  REC = false;
  for (let i = 0; i < 60; i++) o += `<circle cx="${r1(rr(60, 940))}" cy="${r1(rr(30, 390))}" r="${r1(rr(0.8, 2.4))}" fill="#fff3b0" opacity="${r1(rr(0.4, 0.95) * 10) / 10}"/>`;
  SPOTS.gold = SPOTS.gold.filter(([x, y]) => x > 20 && x < 980 && y > 10 && y < 446);
  const box = (id, ...c) => `<linearGradient id="${id}" x1="0" y1="0" x2="1" y2="1">${c.map((k, i) => `<stop offset="${i / (c.length - 1)}" stop-color="${k}"/>`).join('')}</linearGradient>`;
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${W} ${H}" preserveAspectRatio="xMidYMax slice" width="100%" height="100%"><defs>${SHOP_COIN.map((u, i) => `<image id="c${i}" width="160" height="160" href="${u}"/>`).join('')}
  ${box('cBox0', '#ffe27a', '#f0b02a', '#b8700c')}${box('cBox1', '#ffd45a', '#e09c1c', '#a05c08')}${box('cBox2', '#fff0a0', '#ffc42a', '#c8800c')}${box('cRed', '#ff6a5a', '#d01c3c', '#7a0626')}${box('cTop', '#fffbd8', '#ffd84a', '#f0a81c')}
  <linearGradient id="cEdge"><stop stop-color="#a85c04"/><stop offset=".3" stop-color="#ffe27a"/><stop offset="1" stop-color="#a85c04"/></linearGradient><linearGradient id="cBar" x1="0" y1="0" x2="0" y2="1"><stop stop-color="#ffd84a"/><stop offset="1" stop-color="#d8860a"/></linearGradient>
  <clipPath id="holeClip"><circle cx="500" cy="${VAULT.y}" r="${r1(152 * VAULT.k)}"/></clipPath>
  <radialGradient id="vig" cx=".5" cy=".5" r=".72"><stop offset=".55" stop-color="#2a0410" stop-opacity="0"/><stop offset="1" stop-color="#2a0410" stop-opacity=".55"/></radialGradient>${DEFS}</defs>${o}
  <rect x="-260" y="-160" width="1520" height="800" fill="url(#vig)"/></svg>`;
};
async function gemVault(name = 'jar', svg = gemSvg, spots = true) {
  fs.mkdirSync(OUT, { recursive: true });
  const browser = await chromium.launch();
  const page = await browser.newPage({ viewport: { width: 832, height: 384 }, deviceScaleFactor: 2340 / 832 });
  await page.setContent(`<!doctype html><html><body style="margin:0;width:100vw;height:100vh;background:#c88a50">${svg()}</body></html>`);
  await page.waitForTimeout(400);
  const png = await page.screenshot({ type: 'png' });
  const webp = await page.evaluate(async (b64) => {
    const im = new Image();
    im.src = 'data:image/png;base64,' + b64;
    await im.decode();
    const c = document.createElement('canvas');
    c.width = im.naturalWidth; c.height = im.naturalHeight;
    c.getContext('2d').drawImage(im, 0, 0);
    return c.toDataURL('image/webp', 0.86).split(',')[1];
  }, png.toString('base64'));
  await browser.close();
  const f = path.join(OUT, `${name}.webp`);
  fs.writeFileSync(f, Buffer.from(webp, 'base64'));
  console.log(path.relative(process.cwd(), f), Math.round(fs.statSync(f).size / 1024) + ' KB');
  // (gems in the opening: only those inside it; the twinkles' file as Unity reads it, Resources/Chests/vault/jar-spots.json)
  if (!spots) return; // (`coins-vault`: its treasure is where `coins` has it, so are its twinkles)
  fs.writeFileSync(path.join(OUT, `${name}-spots.json`), JSON.stringify(SPOTS));
  console.log(`${name} spots:`, SPOTS.gold.length, 'gold,', SPOTS.gems.length, 'gems');
}
if (ONLY === 'jar') { await gemVault(); process.exit(0); }
if (ONLY === 'coins') { await gemVault('coins', () => coinSvg()); process.exit(0); }
if (ONLY === 'coins-vault') { await gemVault('coins-vault', () => coinSvg(true), false); process.exit(0); }

fs.mkdirSync(OUT, { recursive: true });
const browser = await chromium.launch();
const engine = await browser.newPage();
await engine.setContent('<!doctype html><html><body></body></html>');
for (const f of ENGINE) await engine.addScriptTag({ path: path.join(DESIGN, f) });
await engine.waitForFunction((gs) => window.ChestModels && gs.every((g) => window.ChestModels.groups.includes(g)), GROUP_KEYS);
const page = await browser.newPage({ viewport: { width: 832, height: 384 }, deviceScaleFactor: 2340 / 832 });
for (const gk of GROUP_KEYS) {
  GK = gk;
  CH = await drawChests(engine, gk);
  const svg = svgOf(); // (every group's, for its chests' twinkle boxes; drawn only when asked)
  if (ONLY && !ONLY.split(',').includes(gk)) continue; // (one group, or several: pet,fruit)
  await page.setContent(`<!doctype html><html><body style="margin:0;width:100vw;height:100vh;background:#c88a50">${svg}</body></html>`);
  await page.waitForTimeout(400); // (the pictures are data: addresses, decoded a moment after the page)
  const png = await page.screenshot({ type: 'png' });
  // (WebP: about half a JPEG's size at the same look; the phone's WebView shows it)
  const webp = await page.evaluate(async (b64) => {
    const im = new Image();
    im.src = 'data:image/png;base64,' + b64;
    await im.decode();
    const c = document.createElement('canvas');
    c.width = im.naturalWidth; c.height = im.naturalHeight;
    c.getContext('2d').drawImage(im, 0, 0);
    return c.toDataURL('image/webp', 0.86).split(',')[1];
  }, png.toString('base64'));
  const f = path.join(OUT, `${gk}.webp`);
  fs.writeFileSync(f, Buffer.from(webp, 'base64'));
  console.log(path.relative(process.cwd(), f), Math.round(fs.statSync(f).size / 1024) + ' KB');
}
await browser.close();
// (gems in the opening: only those inside it)
SPOTS.gems = SPOTS.gems.filter(([x, y]) => !((x - DX) ** 2 + (y - DY) ** 2 < (IR + 30) ** 2) || inOpening(x, y));
fs.writeFileSync(path.join(OUT, 'spots.js'), `// Generated by tools/chest/vault-room.mjs — don't edit.
// Where the vault room's twinkles pop (host.html), in the picture's units (${W} x ${H}): coins [x, y, size], gems
// [x, y, size], and per group its Legendary ('lg') and Rainbow ('rb') chests' boxes [x0, y0, x1, y1, kind].
window.VAULT_SPOTS = ${JSON.stringify(SPOTS)};
`);
console.log('spots:', SPOTS.gold.length, 'coins,', SPOTS.gems.length, 'gems,', Object.keys(SPOTS.chests).length, 'groups of chests');
