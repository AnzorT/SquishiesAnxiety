// The Dance Club games' scenes for their poster cards (make-posters.py): each game's moment shot from its playable
// sketch at the poster window's shape (1268 x 715, 1.773 : 1) and big enough to fill it, no words, no HUD. The same
// moments as the club's old 808 x 401 posters (club-beat-test/make-art.mjs, club-machine-test/cut-art.mjs,
// club-hockey-test/cut-art.mjs: the song at hype 95; a battle in FEVER; a rally against Mittens), shot taller.
// Writes webgame/test/out/game-posters/club/{beat,machine,hockey}.png.
//   NODE_PATH=<playwright's node_modules> node tools/unity/game-posters/export-club-scenes.mjs [repo with prototypes/] [ids...]
// (the repo defaults to this one: the club's sketches live in prototypes/dance-club, dance-machine, air-hockey)
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url)), repo = path.resolve(here, '../../..');
const args = process.argv.slice(2);
const src = args[0] && fs.existsSync(path.join(args[0], 'prototypes')) ? path.resolve(args.shift()) : repo;
const only = new Set(args);
const want = id => only.size === 0 || only.has(id);
const req = createRequire(process.env.NODE_PATH ? path.resolve(process.env.NODE_PATH) + '/' : import.meta.url);
const { chromium } = req('playwright');
const out = path.join(repo, 'webgame/test/out/game-posters/club'); fs.mkdirSync(out, { recursive: true });
const fileUrl = f => 'file:///' + f.split(path.sep).join('/');
const ASPECT = 1268 / 715;

const b = await chromium.launch({ args: ['--allow-file-access-from-files'] });

// ---- Drop the Beat: the sketch's song at hype 95, the booth and the orbs hidden (make-art.mjs's) ----
if (want('beat')) {
  const p = await b.newPage({ viewport: { width: 1192, height: 562 }, deviceScaleFactor: 3 });
  await p.goto(fileUrl(path.join(src, 'prototypes/dance-club/index.html')));
  await p.evaluate(() => { localStorage.clear(); localStorage.setItem('dropbeat.own', '12'); }); await p.reload();
  for (let i = 0; i < 300 && !(await p.evaluate(() => window.__db && __db.stillsLeft === 0)); i++) await p.waitForTimeout(100);
  await p.click('[data-next]'); await p.waitForTimeout(700);
  await p.evaluate(() => { __db.setSong([0, 1, 4, 5, 6, 7].map(t => ({ t }))); __db.buildCard(); __db.begin(); });
  await p.waitForTimeout(4000);
  await p.evaluate(() => { __db.hype.h = 95; });
  await p.waitForTimeout(1300);
  const s = await p.evaluate(() => {
    const S = document.querySelector('#s'), r = S.getBoundingClientRect();
    for (const c of S.children) if (!(c.style.transform || '').includes('scale(1.22)')) c.style.visibility = 'hidden';
    return { x: r.x, y: r.y, w: r.width, h: r.height };
  });
  await p.waitForTimeout(80);
  const h = 540, w = h * ASPECT;
  await p.screenshot({ path: path.join(out, 'beat.png'), clip: { x: s.x + (s.w - w) / 2, y: s.y, width: w, height: h } });
  console.log('beat', s);
  await p.close();
}

// ---- Dance Machine: a battle in FEVER, the HUD hidden (cut-art.mjs's) ----
if (want('machine')) {
  const p = await b.newPage({ viewport: { width: 852, height: 393 }, deviceScaleFactor: 3 });
  await p.goto(fileUrl(path.join(src, 'prototypes/dance-machine/demo.html')) + '?battle=1&bot=1');
  await p.waitForFunction(() => window.READY, null, { timeout: 60000 });
  await p.waitForFunction(() => G.fever && songT() > 4, null, { timeout: 120000, polling: 100 });
  await p.waitForTimeout(700);
  await p.evaluate(() => document.body.classList.add('sheet'));
  const h = 393, w = h * ASPECT;
  await p.screenshot({ path: path.join(out, 'machine.png'), clip: { x: (852 - w) / 2, y: 0, width: w, height: h } });
  console.log('machine');
  await p.close();
}

// ---- Air Hockey: a rally against Mittens, the crowd cheering, no cards and no scoreboard (cut-art.mjs's) ----
if (want('hockey')) {
  const p = await b.newPage({ viewport: { width: 1170, height: 540 }, deviceScaleFactor: 3 });
  p.on('pageerror', e => console.log('hockey page error', e.message));
  await p.goto(fileUrl(path.join(src, 'prototypes/air-hockey/index.html')));
  await p.waitForTimeout(600);
  // (no words on a poster: the scoreboard (display, drawn into the cached back layer) and the rival's name on the sign
  // (mqSpr) drawn blank)
  await p.evaluate(() => { window.display = () => {}; window.mqSpr = () => mk(MQ.w, MQ.h)[0]; bgKey = null; });
  await p.evaluate(async () => { start(); for (let i = 0; i < 600 && !(crowd && crowd.every(m => m.ok)); i++) await new Promise(r => setTimeout(r, 25));
    st = 'play'; cd = 0; goT = 0; Object.assign(me, { x: 300, y: 380, vx: 0, vy: 0 }); tgt.x = 300; tgt.y = 380; Object.assign(puck, { x: 520, y: 330, vx: 600, vy: -220, show: true, fade: 1 });
    bgKey = null;
    for (let i = 0; i < 6; i++) await new Promise(r => requestAnimationFrame(r)); });
  await p.evaluate(() => { for (const c of document.querySelectorAll('.card')) c.hidden = true; document.getElementById('pb').hidden = true; });
  await p.waitForTimeout(100);
  const h = 540, w = h * ASPECT;
  await p.screenshot({ path: path.join(out, 'hockey.png'), clip: { x: (1170 - w) / 2, y: 0, width: w, height: h } });
  console.log('hockey');
  await p.close();
}
await b.close();
