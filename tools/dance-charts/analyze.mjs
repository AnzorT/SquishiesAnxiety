// Dance Machine's arrows from any song (2026-12-19, the user: "give some music and, according to the music, create the
// arrows' beat"). Pure JS, no packages: the same file runs in Node (make.mjs: the chart JSON the game will load) and in
// the browser (preview.html: try any song, play it). What it does, in order:
//   1. the song mono at 22.05 kHz; its spectrum every 256 samples (11.6 ms); the onsets' strength: the spectral flux on
//      40 mel bands, and on three bands of its own (low: kicks and bass; mid: snares, claps and voices; high: hats)
//   2. the tempo (the onsets' autocorrelation, a prior around 120 BPM, kept within 80..165), the beats (Ellis' dynamic
//      programming, as librosa's beat_track). A song at a steady tempo (most are made to a click) gets one straight grid
//      fitted to its onsets, to the millisecond over the whole song; any other keeps the tracked beats, smoothed
//   3. the bars (the downbeat: the beat of four with the most kick and chord change) and the swing (off-beats at 1/2 of
//      the beat, or 2/3)
//   4. each bar's slots (4 beats, 4 off-beats; and 8 quarter-beats when the song isn't a shuffle) scored by the onset
//      there; each difficulty takes the strongest, as many as the bar's energy asks (a little fewer in quiet parts; never
//      on silence). At 120 BPM: EASY the beats and the strongest off-beats (about 3 a second), MEDIUM every half beat
//      with a sound on it (about 4), HARD those, the quarter-beats with a sound on them (fills) and jumps on the big
//      beats (about 5.5-7). opts.density scales all of it (1: as here; the preview's "fewer / more")
//   5. the lanes, bar by bar: a motif (stairs, zigzags, crossings) picked by what's played (kicks to the left thumb's
//      LEFT and DOWN, snares and claps to the right's UP and RIGHT), no quick repeat of one button, no quick run on one
//      thumb. The same music again (rhythm, sounds, chord, place in the phrase) gets the same arrows again
// The chart: { v, title, duration, bpm, steady, swing, density, beats: [s...], downbeat: index in beats, charts: { easy | medium |
// hard: { lead, notes: [[t, lane]...] } }, stats }. Times in seconds of the song, lanes as the game's (MachineGame.Dn):
// 0 LEFT, 1 DOWN, 2 UP, 3 RIGHT; lead: the arrows' time on screen (MachineGame.Leads). A jump (HARD's): two notes at
// one time, one a thumb (LEFT or DOWN, and UP or RIGHT), each judged on its own, as MachineGame.Press judges a lane's.
//   import { makeChart } from './analyze.mjs';
//   const { chart, info } = await makeChart(monoSamples, sampleRate, { title, density });
// or, to chart one song at several densities: const a = await analyzeSong(mono, rate); chartFrom(a, { title, density }).

export const VERSION = 1;
export const SR = 22050, HOP = 256, NFFT = 1024, FPS = SR / HOP;
export const LANES = ['LEFT', 'DOWN', 'UP', 'RIGHT'];
export const DIFFS = ['easy', 'medium', 'hard'];
/** The arrows' time on screen (s): MachineGame.Leads. */
export const LEADS = { easy: 1.75, medium: 1.35, hard: 1.1 };
/** The judgements' windows (s): MachineGame.JudgeW (PERFECT, GREAT, OK). */
export const JUDGE = [0.06, 0.105, 0.16];

// ---- tuning -----------------------------------------------------------------------------------------------------------
/** The onset envelope's peak comes this long after the sound starts (s): it comes before it, as the window's edge meets
 *  the hit (measured on clicks, kicks, snares, hats: 11-14 ms; the game's song lands within 1 ms of its hits with it). */
const ONSET_LAG = -0.012;
/** The weakest onset an arrow goes on, by difficulty: [of the song's strong ones (1), of the bar's strongest] (low: any
 *  sound that's there, a quiet hat too; never silence). Override with makeChart's opts.minOnset.
 *  2026-12-19, the user, round 1 (arrows on clear hits only, EASY/MEDIUM/HARD about 1.5/2.2/3 a second): "it feels like
 *  less; in hard mode it should be many arrows". Round 2 (2/3/4.5-5): "not enough arrows at all, they have all a huge
 *  distance from one another; I can feel in the music that there is more". Round 3: these, and DENSITY's. */
const MIN_ONSET = { easy: [0.1, 0.15], medium: [0.06, 0.1], hard: [0.05, 0.07] };
/** Arrows a bar takes at the bar's energy 0 and 1, and the most a second, by difficulty (a bar of 4/4 at 120 BPM: EASY
 *  its 4 beats and 2 off-beats, MEDIUM all 8 half beats, HARD those and 6 quarter-beats; jumps on top). */
const DENSITY = {
  easy: { lo: 3, hi: 6, perSec: 3.0 },
  medium: { lo: 5, hi: 8, perSec: 4.4 },
  hard: { lo: 8, hi: 14, perSec: 7.5 },
};
/** HARD's quarter-beats: only in a bar this loud (0..1), on an onset this strong against the bar's strongest (both over
 *  opts.density: more arrows, quieter fills too). */
const QUICK_ENERGY = 0.5, QUICK_ONSET = 0.25;
/** The slots' weights when ranking, by beat of the bar: the downbeat first, beats over off-beats; of off-beats as strong
 *  as each other, the "and" of 4 (leading into the next bar), then of 2; quarter-beats last. */
const SLOT_W = [[1.15, 1.0, 1.08, 1.0], [0.7, 0.8, 0.7, 0.86], [0.5, 0.5, 0.5, 0.5]];
/** HARD's jumps (two arrows at once, one a thumb): on its strongest beats, this many a bar at the bar's energy 1 (fewer
 *  in quieter bars, none below 0.5), on an onset this strong against the bar's strongest, a beat apart at least, and this
 *  far (s) from the arrows either side. */
