// The sketch's cards as Chrome lays them out (prototypes/dance-club/index.html at k = 1: a 1192 x 562 window fits the
// stage at 1170 x 540): each element's box in stage px, to place the port's pieces by (BeatCards' numbers were read here).
//   NODE_PATH=<playwright's node_modules> node layout.mjs [own]
import path from 'path';
import { fileURLToPath } from 'url';
import { createRequire } from 'module';
const require = createRequire(import.meta.url);
const { chromium } = require('playwright');
const HERE = path.dirname(fileURLToPath(import.meta.url)), P = path.resolve(HERE, '../../../prototypes/dance-club');
const own = +(process.argv[2] || 12);
const b = await chromium.launch();
const p = await b.newPage({ viewport: { width: 1192, height: 562 } });
await p.goto('file://' + path.join(P, 'index.html'));
await p.evaluate(n => { localStorage.clear(); localStorage.setItem('dropbeat.own', String(n)); }, own); await p.reload(); await p.waitForTimeout(1500);
const dump = async (title, sels) => {
  console.log('== ' + title);
  const r = await p.evaluate(sels => {
    const s = document.querySelector('#s').getBoundingClientRect();
    const o = [];
    for (const sel of sels) document.querySelectorAll(sel).forEach((e, i) => { if (i > 2 && !sel.endsWith('!')) return; const r = e.getBoundingClientRect(); if (!r.width) return; const cs = getComputedStyle(e); o.push(`${sel}[${i}] x ${(r.x - s.x).toFixed(1)} y ${(r.y - s.y).toFixed(1)} w ${r.width.toFixed(1)} h ${r.height.toFixed(1)}  font ${cs.fontSize} lh ${cs.lineHeight}`); });
    return o;
  }, sels);
  r.forEach(l => console.log('  ' + l));
};
await dump('pick', ['.card', '.card h2', '.card .sub', '.squad', '.sq', '.sq .pic', '.sq .pic>img', '.sq b', '.sq .bar', '.sq .pc', '.sq .ck', '.card .row', '.card .b', '.note', '#ttl', '#ttl small', '.orb']);
await p.evaluate(() => __db.rulesCard()); await p.waitForTimeout(300);
await dump('rules', ['.card', '.card h2', '.how', '.hw', '.hw svg', '.hw b', '.card .row', '.card .b']);
await p.evaluate(() => { __db.setSong([{ t: 0 }, { t: 1 }]); __db.buildCard(); }); await p.waitForTimeout(300);
await dump('build', ['#hint', '.lst', '.it', '.sbar', '.fd', '.ghost']);
await p.evaluate(() => { __db.begin(); }); await p.waitForTimeout(500);
await p.evaluate(() => { __db.result(); }); await p.waitForTimeout(1500);
await dump('result', ['.card', '.mid', '.pill', '.big', '.stars', '.stars svg', '.stats', '.stats div', '.stats b', '.tip', '.afts', '.aft', '.aft b', '.bar2', '.aft span', '.card .row', '.card .b']);
await b.close();
