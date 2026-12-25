// HOW TO PLAY's action poses, drawn: tools/unity/howto-poses (dotnet) writes each pose's rig markup into <svg dir>; this
// draws them in Chromium into unity/Assets/Resources/HowTo/poses/<name>.png (cut to the creature, at POSE_H px to its height at rest) and
// writes poses.json there: per pose its size and where its ground is, in units of the creature's height at rest, so a
// picture can stand a pose where the standing cut-out would stand (and a hop floats above that ground).
//   node tools/unity/howto-poses/poses.mjs <svg dir> [--sheet out.png]
// poses.json: { name: { key, w, h, ax, gy } }, w / h the picture's size over the rest height, ax the body's middle across
// the picture (0..1 from its left), gy the ground down the picture (0..1 from its top; over 1: the feet are off it).
import fs from 'node:fs';
import crypto from 'node:crypto';
import path from 'node:path';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';

const require = createRequire(import.meta.url);
const { chromium } = require('playwright');
const HERE = path.dirname(fileURLToPath(import.meta.url));
const REPO = path.resolve(HERE, '../../..');
const arg = n => { const i = process.argv.indexOf(n); return i < 0 ? null : process.argv[i + 1]; };
const OUT = arg('--out') ? path.resolve(arg('--out')) : path.join(REPO, 'unity', 'Assets', 'Resources', 'HowTo', 'poses');
const SRC = path.resolve(process.argv[2] || '/tmp/howto-poses');
const SHEET = arg('--sheet');
const PX = 1024, POSE_H = 200;   // the creature's height at rest, in the picture's px (a tile shows it ~180 px tall)
const NOISE = '<feTurbulence type="fractalNoise" baseFrequency="1.5" numOctaves="2" seed="7"></feTurbulence>';

function clean(name, svg) {
  const root = /^<svg viewBox="0 0 100 100" width="100%" height="100%" style="[^"]*"/;
  if (!root.test(svg)) throw new Error(`${name}: the rig markup's root changed: ${svg.slice(0, 120)}`);
  svg = svg.replace(root, `<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" viewBox="-25 -25 150 150" width="${PX}" height="${PX}"`);
  svg = svg.replace(/<ellipse fill="#6a1b9a" opacity="[0-9.]+"[^>]*>(<\/ellipse>)?/, '');   // its ground shadow
  const ft = (svg.match(/<filter id="(ft_[^"]+)"/) || [])[1];
  if (ft) svg = svg.replace(/<g filter="none">/g, `<g filter="url(#${ft})">`);
  svg = svg.replace(/<feImage href="grain"[^>]*>(<\/feImage>)?/g, NOISE);
  return svg;
}

const files = fs.readdirSync(SRC).filter(f => f.endsWith('.svg'));
const rests = Object.fromEntries(files.filter(f => f.endsWith('-rest.svg')).map(f => [f.slice(0, -9), f]));
const poses = files.filter(f => !f.endsWith('-rest.svg')).map(f => f.slice(0, -4));
const keyOf = JSON.parse(fs.readFileSync(path.join(SRC, 'keys.json'), 'utf8'));

