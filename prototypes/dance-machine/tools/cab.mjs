// (Dec 10, owner: "when it's 1 player have only 1 machine and 1 board"): this builds the 1-PLAYER variant of the cabinet, the
// same drawing code with its widths and its pad list patched below (one pad, a narrower body, screen and marquee).
// The REAL "2-Player Dance-Mat Rhythm Arcade Cabinet" (house catalog CLB-051, spec 'danceCab', drawn at runtime by
// unity/Assets/Resources/Rig's house-draw.js: S_reno_plus5_js.cs line ~909) as ../cab.js: window.CAB = { svg, bb, ... }.
// It runs the game's own draw host (tools/unity/house/draw-host.js, the same way draw-check.mjs does) in node and takes the
// front view (rot 0) of the piece. Its SMIL animations (the arrows scrolling up its screen, the pad panels lighting, the
// marquee bulbs, the speaker rings) are stripped: the page drives the pads' lights, the bulbs and the screen itself (a canvas)
// from the song, and a SMIL-free svg is cheap for a phone. node tools/cab.mjs
import fs from 'node:fs'; import path from 'node:path'; import vm from 'node:vm'; import zlib from 'node:zlib';
import { fileURLToPath } from 'node:url';
const P = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..'), REPO = path.resolve(P, '../..');
const R = (f) => JSON.parse(zlib.gunzipSync(fs.readFileSync(path.join(REPO, 'unity/Assets/Resources/Rig', f))));
const scripts = R('scripts.bytes'), files = R('files.bytes');
const ctx = vm.createContext({ console: { log() {}, warn() {}, error() {} } });
// the 1-player patch of the two scripts that draw the cabinet (reno-plus5.js: the cabinet, reno-plus31.js: safety bars and scuffs)
const PATCH = {
  'reno-plus5.js': [
    ['PADX = [-42, 42]', 'PADX = [0]'], ['D = { w: 176, d: 140 }', 'D = { w: 104, d: 140 }'],
    ['box(0, 0, 60, 178, 5, 80,', 'box(0, 0, 60, 104, 5, 80,'], ['box(0, 0.6, 100.4, 176, 3, 0.6', 'box(0, 0.6, 100.4, 102, 3, 0.6'],
    ['prism(-40, 40, CAB', 'prism(-30, 30, CAB'], ['prism(-46, -40, WG', 'prism(-36, -30, WG'], ['prism(40, 46, WG', 'prism(30, 36, WG'],
    ['[-22, 22].forEach(x => o.push(disc(', '[-16, 16].forEach(x => o.push(disc('], ['[-22, 22].forEach((x, i) => { const q = p(x, 28, 14)', '[-16, 16].forEach((x, i) => { const q = p(x, 28, 14)'],
    ['box(0, 47, 16, 80, 4, 10', 'box(0, 47, 16, 60, 4, 10'], ['cyl(-30, 51, 16', 'cyl(-22, 51, 16'], ['cyl(30, 51, 16', 'cyl(22, 51, 16'], ['cyl(-24, 51, 16', 'cyl(-15, 51, 16'], ['cyl(24, 51, 16', 'cyl(15, 51, 16'],
    ['slab(0, 123, 10.3, 76, 25', 'slab(0, 123, 10.3, 60, 25'],
    ['[-43, 43].forEach(x => o.push(cyl(x, 152', '[-34, 34].forEach(x => o.push(cyl(x, 152'], ['[-43, 43].forEach((x, i) => { const pp', '[-34, 34].forEach((x, i) => { const pp'],
    ['surf(p, [-32, 112, 1.4]', 'surf(p, [-24, 112, 1.4]'], ['translate(32 30)', 'translate(24 30)'], ['[0, 1].forEach(pl => {', '[0].forEach(pl => {'],
    ['surf(p, [-38, 147.6, 10.95]', 'surf(p, [-30, 147.6, 10.95]'], ['font-size="11" fill="#ffe14f"', 'font-size="8.3" fill="#ffe14f"'], ['>2 PLAYER DANCE<', '>1 PLAYER DANCE<'],
    ['rep(13, i => bl.push([3 + i * 5.83, 1.8]))', 'rep(10, i => bl.push([3 + i * 6, 1.8]))'], ['bl.push([74.2, 6.6 + i * 5])', 'bl.push([58.2, 6.6 + i * 5])'], ['rep(13, i => bl.push([73 - i * 5.83, 21.2]))', 'rep(10, i => bl.push([57 - i * 6, 21.2]))'],
    ['110 * k', '70 * k'], ['rx="\' + f1(110 * k)', null],
    ['p(-47, 180, -30), p(47, 180, -30), p(-90, 0, 102), p(90, 0, 102), p(90, 0, 18), p(-90, 0, 18)', 'p(-40, 180, -30), p(40, 180, -30), p(-58, 0, 102), p(58, 0, 102), p(58, 0, 18), p(-58, 0, 18)'],
  ],
  'reno-plus31.js': [
    ["[-42, 42].forEach(px => { [-33, 33].forEach(dx", '[0].forEach(px => { [-33, 33].forEach(dx'], ['[-42, 42].forEach(px => [[-1, 0], [0, 1]', '[0].forEach(px => [[-1, 0], [0, 1]'],
    ['p(-89, 5, 100.1), p(-88, 5, 100.1), p(-89, 4, 100.1)', 'p(-51, 5, 100.1), p(-50, 5, 100.1), p(-51, 4, 100.1)'], ['rep(14, () => `<path d="M${f1(R() * 176)}', 'rep(8, () => `<path d="M${f1(R() * 102)}'],
  ] };
