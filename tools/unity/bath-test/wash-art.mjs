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
