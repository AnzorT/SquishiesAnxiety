// The sketch's own frames at the moments Program.cs shots draws (prototypes/dance-machine/demo.html in Chrome, its clock
// faked: performance.now is ours, 60 frames a second), for the side-by-side: the first card, a solo song played by the
// sketch's bot at 6.3 s, FEVER (0.4 s after it starts), a battle at 9.3 s (your turn), the MOVES demo at 1.2 s.
//   node tools/unity/club-machine-test/sketch-shots.mjs <dir> [playwright's node_modules]      -> <dir>/sketch-*.png (852 x 393 at 2x)
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const dir = path.resolve(process.argv[2]); fs.mkdirSync(dir, { recursive: true });
const req = createRequire(process.argv[3] ? path.resolve(process.argv[3]) + '/' : (process.env.PW ? path.resolve(process.env.PW) + '/' : import.meta.url));
const { chromium } = req('playwright');
const demo = 'file:///' + path.resolve(here, '../../../prototypes/dance-machine/demo.html').replace(/\\/g, '/');
const b = await chromium.launch({ args: ['--allow-file-access-from-files', '--autoplay-policy=no-user-gesture-required'] });
const shots = [
  { name: 'first', q: '', run: null },
  { name: 'play', q: '?bot=1', run: { battle: false, until: 'T>=6.3' } },
  { name: 'fever', q: '?bot=1', run: { battle: false, until: 'fever' } },
  { name: 'battle', q: '?bot=1', run: { battle: true, until: 'T>=9.3' } },
  { name: 'moves', q: '', run: { moves: true, until: 'T>=1.2' } },
];
for (const s of shots) {
  const p = await b.newPage({ viewport: { width: 852, height: 393 }, deviceScaleFactor: 2 });
  await p.addInitScript(() => { let t = 0; const real = performance.now.bind(performance); window.__fake = false; performance.now = () => window.__fake ? t : real(); window.__setT = v => { t = v; }; window.__getT = () => t; });
  await p.goto(demo + s.q);
  await p.waitForFunction(() => window.READY, null, { timeout: 60000 });
  if (s.run) {
    await p.evaluate(async (r) => {
      window.__fake = true; let now = 100000; __setT(now);
      PT.length = 0;
      if (r.moves) { document.getElementById('ov').style.display = 'none'; startMoves(); } else startSong(r.battle);
      const t0 = now; let feverAt = -1;
      for (let f = 0; f < 3000; f++) {
        now += 1000 / 60; __setT(now);
        await new Promise(res => requestAnimationFrame(res));
        const T = r.moves ? (now - t0) / 1000 : (now - G.t0) / 1000;
        if (r.until === 'fever') { if (G.fever && feverAt < 0) feverAt = T; if (feverAt >= 0 && T >= feverAt + 0.4) break; }
        else if (T >= +r.until.slice(3)) break;
      }
      await new Promise(res => requestAnimationFrame(res));
    }, s.run);
  } else await p.waitForTimeout(1500);
  await p.screenshot({ path: path.join(dir, 'sketch-' + s.name + '.png') });
  const st = await p.evaluate(() => ({ T: G.playing ? +((performance.now() - G.t0) / 1000).toFixed(3) : null, score: G.score, combo: G.combo, hype: +G.hype.toFixed(1), fever: G.fever }));
  console.log(s.name, JSON.stringify(st));
  await p.close();
}
await b.close();
