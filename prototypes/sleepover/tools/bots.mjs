// Simulated players on the real rules: how hard each level is.   node tools/bots.mjs [games per level]
// Each has a person's reaction time (about 260 ms, varying) and slips; they only know what the screen shows.
import '../src/engine.js';
const { Game, LEVELS, BLITZ, rngOf } = globalThis.Sleepover;
const N = +(process.argv[2] || 300), DT = 1000 / 60;
const gauss = r => Math.sqrt(-2 * Math.log(1 - r())) * Math.cos(2 * Math.PI * r());
// policy: 'masher' never hides; 'jumpy' hides at the first footstep of anything; 'handle' waits for the handle;
// 'reader' tells Mama from the cat and people walking by, and lets go when she stops if the handle would be too late;
// 'expert' also times the stop to cut it close
const P = {
  masher: {}, jumpy: { rt: 270, sd: 50 }, handle: { rt: 260, sd: 45 }, reader: { rt: 265, sd: 50, slip: 0.06 }, expert: { rt: 215, sd: 30, slip: 0.02 },
};
function play(level, policy, seed) {
  const g = new Game(level, seed), r = rngOf(seed * 7 + 13), b = P[policy], rt = () => Math.max(150, b.rt + gauss(r) * b.sd);
  let hold = true, at = Infinity, want = true, lampTap = Infinity, alarmTap = Infinity, resumeAt = 300, slow = 0;
  const set = (w, delay) => { if (w !== want) { want = w; at = g.t + delay; } };
  hold = false; want = false; set(true, 300);
  let V = null, seenStop = 0;
  for (let i = 0; i < 60 * 400 && !g.over; i++) {
    g.events.length = 0;
    if (g.t >= at && hold !== want) { hold = want; at = Infinity; }
    if (g.t >= lampTap) { g.tapLamp(); lampTap = Infinity; }
    if (g.t >= alarmTap) { g.tapAlarm(); alarmTap = Infinity; }
    g.step(DT, hold);
    // how long it takes everyone (and the feathers) to be hidden, as a player learns it
    const need = Math.max(...g.sq.map(q => q.dive), g.feathers * 125) + 20;
    for (const e of g.events) {
      if (e.type === 'lampOn') lampTap = policy === 'masher' ? Infinity : g.t + rt() + 380 + r() * 300;
      if (e.type === 'alarm') alarmTap = policy === 'masher' ? Infinity : g.t + rt() + 420 + r() * 350;
      if (e.type === 'caught') { want = false; hold = false; at = Infinity; }
      if (policy === 'masher') continue;
      if (policy === 'jumpy' && (e.type === 'step' || e.type === 'catIn' || e.type === 'chime')) set(false, rt());
      if (e.type === 'handle') set(false, rt());
      if (policy === 'reader' || policy === 'expert') {
        // walking: a slip = fooled by a fake
        if ((e.type === 'catIn' || e.type === 'chime') && r() < b.slip) set(false, rt());
        if (e.type === 'stop') {
          const spare = g.L.handle - need - b.rt - 40;
          if (policy === 'reader') { if (spare < 0) set(false, rt()); else if (r() < b.slip) set(false, rt()); }
          else { const wait = g.L.stop[0] + g.L.handle - need - 130 + gauss(r) * 45; if (spare < 30) set(false, Math.max(b.rt, wait)); }
        }
        if (e.type === 'step' && g.V && g.V.kind === 'walker' && e.near > 0.9 && r() < b.slip * 2) set(false, rt());
      }
    }
    if (policy === 'masher') { if (!g.freeze) set(true, 120); continue; }
    // back out when it's quiet: no one at the door
    const v = g.V, quiet = !v || v.ph === 'leave' || (policy !== 'jumpy' && v.ph === 'walk' && (v.kind === 'cat' || v.kind === 'walker' || v.kind === 'chime' || v.u < v.dur * 0.5));
    if (!g.freeze && !want && quiet && !(g.lamp && lampTap < Infinity)) { if (!slow) slow = g.t + rt() + 80; if (g.t >= slow) { set(true, 0); slow = 0; } } else slow = 0;
  }
  return g;
}
const pct = x => String(Math.round(100 * x)).padStart(3) + '%';
console.log(`${N} games a level each. fail / 1 / 2 / 3 stars, average party, caught a game\n`);
for (const pol of Object.keys(P)) {
  console.log(pol.toUpperCase());
  LEVELS.forEach((L, i) => {
    const s = [0, 0, 0, 0]; let party = 0, c = 0, pf = 0, dead = 0, fooled = 0, checks = 0;
    for (let k = 0; k < N; k++) { const g = play(L, pol, 1000 * (i + 1) + k), st = g.over === 'hearts' ? 0 : g.stars(); s[st]++; party += g.party; c += g.st.caught; pf += g.st.perfect + g.st.close; dead += g.over === 'hearts'; fooled += g.st.fooled; checks += g.st.checks; }
    console.log(`  ${String(i + 1).padStart(2)} ${L.name.padEnd(21)} fail ${pct(s[0] / N)}  1* ${pct(s[1] / N)}  2* ${pct(s[2] / N)}  3* ${pct(s[3] / N)}   party ${Math.round(party / N)}  caught ${(c / N).toFixed(1)}  out of hearts ${pct(dead / N)}  checks ${(checks / N).toFixed(1)} close ${(pf / N).toFixed(1)}`);
  });
  const sc = [], tm = []; for (let k = 0; k < N; k++) { const g = play(BLITZ, pol, 90000 + k); sc.push(g.score()); tm.push(g.t / 1000); } sc.sort((a, b) => a - b); tm.sort((a, b) => a - b);
  console.log(`  BLITZ median ${sc[N >> 1]} points, ${tm[N >> 1].toFixed(0)} s; best 10% ${sc[Math.floor(N * 0.9)]} points, ${tm[Math.floor(N * 0.9)].toFixed(0)} s\n`);
}
