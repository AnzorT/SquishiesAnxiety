// Simulated DJs on the real rules: how hard each track is on each difficulty.   node tools/bots.mjs [sets per track]
// Each hits every prompt a little early or late (a person's spread, wider on the slides, the scratches and the drop) and
// now and then misses one outright; they tap nothing else.
import '../src/engine.js';
const { Game, TRACKS, DIFF_NAME, REWARDS, rngOf } = globalThis.DropBeat;
const N = +(process.argv[2] || 300), DT = 1 / 60;
const gauss = r => Math.sqrt(-2 * Math.log(1 - r())) * Math.cos(2 * Math.PI * r());
// sd: timing spread (s); slip: a prompt missed outright; late: a little behind the beat on average
// gap: the quickest two moves can follow each other (s)
const P = { kid: { sd: 0.085, slip: 0.08, late: 0.02, gap: 0.24 }, casual: { sd: 0.062, slip: 0.045, late: 0.012, gap: 0.19 }, careful: { sd: 0.045, slip: 0.02, late: 0.008, gap: 0.16 }, expert: { sd: 0.028, slip: 0.008, late: 0, gap: 0.13 } };
function play(opts, who, seed) {
  const g = new Game(Object.assign({ seed }, opts)), r = rngOf(seed * 7 + 13), b = P[who], plan = new Map(); let last = -1;
  for (let t = 0; !g.over && t < 900; t += DT) {
    // the prompts as they appear: when this player will move for each
    for (const p of g.live(t)) if (!plan.has(p.id)) {
      const k = p.kind === 'pad' ? 1 : p.kind === 'drop' ? 1.5 : 1.3;
      let at = r() < b.slip ? null : p.t + b.late + gauss(r) * b.sd * k;
      if (at != null) { at = Math.max(at, last + b.gap * (p.kind === 'pad' ? 1 : 1.6)); last = at; }
      plan.set(p.id, at);
    }
    for (const p of g.live(t)) { const at = plan.get(p.id); if (at != null && t >= at && !p.st) { g.input(p.ctl, at, p.kind === 'pad' ? null : p.kind === 'scratch' ? 'scratch' : p.kind === 'drop' ? 'twist' : p.dir); plan.set(p.id, null); } }
    g.step(t + DT);
  }
  return g;
}
const pct = x => String(Math.round(100 * x)).padStart(3) + '%';
console.log(`${N} sets a track each. fizzled / 1 / 2 / 3 stars, average share, energy (low point), fun and coins a set\n`);
for (const who of Object.keys(P)) {
  console.log(who.toUpperCase());
  for (let d = 0; d < 3; d++) {
    TRACKS.forEach((T, i) => {
      const s = [0, 0, 0, 0]; let acc = 0, lo = 0, fun = 0, coins = 0, len = 0, np = 0;
      for (let k = 0; k < N; k++) { const g = play({ track: i, diff: d }, who, 1000 * (i + 1) + k), st = g.stars(); s[st]++; acc += g.acc; lo += g.minE; fun += REWARDS.funGain(st, d); coins += REWARDS.setCoins(st, d); len = g.end; np = g.prompts.length; }
      console.log(`  ${DIFF_NAME[d].padEnd(6)} ${T.name.padEnd(17)} fizzled ${pct(s[0] / N)}  1* ${pct(s[1] / N)}  2* ${pct(s[2] / N)}  3* ${pct(s[3] / N)}   share ${(acc / N).toFixed(2)}  low ${Math.round(lo / N)}  fun +${Math.round(fun / N)}  coins ${Math.round(coins / N)}   (${np} prompts, ${Math.round(len)} s)`);
    });
  }
  let sc = 0, tm = 0, co = 0; const NB = Math.max(20, N / 5);
  for (let k = 0; k < NB; k++) { const g = play({ blitz: true }, who, 77 + k); sc += g.score; tm += g.t; co += REWARDS.blitzCoins(g.score); }
  console.log(`  BLITZ  ${Math.round(sc / NB)} points in ${Math.round(tm / NB)} s, ${Math.round(co / NB)} coins a run`);
}
