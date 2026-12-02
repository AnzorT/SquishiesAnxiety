// The main moments as pictures at a phone's landscape size (852 x 393, 2x), for checking the layout:
//   NODE_PATH=$(npm root -g) node tools/shots.cjs [out dir]      (Playwright's Chromium; build index.html first)
// The sets are started part way through (window.__db.warp) with the autoplayer on, so each moment comes on cue.
const { chromium } = require('playwright');
const path = require('path'), fs = require('fs');
const P = path.resolve(__dirname, '..'), OUT = path.resolve(process.argv[2] || path.join(P, 'shots'));
fs.mkdirSync(OUT, { recursive: true });
(async () => {
  const b = await chromium.launch({ args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 852, height: 393 }, deviceScaleFactor: 2 });
  const errs = [];
  p.on('pageerror', e => errs.push(e.message));
  p.on('console', m => { if (m.type() === 'error') errs.push(m.text().slice(0, 160)); });
  await p.goto('file://' + path.join(P, 'index.html'));
  await p.evaluate(() => { localStorage.clear(); });
  await p.reload(); await p.waitForTimeout(1800);
  const shot = async (name, ms) => { if (ms) await p.waitForTimeout(ms); await p.screenshot({ path: path.join(OUT, name + '.jpg'), type: 'jpeg', quality: 86 }); console.log('  ' + name); };
  const db = (fn, arg) => p.evaluate(fn, arg);
  const waitFor = async (fn, arg, max) => { for (let i = 0; i < (max || 400); i++) { if (await p.evaluate(fn, arg)) return true; await p.waitForTimeout(25); } return false; };
  // the cards
  await db(() => __db.setTier(3)); await shot('1-whos-dancing', 600);
  await db(() => __db.hub()); await shot('2-hub', 700);
  await db(() => __db.diffCard()); await shot('3-how-hard', 500);
  await db(() => __db.rulesCard()); await shot('4-how-to-play', 500);
  // the booth before PLAY (tier 2's room)
  await db(() => { __db.setTier(2); __db.toBooth(false); }); await shot('5-booth', 1900);
  // the first tip: the set waits, the hand shows the move
  await db(() => { __db.seen(false); __db.begin({ track: 0, diff: 0 }); });
  await waitFor(() => __db.mode === 'tip'); await shot('6-first-tip', 700);
  await db(() => { __db.resumeTip(); __db.seen(true); });
  // playing: the groove, a pad's ring closing (tier 1)
  await db(() => { __db.setTier(1); __db.auto(true); __db.warp({ track: 1, diff: 1, at: 7, energy: 58 }); });
  await waitFor(() => __db.G.live(__db.gt).some(q => q.kind !== 'pad' && q.t - __db.gt < q.lead * 0.55 && q.t > __db.gt), null, 600);
  await shot('7-playing');
  // the drop's countdown (tier 4)
  await db(() => { __db.setTier(4); const g = new window.DropBeat.Game({ track: 2, diff: 1 }), s = g.segs[0], d = s.secs.find(x => x.name === 'drop'); __db.warp({ track: 2, diff: 1, at: d.t0 - 3.6 * s.spb, energy: 70 }); });
  await waitFor(() => { const q = __db.G.live(__db.gt).find(x => x.kind === 'drop'); return q && q.t - __db.gt < __db.G.segs[0].spb * 1.6; }, null, 600);
  await shot('8-drop-countdown');
  await waitFor(() => __db.G.n.dropsHit > 0, null, 300); await shot('9-bass-drop', 350);
  // the crowd goes wild (tier 5)
  await db(() => { __db.setTier(5); const g = new window.DropBeat.Game({ track: 3, diff: 2 }), s = g.segs[0], d = s.secs.filter(x => x.name === 'drop')[1]; __db.warp({ track: 3, diff: 2, at: d.t0 + 8 * s.spb, energy: 96, score: 812 }); });
  await shot('10-wild', 2600);
  // a set's end: the result
  await db(() => { __db.setTier(3); const g = new window.DropBeat.Game({ track: 0, diff: 1 }); __db.warp({ track: 0, diff: 1, at: g.end - 1.2, energy: 90 }); });
  await waitFor(() => __db.mode === 'result', null, 400); await shot('11-result', 1800);
  // Blitz: the second track of the mix
  await db(() => { __db.auto(true); __db.setTier(4); __db.warp({ blitz: true, at: 0.5, energy: 75 }); });
  await db(() => { const g = __db.G, s = g.segs[1]; __db.warp({ blitz: true, at: s.start + 4 * s.spb, energy: 72, score: 640 }); });
  await shot('12-blitz', 2200);
  await db(() => { __db.auto(false); __db.G.energy = 1; });
  await waitFor(() => __db.mode === 'result', null, 400); await shot('13-blitz-result', 1200);
  console.log(errs.length ? 'errors:\n' + errs.join('\n') : 'no errors');
  await b.close();
})();
