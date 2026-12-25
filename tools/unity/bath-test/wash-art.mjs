// Bubble Scrub's washing pictures (unity/Assets/Resources/Bath; 2026-12-24, the user: "simply pick the character in the
// tub, he will be highlighted and then he chooses either scrub or shampoo and then we play the animation"): what the
// player's hands hold and do while the animation plays (BathPlay's Wash), each drawn once here and only moved in the game
// (OPTIMIZATION.md): the hand with the soapy sponge, the hand squeezing the shampoo bottle, the bare hand that lathers
// (its mirror the other one), a soap bubble that floats off, the glow behind the one picked, the arrow over the ones to
// tap. And the water gone cold (the same day: "a really clear animation that the characters are freezing ... an arm that
// points towards it"): the ice on their heads, the ice on the water, a snowflake, the frost in the screen's corners, the arm
// that points at the hot tap. Boxes in stage px about their own 0, 0 (BathArt.Boxes, art.json).
//   node tools/unity/bath-test/wash-art.mjs [playwright's node_modules] [names,to,draw]
import fs from 'node:fs'; import path from 'node:path'; import crypto from 'node:crypto'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url)), repo = path.resolve(here, '../../..');
const { chromium } = createRequire(process.argv[2] ? path.resolve(process.argv[2]) + '/' : import.meta.url)('playwright');
const out = path.join(repo, 'unity/Assets/Resources/Bath'), BR = '#4a2a18';
const line = w => `stroke="${BR}" stroke-width="${w}" stroke-linejoin="round" stroke-linecap="round"`;

const DEFS = `<radialGradient id="skin" cx=".38" cy=".3" r=".85"><stop offset="0" stop-color="#fffaf0"/><stop offset=".6" stop-color="#ffe9cc"/><stop offset="1" stop-color="#f1c795"/></radialGradient>
<linearGradient id="cuff" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#8fd8f7"/><stop offset="1" stop-color="#4fb0e4"/></linearGradient>
<linearGradient id="sp" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffec8a"/><stop offset="1" stop-color="#ffc93c"/></linearGradient>
<linearGradient id="gr" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#8fdc86"/><stop offset="1" stop-color="#57b25a"/></linearGradient>
<linearGradient id="bt" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#ffb9d6"/><stop offset=".45" stop-color="#ff94c1"/><stop offset="1" stop-color="#ec6ba4"/></linearGradient>
<radialGradient id="fb" cx=".36" cy=".32" r=".75"><stop offset="0" stop-color="#ffffff"/><stop offset=".62" stop-color="#f3fbff"/><stop offset="1" stop-color="#bfe3f5"/></radialGradient>
<radialGradient id="bub" cx=".5" cy=".5" r=".5"><stop offset="0" stop-color="#ffffff" stop-opacity="0"/><stop offset=".62" stop-color="#d9f4ff" stop-opacity=".18"/><stop offset=".84" stop-color="#ffc9ec" stop-opacity=".5"/><stop offset="1" stop-color="#8fd6ff" stop-opacity=".85"/></radialGradient>
<radialGradient id="glow"><stop offset="0" stop-color="#fff6c2" stop-opacity=".95"/><stop offset=".45" stop-color="#ffe066" stop-opacity=".7"/><stop offset=".75" stop-color="#ffcf3d" stop-opacity=".25"/><stop offset="1" stop-color="#ffcf3d" stop-opacity="0"/></radialGradient>

<linearGradient id="ice" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffffff"/><stop offset=".45" stop-color="#d8f3ff"/><stop offset="1" stop-color="#86cdf3"/></linearGradient>
<radialGradient id="fr" gradientUnits="userSpaceOnUse" cx="0" cy="0" r="186"><stop offset="0" stop-color="#eaf9ff" stop-opacity=".95"/><stop offset=".45" stop-color="#c4ebff" stop-opacity=".6"/><stop offset="1" stop-color="#a8defa" stop-opacity="0"/></radialGradient>
<linearGradient id="chr" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#8fa6b4"/><stop offset=".22" stop-color="#ffffff"/><stop offset=".5" stop-color="#dbe7ee"/><stop offset=".78" stop-color="#a9bdc9"/><stop offset="1" stop-color="#7b929f"/></linearGradient>
<linearGradient id="jetb" gradientUnits="userSpaceOnUse" x1="0" y1="0" x2="0" y2="184"><stop offset="0" stop-color="#7fd0f7" stop-opacity=".62"/><stop offset=".7" stop-color="#8fd8fa" stop-opacity=".34"/><stop offset="1" stop-color="#a8e2fb" stop-opacity="0"/></linearGradient>
<linearGradient id="arr" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffe98a"/><stop offset="1" stop-color="#ffb52e"/></linearGradient>`;
const suds = l => l.map(([x, y, r]) => `<circle cx="${x}" cy="${y}" r="${r}" fill="url(#fb)" stroke="#a9d6ec" stroke-width="1.3"/><ellipse cx="${x - r * 0.35}" cy="${y - r * 0.4}" rx="${r * 0.28}" ry="${r * 0.18}" fill="#fff"/>`).join('');

