// Dance Machine's own copy of the rig engine: ../dance-club/dist/rigs.js (RiveRig + the squishies' drawings and moves) with
// only the drawings this page needs, and with NO arm tube for anyone (the owner, 2026-12-10: the dancers have no arm extensions;
// ../air-hockey/rigs.js keeps the tube for Mittens only, this one doesn't). node tools/build.mjs
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import zlib from 'node:zlib';
const P = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const src = fs.readFileSync(path.join(P, '../dance-club/dist/rigs.js'), 'utf8').split('\n');
if (!/^window\.DROP_DRAW=/.test(src[0])) throw new Error('unexpected first line of dance-club/dist/rigs.js');
// the dancers (Mittens, Bao) and the crowd (the mockup's)
const KEYS = ['mittens', 'bao', 'pina', 'poppy', 'mallow', 'frybo', 'bean', 'kiwi'];
const FILES = JSON.parse(zlib.gunzipSync(fs.readFileSync(path.join(P, '../../unity/Assets/Resources/Rig/files.bytes'))).toString());
const DRAW = {}; for (const k of KEYS) { const f = FILES['export/tripo/' + k + '/' + k + '-front.svg']; if (f) DRAW[k] = f; }
console.log('drawings:', Object.keys(DRAW).join(' '));
// dance-club's build already hides the arm tube of every rig (set(E.armT[i], 'opacity', 0)): check it is still so
let nTube = 0, nShown = 0;
for (let i = 1; i < src.length; i++) { if (/set\(E\.armT\[i\], 'opacity', 0\);/.test(src[i])) nTube++; if (/set\(E\.armT\[i\], 'opacity', [^0]/.test(src[i])) nShown++; }
if (!nTube || nShown) throw new Error('the arm tube is not hidden everywhere in dance-club/dist/rigs.js (' + nTube + ' hidden, ' + nShown + ' shown)');
src[0] = 'window.DROP_DRAW=' + JSON.stringify(DRAW) + ';window.DROP_ROSTER=[];';
fs.writeFileSync(path.join(P, 'rigs.js'), src.join('\n'));
console.log('rigs.js', (fs.statSync(path.join(P, 'rigs.js')).size / 1048576).toFixed(2) + ' MB');
