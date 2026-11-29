// tour.sh's table: reads a tour's log (adb logcat -v epoch, tags Unity and TOUR) and prints each step's frame numbers.
//   node tour.mjs <log> [--detail]
// A step's windows (the app's "[Perf]" lines, one per 2 s) that overlap its first `open` seconds (default 2) after its
// first action count as opening (only their worst frame is judged: 100 ms at most); the others count as being used
// (each window 58 fps or more, p95 16.7 ms or less, no frame over 33 ms). --detail prints every window that fails, with
// where its time went.
import fs from 'node:fs';

const [file, ...flags] = process.argv.slice(2);
const detail = flags.includes('--detail');
const LIM = { fps: 58, p95: 16.7, worst: 33.4, open: 100 };
const re = /^\s*(\d+\.\d+)\s+\d+\s+\d+\s+([VDIWEF])\s+(\S+)\s*:\s?(.*)$/;
const steps = []; let cur = null;
for (const raw of fs.readFileSync(file, 'latin1').split(/\r?\n/)) {
  const m = re.exec(raw); if (!m) continue;
  const t = +m[1], lvl = m[2], tag = m[3], msg = m[4];
  if (tag === 'TOUR') {
    if (msg.startsWith('step ')) {
      const words = msg.slice(5).trim().split(/\s+/);
      let open = 2; const name = words.filter(w => { const o = /^open=([\d.]+)$/.exec(w); if (o) { open = +o[1]; return false; } return true; }).join(' ');
      cur = { name, t, open, use: [], opening: [], errs: 0, slow: [] }; steps.push(cur);
    } else if (msg.startsWith('start')) cur = null;
    continue;
  }
  if (!cur) continue;
  if (lvl === 'E' || /Exception/.test(msg)) { cur.errs++; continue; }
  const sl = /\[Perf\] slow frame (\d+) ms: (.*)/.exec(msg);
  if (sl) { cur.slow.push([+sl[1], sl[2], t]); continue; }
  const p = /\[Perf\] (\d+) fps: frame ([\d.]+) ms \(p50 ([\d.]+), p95 ([\d.]+), worst (\d+)\)/.exec(msg);
  if (!p) continue;
  const main = /main thread's work ([\d.]+)/.exec(msg), gpu = /gpu ([\d.]+) ms/.exec(msg);
  const w = { t, fps: +p[1], p95: +p[4], worst: +p[5], main: main ? +main[1] : NaN, gpu: gpu ? +gpu[1] : NaN, msg };
  (t - 2 < cur.t + cur.open ? cur.opening : cur.use).push(w);
}
const f1 = x => (Number.isFinite(x) ? x.toFixed(1) : '-');
const rows = [['step', 'n', 'fps (min-max)', 'p95 max', 'worst', 'main ms', 'open worst', 'errors', '']];
const bad = [];
for (const s of steps) {
  const u = s.use;
  const minF = u.length ? Math.min(...u.map(w => w.fps)) : NaN, maxF = u.length ? Math.max(...u.map(w => w.fps)) : NaN;
  const p95 = u.length ? Math.max(...u.map(w => w.p95)) : NaN, worst = u.length ? Math.max(...u.map(w => w.worst)) : NaN;
  const main = u.length ? u.reduce((a, w) => a + (w.main || 0), 0) / u.length : NaN;
  const ow = s.opening.length ? Math.max(...s.opening.map(w => w.worst)) : NaN;
  const ok = (!u.length || (minF >= LIM.fps && p95 <= LIM.p95 && worst <= LIM.worst)) && (!(ow > LIM.open)) && !s.errs;
  rows.push([s.name, String(u.length), u.length ? `${minF}-${maxF}` : '-', f1(p95), u.length ? String(worst) : '-', f1(main), Number.isFinite(ow) ? String(ow) : '-', String(s.errs), ok ? 'ok' : 'FAIL']);
  for (const w of u) if (w.fps < LIM.fps || w.p95 > LIM.p95 || w.worst > LIM.worst) bad.push([s.name, 'use', w]);
  for (const w of s.opening) if (w.worst > LIM.open) bad.push([s.name, 'open', w]);
}
const wid = rows[0].map((_, i) => Math.max(...rows.map(r => r[i].length)));
for (const r of rows) console.log(r.map((c, i) => (i === 0 ? c.padEnd(wid[i]) : c.padStart(wid[i]))).join('  '));
if (detail) for (const s of steps) if (s.slow.length) {
  console.log(`
${s.name}: slow frames (ms: the timed parts in them)`);
  for (const [ms, parts, t] of s.slow.sort((a, b) => b[0] - a[0]).slice(0, 6)) console.log(`  ${ms} at +${(t - s.t).toFixed(1)} s: ${parts.slice(0, 300)}`);
}
if (detail) for (const [n, k, w] of bad) console.log(`\n${n} (${k}): ${w.msg.replace(/.*\[Perf\] /, '').replace(/; mem: .*?; rig clock/, '; rig clock').slice(0, 900)}`);
