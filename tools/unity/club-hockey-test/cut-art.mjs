// Air Hockey's pictures (unity/Assets/Resources/Club/Hockey), cut from the owner's sketch (prototypes/air-hockey/index.html)
// at 2x (the A15's 2340 x 1080 px is the sketch's 1170 x 540 stage at 2x), drawn by the sketch's own code in Chrome:
//   bg-<rival>       the club backdrop with its set dressing (buildBg0 + dress: shelves, bulbs, lanterns, the dim signs, the
//                    marquee's box), the whole stage
//   table-<rival>    the table (bg2: LED glow under the rails, the surface, the lines, the rails, both goals, the LED channel),
//                    cut to what it covers
//   sign-<rival>-<i> the two neon signs (signSpr), flickered over the backdrop
//   me-<colour>-<b>, om-<rival>-<b>, puck-<b>   our mallet, the rival's mallet and the puck as the sketch draws them
//                    (cyl / dome / shadow) at 13 depths along the table (HockeyArt.Bucket): a frame scales the nearest
//   atlas            the glows and little sprites the arena's lights are made of, white (tinted by the mesh's colours) or as drawn
//   crowd-<fan>-<n>  Mittens's six fans posed by their own rigs (rigs.js: crowdBuild), 15 cells each (ready, cheer x4,
//                    excited x4, yay x4, sad x2), at 288 px (the sketch's 192)
// It also writes Games/Club/Hockey/HockeyArtData.cs: every picture's box (stage px), the atlas's cells, the fans' ground.
//   node tools/unity/club-hockey-test/cut-art.mjs <playwright's node_modules>
import fs from 'node:fs'; import path from 'node:path'; import crypto from 'node:crypto'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const repo = path.resolve(here, '../../..');
const req = createRequire(path.resolve(process.argv[2] || '.') + '/');
const { chromium } = req('playwright');
const out = path.join(repo, 'unity/Assets/Resources/Club/Hockey');
const sketch = path.join(repo, 'prototypes/air-hockey/index.html');
fs.mkdirSync(out, { recursive: true });

const guid = () => crypto.randomBytes(16).toString('hex');
function meta(file) { const m = file + '.meta'; if (!fs.existsSync(m)) fs.writeFileSync(m, `fileFormatVersion: 2\nguid: ${guid()}\n`); }
function folderMeta(dir) { const m = dir + '.meta'; if (!fs.existsSync(m)) fs.writeFileSync(m, `fileFormatVersion: 2\nguid: ${guid()}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`); }
folderMeta(path.join(repo, 'unity/Assets/Resources/Club')); folderMeta(out);
function save(name, dataUrl) { const f = path.join(out, name + '.png'); fs.writeFileSync(f, Buffer.from(dataUrl.split(',')[1], 'base64')); meta(f); }

// the sketch, with the crowd's cells at 288 px (its pennants scaled with them)
let html = fs.readFileSync(sketch, 'utf8');
html = html.replace('const CELL=192', 'const CELL=288').replace("g.translate(x,y);g.rotate(lean);g.strokeStyle='#e8d7b0'", "g.translate(x,y);g.scale(CELL/192,CELL/192);g.rotate(lean);g.strokeStyle='#e8d7b0'");
if (!html.includes('const CELL=288') || !html.includes('g.scale(CELL/192')) throw new Error('the sketch changed: crowd patch failed');
// (a copy beside nothing: its rigs.js read from the sketch's folder)
const fileUrl = f => 'file:///' + f.split(path.sep).join('/');
html = html.replace('<head>', '<head><base href="' + fileUrl(path.dirname(sketch)) + '/">');
const page = path.join(fs.mkdtempSync(path.join((await import('node:os')).tmpdir(), 'hockey-')), 'index.html');
fs.writeFileSync(page, html);
const pageUrl = fileUrl(page);

const b = await chromium.launch();
const p = await b.newPage({ viewport: { width: 1170, height: 540 }, deviceScaleFactor: 2 });
p.on('pageerror', e => console.log('page error', e.message));
await p.goto(pageUrl);
await p.waitForTimeout(800);
const q = await p.evaluate(() => q);
if (q !== 2) throw new Error('q = ' + q);
const boxes = {}, rivals = ['mittens', 'bao', 'peachy', 'ribbit', 'tutti'];

