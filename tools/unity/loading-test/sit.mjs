// The Shop loading screen's sitting squishies (Resources/Shop/img/sit, Ui/Screens/LoadingScreens.cs ShopLoading), step 1:
// the game's rig (Unity's own bundle, Resources/Rig/scripts.bytes and files.bytes) run in Node with a scenario that
// plays a move (default 'sit'); each snapshot's SVG goes to out/<key>-<move>-NN.svg. Step 2: sit-cut.cjs.
//   cd tools/unity/loading-test && node sit.mjs mittens,peachy,boba [move] [frames] [every]
//   node sit-cut.cjs mittens=out/mittens-sit-12.svg ...   (then crop to the creature, 240 px tall: see its header)
import fs from 'node:fs';
import zlib from 'node:zlib';
import vm from 'node:vm';
import path from 'node:path';
const REPO = '/workspace/SquishiesAnxiety';
const scripts = JSON.parse(zlib.gunzipSync(fs.readFileSync(REPO + '/unity/Assets/Resources/Rig/scripts.bytes')));
const files = JSON.parse(zlib.gunzipSync(fs.readFileSync(REPO + '/unity/Assets/Resources/Rig/files.bytes')));
const ctx = vm.createContext({ __realSetTimeout: setTimeout, console: { log() {}, warn() {}, error() {} }, Promise, Uint8ClampedArray, Float32Array, Float64Array, Int32Array, Uint32Array, Uint8Array, Map, Set, WeakMap, JSON, Symbol, Proxy });
const run = (code, name) => vm.runInContext(code, ctx, { filename: name });
const errors = [];
for (const [name, code] of scripts) {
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
