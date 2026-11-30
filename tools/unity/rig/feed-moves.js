// The kitchen feeding game's moves (2026-11-30, Unity's own, like native-host.js: Games/Feed): how a creature reacts
// to a food held out to it, by the food's level in its list (functions/foods.js: 5 favourite .. 1 doesn't want it),
// and how it turns one down. The meal itself is the rig's own eat_<food> (mittens-moves.js and each group's *-eats.js).
//
//   feed_want5 .. feed_want1   loops while the player holds the food: 5 can't wait (bounces, reaches up with both
//                              arms, drools, hearts), 4 happy (smiles, reaches), 3 mildly interested, 2 unimpressed
//                              (half-lidded, slumps, sighs), 1 doesn't want it (frowns, leans back, shakes "no", a paw
//                              over its mouth)
//   feed_no2, feed_no1         a food it doesn't want given to it: 2 a polite "no thanks" (a small head shake, pushes
//                              it away with a paw), 1 a big "bleh" (recoils, tongue out, a shudder, pushes it away)
//   feed_love_<food>           a favourite: eat_<food>, then the happy dance (a sequence: the rig's own seq)
//
// Following the food: the loops turn on the rig's own gaze layer (look: eyes lead, the head follows, smoothed; rive-rig.js
// tick), and Unity moves the pointer it looks at (NativeRig.Pointer pointermove, the food's place in the creature's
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
    // a food it isn't keen on, given anyway: "no thanks" (2)
    feed_no2: once(1700, {
      pitch: [[0, 0], [250, -0.12, 'io'], [500, 0.06, 'io']],
      turn: [[500, 0], [700, -0.3, 'io'], [900, 0.3, 'io'], [1100, -0.2, 'io'], [1300, 0, 'io']],
      armR: [[300, 0], [550, 55, 'o'], [1150, 55], [1450, 0, 'io']], hRx: [[300, 0], [550, 10, 'o'], [1150, 10], [1450, 0, 'io']],
      hRy: [[300, 0], [550, -5, 'o'], [1150, -5], [1450, 0, 'io']],
      smile: [[0, 0], [400, 0.35, 'io'], [1500, 0.2]], close: [[0, 0], [600, 0.4, 'io'], [1300, 0.4], [1600, 0, 'io']],
      sq: [[550, 0], [700, 0.05, 'io'], [900, 0, 'io']],
    }),
    // a food it doesn't want at all (1): recoils, "bleh" with the tongue out, a shudder, shoves it away
    feed_no1: once(2300, {
      sq: [[0, 0], [140, 0.12, 'o'], [380, -0.1, 'io'], [1500, -0.04], [1800, 0, 'io']],
      lift: [[0, 0], [160, 3, 'o'], [380, 0, 'i']],
      pitch: [[0, 0], [160, 0.3, 'o'], [900, 0.25], [1300, -0.05, 'io'], [1800, 0, 'io']],
      wide: [[0, 0], [140, 1, 'o'], [500, 0.4, 'io'], [1900, 0, 'io']],
      frown: [[0, 0], [300, 1, 'io'], [1900, 0.6], [2200, 0, 'io']], green: [[0, 0], [500, 0.35, 'io'], [1600, 0.3], [2100, 0, 'io']],
      tongue: [[0, 0], [500, 0], [650, 1, 'o'], [1250, 1], [1450, 0, 'io']], open: [[0, 0], [500, 0], [650, 0.55, 'o'], [1250, 0.5], [1450, 0, 'io']],
      sqz: [[0, 0], [500, 0.4, 'io'], [1500, 0.4], [1800, 0, 'io']],
      x: [[650, 0], [700, 0.9], [750, -0.9], [800, 0.9], [850, -0.9], [900, 0.9], [950, -0.9], [1000, 0.7], [1050, -0.5], [1100, 0]],
      turn: [[1100, 0], [1300, -0.4, 'io'], [1500, 0.4, 'io'], [1700, -0.25, 'io'], [1900, 0, 'io']],
      armL: [[0, 0], [200, 60, 'o'], [1000, 60], [1500, 0, 'io']], armR: [[0, 0], [200, 60, 'o'], [1000, 60], [1500, 0, 'io']],
      hLx: [[0, 0], [200, 11, 'o'], [1000, 11], [1500, 0, 'io']], hRx: [[0, 0], [200, 11, 'o'], [1000, 11], [1500, 0, 'io']],
      hLy: [[0, 0], [200, -6, 'o'], [1000, -6], [1500, 0, 'io']], hRy: [[0, 0], [200, -6, 'o'], [1000, -6], [1500, 0, 'io']],
      earL: [[0, 0], [150, 14, 'o'], [800, -10, 'io'], [1900, 0, 'io']], earR: [[0, 0], [150, 14, 'o'], [800, -10, 'io'], [1900, 0, 'io']],
    }, { ev: [[700, 'emit', 'stink', 'head', 1]] }),
  };
  for (const f of FOODS) ST['feed_love_' + f] = { seq: ['eat_' + f, 'happy'] };
  R.add(ST);
  R.FEED = { FOODS, moves: Object.keys(ST) };
})();
