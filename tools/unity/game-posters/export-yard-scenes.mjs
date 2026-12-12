// The yard games' scenes for their new poster cards (2026-12-11, the user: every mini-game's card becomes "a simple image
// that has the name with the same text format as the ones in the game park and the image of the game"): each yard
// game's intro poster (yg-intros.js, YardGames.POSTER) drawn on its own in Chromium, big, into a box the size of the
// park card's window (1268 x 715 px, the park's 1.77 : 1), with Mittens posed by the real rig (YardGames.posterRig, as
// the Game Park's posters show Mittens) and the poster's own title hidden: make-posters.py letters the park's title
// over it. Out: webgame/test/out/game-posters/yard/<id>.png (2 x the window, cut down later) + <id>.json (where the
// old title sat, as fractions of the box: the new one goes there).
//
//   NODE_PATH=<playwright's node_modules> node tools/unity/game-posters/export-yard-scenes.mjs [ids...]
//
// The web build is tools/unity/house/harness.mjs's (webgame/test/out/unity-house), the player the lv12 house fixture.
import fs from 'node:fs';
import path from 'node:path';
import { pathToFileURL } from 'node:url';
import { launch, buildWeb, REPO, WORK } from '../house/harness.mjs';
import { loadFixtures } from '../house/fixtures.mjs';

const OUT = path.join(REPO, 'webgame/test/out/game-posters/yard');
const BOX = { w: 423, h: 239 }, DPR = 6;   // (css px; the picture 2 x the window's px)
// each game: its title's lines (to find it), the poster's focus (preserveAspectRatio: the action sits left in most)
const GAMES = {
  hoop: { align: 'xMinYMid' }, dunk: { align: 'xMinYMid' }, climb: { align: 'xMinYMid' }, soccer: { align: 'xMinYMid' },
  hop: { align: 'xMinYMid' }, tramp: { align: 'xMinYMid' }, slide: { align: 'xMinYMid' }, corn: { align: 'xMinYMid' }, pong: { align: 'xMinYMid' },
};
const HERO = 'mittens', OPP = 'bao';
const only = process.argv.slice(2);

await buildWeb();
fs.mkdirSync(OUT, { recursive: true });
const browser = await launch();
const fx = loadFixtures().find(f => f.name === 'lv12');
const ctx = await browser.newContext({ viewport: { width: 1200, height: 700 }, deviceScaleFactor: DPR });
const page = await ctx.newPage();
const errs = [];
page.on('pageerror', e => errs.push(e.message));
await page.route(/^https?:/, r => r.abort());
await page.addInitScript(F => {
  try { localStorage.clear(); } catch (e) { /* none */ }
  const set = (k, v) => localStorage.setItem(k, typeof v === 'string' ? v : JSON.stringify(v));
  set('squishsquad.profile.v1', Object.assign({ level: 1, coins: 100, owned: [] }, F.profile || {}));
  if (F.collection) set('squishsquad.collection.v1', F.collection);
  if (F.house) set('ssHouse5b', F.house);
}, fx);
await page.goto(pathToFileURL(path.join(WORK, 'App.dc.html')).href + '?screen=menu');
await page.waitForFunction(() => !!(window.YardGames && window.YardGames.POSTER && window.RiveRig && window.SquishSquad), null, { timeout: 120000 });
await page.waitForTimeout(1500);

for (const id of Object.keys(GAMES)) {
  if (only.length && !only.includes(id)) continue;
  const g = GAMES[id];
  const r = await page.evaluate(({ id, BOX, g, HERO, OPP }) => {
    document.querySelectorAll('#__poster').forEach(e => e.remove());
    const host = document.createElement('div'); host.id = '__poster';
    host.style.cssText = 'position:fixed;left:0;top:0;z-index:2147483647;overflow:hidden;background:#fff;width:' + BOX.w + 'px;height:' + BOX.h + 'px;';
    const SQ = window.SquishSquad, c = (SQ.ROSTER || []).find(x => x.key === HERO) || {};
    const src = SQ.src ? SQ.src(c.id) : '';
    host.innerHTML = window.YardGames.POSTER[id]('gp' + id + '_', { src, name: c.name || '' });
    const svg = host.querySelector('svg'); svg.style.cssText = 'display:block;width:100%;height:100%;';
    svg.setAttribute('preserveAspectRatio', g.align + ' slice');
    document.body.appendChild(host);
    window.YardGames.posterRig(host, HERO, { opp: OPP });
    return true;
  }, { id, BOX, g, HERO, OPP });
  await page.waitForTimeout(2600);   // (the rig settles ~0.9 s, then it's a still)
  // the poster's title: the group of Fredoka lettering (three <text>s a line: extrusion, ink, face) that's biggest
  const t = await page.evaluate(() => {
    const host = document.getElementById('__poster'), hb = host.getBoundingClientRect();
    const st = document.getElementById('__still') || document.head.appendChild(Object.assign(document.createElement('style'), { id: '__still' }));
    st.textContent = '*,*::before,*::after{animation:none!important;transition:none!important;}';
    let best = null, area = 0;
    host.querySelectorAll('g[font-family]').forEach(e => {
      if (!/Fredoka/.test(e.getAttribute('font-family')) || e.querySelectorAll(':scope > text').length < 3) return;
      const b = e.getBoundingClientRect(); if (b.width * b.height > area) { area = b.width * b.height; best = e; }
    });
    if (!best) return null;
    const b = best.getBoundingClientRect();
    const lines = []; const tx = best.querySelectorAll(':scope > text'); for (let i = 2; i < tx.length; i += 3) lines.push(tx[i].textContent);
    best.style.display = 'none';
    return { box: [(b.left - hb.left) / hb.width, (b.top - hb.top) / hb.height, b.width / hb.width, b.height / hb.height], lines };
  });
  await page.waitForTimeout(100);
  const el = await page.$('#__poster');
  await el.screenshot({ path: path.join(OUT, id + '.png') });
  fs.writeFileSync(path.join(OUT, id + '.json'), JSON.stringify({ id, align: g.align, title: t }, null, 1));
  console.log(id, t ? t.lines.join(' / ') + ' at ' + t.box.map(v => v.toFixed(3)).join(',') : 'no title found');
}
if (errs.length) console.log('page errors:', errs.slice(0, 5).join(' | '));
await browser.close();
