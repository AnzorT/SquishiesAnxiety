// Packs Drop the Beat into pages that open anywhere:
//   ../index.html          one file (the fonts, the rigs, the Dance Room, the game inline): open it in a browser
//   ../dist/artifact.html  the same as a hosted page's body, with ../dist/rigs.js and ../dist/rooms/ beside it
//   node tools/build.mjs
// The rigs (RiveRig and its creatures and moves, each creature's own dance among them) are the ones
// prototypes/sleepover/index.html carries, as Bubble Scrub takes them; the fonts are the app's (Sleepover's build).
import fs from 'node:fs';
import zlib from 'node:zlib';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
const HERE = path.dirname(fileURLToPath(import.meta.url)), P = path.resolve(HERE, '..'), REPO = path.resolve(P, '../..');
const rd = f => fs.readFileSync(f, 'utf8'), b64 = f => fs.readFileSync(f).toString('base64'), esc = s => s.replace(/<\/script/gi, '<\\/script');
const sleep = rd(path.join(P, '../sleepover/index.html'));
const scripts = [...sleep.matchAll(/<script>([\s\S]*?)<\/script>/g)].map(m => m[1]);
// the rig's scripts: the drawings' fetch (replaced below), RiveRig, the generic rig, the pet shop's, the moves (the first six)
const rigs = scripts.filter(s => /window\.fetch=u=>\/bao-front|Squish Squad Rive-style rig|Generic Rive-style renderer|Pet Shop creatures|9 new Pet Shop creatures|Mittens move library/.test(s.slice(0, 400)));
if (rigs.length !== 6) throw new Error('expected 6 rig scripts in ../sleepover/index.html, found ' + rigs.length);
// the sketch's roster (the player's squishies, "own N" on the first card: the first N): the other house games' squad, then
// more of the house's roster (house-cat.json, its order). The Pet Shop rigs fetch their drawings
// (export/tripo/<key>/<key>-front.svg): those come from the rig's own file bundle (unity/Assets/Resources/Rig/files.bytes)
// and are served from the page, in place of Sleepover's shim that only had Bao's
const HOUSE = JSON.parse(rd(path.join(REPO, 'unity/Assets/Resources/House/house-cat.json'))).roster;
const FILES = JSON.parse(zlib.gunzipSync(fs.readFileSync(path.join(REPO, 'unity/Assets/Resources/Rig/files.bytes'))).toString());
const SQUAD = ['mittens', 'nibbles', 'biscuit', 'duchess', 'bao', 'truffle', 'quill', 'ribbit'];
const MORE = process.env.DB_ALL ? HOUSE.map(r => r.key).filter(k => SQUAD.indexOf(k) < 0) : JSON.parse(rd(path.join(P, 'src/roster.json')));
const ROSTER = SQUAD.concat(MORE).map(k => ({ key: k, name: (HOUSE.find(r => r.key === k) || { name: k[0].toUpperCase() + k.slice(1) }).name }));
const DRAW = {}; for (const r of ROSTER) { const f = FILES['export/tripo/' + r.key + '/' + r.key + '-front.svg']; if (f) DRAW[r.key] = f; }
rigs[0] = 'window.DROP_DRAW=' + JSON.stringify(DRAW) + ';window.DROP_ROSTER=' + JSON.stringify(ROSTER) + ';\n' +
  'window.fetch=u=>{const m=/\\/([a-z0-9]+)-front\\.svg/.exec(String(u));return m&&window.DROP_DRAW[m[1]]!=null?Promise.resolve({ok:true,status:200,text:()=>Promise.resolve(window.DROP_DRAW[m[1]])}):Promise.reject(new TypeError("no network"));};';
