// The game's own sounds for the parts that had none, or a beep made in code (SOUND_LIST.md): cut and mixed from free
// recordings (sources.mjs, all CC0), and the musical ones made with synth.mjs.
//   node tools/sound-gen/sources.mjs <dir>                      the recordings, once
//   SOUND_SOURCES=<dir> node tools/sound-gen/game.mjs [part]    makes them (part: only the files whose path has it)
//   node tools/sound-gen/game.mjs --tables                      only the lists below
// Writes unity/Assets/Resources/Audio/<path>.wav (.ogg for one over a second) with their .meta, the game's list of them
// (unity/Assets/Scripts/Audio/MadeFiles.g.cs) and tools/sound-gen/game-sounds.json (what each is made from: the credits).
// `lv` is a sound's loudness: its loudest 50 ms, dB (the app's: a tap -18, a pop-up opening -28, a game's hop -9).
import fs from 'node:fs';
import path from 'node:path';
import { createHash } from 'node:crypto';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { SR, seed, rnd, rr, pick, midi, line, glide, osc, noise, pink, modal, env, perc, hann, swell, gain, sat, svf, mix, reverb, bubble, key, tune, voice, scatter, loopify, wav } from './synth.mjs';
import { get, used, who } from './sources.mjs';

const ROOT = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const OUT = path.join(ROOT, 'unity/Assets/Resources/Audio');
const TABLE = path.join(ROOT, 'unity/Assets/Scripts/Audio/MadeFiles.g.cs');
const CREDITS = path.join(ROOT, 'tools/sound-gen/game-sounds.json');

const sounds = [];
/** file: its path without the extension. lv: its loudness. make(i): the samples (of variant i). n: how many variants
 *  (the game takes one at random). loop: seamless. voices: how many may sound at once (else a replay restarts it). */
const S = (file, what, lv, make, o = {}) => sounds.push({ file, what, lv, make, n: 1, voices: 1, ...o });

// ---- tools ----------------------------------------------------------------------------------------------------------
const N = (s) => Math.round(s * SR);
const db = (x) => 10 ** (x / 20);
/** The loudest 50 ms, as a gain. */
function loud(a) {
  const w = Math.min(N(0.05), a.length); let e = 0, m = 0;
  for (let i = 0; i < a.length; i++) { e += a[i] * a[i]; if (i >= w) e -= a[i - w] * a[i - w]; if (e > m) m = e; }
  return Math.sqrt(m / N(0.05));
}
const level = (a, d) => gain(a, db(d) / (loud(a) || 1));
/** From t0 to t1 seconds, its edges faded (fi in, fo out). */
function cut(a, t0 = 0, t1 = 1e9, fi = 0.002, fo = 0.03) {
  const o = a.slice(N(t0), Math.min(a.length, N(t1))), i1 = Math.min(o.length, N(fi)), o1 = Math.min(o.length, N(fo));
  for (let i = 0; i < i1; i++) o[i] *= i / i1;
  for (let i = 0; i < o1; i++) o[o.length - 1 - i] *= i / o1;
  return o;
}
/** Played r times as fast (and as high). */
function pit(a, r) {
  const s = r > 1 ? svf(svf(a, 'lp', 19000 / r), 'lp', 19000 / r) : a, n = Math.floor((a.length - 1) / r), o = new Float32Array(n);
  for (let i = 0; i < n; i++) { const x = i * r, k = x | 0, f = x - k; o[i] = s[k] * (1 - f) + (s[k + 1] ?? 0) * f; }
  return o;
}
const lp = (a, f, q) => svf(a, 'lp', f, q), hp = (a, f, q) => svf(a, 'hp', f, q), bp = (a, f, q) => svf(a, 'bp', f, q);
const die = (a, tau) => env(a, (t) => Math.exp(-t / tau));
/** Layers: [samples, start s, dB], each first brought to the same loudness. */
const lay = (...l) => mix(l.map(([a, t = 0, d = 0]) => [level(a, d), t, 1]));
const room = (a, wet = 0.1, tail = 0.3) => reverb(a, { room: 0.4, damp: 0.5, wet, tail });
const hall = (a, wet = 0.2, tail = 0.8) => reverb(a, { room: 0.75, damp: 0.35, wet, tail });
const air = (d, f, q = 1.2, e = hann) => env(bp(noise(d), f, q), e);
const thump = (f0, f1, tau) => env(osc(tau * 6, glide(f0, f1, tau * 2)), perc(0.002, tau));
const pop = (f0, f1, d = 0.1, tau = 0.03) => env(osc(d, glide(f0, f1, d * 0.6)), perc(0.002, tau));
const mar = (notes, tau = 0.22, bright = 0.35) => tune(notes, { tau, bright, kind: 'marimba' });
const glk = (notes, tau = 0.28, bright = 0.4) => tune(notes, { tau, bright, kind: 'glock' });
const plu = (notes, tau = 0.2, bright = 0.4) => tune(notes, { tau, bright, kind: 'plush' });
const glints = (n, d, lo = 0.1, hi = 0.3) => scatter(n, d, () => key(midi(pick([91, 93, 96, 98, 100, 103, 105])), { tau: 0.1, bright: 0.3 }), { gainLo: lo, gainHi: hi, decay: 0.5 });
/** A little creature's voice: a hum with moving vowels. f: its pitch, v: 'oo' | 'ah' | 'ee' | 'mm' at the start and end. */
const VOW = { oo: [380, 950, 2600], oh: [520, 1100, 2700], ah: [850, 1500, 2900], eh: [620, 2000, 2900], ee: [400, 2500, 3300], mm: [300, 1000, 2300] };
function say(d, f, a, b = a, e = swell(0.03, 0.12), o = {}) {
  const at = (i) => line([[0, VOW[a][i]], [d * 0.75, VOW[b][i]]]);
  return env(voice(d, f, [{ f: at(0), a: 1, q: 5 }, { f: at(1), a: 0.55, q: 7 }, { f: at(2), a: 0.22, q: 8 }], { breath: 0.05, vib: 0.01, ...o }), e);
}
/** A small laugh: the recorded one, sped up to a creature's size, a few ha's of it. */
const laugh = (r, t0, t1) => pit(cut(get('oga/laugh-1'), t0, t1, 0.004, 0.06), r);
/** Cut again where it starts and ends (what's 45 dB under its peak is silence), no DC, faded, at its loudness. */
function done(a, lv, keep) {
  let x1 = 0, y1 = 0;
  for (let i = 0; i < a.length; i++) { const y = a[i] - x1 + 0.9965 * y1; x1 = a[i]; a[i] = y1 = y; }
  let pk = 0; for (const v of a) pk = Math.max(pk, Math.abs(v));
  let s = 0, e = a.length - 1;
  if (!keep) while (s < e && Math.abs(a[s]) < pk * 0.02) s++;
  while (e > s && Math.abs(a[e]) < pk * 0.006) e--;
  const o = cut(a, Math.max(0, s / SR - 0.002), e / SR + 0.01, 0.0015, Math.min(0.06, ((e - s) / SR) * 0.25));
  return limit(level(o, lv));
}
/** Peaks over 0.89 rounded off (tanh above a knee), so nothing clips. */
function limit(a) { const k = 0.6, m = 0.29; for (let i = 0; i < a.length; i++) { const x = Math.abs(a[i]); if (x > k) a[i] = Math.sign(a[i]) * (k + m * Math.tanh((x - k) / m)); } return a; }
/** One recording among several: V('oga/squish-1', 'oga/squish-3')(i). */
const V = (...ids) => (i) => get(ids[i % ids.length]);

// ---- shared (sfx/) --------------------------------------------------------------------------------------------------
S('sfx/back', 'back button', -22, () => lay([pop(620, 330, 0.12, 0.03), 0, 0], [get('kit/pop-small-out'), 0, -8]));
S('sfx/tab', 'tab switched', -24, () => lay([pop(700, 860, 0.08, 0.02), 0, 0], [get('kit/click-tap-soft'), 0, -8]));
S('sfx/toggleOn', 'a switch turned on', -23, () => lay([get('kit/click-toggle-on-soft'), 0, 0], [plu([[84, 0.02]], 0.07), 0, -3]));
S('sfx/toggleOff', 'a switch turned off', -23, () => lay([get('kit/click-toggle-off-soft'), 0, 0], [plu([[77, 0.02]], 0.07), 0, -3]));
S('sfx/gem', 'one gem lands', -21, (i) => lay([modal(0.7, [2350, 3710, 5630, 7900].map((f, k) => ({ f: f * [1, 1.12, 0.9][i], tau: 0.12 / (k + 1), a: 1 / (k + 1) }))), 0, 0], [pit(get('imp/impactGlass_light_00' + i), 1.3), 0, -7]), { n: 3, voices: 3 });
S('sfx/purchase', 'a purchase goes through', -15, () => hall(lay([cut(get('kit/money-register')), 0, 0], [glk([[79, 0.32], [84, 0.42], [88, 0.52]], 0.35), 0, -5]), 0.12, 0.5));
S('sfx/claim', 'a reward is claimed', -15, () => hall(lay([glk([[72, 0], [76, 0.05], [79, 0.1], [84, 0.15], [88, 0.2, 1.1]], 0.24, 0.5), 0, 0], [cut(get('rpg/handleCoins2')), 0.16, -9], [glints(8, 0.4), 0.25, -10])));