// a canvas's opaque box (px), and its picture cut to it
const cutJs = `(c, pad) => { const g = c.getContext('2d'), d = g.getImageData(0, 0, c.width, c.height).data; let x0 = c.width, y0 = c.height, x1 = -1, y1 = -1;
  for (let y = 0; y < c.height; y++) for (let x = 0; x < c.width; x++) if (d[(y * c.width + x) * 4 + 3] > 1) { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
  if (x1 < 0) return null; x0 = Math.max(0, x0 - pad); y0 = Math.max(0, y0 - pad); x1 = Math.min(c.width - 1, x1 + pad); y1 = Math.min(c.height - 1, y1 + pad);
  x0 -= x0 % 2; y0 -= y0 % 2; let w = x1 - x0 + 1, h = y1 - y0 + 1; w += w % 2; h += h % 2; w = Math.min(w, c.width - x0); h = Math.min(h, c.height - y0);
  const o = document.createElement('canvas'); o.width = w; o.height = h; o.getContext('2d').drawImage(c, -x0, -y0); return { x: x0, y: y0, w, h, url: o.toDataURL('image/png') } }`;
await p.evaluate(`window.__cut = ${cutJs}`);

// ---- each rival's room and table, signs ------------------------------------------------------------------------------
for (const k of rivals) {
  const r = await p.evaluate(k => { dif = k; buildBg(); const t = __cut(bg2, 2);
    return { bg: bg.toDataURL('image/png'), t, signs: S.sg.map(s => ({ x: s.x, y: s.y, url: s.c.toDataURL('image/png') })) }; }, k);
  save('bg-' + k, r.bg); boxes['bg-' + k] = [0, 0, 1170, 540];
  save('table-' + k, r.t.url); boxes['table-' + k] = [r.t.x / q, r.t.y / q, r.t.w / q, r.t.h / q];
  r.signs.forEach((s, i) => { save(`sign-${k}-${i}`, s.url); boxes[`sign-${k}-${i}`] = [s.x, s.y, 110, 110]; });
  console.log('room', k);
}

// ---- the mallets and the puck at 13 depths (d = a + CB = 1080 x 1.06^i) -----------------------------------------------
const buckets = []; for (let i = 0; i < 13; i++) buckets.push(1080 * Math.pow(1.06, i));
async function piece(name, i, kind, arg) {
  const r = await p.evaluate(([d, kind, arg]) => {
    const c = document.createElement('canvas'); c.width = 1170 * q; c.height = 540 * q; const g = c.getContext('2d'); g.setTransform(q, 0, 0, q, 0, 0);
    const a = d - CB, sv = X; X = g;
    if (kind === 'puck') { puck.x = a; puck.y = CY; puck.show = true; puck.fade = 1; puckDraw(); }
    else if (kind === 'me') { colI = arg; const mc = myMallet(); malletDraw({ x: a, y: CY }, mc[0], mc[1], mc[2]); }
    else { const om = TH[arg].om; malletDraw({ x: a, y: CY }, om[0], om[1], om[2]); }
    X = sv; const t = __cut(c, 2); return { t, ax: PXs(a, 0), ay: PYs(a, 0) };
  }, [buckets[i], kind, arg]);
  save(name, r.t.url);
  boxes[name] = [r.t.x / q - r.ax, r.t.y / q - r.ay, r.t.w / q, r.t.h / q];
}
// (our mallet stays on our half: d 1125-1572; the rival's on its: 1628-2075; the puck anywhere)
for (let i = 0; i < 13; i++) await piece('puck-' + i, i, 'puck');
for (let c = 0; c < 6; c++) for (let i = 0; i <= 7; i++) await piece(`me-${c}-${i}`, i, 'me', c);
for (const k of rivals) for (let i = 6; i <= 12; i++) await piece(`om-${k}-${i}`, i, 'om', k);
await p.evaluate(() => { puck.x = CX; puck.y = CY; colI = 0; });
console.log('mallets and puck');

