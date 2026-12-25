// Runs scenarios on the sketch's own code (prototypes/dance-machine/demo.html in Chrome, its clock faked: performance.now
// is ours) and writes what happened, for Program.cs rules to compare with the Unity port (MachineGame, MachineDancer).
//   node tools/unity/club-machine-test/js-run.mjs <scenarios.json> <out.json> [playwright's node_modules]
// A scenario: { battle, bot, frames, presses: [[frame, lane]...], toggles: [[frame, on]...], sample: N }: the song started at
// t = 1000 ms, then `frames` frames of 1000/60 ms, each: its presses (press(lane)), its battle switches, game(now, dt),
// then both dancers' update(now, beats); every N frames the dancers' channels are sampled.
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const req = createRequire(process.argv[4] ? path.resolve(process.argv[4]) + '/' : (process.env.PW ? path.resolve(process.env.PW) + '/' : import.meta.url));
const { chromium } = req('playwright');
const scen = JSON.parse(fs.readFileSync(process.argv[2], 'utf8'));
const demo = path.resolve(here, '../../../prototypes/dance-machine/demo.html');
const b = await chromium.launch({ args: ['--allow-file-access-from-files', '--autoplay-policy=no-user-gesture-required'] });
const out = [];
for (const s of scen) {
  const p = await b.newPage({ viewport: { width: 852, height: 393 } });
  await p.addInitScript(() => { let t = 0; const real = performance.now.bind(performance); window.__real = real; window.__fake = false; performance.now = () => window.__fake ? t : real(); window.__setT = v => { t = v; }; });
  await p.goto('file:///' + demo.replace(/\\/g, '/') + (s.bot ? '?bot=1&nostart=1' : ''));
  await p.waitForFunction(() => window.READY, null, { timeout: 60000 });
  const r = await p.evaluate((s) => {
    window.FROZEN = true; window.__fake = true;
    const log = [], ch = [];
    let T = 0;
    const op = pop; pop = function (el, text, color) { log.push(['pop', +T.toFixed(4), el.id, text]); return op(el, text, color); };
    for (const [who, D] of [[0, dMit], [1, dBao]]) { const pl = D.play.bind(D); D.play = (name, now) => { log.push(['play', +T.toFixed(4), who, name]); pl(name, now); }; }
    let now = 1000; __setT(now);
    // (the bot runs inside game() when the page's URL has bot=1)
    startSong(!!s.battle);
    G.t0 = now + 150;   // (startSong took performance.now() + 150 already: the same)
    const presses = {}; for (const [f, l] of s.presses || []) (presses[f] = presses[f] || []).push(l);
    const tog = {}; for (const [f, on] of s.toggles || []) tog[f] = on;
    const dt = 1 / 60;
    for (let f = 0; f < s.frames; f++) {
      now = 1000 + (f + 1) * (1000 / 60); __setT(now); T = (now - G.t0) / 1000;
      for (const l of presses[f] || []) { log.push(['press', +T.toFixed(4), l]); press(l, 'btn'); }
      if (f in tog) { log.push(['battle', +T.toFixed(4), tog[f]]); setBattle(tog[f]); }
      game(now, dt);
      const bt = beats(now); dMit.update(now, bt); dBao.update(now, bt + .5);
      if (s.sample && f % s.sample === 0) ch.push([f, [...RC.map(n => +(+dMit.ext[n]).toFixed(5)), +(dMit.A[CI.bx] * dMit.xs).toFixed(5), +(dMit.o.I.ptr.x).toFixed(5), +(dMit.o.I.ptr.y).toFixed(5)],
        [...RC.map(n => +(+dBao.ext[n]).toFixed(5))]]);
      if (f % 60 === 59) log.push(['state', +T.toFixed(4), G.score, G.bao, G.combo, G.maxCombo, +G.hype.toFixed(4), G.fever ? 1 : 0]);
    }
    return { log, ch, hits: G.hits, notes: notes.filter(n => n.t < 40).map(n => [n.t, n.l, n.bar, n.j]) };
  }, s);
  out.push(r);
  await p.close();
}
await b.close();
fs.writeFileSync(process.argv[3], JSON.stringify(out));
console.log('ran', scen.length, 'scenarios on the sketch');
