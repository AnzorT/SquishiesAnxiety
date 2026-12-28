// The sound of the old browser games (the user, 2026-12-28: "the same sound like in Club Penguin … less bits"), given to every
// sound and song of the Unity app. Those games were Flash: its sounds were mono, at a quarter to half of a CD's sample rate, and
// squeezed to a few bits a second, which is the soft, dull, slightly crunchy sound they had. The same is done here, for real,
// not imitated: mono, 22,050 Hz, through MP3 at the bitrates of the time, the effects then through Flash's 4-bit ADPCM.
//   node tools/sound-gen/old-web.mjs                        every file not done yet (a new or changed sound)
//   node tools/sound-gen/old-web.mjs --from <commit> [--how light|classic|strong]
//                                                           all of them again, from the clean files of that commit
//                                                           (84b0cd58: the last commit that has them all clean)
//   node tools/sound-gen/old-web.mjs --try <dir> <file>...  one file at all three strengths, written to <dir>, nothing changed
//   node tools/sound-gen/old-web.mjs --check                every file is done, 22,050 Hz mono, as long as it was
// Run it after game.mjs. Lengths stay (to 1/22,050 s), loops still join, loudness stays. old-web.json lists what's done.
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { createHash } from 'node:crypto';
import { execFile, execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const ROOT = path.join(path.dirname(fileURLToPath(import.meta.url)), '../..'), LIST = path.join(ROOT, 'tools/sound-gen/old-web.json');
const RES = 'unity/Assets/Resources/', MOV = 'unity/Assets/StreamingAssets/Movies/';   // (the house TV's movies: only their sound)
/** effects and songs: sample rate, MP3 kbit/s, and the ADPCM's bits (0: none; a song would hiss). */
const HOW = {
  light: { fx: [22050, 40, 0], song: [22050, 56, 0] },
  classic: { fx: [22050, 24, 4], song: [22050, 40, 0] },
  strong: { fx: [11025, 16, 4], song: [11025, 24, 0] },
};
const isSong = (f) => /Audio\/(music|club\/beat)\/|club\/machine\/song|\.mp4$/.test(f);
const OUT_SR = 22050;

const run = (args, input) => new Promise((ok, no) => { const p = execFile('ffmpeg', ['-v', 'error', '-y', ...args], { maxBuffer: 1 << 29, encoding: 'buffer' }, (e, out, err) => (e ? no(new Error(args.join(' ') + '\n' + err)) : ok(out))); p.stdin.on('error', () => {}); p.stdin.end(input); });
const f32 = (b) => new Float32Array(b.buffer.slice(b.byteOffset, b.byteOffset + (b.length & ~3))), buf = (a) => Buffer.from(a.buffer, a.byteOffset, a.byteLength);
const raw = (sr) => ['-f', 'f32le', '-ac', '1', '-ar', String(sr)];
const rms = (a, s, e) => { let x = 0; for (let i = s; i < e; i++) x += a[i] * a[i]; return Math.sqrt(x / Math.max(1, e - s)); };
/** The loudest 50 ms. */
function loud(a) { const w = Math.min(a.length, OUT_SR / 20 | 0); let e = 0, m = 0; for (let i = 0; i < a.length; i++) { e += a[i] * a[i]; if (i >= w) e -= a[i - w] * a[i - w]; if (e > m) m = e; } return Math.sqrt(m / w); }

// IMA ADPCM, what Flash called "ADPCM": each sample kept as the 4-bit difference from a guess
const IDX = [-1, -1, -1, -1, 2, 4, 6, 8], STEP = Array.from({ length: 89 }, (_, i) => Math.min(32767, Math.round(7 * 1.1 ** i)));
function adpcm(a) {
  const o = new Float32Array(a.length); let p = 0, k = 0;
  for (let i = 0; i < a.length; i++) {
    const st = STEP[k], d = a[i] * 32767 - p, c = Math.min(7, Math.abs(d) / st * 4 | 0);
    p = Math.max(-32768, Math.min(32767, p + (d < 0 ? -1 : 1) * (st * (2 * c + 1) / 8)));
    k = Math.max(0, Math.min(88, k + IDX[c])); o[i] = p / 32767;
  }
  return o;
}

let uid = 0;
/** The sound (mono, 22,050 Hz) as an old web game had it, just as long. */
async function old(a, [sr, kbps, bits]) {
  const n = a.length, end = Math.min(220, n >> 2);
  // round a loop (sound at both its ends): its own end before it and its start after it, so it still joins
  const wrap = n > OUT_SR / 2 && rms(a, 0, end) > 0.003 && rms(a, n - end, n) > 0.003, pad = OUT_SR / 5 | 0;
  const x = new Float32Array(n + 2 * pad);
  for (let i = 0; i < x.length; i++) { const j = i - pad; x[i] = j >= 0 && j < n ? a[j] : wrap ? a[((j % n) + n) % n] : 0; }
  // as loud as it goes on its way through (Flash's authors did; a quiet ambience would drown in the coder's noise)
  let pk = 1e-6; for (const v of x) pk = Math.max(pk, Math.abs(v));
  const up = 0.8 / pk; for (let i = 0; i < x.length; i++) x[i] *= up;
  const t = path.join(os.tmpdir(), `old-web-${process.pid}-${uid++}.mp3`);
  let y;
  try {
    await run([...raw(OUT_SR), '-i', '-', '-ar', String(sr), '-ac', '1', '-c:a', 'libmp3lame', '-b:a', kbps + 'k', t], buf(x));
    y = f32(await run(['-i', t, ...raw(sr), '-']));
  } finally { fs.rmSync(t, { force: true }); }
  if (bits) y = adpcm(y);
  if (sr !== OUT_SR) y = f32(await run([...raw(sr), '-i', '-', '-af', `aresample=${OUT_SR}:filter_size=4:phase_shift=4:linear_interp=1`, ...raw(OUT_SR), '-'], buf(y)));   // (Flash's own cheap way up)
  const o = new Float32Array(n); for (let i = 0; i < n; i++) o[i] = (y[i + pad] ?? 0) / up;
  // as loud as it was, within 3 dB, never clipped; silence where it ended
  let g = Math.min(1.41, Math.max(0.71, loud(a) / (loud(o) || 1))), top = 0; for (const v of o) top = Math.max(top, Math.abs(v));
  g = Math.min(g, 0.97 / (top || 1));
  const fade = wrap ? 0 : Math.min(n >> 2, 110); for (let i = 0; i < n; i++) o[i] *= g * (i >= n - fade ? (n - i) / fade : 1);
  return o;
}
const read = async (file, b) => f32(await run(b ? ['-i', '-', ...raw(OUT_SR), '-'] : ['-i', file, '-vn', ...raw(OUT_SR), '-'], b));
async function write(to, a, src = to) {
  const ext = path.extname(to), t = to + '.tmp' + ext;
  if (ext === '.mp4') { await run([...raw(OUT_SR), '-i', '-', '-i', src, '-map', '1:v', '-map', '0:a', '-c:v', 'copy', '-c:a', 'aac', '-b:a', '56k', '-movflags', '+faststart', t], buf(a)); fs.renameSync(t, to); return; }
  await run([...raw(OUT_SR), '-i', '-', '-map_metadata', '-1', ...(ext === '.wav' ? ['-c:a', 'pcm_s16le', '-bitexact'] : ext === '.ogg' ? ['-c:a', 'libvorbis', '-q:a', '6'] : ['-c:a', 'libmp3lame', '-b:a', '80k']), t], buf(a));
  fs.renameSync(t, to);
}
const files = () => execFileSync('find', [RES, MOV, '-name', '*.wav', '-o', '-name', '*.ogg', '-o', '-name', '*.mp3', '-o', '-name', '*.mp4'], { cwd: ROOT, encoding: 'utf8' }).split('\n').filter((f) => f && !f.includes('.tmp.')).sort();
const hash = (f) => createHash('sha1').update(fs.readFileSync(path.join(ROOT, f))).digest('hex').slice(0, 16);
const pool = async (l, n, f) => { let i = 0; await Promise.all(Array.from({ length: n }, async () => { while (i < l.length) await f(l[i++]); })); };

const args = process.argv.slice(2), opt = (k) => { const i = args.indexOf(k); return i < 0 ? null : args[i + 1]; };
const how = opt('--how') ?? 'classic', from = opt('--from'), jobs = Math.max(2, os.cpus().length);
if (!HOW[how]) throw new Error('--how light, classic or strong');
const done = fs.existsSync(LIST) ? JSON.parse(fs.readFileSync(LIST, 'utf8')) : { how, files: {} };
if (args[0] === '--try') {
  const [, dir, ...l] = args; fs.mkdirSync(dir, { recursive: true });
  await pool(l, jobs, async (f) => { const a = await read(f), n = path.basename(f).replace(/\.\w+$/, ''); await write(path.join(dir, n + '.0.wav'), a); for (const h of Object.keys(HOW)) await write(path.join(dir, `${n}.${h}.wav`), await old(a, HOW[h][isSong(f) ? 'song' : 'fx'])); });
} else if (args[0] === '--check') {
  let bad = 0; const all = files();
  await pool(all, jobs, async (f) => { if (done.files[f] !== hash(f)) { bad++; console.log('  X not done: ' + f); return; }
    const s = execFileSync('ffprobe', ['-v', 'error', '-select_streams', 'a', '-show_entries', 'stream=sample_rate,channels', '-of', 'csv=p=0', path.join(ROOT, f)], { encoding: 'utf8' }).trim(); if (s !== `${OUT_SR},1`) { bad++; console.log(`  X ${f}: ${s}`); } });
  console.log(`${all.length} files, ${bad ? bad + ' wrong' : 'ok'}`); process.exitCode = bad ? 1 : 0;
} else {
  const inCommit = from && new Set(execFileSync('git', ['ls-tree', '-r', '--name-only', from, RES, MOV], { cwd: ROOT, encoding: 'utf8', maxBuffer: 1 << 28 }).split('\n'));
  if (!from && how !== done.how) throw new Error(`the others are "${done.how}": all of them again with --from <commit>`);
  const l = files().filter((f) => (from ? inCommit.has(f) : done.files[f] !== hash(f)));
  let k = 0, was = 0, now = 0;
  await pool(l, jobs, async (f) => {
    const p = path.join(ROOT, f), src = from ? execFileSync('git', ['show', `${from}:${f}`], { cwd: ROOT, maxBuffer: 1 << 28 }) : fs.readFileSync(p);
    was += src.length;
    const t = path.join(os.tmpdir(), `old-web-${process.pid}-in-${uid++}${path.extname(f)}`); let a;
    fs.writeFileSync(t, src);
    try { a = await read(t); await write(p, await old(a, HOW[how][isSong(f) ? 'song' : 'fx']), t); } finally { fs.rmSync(t); }
    now += fs.statSync(p).size; done.files[f] = hash(f); k++;
  });
  done.how = how; const still = new Set(files());
  done.files = Object.fromEntries(Object.entries(done.files).filter(([f]) => still.has(f)).sort());
  fs.writeFileSync(LIST, JSON.stringify(done, null, 1) + '\n');
  console.log(`${k} files, "${how}": ${(was / 1e6).toFixed(1)} MB -> ${(now / 1e6).toFixed(1)} MB`);
}
