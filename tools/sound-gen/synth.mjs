// A small offline synthesizer for the game's sound effects (no dependencies): oscillators, noise, a state-variable
// filter, modal (struck-object) banks, a formant voice, bubbles, a reverb, and the finishing steps. Everything is mono
// Float32Array at SR. gen.mjs holds the sounds' recipes.
export const SR = 44100;
const TAU = Math.PI * 2;

// ---- random (seeded: the same file every run) ----
let _s = 1;
export const seed = n => { _s = (n >>> 0) || 1; };
export const rnd = () => { _s = (_s + 0x6D2B79F5) | 0; let t = Math.imul(_s ^ (_s >>> 15), 1 | _s); t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t; return ((t ^ (t >>> 14)) >>> 0) / 4294967296; };
export const rr = (a, b) => a + (b - a) * rnd();
export const pick = a => a[Math.floor(rnd() * a.length)];

export const N = s => Math.max(1, Math.round(s * SR));
const fnOf = v => (typeof v === 'function' ? v : () => v);
export const midi = m => 440 * Math.pow(2, (m - 69) / 12);
export const lerp = (a, b, k) => a + (b - a) * Math.max(0, Math.min(1, k));
/** A value moving through points [[t, v], ...] (linear), as a function of time. */
export const line = pts => t => {
  if (t <= pts[0][0]) return pts[0][1];
  for (let i = 1; i < pts.length; i++) if (t <= pts[i][0]) return lerp(pts[i - 1][1], pts[i][1], (t - pts[i - 1][0]) / (pts[i][0] - pts[i - 1][0]));
  return pts[pts.length - 1][1];
};
/** from a to b over d seconds, exponentially (for pitch) */
export const glide = (a, b, d) => t => a * Math.pow(b / a, Math.max(0, Math.min(1, t / d)));

// ---- sources ----
const blep = (t, dt) => (t < dt ? ((t /= dt), t + t - t * t - 1) : t > 1 - dt ? ((t = (t - 1) / dt), t * t + t + t + 1) : 0);
export function osc(dur, f, shape = 'sine') {
  const n = N(dur), o = new Float32Array(n), ff = fnOf(f);
  let ph = 0;
  for (let i = 0; i < n; i++) {
    const dp = ff(i / SR, dur) / SR;
    o[i] = shape === 'sine' ? Math.sin(TAU * ph) : shape === 'tri' ? 2 * Math.abs(2 * (ph - Math.floor(ph + 0.5))) - 1 : 2 * ph - 1 - blep(ph, dp);
    ph += dp; if (ph >= 1) ph -= 1;
  }
  return o;
}
export function noise(dur) { const n = N(dur), o = new Float32Array(n); for (let i = 0; i < n; i++) o[i] = rnd() * 2 - 1; return o; }
export function pink(dur) {
  const n = N(dur), o = new Float32Array(n); let b0 = 0, b1 = 0, b2 = 0;
  for (let i = 0; i < n; i++) { const w = rnd() * 2 - 1; b0 = 0.99765 * b0 + w * 0.099046; b1 = 0.963 * b1 + w * 0.2965164; b2 = 0.57 * b2 + w * 1.0526913; o[i] = (b0 + b1 + b2 + w * 0.1848) * 0.25; }
  return o;
}
/** Struck-object partials: [{f, tau, a}], all bent together by bend(t) (1 = no bend). */
export function modal(dur, parts, bend) {
  const n = N(dur), o = new Float32Array(n), b = bend ? fnOf(bend) : null;
  for (const p of parts) {
    if (p.f >= SR * 0.45) continue;
    let ph = rnd() * 0.2;
    for (let i = 0; i < n; i++) { const t = i / SR; o[i] += p.a * Math.exp(-t / p.tau) * Math.sin(TAU * ph); ph += (p.f * (b ? b(t) : 1)) / SR; }
  }
  return o;
}

// ---- shaping ----
export function env(a, fn) { const d = a.length / SR; for (let i = 0; i < a.length; i++) a[i] *= fn(i / SR, d); return a; }
export const perc = (att, tau) => t => (t < att ? t / att : Math.exp(-(t - att) / tau));
export const hann = (t, d) => 0.5 - 0.5 * Math.cos((TAU * t) / d);
export const swell = (att, rel) => (t, d) => Math.max(0, Math.min(1, t / att) * Math.min(1, (d - t) / rel));
export function gain(a, g) { for (let i = 0; i < a.length; i++) a[i] *= g; return a; }
export function sat(a, drive) { const k = Math.tanh(drive); for (let i = 0; i < a.length; i++) a[i] = Math.tanh(a[i] * drive) / k; return a; }

