// The chest smash's creature stills for Unity (unity/Assets/Resources/Chests/; the code is
// unity/Assets/Scripts/Screens/Chests/ChestSmashView.cs):
//   Chests/look/<key>.png            the creature's still in a border look (src/squad/looks.js; --look n, the app's
//                                    default 4 without it: android/app/src/main/assets/looks/<n>/<key>.webp, 384 x 384),
//                                    as the unlock's hero, the copies bar's head and the unlocked creature show it
//                                    (ChestSmash.js rewardOf img). Unity draws every creature still with them
//                                    (Screens/Common/Roster.Picture); one look only, to keep the APK small (all four as
//                                    textures: some 70 MB), so export the one Firestore config/roster `look` picks
//                                    (2026-11-26: 3). The live creatures follow config/roster by themselves
//                                    (Creatures/Js/RigLooks.cs).
//   Chests/looks.json                `looks`: the creatures with a Chests/look still, `look`: which look they're in.
// Frybo's still is drawn from his live rig since 2026-12-08 (his round bundle of fries; his look pictures have the old
// straight ones): after this, run node tools/unity/frybo-stills.mjs.
// The reveal's card is no longer made here (2026-12-04): the old cards v6 (the web game's export/cards4: the rarity's
// frame, the group's background, the name in its rarity's lettering, Chests/card/ and cards4.json) are gone, the user:
// "delete the old ones entirely". The cards are the designer's "Shiny Collector" ones: tools/unity/export-creature-cards.mjs.
// node tools/unity/export-chest.mjs [--look n]
import fs from 'node:fs';
import path from 'node:path';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', '..');
const CHESTS = path.join(ROOT, 'unity', 'Assets', 'Resources', 'Chests');
const argv = process.argv.slice(2);
const LOOK_N = argv.includes('--look') ? Number(argv[argv.indexOf('--look') + 1]) : 4;
if (![1, 2, 3, 4].includes(LOOK_N)) { console.error('--look takes 1 to 4'); process.exit(1); }
fs.mkdirSync(path.join(CHESTS, 'look'), { recursive: true });

// PNG (RGBA, optimized), through Pillow
const PY = 'import sys; from PIL import Image; Image.open(sys.argv[1]).convert("RGBA").save(sys.argv[2], optimize=True)';
const conv = (src, dst) => execFileSync('python3', ['-c', PY, src, dst]);

// ---- the creatures' stills in the look ----------------------------------------------------------------------------
const LOOKS = path.join(ROOT, 'android', 'app', 'src', 'main', 'assets', 'looks', String(LOOK_N));
const looks = [];
for (const f of fs.readdirSync(LOOKS).sort()) if (f.endsWith('.webp')) { conv(path.join(LOOKS, f), path.join(CHESTS, 'look', f.replace('.webp', '.png'))); looks.push(f.replace('.webp', '')); }
console.log(`looks: ${looks.length} stills in look ${LOOK_N}`);
fs.writeFileSync(path.join(CHESTS, 'looks.json'), JSON.stringify({ looks, look: LOOK_N }));
