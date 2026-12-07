// Draws Blitz's twist pictures (Program.cs twists: <dir>/twist-NN-a|b|c.svg) with Chrome into
// unity/Assets/Resources/Sleep/twist-NN-a|b|c.jpg (704 x 563, opaque: JPEG as the room's; Unity makes them ASTC), each
// with a .meta the first time (a fresh GUID).
//   node tools/unity/bedroom-test/twists.mjs <dir>
import fs from 'node:fs'; import path from 'node:path'; import crypto from 'node:crypto'; import { createRequire } from 'node:module';
const dir = path.resolve(process.argv[2]);
const here = path.dirname(new URL(import.meta.url).pathname), res = path.resolve(here, '../../../unity/Assets/Resources');
const { chromium } = createRequire(import.meta.url)('playwright');
const files = fs.readdirSync(dir).filter(f => /^twist-\d+-[abc]\.svg$/.test(f)).sort();
const b = await chromium.launch({ args: ['--allow-file-access-from-files'] });
const p = await b.newPage({ viewport: { width: 704, height: 563 }, deviceScaleFactor: 1 });
// the rig's fabric grain (its feImage href="grain"), as frames.mjs makes it
const grain = path.join(dir, 'grain1024.png');
if (!fs.existsSync(grain)) {
  const tile = 'data:image/png;base64,' + fs.readFileSync(path.join(res, 'Creatures/grain-tile.png')).toString('base64');
  const png = await p.evaluate(async src => { const im = new Image(); im.src = src; await im.decode(); const c = document.createElement('canvas'); c.width = c.height = 1024;
    const x = c.getContext('2d'); for (let i = 0; i < 8; i++) for (let j = 0; j < 8; j++) x.drawImage(im, i * 128, j * 128, 128, 128); return c.toDataURL('image/png'); }, tile);
  fs.writeFileSync(grain, Buffer.from(png.split(',')[1], 'base64'));
}
for (const f of files) {
  const out = path.join(res, 'Sleep', f.replace('.svg', '.jpg'));
  await p.goto('file://' + path.join(dir, f));
  await p.evaluate(() => Promise.all([...document.images].map(i => i.decode && i.decode().catch(() => {}))));
  await p.waitForTimeout(200);
  await p.screenshot({ path: out, type: 'jpeg', quality: 92, clip: { x: 0, y: 0, width: 704, height: 563 } });
  const meta = out + '.meta';
  if (!fs.existsSync(meta)) fs.writeFileSync(meta, `fileFormatVersion: 2\nguid: ${crypto.randomBytes(16).toString('hex')}\n`);
  console.log(path.relative(res, out));
}
await b.close();