// the back of a hand, fingers up (-y), its thumb on the left, the wrist's cuff under it; about the middle of the palm
const FINGERS = [[-15, -20, 6.6, 17, -14], [-4.5, -25, 6.9, 19, -4], [6.6, -24, 6.8, 18, 6], [17, -17, 6.2, 15, 18]];
const hand = (fingers = FINGERS, thumb = true) => `<g>`
  + `<path d="M-17 22L-19 47Q0 54 19 47L17 22Z" fill="url(#cuff)" ${line(2.8)}/><path d="M-18.2 38Q0 45 18.4 38" stroke="#fff" stroke-width="3.4" fill="none" opacity=".85"/>`
  + (thumb ? `<g transform="translate(-21 2) rotate(-46)"><rect x="-7" y="-19" width="14" height="28" rx="7" fill="url(#skin)" ${line(2.8)}/></g>` : '')
  + fingers.map(([x, y, w, h, a]) => `<g transform="translate(${x} ${y + 12}) rotate(${a})"><rect x="${-w}" y="${-h}" width="${w * 2}" height="${h + 14}" rx="${w}" fill="url(#skin)" ${line(2.8)}/></g>`).join('')
  + `<path d="M-22 2C-24 -12 -10 -14 2 -14C16 -14 25 -8 24 6C23 21 14 28 1 28C-13 28 -21 18 -22 2Z" fill="url(#skin)"/>`
  + `<path d="M-22.5 0C-22 18 -13 28 1 28C14 28 23 21 24 5" fill="none" ${line(2.8)}/>`
  + `<path d="M-9 -10v7M2 -12v7M12.500 -10v7" stroke="#d9a56c" stroke-width="2" stroke-linecap="round" opacity=".7"/></g>`;

// a fern of frost from (x, y) towards `a` (rad), `l` long, its side branches shorter and shorter
const fern = (x, y, a, l, d = 0) => {
  const ex = x + Math.cos(a) * l, ey = y + Math.sin(a) * l; let s = `M${x.toFixed(1)} ${y.toFixed(1)}L${ex.toFixed(1)} ${ey.toFixed(1)}`;
  if (d < 2) for (let i = 1; i <= 5; i++) { const u = i / 6, bx = x + Math.cos(a) * l * u, by = y + Math.sin(a) * l * u, bl = l * 0.36 * (1 - u * 0.75); s += fern(bx, by, a + 0.95, bl, d + 1) + fern(bx, by, a - 0.95, bl, d + 1); }
  return s;
};
const ICE = '#4b9ccc', iline = w => `stroke="${ICE}" stroke-width="${w}" stroke-linejoin="round" stroke-linecap="round"`;
// the shower (2026-12-24, the user: "the shower thing of water doesn't look like one"; it was a small flat disc on a stick
// under a pale see-through cone, a lamp more than a shower): a chrome bell with its plate of nozzles facing down (0, 0 the
// plate's middle, where the water leaves), its handle; the same one in your hand and on the wall
const plate = () => { let s = `<ellipse rx="40" ry="12.500" fill="#e9f3f8" ${line(3)}/><ellipse cy="1" rx="33" ry="9" fill="#7f98a6"/>`;
  for (const [n, rx, ry] of [[12, 27, 6.6], [7, 16, 3.9], [1, 0, 0]]) for (let i = 0; i < n; i++) { const a = i / n * Math.PI * 2 + 0.2; s += `<ellipse cx="${(Math.cos(a) * rx).toFixed(1)}" cy="${(1 + Math.sin(a) * ry).toFixed(1)}" rx="2.300" ry="1.600" fill="#dff5ff"/>`; } return s; };
