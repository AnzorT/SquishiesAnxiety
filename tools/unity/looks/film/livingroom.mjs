// the Pet Shop film's living room: the house's own furniture, straight from the front -> web/L/v_*.png + web/L.json
import fs from 'node:fs'; import { createRequire } from 'node:module'; import { uri, draw, tex } from './rooms.mjs';
const DPR = 4.2, W = 844, H = 390, FLOOR = 300;
const piece = ([id, x, y, k, z, noFlip]) => { const d = draw(id), [bx, by, bw, bh] = d.bb; return `<img src="${uri(d.svg)}" style="position:absolute;left:${x - bw * k / 2}px;top:${y - bh * k}px;width:${bw * k}px;height:${bh * k}px;transform:scaleX(${noFlip ? 1 : -1});z-index:${z}">`; };   // x its middle, y its feet
const wall = uri(tex('LIV-041').wall), floor = uri(tex('LIV-045').floor);
const room = `<img src="${wall}" style="position:absolute;left:0;top:0;width:${W / 2 + 1}px;height:${FLOOR + 4}px"><img src="${wall}" style="position:absolute;left:${W / 2}px;top:0;width:${W / 2}px;height:${FLOOR + 4}px">
<div style="position:absolute;left:0;top:${FLOOR}px;width:${W}px;height:${H - FLOOR}px;overflow:hidden"><img src="${floor}" style="position:absolute;left:-260px;bottom:-4px;width:${W + 520}px;height:300px"></div>
<div style="position:absolute;left:0;top:${FLOOR - 3}px;width:${W}px;height:8px;background:linear-gradient(rgba(60,40,20,.25),rgba(60,40,20,0))"></div>`
  + [['LIV-047', 190, FLOOR + 5, 0.92, 1], ['LIV-055', 422, FLOOR + 59, 1.0, 2], ['BED-032', 655, 224, 0.76, 1, 1], ['LIV-060', 306, FLOOR + 10, 0.92, 2], ['LIV-054', 778, FLOOR + 10, 1.0, 3]].map(piece).join('');
const { chromium } = createRequire(import.meta.url)('playwright'); const b = await chromium.launch(), p = await b.newPage({ viewport: { width: W, height: H }, deviceScaleFactor: DPR });
const L = JSON.parse(fs.readFileSync('web/L.json', 'utf8')), Q = 1000 / W;
const save = async (n, html, box) => { await p.setContent(`<body style="margin:0;background:transparent;position:relative;width:${W}px;height:${H}px;overflow:hidden">${html}</body>`); await p.evaluate(() => Promise.all([...document.images].map(i => i.decode().catch(() => {}))));
  await p.screenshot({ path: 'web/L/' + n + '.png', omitBackground: true, clip: { x: box[0], y: box[1], width: box[2], height: box[3] } }); L[n] = { x: box[0] * Q, y: 300 + (box[1] - H / 2) * Q, w: box[2] * Q, h: box[3] * Q }; };
await save('v_room', room, [0, 0, W, H]); await save('v_sofa', piece(['LIV-006', 420, 300, 1.25, 1]), [270, 170, 300, 140]);
fs.writeFileSync('web/L.json', JSON.stringify(L)); await b.close();
