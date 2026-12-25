// The speaker stacks in the round room's front corners (the user, 2026-12-02: "make the speakers bigger than the
// characters"; each "tilted ... facing according to the right and left corner where each one stands"): each tier's Club
// Audio piece drawn by the house's own 3D drawing code (tools/unity/house/draw-front.mjs, at the house camera's 38
// degrees), turned in toward the floor (the left one 30 degrees, the right one 330: a 3/4 view, front and one side, the
// two mirrored), cut to one unit where the piece is a set (tier 3: a line-array tower on its sub; tier 5: one tower).
// The house can't draw them that big in the room (it caps a speaker at 1.5x), so the game draws them as pieces of their
// own over the room picture (src/rooms has none).
//   node tools/speakers.mjs      -> src/art/speaker<tier><L|R>.svg (each viewBox the cut), src/art/speakers.json
import fs from 'node:fs';
import path from 'node:path';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
const HERE = path.dirname(fileURLToPath(import.meta.url)), P = path.resolve(HERE, '..'), REPO = path.resolve(P, '../..');
// each tier's piece, and the left one's cut in the drawing's own units ([x, y, w, h]; null: the whole piece); the right
// one's cut is its mirror
const T = {
  1: { id: 'CLB-002', cut: null },
  2: { id: 'CLB-022', cut: null },
  3: { id: 'CLB-042', cut: [-128, -82, 79, 135] },
  4: { id: 'CLB-062', cut: null },
  5: { id: 'CLB-082', cut: [-71, -90, 41, 113] },
};
const tmp = fs.mkdtempSync(path.join(process.env.TMPDIR || '/tmp', 'speakers-'));
const specs = Object.values(T).flatMap(t => [t.id + ':30', t.id + ':330']);
execFileSync('node', [path.join(REPO, 'tools/unity/house/draw-front.mjs'), tmp, ...specs], { env: Object.assign({}, process.env, { ANG: '38' }), stdio: ['ignore', 'ignore', 'inherit'] });
const out = path.join(P, 'src/art'); fs.mkdirSync(out, { recursive: true });
const meta = {};
for (const [t, s] of Object.entries(T)) {
  for (const [side, rot] of [['L', 30], ['R', 330]]) {
    const svg = fs.readFileSync(path.join(tmp, `${s.id}_${rot}.svg`), 'utf8'), bb = JSON.parse(fs.readFileSync(path.join(tmp, `${s.id}_${rot}.json`), 'utf8')).bb;
    let c = s.cut ? s.cut.slice() : bb.map(v => Math.round(v * 10) / 10);
    if (s.cut && side === 'R') c[0] = -(c[0] + c[2]);
    const box = c.map(v => +v.toFixed(1));
    fs.writeFileSync(path.join(out, `speaker${t}${side}.svg`), svg.replace(/^<svg[^>]*>/, `<svg xmlns="http://www.w3.org/2000/svg" viewBox="${box.join(' ')}" width="${Math.round(box[2] * 4)}" height="${Math.round(box[3] * 4)}">`));
    meta[t + side] = { piece: s.id, rot, box };
  }
}
fs.writeFileSync(path.join(out, 'speakers.json'), JSON.stringify(meta, null, 1) + '\n');
fs.rmSync(tmp, { recursive: true, force: true });
console.log('src/art: ' + Object.keys(meta).map(k => 'speaker' + k + '.svg').join(' '));
