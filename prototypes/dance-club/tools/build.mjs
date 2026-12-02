// Packs Drop the Beat into pages that open anywhere:
//   ../index.html          one file (the fonts, the rigs, the Dance Room, the game inline): open it in a browser
//   ../dist/artifact.html  the same as a hosted page's body, with ../dist/rigs.js and ../dist/rooms/ beside it
//   node tools/build.mjs
// The rigs (RiveRig and its creatures and moves, each creature's own dance among them) are the ones
// prototypes/sleepover/index.html carries, as Bubble Scrub takes them; the fonts are the app's (Sleepover's build).
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
const HERE = path.dirname(fileURLToPath(import.meta.url)), P = path.resolve(HERE, '..'), REPO = path.resolve(P, '../..');
const rd = f => fs.readFileSync(f, 'utf8'), b64 = f => fs.readFileSync(f).toString('base64'), esc = s => s.replace(/<\/script/gi, '<\\/script');
const sleep = rd(path.join(P, '../sleepover/index.html'));
const scripts = [...sleep.matchAll(/<script>([\s\S]*?)<\/script>/g)].map(m => m[1]);
// the rig's scripts: Bao's drawing (fetched), RiveRig, the generic rig, the pet shop's, the moves (the first six)
const rigs = scripts.filter(s => /window\.fetch=u=>\/bao-front|Squish Squad Rive-style rig|Generic Rive-style renderer|Pet Shop creatures|9 new Pet Shop creatures|Mittens move library/.test(s.slice(0, 400)));
if (rigs.length !== 6) throw new Error('expected 6 rig scripts in ../sleepover/index.html, found ' + rigs.length);
const FONT = path.join(REPO, 'android/app/src/main/assets/chest/fonts');
const fonts = { FREDOKA: 'data:font/ttf;base64,' + b64(path.join(FONT, 'Fredoka_700Bold.ttf')), NUNITO: 'data:font/ttf;base64,' + b64(path.join(FONT, 'Nunito_800ExtraBold.ttf')) };
const fontsLinked = { FREDOKA: 'fonts/Fredoka_700Bold.ttf', NUNITO: 'fonts/Nunito_800ExtraBold.ttf' };
// the Dance Room at each renovation tier (src/rooms: tools/unity/house-test kitchenbg tier<n>.json): inline in the
// one-file page, beside the hosted one
const tiers = [1, 2, 3, 4, 5].filter(t => fs.existsSync(path.join(P, 'src/rooms/tier' + t + '.jpg')));   // (those drawn so far)
const roomsInline = 'window.DROP_ROOMS={' + tiers.map(t => t + ':"data:image/jpeg;base64,' + b64(path.join(P, 'src/rooms/tier' + t + '.jpg')) + '"').join(',') + '};';
const roomsLinked = 'window.DROP_ROOMS={' + tiers.map(t => t + ':"rooms/tier' + t + '.jpg"').join(',') + '};';
const page = f => { let h = rd(path.join(P, 'src/page.html')); for (const k in f) h = h.split('%%' + k + '%%').join(f[k]); return h; };
const code = ['engine.js', 'music.js', 'game.js'].map(f => '<script>' + esc(rd(path.join(P, 'src', f))) + '</script>').join('\n');
const one = '<!DOCTYPE html>\n<html lang="en"><head><meta charset="utf-8">\n' + page(fonts) + '\n' + rigs.map(s => '<script>' + esc(s) + '</script>').join('\n') + '\n<script>' + esc(roomsInline) + '</script>\n' + code + '\n</html>\n';
fs.writeFileSync(path.join(P, 'index.html'), one);
fs.mkdirSync(path.join(P, 'dist/rooms'), { recursive: true }); fs.mkdirSync(path.join(P, 'dist/fonts'), { recursive: true });
fs.writeFileSync(path.join(P, 'dist/rigs.js'), rigs.join(';\n'));
fs.writeFileSync(path.join(P, 'dist/artifact.html'), page(fontsLinked) + '\n<script src="rigs.js"></script>\n<script>' + esc(roomsLinked) + '</script>\n' + code + '\n');
for (const t of tiers) fs.copyFileSync(path.join(P, 'src/rooms/tier' + t + '.jpg'), path.join(P, 'dist/rooms/tier' + t + '.jpg'));
for (const f of ['Fredoka_700Bold.ttf', 'Nunito_800ExtraBold.ttf']) fs.copyFileSync(path.join(FONT, f), path.join(P, 'dist/fonts', f));
console.log('index.html', (one.length / 1048576).toFixed(2) + ' MB (tiers ' + tiers.join(', ') + '); dist/rigs.js', (fs.statSync(path.join(P, 'dist/rigs.js')).size / 1048576).toFixed(2) + ' MB');