// ---- squish ---------------------------------------------------------------------------------------------------------
S('squish/angry', 'the creature gets annoyed', -20, () => room(lay([say(0.42, line([[0, 250], [0.12, 300], [0.42, 200]]), 'mm', 'eh', swell(0.03, 0.12), { vib: 0.05, vibHz: 26, breath: 0.12 }), 0, 0], [cut(get('oga/breath-1'), 0, 0.3), 0.3, -10])));
S('squish/happy', 'the creature is delighted', -19, () => room(say(0.46, line([[0, 430], [0.16, 700], [0.28, 640], [0.46, 820]]), 'oo', 'ee')));

// ---- hop ------------------------------------------------------------------------------------------------------------
S('hop/hp_lift', 'a creature is picked', -15, () => lay([pop(330, 700, 0.12, 0.035), 0, 0], [cut(get('oga/squish-5')), 0, -9]));
S('hop/hp_jump', 'it jumps', -14, (i) => lay([pop(260 * [1, 1.09, 0.94][i], 820, 0.17, 0.05), 0, 0], [air(0.16, line([[0, 700], [0.16, 2400]])), 0, -11], [cut(get('oga/squish-4')), 0, -10]), { n: 3 });
S('hop/hp_land', 'it lands', -13, (i) => lay([pit(get('imp/impactSoft_medium_00' + i), 1.05), 0, 0], [thump(180, 80, 0.035), 0, -2], [cut(get('oga/squish-3')), 0.01, -9]), { n: 3 });
S('hop/hp_remove', 'the bubble it lands on pops away', -14, () => lay([get('kit/pop-large-bubble'), 0, 0], [pit(get('oga/pop-3'), 1.1), 0, -3], [glints(3, 0.12), 0.05, -14]));
S('hop/hp_blocked', "a move that isn't allowed", -15, () => lay([mar([[55, 0], [50, 0.09]], 0.07, 0.2), 0, 0], [pit(get('imp/impactSoft_medium_003'), 0.9), 0, -5]));

// ---- bath -----------------------------------------------------------------------------------------------------------
const drop = (r = 1) => pit(get('oga/bubbles-3'), r);
S('bath/pick', 'a creature is picked for a bath', -21, () => lay([plu([[76, 0], [83, 0.08]], 0.12), 0, 0], [drop(1.5), 0.02, -6]));
S('bath/splash', 'it jumps into the water', -16, (i) => room(lay([V('oga/splash-2', 'oga/splash-5', 'kit/props-splash')(i), 0, 0], [thump(150, 60, 0.05), 0, -6], [cut(get('oga/bubbles-2')), 0.18, -9]), 0.12), { n: 3, voices: 2 });
S('bath/plop', 'something drops into the water', -19, (i) => room(lay([drop([1, 0.85, 1.2][i]), 0, 0], [cut(get('oga/splash-4')), 0.01, -9]), 0.12), { n: 3, voices: 2 });
const rub = (f0, f1, d) => { const w = rr(55, 80), s = osc(d, (t) => glide(f0, f1, d)(t) * (1 + 0.04 * Math.sin(6.283 * w * t)), 'saw'); return env(mix([[bp(s, glide(f0 * 1.5, f1 * 1.5, d), 6), 0, 1], [bp(s, 4100, 5), 0, 0.35]]), hann); };
S('bath/squeak', 'sponge squeak', -28, (i) => room(lay([rub([1150, 1350, 1000][i], [1700, 1100, 1500][i], 0.1), 0, 0], [cut(get('oga/squish-' + [1, 4, 3][i])), 0, -4])), { n: 3 });
S('bath/scrub', 'scrubbing', -28, (i) => lay([cut(lp(get('rpg/cloth' + (i + 1)), 5000), 0, 0.24), 0, 0], [cut(get('oga/squish-' + [2, 1, 5][i])), 0.03, -4]), { n: 3 });
S('bath/squirt', 'shampoo squirt', -23, (i) => lay([pit(cut(get('oga/squish-' + [2, 1][i])), 0.8), 0, 0], [env(bp(noise(0.22), glide(1800, 500, 0.22), 3), swell(0.01, 0.12)), 0, -3], [drop(1.3), 0.14, -8]), { n: 2 });
S('bath/fizz', 'suds fizzing', -30, (i) => lay([env(hp(noise(0.5), 5200), swell(0.04, 0.35)), 0, -6], [scatter(26, 0.42, () => bubble(rr(1400, 4200), rr(0.003, 0.008), 0.6), { decay: 0.4 }), 0, 0]), { n: 3, voices: 2 });
S('bath/clean', 'a spot comes clean', -21, () => hall(lay([glk([[81, 0], [85, 0.06], [88, 0.12], [93, 0.18]], 0.2), 0, 0], [rub(1500, 2600, 0.12), 0, -8]), 0.15, 0.5));
S('bath/rinse', 'shower rinse', -25, (i) => cut(get('oga/water_flow-3'), 0.6 + i * 1.3, 1.6 + i * 1.3, 0.12, 0.45), { n: 3, voices: 2 });
S('bath/warm', 'hot water running', -23, () => cut(lp(get('oga/water_flow-1'), 5200), 0.3, 1.9, 0.15, 0.6));
S('bath/shiver', 'cold shiver', -22, () => room(lay([say(0.62, (t) => 470 + 60 * Math.sin(6.283 * 13 * t), 'oo', 'oh', (t, d) => swell(0.04, 0.2)(t, d) * (0.55 + 0.45 * Math.sin(6.283 * 13 * t) ** 2)), 0, 0], [cut(get('oga/breath-2')), 0, -14])));
S('bath/grump', 'grumpy at the wrong tool', -21, () => room(say(0.36, line([[0, 290], [0.36, 190]]), 'mm', 'oh', swell(0.03, 0.1), { vib: 0.04, vibHz: 24, breath: 0.1 })));
S('bath/giggle', 'ticklish giggle', -20, (i) => room(laugh([1.9, 2.05, 1.8][i], [0, 0.62, 1.1][i], [0.95, 1.5, 1.82][i]), 0.1), { n: 3 });
S('bath/boop', 'nose boop', -20, () => lay([pop(420, 860, 0.13, 0.04), 0, 0], [plu([[86, 0.07]], 0.09), 0, -6]));
S('bath/hum', 'happy hum under the shampoo', -24, () => { const st = [0, 4, 2, 5, 4]; const seg = st.map((s, k) => [k * 0.19, 392 * 2 ** (s / 12)]); return room(say(1.05, (t) => { let f = seg[0][1]; for (const [a, b] of seg) if (t >= a) f = b; return f; }, 'mm', 'mm', (t, d) => swell(0.05, 0.2)(t, d) * (0.75 + 0.25 * Math.cos((6.283 * t) / 0.19)))); });
S('bath/boing', 'a jump', -20, () => lay([pit(cut(get('oga/spring-3')), 0.8), 0, -5], [pop(230, 640, 0.18, 0.06), 0, 0]));
S('bath/whoosh', 'the sponge on its way', -25, () => get('mc/001'));

