// The web prototype's moments (prototypes/sleepover/index.html) for a side-by-side with Unity's (Program.cs `scenes`):
// each scene of scenes.json played on the page with Playwright's fake clock (16 ms frames), the rules held still and
// the moment set by hand the same way Program.cs sets it (covers, hold, Mama's visit, a caught), the moves started by
// hand (the director off), a PNG of the stage every `every` ms: <out>/proto/<scene>-NNNN.png (832 x 384 at `scale`).
//   node tools/unity/bedroom-test/proto.mjs <out> [scene,scene] [scale]
// (Playwright: NODE_PATH to a node_modules with it, as frames.mjs.)
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const out = path.resolve(process.argv[2]), only = process.argv[3] ? process.argv[3].split(',') : null, scale = +(process.argv[4] || 2);
const { chromium } = createRequire(import.meta.url)('playwright');
const scenes = JSON.parse(fs.readFileSync(path.join(here, 'scenes.json'), 'utf8')).filter(s => !only || only.includes(s.name));
const page0 = 'file:///' + path.resolve(here, '../../../prototypes/sleepover/index.html').replace(/\\/g, '/');
fs.mkdirSync(path.join(out, 'proto'), { recursive: true });
const b = await chromium.launch();
// the stage 1170 x 540 at 1:1 (view.js fit: the window less 22), shot at 832 / 1170 x scale
const p = await b.newPage({ viewport: { width: 1192, height: 562 }, deviceScaleFactor: scale * 832 / 1170 });
await p.clock.install({ time: 0 });
await p.goto(page0);
await p.clock.pauseAt(5000);   // (time stands still between the steps: only runFor moves it)
await p.clock.runFor(800);
// the prototype's squad in its slots (squad.js CAST): who is at slot i
const KEYS = ['duchess', 'nibbles', 'mittens', 'biscuit', 'bao'], DIVE = [460, 320, 240, 380, 640];
for (const sc of scenes) {
  // a night with all five (LEVELS[3]), the LIGHTS OUT word gone, then the rules held still
  await p.evaluate(() => { window.__sl.begin(3); });
  await p.clock.runFor(1500);
  await p.evaluate(([sc, KEYS]) => {
    const S = window.__sl, G = S.G; G.step = () => {}; G.events = []; S.dir(1e9);
    G.hold = sc.hold; S.hold = sc.hold; G.V = null; G.freeze = 0;
    KEYS.forEach((k, i) => { const c = S.CR[k]; c.q.c = sc.covers[i]; c.c = sc.covers[i]; c.m = null; c.stop = 0; if (sc.hops) c.hop = sc.hops[i]; c.wait = 0; c.from = { x: c.f[0], y: c.f[1], s: c.f[2] }; c.pa = sc.covers[i] > 0 ? 0 : 1; });
    window.__scn = { t: 0, sc, letgo: !sc.hold, done: 0 };
  }, [sc, KEYS]);
  let shot = 0;
  for (let t = 0; t <= sc.ms; t += 16) {
    await p.evaluate(([dt, KEYS, DIVE]) => {
      const S = window.__sl, G = S.G, s = window.__scn, sc = s.sc;
      for (; s.done < sc.at.length && sc.at[s.done][0] <= s.t; s.done++) {
        const a = sc.at[s.done];
        if (a[1] === 'move') { const c = S.CR[KEYS[a[2]]]; c.m = null; S.start(c, a[3], a[4], a[5] >= 0 ? S.CR[KEYS[a[5]]] : undefined); }
        else if (a[1] === 'letgo') { s.letgo = true; G.hold = false; S.hold = false; }
        else if (a[1] === 'visit') { G.V = Object.assign(G.V || { kind: a[2], side: 1, n: 3, p: 0, i: 0 }, { kind: a[2], ph: a[3], u: 0, dur: a[4] }); }
        else if (a[1] === 'shut') G.events.push({ type: 'shut' });
        else if (a[1] === 'caught') { G.freeze = 2100; G.hold = false; S.hold = false; s.letgo = true; G.events.push({ type: 'caught', why: a[2], key: a[3] }); }
      }
      // the rules, by hand: covers going in (let go) or out (held), the visit's clock, the freeze's
      KEYS.forEach((k, i) => { const q = S.CR[k].q; if (G.freeze) return; q.c = s.letgo ? Math.min(1, q.c + dt / DIVE[i]) : Math.max(0, q.c - dt / 170); });
      if (G.V) G.V.u += dt; if (G.freeze) { G.freeze = Math.max(0, G.freeze - dt); if (!G.freeze) { KEYS.forEach(k => { S.CR[k].q.c = 1; }); G.V = null; } }
      s.t += dt;
    }, [16, KEYS, DIVE]);
    await p.clock.runFor(16);
    if (t % sc.every < 16) {
      const f = path.join(out, 'proto', `${sc.name}-${String(shot++).padStart(4, '0')}.png`);
      await p.locator("#s").screenshot({ path: f }); if (process.env.TRACE) console.log(f, await p.evaluate(() => [window.__scn.t, performance.now(), window.__sl.CR.mittens.m && window.__sl.CR.mittens.m.t]));
    }
  }
  console.log('proto', sc.name, shot, 'shots');
}
await b.close();
