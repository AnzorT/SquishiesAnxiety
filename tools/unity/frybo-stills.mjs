// Frybo's still pictures, drawn from his live rig (2026-12-08, the user: Frybo didn't look the way he wanted on develop).
// The design gave Frybo a new model on 2026-12-05 (rive-generic v1205b: a round bundle of 17 fries with a dome, instead of
// his art's 5 in a line) and drew his V7 card from his rig (the design's export/cards5/art/frybo.webp, "a still of his rig
// at Look Off"). His art (export/tripo/frybo/*.svg, the thumbs) still has the old fries, so every picture the Unity app made
// from it did too, while his live rig is the new one. This draws them from the rig the app runs (the compiled one,
// tools/unity/rig-test `svgdump`: him at rest, facing you), in Chromium:
//   tools/cards/art/frybo.png            his card's creature: no border look (the design's "Look Off"), with the art's fabric
//                                        grain (the app takes it off the live rigs only: webgame/build.mjs noGrain), no
//                                        ground shadow, the art's 0..100 square at 1024 px; then his cards are made again
//                                        (export-creature-cards.mjs --keys frybo: the Characters row, locked, the loading
//                                        deal, the chest reveal)
//   Resources/Chests/look/frybo.png      his picture wherever a creature is drawn still (Roster.Picture: the chest smash,
//                                        achievements, stats, the house squad, Squish's loading): border look 3 (as
//                                        Chests/looks.json), the rig's ground shadow, no grain, framed as the designer's look
//                                        pictures (tools/looks: measured off his old one by its shadow)
//   Resources/Characters/still/frybo[-sil].png.bytes, Resources/LevelPass/you/frybo.png.bytes, and their places in
//                                        Characters/characters.json: cut from the card's creature as export-pages.mjs
//                                        stillPieces cuts a creature's art (the menu, the Sleepover, the Level Pass marker)
// Run it again after `export-chest.mjs` or `export-pages.mjs --stills`: they take his old art. (The mini-games' pieces,
// Squishdoku / Hop / Stack / the house map's face, are drawn from his art with their own faces; the design keeps the old
// fries there too.)
//   npm i --no-save playwright pngjs upng-js      (or NODE_PATH to a folder that has them)
//   node tools/unity/frybo-stills.mjs [--no-build] [--no-cards]
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { execFileSync } from 'node:child_process';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';

const require = createRequire(import.meta.url);
const { chromium } = require('playwright');
const { PNG } = require('pngjs');
const HERE = path.dirname(fileURLToPath(import.meta.url));
const REPO = path.resolve(HERE, '../..');
const RES = path.join(REPO, 'unity', 'Assets', 'Resources');
const KEY = 'frybo';
const TMP = fs.mkdtempSync(path.join(os.tmpdir(), 'frybo-stills-'));

// ---- his markup from the compiled rig: at rest, facing you, in look 0 and look 3 ----------------------------------------
const RT = path.join(HERE, 'rig-test'), BIN = path.join(RT, 'bin', 'Release', 'net8.0');
const env = { ...process.env, DOTNET_ROLL_FORWARD: process.env.DOTNET_ROLL_FORWARD || 'Major' };   // (net8.0 on a newer .NET)
if (!process.argv.includes('--no-build')) execFileSync('dotnet', ['build', '-c', 'Release', '-v', 'q', '-nologo', '-o', BIN], { cwd: RT, env, stdio: ['ignore', 'ignore', 'inherit'] });
execFileSync('dotnet', [path.join(BIN, 'RigTest.dll'), 'svgdump', TMP, KEY, '0,3'], { env, stdio: ['ignore', 'ignore', 'inherit'] });
const markup = n => fs.readFileSync(path.join(TMP, `${KEY}-look${n}.svg`), 'utf8');

