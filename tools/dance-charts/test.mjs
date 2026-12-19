// analyze.mjs on songs made here, where every beat and sound is known: kicks, snares, hats, a bass and chords, at
// several tempos and starts; a shuffle; a silent break; a tempo that drifts (a band without a click); drum & bass's
// 174 (charted at half: 87). Checks the tempo, the beats (to the ms), the downbeat, the swing, every arrow on a sound,
// EASY on the beats, nothing in the silence, more arrows the harder, no quick repeats of a button, the same song the
// same chart. Then the game's own song (Resources/Audio/club/machine/song.wav: 120 BPM, its bars from 0 s).
//   node tools/dance-charts/test.mjs
import fs from 'node:fs'; import path from 'node:path'; import { fileURLToPath } from 'node:url';
import { makeChart } from './analyze.mjs';
import { readWav } from './make.mjs';
import { toMono } from './analyze.mjs';
const here = path.dirname(fileURLToPath(import.meta.url));

function rng(seed) { return () => { seed |= 0; seed = (seed + 0x6D2B79F5) | 0; let t = Math.imul(seed ^ (seed >>> 15), 1 | seed); t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t; return ((t ^ (t >>> 14)) >>> 0) / 4294967296; }; }

/** A song: { y, sr, beats, downbeats, sounds: [t...], silent: [[a, b]...] }. */
function song({ bpm, offset = 0.3, bars = 24, swing = 0.5, intro = 2, breakAt = -1, four = false, drift = 0, sync = false, seed = 1 }) {
  const sr = 44100, r = rng(seed);
  const beats = []; let t = offset;
  for (let k = 0; k < (bars + intro) * 4; k++) { beats.push(t); const b = bpm * (1 + drift * Math.sin(2 * Math.PI * k / 64)); t += 60 / b; }
  const end = t, y = new Float32Array(Math.ceil((end + 1.5) * sr)), sounds = [], silent = [], accents = [];
  // (every sound let go smoothly over its last 30 ms, at most a quarter of it: a sound cut dead clicks, and the click is a
  // sound HARD's quarter-beats hear)
  const add = (t0, len, f) => { const i0 = Math.round(t0 * sr), r = Math.min(0.03, len / 4); for (let i = 0; i < len * sr && i0 + i < y.length; i++) { const x = i / sr, u = (len - x) / r; y[i0 + i] += f(x) * (u >= 1 ? 1 : 0.5 - 0.5 * Math.cos(Math.PI * Math.max(0, u))); } };
  const kick = t0 => { add(t0, 0.35, x => 0.9 * Math.sin(2 * Math.PI * (45 * x + 75 * (1 - Math.exp(-30 * x)) / 30)) * Math.exp(-11 * x)); sounds.push(t0); };
  const snare = t0 => { add(t0, 0.2, x => (0.45 * (r() * 2 - 1) + 0.3 * Math.sin(2 * Math.PI * 190 * x)) * Math.exp(-24 * x)); sounds.push(t0); };
  // (a hat: metallic partials at 5-9 kHz and a hiss, as a real one's; as loud against the kicks as real songs' off-beats
  // are: about 0.3 of their bar's strongest hit, where librosa's examples' are 0.18-0.69)
  let last = 0; const hat = t0 => { add(t0, 0.08, x => { const n = r() * 2 - 1, v = n - last; last = n; let m = 0; for (const f of [5200, 6340, 7470, 8810]) m += Math.sign(Math.sin(2 * Math.PI * f * x)); return (0.25 * v + 0.18 * m) * Math.exp(-55 * x); }); sounds.push(t0); };
  const ROOTS = [0, 5, 7, 3], hz = m => 440 * Math.pow(2, (m - 69) / 12);
  // (a sub bass: its tone and a little of the octave, as a mixed song's; a raw square wave's buzz over every band hides
  // every hit under it, which no mixed song's bass does)
  const bass = (t0, len, m) => { add(t0, len, x => (0.3 * Math.sin(2 * Math.PI * hz(m) * x) + 0.08 * Math.sin(4 * Math.PI * hz(m) * x)) * Math.exp(-3 * x) * Math.min(1, x / 0.004)); sounds.push(t0); };
  const pad = (t0, len, root) => { for (const iv of [0, 4, 7]) add(t0, len, x => 0.07 * Math.sin(2 * Math.PI * hz(60 + root + iv) * x) * Math.min(1, x / 0.05) * Math.min(1, (len - x) / 0.05)); sounds.push(t0); };
  for (let bar = 0; bar < bars + intro; bar++) {
    const k0 = bar * 4, b0 = beats[k0], b4 = beats[k0 + 4] !== undefined ? beats[k0 + 4] : end, root = ROOTS[bar % 4];
    if (bar === breakAt || bar === breakAt + 1) { silent.push([b0 + 0.05, b4 - 0.05]); continue; }
    pad(b0, b4 - b0, root);
    for (let q = 0; q < 4; q++) {
      const k = k0 + q, tb = beats[k], T = (beats[k + 1] !== undefined ? beats[k + 1] : end) - tb;
      bass(tb, T * 0.8, 36 + root);
      if (bar < intro) continue;
      if (four || q === 0 || q === 2) kick(tb);
      if (q === 1 || q === 3) snare(tb);
      hat(tb); hat(tb + swing * T);
      // (syncopation: a kick and a clap on the "and" of 2 and of 4)
      if (sync && (q === 1 || q === 3)) { kick(tb + swing * T); snare(tb + swing * T); accents.push(tb + swing * T); }
    }
  }
  return { y, sr, beats, downbeats: beats.filter((_, k) => k % 4 === 0), sounds: [...new Set(sounds.map(s => Math.round(s * 1e4) / 1e4))].sort((a, b) => a - b), silent, accents, drumsFrom: beats[intro * 4] };
}

