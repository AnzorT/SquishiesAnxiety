// The show build: the whole app (menu, house, Shop and chests, every mini-game) as one page to show from a link, with
// no account and no server (src/web/show). Made to be published as a claude.ai page, so it keeps to that host's rules:
// at most 511 files, no binary types it doesn't know, every address relative, nothing loaded from elsewhere.
//
//   node tools/web/show.mjs [out folder, default dist-show]      (needs the design zips, as webgame/build.mjs does)
//   then serve the folder (python3 -m http.server -d dist-show) and open index.html
//
// What it does:
//   - exports the web app with EXPO_PUBLIC_SHOW=1 (metro.config.js swaps in src/web/show for Firebase) and builds the
//     menu's pages (webgame/build.mjs);
//   - draws each creature's Squish Time picture (front and back side by side) from the design's art;
//   - makes the big PNGs WebP and the sounds MP3, under their own names (the pack says what each one really is);
//   - packs pictures, sounds and fonts into packs/ (index.json: where each file is), which src/web/show/frame.html
//     downloads and src/web/show/pics.js hands to the game's pages; scripts and pages stay files of their own.
// Needs ffmpeg (sounds) and Playwright with Chromium (pictures). Converted files are kept in node_modules/.cache/show.
import crypto from 'node:crypto';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { execFile, exec } from 'node:child_process';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';
import { promisify } from 'node:util';

const require = createRequire(import.meta.url);
const REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
const OUT = path.resolve(process.argv[2] || path.join(REPO, 'dist-show'));
const TMP = fs.mkdtempSync(path.join(os.tmpdir(), 'show-'));
const CACHE = path.join(REPO, 'node_modules/.cache/show');
const ASSETS = path.join(REPO, 'android/app/src/main/assets');
const FRAME_HOOK = require('../../src/web/frameHook.js');
const squad = require('../../functions/squad.js');
fs.mkdirSync(CACHE, { recursive: true });
const sh = promisify(exec);
const run = promisify(execFile);
process.on('exit', () => fs.rmSync(TMP, { recursive: true, force: true }));
const log = (...a) => console.log(`[${process.uptime().toFixed(0)}s]`, ...a);

// `work` on each item, `n` at a time
async function pool(items, n, work) {
  const queue = [...items];
  await Promise.all(Array.from({ length: n }, async () => { while (queue.length) await work(queue.shift()); }));
}
function walk(dir, rel = '') {
  return fs.readdirSync(path.join(dir, rel), { withFileTypes: true }).flatMap((e) => {
    const r = rel ? `${rel}/${e.name}` : e.name;
    return e.isDirectory() ? walk(dir, r) : [r];
  });
}
const hash = (...parts) => crypto.createHash('sha1').update(parts.map((p) => (Buffer.isBuffer(p) ? p : Buffer.from(String(p)))).reduce((a, b) => Buffer.concat([a, b]))).digest('hex');

// ---- 1. the two builds ----
const web = path.join(TMP, 'web');
const game = path.join(TMP, 'webgame');
await Promise.all([
  sh(`npx expo export -p web --clear --output-dir "${web}"`, { cwd: REPO, env: { ...process.env, EXPO_PUBLIC_SHOW: '1' }, maxBuffer: 1e8 }).then(() => log('app exported')),
  sh(`node webgame/build.mjs --out "${game}"`, { cwd: REPO, maxBuffer: 1e8 }).then(() => log('menu built')),
]);