const JUMPS = 3, JUMP_ONSET = 0.7, JUMP_GAP = 0.18;
/** Same button twice within this (s): a "jack", avoided. Two buttons of one thumb within this (s): avoided too. */
const JACK = 0.36, SAME_HAND = 0.27;
/** The least time between two arrows (s), by difficulty (an off-beat closer to its neighbour is left out). */
const MIN_GAP = { easy: 0.22, medium: 0.18, hard: 0.11 };

// ---- small things -----------------------------------------------------------------------------------------------------
function quantile(arr, q) {
  const a = Float64Array.from(arr).sort();
  if (!a.length) return 0;
  return a[Math.min(a.length - 1, Math.max(0, Math.round(q * (a.length - 1))))];
}
const r3 = v => Math.round(v * 1000) / 1000;
const clamp = (v, a, b) => Math.max(a, Math.min(b, v));
function hash(str) { let h = 2166136261; for (let i = 0; i < str.length; i++) { h ^= str.charCodeAt(i); h = Math.imul(h, 16777619); } return h >>> 0; }
function unit(h) { h ^= h << 13; h >>>= 0; h ^= h >>> 17; h ^= h << 5; h >>>= 0; h = Math.imul(h ^ (h >>> 16), 0x45d9f3b) >>> 0; return (h ^ (h >>> 16)) / 4294967296; }

/** Channels (Float32Arrays) to one, their mean. */
export function toMono(channels) {
  if (channels.length === 1) return channels[0];
  const n = channels[0].length, y = new Float32Array(n);
  for (const c of channels) for (let i = 0; i < n; i++) y[i] += c[i];
  for (let i = 0; i < n; i++) y[i] /= channels.length;
  return y;
}

/** Windowed-sinc resampling (a Blackman window over 8 zero crossings, the kernel from a table). */
export function resample(x, from, to) {
  if (from === to) return x instanceof Float32Array ? x : Float32Array.from(x);
  const r = to / from, n = Math.floor(x.length * r), y = new Float32Array(n);
  const fc = Math.min(1, r) * 0.94, A = 8, W = Math.ceil(A / fc), RES = 512;
  const tab = new Float32Array(W * RES + 2);
  for (let i = 0; i < tab.length; i++) {
    const d = i / RES, u = d * fc;
    const sinc = u === 0 ? 1 : Math.sin(Math.PI * u) / (Math.PI * u);
    const w = d >= W ? 0 : 0.42 + 0.5 * Math.cos(Math.PI * d / W) + 0.08 * Math.cos(2 * Math.PI * d / W);
    tab[i] = fc * sinc * w;
  }
  for (let i = 0; i < n; i++) {
    const pos = i / r, k0 = Math.floor(pos);
    let s = 0;
    for (let k = k0 - W + 1; k <= k0 + W; k++) {
      if (k < 0 || k >= x.length) continue;
      const f = Math.abs(pos - k) * RES, fi = f | 0;
      if (fi >= tab.length - 1) continue;
      s += x[k] * (tab[fi] + (tab[fi + 1] - tab[fi]) * (f - fi));
    }
    y[i] = s;
  }
  return y;
}

// ---- the spectrum -----------------------------------------------------------------------------------------------------
function fftPlan(n) {
  const bits = Math.log2(n), rev = new Uint32Array(n);
  for (let i = 0; i < n; i++) { let r = 0; for (let b = 0; b < bits; b++) r |= ((i >> b) & 1) << (bits - 1 - b); rev[i] = r; }
  const cs = new Float64Array(n / 2), sn = new Float64Array(n / 2);
  for (let i = 0; i < n / 2; i++) { cs[i] = Math.cos(2 * Math.PI * i / n); sn[i] = Math.sin(2 * Math.PI * i / n); }
  return (re, im) => {
    for (let i = 0; i < n; i++) { const j = rev[i]; if (j > i) { let t = re[i]; re[i] = re[j]; re[j] = t; t = im[i]; im[i] = im[j]; im[j] = t; } }
    for (let size = 2; size <= n; size <<= 1) {
      const half = size >> 1, step = n / size;
      for (let i = 0; i < n; i += size)
        for (let j = 0, k = 0; j < half; j++, k += step) {
          const a = i + j, b = a + half;
          const tr = re[b] * cs[k] + im[b] * sn[k], ti = im[b] * cs[k] - re[b] * sn[k];
          re[b] = re[a] - tr; im[b] = im[a] - ti; re[a] += tr; im[a] += ti;
        }
    }
  };
}
/** The power spectrum (N/2 + 1 bins) of N real samples, by one complex FFT of N/2. */
function powerPlan(N) {
  const M = N / 2, fft = fftPlan(M), re = new Float64Array(M), im = new Float64Array(M);
  const c = new Float64Array(M + 1), s = new Float64Array(M + 1);
  for (let k = 0; k <= M; k++) { c[k] = Math.cos(2 * Math.PI * k / N); s[k] = Math.sin(2 * Math.PI * k / N); }
  return (x, out) => {
    for (let i = 0; i < M; i++) { re[i] = x[2 * i]; im[i] = x[2 * i + 1]; }
    fft(re, im);
    for (let k = 0; k <= M; k++) {
      const k1 = k % M, k2 = (M - k) % M;
      const zr = re[k1], zi = im[k1], cr = re[k2], ci = -im[k2];
      const er = (zr + cr) / 2, ei = (zi + ci) / 2, or = (zr - cr) / 2, oi = (zi - ci) / 2;
      const xr = er + c[k] * oi - s[k] * or, xi = ei - c[k] * or - s[k] * oi;
      out[k] = xr * xr + xi * xi;
    }
  };
}
function hann(n) { const w = new Float64Array(n); for (let i = 0; i < n; i++) w[i] = 0.5 - 0.5 * Math.cos(2 * Math.PI * i / n); return w; }
const mel = f => 2595 * Math.log10(1 + f / 700), unmel = m => 700 * (Math.pow(10, m / 2595) - 1);
function melBank(nb, nfft, sr, fmin, fmax) {
  const pts = []; for (let i = 0; i < nb + 2; i++) pts.push(unmel(mel(fmin) + (mel(fmax) - mel(fmin)) * i / (nb + 1)));
  const binHz = sr / nfft, bank = [];
  for (let b = 0; b < nb; b++) {
    const lo = pts[b], mid = pts[b + 1], hi = pts[b + 2];
    const k0 = Math.max(1, Math.floor(lo / binHz)), k1 = Math.min(nfft / 2, Math.ceil(hi / binHz));
    const w = [];
    for (let k = k0; k <= k1; k++) { const f = k * binHz; w.push(f <= mid ? Math.max(0, (f - lo) / (mid - lo)) : Math.max(0, (hi - f) / (hi - mid))); }
    // (a band narrower than a bin: its nearest bin)
    if (!w.some(v => v > 0)) { const k = Math.round(mid / binHz); bank.push({ k0: k, w: [1], hz: mid }); }
    else bank.push({ k0, w, hz: mid });
  }
  return bank;
}