// the rig's root <svg> (viewBox 0 0 100 100, sized by its host) at w x h px, over a window of the art's square
function svgAt(svg, px, { grain = false, shadow = false, vb = '0 0 100 100' } = {}) {
  if (!shadow) svg = svg.replace(/<ellipse fill="#6a1b9a" opacity="[0-9.]+"[^>]*>(<\/ellipse>)?/, '');
  if (grain) { const ft = (svg.match(/<filter id="(ft_[^"]+)"/) || [])[1]; if (!ft) throw new Error('no grain filter in the markup'); svg = svg.replace(/<g filter="none">/g, `<g filter="url(#${ft})">`); }
  const out = svg.replace(/^<svg viewBox="0 0 100 100" width="100%" height="100%" style="[^"]*"/, `<svg xmlns="http://www.w3.org/2000/svg" viewBox="${vb}" width="${px}" height="${px}" style="display:block;overflow:visible"`);
  if (out === svg) throw new Error('the rig markup\'s root changed: ' + svg.slice(0, 120));
  return out;
}
const page0 = html => `<!doctype html><html style="background:transparent"><body style="margin:0;background:transparent">${html}</body></html>`;
async function shot(page, html, clip) {
  await page.setContent(page0(html));
  await page.waitForFunction(() => [...document.images].every(i => i.complete && i.naturalWidth > 0));
  await page.waitForTimeout(80);
  return PNG.sync.read(await page.screenshot({ omitBackground: true, ...(clip ? { clip } : {}) }));
}
const writePng = (file, png) => { fs.mkdirSync(path.dirname(file), { recursive: true }); fs.writeFileSync(file, PNG.sync.write(png, { deflateLevel: 9 })); console.log('  ' + path.relative(REPO, file)); };
function trim(png) {
  let x0 = png.width, y0 = png.height, x1 = -1, y1 = -1;
  for (let y = 0; y < png.height; y++) for (let x = 0; x < png.width; x++) if (png.data[(y * png.width + x) * 4 + 3] > 0) { if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
  return x1 < 0 ? null : { x: x0, y: y0, w: x1 - x0 + 1, h: y1 - y0 + 1 };
}
const crop = (png, t) => { const o = new PNG({ width: t.w, height: t.h }); PNG.bitblt(png, o, t.x, t.y, t.w, t.h, 0, 0); return o; };
async function resize(page, png, w, h) {
  const url = 'data:image/png;base64,' + PNG.sync.write(png).toString('base64');
  const b64 = await page.evaluate(async ({ url, w, h }) => {
    const im = new Image(); im.src = url; await im.decode();
    const c = document.createElement('canvas'); c.width = w; c.height = h;
    const x = c.getContext('2d'); x.imageSmoothingQuality = 'high'; x.drawImage(im, 0, 0, w, h);
    return c.toDataURL('image/png').split(',')[1];
  }, { url, w, h });
  return PNG.sync.read(Buffer.from(b64, 'base64'));
}

const browser = await chromium.launch(process.env.CHROME ? { executablePath: process.env.CHROME } : {});

// ---- the card's creature ------------------------------------------------------------------------------------------------
const ART = path.join(REPO, 'tools', 'cards', 'art', KEY + '.png');
{
  const page = await browser.newPage({ viewport: { width: 1024, height: 1024 }, deviceScaleFactor: 1 });
  writePng(ART, await shot(page, svgAt(markup(0), 1024, { grain: true }), { x: 0, y: 0, width: 1024, height: 1024 }));
  fs.rmSync(path.join(REPO, 'tools', 'cards', 'art', KEY + '.svg'), { force: true });   // (the card kit takes an .svg first)
  await page.close();
}

// ---- his look picture: the art's square at 2.8746 px a unit, its corner at (48.15, 48.5) in 384 x 384, as his old one ----
{
  const LOOK = JSON.parse(fs.readFileSync(path.join(RES, 'Chests', 'looks.json'), 'utf8')).look;
  if (LOOK !== 3) console.warn(`  Chests/looks.json says look ${LOOK}: his picture is drawn in that look`);
  const s = 2.8746, vb = [-48.15 / s, -48.5 / s, 384 / s, 384 / s].map(v => v.toFixed(4)).join(' ');
  const page = await browser.newPage({ viewport: { width: 384, height: 384 }, deviceScaleFactor: 1 });
  writePng(path.join(RES, 'Chests', 'look', KEY + '.png'), await shot(page, svgAt(markup(LOOK), 384, { shadow: true, vb }), { x: 0, y: 0, width: 384, height: 384 }));
  await page.close();
}

// ---- the Characters page's still, its silhouette and the Level Pass marker's picture ------------------------------------
// webgame/app/menu.js: .sq-c2 .rig is 150 x 150 px with the art object-fit: contain; .rig.sil's filter; .sq-you 34 x 34
// round, its img at 4% / 6%, 92%; cut at the A15's 2.8125 px a px. `at`: the picture's top-left minus its box's (px).
// FIX: export-pages.mjs's page drew the art ~2.2% smaller than these boxes alone give (a state of the page this doesn't
// have). Measured on Frybo's old art: its pictures from that page (`page`: at, size) against this cut of the same art
// (`here`); each new piece is mapped the same way, so he stands as big as the other creatures' stills.
const FIX = {
  still: { page: [[40.1069, 23.1298], [333, 371]], here: [[40.25, 24.25], [341, 379]] },
  sil: { page: [[-7.8931, -23.8702], [430, 468]], here: [[-9.75, -24.75], [441, 479]] },
  you: { page: [[10.2901, 10.1908], [73, 77]], here: [[11.25, 10.25], [73, 79]] },
};
{
  const DPR = 2.8125, O = 60;   // (the box at O, O: room for the silhouette's glow round it)
  const src = 'data:image/png;base64,' + fs.readFileSync(ART).toString('base64');
  const img = 'style="position:absolute;inset:0;width:100%;height:100%;object-fit:contain"';
  const pieces = {
    still: { file: path.join(RES, 'Characters', 'still', KEY + '.png.bytes'), html: `<div style="position:absolute;left:${O}px;top:${O}px;width:150px;height:150px"><img ${img} src="${src}"></div>` },
    sil: { file: path.join(RES, 'Characters', 'still', KEY + '-sil.png.bytes'), html: `<div style="position:absolute;left:${O}px;top:${O}px;width:150px;height:150px;filter:saturate(.3) brightness(.78) drop-shadow(0 0 8px rgba(255,255,255,.9))"><img ${img} src="${src}"></div>` },
    you: { file: path.join(RES, 'LevelPass', 'you', KEY + '.png.bytes'), html: `<div style="position:absolute;left:${O}px;top:${O}px;width:34px;height:34px;border-radius:50%;overflow:hidden"><img style="position:absolute;left:4%;top:6%;width:92%;height:92%;object-fit:contain" src="${src}"></div>` },
  };
  const page = await browser.newPage({ viewport: { width: 300, height: 300 }, deviceScaleFactor: DPR });
  const placed = {};
  for (const [k, P] of Object.entries(pieces)) {
    const png = await shot(page, P.html), t = trim(png);
    const at = [t.x - O * DPR, t.y - O * DPR], F = FIX[k];
    const a = [0, 1].map(i => F.page[1][i] / F.here[1][i]), b = [0, 1].map(i => F.page[0][i] - a[i] * F.here[0][i]);
    const size = [Math.round(t.w * a[0]), Math.round(t.h * a[1])];
    writePng(P.file, await resize(page, crop(png, t), size[0], size[1]));
    placed[k] = { at: [0, 1].map(i => Math.round((a[i] * at[i] + b[i]) * 1e4) / 1e4), size };
  }
  await page.close();
  const f = path.join(RES, 'Characters', 'characters.json'), text = fs.readFileSync(f, 'utf8'), L = JSON.parse(text);
  const s = L.stills.find(x => x.key === KEY);
  for (const k of Object.keys(placed)) Object.assign(s[k], placed[k]);
  fs.writeFileSync(f, JSON.stringify(L, null, 1) + (text.endsWith('\n') ? '\n' : ''));
  console.log('  ' + path.relative(REPO, f) + ' ' + JSON.stringify(placed));
}
await browser.close();
fs.rmSync(TMP, { recursive: true, force: true });

if (!process.argv.includes('--no-cards')) execFileSync('node', [path.join(HERE, 'export-creature-cards.mjs'), '--keys', KEY], { stdio: 'inherit' });
