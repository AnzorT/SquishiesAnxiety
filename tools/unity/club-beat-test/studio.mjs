// The studio's cells (Program.cs studio) drawn in Chrome: a contact sheet, and each cell's feet read from its pixels as
// the sketch's footOf does, next to the ones BeatStudio.Foot gives from the shapes.
//   NODE_PATH=<playwright's node_modules> node studio.mjs <studio dir>
import fs from 'fs';
import path from 'path';
import { createRequire } from 'module';
const require = createRequire(import.meta.url);
const { chromium } = require('playwright');
const dir = path.resolve(process.argv[2] || 'out/studio');
const names = fs.readdirSync(dir).filter(f => f.endsWith('.svg')).sort();
const feet = JSON.parse(fs.readFileSync(path.join(dir, 'feet.json'), 'utf8'));
const cells = names.map(n => ({ name: n.replace(/\.svg$/, ''), svg: fs.readFileSync(path.join(dir, n), 'utf8') }));
const b = await chromium.launch();
const p = await b.newPage({ viewport: { width: 1200, height: 900 } });
await p.setContent('<body style="margin:0;background:#1a1030"></body>');
const out = await p.evaluate(async cells => {
  const res = [];
  const sheet = document.createElement('canvas'), per = 8, size = 150;
  sheet.width = per * size; sheet.height = Math.ceil(cells.length / per) * (size + 14);
  const sx = sheet.getContext('2d'); sx.fillStyle = '#2a1a48'; sx.fillRect(0, 0, sheet.width, sheet.height); sx.font = '11px sans-serif';
  for (let i = 0; i < cells.length; i++) {
    const c = cells[i], n = +c.svg.match(/width="(\d+)"/)[1];
    const img = new Image(); img.src = 'data:image/svg+xml;charset=utf-8,' + encodeURIComponent(c.svg);
    try { await img.decode(); } catch (e) { res.push({ name: c.name, err: String(e) }); continue; }
    const cv = document.createElement('canvas'); cv.width = cv.height = n; cv.getContext('2d').drawImage(img, 0, 0, n, n);
    const w = Math.round(n * 0.5), d = cv.getContext('2d').getImageData(Math.round(n * 0.25), 0, w, n).data;
    let foot = 113 / 130;
    outer: for (let y = n - 1; y > 0; y--) for (let x = 0; x < w; x += 2) if (d[(y * w + x) * 4 + 3] > 110) { foot = (y + 1) / n; break outer; }
    res.push({ name: c.name, foot });
    const X = (i % per) * size, Y = Math.floor(i / per) * (size + 14);
    sx.drawImage(cv, X, Y, size, size); sx.strokeStyle = '#ff5fd0'; sx.beginPath(); sx.moveTo(X, Y + foot * size); sx.lineTo(X + size, Y + foot * size); sx.stroke();
    sx.fillStyle = '#fff'; sx.fillText(c.name, X + 3, Y + size + 11);
  }
  return { res, png: sheet.toDataURL('image/png') };
}, cells);
fs.writeFileSync(path.join(dir, 'contact.png'), Buffer.from(out.png.split(',')[1], 'base64'));
let worst = 0;
for (const r of out.res) {
  if (r.err) { console.log(r.name, 'ERROR', r.err); continue; }
  const s = feet[r.name], d = Math.abs(s - r.foot) * 130; worst = Math.max(worst, d);
  console.log(r.name.padEnd(22), 'chrome', r.foot.toFixed(3), 'shapes', s.toFixed(3), 'diff', d.toFixed(1), 'cell units');
}
console.log('worst', worst.toFixed(1), 'cell units (of 130)');
await b.close();
