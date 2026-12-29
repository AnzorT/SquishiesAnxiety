// the Fruit Patch film's kitchen: the feeding game's one (house/kitchen-front.mjs: the same pieces, the same places) in layers,
// larger, without its day in the window: k_room, k_lamp, k_pots, k_mixer, k_blender -> web/L/*.png + web/L.json
import fs from 'node:fs'; import zlib from 'node:zlib'; import vm from 'node:vm'; import path from 'node:path';
import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const HERE = path.dirname(fileURLToPath(import.meta.url)), REPO = path.resolve(HERE, '../../../..');
const DPR = 4.2;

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
const uri = svg => 'data:image/svg+xml;base64,' + Buffer.from(svg).toString('base64');
const draw = id => {
  const v = JSON.parse(run(`String(__house.variant(${JSON.stringify(id)}, '', null, 180))`, id));
  return { svg: v.whole || v.src, bb: v.bb };
};
const tex = id => JSON.parse(run(`String(__house.tex(${JSON.stringify(id)}))`, id));

const W = 844, H = 390, FLOOR = 300, K = 0.9;
const ROOM = [['KIT-032', 361, 212, 0.62, 1], ['KIT-034', 203, 128, 0.95, 2], ['KIT-014', 627, 128, 0.95, 2], ['KIT-101', 77, 72, 0.6, 2], ['KIT-035', 77, FLOOR + 6, K, 2], ['KIT-030', 203, FLOOR + 6, K, 2],
  ['KIT-022', 361, FLOOR + 6, K, 2], ['KIT-038', 494, FLOOR + 6, K, 2], ['KIT-030', 627, FLOOR + 6, K, 2], ['KIT-063', 781, FLOOR + 6, K, 2]];
const drawn = {};
const piece = ([id, x, y, k, z]) => {
  const d = drawn[id] || (drawn[id] = draw(id)), [bx, by, bw, bh] = d.bb;
  // (mirrored about the floor point: the flip puts the picture's left edge at x - (bx + bw) * k)
  return `<img src="${uri(d.svg)}" style="position:absolute;left:${x - (bx + bw) * k}px;top:${y + by * k}px;width:${bw * k}px;height:${bh * k}px;transform:scaleX(-1);z-index:${z}">`;
};
const wall = uri(tex('KIT-041').wall), floor = uri(tex('KIT-045').floor);
const room = `<img src="${wall}" style="position:absolute;left:0;top:0;width:${W / 2 + 1}px;height:${FLOOR + 4}px"><img src="${wall}" style="position:absolute;left:${W / 2}px;top:0;width:${W / 2}px;height:${FLOOR + 4}px">
<div style="position:absolute;left:0;top:${FLOOR}px;width:${W}px;height:${H - FLOOR}px;overflow:hidden"><img src="${floor}" style="position:absolute;left:-260px;bottom:-4px;width:${W + 520}px;height:300px"></div>
<div style="position:absolute;left:0;top:${FLOOR - 3}px;width:${W}px;height:8px;background:linear-gradient(rgba(60,40,20,.25),rgba(60,40,20,0))"></div>` + ROOM.map(piece).join('');
const { chromium } = createRequire(import.meta.url)('playwright'); const b = await chromium.launch(), p = await b.newPage({ viewport: { width: W, height: H }, deviceScaleFactor: DPR });
const L = JSON.parse(fs.readFileSync('web/L.json', 'utf8')), Q = 1000 / W;   // the film's kitchen is 1000 wide, its picture's middle at (500, 300)
const save = async (n, html, box) => { await p.setContent(`<body style="margin:0;background:transparent;position:relative;width:${W}px;height:${H}px;overflow:hidden">${html}</body>`); await p.evaluate(() => Promise.all([...document.images].map(i => i.decode().catch(() => {}))));
  await p.screenshot({ path: 'web/L/' + n + '.png', omitBackground: true, clip: { x: box[0], y: box[1], width: box[2], height: box[3] } }); L[n] = { x: box[0] * Q, y: 300 + (box[1] - H / 2) * Q, w: box[2] * Q, h: box[3] * Q }; };
await save('k_room', room, [0, 0, W, H]); await save('k_pots', piece(['KIT-044', 494, 150, 0.8, 2]), [420, 100, 160, 80]);
await save('k_lamp', piece(['KIT-037', 270, 80, 0.72, 3]), [240, 0, 60, 90]); await save('k_mixer', piece(['KIT-031', 400, 300, 1.7, 3]), [250, 170, 300, 140]);
fs.writeFileSync('web/L.json', JSON.stringify(L)); await b.close();
