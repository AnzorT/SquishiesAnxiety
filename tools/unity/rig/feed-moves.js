// The kitchen feeding game's moves (2026-11-30, Unity's own, like native-host.js: Games/Feed): how a creature reacts
// to a food held out to it, by the food's level in its list (functions/foods.js: 5 favourite .. 1 doesn't want it),
// and how it takes one it doesn't like. The meal itself is the rig's own eat_<food> (mittens-moves.js and each group's *-eats.js).
//
//   feed_want5 .. feed_want1   loops while the player holds the food: 5 can't wait (bounces, reaches up with both
//                              arms, drools, hearts), 4 happy (smiles, reaches), 3 mildly interested, 2 unimpressed
//                              (half-lidded, slumps, sighs), 1 doesn't want it (frowns, leans back, shakes "no", a paw
//                              over its mouth)
//   after a meal         every meal given in the game ends in one of these instead of stopping and starting the
//                        next (the user: "should be smooth"), handed over with a long blend: feed_joy (5: hearts, two
//                        soft bounces, arms up), feed_content (4, 3: a pleased smile, licks its lips), feed_meh (2: a
//                        flat chew, a shrug), feed_yuck (1: a grimace, a gulp, a shudder, "bleh"), feed_settle (after a
//                        disliked hot pepper's "fire fire" or lemon's shiver: it calms down)
//   feed_hot, feed_tart  a hot pepper / lemon it likes (3-5): no "fire fire", no shiver (the user: those are for the
//                        ones who don't like it): it turns red and beams / one quick pucker, then a smile
//
// Every food is eaten (the user: "even the food they don't like, we need to make them eat it"): Unity plays the rig's
// own eat_<food> marked with the food's level (FeedScreen.Mark: ext.feedAfter; 1-2 with a reluctant face on top). At
// the meal's 'done' (the food gone: every creature's every meal fires it) the hook below picks the ending: the meal's
// own (its yum / love; a disliked pepper's or lemon's drama) kept and handed over just before its last ease to rest,
// or cut there (a disliked food's happy ending; a liked pepper's or lemon's drama).
//
// Following the food: the loops turn on the rig's own gaze layer (look: eyes lead, the head follows, smoothed; rive-rig.js
// tick), and Unity moves the pointer it looks at (NativeRig.Gaze: a pointermove at the food's place in the creature's
// 0-100 box; pointerleave lets go). The loops are keyframed from their own held pose
// (not the rest pose), so the rig's blend (setState: 280 ms) eases into them and each cycle joins the next.
// pitch: negative = head down; lift: up; sq: squash (+ flatter); arm*: arms up (degrees); h*: the paws' offsets.
(function boot() {
  const R = window.RiveRig; if (!R || !R.add || !R.EATLIB) { setTimeout(boot, 25); return; } if (R.feedV) return; R.feedV = 1;
  const FOODS = Object.keys(R.EATLIB.FOODS);

  // a loop of length L: { param: [[t, v, ease], ...] }, each track closed (its last value at L = its first)
  const loop = (L, tracks, more) => {
    const k = {};
    for (const p in tracks) { const T = tracks[p].slice(); if (T[T.length - 1][0] < L) T.push([L, T[0][1], 'io']); k[p] = T; }
    return Object.assign({ loop: L, k, look: true }, more || {});   // (look: the rig's gaze layer follows the pointer Unity sends)
  };
  // a one-shot of length D from the rest pose and back
  const once = (D, tracks, more) => {
    const k = {};
    for (const p in tracks) { const T = tracks[p].slice(); if (T[0][0] > 0) T.unshift([0, R.REST[p] || 0]); if (T[T.length - 1][0] < D) T.push([D, R.REST[p] || 0, 'io']); k[p] = T; }
    return Object.assign({ dur: D, k }, more || {});
  };
  const flat = (L, v) => [[0, v], [L, v]];

  const ST = {
    // 5: can't wait. Bouncing on the spot, both arms up reaching for it, big eyes and an open grin, drooling, hearts.
    feed_want5: loop(900, {
      lift: [[0, 0], [180, 5.5, 'o'], [380, 0, 'i'], [450, 0], [630, 4, 'o'], [830, 0, 'i']],
      sq: [[0, 0.1], [120, -0.08, 'o'], [380, 0.12, 'i'], [470, -0.06, 'o'], [830, 0.1, 'i']],
      armL: [[0, 85], [450, 105, 's'], [900, 85, 's']], armR: [[0, 105], [450, 85, 's'], [900, 105, 's']],
      hLy: flat(900, -6), hRy: flat(900, -6), hLx: flat(900, 3), hRx: flat(900, 3),
      wide: flat(900, 0.9), smile: flat(900, 1), open: [[0, 0.55], [450, 0.7, 's'], [900, 0.55, 's']], mw: flat(900, 1.15),
      tongue: flat(900, 0.35), blush: flat(900, 0.8), hap: flat(900, 0.15),
      pitch: flat(900, 0.12), earL: [[0, 8], [450, 14, 's']], earR: [[0, 14], [450, 8, 's']], wag: [[0, 26], [225, -26, 's'], [450, 26, 's'], [675, -26, 's']],
    }, { ev: [[100, 'emit', 'heart', 'head', 1], [550, 'emit', 'spark', 'head', 2]], emit: [[0, 900, 300, 'drop', 'mouth', 1]] }),
    // 4: happy. A smile, a small bounce, arms reaching out.
    feed_want4: loop(1300, {
      lift: [[0, 0], [260, 2.2, 'o'], [560, 0, 'i'], [1300, 0]],
      sq: [[0, 0.04], [200, -0.04, 'o'], [560, 0.06, 'i'], [800, 0.03, 'io']],
      armL: flat(1300, 48), armR: flat(1300, 48), hLy: flat(1300, -3), hRy: flat(1300, -3),
      smile: flat(1300, 1), open: flat(1300, 0.3), hap: [[0, 0.45], [650, 0.6, 's']], wide: flat(1300, 0.35), blush: flat(1300, 0.35),
      pitch: flat(1300, 0.08), htilt: [[0, 3], [650, -3, 's']], wag: [[0, 16], [325, -16, 's'], [650, 16, 's'], [975, -16, 's']],
    }, { ev: [[700, 'emit', 'spark', 'head', 1]] }),
    // 3: fine. Mildly interested: a polite smile, a small nod and a tilt, one paw lifted a little.
    feed_want3: loop(2400, {
      smile: flat(2400, 0.55), hap: flat(2400, 0.1),
      pitch: [[0, 0.04], [500, -0.08, 'io'], [800, 0.04, 'io'], [2400, 0.04]],
      htilt: [[0, 2], [1200, -2, 's']], armR: flat(2400, 18), hRy: flat(2400, -2),
      sq: [[0, 0], [1200, 0.02, 's']],
    }),
    // 2: not excited. Half-lidded, mouth flat, slumps, a slow sigh, arms hanging.
    feed_want2: loop(3000, {
      close: [[0, 0.45], [1500, 0.55, 's']], smile: flat(3000, 0), mw: flat(3000, 0.7), frown: flat(3000, 0.15),
      sq: [[0, 0.05], [700, 0.05], [1300, -0.04, 'io'], [1900, 0.09, 'io'], [2400, 0.05, 'io']],
      pitch: [[0, -0.08], [1300, 0.05, 'io'], [1900, -0.14, 'io'], [2400, -0.08, 'io']],
      earL: flat(3000, -8), earR: flat(3000, -8), armL: flat(3000, -6), armR: flat(3000, -6),
      lean: [[0, 0.8], [1500, -0.8, 's']], htilt: [[0, -3], [1500, -5, 's']],
    }),
    // 1: doesn't want it. Frowns, leans back, shakes "no", a paw over its mouth, the other pushing the air.
    feed_want1: loop(2000, {
      frown: flat(2000, 0.85), sqz: flat(2000, 0.35), mw: flat(2000, 0.55), green: flat(2000, 0.12),
      pitch: flat(2000, 0.18), sq: flat(2000, -0.05),
      turn: [[0, 0], [250, -0.45, 'io'], [450, 0.35, 'io'], [650, -0.4, 'io'], [850, 0, 'io'], [2000, 0]],
      armR: flat(2000, 40), hRx: flat(2000, 9), hRy: flat(2000, -10),
      armL: [[0, 30], [1000, 40, 's']], hLx: [[0, -8], [1000, -11, 's']], hLy: flat(2000, -4),
      earL: flat(2000, -12), earR: flat(2000, -12),
    }),
    // a food it isn't keen on (2), eaten: a flat, slow chew with half-shut eyes, a small swallow, a shrug and a sigh
    feed_meh: once(2300, {
      puff: [[0, 0.45], [250, 0.15, 'io'], [500, 0.45, 'io'], [750, 0.15, 'io'], [1000, 0.4, 'io'], [1200, 0, 'io']],
      mw: [[0, 0.6], [1900, 0.6], [2200, 1, 'io']], close: [[0, 0.4], [1000, 0.4], [1250, 0, 'io']],   // (eyes open after the chew)
      sq: [[0, 0.02], [1150, 0.02], [1250, 0.08, 'o'], [1400, 0, 'io'], [1700, 0.05, 'io'], [2000, 0, 'io']],
      pitch: [[0, -0.05], [1250, -0.12, 'io'], [1500, 0.05, 'io'], [2000, 0, 'io']],
      armL: [[1300, 0], [1550, 30, 'o'], [1850, 30], [2100, 0, 'io']], armR: [[1300, 0], [1550, 30, 'o'], [1850, 30], [2100, 0, 'io']],
      hLx: [[1300, 0], [1550, -6, 'o'], [1850, -6], [2100, 0, 'io']], hRx: [[1300, 0], [1550, -6, 'o'], [1850, -6], [2100, 0, 'io']],
      earL: [[1300, 0], [1550, 8, 'o'], [1850, 8], [2100, 0, 'io']], earR: [[1300, 0], [1550, 8, 'o'], [1850, 8], [2100, 0, 'io']],
      htilt: [[1300, 0], [1600, 5, 'io'], [2000, 0, 'io']], smile: [[0, 0], [1700, 0], [2100, 0.25, 'io']],
    }, { blend: 420 }),
    // a food it doesn't want (1), eaten anyway: a grimacing chew, a hard gulp, a shudder, "bleh", fanning its tongue
    feed_yuck: once(3100, {
      puff: [[0, 0.5], [200, 0.2, 'io'], [400, 0.55, 'io'], [600, 0.2, 'io'], [800, 0.5, 'io'], [950, 0, 'io']],
      sqz: [[0, 0.8], [900, 0.8], [1100, 0, 'io']],   // (the eyes open again at the gulp: the user wanted their whites back)
      frown: [[0, 0.9], [2600, 0.8], [3000, 0, 'io']], green: [[0, 0.25], [1100, 0.45, 'io'], [2400, 0.35], [3000, 0, 'io']],
      sq: [[0, 0.04], [950, 0.04], [1050, 0.14, 'o'], [1200, -0.06, 'io'], [1400, 0, 'io']],
      wide: [[950, 0], [1050, 0.9, 'o'], [1300, 0.3, 'io'], [2800, 0, 'io']],
      x: [[1250, 0], [1300, 0.8], [1350, -0.8], [1400, 0.8], [1450, -0.8], [1500, 0.7], [1550, -0.6], [1600, 0.4], [1650, 0]],
      earL: [[0, -10], [1100, 12, 'o'], [1700, -8, 'io'], [2900, 0, 'io']], earR: [[0, -10], [1100, 12, 'o'], [1700, -8, 'io'], [2900, 0, 'io']],
      tongue: [[1650, 0], [1800, 1, 'o'], [2500, 1], [2700, 0, 'io']], open: [[1650, 0], [1800, 0.55, 'o'], [2500, 0.5], [2700, 0, 'io']],
      pitch: [[1650, 0], [1800, 0.2, 'o'], [2500, 0.2], [2800, 0, 'io']],
      armR: [[1700, 0], [1900, 50, 'o'], [2500, 50], [2800, 0, 'io']], hRx: [[1700, 0], [1900, 12, 'o'], [2500, 12], [2800, 0, 'io']],
      hRy: [[1700, 0], [1900, -14, 'o'], [2050, -10, 'io'], [2200, -14, 'io'], [2350, -10, 'io'], [2500, -14, 'io'], [2800, 0, 'io']],
    }, { blend: 420, ev: [[1150, 'emit', 'stink', 'head', 1], [1900, 'emit', 'stink', 'head', 1]] }),
    // a favourite eaten (5): beaming, arms up, two soft bounces, hearts, the tail going
    feed_joy: once(2100, {
      hap: [[0, 0.6], [300, 1, 'o'], [1650, 1], [2050, 0, 'io']], smile: [[0, 0.8], [300, 1, 'io'], [1700, 1], [2050, 0.2, 'io']],
      blush: [[0, 0], [400, 0.7, 'io'], [1700, 0.7], [2050, 0, 'io']],
      lift: [[200, 0], [430, 5, 'o'], [650, 0, 'i'], [880, 3.5, 'o'], [1080, 0, 'i']],
      sq: [[0, 0], [300, 0.07, 'io'], [430, -0.06, 'o'], [650, 0.1, 'i'], [770, -0.04, 'o'], [1080, 0.06, 'i'], [1320, 0, 'io']],
      armL: [[0, 0], [380, 70, 'o'], [1350, 70], [1750, 0, 'io']], armR: [[0, 0], [380, 70, 'o'], [1350, 70], [1750, 0, 'io']],
      hLy: [[0, 0], [380, -4, 'o'], [1350, -4], [1750, 0, 'io']], hRy: [[0, 0], [380, -4, 'o'], [1350, -4], [1750, 0, 'io']],
      wag: [[0, 0], [250, 20, 'io'], [500, -20, 'io'], [750, 20, 'io'], [1000, -20, 'io'], [1250, 16, 'io'], [1500, -12, 'io'], [1800, 0, 'io']],
      htilt: [[0, 0], [600, 4, 'io'], [1200, -4, 'io'], [1800, 0, 'io']],
    }, { blend: 420, ev: [[350, 'emit', 'heart', 'head', 2], [950, 'emit', 'heart', 'head', 2]] }),
    // a food it likes or finds fine (4, 3): a pleased smile, licks its lips, a little nod
    feed_content: once(1500, {
      smile: [[0, 0.6], [300, 0.9, 'io'], [1150, 0.9], [1480, 0, 'io']], hap: [[0, 0.3], [300, 0.7, 'io'], [1100, 0.7], [1480, 0, 'io']],
      tongue: [[200, 0], [380, 0.4, 'o'], [600, 0.35], [760, 0, 'io']], open: [[200, 0], [380, 0.15, 'o'], [600, 0.12], [760, 0, 'io']],
      pitch: [[0, 0], [700, 0], [900, -0.08, 'io'], [1100, 0.03, 'io'], [1350, 0, 'io']],
      sq: [[0, 0.03], [400, -0.02, 'io'], [800, 0.03, 'io'], [1300, 0, 'io']], blush: [[0, 0], [400, 0.3, 'io'], [1150, 0.3], [1480, 0, 'io']],
    }, { blend: 420 }),
    // a hot pepper it likes: it goes red and beams (no "fire fire")
    feed_hot: once(1900, {
      red: [[0, 0.15], [450, 0.85, 'io'], [1250, 0.85], [1850, 0, 'io']],
      hap: [[0, 0.3], [400, 0.9, 'io'], [1500, 0.9], [1850, 0, 'io']], smile: [[0, 0.5], [400, 1, 'io'], [1500, 1], [1850, 0.3, 'io']],
      sq: [[0, 0.04], [450, -0.04, 'io'], [900, 0.04, 'io'], [1350, -0.02, 'io'], [1800, 0, 'io']],
      htilt: [[0, 0], [600, 3, 'io'], [1200, -3, 'io'], [1800, 0, 'io']], earL: [[0, 0], [450, 6, 'io'], [1500, 6], [1850, 0, 'io']], earR: [[0, 0], [450, 6, 'io'], [1500, 6], [1850, 0, 'io']],
    }, { blend: 420, ev: [[600, 'emit', 'spark', 'head', 2]] }),
    // a lemon it likes: one quick pucker, then a smile (no shiver)
    feed_tart: once(1500, {
      sqz: [[0, 0.1], [140, 0.75, 'o'], [460, 0.75], [680, 0, 'io']], mw: [[0, 0.9], [140, 0.5, 'o'], [460, 0.5], [680, 1, 'io']],
      earL: [[0, 0], [140, 10, 'o'], [460, 10], [700, 0, 'io']], earR: [[0, 0], [140, 10, 'o'], [460, 10], [700, 0, 'io']],
      sq: [[0, 0], [140, 0.08, 'o'], [460, 0.06], [700, -0.03, 'io'], [1000, 0, 'io']],
      hap: [[600, 0], [850, 0.9, 'io'], [1250, 0.9], [1480, 0, 'io']], smile: [[600, 0], [850, 1, 'io'], [1250, 1], [1480, 0.3, 'io']],
    }, { blend: 420 }),
    // after a disliked hot pepper's "fire fire" or lemon's shiver: it calms down, the frown fading
    feed_settle: once(1100, {
      sq: [[0, 0.05], [450, -0.05, 'io'], [900, 0, 'io']], pitch: [[0, 0], [450, 0.08, 'io'], [950, 0, 'io']],
      frown: [[0, 0.55], [1000, 0, 'io']], close: [[0, 0.4], [350, 0, 'io']],
      earL: [[0, -8], [1000, 0, 'io']], earR: [[0, -8], [1000, 0, 'io']],
    }, { blend: 420 }),
  };
  R.add(ST);
  // the hook: at a marked meal's 'done' (the food gone), its ending (see the top). ext.feedAfter is the food's level,
  // Unity's (a meal without it, the house's, is as it was); the reluctant face Unity puts on a disliked meal (ext) ends
  // with the meal. (The rig looks up a move's event handlers on its shared name: STATES[cur].on.)
  const DRAMA = { spicy: 'feed_hot', sour: 'feed_tart' }, EASE = 380;   // (EASE: the meal's last ease to rest, skipped)
  const own = I => (I.key && R.STATES[I.cur.name + '@' + I.key]) || R.STATES[I.cur.name];
  // the meal over: `moves` next, blended from the pose it's in. Done between two ticks (a timer): the next tick ends the
  // meal first thing (its time past its end) and starts the next move, and with I.prev set setState blends from the last
  // pose drawn (frozen) rather than the meal's own end (its rest pose: a one-frame jump, the user saw it). Inside a tick
  // (an event handler) I.prev would be cleared again before the next one.
  const cut = (I, moves, name, t0) => setTimeout(function () {
    if (I.cur.name !== name || I.cur.t0 !== t0) return;   // (something else played meanwhile)
    for (const k in I.ext) I.ext[k] = 0;
    for (let i = moves.length - 1; i >= 0; i--) I.queue.unshift(moves[i]);
    if (!I.prev && I.lastP) I.prev = { frozen: I.lastP };
    I.cur.t0 = performance.now() - (own(I).dur || 0) - 1;
  }, 0);
  for (const f of FOODS) {
    const st = R.STATES['eat_' + f]; if (!st) continue;
    const on = st.on || (st.on = {}), was = on.done, drama = DRAMA[R.EATLIB.FOODS[f].react];
    on.done = function (I, e, now) {
      if (was) was(I, e, now);
      const lv = I.ext && I.ext.feedAfter; if (!lv) return;
      const likes = lv >= 3, after = lv >= 5 ? 'feed_joy' : likes ? 'feed_content' : lv === 2 ? 'feed_meh' : 'feed_yuck';
      const name = I.cur.name, t0 = I.cur.t0;
      I.ext.feedAfter = 0;   // (once)
      if (drama && likes) { cut(I, lv >= 5 ? [drama, 'feed_joy'] : [drama], name, t0); return; }   // a liked pepper / lemon
      if (!drama && !likes) { cut(I, [after], name, t0); return; }                                  // a disliked food
      // its own ending kept: handed over just before its last ease to rest (the reluctant face kept till then)
      const left = (own(I).dur || 0) - (now - t0) - EASE;
      setTimeout(function () { cut(I, [drama ? 'feed_settle' : after], name, t0); }, Math.max(0, left));
    };
  }
  R.FEED = { FOODS, moves: Object.keys(ST) };
})();
