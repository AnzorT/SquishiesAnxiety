// Packs the park game ideas into dist/: the pages, kit.js (pointed at assets/ beside it) and only the repo assets the
// pages use (every squishy's body and faces in Kit.ROSTER, the Crib's rooms, files named as Kit.asset('...'), and
// the sounds in kit.js's SND table).
//   node tools/build.mjs
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
const P = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const REPO = path.resolve(P, '../..'), A = path.join(REPO, 'assets'), D = path.join(P, 'dist');
fs.rmSync(D, { recursive: true, force: true });
fs.mkdirSync(D, { recursive: true });
const pages = fs.readdirSync(P).filter(f => f.endsWith('.html'));
const kit = fs.readFileSync(path.join(P, 'kit.js'), 'utf8');
fs.writeFileSync(path.join(D, 'kit.js'), kit.replace("const BASE = '../../assets/';", "const BASE = 'assets/';"));
fs.copyFileSync(path.join(P, 'kit.css'), path.join(D, 'kit.css'));
const src = [kit, ...pages.map(f => fs.readFileSync(path.join(P, f), 'utf8'))].join('\n');
for (const f of pages) fs.copyFileSync(path.join(P, f), path.join(D, f));
fs.cpSync(path.join(P, 'posters'), path.join(D, 'posters'), { recursive: true });
const need = new Set();
const roster = kit.match(/const ROSTER = '([^']+)'/)[1].split(' ');
const moods = new Set(['idle', ...[...src.matchAll(/['"](happy|sad)['"]/g)].map(m => m[1])]);
for (const k of roster) { need.add('stack/' + k + '.webp'); for (const m of moods) need.add('squishdoku/heads/' + k + '-' + m + '.webp'); }
// the rooms: all of them (some pages build their names, e.g. Kit.room(r + '-over-day'))
for (const f of fs.readdirSync(path.join(A, 'crib/rooms'))) need.add('crib/rooms/' + f);
for (const m of src.matchAll(/Kit\.asset\(\s*'([^']+)'\s*\)/g)) need.add(m[1]);
for (const m of kit.matchAll(/'(audio\/[^']+\.(?:wav|mp3))'/g)) need.add(m[1]);
let bytes = 0, missing = [];
for (const f of need) {
  const from = path.join(A, f);
  if (!fs.existsSync(from)) { missing.push(f); continue; }
  fs.mkdirSync(path.dirname(path.join(D, 'assets', f)), { recursive: true });
  fs.copyFileSync(from, path.join(D, 'assets', f)); bytes += fs.statSync(from).size;
}
if (missing.length) console.warn('missing:', missing.join(', '));
console.log(pages.length + ' pages, ' + (need.size - missing.length) + ' assets, ' + (bytes / 1048576).toFixed(1) + ' MB -> dist/');
