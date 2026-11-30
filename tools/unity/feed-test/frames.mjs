// Draws the feeding game's video frames (Program.cs video: <dir>/f-NNNN.svg) with Chrome into <dir>/f-NNNN.png, and
// joins them into <dir>/feed.mp4 at 30 fps (ffmpeg).
//   node tools/unity/feed-test/frames.mjs <dir> [scale]
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module'; import { execFileSync } from 'node:child_process';
const dir = path.resolve(process.argv[2]), scale = +(process.argv[3] || 2);
const { chromium } = createRequire(import.meta.url)('playwright');
const files = fs.readdirSync(dir).filter(f => /^f-\d+\.svg$/.test(f)).sort();
const b = await chromium.launch({ args: ['--allow-file-access-from-files'] });
const p = await b.newPage({ viewport: { width: 832, height: 384 }, deviceScaleFactor: scale });
// the rig's fabric grain (its feImage href="grain"): Resources/Creatures/grain-tile.png tiled 8 x 8, as sit-cut.cjs makes it
const grain = path.join(dir, 'grain1024.png');
if (!fs.existsSync(grain)) {
  const tile = 'data:image/png;base64,' + fs.readFileSync(path.resolve(path.dirname(new URL(import.meta.url).pathname), '../../../unity/Assets/Resources/Creatures/grain-tile.png')).toString('base64');
  const png = await p.evaluate(async src => { const im = new Image(); im.src = src; await im.decode(); const c = document.createElement('canvas'); c.width = c.height = 1024;
    const x = c.getContext('2d'); for (let i = 0; i < 8; i++) for (let j = 0; j < 8; j++) x.drawImage(im, i * 128, j * 128, 128, 128); return c.toDataURL('image/png'); }, tile);
  fs.writeFileSync(grain, Buffer.from(png.split(',')[1], 'base64'));
}
for (const f of files) {
  const out = path.join(dir, f.replace('.svg', '.png'));
  await p.goto('file://' + path.join(dir, f));
  await p.evaluate(() => Promise.all([...document.images].map(i => i.decode && i.decode().catch(() => {}))));
  await p.screenshot({ path: out });
}
await b.close();
execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', path.join(dir, 'f-%04d.png'), '-c:v', 'libx264', '-pix_fmt', 'yuv420p', '-crf', '20', path.join(dir, 'feed.mp4')]);
console.log('frames:', files.length, '->', path.join(dir, 'feed.mp4'));
