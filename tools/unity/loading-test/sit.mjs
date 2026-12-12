// The Shop loading screen's sitting squishies (Resources/Shop/img/sit, Ui/Screens/LoadingScreens.cs ShopLoading), step 1:
// the game's rig (Unity's own bundle, Resources/Rig/scripts.bytes and files.bytes) run in Node with a scenario that
// plays a move (default 'sit'); each snapshot's SVG goes to out/<key>-<move>-NN.svg. Step 2: sit-cut.cjs.
//   cd tools/unity/loading-test && node sit.mjs mittens,peachy,boba [move] [frames] [every]
//   node sit-cut.cjs mittens=out/mittens-sit-12.svg ...   (then crop to the creature, 240 px tall: see its header)
import fs from 'node:fs';
import zlib from 'node:zlib';
import vm from 'node:vm';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
const REPO = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../../..');   // (was the cloud box's /workspace path)
const scripts = JSON.parse(zlib.gunzipSync(fs.readFileSync(REPO + '/unity/Assets/Resources/Rig/scripts.bytes')));
const files = JSON.parse(zlib.gunzipSync(fs.readFileSync(REPO + '/unity/Assets/Resources/Rig/files.bytes')));
const ctx = vm.createContext({ __realSetTimeout: setTimeout, console: { log() {}, warn() {}, error() {} }, Promise, Uint8ClampedArray, Float32Array, Float64Array, Int32Array, Uint32Array, Uint8Array, Map, Set, WeakMap, JSON, Symbol, Proxy });
const run = (code, name) => vm.runInContext(code, ctx, { filename: name });
const errors = [];
// (POPJUMP=1 (LIFT=4 for the start-up screen: its jump is the screen's own): a move of the loading screen's own added to the rig's STATES before it runs, for posing only: the
// start-up screen's pop-in jump, arms right up and the face tilted up, then a squashy landing; the game's rig is untouched)
const POPJUMP = `popjump: { dur: 1300, k: {
  sq: [[0, 0], [140, 0.22, 'io'], [260, -0.24, 'o'], [520, -0.06, 'io'], [700, -0.12, 'i'], [760, 0.34, 'o'], [920, -0.1, 'io'], [1080, 0.05, 'io'], [1250, 0, 'io']],
  lift: [[0, 0], [240, 0], [470, ${process.env.LIFT || 26}, 'o'], [740, 0, 'i']],
  ...AR([[0, 0], [140, -14, 'io'], [330, ${process.env.ARMS || 100}, 'o'], [600, ${process.env.ARMS || 100}], [780, -6, 'o'], [1000, 0, 'io']]),
  ...ER([[0, 0], [140, -6, 'io'], [330, 14, 'o'], [650, 6, 'io'], [780, 14, 'o'], [1000, 0, 'io']]),
  pitch: [[0, 0], [140, -0.1, 'io'], [360, ${process.env.PITCH || 0.28}, 'o'], [620, ${(process.env.PITCH || 0.28) * 0.8}], [780, -0.15, 'io'], [1050, 0, 'io']],
  hap: [[0, 0], [160, 1, 'io'], [720, 1], [1020, 0, 'io']] } },`;   // (hap: the happy squint, gone by the end: open eyes once stood, the user 2026-11-30)
for (const [name, code0] of scripts) {
  const code = process.env.POPJUMP && name === 'rive-rig.js' ? code0.replace('const STATES = {', 'const STATES = { ' + POPJUMP) : code0;
  try { run(code, name); } catch (e) { errors.push(name + ': ' + e.message); }
  if (name === 'live-host.js') { ctx.__rf = (p) => (p in files ? files[p] : null); run('__live.install(__rf)', 'install'); }
}
for (const extra of ['native-host.js']) { try { run(fs.readFileSync(REPO + '/tools/unity/rig/' + extra, 'utf8'), extra); } catch (e) { errors.push(extra + ': ' + e.message); } }
let scn = fs.readFileSync(REPO + '/tools/unity/rig-test/scenarios.js', 'utf8');
const MOVE = process.argv[3] || 'sit', FRAMES = +(process.argv[4] || 150), EVERY = +(process.argv[5] || 10);
// (TURN: the rig's turn in degrees, c.I.spinOff as MY HOUSE's turn uses it: - left, + right, 0 front)
const TURN = +(process.env.TURN || 0);
scn = scn.replace('var S = {', `var S = { pose: { frames: ${FRAMES}, every: ${EVERY}, setup: function (c) { c.ctl.play(${JSON.stringify(MOVE)}); c.I.spinOff = ${TURN}; }, step: function (c) { c.I.spinOff = ${TURN}; } },`);
run(scn, 'scenarios.js');
if (errors.length) console.error('script errors:', errors.slice(0, 8).join(' | '));
const settle = () => new Promise((r) => setTimeout(r, 0));
const keys = process.argv[2].split(',');
fs.mkdirSync('out', { recursive: true });
for (const k of keys) {
  try {
    run(`__scn.start(${JSON.stringify(k)}, 'pose')`, 'start');
    for (let i = 0; i < 5; i++) await settle();
    const frames = run('__scn.run()', 'run');
    run('__scn.stop()', 'stop');
    frames.forEach((f, i) => fs.writeFileSync(`out/${k}-${MOVE}${TURN ? '-t' + TURN : ''}-${String(i).padStart(2, '0')}.svg`, f));
    console.log(k, frames.length, 'frames', frames[0] ? frames[0].length : 0, 'chars');
  } catch (e) { console.log(k, 'error', e.message); try { run('__scn.stop()', 'stop'); } catch {} }
}
