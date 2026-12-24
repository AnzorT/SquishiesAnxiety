// Bubble Scrub's six tubs for Unity (2026-12-13, the user: "the basic bath gives us to wash 1 player and then each more
// expensive bath will increase the hot bath tub size of how many characters we can add and also it's designs needs to
// look more luxury (you can take the designs from the tubs we buy)"). One tub for each of the Bath House's Primary Tubs,
// by price, seen from the front as the sketch's tub is (its rim an oval 30 px deep about (585, 330), the water 8 px
// lower), drawn after the catalog's own tub, and wider the more it holds:
//   1 Chipped Cast-Iron Clawfoot Tub with Rust Ring (BTH-015)   holds 1, half width 262
//   2 Standard Acrylic Alcove Soaking Tub (BTH-035)             holds 2, 280
//   3 Freestanding Matte-White Egg Soaking Tub (BTH-055)        holds 3, 293 (the sketch's size)
//   4 Deep Square Hinoki Cypress Onsen Tub (BTH-075)            holds 4, 318
//   5 Infinity-Edge Thermal Mineral Pool (BTH-095)              holds 5, 345
//   6 Royal Burgundy & 24K Gold Clawfoot Soaking Tub (BTH-101)  holds 6, 380
// Each one is two pictures as the sketch's tub was (cut-art.mjs): tub-back-N (the far rim and the water, behind the
// squishies) and tub-front-N (the near water with its foam, the tub's body, its feet), at 2x, into
// unity/Assets/Resources/Bath with their stage boxes in art.json. BathPlay.Tubs holds the same half widths and rim
// shapes (an oval, or a squarer rim: the superellipse's power).
//   node tools/unity/bath-test/tubs.mjs [playwright's node_modules]
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const repo = path.resolve(here, '../../..');
const req = createRequire(process.argv[2] ? path.resolve(process.argv[2]) + '/' : import.meta.url);
const { chromium } = req('playwright');
const out = path.join(repo, 'unity/Assets/Resources/Bath');
const BR = '#4a2a18', F = v => (+v).toFixed(1), CX = 585;

// the sketch's foam along the near water (its tub-front.svg circles, about 314..856), stretched to each tub's water
const sketchFront = fs.readFileSync(path.join(repo, 'prototypes/bubble-scrub/src/art/tub-front.svg'), 'utf8');
const foam = (sketchFront.match(/<circle[^>]*\/>/g) || []).join('');

// a rim: the superellipse |x/rx|^p + |y/ry|^p = 1 about (CX, cy); `front`: only its near half, left to right
function rimPts(rx, ry, cy, p, front) {
  const pts = [], n = 96;
  for (let i = 0; i <= n; i++) {
    const t = front ? Math.PI - Math.PI * i / n : 2 * Math.PI * i / n, c = Math.cos(t), s = Math.sin(t);
    pts.push([CX + rx * Math.sign(c) * Math.pow(Math.abs(c), 2 / p), cy + ry * Math.sign(s) * Math.pow(Math.abs(s), 2 / p)]);
  }
  return pts;
}
const poly = pts => pts.map((q, i) => (i ? 'L' : 'M') + F(q[0]) + ' ' + F(q[1])).join('');
const ring = (rx, ry, cy, p) => poly(rimPts(rx, ry, cy, p, false)) + 'Z';
const frontEdge = (rx, ry, cy, p) => poly(rimPts(rx, ry, cy, p, true)).slice(1);   // (from its left end: "x y L ...")
const grad = (id, stops, x2 = 0, y2 = 1) => `<linearGradient id="${id}" x1="0" y1="0" x2="${x2}" y2="${y2}">${stops.map((c, i) => `<stop offset="${(i / (stops.length - 1)).toFixed(2)}" stop-color="${c}"/>`).join('')}</linearGradient>`;

const TUBS = [
  { id: 'BTH-015', hw: 262, p: 2, rim: ['#f4efe2', '#e6dcc8', '#cdbfa3'], inner: '#d9cfb9', water: ['#cfe6e6', '#9cc9d4'] },
  { id: 'BTH-035', hw: 280, p: 5, rim: ['#ffffff', '#f3f6f8', '#dfe6ea'], inner: '#d6e3ea', water: ['#c4ecfb', '#82cdee'] },
  { id: 'BTH-055', hw: 293, p: 2, rim: ['#fbfaf6', '#efede7', '#d9d6cd'], inner: '#e2dfd7', water: ['#c6eefc', '#86d0ef'] },
  { id: 'BTH-075', hw: 318, p: 6, rim: ['#f2d9a8', '#e4bf82', '#c99a58'], inner: '#c9975a', water: ['#bdeee0', '#7ccbbd'] },
  { id: 'BTH-095', hw: 345, p: 8, rim: ['#efe4d0', '#ddcbad', '#bba57f'], inner: '#9fd9d8', water: ['#a9f2ee', '#4fc4d2'] },
  { id: 'BTH-101', hw: 380, p: 2, rim: ['#ffe9a8', '#f2c75a', '#c98f22'], inner: '#7a1934', water: ['#d4ecff', '#8ec6f0'] },
];

