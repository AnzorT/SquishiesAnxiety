// Shh! Sleepover's small pictures for Unity (2026-12-08, the choreography port: SleepPlay / SleepSquad), drawn once at
// 2x into unity/Assets/Resources/Sleep (each with a guid-only .meta: ProjectSetup imports Sleep/ flat, no mipmaps):
//   - from the prototype's own page (prototypes/sleepover/index.html): the door without its sign (seen from behind once
//     it's swung open), without its knob (the knob turns on its own while the handle's tried), the knob;
//   - the canvas effects as squad.js / view.js draw them: a feather, the swoosh's triangle, a hit's lines (three states,
//     big and small: their width shrinks as they grow), a thrown pillow in each colour (CAST size 146), the shadow on the
//     mattress, each of the five's paws on the quilt's edge, the snorer's bubble, Mama's steam puff.
// Boxes in stage px [x, y, w, h] (the picture is w x h at 2x): printed, and SleepPlay's numbers are these.
//   node tools/unity/bedroom-test/cut-art.mjs        (Playwright: NODE_PATH to a node_modules with it, as frames.mjs)
import fs from 'node:fs'; import path from 'node:path'; import crypto from 'node:crypto'; import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const out = path.resolve(here, '../../../unity/Assets/Resources/Sleep');
const { chromium } = createRequire(import.meta.url)('playwright');
const S = 2, BR = '#4a2a18', only = process.argv[2] ? new RegExp(process.argv[2]) : null;
const b = await chromium.launch();
const meta = f => { const m = f + '.meta'; if (!fs.existsSync(m)) fs.writeFileSync(m, `fileFormatVersion: 2\nguid: ${crypto.randomBytes(16).toString('hex')}\n`); };

// ---- the door, from the page ----------------------------------------------------------------------------------------
if (!only || only.test('door-nosign door-noknob knob')) {
  const p = await b.newPage({ viewport: { width: 1192, height: 562 }, deviceScaleFactor: S });
  await p.goto('file:///' + path.resolve(here, '../../../prototypes/sleepover/index.html').replace(/\\/g, '/'));
  await p.waitForTimeout(800);
  // a night begun (the cards' camera slides the room aside), its rules held still, the lights on (the door undimmed)
  await p.evaluate(() => { const S = window.__sl; S.begin(0); S.G.step = () => {}; S.hold = true; S.G.hold = true; });
  await p.waitForTimeout(2500);
  const cut = async (name, show, box) => {
    await p.evaluate(show => {
      document.body.style.background = 'transparent'; document.documentElement.style.background = 'transparent';
      const s = document.getElementById('s'); s.style.background = 'transparent'; document.getElementById('box').style.boxShadow = 'none'; document.getElementById('fit').style.background = 'transparent';
      const knob = document.getElementById('knob'), door = knob.closest('div');
      s.querySelectorAll('*').forEach(e => { e.style.visibility = 'hidden'; });
      door.querySelectorAll('*').forEach(e => { e.style.visibility = 'visible'; });
      door.style.visibility = 'visible';
      const svg = door.querySelector('svg');
      if (!show.includes('panel')) [...svg.children].forEach(e => { if (e.id !== 'knob') e.style.visibility = 'hidden'; });
      if (!show.includes('knob')) [knob, ...knob.querySelectorAll('*')].forEach(e => { e.style.visibility = 'hidden'; });
      const sign = document.getElementById('sign'); sign.style.visibility = show.includes('sign') ? 'visible' : 'hidden';
      sign.querySelectorAll('*').forEach(e => { e.style.visibility = show.includes('sign') ? 'visible' : 'hidden'; });
    }, show);
    await p.waitForTimeout(100);
    const r = await p.evaluate(() => { const q = document.getElementById('s').getBoundingClientRect(); return [q.left, q.top]; });
    const f = path.join(out, name + '.png');
    await p.screenshot({ path: f, omitBackground: true, clip: { x: r[0] + box[0], y: r[1] + box[1], width: box[2], height: box[3] } });
    meta(f); console.log(name, JSON.stringify(box));
  };
  await cut('door-nosign', ['panel', 'knob'], [949.5, 83.5, 151, 214]);
  await cut('door-noknob', ['panel', 'sign'], [949.5, 83.5, 151, 214]);
  await cut('knob', ['knob'], [958, 182, 40, 20]);
  await p.close();
}

