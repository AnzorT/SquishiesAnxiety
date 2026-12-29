// HOUSE DESIGN and its unlock as the player sees them, over the menu's house: the SVGs unlock-test's "designs" writes
// (from the Unity code), drawn in Chrome.   node tools/unity/looks/screens.mjs <designs dir> <outdir>
import fs from 'node:fs'; import path from 'node:path'; import zlib from 'node:zlib'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const [dir, out] = process.argv.slice(2), REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../../..'), RES = path.join(REPO, 'unity/Assets/Resources');
const { chromium } = createRequire(REPO + '/')('playwright'); fs.mkdirSync(out, { recursive: true });
const uri = (f, type) => 'data:' + type + ';base64,' + fs.readFileSync(f).toString('base64');
const pic = p => { for (const [e, t] of [['.bytes', 'image/jpeg'], ['.png', 'image/png'], ['.jpg', 'image/jpeg']]) if (fs.existsSync(path.join(RES, p + e))) return uri(path.join(RES, p + e), t); throw new Error('no picture ' + p); };
const own = s => s.replace(/href="(?!#|data:)([^"]+)"/g, (m, p) => 'href="' + pic(p) + '"');
const house = look => zlib.gunzipSync(fs.readFileSync(path.join(RES, 'Menu/looks', look, 'house-sunny-30.svg.bytes'))).toString();
const W = 832, H = 384, orb = (n, x, y) => `<div style="position:absolute;left:${x}px;top:${y}px;width:40px;height:44px">${fs.readFileSync(path.join(dir, 'orb-' + n + '.svg'), 'utf8').replace('<svg ', '<svg style="overflow:visible" ')}</div>`;
const b = await chromium.launch(), p = await b.newPage({ viewport: { width: W, height: H }, deviceScaleFactor: 2 });
for (const f of fs.readdirSync(dir).filter(f => /^(designs|unlock).*\.svg$/.test(f)).concat('menu')) {
  const over = f === 'menu' ? '' : `<div style="position:absolute;inset:0">${own(fs.readFileSync(path.join(dir, f), 'utf8'))}</div>`;
  await p.setContent(`<body style="margin:0;overflow:hidden"><div style="position:absolute;inset:0">${house(f === 'menu' ? 'fruit' : 'pet')}</div>${orb('gear', W - 54, 10)}${orb('daily', W - 102, 10)}${orb('design', W - 54, 58)}${over}`);
  await p.screenshot({ path: path.join(out, f.replace('.svg', '') + '.png') }); }
await b.close();