// ---- the atlas: the arena's glows (white, tinted by the mesh) and little sprites ---------------------------------------
const atlas = await p.evaluate(() => {
  const c = document.createElement('canvas'); c.width = 1024; c.height = 512; const g = c.getContext('2d'), cells = {};
  const rad = (name, x, y, n, stops) => { const r = g.createRadialGradient(x + n / 2, y + n / 2, 0, x + n / 2, y + n / 2, n / 2); for (const [o, a] of stops) r.addColorStop(o, 'rgba(255,255,255,' + a + ')'); g.fillStyle = r; g.fillRect(x, y, n, n); cells[name] = [x, y, n, n]; };
  // glowSpr split in two: the coloured halo (to .27 solid) and the white core over it (glowSpr's .15 / .27 stops)
  rad('halo', 0, 0, 96, [[0, 1], [.27, 1], [.42, .55], [.7, .12], [1, 0]]);
  rad('core', 96, 0, 96, [[0, 1], [.15, .95], [.27, 0], [1, 0]]);
  rad('soft', 192, 0, 192, [[0, .9], [.45, .35], [1, 0]]);
  // st4: the four-point twinkle
  g.save(); g.translate(384, 0); g.scale(2, 2); g.fillStyle = '#fff'; g.beginPath(); g.moveTo(12, 0); g.quadraticCurveTo(12, 12, 24, 12); g.quadraticCurveTo(12, 12, 12, 24); g.quadraticCurveTo(12, 12, 0, 12); g.quadraticCurveTo(12, 12, 12, 0); g.fill(); g.restore(); cells.star4 = [384, 0, 48, 48];
  // the firefly (as drawn: coloured)
  { const r = g.createRadialGradient(456, 24, 0, 456, 24, 24); r.addColorStop(0, 'rgba(255,255,230,1)'); r.addColorStop(.25, 'rgba(210,255,110,.9)'); r.addColorStop(1, 'rgba(150,255,90,0)'); g.fillStyle = r; g.fillRect(432, 0, 48, 48); cells.fire = [432, 0, 48, 48]; }
  g.fillStyle = '#fff'; g.fillRect(480, 0, 16, 16); cells.sq = [484, 4, 8, 8];
  g.beginPath(); g.ellipse(400, 60, 12, 6.8, 0, 0, Math.PI * 2); g.fill(); cells.petal = [386, 51, 28, 18];
  // Tutti's candies (fxSetup: lollipop, star, wrapped candy, heart), as drawn
  { const cs = ['#ff5fa8', '#3fb8f0', '#ffd23f', '#8fe05a']; g.save(); g.translate(0, 192); g.scale(2, 2); g.translate(24, 24);
    g.fillStyle = '#fff'; g.fillRect(-1.5, 6, 3, 18); g.fillStyle = cs[0]; g.beginPath(); g.arc(0, -3, 15, 0, Math.PI * 2); g.fill(); g.strokeStyle = '#fff'; g.lineWidth = 3; g.beginPath(); for (let a = 0; a < 9; a += .3) { const r = a * 1.6; g.lineTo(Math.cos(a) * r, -3 + Math.sin(a) * r); } g.stroke();
    g.translate(48, 0); g.fillStyle = cs[2]; g.beginPath(); for (let i = 0; i < 10; i++) { const a = -Math.PI / 2 + i * Math.PI / 5, r = i % 2 ? 8 : 19; g.lineTo(Math.cos(a) * r, Math.sin(a) * r); } g.closePath(); g.fill();
    g.translate(48, 0); g.fillStyle = cs[1]; g.beginPath(); g.ellipse(0, 0, 10, 8, 0, 0, Math.PI * 2); g.fill(); g.beginPath(); g.moveTo(-9, 0); g.lineTo(-20, -9); g.lineTo(-20, 9); g.moveTo(9, 0); g.lineTo(20, -9); g.lineTo(20, 9); g.fill(); g.strokeStyle = '#fff'; g.lineWidth = 2; g.beginPath(); g.moveTo(-3, -7); g.lineTo(-3, 7); g.stroke();
    g.translate(48, 0); g.fillStyle = cs[3]; g.beginPath(); g.moveTo(0, 16); g.bezierCurveTo(-26, -2, -12, -20, 0, -7); g.bezierCurveTo(12, -20, 26, -2, 0, 16); g.fill(); g.restore();
    for (let i = 0; i < 4; i++) cells['cand' + i] = [i * 96, 192, 96, 96]; }
  // Tutti's laser beam (white, its hue from the mesh): .9 at the top to 0
  { const r = g.createLinearGradient(0, 4, 0, 504); r.addColorStop(0, 'rgba(255,255,255,.9)'); r.addColorStop(1, 'rgba(255,255,255,0)'); g.fillStyle = r; g.beginPath(); g.moveTo(980 + 14, 4); g.lineTo(980 + 22, 4); g.lineTo(980 + 36, 504); g.lineTo(980, 504); g.fill(); cells.beam = [980, 4, 36, 500]; }
  return { url: c.toDataURL('image/png'), cells };
});
save('atlas', atlas.url);
console.log('atlas');

