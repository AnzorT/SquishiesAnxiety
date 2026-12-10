// The main moments as pictures at a phone's landscape size (852 x 393), for checking the layout, and the checks that
// the build is still and the song moves:   NODE_PATH=$(npm root -g) node tools/shots.cjs [out dir]   (build index.html first)
// The build is made by real drags (mouse events, as a finger's pointer events), then PLAY.
const { chromium } = require('playwright');
const path = require('path'), fs = require('fs');
const P = path.resolve(__dirname, '..'), OUT = path.resolve(process.argv[2] || path.join(P, 'shots'));
fs.mkdirSync(OUT, { recursive: true });
(async () => {
  const b = await chromium.launch({ args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 852, height: 393 }, deviceScaleFactor: 1 });
  const errs = []; p.on('pageerror', e => errs.push(e.message)); p.on('console', m => { if (m.type() === 'error') errs.push(m.text().slice(0, 160)); });
  await p.goto('file://' + path.join(P, 'index.html')); await p.evaluate(() => localStorage.clear()); await p.reload(); await p.waitForTimeout(2000);
  const waitFor = async (fn, max) => { for (let i = 0; i < (max || 300); i++) { if (await p.evaluate(fn)) return true; await p.waitForTimeout(100); } return false; };
  const shot = async name => { await p.screenshot({ path: path.join(OUT, name + '.png') }); console.log('  ' + name); };
  const box = async sel => p.evaluate(s => { const r = document.querySelector(s).getBoundingClientRect(); return { x: r.x, y: r.y, w: r.width, h: r.height }; }, sel);
  const mid = r => ({ x: r.x + r.w / 2, y: r.y + r.h / 2 });
  const drag = async (a, z) => { await p.mouse.move(a.x, a.y); await p.mouse.down(); await p.mouse.move(a.x + 10, a.y - 10, { steps: 3 }); await p.mouse.move(z.x, z.y, { steps: 8 }); await p.mouse.up(); await p.waitForTimeout(120); };
  await waitFor(() => __db.stillsLeft === 0); await shot('01-whos-dancing');
  await p.click('[data-next]'); await p.waitForTimeout(700); await shot('02-build-empty');
  // nothing moves before PLAY: the room (left of the card) is the same a second later
  const clip = { x: 0, y: 0, width: 400, height: 300 }, a = await p.screenshot({ clip }); await p.waitForTimeout(1000);
  console.log('build is still:', a.equals(await p.screenshot({ clip })));
  for (const [clipI, slot] of [[0, 0], [1, 1], [4, 2], [5, 3], [6, 4], [7, 5]]) await drag(mid(await box(`.tk[data-clip="${clipI}"]`)), mid(await box(`.ctl[data-slot="${slot}"]`)));
  for (const [id, slot, spot] of [['horn', 0, 1], ['riser', 1, 3], ['clap', 2, 0], ['woo', 3, 2], ['zap', 4, 1]]) { const r = await box(`.ctl[data-slot="${slot}"]`); await drag(mid(await box(`.fx[data-fx="${id}"]`)), { x: r.x + r.w * (spot + 0.5) / 4, y: r.y + r.h * 0.8 }); }
  await shot('03-build');
  await p.click('.bk'); await p.waitForTimeout(1500);
  const cells = () => p.evaluate(() => __db.photos.map(c => c.cell).join()), c1 = await cells(); await p.waitForTimeout(1300);
  console.log('frames change in play:', c1 !== await cells(), c1);
  await p.waitForTimeout(2500); await shot('04-play');
  await p.evaluate(() => { __db.hype.h = 95; }); await p.waitForTimeout(700); await shot('05-play-wild');
  await p.evaluate(() => { __db.back(); __db.setSong([{ t: 1, fx: ['horn', null, 'woo', null] }]); __db.buildCard(); });
  await p.waitForTimeout(300); await p.click('.bk'); await waitFor(() => __db.mode === 'result', 400); await p.waitForTimeout(1800); await shot('06-result');
  console.log(errs.length ? 'errors:\n' + errs.join('\n') : 'no errors');
  await b.close();
})();
