// Dance Machine's arrows from a song file (analyze.mjs does the listening): the chart JSON the game will load, next to
// the song or where -o says. MP3, OGG, M4A, FLAC... through ffmpeg when it's installed; without it, through Chromium
// (Playwright's, as the other tools: its node_modules as --pw or PW); WAV needs neither.
//   node tools/dance-charts/make.mjs <song> [-o chart.json] [--title "Song Title"] [--density 1.3] [--pw <playwright's node_modules>]
//   (--density: how many arrows, 1 as tuned, 0.5 half, 2 twice as many as far as the song has sounds for them; the
//   preview's "How many arrows")
//   node tools/dance-charts/make.mjs songs/*.mp3            one chart each (<song>.chart.json)
import fs from 'node:fs'; import path from 'node:path'; import { spawnSync } from 'node:child_process'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
import { makeChart, toMono, chartText, LANES } from './analyze.mjs';

/** 16/24/32-bit PCM or 32-bit float WAV: its channels (Float32Arrays) and rate. */
export function readWav(buf) {
  if (buf.toString('ascii', 0, 4) !== 'RIFF' || buf.toString('ascii', 8, 12) !== 'WAVE') throw new Error('not a WAV file');
  let p = 12, fmt = null, data = null;
  while (p + 8 <= buf.length) {
    const id = buf.toString('ascii', p, p + 4), size = buf.readUInt32LE(p + 4);
    if (id === 'fmt ') fmt = { tag: buf.readUInt16LE(p + 8), ch: buf.readUInt16LE(p + 10), rate: buf.readUInt32LE(p + 12), bits: buf.readUInt16LE(p + 22) };
    if (id === 'data') data = buf.subarray(p + 8, Math.min(buf.length, p + 8 + size));
    p += 8 + size + (size & 1);
  }
  if (!fmt || !data) throw new Error('a WAV file without fmt or data');
  const tag = fmt.tag === 0xfffe ? (fmt.bits === 32 && data.length % 4 === 0 ? 3 : 1) : fmt.tag;
  const bps = fmt.bits / 8, n = Math.floor(data.length / (bps * fmt.ch));
  const chs = Array.from({ length: fmt.ch }, () => new Float32Array(n));
  for (let i = 0; i < n; i++)
    for (let c = 0; c < fmt.ch; c++) {
      const o = (i * fmt.ch + c) * bps;
      chs[c][i] = tag === 3 ? data.readFloatLE(o) : bps === 2 ? data.readInt16LE(o) / 32768 : bps === 3 ? data.readIntLE(o, 3) / 8388608 : bps === 4 ? data.readInt32LE(o) / 2147483648 : (data[o] - 128) / 128;
    }
  return { channels: chs, rate: fmt.rate };
}

function hasFfmpeg() { const r = spawnSync('ffmpeg', ['-version'], { stdio: 'ignore' }); return r.status === 0; }

/** Any song file to mono samples at 44.1 kHz (as the preview decodes it: the same samples, the same arrows). */
export async function decode(file, pw) {
  if (/\.wav$/i.test(file)) { const w = readWav(fs.readFileSync(file)); return { samples: toMono(w.channels), rate: w.rate, via: 'wav' }; }
  if (hasFfmpeg()) {
    const r = spawnSync('ffmpeg', ['-v', 'error', '-i', file, '-f', 'f32le', '-ac', '2', '-ar', '44100', '-'], { maxBuffer: 1 << 30 });
    if (r.status !== 0) throw new Error('ffmpeg could not read ' + file + ': ' + r.stderr.toString());
    const all = new Float32Array(r.stdout.buffer, r.stdout.byteOffset, r.stdout.length / 4), n = all.length / 2;
    const l = new Float32Array(n), rr = new Float32Array(n);
    for (let i = 0; i < n; i++) { l[i] = all[2 * i]; rr[i] = all[2 * i + 1]; }
    return { samples: toMono([l, rr]), rate: 44100, via: 'ffmpeg' };
  }
  const req = createRequire(pw ? path.resolve(pw) + '/' : import.meta.url);
  let chromium; try { ({ chromium } = req('playwright')); } catch { throw new Error('reading ' + path.extname(file) + ' needs ffmpeg, or Playwright (--pw <its node_modules>)'); }
  const b = await chromium.launch();
  try {
    const p = await b.newPage();
    const b64 = fs.readFileSync(file).toString('base64');
    const out = await p.evaluate(async (b64) => {
      const bin = atob(b64), u = new Uint8Array(bin.length); for (let i = 0; i < bin.length; i++) u[i] = bin.charCodeAt(i);
      const ab = await new OfflineAudioContext(2, 1, 44100).decodeAudioData(u.buffer);
      const n = ab.length, m = new Float32Array(n);
      for (let c = 0; c < ab.numberOfChannels; c++) { const d = ab.getChannelData(c); for (let i = 0; i < n; i++) m[i] += d[i] / ab.numberOfChannels; }
      let s = ''; const bytes = new Uint8Array(m.buffer); for (let i = 0; i < bytes.length; i += 0x8000) s += String.fromCharCode.apply(null, bytes.subarray(i, i + 0x8000));
      return btoa(s);
    }, b64);
    const buf = Buffer.from(out, 'base64');
    return { samples: new Float32Array(buf.buffer, buf.byteOffset, buf.length / 4), rate: 44100, via: 'chromium' };
  } finally { await b.close(); }
}

async function main() {
  const a = process.argv.slice(2), files = [];
  let out = null, title = null, density = 1, pw = process.env.PW || null;
  for (let i = 0; i < a.length; i++) {
    if (a[i] === '-o') out = a[++i]; else if (a[i] === '--title') title = a[++i]; else if (a[i] === '--density') density = +a[++i]; else if (a[i] === '--pw') pw = a[++i]; else files.push(a[i]);
  }
  if (!files.length) { console.log('node tools/dance-charts/make.mjs <song> [-o chart.json] [--title "..."] [--density 1] [--pw <playwright node_modules>]'); process.exit(2); }
  if (out && files.length > 1) throw new Error('-o with one song only');
  for (const f of files) {
    const t0 = Date.now();
    const { samples, rate, via } = await decode(f, pw);
    const { chart } = await makeChart(samples, rate, { title: title || path.basename(f).replace(/\.[^.]+$/, ''), density });
    const to = out || f.replace(/\.[^.\\/]+$/, '') + '.chart.json';
    fs.writeFileSync(to, chartText(chart));
    console.log(path.basename(f) + ' (' + via + '): ' + chart.duration.toFixed(1) + ' s, ' + chart.bpm + ' BPM' + (chart.steady ? ' steady' : ' (tempo moves)') + (chart.swing > 0.6 ? ', swing' : '') + ', ' + chart.beats.length + ' beats, in ' + ((Date.now() - t0) / 1000).toFixed(1) + ' s');
    for (const [d, s] of Object.entries(chart.stats))
      console.log('  ' + d.padEnd(6) + ' ' + String(s.n).padStart(4) + ' arrows, ' + s.perSec + ' a second (busiest ' + s.peakPerSec + '), ' + LANES.map((l, i) => l + ' ' + s.lanes[i]).join(' ') + (s.jumps ? ', ' + s.jumps + ' jumps' : '') + (s.jacks ? ', ' + s.jacks + ' quick repeats' : ''));
    console.log('  -> ' + to);
  }
}
if (process.argv[1] && path.resolve(process.argv[1]) === fileURLToPath(import.meta.url)) main().catch(e => { console.error(e.message || e); process.exit(1); });
