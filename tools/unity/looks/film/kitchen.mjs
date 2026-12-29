// the Fruit Patch film's kitchen: the feeding game's one (house/kitchen-front.mjs: the same pieces, the same places) in layers,
// larger, without its day in the window: k_room, k_lamp, k_pots, k_mixer, k_blender -> web/L/*.png + web/L.json
import fs from 'node:fs'; import { createRequire } from 'node:module'; import { uri, draw, tex } from './rooms.mjs';
const DPR = 4.2;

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