// ---- sleep ----------------------------------------------------------------------------------------------------------
S('sleep/step', 'a footstep in the hall (its loudness says how near she is)', -15, (i) => room(lay([pit(get('imp/footstep_wood_00' + i), 0.85), 0, 0], [thump(95, 50, 0.04), 0, -3]), 0.2, 0.4), { n: 4, voices: 2 });
S('sleep/stepSoft', 'a slipper footstep', -30, (i) => lp(get('imp/footstep_carpet_00' + i), 3500), { n: 4, voices: 2 });
S('sleep/creak', 'a floorboard creaks', -25, (i) => room(pit(get('rpg/creak' + [3, 1][i]), 0.8), 0.2), { n: 2 });
S('sleep/paw', "the cat's paws", -32, (i) => pit(lp(get('imp/footstep_carpet_00' + i), 4500), 1.5), { n: 3 });
S('sleep/meow', 'the cat meows', -21, (i) => room(cut(get(['mc/177', 'oga/cat-1'][i]))), { n: 2 });
S('sleep/handle', 'the door handle turns', -20, () => room(lay([cut(get('oga/unlock-4')), 0, 0], [cut(get('oga/lever-1')), 0.16, -2], [pit(get('rpg/creak3'), 1.1), 0.24, -7])));
S('sleep/doorOpen', 'the door opens', -19, () => room(cut(get('rpg/doorOpen_1'), 0, 0.92, 0.01, 0.25), 0.15));
S('sleep/doorShut', 'the door shuts', -16, () => room(get('rpg/doorClose_4'), 0.2, 0.4));
S('sleep/chime', 'the hall clock chimes', -20, () => { const o = (t) => [tune([[63, 0]], { tau: 0.75, bright: 0.5, kind: 'bell' }), t, 1]; return hall(lp(mix([o(0), o(0.62), o(1.24)]), 4200), 0.25, 1); });
S('sleep/alarm', 'a burst of the alarm clock (played every 260 ms while it rings)', -23, (i) => cut(lp(get('kit/time-alarm'), 7000), 0.35 + i * 0.27, 0.68 + i * 0.27, 0.01, 0.07), { n: 3 });
S('sleep/click', 'the lamp, the alarm off', -26, () => get('kit/click-rocker-medium'));
S('sleep/lightsOn', 'the lights go on', -25, () => get('kit/mechanical-switch-light'));
S('sleep/lightsOff', 'the lights go off', -25, () => pit(get('kit/mechanical-switch-light'), 0.72));
S('sleep/thump', 'a pillow thump', -18, (i) => lay([lp(get('imp/impactSoft_heavy_00' + i), 2600), 0, 0], [cut(get('rpg/cloth' + [2, 4, 1, 3][i]), 0, 0.3), 0.01, -9]), { n: 4, voices: 3 });
S('sleep/whoosh', 'a pillow thrown', -27, (i) => lp(get('mc/00' + (1 + i)), 5200), { n: 3, voices: 2 });
S('sleep/rustle', 'blanket rustle', -27, (i) => lp(get('rpg/' + ['cloth1', 'cloth3', 'clothBelt'][i]), 6500), { n: 3 });
S('sleep/giggle', 'a giggle', -24, (i) => lp(room(laugh([2.1, 1.95, 2.2][i], [0.62, 0, 1.1][i], [1.4, 0.8, 1.82][i])), 6500), { n: 3, voices: 2 });
S('sleep/heart', "heartbeat when she's close", -19, () => mix([[cut(get('oga/heartbeat-1'), 0, 0.42, 0.003, 0.06), 0, 1], [thump(70, 46, 0.05), 0, 0.12], [thump(66, 42, 0.05), 0.18, 0.09]]));
S('sleep/tick', 'the count goes up (the game raises its pitch)', -26, () => mar([[72, 0]], 0.09));
S('sleep/good', 'perfect: everyone asleep in time', -19, () => hall(glk([[76, 0], [80, 0.07], [83, 0.14], [88, 0.21]], 0.25), 0.18, 0.6));
S('sleep/close', 'a close one', -21, () => hall(mar([[76, 0], [83, 0.08]], 0.2), 0.12, 0.4));
S('sleep/safe', 'safe, but early', -25, () => mar([[71, 0]], 0.15));
S('sleep/bad', 'caught', -17, () => hall(lay([mar([[67, 0], [64, 0.16], [59, 0.33]], 0.25), 0, 0], [pit(get('kit/notification-failure-wobble'), 0.8), 0.33, -5]), 0.14, 0.5));
S('sleep/note', "the lone sleeper's little tune (the game plays its notes)", -25, () => lay([mar([[72, 0]], 0.13), 0, 0], [plu([[60, 0]], 0.1), 0, -6]), { voices: 2 });

// ---- feed -----------------------------------------------------------------------------------------------------------
S('feed/pick', 'a food is picked up', -20, () => lay([pop(420, 720, 0.09, 0.025), 0, 0], [get('kit/pop-small-in'), 0, -5]));
S('feed/give', 'the food is given', -18, () => lay([get('kit/pop-medium-in'), 0, 0], [cut(get('oga/squish-4')), 0.03, -5]));
S('feed/eat', 'chewing', -20, (i) => lay([cut(lp(get('oga/eat-' + [1, 5, 2][i]), 8000), [0.1, 0.18, 0][i], [0.58, 0.7, 0.5][i]), 0, 0], [cut(get('oga/squish-3')), 0.12, -9]), { n: 3 });
S('feed/gulp', 'swallowed', -19, () => lay([cut(get('oga/drink-4')), 0, 0], [pop(300, 150, 0.12, 0.04), 0.04, -4]));
S('feed/love', 'it loves the food', -17, () => hall(lay([say(0.5, line([[0, 480], [0.2, 760], [0.5, 640]]), 'mm', 'ah', swell(0.04, 0.2)), 0, 0], [glk([[79, 0.2], [84, 0.28], [88, 0.36]], 0.25), 0, -5]), 0.14, 0.5));
S('feed/no', 'it refuses the food', -19, () => room(say(0.42, (t) => (t < 0.17 ? 340 : 290 - 90 * (t - 0.17)), 'mm', 'oh', (t, d) => swell(0.02, 0.12)(t, d) * (Math.abs(t - 0.185) < 0.02 ? 0.1 : 1))));
S('feed/back', 'the food goes back on the plate', -22, () => lay([get('fs/porcelain-1'), 0, 0], [pop(500, 380, 0.07, 0.02), 0, -6]));
S('feed/platter', 'a plate goes by as the platter turns', -30, (i) => pit(get('fs/porcelain-1'), [1.5, 1.6, 1.42][i]), { n: 3 });

// ---- the club's games -----------------------------------------------------------------------------------------------
const claps = (n, d) => scatter(n, d, () => pit(get('oga/clap-' + pick([1, 2, 3])), rr(0.85, 1.2)), { gainLo: 0.2, gainHi: 0.7 });
const crowd = (t0, d, up = 0.15, down = 0.7) => cut(get('oga/applause-1'), t0, t0 + d, up, down);
const woo = (n, d) => scatter(n, d * 0.45, () => { const f = rr(230, 520), l = rr(0.45, 0.95); return env(voice(l, line([[0, f], [l * 0.35, f * rr(1.25, 1.6)], [l, f * 1.15]]), [{ f: rr(650, 850), a: 1, q: 4 }, { f: rr(1100, 1500), a: 0.7, q: 5 }, { f: 2700, a: 0.3, q: 6 }], { breath: 0.1, vib: 0.03 }), swell(0.08, 0.35)); }, { gainLo: 0.35 });
S('club/beat/place', 'a song dropped in a slot', -22, () => lay([get('kit/click-latch-firm'), 0, -4], [mar([[69, 0.01], [76, 0.05]], 0.08), 0, 0], [thump(140, 70, 0.03), 0, -3]));
S('club/beat/link', 'two songs join well', -21, () => hall(glk([[81, 0], [86, 0.07]], 0.25), 0.18, 0.5));
S('club/beat/clash', 'two songs clash', -22, () => lay([mar([[54, 0], [53, 0]], 0.1, 0.5), 0, 0], [pit(get('kit/digital-denied'), 0.9), 0, -9]));
S('club/beat/cheer', 'the crowd cheers', -22, () => hall(lay([crowd(2, 2.1), 0, 0], [woo(16, 1.6), 0.02, -3]), 0.2, 0.6));
S('club/machine/hit0', 'a note hit, lane 1', -30, () => plu([[81, 0]], 0.07, 0.6));
S('club/machine/hit1', 'a note hit, lane 2', -30, () => plu([[86, 0]], 0.07, 0.6));
S('club/machine/hit2', 'a note hit, lane 3', -30, () => plu([[88, 0]], 0.07, 0.6));
S('club/machine/hit3', 'a note hit, lane 4', -30, () => plu([[91, 0]], 0.07, 0.6));
S('club/machine/miss', 'a note missed', -28, () => lay([thump(170, 90, 0.05), 0, 0], [mar([[50, 0], [49, 0]], 0.06, 0.3), 0, -2]));
S('club/machine/fever', 'fever starts', -20, () => hall(lay([glk([[74, 0], [78, 0.06], [81, 0.12], [86, 0.18], [90, 0.24], [93, 0.3]], 0.2), 0, 0], [air(0.5, glide(500, 6000, 0.5), 1.6, (t, d) => (t / d) ** 1.5 * Math.min(1, (d - t) / 0.05)), 0, -4]), 0.15, 0.5));
S('club/hockey/clack', 'the puck off a mallet (louder the faster)', -19, (i) => lay([pit(get('cas/chips-collide-' + (i + 1)), 0.9), 0, -3], [modal(0.12, [{ f: 1480, tau: 0.018, a: 1 }, { f: 2620, tau: 0.01, a: 0.5 }, { f: 760, tau: 0.02, a: 0.5 }]), 0, 0]), { n: 4, voices: 2 });
S('club/hockey/thud', 'the puck off a rail', -19, (i) => lay([pit(get('imp/impactPlank_medium_00' + i), 1.15), 0, 0], [thump(170, 70, 0.03), 0, -2]), { n: 3, voices: 2 });
const horn = (d) => env(lp(mix([[osc(d, (t) => 233 - 4 * t, 'saw'), 0, 1], [osc(d, (t) => 294 - 4 * t, 'saw'), 0, 0.8], [osc(d, (t) => 349.5 - 4 * t, 'saw'), 0, 0.6], [osc(d, 116.5, 'saw'), 0, 0.7]]), line([[0, 700], [0.06, 1900], [d, 1300]]), 0.9), swell(0.025, 0.12));
S('club/hockey/horn', 'goal horn', -17, () => hall(mix([[horn(0.42), 0, 1], [horn(0.75), 0.5, 1]]), 0.25, 0.8));
S('club/hockey/cheer', 'the crowd cheers', -19, () => hall(lay([crowd(5, 2.2), 0, 0], [woo(22, 1.8), 0, -1]), 0.2, 0.6));
S('club/hockey/beepLow', 'countdown beep', -20, () => room(plu([[76, 0]], 0.14, 0.7)));
S('club/hockey/beepHigh', 'the last countdown beep', -18, () => room(plu([[83, 0], [88, 0]], 0.26, 0.7)));
S('club/hockey/win', 'match won', -15, () => hall(lay([cut(get('jin/jingles_STEEL10')), 0, 0], [glints(10, 0.6), 0.3, -10]), 0.15, 0.6));
S('club/hockey/lose', 'match lost', -18, () => hall(mar([[67, 0], [65, 0.17], [63, 0.34], [60, 0.51]], 0.28, 0.25), 0.15, 0.5));
S('club/hockey/excited', 'the fans get excited', -24, (i) => room(lay(...[0, 0.05, 0.11].map((t, k) => [say(0.55, glide(330 * (1 + k * 0.18), 640 * (1 + k * 0.18), 0.5), 'oo', 'oh', swell(0.08, 0.15)), t, -k * 2]))), { n: 1 });
S('club/hockey/yay', 'the fans: yay', -22, () => room(lay(...[0, 0.04, 0.09].map((t, k) => [say(0.6, line([[0, 480 * (1 + k * 0.15)], [0.18, 760 * (1 + k * 0.15)], [0.6, 620 * (1 + k * 0.15)]]), 'ee', 'eh', swell(0.03, 0.25)), t, -k * 2]), [claps(14, 0.7), 0.1, -7])));
S('club/hockey/sad', 'the fans: aww', -23, () => room(lay(...[0, 0.05].map((t, k) => [say(0.75, line([[0, 520 * (1 + k * 0.2)], [0.75, 330 * (1 + k * 0.2)]]), 'ah', 'oh', swell(0.06, 0.35)), t, -k * 2]))));

