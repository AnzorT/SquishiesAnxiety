// Packs Bubble Scrub into pages that open anywhere:
//   ../index.html          one file (the rigs, the bathroom, the game inline): open it in a browser
//   ../dist/artifact.html  the same as a hosted page's body, with ../dist/rigs.js beside it
//   node tools/build.mjs
// The rigs (RiveRig and its creatures and moves) are the ones prototypes/sleepover/index.html carries; the bathroom's
// layers are src/art (tools/unity/bedroom-test bathart: the Unity mock-ups' drawing).
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
const HERE = path.dirname(fileURLToPath(import.meta.url)), P = path.resolve(HERE, '..');
const rd = f => fs.readFileSync(f, 'utf8'), esc = s => s.replace(/<\/script/gi, '<\\/script');
const sleep = rd(path.join(P, '../sleepover/index.html'));
const scripts = [...sleep.matchAll(/<script>([\s\S]*?)<\/script>/g)].map(m => m[1]);
// the rig's scripts: Bao's drawing (fetched), RiveRig, the generic rig, the pet shop's, the moves (the first six)
const rigs = scripts.filter(s => /window\.fetch=u=>\/bao-front|Squish Squad Rive-style rig|Generic Rive-style renderer|Pet Shop creatures|9 new Pet Shop creatures|Mittens move library/.test(s.slice(0, 400)));
if (rigs.length !== 6) throw new Error('expected 6 rig scripts in ../sleepover/index.html, found ' + rigs.length);
const art = {}; for (const [k, f] of [['shower', 'shower'], ['tubBack', 'tub-back'], ['tubFront', 'tub-front'], ['taps', 'taps']]) art[k] = rd(path.join(P, 'src/art', f + '.svg'));
const artJs = 'window.BATH_ART=' + JSON.stringify(art) + ';';
// the bathroom at each renovation tier (src/rooms: tools/unity/house-test kitchenbg tier<n>.json): inline in the one-file
// page, beside the hosted one
const tiers = [1, 2, 3, 4, 5].filter(t => fs.existsSync(path.join(P, 'src/rooms/tier' + t + '.jpg')));   // (those drawn so far)
const roomsInline = 'window.BATH_ROOMS={' + tiers.map(t => t + ':"data:image/jpeg;base64,' + fs.readFileSync(path.join(P, 'src/rooms/tier' + t + '.jpg')).toString('base64') + '"').join(',') + '};';
const roomsLinked = 'window.BATH_ROOMS={' + tiers.map(t => t + ':"rooms/tier' + t + '.jpg"').join(',') + '};';
const page = rd(path.join(P, 'src/page.html')), game = rd(path.join(P, 'src/game.js'));
const one = '<!DOCTYPE html>\n<html lang="en"><head><meta charset="utf-8">\n' + page + '\n' + rigs.map(s => '<script>' + esc(s) + '</script>').join('\n') + '\n<script>' + esc(artJs + roomsInline) + '</script>\n<script>' + esc(game) + '</script>\n</html>\n';
fs.writeFileSync(path.join(P, 'index.html'), one);
fs.mkdirSync(path.join(P, 'dist'), { recursive: true });
fs.writeFileSync(path.join(P, 'dist/rigs.js'), rigs.join(';\n'));
fs.writeFileSync(path.join(P, 'dist/artifact.html'), page + '\n<script src="rigs.js"></script>\n<script>' + esc(artJs + roomsLinked) + '</script>\n<script>' + esc(game) + '</script>\n');
fs.mkdirSync(path.join(P, 'dist/rooms'), { recursive: true });
for (const t of tiers) fs.copyFileSync(path.join(P, 'src/rooms/tier' + t + '.jpg'), path.join(P, 'dist/rooms/tier' + t + '.jpg'));
console.log('index.html', (one.length / 1048576).toFixed(2) + ' MB; dist/rigs.js', (fs.statSync(path.join(P, 'dist/rigs.js')).size / 1048576).toFixed(2) + ' MB');