/** The onsets' envelopes (all, low, mid, high; frame i at i * HOP / SR s) and each frame's loudness. */
async function onsets(y, tick) {
  const nF = 1 + Math.floor(y.length / HOP), NB = 40;
  const bank = melBank(NB, NFFT, SR, 30, 11000), win = hann(NFFT), pw = powerPlan(NFFT);
  const frame = new Float64Array(NFFT), spec = new Float64Array(NFFT / 2 + 1);
  const db = new Float32Array(nF * NB), loud = new Float32Array(nF);
  let top = -Infinity;
  for (let t = 0; t < nF; t++) {
    const st = t * HOP - NFFT / 2;
    for (let i = 0; i < NFFT; i++) { const j = st + i; frame[i] = j >= 0 && j < y.length ? y[j] * win[i] : 0; }
    pw(frame, spec);
    let sum = 0;
    for (let b = 0; b < NB; b++) {
      const { k0, w } = bank[b]; let e = 0;
      for (let i = 0; i < w.length; i++) e += spec[k0 + i] * w[i];
      sum += e;
      const v = 10 * Math.log10(Math.max(e, 1e-10)); db[t * NB + b] = v; if (v > top) top = v;
    }
    loud[t] = 10 * Math.log10(Math.max(sum, 1e-10));
    if ((t & 2047) === 0) await tick(0.05 + 0.45 * t / nF, 'Listening');
  }
  const floor = top - 80;
  for (let i = 0; i < db.length; i++) if (db[i] < floor) db[i] = floor;
  const band = b => bank[b].hz < 150 ? 1 : bank[b].hz < 2500 ? 2 : 3;
  const nIn = [0, 0, 0, 0]; for (let b = 0; b < NB; b++) { nIn[0]++; nIn[band(b)]++; }
  const env = [0, 1, 2, 3].map(() => new Float32Array(nF));
  for (let t = 1; t < nF; t++)
    for (let b = 0; b < NB; b++) {
      const d = db[t * NB + b] - db[(t - 1) * NB + b];
      if (d > 0) { env[0][t] += d; env[band(b)][t] += d; }
    }
  for (let e = 0; e < 4; e++) {
    const a = env[e]; for (let t = 0; t < nF; t++) a[t] /= nIn[e];
    const q = quantile(a.filter(v => v > 0), 0.98) || 1; for (let t = 0; t < nF; t++) a[t] /= q;
  }
  return { env: env[0], low: env[1], mid: env[2], high: env[3], loud, nF };
}

/** The pitch classes' strength (12 a frame, 4096-sample frames every 1024 samples: 46 ms), each frame to its top. */
async function chroma(y, tick) {
  const N = 4096, H = 1024, nF = 1 + Math.floor(y.length / H), win = hann(N), pw = powerPlan(N);
  const frame = new Float64Array(N), spec = new Float64Array(N / 2 + 1), out = new Float32Array(nF * 12);
  const pc = new Int8Array(N / 2 + 1).fill(-1);
  for (let k = 1; k <= N / 2; k++) { const f = k * SR / N; if (f >= 55 && f <= 2000) pc[k] = ((Math.round(12 * Math.log2(f / 440) + 69) % 12) + 12) % 12; }
  for (let t = 0; t < nF; t++) {
    const st = t * H - N / 2;
    for (let i = 0; i < N; i++) { const j = st + i; frame[i] = j >= 0 && j < y.length ? y[j] * win[i] : 0; }
    pw(frame, spec);
    let m = 0;
    for (let k = 1; k <= N / 2; k++) if (pc[k] >= 0) out[t * 12 + pc[k]] += Math.sqrt(spec[k]);
    for (let c = 0; c < 12; c++) m = Math.max(m, out[t * 12 + c]);
    if (m > 0) for (let c = 0; c < 12; c++) out[t * 12 + c] /= m;
    if ((t & 511) === 0) await tick(0.5 + 0.1 * t / nF, 'Listening');
  }
  return { c: out, fps: SR / H, nF };
}