const browser = await chromium.launch();
const page = await browser.newPage();
await page.setContent('<canvas id="c"></canvas>');
// draws one svg on a canvas: its alpha box (in PX space) and, given a crop, the cropped picture scaled to POSE_H
async function draw(svg, crop, k) {
  return page.evaluate(async ({ svg, crop, k, PX }) => {
    const img = new Image();
    img.src = 'data:image/svg+xml;base64,' + btoa(unescape(encodeURIComponent(svg)));
    await img.decode();
    const c = document.getElementById('c'); c.width = PX; c.height = PX;
    const g = c.getContext('2d'); g.clearRect(0, 0, PX, PX); g.drawImage(img, 0, 0, PX, PX);
    const d = g.getImageData(0, 0, PX, PX).data;
    let x0 = PX, y0 = PX, x1 = -1, y1 = -1;
    for (let y = 0; y < PX; y++) for (let x = 0; x < PX; x++) if (d[(y * PX + x) * 4 + 3] > 8) { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
    const box = { x0, y0, x1: x1 + 1, y1: y1 + 1 };
    if (!crop) return { box };
    const pad = 2, bw = box.x1 - box.x0 + pad * 2, bh = box.y1 - box.y0 + pad * 2;
    const o = document.createElement('canvas'); o.width = Math.round(bw * k); o.height = Math.round(bh * k);
    const og = o.getContext('2d'); og.imageSmoothingQuality = 'high';
    og.drawImage(c, box.x0 - pad, box.y0 - pad, bw, bh, 0, 0, o.width, o.height);
    return { box: { x0: box.x0 - pad, y0: box.y0 - pad, x1: box.x1 + pad, y1: box.y1 + pad }, png: o.toDataURL('image/png') };
  }, { svg, crop, k, PX });
}

fs.mkdirSync(OUT, { recursive: true });
const restBox = {};
for (const [key, f] of Object.entries(rests)) restBox[key] = (await draw(clean(key, fs.readFileSync(path.join(SRC, f), 'utf8')), false)).box;
const json = {}, restAr = {};
for (const [key, r] of Object.entries(restBox)) restAr[key] = +((r.y1 - r.y0) / (r.x1 - r.x0)).toFixed(4);
for (const name of poses.sort((a, b) => a.localeCompare(b, 'en', { numeric: true }))) {
  const key = keyOf[name]; const r = restBox[key];
  if (!r) throw new Error(`${name}: no ${key}-rest.svg`);
  const { box, png } = await draw(clean(name, fs.readFileSync(path.join(SRC, name + '.svg'), 'utf8')), true, POSE_H / (r.y1 - r.y0));
  const rh = r.y1 - r.y0, w = box.x1 - box.x0, h = box.y1 - box.y0;
  json[name] = { key, w: +(w / rh).toFixed(4), h: +(h / rh).toFixed(4), ax: +(((r.x0 + r.x1) / 2 - box.x0) / w).toFixed(4), gy: +((r.y1 - box.y0) / h).toFixed(4) };
  fs.writeFileSync(path.join(OUT, name + '.png'), Buffer.from(png.split(',')[1], 'base64'));
  console.log(`${name.padEnd(26)} ${key.padEnd(10)} w ${json[name].w} h ${json[name].h} ax ${json[name].ax} gy ${json[name].gy}`);
}
fs.writeFileSync(path.join(OUT, 'poses.json'), JSON.stringify({ rest: restAr, poses: json }, null, 1) + '\n');

// into the app: each picture's .meta (Unity's importer: kept if there, else the catalog picture's settings with a guid of
// its own, the same every run) and the table the pictures are placed by (Ui/Cards/HowToPoses.cs)
if (!arg('--out')) {
  const tpl = fs.readFileSync(path.join(REPO, 'unity/Assets/Resources/Feed/howto/catalog-food.png.meta'), 'utf8');
  const guid = s => crypto.createHash('md5').update('howto-pose:' + s).digest('hex');
  const folderMeta = g => `fileFormatVersion: 2\nguid: ${g}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n`;
  for (const [dir, g] of [[path.dirname(OUT), guid('folder:HowTo')], [OUT, guid('folder:HowTo/poses')]])
    if (!fs.existsSync(dir + '.meta')) fs.writeFileSync(dir + '.meta', folderMeta(g));
  for (const name of Object.keys(json)) {
    const m = path.join(OUT, name + '.png.meta');
    if (!fs.existsSync(m)) fs.writeFileSync(m, tpl.replace(/^guid: [0-9a-f]+$/m, 'guid: ' + guid(name)));
  }
  const jm = path.join(OUT, 'poses.json.meta');
  if (fs.existsSync(jm)) fs.rmSync(jm);
  fs.rmSync(path.join(OUT, 'poses.json'));   // (the table below is what the app reads)
  for (const f of fs.readdirSync(OUT)) if (f.endsWith('.png') && !json[f.slice(0, -4)]) { fs.rmSync(path.join(OUT, f)); fs.rmSync(path.join(OUT, f + '.meta'), { force: true }); }
  const n = v => v.toFixed(4) + 'f';
  const cs = `// Made by tools/unity/howto-poses (poses.mjs): don't edit, run it again.
// HOW TO PLAY's action poses (Resources/HowTo/poses/<name>.png): each one's size and ground, in units of its creature's
// height at rest, and each creature's height / width at rest. HowToArt.Pose stands them where a cut-out would stand.
using System.Collections.Generic;

namespace SquishSquad.Ui.Cards
{
    public static class HowToPoses
    {
        /// <summary>A pose's picture: its width and height over the creature's height at rest, the body's middle across
        /// it (0..1 from the left) and the ground down it (0..1 from the top; over 1: the feet are off it).</summary>
        public readonly struct Pose
        {
            public readonly string Key; public readonly float W, H, Ax, Gy;
            public Pose(string key, float w, float h, float ax, float gy) { Key = key; W = w; H = h; Ax = ax; Gy = gy; }
        }

        /// <summary>Each creature's height / width at rest, as the rig draws it.</summary>
        public static readonly Dictionary<string, float> RestAr = new Dictionary<string, float>
        {
${Object.entries(restAr).map(([k, v]) => `            ["${k}"] = ${n(v)},`).join('\n')}
        };

        public static readonly Dictionary<string, Pose> All = new Dictionary<string, Pose>
        {
${Object.entries(json).map(([k, p]) => `            ["${k}"] = new Pose("${p.key}", ${n(p.w)}, ${n(p.h)}, ${n(p.ax)}, ${n(p.gy)}),`).join('\n')}
        };
    }
}
`;
  fs.writeFileSync(path.join(REPO, 'unity/Assets/Scripts/Ui/Cards/HowToPoses.cs'), cs);
  const csm = path.join(REPO, 'unity/Assets/Scripts/Ui/Cards/HowToPoses.cs.meta');
  if (!fs.existsSync(csm)) fs.writeFileSync(csm, `fileFormatVersion: 2\nguid: ${guid('HowToPoses.cs')}\n`);
}

// a contact sheet to look at: each pose on its ground line, at one scale
if (SHEET) {
  const cells = Object.keys(json).map(n => {
    const p = json[n], H = 150, gx = 90, gy = 200, ph = p.h * H, pw = p.w * H;
    const src = 'data:image/png;base64,' + fs.readFileSync(path.join(OUT, n + '.png')).toString('base64');
    return `<div style="position:relative;width:180px;height:230px;display:inline-block;border:1px solid #ddd;margin:2px;background:#fff8ee">
      <div style="position:absolute;left:0;right:0;top:${gy}px;border-top:2px solid #b98"></div>
      <img src="${src}" style="position:absolute;left:${gx - p.ax * pw}px;top:${gy - p.gy * ph}px;width:${pw}px;height:${ph}px">
      <div style="position:absolute;left:4px;top:206px;font:12px sans-serif">${n}</div></div>`;
  }).join('');
  await page.setViewportSize({ width: 6 * 186 + 20, height: 400 });
  await page.setContent(`<body style="margin:6px">${cells}</body>`);
  await page.screenshot({ path: SHEET, fullPage: true });
}
await browser.close();
