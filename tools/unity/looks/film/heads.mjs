// the Pet Shop house's puppy, kitten and fish bowl in parts that can move -> web/L/{pup,kit,bowl}_*.png + web/L.json
import fs from 'node:fs'; import path from 'node:path'; import { fileURLToPath } from 'node:url'; import { createRequire } from 'node:module';
const o = JSON.parse(fs.readFileSync('web/layers.json')).pet, SC = 9;
const { chromium } = createRequire(import.meta.url)('playwright'), b = await chromium.launch(), p = await b.newPage(); await p.setContent('<body>');
const kids = n => p.evaluate(s => { const q = document.createElement('div'); q.innerHTML = '<svg>' + s + '</svg>'; return [...q.firstElementChild.children].filter(e => !/Gradient/.test(e.tagName)).map(e => new XMLSerializer().serializeToString(e)); }, o.L[n]);
const L = JSON.parse(fs.readFileSync('web/L.json', 'utf8')), grads = o.defs + (o.L.h_roofL.match(/<(linear|radial)Gradient[\s\S]*?<\/\1Gradient>/g) || []).join('');
const save = async (n, a) => { const d = await p.evaluate(async ([g, sc]) => { const q = document.createElement('div'); q.innerHTML = `<svg xmlns="http://www.w3.org/2000/svg" viewBox="220 0 540 310" width="${540 * sc}" height="${310 * sc}">${g}</svg>`; const im = new Image(); im.src = 'data:image/svg+xml;charset=utf-8,' + encodeURIComponent(new XMLSerializer().serializeToString(q.firstElementChild)); await im.decode();
  const c = document.createElement('canvas'); c.width = 540 * sc; c.height = 310 * sc; const k = c.getContext('2d', { willReadFrequently: true }); k.drawImage(im, 0, 0); const w = c.width, a = k.getImageData(0, 0, w, c.height).data; let x0 = 1e9, y0 = 1e9, x1 = -1, y1 = -1; for (let y = 0; y < c.height; y++) for (let x = 0; x < w; x++) if (a[(y * w + x) * 4 + 3] > 2) { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
  const e = document.createElement('canvas'); e.width = x1 - x0 + 1; e.height = y1 - y0 + 1; e.getContext('2d').drawImage(c, -x0, -y0); return { u: e.toDataURL('image/png').split(',')[1], x: 220 + x0 / sc, y: y0 / sc, w: e.width / sc, h: e.height / sc }; }, [grads + a.join(''), SC]);
  fs.writeFileSync(`web/L/${n}.png`, Buffer.from(d.u, 'base64')); delete d.u; L[n] = d; console.log(n, Object.values(d).map(v => v.toFixed(0)).join(' ')); };
if (process.argv[2] === 'list') { for (const n of ['h_roofL', 'h_roofR', 'h_rwall', 'h_dome']) (await kids(n)).forEach((e, i) => console.log(n, i, e.replace(' xmlns="http://www.w3.org/2000/svg"', '').slice(0, 120))); await b.close(); process.exit(); }
const PARTS = { h_roofL: { pup_head: [0, 1, 2, 3, 8, 9, 13, 14], pup_win: [10, 11, 12], pup_collar: [15, 16], pup_earL: [17, 18], pup_earR: [19, 20] },
  h_roofR: { kit_earL: [0, 1], kit_earR: [2, 3], kit_head: [4, 5, 6, 7, 8, 9, 10, 15, 16, 17, 21], kit_win: [18, 19, 20], kit_collar: [22, 23, 24, 25] },
  h_rwall: { kit_tail: [0, 1, 2], kit_wall: Array.from({ length: 48 }, (_, i) => i + 3) },
  h_dome: { bowl_glass: [0], bowl_in: [1, 2, 3, 4, 5, 6, 7, 8, 9], fish_a: [10], fish_b: [11], bowl_front: [15, 16, 17, 18], bowl_base: [19, 20, 21, 22, 23] } };
for (const n in PARTS) { const k = await kids(n); for (const m in PARTS[n]) await save(m, PARTS[n][m].map(i => k[i])); }
fs.writeFileSync('web/L.json', JSON.stringify(L)); await b.close();
