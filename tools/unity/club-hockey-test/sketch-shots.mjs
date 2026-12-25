// The sketch's own shots (prototypes/air-hockey/index.html at 852 x 393, the A15) at the moments Shots.cs draws the Unity
// port: the page's frame loop stopped and run by hand, 1/60 s a frame, the match played by the same scripted finger with
// the same random numbers (Program.cs Bot / Lcg), so the two sets show the same frame. (The crowd's confetti and the sounds
// draw their own random numbers, apart from the match's.)
//   node tools/unity/club-hockey-test/sketch-shots.mjs <dir> <playwright's node_modules>
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const dir = path.resolve(process.argv[2] || 'sketch-shots');
const req = createRequire(process.argv[3] ? path.resolve(process.argv[3]) + '/' : import.meta.url);
const { chromium } = req('playwright');
const sketch = path.resolve(here, '../../../prototypes/air-hockey/index.html');
fs.mkdirSync(dir, { recursive: true });
const b = await chromium.launch();
const p = await b.newPage({ viewport: { width: 852, height: 393 }, deviceScaleFactor: 2 });
await p.goto('file:///' + sketch.split(path.sep).join('/'));
await p.waitForFunction(() => typeof rig !== 'undefined' && rig && rigReady && rigReady(), null, { timeout: 20000 }).catch(() => console.log('(no rig yet)'));
await p.evaluate(() => {
  window.frame = () => {};
  for (const f of ['horn', 'cheerSnd', 'beep', 'jingle', 'clack', 'thud', 'crowdSnd']) window[f] = () => {};
  let s = 1, o = 12345;
  const lcg = () => { s = s * 16807 % 2147483647; return s / 2147483647; };
  const other = () => { o = o * 48271 % 2147483647; return o / 2147483647; };
  Math.random = () => /crowdFrame|crowdBuild|rigs\.js|RiveRig/.test(new Error().stack) ? other() : lcg();
  const tri = (f, P) => Math.abs(2 * ((f % P) / P) - 1);
  const S = window.__s = { f: 0, bot: false };
  S.seed = v => { s = v; };
  S.botF = f => {
    if (puck.x < CX) {
      if (me.x < puck.x - 12) { tgt.x = puck.x + 30; tgt.y = puck.y + 30 * (tri(f, 61) - .5); }
      else { tgt.x = Math.max(30, puck.x - 70); tgt.y = puck.y + (puck.y < CY ? 60 : -60); }
    } else { tgt.x = 110 + 120 * tri(f, 240); tgt.y = CY + 160 * (tri(f, 173) - .5); }
  };
  S.step = () => {
    if (S.bot && st !== 'menu') { S.botF(S.f); S.f++; }
    const dt = 1 / 60; time += dt;
    if (st !== 'pause') { update(dt); rigFrame(dt); fxStep(dt); }
    draw(); crowdFrame(dt);
  };
  S.run = ms => { for (let t = 0; t < ms; t += 1000 / 60) S.step(); };
  S.until = (c, max = 60 * 600) => { for (let i = 0; i < max; i++) { if (c()) return true; S.step(); } return false; };
});
const settle = () => p.evaluate(() => new Promise(r => requestAnimationFrame(() => requestAnimationFrame(() => setTimeout(r, 30)))));
async function shot(name, ms = 0) {
  await p.evaluate(ms => { __s.run(ms); __s.step(); }, ms);
  await settle();
  await p.screenshot({ path: path.join(dir, name + '.png') });
  console.log('shot', name, await p.evaluate(() => st + ' ' + sc[0] + '-' + sc[1] + ' frame ' + __s.f));
}
async function match(k, seed) {
  await p.evaluate(([k, seed]) => {
    document.getElementById('bMenu').onclick(); dif = k;   // (MENU: the last match left) [...document.querySelectorAll('#difs .rc')].forEach(x => x.classList.toggle('on', x.getAttribute('aria-label').toLowerCase().startsWith(k)));
    bestLine(); bgKey = ''; buildBg(); __s.run(100);
    __s.seed(seed); __s.f = 0; __s.bot = true; start();
  }, [k, seed]);
  await p.waitForFunction(() => crowd && crowd.every(m => m.ok) && rigReady(), null, { timeout: 30000 }).catch(() => console.log('(crowd not ready)'));
}

await shot('01-start', 1500);
await p.evaluate(() => show('cHow')); await shot('02-how', 100);
await match('mittens', 11);
await shot('03-count', 1200);
await shot('04-rally', 2400);
await p.evaluate(() => __s.until(() => st === 'goal'));
await shot('05-goal', 300);
await p.evaluate(() => { __s.until(() => st === 'play'); __s.until(() => st === 'goal' && lastScorer === 1); });
await shot('06-their-goal', 500);
await p.evaluate(() => pause()); await shot('07-pause'); await p.evaluate(() => resume());
await p.evaluate(() => __s.until(() => st === 'over'));
await shot('08-result', 400);
await match('tutti', 53); await shot('09-tutti', 5500);
await match('ribbit', 41); await shot('10-ribbit', 5500);
await match('peachy', 37); await shot('11-peachy', 5500);
await match('bao', 23); await shot('12-bao', 5500);
await b.close();
