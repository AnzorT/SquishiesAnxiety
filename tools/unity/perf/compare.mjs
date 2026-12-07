// Before / after of tour runs (tour.sh's logs): each step's fps while used (min), p95 (max), worst frame while used and
// worst frame on opening, from the "before" logs and the "after" logs side by side, as a markdown table; with
// PRESENT=1 runs also what the screen really showed while used (SurfaceFlinger: worst interval, frames missed).
//   node compare.mjs --before out/tour-a.log [out/tour-b.log ...] --after out/tour-c.log [...]
// A step is named <tour>:<step>, the tour from the log's name (tour-<prefix>-<tour>.log), so two tours' "menu-back"
// stay apart. A step in several logs of one side: the last one wins (a rerun replaces it). Steps keep the order they
// first appear.
import { execFileSync } from 'node:child_process';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const HERE = path.dirname(fileURLToPath(import.meta.url));
const args = process.argv.slice(2), side = { before: [], after: [] }; let cur = null;
for (const a of args) { if (a === '--before' || a === '--after') cur = a.slice(2); else if (cur) side[cur].push(a); }
const tourOf = (log) => path.basename(log, '.log').replace(/^tour-[^-]+-/, '');
const read = (logs) => {
  const m = new Map();
  for (const log of logs) {
    const out = execFileSync('node', [path.join(HERE, 'tour.mjs'), log], { encoding: 'utf8' }).split(/\r?\n/).slice(1);
    for (const line of out) {
      const c = line.trim().split(/\s{2,}/); if (c.length < 9) continue;
      m.set(`${tourOf(log)}:${c[0]}`, { n: c[1], fps: c[2], p95: c[3], worst: c[4], open: c[6], ok: c[8],
        shown: c.length >= 15 ? { frames: c[9], worst: c[11], missed: c[12], ok: c[14] } : null });
    }
  }
  return m;
};
const B = read(side.before), A = read(side.after);
const names = [...new Set([...B.keys(), ...A.keys()])];
const cell = (r) => (r ? (r.n === '0' ? `- / - / - / ${r.open}` : `${r.fps} / ${r.p95} / ${r.worst} / ${r.open}`) : 'not reached');
const shown = (r) => (r && r.shown ? `${r.shown.worst} / ${r.shown.missed}` : '-');
console.log('| screen | before: fps / p95 / worst / opening | after: fps / p95 / worst / opening | shown before: worst / missed | shown after: worst / missed | |');
console.log('|---|---|---|---|---|---|');
for (const n of names) {
  const a = A.get(n), b = B.get(n);
  console.log(`| ${n} | ${cell(b)} | ${cell(a)} | ${shown(b)} | ${shown(a)} | ${a ? (a.ok === 'ok' ? 'ok' : 'not yet') : ''} |`);
}
