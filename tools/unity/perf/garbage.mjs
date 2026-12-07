// The garbage a screen makes (OPTIMIZATION.md "CPU and garbage"), from a tour's log (log=1): each "[Perf] gc:" window (APK
// 65 on, 2026-12-04; the long "[Perf]" line lost its end past logcat's ~4 KB) has the window's collections, the heap,
// and what was allocated in it (Boehm's GC_get_total_bytes, all threads: "allocated N KB a frame"). Per tour step: the
// mean KB a frame and how far apart its collections came. With gcoff=N the GC OFF windows' heap growth is shown too.
//   node garbage.mjs <tour log> [--windows]
import fs from 'node:fs';

const file = process.argv[2], each = process.argv.includes('--windows');
const re = /^\s*(\d+\.\d+)\s+\d+\s+\d+\s+[VDIWEF]\s+(\S+)\s*:\s?(.*)$/;
let step = '(start)';
const rows = [];
for (const raw of fs.readFileSync(file, 'latin1').split(/\r?\n/)) {
  const m = re.exec(raw); if (!m) continue;
  const [, , tag, msg] = m;
  if (tag === 'TOUR') { if (msg.startsWith('step ')) step = msg.slice(5).split(/\s+/)[0]; else if (msg.startsWith('start')) step = '(start)'; continue; }
  const p = /\[Perf\] gc: (\d+) frames, (\d+) GC in ([\d.]+) s, heap (\d+) MB \(([+-]\d+) MB\)(, GC OFF)?(?:, allocated (\d+) KB a frame)?/.exec(msg);
  if (!p) continue;
  rows.push({ step, frames: +p[1], gcs: +p[2], span: +p[3], heap: +p[4], mb: +p[5], off: !!p[6], kb: p[7] != null ? +p[7] : NaN });
}
if (!rows.length) { console.log('no "[Perf] gc:" lines (log=1, APK 65 or later)'); process.exit(0); }
if (each) for (const r of rows) console.log(`${r.step.padEnd(16)} ${String(r.frames).padStart(4)} frames  ${r.gcs} GC  heap ${String(r.heap).padStart(4)} MB (${r.mb >= 0 ? '+' : ''}${r.mb})${Number.isFinite(r.kb) ? `  ${r.kb} KB a frame` : ''}${r.off ? `  GC OFF: grew ${(r.mb * 1024 / Math.max(1, r.frames)).toFixed(0)} KB a frame` : ''}`);
const by = new Map();
for (const r of rows) { if (!by.has(r.step)) by.set(r.step, []); by.get(r.step).push(r); }
console.log('step              windows  KB a frame (mean / max)  collections  s apart  heap MB (max)');
for (const [s, rs] of by) {
  const k = rs.filter(r => Number.isFinite(r.kb)).map(r => r.kb), g = rs.reduce((a, r) => a + r.gcs, 0), t = rs.reduce((a, r) => a + r.span, 0);
  console.log(`${s.padEnd(16)} ${String(rs.length).padStart(8)}  ${(k.length ? (k.reduce((a, b) => a + b, 0) / k.length).toFixed(0) + ' / ' + Math.max(...k) : '-').padStart(23)}  ${String(g).padStart(11)}  ${(g ? (t / g).toFixed(1) : '-').padStart(7)}  ${String(Math.max(...rs.map(r => r.heap))).padStart(13)}`);
}
