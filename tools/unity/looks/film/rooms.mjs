// the house's own furniture, walls and floors drawn straight from the front (eye level), for the films' rooms
import fs from 'node:fs'; import zlib from 'node:zlib'; import vm from 'node:vm'; import path from 'node:path'; import { fileURLToPath } from 'node:url';
const HERE = path.dirname(fileURLToPath(import.meta.url)), REPO = path.resolve(HERE, '../../../..');
// ---- the house's drawing code at eye level --------------------------------------------------------------------------
const scripts = JSON.parse(zlib.gunzipSync(fs.readFileSync(REPO + '/unity/Assets/Resources/Rig/scripts.bytes')));
const files = JSON.parse(zlib.gunzipSync(fs.readFileSync(REPO + '/unity/Assets/Resources/Rig/files.bytes')));
const ctx = vm.createContext({ __realSetTimeout: setTimeout, console: { log() {}, warn() {}, error() {} }, Promise, Uint8ClampedArray, Float32Array, Float64Array, Int32Array, Uint32Array, Uint8Array, Map, Set, WeakMap, JSON, Symbol, Proxy });
const run = (code, name) => vm.runInContext(code, ctx, { filename: name });
let angled = false;
for (const [name, code0] of scripts) {
  let code = code0;
  if (name === 'house4.js') { code = code0.replace('const A = 38 * Math.PI / 180', 'const A = 0'); angled = code !== code0; }
  try { run(code, name); } catch (e) { /* (the page goes on without a script that throws) */ }
  if (name === 'live-host.js') { ctx.__rf = (p) => (p in files ? files[p] : null); run('__live.install(__rf)', 'install'); }
}
if (!angled) throw new Error("house4.js: the camera's angle line moved; update the replace above");
run(fs.readFileSync(REPO + '/tools/unity/rig/native-host.js', 'utf8'), 'native-host.js');
run('__house.init()', 'init');
export const uri = svg => 'data:image/svg+xml;base64,' + Buffer.from(svg).toString('base64');
export const draw = id => {
  const v = JSON.parse(run(`String(__house.variant(${JSON.stringify(id)}, '', null, 180))`, id));
  return { svg: v.whole || v.src, bb: v.bb };
};
export const tex = id => JSON.parse(run(`String(__house.tex(${JSON.stringify(id)}))`, id));
