// An SVG drawn by Chrome to a PNG with its transparency kept (make-art.py's pictures, shots.mjs' frames).
//   node tools/unity/park-games/render.mjs <in.svg> <out.png> [scale]
import { createRequire } from 'node:module'; import path from 'node:path';
const [svgPath, out, sc] = process.argv.slice(2);
const { chromium } = createRequire(import.meta.url)('playwright');
const b = await chromium.launch({ args: ['--allow-file-access-from-files'] });
const p = await b.newPage({ viewport: { width: 100, height: 100 }, deviceScaleFactor: +(sc || 1) });
await p.goto('file://' + path.resolve(svgPath));
await p.evaluate(() => Promise.all([...document.querySelectorAll('image')].map(i => new Promise(r => { const im = new Image(); im.onload = im.onerror = r; im.src = i.href.baseVal; }))));
const size = await p.evaluate(() => { const r = document.documentElement; return [parseFloat(r.getAttribute('width')), parseFloat(r.getAttribute('height'))]; });
await p.setViewportSize({ width: Math.ceil(size[0]), height: Math.ceil(size[1]) });
await p.waitForTimeout(150);
await p.screenshot({ path: out, clip: { x: 0, y: 0, width: size[0], height: size[1] }, omitBackground: true });
await b.close();
