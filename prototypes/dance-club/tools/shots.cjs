// The main moments as pictures at a phone's landscape size (852 x 393, 2x), for checking the layout:
//   NODE_PATH=$(npm root -g) node tools/shots.cjs [out dir]      (Playwright's Chromium; build index.html first)
// The sets are started part way through (window.__db.warp) with the autoplayer on, so each moment comes on cue; the
// squad and the crowd are set with __db.own (how many the player owns) and __db.picks (who dances).
const { chromium } = require('playwright');
const path = require('path'), fs = require('fs');
const P = path.resolve(__dirname, '..'), OUT = path.resolve(process.argv[2] || path.join(P, 'shots'));
fs.mkdirSync(OUT, { recursive: true });
for (const f of fs.readdirSync(OUT)) if (/\.jpg$/.test(f) && !/^00-/.test(f)) fs.unlinkSync(path.join(OUT, f));   // (00-before-after.jpg is kept)
(async () => {
  const b = await chromium.launch({ args: ['--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: 852, height: 393 }, deviceScaleFactor: 2 });
  const errs = [];
  p.on('pageerror', e => errs.push(e.message));
  p.on('console', m => { if (m.type() === 'error') errs.push(m.text().slice(0, 160)); });
  await p.goto('file://' + path.join(P, 'index.html'));
  await p.evaluate(() => { localStorage.clear(); });
  await p.reload(); await p.waitForTimeout(1800);
  const db = (fn, arg) => p.evaluate(fn, arg);
  const waitFor = async (fn, arg, max) => { for (let i = 0; i < (max || 400); i++) { if (await p.evaluate(fn, arg)) return true; await p.waitForTimeout(25); } return false; };
  const stills = () => waitFor(() => __db.stillsLeft === 0, null, 800);
  // a close crop of the crowd at 2x (the stage's x 150..1020, y 120..330), to check the grounding and the shadows
  const crowdClip = () => p.evaluate(() => { const r = document.getElementById('s').getBoundingClientRect(), k = r.width / 1170; return { x: r.x + 150 * k, y: r.y + 120 * k, width: 870 * k, height: 210 * k }; });
  const crop = async (name, ms) => { if (ms) await p.waitForTimeout(ms); await p.screenshot({ path: path.join(OUT, name + '.jpg'), type: 'jpeg', quality: 90, clip: await crowdClip() }); console.log('  ' + name); };
  const shot = async (name, ms) => { if (ms) await p.waitForTimeout(ms); await p.screenshot({ path: path.join(OUT, name + '.jpg'), type: 'jpeg', quality: 86 }); console.log('  ' + name + (await p.evaluate(() => __db.mode === 'booth' || __db.mode === 'play' ? '  (dancing ' + __db.dancers.length + ', crowd ' + __db.crowd.length + ')' : ''))); };
  // the squad (own N, the first n dancing) at the booth
  const squad = (own, n, tier) => db(([own, n, tier]) => { __db.own(own); __db.pickCard(); __db.picks(DROP_ROSTER.slice(0, n).map(r => r.key)); __db.setTier(tier); __db.toBooth(false); }, [own, n, tier]);
  // the cards
  await db(() => { __db.setTier(3); __db.pickCard(); }); await stills(); await shot('01-whos-dancing', 600);
  await db(() => { __db.own(40); __db.pickCard(); }); await stills(); await shot('02-whos-dancing-own-all', 600);
  await db(() => { __db.own(12); __db.pickCard(); __db.hub(); }); await shot('03-hub', 700);
  await db(() => __db.diffCard()); await shot('04-how-hard', 500);
  await db(() => __db.rulesCard()); await shot('05-how-to-play', 500);
  // the DJ table before PLAY, and the V and the crowd for each count (the crowd: owned minus dancing, at most 20)
  await squad(12, 6, 2); await stills(); await shot('06-booth-v6-own12', 1900); await crop('20-crowd6-closeup');
  // the glass dome: the top of the room, closer
  await p.screenshot({ path: path.join(OUT, '19-dome.jpg'), type: 'jpeg', quality: 90, clip: { x: 0, y: 0, width: 852, height: 236 } }); console.log('  19-dome');
  await squad(7, 6, 3); await stills(); await shot('07-v6-own7-crowd1', 1200);
  await squad(12, 5, 3); await stills(); await shot('08-v5-own12-crowd7', 1200);
  await squad(40, 3, 1); await stills(); await shot('09-v3-own40-crowd20', 1200);
  await squad(4, 4, 4); await stills(); await shot('10-v4-own4-crowd0', 1200);
  // the first tip: the set waits, the hand shows the move
  await squad(12, 6, 3); await stills();
  await db(() => { __db.seen(false); __db.begin({ track: 0, diff: 0 }); });
  await waitFor(() => __db.mode === 'tip'); await shot('11-first-tip', 700);
  await db(() => { __db.resumeTip(); __db.seen(true); });
  // playing: the groove, a slide's ring closing (tier 1)
  await db(() => { __db.setTier(1); __db.auto(true); __db.warp({ track: 1, diff: 1, at: 7, energy: 58 }); });
  await waitFor(() => __db.G.live(__db.gt).some(q => q.kind !== 'pad' && q.t - __db.gt < q.lead * 0.55 && q.t > __db.gt), null, 600);
  await shot('12-playing');
  // the drop's countdown (tier 4)
  await db(() => { __db.setTier(4); const g = new window.DropBeat.Game({ track: 2, diff: 1 }), s = g.segs[0], d = s.secs.find(x => x.name === 'drop'); __db.warp({ track: 2, diff: 1, at: d.t0 - 3.6 * s.spb, energy: 70 }); });
  await waitFor(() => { const q = __db.G.live(__db.gt).find(x => x.kind === 'drop'); return q && q.t - __db.gt < __db.G.segs[0].spb * 1.6; }, null, 600);
  await shot('13-drop-countdown');
  await waitFor(() => __db.G.n.dropsHit > 0, null, 300); await shot('14-bass-drop', 350);
  // the crowd goes wild: twenty in the crowd, arms up (tier 5)
  await squad(40, 6, 5); await stills();
  await db(() => { __db.auto(true); const g = new window.DropBeat.Game({ track: 3, diff: 2 }), s = g.segs[0], d = s.secs.filter(x => x.name === 'drop')[1]; __db.warp({ track: 3, diff: 2, at: d.t0 + 8 * s.spb, energy: 96, score: 812 }); });
  await stills(); await shot('15-wild-crowd20', 2600); await crop('21-crowd20-wild-closeup');
  // the crowd moving at WILD: 12 frames, 0.11 s apart (tools/crowd-gif.py makes crowd-moving.gif and a 3-frame strip)
  fs.mkdirSync(path.join(OUT, 'frames'), { recursive: true });
  for (let i = 0; i < 12; i++) { await p.screenshot({ path: path.join(OUT, 'frames', 'f' + String(i).padStart(2, '0') + '.png'), clip: await crowdClip() }); await p.waitForTimeout(110); }
  // a set's end: the result
  await squad(12, 6, 3);
  await db(() => { const g = new window.DropBeat.Game({ track: 0, diff: 1 }); __db.warp({ track: 0, diff: 1, at: g.end - 1.2, energy: 90 }); });
  await waitFor(() => __db.mode === 'result', null, 400); await shot('16-result', 1800);
  // Blitz: the second track of the mix
  await db(() => { __db.auto(true); __db.setTier(4); __db.warp({ blitz: true, at: 0.5, energy: 75 }); });
  await db(() => { const g = __db.G, s = g.segs[1]; __db.warp({ blitz: true, at: s.start + 4 * s.spb, energy: 72, score: 640 }); });
  await shot('17-blitz', 2200);
  await db(() => { __db.auto(false); __db.G.energy = 1; });
  await waitFor(() => __db.mode === 'result', null, 400); await shot('18-blitz-result', 1200);
  console.log(errs.length ? 'errors:\n' + errs.join('\n') : 'no errors');
  await b.close();
})();
