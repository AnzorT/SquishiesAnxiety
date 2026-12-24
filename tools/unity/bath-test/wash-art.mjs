// Bubble Scrub's washing pictures (unity/Assets/Resources/Bath; 2026-12-24, the user: "simply pick the character in the
// tub, he will be highlighted and then he chooses either scrub or shampoo and then we play the animation"): what the
// player's hands hold and do while the animation plays (BathPlay's Wash), each drawn once here and only moved in the game
// (OPTIMIZATION.md): the hand with the soapy sponge, the hand squeezing the shampoo bottle, the bare hand that lathers
// (its mirror the other one), a soap bubble that floats off, the glow behind the one picked, the arrow over the ones to
// tap. Boxes in stage px about their own 0, 0 (BathArt.Boxes, art.json).
//   node tools/unity/bath-test/wash-art.mjs [playwright's node_modules]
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
<radialGradient id="ray" gradientUnits="userSpaceOnUse" cx="0" cy="0" r="190"><stop offset=".35" stop-color="#fff3b0" stop-opacity=".9"/><stop offset="1" stop-color="#ffe066" stop-opacity="0"/></radialGradient>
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

const P = {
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
  halo: { box: [-200, -200, 400, 400], k: 1, body: [...Array(12)].map((_, i) => `<path d="M0 0L-17 -190H17Z" transform="rotate(${i * 30})" fill="url(#ray)"/>`).join('') },
  glow: { box: [-150, -150, 300, 300], k: 1, body: `<circle r="150" fill="url(#glow)"/>` },
  tapmark: { box: [-24, -46, 48, 50], k: 3, body: `<path d="M-9 -41Q-9 -43 -7 -43H7Q9 -43 9 -41V-24H17Q21 -24 18.500 -20.500L3 -2Q0 1 -3 -2L-18.500 -20.500Q-21 -24 -17 -24H-9Z" fill="url(#arr)" ${line(3.2)}/><path d="M-4 -37V-22" stroke="#fff" stroke-width="3.600" stroke-linecap="round" opacity=".8"/>` },
};

const b = await chromium.launch(), page = await b.newPage({ viewport: { width: 500, height: 500 } });
const art = path.join(out, 'art.json'), J = JSON.parse(fs.readFileSync(art, 'utf8'));
for (const [name, p] of Object.entries(P)) {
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
console.log('drew', Object.keys(P).join(', '));