// ---- the tempo and the beats ------------------------------------------------------------------------------------------
function tempoOf(env) {
  const n = env.length, R = Math.round(FPS), x = new Float64Array(n);
  // (each frame less the mean of the second around it: swells in loudness aren't a beat)
  let acc = 0; const pre = new Float64Array(n + 1); for (let i = 0; i < n; i++) { acc += env[i]; pre[i + 1] = acc; }
  for (let i = 0; i < n; i++) { const a = Math.max(0, i - R), b = Math.min(n, i + R + 1); x[i] = env[i] - (pre[b] - pre[a]) / (b - a); }
  const lagMin = Math.floor(60 * FPS / 220), lagMax = Math.ceil(60 * FPS / 50), ac = new Float64Array(2 * lagMax + 2);
  for (let lag = 1; lag < ac.length; lag++) { let s = 0; for (let i = 0; i + lag < n; i++) s += x[i] * x[i + lag]; ac[lag] = s / (n - lag); }
  const score = lag => {
    const bpm = 60 * FPS / lag, prior = Math.exp(-0.5 * Math.pow(Math.log2(bpm / 120), 2));
    const at = l => { const i = Math.floor(l), f = l - i; return ac[i] * (1 - f) + (ac[i + 1] || 0) * f; };
    return (at(lag) + 0.5 * at(2 * lag)) * prior;
  };
  let best = lagMin, bs = -Infinity;
  for (let lag = lagMin; lag <= lagMax; lag++) { const s = score(lag); if (s > bs) { bs = s; best = lag; } }
  // (between the frames: a parabola through the best and its neighbours)
  const a = score(best - 1), b = score(best), c = score(best + 1), den = a - 2 * b + c;
  const lag = best + (den < 0 ? clamp(0.5 * (a - c) / den, -0.5, 0.5) : 0);
  let bpm = 60 * FPS / lag;
  while (bpm < 80) bpm *= 2;
  while (bpm > 165) bpm /= 2;
  return bpm;
}

/** Ellis' beat tracker (librosa.beat.beat_track's dynamic programming, tightness 100): beat frames. */
function trackBeats(env, bpm) {
  const n = env.length, period = 60 * FPS / bpm;
  let m = 0, v = 0; for (let i = 0; i < n; i++) m += env[i]; m /= n; for (let i = 0; i < n; i++) v += (env[i] - m) ** 2;
  const sd = Math.sqrt(v / Math.max(1, n - 1)) || 1;
  const R = Math.round(period), g = new Float64Array(2 * R + 1);
  for (let i = -R; i <= R; i++) g[i + R] = Math.exp(-0.5 * Math.pow(i * 32 / period, 2));
  const local = new Float64Array(n);
  for (let i = 0; i < n; i++) { let s = 0; for (let j = -R; j <= R; j++) { const k = i + j; if (k >= 0 && k < n) s += g[j + R] * env[k] / sd; } local[i] = s; }
  const w0 = Math.round(-2 * period), w1 = -Math.round(period / 2), tx = [];
  for (let w = w0; w <= w1; w++) tx.push(-100 * Math.pow(Math.log(-w / period), 2));
  const cum = new Float64Array(n), back = new Int32Array(n).fill(-1);
  let lmax = 0; for (let i = 0; i < n; i++) lmax = Math.max(lmax, local[i]);
  let first = true;
  for (let i = 0; i < n; i++) {
    let best = -Infinity, bj = -1;
    for (let q = 0; q < tx.length; q++) { const j = i + w0 + q; const c = tx[q] + (j >= 0 ? cum[j] : 0); if (c > best) { best = c; bj = j; } }
    cum[i] = local[i] + best;
    if (first && local[i] < 0.01 * lmax) back[i] = -1; else { back[i] = bj; first = false; }
  }
  // the last beat: the last peak of the running score above half the peaks' median
  const peaks = []; for (let i = 1; i < n - 1; i++) if (cum[i] > cum[i - 1] && cum[i] >= cum[i + 1]) peaks.push(i);
  if (!peaks.length) return [];
  const med = quantile(peaks.map(i => cum[i]), 0.5);
  let last = peaks[peaks.length - 1]; for (let p = peaks.length - 1; p >= 0; p--) if (cum[peaks[p]] * 2 > med) { last = peaks[p]; break; }
  const beats = [last]; while (back[beats[beats.length - 1]] >= 0) beats.push(back[beats[beats.length - 1]]);
  beats.reverse();
  // (the weak ones at either end trimmed, as librosa's trim)
  const sm = beats.map((b, i) => 0.5 * (local[beats[i - 1]] || 0) + local[b] + 0.5 * (local[beats[i + 1]] || 0));
  const th = 0.5 * Math.sqrt(sm.reduce((s, x) => s + x * x, 0) / sm.length);
  let a = 0, z = beats.length - 1; while (a < z && sm[a] <= th) a++; while (z > a && sm[z] <= th) z--;
  return beats.slice(a, z + 1);
}

/** The onset nearest frame `f` within `rad` frames: its time (s, between frames by a parabola) and strength. */
function onsetNear(env, f, rad) {
  let bi = -1, bv = 0;
  for (let i = f - rad; i <= f + rad; i++) if (i > 0 && i < env.length - 1 && env[i] > bv && env[i] >= env[i - 1] && env[i] >= env[i + 1]) { bv = env[i]; bi = i; }
  if (bi < 0) return null;
  const a = env[bi - 1], b = env[bi], c = env[bi + 1], den = a - 2 * b + c;
  return { t: (bi + (den < 0 ? clamp(0.5 * (a - c) / den, -0.5, 0.5) : 0)) / FPS - ONSET_LAG, w: bv };
}
function peakAt(env, t, rad = 2) { const c = Math.round((t + ONSET_LAG) * FPS); let m = 0; for (let i = c - rad; i <= c + rad; i++) if (i >= 0 && i < env.length && env[i] > m) m = env[i]; return m; }
/** The strongest onset that starts within `rad` frames of `t` (a peak of the envelope there; 0 if it only falls there, as
 *  just after a big hit). */
