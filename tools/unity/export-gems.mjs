// The Shop's gems for Unity (unity/Assets/Resources/Shop/img/gem-<i>.png and gem-jinni.png, 160 x 160): crystal gems cut
// in the shape of a creature, by the design's own code (squish-currency.js `gem`, from the v6 design drop; that folder,
// tools/design-v6, is git-ignored, so its code is copied below unchanged) from each creature's front picture
// (android/app/src/main/assets/rig/export/tripo/<key>/<key>-front.svg), in headless Chrome.
//
// 2026-12-05, the user: the gems' creatures are only Pet Shop's and Snack Shack's; Jinni (Dreamland) only as an Easter
// egg in the $99.99 pack (drawn in its scene now, 2026-12-26: tools/shop-cards/bake.cjs G.mountain). gem-0 stays Mittens: it's the currency's own picture
// (the wallet pill, the prices, the Level Road's purse).
//
//   node tools/unity/export-gems.mjs                  writes Resources/Shop/img/gem-<i>.png + gem-jinni.png
//   node tools/unity/export-gems.mjs --try <dir> k…   only renders the creatures named, to <dir>/<k>.png (to choose)
// playwright: NODE_PATH=<a node_modules with playwright> (tools/node_modules when its junction is alive).
import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';

const require = createRequire(import.meta.url);
const { chromium } = require('playwright');
const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const SHOP_IMG = path.join(ROOT, 'unity', 'Assets', 'Resources', 'Shop', 'img');
const TRIPO = path.join(ROOT, 'android', 'app', 'src', 'main', 'assets', 'rig', 'export', 'tripo');

// Pet Shop: mittens, prickle, waffles, biscuit · Snack Shack: dunkie, frybo, boba, scoop (alternating, so a pile mixes
// the two groups; ShopArt.Gem cycles through the eight: keep ShopArt.GEMS the same count)
export const GEMS = ['mittens', 'dunkie', 'prickle', 'frybo', 'waffles', 'boba', 'biscuit', 'scoop'];
const EGG = 'jinni';

