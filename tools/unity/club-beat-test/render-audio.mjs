// Drop the Beat's sounds for Unity (unity/Assets/Resources/Audio/club/beat/*.wav), rendered by the sketch's own synth
// (prototypes/dance-club/src/music.js, unchanged: loaded as text with a line added that hands out its internals) in
// headless Chrome with an OfflineAudioContext, so they are exactly what the sketch plays:
//   1A.wav .. 5B.wav   each clip as the song plays it (its own buses, the build's thinning filter, its swing), from its
//                      first beat to 2 s past its end (the tails ring on under the next clip; Unity overlaps them);
//   boom.wav           the bass slamming back on a drop its partner led into (music.js I.boom on the effects bus);
//   rough.wav          the record stopping before a clash, from 0.33 s before the clip it leads into (music.js rough);
//   end.wav            the crash and kick on the song's last moment.
// Mono, 44.1 kHz, 16 bit. Unity encodes them (Audio/Editor/AudioImport.cs: club/ = Decompress On Load, Vorbis 0.7).
//   node tools/unity/club-beat-test/render-audio.mjs [playwright's node_modules]
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url)), repo = path.resolve(here, '../../..');
const req = createRequire(process.argv[2] ? path.resolve(process.argv[2]) + '/' : import.meta.url);
const { chromium } = req('playwright');
const src = path.join(repo, 'prototypes/dance-club/src'), out = path.join(repo, 'unity/Assets/Resources/Audio/club/beat');
fs.mkdirSync(out, { recursive: true });
const engine = fs.readFileSync(path.join(src, 'engine.js'), 'utf8');
// (the one change: its internals handed out, for the cues that aren't a clip)
const music = fs.readFileSync(path.join(src, 'music.js'), 'utf8').replace(/\n  return S;\n\}\)\(\);\s*$/, '\n  S._I = I; S._rough = rough; S._hp = () => hp; S._DATA = DATA; S._sfx = () => sfx;\n  return S;\n})();\n');
if (!music.includes('S._rough')) throw new Error('music.js changed: the internals line did not go in');
const RATE = 44100, TAIL = 2;

const b = await chromium.launch(); const p = await b.newPage();
async function render(job) {
  await p.setContent('<html><body></body></html>');
  return p.evaluate(async ({ engine, music, job, RATE, TAIL }) => {
    // the synth makes its context on first use: an offline one of the job's length
    let len = 1;
    window.AudioContext = function () { return window.__ctx; };
    eval(engine);
    const T = window.DropBeat.TRACKS;
    if (job.kind === 'clip') { const c = window.DropBeat.plan([window.DropBeat.newSlot(job.i)]).clips[0]; len = c.dur + TAIL; }
    else len = job.kind === 'boom' ? 1.4 : job.kind === 'rough' ? 0.6 : 1.8;
    window.__ctx = new OfflineAudioContext(1, Math.ceil(len * RATE), RATE);
    eval(music);
    const M = window.DropMusic; M.on();
    const A = window.__ctx;
    if (job.kind === 'clip') {
      // music.js tick() for a song of this one clip, t0 = 0 (+ a hair: a ramp's start at exactly 0)
      const c = window.DropBeat.plan([window.DropBeat.newSlot(job.i)]).clips[0], D = M._DATA[c.T.pair], sd = c.spb / 4, steps = c.beats * 4, t0 = 0.0005;
      for (let step = 0; step < steps; step++) {
        const t = t0 + step * sd + (D.swing && step % 2 ? D.swing * sd : 0);
        if (step === 0) M._hp().frequency.setValueAtTime(20, t);
        c.T.synth(c, step, t, sd, true);
      }
      // (the next clip's first step opens the filter again)
      M._hp().frequency.setValueAtTime(20, t0 + c.dur);
    } else if (job.kind === 'boom') M._I.boom(0.0005, 0.5);
    else if (job.kind === 'rough') M._rough(0.33);
    else { M._I.crash(0.0005, 0.3, M._sfx()); M._I.kick(0.0005, 0.9, M._sfx()); }
    const buf = await A.startRendering(), d = buf.getChannelData(0);
    // 16-bit WAV
    const n = d.length, bytes = new Uint8Array(44 + n * 2), v = new DataView(bytes.buffer);
    const W = (o, s) => { for (let i = 0; i < s.length; i++) bytes[o + i] = s.charCodeAt(i); };
    W(0, 'RIFF'); v.setUint32(4, 36 + n * 2, true); W(8, 'WAVE'); W(12, 'fmt '); v.setUint32(16, 16, true); v.setUint16(20, 1, true); v.setUint16(22, 1, true);
    v.setUint32(24, RATE, true); v.setUint32(28, RATE * 2, true); v.setUint16(32, 2, true); v.setUint16(34, 16, true); W(36, 'data'); v.setUint32(40, n * 2, true);
    let peak = 0;
    for (let i = 0; i < n; i++) { const s = Math.max(-1, Math.min(1, d[i])); peak = Math.max(peak, Math.abs(s)); v.setInt16(44 + i * 2, Math.round(s * 32767), true); }
    let s = ''; for (let i = 0; i < bytes.length; i += 32768) s += String.fromCharCode.apply(null, bytes.subarray(i, i + 32768));
    return { b64: btoa(s), secs: n / RATE, peak };
  }, { engine, music, job, RATE, TAIL });
}
const jobs = [];
for (let i = 0; i < 10; i++) jobs.push({ kind: 'clip', i, name: (Math.floor(i / 2) + 1) + (i % 2 ? 'B' : 'A') });
jobs.push({ kind: 'boom', name: 'boom' }, { kind: 'rough', name: 'rough' }, { kind: 'end', name: 'end' });
for (const j of jobs) {
  const r = await render(j);
  fs.writeFileSync(path.join(out, j.name + '.wav'), Buffer.from(r.b64, 'base64'));
  console.log(j.name + '.wav', r.secs.toFixed(2) + ' s', 'peak ' + r.peak.toFixed(3));
}
await b.close();