// ---- the effects, drawn as SVG ----------------------------------------------------------------------------------------
const pics = {};
pics['fx-feather'] = [[-12, -19, 24, 40], '<path d="M0 14C-9 6-8-9 0-16C8-9 9 6 0 14Z" fill="#fff" stroke="#b9a6c9" stroke-width="1.6"/><path d="M0 18V-10M0 4l-4-4M0 0l4-4M0-4l-3-3" stroke="#b9a6c9" stroke-width="1.3" fill="none" stroke-linecap="round" stroke-linejoin="round"/>'];
pics['fx-tri'] = [[0, 0, 32, 32], '<path d="M0 0H32L0 32Z" fill="#fff"/>'];
pics['fx-shadow'] = [[-52, -12, 104, 24], '<ellipse rx="50" ry="10" fill="#4a2a7a"/>'];
for (const [k, R, pad] of [['b', 44, 50], ['s', 30, 36]])
  for (let j = 0; j < 3; j++) {
    const u = (j + 0.5) / 3, w = (5 * (1 - u) + 1) / (0.35 + 0.65 * u);
    let d = ''; for (let i = 0; i < 8; i++) { const a = (i * Math.PI) / 4 + 0.3; d += `M${(Math.cos(a) * R * 0.55).toFixed(2)} ${(Math.sin(a) * R * 0.55).toFixed(2)}L${(Math.cos(a) * R).toFixed(2)} ${(Math.sin(a) * R).toFixed(2)}`; }
    pics[`fx-hit-${k}${j}`] = [[-pad, -pad, 2 * pad, 2 * pad], `<path d="${d}" stroke="#fff" stroke-width="${w.toFixed(2)}" stroke-linecap="round" fill="none"/>`];
  }
const PC = [['#fffaf2', '#e9def5'], ['#ffe6f1', '#f6c9de'], ['#fff3c9', '#f2dd9a'], ['#e4f4ff', '#b9dcf5'], ['#e8f7dc', '#c5e3ae']];
const pilD = (w, h) => `M${-w / 2} ${-h / 2} Q0 ${-h / 2 - 5} ${w / 2} ${-h / 2} Q${w / 2 + 6} 0 ${w / 2} ${h / 2} Q0 ${h / 2 + 6} ${-w / 2} ${h / 2} Q${-w / 2 - 6} 0 ${-w / 2} ${-h / 2}Z`;
const pil = (w, h, r, c, c2) => `<g transform="rotate(${r})"><path d="${pilD(w, h)}" fill="${c}" stroke="${BR}" stroke-width="2.6" stroke-linejoin="round"/><path d="M${-w / 2 + w * .07} ${h / 2 - h * .11} Q0 ${h / 2} ${w / 2 - w * .07} ${h / 2 - h * .11} Q${w / 2} 2 ${w / 2 - w * .05} ${-h / 2 + h * .15} Q${w / 2 - w * .08} ${h / 4} ${-w / 2 + w * .07} ${h / 2 - h * .11}" fill="${c2}" opacity=".9"/></g>`;
PC.forEach((c, i) => { pics['fx-pillow-' + i] = [[-26, -36, 52, 72], pil(43 * 146 * 0.0096, 27 * 146 * 0.0104, 90, c[0], c[1])]; });
const PAW = { duchess: ['#f3effa', '#6f6790'], nibbles: ['#f9bfca', '#8a4a5a'], mittens: ['#f4b878', '#7a4a1c'], biscuit: ['#e9b878', '#7a4a1c'], bao: ['#fdf6ea', '#7d6a52'] };
for (const k in PAW) pics['fx-paws-' + k] = [[-33, -14, 66, 28], [-1, 1].map(s => `<g transform="translate(${s * 21} 0) rotate(${s * 8})"><path d="M-9 -6Q-10 9 0 10Q10 9 9 -6Q6 -11 0 -11Q-6 -11 -9 -6Z" fill="${PAW[k][0]}" stroke="${PAW[k][1]}" stroke-width="2.2"/><path d="M-3.4 4.4v3.4M3.4 4.4v3.4" stroke="${PAW[k][1]}" stroke-width="1.8" stroke-linecap="round"/></g>`).join('')];
pics['fx-bubble'] = [[-17, -17, 34, 34], '<circle r="15" fill="#dff1ff" fill-opacity=".69" stroke="#8fb8e0" stroke-width="1.6"/><circle cx="-5.25" cy="-5.25" r="3.3" fill="#fff"/>'];
pics['fx-puff'] = [[-16, -16, 32, 32], '<circle r="14" fill="#fff" stroke="#8a7a9a" stroke-width="1.6"/>'];