// squish-currency.js (design v6), its gem() and what it uses, unchanged
function design() {
  const SZ = 160;
  const PAL = { gem: [[34, 6, 104], [86, 30, 196], [140, 58, 240], [120, 196, 255], [236, 250, 255]] };
  const cv = (w, h) => { const c = document.createElement('canvas'); c.width = w; c.height = h || w; return c; };
  function fit(im, box) {
    const N = 320, c = cv(N), x = c.getContext('2d'); x.drawImage(im, 0, 0, N, N);
    const d = x.getImageData(0, 0, N, N).data; let x0 = N, y0 = N, x1 = 0, y1 = 0;
    for (let y = 0; y < N; y++) for (let X = 0; X < N; X++) if (d[(y * N + X) * 4 + 3] > 40) { if (X < x0) x0 = X; if (X > x1) x1 = X; if (y < y0) y0 = y; if (y > y1) y1 = y; }
    if (x1 <= x0) return null;
    const w = x1 - x0 + 1, h = y1 - y0 + 1, s = box / Math.max(w, h), o = cv(box);
    o.getContext('2d').drawImage(c, x0, y0, w, h, (box - w * s) / 2, (box - h * s) / 2, w * s, h * s); return o;
  }
  function gmap(c, pal, gam) {
    const x = c.getContext('2d'), D = x.getImageData(0, 0, c.width, c.height), d = D.data; let lo = 1, hi = 0;
    const lum = i => (0.3 * d[i] + 0.59 * d[i + 1] + 0.11 * d[i + 2]) / 255;
    for (let i = 0; i < d.length; i += 4) if (d[i + 3] > 40) { const l = lum(i); if (l < lo) lo = l; if (l > hi) hi = l; }
    const rg = Math.max(0.05, hi - lo), n = pal.length - 1;
    for (let i = 0; i < d.length; i += 4) {
      if (!d[i + 3]) continue; const t = Math.pow(Math.min(1, Math.max(0, (lum(i) - lo) / rg)), gam) * n, j = Math.min(n - 1, Math.floor(t)), f = t - j, A = pal[j], B = pal[j + 1];
      d[i] = A[0] + (B[0] - A[0]) * f; d[i + 1] = A[1] + (B[1] - A[1]) * f; d[i + 2] = A[2] + (B[2] - A[2]) * f;
    }
    x.putImageData(D, 0, 0); return c;
  }
  function sil(c, col) { const o = cv(c.width), x = o.getContext('2d'); x.drawImage(c, 0, 0); x.globalCompositeOperation = 'source-in'; x.fillStyle = col; x.fillRect(0, 0, o.width, o.height); return o; }
  function star(x, cx, cy, r, a) {
    x.save(); x.globalAlpha = a; x.fillStyle = '#ffffff'; x.beginPath();
    for (let i = 0; i < 8; i++) { const ang = i * Math.PI / 4 - Math.PI / 2, rr = i % 2 ? r * 0.28 : r; x.lineTo(cx + Math.cos(ang) * rr, cy + Math.sin(ang) * rr); }
    x.closePath(); x.fill(); x.restore();
  }
  function gem(im) {
    const c = cv(SZ), x = c.getContext('2d'), B = SZ - 30, m = im && fit(im, B);
    if (!m) return '';
    gmap(m, PAL.gem, 1.15);
    const f = cv(B), y = f.getContext('2d'), cx = B / 2, cy = B * 0.46, n = 12;
    const pts = Array.from({ length: n }, (_, i) => { const a = i / n * Math.PI * 2 + 0.2; return [cx + Math.cos(a) * B * 0.78, cy + Math.sin(a) * B * 0.78, a]; });
    for (let i = 0; i < n; i++) {
      const p = pts[i], q = pts[(i + 1) % n], mid = (p[2] + Math.PI / n), lit = Math.cos(mid - (-2.3));
      y.beginPath(); y.moveTo(cx, cy); y.lineTo(p[0], p[1]); y.lineTo(q[0], q[1]); y.closePath();
      y.fillStyle = lit > 0 ? 'rgba(255,255,255,' + (0.1 + lit * 0.28).toFixed(3) + ')' : 'rgba(30,0,110,' + (0.08 - lit * 0.26).toFixed(3) + ')'; y.fill();
    }
    y.strokeStyle = 'rgba(255,255,255,0.45)'; y.lineWidth = 1.3;
    pts.forEach(p => { y.beginPath(); y.moveTo(cx, cy); y.lineTo(p[0], p[1]); y.stroke(); });
    y.beginPath(); pts.forEach((p, i) => { const r = 0.42, X = cx + (p[0] - cx) * r, Y = cy + (p[1] - cy) * r; i ? y.lineTo(X, Y) : y.moveTo(X, Y); }); y.closePath(); y.stroke();
    let g = y.createLinearGradient(0, 0, B, B); g.addColorStop(0.18, 'rgba(255,255,255,0)'); g.addColorStop(0.3, 'rgba(255,255,255,0.5)'); g.addColorStop(0.4, 'rgba(255,255,255,0)'); y.fillStyle = g; y.fillRect(0, 0, B, B);
    const mx = m.getContext('2d'); mx.globalCompositeOperation = 'source-atop'; mx.drawImage(f, 0, 0);
    g = mx.createRadialGradient(B * 0.3, B * 0.22, 2, B * 0.3, B * 0.22, B * 0.5); g.addColorStop(0, 'rgba(255,255,255,0.6)'); g.addColorStop(1, 'rgba(255,255,255,0)'); mx.fillStyle = g; mx.fillRect(0, 0, B, B);
    const o = 15, dk = sil(m, '#2a0a6e'), wh = sil(m, '#ffffff');
    for (let i = 0; i < 16; i++) { const a = i / 16 * Math.PI * 2; x.drawImage(dk, o + Math.cos(a) * 5.5, o + Math.sin(a) * 5.5 + 1.5); }
    for (let i = 0; i < 16; i++) { const a = i / 16 * Math.PI * 2; x.drawImage(wh, o + Math.cos(a) * 2.8, o + Math.sin(a) * 2.8); }
    x.drawImage(m, o, o);
    star(x, SZ * 0.8, SZ * 0.2, 15, 0.95); star(x, SZ * 0.22, SZ * 0.8, 9, 0.85);
    return c.toDataURL('image/png');
  }
  window.gemOf = (k) => new Promise((r) => { const i = new Image(); i.onload = () => r(gem(i)); i.onerror = () => r(''); i.src = `/export/tripo/${k}/${k}-front.svg`; });
}

const args = process.argv.slice(2);
const tryDir = args[0] === '--try' ? args[1] : null;
const keys = tryDir ? args.slice(2) : [...GEMS, EGG];
for (const k of keys) if (!fs.existsSync(path.join(TRIPO, k, k + '-front.svg'))) throw new Error(`no front picture for ${k}`);

const browser = await chromium.launch();
const page = await browser.newPage();
// one http origin for the page and the pictures (a file:// picture would taint the canvas)
await page.route('http://gems.local/**', (route) => {
  const p = decodeURIComponent(new URL(route.request().url()).pathname);
  if (p === '/') return route.fulfill({ contentType: 'text/html', body: '<!doctype html><body></body>' });
  const m = /^\/export\/tripo\/([a-z0-9-]+)\/([a-z0-9-]+\.svg)$/.exec(p);
  const f = m && path.join(TRIPO, m[1], m[2]);
  if (f && fs.existsSync(f)) return route.fulfill({ contentType: 'image/svg+xml', body: fs.readFileSync(f) });
  return route.fulfill({ status: 404, body: '' });
});
await page.goto('http://gems.local/');
await page.evaluate(design);
for (const [i, k] of keys.entries()) {
  const url = await page.evaluate((k) => window.gemOf(k), k);
  if (!url) throw new Error(`gem of ${k}: nothing drawn`);
  const out = tryDir ? path.join(tryDir, k + '.png') : path.join(SHOP_IMG, k === EGG ? 'gem-jinni.png' : `gem-${i}.png`);
  fs.mkdirSync(path.dirname(out), { recursive: true });
  fs.writeFileSync(out, Buffer.from(url.split(',')[1], 'base64'));
  console.log(`${k} -> ${out}`);
}
await browser.close();