let fails = 0;
const ok = (c, msg) => { if (!c) { fails++; console.log('   FAIL ' + msg); } };
const near = (list, t) => { let lo = 0, hi = list.length - 1; while (hi - lo > 1) { const m = (lo + hi) >> 1; if (list[m] < t) lo = m; else hi = m; } return Math.min(Math.abs(list[lo] - t), Math.abs(list[hi] - t)); };

const CASES = [
  { name: '128 four-on-the-floor', bpm: 128, offset: 0.37, four: true },
  { name: '96 kick and snare', bpm: 96, offset: 0.05 },
  { name: '112 syncopated', bpm: 112, offset: 0.21, sync: true },
  { name: '140 with a silent break', bpm: 140, offset: 1.2, breakAt: 12 },
  { name: '100 shuffle', bpm: 100, offset: 0.6, swing: 2 / 3 },
  { name: '118-122 drifting (no click)', bpm: 120, offset: 0.4, drift: 0.018 },
  { name: '174 drum & bass (as 87)', bpm: 174, offset: 0.2, bars: 40 },
];
for (const c of CASES) {
  const s = song(c);
  const { chart } = await makeChart(s.y, s.sr, { title: c.name });
  const want = c.bpm > 165 ? c.bpm / 2 : c.bpm;
  const truth = c.bpm > 165 ? s.beats.filter((_, k) => k % 2 === 0) : s.beats;
  const inDrums = chart.beats.filter(t => t > s.drumsFrom - 0.01 && t < s.beats[s.beats.length - 1] + 0.01);
  const errs = inDrums.map(t => near(truth, t) * 1000).sort((a, b) => a - b);
  const med = errs[errs.length >> 1], max = errs[errs.length - 1];
  const db = chart.beats[chart.downbeat + 4 * Math.ceil((s.drumsFrom - chart.beats[chart.downbeat]) / (240 / want))] ?? chart.beats[chart.downbeat];
  const downOk = near(c.bpm > 165 ? s.beats.filter((_, k) => k % 8 === 0) : s.downbeats, db) < 0.02;
  console.log(c.name + ': ' + chart.bpm + ' BPM' + (chart.steady ? ' steady' : ' moving') + (chart.swing > 0.6 ? ' swing' : '') + ', beats off by ' + med.toFixed(1) + ' ms (worst ' + max.toFixed(1) + '), downbeat ' + (downOk ? 'right' : 'WRONG') + '; arrows ' + Object.entries(chart.stats).map(([d, x]) => d + ' ' + x.n + ' (' + x.perSec + '/s' + (x.jumps ? ', ' + x.jumps + ' jumps' : '') + ')').join(', '));
  ok(Math.abs(chart.bpm - want) < (c.drift ? 1.5 : 0.1), 'tempo ' + chart.bpm + ' not ' + want);
  ok(med < (c.drift ? 12 : 4) && max < (c.drift ? 30 : 10), 'beats off by ' + med.toFixed(1) + ' / ' + max.toFixed(1) + ' ms');
  ok(downOk, 'downbeat');
  ok((chart.swing > 0.6) === (c.swing > 0.6), 'swing ' + chart.swing);
  const n = chart.stats;
  ok(n.easy.n <= n.medium.n && n.medium.n < n.hard.n, 'easy <= medium < hard');
  ok(n.hard.jumps > 0, 'hard has no jumps');
  if (s.accents.length) {
    // (a bar of 4 beats and 2 accents as strong: MEDIUM has room for 5, so one accent a bar; HARD all of them)
    const all = s.accents.filter(a => a > s.drumsFrom), got = d => all.filter(a => chart.charts[d].notes.some(([t]) => Math.abs(t - a) < 0.015)).length;
    console.log('   syncopated accents with an arrow: MEDIUM ' + got('medium') + ', HARD ' + got('hard') + ' of ' + all.length);
    ok(got('medium') >= 0.45 * all.length, 'medium misses the accents on the off-beats');
    ok(got('hard') >= 0.9 * all.length, 'hard misses the accents on the off-beats');
  }
  for (const d of ['easy', 'medium', 'hard']) {
    const notes = chart.charts[d].notes, tol = c.drift ? 0.03 : 0.015;
    const off = notes.filter(([t]) => near(s.sounds, t) > tol);
    ok(!off.length, d + ': ' + off.length + ' arrows on no sound (first at ' + (off[0] || [])[0] + ')');
    const inSilence = notes.filter(([t]) => s.silent.some(([a, b]) => t > a && t < b));
    ok(!inSilence.length, d + ': ' + inSilence.length + ' arrows in the silence');
    ok(!n[d].jacks, d + ': ' + n[d].jacks + ' quick repeats');
    // (two at one time: a jump, HARD's only, one a thumb: LEFT or DOWN, and UP or RIGHT)
    for (let i = 1; i < notes.length; i++) {
      const g = notes[i][0] - notes[i - 1][0];
      if (g === 0) { if (d !== 'hard' || (notes[i - 1][1] < 2) === (notes[i][1] < 2) || notes[i + 1]?.[0] === notes[i][0]) { ok(false, d + ': a jump at ' + notes[i][0] + ' of ' + notes[i - 1][1] + '+' + notes[i][1]); break; } continue; }
      if (g < { easy: 0.22, medium: 0.18, hard: 0.11 }[d] - 3e-3) { ok(false, d + ': arrows ' + g.toFixed(3) + ' s apart at ' + notes[i][0]); break; }
    }
  }
  // (EASY: the beats, and an off-beat here and there: no quarter-beats, most on the beat)
  const tolB = c.drift ? 0.03 : 0.015, beatsE = c.bpm > 165 ? truth : s.beats, halves = beatsE.map((b, k) => b + (c.swing || 0.5) * (k + 1 < beatsE.length ? beatsE[k + 1] - b : b - beatsE[k - 1]));
  const easyN = chart.charts.easy.notes, onB = easyN.filter(([t]) => near(beatsE, t) <= tolB).length, onH = easyN.filter(([t]) => near(halves, t) <= tolB).length;
  const offE = easyN.filter(([t]) => near(beatsE, t) > tolB && near(halves, t) > tolB);
  ok(!offE.length, 'easy: ' + offE.length + ' arrows on quarter-beats (first at ' + (offE[0] || [])[0] + ')');
  ok(onB >= 0.55 * easyN.length, 'easy: only ' + onB + ' of ' + easyN.length + ' arrows on the beat');
  const again = (await makeChart(s.y, s.sr, { title: c.name })).chart;
  ok(JSON.stringify(again) === JSON.stringify(chart), 'the same song made a different chart');
}

