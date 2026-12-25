// Simulated players on the real rules: how a build turns into stars (no effects, no pads any more: only songs).   node tools/bots.mjs [songs each]
// A build is one of: LAZY (3 clips), RANDOM (clips anywhere), PAIRS (four A+B pairs in a row). The hype is stepped at 20 steps a second,
// each clip that begins bumps it (as the page does).
import '../src/engine.js';
const { Hype, plan, buildScore, emptySong, newSlot, TRACKS, stars, SLOTS } = globalThis.DropBeat;
const N = +(process.argv[2] || 300);
let seed = 12345; const rnd = () => (seed = (seed * 16807) % 2147483647) / 2147483647;
const BUILDS = {
  LAZY: () => { const s = emptySong(); for (let i = 0; i < 3; i++) s[i] = newSlot(Math.floor(rnd() * TRACKS.length)); return s; },
  RANDOM: () => { const s = emptySong(); for (let i = 0; i < SLOTS; i++) if (rnd() < 0.85) s[i] = newSlot(Math.floor(rnd() * TRACKS.length)); return s; },
  PAIRS: () => { const s = emptySong(), ps = [0, 1, 2, 3, 4].sort(() => rnd() - 0.5).slice(0, 4); ps.forEach((p, j) => { s[2 * j] = newSlot(2 * p); s[2 * j + 1] = newSlot(2 * p + 1); }); return s; },
};
function song(slots) {
  const p = plan(slots), B = buildScore(p), H = new Hype(p, B.total); let ci = 0;
  for (let t = 0; t <= p.length; t += 0.05) { while (ci < p.clips.length && p.clips[ci].start <= t) H.clip(p.clips[ci++].join); H.step(t); }
  return { B, hype: H.avg, stars: stars(B.total, H.avg), len: p.length };
}
console.log(`${N} songs each: average song score, average hype, share of 1 / 2 / 3 stars, song length\n`);
for (const b in BUILDS) {
  const st = [0, 0, 0, 0]; let sb = 0, sh = 0, len = 0;
  for (let i = 0; i < N; i++) { const r = song(BUILDS[b]()); st[r.stars]++; sb += r.B.total; sh += r.hype; len += r.len; }
  const pc = x => String(Math.round(100 * x / N)).padStart(3) + '%';
  console.log(`  ${b.padEnd(7)} score ${(sb / N).toFixed(0).padStart(3)}  hype ${(sh / N).toFixed(0).padStart(3)}   1* ${pc(st[1])}  2* ${pc(st[2])}  3* ${pc(st[3])}   ${(len / N).toFixed(0)} s`);
}