function back(T) {
  const { hw, p } = T;
  const defs = grad('rim', T.rim) + grad('water', T.water);
  let s = `<path d="${ring(hw, 30, 330, p)}" fill="url(#rim)" stroke="${BR}" stroke-width="4" stroke-linejoin="round"/>`
    + `<path d="${ring(hw - 16, 21, 332, p)}" fill="${T.inner}"/>`
    + `<path d="${ring(hw - 22, 16, 338, p)}" fill="url(#water)"/>`;
  if (T.id === 'BTH-075') for (let x = CX - hw + 40; x < CX + hw - 30; x += 52) s += `<path d="M${F(x)} ${F(304)}l-2 7" stroke="#b8874a" stroke-width="2" opacity=".7"/>`;   // (the cypress rim's boards)
  if (T.id === 'BTH-101') s = s.replace('stroke-width="4"', 'stroke-width="4"') + `<path d="${ring(hw - 7, 26, 331, p)}" fill="none" stroke="#fff4c8" stroke-width="2" opacity=".8"/>`;
  return { defs, body: s, box: [CX - hw - 6, 296, 2 * hw + 12, 68] };
}

// a clawfoot's foot (the sketch's, its 36 px wide pad at x), larger and carved for the royal tub
const foot = (x, k, fill, claws) => `<path transform="translate(${F(x)} 468) scale(${k})" d="M-14 0q4 22-8 30h44q-12-8-8-30z" fill="${fill}" stroke="${BR}" stroke-width="${F(3 / k)}" stroke-linejoin="round"/>`
  + (claws ? [-14, -2, 10].map(d => `<circle cx="${F(x + d * k)}" cy="${F(468 + 30 * k)}" r="${F(4.2 * k)}" fill="${fill}" stroke="${BR}" stroke-width="2"/>`).join('') : '');