// ---- the crowd: each fan's 15 cells (crowdBuild, as the match screen makes them) --------------------------------------
await p.evaluate(async () => { crowdFree(); await crowdBuild(); });
const crowd = await p.evaluate(() => crowd.map(m => ({ k: m.k, ok: m.ok, G: m.G, cells: m.ok ? Array.from({ length: CNF }, (_, i) => { const c = document.createElement('canvas'); c.width = c.height = CELL; c.getContext('2d').drawImage(m.sh, -i * CELL, 0); return c.toDataURL('image/png'); }) : [] })));
const crowdG = {};
for (const m of crowd) { if (!m.ok) throw new Error('crowd ' + m.k); crowdG[m.k] = m.G; m.cells.forEach((u, i) => save(`crowd-${m.k}-${i}`, u)); }
await p.evaluate(() => crowdFree());
console.log('crowd', Object.keys(crowdG).join(' '));

// (the CLUB GAMES card's poster: since 2026-12-11 a poster card, Resources/Posters/club-hockey, made by
// tools/unity/game-posters: export-club-scenes.mjs + make-posters.py)
await b.close();

// ---- HockeyArtData.cs ------------------------------------------------------------------------------------------------
const F = v => (Math.round(v * 1000) / 1000).toString();
let cs = `// Made by tools/unity/club-hockey-test/cut-art.mjs (do not edit): Air Hockey's pictures (Resources/Club/Hockey), each one's
// box in stage px (the sketch's 1170 x 540): the rooms and tables where they lie, the mallets and the puck about the point
// they stand on at their depth (Buckets: d = a + CB), the atlas's cells (px of atlas.png, 1024 x 512), the fans' ground
// (their rig's G). Pure C#.
using System.Collections.Generic;

namespace SquishSquad.Games.Club.Hockey
{
    public static class HockeyArtData
    {
        public static readonly double[] Buckets = { ${buckets.map(F).join(', ')} };
        public static readonly Dictionary<string, double[]> Box = new Dictionary<string, double[]>
        {
${Object.entries(boxes).map(([k, v]) => `            ["${k}"] = new double[] { ${v.map(F).join(', ')} },`).join('\n')}
        };
        public static readonly Dictionary<string, int[]> Atlas = new Dictionary<string, int[]>
        {
${Object.entries(atlas.cells).map(([k, v]) => `            ["${k}"] = new[] { ${v.join(', ')} },`).join('\n')}
        };
        public static readonly Dictionary<string, double> CrowdG = new Dictionary<string, double>
        {
${Object.entries(crowdG).map(([k, v]) => `            ["${k}"] = ${F(v)},`).join('\n')}
        };
    }
}
`;
const csf = path.join(repo, 'unity/Assets/Scripts/Games/Club/Hockey/HockeyArtData.cs');
fs.writeFileSync(csf, cs); meta(csf);
console.log('wrote', Object.keys(boxes).length, 'boxes');