const bell = () => `<path d="M-40 0C-39 -20 -23 -27 -11 -32Q-9 -41 0 -41Q9 -41 11 -32C23 -27 39 -20 40 0Z" fill="url(#chr)" ${line(3)}/><path d="M-30 -7C-28 -16 -20 -20 -12 -24" stroke="#fff" stroke-width="5" stroke-linecap="round" fill="none"/>${plate()}`;
const tube = (d, w) => `<path d="${d}" fill="none" stroke="${BR}" stroke-width="${w + 6}" stroke-linecap="round"/><path d="${d}" fill="none" stroke="#b9cad4" stroke-width="${w}" stroke-linecap="round"/><path d="${d}" fill="none" stroke="#fff" stroke-width="${w * 0.3}" stroke-linecap="round" transform="translate(${-w * 0.2} ${-w * 0.08})" opacity=".95"/>`;
// the metal hose, along a path
const hose = d => `<path d="${d}" fill="none" stroke="${BR}" stroke-width="11" stroke-linecap="round"/><path d="${d}" fill="none" stroke="#e3ecf1" stroke-width="6.500"/><path d="${d}" fill="none" stroke="#8ea4b1" stroke-width="6.500" stroke-dasharray="1.800 3.200"/>`;
// the water: jets from the nozzles, fanning out, each a row of long drops that runs down it (three pictures, a third of a
// drop's way apart); a soft blue behind them, spatter at the foot
const JETS = [-1, -0.76, -0.5, -0.26, 0, 0.26, 0.5, 0.76, 1];
const spray = f => { let s = '<path d="M-33 3L-80 176Q0 190 80 176L33 3Z" fill="url(#jetb)"/>';
  JETS.forEach((u, j) => { const x0 = u * 31, x1 = u * 79, y0 = 7 + (1 - u * u) * 4, y1 = 164 + (j * 29 % 17), off = (j * 37 % 48) - f * 16, d = `M${x0.toFixed(1)} ${y0.toFixed(1)}L${x1.toFixed(1)} ${y1}`;
    s += `<path d="${d}" stroke="#3fa9e0" stroke-width="5.600" stroke-linecap="round" stroke-dasharray="${30 + j % 2 * 4} ${18 - j % 2 * 4}" stroke-dashoffset="${off}"/><path d="${d}" stroke="#e2f7ff" stroke-width="3.200" stroke-linecap="round" stroke-dasharray="${30 + j % 2 * 4} ${18 - j % 2 * 4}" stroke-dashoffset="${off}"/>`; });
  for (let i = 0; i < 9; i++) { const a = i * 2.399 + f * 1.3, x = -74 + i * 18.500 + Math.sin(a) * 6, y = 176 + Math.cos(a * 1.7) * 8; s += `<circle cx="${x.toFixed(1)}" cy="${y.toFixed(1)}" r="${(2.6 + (i * 7 + f * 5) % 3 * 0.7).toFixed(1)}" fill="#c9efff" stroke="#2c9bd6" stroke-width="1.500"/>`; }
  return s; };
const arms6 = d => [0, 60, 120, 180, 240, 300].map(a => `<path d="${d}" transform="rotate(${a})"/>`).join('');