// the game's own song: 120 BPM, a bar every 2 s from 0 (MachineGame: Beat 0.5, the count-in bar first); its hits sound
// 8 ms after their step (the sketch's synth's attack: the first loud sample, tools/unity/club-machine-test/song.mjs)
{
  const w = readWav(fs.readFileSync(path.resolve(here, '../../unity/Assets/Resources/Audio/club/machine/song.wav')));
  const { chart } = await makeChart(toMono(w.channels), w.rate, { title: 'song' });
  const errs = chart.beats.map(t => Math.abs(t - 0.008 - Math.round(t / 0.5) * 0.5) * 1000);
  const down = chart.beats[chart.downbeat];
  console.log("the game's song: " + chart.bpm + ' BPM, beats off its hits by ' + Math.max(...errs).toFixed(1) + ' ms at most, downbeat at ' + down + ' s; arrows ' + Object.entries(chart.stats).map(([d, x]) => d + ' ' + x.n + ' (' + x.perSec + '/s' + (x.jumps ? ', ' + x.jumps + ' jumps' : '') + ')').join(', '));
  ok(Math.abs(chart.bpm - 120) < 0.05, "the game's song's tempo");
  ok(Math.max(...errs) < 4, "the game's song's beats");
  ok(Math.abs(down / 2 - Math.round(down / 2)) < 0.02, "the game's song's downbeat");
}
console.log(fails ? fails + ' FAILED' : 'all good');
process.exit(fails ? 1 : 0);
