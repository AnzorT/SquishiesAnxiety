// Renders the game's sound effects from code (synth.mjs) into sound-preview/new/, and writes sound-preview/index.html:
// a page to hear each one next to the file the game has now. Nothing in the game is touched.
//   node tools/sound-gen/gen.mjs
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import {
  SR, seed, rnd, rr, pick, midi, line, glide, osc, noise, pink, modal, env, perc, hann, swell, gain, sat, svf, mix, reverb,
  bubble, key, tune, voice, scatter, finish, loopify, wav,
} from './synth.mjs';

const ROOT = path.join(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const OUT = path.join(ROOT, 'sound-preview');
const OLD = path.join(ROOT, 'assets', 'audio');

const sounds = [];
/** file: its path as the game's (under Resources/Audio); what: when it plays; make: the samples. */
const S = (group, file, what, make, opts = {}) => sounds.push({ group, file, what, make, ...opts });

const room = (a, wet = 0.12, tail = 0.35) => reverb(a, { room: 0.45, damp: 0.45, wet, tail });
const hall = (a, wet = 0.22, tail = 0.9) => reverb(a, { room: 0.78, damp: 0.3, wet, tail });
const air = (dur, f, q, e) => env(svf(noise(dur), 'bp', f, q), e);
const thump = (f0, f1, tau, d = 0.012) => env(osc(tau * 6, glide(f0, f1, tau * 2)), perc(0.002, tau));
const click = (f = 3000, tau = 0.003) => env(svf(noise(0.02), 'bp', f, 1.5), perc(0.0004, tau));

// =====================================================================================================================
// 1. Shared UI and rewards
// =====================================================================================================================
const UI = 'Shared UI and rewards';
S(UI, 'bubble_tap.wav', 'any button tap', () => finish(mix([[bubble(560, 0.022, 0.7), 0, 1], [bubble(1120, 0.012, 0.5), 0, 0.25], [click(2400, 0.002), 0, 0.18]]), { peak: 0.6 }));
S(UI, 'sfx/blip.wav', 'small tap, a light touch', () => finish(mix([[bubble(940, 0.014, 0.4), 0, 1], [click(3600, 0.0015), 0, 0.12]]), { peak: 0.5 }));
S(UI, 'sfx/tick.wav', 'a counter or list ticking', () => finish(mix([[modal(0.06, [{ f: 1750, tau: 0.007, a: 1 }, { f: 2900, tau: 0.004, a: 0.5 }, { f: 4300, tau: 0.003, a: 0.3 }]), 0, 1], [click(5000, 0.0012), 0, 0.3]]), { peak: 0.45 }));
S(UI, 'sfx/popOpen.wav', 'pop-up or sheet opens', () => finish(room(mix([
  [env(osc(0.16, glide(300, 760, 0.1)), perc(0.004, 0.045)), 0, 1], [env(osc(0.16, glide(600, 1520, 0.1)), perc(0.004, 0.03)), 0, 0.22],
  [air(0.2, line([[0, 700], [0.2, 3200]]), 1.2, hann), 0, 0.22], [key(midi(84), { tau: 0.12, kind: 'plush' }), 0.07, 0.3]])), { peak: 0.65 }));
S(UI, 'sfx/popClose.wav', 'pop-up closes', () => finish(room(mix([
  [env(osc(0.16, glide(680, 270, 0.1)), perc(0.003, 0.04)), 0, 1], [air(0.16, line([[0, 2800], [0.16, 600]]), 1.2, hann), 0, 0.2]]), 0.08), { peak: 0.55 }));
S(UI, 'sfx/swoosh.wav', 'page or card slides', () => finish(room(air(0.3, line([[0, 500], [0.14, 2600], [0.3, 900]]), 1.6, hann), 0.1), { peak: 0.5 }));
S(UI, 'sfx/whoosh.wav', 'screen transition', () => finish(room(mix([
  [air(0.5, line([[0, 260], [0.26, 1500], [0.5, 380]]), 1.1, hann), 0, 1], [air(0.5, line([[0, 900], [0.26, 4200], [0.5, 1200]]), 2.2, hann), 0, 0.3]]), 0.14, 0.4), { peak: 0.55 }));
S(UI, 'sfx/swipe.wav', 'swipe between pages', () => finish(air(0.17, line([[0, 1300], [0.17, 5200]]), 2, (t, d) => hann(t, d) * (0.4 + 0.6 * t / d)), { peak: 0.42 }));
S(UI, 'sfx/bonk.wav', 'blocked, "can\'t do that"', () => finish(room(mix([
  [modal(0.4, [{ f: 232, tau: 0.075, a: 1 }, { f: 588, tau: 0.04, a: 0.45 }, { f: 1130, tau: 0.02, a: 0.2 }], t => 1 - 0.12 * Math.min(1, t / 0.08)), 0, 1],
  [thump(150, 80, 0.03), 0, 0.5], [click(1400, 0.004), 0, 0.3]]), 0.1), { peak: 0.7 }));
S(UI, 'sfx/fail.wav', 'lose, out of tries', () => finish(hall(mix([
  [tune([[67, 0], [63, 0.17], [58, 0.36, 1.1]], { tau: 0.22, bright: 0.25, kind: 'marimba' }), 0, 1],
  [env(osc(0.5, glide(196, 147, 0.45), 'tri'), swell(0.03, 0.3)), 0.36, 0.2]]), 0.18, 0.6), { peak: 0.7 }));
S(UI, 'sfx/win.ogg', 'generic win', () => finish(hall(mix([
  [tune([[72, 0], [76, 0.09], [79, 0.18], [84, 0.29, 1.1]], { tau: 0.32, bright: 0.5 }), 0, 1],
  [tune([[60, 0.29, 0.5], [64, 0.29, 0.4], [67, 0.29, 0.4]], { tau: 0.5, kind: 'plush' }), 0, 0.6],
  [scatter(9, 0.5, () => key(midi(pick([91, 96, 98, 100, 103])), { tau: 0.09, bright: 0.3 }), { gainLo: 0.1, gainHi: 0.25 }), 0.35, 1]])), { peak: 0.75 }));
S(UI, 'sfx/ready.ogg', 'something is ready to collect', () => finish(hall(tune([[79, 0], [86, 0.13, 1.1]], { tau: 0.3, bright: 0.45 }), 0.2, 0.7), { peak: 0.6 }));
S(UI, 'sfx/boost.ogg', 'boost turned on', () => finish(hall(mix([
  [air(0.55, glide(400, 5000, 0.55), 2.5, (t, d) => Math.pow(t / d, 1.5) * Math.min(1, (d - t) / 0.03)), 0, 0.5],
  [env(osc(0.55, glide(220, 880, 0.5), 'tri'), (t, d) => (t / d) * Math.min(1, (d - t) / 0.04)), 0, 0.5],
  [tune([[72, 0.1, 0.5], [76, 0.2, 0.6], [79, 0.3, 0.7], [84, 0.4, 0.8], [88, 0.52, 1]], { tau: 0.2, bright: 0.6 }), 0, 0.8]])), { peak: 0.72 }));
const coin = (f = 1319, g = 1) => mix([
  [modal(0.6, [{ f, tau: 0.16, a: 1 }, { f: f * 1.506, tau: 0.2, a: 0.8 }, { f: f * 2.71, tau: 0.09, a: 0.35 }, { f: f * 4.1, tau: 0.05, a: 0.2 }, { f: f * 5.9, tau: 0.03, a: 0.1 }]), 0, g],
  [click(6500, 0.002), 0, 0.25 * g]]);
S(UI, 'sfx/spend.wav', 'coins or gems spent', () => finish(room(mix([
  [coin(1480), 0, 0.8], [coin(1108), 0.08, 0.9], [coin(880), 0.17, 0.7], [thump(170, 90, 0.035), 0.24, 0.9], [click(1200, 0.006), 0.24, 0.4]]), 0.1), { peak: 0.62 }));
S(UI, 'sfx/sparkle.ogg', 'gems land, something shiny appears', () => finish(hall(scatter(14, 0.6, (i, u) => key(midi(pick([88, 91, 93, 96, 98, 100, 103, 105])), { tau: 0.11, bright: 0.35 }), { gainLo: 0.3 }), 0.28, 0.9), { peak: 0.6 }));
S(UI, 'sfx/unlock.ogg', 'something unlocks', () => finish(hall(mix([
  [click(2600, 0.004), 0, 0.8], [modal(0.2, [{ f: 820, tau: 0.03, a: 1 }, { f: 1930, tau: 0.02, a: 0.6 }, { f: 3400, tau: 0.012, a: 0.3 }]), 0, 0.5],
  [thump(190, 110, 0.03), 0.07, 0.7], [click(1700, 0.005), 0.07, 0.6],
  [tune([[72, 0.2], [79, 0.3], [84, 0.4, 1.1]], { tau: 0.34, bright: 0.5 }), 0, 0.9]])), { peak: 0.72 }));
S(UI, 'sfx/achievement.ogg', 'achievement earned', () => finish(hall(mix([
  [tune([[67, 0, 0.8], [72, 0.11, 0.9], [76, 0.22], [79, 0.33], [84, 0.5, 1.2]], { tau: 0.36, bright: 0.55 }), 0, 1],
  [tune([[60, 0.5, 0.6], [64, 0.5, 0.5], [67, 0.5, 0.5], [72, 0.5, 0.4]], { tau: 0.7, kind: 'plush' }), 0, 0.7],
  [env(osc(0.9, midi(48), 'tri'), swell(0.02, 0.6)), 0.5, 0.18],
  [scatter(14, 0.8, () => key(midi(pick([91, 96, 98, 100, 103, 108])), { tau: 0.1, bright: 0.3 }), { gainLo: 0.08, gainHi: 0.22 }), 0.55, 1]]), 0.25, 1.1), { peak: 0.78 }));
S(UI, 'sfx/adStart.ogg', 'rewarded ad starts', () => finish(room(mix([[air(0.3, glide(500, 2400, 0.3), 1.5, hann), 0, 0.5], [tune([[72, 0.05], [76, 0.16]], { tau: 0.16, kind: 'plush' }), 0, 1]]), 0.12), { peak: 0.5 }));
S(UI, 'sfx/adDone.ogg', 'rewarded ad reward given', () => finish(hall(mix([[tune([[76, 0], [79, 0.1], [84, 0.2, 1.1]], { tau: 0.28, bright: 0.5 }), 0, 1], [coin(1568), 0.3, 0.5], [coin(1976), 0.38, 0.45]]), 0.2, 0.7), { peak: 0.7 }));
S(UI, 'sfx/holdLoop.wav', 'press-and-hold button charging', () => loopify(mix([
  [env(osc(1.2, 196, 'tri'), t => 0.8 + 0.2 * Math.sin(Math.PI * 2 * 5 * t)), 0, 0.6], [osc(1.2, 392), 0, 0.15],
  [svf(noise(1.2), 'bp', t => 1500 + 500 * Math.sin(Math.PI * 2 * 2.5 * t), 2.5), 0, 0.12]]), 0.2, 0.35), { loop: true });
S(UI, 'sfx/holdStep.wav', 'each step while holding', () => finish(mix([[key(midi(76), { tau: 0.05, kind: 'plush' }), 0, 1], [click(3000, 0.002), 0, 0.15]]), { peak: 0.45 }));
S(UI, 'sfx/boxBell.wav', 'a bell ding (reward box, lift arriving)', () => finish(hall(key(midi(81), { tau: 0.5, kind: 'bell' }), 0.2, 0.8), { peak: 0.62 }));
S(UI, 'sfx/boxOpen.wav', 'reward box opens', () => finish(hall(mix([
  [click(1800, 0.005), 0, 0.7], [modal(0.2, [{ f: 410, tau: 0.04, a: 1 }, { f: 980, tau: 0.025, a: 0.5 }]), 0, 0.7],
  [air(0.35, glide(400, 3000, 0.35), 1.4, hann), 0.04, 0.5],
  [tune([[76, 0.16], [81, 0.24], [88, 0.32, 1.1]], { tau: 0.25, bright: 0.45 }), 0, 0.8]]), 0.2, 0.7), { peak: 0.7 }));
S(UI, 'sfx/boxThump.wav', 'a box lands', () => finish(room(mix([
  [thump(120, 52, 0.07), 0, 1], [env(svf(noise(0.2), 'lp', 420), perc(0.002, 0.04)), 0, 0.7],
  [modal(0.2, [{ f: 310, tau: 0.04, a: 1 }, { f: 760, tau: 0.025, a: 0.4 }]), 0, 0.35]]), 0.12), { peak: 0.75 }));
S(UI, 'sfx/back.wav', 'back button', () => finish(mix([[env(osc(0.1, glide(620, 380, 0.07)), perc(0.002, 0.025)), 0, 1], [click(2000, 0.002), 0, 0.15]]), { peak: 0.5 }), { isNew: true });
S(UI, 'sfx/tab.wav', 'tab switched', () => finish(mix([[key(midi(79), { tau: 0.06, kind: 'plush' }), 0, 1], [click(3200, 0.002), 0, 0.2]]), { peak: 0.45 }), { isNew: true });
S(UI, 'sfx/toggleOn.wav', 'a switch turned on', () => finish(mix([[click(2400, 0.003), 0, 0.5], [key(midi(76), { tau: 0.05, kind: 'plush' }), 0, 0.8], [key(midi(83), { tau: 0.08, kind: 'plush' }), 0.06, 1]]), { peak: 0.5 }), { isNew: true });
S(UI, 'sfx/toggleOff.wav', 'a switch turned off', () => finish(mix([[click(2000, 0.003), 0, 0.5], [key(midi(79), { tau: 0.05, kind: 'plush' }), 0, 0.8], [key(midi(72), { tau: 0.08, kind: 'plush' }), 0.06, 1]]), { peak: 0.48 }), { isNew: true });
const gem = (f = 2480) => mix([[modal(0.9, [{ f, tau: 0.22, a: 1 }, { f: f * 1.47, tau: 0.3, a: 0.6 }, { f: f * 2.09, tau: 0.16, a: 0.4 }, { f: f * 2.93, tau: 0.09, a: 0.25 }]), 0, 1], [click(8000, 0.0015), 0, 0.2]]);
S(UI, 'sfx/gem.wav', 'one gem lands', () => finish(hall(gem(), 0.2, 0.6), { peak: 0.5 }), { isNew: true });
S(UI, 'sfx/purchase.wav', 'a purchase goes through', () => finish(hall(mix([
  [click(1500, 0.006), 0, 0.7], [thump(200, 120, 0.025), 0, 0.5],
  [key(midi(88), { tau: 0.4, kind: 'bell' }), 0.07, 0.8], [coin(1760), 0.2, 0.5], [coin(2093), 0.27, 0.45]]), 0.2, 0.7), { peak: 0.68 }), { isNew: true });
S(UI, 'sfx/claim.wav', 'a reward is claimed', () => finish(hall(mix([
  [tune([[72, 0], [76, 0.05], [79, 0.1], [84, 0.15], [88, 0.2, 1.1]], { tau: 0.22, bright: 0.5 }), 0, 1],
  [scatter(8, 0.4, () => key(midi(pick([96, 98, 100, 103])), { tau: 0.09, bright: 0.3 }), { gainLo: 0.1, gainHi: 0.22 }), 0.25, 1]]), 0.22, 0.8), { peak: 0.7 }), { isNew: true });

// =====================================================================================================================
// 2. A sample of the hard ones (real-world sounds)
// =====================================================================================================================
const HARD = 'Hard ones: a sample';
/** One squeeze of something wet and soft: stuttering band-passed noise sweeping up or down, with bubbles. */
function squelch(dur, up) {
  const a = rr(320, 620), b = rr(1000, 2100), rate = rr(22, 46), ph = rnd() * 6.28;
  const body = env(svf(noise(dur), 'bp', up ? glide(a, b, dur) : glide(b, a, dur), 3.2), (t, d) => hann(t, d) * (0.5 + 0.5 * Math.sin(6.283 * rate * t * (1 + 0.6 * t / d) + ph)) ** 2);
  const low = env(svf(noise(dur), 'lp', 260), hann);
  const pops = scatter(Math.round(rr(3, 8)), dur * 0.85, () => bubble(rr(450, 2300), rr(0.005, 0.014), 0.8), { gainLo: 0.2, gainHi: 0.6 });
  return mix([[body, 0, 1], [low, 0, 0.5], [pops, 0.01, 0.5]]);
}
S(HARD, 'slime.wav', 'the squish loop while a creature is pressed', () => {
  const parts = []; let t = 0, up = true;
  while (t < 8.2) { const d = rr(0.16, 0.38); parts.push([squelch(d, up), t, rr(0.6, 1)]); t += d * rr(0.75, 1.1); up = !up; }
  return loopify(sat(svf(mix(parts, 8.5).slice(0, Math.round(8.5 * SR)), 'lp', 6500), 1.6), 0.2, 0.55);
}, { loop: true, old: 'slime.wav' });
S(HARD, 'pop.wav', 'finger lets go of a squish', () => finish(room(mix([
  [env(osc(0.12, glide(250, 1150, 0.028)), perc(0.001, 0.024)), 0, 1], [bubble(980, 0.012, 0.6), 0.004, 0.4],
  [env(svf(noise(0.03), 'lp', 2400), perc(0.0005, 0.006)), 0, 0.5]]), 0.08, 0.2), { peak: 0.7 }), { old: 'pop.mp3' });
S(HARD, 'bath/splash.wav', 'a creature jumps into the water', () => finish(room(mix([
  [env(svf(noise(0.7), 'lp', line([[0, 3800], [0.5, 700]])), perc(0.006, 0.16)), 0, 1],
  [env(svf(noise(0.5), 'bp', 4200, 0.8), perc(0.02, 0.1)), 0.03, 0.4], [thump(140, 60, 0.05), 0, 0.6],
  [scatter(60, 0.75, () => bubble(rr(380, 3000), rr(0.006, 0.02), 0.9), { decay: 0.8, gainLo: 0.15, gainHi: 0.5 }), 0.04, 0.9]]), 0.16, 0.5), { peak: 0.75 }), { beep: true });
S(HARD, 'bath/squeak.wav', 'sponge squeak', () => {
  const one = (f0, f1, d) => { const w = rr(55, 80); const s = osc(d, t => glide(f0, f1, d)(t) * (1 + 0.04 * Math.sin(6.283 * w * t)), 'saw'); return env(mix([[svf(s, 'bp', glide(f0 * 1.5, f1 * 1.5, d), 6), 0, 1], [svf(s, 'bp', 4100, 5), 0, 0.35]]), hann); };
  return finish(room(mix([[one(1250, 1900, 0.09), 0, 1], [one(1500, 2300, 0.07), 0.11, 0.8]]), 0.08, 0.2), { peak: 0.45 });
}, { beep: true });
S(HARD, 'bath/giggle.wav', 'ticklish giggle', () => finish(room(mix([0, 1, 2, 3, 4].map(i => {
  const f = 620 * (1 + 0.07 * i) * rr(0.97, 1.03), d = 0.075;
  return [env(voice(d, glide(f * 1.25, f, d), [{ f: 420, a: 1 }, { f: 2500, a: 0.7, q: 8 }, { f: 3300, a: 0.35, q: 8 }], { breath: 0.12 }), hann), i * 0.085, 1 - i * 0.1];
})), 0.1, 0.25), { peak: 0.55 }), { beep: true });
S(HARD, 'sleep/meow.wav', 'the cat meows', () => finish(room(env(voice(0.72, line([[0, 500], [0.22, 760], [0.5, 640], [0.72, 430]]), [
  { f: line([[0, 330], [0.2, 880], [0.5, 760], [0.72, 430]]), a: 1, q: 5 },
  { f: line([[0, 2300], [0.25, 1850], [0.72, 950]]), a: 0.75, q: 7 },
  { f: 3200, a: 0.3, q: 8 }], { breath: 0.08, vib: 0.02, vibHz: 5.5 }), swell(0.07, 0.3)), 0.1, 0.3), { peak: 0.6 }), { beep: true });
S(HARD, 'sleep/step.wav', 'a footstep in the hall', () => finish(room(mix([
  [thump(100, 52, 0.045), 0, 1], [env(svf(noise(0.15), 'lp', 520), perc(0.002, 0.028)), 0, 0.8],
  [env(svf(noise(0.1), 'bp', 1900, 1), perc(0.004, 0.02)), 0.005, 0.12]]), 0.2, 0.4), { peak: 0.6 }), { beep: true });
S(HARD, 'sleep/doorOpen.wav', 'the door opens', () => {
  seed(41);
  const d = 0.62, wob = line(Array.from({ length: 14 }, (_, i) => [i * d / 13, rr(62, 150)]));
  const src = osc(d, wob, 'saw');
  const creak = env(mix([[svf(src, 'bp', 640, 9), 0, 1], [svf(src, 'bp', 1450, 10), 0, 0.7], [svf(src, 'bp', 2900, 10), 0, 0.3]]), (t, dd) => swell(0.05, 0.2)(t, dd) * (0.6 + 0.4 * Math.sin(6.283 * 11 * t) ** 2));
  return finish(room(mix([[click(1900, 0.004), 0, 0.8], [thump(160, 90, 0.02), 0, 0.5], [creak, 0.06, 0.6], [air(0.5, glide(300, 900, 0.5), 1, hann), 0.05, 0.15]]), 0.2, 0.5), { peak: 0.6 });
}, { beep: true });
S(HARD, 'club/hockey/cheer.wav', 'the crowd cheers', () => {
  const voices = scatter(26, 0.45, () => { const f = rr(170, 430), d = rr(0.7, 1.3); return env(voice(d, line([[0, f], [d * 0.3, f * rr(1.2, 1.5)], [d, f * 1.1]]), [{ f: rr(650, 850), a: 1, q: 4 }, { f: rr(1100, 1500), a: 0.7, q: 5 }, { f: 2700, a: 0.3, q: 6 }], { breath: 0.1, vib: 0.03 }), swell(0.12, 0.5)); }, { gainLo: 0.4 });
  const claps = scatter(260, 1.5, () => env(svf(noise(0.02), 'bp', rr(1100, 2600), 1.5), perc(0.0005, rr(0.003, 0.007))), { gainLo: 0.2, gainHi: 0.7 });
  const wash = env(svf(pink(1.7), 'bp', 1400, 0.6), swell(0.25, 0.9));
  return finish(hall(mix([[voices, 0, 1], [claps, 0.1, 0.35], [wash, 0, 1.2]]), 0.3, 0.8), { peak: 0.7, fadeOut: 0.3 });
}, { beep: true });
const wood = (g = 1) => mix([
  [thump(118, 60, 0.05), 0, 1], [modal(0.35, [{ f: 330, tau: 0.06, a: 1 }, { f: 805, tau: 0.04, a: 0.6 }, { f: 1460, tau: 0.024, a: 0.35 }, { f: 2350, tau: 0.014, a: 0.2 }]), 0, 0.8],
  [env(svf(noise(0.05), 'bp', 2500, 1), perc(0.0005, 0.006)), 0, 0.6 * g], [env(svf(noise(0.2), 'lp', 900), perc(0.002, 0.03)), 0, 0.5]]);
const chip = () => modal(0.12, [{ f: rr(600, 2600), tau: rr(0.008, 0.02), a: 1 }, { f: rr(2500, 5000), tau: 0.006, a: 0.4 }]);
S(HARD, 'chest/wood_hit.wav', 'a tap on a wooden chest', () => finish(room(wood(), 0.14, 0.35), { peak: 0.75 }), { beep: true });
S(HARD, 'chest/wood_burst.wav', 'a wooden chest bursts open', () => finish(hall(mix([
  [sat(wood(1.6), 2), 0, 1.2], [env(svf(noise(0.5), 'lp', line([[0, 5000], [0.4, 600]])), perc(0.003, 0.09)), 0, 0.9],
  [scatter(22, 0.7, chip, { decay: 1, gainLo: 0.2, gainHi: 0.7 }), 0.03, 0.8],
  [scatter(12, 0.6, () => key(midi(pick([84, 88, 91, 96, 100])), { tau: 0.12, bright: 0.3 }), { gainLo: 0.1, gainHi: 0.25 }), 0.15, 1]]), 0.2, 0.8), { peak: 0.82 }), { beep: true });
const tink = () => modal(0.4, [{ f: rr(2400, 8500), tau: rr(0.015, 0.07), a: 1 }, { f: rr(4000, 11000), tau: rr(0.01, 0.04), a: 0.5 }]);
S(HARD, 'chest/glass_burst.wav', 'the gem jar or a glass chest shatters', () => finish(hall(mix([
  [env(svf(noise(0.4), 'hp', 2600), perc(0.0006, 0.045)), 0, 1], [thump(170, 80, 0.035), 0, 0.6], [gem(2100), 0, 0.5], [gem(3350), 0.005, 0.35],
  [scatter(55, 0.95, tink, { decay: 1.2, gainLo: 0.15, gainHi: 0.6 }), 0.02, 0.9]]), 0.2, 0.8), { peak: 0.78 }), { beep: true });
S(HARD, 'chest/metal_hit.wav', 'a tap on an iron chest', () => finish(hall(mix([
  [modal(1.6, [{ f: 310, tau: 0.5, a: 1 }, { f: 845, tau: 0.36, a: 0.8 }, { f: 1620, tau: 0.25, a: 0.55 }, { f: 2580, tau: 0.17, a: 0.4 }, { f: 3890, tau: 0.1, a: 0.25 }, { f: 5300, tau: 0.06, a: 0.15 }]), 0, 0.8],
  [thump(105, 62, 0.04), 0, 1], [click(4500, 0.003), 0, 0.7]]), 0.15, 0.5), { peak: 0.75 }), { beep: true });
S(HARD, 'house/vacLoop.wav', 'the robot vacuum running', () => loopify(mix([
  [svf(osc(2.4, t => 118 * (1 + 0.004 * Math.sin(6.283 * 0.8 * t)), 'saw'), 'lp', 900), 0, 0.5], [svf(osc(2.4, 236.6, 'saw'), 'lp', 1400), 0, 0.2],
  [env(svf(noise(2.4), 'bp', 1900, 0.9), t => 0.85 + 0.15 * Math.sin(6.283 * 13 * t)), 0, 0.35], [svf(noise(2.4), 'hp', 5000), 0, 0.05]]), 0.3, 0.4), { loop: true, isNew: true });

// =====================================================================================================================
// render, check, write the page
// =====================================================================================================================
const exts = ['.wav', '.ogg', '.mp3'];
const oldOf = s => { const base = (s.old ?? s.file).replace(/\.[a-z0-9]+$/, ''); for (const e of exts) if (fs.existsSync(path.join(OLD, base + e))) return base + e; return null; };
const rows = [];
let n = 0;
for (const s of sounds) {
  seed(1000 + n++ * 7919);
  const a = s.make();
  let pk = 0, sq = 0, bad = 0;
  for (const v of a) { if (!Number.isFinite(v)) bad++; pk = Math.max(pk, Math.abs(v)); sq += v * v; }
  const out = s.file.replace(/\.[a-z0-9]+$/, '.wav'), to = path.join(OUT, 'new', out);
  fs.mkdirSync(path.dirname(to), { recursive: true });
  fs.writeFileSync(to, wav(a));
  const old = oldOf(s);
  rows.push({ ...s, out, old, sec: a.length / SR, pk, rms: Math.sqrt(sq / a.length), bad });
  console.log(`${out.padEnd(28)} ${(a.length / SR).toFixed(2)}s  peak ${pk.toFixed(2)}  rms ${(20 * Math.log10(Math.sqrt(sq / a.length) + 1e-9)).toFixed(1)} dB${bad ? '  NaN x' + bad : ''}${pk > 0.99 ? '  CLIPS' : ''}`);
}

// (the sounds are put inside the page itself, so it plays wherever it's opened)
const MIME = { '.wav': 'audio/wav', '.ogg': 'audio/ogg', '.mp3': 'audio/mpeg' };
const uri = f => `data:${MIME[path.extname(f)]};base64,${fs.readFileSync(f).toString('base64')}`;
const esc = t => t.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/"/g, '&quot;');
const groups = [...new Set(rows.map(r => r.group))];
const html = `<!doctype html><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<title>Squish Squad: sounds, old and new</title>
<style>
body{font:15px/1.4 -apple-system,system-ui,sans-serif;margin:0;padding:24px;background:#faf7f2;color:#2a2233}
h1{font-size:22px;margin:0 0 4px}h2{font-size:16px;margin:28px 0 8px}p{margin:0 0 12px;color:#665f70;max-width:70ch}
table{border-collapse:collapse;width:100%;max-width:900px;background:#fff;border-radius:12px;overflow:hidden;box-shadow:0 1px 3px #0001}
td,th{padding:8px 12px;text-align:left;border-bottom:1px solid #f0ebe4;vertical-align:middle}th{font-size:12px;color:#8a8294;font-weight:600}
code{font-size:13px}small{color:#8a8294;display:block}
button{font:inherit;border:0;border-radius:999px;padding:6px 14px;cursor:pointer;min-width:74px}
.o{background:#ece7df;color:#4a4353}.n{background:#7c4dff;color:#fff}.on{outline:3px solid #ffc94a}.none{color:#b0a9b8;font-size:13px}
</style>
<h1>Squish Squad: sounds, old and new</h1>
<p>Each row is one sound. <b>Old</b> plays the file the game has now, <b>New</b> the one made by the code synthesizer. Loops keep playing until you press again. Nothing in the game has been changed.</p>
${groups.map(g => `<h2>${esc(g)}</h2><table><tr><th>File</th><th>Old</th><th>New</th></tr>${rows.filter(r => r.group === g).map(r => `<tr><td><code>${esc(r.file)}</code><small>${esc(r.what)}${r.loop ? ' (loop)' : ''}</small></td><td>${r.old ? `<button class="o" data-src="${uri(path.join(OLD, r.old))}"${r.loop ? ' data-loop' : ''}>Old</button>` : `<span class="none">${r.isNew ? 'none today' : 'beep made in the game'}</span>`}</td><td><button class="n" data-src="${uri(path.join(OUT, 'new', r.out))}"${r.loop ? ' data-loop' : ''}>New</button></td></tr>`).join('')}</table>`).join('')}
<script>
let cur=null,btn=null;
document.addEventListener('click',e=>{const b=e.target.closest('button');if(!b)return;
  const same=b===btn&&cur&&!cur.paused;if(cur){cur.pause();btn.classList.remove('on')}
  if(same&&b.hasAttribute('data-loop')){cur=null;return}
  cur=new Audio(b.dataset.src);cur.loop=b.hasAttribute('data-loop');btn=b;b.classList.add('on');cur.onended=()=>b.classList.remove('on');cur.play()});
</script>`;
fs.writeFileSync(path.join(OUT, 'index.html'), html);
console.log(`\n${rows.length} sounds -> ${path.relative(ROOT, path.join(OUT, 'new'))}, page: sound-preview/index.html`);