// ---- the quilt (squad.js drawQuilt), as pieces SleepPlay moves without drawing again ------------------------------------
// Its top line runs through 11 points (the mattress's corner, each place, half way between two): each of the 10 pieces
// between two points is drawn here with that stretch of line flat (y 0, x 0..W: W its width as the quilt lies down, the
// end ones as everything's down too) and is sheared onto its two points (and, the end ones, stretched to their width):
// the turned-down sheet (B 25 deep under a place, 23 half way and at the ends), its stitch line, the quilted purple under
// it 140 deep (a crease down from each half way point; the 4 stars near the top as they sit when the quilt is up), cut at
// the hem's top by SleepPlay. Under the hem: the quilt's front, fixed (its fill fading in over its top 6, the creases'
// ends, the other 8 stars, the scalloped hem and its outline). The sides: a purple triangle and the sheet's corner over
// it (stretched to the side's line), the side's outline. The puff's highlight over a place with somebody in it.
const QT = [358, 478, 519, 560, 601, 642, 682, 722, 762, 802, 922], QD = j => (j % 2 ? 25 : 23), QDEEP = 140;
const QL = '#a898f4', QL2 = '#7a68d4', mixq = t => '#' + [[0xa8, 0x7a], [0x98, 0x68], [0xf4, 0xd4]].map(([a, z]) => Math.round(a + (z - a) * t).toString(16).padStart(2, '0')).join('');
const STAR = (x, y, sx = 1) => `<path transform="translate(${x} ${y}) scale(${(0.62 * sx).toFixed(3)} .62)" d="M0-11l3 7 8 .6-6 5 2 8-7-4-7 4 2-8-6-5 8-.6z" fill="#ffe27a"/>`;
const QSTAR = { 0: [33, 81, 1.5], 2: [33, 86, 1], 6: [22, 85, 1], 9: [78, 80, 1.5] };
for (let k = 0; k < 10; k++) {
  const W = QT[k + 1] - QT[k], L = k === 0 ? 0 : 2, R = k === 9 ? 0 : 1, dL = QD(k), dR = QD(k + 1), x0 = -L, x1 = W + R;
  const dAt = x => dL + (dR - dL) * x / W;
  let s = `<defs><linearGradient id="qg" gradientUnits="userSpaceOnUse" x1="0" y1="0" x2="0" y2="146"><stop offset="0" stop-color="${QL}"/><stop offset="1" stop-color="${QL2}"/></linearGradient></defs>`;
  s += `<rect x="${x0}" y="0" width="${x1 - x0}" height="${QDEEP}" fill="url(#qg)"/>`;
  if (k >= 2 && k <= 8 && k % 2 === 0) s += `<path d="M0 37V${QDEEP + 4}" stroke="#6150b8" stroke-width="3" stroke-linecap="round" fill="none" opacity=".65"/>`;
  if (QSTAR[k]) s += STAR(...QSTAR[k]);
  s += `<path d="M${x0} 0H${x1}V${dAt(x1).toFixed(2)}L${x0} ${dAt(x0).toFixed(2)}Z" fill="#fffaf2"/>`;
  s += `<path d="M${x0} ${dAt(x0).toFixed(2)}L${x1} ${dAt(x1).toFixed(2)}" stroke="${BR}" stroke-width="2.6" fill="none"/>`;
  if (k >= 1 && k <= 8) s += `<path d="M${x0} 18H${x1}" stroke="#e6d8c2" stroke-width="3" fill="none"/>`;
  s += `<path d="M${x0} -0.35H${x1}" stroke="${BR}" stroke-width="3.3" fill="none"/>`;
  pics['quilt-' + k] = [[x0, -3, x1 - x0, QDEEP + 3], s];
}
{
  const hem = 'Q948 478 924 484 Q880 470 840 486 Q780 470 730 488 Q660 472 600 488 Q540 470 480 486 Q420 470 356 484 Q334 478 346 446';
  let s = `<defs><linearGradient id="qf" gradientUnits="userSpaceOnUse" x1="0" y1="440" x2="0" y2="488"><stop offset="0" stop-color="${mixq(0.625)}" stop-opacity="0"/><stop offset=".125" stop-color="${mixq(0.67)}"/><stop offset="1" stop-color="${QL2}"/></linearGradient></defs>`;
  s += `<path d="M346 446L478 440H802L936 446${hem}Z" fill="url(#qf)"/>`;
  s += [[519, 508], [601, 598], [682, 686], [762, 780]].map(([m, bx]) => `<path d="M${m} 438Q${m} 452 ${bx} 476" stroke="#6150b8" stroke-width="3" fill="none" stroke-linecap="round" opacity=".65"/>`).join('');
  s += [[476, 444], [626, 450], [784, 448], [820, 472], [400, 464], [580, 470], [740, 468], [890, 460]].map(p => STAR(p[0], p[1])).join('');
  s += `<path d="M936 446${hem}" stroke="${BR}" stroke-width="4" stroke-linejoin="round" stroke-linecap="round" fill="none"/>`;
  pics['quilt-front'] = [[326, 425, 632, 68], s];
}
pics['quilt-side'] = [[0, 0, 33, 32], `<defs><linearGradient id="qs" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="${QL}"/><stop offset="1" stop-color="${mixq(0.63)}"/></linearGradient></defs><path d="M32 0L0 32H33V0Z" fill="url(#qs)"/>`];
pics['quilt-side-sheet'] = [[0, 0, 33, 34], `<path d="M32 0L0 32H33V0Z" fill="#fffaf2"/><path d="M0 32H33" stroke="${BR}" stroke-width="3.6" fill="none"/>`];
pics['quilt-bar'] = [[0, -2, 64, 4], `<rect x="0" y="-2" width="64" height="4" fill="${BR}"/>`];
pics['quilt-bump'] = [[-29, -15, 58, 18], '<path d="M-26 0Q0 -24 26 0" stroke="#c9bdfb" stroke-width="4.5" stroke-linecap="round" fill="none"/>'];
// the door's frame (view.js frame: in the room picture too, drawn again over the night so it's darkened as the door is)
pics['frame'] = [[937, 71, 176, 226], `<rect x="939" y="73" width="172" height="222" rx="5" fill="#fbf6ea" stroke="${BR}" stroke-width="3"/>`];
{
  const p = await b.newPage({ viewport: { width: 1000, height: 400 }, deviceScaleFactor: S });
  for (const name in pics) {
    if (only && !only.test(name)) continue;
    const [box, body] = pics[name];
    await p.setContent(`<html><body style="margin:0;background:transparent"><svg xmlns="http://www.w3.org/2000/svg" width="${box[2]}" height="${box[3]}" viewBox="${box.join(' ')}" style="display:block">${body}</svg></body></html>`);
    const f = path.join(out, name + '.png');
    await p.screenshot({ path: f, omitBackground: true, clip: { x: 0, y: 0, width: box[2], height: box[3] } });
    meta(f); console.log(name, JSON.stringify(box));
  }
}
await b.close();