// (the width= and x= of the screen/marquee svg text are edited in the strings below)
const REPL = [[/width="64" height="57"/g, 'width="48" height="57"'], [/width="76" height="23"/g, 'width="60" height="23"'], [/<text x="32" y="/g, '<text x="24" y="'], [/<text x="38" y="/g, '<text x="30" y="']];
for (const [n0, c0] of scripts) {
  let c = c0;
  if (PATCH[n0]) { for (const [a, b] of PATCH[n0]) { if (b == null) continue; if (!c.includes(a)) throw new Error('patch not found in ' + n0 + ': ' + a); c = c.split(a).join(b); }
    if (n0 === 'reno-plus5.js') for (const [re, to] of REPL) c = c.replace(re, to); }
  const n = n0;
  try { vm.runInContext(c, ctx, { filename: n }); } catch (e) { if (n === 'house-draw.js') throw e; }
  if (n === 'live-host.js') { ctx.__f = files; vm.runInContext('__live.install(function (p) { return Object.prototype.hasOwnProperty.call(__f, p) ? __f[p] : null; })', ctx); }
}
for (let i = 0; i < 20; i++) vm.runInContext('__clock.frame(40)', ctx);
vm.runInContext('__house.init()', ctx); vm.runInContext("__house.geo('dance')", ctx);
const v = JSON.parse(vm.runInContext("__house.variant('CLB-051', null, '', 0)", ctx));
let s = v.src;
const n0 = s.length;
s = s.replace(/<animate(Transform)?\b[^>]*\/>/g, '').replace(/<animate(Transform)?\b[^>]*>[\s\S]*?<\/animate(Transform)?>/g, '');
if (/<animate/.test(s)) throw new Error('SMIL left');
// the screen group: keep only its background, the page draws the rest (a canvas over it)
const mS = /<g transform="(matrix\(([\d.\- ]+)\))"><rect width="48" height="57" rx="1.5" fill="url\(#dcS\)"\/>/.exec(s); if (!mS) throw new Error('screen group not found');
const SCR = '<g transform="' + mS[1] + '">', mv = mS[2].split(' ').map(Number);
const i0 = s.indexOf(SCR);
let depth = 0, j = i0; const re = /<g\b|<\/g>/g; re.lastIndex = i0; let m;
while ((m = re.exec(s))) { depth += m[0] === '</g>' ? -1 : 1; if (!depth) { j = m.index + 4; break; } }
s = s.slice(0, i0) + '<g id="scr" transform="' + mS[1] + '"><rect width="48" height="57" rx="1.5" fill="url(#dcS)"/></g>' + s.slice(j);
// (the wall-clock-free viewBox the page places by)
const vb = /viewBox="([^"]+)"/.exec(s)[1].split(' ').map(Number);
fs.writeFileSync(path.join(P, 'cab.js'), 'window.CAB=' + JSON.stringify({ svg: s, vb, bb: v.bb, scr: { a: mv[0], d: mv[3], e: mv[4], f: mv[5], w: 48, h: 57 } }) + ';');
console.log('cab.js', (s.length / 1024).toFixed(0) + ' KB (was ' + (n0 / 1024).toFixed(0) + ' KB with SMIL), viewBox', vb.join(' '));
