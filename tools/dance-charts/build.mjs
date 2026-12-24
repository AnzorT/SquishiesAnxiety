// preview.html from preview.src.html and analyze.mjs (inlined as it is, so the page needs nothing beside it and opens from
// the disk). With --demo, a song inside the page too (its "The game's own song" button, and opened at once).
//   node tools/dance-charts/build.mjs                                       -> tools/dance-charts/preview.html
//   node tools/dance-charts/build.mjs --demo song.mp3 --title "Bubblegum Bop" -o out.html
import fs from 'node:fs'; import path from 'node:path'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url));
const a = process.argv.slice(2);
let out = path.join(here, 'preview.html'), demo = null, title = null;
for (let i = 0; i < a.length; i++) { if (a[i] === '-o') out = path.resolve(a[++i]); else if (a[i] === '--demo') demo = path.resolve(a[++i]); else if (a[i] === '--title') title = a[++i]; }
let html = fs.readFileSync(path.join(here, 'preview.src.html'), 'utf8');
const lib = fs.readFileSync(path.join(here, 'analyze.mjs'), 'utf8');
if (/<\/script/i.test(lib)) throw new Error('analyze.mjs holds a closing script tag');
const put = (mark, text) => { if (!html.includes(mark)) throw new Error('no ' + mark + ' in preview.src.html'); html = html.replace(mark, () => text); };
put('// @@ANALYZE@@', '// ---- analyze.mjs, as it is ----\n' + lib + '// ---- the page ----');
put('/*@@DEMO@@*/null', demo ? JSON.stringify({ title: title || path.basename(demo).replace(/\.[^.]+$/, ''), data: fs.readFileSync(demo).toString('base64') }) : 'null');
fs.writeFileSync(out, html);
console.log(path.relative(process.cwd(), out) + ': ' + (fs.statSync(out).size / 1024).toFixed(0) + ' KB' + (demo ? ', with ' + path.basename(demo) : ''));
