// Simulated players on the real rules: how a build and a tapper turn into stars.   node tools/bots.mjs [songs each]
// A build is one of: LAZY (3 clips, no effects), RANDOM (clips and effects anywhere), PAIRS (four A+B pairs, effects on the
// beat dots). A tapper is one of: NONE (never taps), CASUAL (a tap every beat or so, +-70 ms, some off the beat), GOOD (every
// beat, +-35 ms). The hype is stepped at 20 steps a second and the taps are judged on the beat grid, as the page does.
import '../src/engine.js';
const { Hype, plan, buildScore, emptySong, newSlot, TRACKS, EFFECTS, stars, final, SLOTS, SPOTS, clipAt } = globalThis.DropBeat;
const N = +(process.argv[2] || 300);
let seed = 12345; const rnd = () => (seed = (seed * 16807) % 2147483647) / 2147483647, pick = a => a[Math.floor(rnd() * a.length)];
const gauss = () => Math.sqrt(-2 * Math.log(1 - rnd())) * Math.cos(2 * Math.PI * rnd());
const fxs = (n, kinds) => { const k = EFFECTS.map(e => e.id).sort(() => rnd() - 0.5).slice(0, kinds); return Array.from({ length: SPOTS }, (_, i) => (i < n ? pick(k) : null)).sort(() => rnd() - 0.5); };
const BUILDS = {
  LAZY: () => { const s = emptySong(); for (let i = 0; i < 3; i++) s[i] = newSlot(Math.floor(rnd() * TRACKS.length)); return s; },
  RANDOM: () => { const s = emptySong(); for (let i = 0; i < SLOTS; i++) if (rnd() < 0.85) { s[i] = newSlot(Math.floor(rnd() * TRACKS.length)); if (rnd() < 0.5) s[i].fx[Math.floor(rnd() * SPOTS)] = pick(EFFECTS).id; } return s; },
  PAIRS: () => { const s = emptySong(), ps = [0, 1, 2, 3, 4].sort(() => rnd() - 0.5).slice(0, 4), kinds = EFFECTS.map(e => e.id).sort(() => rnd() - 0.5).slice(0, 4); ps.forEach((p, j) => { s[2 * j] = newSlot(2 * p); s[2 * j + 1] = newSlot(2 * p + 1); s[2 * j + 1].fx[0] = kinds[j]; s[2 * j].fx[2] = kinds[(j + 1) % 4]; }); return s; },
};
const TAPPERS = { NONE: null, CASUAL: { sd: 0.07, every: 1, off: 0.2 }, GOOD: { sd: 0.035, every: 1, off: 0.03 } };
function song(slots, tap) {
  const p = plan(slots), B = buildScore(p), H = new Hype(p, B.total); let fx = 0;
  const taps = [];
  if (tap) for (const c of p.clips) for (let b = 0; b < c.beats; b += tap.every) { const t = c.start + b * c.spb + gauss() * tap.sd + (rnd() < tap.off ? c.spb * 0.5 : 0); if (rnd() < 0.9) taps.push(t); }
  taps.sort((a, b) => a - b); let ti = 0;
  for (let t = 0; t <= p.length; t += 0.05) {
    while (fx < p.effects.length && p.effects[fx].t <= t) { H.effect(); fx++; }
    while (ti < taps.length && taps[ti] <= t) H.tap(taps[ti++]);
    H.step(t);
  }
  return { B, hype: H.avg, stars: stars(B.total, H.avg), len: p.length };
}
console.log(`${N} songs each: average build score, average hype, share of 1 / 2 / 3 stars, song length\n`);
for (const b in BUILDS) {
  console.log(b);
  for (const t in TAPPERS) {
    const st = [0, 0, 0, 0]; let sb = 0, sh = 0, len = 0;
    for (let i = 0; i < N; i++) { const r = song(BUILDS[b](), TAPPERS[t]); st[r.stars]++; sb += r.B.total; sh += r.hype; len += r.len; }
    const pc = x => String(Math.round(100 * x / N)).padStart(3) + '%';
    console.log(`  ${t.padEnd(7)} build ${(sb / N).toFixed(0).padStart(3)}  hype ${(sh / N).toFixed(0).padStart(3)}   1* ${pc(st[1])}  2* ${pc(st[2])}  3* ${pc(st[3])}   ${(len / N).toFixed(0)} s`);
  }
}