function onsetAt(env, t, rad = 2) { const c = Math.round((t + ONSET_LAG) * FPS); let m = 0; for (let i = c - rad; i <= c + rad; i++) if (i > 0 && i < env.length - 1 && env[i] >= env[i - 1] && env[i] >= env[i + 1] && env[i] > m) m = env[i]; return m; }

/** Weighted least squares t = a + T k. */
function fitLine(pts) {
  let sw = 0, sk = 0, st = 0, skk = 0, skt = 0;
  for (const p of pts) { sw += p.w; sk += p.w * p.k; st += p.w * p.t; skk += p.w * p.k * p.k; skt += p.w * p.k * p.t; }
  const den = sw * skk - sk * sk; if (!sw || Math.abs(den) < 1e-12) return null;
  const T = (sw * skt - sk * st) / den, a = (st - T * sk) / sw;
  let r = 0; for (const p of pts) r += p.w * (p.t - a - T * p.k) ** 2;
  return { a, T, rms: Math.sqrt(r / sw) };
}

/** The beats (s): one straight grid for a steady song, else the tracked ones smoothed. */
function beatGrid(o, bpm, span) {
  const tracked = trackBeats(o.env, bpm);
  if (tracked.length < 8) throw new Error('no steady beat found in this song');
  const pts = [];
  tracked.forEach((f, k) => { const p = onsetNear(o.env, f, 3); if (p && p.w > 0.15) pts.push({ k, t: p.t, w: p.w }); });
  let fit = fitLine(pts), use = pts;
  for (let it = 0; it < 3 && fit; it++) { use = pts.filter(p => Math.abs(p.t - fit.a - fit.T * p.k) < 0.035); fit = fitLine(use); }
  let steady = false;
  if (fit && use.length >= 0.5 * tracked.length) {
    const h = tracked.length / 2, f1 = fitLine(use.filter(p => p.k < h)), f2 = fitLine(use.filter(p => p.k >= h));
    steady = fit.rms < 0.018 && !!f1 && !!f2 && Math.abs(f1.T - f2.T) / fit.T < 0.002;
  }
  let beats;
  if (steady) {
    let { a, T } = fit;
    // (on the beat, not between: the kicks, and less the snares, are stronger on the grid than half a beat off it)
    const on = (off) => { let s = 0; for (let k = 0; a + (k + off) * T < span[1]; k++) { const t = a + (k + off) * T; if (t >= 0) s += peakAt(o.low, t) + 0.35 * peakAt(o.mid, t); } return s; };
    if (on(0.5) > 1.15 * on(0)) a += T / 2;
    const k0 = Math.ceil((span[0] - a) / T - 1e-9), k1 = Math.floor((span[1] - a) / T + 1e-9);
    beats = []; for (let k = k0; k <= k1; k++) beats.push(a + k * T);
    return { beats, steady, bpm: 60 / T, rms: fit.rms };
  }
  // the tracked beats, each moved to its onset if there's a clear one, then smoothed (a line through the 9 around it)
  const raw = tracked.map((f, k) => { const p = onsetNear(o.env, f, 3); return { k, t: p && p.w > 0.15 ? p.t : f / FPS, w: p && p.w > 0.15 ? p.w : 0.1 }; });
  beats = raw.map((p, k) => { const l = fitLine(raw.slice(Math.max(0, k - 4), k + 5)); return l ? l.a + l.T * k : p.t; });
  const iv = []; for (let i = 1; i < beats.length; i++) iv.push(beats[i] - beats[i - 1]);
  return { beats, steady, bpm: 60 / quantile(iv, 0.5), rms: fit ? fit.rms : null };
}

/** The beat of four the bars start on: the most kick and chord change. */
function downbeatOf(beats, o, ch) {
  const nov = t => {
    const f = Math.round(t * ch.fps), W = Math.max(2, Math.round(0.4 * ch.fps));
    const a = new Float64Array(12), b = new Float64Array(12);
    for (let i = f - W; i < f; i++) if (i >= 0 && i < ch.nF) for (let c = 0; c < 12; c++) a[c] += ch.c[i * 12 + c];
    for (let i = f; i < f + W; i++) if (i >= 0 && i < ch.nF) for (let c = 0; c < 12; c++) b[c] += ch.c[i * 12 + c];
    let ab = 0, aa = 0, bb = 0; for (let c = 0; c < 12; c++) { ab += a[c] * b[c]; aa += a[c] * a[c]; bb += b[c] * b[c]; }
    return aa && bb ? 1 - ab / Math.sqrt(aa * bb) : 0;
  };
  const lo = beats.map(t => peakAt(o.low, t)), nv = beats.map(nov);
  const ml = lo.reduce((s, v) => s + v, 0) / lo.length || 1, mn = nv.reduce((s, v) => s + v, 0) / nv.length || 1;
  let best = 0, bs = -Infinity;
  for (let p = 0; p < 4; p++) {
    let s = 0, c = 0;
    for (let k = p; k < beats.length; k += 4) { s += lo[k] / ml + nv[k] / mn; c++; }
    if (c && s / c > bs) { bs = s / c; best = p; }
  }
  return best;
}

/** Off-beats at half the beat or two thirds of it (a shuffle). */
function swingOf(beats, o) {
  let half = 0, third = 0;
  for (let k = 0; k + 1 < beats.length; k++) {
    const T = beats[k + 1] - beats[k];
    half += peakAt(o.mid, beats[k] + T / 2, 1) + peakAt(o.high, beats[k] + T / 2, 1);
    third += peakAt(o.mid, beats[k] + 2 * T / 3, 1) + peakAt(o.high, beats[k] + 2 * T / 3, 1);
  }
  return third > 1.3 * half ? 2 / 3 : 1 / 2;
}