// ---- the park's games -----------------------------------------------------------------------------------------------
const P = 'park/';
S(P + 'pk_go', 'a round starts', -13, () => hall(lay([glk([[79, 0], [84, 0.08], [91, 0.16]], 0.25, 0.5), 0, 0], [air(0.3, glide(500, 3500, 0.3)), 0, -9]), 0.15, 0.4));
S(P + 'pk_hurt', 'a life is lost', -13, () => room(lay([mar([[64, 0], [57, 0.1]], 0.14, 0.3), 0, 0], [pit(get('imp/impactSoft_heavy_001'), 1.1), 0, -2])));
S(P + 'pk_combo', 'combo bonus', -14, () => hall(glk([[76, 0], [79, 0.05], [83, 0.1], [88, 0.15]], 0.22, 0.5), 0.15, 0.5));
S(P + 'pk_newBest', 'new best score', -11, () => hall(lay([glk([[72, 0], [76, 0.1], [79, 0.2], [84, 0.32], [79, 0.46, 0.7], [84, 0.56, 1.1]], 0.35, 0.5), 0, 0], [plu([[60, 0.32], [64, 0.32], [67, 0.32], [72, 0.56]], 0.4), 0, -6], [get('kit/celebration-popper'), 0.32, -8], [glints(14, 0.9), 0.5, -9]), 0.2, 0.9));
S(P + 'pk_over', 'the time is up', -14, () => hall(lay([mar([[72, 0], [67, 0.14], [64, 0.28], [60, 0.44, 1.1]], 0.3, 0.3), 0, 0], [pit(get('imp/impactBell_heavy_000'), 1.2), 0.44, -10]), 0.15, 0.6));
S(P + 'hg_lift', 'a creature is picked up', -16, () => lay([pop(340, 760, 0.12, 0.035), 0, 0], [cut(get('oga/squish-5')), 0, -8]));
S(P + 'hg_drop', 'put down on the grass', -17, (i) => lay([get('imp/footstep_grass_00' + i), 0, 0], [thump(170, 85, 0.03), 0, -2]), { n: 3 });
S(P + 'hg_hug', 'two creatures hug', -13, () => room(lay([cut(get('oga/squish-2')), 0, -2], [say(0.42, line([[0, 460], [0.2, 700], [0.42, 600]]), 'mm', 'ah', swell(0.04, 0.18)), 0.05, 0])), { voices: 2 });
S(P + 'hg_heart', 'a happy heart', -15, () => hall(plu([[84, 0], [91, 0.09]], 0.2), 0.15, 0.4), { voices: 2 });
S(P + 'hg_wrong', 'the wrong pair', -15, () => mar([[58, 0], [54, 0.1]], 0.1, 0.3));
S(P + 'hg_bump', 'they bump apart', -15, () => lay([pop(240, 420, 0.16, 0.05), 0, 0], [cut(pit(get('oga/spring-2'), 0.8)), 0, -7], [get('imp/impactSoft_medium_000'), 0, -3]));
S(P + 'hg_worry', 'a creature starts to worry', -19, () => room(say(0.38, line([[0, 560], [0.19, 500], [0.38, 610]]), 'mm', 'oh')));
S(P + 'hg_calm', 'a creature is calmed', -17, () => room(lay([say(0.5, line([[0, 620], [0.5, 430]]), 'ah', 'mm', swell(0.04, 0.28)), 0, 0], [plu([[79, 0.12], [83, 0.2]], 0.16), 0, -6])));
S(P + 'hg_ouch', 'a creature is upset', -14, () => room(say(0.4, line([[0, 760], [0.1, 820], [0.4, 480]]), 'ah', 'oh', swell(0.01, 0.2))));
S(P + 'sq_tall', 'it stretches tall', -16, () => pit(get('kit/transform-stretch'), 1.6));
S(P + 'sq_flat', 'it squashes flat', -16, () => lay([cut(get('oga/squish-3')), 0, 0], [pop(420, 170, 0.14, 0.05), 0, -2]));
S(P + 'sq_round', 'it goes round again', -16, () => lay([get('kit/pop-large-in'), 0, 0], [pop(280, 520, 0.12, 0.04), 0, -3]));
S(P + 'sq_pass', 'it fits through a wall', -15, (i) => lay([get('mc/00' + (1 + i)), 0, 0], [plu([[79, 0.05], [84, 0.11]], 0.12), 0, 0]), { n: 2 });
S(P + 'sq_gold', 'a golden wall passed', -13, () => hall(lay([glk([[84, 0], [88, 0.06], [91, 0.12], [96, 0.18]], 0.28), 0, 0], [cut(get('rpg/handleCoins2')), 0.08, -7]), 0.18, 0.6));
S(P + 'sq_crash', 'it hits a wall', -12, () => room(lay([cut(get('oga/squish-2')), 0.02, 0], [get('imp/impactPunch_medium_000'), 0, 0], [thump(150, 60, 0.05), 0, 0], [get('oga/splash-4'), 0.02, -8])));
S(P + 'sq_peel', 'it peels off the wall', -17, () => lay([cut(pit(get('oga/squish-1'), 0.75)), 0, 0], [get('kit/pop-large-out'), 0.2, -1]));
S(P + 'sq_warn', 'a trick wall is coming', -17, () => mar([[74, 0], [74, 0.12], [79, 0.24]], 0.08, 0.5));
S(P + 'sq_rush', 'a wall speeds up', -16, () => get('kit/whoosh-medium-medium'));
S(P + 'ss_send', 'a sleeper is sent to the plank', -20, () => get('kit/whoosh-fast-soft'));
S(P + 'ss_land', 'it lands on the plank', -14, (i) => lay([get('imp/impactPlank_medium_00' + i), 0, -2], [get('imp/impactSoft_medium_00' + i), 0, 0]), { n: 3 });
S(P + 'ss_hop', 'it hops to another seat', -16, () => pop(280, 760, 0.16, 0.05));
S(P + 'ss_roll', 'it rolls along the plank', -19, () => cut(lp(get('kit/foley-wood-slide'), 4500)));
S(P + 'ss_creak', 'the plank creaks when tilted', -19, (i) => pit(get('rpg/creak' + (i + 1)), 0.75), { n: 3 });
S(P + 'ss_noRoom', 'no free seat', -17, () => mar([[57, 0], [57, 0.1]], 0.08, 0.25));
S(P + 'ss_wake', 'a sleeper wakes and yawns', -17, () => room(say(0.85, line([[0, 380], [0.35, 620], [0.85, 330]]), 'ah', 'oh', swell(0.15, 0.35), { breath: 0.14 })));
S(P + 'ss_grr', 'a sleeper grumbles', -19, () => room(say(0.45, line([[0, 230], [0.2, 260], [0.45, 200]]), 'mm', 'eh', swell(0.05, 0.12), { vib: 0.07, vibHz: 28, breath: 0.12 })));
S(P + 'ss_tumble', 'it tumbles off', -14, () => lay([pit(cut(get('mc/092'), 0, 0.69), 1.15), 0, -5], [get('imp/impactSoft_heavy_002'), 0.5, 0], [get('imp/impactSoft_medium_001'), 0.66, -6]));
S(P + 'ss_balanced', 'the seesaw is balanced', -14, () => hall(lay([glk([[72, 0], [79, 0.09], [84, 0.18]], 0.3), 0, 0], [plu([[60, 0], [64, 0.09], [67, 0.18]], 0.25), 0, -5]), 0.16, 0.5));
S(P + 'lf_button', 'a floor button', -20, () => lay([get('kit/click-latch-medium'), 0, 0], [plu([[81, 0.01]], 0.06), 0, -2]));
S(P + 'lf_doorOpen', 'the lift doors open', -19, () => lay([get('sci/doorOpen_000'), 0, 0], [get('kit/mechanical-slider-light'), 0, -4]));
S(P + 'lf_doorClose', 'the lift doors close', -19, () => lay([get('sci/doorClose_000'), 0, 0], [get('imp/impactMetal_light_000'), 0.22, -10]));
S(P + 'lf_move', 'the lift moving', -24, () => loopify(lay([lp(osc(2.3, (t) => 92 * (1 + 0.004 * Math.sin(6.283 * 1.0 * t)), 'saw'), 420), 0, 0], [lp(osc(2.3, 184.5, 'tri'), 700), 0, -7], [bp(pink(2.3), 900, 0.7), 0, -10]), 0.3, 1), { loop: true });
S(P + 'lf_bell', 'arrival bell', -16, () => hall(tune([[86, 0]], { tau: 0.45, bright: 0.5, kind: 'bell' }), 0.15, 0.5));
S(P + 'lf_in', 'a passenger steps in', -18, (i) => lay([pop(320 * [1, 1.12, 0.92][i], 600, 0.11, 0.035), 0, 0], [get('imp/footstep_carpet_00' + i), 0.03, -5]), { n: 3 });
S(P + 'lf_delivered', 'a passenger is delivered', -15, () => hall(plu([[76, 0], [83, 0.08], [88, 0.16]], 0.18), 0.12, 0.4));
S(P + 'lf_closed', 'a floor is closed', -17, () => lay([mar([[56, 0], [51, 0.11]], 0.1, 0.3), 0, 0], [get('kit/mechanical-latch-heavy'), 0, -4]));
S(P + 'lf_upset', 'a passenger gives up waiting', -16, () => room(say(0.5, line([[0, 430], [0.12, 520], [0.5, 280]]), 'eh', 'oh', swell(0.02, 0.2), { breath: 0.1 })));
S(P + 'gs_thump', 'the mystery box lands', -14, () => room(lay([get('imp/impactWood_medium_000'), 0, 0], [thump(120, 60, 0.05), 0, 0], [get('kit/props-box-open'), 0.05, -14])));
S(P + 'gs_reveal', 'the answer is shown', -15, () => hall(lay([get('kit/pop-large-in'), 0, 0], [glk([[79, 0.03], [84, 0.09]], 0.2), 0, -2]), 0.12, 0.4));
S(P + 'gs_right', 'right guess', -13, () => hall(glk([[79, 0], [84, 0.08], [88, 0.16], [91, 0.24]], 0.28, 0.5), 0.15, 0.5));
S(P + 'gs_wrong', 'wrong guess', -14, () => room(mar([[62, 0], [56, 0.13]], 0.16, 0.35)));
S(P + 'gs_slow', 'too slow', -14, () => room(lay([get('kit/notification-failure-wobble'), 0, 0], [mar([[60, 0], [55, 0.15], [51, 0.3]], 0.15, 0.3), 0, -1])));
S(P + 'gs_shuffle', 'the choices shuffle', -17, () => get('cas/card-shuffle'));

