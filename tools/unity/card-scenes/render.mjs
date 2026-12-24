// Draws a scene SVG (a frame the harnesses write: tools/unity/card-scenes, feed-test's `scene`) with Chrome into a PNG,
// cut to a box of it and drawn at the size asked: the vector parts at full resolution, not a scaled-up screenshot.
//   node tools/unity/card-scenes/render.mjs <in.svg> <out.png> [--box x,y,w,h] [--size W,H]
// --box: the part of the SVG to show, in its own units (default: all of it); --size: the PNG's pixels (default: the
// box at 2x). The rig's fabric grain (its href="grain1024.png") is made next to the SVG from
// Resources/Creatures/grain-tile.png tiled 8 x 8, as tools/unity/feed-test/frames.mjs makes it.
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module';
const { chromium } = createRequire(import.meta.url)('playwright');
const [inSvg, outPng] = [path.resolve(process.argv[2]), path.resolve(process.argv[3])];
const arg = n => { const i = process.argv.indexOf(n); return i < 0 ? null : process.argv[i + 1].split(',').map(Number); };
let svg = fs.readFileSync(inSvg, 'utf8');
const root = svg.match(/^<svg[^>]*>/)[0];
const num = a => +(root.match(new RegExp(`\\s${a}="([0-9.]+)"`)) || [0, 0])[1];
const box = arg('--box') || [0, 0, num('width'), num('height')];
const size = arg('--size') || [Math.round(box[2] * 2), Math.round(box[3] * 2)];
const head = root.replace(/\s(width|height|viewBox)="[^"]*"/g, '').replace(/^<svg/, `<svg width="${size[0]}" height="${size[1]}" viewBox="${box.join(' ')}" preserveAspectRatio="xMidYMid slice"`);
svg = head + svg.slice(root.length);
const dir = path.dirname(inSvg), tmp = path.join(dir, '.render-' + path.basename(inSvg));
fs.writeFileSync(tmp, svg);
const b = await chromium.launch({ args: ['--allow-file-access-from-files'] });
const p = await b.newPage({ viewport: { width: size[0], height: size[1] }, deviceScaleFactor: 1 });
const grain = path.join(dir, 'grain1024.png');
if (!fs.existsSync(grain)) {
  const tile = 'data:image/png;base64,' + fs.readFileSync(path.resolve(path.dirname(new URL(import.meta.url).pathname), '../../../unity/Assets/Resources/Creatures/grain-tile.png')).toString('base64');
  const png = await p.evaluate(async src => { const im = new Image(); im.src = src; await im.decode(); const c = document.createElement('canvas'); c.width = c.height = 1024;
    const x = c.getContext('2d'); for (let i = 0; i < 8; i++) for (let j = 0; j < 8; j++) x.drawImage(im, i * 128, j * 128, 128, 128); return c.toDataURL('image/png'); }, tile);
  fs.writeFileSync(grain, Buffer.from(png.split(',')[1], 'base64'));
}
await p.goto('file://' + tmp);
await p.evaluate(() => Promise.all([...document.querySelectorAll('image')].map(i => new Promise(r => { const im = new Image(); im.onload = im.onerror = r; im.src = i.href.baseVal; }))));
await p.waitForTimeout(150);
await p.screenshot({ path: outPng });
await b.close();
fs.rmSync(tmp);
console.log(`${path.basename(inSvg)} [${box.join(', ')}] -> ${outPng} (${size[0]} x ${size[1]})`);
