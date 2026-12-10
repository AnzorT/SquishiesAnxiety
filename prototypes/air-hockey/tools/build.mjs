// Copies the game's rig engine (RiveRig + the squishies' drawings and moves) from the Dance Club build as ./rigs.js,
// without the Pet Shop drawing data (only Mittens is used here). node tools/build.mjs
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
const P = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const src = fs.readFileSync(path.join(P, '../dance-club/dist/rigs.js'), 'utf8').split('\n');
if (!/^window\.DROP_DRAW=/.test(src[0])) throw new Error('unexpected first line of dance-club/dist/rigs.js');
src[0] = 'window.DROP_DRAW={};window.DROP_ROSTER=[];';
fs.writeFileSync(path.join(P, 'rigs.js'), src.join('\n'));
console.log('rigs.js', (fs.statSync(path.join(P, 'rigs.js')).size / 1048576).toFixed(2) + ' MB');
