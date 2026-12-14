// Slide & Splash's (2026-12-14, the user: "show the slides' real pictures instead of colors too"): the Wooden,
// Gold and Rainbow slides (YRD-123 / 124 / 125) the same way; the Orange (no catalog toy) the Gold slide tinted orange.
// Bounce Up's choosing screen (2026-12-14, the user: "show the genuine trampolines images instead of just a color"):
// the two trampolines' own Catalog drawings (YRD-120 Patched Hand-Me-Down, YRD-121 Round Sport with Safety Pad), made
// by the house's draw host (__house.variant, as HouseDraw / the Catalog's cards do) in Node, then drawn to PNG (trimmed,
// transparent, 360 px wide) by Chromium into unity/Assets/Resources/Yard/game/tramp-old.png / tramp-sport.png.
//   node tools/unity/rig/bundle.mjs && node tools/unity/yard-test/tramp-pics.mjs
import fs from 'node:fs'; import path from 'node:path'; import vm from 'node:vm'; import zlib from 'node:zlib'; import { createRequire } from 'node:module'; import crypto from 'node:crypto';
import { fileURLToPath } from 'node:url';
const REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../../..');
const R = (f) => JSON.parse(zlib.gunzipSync(fs.readFileSync(path.join(REPO, 'unity/Assets/Resources/Rig', f))));
const scripts = R('scripts.bytes'), files = R('files.bytes');
const ctx = vm.createContext({ console: { log() {}, warn() {}, error() {} } });
for (const [n, c] of scripts) { try { vm.runInContext(c, ctx, { filename: n }); } catch (e) { if (n === 'house-draw.js') throw e; } if (n === 'live-host.js') { ctx.__f = files; vm.runInContext('__live.install(function (p) { return Object.prototype.hasOwnProperty.call(__f, p) ? __f[p] : null; })', ctx); } }
for (let i = 0; i < 20; i++) vm.runInContext('__clock.frame(40)', ctx);
vm.runInContext('__house.init()', ctx);
vm.runInContext('__house.geo("backyard")', ctx);
const sha = (t) => crypto.createHash('sha1').update(t).digest('hex').slice(0, 16);
const stripSmil = (t) => t.replace(/<(animate|animateTransform|animateMotion|set|animateColor)\b[^>]*\/>/g, '').replace(/<(animate|animateTransform|animateMotion|set|animateColor)\b[^>]*>[\s\S]*?<\/\1>/g, '');
const canonIds = (t) => { const m = new Map(); for (const x of t.matchAll(/\bid="([^"]+)"/g)) if (!m.has(x[1])) m.set(x[1], 'k' + m.size); return t.replace(/(\bid=")([^"]+)(")|(url\(#)([^)]+)(\))|(href="#)([^"]+)(")/g, (all, a1, a2, a3, b1, b2, b3, c1, c2, c3) => a1 ? a1 + (m.get(a2) || a2) + a3 : b1 ? b1 + (m.get(b2) || b2) + b3 : c1 + (m.get(c2) || c2) + c3); };
const { chromium } = createRequire(import.meta.url)('playwright');
const browser = await chromium.launch(); const page = await browser.newPage({ deviceScaleFactor: 1 });
const out = path.join(REPO, 'unity/Assets/Resources/Yard/game');
const ONLY = process.argv[2] ? process.argv[2].split(',') : null;
for (const [id, name, filter] of [['YRD-120', 'tramp-old'], ['YRD-121', 'tramp-sport'], ['YRD-123', 'slide-wood'], ['YRD-124', 'slide-gold'], ['YRD-125', 'slide-rainbow'], ['YRD-124', 'slide-orange', 'hue-rotate(-28deg) saturate(1.8) brightness(1.02)']]) {
  if (ONLY && !ONLY.includes(name)) continue;
  const D = JSON.parse(vm.runInContext(`__house.variant(${JSON.stringify(id)}, null, "", null)`, ctx));
  const svg = D.whole || D.src;
  if (!svg || !svg.startsWith('<')) throw new Error(id + ': no drawing');
  await page.setContent(`<html><body style="margin:0;background:transparent">${svg}</body></html>`);
  // the drawing at 360 px wide, trimmed to what it paints
  const box = await page.evaluate((f) => {
    const s = document.querySelector('svg'); const bb = s.getBBox(); const k = 360 / bb.width;
    s.setAttribute('viewBox', `${bb.x} ${bb.y} ${bb.width} ${bb.height}`); s.setAttribute('width', 360); s.setAttribute('height', bb.height * k);
    s.style.display = 'block'; if (f) s.style.filter = f; return { w: 360, h: Math.ceil(bb.height * k) };
  }, filter || '');
  await page.setViewportSize({ width: box.w, height: box.h });
  await page.locator('svg').screenshot({ path: path.join(out, name + '.png'), omitBackground: true });
  console.log(name, box.w + 'x' + box.h, id, sha(canonIds(stripSmil(svg))));
}
await browser.close();
