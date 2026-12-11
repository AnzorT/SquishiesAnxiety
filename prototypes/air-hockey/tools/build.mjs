// Copies the game's rig engine (RiveRig + the squishies' drawings and moves) from the Dance Club build as ./rigs.js,
// with only the drawings the crowd needs (the fruits' and snacks' rigs fetch theirs: export/tripo/<key>/<key>-front.svg,
// from the rig's own file bundle, unity/Assets/Resources/Rig/files.bytes). node tools/build.mjs
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import zlib from 'node:zlib';
const P = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const src = fs.readFileSync(path.join(P, '../dance-club/dist/rigs.js'), 'utf8').split('\n');
if (!/^window\.DROP_DRAW=/.test(src[0])) throw new Error('unexpected first line of dance-club/dist/rigs.js');
// the crowd (index.html's CREW) and Mittens
const KEYS = ['mittens', 'bao', 'peachy', 'ribbit', 'tutti', 'pina', 'poppy', 'mallow', 'frybo', 'bean', 'kiwi'];
const FILES = JSON.parse(zlib.gunzipSync(fs.readFileSync(path.join(P, '../../unity/Assets/Resources/Rig/files.bytes'))).toString());
const DRAW = {}; for (const k of KEYS) { const f = FILES['export/tripo/' + k + '/' + k + '-front.svg']; if (f) DRAW[k] = f; }
console.log('drawings:', Object.keys(DRAW).join(' '));
// Dec 10 (owner: 'return the arm extension to mittens'): the Dance Club build hides every rig's arm tube; Mittens gets his back here
let nArm = 0; for (let i = 1; i < src.length; i++) src[i] = src[i].replace(/set\(E\.armT\[i\], 'opacity', 0\);/g, () => (nArm++, "set(E.armT[i], 'opacity', I.key === 'mittens' ? r2(SM((len - 7.5) / 5)) : 0);"));
if (!nArm) throw new Error('arm tube line not found in dance-club/dist/rigs.js');
src[0] = 'window.DROP_DRAW=' + JSON.stringify(DRAW) + ';window.DROP_ROSTER=[];';
fs.writeFileSync(path.join(P, 'rigs.js'), src.join('\n'));
console.log('rigs.js', (fs.statSync(path.join(P, 'rigs.js')).size / 1048576).toFixed(2) + ' MB');
