// Drop the Beat's pictures for Unity (unity/Assets/Resources/Club/Beat/), drawn by Chrome:
//   room.jpg, room-lit.jpg   the club at 2x (2340 x 1080): the house's Dance Room at tier 2 (art/room-base.jpg: drawn by
//                            the house's renderer at 2x with its ceiling lamp out of view, its wall band stretched 40 stage
//                            px up into the dome as the sketch's tier2.jpg is) under the sketch's black floor, its dark
//                            (game.js dimL multiplied: 0.8 before PLAY; 0.6 the song at full hype), the dance floor's
//                            frame and dim tiles and the disco ball: Program.cs bake writes their markup (BeatArt.Bake).
//                            In the song the room's lit twin fades in over it with the hype (the dark is linear in it).
//   dotnet run -c Release -- bake out/art && node make-art.mjs out/art [playwright's node_modules]
import fs from 'node:fs'; import path from 'node:path'; import { createRequire } from 'node:module'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url)), repo = path.resolve(here, '../../..');
const dir = path.resolve(process.argv[2] || path.join(here, 'out/art'));
const req = createRequire(process.argv[3] ? path.resolve(process.argv[3]) + '/' : import.meta.url);
const { chromium } = req('playwright');
const out = path.join(repo, 'unity/Assets/Resources/Club/Beat');
fs.mkdirSync(out, { recursive: true });
fs.copyFileSync(path.join(here, 'art/room-base.jpg'), path.join(dir, 'room-base.png'));
const b = await chromium.launch({ args: ['--allow-file-access-from-files'] });

// ---- the rooms ----
{
  const p = await b.newPage({ viewport: { width: 2340, height: 1080 }, deviceScaleFactor: 1 });
  for (const name of ['room', 'room-lit']) {
    await p.goto('file:///' + path.join(dir, name + '.svg').replace(/\\/g, '/'));
    await p.evaluate(() => Promise.all([...document.images].map(i => i.decode && i.decode().catch(() => {}))));
    await p.waitForTimeout(300);
    await p.screenshot({ path: path.join(out, name + '.jpg'), type: 'jpeg', quality: 90, clip: { x: 0, y: 0, width: 2340, height: 1080 } });
    console.log(name + '.jpg');
  }
  await p.close();
}

// (the CLUB GAMES card's poster: since 2026-12-11 a poster card, Resources/Posters/club-beat, made by
// tools/unity/game-posters: export-club-scenes.mjs + make-posters.py)
await b.close();
