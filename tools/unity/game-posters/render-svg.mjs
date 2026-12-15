// One of the test tools' shots (an SVG the size of the screen, 832 x 384 dp, as Unity draws it) drawn big with Chrome:
// a room game's scene for its poster card (make-posters.py cuts it to the card's window).
//   node tools/unity/game-posters/render-svg.mjs <shot.svg> <out.png> [scale]
// (playwright from NODE_PATH; the rig's fabric grain, grain1024.png, is made next to the shot when it's missing)
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const [svgPath, out, sc] = process.argv.slice(2);
const scale = +(sc || 4);
const { chromium } = createRequire(import.meta.url)('playwright');
const b = await chromium.launch({ args: ['--allow-file-access-from-files'] });
const p = await b.newPage({ viewport: { width: 832, height: 384 }, deviceScaleFactor: scale });
const grain = path.join(path.dirname(path.resolve(svgPath)), 'grain1024.png');
if (!fs.existsSync(grain)) {
  const tile = 'data:image/png;base64,' + fs.readFileSync(path.resolve(here, '../../../unity/Assets/Resources/Creatures/grain-tile.png')).toString('base64');
  const png = await p.evaluate(async src => { const im = new Image(); im.src = src; await im.decode(); const c = document.createElement('canvas'); c.width = c.height = 1024;
    const x = c.getContext('2d'); for (let i = 0; i < 8; i++) for (let j = 0; j < 8; j++) x.drawImage(im, i * 128, j * 128, 128, 128); return c.toDataURL('image/png'); }, tile);
  fs.writeFileSync(grain, Buffer.from(png.split(',')[1], 'base64'));
}
// (some shots use xlink:href without declaring it: a copy with the namespace added)
let src = path.resolve(svgPath);
const text = fs.readFileSync(src, 'utf8');
if (text.includes('xlink:') && !/xmlns:xlink=/.test(text.slice(0, 600))) {
  src = src.replace(/\.svg$/, '.ns.svg');
  fs.writeFileSync(src, text.replace('<svg ', '<svg xmlns:xlink="http://www.w3.org/1999/xlink" '));
}
await p.goto('file:///' + src.replace(/\\/g, '/'));
await p.evaluate(() => Promise.all([...document.images].map(i => i.decode && i.decode().catch(() => {}))));
await p.waitForTimeout(300);
const size = await p.evaluate(() => { const r = document.documentElement; return [parseFloat(r.getAttribute('width')) || 832, parseFloat(r.getAttribute('height')) || 384]; });
await p.setViewportSize({ width: Math.ceil(size[0]), height: Math.ceil(size[1]) });
await p.waitForTimeout(100);
await p.screenshot({ path: out, clip: { x: 0, y: 0, width: size[0], height: size[1] } });
await b.close();
console.log('drew', out, size.map(v => v * scale).join(' x '));
