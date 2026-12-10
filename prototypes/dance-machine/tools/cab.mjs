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
for (const [n, c] of scripts) {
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
const SCR = '<g transform="matrix(1.16 0 0 1.0271 -37.12 -101.3785)">';
const i0 = s.indexOf(SCR); if (i0 < 0) throw new Error('screen group not found');
let depth = 0, j = i0; const re = /<g\b|<\/g>/g; re.lastIndex = i0; let m;
while ((m = re.exec(s))) { depth += m[0] === '</g>' ? -1 : 1; if (!depth) { j = m.index + 4; break; } }
s = s.slice(0, i0) + '<g id="scr" transform="matrix(1.16 0 0 1.0271 -37.12 -101.3785)"><rect width="64" height="57" rx="1.5" fill="url(#dcS)"/></g>' + s.slice(j);
// (the wall-clock-free viewBox the page places by)
const vb = /viewBox="([^"]+)"/.exec(s)[1].split(' ').map(Number);
fs.writeFileSync(path.join(P, 'cab.js'), 'window.CAB=' + JSON.stringify({ svg: s, vb, bb: v.bb }) + ';');
console.log('cab.js', (s.length / 1024).toFixed(0) + ' KB (was ' + (n0 / 1024).toFixed(0) + ' KB with SMIL), viewBox', vb.join(' '));