// ---- chests ---------------------------------------------------------------------------------------------------------
// eight families (the game's materials: ChestSounds.Family); the game plays them higher or lower for each chest
const C = 'chest/';
const K = (n) => (i) => get(`imp/${n}_00${i % 5}`);
const FAM = {
  paper: { what: 'paper and card chests', hit: (i) => lay([K('impactSoft_medium')(i), 0, 0], [cut(get('oga/paper-' + (1 + i)), 0, 0.25), 0, -3]), deb: () => cut(get('oga/paper-' + pick([2, 3, 5])), 0, 0.4), bits: () => pit(cut(get('kit/foley-paper-touch'), 0, 0.12), rr(0.8, 1.5)), tear: () => cut(get('mc/164'), 0.1, 0.8) },
  plastic: { what: 'plastic, candy, shell', hit: (i) => lay([K('impactGeneric_light')(i), 0, 0], [pit(K('impactPlate_light')(i), 1.2), 0, -5]), bits: () => pit(get('kit/foley-plastic-touch'), rr(0.8, 1.7)), tear: () => get('oga/plastic-2') },
  metal: { what: 'tin, iron, steel, gold', hit: (i) => lay([K('impactMetal_medium')(i), 0, 0], [K('impactPlate_medium')(i), 0, -6]), bits: () => pit(K('impactMetal_light')(Math.floor(rr(0, 5))), rr(0.9, 1.6)), tear: () => cut(get('oga/clang-4')) },
  glass: { what: 'glass, crystal, sugar and the gem jar', hit: (i) => lay([K('impactGlass_medium')(i), 0, 0], [modal(0.5, [2100, 3400, 5200].map((f, k) => ({ f, tau: 0.14 / (k + 1), a: 1 / (k + 1) }))), 0, -8]), bits: () => pit(K('impactGlass_light')(Math.floor(rr(0, 5))), rr(1, 1.8)), tear: () => cut(get('mav/Effects/Impacts/Glass-Break-Bottle'), 0, 1.3, 0.001, 0.5) },
  wood: { what: 'wood, pine, hardwood, moss', hit: (i) => lay([K('impactWood_medium')(i), 0, 0], [K('impactPlank_medium')(i), 0, -4]), bits: () => pit(K('impactWood_light')(Math.floor(rr(0, 5))), rr(1, 1.8)), tear: () => cut(get('mav/Effects/Impacts/Wood-Crack'), 0, 0.9, 0.001, 0.4) },
  wicker: { what: 'wicker', hit: (i) => lay([K('impactWood_light')(i), 0, -2], [K('impactSoft_medium')(i), 0, 0], [pit(cut(get('rpg/creak3')), 1.5), 0, -9]), bits: () => pit(cut(get('oga/twig_snap-1')), rr(0.9, 1.6)), tear: () => cut(get('oga/twig_snap-2')) },
  stone: { what: 'stone, pebble, rock', hit: (i) => lay([K('impactMining')(i), 0, 0], [K('impactPunch_medium')(i), 0, -4]), bits: () => pit(K('impactMining')(Math.floor(rr(0, 5))), rr(1.3, 2)), tear: () => cut(get('mav/Effects/Impacts/Rubble-Debris-Crash'), 0, 1.2, 0.001, 0.5) },
  soft: { what: 'velvet, puff, cake, frosting', hit: (i) => lay([K('impactSoft_heavy')(i), 0, 0], [cut(get('oga/squish-' + (1 + i))), 0.01, -9]), bits: () => pit(cut(get('oga/squish-' + pick([3, 4, 5]))), rr(1, 1.6)), tear: () => cut(get('oga/squish-2')) },
};
const kick = (g = 1) => sat(thump(130 * g, 42 * g, 0.075), 1.8);
for (const [f, F] of Object.entries(FAM)) {
  const deb = (n, d) => scatter(n, d, F.bits, { decay: 0.8, gainLo: 0.25, gainHi: 0.8 });
  S(C + f + '_hit', `a tap (${F.what})`, -13, (i) => room(lay([F.hit(i), 0, 0], [kick(1.1), 0, -2], [deb(4, 0.18), 0.03, -10]), 0.12), { n: 3, voices: 2 });
  S(C + f + '_hitHeavy', `a hard hit (${F.what})`, -11, (i) => room(lay([pit(F.hit(i), 0.82), 0, 0], [kick(0.9), 0, 0], [F.hit(i + 1), 0.012, -4], [F.tear(), 0.01, -9], [deb(9, 0.35), 0.04, -9]), 0.15, 0.4), { n: 3, voices: 2 });
  S(C + f + '_debris', `a piece hits the floor (${F.what})`, -15, (i) => lay([pit(F.hit(i + 2), 1.12), 0, 0], [thump(150, 70, 0.03), 0, -5], [deb(4, 0.16), 0.02, -8]), { n: 3, voices: 4 });
  S(C + f + '_burst', `bursts open (${F.what})`, -8, () => hall(lay([pit(F.hit(0), 0.7), 0, 0], [kick(0.75), 0, 1], [F.hit(3), 0.03, -2], [F.tear(), 0.01, -2], [get('kit/boom-hit-soft'), 0, -4], [deb(26, 1.0), 0.06, -6]), 0.16, 0.7));
}
S(C + 'shine1', 'the light out of an open chest, common', -17, () => hall(lay([glk([[72, 0], [76, 0.075], [79, 0.15]], 0.4, 0.4), 0, 0], [glints(8, 0.7), 0.15, -9])));
S(C + 'shine2', 'rare', -16, () => hall(lay([glk([[72, 0], [76, 0.075], [79, 0.15], [84, 0.225]], 0.42, 0.4), 0, 0], [glints(12, 0.85), 0.2, -9])));
S(C + 'shine3', 'epic', -15, () => hall(lay([glk([[72, 0], [76, 0.075], [79, 0.15], [84, 0.225], [88, 0.3]], 0.45, 0.45), 0, 0], [glints(18, 1), 0.2, -8], [plu([[60, 0.3], [64, 0.3], [67, 0.3]], 0.5), 0, -9])));
S(C + 'shine4', 'legendary', -14, () => hall(lay([glk([[72, 0], [76, 0.07], [79, 0.14], [84, 0.21], [88, 0.28], [91, 0.35]], 0.5, 0.45), 0, 0], [glints(24, 1.2), 0.2, -7], [plu([[48, 0.35], [60, 0.35], [64, 0.35], [67, 0.35]], 0.6), 0, -7]), 0.24, 1.1));
S(C + 'shine5', 'the rarest', -13, () => hall(lay([glk([[72, 0], [76, 0.07], [79, 0.14], [84, 0.21], [88, 0.28], [91, 0.35], [96, 0.42, 1.2]], 0.55, 0.5), 0, 0], [glints(34, 1.5), 0.2, -6], [plu([[48, 0.42], [60, 0.42], [64, 0.42], [67, 0.42], [72, 0.42]], 0.8), 0, -6]), 0.26, 1.3));
S(C + 'fall', 'the chest drops in', -22, () => cut(get('kit/whoosh-medium-soft')));
S(C + 'fallHeavy', 'a heavy chest drops in', -20, () => pit(get('kit/whoosh-medium-medium'), 0.75));
S(C + 'charge', 'the upgrade charging up', -19, () => cut(get('kit/riser-1s-soft'), 0, 1.19, 0.05, 0.05), {});
S(C + 'poof', 'the chest changes to a higher rarity', -13, () => hall(lay([get('kit/appear-poof'), 0, 0], [get('kit/boom-hit-soft'), 0, -3]), 0.12, 0.5));
S(C + 'card', 'a copy lands (the game raises its pitch each time)', -24, () => lay([glk([[70, 0]], 0.3, 0.35), 0, 0], [get('kit/foley-card-touch'), 0, -8]), { voices: 3 });
S(C + 'fly', 'the new one flies in', -24, () => cut(get('kit/reverse-whoosh-medium-soft'), 0.15, 0.86, 0.1, 0.05));
S(C + 'full', 'the last copy is in', -19, () => hall(glk([[79, 0], [83, 0.06], [86, 0.12], [91, 0.18]], 0.4), 0.2, 0.8));
S(C + 'gather', 'the copies rush together', -21, () => cut(pit(get('kit/riser-2s-soft'), 2.189 / 1.43), 0, 1.43, 0.08, 0.01));
S(C + 'bam', 'the big reveal', -10, () => hall(lay([get('kit/impact-deep-firm'), 0, 0], [get('kit/appear-burst'), 0, -3], [glk([[72, 0.12], [76, 0.175], [79, 0.23], [84, 0.285], [88, 0.34], [91, 0.395], [96, 0.45]], 0.5, 0.4), 0, -6], [glints(18, 0.9), 0.45, -14]), 0.2, 0.9));
S(C + 'land', 'the new creature lands', -20, () => lay([get('imp/impactSoft_heavy_003'), 0, 0], [thump(120, 55, 0.05), 0, -3]));