/** State-variable filter (TPT), fc and q may move. mode: lp | bp | hp. */
export function svf(a, mode, fc, q = 0.707) {
  const o = new Float32Array(a.length), ff = fnOf(fc), qf = fnOf(q), d = a.length / SR;
  let ic1 = 0, ic2 = 0, g = 0, k = 1, a1 = 0, a2 = 0, a3 = 0;
  for (let i = 0; i < a.length; i++) {
    if ((i & 15) === 0) {
      const t = i / SR; g = Math.tan(Math.PI * Math.min(SR * 0.45, Math.max(15, ff(t, d))) / SR); k = 1 / qf(t, d);
      a1 = 1 / (1 + g * (g + k)); a2 = g * a1; a3 = g * a2;
    }
    const v3 = a[i] - ic2, v1 = a1 * ic1 + a2 * v3, v2 = ic2 + a2 * ic1 + a3 * v3;
    ic1 = 2 * v1 - ic1; ic2 = 2 * v2 - ic2;
    o[i] = mode === 'lp' ? v2 : mode === 'bp' ? v1 * k : a[i] - k * v1 - v2;
  }
  return o;
}

/** Sums [[array, startSeconds, gain], ...]. */
export function mix(parts, minDur = 0) {
  let n = N(minDur);
  for (const [a, t0 = 0] of parts) n = Math.max(n, N(t0) + a.length);
  const o = new Float32Array(n);
  for (const [a, t0 = 0, g = 1] of parts) { const s = Math.round(t0 * SR); for (let i = 0; i < a.length; i++) o[s + i] += a[i] * g; }
  return o;
}

/** A small room (Freeverb's combs and allpasses, mono). */
export function reverb(a, { room = 0.7, damp = 0.35, wet = 0.2, tail = 0.5 } = {}) {
  const n = a.length + N(tail), o = new Float32Array(n);
  const combs = [1116, 1188, 1277, 1356, 1422, 1491, 1557, 1617].map(l => ({ b: new Float32Array(l), i: 0, s: 0 }));
  const alls = [556, 441, 341, 225].map(l => ({ b: new Float32Array(l), i: 0 }));
  const fb = 0.7 + room * 0.28;
  for (let i = 0; i < n; i++) {
    const x = (i < a.length ? a[i] : 0) * 0.015; let y = 0;
    for (const c of combs) { const v = c.b[c.i]; y += v; c.s = v * (1 - damp) + c.s * damp; c.b[c.i] = x + c.s * fb; if (++c.i >= c.b.length) c.i = 0; }
    for (const p of alls) { const v = p.b[p.i]; const out = v - y; p.b[p.i] = y + v * 0.5; y = out; if (++p.i >= p.b.length) p.i = 0; }
    o[i] = (i < a.length ? a[i] : 0) + y * wet * 3;
  }
  return o;
}

