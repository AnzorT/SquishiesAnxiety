// Hold & squish (Dec 13, user: 'i want to add a new squish animations, they will be in reaction to user "holding" long the character in a place, for example
// the user holds the head of the character then the character is smashed down and then after few seconds he starts waving his hands up towards the place
// that he is squashed from to tell us "stop squashing me" ... lets start with mittens 1st and have several animations'). Mittens first.
// v1213b (user: 'their 1st facial reaction needs to stay, if for example we squish his head and his eyes are closed they are not supposed to open later on,
// the reactions are too slow and the hands movements are also sloppy'):
// v1213b too (user: 'and he should never have a grumpy face, always keep it happy'): no frown / pout anywhere - every hold face and every let-go
//     reaction is a happy one (squeezed-shut happy eyes, smiles, a giggly 'eek'); his protest is all in the body and the paws.
//   - FACE LOCK: the face he makes the moment the finger lands (eyes, brows, mouth, cheeks, where he looks) is set once in the contact beat and is not
//     touched again until the finger lets go - no blinks either (noBlink). Only the let-go part changes his face.
//   - FAST: contact 90 ms, the paws are on their way at once, the protest starts by ~0.2-0.7 s (was 1.4-2 s).
//   - CRISP PAWS: every paw move is a short strike ('o' ease, 100-160 ms) to an exact target and a quick return - no slow 'io' swings, and the paws go
//     straight to their target (no arm-angle detours).
// Every hold move has three parts:
//   1. press   - the finger goes in (prs = how deep: the rig dents the body there, deeper and wider than a tap); that part gives way, the face locks;
//   2. protest - the part between hold[0] and hold[1]. In the game it REPEATS for as long as the finger stays down (rive-rig: st.hold);
//                on this page it plays once, so you see the whole thing;
//   3. let go  - the finger lifts (prs back to 0): the part springs back with a little overshoot, then his own after-reaction, then idle.
// States are hold_<spot>@mittens (rive-rig plays a creature's own hold move when you long-press that spot - see region()); arm extensions show in them like pokes.
// s = side as seen on screen (-1 left, +1 right). pitch: NEGATIVE = head down. Paw targets: hand(s, inX, y): y negative = up, inX positive = towards the middle.
(function boot() {
  // waits for every group's pokes too (their spot names and where their pokes land), or ~3 s if a page doesn't load some group
  const R = window.RiveRig; boot.n = (boot.n || 0) + 1; if (!R || !R.PETLIB || !R.POKELIB || !R.STATES['poke_head@mittens']) { setTimeout(boot, 25); return; } if (R.holdV) return;
  if (!(R.snackPokeV && R.snack2PokeV && R.oceanPokeV && R.pet2PokeV && R.fruitPokeV) && boot.n < 120) { setTimeout(boot, 25); return; } R.holdV = 1;
  const { TL, S, hand, both, o, NOHANDS, steps, CARD, DESC } = R.PETLIB, { headShake, para, pawShake } = R.POKELIB;
  const shiver = (t, dur, A) => t.osc(dur, Math.max(2, Math.round(dur / 70)), o({ x: 0.3 }, A || {}), o({ x: -0.3 }, A || {}), 'io');
  const ST = {};
  // mk: the hold move (press, protest A..B that repeats while held, let-go) and, with a break-free (mad), its held-too-long twin <name>_mad: the same
  // press and protest twice, then (breakAt) he gets angry and shoves the finger off. hold[2] = how long a hold lasts before he does (2 rounds of protest).
  // every creature (Dec 15, user: 'please apply these animations to all the characters' + 'some animations are not relevant for some, for example characters
  // without feet or characters without tail ... you need to see which animations are relevant to which character'): KEY's own copy of each move, at KEY's
  // tempo, pressed where KEY's poke lands on that spot, named as KEY's pokes name it; only the spots KEY has (A: see HAS below).
  let KEY = 'mittens', A = null, D = null;
  const GTXT = {
    head: 'Squashed flat, eyes squeezed shut with a giggly "eek" smile - the face stays. Paws shoot up and bat at your finger, then push up against it: stop squashing me! Let go: a boing up tall, a head shake and a rub.',
    ear: 'Ear pinned: the head tips over to that side, that eye shut with a giggly smile - the face stays. A paw shoots up and bats at your finger, a tug away, pulled back. Let go: the ear springs up, a quick head shake.',
    cheek: 'Face squished sideways - that eye shut, a big blushing smile - and it stays. A paw pushes your finger off, the head pushes back, the other paw shoos you. Let go: the cheek wobbles back and gets a rub.',
    nose: 'Boop - held: cross-eyed with a silly smile that stays. A sneeze keeps trying to come - ah... ah... - but can\'t while you hold. Let go: AH-CHOO! Then a nose rub.',
    belly: 'Tummy squished: a giggle fit at once - happy eyes and a big open smile that stay - feet kicking, paws patting your finger. Let go: pops back up, catches a breath, pats the tummy.',
    side: 'Pushed over: tips away with a grinning "whoa!" that stays, snaps back and shoves against your finger again and again. Let go: lurches into the gap, catches itself and smooths down.',
    foot: 'Foot pinned: looks down at it with a surprised grin that stays, yanks and wobbles with arms flung out. Let go: the foot pops free and gets shaken out.',
    tail: 'Tail caught: a giggly "hey!" face with eyes on the tail, and it stays. A glance back, then marching on the spot to get away, looking back over the shoulder. Let go: shoots forward, stumbles, turns round with a cheeky grin.' };
  const GMAD = { head: 'shoves your finger off the top with both paws', ear: 'yanks the ear free with a jerk of the head', cheek: 'yanks the face free and swats your finger away',
    nose: 'jerks the nose free - and the stuck sneeze bursts out, AH-CHOO', belly: 'shoves your finger off the tummy with both paws', side: 'gives your finger one big shove off',
    foot: 'yanks the foot free and stomps it down', tail: 'yanks the tail free with a lurch and turns round' };
  const T0 = () => TL({}, (CARD[KEY] && CARD[KEY].T) || 1);
  const mk = (name, label, txt, press, fn, mad, mtxt) => { const nm = name.slice(5), spot = nm.replace(/[LR]$/, ''); if (A && !A.has(spot)) return;
    if (KEY !== 'mittens') { const pk = R.STATES['poke_' + nm + '@' + KEY], pl = DESC[KEY] && DESC[KEY]['poke_' + nm];
      if (pk && pk.tap) press = pk.tap; if (pl) label = pl[0]; txt = GTXT[spot]; mtxt = 'Held too long: the face turns angry, a grr - then ' + GMAD[spot] + '; arms folded, nose up... and can\'t stay cross.'; }
    const t = T0(), h = fn(t); t.rest(400);
    ST[name + '@' + KEY] = wide(t.done({ press, hold: mad ? [h[0], h[1], h[0] + 2 * (h[1] - h[0])] : h, noBlink: 1 })); D[name] = [label, txt];
    if (mad) { const m = T0(); m.mad = true; const bk = fn(m); mad(m); m.rest(400); ST[name + '_mad@' + KEY] = wide(m.done({ press, breakAt: bk, noBlink: 1 })); D[name + '_mad'] = [label + ' - held too long', mtxt]; } };
  // keeping everyone inside the frame (Dec 15, 'arms extensions are cut out'; a scan of every creature x every hold move for anything touching the
  // frame's edges, scratch fry/edgecheck.js): WIDE bodies (and wings / capes) reached the sides squashed flat or pushed over - their squash (sq > 0)
  // is 55 %, their sideways shift (x) and tilt 60 %; everyone but Mittens stretches up (sq < 0) and hops (lift) half as far, so tall hats / ears /
  // fries don't go out of the top on a boing.
  const SC = (st, ch, f) => { if (st.k && st.k[ch]) st.k[ch] = st.k[ch].map(q => { const v = f(q[1]); return v === q[1] ? q : [q[0], v].concat(q.slice(2)); }); };
  const wide = st => { if (WIDE.includes(KEY)) { SC(st, 'sq', v => v > 0 ? v * 0.55 : v); SC(st, 'x', v => v * 0.6); SC(st, 'tilt', v => v * 0.6); }
    if (KEY !== 'mittens') { SC(st, 'sq', v => v < 0 ? v * 0.5 : v); SC(st, 'lift', v => v * 0.5); }
    // the other rigs (not Pet Shop): a paw pushed OUT past its resting place (hLx < 0 / hRx > 0) left its arm tube's root behind, outside the body -
    // the paw looked cut off from the body (Kernel, Chip, Cuppy, Gourdy ... pushing back on a side hold, swatting, batting). Their paws stay at or inside it.
    // ... and no angry flush (red): on some of them (Kernel) the tint is a box, not the body's shape
    if (!PET.includes(KEY)) { SC(st, 'hLx', v => Math.max(v, -1)); SC(st, 'hRx', v => Math.min(v, 1)); SC(st, 'red', () => 0); } return st; };
  const PET = 'mittens biscuit bean zippy quill mamapaws chilla clover duchess mimi nibbles pico poppy puddles ribbit shelly tilly truffle waffles'.split(' ');
  // Dec 15 (user: 'is it also possible to add to it a part that if you hold him too much his face turns into angry and he releases himself from you by force?'):
  // the ONE place his face is allowed to be cross (the user's earlier 'never a grumpy face' stands everywhere else) - and he's happy again by the end.
  // angry face: rive-rig v1215a sl < 0 = the eyes' angry V slant; + frown, a flush and puffed cheeks.
  const ANG = { close: 0, sqz: 0, cross: 0, hap: 0, smile: 0, blush: 0, winkL: 0, winkR: 0, wide: 0, sl: -1, frown: 1, red: 0.3, puff: 0.4, open: 0, mw: 0.75 };
  const grr = (t, F) => { t.to(150, o(ANG, F || {}), 'o'); shiver(t, 280); t.to(60, { x: 0 }, 'io'); return t; };   // the face snaps to angry, a grr (still held: the body stays as it is)
  const YELL = { open: 0.6, puff: 0 };
  const huff = (t, away) => t.to(200, o(hand(-1, 17, -8), hand(1, 17, -5), { armL: 0, armR: 0, open: 0, puff: 0.4, hyaw: away * 0.3, lx: away * 0.6, ly: 0, pitch: 0.1, htilt: -away * 3, x: 0, tilt: 0, lean: 0, sq: 0 }), 'o')   // arms folded, turns his nose up
    .wait(650).to(320, { sl: 0, frown: 0, red: 0, puff: 0, hap: 1, smile: 0.9, hyaw: 0, lx: 0, pitch: 0, htilt: 0 }, 'io').wait(220)   // ... then can't stay cross
    .to(240, o(NOHANDS, { armL: 0, armR: 0, hap: 0, smile: 0.5 }), 'io');

  const make = () => {
    // ARMUP creatures (food, blobs, fish: stubby arms that can't reach over the top by hand offsets) swing the whole arm up instead
    const AU = ARMUP.includes(KEY), up0 = AU ? o(NOHANDS, { armL: 152, armR: 145 }) : o(hand(-1, -1, -38), hand(1, -1, -35), { armL: 38, armR: 33 }),
      bat = a => AU ? o(NOHANDS, { ['arm' + (a < 0 ? 'L' : 'R')]: 170, ['arm' + (a < 0 ? 'R' : 'L')]: 138 }) : o(hand(a, -1, -44), hand(-a, -1, -33), { ['arm' + (a < 0 ? 'L' : 'R')]: 43, ['arm' + (a < 0 ? 'R' : 'L')]: 30 }),
      push = AU ? o(NOHANDS, { armL: 168, armR: 168 }) : o(both(-1, -43), { armL: 42, armR: 42 }), shove = AU ? o(NOHANDS, { armL: 175, armR: 175 }) : o(both(-1, -47), { armL: 50, armR: 50 });
  // ---------- head: squashed flat, eyes shut -> paws batting up: 'stop squashing me!' ----------
  mk('hold_head', 'Top of head', 'Squashed flat with his eyes squeezed shut and a big giggly "eek" smile - the eyes stay shut. His paws shoot straight up and bat at your finger, then push up against it: stop squashing me! Let go and he boings up tall, eyes pop open, shakes his head and rubs it, grinning.', [50, 22], t => {
    t.to(90, { prs: 1.3, sq: 0.28, pitch: -0.28, close: 1, sqz: 1, smile: 0.85, blush: 0.6, open: 0.3, mw: 0.85, earL: 24, earR: 24, armL: 18, armR: 18 }, 'o').to(130, { sq: 0.24 }, 'io');
    t.to(150, up0, 'o');                                                                                   // paws straight up
    const A = t.t, LP = () => {
    for (let i = 0; i < 8; i++) { const a = i % 2 ? 1 : -1;                                               // bat, bat, bat: one paw strikes up while the other drops back
      t.to(120, o(bat(a), { x: a * 0.4, htilt: a * 1.5 }), 'o'); }
    t.to(110, o(push, { sq: 0.22, x: 0, htilt: 0 }), 'o'); shiver(t, 420, { sq: 0.23 });   // both paws push up, straining
    t.to(120, o(up0, { sq: 0.24, x: 0 }), 'o');
    };
    LP(); const B = t.t; if (t.mad) { LP(); return t.t; }   // held too long: a 2nd round of protest, then the break-free (MAD below)
    t.to(80, o(NOHANDS, { prs: 0, sq: -0.18, lift: 1.2, armL: 62, armR: 62, close: 0, sqz: 0, wide: 0.9, open: 0.55, hap: 0.4, mw: 1, earL: -10, earR: -10 }), 'o')   // boing! eyes pop open
      .to(200, { lift: 0, sq: 0.13, armL: 10, armR: 10, open: 0.2 }, 'i').to(160, { sq: -0.03, earL: 4, earR: 4, wide: 0.2 }, 'io').to(130, { sq: 0, earL: 0, earR: 0, open: 0, wide: 0 }, 'io');
    headShake(t, 0.9, 85); t.to(160, o(hand(1, -2, -30), { armR: 25, hap: 1, smile: 1, open: 0.3, ly: -0.8 }), 'o').osc(600, 3, { hRx: -4, htilt: 3 }, { hRx: 4, htilt: -3 }, 'io')
      .to(200, { hRx: 0, hRy: 0, armR: 0, hap: 0, open: 0, blush: 0, ly: 0, htilt: 0, smile: 0.5 }, 'io');
    return [A, B]; }, t => { grr(t, { ly: -0.8, pitch: -0.1 }); t.to(110, o(shove, YELL, { prs: 0, sq: -0.07, lift: 0.6, earL: -12, earR: -12 }), 'o')   // shoves the finger off his head
      .to(200, { lift: 0, sq: 0.1 }, 'i').to(160, { sq: 0, earL: 0, earR: 0 }, 'io'); huff(t, 1); },
    'Hold him too long and his face turns angry - he grits it out, then shoves your finger off his head with both paws, folds his arms and turns his nose up... and can\'t stay cross.');

  // ---------- belly: squished tummy -> giggle fit ----------
  mk('hold_belly', 'Belly', 'Tummy squished: he bursts out giggling at once - happy squeezed-shut eyes and a big open smile that stay - kicks his feet and pats at your finger, laughing. Let go and he pops back up, catches his breath and pats his tummy.', [50, 80], t => {
    t.to(90, { prs: 1.4, sq: 0.2, pitch: -0.24, hap: 1, smile: 1, open: 0.55, blush: 0.7, armL: 14, armR: 14 }, 'o');
    const p0 = o(both(9, 2), { armL: 14, armR: 14, sq: 0.18, pitch: -0.16 });
    t.to(140, p0, 'o');                                                                                    // paws on the finger
    const A = t.t, LP = () => {
    for (let i = 0; i < 6; i++) { const a = i % 2 ? 1 : -1;                                               // giggle bounces, a foot kicks, the paws pat
      t.to(120, { sq: 0.23, htilt: a * 4, hLy: a < 0 ? -2 : 4, hRy: a < 0 ? 4 : -2, footL: a < 0 ? 3.4 : 0, footR: a < 0 ? 0 : 3.4 }, 'o').to(120, { sq: 0.17, hLy: 2, hRy: 2, footL: 0, footR: 0 }, 'io'); }
    t.to(160, { pitch: 0.2, sq: 0.14, htilt: 0, armL: 30, armR: 30 }, 'o').osc(400, 4, { sq: 0.18 }, { sq: 0.13 }, 'io');   // throws his head back laughing
    t.to(160, p0, 'o');
    };
    LP(); const B = t.t; if (t.mad) { LP(); return t.t; }   // held too long: a 2nd round of protest, then the break-free (MAD below)
    t.to(80, o(NOHANDS, { prs: 0, sq: -0.12, lift: 1.2, pitch: 0.1, armL: 40, armR: 40, hap: 0.6, open: 0.4 }), 'o').to(200, { lift: 0, sq: 0.08, armL: 6, armR: 6 }, 'i').to(160, { sq: 0 }, 'io');
    t.osc(800, 3, { sq: 0.05, open: 0.35 }, { sq: -0.02, open: 0.1 }, 's');                                    // catches his breath
    t.to(160, o(both(9, 0), { smile: 0.8, blush: 0.5, ly: 0.6, pitch: -0.12 }), 'o').osc(480, 2, { hLy: 2, hRy: -1 }, { hLy: -1, hRy: 2 }, 'io').to(200, o(NOHANDS, { ly: 0, pitch: 0, hap: 0, open: 0 }), 'io');
    return [A, B]; }, t => { grr(t, { ly: 0.4 }); t.to(110, o(both(9, -1), YELL, { hLz: 9, hRz: 9, prs: 0, pitch: 0.1, sq: -0.1, footL: 0, footR: 0, htilt: 0 }), 'o')   // shoves your finger away from his tummy
      .to(200, { hLz: 0, hRz: 0, pitch: 0, sq: 0.03 }, 'io'); huff(t, -1); },
    'Tickled too long: the giggles stop, his face turns angry and he shoves your finger off his tummy with both paws, then folds his arms in a huff... and can\'t stay cross.');

  // ---------- cheek: squished face -> pushes your finger away ----------
  const cheek = s => { const k = S(s), j = S(-s); mk('hold_cheek' + (s < 0 ? 'L' : 'R'), (s < 0 ? 'Left' : 'Right') + ' cheek',
    'His face squishes sideways - that eye squeezed shut, cheek pushed up, a big blushing smile and a side-glance at your finger - and stays that way. His paw is straight up on your finger pushing it off, his head pushes back, the other paw shoos you. Let go and his cheek wobbles back; he rubs it.', [s < 0 ? 33 : 67, 58], t => {
    t.to(90, { prs: 1.3, htilt: -s * 12, hyaw: -s * 0.14, lean: -s * 2, [k.wink]: 1, puff: 0.35, mw: 0.8, smile: 0.9, blush: 0.7, open: 0.2, lx: s * 0.7, ly: 0.2, sq: 0.06 }, 'o');
    const p0 = o(hand(s, 3, -18), { [k.arm]: 18, [j.arm]: 0, htilt: -s * 12, lean: -s * 2 });
    t.to(150, p0, 'o');                                                                                    // paw straight up to the finger
    const A = t.t, LP = () => {
    for (let i = 0; i < 2; i++) t.to(140, { [k.hx]: s < 0 ? -3 : 3, htilt: -s * 6, lean: -s * 0.4 }, 'o').wait(110).to(200, { [k.hx]: s < 0 ? 3 : -3, htilt: -s * 12, lean: -s * 2 }, 'io');   // shoves it off - it squishes back
    for (let i = 0; i < 3; i++) t.to(110, { [j.arm]: 56, [k.hx]: s < 0 ? -1 : 1 }, 'o').to(110, { [j.arm]: 30, [k.hx]: s < 0 ? 3 : -3 }, 'io');   // the other paw shoos you off
    t.to(130, p0, 'o');
    };
    LP(); const B = t.t; if (t.mad) { LP(); return t.t; }   // held too long: a 2nd round of protest, then the break-free (MAD below)
    t.to(90, o(NOHANDS, { prs: 0, htilt: s * 5, hyaw: s * 0.05, lean: s * 1, [k.wink]: 0, puff: 0.6, mw: 1, open: 0.3, hap: 1, lx: 0, ly: 0, [k.arm]: 0, [j.arm]: 0 }), 'o')   // springs back past the middle ...
      .to(170, { htilt: -s * 2, puff: 0.15 }, 'io').to(150, { htilt: s * 1, puff: 0.4 }, 'io').to(170, { htilt: 0, hyaw: 0, lean: 0, puff: 0, open: 0 }, 'io');   // ... and the cheek wobbles
    t.to(160, o(hand(s, 2, -18), { [k.arm]: 18 }), 'o').osc(560, 3, { [k.hy]: -20, htilt: -s * 3 }, { [k.hy]: -16, htilt: -s * 1 }, 'io').to(200, o(NOHANDS, { [k.arm]: 0, htilt: 0, hap: 0, open: 0, blush: 0, smile: 0.5 }), 'io');
    return [A, B]; }, t => { grr(t, { lx: s * 0.7 }); t.to(110, o(YELL, { prs: 0, htilt: s * 8, hyaw: s * 0.12, lean: s * 1.5, [k.hx]: s < 0 ? -9 : 9, [k.arm]: 40, [j.arm]: 0 }), 'o')   // whips his face free and swats you off
      .to(220, { htilt: s * 2, hyaw: 0, lean: 0 }, 'io'); huff(t, -s); },
    'Squished too long: his face turns angry, he yanks it free and swats your finger away, then folds his arms and looks away... and can\'t stay cross.'); };
  cheek(-1); cheek(1);

  // ---------- ear: pinned ear -> bats at the finger, tugs away ----------
  const ear = s => { const k = S(s); mk('hold_ear' + (s < 0 ? 'L' : 'R'), (s < 0 ? 'Left' : 'Right') + ' ear',
    'Ear pinned down: his head tips over to that side - that eye shut, a giggly smile, looking up at it - and the face stays. His paw shoots up and bats at your finger, then he tugs his head away and gets pulled back. Let go and the ear springs up, a quick head shake.', [s < 0 ? 29 : 71, 17], t => {
    t.to(90, { prs: 1.2, [k.ear]: -26, htilt: s * 9, hyaw: s * 0.06, [k.wink]: 1, smile: 0.8, open: 0.25, blush: 0.5, mw: 0.9, lx: s * 0.7, ly: -0.7, sq: 0.06 }, 'o').to(110, { [k.ear]: -22, sq: 0.03 }, 'io');
    const A = t.t, LP = () => {
    t.to(140, o(hand(s, -5, -37), { [k.arm]: 42 }), 'o');                                                  // paw straight up
    for (let i = 0; i < 4; i++) t.to(100, { [k.hy]: -41, [k.hx]: s < 0 ? -7 : 7 }, 'o').to(100, { [k.hy]: -35, [k.hx]: s < 0 ? -3 : 3 }, 'io');   // bat, bat, bat
    t.to(130, o(hand(s, 0, 0), { [k.arm]: 0 }), 'io');
    for (let i = 0; i < 2; i++) t.to(180, { htilt: s * 2, hyaw: -s * 0.1, [k.ear]: -31, lean: -s * 1.5 }, 'o').wait(90).to(160, { htilt: s * 9, hyaw: s * 0.06, [k.ear]: -22, lean: 0 }, 'o');   // tugs away, gets yanked back
    };
    LP(); const B = t.t; if (t.mad) { LP(); return t.t; }   // held too long: a 2nd round of protest, then the break-free (MAD below)
    t.to(80, { prs: 0, [k.ear]: 18, htilt: -s * 4, hyaw: 0, [k.wink]: 0, sq: -0.05, hap: 1, mw: 1, lx: 0, ly: 0 }, 'o').to(140, { [k.ear]: -9, htilt: s * 2, sq: 0.02 }, 'io').to(140, { [k.ear]: 4, htilt: 0, sq: 0 }, 'io').to(120, { [k.ear]: 0 }, 'io');
    headShake(t, 1, 85); t.to(180, { hap: 1, smile: 1, open: 0.3 }, 'io').wait(250).to(200, { hap: 0, open: 0, blush: 0, smile: 0.5 }, 'io');
    return [A, B]; }, t => { grr(t, { lx: s * 0.7, ly: -0.7 }); t.to(110, o(YELL, { prs: 0, htilt: -s * 8, hyaw: -s * 0.12, [k.ear]: 20, lean: -s * 2 }), 'o')   // yanks his ear free
      .to(160, { [k.ear]: -6, htilt: -s * 2 }, 'io').to(140, { [k.ear]: 0, htilt: 0, lean: 0 }, 'io'); huff(t, -s); },
    'Pinned too long: his face turns angry and he yanks his ear free with a jerk of his head, then folds his arms and looks away... and can\'t stay cross.'); };
  ear(-1); ear(1);

  // ---------- nose: nose held -> the sneeze that can't come out ----------
  mk('hold_nose', 'Nose', 'Boop - held: cross-eyed at your finger with a silly smile, and he stays that way. A sneeze keeps trying to come - his head jerks back, ah... ah... - but it can\'t while you hold it. Let go: AH-CHOO! Then he rubs his nose.', [50, 54], t => {
    t.to(90, { prs: 1.1, pitch: -0.08, sq: 0.05, cross: 1, ly: 0.7, close: 0.3, mw: 0.8, open: 0.25, smile: 0.8, blush: 0.5 }, 'o').to(120, { sq: 0.03 }, 'io');
    const A = t.t, LP = () => {
    for (let i = 0; i < 3; i++) t.to(170, { pitch: 0.26 + i * 0.05, sq: -0.04, armL: 22, armR: 22, earL: -6, earR: -6 }, 'o').to(150, { pitch: 0.04, sq: 0.03, armL: 6, armR: 6, earL: 0, earR: 0 }, 'io');   // ah... ah... ah...
    t.to(120, { pitch: 0.12 }, 'o'); shiver(t, 280); t.to(150, { pitch: -0.08, sq: 0.03, armL: 0, armR: 0, x: 0 }, 'io');   // ... stuck
    };
    LP(); const B = t.t; if (t.mad) { LP(); return t.t; }   // held too long: a 2nd round of protest, then the break-free (MAD below)
    t.to(200, { prs: 0, pitch: 0.48, open: 0.55, close: 0.85, sq: -0.12, cross: 0, ly: 0, smile: 0, mw: 1 }, 'o')
      .to(80, { pitch: -0.55, open: 0.9, sqz: 1, close: 0, sq: 0.24, lean: 0.5, earL: 16, earR: 16 }, 'o').e('emit', 'sneeze', 'nose', 12)   // AH-CHOO
      .to(240, { pitch: -0.1, open: 0.1, sq: 0, earL: 0, earR: 0, lean: 0 }, 'io').to(200, { sqz: 0, open: 0 }, 'io');
    t.to(160, o(hand(1, 13, -18)), 'o').osc(400, 3, { hRx: -15 }, { hRx: -11 }).to(220, { hRx: 0, hRy: 0, hap: 1, smile: 1, open: 0.3 }, 'io').wait(200).to(200, { hap: 0, open: 0, blush: 0, smile: 0.5 }, 'io');
    return [A, B]; }, t => { grr(t, { ly: 0.3, pitch: 0 }); t.to(110, o(YELL, { prs: 0, pitch: 0.32, hyaw: 0.15, sq: -0.08, open: 0.4 }), 'o')   // jerks his nose free ...
      .to(160, { pitch: 0.42, open: 0.5, close: 0.6 }, 'io').to(80, { pitch: -0.45, open: 0.9, sqz: 1, close: 0, sq: 0.2, hyaw: 0, earL: 14, earR: 14 }, 'o').e('emit', 'sneeze', 'nose', 12)   // ... and the sneeze bursts out
      .to(220, { pitch: 0, open: 0, sqz: 0, sq: 0, earL: 0, earR: 0 }, 'io'); huff(t, 1); },
    'Held too long: his face turns angry, he jerks his nose free - and the stuck sneeze bursts out, AH-CHOO - then he folds his arms and turns his nose up... and can\'t stay cross.');

  // ---------- side: pushed over -> pushes back ----------
  const side = s => { const k = S(s), j = S(-s), d = -s; mk('hold_side' + (s < 0 ? 'L' : 'R'), (s < 0 ? 'Left' : 'Right') + ' side',
    'Pushed over: he tips away on one foot with a wide-eyed, grinning "whoa!" face that stays. He snaps back onto his feet, both paws on your finger, and shoves back against it again and again. Let go and he lurches into the gap, catches himself and brushes his fur.', [s < 0 ? 30 : 70, 76], t => {
    t.to(90, { prs: 1.3, x: d * 3, lean: d * 3.5, tilt: d * 9, sq: 0.05, wide: 0.7, open: 0.45, smile: 0.8, blush: 0.4, lx: s * 0.8, [k.foot]: 3, [j.arm]: 55, [k.arm]: 20 }, 'o');
    t.to(200, { tilt: d * 5, lean: d * 2, x: d * 4, [k.foot]: 0, [j.arm]: 8, [k.arm]: 6, turn: s * 0.2, sq: 0.06 }, 'io');   // snaps back onto his feet
    const p0 = o(hand(s, -6, -2), hand(-s, 15, -4), { [k.arm]: 8, [j.arm]: 6, tilt: d * 5, x: d * 4, sq: 0.06 });
    t.to(140, p0, 'o');                                                                                    // both paws on the finger
    const A = t.t, LP = () => {
    for (let i = 0; i < 3; i++) t.to(150, { tilt: d * 2.5, x: d * 3, sq: 0.08, [j.foot]: 2, [k.hx]: s < 0 ? -8 : 8 }, 'o').to(90, { [j.foot]: 0 }, 'i').to(200, { tilt: d * 6, x: d * 4.2, sq: 0.05, [k.hx]: s < 0 ? -6 : 6 }, 'io');   // shoves, gets pushed back
    t.to(140, p0, 'o');
    };
    LP(); const B = t.t; if (t.mad) { LP(); return t.t; }   // held too long: a 2nd round of protest, then the break-free (MAD below)
    t.to(100, o(NOHANDS, { prs: 0, tilt: -d * 9, x: -d * 2, lean: -d * 3, wide: 0.9, open: 0.45, [j.arm]: 55, [k.arm]: 55 }), 'o')   // the push is gone: lurches into the gap ...
      .to(140, { [k.foot]: 3.5, x: -d * 3 }, 'o').to(160, { [k.foot]: 0, tilt: -d * 3, sq: 0.07 }, 'i').to(220, { tilt: d * 1, sq: 0, [j.arm]: 10, [k.arm]: 10, wide: 0.2, open: 0 }, 'io')   // ... a catch step
      .to(220, { tilt: 0, lean: 0, turn: 0, lx: 0, [j.arm]: 0, [k.arm]: 0, wide: 0 }, 'io');
    const a = t.t; t.to(400, { x: 0 }, 'io'); para(t, a, u => steps(u, 400, 2, 2.2));                         // steps back to his spot
    t.to(160, o(hand(s, -3, -2), { [k.arm]: 10, hap: 1, smile: 1, open: 0.2 }), 'o').to(320, { [k.hy]: 7, [k.hx]: s < 0 ? -2 : 2 }, 'io').to(200, { [k.hx]: 0, [k.hy]: 0, [k.arm]: 0, hap: 0, open: 0, blush: 0, smile: 0.5 }, 'io');   // brushes his fur flat
    return [A, B]; }, t => { grr(t, { lx: s * 0.6 }); t.to(110, o(YELL, { prs: 0, tilt: -d * 4, x: d * 1, [k.hx]: s < 0 ? -12 : 12 }), 'o')   // one big shove and you're off
      .to(240, o(NOHANDS, { tilt: 0, x: 0, turn: 0, [k.arm]: 0, [j.arm]: 0 }), 'io'); huff(t, -s); },
    'Pushed too long: his face turns angry and he gives your finger one big shove off his side, then folds his arms and turns away... and can\'t stay cross.'); };
  side(-1); side(1);

  // ---------- foot: paw pinned -> tugs and wobbles ----------
  const foot = s => { const k = S(s), j = S(-s), d = -s; mk('hold_foot' + (s < 0 ? 'L' : 'R'), (s < 0 ? 'Left' : 'Right') + ' foot',
    'Foot pinned to the floor: he looks down at it, wide-eyed with a surprised grin - and keeps that look. He yanks to pull it free and can\'t - tugs, wobbles with his arms flung out, tugs again. Let go and the foot pops free; he shakes it out.', [s < 0 ? 38 : 62, 92], t => {
    t.to(90, { prs: 1.1, sq: 0.06, wide: 0.5, smile: 0.8, open: 0.3, blush: 0.4, ly: 1, lx: s * 0.5, pitch: -0.3, hyaw: s * 0.12 }, 'o').to(110, { sq: 0.03 }, 'io');
    const A = t.t, LP = () => {
    for (let i = 0; i < 3; i++) t.to(150, { tilt: d * 5.5, x: d * 1.3, lean: d * 2.5, sq: -0.05, [j.foot]: 1.6, armL: 42, armR: 42 }, 'o')   // yanks ...
      .osc(240, 3, { tilt: d * 7 }, { tilt: d * 4.5 }, 'io').to(150, { tilt: -d * 1, x: 0, lean: 0, sq: 0.05, [j.foot]: 0, armL: 12, armR: 12 }, 'o').to(110, { tilt: 0, sq: 0.03, armL: 0, armR: 0 }, 'io');   // ... and gets snapped back
    };
    LP(); const B = t.t; if (t.mad) { LP(); return t.t; }   // held too long: a 2nd round of protest, then the break-free (MAD below)
    t.to(100, { prs: 0, [k.foot]: 5.5, lift: 1.2, tilt: -d * 4, sq: -0.08, armL: 40, armR: 40, wide: 0.8, open: 0.3 }, 'o').to(200, { lift: 0, [k.foot]: 3, tilt: 0, sq: 0.03, armL: 12, armR: 12, wide: 0.2 }, 'io');   // pops free
    pawShake(t, s, 1); t.to(220, { pitch: 0, ly: 0, lx: 0, hyaw: 0, armL: 0, armR: 0, open: 0.3, wide: 0, sq: 0, hap: 1, smile: 1 }, 'io').wait(200).to(200, { hap: 0, open: 0, blush: 0, smile: 0.5 }, 'io');
    return [A, B]; }, t => { grr(t, { ly: 0.8 }); t.to(110, o(YELL, { prs: 0, [k.foot]: 6, tilt: -d * 3, armL: 40, armR: 40 }), 'o')   // yanks his foot free ...
      .to(130, { [k.foot]: 0, sq: 0.12, tilt: 0 }, 'i').to(160, { sq: 0, armL: 0, armR: 0, hyaw: 0 }, 'io'); huff(t, -s); },
    'Pinned too long: his face turns angry, he yanks his foot free and stomps it down, then folds his arms and looks away... and can\'t stay cross.'); };
  foot(-1); foot(1);

  // ---------- tail: tail held -> tries to walk off ----------
  mk('hold_tail', 'Tail', 'Tail caught: a wide-eyed, giggly "hey!" face, eyes on his tail - and that face stays. He glances back at it, then tries to march away - feet going, arms pumping, nowhere fast - looking back over his shoulder. Let go and he shoots forward, stumbles, and turns round with a cheeky head-tilt grin, tail swishing.', [86, 70], t => {
    t.to(90, { prs: 1.1, curl: -0.3, wag: 12, sq: 0.1, wide: 0.8, open: 0.5, smile: 0.85, blush: 0.4, lx: 0.9 }, 'o');
    t.to(240, { spin: 34, turn: 0.55, sq: 0.05 }, 'io').wait(100);                                         // glances back at it
    const p0 = { spin: -14, turn: -0.25, lean: -2.5, x: -1.5, tilt: -4, wag: 16, curl: -0.4, armL: 0, armR: 0, sq: 0.05 };
    t.to(240, p0, 'io');                                                                                   // faces away, leans off (the tail pulled out straight behind him)
    const A = t.t, LP = () => {
    for (let i = 0; i < 6; i++) { const a = i % 2; t.to(120, { footL: a ? 0 : 3, footR: a ? 3 : 0, armL: a ? 32 : 4, armR: a ? 4 : 32, x: -2.2, sq: 0.02 }, 'o').to(100, { footL: 0, footR: 0, x: -1.5, sq: 0.05 }, 'i'); }   // marching on the spot
    t.to(220, { spin: 30, turn: 0.55, armL: 0, armR: 0 }, 'io').wait(260).to(220, p0, 'io');               // looks back over his shoulder
    };
    LP(); const B = t.t; if (t.mad) { LP(); return t.t; }   // held too long: a 2nd round of protest, then the break-free (MAD below)
    t.to(110, { prs: 0, x: -7, lean: -4.5, tilt: -9, curl: 0.4, wag: 0, armL: 50, armR: 50, wide: 0.8, open: 0.4, lx: 0 }, 'o')   // the tail lets go: shoots forward ...
      .to(130, { footL: 3.5 }, 'o').to(160, { footL: 0, tilt: -2, sq: 0.08 }, 'i').to(220, { tilt: 1, lean: -1, sq: 0, armL: 8, armR: 8, wide: 0, open: 0 }, 'io');   // ... and catches himself
    t.to(380, { spin: 0, turn: 0, ly: -0.1, lean: 0, tilt: 0, htilt: 8, wide: 0, open: 0.3, hap: 1, smile: 1, curl: 0.9 }, 'io').osc(800, 3, { wag: 26 }, { wag: -16 }, 'io').wait(120);   // turns round with a cheeky head-tilt grin, tail swishing
    t.to(380, { ly: 0, htilt: 0, hap: 0, open: 0, blush: 0, smile: 0.5, curl: 0, wag: 0 }, 'io');
    const a = t.t; t.to(420, { x: 0 }, 'io'); para(t, a, u => steps(u, 420, 2, 2.2));
    return [A, B]; }, t => { grr(t, { lx: 0.9 }); t.to(110, o(YELL, { prs: 0, curl: 0.9, wag: -20, x: -4, lean: -3, tilt: -5 }), 'o')   // yanks his tail free
      .to(200, { lean: -1, tilt: 0, wag: 0 }, 'io').to(320, { spin: 0, turn: 0, lean: 0, curl: 0.5 }, 'io'); huff(t, 1);
      const a = t.t; t.to(380, { x: 0, curl: 0 }, 'io'); para(t, a, u => steps(u, 380, 2, 2.2)); },
    'Held too long: his face turns angry, he yanks his tail free with a lurch, turns round, folds his arms and turns his nose up... and can\'t stay cross.');

  };
  // which spots each creature has (Dec 15): checked on every creature's front view, with a probe that nudges each part (feet, ears, tail) and counts
  // what moves. Everyone: top of head, cheeks, belly, sides. EAR = real ears (not leaves, fries, crests, antennae, horns, spikes, hats); NOSE = a real
  // nose / beak / snout (the food and the heroes have only a mouth there); NOFEET = no feet to hold (cups, cones, buns, blobs, ghosts, fish, jellies);
  // TAIL = a tail you can see and grab (fish and whales: the tail fin).
  const EAR = 'mittens biscuit bean zippy quill mamapaws mimi truffle poppy chilla nibbles waffles duchess clover teddy acorn fawn hoot panko leo kiko lumi hana unibun gumdrop batty hexie mumbles pixie jinni'.split(' ');
  const NOSE = 'mittens biscuit bean zippy quill mamapaws mimi truffle poppy chilla nibbles waffles duchess clover tilly pico puddles teddy acorn fawn hoot panko leo pip sealy hexie drako ember'.split(' ');
  const NOFEET = 'sunny scoop flossie bunbun boba corny perry coco tutti finn sealy octo jelli marina pearl bubbly breeze aurora boo jinni puddi cakey twinkle'.split(' ');
  const ARMUP = 'dunkie frybo sunny noodle bao frankie toco churro scoop chefbun flossie mallow bunbun choco boba peppi nori khinki maki corny nana appy blueby razzy bing perry mangie pina melo peachy plummy avo berri lemmy kiwi pitaya clemmy coco grana tutti pip finn puff seaturtle sealy octo jelli pearl sprout nimbo plip breeze bubbly zappi twinkle aurora floof ember cuppy chip twisty crois maca puddi mochi cakey gourdy kernel boo'.split(' ');
  const WIDE = 'moss gourdy kiko frankie toco bunbun mallow bao chefbun noodle melo peppi maca puddi cakey crois twisty nimbo breeze aurora seaturtle shelly poppy mamapaws zappi sprout floof puff batty countsquishula aeroswift pitaya tutti dusty crystalline phantasm chronoshade hoot drako'.split(' ');
  const TAIL = 'mittens zippy mimi truffle duchess pico acorn leo drako hexie mumbles finn sealy pearl aurora'.split(' ');
  const HAS = k => new Set(['head', 'cheek', 'belly', 'side'].concat(EAR.includes(k) ? ['ear'] : [], NOSE.includes(k) ? ['nose'] : [], NOFEET.includes(k) ? [] : ['foot'], TAIL.includes(k) ? ['tail'] : []));
  const ORDER = ['hold_head', 'hold_belly', 'hold_cheekL', 'hold_earR', 'hold_nose', 'hold_sideL', 'hold_footR', 'hold_tail', 'hold_cheekR', 'hold_earL', 'hold_sideR', 'hold_footL'];
  // all 118 creatures (the roster, Dec 15); a creature added later gets its hold moves by being added here
  const KEYS = 'mittens dunkie frybo sunny noodle bao frankie toco churro scoop chefbun flossie mallow bunbun choco boba peppi nori khinki maki corny nana appy blueby razzy bing perry mangie pina melo peachy plummy avo berri lemmy kiwi pitaya clemmy coco grana tutti pip finn puff seaturtle sealy octo jelli marina pearl biscuit bean zippy quill mamapaws tilly mimi truffle poppy pico chilla nibbles waffles duchess ribbit shelly clover puddles teddy acorn fawn moss hoot panko leo kiko sprout nimbo plip breeze dusty bubbly zappi twinkle lumi aurora hana boo pixie floof unibun gumdrop ember drako jinni cuppy chip twisty crois maca puddi mochi cakey sugarplum wisecrack crystalline aeroswift magmara gigagrowth phantasm chronoshade gourdy batty kernel hexie mumbles hocus countsquishula'.split(' ');
  KEYS.forEach(k => { KEY = k; A = HAS(k); D = DESC[k] = DESC[k] || {}; make();
    const sq = ORDER.filter(n => ST[n + '@' + k]); ST['hold_all@' + k] = { seq: sq, k: {} }; D.hold_all = ['Every spot in turn', 'Plays all ' + sq.length + ' hold reactions one after another.']; });
  R.add(ST);
  const ITEMS = ['hold_all', 'hold_head', 'hold_earL', 'hold_earR', 'hold_cheekL', 'hold_cheekR', 'hold_nose', 'hold_belly', 'hold_sideL', 'hold_sideR', 'hold_footL', 'hold_footR', 'hold_tail'].reduce((a, n) => a.concat(n === 'hold_all' ? [n] : [n, n + '_mad']), []);
  const DM = DESC.mittens;
  if (!R.GROUPS.some(g => g.name === 'Hold & squish')) { const i = R.GROUPS.findIndex(g => g.name === 'Poke');
    R.GROUPS.splice(i + 1, 0, { name: 'Hold & squish', where: 'Press and hold a spot', items: ITEMS.map(n => [n, DM[n][0], DM[n][1]]) }); }
})();