// ---- the intro ------------------------------------------------------------------------------------------------------
const chime = (m) => hall(lay([tune([[m, 0]], { tau: 0.45, bright: 0.4, kind: 'glock' }), 0, 0], [plu([[m + 12, 0]], 0.25), 0, -7]), 0.2, 0.8);
S('intro/land', 'the box lands', -20, () => lay([get('imp/impactSoft_heavy_000'), 0, 0], [get('imp/impactPlank_medium_002'), 0, -8], [thump(140, 60, 0.05), 0, -2]));
S('intro/open', 'the box opens', -19, () => hall(lay([get('kit/props-box-open'), 0, -3], [glk([[79, 0.06], [84, 0.14]], 0.35), 0, 0]), 0.14, 0.5));
S('intro/press', 'the creature is pressed', -23, () => lay([cut(pit(get('oga/squish-3'), 0.85)), 0, 0], [pop(320, 170, 0.16, 0.06), 0, -2]));
S('intro/squish', 'the creature is let go (the game raises its pitch each time)', -21, () => lay([plu([[76, 0]], 0.14), 0, 0], [cut(get('oga/squish-5')), 0, -3], [get('kit/pop-medium-in'), 0, -4]));
S('intro/chime1', 'the first chime', -21, () => chime(72));
S('intro/chime2', 'the second', -21, () => chime(76));
S('intro/chime3', 'the third', -21, () => chime(79));
S('intro/dawn', 'the sunrise chord', -19, () => hall(lay([tune([[72, 0], [79, 0.14], [84, 0.28], [88, 0.42]], { tau: 0.5, bright: 0.4, kind: 'glock' }), 0, 0], [plu([[60, 0], [67, 0.14], [72, 0.28]], 0.5), 0, -6], [glints(10, 0.8), 0.45, -12]), 0.22, 1));

// ---- other screens (meta/) ------------------------------------------------------------------------------------------
S('meta/streak', 'the daily streak goes up', -15, () => hall(lay([get('fs/matchstick-5'), 0, -4], [glk([[74, 0.16], [81, 0.26], [86, 0.36]], 0.3), 0, 0]), 0.15, 0.6));
S('meta/dailyClaim', 'a daily reward is claimed', -14, () => hall(lay([glk([[76, 0], [79, 0.06], [84, 0.12], [88, 0.2]], 0.28, 0.5), 0, 0], [get('kit/pop-large-in'), 0, -4], [glints(8, 0.4), 0.2, -10])));
S('meta/passTier', 'a Level Pass tier is reached', -13, () => hall(lay([plu([[60, 0], [67, 0], [72, 0.16], [76, 0.16], [79, 0.16]], 0.4), 0, -2], [glk([[84, 0.16], [91, 0.26]], 0.4, 0.5), 0, 0], [glints(12, 0.6), 0.3, -10]), 0.2, 0.8));
S('meta/badge', 'an achievement badge is stamped', -15, () => hall(lay([get('mc/029'), 0, 0], [glk([[84, 0.1], [88, 0.17]], 0.3), 0, -5]), 0.12, 0.4));
S('meta/roadStep', 'a step on the Road is reached', -16, () => hall(mar([[72, 0], [76, 0.08], [79, 0.16]], 0.22, 0.4), 0.14, 0.5));
S('meta/jarTap', 'the gem jar is tapped', -19, (i) => K('impactGlass_medium')(i), { n: 3, voices: 2 });
S('meta/gemPour', 'gems pour into the jar', -16, () => lay([scatter(46, 1.3, () => pit(K('impactGlass_light')(Math.floor(rr(0, 5))), rr(1.1, 1.8)), { gainLo: 0.25 }), 0, 0], [scatter(16, 1.2, () => key(midi(pick([93, 96, 98, 100, 103])), { tau: 0.08 }), { gainLo: 0.1, gainHi: 0.4 }), 0.1, -8]));
S('meta/charSelect', 'a character is selected', -19, () => lay([pop(420, 760, 0.1, 0.03), 0, 0], [plu([[79, 0.03]], 0.1), 0, -3]));
S('meta/charEquip', 'a character is set as yours', -14, () => hall(lay([glk([[72, 0], [79, 0.08], [84, 0.16]], 0.32, 0.5), 0, 0], [say(0.45, line([[0, 480], [0.2, 740], [0.45, 660]]), 'oo', 'ee'), 0.12, -7]), 0.15, 0.5));
S('meta/charMove', 'a move is previewed', -21, () => lay([get('kit/swish-soft'), 0, 0], [pop(360, 520, 0.09, 0.03), 0, -2]));