// ---- instruments ----
/** A bubble: a short sine whose pitch rises as it dies (water, pops, wet sounds). */
export function bubble(f, tau = 0.02, rise = 0.5) {
  const d = tau * 7;
  return env(osc(d, t => f * (1 + (rise * t) / d)), perc(0.0015, tau));
}
/** A soft struck note. kind: glock (bright bar), marimba (wooden), bell, plush (round, the UI's). */
export function key(f, { tau = 0.3, bright = 0.5, kind = 'glock' } = {}) {
  const R = {
    glock: [[1, 1, 1], [2.76, 0.7 * bright, 0.45], [5.4, 0.36 * bright, 0.22], [8.93, 0.12 * bright, 0.1]],
    marimba: [[1, 1, 1], [3.93, 0.5 * bright, 0.22], [9.2, 0.16 * bright, 0.08]],
    bell: [[0.5, 0.25, 1.5], [1, 1, 1], [1.19, 0.3, 0.8], [2, 0.5, 0.7], [2.74, 0.35, 0.5], [4.07, 0.2, 0.3], [5.4, 0.14, 0.2]],
    plush: [[1, 1, 1], [2, 0.3 * bright, 0.5], [3, 0.12 * bright, 0.3]],
  }[kind];
  const body = modal(tau * 7 + 0.02, R.map(([r, a, m]) => ({ f: f * r, a, tau: tau * m })));
  const click = env(svf(noise(0.015), 'bp', Math.min(f * 3, 5000), 1.2), perc(0.0005, 0.003));
  return env(mix([[body, 0, 1], [click, 0, 0.25 * bright]]), t => Math.min(1, t / 0.0012));
}
/** Notes in a row: [[midiNote, startSeconds, gain?], ...] through key(). */
export function tune(notes, opts) { return mix(notes.map(([m, t, g = 1]) => [key(midi(m), opts), t, g])); }
/** A voice: a buzzing source at f0(t) with breath, through moving formants [{f, q, a}]. */
export function voice(dur, f0, formants, { breath = 0.06, vib = 0.012, vibHz = 6 } = {}) {
  const f = fnOf(f0), ph0 = rnd() * TAU, j = rr(0.9, 1.1);
  const src = osc(dur, (t, d) => f(t, d) * (1 + vib * Math.sin(TAU * vibHz * j * t + ph0)), 'saw');
  const br = svf(noise(dur), 'hp', 1800);
  for (let i = 0; i < src.length; i++) src[i] += br[i] * breath * 4;
  const parts = formants.map(F => [svf(src, 'bp', F.f, F.q ?? 6), 0, F.a ?? 1]);
  return svf(mix(parts), 'lp', 6500);
}
/** Many copies of make() scattered over `dur` seconds, thinning out by `decay` (0 = even). */
export function scatter(count, dur, make, { decay = 0, gainLo = 0.4, gainHi = 1 } = {}) {
  const parts = [];
  for (let i = 0; i < count; i++) { const u = rnd(); const t = dur * (decay ? Math.pow(u, 1 + decay) : u); parts.push([make(i, t / dur), t, rr(gainLo, gainHi) * (decay ? 1 - 0.7 * (t / dur) : 1)]); }
  return mix(parts);
}

// ---- finishing ----
/** One-shot: DC out, the silent tail trimmed, edges faded, peak set. */
export function finish(a, { peak = 0.8, fadeOut = 0, cut = 0.006 } = {}) {
  let x1 = 0, y1 = 0;
  for (let i = 0; i < a.length; i++) { const y = a[i] - x1 + 0.9965 * y1; x1 = a[i]; y1 = y; a[i] = y; }
  let pk = 0; for (let i = 0; i < a.length; i++) pk = Math.max(pk, Math.abs(a[i]));
  if (pk === 0) return a;
  let end = a.length - 1; while (end > 0 && Math.abs(a[end]) < pk * cut) end--;
  const n = Math.min(a.length, end + N(0.012)), o = a.slice(0, n), fo = Math.min(n, N(fadeOut || Math.min(0.08, (n / SR) * 0.2))), fi = Math.min(n, N(0.0008));
  for (let i = 0; i < fi; i++) o[i] *= i / fi;
  for (let i = 0; i < fo; i++) o[n - 1 - i] *= i / fo;
  for (let i = 0; i < n; i++) o[i] *= peak / pk;
  return o;
}
/** A seamless loop: the last `xf` seconds folded onto the start (equal power), peak set. */
export function loopify(a, xf = 0.15, peak = 0.6) {
  const x = N(xf), n = a.length - x, o = new Float32Array(n);
  for (let i = 0; i < n; i++) o[i] = a[i];
  for (let i = 0; i < x; i++) { const k = i / x; o[i] = a[i] * Math.sin((k * Math.PI) / 2) + a[n + i] * Math.cos((k * Math.PI) / 2); }
  let pk = 0; for (let i = 0; i < n; i++) pk = Math.max(pk, Math.abs(o[i]));
  if (pk > 0) for (let i = 0; i < n; i++) o[i] *= peak / pk;
  return o;
}
export function wav(a) {
  const b = Buffer.alloc(44 + a.length * 2);
  b.write('RIFF', 0); b.writeUInt32LE(36 + a.length * 2, 4); b.write('WAVEfmt ', 8); b.writeUInt32LE(16, 16); b.writeUInt16LE(1, 20); b.writeUInt16LE(1, 22);
  b.writeUInt32LE(SR, 24); b.writeUInt32LE(SR * 2, 28); b.writeUInt16LE(2, 32); b.writeUInt16LE(16, 34); b.write('data', 36); b.writeUInt32LE(a.length * 2, 40);
  for (let i = 0; i < a.length; i++) b.writeInt16LE(Math.round(Math.max(-1, Math.min(1, a[i])) * 32767), 44 + i * 2);
  return b;
}
