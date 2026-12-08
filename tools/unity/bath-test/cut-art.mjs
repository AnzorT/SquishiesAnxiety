// Bubble Scrub's pictures for Unity (unity/Assets/Resources/Bath), cut from the playable sketch
// (prototypes/bubble-scrub: src/art/*.svg and the drawings in src/game.js) at 2x (the small ones at 3x): the tub's back
// and front for each renovation tier (its enamel, stripe and feet in the tier's colours, game.js TUBS), the taps, the
// shower's hose and head, the bath mat and the towel, and the pieces the game moves about without drawing them again
// (OPTIMIZATION.md: drawn once, moved by their transform): suds, dirt, earwax, the messy head and its stink, Duchess's
// ticklish mark, sparkles, drops, wax, steam, the rings on the water, the splash, the shampoo's gel, the shower's spray,
// the hose, the sponge, the bottle, the ear pick. Each piece's box is in the sketch's stage px (1170 x 540); art.json
// lists them. The rooms (room-1..5.jpg) are the house's own bathroom at each tier: rooms.mjs.
//   node tools/unity/bath-test/cut-art.mjs [playwright's node_modules]
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const repo = path.resolve(here, '../../..');
const req = createRequire(process.argv[2] ? path.resolve(process.argv[2]) + '/' : import.meta.url);
const { chromium } = req('playwright');
const out = path.join(repo, 'unity/Assets/Resources/Bath'); fs.mkdirSync(out, { recursive: true });
const art = n => fs.readFileSync(path.join(repo, 'prototypes/bubble-scrub/src/art', n + '.svg'), 'utf8');
const defsOf = s => s.slice(s.indexOf('<defs>'), s.indexOf('</defs>') + 7);
const bodyOf = s => s.slice(s.indexOf('</defs>') + 7, s.lastIndexOf('</svg>'));
const BR = '#4a2a18', F = v => (+v).toFixed(1);

