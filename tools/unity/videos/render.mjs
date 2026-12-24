// Frames (SVGs) -> an mp4, drawn by Chrome at 1560 x 720 and piped to ffmpeg.
//   node tools/unity/videos/render.mjs --game <dir of f00000.svg...> [--pre <dir of p00000.svg + pre.json>] --out <file.mp4>
//        [--from N] [--seconds 61] [--fps 30] [--still N,N out dir]
// The game's frames may also be .png / .jpg (f00000.png). With --pre, its frames come first, then lie over the game's.
import fs from 'node:fs'; import path from 'node:path'; import { spawn } from 'node:child_process'; import { createRequire } from 'node:module';
const A = {}; for (let i = 2; i < process.argv.length; i += 2) A[process.argv[i].slice(2)] = process.argv[i + 1];
const { chromium } = createRequire(import.meta.url)('playwright');
const VW = 1560, VH = 720, fps = +(A.fps || 30), total = Math.round(+(A.seconds || 61) * fps), PAGES = +(A.pages || 2);
const pad = n => String(n).padStart(5, '0');
const pre = A.pre ? JSON.parse(fs.readFileSync(path.join(A.pre, 'pre.json'), 'utf8')) : { frames: 0, gameFrom: 0 };
const gdir = path.resolve(A.game), first = +(A.from || 0);
const ext = ['.svg', '.png', '.jpg'].find(e => fs.existsSync(path.join(gdir, 'f' + pad(first) + e)));
const launch = () => chromium.launch({ args: ['--allow-file-access-from-files', '--disable-web-security'] });
let b = await launch();
if (A.pre && !fs.existsSync(path.join(A.pre, 'backdrop.png')) && fs.existsSync(path.join(A.pre, 'backdrop.svg'))) {
  const p = await b.newPage({ viewport: { width: 832, height: 384 }, deviceScaleFactor: 2 });
  await p.goto('file://' + path.resolve(A.pre, 'backdrop.svg')); await p.waitForTimeout(300);
  await p.screenshot({ path: path.join(A.pre, 'backdrop.png') }); await p.close();
}
const shell = path.join(gdir, `shell-${process.pid}.html`);
fs.writeFileSync(shell, `<!doctype html><meta charset="utf-8"><style>html,body{margin:0;background:#000;overflow:hidden}#a,#b{position:absolute;inset:0}#a>svg,#b>svg,#a>img{position:absolute;left:0;top:0;width:${VW}px;height:${VH}px}</style><div id="a"></div><div id="b"></div>`);
let end = 0; while (fs.existsSync(path.join(gdir, 'f' + pad(first + end) + ext))) end++;
const sources = i => {
  const g = i - pre.gameFrom, o = [null, null];
  if (g >= 0 && end) { const n = Math.min(g, end - 1); const f = path.join(gdir, 'f' + pad(first + n) + ext); o[0] = ext === '.svg' ? fs.readFileSync(f, 'utf8') : `<img src="file://${f}">`; }
  if (i < pre.frames) o[1] = fs.readFileSync(path.join(A.pre, 'p' + pad(i) + '.svg'), 'utf8').replace(/(id="|href="#|url\(#)/g, '$1ov-');
  return o;
};
async function page() {
  const ctx = await b.newContext({ viewport: { width: VW, height: VH }, deviceScaleFactor: 1 });
  const p = await ctx.newPage(); await p.goto('file://' + shell);
  const cdp = await ctx.newCDPSession(p);
  return { p, async shot(i, fmt = 'jpeg') {
    await p.evaluate(async ([a, o]) => {
      const strip = s => (s || '').replace(/^<\?xml[^>]*\?>/, '');
      document.getElementById('a').innerHTML = strip(a); document.getElementById('b').innerHTML = strip(o);
      const K = window.K ||= new Map();   // (decoded pictures kept, so a frame never waits for one half drawn)
      const urls = new Set([...document.querySelectorAll('image')].map(e => e.getAttribute('href') || e.getAttribute('xlink:href')).concat([...document.images].map(e => e.src)));
      await Promise.all([...urls].filter(u => u && !K.has(u) && u.length < 5000).map(async u => { const im = new Image(); im.src = u; await im.decode().catch(() => { (window.BAD ||= new Set()).add(u); }); if (!/\/f\d+\.(png|jpg)$/.test(u)) K.set(u, im); }));
      await Promise.all([...document.images].map(e => e.decode().catch(() => {})));
      await new Promise(r => requestAnimationFrame(() => requestAnimationFrame(r)));
    }, sources(i));
    const { data } = await cdp.send('Page.captureScreenshot', fmt === 'png' ? { format: 'png' } : { format: 'jpeg', quality: 93 });
    return Buffer.from(data, 'base64');
  }, bad: () => p.evaluate(() => [...(window.BAD || [])].map(u => u.slice(0, 200))) };
}
const pages = await Promise.all(Array.from({ length: PAGES }, page));
if (A.still) {
  fs.mkdirSync(A.out, { recursive: true });
  for (const s of A.still.split(',')) fs.writeFileSync(path.join(A.out, 's' + pad(+s) + '.jpg'), await pages[0].shot(+s));
} else {
  const ff = spawn('ffmpeg', ['-y', '-loglevel', 'error', '-f', 'image2pipe', '-framerate', String(fps), '-c:v', 'mjpeg', '-i', '-', '-c:v', 'libx264', '-threads', '2', '-preset', 'veryfast', '-crf', '21', '-pix_fmt', 'yuv420p', '-movflags', '+faststart', A.out], { stdio: ['pipe', 'inherit', 'inherit'] });
  const t0 = Date.now(); let next = 0, put = 0; const ready = new Map(); let wake = null;
  // (a page that crashed, the machine short of memory: a new one, the same frame again, a few times)
  const again = async (pg, i) => { for (let k = 0; ; k++) try { return [pg, await pg.shot(i)]; } catch (e) { if (k >= 6) throw e; console.log(`frame ${i}: ${String(e.message).split('\n')[0]}, again`); await new Promise(r => setTimeout(r, 3000 * (k + 1))); try { await pg.p.context().close(); } catch {} if (!b.isConnected()) b = await launch(); try { pg = await page(); } catch {} } };
  const work = async pg => { while (next < total) { const i = next++; while (i - put > PAGES * 6) await new Promise(r => setTimeout(r, 5)); const [q, jpg] = await again(pg, i); pg = q; ready.set(i, jpg); wake?.(); } };
  const jobs = pages.map(work);
  for (; put < total; put++) { while (!ready.has(put)) await new Promise(r => { wake = r; setTimeout(r, 500); }); if (!ff.stdin.write(ready.get(put))) await new Promise(r => ff.stdin.once('drain', r)); ready.delete(put); }
  await Promise.all(jobs); ff.stdin.end(); await new Promise(r => ff.on('close', r));
  console.log(`${A.out}: ${total} frames in ${((Date.now() - t0) / 1000).toFixed(0)} s; game frames ${end}, needed ${total - pre.gameFrom}`);
}
for (const pg of pages) { const x = await pg.bad().catch(() => []); if (x.length) { console.log('missing pictures:', x); break; } }
await b.close(); fs.unlinkSync(shell);
