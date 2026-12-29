// node tools/unity/looks/preview.mjs <out dir> <name>,<look|->,<house|park|map>,<sunny|rainy|snowy>,<level>[,<width>] ...   pictures to look at
import fs from 'node:fs'; import { createRequire } from 'node:module'; import { load, lookState } from './look.mjs'; import { readBase, mapSvg } from './map.mjs'; import { appMaps } from './app-map.mjs';
const { chromium } = createRequire(import.meta.url)('playwright'), [, , out, ...jobs] = process.argv, b = await chromium.launch();
for (const j of jobs) { const [n, look, pk, season, lv, W = 1400] = j.split(','), lk = look === '-' ? null : look, Sc = load(lk), st = lookState(Sc, lk, +lv, season); if (pk === 'park') st.park = true;
  const p = await b.newPage({ viewport: { width: pk === 'map' ? 852 : +W, height: pk === 'map' ? 393 : Math.round(W * 0.4615) }, deviceScaleFactor: pk === 'map' ? W / 852 : 1 });
  const svg = pk === 'map' ? mapSvg(Sc, st, lk, await readBase(p, appMaps())) : Sc.svg(st);
  await p.setContent('<body style="margin:0"><div style="width:100vw;height:100vh">' + svg + '</div>'); await p.waitForTimeout(200); await p.screenshot({ path: out + '/' + n + '.png' }); await p.close(); fs.writeFileSync(out + '/' + n + '.svg', svg); }
await b.close();
