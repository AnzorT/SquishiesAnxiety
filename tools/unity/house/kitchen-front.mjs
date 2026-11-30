// The kitchen feeding game's background (2026-11-30, the user: made of the catalog's own pieces, every piece facing
// front, at eye level): the house's 3D drawing code (Unity's Resources/Rig bundle, run in Node as draw-front.mjs does)
// with the camera at 0 degrees, the catalog's wall and floor textures (__house.tex), laid out as a kitchen on an
// 844 x 390 landscape screen and drawn by Chrome.
//
//   node tools/unity/house/kitchen-front.mjs [out.png] [dpr]      (default: tools/unity/house/out/kitchen-front.png, 2.775
//                                                                 = 2340 px wide, the Galaxy A15 in landscape)
//
// The layout: the floor line at y 300; along the back wall the fridge, a counter, the sink, the stove, a counter and the
// pastry rack (each by its floor point); on the wall the window, the cabinets, the copper pan rail, the open shelf, the
// sign; two pendant lamps hanging from the top. Rotation 180 is a piece's front, drawn mirror-reversed: flipped back.
import fs from 'node:fs'; import zlib from 'node:zlib'; import vm from 'node:vm'; import path from 'node:path';
import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const HERE = path.dirname(fileURLToPath(import.meta.url)), REPO = path.resolve(HERE, '../../..');
const OUT = process.argv[2] || path.join(HERE, 'out/kitchen-front.png'), DPR = +(process.argv[3] || 2.775);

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

// ---- the kitchen -----------------------------------------------------------------------------------------------------
const W = 844, H = 390, FLOOR = 300, K = 0.9;   // K: screen px per catalog unit
const WALL = 'KIT-041', FLOORTEX = 'KIT-045';   // white herringbone tile & sage walls, terracotta quarry tiles
// [catalog id, x of its floor point, y of it, scale, z]
const PIECES = [
  ['KIT-032', 361, 212, 0.62, 1],   // window, gingham cafe curtains (over the sink)
  ['KIT-034', 203, 128, 0.95, 2],   // white wall cabinets
  ['KIT-014', 627, 128, 0.95, 2],   // open pine shelf
  ['KIT-044', 494, 150, 0.8, 2],    // copper saucepan rail (over the stove)
  ['KIT-101', 77, 72, 0.6, 2],      // 'Kitchen' sign (over the fridge)
  ['KIT-037', 270, 80, 0.72, 3],    // enamel pendant lamps
  ['KIT-037', 575, 80, 0.72, 3],
  ['KIT-035', 77, FLOOR + 6, K, 2],   // white top-freezer fridge
  ['KIT-030', 203, FLOOR + 6, K, 2],  // butcher-block counter, white shaker base
  ['KIT-022', 361, FLOOR + 6, K, 2],  // double-basin sink
  ['KIT-038', 494, FLOOR + 6, K, 2],  // 4-burner range
  ['KIT-030', 627, FLOOR + 6, K, 2],
  ['KIT-063', 781, FLOOR + 6, K, 2],  // marble-top pastry slab & copper pan rack
];
const drawn = {};
const piece = ([id, x, y, k, z]) => {
  const d = drawn[id] || (drawn[id] = draw(id)), [bx, by, bw, bh] = d.bb;
  // (mirrored about the floor point: the flip puts the picture's left edge at x - (bx + bw) * k)
  return `<img src="${uri(d.svg)}" style="position:absolute;left:${x - (bx + bw) * k}px;top:${y + by * k}px;width:${bw * k}px;height:${bh * k}px;transform:scaleX(-1);z-index:${z}">`;
};
const wall = uri(tex(WALL).wall), floor = uri(tex(FLOORTEX).floor);
const html = `<!doctype html><html><body style="margin:0;width:${W}px;height:${H}px;overflow:hidden;position:relative;background:#a8b896">
<img src="${wall}" style="position:absolute;left:0;top:0;width:${W / 2 + 1}px;height:${FLOOR + 4}px">
<img src="${wall}" style="position:absolute;left:${W / 2}px;top:0;width:${W / 2}px;height:${FLOOR + 4}px">
<div style="position:absolute;left:0;top:${FLOOR}px;width:${W}px;height:${H - FLOOR}px;overflow:hidden">
  <img src="${floor}" style="position:absolute;left:-260px;bottom:-4px;width:${W + 520}px;height:300px">
</div>
<div style="position:absolute;left:0;top:${FLOOR - 3}px;width:${W}px;height:8px;background:linear-gradient(rgba(60,40,20,.25),rgba(60,40,20,0))"></div>
${PIECES.map(piece).join('\n')}
</body></html>`;

const { chromium } = createRequire(import.meta.url)('playwright');
const b = await chromium.launch();
const p = await b.newPage({ viewport: { width: W, height: H }, deviceScaleFactor: DPR });
await p.setContent(html);
await p.evaluate(() => Promise.all([...document.images].map(i => i.decode().catch(() => {}))));
fs.mkdirSync(path.dirname(OUT), { recursive: true });
await p.screenshot({ path: OUT });
await b.close();
console.log('kitchen-front:', OUT, Math.round(W * DPR) + ' x ' + Math.round(H * DPR));