// ---- 2. every file of the page: its address -> its bytes ----
const files = new Map();
const add = (key, data) => files.set(key, data);
// the font packages bring every weight along; the app loads only the ones App.js names
const appJs = fs.readFileSync(path.join(REPO, 'App.js'), 'utf8');
for (const rel of walk(web)) {
  if (rel === 'index.html' || rel === 'metadata.json') continue;
  if (rel.endsWith('.ttf') && !appJs.includes(path.basename(rel).split('.')[0])) continue;
  // (a claude.ai page keeps names starting with _ for itself)
  let data = fs.readFileSync(path.join(web, rel));
  if (rel.startsWith('_expo/')) {
    // the app's own addresses, from the site's root to beside the page (as tools/web/demo.mjs)
    let js = data.toString('utf8').replaceAll('httpServerLocation:"/assets', 'httpServerLocation:"./assets').replace(/(["'`])\/android_asset\//g, '$1android_asset/');
    const strip = /\.toString\(\)\.replace\((\w+)\.origin,''\)/g;
    if (!strip.test(js)) throw new Error("expo-asset's origin strip not found: the app's assets would load from the site root");
    js = js.replace(strip, ".toString().replace($1.origin+'/','')");
    add(`js/${path.basename(rel)}`, Buffer.from(js));
  } else add(rel, data);
}
for (const rel of walk(ASSETS)) {
  if (rel.startsWith('webgame/')) continue;
  // only the look the show build uses (src/squad/looks.js LOOK_DEFAULT)
  if (/^looks(-sm)?\/[123]\//.test(rel)) continue;
  add(`android_asset/${rel}`, fs.readFileSync(path.join(ASSETS, rel)));
}
for (const rel of walk(game)) add(`android_asset/webgame/${rel}`, fs.readFileSync(path.join(game, rel)));

// ---- 3. pictures: Squish Time's creatures, and WebP for the big PNGs ----
const { chromium } = require('playwright');
const browser = await chromium.launch();
const DRAW = async ({ srcs, w, h, q }) => {
  const imgs = await Promise.all(srcs.map(async (s) => { const i = new Image(); i.src = s; await i.decode(); return i; }));
  const c = document.createElement('canvas');
  c.width = w || imgs[0].naturalWidth;
  c.height = h || imgs[0].naturalHeight;
  const each = c.width / imgs.length;
  imgs.forEach((i, n) => c.getContext('2d').drawImage(i, n * each, 0, each, c.height));
  return c.toDataURL('image/webp', q).split(',')[1];
};
const dataUrl = (type, buf) => `data:${type};base64,${buf.toString('base64')}`;
const pages = await Promise.all(Array.from({ length: Math.min(4, os.cpus().length) }, () => browser.newPage()));
async function draw(name, spec) {
  const at = path.join(CACHE, `${hash(name, JSON.stringify(spec))}.webp`);
  if (!fs.existsSync(at)) {
    const page = pages.pop();
    fs.writeFileSync(at, Buffer.from(await page.evaluate(DRAW, spec), 'base64'));
    pages.push(page);
  }
  return fs.readFileSync(at);
}
const art = path.join(game, 'export/tripo');
const hidden = squad.hiddenOf(null);
const drawing = squad.ROSTER.filter((c) => squad.isOut(c, hidden)).map((c) => async () => {
  // (the newer creatures have no back view in the design zips: their front stands in)
  const srcs = ['front', 'back'].map((side) => [side, 'front'].map((x) => path.join(art, c.key, `${c.key}-${x}.svg`)).find((f) => fs.existsSync(f))).map((f) => dataUrl('image/svg+xml', fs.readFileSync(f)));
  add(`android_asset/cards/${c.key}.webp`, await draw(c.key, { srcs, w: 1536, h: 768, q: 0.9 }));
});
const types = new Map(); // address -> what the file is now, where that isn't what its name says
for (const [key, data] of files) {
  if (!key.endsWith('.png') || data.length < 40000) continue;
  drawing.push(async () => {
    const small = await draw(key, { srcs: [dataUrl('image/png', data)], q: 0.88 });
    if (small.length < data.length) {
      files.set(key, small);
      types.set(key, 'image/webp');
    }
  });
}
await pool(drawing, pages.length, (f) => f());
await browser.close();
log('pictures ready');

// ---- 4. sounds: MP3, which every browser plays ----
await pool([...files.keys()].filter((k) => /\.(wav|ogg)$/.test(k)), os.cpus().length, async (key) => {
  const data = files.get(key);
  const at = path.join(CACHE, `${hash('mp3', data)}.mp3`);
  if (!fs.existsSync(at)) {
    const from = path.join(TMP, `${hash(key)}${path.extname(key)}`);
    fs.writeFileSync(from, data);
    await run('ffmpeg', ['-v', 'error', '-y', '-i', from, '-vn', '-map_metadata', '-1', '-c:a', 'libmp3lame', '-b:a', key.includes('/music/') ? '96k' : '80k', at]);
  }
  files.set(key, fs.readFileSync(at));
  types.set(key, 'audio/mpeg');
});
log('sounds ready');

// ---- 5. the pages: the frame's hooks first in each head ----
const HOOKS = (key) => `<script src="${'../'.repeat(key.split('/').length - 1)}pics.js"></script>`;
const inHead = (html, line) => {
  const m = /<head[^>]*>/i.exec(html);
  return m ? html.slice(0, m.index + m[0].length) + line + html.slice(m.index + m[0].length) : line + html;
};
// (a font named in a style sheet, or in a page's own <style>, is out of pics.js's reach: it goes into that file)
const inlined = new Set();
const fontIn = (key, css) =>
  css.replace(/url\((["']?)([^"')]+\.(ttf|woff2))\1\)/g, (m, q, u, ext) => {
    const at = path.posix.join(path.posix.dirname(key), u);
    if (!files.has(at)) return m;
    inlined.add(at);
    return `url(${dataUrl(`font/${ext}`, files.get(at))})`;
  });
for (const [key, data] of files) if (/^android_asset\/.*\.css$/.test(key)) {
  // (the Latin letters only: the game is in English, and the other alphabets' files are most of the weight)
  const css = data.toString('utf8').replace(/@font-face\s*{[^}]*}/g, (m) => (/unicode-range/.test(m) && !/U\+0000/i.test(m) ? '' : m));
  files.set(key, Buffer.from(fontIn(key, css)));
}
for (const [key, data] of files) if (key.endsWith('.html')) files.set(key, Buffer.from(inHead(fontIn(key, data.toString('utf8')), HOOKS(key) + FRAME_HOOK)));
const app = fs.readFileSync(path.join(web, 'index.html'), 'utf8').replace(/"\/_expo\/static\/js\/web\//g, '"js/').replace(/(src|href)="\/(?!\/)/g, '$1="').replace('<title>PlushCrush</title>', '<title>Squish Squad</title>');

for (const key of files.keys()) if (inlined.has(key) || key.endsWith('.woff2')) files.delete(key);

// ---- 6. the packs ----
const TYPE = {
  png: 'image/png', jpg: 'image/jpeg', jpeg: 'image/jpeg', webp: 'image/webp', gif: 'image/gif', svg: 'image/svg+xml',
  mp3: 'audio/mpeg', wav: 'audio/wav', ogg: 'audio/ogg', ttf: 'font/ttf', woff2: 'font/woff2', json: 'application/json', csv: 'text/csv',
};
const TEXT = new Set(['svg', 'json', 'csv']);
const LIMIT = 3e6;
// what the game needs first, first: packs load in this order, and PLAY opens after the `first` ones
const ORDER = [
  [/^android_asset\/webgame\/export\/cards4\//, 3],
  [/^android_asset\/webgame\/export\/tripo\/.*\.png$/, 3],
  [/^android_asset\/webgame\//, 0],
  [/\.ttf$/, 0],
  [/^assets\/assets\/audio\/sfx\//, 0],
  [/^android_asset\/looks/, 1],
  [/^assets\/assets\/(squad|royal|auth)\//, 1],
  [/^android_asset\//, 2],
  [/^assets\/assets\/audio\/music\//, 2],
  [/./, 3],
];
const rank = (k) => ORDER.find(([re]) => re.test(k))[1];
fs.rmSync(OUT, { recursive: true, force: true });
const write = (rel, data) => {
  fs.mkdirSync(path.dirname(path.join(OUT, rel)), { recursive: true });
  fs.writeFileSync(path.join(OUT, rel), data);
};
const index = { packs: [], files: {} };
const open = {};
const close = (id) => {
  const p = open[id];
  if (!p) return;
  delete open[id];
  const text = p.text ? p.parts.join('') : Buffer.concat(p.parts).toString('base64');
  index.packs.push({ file: `packs/${id}-${p.n}.txt`, text: p.text, rank: p.rank, size: Buffer.byteLength(text), keys: p.keys });
  write(`packs/${id}-${p.n}.txt`, text);
};
const count = {};
let loose = 0;
for (const key of [...files.keys()].sort()) {
  const data = files.get(key);
  const ext = path.extname(key).slice(1).toLowerCase();
  if (!TYPE[ext]) {
    write(key, data);
    loose++;
    continue;
  }
  const text = TEXT.has(ext);
  const id = `${rank(key)}${text ? 't' : 'b'}`;
  const part = text ? data.toString('utf8') : data;
  if (open[id] && open[id].size + part.length > LIMIT) close(id);
  if (!open[id]) open[id] = { n: (count[id] = (count[id] || 0) + 1), text, rank: rank(key), size: 0, parts: [], keys: [] };
  const p = open[id];
  p.keys.push([key, p.size, part.length, types.get(key) || TYPE[ext]]);
  p.parts.push(part);
  p.size += part.length;
}
Object.keys(open).forEach(close);
index.packs.sort((a, b) => a.rank - b.rank);
index.packs.forEach((p, i) => {
  p.keys.forEach(([key, at, len, type]) => (index.files[key] = [i, at, len, type]));
  delete p.keys;
});
write('packs/index.json', JSON.stringify(index));
write('pics.js', fs.readFileSync(path.join(REPO, 'src/web/show/pics.js')));
write('app.html', inHead(app, HOOKS('app.html')));
write('index.html', fs.readFileSync(path.join(REPO, 'src/web/show/frame.html')));
for (const f of ['house-bg.jpg', 'logo.png']) write(`frame/${f}`, fs.readFileSync(path.join(REPO, 'assets/auth', f)));

const all = walk(OUT);
const mb = (n) => `${(n / 1e6).toFixed(1)} MB`;
const size = (list) => list.reduce((a, p) => a + p.size, 0);
log(`${OUT}: ${all.length} files, ${mb(all.reduce((a, f) => a + fs.statSync(path.join(OUT, f)).size, 0))}; ${loose} loose, ${index.packs.length} packs (${[0, 1, 2, 3].map((r) => mb(size(index.packs.filter((p) => p.rank === r)))).join(' + ')})`);
if (all.length > 511) throw new Error('too many files for a claude.ai page (511)');
