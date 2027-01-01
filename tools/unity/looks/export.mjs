// The looks' pictures for the app: node tools/unity/looks/export.mjs   (needs tools/unity/house-test built in Release)
//   unity/Assets/Resources/Menu/looks/<look>/house-<season>-<lv>.svg.bytes   the main house, its rooms open as at level <lv>
//                                     /map-<season>-<lv>.svg.bytes           the island map
//                                     /park-<season>.svg.bytes               the Game Park
//   (gzip SVG, drawn on the device: Menu/IslandLook.cs, MenuView.Looks.cs, House/View/HouseMapView.cs)
//   .../looks/looks.json   the rooms' levels, and each look's front door (its leaf, and what's in front of it): the door that swings open
//   .../looks/<look>.jpg.bytes, classic.jpg.bytes   a picture of each house, for HOUSE DESIGN and the unlock
import fs from 'node:fs'; import path from 'node:path'; import zlib from 'node:zlib'; import crypto from 'node:crypto'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
import { load, lookState, LOOKS, STEPS } from './look.mjs'; import { readBase, mapSvg } from './map.mjs'; import { appMaps } from './app-map.mjs';
const REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../../..'), RES = 'Assets/Resources/Menu/looks', OUT = path.join(REPO, 'unity', RES);
const { chromium } = createRequire(REPO + '/')('playwright');
// (a new file's .meta: a guid of its own path, the same every run)
const meta = (rel, folder) => { const f = path.join(REPO, 'unity', rel + '.meta'); if (!fs.existsSync(f)) fs.writeFileSync(f, 'fileFormatVersion: 2\nguid: ' + crypto.createHash('md5').update('squish:' + rel).digest('hex') + '\n' + (folder ? 'folderAsset: yes\nDefaultImporter' : 'TextScriptImporter') + ':\n  externalObjects: {}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n'); };
const dir = rel => { fs.mkdirSync(path.join(REPO, 'unity', rel), { recursive: true }); meta(rel, true); };
const ALL = 999;   // (every room open: the park, the door and the cards)
let bytes = 0;
const write = (rel, data) => { fs.writeFileSync(path.join(OUT, rel), data); meta(RES + '/' + rel); bytes += data.length; };
// (nothing moves in the app's stills; an opacity="0" thing isn't there)
const still = s => s.replace(/<animate(?:Transform|Motion)?\b[^>]*\/>/g, '');
const gz = s => zlib.gzipSync(still(s), { level: 9 });
dir(RES);
const b = await chromium.launch(), page = await b.newPage(), base = await readBase(page, appMaps()), doc = { steps: STEPS, looks: [] };
for (const look of LOOKS) {
  dir(RES + '/' + look); const Sc = load(look);
  for (const season of ['sunny', 'rainy', 'snowy']) {
    for (const lv of STEPS) { const st = lookState(Sc, look, lv, season); write(`${look}/house-${season}-${lv}.svg.bytes`, gz(Sc.svg(st))); write(`${look}/map-${season}-${lv}.svg.bytes`, gz(mapSvg(Sc, st, look, base))); }
    const st = lookState(Sc, look, ALL, season); st.park = true; write(`${look}/park-${season}.svg.bytes`, gz(Sc.svg(st)));
  }
  Sc.svg(lookState(Sc, look, ALL, 'sunny')); const { doorLeaf: leaf, doorFront: front } = Sc.M;
  if (!leaf || !front || /url\(/.test(leaf + front)) throw new Error(look + ': its door');
  doc.looks.push({ id: look, leaf, front });
}
write('looks.json', JSON.stringify(doc));
// the houses' pictures: the scene's x 190..810, y 2..352 at 900 x 508
await page.close();
for (const look of [null, ...LOOKS]) { const Sc = load(look), k = 900 / 620, p = await b.newPage({ viewport: { width: 900, height: 508 } });
  await p.setContent(`<body style="margin:0;overflow:hidden"><div style="position:absolute;left:${-190 * k}px;top:${-2 * k}px;width:${1000 * k}px;height:${460 * k}px">${still(Sc.svg(lookState(Sc, look, ALL, 'sunny')))}</div>`);
  write((look || 'classic') + '.jpg.bytes', await p.screenshot({ type: 'jpeg', quality: 88 })); await p.close(); }
await b.close(); console.log((bytes / 1e6).toFixed(2) + ' MB in ' + path.relative(REPO, OUT));
