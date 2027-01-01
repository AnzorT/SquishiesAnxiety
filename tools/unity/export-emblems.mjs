// The groups' emblems (the cards' medallion pictures: tools/cards/creature-cards.js emblemArt) as SVG markup about 0, 0,
// the medallion's disc 40 across its middle: unity/Assets/Scripts/Menu/GroupEmblems.cs, for the Characters page's buttons.
//   node tools/unity/export-emblems.mjs
import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';

const REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
const file = path.join(REPO, 'tools/cards/creature-cards.js'), want = 'module.exports = API;';
const src = fs.readFileSync(file, 'utf8');
if (!src.includes(want)) throw new Error('creature-cards.js: no ' + want);
const m = { exports: {} };
new Function('module', 'exports', 'require', src.replace(want, 'module.exports = { emblemArt };'))(m, m.exports, createRequire(file));
const short = s => s.replace(/-?\d+\.\d{3,}/g, n => String(Math.round(n * 100) / 100));
const keys = ['snack', 'fruit', 'ocean', 'pet', 'forest', 'sky', 'dream', 'bakery', 'heroes', 'elemental', 'spooky'];
const out = `// Made by tools/unity/export-emblems.mjs from the cards' own pictures (tools/cards/creature-cards.js): don't edit.
namespace SquishSquad.Menu
{
    /// <summary>The groups' emblems as the cards' medallions have them: SVG markup about 0, 0 (the white disc: radius 40).</summary>
    public static class GroupEmblems
    {
        public static string Of(string set)
        {
            switch (set)
            {
${keys.map(k => `                case "${k}": return ${JSON.stringify(short(m.exports.emblemArt(k, 0, 0, 45))).replace(/\\"/g, '\\"')};`).join('\n')}
                default: return "";
            }
        }
    }
}
`;
fs.writeFileSync(path.join(REPO, 'unity/Assets/Scripts/Menu/GroupEmblems.cs'), out);