// game.js TUBS: each tier's enamel, stripe and feet
const TUBS = {
  1: { e: ['#f4efe2', '#e6dcc8', '#cdbfa3'], stripe: '#b8733a', feet: ['#a9a49a', '#6f6a60'] },
  2: { e: ['#ffffff', '#eef5f8', '#d4e2ea'], stripe: '#9fd8f0', feet: ['#ffffff', '#9fb2bc'] },
  3: { e: ['#fbfaf6', '#efede7', '#d9d6cd'], stripe: '#d9d6cd', feet: ['#e9e6de', '#bdb8ad'] },
  4: { e: ['#ecc48c', '#d6a462', '#b07a3c'], stripe: '#8a5a2b', feet: ['#d6a462', '#8a5a2b'] },
  5: { e: ['#a8284e', '#8a1f3d', '#5a0f25'], stripe: '#ffd23d', feet: ['#ffe39a', '#d99a2b'] },
};
function tiered(svg, t) {
  const T = TUBS[t];
  let i = 0; svg = svg.replace(/(<linearGradient id="enamel"[^>]*>)(.*?)(<\/linearGradient>)/, (m, a, b, c) => a + b.replace(/stop-color="[^"]+"/g, () => `stop-color="${T.e[Math.min(i++, 2)]}"`) + c);
  let j = 0; svg = svg.replace(/(<linearGradient id="gold"[^>]*>)(.*?)(<\/linearGradient>)/, (m, a, b, c) => a + b.replace(/stop-color="[^"]+"/g, () => `stop-color="${T.feet[Math.min(j++, 1)]}"`) + c);
  return svg.replace(/stroke="#ffb3c8"/g, `stroke="${T.stripe}"`);
}

// ---- game.js's drawings ------------------------------------------------------------------------------------------------
const BUB_DEFS = '<radialGradient id="bsBub" cx=".36" cy=".32" r=".75"><stop offset="0" stop-color="#ffffff"/><stop offset=".62" stop-color="#f3fbff"/><stop offset="1" stop-color="#bfe3f5"/></radialGradient>'
  + '<radialGradient id="bsBubP" cx=".36" cy=".32" r=".75"><stop offset="0" stop-color="#ffffff"/><stop offset=".62" stop-color="#fff0f7"/><stop offset="1" stop-color="#f5b8d4"/></radialGradient>'
  + '<linearGradient id="bsSprayF" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#e2f6ff" stop-opacity=".85"/><stop offset="1" stop-color="#9fdcf5" stop-opacity="0"/></linearGradient>'
  + '<linearGradient id="bsGloss" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#fff" stop-opacity="0"/><stop offset=".5" stop-color="#fff" stop-opacity=".8"/><stop offset="1" stop-color="#fff" stop-opacity="0"/></linearGradient>'
  + '<radialGradient id="bsWaist"><stop offset="0" stop-color="#6fc0e8" stop-opacity=".62"/><stop offset=".7" stop-color="#8fd2f0" stop-opacity=".45"/><stop offset="1" stop-color="#8fd2f0" stop-opacity="0"/></radialGradient>';
const SOFT = ['#9a6a3c', '#6e4422', '#d08a1a', '#8a5410', '#8a6440'];
const SOFT_DEFS = SOFT.map(c => `<radialGradient id="bsS${c.slice(1)}"><stop offset="0" stop-color="${c}"/><stop offset=".5" stop-color="${c}" stop-opacity=".85"/><stop offset="1" stop-color="${c}" stop-opacity="0"/></radialGradient>`).join('');
const rng = seed => { let a = seed; return () => (a = (a * 16807) % 2147483647) / 2147483647; };
const blobs = (r, rn, col, n, op) => { let p = ''; for (let i = 0; i < n; i++) { const t = rn() * 6.283, d = r * 0.45 * Math.sqrt(rn()), cx = Math.cos(t) * d, cy = Math.sin(t) * d * 0.8, rx = r * (0.55 + 0.4 * rn()), ry = rx * (0.55 + 0.4 * rn()); p += `<ellipse cx="${F(cx)}" cy="${F(cy)}" rx="${F(rx)}" ry="${F(ry)}" transform="rotate(${(rn() * 180).toFixed(0)} ${F(cx)} ${F(cy)})" fill="url(#bsS${col.slice(1)})" opacity="${(op * (0.75 + 0.3 * rn())).toFixed(2)}"/>`; } return p; };
const flecks = (r, rn, col, n) => { let p = ''; for (let i = 0; i < n; i++) { const t = rn() * 6.283, d = r * (0.8 + 0.55 * rn()); p += `<circle cx="${F(Math.cos(t) * d)}" cy="${F(Math.sin(t) * d * 0.85)}" r="${(r * (0.05 + 0.07 * rn())).toFixed(2)}" fill="${col}" opacity="${(0.45 + 0.35 * rn()).toFixed(2)}"/>`; } return p; };
const mudSvg = (r, seed) => { const rn = rng(seed); return `<g>${blobs(r, rn, '#9a6a3c', 6, 0.6)}${blobs(r * 0.55, rn, '#6e4422', 3, 0.55)}</g>${flecks(r, rn, '#7a4c26', 7)}`; };
const earSvg = (r, s) => { const rn = rng(s); return `<g>${blobs(r, rn, '#d08a1a', 5, 0.9)}${blobs(r * 0.55, rn, '#8a5410', 3, 0.75)}</g>${flecks(r * 0.9, rn, '#a8701c', 4)}`; };
const headSvg = (r, s) => {
  const rn = rng(s); let p = '';
  for (let i = 0; i < 6; i++) { const x = (i / 5 - 0.5) * r * 1.5 + (rn() - 0.5) * r * 0.2, y = -r * 0.1 + Math.abs(i / 5 - 0.5) * r * 0.5, k = r * (0.42 + 0.22 * rn()), w = r * (0.13 + 0.05 * rn()), bend = (i / 5 - 0.5) * r * 0.9 + (rn() - 0.5) * r * 0.3;
    p += `<path d="M${F(x - w)} ${F(y)}Q${F(x + bend * 0.3)} ${F(y - k * 0.6)} ${F(x + bend)} ${F(y - k)}Q${F(x + bend * 0.2 + w)} ${F(y - k * 0.45)} ${F(x + w)} ${F(y)}Z" fill="#6e4a2a" opacity="${(0.5 + 0.2 * rn()).toFixed(2)}"/>`; }
  return `<g>${blobs(r * 1.05, rn, '#8a6440', 6, 0.55)}</g>${p}${flecks(r, rn, '#6b4320', 6)}`;
};
const STINK = r => `<path d="M${-r * 0.35} ${-r * 1.3}q-5-7 0-14q5-7 0-14M${r * 0.3} ${-r * 1.4}q-5-7 0-14q5-7 0-14" stroke="#7fae3c" stroke-width="2.6" fill="none" stroke-linecap="round" opacity=".85"/>`;
const TICKLE = r => `<g><circle r="${r + 10}" fill="none" stroke="#ff7eb3" stroke-width="3" stroke-dasharray="5 6"/><path d="M${-r - 24} ${-r}q4-7 8 0t8 0M${r + 8} ${-r - 8}q4-7 8 0t8 0M${r + 6} ${r + 12}q4-7 8 0t8 0" stroke="#ff5ea0" stroke-width="3" fill="none" stroke-linecap="round"/></g>`;
function foamSvg(r, pink, t) {
  const B = pink ? 'url(#bsBubP)' : 'url(#bsBub)', E = pink ? '#eea3c6' : '#a9d6ec', rn = rng(7 + Math.round(t * 1000));
  const a = r * (0.5 + 0.18 * rn()), b = r * (0.38 + 0.16 * rn()), ax = Math.cos(t) * r * 0.8, ay = Math.sin(t) * r * 0.55, bx = Math.cos(t + 2.3) * r * 0.75, by = Math.sin(t + 2.3) * r * 0.55;
  return `<circle cx="${F(ax)}" cy="${F(ay)}" r="${F(a)}" fill="${B}" stroke="${E}" stroke-width="1.1"/><circle cx="${F(bx)}" cy="${F(by)}" r="${F(b)}" fill="${B}" stroke="${E}" stroke-width="1.1"/>`
    + `<circle r="${F(r)}" fill="${B}" stroke="${E}" stroke-width="1.3"/><ellipse cx="${F(-r * 0.36)}" cy="${F(-r * 0.4)}" rx="${F(r * 0.3)}" ry="${F(r * 0.19)}" fill="#fff" transform="rotate(-25 ${F(-r * 0.36)} ${F(-r * 0.4)})"/><circle cx="${F(r * 0.34)}" cy="${F(r * 0.3)}" r="${F(Math.max(0.8, r * 0.09))}" fill="#fff" opacity=".85"/>`;
}
const SPARK = r => `<path d="M0 ${-r}Q${r * 0.18} ${-r * 0.18} ${r} 0Q${r * 0.18} ${r * 0.18} 0 ${r}Q${-r * 0.18} ${r * 0.18} ${-r} 0Q${-r * 0.18} ${-r * 0.18} 0 ${-r}Z" fill="#fff6b0" stroke="${BR}" stroke-width="1.4"/>`;
// the mat and the towel (game.js drawMat)
const lerp2 = (p, q, u) => [p[0] + (q[0] - p[0]) * u, p[1] + (q[1] - p[1]) * u];
const rug = (a0, a1, y0, b0, b1, y1, r) => { const P = [[a0, y0], [a1, y0], [b1, y1], [b0, y1]]; let d = ''; for (let i = 0; i < 4; i++) { const A = P[(i + 3) % 4], B = P[i], C = P[(i + 1) % 4], la = Math.hypot(B[0] - A[0], B[1] - A[1]), lc = Math.hypot(C[0] - B[0], C[1] - B[1]), p = lerp2(B, A, r / la), q = lerp2(B, C, r / lc); d += (i ? 'L' : 'M') + F(p[0]) + ' ' + F(p[1]) + 'Q' + F(B[0]) + ' ' + F(B[1]) + ' ' + F(q[0]) + ' ' + F(q[1]); } return d + 'Z'; };
const lay = (a0, a1, y0, b0, b1, y1, t, top, side, inner) => `<ellipse cx="${F((b0 + b1) / 2)}" cy="${F(y1 + t + 2)}" rx="${F((b1 - b0) / 2 + 6)}" ry="7" fill="#000" opacity=".13"/>`
  + `<path d="${rug(b0 + 6, b1 - 6, y1 - 8, b0, b1, y1 + t, 8)}" fill="${side}" stroke="${BR}" stroke-width="3" stroke-linejoin="round"/><path d="${rug(a0, a1, y0, b0, b1, y1, 12)}" fill="${top}" stroke="${BR}" stroke-width="3" stroke-linejoin="round"/>${inner || ''}`;
const MAT = lay(66, 276, 474, 40, 304, 512, 6, '#7cc0e4', '#4f97c0', `<path d="${rug(80, 262, 480, 58, 286, 505, 8)}" fill="none" stroke="#fff" stroke-width="2.5" stroke-dasharray="7 7" opacity=".85"/>`);
const TOWEL = lay(918, 1022, 482, 898, 1044, 520, 5, '#ffc2d6', '#e98fb0',
  `<path d="${[0.13, 0.21, 0.79, 0.87].map(u => `M${F(918 + u * 104)} 485L${F(898 + u * 146)} 517`).join('')}" stroke="#fff" stroke-width="3.2" stroke-linecap="round" opacity=".9"/>`
  + `<path d="${[487, 495, 503, 511].map(y => { const v = (y - 482) / 38, l = 918 - 20 * v, r = 1022 + 22 * v; return `M${F(l)} ${y}l-6 0M${F(r)} ${y}l6 0`; }).join('')}" stroke="${BR}" stroke-width="2.2" stroke-linecap="round"/>`);
// the tools in your hand (game.js ICON, drawHand)
const ICON = {
  sponge: `<rect x="-15" y="-10" width="30" height="20" rx="6" fill="#ffe36e" stroke="${BR}" stroke-width="2.4"/><rect x="-15" y="4" width="30" height="6" rx="3" fill="#7fcf7a" stroke="${BR}" stroke-width="2"/><circle cx="-6" cy="-3" r="1.8" fill="#e0b53a"/><circle cx="3" cy="-5" r="1.8" fill="#e0b53a"/><circle cx="8" cy="0" r="1.6" fill="#e0b53a"/>`,
  shampoo: `<rect x="-9" y="-12" width="18" height="24" rx="5" fill="#ff9ec4" stroke="${BR}" stroke-width="2.4"/><rect x="-4" y="-18" width="8" height="7" fill="#fff" stroke="${BR}" stroke-width="2"/><circle cx="8" cy="-16" r="4" fill="#fff" stroke="#9fd8f0" stroke-width="1.5"/>`,
};
const mixCol = (a, b, t) => { const p = h => [1, 3, 5].map(i => parseInt(h.slice(i, i + 2), 16)), A = p(a), B = p(b); return '#' + A.map((v, i) => Math.round(v + (B[i] - v) * t).toString(16).padStart(2, '0')).join(''); };
const gel = r => `<path d="M0 ${F(-r * 1.2)}C${F(r * 0.7)} ${F(-r * 0.4)} ${F(r)} ${F(r * 0.15)} ${F(r * 0.95)} ${F(r * 0.45)}C${F(r * 0.85)} ${F(r * 1.05)} ${F(-r * 0.85)} ${F(r * 1.05)} ${F(-r * 0.95)} ${F(r * 0.45)}C${F(-r)} ${F(r * 0.15)} ${F(-r * 0.7)} ${F(-r * 0.4)} 0 ${F(-r * 1.2)}Z" fill="#ff8cc0" fill-opacity=".72" stroke="#e0609c" stroke-opacity=".6" stroke-width="1.1"/>`
  + `<path d="M${F(-r * 0.52)} ${F(r * 0.05)}q${F(r * 0.1)} ${F(-r * 0.5)} ${F(r * 0.45)} ${F(-r * 0.68)}" stroke="#fff" stroke-width="${F(r * 0.2)}" stroke-linecap="round" fill="none" opacity=".85"/><circle cx="${F(r * 0.4)}" cy="${F(r * 0.42)}" r="${F(r * 0.11)}" fill="#fff" opacity=".75"/>`;

// ---- the pieces: name -> [stage box x, y, w, h], scale, body, defs ----------------------------------------------------
const P = {};
const tubBack = art('tub-back'), tubFront = art('tub-front'), taps = art('taps'), shower = art('shower');
for (let t = 1; t <= 5; t++) {
  P['tub-back-' + t] = { box: [286, 296, 598, 68], k: 2, svg: tiered(tubBack, t) };
  P['tub-front-' + t] = { box: [284, 318, 602, 204], k: 2, svg: tiered(tubFront, t) };
}
P.taps = { box: [298, 262, 120, 74], k: 2, svg: taps };
P.shower = { box: [834, 144, 54, 162], k: 2, svg: shower.replace(/<g id="showerHead"[\s\S]*?<\/g>/, '') };
P['shower-head'] = { box: [834, 118, 64, 64], k: 2, svg: shower.replace(/<path d="M845 300[^>]*\/>/g, '') };
P.mat = { box: [28, 466, 288, 62], k: 2, body: MAT };
P.towel = { box: [884, 474, 174, 58], k: 2, body: TOWEL };
for (let i = 0; i < 4; i++) { P['foam-w' + i] = { box: [-17, -17, 34, 34], k: 3, body: foamSvg(10, false, 0.7 + i * 1.57), defs: BUB_DEFS }; P['foam-p' + i] = { box: [-17, -17, 34, 34], k: 3, body: foamSvg(10, true, 0.4 + i * 1.57), defs: BUB_DEFS }; }
for (let i = 0; i < 4; i++) P['mud-' + i] = { box: [-24, -24, 48, 48], k: 3, body: mudSvg(14, 101 + i * 977), defs: SOFT_DEFS };
for (let i = 0; i < 2; i++) P['ear-' + i] = { box: [-15, -15, 30, 30], k: 3, body: earSvg(9, 31 + i * 577), defs: SOFT_DEFS };
for (let i = 0; i < 2; i++) P['head-' + i] = { box: [-26, -26, 52, 44], k: 3, body: headSvg(14, 61 + i * 811), defs: SOFT_DEFS };
for (let i = 0; i < 2; i++) P['mudsmall-' + i] = { box: [-13, -13, 26, 26], k: 3, body: mudSvg(7, 11 + i * 7), defs: SOFT_DEFS };
P.stink = { box: [-16, -50, 32, 36], k: 3, body: STINK(14) };
P.tickle = { box: [-40, -32, 80, 66], k: 3, body: TICKLE(12) };
P.spark = { box: [-12, -12, 24, 24], k: 3, body: SPARK(10) };
P.drop = { box: [-6, -9, 12, 16], k: 3, body: `<path d="M0-7q6 8 0 12q-6-4 0-12z" fill="#bfe9fa" stroke="#4aa3d0" stroke-width="1.4"/>` };
P.wax = { box: [-5, -5, 10, 10], k: 3, body: `<circle r="3.6" fill="#d6a034" stroke="#8a5a12" stroke-width=".9"/>` };
P.steam = { box: [-12, -12, 24, 24], k: 2, body: `<circle r="10" fill="#fff"/>` };
P.pop = { box: [-12, -12, 24, 24], k: 3, body: `<circle r="10" fill="none" stroke="#a9d6ec" stroke-width="1.8"/>` };
P.dripdot = { box: [-4, -4, 8, 8], k: 3, body: `<circle r="2.6" fill="#7cc8ec"/>` };
// a ring on the water (rx 200, ry 16): its far half (behind the squishy) and its near half (in front)
P['ring-far'] = { box: [-203, -19, 406, 20], k: 2, body: `<path d="M-200 0A200 16 0 0 1 200 0" fill="none" stroke="#fff" stroke-width="2.2"/>` };
P['ring-near'] = { box: [-203, -1, 406, 20], k: 2, body: `<path d="M-200 0A200 16 0 0 0 200 0" fill="none" stroke="#fff" stroke-width="2.2"/>` };
// the splash landing in the water: the left sheet of water at its full height (90), its foot at 0, 0 (the right: mirrored)
P.crown = { box: [-52, -106, 72, 112], k: 2, body: `<g fill="#e2f6ff" stroke="#5ab0d8" stroke-width="2" stroke-linejoin="round"><path d="M16 0Q-8 -49.5 -44 -90Q-22 -37.8 -6 3Z"/><circle cx="-44" cy="-98" r="4"/></g>` };
P.gel = { box: [-12, -13, 24, 25], k: 3, body: gel(9) };
P.gloss = { box: [-50, 0, 100, 100], k: 2, body: `<path d="M0 0h50l-60 100h-50z" transform="translate(30 0)" fill="url(#bsGloss)"/>`, defs: BUB_DEFS };
for (let i = 0; i < 3; i++) {
  let st = ''; for (let j = 0; j < 7; j++) { const a = (j / 6 - 0.5), x0 = a * 26, x1 = a * 26 + a * 110, o = (i * 20 + j * 37) % 60; st += `<path d="M${F(x0)} 10L${F(x1)} 128" stroke="#fff" stroke-width="2.4" stroke-linecap="round" stroke-dasharray="10 50" stroke-dashoffset="${F(-o)}" opacity=".9"/>`; }
  P['spray-' + i] = { box: [-74, 0, 148, 144], k: 2, body: `<path d="M-14 8L-70 130Q0 142 70 130L14 8Z" fill="url(#bsSprayF)"/>${st}`, defs: BUB_DEFS };
}
P['shower-hand'] = { box: [-23, -33, 46, 46], k: 3, body: `<rect x="-6" y="-30" width="12" height="28" rx="5" fill="#dfe8ec" stroke="${BR}" stroke-width="2.4"/><ellipse cy="0" rx="20" ry="9" fill="#dfe8ec" stroke="${BR}" stroke-width="2.6"/><ellipse cy="3" rx="14" ry="4" fill="#9fb2bc"/><circle cx="-7" cy="3" r="1.4" fill="#5ab0d8"/><circle cy="4" r="1.4" fill="#5ab0d8"/><circle cx="7" cy="3" r="1.4" fill="#5ab0d8"/>` };
// the hose in your hand, a piece of it: 20 long, along x from 0 (stretched to each bit of the curve); its dark edge and
// its light middle apart (all the edges drawn, then all the middles: no dark band where two pieces meet)
P['hose-o'] = { box: [-5, -5, 30, 10], k: 3, body: `<path d="M0 0H20" stroke="${BR}" stroke-width="9" stroke-linecap="round"/>` };
P['hose-i'] = { box: [-5, -5, 30, 10], k: 3, body: `<path d="M0 0H20" stroke="#dfe8ec" stroke-width="5" stroke-linecap="round"/>` };
P.sponge = { box: [-27, -19, 54, 38], k: 3, body: `<g transform="scale(1.6)">${ICON.sponge}</g>` };
P.bottle = { box: [-22, -24, 44, 56], k: 3, body: `<g transform="rotate(180) scale(1.6)">${ICON.shampoo}</g>` };
P.stream = { box: [-6, -45, 12, 46], k: 3, body: `<path d="M0 -42Q2 -22 -1 -2" stroke="#d94c8c" stroke-width="8" fill="none" stroke-linecap="round"/><path d="M0 -42Q2 -22 -1 -2" stroke="#ff7fb6" stroke-width="5" fill="none" stroke-linecap="round"/>` };
// the ear pick, its working tip at 0, 0 and its stick along x (the tip's colour as it picks up the wax: 0..4)
for (let i = 0; i < 5; i++) {
  const tip = mixCol('#ffffff', '#c98a1e', i / 4);
  P['swab-' + i] = { box: [-12, -10, 84, 20], k: 3, body: `<line x1="0" y1="0" x2="60" y2="0" stroke="${BR}" stroke-width="7" stroke-linecap="round"/><line x1="0" y1="0" x2="60" y2="0" stroke="#f6f2ea" stroke-width="4" stroke-linecap="round"/><ellipse cx="60" cy="0" rx="10" ry="7" fill="#fff" stroke="${BR}" stroke-width="2.2"/><ellipse rx="10.5" ry="7.5" fill="${tip}" stroke="${BR}" stroke-width="2.2"/><path d="M-6 -4q3 4 0 8M0 -5q3 5 0 10M6 -4q3 4 0 8" stroke="#00000026" stroke-width="1.6" fill="none"/>` };
}

const browser = await chromium.launch();
const page = await browser.newPage({ viewport: { width: 1400, height: 1200 }, deviceScaleFactor: 1 });
const list = {};
for (const [name, p] of Object.entries(P)) {
  const [x, y, w, h] = p.box, k = p.k, W = Math.ceil(w * k), H = Math.ceil(h * k);
  const inner = p.svg ? defsOf(p.svg) + bodyOf(p.svg) : `<defs>${p.defs || ''}</defs>${p.body}`;
  const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${H}" viewBox="${x} ${y} ${w} ${h}" style="font-family:Fredoka,Arial,sans-serif">${inner}</svg>`;
  await page.setContent(`<html><body style="margin:0;background:transparent">${svg}</body></html>`);
  await page.locator('svg').screenshot({ path: path.join(out, name + '.png'), omitBackground: true });
  list[name] = [x, y, w, h];
}
await browser.close();
const meta = path.join(out, 'art.json');
const old = fs.existsSync(meta) ? JSON.parse(fs.readFileSync(meta, 'utf8')) : {};
fs.writeFileSync(meta, JSON.stringify({ note: 'Cut from prototypes/bubble-scrub (the playable sketch) by tools/unity/bath-test/cut-art.mjs (2x; small pieces 3x) and rooms.mjs: stage px (1170 x 540) boxes [x, y, w, h] of each picture.', stage: [1170, 540], pieces: Object.assign(old.pieces || {}, list) }, null, 1));
console.log('cut', Object.keys(P).length, 'pictures into', out);