// ---- the house ------------------------------------------------------------------------------------------------------
const H = 'house/';
S(H + 'roomEnter', 'a room is entered', -23, () => room(lay([get('rpg/doorOpen_2'), 0, 0], [plu([[76, 0.1], [79, 0.18]], 0.14), 0, -5])));
S(H + 'roomLocked', 'a locked room is tapped', -21, () => lay([get('oga/lever-1'), 0, 0], [get('oga/lever-2'), 0.11, -1], [mar([[55, 0.02]], 0.08), 0, -4]));
S(H + 'step', "a creature's footstep", -33, (i) => pit(lp(get('imp/footstep_carpet_00' + i), 5000), 1.35), { n: 4, voices: 2 });
S(H + 'eat', 'a creature eats in the kitchen', -26, (i) => cut(lp(get('oga/eat-' + [1, 5, 4][i]), 7500), [0.1, 0.18, 0][i], [0.58, 0.7, 0.54][i]), { n: 3 });
S(H + 'shower', 'a creature showers', -28, () => loopify(cut(get('oga/water_flow-3'), 0.4, 6.6, 0, 0), 0.5, 1), { loop: true });
S(H + 'brush', 'teeth brushing', -31, () => loopify(lay(...Array.from({ length: 14 }, (_, k) => [cut(hp(get('rpg/cloth' + (1 + (k % 2) * 2)), 1800), 0.05, 0.17, 0.02, 0.04), 0.06 + k * 0.145, k % 2 ? -2 : 0]), [gain(noise(2.13), 0.0005), 0, -30]), 0.1, 1), { loop: true });
S(H + 'yawn', 'a yawn', -25, () => room(say(0.95, line([[0, 350], [0.4, 560], [0.95, 290]]), 'ah', 'oh', swell(0.2, 0.4), { breath: 0.16 })));
S(H + 'snore', 'a nap', -31, () => { const a = pit(cut(get('fs/snore-2'), 0.1, 1.05, 0.1, 0.2), 1.35), b = env(pit(cut(get('oga/breath-3'), 0.2, 1.4, 0.1, 0.3), 1.2), hann); return loopify(mix([[level(a, 0), 0.1, 1], [level(b, -12), 1.05, 1], [new Float32Array(N(2.6)), 0, 1]]), 0.1, 1); }, { loop: true });
S(H + 'pickUp', 'furniture picked up', -21, () => lay([pop(300, 560, 0.1, 0.03), 0, 0], [get('imp/impactWood_light_000'), 0, -5]));
S(H + 'place', 'furniture placed', -18, () => lay([get('imp/impactWood_medium_002'), 0, 0], [thump(150, 70, 0.035), 0, -2]));
S(H + 'rotate', 'furniture turned', -23, () => lay([cut(get('kit/foley-wood-slide'), 0, 0.3), 0, 0], [get('kit/click-rocker-soft'), 0.2, -4]));
S(H + 'remove', 'furniture put away', -20, () => lay([get('kit/appear-poof'), 0, 0], [pop(560, 260, 0.13, 0.04), 0, -3]));
S(H + 'paint', 'wall or floor changed', -22, () => lay([get('kit/writing-highlighter'), 0, 0], [cut(get('oga/squish-3')), 0.02, -6], [plu([[81, 0.2]], 0.12), 0, -5]));
S(H + 'vacOut', 'the robot vacuum leaves its dock', -23, () => lay([get('kit/digital-power-up'), 0, 0], [plu([[76, 0.05], [83, 0.17]], 0.1), 0, -2]));
S(H + 'vacLoop', 'the vacuum running', -36, () => loopify(mix([
  [lp(osc(2.4, (t) => 118 * (1 + 0.004 * Math.sin(6.283 * 0.8 * t)), 'saw'), 700), 0, 0.5], [lp(osc(2.4, 236.6, 'saw'), 1100), 0, 0.15],
  [env(bp(noise(2.4), 1700, 0.9), (t) => 0.85 + 0.15 * Math.sin(6.283 * 13 * t)), 0, 0.3]]), 0.3, 1), { loop: true });
S(H + 'vacDock', 'the vacuum docks', -23, () => lay([get('kit/digital-power-down'), 0, 0], [plu([[83, 0.02], [76, 0.14]], 0.1), 0, -2], [get('kit/click-latch-medium'), 0.3, -4]));
S(H + 'needAlert', 'a creature is hungry, sleepy or dirty', -23, () => room(lay([plu([[79, 0], [76, 0.12]], 0.13), 0, 0], [get('kit/pop-medium-bubble'), 0, -4])));
S(H + 'needFilled', 'a need is filled', -21, () => hall(glk([[79, 0], [83, 0.06], [88, 0.12]], 0.2), 0.14, 0.4));
S(H + 'projector', 'movie night: the projector whirrs up', -30, () => { const d = 1.1; return lay([env(lp(osc(d, glide(28, 95, 0.7), 'saw'), 1600), swell(0.3, 0.3)), 0, 0], [scatter(1, 0.01, () => env(bp(noise(d), 2200, 1), (t, dd) => swell(0.3, 0.3)(t, dd) * (0.5 + 0.5 * Math.sin(6.283 * 22 * t)))), 0, -3]); });
S(H + 'projClick', 'the picture comes on', -27, () => get('kit/click-rocker-firm'));
S(H + 'screenIn', 'the movie goes full screen', -31, () => cut(get('kit/whoosh-medium-soft')));
S(H + 'screenOut', 'and back', -31, () => pit(cut(get('kit/whoosh-medium-soft')), 0.85));
S(H + 'friendPick', 'a friend is picked for the gathering', -22, () => lay([pop(400, 780, 0.1, 0.03), 0, 0], [plu([[81, 0.02]], 0.08), 0, -4]));
S(H + 'friendFull', 'the house is full', -22, () => mar([[60, 0], [55, 0.1]], 0.1, 0.3));
S(H + 'gatherGo', 'the squad is sent out', -18, () => hall(lay([mar([[72, 0], [76, 0.07], [79, 0.14], [84, 0.21]], 0.2, 0.4), 0, 0], [get('kit/whoosh-medium-soft'), 0.1, -7]), 0.14, 0.5));

// ---- the Yard's games: the same 12 for all of them ------------------------------------------------------------------
const Y = 'yard/';
S(Y + 'tap', 'a button', -23, () => lay([pop(560, 760, 0.08, 0.022), 0, 0], [get('kit/click-tap-soft'), 0, -6]));
S(Y + 'pop', 'a game is picked, something pops', -18, (i) => lay([pop([360, 410, 330][i], [780, 860, 700][i], 0.11, 0.035), 0, 0], [get('kit/pop-medium-in'), 0, -4]), { n: 3, voices: 2 });
S(Y + 'boing', 'off the trampoline', -15, (i) => room(lay([cut(pit(get('oga/spring-' + [3, 2, 3][i]), [0.9, 0.95, 1.06][i]), 0, 0.42, 0.002, 0.12), 0, -4], [pop([210, 230, 250][i], [600, 640, 690][i], 0.2, 0.07), 0, 0], [cut(get('oga/squish-4')), 0, -10]), 0.08), { n: 3, voices: 2 });
S(Y + 'thud', 'a landing', -15, (i) => lay([pit(get('imp/footstep_grass_00' + i), 0.85), 0, 0], [get('imp/impactSoft_medium_00' + i), 0, 0], [thump(150, 65, 0.05), 0, 0]), { n: 3, voices: 2 });
S(Y + 'swish', 'a slide, a swing', -22, (i) => pit(get('kit/swish-soft'), [1, 1.12, 0.9][i]), { n: 3, voices: 2 });
S(Y + 'whoosh', 'a fast move', -20, (i) => pit(get('kit/whoosh-medium-medium'), [1, 1.1, 0.92][i]), { n: 3, voices: 2 });
S(Y + 'splash', 'into the pool', -14, (i) => room(lay([V('oga/splash-2', 'oga/splash-5', 'kit/props-splash')(i), 0, 0], [thump(140, 55, 0.06), 0, -4], [cut(get('oga/bubbles-2')), 0.2, -10])), { n: 3, voices: 2 });
S(Y + 'clang', 'metal is hit', -18, (i) => room(lay([get('imp/impactMetal_medium_00' + i), 0, 0], [modal(0.5, [880, 2210, 3530].map((f, k) => ({ f: f * [1, 1.06, 0.95][i], tau: 0.13 / (k + 1), a: 1 / (k + 1) }))), 0, -4]), 0.12), { n: 3, voices: 2 });
S(Y + 'score', 'a point', -16, () => hall(lay([glk([[79, 0], [84, 0.07]], 0.24, 0.45), 0, 0], [get('kit/pop-small-in'), 0, -6]), 0.1, 0.4), { voices: 2 });
S(Y + 'miss', 'a miss', -19, () => lay([mar([[55, 0], [50, 0.1]], 0.1, 0.25), 0, 0], [pop(300, 150, 0.14, 0.05), 0, -4]));
S(Y + 'tick', 'the timer', -24, () => lay([cut(get('oga/clock_tick-2'), 0, 0.12, 0.001, 0.05), 0, 0], [mar([[84, 0]], 0.03), 0, -4]));
S(Y + 'win', 'a game won', -13, () => hall(lay([glk([[72, 0], [76, 0.09], [79, 0.18], [84, 0.28], [88, 0.4, 1.1]], 0.3, 0.5), 0, 0], [mar([[60, 0.28], [67, 0.28], [72, 0.4]], 0.25), 0, -5], [glints(9, 0.5), 0.34, -10]), 0.16, 0.6));

