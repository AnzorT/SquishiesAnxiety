// Checks Drop the Beat's port (Rules.cs: `dotnet run -c Release -- rules > out/rules.json`) against the sketch's own rules
// (prototypes/dance-club/src/engine.js): the tracks, each build's plan, score, hype, stars, rewards, beats, the save's
// round trip, the previews (music.js preview) and the sound cues (music.js tick: what starts when).
//   node rules.mjs out/rules.json
import fs from 'node:fs'; import path from 'node:path'; import vm from 'node:vm'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const R = JSON.parse(fs.readFileSync(process.argv[2] || path.join(here, 'out/rules.json'), 'utf8'));
const ctx = { Math, Array, Number, Object, JSON, isNaN }; ctx.globalThis = ctx; vm.createContext(ctx);
vm.runInContext(fs.readFileSync(path.join(here, '../../../prototypes/dance-club/src/engine.js'), 'utf8'), ctx);
const E = ctx.DropBeat;
let bad = 0, checks = 0;
const eq = (what, a, b, tol = 1e-9) => { checks++; const ok = typeof a === 'number' && typeof b === 'number' ? Math.abs(a - b) <= tol : JSON.stringify(a) === JSON.stringify(b); if (!ok) { bad++; if (bad < 25) console.log('MISMATCH', what, 'port', JSON.stringify(a), 'sketch', JSON.stringify(b)); } };
// the tracks
eq('track count', R.tracks.length, E.TRACKS.length);
R.tracks.forEach((t, i) => { const T = E.TRACKS[i]; for (const k of ['id', 'pair', 'side', 'bpm', 'bars', 'name', 'part']) eq(`track ${i} ${k}`, t[k], T[k]); eq(`track ${i} cols`, t.cols, T.cols);
  const bar = 4 * 60 / T.bpm; eq(`track ${i} preview`, t.pv, [T.side === 'A' ? bar : 0, 2 * bar]); });
// the builds
for (const s of R.songs) {
  const slots = s.slots.map(t => (t < 0 ? null : E.newSlot(t))), p = E.plan(slots), sc = E.buildScore(p), tag = s.slots.join(',');
  eq(`clean ${tag}`, s.clean, E.clean(slots).map(x => (x ? x.t : -1)));
  eq(`clips ${tag}`, s.clips.length, p.clips.length);
  p.clips.forEach((c, i) => { const q = s.clips[i]; if (!q) return; eq(`clip ${i} ${tag}`, [q.slot, q.track, q.beats, q.beat0, q.join], [c.slot, c.track, c.beats, c.beat0, c.join]); eq(`clip ${i} start`, q.start, c.start); eq(`clip ${i} dur`, q.dur, c.dur); });
  eq(`length ${tag}`, s.length, p.length); eq(`beats ${tag}`, s.beats, p.beats);
  eq(`score ${tag}`, s.score, { total: sc.total, fill: sc.fill, joins: sc.joins, clashes: sc.clashes });
  if (!p.clips.length) continue;
  // the hype at the game's steps (game.js frame: step, then the clip that began)
  const hy = new E.Hype(p, sc.total); let ci = -1, bands = '';
  for (let t = 0; t <= p.length + 1e-9; t += 0.05) { const b = hy.step(t); if (b) bands += b[0]; const c = E.clipAt(p, t), k = p.clips.indexOf(c); if (k !== ci) { ci = k; hy.clip(c.join); } }
  eq(`hype ${tag}`, s.hype.h, hy.h, 1e-6); eq(`hype avg ${tag}`, s.hype.avg, hy.avg, 1e-6); eq(`bands ${tag}`, s.hype.bands, bands);
  const st = E.stars(sc.total, hy.avg);
  eq(`stars ${tag}`, s.stars, st); eq(`coins ${tag}`, s.coins, E.REWARDS.coins(st)); eq(`fun gain ${tag}`, s.funGain, E.REWARDS.funGain(st));
  eq(`fun after ${tag}`, s.funAfter, [0, 37.5, 95].map(f => E.REWARDS.funAfter(f, st)));
  s.beatAt.forEach((b, i) => eq(`beatAt ${i} ${tag}`, b, E.beatAt(p, p.length * i / 5)));
  // music.js start/tick: each clip at its start (a rough 0.33 s before a clash), the boom on a joined B, the end
  const cues = [];
  for (const c of p.clips) { if (c.join === 'clash') cues.push(['Rough', c.start - 0.33, c.track]); cues.push(['Clip', c.start, c.track]); if (c.join === 'joined' && c.T.side === 'B') cues.push(['Boom', c.start, c.track]); }
  cues.push(['End', p.length - 0.01, -1]); cues.sort((a, b) => a[1] - b[1]);
  eq(`cues ${tag}`, s.cues.map(c => [c[0], +c[1].toFixed(9), c[2]]), cues.map(c => [c[0], +c[1].toFixed(9), c[2]]));
}
// stars at set points
eq('stars table', R.stars, [[0, 0], [50, 30], [70, 70], [100, 100], [45, 45], [60, 37.5]].map(([b, h]) => E.stars(b, h)));
console.log(`${checks} checks, ${bad} mismatches (${R.songs.length} builds)`);
process.exit(bad ? 1 : 0);
