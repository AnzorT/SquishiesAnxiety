// Draws Bubble Scrub's shots (Program.cs shots: <dir>/*.svg) with Chrome into <dir>/*.png (832 x 384 dp at `scale`).
//   node tools/unity/bath-test/shots.mjs <dir> [scale] [playwright's node_modules]
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const dir = path.resolve(process.argv[2]), scale = +(process.argv[3] || 2);
const req = createRequire(process.argv[4] ? path.resolve(process.argv[4]) + '/' : import.meta.url);
const { chromium } = req('playwright');
const files = fs.readdirSync(dir).filter(f => f.endsWith('.svg')).sort();
const b = await chromium.launch({ args: ['--allow-file-access-from-files'] });
const p = await b.newPage({ viewport: { width: 832, height: 384 }, deviceScaleFactor: scale });
// the rig's fabric grain (its feImage href="grain"): Resources/Creatures/grain-tile.png tiled 8 x 8
const grain = path.join(dir, 'grain1024.png');
if (!fs.existsSync(grain)) {
  const tile = 'data:image/png;base64,' + fs.readFileSync(path.resolve(here, '../../../unity/Assets/Resources/Creatures/grain-tile.png')).toString('base64');
  const png = await p.evaluate(async src => { const im = new Image(); im.src = src; await im.decode(); const c = document.createElement('canvas'); c.width = c.height = 1024;
    const x = c.getContext('2d'); for (let i = 0; i < 8; i++) for (let j = 0; j < 8; j++) x.drawImage(im, i * 128, j * 128, 128, 128); return c.toDataURL('image/png'); }, tile);
  fs.writeFileSync(grain, Buffer.from(png.split(',')[1], 'base64'));
}
for (const f of files) {
  await p.goto('file:///' + path.join(dir, f).replace(/\\/g, '/'));
  await p.evaluate(() => Promise.all([...document.images].map(i => i.decode && i.decode().catch(() => {}))));
  await p.waitForTimeout(60);
  // (its own size: the poster's 404 x 200.5)
  const size = await p.evaluate(() => { const r = document.documentElement; return [+r.getAttribute('width') || 832, +r.getAttribute('height') || 384]; });
  await p.screenshot({ path: path.join(dir, f.replace('.svg', '.png')), clip: { x: 0, y: 0, width: size[0], height: size[1] } });
}
await b.close();
console.log('drew', files.length, 'shots in', dir);