const P = {
  // the ice on a freezing one's head: a cap of snow, its icicles down the forehead (0, 0: the top of the head)
  'ice-cap': { box: [-62, -30, 124, 76], k: 3, body:
    `<path d="M-51 3C-57 -11 -40 -22 -24 -18C-14 -28 6 -28 14 -20C30 -27 56 -14 51 4L47 7L42 27L36 9L30 11L24 37L17 12L10 11L5 25L-1 11L-7 11L-13 42L-20 12L-26 11L-32 28L-37 9L-42 8L-46 21Z" fill="url(#ice)" ${iline(2.8)}/>`
    + `<path d="M-42 -4C-42 -12 -32 -13 -24 -11M-10 -18C-4 -21 4 -20 8 -16" stroke="#fff" stroke-width="4" stroke-linecap="round" fill="none"/><path d="M-13.500 14V30M24 14V27M42 10V18" stroke="#fff" stroke-width="2.600" stroke-linecap="round" opacity=".85"/>` },
  // a piece of ice on the water
  'ice-floe': { box: [-38, -16, 76, 34], k: 3, body:
    `<path d="M-33 -1L-32 7L-14 14L18 13L33 5L34 -2Z" fill="#7cc4ea" ${iline(2.6)}/><path d="M-33 -2L-19 -11L7 -13L27 -8L34 -2L19 6L-13 7Z" fill="url(#ice)" ${iline(2.6)}/><path d="M-18 -5L-4 -8M8 0L20 -3" stroke="#fff" stroke-width="3" stroke-linecap="round"/>` },
  flake: { box: [-13, -13, 26, 26], k: 3, body: ((d) => `<g fill="none" stroke-linecap="round" stroke-linejoin="round"><g stroke="${ICE}" stroke-width="4.200">${arms6(d)}</g><g stroke="#ffffff" stroke-width="2.200">${arms6(d)}</g></g>`)('M0 0V-10M-3.200 -8.500L0 -5.500L3.200 -8.500') },
  // the frost in the screen's top left corner (0, 0 the corner; mirrored for the others)
  'frost': { box: [0, 0, 270, 190], k: 2, body:
    `<path d="M0 0H270V190H0Z" fill="url(#fr)"/><g fill="none" stroke="#ffffff" stroke-width="2" stroke-linecap="round" opacity=".92"><path d="${fern(0, 0, 0.62, 150)}${fern(0, 0, 0.16, 200)}${fern(0, 0, 1.3, 150)}${fern(70, 0, 0.9, 80)}${fern(0, 60, 0.35, 85)}"/></g>` },
  // the arm that points at the hot tap: its finger's tip at 0, 0, the sleeve down from it (turned in the game)
  'point-arm': { box: [-27, -5, 88, 340], k: 3, body: `<g transform="translate(16.500 42)">`
    + `<path d="M-15 34L-27 300H32L17 34Z" fill="url(#cuff)" ${line(3)}/><path d="M-17 70Q2 77 20 70M-19 100Q2 107 22.500 100M-20.500 130Q2 138 25 130M-22 160Q2 168 27 160M-23 190Q2 198 28.500 190" stroke="#fff" stroke-width="6" fill="none" opacity=".85"/>`
    + `<path d="M-18 24L-20 43Q0 50 20 43L18 24Z" fill="#ffffff" ${line(2.8)}/>`
    + `<g transform="translate(-21 4) rotate(-28)"><rect x="-7" y="-15" width="14" height="26" rx="7" fill="url(#skin)" ${line(2.8)}/></g>`
    + `<g transform="translate(-14 -8) rotate(-4)"><rect x="-7.200" y="-34" width="14.400" height="48" rx="7.200" fill="url(#skin)" ${line(2.8)}/></g>`
    + `<path d="M-22 2C-24 -12 -10 -14 2 -14C16 -14 25 -8 24 6C23 21 14 30 1 30C-13 30 -21 18 -22 2Z" fill="url(#skin)"/><path d="M-22.500 0C-22 18 -13 30 1 30C14 30 23 21 24 5" fill="none" ${line(2.8)}/>`
    + [[-1, -9], [10.500, -8], [20, -3]].map(([x, y], i) => `<rect x="${x - 6.6}" y="${y - 7}" width="13.200" height="${19 - i * 1.5}" rx="6.600" fill="url(#skin)" ${line(2.6)}/>`).join('') + `</g>` },
  // the sponge pressed on the squishy (0, 0 its middle), the hand on it from the lower right
  'wash-sponge': { box: [-52, -40, 122, 122], k: 3, body:
    `<g><rect x="-44" y="-27" width="88" height="52" rx="15" fill="url(#gr)" ${line(3)}/><path d="M-44 -4V-13Q-44 -31 -27 -31H27Q44 -31 44 -13V-4Q44 10 28 10H-28Q-44 10 -44 -4Z" fill="url(#sp)" ${line(3)}/>`
    + [[-32, -15, 4.4], [-20, -22, 2.8], [-25, -3, 3.4], [-10, -14, 3.6], [6, -23, 3], [33, -18, 3.4], [-37, -2, 2.2]].map(([x, y, r]) => `<ellipse cx="${x}" cy="${y}" rx="${r}" ry="${r * 0.8}" fill="#e2a21f"/>`).join('')
    + `<path d="M-36 -20Q-33 -26 -25 -27" stroke="#fff" stroke-width="3" stroke-linecap="round" fill="none" opacity=".9"/></g>`
    + `<g transform="translate(18 14) rotate(-38)">${hand([[-15, -18, 6.6, 15, -10], [-4.5, -22, 6.9, 16, -3], [6.6, -21, 6.8, 15, 5], [17, -15, 6.2, 13, 14]])}</g>`
    + suds([[-42, 20, 9], [-30, 27, 7], [-46, 6, 6], [-18, 26, 5.5]]) },
  // the bottle upside down over the head (0, 0 its spout's end), the hand round it from the right
  'wash-bottle': { box: [-40, -112, 130, 118], k: 3, body:
    `<path d="M-6 -2L-9 -15H9L6 -2Q0 2 -6 -2Z" fill="#fff" ${line(2.6)}/><rect x="-15" y="-27" width="30" height="13" rx="4" fill="#ffffff" ${line(2.8)}/>`
    + `<path d="M-25 -44Q-25 -28 -12 -28H12Q25 -28 25 -44V-90Q25 -105 10 -105H-10Q-25 -105 -25 -90Z" fill="url(#bt)" ${line(3)}/><path d="M-17 -92V-52" stroke="#fff" stroke-width="5" stroke-linecap="round" opacity=".65"/>`
    + `<g transform="translate(-3 -67)"><circle r="14" fill="#fff" ${line(2.2)}/><path d="M0 8C-12 0 -8 -8 -3.500 -7Q-1 -6.500 0 -3.500Q1 -6.500 3.500 -7C8 -8 12 0 0 8Z" fill="#ff5fa2"/></g>`
    + `<g transform="translate(35 -66) rotate(-82)">${hand([[-15, -18, 6.4, 13, -6], [-4.5, -20, 6.6, 14, -2], [6.6, -20, 6.500, 14, 2], [17, -17, 6, 12, 7]], false)}</g>` },
  // the shower in your hand: its handle up to the right, the hand round it from the right, the hose from its end (HOSE_AT in BathPlay)
  'shower-hand': { box: [-46, -108, 170, 126], k: 3, body: tube('M3 -36C10 -52 34 -62 70 -86', 14) + `<g transform="translate(70 -86) rotate(56)"><rect x="-9" y="-11" width="18" height="12" rx="4" fill="#e9f3f8" ${line(2.8)}/></g>` + bell()
    + `<g transform="translate(55 -61) rotate(-42)">${hand([[-15, -18, 6.4, 13, -6], [-4.5, -20, 6.6, 14, -2], [6.6, -20, 6.500, 14, 2], [17, -17, 6, 12, 7]], false)}</g>` },
  'spray-0': { box: [-92, 0, 184, 196], k: 2, body: spray(0) }, 'spray-1': { box: [-92, 0, 184, 196], k: 2, body: spray(1) }, 'spray-2': { box: [-92, 0, 184, 196], k: 2, body: spray(2) },
  // a piece of its hose, 20 long along x from 0 (stretched to each bit of the curve): the dark edges, then the ribbed metal
  'hose-o': { box: [-7, -7, 34, 14], k: 3, body: `<path d="M0 0H20" stroke="${BR}" stroke-width="11" stroke-linecap="round"/>` },
  'hose-i': { box: [-7, -7, 34, 14], k: 3, body: `<path d="M0 0H20" stroke="#e3ecf1" stroke-width="6.500" stroke-linecap="round"/><path d="M2.500 -3.200V3.200M7.500 -3.200V3.200M12.500 -3.200V3.200M17.500 -3.200V3.200" stroke="#8ea4b1" stroke-width="1.900"/>` },
  // on the wall: its rail, the holder on it and the hose's outlet; and the shower hung there, its hose looped down
  shower: { box: [846, 88, 44, 232], k: 2, body: tube('M868 104V300', 7) + [104, 300].map(y => `<circle cx="868" cy="${y}" r="10" fill="url(#chr)" ${line(3)}/>`).join('') + `<rect x="855" y="160" width="26" height="20" rx="7" fill="url(#chr)" ${line(3)}/><rect x="860" y="304" width="16" height="11" rx="3" fill="#e9f3f8" ${line(2.6)}/>` },
  'shower-head': { box: [764, 92, 136, 272], k: 2, body: hose('M851 214C846 300 838 356 862 354C880 352 869 330 868 316') + tube('M811 116C836 112 852 134 851 206', 12) + `<rect x="841" y="203" width="20" height="12" rx="4" fill="#e9f3f8" ${line(2.8)}/><rect x="842" y="161" width="20" height="18" rx="6" fill="#dbe7ee" ${line(2.8)}/><g transform="translate(804 142) rotate(16) scale(.8)">${bell()}</g>` },
  'wash-hand': { box: [-42, -54, 80, 108], k: 3, body: hand() + suds([[-12, -39, 6], [3, -45, 7.5], [17, -36, 5.5], [-30, -14, 5]]) },
  bubble: { box: [-22, -22, 44, 44], k: 3, body: `<circle r="20" fill="url(#bub)" stroke="#ffffff" stroke-width="1.6" stroke-opacity=".9"/><path d="M-13.500 -5A14 14 0 0 1 -4 -13.500" stroke="#fff" stroke-width="4" stroke-linecap="round" fill="none"/><circle cx="8.500" cy="10" r="2.200" fill="#fff"/>` },
  glow: { box: [-150, -150, 300, 300], k: 1, body: `<circle r="150" fill="url(#glow)"/>` },
  tapmark: { box: [-24, -46, 48, 50], k: 3, body: `<path d="M-9 -41Q-9 -43 -7 -43H7Q9 -43 9 -41V-24H17Q21 -24 18.500 -20.500L3 -2Q0 1 -3 -2L-18.500 -20.500Q-21 -24 -17 -24H-9Z" fill="url(#arr)" ${line(3.2)}/><path d="M-4 -37V-22" stroke="#fff" stroke-width="3.600" stroke-linecap="round" opacity=".8"/>` },
};