const FONT = path.join(REPO, 'android/app/src/main/assets/chest/fonts');
const fonts = { FREDOKA: 'data:font/ttf;base64,' + b64(path.join(FONT, 'Fredoka_700Bold.ttf')), NUNITO: 'data:font/ttf;base64,' + b64(path.join(FONT, 'Nunito_800ExtraBold.ttf')) };
const fontsLinked = { FREDOKA: 'fonts/Fredoka_700Bold.ttf', NUNITO: 'fonts/Nunito_800ExtraBold.ttf' };
// the Dance Room at each renovation tier (src/rooms: tools/unity/house-test kitchenbg tier<n>.json): inline in the
// one-file page, beside the hosted one
const tiers = [1, 2, 3, 4, 5].filter(t => fs.existsSync(path.join(P, 'src/rooms/tier' + t + '.jpg')));   // (those drawn so far)
const roomsInline = 'window.DROP_ROOMS={' + tiers.map(t => t + ':"data:image/jpeg;base64,' + b64(path.join(P, 'src/rooms/tier' + t + '.jpg')) + '"').join(',') + '};';
const roomsLinked = 'window.DROP_ROOMS={' + tiers.map(t => t + ':"rooms/tier' + t + '.jpg"').join(',') + '};';
// the speaker stacks (src/art: tools/speakers.mjs): inline in the one-file page, beside the hosted one
const SPK = JSON.parse(rd(path.join(P, 'src/art/speakers.json')));
const spkJs = linked => 'window.DROP_SPEAKERS={' + [1, 2, 3, 4, 5].map(t => t + ':{' + ['L', 'R'].map(sd => `${sd}:{box:${JSON.stringify(SPK[t + sd].box)},src:${JSON.stringify(linked ? 'art/speaker' + t + sd + '.svg' : 'data:image/svg+xml;base64,' + b64(path.join(P, 'src/art/speaker' + t + sd + '.svg')))}}`).join(',') + '}').join(',') + '};';
const page = f => { let h = rd(path.join(P, 'src/page.html')); for (const k in f) h = h.split('%%' + k + '%%').join(f[k]); return h; };
const code = ['engine.js', 'music.js', 'game.js'].map(f => '<script>' + esc(rd(path.join(P, 'src', f))) + '</script>').join('\n');
const one = '<!DOCTYPE html>\n<html lang="en"><head><meta charset="utf-8">\n' + page(fonts) + '\n' + rigs.map(s => '<script>' + esc(s) + '</script>').join('\n') + '\n<script>' + esc(roomsInline + spkJs(false)) + '</script>\n' + code + '\n</html>\n';
fs.writeFileSync(path.join(P, 'index.html'), one);
fs.mkdirSync(path.join(P, 'dist/rooms'), { recursive: true }); fs.mkdirSync(path.join(P, 'dist/fonts'), { recursive: true });
fs.writeFileSync(path.join(P, 'dist/rigs.js'), rigs.join(';\n'));
fs.writeFileSync(path.join(P, 'dist/artifact.html'), page(fontsLinked) + '\n<script src="rigs.js"></script>\n<script>' + esc(roomsLinked + spkJs(true)) + '</script>\n' + code + '\n');
for (const t of tiers) fs.copyFileSync(path.join(P, 'src/rooms/tier' + t + '.jpg'), path.join(P, 'dist/rooms/tier' + t + '.jpg'));
fs.mkdirSync(path.join(P, 'dist/art'), { recursive: true });
for (const f of fs.readdirSync(path.join(P, 'src/art'))) if (f.endsWith('.svg')) fs.copyFileSync(path.join(P, 'src/art', f), path.join(P, 'dist/art', f));
for (const f of ['Fredoka_700Bold.ttf', 'Nunito_800ExtraBold.ttf']) fs.copyFileSync(path.join(FONT, f), path.join(P, 'dist/fonts', f));
console.log('index.html', (one.length / 1048576).toFixed(2) + ' MB (tiers ' + tiers.join(', ') + '); dist/rigs.js', (fs.statSync(path.join(P, 'dist/rigs.js')).size / 1048576).toFixed(2) + ' MB');