// ---- the bars and their slots -----------------------------------------------------------------------------------------
function barsOf(beats, down, swing, o, ch, y) {
  const bars = [];
  const T = k => (beats[k + 1] !== undefined ? beats[k + 1] : beats[k] + (beats[k] - beats[k - 1])) - beats[k];
  for (let k0 = down - 4 * Math.ceil(down / 4), n = 0; k0 < beats.length; k0 += 4, n++) {
    const slots = [];
    for (let q = 0; q < 4; q++) {
      const k = k0 + q; if (k < 0 || k >= beats.length) continue;
      // the beat (sub 0), its off-beat (1), and its quarter-beats (2) when the off-beat is half the beat; i: their order
      const at = swing > 0.6 ? [[0, 0], [swing, 1]] : [[0, 0], [0.25, 2], [0.5, 1], [0.75, 2]];
      for (const [f, sub] of at) {
        const t = beats[k] + f * T(k);
        // (its strength: the onset starting there over all the bands, and its band's own: a hat is as strong as hats get)
        const lo = onsetAt(o.low, t), mi = onsetAt(o.mid, t), hi = onsetAt(o.high, t);
        slots.push({ i: 4 * q + Math.round(f * 4), q, sub, t, st: 0.5 * onsetAt(o.env, t) + 0.5 * Math.max(lo, mi, hi), lo, mi, hi });
      }
    }
    if (!slots.length) continue;
    const t0 = beats[Math.max(0, k0)], t1 = k0 + 4 < beats.length ? beats[k0 + 4] : beats[beats.length - 1] + T(beats.length - 1);
    // loudness: the frames' mean power (dB); the chord: the pitch classes' sum, its top one
    let p = 0, c = 0; for (let f = Math.floor(t0 * FPS); f < Math.ceil(t1 * FPS) && f < o.nF; f++) { p += Math.pow(10, o.loud[f] / 10); c++; }
    const sumc = new Float64Array(12);
    for (let f = Math.floor(t0 * ch.fps); f < t1 * ch.fps && f < ch.nF; f++) for (let q = 0; q < 12; q++) sumc[q] += ch.c[f * 12 + q];
    let root = 0; for (let q = 1; q < 12; q++) if (sumc[q] > sumc[root]) root = q;
    bars.push({ n, t0, t1, slots, db: 10 * Math.log10(Math.max(p / Math.max(1, c), 1e-10)), root, act: slots.reduce((s, x) => s + (x.sub < 2 ? Math.min(1.5, x.st) : 0), 0) / 8 });
  }
  // energy 0..1: how near the bar is to the song's loudest and busiest (within 12 dB of the loudest, at least; a song
  // as loud all through is all 1), smoothed over 3 bars, in 4 steps
  const hi = quantile(bars.map(b => b.db), 0.95), ahi = quantile(bars.map(b => b.act), 0.95) || 1;
  const raw = bars.map(b => 0.6 * clamp(1 - (hi - b.db) / 12, 0, 1) + 0.4 * clamp(b.act / ahi, 0, 1));
  bars.forEach((b, i) => { const v = [raw[i - 1], raw[i], raw[i + 1]].filter(x => x !== undefined).sort((x, y) => x - y); b.energy = Math.round(3 * v[Math.floor(v.length / 2)]) / 3; });
  // what each slot sounds like: a kick (low), a snare or a clap (mid), a hat (high), else 'o'
  const q = k => quantile(bars.flatMap(b => b.slots.filter(s => s.sub < 2).map(s => s[k])), 0.9) || 1;
  const nl = q('lo'), nm = q('mi'), nh = q('hi');
  for (const b of bars) for (const s of b.slots) {
    const l = s.lo / nl, m = s.mi / nm, h = s.hi / nh;
    s.kind = l > 0.55 && l >= m ? 'k' : m > 0.55 && m > l ? 's' : h > 0.45 && l < 0.4 && m < 0.5 ? 'h' : 'o';
  }
  return bars;
}

const byWeight = (x, y) => y.st * SLOT_W[y.sub][y.q] - x.st * SLOT_W[x.sub][x.q] || x.i - y.i;

/** Each difficulty's slots in each bar (MEDIUM's are all HARD's too, but for an off-beat dropped as too quick after or
 *  before its neighbour: MIN_GAP), and HARD's jumps (a Set of its slots). */