const b = await chromium.launch(), page = await b.newPage({ viewport: { width: 500, height: 500 } });
const art = path.join(out, 'art.json'), J = JSON.parse(fs.readFileSync(art, 'utf8'));
const only = process.argv[3]?.split(',');
for (const [name, p] of Object.entries(P)) {
  if (only && !only.includes(name)) continue;
  const [x, y, w, h] = p.box, W = w * p.k, H = h * p.k;
  await page.setContent(`<body style="margin:0;background:transparent"><svg xmlns="http://www.w3.org/2000/svg" width="${W}" height="${H}" viewBox="${x} ${y} ${w} ${h}" style="display:block"><defs>${DEFS}</defs>${p.body}</svg></body>`);
  const f = path.join(out, name + '.png');
  await page.setViewportSize({ width: W, height: H });
  await page.screenshot({ path: f, omitBackground: true, clip: { x: 0, y: 0, width: W, height: H } });
  if (!fs.existsSync(f + '.meta')) fs.writeFileSync(f + '.meta', `fileFormatVersion: 2\nguid: ${crypto.randomBytes(16).toString('hex')}\n`);
  J.pieces[name] = p.box;
}
await b.close();
fs.writeFileSync(art, JSON.stringify(J, null, 1) + (fs.readFileSync(art, 'utf8').endsWith('\n') ? '\n' : ''));
console.log('drew', (only || Object.keys(P)).join(', '));
