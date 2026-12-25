// Program.cs' frames (SVGs, 832 x 384 dp) drawn by Chrome at 2x: node tools/unity/park-games/shots.mjs <dir>
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module';
const dir = path.resolve(process.argv[2]);
const { chromium } = createRequire(import.meta.url)('playwright');
const b = await chromium.launch({ args: ['--allow-file-access-from-files'] });
const p = await b.newPage({ viewport: { width: +(process.env.VW || 832), height: +(process.env.VH || 384) }, deviceScaleFactor: +(process.env.SCALE || 2) });
for (const f of fs.readdirSync(dir).filter(f => f.endsWith('.svg'))) {
  await p.goto('file://' + path.join(dir, f));
  await p.evaluate(() => Promise.all([...document.querySelectorAll('image')].map(i => new Promise(r => { const im = new Image(); im.onload = im.onerror = r; im.src = i.href.baseVal; }))));
  await p.waitForTimeout(100);
  await p.screenshot({ path: path.join(dir, f.replace(/\.svg$/, '.png')) });
}
await b.close();
