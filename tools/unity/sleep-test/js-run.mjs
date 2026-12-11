// The prototype's own rules (prototypes/sleepover/src/engine.js) played on the runs Program.cs plays in C#, written
// the same way, line for line, so the two can be compared:   node js-run.mjs runs.json > js.txt
// (Program.cs parity runs it; the players' policies and the lines' format are Program.cs's, mirrored here.)
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
const HERE = path.dirname(fileURLToPath(import.meta.url));
await import(pathToFileURL(path.resolve(HERE, '../../../prototypes/sleepover/src/engine.js')).href);
const { Game, LEVELS, BLITZ, rngOf, DIVE } = globalThis.Sleepover;

// SleepGame.BaseDive / Dive for any squishy (the C# side's new squads), to set the JS game's squad the same way
function baseDive(k) { if (k in DIVE) return DIVE[k]; let h = 2166136261; for (let i = 0; i < k.length; i++) h = Math.imul(h ^ k.charCodeAt(i), 16777619) >>> 0; return 260 + (h % 301); }
function dive(k, e) { const b = baseDive(k); if (e === undefined || e >= 100) return b; return b * (1 + 0.6 * (1 - Math.max(0, e) / 100)); }

const f = v => (!isFinite(v) ? (Number.isNaN(v) ? 'nan' : v > 0 ? 'inf' : '-inf') : (v === 0 ? 0 : v).toFixed(6));
const FIELDS = { paw: ['x'], step: ['near', 'soft', 'x'], handle: ['ms'], perfect: ['m'], close: ['m'], safe: ['m'], caught: ['why', 'key'], over: ['how'], fooled: ['kind'] };
function line(i, g, e) {
  const fs_ = (FIELDS[e.type] || []).map(k => typeof e[k] === 'number' ? f(e[k]) : typeof e[k] === 'boolean' ? (e[k] ? '1' : '0') : (e[k] == null ? '' : String(e[k])));
  return ['E', i, f(g.t), e.type, ...fs_].join('|');
}
function snap(i, g) {
  const V = g.V ? [g.V.kind, g.V.ph, f(g.V.p), f(g.V.u), f(g.V.dur)].join(',') : '-';
  return ['S', i, f(g.t), f(g.party), f(g.mult), f(g.relMult), f(g.feathers), g.hearts, f(g.left), f(g.next), g.lamp ? 1 : 0, f(g.ring), f(g.freeze), f(g.lampAt), f(g.alarmAt), g.sq.map(q => f(q.c)).join(','), V].join('|');
}
function fin(g) { const s = g.st; return ['F', g.over || '-', f(g.t), f(g.party), f(g.mult), g.hearts, g.stars(), g.score(), [s.perfect, s.close, s.safe, s.caught, s.best, s.checks, s.fakes, s.fooled].join(',')].join('|'); }

const runs = JSON.parse(fs.readFileSync(process.argv[2], 'utf8'));
const out = [];
for (const run of runs) {
  const level = run.level < 0 ? BLITZ : LEVELS[run.level];
  const g = new Game(level, run.seed);
  if (run.squad) g.sq = run.squad.map((k, j) => ({ key: k, dive: dive(k, run.energy ? run.energy[j] : undefined), c: 1 }));
  out.push(`R|${run.level}|${run.seed}|${run.policy}${run.squad ? '|' + run.squad.join(',') : ''}`);
  const r = rngOf(run.seed * 7 + 13);
  let hold = false, until = 0, lampTap = -1, alarmTap = -1;
  const max = level.blitz ? 1e9 : 24000;
  for (let i = 0; i < max && !g.over && !(level.blitz && g.t >= 90000); i++) {
    if (run.policy === 'cycle') { hold = ((i * 16) % 2100) < 1200; if (g.lamp && i % 40 === 0) g.tapLamp(); if (g.ring && i % 50 === 0) g.tapAlarm(); }
    else if (run.policy === 'cautious') { if (!hold && i >= until && (!g.V || g.V.ph === 'leave') && !g.freeze) hold = true; if (i === lampTap) g.tapLamp(); if (i === alarmTap) g.tapAlarm(); }
    else if (run.policy === 'random') { if (r() < 0.04) hold = !hold; if (g.lamp && r() < 0.02) g.tapLamp(); if (g.ring && r() < 0.03) g.tapAlarm(); }
    else if (run.policy === 'masher') hold = true;
    else if (run.policy === 'smart') { const V = g.V; if (!g.freeze && (!V || V.ph === 'leave' || (V.ph === 'walk' && (V.kind === 'cat' || V.kind === 'walker' || V.kind === 'chime')))) hold = true; if (g.lamp) g.tapLamp(); if (g.ring) g.tapAlarm(); }
    g.step(16, hold);
    for (const e of g.events) {
      out.push(line(i, g, e));
      if (run.policy === 'cautious') {
        if (['step', 'stop', 'handle', 'catIn', 'chime', 'caught', 'paw'].includes(e.type)) { hold = false; until = i + 45; }
        if (e.type === 'lampOn') lampTap = i + 30;
        if (e.type === 'alarm') alarmTap = i + 35;
      }
      if (run.policy === 'smart' && (e.type === 'stop' || e.type === 'handle' || e.type === 'caught')) hold = false;
    }
    g.events.length = 0;
    if (i % 250 === 0) out.push(snap(i, g));
  }
  out.push(fin(g));
}
process.stdout.write(out.join('\n') + '\n');