// ---- ambience (amb/): quiet loops, 20-28 s, OGG ---------------------------------------------------------------------
const A = 'amb/', amb = { loop: true, ogg: true };
/** A bed of `d` seconds: a recording joined to itself with long crossfades when it's shorter. */
function bed(a, d, x = 1.5) {
  let o = a;
  while (o.length < N(d)) { const n = N(x), r = new Float32Array(o.length + a.length - n); r.set(o); for (let i = 0; i < n; i++) { const k = i / n, p = o.length - n + i; r[p] = o[p] * Math.cos((k * Math.PI) / 2) + a[i] * Math.sin((k * Math.PI) / 2); } r.set(a.subarray(n), o.length); o = r; }
  return o.slice(0, N(d));
}
const ambient = (d, ...l) => loopify(mix(l.map(([a, t = 0, g = 0]) => [level(a, g), t, 1]), d + 2).slice(0, N(d + 2)), 2, 1);
S(A + 'park', 'the Park games (birds, a breeze)', -38, () => ambient(26, [bed(get('mav/Soundscape/Bed/Bed-Forest-Birds-Wind'), 28), 0, 0]), amb);
S(A + 'yard', 'the Yard (a garden)', -38, () => ambient(24, [bed(lp(get('oga/wind-4'), 1200), 26), 0, -6], [cut(get('oga/bird-5'), 0, 9, 0.1, 0.3), 2, 0], [cut(get('oga/bird-3'), 0, 9, 0.1, 0.3), 9, -3], [cut(get('oga/bird-2'), 0, 5, 0.1, 0.5), 15.5, -4]), amb);
S(A + 'kitchen', 'the kitchen (a fridge humming, a clock)', -42, () => ambient(18, [bed(lp(get('fs/fridge-2'), 900), 20), 0, 0], ...Array.from({ length: 6 }, (_, k) => [lp(cut(get('oga/clock_tick-2'), 0, 3, 0.01, 0.05), 3500), k * 3, 2])), amb);
S(A + 'bathroom', 'the bathroom (drips)', -40, () => ambient(20, [bed(lp(get('mav/Soundscape/Bed/Bed-Room-Tone'), 900), 22), 0, -10], [hall(bed(get('mav/Soundscape/Details/Detail-Drip'), 22), 0.3, 0.1), 0, 0]), amb);
S(A + 'bedroom', 'the bedroom at night (crickets far off, a clock)', -42, () => ambient(24, [bed(lp(get('mav/Soundscape/Bed/Bed-Crickets-Night'), 5200), 26), 0, 0], ...Array.from({ length: 8 }, (_, k) => [lp(cut(get('oga/clock_tick-1'), 0, 3, 0.01, 0.05), 2500), k * 3, 1])), amb);
S(A + 'beach', 'the beach (waves, gulls)', -36, () => ambient(24, ...[[1, 0], [4, 4.6], [3, 8.8], [1, 12.2], [2, 16.4], [4, 19.6], [1, 23.4]].map(([k, t]) => [env(pit(cut(lp(get('oga/ocean_wave-' + k), 6000), 0, 9, 0.4, 0.8), 0.7), hann), t, 0]), [bed(lp(pink(5), 700), 26), 0, -11], [lp(get('oga/seagull-1'), 4500), 6, -13], [lp(get('oga/seagull-3'), 4500), 17, -15]), amb);
S(A + 'club', "the club's lobby (people talking)", -40, () => ambient(20, [bed(lp(get('oga/crowd-1'), 2200), 22), 0, 0]), amb);
S(A + 'house', 'the house (a quiet room, birds outside)', -44, () => ambient(22, [bed(lp(get('mav/Soundscape/Bed/Bed-Room-Tone'), 1200), 24), 0, -4], [lp(cut(get('oga/bird-5'), 0, 9, 0.1, 0.3), 2600), 3, 0], [lp(cut(get('oga/bird-3'), 0, 9, 0.1, 0.3), 2600), 13, -2]), amb);

// ---------------------------------------------------------------------------------------------------------------------
// the .meta (Unity's: its guid from the path, its settings from Audio/Editor/AudioImport.cs)
const meta = (rel) => `fileFormatVersion: 2
guid: ${createHash('md5').update('made-sound:' + rel).digest('hex')}
AudioImporter:
  externalObjects: {}
  serializedVersion: 8
  defaultSettings:
    serializedVersion: 2
    loadType: ${rel.startsWith('amb/') ? 1 : 0}
    sampleRateSetting: 0
    sampleRateOverride: 44100
    compressionFormat: 1
    quality: ${rel.startsWith('amb/') ? 0.4 : 0.7}
    conversionMode: 0
    preloadAudioData: 0
  platformSettingOverrides: {}
  forceToMono: 0
  normalize: 1
  loadInBackground: 1
  ambisonic: 0
  3D: 1
  userData: 
  assetBundleName: 
  assetBundleVariant: 
`;
const dirMeta = (rel) => `fileFormatVersion: 2
guid: ${createHash('md5').update('made-sound-dir:' + rel).digest('hex')}
folderAsset: yes
DefaultImporter:
  externalObjects: {}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
`;
const names = (s) => (s.n > 1 ? Array.from({ length: s.n }, (_, i) => `${s.file}_${i + 1}`) : [s.file]);
const args = process.argv.slice(2), only = args.find((a) => !a.startsWith('--')), part = args.find((a) => a.startsWith('--part='))?.slice(7).split('/').map(Number);
const list = args.includes('--tables') ? [] : sounds.filter((s, i) => (!only || s.file.includes(only)) && (!part || i % part[1] === part[0] - 1));
const credits = fs.existsSync(CREDITS) ? JSON.parse(fs.readFileSync(CREDITS, 'utf8')) : {};
const mine = {};
for (const s of list) {
  const from = new Set(); let line1 = '';
  names(s).forEach((nm, i) => {
    seed(parseInt(createHash('md5').update(nm).digest('hex').slice(0, 7), 16));
    let a = s.make(i);
    used().forEach((u) => from.add(u));
    a = s.loop ? limit(level(a, s.lv)) : done(a, s.lv);
    let pk = 0, bad = 0; for (const v of a) { if (!Number.isFinite(v)) bad++; pk = Math.max(pk, Math.abs(v)); }
    const ogg = s.ogg || a.length > SR, to = path.join(OUT, nm + (ogg ? '.ogg' : '.wav')), other = path.join(OUT, nm + (ogg ? '.wav' : '.ogg'));
    for (const f of [other, other + '.meta']) fs.rmSync(f, { force: true });
    for (let d = path.dirname(to); d !== OUT; d = path.dirname(d)) { fs.mkdirSync(d, { recursive: true }); if (!fs.existsSync(d + '.meta')) fs.writeFileSync(d + '.meta', dirMeta(path.relative(OUT, d))); }
    if (ogg) { const t = to + '.tmp.wav'; fs.writeFileSync(t, wav(a)); execFileSync('ffmpeg', ['-v', 'error', '-y', '-i', t, '-c:a', 'libvorbis', '-q:a', s.ogg ? '4' : '7', '-map_metadata', '-1', to]); fs.rmSync(t); }
    else fs.writeFileSync(to, wav(a));
    if (!fs.existsSync(to + '.meta')) fs.writeFileSync(to + '.meta', meta(nm));
    line1 += ` ${(a.length / SR).toFixed(2)}s/${(20 * Math.log10(pk)).toFixed(0)}${bad ? ' NaN!' : ''}${pk > 0.93 ? ' CLIPS' : ''}`;
  });
  mine[s.file] = { what: s.what, from: [...from].map((u) => `${u}: ${who(u)}`) };
  console.log(s.file.padEnd(28) + line1);
}
if (part) fs.writeFileSync(CREDITS + '.part' + part[0], JSON.stringify(mine));
else {
  for (const f of fs.readdirSync(path.dirname(CREDITS)).filter((f) => f.startsWith('game-sounds.json.part'))) { const p = path.join(path.dirname(CREDITS), f); Object.assign(mine, JSON.parse(fs.readFileSync(p, 'utf8'))); fs.rmSync(p); }
  Object.assign(credits, mine);
  fs.writeFileSync(CREDITS, JSON.stringify(Object.fromEntries(sounds.map((s) => [s.file, credits[s.file] ?? { what: s.what, from: [] }])), null, 1) + '\n');
  fs.writeFileSync(TABLE, `// Generated by tools/sound-gen/game.mjs. Don't edit by hand: change its recipes and run it again.
// The sounds made for the parts of the game that had none of their own, by name ("bath/splash"): Snd.Play knows them as
// it knows the app's effects (SoundFiles.g.cs). One with N > 1 has that many takes (splash_1, splash_2 ...): each play
// takes another at random.
using System.Collections.Generic;

namespace SquishSquad.Audio
{
    public readonly struct MadeFile
    {
        /// <summary>The takes, and how many may sound at once.</summary>
        public readonly int N, Voices;
        public MadeFile(int n, int voices) { N = n; Voices = voices; }
        /// <summary>Take i's file, as SoundFiles.ResourcePath wants it.</summary>
        public string File(string name, int i) => N > 1 ? name + "_" + (i + 1) + ".wav" : name + ".wav";
    }

    public static class MadeFiles
    {
        /// <summary>The names in a folder ("bath/").</summary>
        public static List<string> In(string folder)
        {
            var l = new List<string>();
            foreach (var k in All.Keys) if (k.StartsWith(folder, System.StringComparison.Ordinal)) l.Add(k);
            return l;
        }

        /// <summary>name -> its files (${sounds.length} sounds, ${sounds.reduce((n, s) => n + s.n, 0)} files).</summary>
        public static readonly IReadOnlyDictionary<string, MadeFile> All = new Dictionary<string, MadeFile>
        {
${sounds.map((s) => `            { "${s.file}", new MadeFile(${s.n}, ${s.voices}) },`).join('\n')}
        };
    }
}
`);
}
