// Dance Machine's song for Unity (unity/Assets/Resources/Audio/club/machine/song.wav): the sketch's own synth
// (prototypes/dance-machine/demo.html stepAudio: kick, snare, hats, the bass, the arpeggio; its master gain and
// compressor) run in Chrome on an OfflineAudioContext, one pass of its 20 bars (sample 0 = the song's time 0, the
// count-in bar first) and the next bar's downbeat kick, to the end of its ring. Mono, 44.1 kHz, 16 bit (Unity encodes it:
// Audio/Editor/AudioImport.cs, club/).
//   node tools/unity/club-machine-test/song.mjs [playwright's node_modules]
import fs from 'node:fs'; import path from 'node:path'; import crypto from 'node:crypto'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const repo = path.resolve(here, '../../..');
const req = createRequire(process.argv[2] ? path.resolve(process.argv[2]) + '/' : (process.env.PW ? path.resolve(process.env.PW) + '/' : import.meta.url));
const { chromium } = req('playwright');
const outDir = path.join(repo, 'unity/Assets/Resources/Audio/club/machine'); fs.mkdirSync(outDir, { recursive: true });
const b = await chromium.launch({ args: ['--allow-file-access-from-files', '--autoplay-policy=no-user-gesture-required'] });
const p = await b.newPage();
await p.goto('file:///' + path.join(repo, 'prototypes/dance-machine/demo.html').replace(/\\/g, '/'));
await p.waitForFunction(() => window.READY, null, { timeout: 60000 });
const SR = 44100, SECONDS = 41.5;
const b64 = await p.evaluate(async ([SR, SECONDS]) => {
  window.FROZEN = true;
  // audioInit's graph on an offline context (the same nodes and numbers)
  AC = new OfflineAudioContext(1, Math.round(SR * SECONDS), SR);
  const comp = AC.createDynamicsCompressor(); master = AC.createGain(); master.gain.value = .6; master.connect(comp); comp.connect(AC.destination);
  nbuf = AC.createBuffer(1, AC.sampleRate * .5, AC.sampleRate); const d = nbuf.getChannelData(0); for (let i = 0; i < d.length; i++) d[i] = Math.random() * 2 - 1;
  // the 20 bars' steps (sched: step st at st * STEP) and the next bar's downbeat
  for (let st = 0; st <= BARS * 8; st++) stepAudio(st, st * STEP);
  const buf = await AC.startRendering(), x = buf.getChannelData(0), o = new Int16Array(x.length);
  for (let i = 0; i < x.length; i++) o[i] = Math.max(-32768, Math.min(32767, Math.round(x[i] * 32767)));
  let s = ''; const u = new Uint8Array(o.buffer); for (let i = 0; i < u.length; i += 0x8000) s += String.fromCharCode.apply(null, u.subarray(i, i + 0x8000));
  return btoa(s);
}, [SR, SECONDS]);
await b.close();
const pcm = Buffer.from(b64, 'base64');
const h = Buffer.alloc(44);
h.write('RIFF', 0); h.writeUInt32LE(36 + pcm.length, 4); h.write('WAVE', 8); h.write('fmt ', 12); h.writeUInt32LE(16, 16); h.writeUInt16LE(1, 20); h.writeUInt16LE(1, 22);
h.writeUInt32LE(SR, 24); h.writeUInt32LE(SR * 2, 28); h.writeUInt16LE(2, 32); h.writeUInt16LE(16, 34); h.write('data', 36); h.writeUInt32LE(pcm.length, 40);
const f = path.join(outDir, 'song.wav');
fs.writeFileSync(f, Buffer.concat([h, pcm]));
if (!fs.existsSync(f + '.meta')) fs.writeFileSync(f + '.meta', 'fileFormatVersion: 2\nguid: ' + crypto.randomBytes(16).toString('hex') + '\n');
// how loud it is (a check that something was rendered)
let peak = 0; for (let i = 0; i < pcm.length; i += 2) peak = Math.max(peak, Math.abs(pcm.readInt16LE(i)));
console.log('song.wav', (pcm.length / 2 / SR).toFixed(2), 's, peak', (peak / 32767).toFixed(3));
