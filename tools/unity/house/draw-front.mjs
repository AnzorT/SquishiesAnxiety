// The house's catalog pieces drawn by its own 3D drawing code (Unity's Resources/Rig bundle, run in Node: house4.js,
// reno-*.js, house-draw.js's __house) with the camera's elevation changed: ANG degrees (the house: 38; 0: eye level, for
// the kitchen feeding game's front-on background, 2026-11-30). Rotation 180 is the front, drawn mirror-reversed (flip it).
//   ANG=0 node tools/unity/house/draw-front.mjs <out dir> KIT-055:180 KIT-030:180 ...   -> <id>_<rot>.svg / .json (bb)
import fs from 'node:fs'; import zlib from 'node:zlib'; import vm from 'node:vm'; import path from 'node:path';
const REPO = path.resolve(path.dirname(new URL(import.meta.url).pathname), '../../..');
const scripts = JSON.parse(zlib.gunzipSync(fs.readFileSync(REPO + '/unity/Assets/Resources/Rig/scripts.bytes')));
const files = JSON.parse(zlib.gunzipSync(fs.readFileSync(REPO + '/unity/Assets/Resources/Rig/files.bytes')));
const ctx = vm.createContext({ __realSetTimeout: setTimeout, console: { log() {}, warn() {}, error() {} }, Promise, Uint8ClampedArray, Float32Array, Float64Array, Int32Array, Uint32Array, Uint8Array, Map, Set, WeakMap, JSON, Symbol, Proxy });
const run = (code, name) => vm.runInContext(code, ctx, { filename: name });
const ANG = +(process.env.ANG ?? 38), errors = [];
for (const [name, code0] of scripts) {
  const code = name === 'house4.js' ? code0.replace('const A = 38 * Math.PI / 180', `const A = ${ANG} * Math.PI / 180`) : code0;
  try { run(code, name); } catch (e) { errors.push(name + ': ' + e.message); }
  if (name === 'live-host.js') { ctx.__rf = (p) => (p in files ? files[p] : null); run('__live.install(__rf)', 'install'); }
}
for (const extra of ['native-host.js']) { try { run(fs.readFileSync(REPO + '/tools/unity/rig/' + extra, 'utf8'), extra); } catch (e) { errors.push(extra + ': ' + e.message); } }
if (errors.length) console.error('script errors:', errors.slice(0, 5).join(' | '));
console.error('init', run('String(__house.init())', 'init'));
const out = process.argv[2]; fs.mkdirSync(out, { recursive: true });
for (const spec of process.argv.slice(3)) {
  const [id, rot = 'null', st = ''] = spec.split(':');
  const j = run(`String(__house.variant(${JSON.stringify(id)}, ${JSON.stringify(st)}, null, ${rot}))`, 'v');
  let v; try { v = JSON.parse(j); } catch { console.error(id, 'no drawing:', String(j).slice(0, 120)); continue; }
  const svg = v.whole || v.src;
  fs.writeFileSync(path.join(out, `${id}_${rot}.svg`), typeof svg === 'string' ? svg : '');
  fs.writeFileSync(path.join(out, `${id}_${rot}.json`), JSON.stringify({ bb: v.bb, tb: v.tb, top: v.top }));
  console.error(id, rot, 'svg', (svg || '').length, 'bb', JSON.stringify(v.bb));
}
