// what the film needs in the work folder: the page, the creatures' art, the title's letters, the two island maps
import fs from 'node:fs'; import zlib from 'node:zlib'; import path from 'node:path'; import { fileURLToPath } from 'node:url'; import { createRequire } from 'node:module';
import { appMaps } from '../app-map.mjs'; import { readBase, mapSvg } from '../map.mjs'; import { load, lookState } from '../look.mjs';
const LOOK = process.env.FILM || 'snack', HERE = path.dirname(fileURLToPath(import.meta.url)) + '/', RES = path.resolve(HERE, '../../../../unity/Assets/Resources') + '/';
fs.mkdirSync('web/L', { recursive: true }); fs.mkdirSync('web/clips', { recursive: true });
for (const f of ['lib.js', 'kit.js', LOOK + '.js', 'film.html', 'pre.js']) fs.copyFileSync(HERE + f, 'web/' + f);
fs.writeFileSync('web/files.json', zlib.gunzipSync(fs.readFileSync(RES + 'Rig/files.bytes')));
const j = JSON.parse(fs.readFileSync(RES + 'Fonts/Baloo2_800ExtraBold.json', 'utf8')), o = {}; for (const c of 'ABCDEFGHIJKLMNOPQRSTUVWXYZ ') o[c] = j.glyphs[[...j.chars].indexOf(c)];
fs.writeFileSync('web/font.json', JSON.stringify(o));
const here = process.cwd(); process.chdir(path.resolve(HERE, '../../../..')); const maps = appMaps(); process.chdir(here);   // (the map tool runs from the repo)
const { chromium } = createRequire(HERE)('playwright'), b = await chromium.launch(), p = await b.newPage(), Sc = load(LOOK);
const base = await readBase(p, maps); fs.writeFileSync('map0.svg', maps.sunny); fs.writeFileSync('map1.svg', mapSvg(Sc, lookState(Sc, LOOK, 30, 'sunny'), LOOK, base)); await b.close();