function front(T) {
  const { hw, p } = T, L = CX - hw, R = CX + hw, s = hw / 293, wr = hw - 22, edge = frontEdge(hw, 30, 330, p);
  let defs = grad('water', T.water), body = '';
  // the near water and its foam (the sketch's circles stretched to this water)
  body += `<path d="M${F(CX - wr)} 338 ${frontEdge(wr, 16, 338, p).replace(/^/, 'L')} L${F(CX + wr)} 370 L${F(CX - wr)} 370 Z" fill="${T.water[0]}" opacity=".78"/>`;
  body += `<g transform="translate(${CX} 0) scale(${(wr / 271).toFixed(4)} 1) translate(${-CX} 0)">${foam}</g>`;
  switch (T.id) {
    case 'BTH-015': {   // chipped cast iron, a rust ring, dark iron claw feet
      defs += grad('en', T.rim) + grad('iron', ['#8a857a', '#4d4840']);
      body += `<path d="M${L} 330 L${edge} L${F(R - 10 * s)} 386 Q${F(R - 26 * s)} 466 ${F(R - 120 * s)} 472 L${F(L + 120 * s)} 472 Q${F(L + 26 * s)} 466 ${F(L + 10 * s)} 386 Z" fill="url(#en)" stroke="${BR}" stroke-width="4" stroke-linejoin="round"/>`;
      body += `<path d="M${F(L + 10)} 338 ${frontEdge(hw - 10, 26, 338, p).replace(/^/, 'L')}" stroke="#fff" stroke-width="5" fill="none" opacity=".75"/>`;
      body += `<path d="M${F(L + 18 * s)} 382 Q${F(L + 120 * s)} 398 ${F(CX - 60)} 395 T${F(CX + 80)} 398 T${F(R - 18 * s)} 382" stroke="#b8733a" stroke-width="4" fill="none" opacity=".5" stroke-dasharray="26 6 9 5"/>`;
      body += `<path d="M${F(CX + 120)} 380 q4 14 -2 30 M${F(CX - 150)} 381 q-3 10 1 22" stroke="#b8733a" stroke-width="3" fill="none" opacity=".45" stroke-linecap="round"/>`;
      for (const [x, y, r] of [[CX - 170, 420, 7], [CX + 60, 440, 5], [CX + 190, 410, 6]]) body += `<path d="M${x - r} ${y}q${r * 0.4} ${-r} ${r} ${-r * 0.9}q${r * 0.9} ${r * 0.2} ${r} ${r * 0.9}q${-r * 0.6} ${r} ${-r * 1.3} ${r * 0.6}z" fill="#6f6a60" stroke="${BR}" stroke-width="1.6"/>`;
      body += foot(CX - 187 * s, 1, 'url(#iron)', true) + foot(CX + 185 * s, 1, 'url(#iron)', true);
      break;
    }
    case 'BTH-035': {   // the white acrylic alcove tub: a box, its apron panel, a chrome trim
      defs += grad('en', ['#ffffff', '#f3f6f8', '#d9e2e7']) + grad('chrome', ['#ffffff', '#c9d6dd', '#8fa3ad']);
      body += `<path d="M${L} 330 L${edge} L${R} 468 Q${R} 476 ${R - 8} 476 L${L + 8} 476 Q${L} 476 ${L} 468 Z" fill="url(#en)" stroke="${BR}" stroke-width="4" stroke-linejoin="round"/>`;
      body += `<path d="M${L + 4} 368 H${R - 4}" stroke="url(#chrome)" stroke-width="7"/><path d="M${L + 4} 368 H${R - 4}" stroke="${BR}" stroke-width="1.2" opacity=".35" transform="translate(0 4)"/>`;
      body += `<rect x="${L + 26}" y="384" width="${2 * hw - 52}" height="78" rx="12" fill="none" stroke="#c4d1d8" stroke-width="3"/><rect x="${L + 34}" y="390" width="${2 * hw - 68}" height="22" rx="8" fill="#fff" opacity=".7"/>`;
      body += `<path d="M${L + 60} 452 l40 0" stroke="#fff" stroke-width="4" stroke-linecap="round" opacity=".8"/>`;
      break;
    }
    case 'BTH-055': {   // the matte white egg: a deep round bowl on a low plinth, a teak tray on its rim
      defs += grad('en', ['#fbfaf6', '#efede7', '#d6d2c8']) + grad('teak', ['#c98b50', '#9a6232']) + `<radialGradient id="sheen" cx=".3" cy=".3" r=".7"><stop offset="0" stop-color="#fff" stop-opacity=".9"/><stop offset="1" stop-color="#fff" stop-opacity="0"/></radialGradient>`;
      body += `<ellipse cx="${CX}" cy="482" rx="${F(150 * s)}" ry="10" fill="#cfcac0" stroke="${BR}" stroke-width="3"/>`;
      body += `<path d="M${L} 330 L${edge} C${R + 4} 410 ${F(R - 90 * s)} 478 ${CX} 478 C${F(L + 90 * s)} 478 ${L - 4} 410 ${L} 330 Z" fill="url(#en)" stroke="${BR}" stroke-width="4" stroke-linejoin="round"/>`;
      body += `<ellipse cx="${F(CX - 150 * s)}" cy="404" rx="${F(70 * s)}" ry="34" fill="url(#sheen)" opacity=".8"/>`;
      body += `<path d="M${F(L + 10)} 338 ${frontEdge(hw - 10, 26, 338, p).replace(/^/, 'L')}" stroke="#fff" stroke-width="5" fill="none" opacity=".8"/>`;
      body += `<g transform="rotate(-4 ${R - 60} 330)"><rect x="${R - 118}" y="322" width="132" height="14" rx="4" fill="url(#teak)" stroke="${BR}" stroke-width="3"/><path d="M${R - 108} 327h108" stroke="#e0a868" stroke-width="2" opacity=".8"/></g>`;
      body += `<rect x="${R - 84}" y="308" width="16" height="16" rx="3" fill="#e05050" stroke="${BR}" stroke-width="2" transform="rotate(-4 ${R - 60} 330)"/>`;
      break;
    }
    case 'BTH-075': {   // the deep square hinoki onsen tub: cypress boards, two copper bands, a dark base
      defs += grad('wood', ['#f2d9a8', '#e2bb7d', '#c99a58']) + grad('cu', ['#e8a06a', '#b0582a']);
      body += `<rect x="${L + 4}" y="462" width="${2 * hw - 8}" height="16" rx="3" fill="#8a5a2b" stroke="${BR}" stroke-width="3"/>`;
      body += `<path d="M${L} 330 L${edge} L${R - 4} 464 L${L + 4} 464 Z" fill="url(#wood)" stroke="${BR}" stroke-width="4" stroke-linejoin="round"/>`;
      for (let x = L + 46; x < R - 20; x += 46) body += `<path d="M${F(x)} 362 V462" stroke="#b8874a" stroke-width="2.4" opacity=".75"/><path d="M${F(x + 14)} 380q6 18 0 40" stroke="#d9a868" stroke-width="2" fill="none" opacity=".6"/>`;
      for (const y of [384, 440]) body += `<rect x="${L + 1}" y="${y - 6}" width="${2 * hw - 2}" height="12" rx="3" fill="url(#cu)" stroke="${BR}" stroke-width="2.6"/><path d="M${L + 8} ${y - 2}H${R - 8}" stroke="#ffd0a8" stroke-width="2" opacity=".7"/>`;
      body += `<path d="M${F(L + 10)} 340 ${frontEdge(hw - 10, 24, 340, p).replace(/^/, 'L')}" stroke="#fbe8c4" stroke-width="5" fill="none" opacity=".8"/>`;
      body += `<g transform="translate(${L + 40} 322)"><ellipse cx="0" cy="4" rx="14" ry="10" fill="#ffd23d" stroke="${BR}" stroke-width="2.4"/><circle cx="8" cy="-6" r="7" fill="#ffd23d" stroke="${BR}" stroke-width="2.4"/><path d="M14 -6l6 2-6 2z" fill="#ff8a3d" stroke="${BR}" stroke-width="1.6"/><circle cx="9" cy="-8" r="1.4" fill="${BR}"/></g>`;
      break;
    }
    case 'BTH-095': {   // the infinity-edge mineral pool: a travertine rim, a glass front full of turquoise water, the overflow sheet, a teak deck
      defs += grad('glass', ['#8fe8e6', '#43bfcc', '#1f8aa0']) + grad('deck', ['#a8703c', '#7a4a22']) + grad('sheet', ['#d8fbff', '#8fe0ea']);
      body += `<rect x="${L - 14}" y="470" width="${2 * hw + 28}" height="16" rx="4" fill="url(#deck)" stroke="${BR}" stroke-width="3"/>`;
      for (let x = L + 30; x < R; x += 60) body += `<path d="M${x} 472v12" stroke="#5e3818" stroke-width="2" opacity=".6"/>`;
      body += `<path d="M${L} 330 L${edge} L${R} 470 L${L} 470 Z" fill="url(#glass)" stroke="${BR}" stroke-width="4" stroke-linejoin="round"/>`;
      body += `<path d="M${L + 4} 452 H${R - 4} V466 H${L + 4} Z" fill="url(#sheet)" opacity=".9"/><path d="M${L + 10} 458 H${R - 10}" stroke="#fff" stroke-width="2" stroke-dasharray="14 10" opacity=".9"/>`;
      for (const x of [L + 70, L + 96, CX + 120]) body += `<path d="M${x} 372 l-34 70" stroke="#fff" stroke-width="${x === L + 96 ? 4 : 8}" opacity=".35" stroke-linecap="round"/>`;
      for (const [x, y, r] of [[CX - 200, 420, 4], [CX - 40, 404, 3], [CX + 90, 430, 5], [CX + 230, 410, 3], [CX + 10, 440, 2.5]]) body += `<circle cx="${x}" cy="${y}" r="${r}" fill="none" stroke="#e8ffff" stroke-width="1.6" opacity=".8"/>`;
      body += `<path d="M${F(L + 8)} 340 ${frontEdge(hw - 8, 24, 340, p).replace(/^/, 'L')}" stroke="#fffaf0" stroke-width="5" fill="none" opacity=".75"/>`;
      body += `<path d="M${L} 330 L${edge}" fill="none" stroke="#e9dcc6" stroke-width="9"/><path d="M${L} 330 L${edge}" fill="none" stroke="${BR}" stroke-width="3" transform="translate(0 5)" opacity=".5"/>`;
      break;
    }
    case 'BTH-101': {   // royal burgundy and 24K gold: a gold-rimmed clawfoot, its gold band and scrolls, a crown, carved gold feet
      defs += grad('en', ['#b0305a', '#8a1f3d', '#5a0f25']) + grad('gold', ['#fff1b8', '#f2c75a', '#c98f22']);
      body += foot(CX - 200 * s, 1.35, 'url(#gold)', true) + foot(CX + 200 * s, 1.35, 'url(#gold)', true);
      body += `<path d="M${L} 330 L${edge} L${F(R - 10 * s)} 386 Q${F(R - 26 * s)} 466 ${F(R - 120 * s)} 472 L${F(L + 120 * s)} 472 Q${F(L + 26 * s)} 466 ${F(L + 10 * s)} 386 Z" fill="url(#en)" stroke="${BR}" stroke-width="4" stroke-linejoin="round"/>`;
      body += `<path d="M${L + 2} 333 ${frontEdge(hw - 2, 28, 333, p).replace(/^/, 'L')}" stroke="url(#gold)" stroke-width="9" fill="none"/>`;
      body += `<path d="M${F(L + 14 * s)} 404 Q${CX} 436 ${F(R - 14 * s)} 404" stroke="url(#gold)" stroke-width="10" fill="none" stroke-linecap="round"/><path d="M${F(L + 14 * s)} 404 Q${CX} 436 ${F(R - 14 * s)} 404" stroke="${BR}" stroke-width="1.6" fill="none" opacity=".45" transform="translate(0 6)"/>`;
      for (let i = 0; i < 9; i++) { const u = (i + 0.5) / 9 - 0.5, x = CX + u * 2 * (hw - 70), y = 452 + 8 * (1 - 4 * u * u) - 4; body += `<circle cx="${F(x)}" cy="${F(y)}" r="4.2" fill="url(#gold)" stroke="${BR}" stroke-width="1.6"/>`; }
      for (const d of [-1, 1]) {
        const x0 = CX + d * 70;
        body += `<path d="M${x0} 392 q${d * 40} -22 ${d * 80} -4 q${d * 26} 12 ${d * 10} 26 q${d * -12} 8 ${d * -20} -4 q${d * -4} -8 ${d * 6} -10" stroke="url(#gold)" stroke-width="5" fill="none" stroke-linecap="round"/>`;
        body += `<path d="M${x0 + d * 110} 384 q${d * 36} -10 ${d * 64} 8 q${d * 14} 12 ${d * -2} 22" stroke="url(#gold)" stroke-width="4" fill="none" stroke-linecap="round"/>`;
      }
      body += `<g transform="translate(${CX} 398)"><circle r="26" fill="url(#gold)" stroke="${BR}" stroke-width="3"/><circle r="20" fill="#8a1f3d" stroke="#fff1b8" stroke-width="2"/>`
        + `<path d="M-12 7 L-14 -7 L-6 0 L0 -11 L6 0 L14 -7 L12 7 Z" fill="url(#gold)" stroke="${BR}" stroke-width="2" stroke-linejoin="round"/><circle cx="0" cy="-12" r="2.4" fill="#fff1b8"/></g>`;
      for (const [x, y] of [[CX - 230, 372], [CX + 250, 380], [CX + 40, 366]]) body += `<path d="M${x} ${y - 7}l2 5 5 2-5 2-2 5-2-5-5-2 5-2z" fill="#fff6c8"/>`;
      break;
    }
  }
  body += `<ellipse cx="${CX}" cy="506" rx="${F(260 * s)}" ry="12" fill="${BR}" opacity=".12"/>`;
  return { defs, body, box: [CX - hw - 14, 296, 2 * hw + 28, 226] };
}

const browser = await chromium.launch();
const page = await browser.newPage({ viewport: { width: 1600, height: 1000 }, deviceScaleFactor: 1 });
const meta = path.join(out, 'art.json'), art = JSON.parse(fs.readFileSync(meta, 'utf8'));
const k = 2;
for (let i = 0; i < TUBS.length; i++) {
  for (const [name, part] of [['tub-back-' + (i + 1), back(TUBS[i])], ['tub-front-' + (i + 1), front(TUBS[i])]]) {
    const [x, y, w, h] = part.box, W = Math.ceil(w * k), H = Math.ceil(h * k);
    const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${H}" viewBox="${x} ${y} ${w} ${h}"><defs>${part.defs}</defs>${part.body}</svg>`;
    await page.setContent(`<html><body style="margin:0;background:transparent">${svg}</body></html>`);
    await page.locator('svg').screenshot({ path: path.join(out, name + '.png'), omitBackground: true });
    art.pieces[name] = part.box;
  }
}
await browser.close();
fs.writeFileSync(meta, JSON.stringify(art, null, 1) + '\n');
console.log('cut', TUBS.length * 2, 'tub pictures into', out);