function pick(bars, minOnset, k = 1) {
  const out = { easy: [], medium: [], hard: [], jumps: new Set() };
  for (const b of bars) {
    const dur = b.t1 - b.t0;
    const rank = list => list.slice().sort(byWeight);
    const want = d => Math.min(Math.round(k * (DENSITY[d].lo + (DENSITY[d].hi - DENSITY[d].lo) * b.energy)), Math.floor(k * DENSITY[d].perSec * dur + 0.01));
    const top = Math.max(...b.slots.map(s => s.st)), ok = d => b.slots.filter(s => s.st >= Math.max(minOnset[d][0], minOnset[d][1] * top));
    const easy = rank(ok('easy').filter(s => s.sub < 2)).slice(0, want('easy'));
    const medium = rank(ok('medium').filter(s => s.sub < 2)).slice(0, want('medium'));
    const hardC = ok('hard').filter(s => !medium.includes(s) && (s.sub < 2 || (b.energy >= QUICK_ENERGY / k && s.st >= QUICK_ONSET * top / k)));
    const hard = medium.concat(rank(hardC).slice(0, Math.max(0, want('hard') - medium.length)));
    for (const [d, l] of [['easy', easy], ['medium', medium], ['hard', hard]]) out[d].push(l.slice().sort((x, y) => x.i - y.i));
  }
  // (over the whole song, across the bars' lines: an off-beat or quarter-beat too near the arrow before or after it out)
  for (const d of DIFFS) {
    const all = out[d].flat(), drop = new Set();
    let before = -9;
    for (let i = 0; i < all.length; i++) {
      const s = all[i], next = all[i + 1];
      if (s.sub > 0 && (s.t - before < MIN_GAP[d] - 0.002 || (next && next.t - s.t < MIN_GAP[d] - 0.002))) { drop.add(s); continue; }
      before = s.t;
    }
    out[d] = out[d].map(l => l.filter(s => !drop.has(s)));
  }
  // HARD's jumps: its strongest beats in the loud bars, with room either side for both thumbs
  const all = out.hard.flat(), at = new Map(all.map((s, k) => [s, k]));
  let lastJump = -9;
  bars.forEach((b, bi) => {
    const want = b.energy < 0.5 ? 0 : Math.floor(k * JUMPS * b.energy + 0.01), beat = (b.t1 - b.t0) / 4;
    const top = Math.max(...b.slots.map(s => s.st)), got = [];
    for (const s of out.hard[bi].filter(s => s.sub === 0 && s.st >= JUMP_ONSET * top).sort(byWeight)) {
      if (got.length >= want) break;
      const k = at.get(s), p = all[k - 1], n = all[k + 1];
      if ((p && s.t - p.t < JUMP_GAP - 0.002) || (n && n.t - s.t < JUMP_GAP - 0.002)) continue;
      if (s.t - lastJump < 0.9 * beat || got.some(g => Math.abs(g.t - s.t) < 0.9 * beat)) continue;
      got.push(s);
    }
    for (const s of got) { out.jumps.add(s); lastJump = Math.max(lastJump, s.t); }
  });
  return out;
}

// ---- the lanes --------------------------------------------------------------------------------------------------------
const MOTIFS = [
  [0, 1, 2, 3], [0, 2, 1, 3], [0, 3, 1, 2], [1, 2, 0, 3], [0, 2, 3, 1], [1, 3, 0, 2], [0, 3, 0, 3], [1, 2, 1, 2],
  [0, 1, 3, 2], [1, 0, 2, 3], [0, 2, 0, 3], [1, 3, 1, 2], [0, 1, 2, 3, 3, 2, 1, 0], [0, 3, 1, 2, 2, 1, 3, 0], [1, 2, 0, 3, 3, 0, 2, 1],
];
const XF = [l => l, l => 3 - l, l => l ^ 1, l => 3 - (l ^ 1)];
const hand = l => (l < 2 ? 0 : 1);

/** The lanes of one bar's notes: the best of the motifs (each turned 4 ways, started anywhere) for what's played and
 *  for the thumbs, a little chance between the near-equal ones (from the bar's music: the same music, the same pick). */
function lanesFor(notes, prev, sig, lastPick) {
  let best = null, bs = -Infinity;
  const seed = hash(sig);
  let ci = 0;
  for (let m = 0; m < MOTIFS.length; m++) for (let x = 0; x < 4; x++) for (let r = 0; r < MOTIFS[m].length; r++, ci++) {
    const mo = MOTIFS[m], lanes = [];
    let s = 0, pls = prev ? prev.ls : [], pt = prev ? prev.t : -9, total = 0;
    const count = [0, 0, 0, 0];
    for (let i = 0; i < notes.length; i++) {
      // (a jump: the lane and its mirror on the other thumb, LEFT+RIGHT or DOWN+UP; the mirror just pressed, the other
      // button of that thumb. Both thumbs, so no kick or snare side)
      const l = XF[x](mo[(i + r) % mo.length]), w = 3 - l, ls = notes[i].jump ? [l, pls.includes(w) ? w ^ 1 : w].sort() : [l];
      const g = notes[i].t - pt, k = notes[i].kind;
      lanes.push(ls);
      for (const a of ls) for (const pl of pls) {
        if (a === pl) s -= g < JACK ? 4 : g < 0.75 ? 1 : 0.3;
        else if (hand(a) === hand(pl) && g < SAME_HAND) s -= 1.2;
      }
      if (ls.length === 1 && k === 'k') s += hand(l) === 0 ? 0.8 : -0.3;
      else if (ls.length === 1 && k === 's') s += hand(l) === 1 ? 0.8 : -0.3;
      for (const a of ls) count[a]++;
      total += ls.length; pls = ls; pt = notes[i].t;
    }
    s -= 0.4 * Math.max(0, Math.max(...count) - Math.ceil(total / 4) - 1);
    const id = m * 100 + x * 10 + r;
    if (lastPick && lastPick.id === id && lastPick.sig !== sig) s -= 0.6;
    s += 0.9 * unit(seed ^ Math.imul(ci + 1, 0x9e3779b1));
    if (s > bs) { bs = s; best = { id, lanes }; }
  }
  return best;
}

function chartOf(bars, picked, d) {
  const notes = [], memo = new Map();
  let prev = null, last = null;
  bars.forEach((b, bi) => {
    const sl = picked[d][bi]; if (!sl.length) return;
    const ns = sl.map(s => ({ t: s.t, kind: s.kind, jump: d === 'hard' && picked.jumps.has(s) }));
    const sig = d + '|' + sl.map((s, i) => s.i + s.kind + (ns[i].jump ? 'J' : '')).join('') + '|' + b.root + '|' + (b.n & 3);
    const key = sig + '|' + (prev ? prev.ls.join() : -1);
    let p = memo.get(key);
    if (!p) { p = lanesFor(ns, prev, sig, last); memo.set(key, p); }
    last = { id: p.id, sig };
    ns.forEach((n, i) => { for (const a of p.lanes[i]) notes.push([r3(n.t), a]); prev = { ls: p.lanes[i], t: n.t }; });
  });
  return notes;
}

