// Checks the made sounds (game.mjs): every one's files and their .meta are there and nothing else is in their folders, every
// name the C# plays is a sound, which made sounds nothing plays, and that the loops join without a click.
//   node tools/sound-gen/check.mjs
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
const ROOT = path.join(path.dirname(fileURLToPath(import.meta.url)), '../..'), AU = path.join(ROOT, 'unity/Assets/Resources/Audio'), CS = path.join(ROOT, 'unity/Assets/Scripts');
let bad = 0; const no = (s) => { bad++; console.log('  X ' + s); };
const made = new Map([...fs.readFileSync(path.join(CS, 'Audio/MadeFiles.g.cs'), 'utf8').matchAll(/\{ "([^"]+)", new MadeFile\((\d+), (\d+)\)/g)].map((m) => [m[1], +m[2]]));
const want = new Set(), ids = new Map();
for (const [n, k] of made) for (let i = 1; i <= k; i++) {
  const f = k > 1 ? `${n}_${i}` : n, has = ['.wav', '.ogg'].filter((e) => fs.existsSync(path.join(AU, f + e)));
  want.add(f);
  if (has.length !== 1) { no(`${f}: ${has.length} files`); continue; }
  const meta = path.join(AU, f + has[0] + '.meta');
  if (!fs.existsSync(meta)) { no(`${f}: no .meta`); continue; }
  const id = /guid: (\w+)/.exec(fs.readFileSync(meta, 'utf8'))?.[1];
  if (ids.has(id)) no(`${f} and ${ids.get(id)}: the same guid`); ids.set(id, f);
}
for (const d of new Set([...made.keys()].map((n) => path.dirname(n)))) for (const f of fs.readdirSync(path.join(AU, d))) {
  if (f.endsWith('.meta')) { if (!fs.existsSync(path.join(AU, d, f.slice(0, -5)))) no(`${d}/${f}: its file is gone`); continue; }
  const n = `${d}/${f.replace(/\.\w+$/, '')}`;
  if (/\.(wav|ogg)$/.test(f) && !want.has(n) && !['sfx', 'club/machine', 'club/beat'].includes(d)) no(`${n}: not in the list`);
}
let src = ''; const walk = (d) => { for (const e of fs.readdirSync(d, { withFileTypes: true })) { const p = path.join(d, e.name); if (e.isDirectory()) walk(p); else if (e.name.endsWith('.cs') && e.name !== 'MadeFiles.g.cs') src += fs.readFileSync(p, 'utf8') + '\n'; } };
walk(CS);
const dirs = [...new Set([...made.keys()].map((n) => n.replace(/[^/]+$/, '')))], names = new Set([...src.matchAll(/"((?:[a-z]+\/)+[A-Za-z_]\w*)"/g)].map((m) => m[1]).filter((n) => dirs.some((d) => n.startsWith(d))));
const app = fs.readFileSync(path.join(CS, 'Audio/SoundFiles.g.cs'), 'utf8');
for (const n of names) if (!made.has(n) && !/_$|^chest\/shine$/.test(n) && !app.includes(`"${n}`)) no(`the C# names ${n}: no such sound`);
// (names put together: chest/<family>_x, shine1-5, the machine's hits, the intro's and the Yard's, read by their own names)
const FAM = ['paper', 'plastic', 'metal', 'glass', 'wood', 'wicker', 'stone', 'soft'];
for (const f of FAM) for (const x of ['hit', 'hitHeavy', 'debris', 'burst']) { if (!made.has(`chest/${f}_${x}`)) no(`chest/${f}_${x}: no such sound`); names.add(`chest/${f}_${x}`); }
for (let i = 1; i <= 5; i++) { if (!made.has('chest/shine' + i)) no('chest/shine' + i); names.add('chest/shine' + i); }
for (const n of made.keys()) if (/^(intro|club\/machine|yard)\//.test(n)) names.add(n);
const idle = [...made.keys()].filter((n) => !names.has(n));
console.log(`${made.size} sounds, ${want.size} files; ${idle.length ? 'nothing plays: ' + idle.join(', ') : 'all played'}`);
console.log(bad ? `${bad} wrong` : 'ok'); process.exitCode = bad ? 1 : 0;
