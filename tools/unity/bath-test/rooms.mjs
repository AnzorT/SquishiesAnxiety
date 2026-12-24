// Bubble Scrub's bathroom at each renovation tier, for Unity (unity/Assets/Resources/Bath/room-1..5.jpg, 2340 x 1080: the
// sketch's 1170 x 540 stage at 2x): the sketch's own room specs (prototypes/bubble-scrub/src/rooms/tier<n>.json: the
// house's walls, floor, ceiling and that tier's pieces) drawn by the house (tools/unity/house-test kitchenbg) at twice
// the size, then made JPEGs (Chrome's encoder, quality 0.88).
//   node tools/unity/bath-test/rooms.mjs [playwright's node_modules] [tiers, comma: 1-5]
import fs from 'node:fs'; import path from 'node:path'; import os from 'node:os'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url'; import { execFileSync } from 'node:child_process';
const here = path.dirname(fileURLToPath(import.meta.url)), repo = path.resolve(here, '../../..');
const req = createRequire(process.argv[2] ? path.resolve(process.argv[2]) + '/' : import.meta.url);
const tiers = (process.argv[3] || '1,2,3,4,5').split(',').map(Number);
const out = path.join(repo, 'unity/Assets/Resources/Bath'), tmp = fs.mkdtempSync(path.join(os.tmpdir(), 'bath-rooms-'));
const env = Object.assign({}, process.env, { DOTNET_ROLL_FORWARD: 'Major' });
for (const t of tiers) {
  const spec = JSON.parse(fs.readFileSync(path.join(repo, 'prototypes/bubble-scrub/src/rooms/tier' + t + '.json'), 'utf8'));
  spec.w *= 2; spec.h *= 2;
  const sp = path.join(tmp, 'tier' + t + '.json'), png = path.join(tmp, 'room-' + t + '.png');
  fs.writeFileSync(sp, JSON.stringify(spec));
  console.log('drawing tier', t);
  execFileSync('dotnet', ['run', '-c', 'Release', '--project', path.join(repo, 'tools/unity/house-test'), '--', 'kitchenbg', sp, png], { stdio: 'inherit', env, cwd: repo });
}
const { chromium } = req('playwright');
const b = await chromium.launch(); const p = await b.newPage();
for (const t of tiers) {
  const png = path.join(tmp, 'room-' + t + '.png');
  const src = 'data:image/png;base64,' + fs.readFileSync(png).toString('base64');
  const jpg = await p.evaluate(async s => { const im = new Image(); im.src = s; await im.decode(); const c = document.createElement('canvas'); c.width = im.width; c.height = im.height; c.getContext('2d').drawImage(im, 0, 0); return c.toDataURL('image/jpeg', 0.88); }, src);
  fs.writeFileSync(path.join(out, 'room-' + t + '.jpg'), Buffer.from(jpg.split(',')[1], 'base64'));
  console.log('room-' + t + '.jpg');
}
await b.close();
