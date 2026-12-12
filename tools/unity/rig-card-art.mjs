// Every creature card's creature, drawn from the rig the app runs (2026-12-08, the user: "the character cards are not
// updated with the new designs of the characters").
//
// The cards' creatures (tools/cards/art/<key>.svg|png) were the designer's art and the prototype's export/tripo pictures.
// The rigs have moved on since (the V7 characters, the model fixes: Bunbun's cheese, Cakey's icing, Chronoshade's cape,
// Phantasm's robe, Octo, Jelli, Toco ...), so a card showed a creature that no longer looked like the one on the stage.
// This writes each creature's art as the compiled rig's own markup (tools/unity/rig-test `svgdump`: at rest, facing you,
// border look 0 = the design's "Look Off"), as frybo-stills.mjs does for Frybo, but kept as SVG (~40 KB a creature, not a
// 600 KB PNG):
//   - no ground shadow (the card has its own floor),
//   - with the fabric grain the old art had (the app takes it off the live rigs: webgame/build.mjs noGrain). The generic
//     rigs carry it as a filter switched off (`<g filter="none">`); the Pet Shop rigs point an feImage at the app's tile
//     ("grain" = Resources/Creatures/grain-tile), which a picture can't load, so it goes back to the noise it was baked
//     from (rive-rig.js fabricFx: "a pre-baked seamless noise tile, same look": 2 octaves, alpha 0.2),
//   - the art's 0..100 square at 1024 px, as the old SVGs.
// Frybo is left to frybo-stills.mjs (it also draws his other still pictures). Then every card is made again
// (export-creature-cards.mjs: the Characters row, locked, the loading deal, the chest reveal).
//   npm i --no-save playwright upng-js      (or NODE_PATH to a folder that has them; export-creature-cards needs them)
//   node tools/unity/rig-card-art.mjs [--no-build] [--no-cards] [--keys a,b]
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const HERE = path.dirname(fileURLToPath(import.meta.url));
const REPO = path.resolve(HERE, '../..');
const RES = path.join(REPO, 'unity', 'Assets', 'Resources');
const ART = path.join(REPO, 'tools', 'cards', 'art');
const SKIP = new Set(['frybo']);   // frybo-stills.mjs
const arg = n => { const i = process.argv.indexOf(n); return i < 0 ? null : process.argv[i + 1]; };

const roster = JSON.parse(fs.readFileSync(path.join(RES, 'Screens', 'roster.json'), 'utf8')).creatures.map(c => c.key);
const keys = (arg('--keys') ? arg('--keys').split(',') : roster).filter(k => !SKIP.has(k));

// ---- the markup from the compiled rig ----------------------------------------------------------------------------------
const RT = path.join(HERE, 'rig-test'), BIN = path.join(RT, 'bin', 'Release', 'net8.0');
const env = { ...process.env, DOTNET_ROLL_FORWARD: process.env.DOTNET_ROLL_FORWARD || 'Major' };   // (net8.0 on a newer .NET)
if (!process.argv.includes('--no-build')) execFileSync('dotnet', ['build', '-c', 'Release', '-v', 'q', '-nologo', '-o', BIN], { cwd: RT, env, stdio: ['ignore', 'ignore', 'inherit'] });
const TMP = fs.mkdtempSync(path.join(os.tmpdir(), 'rig-card-art-'));
execFileSync('dotnet', [path.join(BIN, 'RigTest.dll'), 'svgdump', TMP, keys.join(','), '0'], { cwd: RT, env, stdio: ['ignore', 'ignore', 'inherit'] });

const NOISE = '<feTurbulence type="fractalNoise" baseFrequency="1.5" numOctaves="2" seed="7"></feTurbulence>'
  + '<feColorMatrix values="0 0 0 0 0  0 0 0 0 0  0 0 0 0 0  0 0 0 0.2 0"></feColorMatrix>';
function cardArt(key, svg) {
  const root = /^<svg viewBox="0 0 100 100" width="100%" height="100%" style="[^"]*"/;
  if (!root.test(svg)) throw new Error(`${key}: the rig markup's root changed: ${svg.slice(0, 120)}`);
  // (a picture must be XML: Dunkie's bite uses xlink:href, which the page's HTML never declares)
  svg = svg.replace(root, '<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" viewBox="0 0 100 100" width="1024" height="1024"');
  svg = svg.replace(/<ellipse fill="#6a1b9a" opacity="[0-9.]+"[^>]*>(<\/ellipse>)?/, '');   // its ground shadow
  const ft = (svg.match(/<filter id="(ft_[^"]+)"/) || [])[1];
  if (ft) svg = svg.replace(/<g filter="none">/g, `<g filter="url(#${ft})">`);                // generic rig: grain on
  svg = svg.replace(/<feImage href="grain"[^>]*>(<\/feImage>)?/g, NOISE);                      // Pet Shop rig: the tile's noise
  if (/href="grain"/.test(svg)) throw new Error(`${key}: a grain reference is left`);
  if (!ft && !/feTurbulence/.test(svg)) console.warn(`  ${key}: no grain found in its markup`);
  return svg;
}

let n = 0, bytes = 0;
for (const key of keys) {
  const f = path.join(TMP, `${key}-look0.svg`);
  if (!fs.existsSync(f)) throw new Error(`${key}: rig-test wrote no markup`);
  const svg = cardArt(key, fs.readFileSync(f, 'utf8'));
  if (svg.length < 2000) throw new Error(`${key}: the rig drew nothing (${svg.length} chars; is webgame/test/out/unity-webgame there?)`);
  fs.writeFileSync(path.join(ART, key + '.svg'), svg);
  fs.rmSync(path.join(ART, key + '.png'), { force: true });   // (the card kit takes an .svg first; no stale picture)
  n++; bytes += svg.length;
}
fs.rmSync(TMP, { recursive: true, force: true });
console.log(`  tools/cards/art: ${n} creatures from their rigs, ${(bytes / 1048576).toFixed(1)} MB`);

if (!process.argv.includes('--no-cards')) execFileSync('node', [path.join(HERE, 'export-creature-cards.mjs'), ...(arg('--keys') ? ['--keys', keys.join(',')] : [])], { stdio: 'inherit' });