// ---- the door swung open, in strips --------------------------------------------------------------------------------------
// SleepPlay draws the open door as 12 vertical strips, each placed where perspective puts it, and each in two halves (the
// top half sheared so the door's top edge is a straight line, the bottom half so its bottom edge is): its own small
// picture each, cut from door / door-nosign (2x: 302 x 428), so no strip is drawn over the whole door's area and cut.
// The strips' edges (2x px) are SleepPlay.DoorCut; the halves meet at the door's middle (2x row 214) and overlap 2 px.
if (!only || only.test('door-s door-nosign-s')) {
  const { PNG } = createRequire(import.meta.url)('pngjs');
  const CUT = [0, 25, 50, 76, 101, 126, 151, 176, 201, 227, 252, 277, 302];
  for (const v of ['door', 'door-nosign']) {
    const src = PNG.sync.read(fs.readFileSync(path.join(out, v + '.png')));
    for (let i = 0; i < 12; i++)
      for (const [h, y0, y1] of [['t', 0, 218], ['b', 210, 428]]) {
        const w = CUT[i + 1] - CUT[i], o = new PNG({ width: w, height: y1 - y0 });
        for (let y = y0; y < y1; y++) src.data.copy(o.data, (y - y0) * w * 4, (y * src.width + CUT[i]) * 4, (y * src.width + CUT[i] + w) * 4);
        const f = path.join(out, `${v}-s${i}${h}.png`); fs.writeFileSync(f, PNG.sync.write(o)); meta(f);
      }
    console.log(v, 'strips: 24');
  }
}
