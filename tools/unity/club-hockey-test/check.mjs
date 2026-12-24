// The sketch's own physics and rival (prototypes/air-hockey/index.html) playing a match against each rival, frame by
// frame (1/60 s), with Math.random a fixed LCG and a scripted finger (Program.cs Bot: the same), every frame's
// [state, score us, score them, puck x, y, our mallet x, y, theirs x, y] written to <out.json> for Program.cs check.
// The page's own frame loop is stopped first; its sounds made silent (they draw random numbers too).
//   node tools/unity/club-hockey-test/check.mjs <out.json> <playwright's node_modules>
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const out = path.resolve(process.argv[2] || 'traces.json');
const req = createRequire(process.argv[3] ? path.resolve(process.argv[3]) + '/' : import.meta.url);
const { chromium } = req('playwright');
const sketch = path.resolve(here, '../../../prototypes/air-hockey/index.html');
const b = await chromium.launch();
const p = await b.newPage({ viewport: { width: 1170, height: 540 } });
await p.goto('file:///' + sketch.split(path.sep).join('/'));
await p.waitForTimeout(500);
const traces = await p.evaluate(() => {
  window.frame = () => {};   // (the page's loop: its next frame finds this and stops)
  for (const f of ['horn', 'cheerSnd', 'beep', 'jingle', 'clack', 'thud', 'crowdSnd', 'initAudio']) window[f] = () => {};
  const SEEDS = { mittens: 11, bao: 23, peachy: 37, ribbit: 41, tutti: 53 };
  const tri = (f, P) => Math.abs(2 * ((f % P) / P) - 1);
  const ST = { menu: 0, count: 1, play: 2, goal: 3, over: 4 };
  const res = {};
  for (const k of Object.keys(SEEDS)) {
    let s = SEEDS[k];
    Math.random = () => { s = s * 16807 % 2147483647; return s / 2147483647; };
    // a fresh rival's state (as a new HockeySim), then start()'s resets (its drawing and crowd left out)
    dif = k; seen = { x: CX, y: CY, vx: 0, vy: 0 }; seenT = 0; aimErr = 0; blunT = 0; bankT = 0; bankW = 0; aiT = { x: R - 90, y: CY };
    puck.x = CX; puck.y = CY; puck.vx = puck.vy = 0; puck.show = true;
    sc = [0, 0]; cheerT = [0, 0]; stuckT = 0; puffs = []; puck.fade = 1; Object.assign(me, { x: L + 90, y: CY, vx: 0, vy: 0 }); Object.assign(op, { x: R - 90, y: CY, vx: 0, vy: 0 });
    tgt.x = me.x; tgt.y = me.y; aiT.x = op.x; aiT.y = op.y;
    serve(0); st = 'count'; cd = 3; lastCount = 4; goT = 0;
    const fr = [];
    for (let f = 0; f < 60 * 900 && st !== 'over'; f++) {
      if (puck.x < CX) {
        if (me.x < puck.x - 12) { tgt.x = puck.x + 30; tgt.y = puck.y + 30 * (tri(f, 61) - .5); }
        else { tgt.x = Math.max(30, puck.x - 70); tgt.y = puck.y + (puck.y < CY ? 60 : -60); }
      }
      else { tgt.x = 110 + 120 * tri(f, 240); tgt.y = CY + 160 * (tri(f, 173) - .5); }
      update(1 / 60);
      fr.push([ST[st], sc[0], sc[1], puck.x, puck.y, me.x, me.y, op.x, op.y]);
    }
    res[k] = { seed: SEEDS[k], frames: fr };
  }
  return res;
});
fs.mkdirSync(path.dirname(out), { recursive: true });
fs.writeFileSync(out, JSON.stringify(traces));
for (const [k, v] of Object.entries(traces)) { const l = v.frames[v.frames.length - 1]; console.log(k, v.frames.length, 'frames, final', l[1] + '-' + l[2]); }
await b.close();