function statsOf(notes) {
  if (!notes.length) return { n: 0 };
  const lanes = [0, 0, 0, 0]; let jacks = 0, jumps = 0, peak = 0;
  for (let i = 0; i < notes.length; i++) {
    lanes[notes[i][1]]++;
    if (i && notes[i][0] === notes[i - 1][0]) jumps++;
    // (a jack: a button pressed again on the next step, a jump's two buttons either side; a trill, 1-2-1, is none)
    let p = i - 1; while (p >= 0 && notes[p][0] === notes[i][0]) p--;
    for (const t = p >= 0 ? notes[p][0] : 0; p >= 0 && notes[p][0] === t; p--) if (notes[p][1] === notes[i][1] && notes[i][0] - t < JACK) { jacks++; break; }
    let j = i; while (j < notes.length && notes[j][0] - notes[i][0] < 4) j++;
    peak = Math.max(peak, (j - i) / 4);
  }
  const span = notes[notes.length - 1][0] - notes[0][0];
  return { n: notes.length, perSec: r3(notes.length / Math.max(1, span)), peakPerSec: r3(peak), lanes, jacks, jumps };
}

// ---- all of it --------------------------------------------------------------------------------------------------------
/**
 * A song listened to: its beats, bars and slots, all that charting it needs (slow: a second or two a minute of song).
 * `samples`: mono (Float32Array), `rate`: its sample rate. opts: onProgress(p 0..1, what), and a yield between steps (the
 * browser's to keep painting: `tick: () => new Promise(r => setTimeout(r))`).
 */
export async function analyzeSong(samples, rate, opts = {}) {
  const prog = opts.onProgress || (() => {}), yieldFn = opts.tick || (() => null);
  const tick = async (p, what) => { prog(p, what); const y = yieldFn(); if (y) await y; };
  await tick(0, 'Listening');
  const y = resample(samples, rate, SR);
  const duration = y.length / SR;
  if (duration < 8) throw new Error('the song is too short (' + duration.toFixed(1) + ' s)');
  const o = await onsets(y, tick);
  const ch = await chroma(y, tick);
  await tick(0.62, 'Finding the beat');
  // the music's span: from the first frame within 40 dB of the loudest to the last
  const top = Math.max(...o.loud);
  let f0 = 0, f1 = o.nF - 1; while (f0 < f1 && o.loud[f0] < top - 40) f0++; while (f1 > f0 && o.loud[f1] < top - 40) f1--;
  const span = [f0 / FPS, f1 / FPS];
  const bpm0 = tempoOf(o.env);
  const grid = beatGrid(o, bpm0, span);
  await tick(0.8, 'Finding the bars');
  const down = downbeatOf(grid.beats, o, ch);
  const swing = swingOf(grid.beats, o);
  const bars = barsOf(grid.beats, down, swing, o, ch, y);
  await tick(1, 'Done');
  // (for the preview's timeline: the onsets every 4th frame)
  const env = new Float32Array(Math.ceil(o.nF / 4)); for (let i = 0; i < o.nF; i++) env[i >> 2] = Math.max(env[i >> 2], o.env[i]);
  return { duration, bpm0, grid, down, swing, bars, env };
}

/**
 * The chart of a song analyzeSong listened to (quick: milliseconds). opts: title, density (1: as tuned; 0.5 half the
 * arrows, 1.5 half as many again, as far as the song has sounds for them and the gaps allow), minOnset ({ easy | medium |
 * hard: [floor, of the bar] } in MIN_ONSET's place), debug (an object: given the bars, their slots' scores).
 * Returns { chart (the JSON), info (what the preview draws: bars, the onset envelope) }.
 */
export function chartFrom(a, opts = {}) {
  const density = clamp(+opts.density || 1, 0.3, 3);
  const picked = pick(a.bars, { ...MIN_ONSET, ...(opts.minOnset || {}) }, density);
  const charts = {}, stats = {};
  for (const d of DIFFS) { const notes = chartOf(a.bars, picked, d); charts[d] = { lead: LEADS[d], notes }; stats[d] = statsOf(notes); }
  const chart = {
    v: VERSION, title: opts.title || '', duration: r3(a.duration), bpm: Math.round(a.grid.bpm * 100) / 100, steady: a.grid.steady,
    swing: a.swing > 0.6 ? 0.667 : 0.5, density: r3(density), beats: a.grid.beats.map(r3), downbeat: a.down, charts, stats,
  };
  if (opts.debug) opts.debug.bars = a.bars;
  return { chart, info: { env: a.env, envFps: FPS / 4, bars: a.bars.map(b => ({ t0: b.t0, t1: b.t1, energy: b.energy })), tempo0: a.bpm0, fitRms: a.grid.rms } };
}

/** analyzeSong, then chartFrom: opts are both's. */
export async function makeChart(samples, rate, opts = {}) {
  return chartFrom(await analyzeSong(samples, rate, opts), opts);
}

/** The chart JSON as text: one arrow a line (easy to read in a diff). */
export function chartText(chart) {
  const notes = d => chart.charts[d].notes.map(n => '      [' + n[0] + ', ' + n[1] + ']').join(',\n');
  const head = { ...chart }; delete head.charts; delete head.beats;
  const lines = Object.entries(head).map(([k, v]) => '  ' + JSON.stringify(k) + ': ' + JSON.stringify(v));
  lines.push('  "beats": ' + JSON.stringify(chart.beats));
  lines.push('  "charts": {\n' + Object.keys(chart.charts).map(d => '    ' + JSON.stringify(d) + ': {\n      "lead": ' + chart.charts[d].lead + ',\n      "notes": [\n' + notes(d) + '\n      ]\n    }').join(',\n') + '\n  }');
  return '{\n' + lines.join(',\n') + '\n}\n';
}
